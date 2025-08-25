using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using Accord;
using Microsoft.Win32;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using TennisHighlights;
using TennisHighlights.ImageProcessing;
using TennisHighlights.Rallies;
using TennisHighlights.Utils;
using TennisHighlights.VideoCreation;
using TennisHighlightsGUI.MultipleFiles;

namespace TennisHighlightsGUI
{
	// Token: 0x02000006 RID: 6
	public class MainViewModel : VideoConversionScreenViewModel
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000029A8 File Offset: 0x00000BA8
		// (set) Token: 0x0600003C RID: 60 RVA: 0x000029B0 File Offset: 0x00000BB0
		public TennisHighlightsSettings Settings { get; private set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000029B9 File Offset: 0x00000BB9
		public Command ChooseFileCommand { get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000029C1 File Offset: 0x00000BC1
		public Command MultipleFilesCommand { get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000029C9 File Offset: 0x00000BC9
		public Command ColorCorrectionCommand { get; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000029D1 File Offset: 0x00000BD1
		public Command ChooseOutputFolderCommand { get; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000029D9 File Offset: 0x00000BD9
		public Command OpenOutputFolderCommand { get; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000029E1 File Offset: 0x00000BE1
		public Command OpenChosenFileCommand { get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000029E9 File Offset: 0x00000BE9
		public Command OpenRallyGraphCommand { get; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000029F1 File Offset: 0x00000BF1
		public Command RegenerateRalliesCommand { get; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000029F9 File Offset: 0x00000BF9
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002A01 File Offset: 0x00000C01
		public string OutputFolder
		{
			get
			{
				return this._outputFolder;
			}
			set
			{
				if (this._outputFolder != value)
				{
					this._outputFolder = value;
					base.OnPropertyChanged("OutputFolder");
					base.OnPropertyChanged("CanConvert");
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002A2E File Offset: 0x00000C2E
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002A38 File Offset: 0x00000C38
		public string ChosenFile
		{
			get
			{
				return this._chosenFile;
			}
			set
			{
				if (this._chosenFile != value)
				{
					this._chosenFile = value;
					this.VideoInfo = new VideoInfo(this.ChosenFile);
					ResolutionDependentParameter.SetTargetResolutionHeight((double)this.Settings.General.GetTargetSize(this.VideoInfo).Height);
					FFmpegCaller.VideoInfo = this.VideoInfo;
					base.OnPropertyChanged("ChosenFile");
					base.OnPropertyChanged("CanConvert");
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002AAD File Offset: 0x00000CAD
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002AC0 File Offset: 0x00000CC0
		public int RotationAngle
		{
			get
			{
				ProcessedFileLog chosenFileLog = this.ChosenFileLog;
				if (chosenFileLog == null)
				{
					return 0;
				}
				return chosenFileLog.RotationDegrees;
			}
			set
			{
				if (this.ChosenFileLog != null && this.ChosenFileLog.RotationDegrees != value)
				{
					this.ChosenFileLog.RotationDegrees = value;
					this.ChosenFileLog.SaveRotation();
					base.OnPropertyChanged("RotationAngle");
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002AFA File Offset: 0x00000CFA
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002B02 File Offset: 0x00000D02
		public bool BeepWhenFinished
		{
			get
			{
				return this._beepWhenFinished;
			}
			set
			{
				if (this._beepWhenFinished != value)
				{
					this._beepWhenFinished = value;
					base.OnPropertyChanged("BeepWhenFinished");
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002B1F File Offset: 0x00000D1F
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002B27 File Offset: 0x00000D27
		public ProcessedFileLog ChosenFileLog
		{
			get
			{
				return this._chosenFileLog;
			}
			set
			{
				if (this._chosenFileLog != value)
				{
					this._chosenFileLog = value;
					base.OnPropertyChanged("ChosenFileLog");
					base.OnPropertyChanged("CanRegenerateRallies");
					base.OnPropertyChanged("CanOpenRallyGraph");
					base.OnPropertyChanged("RotationAngle");
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002B65 File Offset: 0x00000D65
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002B6D File Offset: 0x00000D6D
		public VideoInfo VideoInfo { get; private set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002B76 File Offset: 0x00000D76
		public override bool CanConvert
		{
			get
			{
				return !string.IsNullOrEmpty(this.ChosenFile) && !string.IsNullOrEmpty(this.OutputFolder);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002B98 File Offset: 0x00000D98
		public bool CanRegenerateRallies
		{
			get
			{
				if (!this.CanConvert)
				{
					return false;
				}
				ProcessedFileLog chosenFileLog = this.ChosenFileLog;
				if (chosenFileLog == null)
				{
					return false;
				}
				Dictionary<int, List<global::Accord.Point>> balls = chosenFileLog.Balls;
				int? num = ((balls != null) ? new int?(balls.Count) : null);
				int num2 = 500;
				return (num.GetValueOrDefault() > num2) & (num != null);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002BF2 File Offset: 0x00000DF2
		public bool CanOpenRallyGraph
		{
			get
			{
				return !string.IsNullOrEmpty(FileManager.ReadPersistentFile("classifiedRallies.txt")) && this.ChosenFileLog.Balls.Count > 0;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002C1A File Offset: 0x00000E1A
		public bool IsInDebugMode
		{
			get
			{
				return ConditionalCompilation.Debug;
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002C24 File Offset: 0x00000E24
		public MainViewModel()
		{
			this.InitializeSettings();
			FileManager.Initialize(this.Settings.General);
			this.LoadInitialPreviewImage();
			this.MultipleFilesCommand = new Command(delegate(object param)
			{
				if (this._multipleFilesWindow == null || !this._multipleFilesWindow.IsLoaded)
				{
					this._multipleFilesWindow = new MultipleFilesWindow(this);
				}
				this._multipleFilesWindow.WindowState = WindowState.Minimized;
				this._multipleFilesWindow.Show();
				this._multipleFilesWindow.WindowState = WindowState.Normal;
			}, null);
			this.ColorCorrectionCommand = new Command(delegate(object param)
			{
				if (this._colorCorrectionWindow == null || !this._colorCorrectionWindow.IsLoaded)
				{
					this._colorCorrectionWindow = new ColorCorrectionWindow(this);
				}
				this._colorCorrectionWindow.WindowState = WindowState.Minimized;
				this._colorCorrectionWindow.Show();
				this._colorCorrectionWindow.WindowState = WindowState.Normal;
			}, null);
			this.RegenerateRalliesCommand = new Command(delegate(object param)
			{
				if (MessageBox.Show("This will restore all rallies to their original start-stop points from when they were extracted. Are you sure?", "Warning", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
				{
					Task.Run(delegate
					{
						try
						{
							base.IsConverting = true;
							this.RegenerateRallies(0.0);
							this.OnRalliesReady();
						}
						finally
						{
							base.IsConverting = false;
							base.CancelRequestHandled();
						}
					});
				}
			}, null);
			this.OpenRallyGraphCommand = new Command(delegate(object param)
			{
				FileManager.ReadPersistentFile("classifiedRallies.txt");
				List<Rally> rallies = TennisHighlightsEngine.GetRalliesFromBalls(this.Settings, this.ChosenFileLog, null, null);
				rallies = RallyFilter.FilterRalliesByDuration(rallies);
				if (rallies.Count == this.ChosenFileLog.Rallies.Count)
				{
					new RallyGraphWindow(new RallyGraphViewModel(new RallyClassificationData(rallies.Select((Rally r) => new ValueTuple<Rally, bool>(r, this.ChosenFileLog.Rallies[rallies.IndexOf(r)].IsSelected)).ToList<ValueTuple<Rally, bool>>()))).Show();
				}
			}, null);
			this.ChooseFileCommand = new Command(delegate(object param)
			{
				OpenFileDialog openFileDialog = new OpenFileDialog
				{
					Filter = "MP4 Video files (*.mp4) | *.mp4"
				};
				bool? flag = openFileDialog.ShowDialog();
				bool flag2 = true;
				if ((flag.GetValueOrDefault() == flag2) & (flag != null))
				{
					this.SetChosenFileAndLoadImage(openFileDialog.FileName);
				}
			}, null);
			this.OpenOutputFolderCommand = new Command(delegate(object param)
			{
				if (!string.IsNullOrEmpty(this.OutputFolder) && Directory.Exists(this.OutputFolder))
				{
					Process.Start("explorer.exe", this.OutputFolder);
				}
			}, null);
			this.OpenChosenFileCommand = new Command(delegate(object param)
			{
				if (!string.IsNullOrEmpty(this.ChosenFile) && File.Exists(this.ChosenFile))
				{
					Process.Start("explorer.exe", this.ChosenFile);
				}
			}, null);
			this.ChooseOutputFolderCommand = new Command(delegate(object param)
			{
				OpenFileDialog dialog = new OpenFileDialog
				{
					Filter = "Folder | *.folder",
					ValidateNames = false,
					CheckFileExists = false,
					CheckPathExists = true,
					FileName = "Folder Selection."
				};
				bool? flag3 = dialog.ShowDialog();
				bool flag4 = true;
				if ((flag3.GetValueOrDefault() == flag4) & (flag3 != null))
				{
					this.OutputFolder = Path.GetDirectoryName(dialog.FileName);
					this.Settings.General.TempDataPath = this.OutputFolder;
					this.ChosenFileLog = ProcessedFileLog.GetOrCreateProcessedFileLog(this.Settings.General);
				}
			}, null);
			if (Directory.Exists(this.Settings.General.TempDataPath))
			{
				this.OutputFolder = this.Settings.General.TempDataPath;
			}
			if (File.Exists(this.Settings.General.AnalysedVideoPath))
			{
				this.SetChosenFileAndLoadImage(this.Settings.General.AnalysedVideoPath);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002D70 File Offset: 0x00000F70
		protected override void ConvertInternal(object param)
		{
			MainViewModel.<>c__DisplayClass64_0 CS$<>8__locals1 = new MainViewModel.<>c__DisplayClass64_0();
			CS$<>8__locals1.<>4__this = this;
			if (string.IsNullOrEmpty(this.ChosenFile) || string.IsNullOrEmpty(this.OutputFolder))
			{
				MessageBox.Show("Pick a video and an output folder before converting.", "Error");
				return;
			}
			this.ChosenFileLog = ProcessedFileLog.GetOrCreateProcessedFileLog(this.Settings.General);
			this.Settings.Save();
			CS$<>8__locals1.stopwatch = new Stopwatch();
			CS$<>8__locals1.stopwatch.Start();
			Task.Run(delegate
			{
				try
				{
					MainViewModel.<>c__DisplayClass64_1 CS$<>8__locals2 = new MainViewModel.<>c__DisplayClass64_1();
					CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
					CS$<>8__locals2.framesToProcess = CS$<>8__locals1.<>4__this.Settings.General.GetFinalFrameToProcess(CS$<>8__locals1.<>4__this.VideoInfo);
					if (CS$<>8__locals1.<>4__this.Settings.General.GetFinalFrameToProcess(CS$<>8__locals1.<>4__this.VideoInfo) <= CS$<>8__locals1.<>4__this.ChosenFileLog.LastParsedFrame)
					{
						if (!CS$<>8__locals1.<>4__this.ChosenFileLog.Rallies.Any<RallyEditData>())
						{
							CS$<>8__locals1.<>4__this.RegenerateRallies(0.0);
						}
						else
						{
							CS$<>8__locals1.<>4__this.SendProgressInfo("Parsed from cache.", 100, 0.0);
						}
					}
					else
					{
						Dictionary<int, List<global::Accord.Point>> result = new VideoBallsExtractor(CS$<>8__locals1.<>4__this.Settings, CS$<>8__locals1.<>4__this.VideoInfo, CS$<>8__locals1.<>4__this.ChosenFileLog, new Func<bool>(base.<ConvertInternal>g__checkIfCancelRequested|2), new Action<Bitmap, int>(CS$<>8__locals2.<ConvertInternal>g__progressUpdateAction|1)).GetBallsPerFrame().Result;
						CS$<>8__locals1.<>4__this.ChosenFileLog.Save();
						if (!CS$<>8__locals1.<>4__this.RequestedCancel)
						{
							CS$<>8__locals1.<>4__this.RegenerateRallies(CS$<>8__locals1.stopwatch.Elapsed.TotalSeconds);
						}
					}
					if (!CS$<>8__locals1.<>4__this.RequestedCancel)
					{
						if (CS$<>8__locals1.<>4__this.ChosenFileLog.Rallies.Count > 0)
						{
							CS$<>8__locals1.<>4__this.OnRalliesReady();
						}
						else
						{
							MessageBox.Show("No rallies were found in video.", "Error");
						}
					}
					CS$<>8__locals1.<>4__this.SendProgressInfo(new ProgressInfo(null, CS$<>8__locals1.<>4__this.RequestedCancel ? 0 : 100, CS$<>8__locals1.<>4__this.RequestedCancel ? "Canceled" : "Done", 0.0));
				}
				catch (Exception e)
				{
					MessageBox.Show("An error has been encountered in the conversion:\n\n" + e.ToString());
				}
				finally
				{
					try
					{
						if (CS$<>8__locals1.<>4__this.Settings.General.BeepWhenFinished)
						{
							CS$<>8__locals1.<>4__this.PlayConversionOverSound();
						}
					}
					catch
					{
					}
					CS$<>8__locals1.<>4__this.IsConverting = false;
					CS$<>8__locals1.<>4__this.CancelRequestHandled();
					CS$<>8__locals1.<>4__this.OnPropertyChanged("CanRegenerateRallies");
				}
			});
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002E00 File Offset: 0x00001000
		private void OnRalliesReady()
		{
			if (this.Settings.General.AutoJoinAll)
			{
				foreach (RallyEditData rallyEditData in this.ChosenFileLog.Rallies)
				{
					rallyEditData.IsSelected = true;
				}
				ColorCorrectionSettings ccSettings = null;
				if (this.ChosenFileLog.UseColorCorrection)
				{
					ccSettings = this.ChosenFileLog.CCSettings;
				}
				string error;
				RallyVideoCreator.BuildVideoWithAllRallies(this.ChosenFileLog.Clone().Rallies, this.VideoInfo, this.Settings.General, (double)this.ChosenFileLog.RotationDegrees, ccSettings, out error, new Action<string, int, double>(base.SendProgressInfo), () => base.RequestedCancel);
				return;
			}
			delegate
			{
				if (this._rallySelectionViewModel == null)
				{
					this._rallySelectionViewModel = new RallySelectionViewModel(this);
				}
				this._rallySelectionViewModel.InitializeVideoParameters();
				Switcher.Switch(new RallySelectionView(this._rallySelectionViewModel));
			}.ExecuteOnUIThread();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002EE8 File Offset: 0x000010E8
		private void InitializeSettings()
		{
			this.Settings = new TennisHighlightsSettings(null);
			this.Settings.Save();
			FFmpegCaller.Settings = this.Settings.General;
			if (string.IsNullOrEmpty(this.Settings.General.FFmpegPath))
			{
				this.Settings.General.FFmpegPath = Directory.GetFiles(this.Settings.AppFolderPath, "ffmpeg.exe", SearchOption.AllDirectories).FirstOrDefault<string>();
				if (string.IsNullOrEmpty(this.Settings.General.FFmpegPath))
				{
					if (MessageBox.Show("Could not find ffmpeg.exe path. Install FFmpeg then choose the executable file using the button below. You can also install it inside this program's folder so it'll be detected automatically. \n\n Would you like to choose the FFmpeg.exe file now?", "Error", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
					{
						MainViewModel.<>c__DisplayClass66_0 CS$<>8__locals1;
						CS$<>8__locals1.dialog = new OpenFileDialog
						{
							Filter = "FFmpeg executable | *.exe"
						};
						if (!this.<InitializeSettings>g__TryToFindFFmpeg|66_0(ref CS$<>8__locals1))
						{
							Application.Current.Shutdown();
						}
					}
					else
					{
						Application.Current.Shutdown();
					}
				}
			}
			FFmpegCaller.FFmpegPath = this.Settings.General.FFmpegPath;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002FD8 File Offset: 0x000011D8
		public void RegenerateRallies(double elapsedTime = 0.0)
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			this.ChosenFileLog.ParseRallies(this.Settings, this.VideoInfo, new Action<int, int>(this.<RegenerateRallies>g__rallyProgressUpdateAction|67_0), new Func<bool>(this.<RegenerateRallies>g__cancelRequested|67_1));
			base.SendProgressInfo("Built rally " + this.ChosenFileLog.Rallies.Count.ToString(), 100, elapsedTime + stopwatch.Elapsed.TotalSeconds);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000305A File Offset: 0x0000125A
		public void OnClosing()
		{
			this.Settings.Save();
			ProcessedFileLog chosenFileLog = this.ChosenFileLog;
			if (chosenFileLog != null)
			{
				chosenFileLog.Save();
			}
			FFmpegCaller.KillAllInstances();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003080 File Offset: 0x00001280
		public void SetChosenFileAndLoadImage(string fileName)
		{
			if (this.ChosenFileLog != null)
			{
				this.ChosenFileLog.Save();
			}
			this.ChosenFile = fileName;
			this.Settings.General.AnalysedVideoPath = fileName;
			this.ChosenFileLog = ProcessedFileLog.GetOrCreateProcessedFileLog(this.Settings.General);
			base.SendProgressInfo("Not started", 0, 0.0);
			try
			{
				using (Bitmap bitmap = MainViewModel.GetVideoPreviewImage(this.ChosenFile))
				{
					base.PreviewImage = WPFUtils.BitmapToImageSource(bitmap);
				}
			}
			catch (Exception e)
			{
				this.ChosenFile = string.Empty;
				this.LoadInitialPreviewImage();
				MessageBox.Show("Could not open video file. Error: " + e.ToString(), "Error");
			}
			finally
			{
				this.Settings.General.AnalysedVideoPath = this.ChosenFile;
				this.Settings.Save();
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003184 File Offset: 0x00001384
		internal static Bitmap GetVideoPreviewImage(string filePath)
		{
			Bitmap bitmap;
			using (VideoCapture video = new VideoCapture(filePath))
			{
				using (Mat frame = new Mat())
				{
					video.Read(frame);
					bitmap = frame.ToBitmap();
				}
			}
			return bitmap;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000031E0 File Offset: 0x000013E0
		private void LoadInitialPreviewImage()
		{
			Bitmap initialPreviewImage = new Bitmap(1280, 720);
			using (Graphics grp = Graphics.FromImage(initialPreviewImage))
			{
				grp.FillRectangle(Brushes.Black, 0, 0, 1280, 720);
			}
			base.PreviewImage = WPFUtils.BitmapToImageSource(initialPreviewImage);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003570 File Offset: 0x00001770
		[CompilerGenerated]
		private bool <InitializeSettings>g__TryToFindFFmpeg|66_0(ref MainViewModel.<>c__DisplayClass66_0 A_1)
		{
			bool? flag = A_1.dialog.ShowDialog();
			bool flag2 = true;
			if (!((flag.GetValueOrDefault() == flag2) & (flag != null)))
			{
				return false;
			}
			if (!A_1.dialog.FileName.ToLower().EndsWith("ffmpeg.exe"))
			{
				return MessageBox.Show("This is not the ffmpeg.exe file. Would you like to pick it again?", "Error", MessageBoxButton.YesNo) == MessageBoxResult.Yes && this.<InitializeSettings>g__TryToFindFFmpeg|66_0(ref A_1);
			}
			this.Settings.General.FFmpegPath = A_1.dialog.FileName;
			return true;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000035F8 File Offset: 0x000017F8
		[CompilerGenerated]
		private void <RegenerateRallies>g__rallyProgressUpdateAction|67_0(int currentRally, int currentBallFrame)
		{
			double percent = 100.0 * (double)currentBallFrame / (double)this.ChosenFileLog.Balls.Count;
			base.SendProgressInfo(new ProgressInfo(null, (int)Math.Round(percent), "Built rally " + currentRally.ToString() + "...", 0.0));
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003656 File Offset: 0x00001856
		[CompilerGenerated]
		private bool <RegenerateRallies>g__cancelRequested|67_1()
		{
			return base.RequestedCancel;
		}

		// Token: 0x0400001A RID: 26
		private const string _rallyClassificationsFileName = "classifiedRallies.txt";

		// Token: 0x0400001B RID: 27
		private ColorCorrectionWindow _colorCorrectionWindow;

		// Token: 0x0400001C RID: 28
		private MultipleFilesWindow _multipleFilesWindow;

		// Token: 0x0400001D RID: 29
		private RallySelectionViewModel _rallySelectionViewModel;

		// Token: 0x04000027 RID: 39
		private string _outputFolder;

		// Token: 0x04000028 RID: 40
		private string _chosenFile;

		// Token: 0x04000029 RID: 41
		private bool _beepWhenFinished;

		// Token: 0x0400002A RID: 42
		private ProcessedFileLog _chosenFileLog;
	}
}
