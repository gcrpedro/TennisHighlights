using System;

namespace TennisHighlightsGUI.MultipleFiles
{
	// Token: 0x0200001F RID: 31
	public class SingleFileViewModel : ViewModelBase
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000162 RID: 354 RVA: 0x000061D3 File Offset: 0x000043D3
		public string FilePath { get; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000163 RID: 355 RVA: 0x000061DB File Offset: 0x000043DB
		// (set) Token: 0x06000164 RID: 356 RVA: 0x000061E3 File Offset: 0x000043E3
		public string Status
		{
			get
			{
				return this._status;
			}
			set
			{
				if (this._status != value)
				{
					this._status = value;
					base.OnPropertyChanged("Status");
				}
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00006205 File Offset: 0x00004405
		public SingleFileViewModel(string path, string status)
		{
			this.FilePath = path;
			this.Status = status;
		}

		// Token: 0x04000097 RID: 151
		private string _status;
	}
}
