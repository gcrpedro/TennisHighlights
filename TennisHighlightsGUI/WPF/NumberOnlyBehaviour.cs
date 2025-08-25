using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TennisHighlightsGUI.WPF
{
	// Token: 0x0200001A RID: 26
	public static class NumberOnlyBehaviour
	{
		// Token: 0x0600011A RID: 282 RVA: 0x0000558E File Offset: 0x0000378E
		public static bool GetIsEnabled(Control o)
		{
			return (bool)o.GetValue(NumberOnlyBehaviour.IsEnabledProperty);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000055A0 File Offset: 0x000037A0
		public static void SetIsEnabled(Control o, bool value)
		{
			o.SetValue(NumberOnlyBehaviour.IsEnabledProperty, value);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x000055B4 File Offset: 0x000037B4
		private static void OnValueChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
		{
			Control uiElement = dependencyObject as Control;
			if (uiElement == null)
			{
				return;
			}
			if (e.NewValue is bool && (bool)e.NewValue)
			{
				uiElement.PreviewTextInput += NumberOnlyBehaviour.OnTextInput;
				uiElement.PreviewKeyDown += NumberOnlyBehaviour.OnPreviewKeyDown;
				DataObject.AddPastingHandler(uiElement, new DataObjectPastingEventHandler(NumberOnlyBehaviour.OnPaste));
				return;
			}
			uiElement.PreviewTextInput -= NumberOnlyBehaviour.OnTextInput;
			uiElement.PreviewKeyDown -= NumberOnlyBehaviour.OnPreviewKeyDown;
			DataObject.RemovePastingHandler(uiElement, new DataObjectPastingEventHandler(NumberOnlyBehaviour.OnPaste));
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00005655 File Offset: 0x00003855
		private static void OnTextInput(object sender, TextCompositionEventArgs e)
		{
			if (e.Text.Any((char c) => !char.IsDigit(c)))
			{
				e.Handled = true;
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000568A File Offset: 0x0000388A
		private static void OnPreviewKeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Space)
			{
				e.Handled = true;
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000056A0 File Offset: 0x000038A0
		private static void OnPaste(object sender, DataObjectPastingEventArgs e)
		{
			if (e.DataObject.GetDataPresent(DataFormats.Text))
			{
				if (Convert.ToString(e.DataObject.GetData(DataFormats.Text)).Trim().Any((char c) => !char.IsDigit(c)))
				{
					e.CancelCommand();
					return;
				}
			}
			else
			{
				e.CancelCommand();
			}
		}

		// Token: 0x0400007C RID: 124
		public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(NumberOnlyBehaviour), new UIPropertyMetadata(false, new PropertyChangedCallback(NumberOnlyBehaviour.OnValueChanged)));
	}
}
