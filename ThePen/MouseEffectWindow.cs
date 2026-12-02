using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ThePen
{
	/// <summary>
	/// Circles around the mouse pointer (move, left button, right button), shown in a small window
	/// of its own that follows the pointer.
	///
	/// They were drawn in a layer of the canvas window before. The mouse hook gives physical pixels
	/// and the canvas uses scaled units (DIP), so the circles were off the pointer whenever the
	/// display scale was not 100%, and they were missing on the displays the canvas does not cover.
	/// This window is moved with the physical position itself, on every display.
	/// It never takes the mouse or the focus.
	/// </summary>
	internal sealed class MouseEffectWindow : Window
	{
		private const double Size = 100;

		private readonly Ellipse move;
		private readonly Ellipse leftDown;
		private readonly Ellipse rightDown;

		public MouseEffectWindow()
		{
			WindowStyle = WindowStyle.None;
			AllowsTransparency = true;
			Background = Brushes.Transparent;
			ResizeMode = ResizeMode.NoResize;
			Topmost = true;
			ShowInTaskbar = false;
			ShowActivated = false;
			Focusable = false;
			IsHitTestVisible = false;
			Width = Size;
			Height = Size;
			Title = "ThePen Mouse Effect";

			move = Circle("#80FF0000");
			leftDown = Circle("#8000FF00");
			rightDown = Circle("#800000FF");

			var grid = new Grid { IsHitTestVisible = false };
			grid.Children.Add(move);
			grid.Children.Add(leftDown);
			grid.Children.Add(rightDown);
			Content = grid;

			SourceInitialized += (s, e) => MakeClickThrough();
		}

		private static Ellipse Circle(string color) => new()
		{
			Width = 30,
			Height = 30,
			StrokeThickness = 8,
			Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)),
			Fill = Brushes.Transparent,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Visibility = Visibility.Collapsed,
			IsHitTestVisible = false,
		};

		[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
		private static extern IntPtr GetWindowLongPtr(IntPtr hwnd, int index);

		[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
		private static extern IntPtr SetWindowLongPtr(IntPtr hwnd, int index, IntPtr value);

		private const int GWL_EXSTYLE = -20;
		private const long WS_EX_TRANSPARENT = 0x20, WS_EX_TOOLWINDOW = 0x80, WS_EX_NOACTIVATE = 0x08000000;

		//the mouse goes through it, it is not in Alt+Tab and never becomes the active window
		private void MakeClickThrough()
		{
			IntPtr hwnd = new WindowInteropHelper(this).Handle;
			long style = GetWindowLongPtr(hwnd, GWL_EXSTYLE).ToInt64();
			SetWindowLongPtr(hwnd, GWL_EXSTYLE, new IntPtr(style | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE));
		}

		/// <summary>Puts the circles on the pointer, <paramref name="x"/>, <paramref name="y"/> in physical pixels.</summary>
		public void MoveTo(int x, int y)
		{
			Monitors.CenterOn(new WindowInteropHelper(this).Handle, x, y);
		}

		/// <summary>Which circle is shown. The window is hidden when there is none.</summary>
		public void SetState(bool moveOn, bool leftOn, bool rightOn)
		{
			//a pressed button replaces the move circle
			move.Visibility = moveOn && !leftOn && !rightOn ? Visibility.Visible : Visibility.Collapsed;
			leftDown.Visibility = leftOn ? Visibility.Visible : Visibility.Collapsed;
			rightDown.Visibility = rightOn ? Visibility.Visible : Visibility.Collapsed;

			bool any = moveOn || leftOn || rightOn;
			if (any && !IsVisible) Show();
			else if (!any && IsVisible) Hide();
		}
	}
}
