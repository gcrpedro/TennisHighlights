using System;
using System.Globalization;
using System.Windows.Data;

namespace TennisHighlightsGUI.WPF
{
	// Token: 0x02000019 RID: 25
	[ValueConversion(typeof(bool), typeof(bool))]
	public class BoolToNotBoolConverter : IValueConverter
	{
		// Token: 0x06000117 RID: 279 RVA: 0x00005552 File Offset: 0x00003752
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (targetType != typeof(bool))
			{
				throw new InvalidOperationException("The target must be a boolean");
			}
			return !(bool)value;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000557F File Offset: 0x0000377F
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotSupportedException();
		}
	}
}
