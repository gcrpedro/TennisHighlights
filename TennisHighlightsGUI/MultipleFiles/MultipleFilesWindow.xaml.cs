using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;

namespace TennisHighlightsGUI.MultipleFiles
{
	// Token: 0x0200001E RID: 30
	public partial class MultipleFilesWindow : Window
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00006161 File Offset: 0x00004361
		public MultipleFilesViewModel ViewModel { get; }

		// Token: 0x0600015E RID: 350 RVA: 0x00006169 File Offset: 0x00004369
		public MultipleFilesWindow(MainViewModel mainVM)
		{
			this.ViewModel = new MultipleFilesViewModel(mainVM);
			base.DataContext = this.ViewModel;
			this.InitializeComponent();
		}
	}
}
