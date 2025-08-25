using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using InWit.WPF.MultiRangeSlider;

namespace TennisHighlightsGUI
{
	// Token: 0x0200000F RID: 15
	public partial class RallySelectionView : UserControl
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00004101 File Offset: 0x00002301
		public RallySelectionViewModel RallySelectionViewModel { get; }

		// Token: 0x060000A4 RID: 164 RVA: 0x00004109 File Offset: 0x00002309
		public RallySelectionView(RallySelectionViewModel rallyVM)
		{
			this.RallySelectionViewModel = rallyVM;
			base.DataContext = this.RallySelectionViewModel;
			this.InitializeComponent();
			this.RallySelectionViewModel.SetPlayer(this.mePlayer, this.multiSlider);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004141 File Offset: 0x00002341
		private void WitMultiRangeSlider_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			this.RallySelectionViewModel.BeganDraggingStopSlider();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000414F File Offset: 0x0000234F
		private void WitMultiRangeSlider_PreviewMouseUp(object sender, MouseButtonEventArgs e)
		{
			this.RallySelectionViewModel.StoppedDraggingStopSlider();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000415C File Offset: 0x0000235C
		private void WitMultiRangeSliderItem_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			this.RallySelectionViewModel.BeganDraggingStartSlider();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000416A File Offset: 0x0000236A
		private void WitMultiRangeSliderItem_PreviewMouseUp(object sender, MouseButtonEventArgs e)
		{
			this.RallySelectionViewModel.StoppedDraggingStartSlider();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004177 File Offset: 0x00002377
		private void WitMultiRangeSliderItem_PreviewMouseDown_1(object sender, MouseButtonEventArgs e)
		{
			this.RallySelectionViewModel.BeganDraggingCurrentSlider();
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004185 File Offset: 0x00002385
		private void WitMultiRangeSliderItem_PreviewMouseUp_1(object sender, MouseButtonEventArgs e)
		{
			this.RallySelectionViewModel.StoppedDraggingCurrentSlider();
		}
	}
}
