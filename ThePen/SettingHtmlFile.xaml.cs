using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ThePen
{
	/// <summary>
	/// Path of an .html overlay. It is chosen with the file dialog or by dropping the file on the drop box.
	/// Only the file name is shown, the full path is in the tool tip.
	/// </summary>
	public partial class SettingHtmlFile : UserControl
	{
		public SettingHtmlFile()
		{
			InitializeComponent();
			Lang.Apply(this);
		}

		string path = "";

		public string Value
		{
			get => path;
			set
			{
				path = value?.Trim() ?? "";
				NameTextBox.Text = path.Length > 0 ? Path.GetFileName(path) : "";
				//the file really used, also for a relative path such as Overlays\clock.html
				NameTextBox.ToolTip = path.Length > 0 ? (Global.FindDataFile(path) ?? path) : null;
			}
		}

		private static bool IsHtml(string file)
		{
			string ext = Path.GetExtension(file).ToLowerInvariant();
			return ext == ".html" || ext == ".htm";
		}

		private static string GetDroppedHtml(DragEventArgs e)
		{
			if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return null;
			var files = e.Data.GetData(DataFormats.FileDrop) as string[];
			return files?.FirstOrDefault(IsHtml);
		}

		#region drop box

		private void Highlight(bool on)
		{
			DropZone.BorderBrush = on ? Brushes.DodgerBlue : Brushes.Gray;
			DropZone.Background = on ? new SolidColorBrush(Color.FromRgb(0xE3, 0xF0, 0xFF)) : new SolidColorBrush(Color.FromRgb(0xFA, 0xFA, 0xFA));
		}

		private void DropZone_DragEnter(object sender, DragEventArgs e)
		{
			Highlight(GetDroppedHtml(e) != null);
			DropZone_DragOver(sender, e);
		}

		private void DropZone_DragOver(object sender, DragEventArgs e)
		{
			e.Effects = GetDroppedHtml(e) != null ? DragDropEffects.Copy : DragDropEffects.None;
			e.Handled = true;
		}

		private void DropZone_DragLeave(object sender, DragEventArgs e)
		{
			Highlight(false);
		}

		private void DropZone_Drop(object sender, DragEventArgs e)
		{
			Highlight(false);
			string file = GetDroppedHtml(e);
			if (file != null)
			{
				Value = file;
			}
			e.Handled = true;
		}

		#endregion

		private void BrowseButton_Click(object sender, RoutedEventArgs e)
		{
			var dialog = new Microsoft.Win32.OpenFileDialog
			{
				Filter = "HTML (*.html;*.htm)|*.html;*.htm",
			};

			//start where the current file is (a relative path: Documents\ThePen or the program folder),
			//or in Documents\ThePen
			string current = path.Length > 0 ? Global.FindDataFile(path) : null;
			if (current != null)
			{
				dialog.InitialDirectory = Path.GetDirectoryName(current);
			}
			else if (Directory.Exists(Global.DataFolder))
			{
				dialog.InitialDirectory = Global.DataFolder;
			}

			if (dialog.ShowDialog(Window.GetWindow(this)) == true)
			{
				Value = dialog.FileName;
			}
		}

		private void ClearButton_Click(object sender, RoutedEventArgs e)
		{
			Value = "";
		}
	}
}
