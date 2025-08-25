using System;
using System.Drawing;

namespace TennisHighlightsGUI
{
	// Token: 0x02000008 RID: 8
	public class ProgressInfo
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003786 File Offset: 0x00001986
		public Bitmap PreviewImage { get; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000378E File Offset: 0x0000198E
		public int ProgressPercent { get; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003796 File Offset: 0x00001996
		public string ProgressDetails { get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000379E File Offset: 0x0000199E
		public double ProgressSpeed { get; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000037A6 File Offset: 0x000019A6
		public double RemainingSeconds { get; }

		// Token: 0x06000078 RID: 120 RVA: 0x000037AE File Offset: 0x000019AE
		public ProgressInfo(Bitmap previewImage, int progressPercent, string progressDetails, double remainingSeconds)
		{
			this.PreviewImage = previewImage;
			this.ProgressPercent = progressPercent;
			this.ProgressSpeed = this.ProgressSpeed;
			this.ProgressDetails = progressDetails;
			this.RemainingSeconds = remainingSeconds;
		}
	}
}
