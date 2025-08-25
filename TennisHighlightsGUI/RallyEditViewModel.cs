using System;
using TennisHighlights;

namespace TennisHighlightsGUI
{
	// Token: 0x02000009 RID: 9
	public class RallyEditViewModel : ViewModelBase
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000037DF File Offset: 0x000019DF
		public RallyEditData Data { get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000037E7 File Offset: 0x000019E7
		public string OriginalIndex
		{
			get
			{
				return this.Data.OriginalIndex;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000037F4 File Offset: 0x000019F4
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000037FC File Offset: 0x000019FC
		public int MinStart { get; private set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00003805 File Offset: 0x00001A05
		// (set) Token: 0x0600007E RID: 126 RVA: 0x0000380D File Offset: 0x00001A0D
		public int MaxStop { get; private set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003816 File Offset: 0x00001A16
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00003823 File Offset: 0x00001A23
		public int Start
		{
			get
			{
				return this.Data.Start;
			}
			set
			{
				if (value != this.Data.Start)
				{
					this.Data.Start = value;
					this.UpdateMinStart();
					base.OnPropertyChanged("Start");
					base.OnPropertyChanged("DurationSeconds");
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000385B File Offset: 0x00001A5B
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00003868 File Offset: 0x00001A68
		public int Stop
		{
			get
			{
				return this.Data.Stop;
			}
			set
			{
				if (value != this.Data.Stop)
				{
					this.Data.Stop = value;
					this.UpdateMaxStop();
					base.OnPropertyChanged("Stop");
					base.OnPropertyChanged("DurationSeconds");
				}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000038A0 File Offset: 0x00001AA0
		public TimeSpan DurationSeconds
		{
			get
			{
				return TimeSpan.FromSeconds((double)(this.Stop - this.Start) / this._frameRate);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000038BC File Offset: 0x00001ABC
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000038C9 File Offset: 0x00001AC9
		public bool IsSelected
		{
			get
			{
				return this.Data.IsSelected;
			}
			set
			{
				if (this.Data.IsSelected != value)
				{
					this.Data.IsSelected = value;
					this._onDataModifiedAction();
					base.OnPropertyChanged("IsSelected");
				}
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000038FB File Offset: 0x00001AFB
		private void UpdateMaxStop()
		{
			this.MaxStop = Math.Min(this._lastFrame, this.Data.Stop + this._deltaFrames);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003920 File Offset: 0x00001B20
		private void UpdateMinStart()
		{
			this.MinStart = Math.Max(0, this.Data.Start - this._deltaFrames);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003940 File Offset: 0x00001B40
		public RallyEditViewModel(RallyEditData rallyEditData, int deltaFrames, int lastFrame, double frameRate, Action onDataModifiedAction)
		{
			this._frameRate = frameRate;
			this._onDataModifiedAction = onDataModifiedAction;
			this.Data = rallyEditData;
			this._deltaFrames = deltaFrames;
			this._lastFrame = lastFrame;
			this.UpdateMinStart();
			this.UpdateMaxStop();
		}

		// Token: 0x04000034 RID: 52
		private readonly Action _onDataModifiedAction;

		// Token: 0x04000035 RID: 53
		private readonly int _lastFrame;

		// Token: 0x04000036 RID: 54
		private readonly int _deltaFrames;

		// Token: 0x04000037 RID: 55
		private readonly double _frameRate;
	}
}
