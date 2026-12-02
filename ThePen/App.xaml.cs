using System;
using System.Threading;
using System.Windows;

namespace ThePen
{
	/// <summary>
	/// Interaction logic for App.xaml
	/// </summary>
	public partial class App : System.Windows.Application
	{
		//held while ThePen runs, a second start finds it and only wakes the first one up
		private const string MutexName = @"Local\ThePen.SingleInstance";
		private const string ShowEventName = @"Local\ThePen.ShowToolBar";

		private static Mutex instanceMutex;
		private static EventWaitHandle showEvent;

		protected override void OnStartup(StartupEventArgs e)
		{
			instanceMutex = new Mutex(true, MutexName, out bool first);
			if (!first)
			{
				//ThePen already runs: show its tool bar and stop here
				try
				{
					using var running = EventWaitHandle.OpenExisting(ShowEventName);
					running.Set();
				}
				catch (Exception)
				{
					//the first one is just starting or closing
				}
				Shutdown();
				return;
			}

			showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
			var listener = new Thread(() =>
			{
				while (showEvent.WaitOne())
				{
					Dispatcher.BeginInvoke(new Action(() => (MainWindow as MainWindow)?.ShowToolBar()));
				}
			})
			{
				IsBackground = true,
				Name = "ThePen second start",
			};
			listener.Start();

			base.OnStartup(e);

			var main = new MainWindow();
			MainWindow = main;
			main.Show();
		}

		protected override void OnExit(ExitEventArgs e)
		{
			base.OnExit(e);
			try
			{
				instanceMutex?.ReleaseMutex();
			}
			catch (Exception)
			{
				//not owned (second instance)
			}
		}
	}
}
