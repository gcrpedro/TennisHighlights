using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Media.Imaging;
using TennisHighlights;
using TennisHighlights.Utils;

namespace TennisHighlightsGUI
{
	// Token: 0x02000003 RID: 3
	public class ColorCorrectionViewModel : ViewModelBase
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002076 File Offset: 0x00000276
		public MainViewModel MainVM { get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000207E File Offset: 0x0000027E
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002086 File Offset: 0x00000286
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020A3 File Offset: 0x000002A3
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000020AB File Offset: 0x000002AB
		public string StatusText
		{
			get
			{
				return this._statusText;
			}
			set
			{
				if (this._statusText != value)
				{
					this._statusText = value;
					base.OnPropertyChanged("StatusText");
				}
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020CD File Offset: 0x000002CD
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000020D5 File Offset: 0x000002D5
		public int SampleFrameIndex
		{
			get
			{
				return this._sampleFrameIndex;
			}
			set
			{
				if (this._sampleFrameIndex != value)
				{
					this._sampleFrameIndex = value;
					base.OnPropertyChanged("SampleFrameIndex");
				}
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020F2 File Offset: 0x000002F2
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002109 File Offset: 0x00000309
		public int Brightness
		{
			get
			{
				return this.MainVM.ChosenFileLog.CCSettings.Brightness;
			}
			set
			{
				if (this.MainVM.ChosenFileLog.CCSettings.Brightness != value)
				{
					this.MainVM.ChosenFileLog.CCSettings.Brightness = value;
					base.OnPropertyChanged("Brightness");
				}
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x0600000E RID: 14 RVA: 0x0000215B File Offset: 0x0000035B
		public int Saturation
		{
			get
			{
				return this.MainVM.ChosenFileLog.CCSettings.Saturation;
			}
			set
			{
				if (this.MainVM.ChosenFileLog.CCSettings.Saturation != value)
				{
					this.MainVM.ChosenFileLog.CCSettings.Saturation = value;
					base.OnPropertyChanged("Saturation");
				}
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002196 File Offset: 0x00000396
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000021AD File Offset: 0x000003AD
		public int Contrast
		{
			get
			{
				return this.MainVM.ChosenFileLog.CCSettings.Contrast;
			}
			set
			{
				if (this.MainVM.ChosenFileLog.CCSettings.Contrast != value)
				{
					this.MainVM.ChosenFileLog.CCSettings.Contrast = value;
					base.OnPropertyChanged("Contrast");
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000021E8 File Offset: 0x000003E8
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000021FC File Offset: 0x000003FC
		public bool UseColorCorrection
		{
			get
			{
				return this.MainVM.ChosenFileLog.UseColorCorrection;
			}
			set
			{
				if (this.MainVM.ChosenFileLog.UseColorCorrection != value)
				{
					this.MainVM.ChosenFileLog.UseColorCorrection = value;
					this.MainVM.ChosenFileLog.SaveColorSettings();
					base.OnPropertyChanged("UseColorCorrection");
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002248 File Offset: 0x00000448
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000225F File Offset: 0x0000045F
		public int ToneColor
		{
			get
			{
				return this.MainVM.ChosenFileLog.CCSettings.ToneColor;
			}
			set
			{
				if (this.MainVM.ChosenFileLog.CCSettings.ToneColor != value)
				{
					this.MainVM.ChosenFileLog.CCSettings.ToneColor = value;
					base.OnPropertyChanged("ToneColor");
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000229A File Offset: 0x0000049A
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000022B1 File Offset: 0x000004B1
		public int WarmColor
		{
			get
			{
				return this.MainVM.ChosenFileLog.CCSettings.WarmColor;
			}
			set
			{
				if (this.MainVM.ChosenFileLog.CCSettings.WarmColor != value)
				{
					this.MainVM.ChosenFileLog.CCSettings.WarmColor = value;
					base.OnPropertyChanged("WarmColor");
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000022EC File Offset: 0x000004EC
		public ColorCorrectionViewModel(MainViewModel mainVM)
		{
			this.MainVM = mainVM;
			this.UpdateSampleFrame(true);
			this._previewUpdateTimer.Elapsed += this.PreviewUpdateTimer_Elapsed;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002364 File Offset: 0x00000564
		private void PreviewUpdateTimer_Elapsed(object sender, ElapsedEventArgs e)
		{
			this.UpdatePreviewImage(false);
			this.UpdateSampleFrame(false);
			if (!this.MainVM.ChosenFileLog.CCSettings.Equals(this._previewCCSettings) && !this._isSavingSettings)
			{
				this._isSavingSettings = true;
				try
				{
					this.MainVM.ChosenFileLog.SaveColorSettings();
				}
				finally
				{
					this._isSavingSettings = false;
				}
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000023D8 File Offset: 0x000005D8
		private void UpdateSampleFrame(bool firstCall = false)
		{
			if (!this._isUpdatingSampleFrame && ((this._sampleFrameIndex != this._previewFrameIndex) | firstCall))
			{
				this._previewFrameIndex = this._sampleFrameIndex;
				this._isUpdatingSampleFrame = true;
				this.StatusText = "Loading...";
				double sampleTime = (double)this.MainVM.VideoInfo.TotalFrames * ((double)this.SampleFrameIndex / 100.0) / this.MainVM.VideoInfo.FrameRate;
				new Task(delegate
				{
					try
					{
						this._sampleFrame = FFmpegCaller.ExtractSingleFrameAndReturnPath(this.MainVM.ChosenFile, TimeSpan.FromSeconds(sampleTime), 0);
						if (firstCall)
						{
							this.UpdatePreviewImage(true);
						}
					}
					finally
					{
						this.StatusText = "";
						this._isUpdatingSampleFrame = false;
					}
				}).Start();
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000248C File Offset: 0x0000068C
		public void UpdatePreviewImage(bool forceRefresh = false)
		{
			if ((!this._isUpdatingColorCorrection && (this._previewFrameColorCorrectedIndex != this._previewFrameIndex || !this.MainVM.ChosenFileLog.CCSettings.Equals(this._previewCCSettings))) || forceRefresh)
			{
				this._isUpdatingColorCorrection = true;
				this._previewFrameColorCorrectedIndex = this._previewFrameIndex;
				this._previewCCSettings = new ColorCorrectionSettings(this.MainVM.ChosenFileLog.CCSettings);
				new Task(delegate
				{
					try
					{
						if (this._sampleFrame != null)
						{
							Bitmap colorCorrectedBitmap = FFmpegCaller.ColorCorrect(this._sampleFrame, this.MainVM.ChosenFileLog.CCSettings, 5);
							delegate
							{
								this.PreviewImage = WPFUtils.BitmapToImageSource(colorCorrectedBitmap);
							}.ExecuteOnUIThread();
						}
					}
					catch (Exception e)
					{
						Logger.Log(LogType.Error, e.ToString());
					}
					this._isUpdatingColorCorrection = false;
				}).Start();
			}
		}

		// Token: 0x04000002 RID: 2
		private BitmapImage _previewImage;

		// Token: 0x04000003 RID: 3
		private string _sampleFrame;

		// Token: 0x04000004 RID: 4
		private int _previewFrameIndex;

		// Token: 0x04000005 RID: 5
		private int _previewFrameColorCorrectedIndex = int.MinValue;

		// Token: 0x04000006 RID: 6
		private ColorCorrectionSettings _previewCCSettings = new ColorCorrectionSettings();

		// Token: 0x04000007 RID: 7
		private string _statusText;

		// Token: 0x04000008 RID: 8
		private int _sampleFrameIndex;

		// Token: 0x04000009 RID: 9
		private bool _isUpdatingColorCorrection;

		// Token: 0x0400000A RID: 10
		private bool _isUpdatingSampleFrame;

		// Token: 0x0400000B RID: 11
		private readonly Timer _previewUpdateTimer = new Timer
		{
			Interval = 200.0,
			AutoReset = true,
			Enabled = true
		};

		// Token: 0x0400000C RID: 12
		private bool _isSavingSettings;
	}
}
