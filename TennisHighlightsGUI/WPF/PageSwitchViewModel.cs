using System;

namespace TennisHighlightsGUI.WPF
{
	// Token: 0x0200001B RID: 27
	public class PageSwitchViewModel : ViewModelBase
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00005748 File Offset: 0x00003948
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00005750 File Offset: 0x00003950
		public int Width
		{
			get
			{
				return this._width;
			}
			set
			{
				if (this._width != value)
				{
					this._width = value;
					base.OnPropertyChanged("Width");
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000576D File Offset: 0x0000396D
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00005778 File Offset: 0x00003978
		public int Height
		{
			get
			{
				return this._height;
			}
			set
			{
				if (this._height != value)
				{
					this._height = value;
					int newWidth = (int)Math.Round((double)this._height * 1.8028169014084507);
					if (Math.Abs(this._width - newWidth) > 3)
					{
						this._width = newWidth;
						base.OnPropertyChanged("Width");
					}
					base.OnPropertyChanged("Height");
				}
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000057DA File Offset: 0x000039DA
		public PageSwitchViewModel(int height)
		{
			this.Height = height;
		}

		// Token: 0x0400007D RID: 125
		private const double _aspectRatio = 1.8028169014084507;

		// Token: 0x0400007E RID: 126
		private int _width;

		// Token: 0x0400007F RID: 127
		private int _height;
	}
}
