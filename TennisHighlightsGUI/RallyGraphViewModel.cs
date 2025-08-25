using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using TennisHighlights.Moves;
using TennisHighlights.Rallies;

namespace TennisHighlightsGUI
{
	// Token: 0x0200000D RID: 13
	public class RallyGraphViewModel : ViewModelBase
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00003A4C File Offset: 0x00001C4C
		public IReadOnlyList<AxisData> AxisDataTypes { get; } = new List<AxisData>(Enum.GetValues(typeof(AxisData)).Cast<AxisData>()).AsReadOnly();

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00003A54 File Offset: 0x00001C54
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00003A5C File Offset: 0x00001C5C
		public string PointDetails
		{
			get
			{
				return this._pointDetails;
			}
			set
			{
				if (this._pointDetails != value)
				{
					this._pointDetails = value;
					base.OnPropertyChanged("PointDetails");
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00003A7E File Offset: 0x00001C7E
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00003A86 File Offset: 0x00001C86
		public AxisData YAxisData
		{
			get
			{
				return this._yAxisData;
			}
			set
			{
				if (this._yAxisData != value)
				{
					this._yAxisData = value;
					this.RebuildPlot();
					base.OnPropertyChanged("YAxisData");
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00003AA9 File Offset: 0x00001CA9
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00003AB1 File Offset: 0x00001CB1
		public AxisData XAxisData
		{
			get
			{
				return this._xAxisData;
			}
			set
			{
				if (this._xAxisData != value)
				{
					this._xAxisData = value;
					this.RebuildPlot();
					base.OnPropertyChanged("XAxisData");
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00003AD4 File Offset: 0x00001CD4
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00003ADC File Offset: 0x00001CDC
		public PlotModel PlotModel
		{
			get
			{
				return this._plotModel;
			}
			set
			{
				this._plotModel = value;
				base.OnPropertyChanged("PlotModel");
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00003AF0 File Offset: 0x00001CF0
		public RallyGraphViewModel(RallyClassificationData rallyData)
		{
			this._rallyData = rallyData;
			this.RebuildPlot();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00003B30 File Offset: 0x00001D30
		private double GetRallyValue(Rally rally, AxisData dataType)
		{
			switch (dataType)
			{
			case AxisData.Duration:
				return (double)rally.DurationInFrames;
			case AxisData.TraveledDistance:
				return rally.GetBallTotalTravelDistance();
			case AxisData.DetectedFramesPercentage:
				return rally.DetectedFramesPercentage;
			case AxisData.NumberOfArcs:
				return (double)rally.Arcs.Count;
			case AxisData.AverageSpeed:
				return rally.Arcs.Sum((Arc a) => a.Stats.AverageSpeed) / (double)rally.Arcs.Count;
			case AxisData.TopSpeed:
				return rally.Arcs.Max((Arc a) => a.Stats.AverageSpeed);
			case AxisData.AverageAngles:
				return rally.Arcs.Sum((Arc a) => a.Stats.AverageAngles) / (double)rally.Arcs.Count;
			case AxisData.MaxAngles:
				return rally.Arcs.Max((Arc a) => a.Stats.AverageAngles);
			default:
				return 0.0;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00003C5A File Offset: 0x00001E5A
		[return: TupleElementNames(new string[] { "x", "y", "rally" })]
		private ValueTuple<double, double, ClassifiedRally> GetRallyPoint(ClassifiedRally classifiedRally)
		{
			return new ValueTuple<double, double, ClassifiedRally>(this.GetRallyValue(classifiedRally.Rally, this.XAxisData), this.GetRallyValue(classifiedRally.Rally, this.YAxisData), classifiedRally);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003C88 File Offset: 0x00001E88
		private void RebuildPlot()
		{
			if (this.PlotModel != null)
			{
				foreach (Series series in this.PlotModel.Series)
				{
					series.MouseDown -= this.Series_MouseDown;
				}
			}
			PlotModel model = new PlotModel();
			this._rallyPoints = this._rallyData.Rallies.Select((KeyValuePair<int, ClassifiedRally> r) => this.GetRallyPoint(r.Value)).ToList<ValueTuple<double, double, ClassifiedRally>>();
			double maxX = this._rallyPoints.Max(([TupleElementNames(new string[] { "x", "y", "rally" })] ValueTuple<double, double, ClassifiedRally> r) => r.Item1);
			double xMargin = maxX * 0.05;
			maxX += xMargin;
			double minX = this._rallyPoints.Min(([TupleElementNames(new string[] { "x", "y", "rally" })] ValueTuple<double, double, ClassifiedRally> r) => r.Item1) - xMargin;
			double maxY = this._rallyPoints.Max(([TupleElementNames(new string[] { "x", "y", "rally" })] ValueTuple<double, double, ClassifiedRally> r) => r.Item2);
			double yMargin = maxY * 0.05;
			maxY += yMargin;
			double minY = this._rallyPoints.Min(([TupleElementNames(new string[] { "x", "y", "rally" })] ValueTuple<double, double, ClassifiedRally> r) => r.Item2) - yMargin;
			ScatterSeries trueRallies = new ScatterSeries
			{
				Title = "Selected",
				MarkerFill = OxyColors.Green,
				MarkerType = MarkerType.Circle
			};
			ScatterSeries falseRallies = new ScatterSeries
			{
				Title = "Not selected",
				MarkerFill = OxyColors.Red,
				MarkerType = MarkerType.Triangle
			};
			foreach (ValueTuple<double, double, ClassifiedRally> rally in this._rallyPoints.Where(([TupleElementNames(new string[] { "x", "y", "rally" })] ValueTuple<double, double, ClassifiedRally> r) => r.Item3.WasChosen))
			{
				trueRallies.Points.Add(new ScatterPoint(rally.Item1, rally.Item2, double.NaN, double.NaN, null));
			}
			foreach (ValueTuple<double, double, ClassifiedRally> rally2 in this._rallyPoints.Where(([TupleElementNames(new string[] { "x", "y", "rally" })] ValueTuple<double, double, ClassifiedRally> r) => !r.Item3.WasChosen))
			{
				falseRallies.Points.Add(new ScatterPoint(rally2.Item1, rally2.Item2, double.NaN, double.NaN, null));
			}
			model.Series.Add(trueRallies);
			model.Series.Add(falseRallies);
			foreach (Series series2 in model.Series)
			{
				series2.MouseDown += this.Series_MouseDown;
			}
			model.Axes.Add(new LinearAxis
			{
				Title = this.XAxisData.GetDescription<AxisData>(),
				Position = AxisPosition.Bottom,
				Maximum = maxX,
				Minimum = minX
			});
			model.Axes.Add(new LinearAxis
			{
				Title = this.YAxisData.GetDescription<AxisData>(),
				Position = AxisPosition.Left,
				Maximum = maxY,
				Minimum = minY
			});
			this.PlotModel = model;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004038 File Offset: 0x00002238
		private void Series_MouseDown(object sender, OxyMouseDownEventArgs e)
		{
			DataPoint position = (sender as ScatterSeries).InverseTransform(e.Position);
			ClassifiedRally rally = this._rallyPoints.OrderBy(([TupleElementNames(new string[] { "x", "y", "rally" })] ValueTuple<double, double, ClassifiedRally> p) => Math.Pow(p.Item1 - position.X, 2.0) + Math.Pow(p.Item2 - position.Y, 2.0)).First<ValueTuple<double, double, ClassifiedRally>>().Item3;
			this.PointDetails = rally.ToString();
		}

		// Token: 0x04000048 RID: 72
		[TupleElementNames(new string[] { "x", "y", "rally" })]
		private List<ValueTuple<double, double, ClassifiedRally>> _rallyPoints;

		// Token: 0x0400004A RID: 74
		private readonly RallyClassificationData _rallyData;

		// Token: 0x0400004B RID: 75
		private string _pointDetails;

		// Token: 0x0400004C RID: 76
		private AxisData _yAxisData = AxisData.DetectedFramesPercentage;

		// Token: 0x0400004D RID: 77
		private AxisData _xAxisData;

		// Token: 0x0400004E RID: 78
		private PlotModel _plotModel;
	}
}
