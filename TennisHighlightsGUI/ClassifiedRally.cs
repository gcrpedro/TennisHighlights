using System;
using TennisHighlights.Rallies;

namespace TennisHighlightsGUI
{
	// Token: 0x0200000A RID: 10
	public class ClassifiedRally
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00003979 File Offset: 0x00001B79
		public bool WasChosen { get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00003981 File Offset: 0x00001B81
		public Rally Rally { get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00003989 File Offset: 0x00001B89
		public int Index { get; }

		// Token: 0x0600008C RID: 140 RVA: 0x00003991 File Offset: 0x00001B91
		public ClassifiedRally(int index, Rally rally, bool wasChosen)
		{
			this.Index = index;
			this.Rally = rally;
			this.WasChosen = wasChosen;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000039B0 File Offset: 0x00001BB0
		public override string ToString()
		{
			return string.Format("Index: {0}, Chosen: {1}, Rally: {2}", this.Index.ToString("D3"), this.WasChosen, this.Rally.ToString());
		}
	}
}
