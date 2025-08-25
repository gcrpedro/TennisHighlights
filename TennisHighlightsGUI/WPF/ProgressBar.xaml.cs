using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace TennisHighlightsGUI.WPF
{
	// Token: 0x0200001C RID: 28
	public partial class ProgressBar : UserControl
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000126 RID: 294 RVA: 0x000057E9 File Offset: 0x000039E9
		// (set) Token: 0x06000127 RID: 295 RVA: 0x000057FB File Offset: 0x000039FB
		public string ProgressDetails
		{
			get
			{
				return (string)base.GetValue(ProgressBar.ProgressDetailsProperty);
			}
			set
			{
				base.SetValue(ProgressBar.ProgressDetailsProperty, value);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00005809 File Offset: 0x00003A09
		// (set) Token: 0x06000129 RID: 297 RVA: 0x0000581B File Offset: 0x00003A1B
		public int ProgressPercent
		{
			get
			{
				return (int)base.GetValue(ProgressBar.ProgressPercentProperty);
			}
			set
			{
				base.SetValue(ProgressBar.ProgressPercentProperty, value);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600012A RID: 298 RVA: 0x0000582E File Offset: 0x00003A2E
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00005840 File Offset: 0x00003A40
		public TimeSpan RemainingSeconds
		{
			get
			{
				return (TimeSpan)base.GetValue(ProgressBar.RemainingSecondsProperty);
			}
			set
			{
				base.SetValue(ProgressBar.RemainingSecondsProperty, value);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00005853 File Offset: 0x00003A53
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00005865 File Offset: 0x00003A65
		public TimeSpan ElapsedSeconds
		{
			get
			{
				return (TimeSpan)base.GetValue(ProgressBar.ElapsedSecondsProperty);
			}
			set
			{
				base.SetValue(ProgressBar.ElapsedSecondsProperty, value);
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00005878 File Offset: 0x00003A78
		private void ProgressDetailsPropertyChanged(string progressDetails)
		{
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000587A File Offset: 0x00003A7A
		private static void ProgressDetailsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ProgressBar)d).ProgressDetailsPropertyChanged((string)e.NewValue);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005893 File Offset: 0x00003A93
		private void ProgressPercentPropertyChanged(int progressPercent)
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005895 File Offset: 0x00003A95
		private static void ProgressPercentPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ProgressBar)d).ProgressPercentPropertyChanged((int)e.NewValue);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000058AE File Offset: 0x00003AAE
		private void RemainingSecondsPropertyChanged(TimeSpan remainingSecond)
		{
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000058B0 File Offset: 0x00003AB0
		private static void RemainingSecondsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ProgressBar)d).RemainingSecondsPropertyChanged((TimeSpan)e.NewValue);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000058C9 File Offset: 0x00003AC9
		private void ElapsedSecondsPropertyChanged(TimeSpan remainingSecond)
		{
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000058CB File Offset: 0x00003ACB
		private static void ElapsedSecondsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ProgressBar)d).ElapsedSecondsPropertyChanged((TimeSpan)e.NewValue);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000058E4 File Offset: 0x00003AE4
		public ProgressBar()
		{
			this.InitializeComponent();
		}

		// Token: 0x04000080 RID: 128
		public static readonly DependencyProperty ProgressDetailsProperty = DependencyProperty.Register("ProgressDetails", typeof(string), typeof(ProgressBar), new PropertyMetadata(string.Empty, new PropertyChangedCallback(ProgressBar.ProgressDetailsPropertyChanged)));

		// Token: 0x04000081 RID: 129
		public static readonly DependencyProperty ProgressPercentProperty = DependencyProperty.Register("ProgressPercent", typeof(int), typeof(ProgressBar), new PropertyMetadata(0, new PropertyChangedCallback(ProgressBar.ProgressPercentPropertyChanged)));

		// Token: 0x04000082 RID: 130
		public static readonly DependencyProperty RemainingSecondsProperty = DependencyProperty.Register("RemainingSeconds", typeof(TimeSpan), typeof(ProgressBar), new PropertyMetadata(TimeSpan.FromSeconds(0.0), new PropertyChangedCallback(ProgressBar.RemainingSecondsPropertyChanged)));

		// Token: 0x04000083 RID: 131
		public static readonly DependencyProperty ElapsedSecondsProperty = DependencyProperty.Register("ElapsedSeconds", typeof(TimeSpan), typeof(ProgressBar), new PropertyMetadata(TimeSpan.FromSeconds(0.0), new PropertyChangedCallback(ProgressBar.ElapsedSecondsPropertyChanged)));
	}
}
