using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace ThePen
{
	/// <summary>
	/// List of the displays attached to this system.
	/// </summary>
	class Monitors
	{
		/// <param name="rate">dpi scale of the primary display. Non-primary displays are divided by it.</param>
		internal static List<Screen> GetScreens(double rate = 1)
		{
			List<Screen> screens = new();

			foreach (var display in System.Windows.Forms.Screen.AllScreens)
			{
				var bounds = display.Bounds;
				var screen = new Screen(display.Primary, bounds.X, bounds.Y, bounds.Width, bounds.Height);

				if (!screen.IsPrimary)
				{
					screen.ApplyRate(rate);
				}

				screens.Add(screen);
			}

			return screens;
		}

		internal sealed class Screen
		{
			internal Screen(bool primary, int x, int y, int w, int h)
			{
				IsPrimary = primary;
				TopX = x;
				TopY = y;
				Width = w;
				Height = h;
			}

			internal bool IsPrimary { get; private set; }

			//left-top corner
			internal int TopX { get; private set; }
			internal int TopY { get; private set; }

			internal int Width { get; private set; }
			internal int Height { get; private set; }

			internal void ApplyRate(double rate)
			{
				TopX = (int)(TopX / rate);
				TopY = (int)(TopY / rate);
				Width = (int)(Width / rate);
				Height = (int)(Height / rate);
			}
		}

		#region physical pixels

		// ThePen is "system DPI aware": Windows hands it scaled coordinates, and WPF converts them
		// again with the dpi of the window. Mixing the two put the canvas on the wrong place and size
		// when a display is scaled (e.g. 150%). The canvas is therefore placed in physical pixels,
		// asked and set with a per monitor aware thread.

		[StructLayout(LayoutKind.Sequential)]
		private struct RECT { public int Left, Top, Right, Bottom; }

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct MONITORINFOEX
		{
			public int cbSize;
			public RECT rcMonitor;
			public RECT rcWork;
			public uint dwFlags;
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string szDevice;
		}

		private delegate bool MonitorEnumProc(IntPtr monitor, IntPtr hdc, IntPtr rect, IntPtr data);

		[DllImport("user32.dll")]
		private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr clip, MonitorEnumProc proc, IntPtr data);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern bool GetMonitorInfo(IntPtr monitor, ref MONITORINFOEX info);

		[DllImport("user32.dll")]
		private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);

		[DllImport("user32.dll")]
		private static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

		private static readonly IntPtr PerMonitorAwareV2 = new IntPtr(-4);
		private const uint SWP_NOZORDER = 0x0004;
		private const uint SWP_NOACTIVATE = 0x0010;

		private static T PerMonitor<T>(Func<T> action)
		{
			IntPtr old = SetThreadDpiAwarenessContext(PerMonitorAwareV2);
			try
			{
				return action();
			}
			finally
			{
				if (old != IntPtr.Zero) SetThreadDpiAwarenessContext(old);
			}
		}

		/// <summary>number of \\.\DISPLAY2 is 2, the number Windows shows in the display settings</summary>
		private static int DisplayNumber(string device)
		{
			string digits = new string(device.Reverse().TakeWhile(char.IsDigit).Reverse().ToArray());
			return int.TryParse(digits, out int n) ? n : int.MaxValue;
		}

		/// <summary>
		/// Bounds of the displays in physical pixels, in the order of the Windows display numbers.
		/// The order of the system list can change between runs, the display numbers do not.
		/// </summary>
		internal static List<Int32Rect> GetPhysicalBounds()
		{
			return PerMonitor(() =>
			{
				var found = new List<(int number, Int32Rect bounds)>();
				EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (monitor, hdc, rect, data) =>
				{
					var info = new MONITORINFOEX { cbSize = Marshal.SizeOf<MONITORINFOEX>() };
					if (GetMonitorInfo(monitor, ref info))
					{
						var r = info.rcMonitor;
						found.Add((DisplayNumber(info.szDevice), new Int32Rect(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top)));
					}
					return true;
				}, IntPtr.Zero);

				return found.OrderBy(f => f.number).Select(f => f.bounds).ToList();
			});
		}

		[DllImport("user32.dll")]
		private static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);

		private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
		private const uint SWP_NOSIZE = 0x0001;

		/// <summary>
		/// Puts the center of the window on a point given in physical pixels (e.g. the cursor from
		/// the mouse hook) and keeps it on top. The size is the one Windows shows on that display.
		/// </summary>
		internal static void CenterOn(IntPtr hwnd, int x, int y)
		{
			if (hwnd == IntPtr.Zero) return;

			PerMonitor(() =>
			{
				if (!GetWindowRect(hwnd, out RECT r)) return false;
				int w = r.Right - r.Left;
				int h = r.Bottom - r.Top;
				return SetWindowPos(hwnd, HWND_TOPMOST, x - w / 2, y - h / 2, 0, 0, SWP_NOSIZE | SWP_NOACTIVATE);
			});
		}

		/// <summary>Moves and sizes the window in physical pixels.</summary>
		internal static void Place(Window window, Int32Rect bounds)
		{
			IntPtr hwnd = new WindowInteropHelper(window).Handle;
			if (hwnd == IntPtr.Zero) return;

			PerMonitor(() => SetWindowPos(hwnd, IntPtr.Zero, bounds.X, bounds.Y, bounds.Width, bounds.Height,
				SWP_NOZORDER | SWP_NOACTIVATE));
		}

		#endregion
	}
}
