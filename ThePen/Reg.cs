using System.Collections.Generic;

namespace ThePen
{
	/// <summary>
	/// Reads the settings of the versions before 1.1 from HKEY_CURRENT_USER\SOFTWARE\ThePen.
	/// They are moved to settings.json once (see Global.LoadSettings), nothing is written here.
	/// A missing key or value throws, the caller keeps the default then.
	/// </summary>
	public static class Reg
	{
		//null when the old versions never ran for this user
		static readonly Microsoft.Win32.RegistryKey rootKey =
			Microsoft.Win32.Registry.CurrentUser.OpenSubKey("SOFTWARE\\ThePen");

		private static object Get(string key)
		{
			return rootKey?.GetValue(key) ?? throw new KeyNotFoundException(key);
		}

		public static void Read(string key, out bool val)
		{
			val = (int)Get(key) != 0;
		}

		public static void Read(string key, out int val)
		{
			val = (int)Get(key);
		}

		public static void Read(string key, out uint val)
		{
			val = (uint)(int)Get(key);
		}

		//doubles were kept as integers multiplied by 10000
		public static void Read(string key, out double val)
		{
			val = (int)Get(key) / 10000.0;
		}

		public static void Read(string key, out System.Windows.Media.Color color)
		{
			byte[] arr = (byte[])Get(key);
			color = System.Windows.Media.Color.FromArgb(arr[0], arr[1], arr[2], arr[3]);
		}

		public static void Read(string key, out System.Windows.Ink.DrawingAttributes outPen)
		{
			Read(key + "_color", out System.Windows.Media.Color color);
			Read(key + "_width", out double width);
			Read(key + "_height", out double height);
			Read(key + "_fit", out bool fit);
			Read(key + "_ignore", out bool ignore);
			Read(key + "_high", out bool high);
			Read(key + "_angle", out double angle);
			System.Windows.Media.Matrix m = System.Windows.Media.Matrix.Identity;
			m.Rotate(angle);
			outPen = new()
			{
				Color = color,
				Width = width,
				Height = height,
				FitToCurve = fit,
				IgnorePressure = ignore,
				IsHighlighter = high,
				StylusTipTransform = m
			};
		}

		public static void Read(string key, out (uint, uint) value)
		{
			Read(key + "1", out uint v1);
			Read(key + "2", out uint v2);
			value = (v1, v2);
		}

		public static void Read(string key, out System.Windows.Input.Key val)
		{
			Read(key, out uint _val);
			val = (System.Windows.Input.Key)_val;
		}

		public static void Read(string key, out string val)
		{
			val = Get(key) as string ?? throw new KeyNotFoundException(key);
		}
	}
}
