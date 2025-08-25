using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TennisHighlightsGUI.WPF
{
	// Token: 0x02000018 RID: 24
	public class AutoSelectAll
	{
		// Token: 0x0600010E RID: 270 RVA: 0x000053EE File Offset: 0x000035EE
		public static bool GetIsEnabled(DependencyObject obj)
		{
			return (bool)obj.GetValue(AutoSelectAll.IsEnabledProperty);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00005400 File Offset: 0x00003600
		public static void SetIsEnabled(DependencyObject obj, bool value)
		{
			obj.SetValue(AutoSelectAll.IsEnabledProperty, value);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00005414 File Offset: 0x00003614
		private static void ue_Loaded(object sender, RoutedEventArgs e)
		{
			FrameworkElement ue = sender as FrameworkElement;
			if (ue == null)
			{
				return;
			}
			ue.GotFocus += AutoSelectAll.ue_GotFocus;
			ue.GotMouseCapture += AutoSelectAll.ue_GotMouseCapture;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00005450 File Offset: 0x00003650
		private static void ue_Unloaded(object sender, RoutedEventArgs e)
		{
			FrameworkElement ue = sender as FrameworkElement;
			if (ue == null)
			{
				return;
			}
			ue.GotFocus -= AutoSelectAll.ue_GotFocus;
			ue.GotMouseCapture -= AutoSelectAll.ue_GotMouseCapture;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000548C File Offset: 0x0000368C
		private static void ue_GotFocus(object sender, RoutedEventArgs e)
		{
			if (sender is TextBox)
			{
				(sender as TextBox).SelectAll();
			}
			e.Handled = true;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000054A8 File Offset: 0x000036A8
		private static void ue_GotMouseCapture(object sender, MouseEventArgs e)
		{
			if (sender is TextBox)
			{
				(sender as TextBox).SelectAll();
			}
			e.Handled = true;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000054C4 File Offset: 0x000036C4
		private static void IsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			FrameworkElement ue = d as FrameworkElement;
			if (ue == null)
			{
				return;
			}
			if ((bool)e.NewValue)
			{
				ue.Unloaded += AutoSelectAll.ue_Unloaded;
				ue.Loaded += AutoSelectAll.ue_Loaded;
			}
		}

		// Token: 0x0400007B RID: 123
		public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(AutoSelectAll), new UIPropertyMetadata(false, new PropertyChangedCallback(AutoSelectAll.IsEnabledChanged)));
	}
}
