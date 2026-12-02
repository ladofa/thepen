using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace ThePen
{
	/// <summary>
	/// Translated user interface. The XAML files keep the English text; Apply() replaces every
	/// text that has an entry in Lang\{code}.json of the Windows display language.
	/// The key is the English text without the spaces around it.
	/// </summary>
	internal static class Lang
	{
		[DllImport("kernel32.dll")]
		private static extern ushort GetUserDefaultUILanguage();

		/// <summary>Languages with a Lang\{code}.json and a Prompts\overlay.{code}.md. English needs no json.</summary>
		public static readonly string[] Supported =
		{
			"en", "ko", "ja", "zh-Hans", "zh-Hant", "es", "fr", "de", "it", "pt", "ru",
			"uk", "pl", "nl", "sv", "tr", "ar", "hi", "id", "vi", "th",
		};

		/// <summary>Code of the language in use, one of <see cref="Supported"/>.</summary>
		public static readonly string Code = DetectCode();

		private static string DetectCode()
		{
			//THEPEN_LANG=ja forces a language, for checking the translations
			string forced = Environment.GetEnvironmentVariable("THEPEN_LANG");
			if (!string.IsNullOrEmpty(forced) && Array.IndexOf(Supported, forced) >= 0)
			{
				return forced;
			}

			CultureInfo culture;
			try
			{
				culture = new CultureInfo(GetUserDefaultUILanguage());
			}
			catch
			{
				culture = CultureInfo.CurrentUICulture;
			}

			string code = culture.TwoLetterISOLanguageName;
			if (code == "zh")
			{
				string name = culture.Name;
				bool traditional = name.Contains("Hant") || name.EndsWith("TW") || name.EndsWith("HK") || name.EndsWith("MO");
				return traditional ? "zh-Hant" : "zh-Hans";
			}

			return Array.IndexOf(Supported, code) >= 0 ? code : "en";
		}

		/// <summary>Reads a text file embedded in the program, null when it is not there.</summary>
		public static string ReadResource(string name)
		{
			using var stream = typeof(Lang).Assembly.GetManifestResourceStream(name);
			if (stream == null) return null;
			using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);
			return reader.ReadToEnd();
		}

		//English text -> text of the language in use, null for English
		private static readonly Dictionary<string, string> table = LoadTable();

		private static Dictionary<string, string> LoadTable()
		{
			if (Code == "en") return null;
			try
			{
				string json = ReadResource($"ThePen.Lang.{Code}.json");
				return json == null ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(json);
			}
			catch (Exception)
			{
				//a broken translation must not stop the program, English is shown instead
				return null;
			}
		}

		/// <summary>Returns the text in the language in use when a translation exists.</summary>
		public static string T(string text)
		{
			if (table == null || string.IsNullOrEmpty(text))
			{
				return text;
			}

			string key = text.Trim();
			if (!table.TryGetValue(key, out string translated) || string.IsNullOrEmpty(translated))
			{
				return text;
			}

			// keep the spaces around the text, the layouts rely on them
			int start = text.IndexOf(key, StringComparison.Ordinal);
			return text.Substring(0, start) + translated + text.Substring(start + key.Length);
		}

		/// <summary>Translates every text below the element. Call it after InitializeComponent().</summary>
		public static void Apply(object element)
		{
			if (table == null || element is not DependencyObject node)
			{
				return;
			}

			if (node is Window window)
			{
				window.Title = T(window.Title);
			}

			if (node is TextBlock textBlock)
			{
				textBlock.Text = T(textBlock.Text);
			}
			else if (node is ContentControl control && control.Content is string content)
			{
				control.Content = T(content);
			}

			if (node is FrameworkElement fe)
			{
				if (fe.ToolTip is string tip)
				{
					fe.ToolTip = T(tip);
				}
				else
				{
					Apply(fe.ToolTip);
				}
			}

			foreach (object child in LogicalTreeHelper.GetChildren(node))
			{
				Apply(child);
			}
		}
	}
}
