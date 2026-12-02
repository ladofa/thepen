using System;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;

namespace ThePen
{
	/// <summary>
	/// Saves the settings as a JSON file, %APPDATA%\ThePen\settings.json.
	/// Every public field of <see cref="SettingData"/> is written under its own name,
	/// in a form people can read and edit (colors as #AARRGGBB, keys by name).
	/// A value missing from the file (e.g. added by a newer version) keeps its default.
	/// </summary>
	internal static class SettingStore
	{
		public static string Folder => Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ThePen");

		public static string FilePath => Path.Combine(Folder, "settings.json");

		public static bool Exists => File.Exists(FilePath);

		private static readonly JsonSerializerOptions writeOptions = new()
		{
			WriteIndented = true,
			//keep "+", "<", Korean texts ... as they are, the file is for people too
			Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
		};

		public static void Save(SettingData data, int currentPen)
		{
			var root = new JsonObject
			{
				["Version"] = 1,
				[nameof(Global.CurrentPen)] = currentPen,
			};

			foreach (var field in typeof(SettingData).GetFields())
			{
				JsonNode node = ToJson(field.GetValue(data));
				if (node != null)
				{
					root[field.Name] = node;
				}
			}

			Directory.CreateDirectory(Folder);

			//write a new file first, a crash while writing must not break the old one
			string temp = FilePath + ".tmp";
			File.WriteAllText(temp, root.ToJsonString(writeOptions), new System.Text.UTF8Encoding(false));
			File.Move(temp, FilePath, true);
		}

		/// <summary>Fills <paramref name="data"/> from the file. Returns the saved pen number, 0 when there is none.</summary>
		public static int Load(SettingData data)
		{
			JsonObject root;
			try
			{
				root = JsonNode.Parse(File.ReadAllText(FilePath)) as JsonObject;
			}
			catch (Exception)
			{
				//a broken file is kept aside, the program starts with the defaults
				try { File.Copy(FilePath, FilePath + ".broken", true); } catch (Exception) { }
				return 0;
			}
			if (root == null) return 0;

			foreach (var field in typeof(SettingData).GetFields())
			{
				if (!root.TryGetPropertyValue(field.Name, out JsonNode node) || node == null) continue;
				try
				{
					object value = FromJson(node, field.FieldType);
					if (value != null)
					{
						field.SetValue(data, value);
					}
				}
				catch (Exception)
				{
					//one wrong value must not stop the others
				}
			}

			//MouseEffect replaced three options, any of them on keeps the effect on
			if (!root.ContainsKey(nameof(SettingData.MouseEffect)))
			{
				data.MouseEffect = OldFlag(root, "MouseEffectMove") || OldFlag(root, "MouseEffectLeftDown") || OldFlag(root, "MouseEffectRightDown");
			}

			try
			{
				return root[nameof(Global.CurrentPen)]?.GetValue<int>() ?? 0;
			}
			catch (Exception)
			{
				return 0;
			}
		}

		private static bool OldFlag(JsonObject root, string name)
		{
			try
			{
				return root[name]?.GetValue<bool>() ?? false;
			}
			catch (Exception)
			{
				return false;
			}
		}

		#region conversion

		private static JsonNode ToJson(object value) => value switch
		{
			DrawingAttributes pen => new JsonObject
			{
				["Color"] = ColorText(pen.Color),
				["Width"] = pen.Width,
				["Height"] = pen.Height,
				["FitToCurve"] = pen.FitToCurve,
				["IgnorePressure"] = pen.IgnorePressure,
				["Highlighter"] = pen.IsHighlighter,
				["Angle"] = Global.GetAngle(pen.StylusTipTransform),
			},
			Color color => ColorText(color),
			ValueTuple<uint, uint> hot => new JsonObject
			{
				["Ctrl"] = (hot.Item1 & Hotkey.MOD_CTRL) != 0,
				["Alt"] = (hot.Item1 & Hotkey.MOD_ALT) != 0,
				["Shift"] = (hot.Item1 & Hotkey.MOD_SHIFT) != 0,
				["Win"] = (hot.Item1 & Hotkey.MOD_WIN) != 0,
				//the name shown in the settings, or the virtual key code
				["Key"] = Hotkey.TrigKeysInv.TryGetValue(hot.Item2, out string name) ? name : hot.Item2.ToString(CultureInfo.InvariantCulture),
			},
			Key key => key.ToString(),
			bool b => b,
			int i => i,
			uint u => u,
			double d => d,
			string s => s,
			_ => null,
		};

		private static object FromJson(JsonNode node, Type type)
		{
			if (type == typeof(DrawingAttributes))
			{
				var m = Matrix.Identity;
				m.Rotate(node["Angle"]?.GetValue<double>() ?? 0);
				return new DrawingAttributes
				{
					Color = ParseColor(node["Color"].GetValue<string>()),
					Width = node["Width"].GetValue<double>(),
					Height = node["Height"].GetValue<double>(),
					FitToCurve = node["FitToCurve"]?.GetValue<bool>() ?? false,
					IgnorePressure = node["IgnorePressure"]?.GetValue<bool>() ?? false,
					IsHighlighter = node["Highlighter"]?.GetValue<bool>() ?? false,
					StylusTipTransform = m,
				};
			}
			if (type == typeof(Color))
			{
				return ParseColor(node.GetValue<string>());
			}
			if (type == typeof(ValueTuple<uint, uint>))
			{
				uint mod = 0;
				if (node["Ctrl"]?.GetValue<bool>() == true) mod |= Hotkey.MOD_CTRL;
				if (node["Alt"]?.GetValue<bool>() == true) mod |= Hotkey.MOD_ALT;
				if (node["Shift"]?.GetValue<bool>() == true) mod |= Hotkey.MOD_SHIFT;
				if (node["Win"]?.GetValue<bool>() == true) mod |= Hotkey.MOD_WIN;

				string keyText = node["Key"]?.GetValue<string>() ?? "None";
				if (!Hotkey.TrigKeys.TryGetValue(keyText, out uint key))
				{
					key = uint.Parse(keyText, CultureInfo.InvariantCulture);
				}
				return (mod, key);
			}
			if (type == typeof(Key))
			{
				return Enum.Parse<Key>(node.GetValue<string>());
			}
			if (type == typeof(bool)) return node.GetValue<bool>();
			if (type == typeof(int)) return node.GetValue<int>();
			if (type == typeof(uint)) return node.GetValue<uint>();
			if (type == typeof(double)) return node.GetValue<double>();
			if (type == typeof(string)) return node.GetValue<string>();
			return null;
		}

		private static string ColorText(Color c) => $"#{c.A:X2}{c.R:X2}{c.G:X2}{c.B:X2}";

		private static Color ParseColor(string text) => (Color)ColorConverter.ConvertFromString(text);

		#endregion
	}
}
