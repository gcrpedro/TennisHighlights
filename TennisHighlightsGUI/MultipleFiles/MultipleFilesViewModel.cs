using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Accord;
using Microsoft.Win32;
using TennisHighlights;
using TennisHighlights.ImageProcessing;
using TennisHighlights.Utils;
using TennisHighlights.VideoCreation;

namespace TennisHighlightsGUI.MultipleFiles
{
	// Token: 0x0200001D RID: 29
	public class MultipleFilesViewModel : VideoConversionScreenViewModel
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00005A4E File Offset: 0x00003C4E
		public MainViewModel MainVM { get; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00005A56 File Offset: 0x00003C56
		public Command AddFileCommand { get; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00005A5E File Offset: 0x00003C5E
		public Command CopyColorSettingsCommand { get; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00005A66 File Offset: 0x00003C66
		public Command PasteColorSettingsCommand { get; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00005A6E File Offset: 0x00003C6E
		public Command RemoveSelectedFileCommand { get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00005A76 File Offset: 0x00003C76
		public Command LoadFileIntoEditorCommand { get; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00005A7E File Offset: 0x00003C7E
		public Command JoinFilesCommand { get; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00005A86 File Offset: 0x00003C86
		public Command ConvertFilesCommand { get; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00005A8E File Offset: 0x00003C8E
		public Command ConvertAndJoinFilesCommand { get; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00005A96 File Offset: 0x00003C96
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00005A9E File Offset: 0x00003C9E
		public string OutputFilePath
		{
			get
			{
				return this._outputFilePath;
			}
			set
			{
				if (value != this._outputFilePath)
				{
					this._outputFilePath = value;
					base.OnPropertyChanged("OutputFilePath");
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00005AC0 File Offset: 0x00003CC0
		public bool CanProcessFiles
		{
			get
			{
				return this.FilesToProcess.Count > 1 && !base.IsConverting;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00005ADB File Offset: 0x00003CDB
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00005AE3 File Offset: 0x00003CE3
		public SingleFileViewModel SelectedFile { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00005AEC File Offset: 0x00003CEC
		public ObservableCollection<SingleFileViewModel> FilesToProcess { get; } = new ObservableCollection<SingleFileViewModel>();

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00005AF4 File Offset: 0x00003CF4
		public override bool CanConvert
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00005AF8 File Offset: 0x00003CF8
		public MultipleFilesViewModel(MainViewModel mainVM)
		{
			this.MainVM = mainVM;
			string selectedFiles = mainVM.Settings.General.MultipleFilesPaths;
			base.SendProgressInfo("", 0, 0.0);
			this.FilesToProcess.CollectionChanged += this.FilesToJoin_CollectionChanged;
			if (!string.IsNullOrEmpty(selectedFiles))
			{
				foreach (string file in selectedFiles.Split(";", StringSplitOptions.None))
				{
					if (File.Exists(file))
					{
						this.FilesToProcess.Add(new SingleFileViewModel(file, this.GetFileStatus(file)));
					}
				}
			}
			this.RemoveSelectedFileCommand = new Command(delegate(object param)
			{
				if (this.SelectedFile != null)
				{
					this.Remove(this.SelectedFile);
				}
			}, null);
			this.LoadFileIntoEditorCommand = new Command(delegate(object param)
			{
				if (this.SelectedFile != null)
				{
					this.MainVM.SetChosenFileAndLoadImage(this.SelectedFile.FilePath);
				}
			}, null);
			this.CopyColorSettingsCommand = new Command(delegate(object param)
			{
				if (this.SelectedFile != null)
				{
					ProcessedFileLog log = ProcessedFileLog.GetOrCreateProcessedFileLog(this.SelectedFile.FilePath);
					this._copiedColorSettings = new ColorCorrectionSettings(log.CCSettings);
				}
			}, null);
			this.PasteColorSettingsCommand = new Command(delegate(object param)
			{
				if (this.SelectedFile != null && this._copiedColorSettings != null)
				{
					ProcessedFileLog processedFileLog = ((this.MainVM.ChosenFile == this.SelectedFile.FilePath) ? this.MainVM.ChosenFileLog : ProcessedFileLog.GetOrCreateProcessedFileLog(this.SelectedFile.FilePath));
					processedFileLog.CCSettings.Brightness = this._copiedColorSettings.Brightness;
					processedFileLog.CCSettings.Contrast = this._copiedColorSettings.Contrast;
					processedFileLog.CCSettings.Saturation = this._copiedColorSettings.Saturation;
					processedFileLog.CCSettings.WarmColor = this._copiedColorSettings.WarmColor;
					processedFileLog.CCSettings.ToneColor = this._copiedColorSettings.ToneColor;
					processedFileLog.Save();
				}
			}, null);
			this.AddFileCommand = new Command(delegate(object param)
			{
				OpenFileDialog openFileDialog = new OpenFileDialog
				{
					Filter = "MP4 Video files (*.mp4) | *.mp4"
				};
				bool? flag = openFileDialog.ShowDialog();
				bool flag2 = true;
				if ((flag.GetValueOrDefault() == flag2) & (flag != null))
				{
					this.FilesToProcess.Add(new SingleFileViewModel(openFileDialog.FileName, this.GetFileStatus(openFileDialog.FileName)));
				}
			}, null);
			this.JoinFilesCommand = new Command(delegate(object param)
			{
				this.OnProcessingStarted();
				List<string> filesToJoin = this.FilesToProcess.Select((SingleFileViewModel f) => f.FilePath).ToList<string>();
				new Task(delegate
				{
					long expectedSize = filesToJoin.Sum((string f) => new FileInfo(f).Length);
					while (this.IsConverting)
					{
						if (File.Exists(this.OutputFilePath))
						{
							int progress = 0;
							try
							{
								progress = (int)Math.Round(Math.Min(100.0, 100.0 * (double)new FileInfo(this.OutputFilePath).Length / (double)expectedSize));
							}
							catch
							{
							}
							this.SendProgressInfo("Joining files...", progress, this.ElapsedSeconds.TotalSeconds);
						}
						Task.Delay(200);
					}
					this.UpdateProgressOver();
				}).Start();
				new Task(delegate
				{
					string error = FFmpegCaller.JoinFiles(this.OutputFilePath, filesToJoin, () => base.RequestedCancel);
					if (!string.IsNullOrEmpty(error))
					{
						MessageBox.Show(error, "Error");
					}
					this.OnProcessingOver();
				}).Start();
			}, null);
			this.ConvertFilesCommand = new Command(delegate(object param)
			{
				this.ConvertFiles(false);
			}, null);
			this.ConvertAndJoinFilesCommand = new Command(delegate(object param)
			{
				this.ConvertFiles(true);
			}, null);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00005C61 File Offset: 0x00003E61
		private void ConvertFiles(bool alsoJoin)
		{
			MultipleFilesViewModel.<>c__DisplayClass45_0 CS$<>8__locals1 = new MultipleFilesViewModel.<>c__DisplayClass45_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.alsoJoin = alsoJoin;
			Task.Run(delegate
			{
				CS$<>8__locals1.<>4__this.OnProcessingStarted();
				TennisHighlightsSettings settings = CS$<>8__locals1.<>4__this.MainVM.Settings;
				List<string> outputFiles = new List<string>();
				try
				{
					MultipleFilesViewModel.<>c__DisplayClass45_1 CS$<>8__locals2 = new MultipleFilesViewModel.<>c__DisplayClass45_1();
					CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
					CS$<>8__locals2.percentBeforeJoin = (CS$<>8__locals1.alsoJoin ? 50.0 : 100.0);
					CS$<>8__locals2.i = 0;
					string oldAnalysedVideoPath = settings.General.AnalysedVideoPath;
					foreach (SingleFileViewModel file in CS$<>8__locals1.<>4__this.FilesToProcess)
					{
						MultipleFilesViewModel.<>c__DisplayClass45_2 CS$<>8__locals3 = new MultipleFilesViewModel.<>c__DisplayClass45_2();
						CS$<>8__locals3.CS$<>8__locals2 = CS$<>8__locals2;
						settings.General.AnalysedVideoPath = file.FilePath;
						VideoInfo videoInfo = new VideoInfo(file.FilePath);
						ProcessedFileLog chosenFileLog = ProcessedFileLog.GetOrCreateProcessedFileLog(file.FilePath);
						CS$<>8__locals3.stopwatch = new Stopwatch();
						CS$<>8__locals3.stopwatch.Start();
						try
						{
							CS$<>8__locals3.framesToProcess = settings.General.GetFinalFrameToProcess(videoInfo);
							if (CS$<>8__locals3.framesToProcess > chosenFileLog.LastParsedFrame)
							{
								Dictionary<int, List<global::Accord.Point>> result = new VideoBallsExtractor(settings, videoInfo, chosenFileLog, new Func<bool>(base.<ConvertFiles>g__checkIfCancelRequested|1), new Action<Bitmap, int>(CS$<>8__locals3.<ConvertFiles>g__progressUpdateAction|2)).GetBallsPerFrame().Result;
								chosenFileLog.Save();
								file.Status = CS$<>8__locals1.<>4__this.GetFileStatus(file.FilePath);
							}
							if (!chosenFileLog.Rallies.Any<RallyEditData>())
							{
								chosenFileLog.ParseRallies(settings, videoInfo, null, new Func<bool>(base.<ConvertFiles>g__checkIfCancelRequested|1));
							}
							file.Status = CS$<>8__locals1.<>4__this.GetFileStatus(file.FilePath);
							if ((!CS$<>8__locals1.<>4__this.RequestedCancel & CS$<>8__locals1.alsoJoin) && chosenFileLog.Rallies.Count > 0)
							{
								if (!chosenFileLog.Rallies.Any((RallyEditData r) => r.IsSelected))
								{
									foreach (RallyEditData rallyEditData in chosenFileLog.Rallies)
									{
										rallyEditData.IsSelected = true;
									}
									file.Status = CS$<>8__locals1.<>4__this.GetFileStatus(file.FilePath);
								}
								CS$<>8__locals1.<>4__this.SendProgressInfo("Joining rallies of video #" + CS$<>8__locals3.CS$<>8__locals2.i.ToString() + "...", (int)Math.Round(100.0 * (0.5 + 1.0 * (double)CS$<>8__locals3.CS$<>8__locals2.i) / (double)CS$<>8__locals1.<>4__this.FilesToProcess.Count), CS$<>8__locals1.<>4__this.ElapsedSeconds.TotalSeconds);
								ColorCorrectionSettings ccSettings = null;
								if (chosenFileLog.UseColorCorrection)
								{
									ccSettings = chosenFileLog.CCSettings;
								}
								List<RallyEditData> list = chosenFileLog.Clone().Rallies.Where((RallyEditData r) => r.IsSelected).ToList<RallyEditData>();
								VideoInfo videoInfo2 = videoInfo;
								GeneralSettings general = settings.General;
								double num = (double)chosenFileLog.RotationDegrees;
								ColorCorrectionSettings colorCorrectionSettings = ccSettings;
								Action<string, int, double> action = null;
								Func<bool> func;
								if ((func = CS$<>8__locals1.<>9__5) == null)
								{
									func = (CS$<>8__locals1.<>9__5 = () => CS$<>8__locals1.<>4__this.RequestedCancel);
								}
								string error;
								string outputFile = RallyVideoCreator.BuildVideoWithAllRallies(list, videoInfo2, general, num, colorCorrectionSettings, out error, action, func);
								if (!string.IsNullOrEmpty(outputFile))
								{
									outputFiles.Add(outputFile);
								}
								if (!string.IsNullOrEmpty(error))
								{
									throw new Exception(error);
								}
								chosenFileLog.Save();
							}
						}
						catch (Exception e)
						{
							string text = "An error has been encountered in the conversion of file ";
							SingleFileViewModel singleFileViewModel = file;
							string finalError = text + ((singleFileViewModel != null) ? singleFileViewModel.ToString() : null) + " :\n\n" + e.ToString();
							Logger.Log(LogType.Error, finalError);
							MessageBox.Show(finalError);
							break;
						}
						int i = CS$<>8__locals3.CS$<>8__locals2.i;
						CS$<>8__locals3.CS$<>8__locals2.i = i + 1;
					}
					settings.General.AnalysedVideoPath = oldAnalysedVideoPath;
				}
				catch (Exception e2)
				{
					Logger.Log(LogType.Error, e2.ToString());
					MessageBox.Show(e2.ToString());
				}
				finally
				{
					if (outputFiles.Count > 1)
					{
						try
						{
							string outputFilePath = CS$<>8__locals1.<>4__this.OutputFilePath;
							ICollection<string> collection = outputFiles;
							Func<bool> func2;
							if ((func2 = CS$<>8__locals1.<>9__6) == null)
							{
								func2 = (CS$<>8__locals1.<>9__6 = () => CS$<>8__locals1.<>4__this.RequestedCancel);
							}
							string error2 = FFmpegCaller.JoinFiles(outputFilePath, collection, func2);
							if (!string.IsNullOrEmpty(error2))
							{
								Logger.Log(LogType.Error, error2);
								MessageBox.Show(error2, "Error");
							}
						}
						catch (Exception e3)
						{
							Logger.Log(LogType.Error, e3.ToString());
							MessageBox.Show(e3.ToString(), "Error");
						}
					}
					CS$<>8__locals1.<>4__this.OnProcessingOver();
				}
			});
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00005C88 File Offset: 0x00003E88
		private string GetFileStatus(string filePath)
		{
			string status = "";
			VideoInfo videoInfo = new VideoInfo(filePath);
			ProcessedFileLog chosenFileLog = ProcessedFileLog.GetOrCreateProcessedFileLog(filePath);
			try
			{
				int framesToProcess = this.MainVM.Settings.General.GetFinalFrameToProcess(videoInfo);
				if (framesToProcess <= chosenFileLog.LastParsedFrame)
				{
					string[] array = new string[5];
					array[0] = "Converted, ";
					array[1] = chosenFileLog.Rallies.Count((RallyEditData r) => r.IsSelected).ToString();
					array[2] = "/";
					array[3] = chosenFileLog.Rallies.Count.ToString();
					array[4] = " rallies";
					status = string.Concat(array);
				}
				else
				{
					status = string.Concat(new string[]
					{
						"Not converted (",
						chosenFileLog.LastParsedFrame.ToString(),
						"/",
						framesToProcess.ToString(),
						")"
					});
				}
			}
			catch
			{
			}
			return status;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00005D94 File Offset: 0x00003F94
		private void OnProcessingStarted()
		{
			base.ConvertCommand.Execute(null);
			base.OnPropertyChanged("CanProcessFiles");
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00005DB0 File Offset: 0x00003FB0
		private void UpdateProgressOver()
		{
			string message = (base.RequestedCancel ? "Cancelled" : "Completed");
			base.SendProgressInfo(message, base.RequestedCancel ? 0 : 100, base.ElapsedSeconds.TotalSeconds);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00005DF4 File Offset: 0x00003FF4
		private void OnProcessingOver()
		{
			base.IsConverting = false;
			base.CancelRequestHandled();
			this.UpdateProgressOver();
			base.OnPropertyChanged("CanProcessFiles");
			this.UpdateOutputFilePath();
			if (this.MainVM.Settings.General.BeepWhenFinished)
			{
				base.PlayConversionOverSound();
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00005E44 File Offset: 0x00004044
		private void FilesToJoin_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			this.MainVM.Settings.General.MultipleFilesPaths = string.Join(";", this.FilesToProcess.Select((SingleFileViewModel f) => f.FilePath));
			this.MainVM.Settings.Save();
			base.OnPropertyChanged("CanProcessFiles");
			this.UpdateOutputFilePath();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00005EBC File Offset: 0x000040BC
		private void UpdateOutputFilePath()
		{
			if (this.FilesToProcess.Count > 0)
			{
				string outputFolder = Path.GetDirectoryName(this.FilesToProcess.First<SingleFileViewModel>().FilePath) + "\\";
				this.OutputFilePath = FileManager.GetUnusedFilePathInFolderFromFileName("output.mp4", outputFolder, ".mp4");
				return;
			}
			this.OutputFilePath = string.Empty;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00005F19 File Offset: 0x00004119
		public void Remove(SingleFileViewModel fileToRemove)
		{
			this.FilesToProcess.Remove(fileToRemove);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00005F28 File Offset: 0x00004128
		protected override void ConvertInternal(object param)
		{
		}

		// Token: 0x04000086 RID: 134
		private const string _pathsSeparator = ";";

		// Token: 0x04000087 RID: 135
		private ColorCorrectionSettings _copiedColorSettings;

		// Token: 0x04000091 RID: 145
		private string _outputFilePath;
	}
}
