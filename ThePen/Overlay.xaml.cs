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

using System.Windows.Threading;

using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;

namespace ThePen
{
    /// <summary>
    /// Interaction logic for Overlay.xaml
    /// </summary>
    /// 

    public partial class Overlay : UserControl
	{
		public Overlay()
		{
			InitializeComponent();

			DispatcherTimer timer = new DispatcherTimer();
			timer.Interval = TimeSpan.FromSeconds(1);
			timer.Tick += Timer_Tick;
			timer.Start();

			VarGrid.Visibility = Visibility.Collapsed;
		}
		string scriptFolder;
		Dictionary<string, string> variables;
		List<(TextBlock, List<(int, string)>)> textList;
		private void Timer_Tick(object sender, EventArgs e)
		{
			if (textList == null)
			{
				return;
			}

			foreach (var (text, content) in textList)
			{
				string res = "";
				foreach(var (mod, str) in content)
				{
					if (mod == 0)
					{
						res += str;
					}
					else if (mod == 2)
					{
						res += DateTime.Now.ToString(str);
					}
					else
					{
						res += variables[str];
					}
				}

				text.Text = res;
				
			}
		}

		#region html overlay

		//one browser process (one user data folder) is shared by every overlay
		static Task<CoreWebView2Environment> webEnvironment;

		static Task<CoreWebView2Environment> GetWebEnvironment()
		{
			if (webEnvironment == null)
			{
				//the program folder is read only when installed from the store
				string folder = System.IO.Path.Combine(
					Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ThePen", "WebView2");
				webEnvironment = CoreWebView2Environment.CreateAsync(null, folder);
			}
			return webEnvironment;
		}

		WebView2CompositionControl web;
		Task webReady;
		string htmlPath;

		static readonly System.Text.RegularExpressions.Regex backgroundMeta = new(
			@"<meta(?=[^>]*\bname\s*=\s*[""']thepen-layer[""'])(?=[^>]*\bcontent\s*=\s*[""']background[""'])[^>]*>",
			System.Text.RegularExpressions.RegexOptions.IgnoreCase);

		/// <summary>
		/// true when the page has &lt;meta name="thepen-layer" content="background"&gt;:
		/// it is a board covering the screen and must be drawn below the ink.
		/// </summary>
		public static bool IsBackground(string path)
		{
			try
			{
				return backgroundMeta.IsMatch(System.IO.File.ReadAllText(path));
			}
			catch (Exception)
			{
				return false;
			}
		}

		/// <summary>
		/// Shows the .html file over the whole canvas. Only the parts the page paints are visible,
		/// the page must keep its background transparent.
		/// The browser starts only while the overlay is visible, a hidden overlay keeps just the path.
		/// </summary>
		public void ApplyHtml(string path)
		{
			htmlPath = path;
			textList = null;
			variables = new();
			MainGrid.Children.Clear();
			VariableStackPanel.Children.Clear();
			showMain();

			//the canvas is a Canvas, so the size must be given
			WebHost.SetBinding(WidthProperty, new Binding(nameof(ActualWidth)) { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Window), 1) });
			WebHost.SetBinding(HeightProperty, new Binding(nameof(ActualHeight)) { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Window), 1) });
			WebHost.Visibility = Visibility.Visible;

			if (Visibility == Visibility.Visible)
			{
				LoadHtml();
			}
		}

		private async void LoadHtml()
		{
			string path = htmlPath;
			try
			{
				if (web == null)
				{
					web = new WebView2CompositionControl
					{
						DefaultBackgroundColor = System.Drawing.Color.Transparent,
					};
					WebHost.Children.Add(web);
					webReady = InitWeb(web);
				}

				//creating the browser takes a while, the overlay may be changed or hidden meanwhile.
				//hidden = the browser was released, that is not an error.
				var current = web;
				try
				{
					await webReady;
				}
				catch (Exception) when (web != current)
				{
					return;
				}
				if (web != current || htmlPath != path) return;

				//always load again, the user may have edited the file
				web.CoreWebView2.Navigate(new Uri(path).AbsoluteUri);
			}
			catch (Exception e)
			{
				MessageBox.Show(path + "\n\n" + e.Message);
			}
		}

		private async Task InitWeb(WebView2CompositionControl control)
		{
			//no clicks until the page tells where it paints
			control.IsHitTestVisible = false;
			await control.EnsureCoreWebView2Async(await GetWebEnvironment());
			control.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
			control.CoreWebView2.Settings.IsStatusBarEnabled = false;
			control.CoreWebView2.Settings.IsZoomControlEnabled = false;
			control.CoreWebView2.WebMessageReceived += Web_WebMessageReceived;
			await control.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(HitScript);

			browserProcessId = control.CoreWebView2.BrowserProcessId;
			control.CoreWebView2.NavigationCompleted += (s, e) => MoveBrowserWindowsAway();
			MoveBrowserWindowsAway();
			if (browserWindowTimer == null)
			{
				//the browser puts its window back when the page or the size changes
				browserWindowTimer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
				browserWindowTimer.Tick += (s, e) => MoveBrowserWindowsAway();
				browserWindowTimer.Start();
			}
		}

		#region window of the browser

		// For every page the browser has a window of its own ("Chrome_WidgetWin_1", as large as the canvas)
		// that draws nothing itself: the page is drawn in the canvas window. It lies at the bottom of all
		// windows, but still above the desktop, and takes the clicks meant for the desktop icons.
		// It cannot be hidden (the page stops drawing), so it is moved out of the screen.

		static uint browserProcessId;
		static System.Windows.Threading.DispatcherTimer browserWindowTimer;

		private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

		[System.Runtime.InteropServices.DllImport("user32.dll")]
		private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

		[System.Runtime.InteropServices.DllImport("user32.dll")]
		private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);

		[System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
		private static extern int GetClassName(IntPtr hwnd, System.Text.StringBuilder name, int count);

		[System.Runtime.InteropServices.DllImport("user32.dll")]
		private static extern bool GetWindowRect(IntPtr hwnd, out WinRect rect);

		[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
		private struct WinRect { public int Left, Top, Right, Bottom; }

		[System.Runtime.InteropServices.DllImport("user32.dll")]
		private static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int width, int height, uint flags);

		private const int AwayPosition = -32000;
		private const uint SWP_NOSIZE = 0x1, SWP_NOZORDER = 0x4, SWP_NOACTIVATE = 0x10, SWP_ASYNCWINDOWPOS = 0x4000;

		private static void MoveBrowserWindowsAway()
		{
			if (browserProcessId == 0) return;

			EnumWindows((hwnd, lParam) =>
			{
				GetWindowThreadProcessId(hwnd, out uint processId);
				if (processId != browserProcessId) return true;

				var name = new System.Text.StringBuilder(64);
				GetClassName(hwnd, name, name.Capacity);
				if (name.ToString() != "Chrome_WidgetWin_1") return true;

				//only the large window of a page, not a small one such as the list of a <select>
				if (GetWindowRect(hwnd, out WinRect rect) && rect.Left != AwayPosition
					&& rect.Right - rect.Left >= 800 && rect.Bottom - rect.Top >= 600)
				{
					//async: the window belongs to another process, never wait for it
					SetWindowPos(hwnd, IntPtr.Zero, AwayPosition, AwayPosition, 0, 0,
						SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_ASYNCWINDOWPOS);
				}
				return true;
			}, IntPtr.Zero);
		}

		#endregion

		#region click regions

		// The browser covers the whole window, so WPF would give it every click, also on its
		// transparent parts. That hides the overlays and the board below it. The page reports
		// the boxes of the elements it paints, and the browser takes clicks only on them.

		private const string HitScript = @"
(() => {
  let last = '';
  const clickable = /^(IMG|BUTTON|INPUT|TEXTAREA|SELECT|CANVAS|VIDEO|SVG|A|LABEL)$/i;
  function paints(el, cs) {
    if (cs.display === 'none' || cs.visibility === 'hidden' || parseFloat(cs.opacity) === 0) return false;
    if (clickable.test(el.tagName)) return true;
    if (!/rgba\([^)]*,\s*0\)|transparent/.test(cs.backgroundColor)) return true;
    if (cs.backgroundImage !== 'none') return true;
    if (parseFloat(cs.borderTopWidth) > 0 && cs.borderTopStyle !== 'none') return true;
    for (const n of el.childNodes) if (n.nodeType === 3 && n.textContent.trim()) return true;
    return false;
  }
  function report() {
    if (!document.body) return;
    const boxes = [];
    for (const el of [document.documentElement, document.body, ...document.body.querySelectorAll('*')]) {
      const cs = getComputedStyle(el);
      if (!paints(el, cs)) continue;
      const r = el.getBoundingClientRect();
      if (r.width > 0 && r.height > 0) boxes.push([Math.floor(r.left), Math.floor(r.top), Math.ceil(r.width), Math.ceil(r.height)]);
    }
    const s = JSON.stringify(boxes);
    if (s !== last) { last = s; window.chrome.webview.postMessage({ thepenHit: boxes }); }
  }
  setInterval(report, 300);
  addEventListener('DOMContentLoaded', report);
})();";

		List<Rect> hitBoxes = new();

		private void Web_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
		{
			try
			{
				using var doc = System.Text.Json.JsonDocument.Parse(e.WebMessageAsJson);
				if (!doc.RootElement.TryGetProperty("thepenHit", out var boxes)) return;

				var list = new List<Rect>();
				foreach (var b in boxes.EnumerateArray())
				{
					list.Add(new Rect(b[0].GetDouble(), b[1].GetDouble(), b[2].GetDouble(), b[3].GetDouble()));
				}
				hitBoxes = list;
			}
			catch (Exception)
			{
				//a message of the page itself, not ours
			}
		}

		/// <summary>
		/// Lets the browser take the mouse only over the parts the page paints.
		/// <paramref name="point"/> is in the coordinates of the canvas window, the page starts at its corner.
		/// </summary>
		public void UpdateHit(Point point)
		{
			if (web == null) return;
			bool hit = hitBoxes.Any(r => r.Contains(point));
			if (web.IsHitTestVisible != hit)
			{
				web.IsHitTestVisible = hit;
			}
		}

		#endregion

		/// <summary>Back to the overlay script.</summary>
		private void ClearHtml()
		{
			if (htmlPath == null) return;
			htmlPath = null;
			WebHost.Visibility = Visibility.Collapsed;
			BindingOperations.ClearAllBindings(WebHost);
			Release();
		}

		/// <summary>
		/// Ends the browser of this overlay to free its memory.
		/// Call it when the overlay is hidden and when the canvas window closes.
		/// </summary>
		public void Release()
		{
			WebHost.Children.Clear();
			web?.Dispose();
			web = null;
			webReady = null;
			hitBoxes = new();
		}

		#endregion

		public void Apply(string path)
		{
			ClearHtml();
			try
			{
				path = Global.FindDataFile(path);
				if (path != null)
				{
					//images in the script are relative to the script file
					scriptFolder = System.IO.Path.GetDirectoryName(path);
					var lines = System.IO.File.ReadAllLines(path);
					var items = OverlayScript.Parse(lines);
					this.Apply(items);
				}
			}
			catch(Exception e)
			{
				MessageBox.Show(e.ToString());
			}
		}

		//text to object
		public void Apply(List<Dictionary<string, OverlayScript.Prop>> items)
		{
			textList = new();
			variables = new();
			MainGrid.Children.Clear();
			VariableStackPanel.Children.Clear();

			foreach (var item in items)
			{
				var kind = item["kind"];
				if (kind == "image")
				{
					var e = GetImage(item);
					MainGrid.Children.Add(e);
				}
				else if (kind == "text")
				{
					var e = GetText(item);
					MainGrid.Children.Add(e);
				}
			}

			foreach (var (name, val) in variables)
			{
				StackPanel stackPanel = new()
				{
					Orientation = Orientation.Horizontal,
					Margin = new Thickness(0, 0, 0, 4)
				};

				TextBlock block = new()
				{
					Width = 200,
					VerticalAlignment = VerticalAlignment.Center,
					Text = name
				};

				TextBox box = new()
				{
					Height = 20,
					Width = 200
				};
				box.TextChanged += new TextChangedEventHandler((object sender, TextChangedEventArgs args) =>
				{
					variables[name] = (sender as TextBox).Text;
				});
				box.KeyDown += Box_KeyDown;

				stackPanel.Children.Add(block);
				stackPanel.Children.Add(box);
				VariableStackPanel.Children.Add(stackPanel);

			}
		}

		private void Box_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				showMain();
			}
			
		}

		private TextBlock GetText(Dictionary<string, OverlayScript.Prop> item)
		{
			TextBlock text = new();
			foreach (var pair in item)
			{
				var key = pair.Key;
				var prop = pair.Value;
				if (key == "background")
				{
					text.Background = prop;
				}
				else if (key == "size")
				{
					text.FontSize = prop;
				}
				else if (key == "font")
				{
					text.FontFamily = new FontFamily(prop);
				}
				else if (key == "color")
				{
					text.Foreground = prop;
				}
				else if (key == "text")
				{
					textList.Add((text, parseText(prop)));
				}
			}

			SetCommonProperty(text, item);

			return text;
		}

		private Image GetImage(Dictionary<string, OverlayScript.Prop> item)
		{
			Image image = new();
			foreach (var pair in item)
			{
				var key = pair.Key;
				var prop = pair.Value;
				if (key == "path")
				{
					string imagePath = ((string)prop).Trim('"');
					if (scriptFolder != null && !System.IO.Path.IsPathRooted(imagePath) && !imagePath.Contains("://"))
					{
						imagePath = System.IO.Path.Combine(scriptFolder, imagePath);
					}

					image.Source = new BitmapImage(new Uri(imagePath, UriKind.RelativeOrAbsolute))
					{
						CacheOption = BitmapCacheOption.OnLoad	
					};
				}
			}

			SetCommonProperty(image, item);
			RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);


			return image;
		}

		private void SetCommonProperty(FrameworkElement element, Dictionary<string, OverlayScript.Prop> item)
		{
			foreach (var pair in item)
			{
				var key = pair.Key;
				var prop = pair.Value;
				
				if (key == "width")
				{
					element.Width = prop;
				}
				else if (key == "height")
				{
					element.Height = prop;
				}
				else if (key == "margin")
				{
					if (prop.Count == 1)
					{
						element.Margin = new Thickness((double)prop);
					}
					else
					{
						List<double> margin = prop;
						element.Margin = new Thickness(margin[0], margin[1], margin[2], margin[3]);
					}
				}
				else if (key == "halign")
				{
					element.HorizontalAlignment = prop;
				}
				else if (key == "valign")
				{
					element.VerticalAlignment = prop;
				}
				else if (key == "opacity")
				{
					element.Opacity = prop;
				}
			}
		}

		private List<(int, string)> parseText(string line)
		{
			line = line.Replace("\"", "");
			List<(int, string)> res = new();
			int mod = 0;
			string word = "";
			for (int i = 0; i < line.Length; i++)
			{
				if (mod == 0)
				{
					if (line[i] == '$')
					{
						res.Add((mod, word));
						mod = 1;
						word = "";
					}
					else if (line[i] == '%')
					{
						res.Add((mod, word));
						mod = 2;
						word = "";
					}
					else
					{
						word += line[i];
					}
				}
				else if (mod == 1)
				{
					if (line[i] == '$')
					{
						res.Add((mod, word));
						mod = 0;
						//the same variable can be used more than once
						variables[word] = "";
						word = "";
					}
					else
					{
						word += line[i];
					}
				}
				else if (mod == 2)
				{
					if (line[i] == '%')
					{
						res.Add((mod, word));
						mod = 0;
						word = "";
					}
					else
					{
						word += line[i];
					}
				}
			}
			res.Add((mod, word));

			return res;
		}

		public void Show()
		{
			if (variables == null) return;
			if (variables.Count > 0)
			{
				MainGrid.Visibility = Visibility.Collapsed;
				VarGrid.Visibility = Visibility.Visible;
				var first = VariableStackPanel.Children[0] as StackPanel;
				var input = (first.Children[1] as TextBox);
				(Application.Current.MainWindow as MainWindow).GetCanvasActivate();
                input.Focus();

			}
			else
			{
				showMain();
			}
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			showMain();
		}

		private void showMain()
		{
			MainGrid.Visibility = Visibility.Visible;
			VarGrid.Visibility = Visibility.Collapsed;
		}
	}
}
