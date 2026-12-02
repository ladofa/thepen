using System;
using System.Windows.Forms;

namespace ThePen
{
	/// <summary>
	/// Icon of ThePen in the system tray (notification area).
	/// Click: show or hide the tool bar. Right click: menu.
	/// </summary>
	internal sealed class TrayIcon : IDisposable
	{
		private readonly MainWindow main;
		private readonly NotifyIcon icon;
		private readonly ToolStripMenuItem toolBarItem;

		public TrayIcon(MainWindow main)
		{
			this.main = main;

			var menu = new ContextMenuStrip();
			toolBarItem = new ToolStripMenuItem(Lang.T("Hide Tool Bar"), null, (s, e) => main.ToggleToolBar());
			menu.Items.Add(toolBarItem);
			menu.Items.Add(new ToolStripMenuItem(Lang.T("Settings"), null, (s, e) => main.OpenSettings()));
			menu.Items.Add(new ToolStripMenuItem(Lang.T("About"), null, (s, e) => main.ShowAbout()));
			menu.Items.Add(new ToolStripSeparator());
			menu.Items.Add(new ToolStripMenuItem(Lang.T("Exit"), null, (s, e) => main.Close()));
			menu.Opening += (s, e) => Update();

			icon = new NotifyIcon
			{
				Text = "ThePen",
				Icon = LoadIcon(),
				ContextMenuStrip = menu,
				Visible = true,
			};
			icon.MouseClick += (s, e) =>
			{
				if (e.Button == MouseButtons.Left)
				{
					main.ToggleToolBar();
				}
			};
		}

		private static System.Drawing.Icon LoadIcon()
		{
			var info = System.Windows.Application.GetResourceStream(new Uri("pack://application:,,,/Template.ico"));
			using var stream = info.Stream;
			return new System.Drawing.Icon(stream, SystemInformation.SmallIconSize);
		}

		/// <summary>Menu text follows the state of the tool bar.</summary>
		public void Update()
		{
			toolBarItem.Text = main.IsToolBarShown ? Lang.T("Hide Tool Bar") : Lang.T("Show Tool Bar");
		}

		public void Dispose()
		{
			icon.Visible = false;
			icon.Dispose();
		}
	}
}
