using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Shapes;

namespace TennisHighlightsGUI
{
	// Token: 0x02000007 RID: 7
	public partial class MainWindow : UserControl
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600006C RID: 108 RVA: 0x0000365E File Offset: 0x0000185E
		public MainViewModel ViewModel { get; }

		// Token: 0x0600006D RID: 109 RVA: 0x00003666 File Offset: 0x00001866
		public MainWindow(MainViewModel mainVM = null)
		{
			this.ViewModel = mainVM ?? new MainViewModel();
			base.DataContext = this.ViewModel;
			this.InitializeComponent();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003690 File Offset: 0x00001890
		public void MainWindow_Closing(object sender, CancelEventArgs e)
		{
			this.ViewModel.OnClosing();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000036A0 File Offset: 0x000018A0
		private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
		{
			Point location = base.TranslatePoint(new Point(0.0, 0.0), sender as UIElement);
			this.AlignmentLine.Margin = new Thickness(0.0, e.GetPosition(this).Y + location.Y, 0.0, 0.0);
		}
	}
}
