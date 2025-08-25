using System;
using System.Windows.Controls;

namespace TennisHighlightsGUI
{
	// Token: 0x02000015 RID: 21
	public static class Switcher
	{
		// Token: 0x06000105 RID: 261 RVA: 0x00005221 File Offset: 0x00003421
		public static void Switch(UserControl newPage)
		{
			Switcher.pageSwitcher.Navigate(newPage);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000522E File Offset: 0x0000342E
		public static void Switch(UserControl newPage, object state)
		{
			Switcher.pageSwitcher.Navigate(newPage, state);
		}

		// Token: 0x04000079 RID: 121
		public static PageSwitcher pageSwitcher;
	}
}
