using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using InWit.WPF.MultiRangeSlider;
using Microsoft.Win32;
using TennisHighlights;
using TennisHighlights.ImageProcessing;
using TennisHighlights.Utils;
using TennisHighlights.VideoCreation;

namespace TennisHighlightsGUI
{
	// Token: 0x02000010 RID: 16
	public class RallySelectionViewModel : VideoConversionScreenViewModel
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000042B8 File Offset: 0x000024B8
		public MainViewModel MainVM { get; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000AF RID: 175 RVA: 0x000042C0 File Offset: 0x000024C0
		public Command IncreaseSpeedCommand { get; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000042C8 File Offset: 0x000024C8
		public Command DecreaseSpeedCommand { get; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000042D0 File Offset: 0x000024D0
		public Command ExportCommand { get; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x000042D8 File Offset: 0x000024D8
		public Command SelectAllCommand { get; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000042E0 File Offset: 0x000024E0
		public Command SelectNoneCommand { get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000042E8 File Offset: 0x000024E8
		public Command PlayCommand { get; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x000042F0 File Offset: 0x000024F0
		public Command PauseCommand { get; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000042F8 File Offset: 0x000024F8
		public Command JoinNextCommand { get; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004300 File Offset: 0x00002500
		public Command SplitCommand { get; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00004308 File Offset: 0x00002508
		public Command BackToMainCommand { get; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00004310 File Offset: 0x00002510
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00004318 File Offset: 0x00002518
		public double PlaySpeed
		{
			get
			{
				return this._playSpeed;
			}
			set
			{
				if (this._playSpeed != value)
				{
					this._playSpeed = value;
					this._player.SpeedRatio = this._playSpeed;
					this.MainVM.Settings.General.RallyPlaySpeed = this._playSpeed;
					base.OnPropertyChanged("PlaySpeed");
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000BB RID: 187 RVA: 0x0000436C File Offset: 0x0000256C
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00004374 File Offset: 0x00002574
		public bool IsPlaying
		{
			get
			{
				return this._isPlaying;
			}
			set
			{
				if (this._isPlaying != value)
				{
					this._isPlaying = value;
					base.OnPropertyChanged("IsPlaying");
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00004391 File Offset: 0x00002591
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00004399 File Offset: 0x00002599
		public int MinStart
		{
			get
			{
				return this._minStart;
			}
			set
			{
				if (this._minStart != value)
				{
					this._minStart = value;
					base.OnPropertyChanged("MinStart");
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000043B6 File Offset: 0x000025B6
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000043BE File Offset: 0x000025BE
		public int MaxStop
		{
			get
			{
				return this._maxStop;
			}
			set
			{
				if (this._maxStop != value)
				{
					this._maxStop = value;
					base.OnPropertyChanged("MaxStop");
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000043DB File Offset: 0x000025DB
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x000043E3 File Offset: 0x000025E3
		public int SliderStart
		{
			get
			{
				return this._sliderStart;
			}
			set
			{
				if (this._sliderStart != value)
				{
					this._sliderStart = value;
					if (this.StartSliderBeingDragged)
					{
						this.SelectedRally.Start = value;
					}
					base.OnPropertyChanged("SliderStart");
					base.OnPropertyChanged("CurrentPositionSeconds");
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000441F File Offset: 0x0000261F
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00004428 File Offset: 0x00002628
		public int SliderStop
		{
			get
			{
				return this._sliderStop;
			}
			set
			{
				if (this._sliderStop != value)
				{
					this._sliderStop = value;
					if (this.StopSliderBeingDragged && !this.StartSliderBeingDragged && !this.CurrentSliderBeingDragged)
					{
						this.SelectedRally.Stop = value;
					}
					base.OnPropertyChanged("SliderStop");
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004474 File Offset: 0x00002674
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000447C File Offset: 0x0000267C
		public RallyEditViewModel SelectedRally
		{
			get
			{
				return this._selectedRally;
			}
			set
			{
				if (this._selectedRally != value)
				{
					this._selectedRally = value;
					if (value != null)
					{
						this.SetSelectedRallyParameters();
						base.OnPropertyChanged("SelectedRally");
					}
				}
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000044A2 File Offset: 0x000026A2
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x000044AA File Offset: 0x000026AA
		public int CurrentPosition
		{
			get
			{
				return this._currentPosition;
			}
			set
			{
				if (this._currentPosition != value)
				{
					this._currentPosition = value;
					base.OnPropertyChanged("CurrentPosition");
					base.OnPropertyChanged("CurrentPositionSeconds");
				}
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000044D2 File Offset: 0x000026D2
		// (set) Token: 0x060000CA RID: 202 RVA: 0x000044DA File Offset: 0x000026DA
		public bool StartSliderBeingDragged
		{
			get
			{
				return this._startSliderBeingDragged;
			}
			set
			{
				if (this._startSliderBeingDragged != value)
				{
					this._startSliderBeingDragged = value;
					base.OnPropertyChanged("TotalDuration");
					base.OnPropertyChanged("StartSliderBeingDragged");
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00004502 File Offset: 0x00002702
		// (set) Token: 0x060000CC RID: 204 RVA: 0x0000450A File Offset: 0x0000270A
		public bool StopSliderBeingDragged
		{
			get
			{
				return this._stopSliderBeingDragged;
			}
			set
			{
				if (this._stopSliderBeingDragged != value)
				{
					this._stopSliderBeingDragged = value;
					base.OnPropertyChanged("TotalDuration");
					base.OnPropertyChanged("StopSliderBeingDragged");
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00004532 File Offset: 0x00002732
		// (set) Token: 0x060000CE RID: 206 RVA: 0x0000453A File Offset: 0x0000273A
		public bool CurrentSliderBeingDragged
		{
			get
			{
				return this._currentSliderBeingDragged;
			}
			set
			{
				if (this._currentSliderBeingDragged != value)
				{
					this._currentSliderBeingDragged = value;
					base.OnPropertyChanged("CurrentSliderBeingDragged");
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004557 File Offset: 0x00002757
		public ObservableCollection<RallyEditViewModel> Rallies { get; } = new ObservableCollection<RallyEditViewModel>();

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x0000455F File Offset: 0x0000275F
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00004567 File Offset: 0x00002767
		public Uri ChosenFileUri { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00004570 File Offset: 0x00002770
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00004578 File Offset: 0x00002778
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x0000459A File Offset: 0x0000279A
		public int DeltaFrames
		{
			get
			{
				return (int)(5.0 * this._videoInfo.FrameRate);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000045B2 File Offset: 0x000027B2
		public override bool CanConvert
		{
			get
			{
				return this.Rallies.Any((RallyEditViewModel r) => r.IsSelected);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000045DE File Offset: 0x000027DE
		public int SelectedRalliesCount
		{
			get
			{
				return this.Rallies.Count((RallyEditViewModel r) => r.IsSelected);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x0000460A File Offset: 0x0000280A
		public int TotalRalliesCount
		{
			get
			{
				return this.Rallies.Count;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00004618 File Offset: 0x00002818
		public TimeSpan TotalDuration
		{
			get
			{
				return TimeSpan.FromSeconds(this.Rallies.Where((RallyEditViewModel r) => r.IsSelected).Sum((RallyEditViewModel r) => r.DurationSeconds.TotalSeconds));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00004678 File Offset: 0x00002878
		public TimeSpan CurrentPositionSeconds
		{
			get
			{
				if (this.SelectedRally != null)
				{
					return TimeSpan.FromSeconds((double)(this.CurrentPosition - this.SelectedRally.Start) / this._videoInfo.FrameRate);
				}
				return TimeSpan.Zero;
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000046AC File Offset: 0x000028AC
		public RallySelectionViewModel(MainViewModel mainVM)
		{
			RallySelectionViewModel <>4__this = this;
			this.MainVM = mainVM;
			this.Rallies.CollectionChanged += this.Rallies_CollectionChanged;
			Func<bool> <>9__11;
			this.ExportCommand = new Command(delegate(object param)
			{
				RallyEditViewModel rally = <>4__this.SelectedRally;
				GeneralSettings settings = mainVM.Settings.General;
				VideoInfo videoInfo = mainVM.VideoInfo;
				string rallyPath = FileManager.GetUnusedFilePathInFolderFromFileName(settings.AnalysedVideoPath.Substring(0, settings.AnalysedVideoPath.Length - 4).ToString() + "_" + rally.OriginalIndex + ".mp4", FileManager.TempDataPath, ".mp4");
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "MP4 file (*.mp4) | *.mp4",
					FileName = new FileInfo(rallyPath).Name,
					InitialDirectory = FileManager.TempDataPath
				};
				bool? flag = saveFileDialog.ShowDialog();
				bool flag2 = true;
				if ((flag.GetValueOrDefault() == flag2) & (flag != null))
				{
					rallyPath = saveFileDialog.FileName;
					Task.Run(delegate
					{
						try
						{
							<>4__this.Status = "Exporting...";
							string rallyPath2 = rallyPath;
							double num = (double)rally.Start / videoInfo.FrameRate;
							double num2 = (double)rally.Stop / videoInfo.FrameRate;
							string analysedVideoPath = settings.AnalysedVideoPath;
							double num3 = (double)mainVM.ChosenFileLog.RotationDegrees;
							Func<bool> func;
							if ((func = <>9__11) == null)
							{
								func = (<>9__11 = () => <>4__this.RequestedCancel);
							}
							string error;
							FFmpegCaller.ExportRally(rallyPath2, num, num2, analysedVideoPath, num3, out error, func);
						}
						catch (Exception e)
						{
							Logger.Log(LogType.Error, e.ToString());
						}
						finally
						{
							<>4__this.Status = "";
						}
						Process.Start("explorer.exe", FileManager.TempDataPath);
					});
				}
			}, null);
			this.IncreaseSpeedCommand = new Command(delegate(object param)
			{
				if (<>4__this.PlaySpeed < 2.0)
				{
					<>4__this.PlaySpeed += 0.25;
				}
			}, null);
			this.DecreaseSpeedCommand = new Command(delegate(object param)
			{
				if (<>4__this.PlaySpeed > 0.25)
				{
					<>4__this.PlaySpeed -= 0.25;
				}
			}, null);
			this.SelectAllCommand = new Command(delegate(object param)
			{
				foreach (RallyEditViewModel rallyEditViewModel in <>4__this.Rallies)
				{
					rallyEditViewModel.IsSelected = true;
				}
			}, null);
			this.SelectNoneCommand = new Command(delegate(object param)
			{
				foreach (RallyEditViewModel rallyEditViewModel2 in <>4__this.Rallies)
				{
					rallyEditViewModel2.IsSelected = false;
				}
			}, null);
			this.PlayCommand = new Command(delegate(object param)
			{
				<>4__this.Play();
			}, null);
			this.PauseCommand = new Command(delegate(object param)
			{
				<>4__this.Pause();
			}, null);
			Action <>9__12;
			this.JoinNextCommand = new Command(delegate(object param)
			{
				if (MessageBox.Show("This will permanently join those two rallies. Are you sure?", "Warning", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
				{
					return;
				}
				int selectedRallyIndex = <>4__this.Rallies.IndexOf(<>4__this.SelectedRally);
				RallyEditViewModel nextRally = <>4__this.Rallies.ElementAt(selectedRallyIndex + 1);
				if ((double)Math.Abs(nextRally.Start - <>4__this.SelectedRally.Stop) > 12.0 * <>4__this._videoInfo.FrameRate)
				{
					MessageBox.Show("Can only join rallies when selected rally ends close to where the next rally starts, such as those generated by the 'Split' button.", "Warning");
					return;
				}
				RallyEditData rallyEditData = new RallyEditData(<>4__this.SelectedRally.OriginalIndex + "_" + nextRally.OriginalIndex);
				rallyEditData.Start = Math.Min(<>4__this.SelectedRally.Start, nextRally.Start);
				rallyEditData.Stop = Math.Max(<>4__this.SelectedRally.Stop, nextRally.Stop);
				int deltaFrames = <>4__this.DeltaFrames;
				int totalFrames = <>4__this._videoInfo.TotalFrames;
				double frameRate = <>4__this._videoInfo.FrameRate;
				Action action;
				if ((action = <>9__12) == null)
				{
					action = (<>9__12 = delegate
					{
						<>4__this.MainVM.ChosenFileLog.Save();
					});
				}
				RallyEditViewModel joinedRally = new RallyEditViewModel(rallyEditData, deltaFrames, totalFrames, frameRate, action);
				<>4__this.Rallies.Insert(selectedRallyIndex, joinedRally);
				<>4__this.MainVM.ChosenFileLog.Rallies.Insert(selectedRallyIndex, joinedRally.Data);
				RallyEditViewModel rallyToRemove = <>4__this.SelectedRally;
				<>4__this.SelectedRally = joinedRally;
				<>4__this.Rallies.Remove(rallyToRemove);
				<>4__this.Rallies.Remove(nextRally);
				<>4__this.MainVM.ChosenFileLog.Rallies.Remove(rallyToRemove.Data);
				<>4__this.MainVM.ChosenFileLog.Rallies.Remove(nextRally.Data);
			}, null);
			Action <>9__13;
			Action <>9__14;
			this.SplitCommand = new Command(delegate(object param)
			{
				if (MessageBox.Show("This will permanently split this rally. Are you sure?", "Warning", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
				{
					return;
				}
				RallyEditData rallyEditData2 = new RallyEditData(<>4__this.SelectedRally.OriginalIndex + ".1");
				rallyEditData2.Start = <>4__this.SelectedRally.Start;
				rallyEditData2.Stop = <>4__this.CurrentPosition;
				int deltaFrames2 = <>4__this.DeltaFrames;
				int totalFrames2 = <>4__this._videoInfo.TotalFrames;
				double frameRate2 = <>4__this._videoInfo.FrameRate;
				Action action2;
				if ((action2 = <>9__13) == null)
				{
					action2 = (<>9__13 = delegate
					{
						<>4__this.MainVM.ChosenFileLog.Save();
					});
				}
				RallyEditViewModel firstRally = new RallyEditViewModel(rallyEditData2, deltaFrames2, totalFrames2, frameRate2, action2);
				RallyEditData rallyEditData3 = new RallyEditData(<>4__this.SelectedRally.OriginalIndex + ".2");
				rallyEditData3.Start = <>4__this.CurrentPosition;
				rallyEditData3.Stop = <>4__this.SelectedRally.Stop;
				int deltaFrames3 = <>4__this.DeltaFrames;
				int totalFrames3 = <>4__this._videoInfo.TotalFrames;
				double frameRate3 = <>4__this._videoInfo.FrameRate;
				Action action3;
				if ((action3 = <>9__14) == null)
				{
					action3 = (<>9__14 = delegate
					{
						<>4__this.MainVM.ChosenFileLog.Save();
					});
				}
				RallyEditViewModel secondRally = new RallyEditViewModel(rallyEditData3, deltaFrames3, totalFrames3, frameRate3, action3);
				int selectedRallyIndex2 = <>4__this.Rallies.IndexOf(<>4__this.SelectedRally);
				<>4__this.Rallies.Insert(selectedRallyIndex2, secondRally);
				<>4__this.Rallies.Insert(selectedRallyIndex2, firstRally);
				<>4__this.MainVM.ChosenFileLog.Rallies.Insert(selectedRallyIndex2, secondRally.Data);
				<>4__this.MainVM.ChosenFileLog.Rallies.Insert(selectedRallyIndex2, firstRally.Data);
				RallyEditViewModel rallyToRemove2 = <>4__this.SelectedRally;
				<>4__this.SelectedRally = firstRally;
				<>4__this.Rallies.Remove(rallyToRemove2);
				<>4__this.MainVM.ChosenFileLog.Rallies.Remove(rallyToRemove2.Data);
			}, null);
			this.BackToMainCommand = new Command(delegate(object param)
			{
				<>4__this.SwitchToMainView();
			}, null);
			this._timer.Elapsed += this.Timer_Elapsed;
			this._timer.Start();
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000484C File Offset: 0x00002A4C
		private void Rallies_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			if (e.OldItems != null)
			{
				foreach (RallyEditViewModel rallyEditViewModel in e.OldItems.OfType<RallyEditViewModel>())
				{
					rallyEditViewModel.PropertyChanged -= this.Rally_PropertyChanged;
				}
			}
			if (e.NewItems != null)
			{
				foreach (RallyEditViewModel rallyEditViewModel2 in e.NewItems.OfType<RallyEditViewModel>())
				{
					rallyEditViewModel2.PropertyChanged += this.Rally_PropertyChanged;
				}
			}
			base.OnPropertyChanged("TotalRalliesCount");
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000490C File Offset: 0x00002B0C
		private void Rally_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			string propertyName = e.PropertyName;
			if (propertyName != null && propertyName == "IsSelected")
			{
				base.OnPropertyChanged("TotalDuration");
				base.OnPropertyChanged("SelectedRalliesCount");
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00004948 File Offset: 0x00002B48
		protected override void ConvertInternal(object param)
		{
			if (!this.Rallies.Any((RallyEditViewModel r) => r.IsSelected))
			{
				MessageBox.Show("Select at least one rally before converting.", "Error");
				base.IsConverting = false;
				base.CancelRequestHandled();
				return;
			}
			this.Pause();
			this.MainVM.Settings.Save();
			this.MainVM.ChosenFileLog.Save();
			Task.Run(delegate
			{
				try
				{
					ColorCorrectionSettings ccSettings = null;
					if (this.MainVM.ChosenFileLog.UseColorCorrection)
					{
						ccSettings = this.MainVM.ChosenFileLog.CCSettings;
					}
					string error;
					RallyVideoCreator.BuildVideoWithAllRallies(this.MainVM.ChosenFileLog.Clone().Rallies.Where((RallyEditData r) => r.IsSelected).ToList<RallyEditData>(), this.MainVM.VideoInfo, this.MainVM.Settings.General, (double)this.MainVM.ChosenFileLog.RotationDegrees, ccSettings, out error, new Action<string, int, double>(base.SendProgressInfo), () => base.RequestedCancel);
					base.SendProgressInfo(new ProgressInfo(null, base.RequestedCancel ? 0 : 100, base.RequestedCancel ? "Canceled" : "Done", 0.0));
				}
				catch (Exception e)
				{
					MessageBox.Show("An error has been encountered in the conversion:\n\n" + e.ToString());
				}
				finally
				{
					try
					{
						if (this.MainVM.Settings.General.BeepWhenFinished)
						{
							base.PlayConversionOverSound();
						}
					}
					catch
					{
					}
					base.IsConverting = false;
					base.CancelRequestHandled();
				}
			});
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000049D8 File Offset: 0x00002BD8
		public void InitializeVideoParameters()
		{
			this.ChosenFileUri = new Uri(this.MainVM.ChosenFile);
			this._videoInfo = new VideoInfo(this.MainVM.ChosenFile);
			this.Rallies.Clear();
			foreach (RallyEditData rallyData in this.MainVM.ChosenFileLog.Rallies)
			{
				this.Rallies.Add(new RallyEditViewModel(rallyData, this.DeltaFrames, this._videoInfo.TotalFrames - 1, this._videoInfo.FrameRate, delegate
				{
					this.MainVM.ChosenFileLog.Save();
				}));
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004AA0 File Offset: 0x00002CA0
		private void SwitchToMainView()
		{
			delegate
			{
				Switcher.Switch(new MainWindow(this.MainVM));
			}.ExecuteOnUIThread();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004AB3 File Offset: 0x00002CB3
		public TimeSpan GetPlayerPositionFromFrame(int frame)
		{
			return TimeSpan.FromSeconds((double)frame / this._videoInfo.FrameRate);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004AC8 File Offset: 0x00002CC8
		public int GetFrameFromPlayerPosition(TimeSpan position)
		{
			return (int)(position.TotalSeconds * this._videoInfo.FrameRate);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004AE0 File Offset: 0x00002CE0
		public bool BeganDraggingStartSlider()
		{
			return this.StartSliderBeingDragged = true;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004AF7 File Offset: 0x00002CF7
		public void StoppedDraggingStartSlider()
		{
			this.StartSliderBeingDragged = false;
			this.CurrentPosition = this.SelectedRally.Start;
			this.Play();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00004B18 File Offset: 0x00002D18
		public bool BeganDraggingStopSlider()
		{
			return this.StopSliderBeingDragged = true;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00004B2F File Offset: 0x00002D2F
		public void StoppedDraggingStopSlider()
		{
			this.StopSliderBeingDragged = false;
			this.Play();
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004B40 File Offset: 0x00002D40
		public bool BeganDraggingCurrentSlider()
		{
			return this.CurrentSliderBeingDragged = true;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00004B57 File Offset: 0x00002D57
		public void StoppedDraggingCurrentSlider()
		{
			this.CurrentSliderBeingDragged = false;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00004B60 File Offset: 0x00002D60
		private void Timer_Elapsed(object sender, ElapsedEventArgs e)
		{
			delegate
			{
				if (this._player.Source != null && this._player.NaturalDuration.HasTimeSpan)
				{
					if (this.StartSliderBeingDragged || this.StopSliderBeingDragged || this.CurrentSliderBeingDragged)
					{
						this.Pause();
					}
					if (this.StartSliderBeingDragged)
					{
						this._player.Position = this.GetPlayerPositionFromFrame(this.SelectedRally.Start);
						this.CurrentPosition = Math.Min(this.SelectedRally.Stop - 1, this.SelectedRally.Start + (int)this._videoInfo.FrameRate);
					}
					else if (this.CurrentSliderBeingDragged)
					{
						this._player.Position = this.GetPlayerPositionFromFrame(this.CurrentPosition);
					}
					else if (this.StopSliderBeingDragged)
					{
						this._player.Position = this.GetPlayerPositionFromFrame(this.SelectedRally.Stop);
						this.CurrentPosition = Math.Max(this.SelectedRally.Start, this.SelectedRally.Stop - (int)this._videoInfo.FrameRate);
					}
					if (this.IsPlaying)
					{
						this.CurrentPosition = this.GetFrameFromPlayerPosition(this._player.Position);
						if (this.CurrentPosition > this.SelectedRally.Stop)
						{
							this.CurrentPosition = this.SelectedRally.Start;
							this._player.Position = this.GetPlayerPositionFromFrame(this.CurrentPosition);
						}
					}
				}
			}.ExecuteOnUIThread();
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00004B73 File Offset: 0x00002D73
		private void Play()
		{
			this._player.Position = this.GetPlayerPositionFromFrame(this.CurrentPosition);
			this._player.Play();
			base.OnPropertyChanged("PlaySpeed");
			this.IsPlaying = true;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00004BA9 File Offset: 0x00002DA9
		private void Pause()
		{
			this._player.Pause();
			this.IsPlaying = false;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00004BC0 File Offset: 0x00002DC0
		public void SetSelectedRallyParameters()
		{
			this.MinStart = 0;
			this.SliderStart = 1;
			this.CurrentPosition = 2;
			this.SliderStop = 3;
			this.MaxStop = 4;
			this.MaxStop = this.SelectedRally.MaxStop;
			this.MinStart = this.SelectedRally.MinStart;
			this._multiSlider.ResetItems();
			this.SliderStop = this.SelectedRally.Stop;
			this.CurrentPosition = this.SelectedRally.Start;
			this.SliderStart = this.SelectedRally.Start;
			this.Play();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00004C58 File Offset: 0x00002E58
		public void SetPlayer(MediaElement player, WitMultiRangeSlider multiSlider)
		{
			this._player = player;
			this.PlaySpeed = this.MainVM.Settings.General.RallyPlaySpeed;
			this._player.SpeedRatio = this.PlaySpeed;
			this._multiSlider = multiSlider;
			if (this.Rallies.Any<RallyEditViewModel>())
			{
				this.SelectedRally = this.Rallies.First<RallyEditViewModel>();
			}
		}

		// Token: 0x04000056 RID: 86
		private readonly Timer _timer = new Timer
		{
			Interval = 50.0,
			AutoReset = true,
			Enabled = true
		};

		// Token: 0x04000058 RID: 88
		private VideoInfo _videoInfo;

		// Token: 0x04000059 RID: 89
		private MediaElement _player;

		// Token: 0x0400005A RID: 90
		private WitMultiRangeSlider _multiSlider;

		// Token: 0x04000065 RID: 101
		private double _playSpeed = 1.0;

		// Token: 0x04000066 RID: 102
		private bool _isPlaying;

		// Token: 0x04000067 RID: 103
		private int _minStart;

		// Token: 0x04000068 RID: 104
		private int _maxStop;

		// Token: 0x04000069 RID: 105
		private int _sliderStart;

		// Token: 0x0400006A RID: 106
		private int _sliderStop;

		// Token: 0x0400006B RID: 107
		private RallyEditViewModel _selectedRally;

		// Token: 0x0400006C RID: 108
		private int _currentPosition;

		// Token: 0x0400006D RID: 109
		private bool _startSliderBeingDragged;

		// Token: 0x0400006E RID: 110
		private bool _stopSliderBeingDragged;

		// Token: 0x0400006F RID: 111
		private bool _currentSliderBeingDragged;

		// Token: 0x04000072 RID: 114
		private string _status;
	}
}
