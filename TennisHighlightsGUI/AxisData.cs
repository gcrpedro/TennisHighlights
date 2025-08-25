using System;
using System.ComponentModel;

namespace TennisHighlightsGUI
{
	// Token: 0x0200000C RID: 12
	public enum AxisData
	{
		// Token: 0x04000040 RID: 64
		[Description("Duration (frames)")]
		Duration,
		// Token: 0x04000041 RID: 65
		[Description("Traveled distance")]
		TraveledDistance,
		// Token: 0x04000042 RID: 66
		[Description("Detected balls/frame %")]
		DetectedFramesPercentage,
		// Token: 0x04000043 RID: 67
		[Description("Number of arcs")]
		NumberOfArcs,
		// Token: 0x04000044 RID: 68
		[Description("Average speed per arc")]
		AverageSpeed,
		// Token: 0x04000045 RID: 69
		[Description("Top arc speed")]
		TopSpeed,
		// Token: 0x04000046 RID: 70
		[Description("Average angles per arc")]
		AverageAngles,
		// Token: 0x04000047 RID: 71
		[Description("Top arc angles")]
		MaxAngles
	}
}
