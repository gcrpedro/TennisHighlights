using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using TennisHighlights.Utils;
using TennisHighlightsGUI.WPF;

namespace TennisHighlightsGUI
{
	// Token: 0x02000014 RID: 20
	public class PageSwitcher : Window, IComponentConnector
	{
		// Token: 0x060000FF RID: 255 RVA: 0x00005110 File Offset: 0x00003310
		public PageSwitcher()
		{
			AppDomain.CurrentDomain.UnhandledException += PageSwitcher.CurrentDomain_UnhandledException;
			Logger.Log(LogType.Information, "App started.");
			PageSwitchViewModel viewModel = new PageSwitchViewModel(640);
			base.DataContext = viewModel;
			this.InitializeComponent();
			Switcher.pageSwitcher = this;
			MainWindow mainWindow = new MainWindow(null);
			base.Closing += mainWindow.MainWindow_Closing;
			Switcher.Switch(mainWindow);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005181 File Offset: 0x00003381
		private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
		{
			Logger.Log(LogType.Error, "Unhandled exception: " + e.ExceptionObject.ToString());
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000519E File Offset: 0x0000339E
		public void Navigate(UserControl nextPage)
		{
			base.Content = nextPage;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000051A8 File Offset: 0x000033A8
		public void Navigate(UserControl nextPage, object state)
		{
			base.Content = nextPage;
			ISwitchable s = nextPage as ISwitchable;
			if (s != null)
			{
				s.UtilizeState(state);
				return;
			}
			throw new ArgumentException("NextPage is not ISwitchable! " + nextPage.Name.ToString());
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000051E8 File Offset: 0x000033E8
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.8.0.0")]
		public void InitializeComponent()
		{
			if (this._contentLoaded)
			{
				return;
			}
			this._contentLoaded = true;
			Uri resourceLocater = new Uri("/TennisHighlightsGUI;component/wpf/pageswitcher.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocater);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00005218 File Offset: 0x00003418
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.8.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			this._contentLoaded = true;
		}

		// Token: 0x04000078 RID: 120
		private bool _contentLoaded;
	}
}
