using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;

namespace TennisHighlightsGUI
{
	// Token: 0x0200000E RID: 14
	public class RallyGraphWindow : Window, IComponentConnector
	{
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600009F RID: 159 RVA: 0x0000409F File Offset: 0x0000229F
		public RallyGraphViewModel RallyGraphViewModel { get; }

		// Token: 0x060000A0 RID: 160 RVA: 0x000040A7 File Offset: 0x000022A7
		public RallyGraphWindow(RallyGraphViewModel rallyGraphViewModel)
		{
			this.RallyGraphViewModel = rallyGraphViewModel;
			base.DataContext = this.RallyGraphViewModel;
			this.InitializeComponent();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000040C8 File Offset: 0x000022C8
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.8.0.0")]
		public void InitializeComponent()
		{
			if (this._contentLoaded)
			{
				return;
			}
			this._contentLoaded = true;
			Uri resourceLocater = new Uri("/TennisHighlightsGUI;component/rallygraph/rallygraphwindow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocater);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000040F8 File Offset: 0x000022F8
		[DebuggerNonUserCode]
		[GeneratedCode("PresentationBuildTasks", "4.8.0.0")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IComponentConnector.Connect(int connectionId, object target)
		{
			this._contentLoaded = true;
		}

		// Token: 0x04000050 RID: 80
		private bool _contentLoaded;
	}
}
