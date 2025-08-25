using System;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Timers;
using System.Windows;
using System.Windows.Media.Imaging;
using TennisHighlights.Utils;

namespace TennisHighlightsGUI
{
	// Token: 0x02000005 RID: 5
	public abstract class VideoConversionScreenViewModel : ViewModelBase
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002601 File Offset: 0x00000801
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002609 File Offset: 0x00000809
		public BitmapImage PreviewImage
		{
			get
			{
				return this._previewImage;
			}
			set
			{
				if (this._previewImage != value)
				{
					this._previewImage = value;
					base.OnPropertyChanged("PreviewImage");
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002626 File Offset: 0x00000826
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000262E File Offset: 0x0000082E
		public bool IsConverting
		{
			get
			{
				return this._isConverting;
			}
			set
			{
				if (this._isConverting != value)
				{
					this._isConverting = value;
					base.OnPropertyChanged("IsConverting");
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000024 RID: 36 RVA: 0x0000264B File Offset: 0x0000084B
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002653 File Offset: 0x00000853
		public int ProgressPercent
		{
			get
			{
				return this._progressPercent;
			}
			private set
			{
				if (this._progressPercent != value)
				{
					this._progressPercent = value;
					base.OnPropertyChanged("ProgressPercent");
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002670 File Offset: 0x00000870
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002678 File Offset: 0x00000878
		public string ProgressDetails
		{
			get
			{
				return this._progressDetails;
			}
			private set
			{
				if (this._progressDetails != value)
				{
					this._progressDetails = value;
					base.OnPropertyChanged("ProgressDetails");
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000269A File Offset: 0x0000089A
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000026A2 File Offset: 0x000008A2
		public TimeSpan RemainingSeconds
		{
			get
			{
				return this._remainingSeconds;
			}
			private set
			{
				if (this._remainingSeconds != value)
				{
					this._remainingSeconds = value;
					base.OnPropertyChanged("RemainingSeconds");
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000026C4 File Offset: 0x000008C4
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000026CC File Offset: 0x000008CC
		public TimeSpan ElapsedSeconds
		{
			get
			{
				return this._elapsedSeconds;
			}
			private set
			{
				if (this._elapsedSeconds != value)
				{
					this._elapsedSeconds = value;
					base.OnPropertyChanged("ElapsedSeconds");
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000026EE File Offset: 0x000008EE
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000026F6 File Offset: 0x000008F6
		public bool RequestedCancel { get; private set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000026FF File Offset: 0x000008FF
		public Command OpenLogCommand { get; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002707 File Offset: 0x00000907
		public Command ConvertCommand { get; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000030 RID: 48 RVA: 0x0000270F File Offset: 0x0000090F
		public Command CancelConversionCommand { get; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000031 RID: 49
		public abstract bool CanConvert { get; }

		// Token: 0x06000032 RID: 50 RVA: 0x00002718 File Offset: 0x00000918
		public VideoConversionScreenViewModel()
		{
			this._updateRemainingSecondsTimer.Elapsed += this._updateRemainingSecondsTimer_Elapsed;
			this.OpenLogCommand = new Command(delegate(object param)
			{
				Process.Start("notepad.exe", Logger.LogPath);
			}, null);
			this.ConvertCommand = new Command(delegate(object param)
			{
				try
				{
					this.ProgressDetails = "Initializing...";
					this.ElapsedSeconds = TimeSpan.Zero;
					this.IsConverting = true;
					this.ConvertInternal(param);
				}
				catch (Exception e)
				{
					MessageBox.Show("An error has been encountered in the conversion:\n\n" + e.ToString());
				}
			}, null);
			this.CancelConversionCommand = new Command(delegate(object param)
			{
				this.ProgressDetails = "Canceling...";
				this.RequestedCancel = true;
			}, null);
		}

		// Token: 0x06000033 RID: 51
		protected abstract void ConvertInternal(object param);

		// Token: 0x06000034 RID: 52 RVA: 0x000027D0 File Offset: 0x000009D0
		protected void CancelRequestHandled()
		{
			this.RequestedCancel = false;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000027DC File Offset: 0x000009DC
		protected void SendProgressInfo(string details, int percent, double elapsedSeconds)
		{
			double remainingSeconds = ((percent > 0) ? (elapsedSeconds / ((double)percent / 100.0) - elapsedSeconds) : 0.0);
			this.SendProgressInfo(new ProgressInfo(null, percent, details, remainingSeconds));
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002818 File Offset: 0x00000A18
		protected void SendProgressInfo(ProgressInfo progressInfo)
		{
			this.ProgressPercent = progressInfo.ProgressPercent;
			this.ProgressDetails = progressInfo.ProgressDetails;
			this.RemainingSeconds = TimeSpan.FromSeconds(progressInfo.RemainingSeconds);
			if (progressInfo.PreviewImage != null)
			{
				delegate
				{
					this.PreviewImage = WPFUtils.BitmapToImageSource(progressInfo.PreviewImage);
					progressInfo.PreviewImage.Dispose();
				}.ExecuteOnUIThread();
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002890 File Offset: 0x00000A90
		public void PlayConversionOverSound()
		{
			string basePath = AppDomain.CurrentDomain.BaseDirectory;
			SoundPlayer soundPlayer = new SoundPlayer();
			soundPlayer.SoundLocation = Path.Combine(basePath, "./ConversionOver.wav");
			soundPlayer.Load();
			soundPlayer.Play();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000028CC File Offset: 0x00000ACC
		private void _updateRemainingSecondsTimer_Elapsed(object sender, ElapsedEventArgs e)
		{
			if (this.IsConverting)
			{
				if (this.RemainingSeconds.TotalSeconds > 1.0)
				{
					this.RemainingSeconds -= TimeSpan.FromSeconds(1.0);
				}
				this.ElapsedSeconds += TimeSpan.FromSeconds(1.0);
			}
		}

		// Token: 0x0400000F RID: 15
		private readonly Timer _updateRemainingSecondsTimer = new Timer
		{
			Interval = 1000.0,
			AutoReset = true,
			Enabled = true
		};

		// Token: 0x04000010 RID: 16
		private BitmapImage _previewImage;

		// Token: 0x04000011 RID: 17
		private bool _isConverting;

		// Token: 0x04000012 RID: 18
		private int _progressPercent;

		// Token: 0x04000013 RID: 19
		private string _progressDetails = "Not started";

		// Token: 0x04000014 RID: 20
		private TimeSpan _remainingSeconds;

		// Token: 0x04000015 RID: 21
		private TimeSpan _elapsedSeconds;
	}
}
