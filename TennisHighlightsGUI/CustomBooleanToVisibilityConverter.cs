using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace TennisHighlightsGUI
{
	// Token: 0x02000012 RID: 18
	public class CustomBooleanToVisibilityConverter : IValueConverter
	{
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00005099 File Offset: 0x00003299
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000050A1 File Offset: 0x000032A1
		public Visibility True { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000050AA File Offset: 0x000032AA
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000050B2 File Offset: 0x000032B2
		public Visibility False { get; set; }

		// Token: 0x060000FB RID: 251 RVA: 0x000050BB File Offset: 0x000032BB
		public virtual object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return (value is bool && (bool)value) ? this.True : this.False;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000050E0 File Offset: 0x000032E0
		public virtual object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			return value is Visibility && EqualityComparer<Visibility>.Default.Equals((Visibility)value, this.True);
		}
	}
}
