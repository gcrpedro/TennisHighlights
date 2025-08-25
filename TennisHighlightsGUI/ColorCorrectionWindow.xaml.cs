using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;

namespace TennisHighlightsGUI
{
	// Token: 0x02000004 RID: 4
	public partial class ColorCorrectionWindow : Window
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002598 File Offset: 0x00000798
		public ColorCorrectionViewModel ViewModel { get; }

		// Token: 0x0600001D RID: 29 RVA: 0x000025A0 File Offset: 0x000007A0
		public ColorCorrectionWindow(MainViewModel mainVM)
		{
			this.ViewModel = new ColorCorrectionViewModel(mainVM);
			base.DataContext = this.ViewModel;
			this.InitializeComponent();
		}
	}
}
