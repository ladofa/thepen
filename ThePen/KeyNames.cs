using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace ThePen
{
	/// <summary>
	/// Names of the keys shown in the one key shortcut combo boxes.
	/// The names of the Key enum (D1, Oem3, Prior, ...) do not tell which key it is,
	/// so the text printed on the key is shown instead.
	/// </summary>
	internal static class KeyNames
	{
		public sealed class Item
		{
			public Key Key { get; init; }
			public string Name { get; init; }
			public override string ToString() => Name;
		}

		private static readonly Dictionary<Key, string> names = new()
		{
			[Key.None] = "None",

			[Key.OemTilde] = "` ~",
			[Key.OemMinus] = "- _",
			[Key.OemPlus] = "= +",
			[Key.OemOpenBrackets] = "[ {",
			[Key.OemCloseBrackets] = "] }",
			[Key.OemPipe] = "\\ |",
			[Key.OemSemicolon] = "; :",
			[Key.OemQuotes] = "' \"",
			[Key.OemComma] = ", <",
			[Key.OemPeriod] = ". >",
			[Key.OemQuestion] = "/ ?",
			[Key.OemBackslash] = "\\ | (102)",

			[Key.Space] = "Space",
			[Key.Return] = "Enter",
			[Key.Tab] = "Tab",
			[Key.Back] = "Backspace",
			[Key.Escape] = "Esc",
			[Key.Insert] = "Insert",
			[Key.Delete] = "Delete",
			[Key.Home] = "Home",
			[Key.End] = "End",
			[Key.Prior] = "PageUp",
			[Key.Next] = "PageDown",
			[Key.Left] = "← Left",
			[Key.Up] = "↑ Up",
			[Key.Right] = "→ Right",
			[Key.Down] = "↓ Down",

			[Key.LeftShift] = "Left Shift",
			[Key.RightShift] = "Right Shift",
			[Key.LeftCtrl] = "Left Ctrl",
			[Key.RightCtrl] = "Right Ctrl",
			[Key.LeftAlt] = "Left Alt",
			[Key.RightAlt] = "Right Alt",
			[Key.LWin] = "Left Win",
			[Key.RWin] = "Right Win",
			[Key.Apps] = "Menu",
			[Key.Capital] = "CapsLock",
			[Key.NumLock] = "NumLock",
			[Key.Scroll] = "ScrollLock",
			[Key.Snapshot] = "PrintScreen",
			[Key.Pause] = "Pause",

			[Key.Multiply] = "NumPad *",
			[Key.Add] = "NumPad +",
			[Key.Subtract] = "NumPad -",
			[Key.Decimal] = "NumPad .",
			[Key.Divide] = "NumPad /",

			[Key.HangulMode] = "Hangul",
			[Key.HanjaMode] = "Hanja",
		};

		/// <summary>Text for the key. Keys without a better name keep the enum name.</summary>
		public static string Get(Key key)
		{
			if (names.TryGetValue(key, out string name))
			{
				return Lang.T(name);
			}

			if (key >= Key.D0 && key <= Key.D9)
			{
				return ((int)(key - Key.D0)).ToString();
			}

			if (key >= Key.NumPad0 && key <= Key.NumPad9)
			{
				return "NumPad " + (int)(key - Key.NumPad0);
			}

			return key.ToString();
		}

		/// <summary>
		/// Every key once, the often used ones first:
		/// letters, digits, symbols, editing keys, modifiers, F keys, num pad, then the rest.
		/// </summary>
		public static List<Item> All { get; } = Build();

		private static List<Item> Build()
		{
			List<Item> items = new();
			HashSet<Key> added = new();

			void add(Key key)
			{
				//the enum has several names for one value (Return = Enter, Prior = PageUp, ...)
				if (added.Add(key))
				{
					items.Add(new Item { Key = key, Name = Get(key) });
				}
			}

			void addRange(Key first, Key last)
			{
				for (Key key = first; key <= last; key++)
				{
					add(key);
				}
			}

			add(Key.None);
			addRange(Key.A, Key.Z);
			addRange(Key.D0, Key.D9);

			foreach (Key key in new[] {
				Key.OemTilde, Key.OemMinus, Key.OemPlus, Key.OemOpenBrackets, Key.OemCloseBrackets,
				Key.OemPipe, Key.OemSemicolon, Key.OemQuotes, Key.OemComma, Key.OemPeriod,
				Key.OemQuestion, Key.OemBackslash,

				Key.Space, Key.Return, Key.Tab, Key.Back, Key.Escape,
				Key.Insert, Key.Delete, Key.Home, Key.End, Key.Prior, Key.Next,
				Key.Left, Key.Up, Key.Right, Key.Down,

				Key.LeftShift, Key.RightShift, Key.LeftCtrl, Key.RightCtrl,
				Key.LeftAlt, Key.RightAlt, Key.LWin, Key.RWin, Key.Apps,
				Key.Capital, Key.NumLock, Key.Scroll, Key.Snapshot, Key.Pause,
				Key.HangulMode, Key.HanjaMode })
			{
				add(key);
			}

			addRange(Key.F1, Key.F24);
			addRange(Key.NumPad0, Key.NumPad9);
			foreach (Key key in new[] { Key.Multiply, Key.Add, Key.Subtract, Key.Decimal, Key.Divide })
			{
				add(key);
			}

			//the rest, so a value saved by an older version can still be shown
			foreach (Key key in Enum.GetValues(typeof(Key)))
			{
				add(key);
			}

			return items;
		}
	}
}
