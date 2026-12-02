using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection;


namespace ThePen
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		List<Window1> canvasWindows = new();

		public MainWindow()
		{
            InitializeComponent();
            Lang.Apply(this);

			HideAllPopup();

			Global.SettingChanged += Global_SettingChanged;

			tray = new TrayIcon(this);
		}

		TrayIcon tray;

		#region tool bar, tray

		/// <summary>Shows the tool bar again (tray icon, second start of the program).</summary>
		public void ShowToolBar()
		{
			Show();
			if (WindowState == WindowState.Minimized)
			{
				WindowState = WindowState.Normal;
			}

			//the display it was on may be gone
			var screen = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop,
				SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
			if (!screen.IntersectsWith(new Rect(Left, Top, 40, 40)))
			{
				Left = SystemParameters.WorkArea.Left + 100;
				Top = SystemParameters.WorkArea.Top + 100;
			}

			//the hat must be visible, not only the folded state
			MainButtonsStackPanel.Visibility = Visibility.Visible;
			Activate();
			tray?.Update();
		}

		/// <summary>Hides the tool bar. Shortcuts keep working, the tray icon shows it again.</summary>
		public void HideToolBar()
		{
			HideAllPopup();
			Hide();
			tray?.Update();
		}

		public bool IsToolBarShown => IsVisible;

		public void ToggleToolBar()
		{
			if (IsVisible) HideToolBar();
			else ShowToolBar();
		}

		Setting openSetting;

		public void OpenSettings()
		{
			HideAllPopup();
			if (openSetting != null)
			{
				openSetting.Activate();
				return;
			}

			openSetting = new Setting();
			//a hidden tool bar cannot own the window
			if (IsVisible)
			{
				openSetting.Owner = this;
			}
			else
			{
				openSetting.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			}
			openSetting.Value = Global.SettingData;
			try
			{
				openSetting.ShowDialog();
			}
			finally
			{
				openSetting = null;
			}
		}

		public void ShowAbout()
		{
			HideAllPopup();
			string info =
				"ThePen " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString(3) + "\n" +
				"Copyright (c) 2021-2026 ladofa\n" +
				"https://github.com/ladofa/thepen\n\n" +
				Lang.T("Free to use for any purpose, including at work and in paid lectures.") + "\n" +
				Lang.T("Selling it or including it in a paid product is not allowed.") + "\n" +
				"PolyForm Noncommercial License 1.0.0\n" +
				"https://polyformproject.org/licenses/noncommercial/1.0.0\n\n" +
				"Includes PixiEditor.ColorPicker (MIT License)\n" +
				"Copyright (c) PixiEditor Organization\n" +
				"Includes Microsoft.Web.WebView2 (BSD License)\n" +
				"Copyright (c) Microsoft Corporation";
			MessageBox.Show(info);
		}

		#endregion

		private void Global_SettingChanged(object sender, EventArgs e)
		{
			ShowInTaskbar = !Global.SettingData.HideFromTaskbar;

			setScreen();
			Hook();

			(ColorButton1.Image as Rectangle).Fill = new SolidColorBrush(Global.SettingData.Palette1);
			(ColorButton2.Image as Rectangle).Fill = new SolidColorBrush(Global.SettingData.Palette2);
			(ColorButton3.Image as Rectangle).Fill = new SolidColorBrush(Global.SettingData.Palette3);
			(ColorButton4.Image as Rectangle).Fill = new SolidColorBrush(Global.SettingData.Palette4);
			(ColorButton5.Image as Rectangle).Fill = new SolidColorBrush(Global.SettingData.Palette5);
			(ColorButton6.Image as Rectangle).Fill = new SolidColorBrush(Global.SettingData.Palette6);

			(DrawButton1.Image as PenRepresenter).Value = Global.SettingData.Pen1;
			(DrawButton2.Image as PenRepresenter).Value = Global.SettingData.Pen2;
			(DrawButton3.Image as PenRepresenter).Value = Global.SettingData.Pen3;

			canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Normal);
			canvasWindows.ForEach(w => w.ChangeMainPen(Global.CurrentPen));
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			Global.LoadSettings();
		}

		List<Monitors.Screen> screens;

		/// <summary>
		/// check multi display
		/// </summary>
		void setScreen()
		{
			//clear existing
			Owner = null;
			canvasWindows.ForEach(w => w.Close());
			canvasWindows.Clear();

			PresentationSource source = PresentationSource.FromVisual(this);

			//for the popups of the tool bar
			screens = Monitors.GetScreens(source.CompositionTarget.TransformToDevice.M11);

			//the drawing displays, in physical pixels. DisplayN is the Windows display number N.
			var displays = Monitors.GetPhysicalBounds();
			bool[] chosen = { Global.SettingData.Display1, Global.SettingData.Display2, Global.SettingData.Display3, Global.SettingData.Display4 };
			var drawing = displays.Where((bounds, i) => i < chosen.Length && chosen[i]).ToList();

			if (drawing.Count > 0)
			{
				int left = drawing.Min(b => b.X);
				int top = drawing.Min(b => b.Y);
				int right = drawing.Max(b => b.X + b.Width);
				int bottom = drawing.Max(b => b.Y + b.Height);

				var win = new Window1();
				win.Show();
				this.Owner = win;
				canvasWindows.Add(win);

				//1 pixel shorter, a window as large as the display is taken as a full screen program
				var bounds = new Int32Rect(left, top, right - left, bottom - top - 1);
				Monitors.Place(win, bounds);
				win.FillWindow(bounds);

				win.MainPenChanged += Win_MainPenChanged;
				win.DrawingModeChanged += Win_DrawingModeChanged;
				win.ColorChanged += Win_ColorChanged;
				win.OverlayChanged += Win_OverlayChanged;
				win.ToolChanged += Win_ToolChanged;
			}

			UpdateOverlayButtons();
		}

		private void Win_OverlayChanged(object sender, EventArgs e)
		{
			UpdateOverlayButtons();
		}

		/// <summary>Marks the overlays that are on in the overlay menu.</summary>
		private void UpdateOverlayButtons()
		{
			var win = canvasWindows.FirstOrDefault();
			OverlayButton1.Checked = win?.IsOverlayOn(1) ?? false;
			OverlayButton2.Checked = win?.IsOverlayOn(2) ?? false;
			OverlayButton3.Checked = win?.IsOverlayOn(3) ?? false;
			OverlayButton4.Checked = win?.IsOverlayOn(4) ?? false;
		}

		private void Win_MainPenChanged(object sender, int num)
		{
			DrawButton1.Checked = false;
			DrawButton2.Checked = false;
			DrawButton3.Checked = false;

			if (num == 1)
			{
				DrawButton1.Checked = true;
				(ColorButton.Image as Rectangle).Fill = new SolidColorBrush(Global.SettingData.Pen1.Color);
			}
			else if (num == 2)
			{
				DrawButton2.Checked = true;
				(ColorButton.Image as Rectangle).Fill = new SolidColorBrush(Global.SettingData.Pen2.Color);
			}
			else
			{
				DrawButton3.Checked = true;
				(ColorButton.Image as Rectangle).Fill = new SolidColorBrush(Global.SettingData.Pen3.Color);
			}
		}

		private void Win_ColorChanged(object sender, Color color)
		{
			(ColorButton.Image as Rectangle).Fill = new SolidColorBrush(color);
		}

		private void Win_DrawingModeChanged(object sender, EventArgs e)
		{
			Window1 w = (Window1)sender;
			if (w.DrawingMode == Window1.DrawingModes.Normal)
			{
				SelectButton.Checked = true;
				DrawButton.Checked = false;
				EraseButon.Checked = false;
			}
			else if (w.DrawingMode == Window1.DrawingModes.Draw)
			{
				SelectButton.Checked = false;
				DrawButton.Checked = true;
				EraseButon.Checked = false;
			}
			else
			{
				SelectButton.Checked = false;
				DrawButton.Checked = false;
				EraseButon.Checked = true;
			}
		}

		public void Hook()
		{
			SettingData data = Global.SettingData;
			Hotkey.Unhook();
			List<(uint, uint, Action)> hotkeys = new();

			void setHotkey((uint, uint) key, Action action)
			{
				if (key.Item2 == 0) return;
				hotkeys.Add((key.Item1, key.Item2, action));
			}

			setHotkey(data.HotClear, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ClearAll());
			}));

			setHotkey(data.HotUndo, new Action(() =>
			{
				canvasWindows.ForEach(w => w.Undo(null, null));
			}));

			setHotkey(data.HotColor1, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ChangeColor(0));
			}));

			setHotkey(data.HotColor2, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ChangeColor(1));
			}));

			setHotkey(data.HotColor3, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ChangeColor(2));
			}));

			setHotkey(data.HotColor4, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ChangeColor(3));
			}));

			setHotkey(data.HotColor5, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ChangeColor(4));
			}));

			setHotkey(data.HotColor6, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ChangeColor(5));
			}));

            setHotkey(data.HotSwapPalette, new Action(() =>
            {
                canvasWindows.ForEach(w => w.SwapPalette());
            }));

            setHotkey(data.HotErase, new Action(() =>
			{
				canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Erase);
			}));

			setHotkey(data.HotOverlay1, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ToggleOverlay1());
			}));

			setHotkey(data.HotOverlay2, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ToggleOverlay2());
			}));

			setHotkey(data.HotOverlay3, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ToggleOverlay3());
			}));

			setHotkey(data.HotOverlay4, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ToggleOverlay4());
			}));

			setHotkey(data.HotPen1, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ChangeMainPen(1));
				canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Draw);
			}));

			setHotkey(data.HotPen2, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ChangeMainPen(2));
				canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Draw);
			}));

			setHotkey(data.HotPen3, new Action(() =>
			{
				canvasWindows.ForEach(w => w.ChangeMainPen(3));
				canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Draw);
			}));

			setHotkey(data.HotNormal, new Action(() =>
			{
				canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Normal);
			}));

            setHotkey(data.HotClearNormal, new Action(() =>
            {
                canvasWindows.ForEach(w => w.ClearNormal());
            }));

            setHotkey(data.HotBoard1, new Action(() =>
            {
                canvasWindows.ForEach(w => w.ToggleCurrentBoard(0));
            }));

            setHotkey(data.HotBoard2, new Action(() =>
            {
                canvasWindows.ForEach(w => w.ToggleCurrentBoard(1));
            }));

            setHotkey(data.HotBoard3, new Action(() =>
            {
                canvasWindows.ForEach(w => w.ToggleCurrentBoard(2));
            }));



            Hotkey.Hook(this, hotkeys);
		}


		#region titlebar move

		bool titleBarMoved = false;
		private void Hat_PreviewMouseMove(object sender, MouseEventArgs e)
		{
			//dragging the hat moves the tool window
			if (e.LeftButton != MouseButtonState.Pressed) return;

			DragMove();
			titleBarMoved = true;
		}

		#endregion

		private void Window_Closed(object sender, EventArgs e)
		{
			//the icon would stay in the tray until the mouse passes over it
			tray?.Dispose();
			tray = null;

			//the tool bar is owned by the canvas: when the canvas closes first (Alt+F4 while drawing)
			//it closes the tool bar, and the canvas must not be closed a second time
			canvasWindows.Where(w => !w.IsClosing).ToList().ForEach(w => w.Close());
		}


		#region undo/redo
		private void Undo(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.Undo(sender, e));
		}

		private void Redo(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.Redo(sender, e));
		}

		#endregion



		#region main button click
		private void SelectButton_Click(object sender, RoutedEventArgs e)
		{
			HideAllPopup();
			canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Normal);
		}

		private void DrawButton_Click(object sender, RoutedEventArgs e)
		{
			HideAllPopup();
			canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Draw);
			ShowPopup(DrawButton, DrawPopup);
		}

		private void EraseButon_Click(object sender, RoutedEventArgs e)
		{
			HideAllPopup();
			canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Erase);
		}

		private void ClearButton_Click(object sender, RoutedEventArgs e)
		{
			HideAllPopup();
			canvasWindows.ForEach(w => w.ClearAll());
		}

		private void OverlayButton_Click(object sender, RoutedEventArgs e)
		{
			HideAllPopup();
			ShowPopup(OverlayButton, OverlayPopup);
		}

		private void ShapeButton_Click(object sender, RoutedEventArgs e)
		{
			HideAllPopup();
			ShowPopup(ShapeButton, ShapePopup);
		}

		private void StampButton_Click(object sender, RoutedEventArgs e)
		{
			HideAllPopup();
			ShowPopup(StampButton, StampPopup);
		}

		private void ColorButton_Click(object sender, RoutedEventArgs e)
		{
			HideAllPopup();
			ShowPopup(ColorButton, ColorPopup);
		}


		#endregion

		#region Hat
		public Orientation Orientation
		{
			get
			{
				return MainStackPanel.Orientation;
			}

			set
			{
				MainStackPanel.Orientation = value;
				MainButtonsStackPanel.Orientation = value;
				DrawPopup.Orientation = value;
				OverlayPopup.Orientation = value;
				ColorPopup.Orientation = value;
			}
		}
		private void Hat_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			titleBarMoved = false;
		}

		private void Hat_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			//it must be here
			if (titleBarMoved)
			{
				return;
			}

			HideAllPopup();

			ShowPopup(Hat, HatPopup);
	
		}

		private void Hat_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
		{
			titleBarMoved = false;
		}

		private void Hat_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
		{
			//it must be here
			if (titleBarMoved)
			{
				return;
			}

			HideAllPopup();

			//change orientation
			if (MainButtonsStackPanel.Visibility == Visibility.Collapsed)
			{
				MainButtonsStackPanel.Visibility = Visibility.Visible;
				Orientation = Orientation.Horizontal;
			}
			else if (Orientation == Orientation.Horizontal)
			{
				Orientation = Orientation.Vertical;
			}
			else// if (Orientation == Orientation.Vertical)
			{
				MainButtonsStackPanel.Visibility = Visibility.Collapsed;
			}

			HideAllPopup();
		}

		#endregion



		#region popup

		void HideAllPopup()
		{
			DrawPopup.Visibility = Visibility.Hidden;
			OverlayPopup.Visibility = Visibility.Hidden;
			ColorPopup.Visibility = Visibility.Hidden;
			HatPopup.Visibility = Visibility.Hidden;
			ShapePopup.Visibility = Visibility.Hidden;
			StampPopup.Visibility = Visibility.Hidden;
		}

		Thickness getMarginInScreen(UIElement element)
		{
			var posHat = element.TranslatePoint(new Point(0, 0), this);
			posHat.X += Application.Current.MainWindow.Left;
			posHat.Y += Application.Current.MainWindow.Top;
			int currentScreen = 0;

			for (int i = 1; i < screens.Count; i++)
			{
				var screen = screens[i];

				if (screen.TopX <= posHat.X && posHat.X < screen.TopX + screen.Width &&
					screen.TopY <= posHat.Y && posHat.Y < screen.TopY + screen.Height)
				{
					currentScreen = i;
				}
			}

			var scr = screens[currentScreen];
			posHat.X -= scr.TopX;
			posHat.Y -= scr.TopY;

			return new Thickness(posHat.X, posHat.Y, scr.Width - posHat.X, scr.Height - posHat.Y);
		}

		void ShowPopup(FrameworkElement button, StackPanel popup)
		{
			var buttonWidth = button.ActualWidth;
			var buttonHeight = button.ActualHeight;

			var popupWidth = popup.ActualWidth;
			var popupHeight = popup.ActualHeight;



			var pad = getMarginInScreen(button);

			//left-top corner of popup window
			var pos = button.TranslatePoint(new Point(0, 0), MainGrid);

			//to left
			if (pad.Right - popupWidth - buttonWidth < 0)
			{
				pos.X -= popupWidth;
			}
			//to right
			else
			{
				if (Orientation == Orientation.Vertical)
				{
					pos.X += buttonWidth;
				}
			}

			//to top
			if (pad.Bottom - popupHeight - buttonHeight < 0)
			{
				pos.Y -= popupHeight;
			}
			//to bottom
			else
			{
				if (Orientation == Orientation.Horizontal)
				{
					pos.Y += buttonHeight;
				}
			}

			popup.Margin = new Thickness(pos.X, pos.Y, 0, 0);
			popup.Visibility = Visibility.Visible;
		}


		private void Window_LostFocus(object sender, RoutedEventArgs e)
		{
			HideAllPopup();
		}

		private void Window_MouseLeave(object sender, MouseEventArgs e)
		{
			HideAllPopup();
		}

		#endregion

		private void ColorButton1_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ChangeColor(0));
			HideAllPopup();
		}

		private void ColorButton2_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ChangeColor(1));
			HideAllPopup();
		}

		private void ColorButton3_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ChangeColor(2));
			HideAllPopup();
		}

		private void ColorButton4_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ChangeColor(3));
			HideAllPopup();
		}

		private void ColorButton5_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ChangeColor(4));
			HideAllPopup();
		}

		private void ColorButton6_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ChangeColor(5));
			HideAllPopup();
		}

		private void DrawButton1_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ChangeMainPen(1));
			canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Draw);
			Global.CurrentPen = 1;
			HideAllPopup();
		}

		private void DrawButton2_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ChangeMainPen(2));
			canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Draw);
			Global.CurrentPen = 2;
			HideAllPopup();
		}

		private void DrawButton3_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ChangeMainPen(3));
			canvasWindows.ForEach(w => w.DrawingMode = Window1.DrawingModes.Draw);
			Global.CurrentPen = 3;
			HideAllPopup();
		}

		private void OverlayButton1_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ToggleOverlay1());
			HideAllPopup();
		}
		
		private void OverlayButton2_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ToggleOverlay2());
			HideAllPopup();
		}

		private void OverlayButton3_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ToggleOverlay3());
			HideAllPopup();
		}

		private void OverlayButton4_Click(object sender, RoutedEventArgs e)
		{
			canvasWindows.ForEach(w => w.ToggleOverlay4());
			HideAllPopup();
		}

		private void HatSettingButton_Click(object sender, RoutedEventArgs e)
		{
			OpenSettings();
		}

		private void HatInfoButton_Click(object sender, RoutedEventArgs e)
		{
			ShowAbout();
		}

		private void HatHideButton_Click(object sender, RoutedEventArgs e)
		{
			HideToolBar();
		}

		private void HatExitButton_Click(object sender, RoutedEventArgs e)
		{
			HideAllPopup();
			Close();
		}

		#region shapes and stamps of the tool bar

		// A tool chosen here stays until a pen, the eraser, the normal mode or another tool is chosen
		// (the one key shortcuts work only while the key is held).

		private void UseShape(int kind)
		{
			HideAllPopup();
			canvasWindows.ForEach(w => w.UseShape(kind));
		}

		private void UseStamp(int kind)
		{
			HideAllPopup();
			canvasWindows.ForEach(w => w.UseStamp(kind));
		}

		private void ShapeLine1Button_Click(object sender, RoutedEventArgs e) => UseShape(0);
		private void ShapeLine2Button_Click(object sender, RoutedEventArgs e) => UseShape(1);
		private void ShapeEllipseButton_Click(object sender, RoutedEventArgs e) => UseShape(2);
		private void ShapeRectangleButton_Click(object sender, RoutedEventArgs e) => UseShape(3);
		private void ShapeGridButton_Click(object sender, RoutedEventArgs e) => UseShape(4);

		private void StampXButton_Click(object sender, RoutedEventArgs e) => UseStamp(0);
		private void StampOButton_Click(object sender, RoutedEventArgs e) => UseStamp(1);
		private void StampTriButton_Click(object sender, RoutedEventArgs e) => UseStamp(2);
		private void StampRectButton_Click(object sender, RoutedEventArgs e) => UseStamp(3);

		/// <summary>Marks the tool in use on the tool bar and in its menus.</summary>
		private void Win_ToolChanged(object sender, EventArgs e)
		{
			var w = (Window1)sender;
			bool shape = w.Tool == Window1.ToolKinds.Shape;
			bool stamp = w.Tool == Window1.ToolKinds.Stamp;

			ShapeButton.Checked = shape;
			StampButton.Checked = stamp;
			if (shape || stamp)
			{
				DrawButton.Checked = false;
			}
			else if (w.DrawingMode == Window1.DrawingModes.Draw)
			{
				DrawButton.Checked = true;
			}

			var shapeButtons = new[] { ShapeLine1Button, ShapeLine2Button, ShapeEllipseButton, ShapeRectangleButton, ShapeGridButton };
			for (int i = 0; i < shapeButtons.Length; i++) shapeButtons[i].Checked = shape && w.ToolIndex == i;

			var stampButtons = new[] { StampXButton, StampOButton, StampTriButton, StampRectButton };
			for (int i = 0; i < stampButtons.Length; i++) stampButtons[i].Checked = stamp && w.ToolIndex == i;
		}

		#endregion

		public void GetCanvasActivate()
		{
			canvasWindows[0].Activate();
		}
	}
}
