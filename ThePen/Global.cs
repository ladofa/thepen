using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Ink;
using System.Windows.Media;

using System.Windows.Input;
using System.Linq.Expressions;
using System.Reflection;
using System.Diagnostics;

namespace ThePen
{
	/*
	Stamp
	::Presets
	Preset1 - Type, Size, Color, 
	Preset2
	Preset3
	Preset4 
	Preset5 


	::Colors

	::Mod Keys
	CTRL - [None, 
	ALT
	SHIFT

	::Overlays
	Overlay1 Text, Background, Margin, TextAlign, Size, Position, Font, Image
	Overlay2
	Overlay3
	Overlay4

	Timer, Text,

	::Covers



	::Hotkeys


	----------------------------

	Size
	Kind
	Color
	Presets
	Overlay

	Menu
		Info
		Window - Min, Horizontal Small, Horizontal Large, Vertical Small, Vertical Large
		Setting

	*/
	public static class Global
	{
		public static double GetAngle(System.Windows.Media.Matrix m)
		{
            return Math.Round(Math.Atan2(m.M12, m.M11) / Math.PI * 180, 0);
        }

		public static Matrix GetMatrix(double angle)
		{
			Matrix m = Matrix.Identity;
			m.Rotate(angle);
			return m;
		}


		/// <summary>
		/// User files (back1.png, overlay1.txt, ...) live in Documents\ThePen.
		/// The program folder is read only when installed from the store.
		/// </summary>
		public static string DataFolder
		{
			get
			{
				return System.IO.Path.Combine(
					Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ThePen");
			}
		}

		/// <summary>
		/// Looks for a user file. Returns the full path, or null when it does not exist.
		/// The program folder and the current folder are kept for the portable(zip) version.
		/// </summary>
		public static string FindDataFile(string name)
		{
			if (System.IO.Path.IsPathRooted(name))
			{
				return System.IO.File.Exists(name) ? name : null;
			}

			string[] folders = { DataFolder, AppContext.BaseDirectory, Environment.CurrentDirectory };
			foreach (string folder in folders)
			{
				string path = System.IO.Path.Combine(folder, name);
				if (System.IO.File.Exists(path))
				{
					return System.IO.Path.GetFullPath(path);
				}
			}

			return null;
		}

		public static SettingData SettingData = new SettingData();
		public static int CurrentPen = 1;


		public static bool KeyPressed
		{
			get;set;
		}

		/// <summary>Saves the settings to %APPDATA%\ThePen\settings.json and applies them.</summary>
		public static void SaveSettings()
		{
			try
			{
				SettingStore.Save(SettingData, CurrentPen);
			}
			catch (Exception e)
			{
				System.Windows.MessageBox.Show(Lang.T("The settings could not be saved.") + "\n" + SettingStore.FilePath + "\n\n" + e.Message);
			}

			SettingChanged?.Invoke(null, null);
		}

		/// <summary>
		/// Saves the settings without applying them again (the canvas is not rebuilt).
		/// For states changed while working, e.g. which overlays are on.
		/// </summary>
		public static void SaveSettingsQuietly()
		{
			try
			{
				SettingStore.Save(SettingData, CurrentPen);
			}
			catch (Exception)
			{
				//tried again on the next change
			}
		}

		/// <summary>
		/// Loads the settings from settings.json. The first time (no file yet) they are taken
		/// from the registry, where the versions before 1.1 kept them, and saved as the file.
		/// </summary>
		public static void LoadSettings()
		{
			if (SettingStore.Exists)
			{
				int pen = SettingStore.Load(SettingData);
				CurrentPen = pen >= 1 && pen <= 3 ? pen : 1;
			}
			else
			{
				LoadFromRegistry();
				try
				{
					SettingStore.Save(SettingData, CurrentPen);
				}
				catch (Exception)
				{
					//tried again on the next save
				}
			}

			SettingChanged?.Invoke(null, null);
		}

		/// <summary>Settings of the versions before 1.1 (HKEY_CURRENT_USER\SOFTWARE\ThePen), read only.</summary>
		private static void LoadFromRegistry()
		{
			try
			{
				foreach (var prop in typeof(SettingData).GetFields())
				{
					//a value missing in the registry (e.g. added by a newer version)
					//keeps its default and must not stop loading the others.
					try
					{
					var val = prop.GetValue(SettingData);

					if (val == null)
					{
						System.Windows.MessageBox.Show(prop.Name);
					}
					if (val is System.Windows.Ink.DrawingAttributes _drawing)
					{
						Reg.Read(prop.Name, out _drawing);
						prop.SetValue(SettingData, _drawing);
					}
					else if (val is Color _color)
					{
						Reg.Read(prop.Name, out _color);
						prop.SetValue(SettingData, _color);
					}
					else if (val is ValueTuple<uint, uint> _key)
					{
						Reg.Read(prop.Name, out _key);
						prop.SetValue(SettingData, _key);
					}
					else if (val is uint _uint)
					{
						Reg.Read(prop.Name, out _uint);
						prop.SetValue(SettingData, _uint);
					}
					else if (val is double _double)
					{
						Reg.Read(prop.Name, out _double);
						prop.SetValue(SettingData, _double);
					}
					else if (val is int _int)
					{
						Reg.Read(prop.Name, out _int);
						prop.SetValue(SettingData, _int);
					}
					else if (val is bool _bool)
					{
						Reg.Read(prop.Name, out _bool);
						prop.SetValue(SettingData, _bool);
					}
					else if (val is Key _one)
					{
						Reg.Read(prop.Name, out _one);
						prop.SetValue(SettingData, _one);
					}
					else if (val is string _string)
					{
						Reg.Read(prop.Name, out _string);
						prop.SetValue(SettingData, _string);
					}
					else if (val is System.Windows.Ink.DrawingAttributes _pen)
					{
                        Reg.Read(prop.Name, out _pen);
                        prop.SetValue(SettingData, _pen);
                    }
					else
					{
						System.Windows.MessageBox.Show(val.ToString());
					}
					}
					catch (Exception)
					{
					}
				}

				//MouseEffect replaced three options, any of them on keeps the effect on
				foreach (string old in new[] { "MouseEffectMove", "MouseEffectLeftDown", "MouseEffectRightDown" })
				{
					try
					{
						Reg.Read(old, out bool on);
						if (on) SettingData.MouseEffect = true;
					}
					catch (Exception)
					{
					}
				}

				Reg.Read(nameof(CurrentPen), out CurrentPen);
				if (CurrentPen < 1 || CurrentPen > 3) CurrentPen = 1;
			}
			catch (Exception)
			{
				//no registry key: a new user, the defaults stay
				CurrentPen = 1;
			}
		}

		public static event EventHandler SettingChanged;
	}
}
