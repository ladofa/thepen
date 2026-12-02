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
using System.Windows.Shapes;
using System.Windows.Interop;

using System.Windows.Ink;

using System.Diagnostics;
using System.Security.Cryptography.Xml;
using System.Windows.Media.Animation;
using System.IO;
using System.Windows.Threading;


namespace ThePen
{
	/// <summary>
	/// Interaction logic for Window1.xaml
	/// </summary>
	public partial class Window1 : Window
	{
		public Window1()
		{
			InitializeComponent();

			//for undo/redo
			undoMain = new UndoReDo(BoardMain);
			undoInst1 = new UndoReDo(BoardInst1);
            undoInst2 = new UndoReDo(BoardInst2);
            


            BoardMain.Strokes.StrokesChanged += undoMain.Strokes_StrokesChanged;
			BoardInst1.Strokes.StrokesChanged += undoInst1.Strokes_StrokesChanged;
            BoardInst2.Strokes.StrokesChanged += undoInst2.Strokes_StrokesChanged;
			

			//for mouse effect
			MouseHook.MouseHookEvent += MouseHook_MouseHookEvent;
			MouseHook.Shaked += MouseHook_Shaked;
			MouseHook.Start();

			AdoptSetting();

			PreviewTouchDown += Window1_PreviewTouchDown;
			PreviewTouchMove += Window1_PreviewTouchMove;
			PreviewTouchUp += Window1_PreviewTouchUp;


			//the overlays that were on last time
			for (int num = 1; num <= 4; num++)
			{
				GetOverlay(num).Visibility = IsOverlaySavedOn(num) ? Visibility.Visible : Visibility.Collapsed;
				ApplyOverlay(num);
			}
		}

		private bool IsOverlaySavedOn(int num) => num switch
		{
			1 => setting.OverlayOn1,
			2 => setting.OverlayOn2,
			3 => setting.OverlayOn3,
			_ => setting.OverlayOn4,
		};

		/// <summary>Keeps the state for the next start, without rebuilding the canvas.</summary>
		private void SaveOverlayOn(int num, bool on)
		{
			switch (num)
			{
				case 1: setting.OverlayOn1 = on; break;
				case 2: setting.OverlayOn2 = on; break;
				case 3: setting.OverlayOn3 = on; break;
				default: setting.OverlayOn4 = on; break;
			}
			Global.SaveSettingsQuietly();
		}


		/// <summary>true once the window is being closed, Close() must not be called again then</summary>
		public bool IsClosing { get; private set; }

		protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
		{
			base.OnClosing(e);
			if (!e.Cancel) IsClosing = true;
		}

		protected override void OnClosed(EventArgs e)
		{
			//this window is recreated whenever settings change,
			//so the static hook events must be released.
			MouseHook.MouseHookEvent -= MouseHook_MouseHookEvent;
			MouseHook.Shaked -= MouseHook_Shaked;

			mouseEffect?.Close();
			mouseEffect = null;

			//the browsers of html overlays must end with this window
			Overlay1.Release();
			Overlay2.Release();
			Overlay3.Release();
			Overlay4.Release();
			base.OnClosed(e);
		}

        #region block touch

        private void Window1_PreviewTouchUp(object sender, TouchEventArgs e)
		{
			e.Handled = setting.BlockTouch;
		}

		private void Window1_PreviewTouchMove(object sender, TouchEventArgs e)
		{
			e.Handled = setting.BlockTouch;
		}

		private void Window1_PreviewTouchDown(object sender, TouchEventArgs e)
		{
			e.Handled = setting.BlockTouch;
		}

		#endregion

		SettingData setting;

		private void AdoptSetting()
		{
			setting = Global.SettingData;

			//mouse effect window, only when one of the effects is used
			if (setting.MouseEffect)
			{
				mouseEffect = new MouseEffectWindow();
			}

			AutoDrawAreaLeft.Width = setting.EdgeWidth;
			AutoDrawAreaRight.Width = setting.EdgeWidth;
			AutoDrawAreaBottom.Height = setting.EdgeWidth;

			MouseEffectErase.Width = setting.EraserSize;
            MouseEffectErase.Height = setting.EraserSize;
			LoadBackground(ImageBackMain, "back1.png");
			LoadBackground(ImageBack1, "back2.png");
			LoadBackground(ImageBack2, "back3.png");

            BoardMain.DefaultDrawingAttributes = setting.Pen1;
			BoardInst1.DefaultDrawingAttributes = setting.Pen2;
            BoardInst2.DefaultDrawingAttributes = setting.Pen3;

			ToggleCurrentBoard(0);
			BoardVisibility = true;
        }

		private static void LoadBackground(Image target, string name)
		{
			string path = Global.FindDataFile(name);
			if (path == null) return;

			try
			{
				var bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.UriSource = new Uri(path, UriKind.Absolute);
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.EndInit();
				target.Source = bitmapImage;
			}
			catch (Exception)
			{
				//a broken image file must not stop the program
			}
		}

		public void SwapPalette()
		{
			Color nuColor;
			if (prevColorIndex == -1)
			{
				nuColor = new Color[] {
					setting.Qen1, setting.Qen2, setting.Qen3 }
				[Global.CurrentPen - 1];


			}
			else
			{
				nuColor = new Color[] {
				setting.Qalette1,
				setting.Qalette2,
				setting.Qalette3,
				setting.Qalette4,
				setting.Qalette5,
				setting.Qalette6
				}[prevColorIndex];

			}

            CurrentBoard.DefaultDrawingAttributes.Color = nuColor;
            ColorChanged?.Invoke(this, nuColor);
            setting.SwapPalette();
        }

		public delegate void MainPenChangedEventHandler(object sender, int num);
		public event MainPenChangedEventHandler MainPenChanged;

		public void ChangeMainPen(int num)
		{
			List<DrawingAttributes> pens = new()
			{
				setting.Pen1,
				setting.Pen2,
				setting.Pen3,
			};

			CurrentBoard.DefaultDrawingAttributes = pens[num - 1].Clone();
			PreviousPen = CurrentBoard.DefaultDrawingAttributes.Clone();
			Global.CurrentPen = num;
			MainPenChanged?.Invoke(this, num);
            prevColorIndex = -1;
        }

		public delegate void ColorChangedEventHandler(object sender, Color color);
		public event ColorChangedEventHandler ColorChanged;

		private int prevColorIndex = -1; //for palette change, -1 means using original pen color
		public void ChangeColor(int colorIndex)
		{
			Color color = new Color[] {
				setting.Palette1,
				setting.Palette2,
				setting.Palette3,
				setting.Palette4,
				setting.Palette5,
				setting.Palette6
			}[colorIndex];
			CurrentBoard.DefaultDrawingAttributes.Color = color;
            ColorChanged?.Invoke(this, color);
            prevColorIndex = colorIndex;
        }

		private DrawingAttributes previousPenMain;
        private DrawingAttributes previousPenInst1;
        private DrawingAttributes previousPenInst2;

        private DrawingAttributes PreviousPen
		{
			get
			{
				if (CurrentBoard == BoardMain)
				{
					return previousPenMain;
				}
				else if (CurrentBoard == BoardInst1)
				{
					return previousPenInst1;
				}
				else
				{
					return previousPenInst2;
				}
			}

			set
			{
				if (CurrentBoard == BoardMain)
				{
					previousPenMain = value;
				}
				else if (CurrentBoard == BoardInst1)
				{
					previousPenInst1 = value;
				}
				else
				{
					previousPenInst2 = value;
				}
			}
		}

		/// <summary>
		/// The key that was really pressed.
		/// With an input method on (Korean, Japanese, ...), e.Key is Key.ImeProcessed and the key is in e.ImeProcessedKey.
		/// </summary>
		static Key RealKey(KeyEventArgs e)
		{
			return e.Key == Key.ImeProcessed ? e.ImeProcessedKey : e.Key;
		}

		bool isPressed = false;
		protected override void OnPreviewKeyDown(KeyEventArgs e)
		{
			base.OnPreviewKeyDown(e);

			if (DrawingMode != DrawingModes.Draw) return;

			Key key = RealKey(e);

			//arrow key exception
            if (key == setting.OneShapeArrow)
            {
                ArrowMode = true;
				return;
            }

            //prevent repeating
            if (isPressed) return;

			//all code must be behind here.

			PreviousPen = CurrentBoard.DefaultDrawingAttributes.Clone();

			if (key == setting.OneErase)
			{
				DrawingMode = DrawingModes.Erase;
			}

			else if (key == setting.OneClear)
			{
				ClearAll();
			}
			else if (key == setting.OneUndo)
			{
				Undo(null, null);
			}

			else if (key == setting.OneNormal)
			{
				DrawingMode = DrawingModes.Normal;
			}
			else if (key == setting.OneClearNormal)
			{
				ClearNormal();
			}
			else if (key == setting.OneStampX)
			{
				setStampMode(0);
			}
			else if (key == setting.OneStampO)
			{
				setStampMode(1);
			}
			else if (key == setting.OneStampTri)
			{
				setStampMode(2);
			}
			else if (key == setting.OneStampDot)
			{
				setStampMode(3);
			}
			else if (key == setting.OneShapeLine1)
			{
				setShapeMode(0);
			}
			else if (key == setting.OneShapeLine2)
			{
				setShapeMode(1);
			}
			else if (key == setting.OneShapeEllipse)
			{
				setShapeMode(2);
			}
			else if (key == setting.OneShapeRectangle)
			{
				setShapeMode(3);
			}
			else if (key == setting.OneShapeGrid)
			{
				setShapeMode(4);
			}
			//pen changes

			else if (key == setting.OneColor1)
			{
				ChangeColor(0);
			}
			else if (key == setting.OneColor2)
			{
				ChangeColor(1);
			}
			else if (key == setting.OneColor3)
			{
				ChangeColor(2);
			}
			else if (key == setting.OneColor4)
			{
				ChangeColor(3);
			}
			else if (key == setting.OneColor5)
			{
				ChangeColor(4);
			}
			else if (key == setting.OneColor6)
			{
				ChangeColor(5);
			}
			else if (key == setting.OneSwapPalette)
			{
				SwapPalette();
			}
			else if (key == setting.OneOverlay1)
			{
				ToggleOverlay1();
			}
			else if (key == setting.OneOverlay2)
			{
				ToggleOverlay2();
			}
			else if (key == setting.OneOverlay3)
			{
				ToggleOverlay3();
			}
			else if (key == setting.OneOverlay4)
			{
				ToggleOverlay4();
			}
			else if (key == setting.OnePen1)
			{
				DrawingMode = DrawingModes.Draw;
				ChangeMainPen(1);
			}
			else if (key == setting.OnePen2)
			{
				DrawingMode = DrawingModes.Draw;
				ChangeMainPen(2);
			}
			else if (key == setting.OnePen3)
			{
				DrawingMode = DrawingModes.Draw;
				ChangeMainPen(3);
			}

			

			isPressed = true;
			Global.KeyPressed = true;
		}

		public void ClearNormal()
		{
			CurrentBoard.Strokes.Clear();
			BoardVisibility = false;
			DrawingMode = DrawingModes.Normal;
		}

		

		protected override void OnLostFocus(RoutedEventArgs e)
		{
			base.OnLostFocus(e);
			if (setting.EasySwitch)
			{ 
				DrawingMode = DrawingModes.Normal;
			}
			Global.KeyPressed = false;
		}

		protected override void OnPreviewKeyUp(KeyEventArgs e)
		{
			base.OnPreviewKeyUp(e);

			Key key = RealKey(e);

            if (key == setting.OneShapeArrow)
            {
                ArrowMode = false;
				return;
            }

            if (key == setting.OneErase)
			{
				DrawingMode = DrawingModes.Draw;
			}
			else if (key == setting.OneStampX)
			{
				releaseStampMode();
			}
			else if (key == setting.OneStampO)
			{
				releaseStampMode();
			}
			else if (key == setting.OneStampDot)
			{
				releaseStampMode();
			}
			else if (key == setting.OneStampTri)
			{
				releaseStampMode();
			}
			else if (key == setting.OneShapeLine1)
			{
				releaseShapeMode();
			}
			else if (key == setting.OneShapeLine2)
			{
				releaseShapeMode();
			}
			else if (key == setting.OneShapeEllipse)
			{
				releaseShapeMode();
			}
			else if (key == setting.OneShapeRectangle)
			{
				releaseShapeMode();
			}
			else if (key == setting.OneShapeGrid)
			{
				releaseShapeMode();
			}


			

			isPressed = false;
			Global.KeyPressed = false;
		}

		#region shake to clear all
		private void MouseHook_Shaked(object sender, EventArgs e)
		{
			
			if (Mouse.LeftButton != MouseButtonState.Pressed)
			{
				ClearAll();

			}

		}
		#endregion

		#region mouse effect
		//circles around the pointer, in a window of their own (see MouseEffectWindow)
		MouseEffectWindow mouseEffect;
		bool leftPressed;
		bool rightPressed;
		bool pointerInside = true;

		private void UpdateMouseEffect()
		{
			if (mouseEffect == null) return;

			//not while drawing (the pen cursor is enough there), and only on the drawing display
			bool normal = drawingMode == DrawingModes.Normal && pointerInside;
			mouseEffect.SetState(
				normal,
				normal && leftPressed,
				normal && rightPressed);
		}

		private void MouseHook_MouseHookEvent(object sender, MouseHook.MouseHookEventArgs e)
		{
            var message = e.Message;

            if (message == MouseHook.MouseMessages.WM_MOUSEMOVE)
			{
				UpdateOverlayHit();
			}

			if (mouseEffect != null)
			{
				switch (message)
				{
					case MouseHook.MouseMessages.WM_LBUTTONDOWN: leftPressed = true; break;
					case MouseHook.MouseMessages.WM_LBUTTONUP: leftPressed = false; break;
					case MouseHook.MouseMessages.WM_RBUTTONDOWN: rightPressed = true; break;
					case MouseHook.MouseMessages.WM_RBUTTONUP: rightPressed = false; break;
				}

				//the hook gives physical pixels, the window is placed with them as they are
				var b = physicalBounds;
				pointerInside = b.Width == 0
					|| (e.Point.x >= b.X && e.Point.x < b.X + b.Width && e.Point.y >= b.Y && e.Point.y < b.Y + b.Height + 1);
				UpdateMouseEffect();
				if (mouseEffect.IsVisible)
				{
					mouseEffect.MoveTo(e.Point.x, e.Point.y);
				}
			}

			if (setting.EasySwitch)
			{
				if (e.ExtraInfo == (IntPtr)(0))
				{
					//the mouse leaves only the drawing that the pen started. Drawing chosen on the
					//tool bar or with a shortcut stays, otherwise the mouse could never draw.
					if (drawingMode != DrawingModes.Normal && easyDrawing)
					{
						DrawingMode = DrawingModes.Normal;
					}
				}
				else
				{
					if (drawingMode == DrawingModes.Normal)
					{
						DrawingMode = DrawingModes.Draw;
						easyDrawing = true;
					}
				}
			}
		}

		//true while the drawing mode was started by lifting the pen (easy switch)
		bool easyDrawing;
        #endregion




        #region Board
        InkCanvas currentBoard2;

        InkCanvas CurrentBoard
        {
            get
            {
				if (currentBoard2 == null)
					currentBoard2 = BoardMain;
                return currentBoard2;
            }
        }

        public void ToggleCurrentBoard(int  boardId)
		{
			

			if (boardId == 0)
			{
				//select same board again
				if (CurrentBoard == BoardMain)
                {
					BoardVisibility = !BoardVisibility;
					DrawingMode = DrawingModes.Normal;
				}
				//must turn on
				else
				{
					BoardVisibility = true;
                    DrawingMode = DrawingModes.Draw;
                }

				currentBoard2 = BoardMain;
                GridBoardMain.Visibility = Visibility.Visible;
                GridBoard1.Visibility = Visibility.Collapsed;
                GridBoard2.Visibility = Visibility.Collapsed;
            }
			else if (boardId == 1)
			{
                if (CurrentBoard == BoardInst1)
                {
                    BoardVisibility = !BoardVisibility;
                    DrawingMode = DrawingModes.Normal;
                }
                else
                {
                    BoardVisibility = true;
					DrawingMode = DrawingModes.Draw;

                }

                currentBoard2 = BoardInst1;
                GridBoardMain.Visibility = Visibility.Collapsed;
                GridBoard1.Visibility = Visibility.Visible;
                GridBoard2.Visibility = Visibility.Collapsed;
            }
            else if (boardId == 2)
            {
                if (CurrentBoard == BoardInst2)
                {
                    BoardVisibility = !BoardVisibility;
                    DrawingMode = DrawingModes.Normal;
                }
                else
                {
                    BoardVisibility = true;
					DrawingMode = DrawingModes.Draw;

                }

                currentBoard2 = BoardInst2;
                GridBoardMain.Visibility = Visibility.Collapsed;
                GridBoard1.Visibility = Visibility.Collapsed;
                GridBoard2.Visibility = Visibility.Visible;
            }

            ColorChanged?.Invoke(this, CurrentBoard.DefaultDrawingAttributes.Color);
        }

		
        public bool BoardVisibility
		{
			set
			{
				if (value)
				{
					GridBoard.Visibility = Visibility.Visible;
				}
				else
				{
					GridBoard.Visibility = Visibility.Collapsed;
				}
			}

			get
			{
				return GridBoard.Visibility == Visibility.Visible;
			}
		}
			



        #endregion


        //--------------------------------------------------------------------------

        DrawingModes previousMainDrawingMode = DrawingModes.Normal;
		


		//where the window is, in physical pixels (the coordinates of the mouse hook)
		Int32Rect physicalBounds;

		/// <summary>The board covers the whole window, the window is placed on the drawing displays.</summary>
		public void FillWindow(Int32Rect bounds)
		{
			physicalBounds = bounds;
			GridBoard.Margin = new Thickness(0);
			GridBoard.Width = double.NaN;
			GridBoard.Height = double.NaN;
			GridBoard.HorizontalAlignment = HorizontalAlignment.Stretch;
			GridBoard.VerticalAlignment = VerticalAlignment.Stretch;
		}

		public enum DrawingModes
		{
			Normal,
			Draw,
			Erase
		}

		DrawingModes drawingMode = DrawingModes.Normal;

		public event EventHandler DrawingModeChanged;
		public DrawingModes DrawingMode
		{
			get => drawingMode;
			set
			{
				//choosing a pen, the eraser or the normal mode ends the tool of the tool bar
				EndTool();
				//set again by the mouse hook when the pen starts the drawing
				easyDrawing = false;

				if (value == DrawingModes.Erase)
				{
                    CurrentBoard.EditingMode = InkCanvasEditingMode.None;
                    CurrentBoard.EditingMode = InkCanvasEditingMode.EraseByStroke;
					MouseEffectErase.Visibility = Visibility.Visible;
                    CurrentBoard.EraserShape = new EllipseStylusShape(setting.EraserSize, setting.EraserSize);
                }
				else
				{
                    CurrentBoard.EditingMode = InkCanvasEditingMode.Ink;
					MouseEffectErase.Visibility = Visibility.Collapsed;
                    CurrentBoard.EraserShape = new EllipseStylusShape(2, 2);

					
                }

				bool drawing = true;
				if (value == DrawingModes.Normal)
				{
					drawing = false;
				}

				if (drawing)
				{
                    this.Activate();
                    BackBoard.Fill = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));
					//overlays stay visible while drawing, but the pen must reach the board below them
					Overlay.IsHitTestVisible = false;
                    CurrentBoard.Focus();
                    if (BoardVisibility == false) { BoardVisibility = true; }
                }
				else
				{
					BackBoard.Fill = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
					Overlay.IsHitTestVisible = true;
					if (CurrentBoard == BoardInst2 && ImageBack2.ActualWidth > 0) BoardVisibility = false;
                    if (CurrentBoard == BoardMain && ImageBackMain.ActualWidth > 0) BoardVisibility = false;
                    if (CurrentBoard == BoardInst1 && ImageBack1.ActualWidth > 0) BoardVisibility = false;
                }

                //IsHitTestVisible = drawing;
                //CurrentBoard.IsHitTestVisible = drawing;
                //IsEnabled = drawing;
                //CurrentBoard.IsEnabled = drawing;

				Focusable = drawing;
				//Board.Focusable = drawing;

				//in normal mode a board overlay below the ink (BackOverlay) must get the clicks,
				//the transparent background of the boards would take them otherwise
				BoardMain.IsHitTestVisible = drawing;
				BoardInst1.IsHitTestVisible = drawing;
				BoardInst2.IsHitTestVisible = drawing;
				BackBoard.IsHitTestVisible = drawing;

				drawingMode = value;
				UpdateMouseEffect();
				DrawingModeChanged?.Invoke(this, new EventArgs());

                touchEdgeLeft = false;
                touchEdgeRight = false;
            }
		}
		
			


        public void ClearAll()
		{
            CurrentBoard.Strokes.Clear();

			//var s = new System.Windows.Ink.Stroke(new StylusPointCollection(new List<Point> {
			//	new Point(0, 0), new Point(100, 100)}))
			//{

			//	DrawingAttributes = Board.DefaultDrawingAttributes.Clone()
			//};

			//Board.Strokes.Add(s);
		}


		#region undo/redo



		UndoReDo undoMain;
		UndoReDo undoInst1;
        UndoReDo undoInst2;
        
		
        public void Undo(object sender, RoutedEventArgs e)
        {
            var undos = new List<UndoReDo> { undoMain, undoInst1, undoInst2 };
			foreach (var undo in undos)
			{
				
				if (undo.Board ==  CurrentBoard)
				{
					undo.Undo(sender, e);
				}
			}
		}

        public void Redo(object sender, RoutedEventArgs e)
        {

            var undos = new List<UndoReDo> { undoMain, undoInst1, undoInst2};
            foreach (var undo in undos)
            {
                if (undo.Board == CurrentBoard)
                {
                    undo.Redo(sender, e);
                }
            }
        }

		#endregion

		#region stamp

		int stampKind = 0;
		private void setStampMode(int stampKind)
		{
			CollapseToolAreas();
			this.stampKind = stampKind;
			StampeArea.Visibility = Visibility.Visible;
		}

		private void releaseStampMode()
		{
			StampeArea.Visibility = Visibility.Hidden;
			//the shortcut is released: back to the tool chosen on the tool bar
			RestoreTool();
		}

		private void StampeArea_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (stampKind == 0)
			{
				StampX();
			}
			else if (stampKind == 1)
			{
				StampO();
			}
			else if (stampKind == 2)
			{
				StampTri();
			}
			else
			{
				StampDot();
			}
		}

		private void StampX()
		{
			double width = setting.StampWidth;
			double w2 = width / 2;
			var center = Mouse.GetPosition(CurrentBoard);
			double left = center.X - w2;
			double top = center.Y - w2;
			double right = left + width;
			double bottom = top + width;

			var s1 = new System.Windows.Ink.Stroke(new StylusPointCollection(new List<Point>
			{
					new Point(left, top), new Point(right, bottom),
			}))
			{

				DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
			};

			var s2 = new System.Windows.Ink.Stroke(new StylusPointCollection(new List<Point>
			{
					new Point(left, bottom), new Point(right, top),
			}))
			{

				DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
			};

            CurrentBoard.Strokes.Add(s1);
            CurrentBoard.Strokes.Add(s2);
		}

		private void StampO()
		{
			double width = setting.StampWidth;
			double w2 = width / 2;
			var center = Mouse.GetPosition(CurrentBoard);
			var cx = center.X;
			var cy = center.Y;

			List<Point> points = new();
			for (double r = 0; r < Math.PI * 2; r += Math.PI / 8)
			{
				double vx = Math.Cos(r);
				double vy = Math.Sin(r);

				points.Add(new Point(cx + w2 * vx, cy + w2 * vy));
			}
			points.Add(points[0]);

			var s1 = new System.Windows.Ink.Stroke(new StylusPointCollection(
				points
			))
			{

				DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
			};

            CurrentBoard.Strokes.Add(s1);
		}

		private void StampDot()
		{
			double width = setting.StampWidth;
			double w2 = width / 2;
			var center = Mouse.GetPosition(CurrentBoard);
			double left = center.X - w2;
			double top = center.Y - w2;
			double right = left + width;
			double bottom = top + width;

			var s1 = new System.Windows.Ink.Stroke(new StylusPointCollection(new List<Point>
			{
					new Point(left, top), new Point(right, top),
					new Point(right, bottom), new Point(left, bottom), new Point(left, top)
			}))
			{

				DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
			};

            CurrentBoard.Strokes.Add(s1);
		}

		private void StampTri()
		{
			double width = setting.StampWidth;
			double w2 = width / 2;
			var center = Mouse.GetPosition(CurrentBoard);
			var cx = center.X;
			var cy = center.Y;

			List<Point> points = new();
			for (double r = Math.PI / 6; r < Math.PI * 2; r += Math.PI / 1.5)
			{
				double vx = Math.Cos(r);
				double vy = Math.Sin(r);

				points.Add(new Point(cx + w2 * vx, cy + w2 * vy));
			}
			points.Add(points[0]);

			var s1 = new System.Windows.Ink.Stroke(new StylusPointCollection(
				points
			))
			{
				DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
			};

            CurrentBoard.Strokes.Add(s1);
		}

		#endregion

		#region shape


		void setShapeMode(int shapeKind)
		{
			//one tool area at a time, the upper one would take the mouse
			CollapseToolAreas();

			if (shapeKind == 0)
			{
				ShapeLineArea.Visibility = Visibility.Visible;
			}
			else if (shapeKind == 1)
			{
				ShapeLine2Area.Visibility = Visibility.Visible;
			}
			else if (shapeKind == 2)
			{
				ShapeEllipseArea.Visibility = Visibility.Visible;
			}
			else if (shapeKind == 3)
			{
				ShapeRectangleArea.Visibility = Visibility.Visible;
			}
			else if (shapeKind == 4)
			{
				ShapeGridArea.Visibility = Visibility.Visible;
				BoardTemp.Visibility = Visibility.Visible;
				BoardTemp.Strokes.Clear();
				shapeGridCopyMode = false;
			}
		}

		void releaseShapeMode()
		{
			ShapeLineArea.Visibility = Visibility.Collapsed;
			ShapeLine2Area.Visibility = Visibility.Collapsed;
			ShapeEllipseArea.Visibility = Visibility.Collapsed;
			ShapeRectangleArea.Visibility = Visibility.Collapsed;
			ShapeGridArea.Visibility = Visibility.Collapsed;
			BoardTemp.Visibility = Visibility.Collapsed;

			foreach (var stroke in BoardTemp.Strokes)
			{
				CurrentBoard.Strokes.Add(stroke);
			}

			BoardTemp.Strokes.Clear();

			//the shortcut is released: back to the tool chosen on the tool bar
			RestoreTool();
		}

		#endregion

		#region tools of the tool bar

		// A shortcut key works while it is held down (setShapeMode on key down, releaseShapeMode on key up).
		// A shape or a stamp chosen on the tool bar stays until another tool, a pen, the eraser or
		// the normal mode is chosen, so it can be used with the mouse or the pen alone.

		public enum ToolKinds { None, Shape, Stamp }

		/// <summary>Tool chosen on the tool bar, kept until something else is chosen.</summary>
		public ToolKinds Tool { get; private set; }

		/// <summary>Kind of the shape (0 guided line .. 4 grid) or of the stamp (0 X .. 3 square).</summary>
		public int ToolIndex { get; private set; }

		public event EventHandler ToolChanged;

		public void UseShape(int kind)
		{
			EndTool();
			DrawingMode = DrawingModes.Draw;
			Tool = ToolKinds.Shape;
			ToolIndex = kind;
			setShapeMode(kind);
			ToolChanged?.Invoke(this, EventArgs.Empty);
		}

		public void UseStamp(int kind)
		{
			EndTool();
			DrawingMode = DrawingModes.Draw;
			Tool = ToolKinds.Stamp;
			ToolIndex = kind;
			setStampMode(kind);
			ToolChanged?.Invoke(this, EventArgs.Empty);
		}

		/// <summary>Leaves the tool of the tool bar. A grid not placed yet is dropped.</summary>
		public void EndTool()
		{
			if (Tool == ToolKinds.None) return;

			Tool = ToolKinds.None;
			CollapseToolAreas();
			BoardTemp.Strokes.Clear();
			shapePushed = false;
			shapeGridCopyMode = false;
			ToolChanged?.Invoke(this, EventArgs.Empty);
		}

		private void RestoreTool()
		{
			if (Tool == ToolKinds.Shape) setShapeMode(ToolIndex);
			else if (Tool == ToolKinds.Stamp) setStampMode(ToolIndex);
		}

		private void CollapseToolAreas()
		{
			ShapeLineArea.Visibility = Visibility.Collapsed;
			ShapeLine2Area.Visibility = Visibility.Collapsed;
			ShapeEllipseArea.Visibility = Visibility.Collapsed;
			ShapeRectangleArea.Visibility = Visibility.Collapsed;
			ShapeGridArea.Visibility = Visibility.Collapsed;
			BoardTemp.Visibility = Visibility.Collapsed;
			StampeArea.Visibility = Visibility.Collapsed;
		}


		bool shapePushed = false;
		Stroke shapeStroke;
		Point shapeStartPoint;

		double shapeLineDx = 0;
		double shapeLineDy = 0;
		Point shapeEndPoint;
		private void ShapeLineArea_MouseMove(object sender, MouseEventArgs e)
		{
			if (!shapePushed)
				return;

			var p = Mouse.GetPosition(CurrentBoard);

			if (true)
			{
				var len = (shapeStartPoint - p).Length;
				var ang = Math.Atan2(p.Y - shapeStartPoint.Y, p.X - shapeStartPoint.X);
				const double step = Math.PI / 8;
				const double step2 = step / 2;


				for (double c = step2 - Math.PI; c < Math.PI + step; c += step)
				{
					if (ang < c)
					{
						ang = c - step2;
						break;
					}
				}

				var dx = Math.Cos(ang) * len;
				var dy = Math.Sin(ang) * len;
				p = shapeStartPoint + new Vector(dx, dy);

				//for arrow
				shapeLineDx = dx;
                shapeLineDy = dy;
				shapeEndPoint = p;
            }

			shapeStroke.StylusPoints[1] = new StylusPoint(p.X, p.Y);
		}

		private void ShapeLineArea_MouseDown(object sender, MouseButtonEventArgs e)
		{
			shapePushed = true;
			var center = Mouse.GetPosition(CurrentBoard);
			var s1 = new System.Windows.Ink.Stroke(new StylusPointCollection(
				new List<Point>{ center, center}
			))
			{
				DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
			};

			shapeStroke = s1;
			shapeStartPoint = center;

			//reset arrow info of the previous line
			shapeLineDx = 0;
			shapeLineDy = 0;
			shapeEndPoint = center;

			CurrentBoard.Strokes.Add(s1);
		}

		private void ShapeLineArea_MouseUp(object sender, MouseButtonEventArgs e)
		{
			if (!shapePushed) return;
			shapePushed = false;
			if (ArrowMode || setting.ShapeLine1Arrow)
			{
				drawArrow(shapeEndPoint, shapeLineDx, shapeLineDy);
			}
		}
		private void ShapeLineArea_MouseLeave(object sender, MouseEventArgs e)
		{
			shapePushed = false;
		}

		//----


		private void ShapeLine2Area_MouseMove(object sender, MouseEventArgs e)
		{
			if (!shapePushed)
				return;

			var p = Mouse.GetPosition(CurrentBoard);

			shapeStroke.StylusPoints[1] = new StylusPoint(p.X, p.Y);
        }

		private void ShapeLine2Area_MouseDown(object sender, MouseButtonEventArgs e)
		{

			shapePushed = true;
			var center = Mouse.GetPosition(CurrentBoard);
			var s1 = new System.Windows.Ink.Stroke(new StylusPointCollection(
				new List<Point> { center, center }
			))
			{
				DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
			};

			shapeStroke = s1;
			shapeStartPoint = center;

			CurrentBoard.Strokes.Add(s1);
		}

		private void ShapeLine2Area_MouseUp(object sender, MouseButtonEventArgs e)
		{
			if (!shapePushed) return;
			shapePushed = false;

			if (ArrowMode || setting.ShapeLine2Arrow)
			{
				var p0 = shapeStroke.StylusPoints[0];
				var p1 = shapeStroke.StylusPoints[1];

				var dx = (p1.X - p0.X);
				var dy = (p1.Y - p0.Y);
				drawArrow(new Point(p1.X, p1.Y), dx, dy);
            }
        }

		private void ShapeLine2Area_MouseLeave(object sender, MouseEventArgs e)
		{
			shapePushed = false;
		}

		//----

		List<double> ellipseVectorX;
		List<double> ellipseVectorY;

		private void ShapeEllipseArea_MouseMove(object sender, MouseEventArgs e)
		{
			if (!shapePushed)
				return;

			var p = Mouse.GetPosition(CurrentBoard);
			var r = ((Vector)(p - shapeStartPoint)).Length / 2;

			List<Point> points = new();
			double pi2 = Math.PI * 2;
			double step = Math.PI / 32;
			double sx = (shapeStartPoint.X + p.X) / 2;
			double sy = (shapeStartPoint.Y + p.Y) / 2;

			if (ellipseVectorX == null)
			{
				ellipseVectorX = new();
				ellipseVectorY = new();
				for (double rad = 0; rad < Math.PI * 2; rad += step)
				{
					ellipseVectorX.Add(Math.Cos(rad));
					ellipseVectorY.Add(Math.Sin(rad));
				}
			}

			for (int i = 0; i < ellipseVectorX.Count; i++)
			{
				points.Add(new Point(ellipseVectorX[i] * r + sx, ellipseVectorY[i] * r + sy));
			}

			points.Add(points[0]);
			shapeStroke.StylusPoints = new StylusPointCollection(points);
		}

		private void ShapeEllipseArea_MouseDown(object sender, MouseButtonEventArgs e)
		{
			shapePushed = true;
			var center = Mouse.GetPosition(CurrentBoard);

			var s1 = new System.Windows.Ink.Stroke(new StylusPointCollection(
				new List<Point> { center, center }
			))
			{
				DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
			};

			shapeStroke = s1;
			shapeStartPoint = center;
			CurrentBoard.Strokes.Add(s1);
		}

		private void ShapeEllipseArea_MouseUp(object sender, MouseButtonEventArgs e)
		{
			shapePushed = false;
		}

		private void ShapeEllipseArea_MouseLeave(object sender, MouseEventArgs e)
		{
			shapePushed = false;
		}

		//----

		private void ShapeRectangleArea_MouseMove(object sender, MouseEventArgs e)
		{
			if (!shapePushed)
				return;

			var p = Mouse.GetPosition(CurrentBoard);

			double x1 = p.X;
			double y1 = p.Y;
			double x2 = shapeStartPoint.X;
			double y2 = shapeStartPoint.Y;

			List<Point> points = new()
			{
				new Point(x1, y1),
				new Point(x2, y1),
				new Point(x2, y2),
				new Point(x1, y2)
			};
			points.Add(points[0]);

			shapeStroke.StylusPoints = new StylusPointCollection(points);
		}

		private void ShapeRectangleArea_MouseDown(object sender, MouseButtonEventArgs e)
		{
			shapePushed = true;
			var center = Mouse.GetPosition(CurrentBoard);

			var s1 = new System.Windows.Ink.Stroke(new StylusPointCollection(
				new List<Point> { center, center }
			))
			{
				DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
			};

			shapeStroke = s1;
			shapeStartPoint = center;
			CurrentBoard.Strokes.Add(s1);
		}

		private void ShapeRectangleArea_MouseUp(object sender, MouseButtonEventArgs e)
		{
			shapePushed = false;
		}

		private void ShapeRectangleArea_MouseLeave(object sender, MouseEventArgs e)
		{
			shapePushed = false;
		}

		//-----

		bool shapeGridCopyMode;

		List<List<Point>> shapeGridGetStrokes(int gx1, int gy1, int gx2, int gy2)
		{
			List<List<Point>> strokes = new();
			double sx = shapeStartPoint.X;
			double sy = shapeStartPoint.Y;
			double left = gx1 * shapeGridW + sx;
			double top = gy1 * shapeGridH + sy;
			double right = (gx2 + 1) * shapeGridW + sx;
			double bottom = (gy2 + 1) * shapeGridH + sy;

			for (int gx = gx1; gx <= gx2 + 1; gx++)
			{
				double x = gx * shapeGridW + sx;
				strokes.Add(new List<Point>
				{
					new Point(x, top),
					new Point(x, bottom)
				});
			}

			for (int gy = gy1; gy <= gy2 + 1; gy++)
			{
				double y = gy * shapeGridH + sy;
				strokes.Add(new List<Point>
				{
					new Point(left, y),
					new Point(right, y)
				});
			}

			return strokes;
		}

		private void ShapeGridArea_MouseMove(object sender, MouseEventArgs e)
		{
			if (shapeGridCopyMode)
			{
				//check current area
				var p = Mouse.GetPosition(CurrentBoard);
				var v = p - shapeStartPoint;

				int gx = (int)Math.Floor(v.X / shapeGridW);
				int gy = (int)Math.Floor(v.Y / shapeGridH);

				if (gx != shapeGridCurX || gy != shapeGridCurY)
				{
					shapeGridCurX = gx;
					shapeGridCurY = gy;

					BoardTemp.Strokes.Clear();

					int gx1 = Math.Min(gx, 0);
					int gx2 = Math.Max(gx, 0);
					int gy1 = Math.Min(gy, 0);
					int gy2 = Math.Max(gy, 0);

					var strokes = shapeGridGetStrokes(gx1, gy1, gx2, gy2);
					foreach (var stroke in strokes)
					{
						var s1 = new System.Windows.Ink.Stroke(new StylusPointCollection(
						stroke
						))
						{
							DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
						};
						BoardTemp.Strokes.Add(s1);
					}
				}
			}
			else if (shapePushed)
			{
				var p = Mouse.GetPosition(CurrentBoard);

				double x1 = p.X;
				double y1 = p.Y;
				double x2 = shapeStartPoint.X;
				double y2 = shapeStartPoint.Y;

				List<Point> points = new()
				{
					new Point(x1, y1),
					new Point(x2, y1),
					new Point(x2, y2),
					new Point(x1, y2)
				};
				points.Add(points[0]);

				shapeStroke.StylusPoints = new StylusPointCollection(points);
			}

		}

		private void ShapeGridArea_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (shapeGridCopyMode)
			{
				foreach (var stroke in BoardTemp.Strokes)
				{
                    CurrentBoard.Strokes.Add(stroke);
				}

				BoardTemp.Strokes.Clear();

				return;
			}

			shapePushed = true;
			shapeGridCopyMode = false;

			var center = Mouse.GetPosition(CurrentBoard);

			var s1 = new System.Windows.Ink.Stroke(new StylusPointCollection(
				new List<Point> { center, center }
			))
			{
				DrawingAttributes = CurrentBoard.DefaultDrawingAttributes.Clone()
			};

			shapeStroke = s1;
			shapeStartPoint = center;
			BoardTemp.Strokes.Add(s1);
		}

		double shapeGridW;
		double shapeGridH;
		int shapeGridCurX;
		int shapeGridCurY;

        private bool ArrowMode;

        private void ShapeGridArea_MouseUp(object sender, MouseButtonEventArgs e)
		{
			if (shapeGridCopyMode)
			{
				shapeGridCopyMode = false;
				return;
			}

			if (!shapePushed) return;
			shapePushed = false;
			shapeGridCopyMode = true;

			BoardTemp.Strokes.Clear();

			var p = Mouse.GetPosition(CurrentBoard);

			shapeGridW = Math.Max(Math.Abs(p.X - shapeStartPoint.X), 15);
			shapeGridH = Math.Max(Math.Abs(p.Y - shapeStartPoint.Y), 15);

			shapeStartPoint.X = Math.Min(p.X, shapeStartPoint.X);
			shapeStartPoint.Y = Math.Min(p.Y, shapeStartPoint.Y);

			shapeGridCurX = -10000000;
			shapeGridCurY = -10000000;
		}

		private void ShapeGridArea_MouseLeave(object sender, MouseEventArgs e)
		{
			shapePushed = false;
			shapeGridCopyMode = false;
		}

		#endregion

		#region overlay

		private Overlay GetOverlay(int num) => num switch
		{
			1 => Overlay1,
			2 => Overlay2,
			3 => Overlay3,
			_ => Overlay4,
		};

		/// <summary>
		/// Loads the .html file chosen in the settings, or overlayN.txt when there is none.
		/// </summary>
		private void ApplyOverlay(int num)
		{
			string html = num switch
			{
				1 => setting.OverlayHtml1,
				2 => setting.OverlayHtml2,
				3 => setting.OverlayHtml3,
				_ => setting.OverlayHtml4,
			};

			string path = string.IsNullOrWhiteSpace(html) ? null : Global.FindDataFile(html.Trim());
			var overlay = GetOverlay(num);

			//a page with <meta name="thepen-layer" content="background"> is drawn below the ink
			//("Overlay" alone is the canvas of the overlays here, ThePen.Overlay is the control)
			MoveOverlay(overlay, path != null && ThePen.Overlay.IsBackground(path) ? BackOverlay : Overlay);

			if (path != null)
			{
				overlay.ApplyHtml(path);
			}
			else
			{
				overlay.Apply($"overlay{num}.txt");
			}
		}

		[System.Runtime.InteropServices.DllImport("user32.dll")]
		private static extern bool GetCursorPos(out POINT point);

		private struct POINT { public int X, Y; }

		/// <summary>The html overlays take the mouse only where they paint something.</summary>
		private void UpdateOverlayHit()
		{
			//the hook gives physical pixels, GetCursorPos gives the coordinates WPF expects
			if (!GetCursorPos(out POINT cursor)) return;
			if (PresentationSource.FromVisual(this) == null) return;
			Point p = PointFromScreen(new Point(cursor.X, cursor.Y));

			Overlay1.UpdateHit(p);
			Overlay2.UpdateHit(p);
			Overlay3.UpdateHit(p);
			Overlay4.UpdateHit(p);
		}

		private static void MoveOverlay(Overlay overlay, Panel target)
		{
			if (overlay.Parent == target) return;

			//the browser does not survive a move, it starts again in the new place
			overlay.Release();
			(overlay.Parent as Panel)?.Children.Remove(overlay);
			target.Children.Insert(0, overlay);
		}

		/// <summary>Raised when an overlay is turned on or off, the tool bar shows the state.</summary>
		public event EventHandler OverlayChanged;

		public bool IsOverlayOn(int num) => GetOverlay(num).Visibility == Visibility.Visible;

		private void ToggleOverlay(int num)
		{
			ToggleOverlayCore(num);
			SaveOverlayOn(num, IsOverlayOn(num));
			OverlayChanged?.Invoke(this, EventArgs.Empty);
		}

		private void ToggleOverlayCore(int num)
		{
			var overlay = GetOverlay(num);
			if (overlay.Visibility == Visibility.Collapsed)
			{
				//visible first, an html overlay starts its browser only when visible.
				//the file is read again, it may have been edited.
				overlay.Visibility = Visibility.Visible;
				ApplyOverlay(num);
				overlay.Show();
			}
			else
			{
				overlay.Visibility = Visibility.Collapsed;
				//a hidden html overlay must not keep its browser
				overlay.Release();
			}
		}

		public void ToggleOverlay1() => ToggleOverlay(1);
		public void ToggleOverlay2() => ToggleOverlay(2);
		public void ToggleOverlay3() => ToggleOverlay(3);
		public void ToggleOverlay4() => ToggleOverlay(4);



        #endregion

        #region arrow

        private void drawArrow(Point center, double dx = 0, double dy = 0)
		{
			if (dx == 0 && dy == 0)
			{
                dx = MouseHook.dx;
                dy = MouseHook.dy;
            }
            
            double rad = Math.Atan2(dy, dx);
            double cx = center.X;
            double cy = center.Y;

			double size = setting.ArrowWidth;

			if (CurrentBoard.Strokes.Count  == 0)
			{
				Debug.WriteLine("drawArrow ERROR??");
				return;
			}

			var lastStroke = CurrentBoard.Strokes.Last();
            //CurrentBoard.Strokes.Remove(lastStroke);
            

            //-135
            double leftWingX = Math.Cos(rad - Math.PI * 0.75) * size + cx;
            double leftWingY = Math.Sin(rad - Math.PI * 0.75) * size + cy;
            Point leftWing = new Point(leftWingX, leftWingY);



			var s1 = new StylusPointCollection(
				new List<Point> { leftWing, center }
			);

            lastStroke.StylusPoints.Add(s1);


            //+135
            double rightWingX = Math.Cos(rad + Math.PI * 0.75) * size + cx;
            double rightWingY = Math.Sin(rad + Math.PI * 0.75) * size + cy;
            Point rightWing = new Point(rightWingX, rightWingY);

			var s2 = new StylusPointCollection(
				new List<Point> { rightWing, center}
			);

            lastStroke.StylusPoints.Add(s2);
        }

        private void Board_MouseUp(object sender, MouseButtonEventArgs e)
        {
			if (ArrowMode)
			{
                var center = Mouse.GetPosition(CurrentBoard);
				drawArrow(center);
            }
        }
        #endregion



        private void Board_StylusDown(object sender, StylusDownEventArgs e)
        {
			if (e.Inverted)
			{
                //MouseEffectErase.Visibility = Visibility.Visible;
            }
        }

        private void Board_StylusUp(object sender, StylusEventArgs e)
        {
			if (e.Inverted)
			{
				//MouseEffectErase.Visibility = Visibility.Hidden;
			}
        }


		bool touchEdgeLeft = false;
		bool touchEdgeRight = false;

        private void Board_MouseMove(object sender, MouseEventArgs e)
        {
            Point p = Mouse.GetPosition(this);
            Canvas.SetLeft(MouseEffectEraseGroup, p.X - 100);
            Canvas.SetTop(MouseEffectEraseGroup, p.Y - 100);

            if (DrawingMode == DrawingModes.Erase || stylusButtonPressed)
			{ 	
                if (p.X <= 20)
				{
					touchEdgeLeft = true;
				}
				if (p.X >= (sender as InkCanvas).ActualWidth - 20)
				{
                    touchEdgeRight = true;
                }
			}

            if (touchEdgeRight && touchEdgeLeft)
            {
                ClearAll();
				touchEdgeLeft = false;
				touchEdgeRight = false;
            }
        }

        private void BoardMain_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            
        }

        private void BoardMain_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (System.Windows.Input.Keyboard.IsKeyDown(setting.OneErase))
            {
                DrawingMode = DrawingModes.Erase;
            }
            else
            {
                DrawingMode = DrawingModes.Draw;
            }

			CurrentBoard.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
			{
				RoutedEvent = Mouse.MouseUpEvent,
				Source = sender,
			});
		}


        private void BoardMain_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
			if (!setting.EasySwitch)
			{
				DrawingMode = DrawingModes.Erase;


				CurrentBoard.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
				{
					RoutedEvent = Mouse.MouseDownEvent,
					Source = sender,
				});
			}


            if (e.ClickCount == 2)
			{
				ClearAll();
			}
            
        }

        private void GridBoard_MouseLeave(object sender, MouseEventArgs e)
        {
			if (DrawingMode == DrawingModes.Erase || stylusButtonPressed)
			{
				Grid ui  = sender as Grid;
				var pos = e.GetPosition(ui);
				if (pos.X <= 30)
				{
					touchEdgeLeft = true;
				}

				if (pos.X >= ui.ActualWidth - 30)
				{
                    touchEdgeRight = true;
                }
			}

			stylusButtonPressed = false;
        }

		bool stylusButtonPressed;

		long stylusErasingTime1;
        long stylusErasingTime2;
		long stylusErasingStrokeCount;

        private void BoardMain_PreviewStylusButtonDown(object sender, StylusButtonEventArgs e)
        {
			if (e.Inverted)
			{
				stylusButtonPressed = true;
				Debug.WriteLine((DateTime.Now.Ticks - stylusErasingTime2) / 10000000.0);

                if (DateTime.Now.Ticks  - stylusErasingTime2 <  5000000)
				{
					
						ClearAll();
				}

				if (CurrentBoard.Strokes.Count == stylusErasingStrokeCount)
				{
					stylusErasingTime2 = stylusErasingTime1;
				}
				else
				{
					stylusErasingTime2 = 0;
				}

				stylusErasingTime1 = DateTime.Now.Ticks;

				stylusErasingStrokeCount = CurrentBoard.Strokes.Count;
            }
        }

        private void BoardMain_PreviewStylusButtonUp(object sender, StylusButtonEventArgs e)
        {
			stylusButtonPressed = false;
			touchEdgeLeft = false;
			touchEdgeRight = false;
        }
    }
}
