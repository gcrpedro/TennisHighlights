using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TennisHighlightsGUI
{
	// Token: 0x02000016 RID: 22
	public class ViewModelBase : INotifyPropertyChanged
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000107 RID: 263 RVA: 0x0000523C File Offset: 0x0000343C
		// (remove) Token: 0x06000108 RID: 264 RVA: 0x00005274 File Offset: 0x00003474
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x06000109 RID: 265 RVA: 0x000052A9 File Offset: 0x000034A9
		public void OnPropertyChanged([CallerMemberName] string propertyName = "")
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged == null)
			{
				return;
			}
			propertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
