using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TennisHighlights.Rallies;

namespace TennisHighlightsGUI
{
	// Token: 0x0200000B RID: 11
	public class RallyClassificationData
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000039F0 File Offset: 0x00001BF0
		public Dictionary<int, ClassifiedRally> Rallies { get; } = new Dictionary<int, ClassifiedRally>();

		// Token: 0x0600008F RID: 143 RVA: 0x000039F8 File Offset: 0x00001BF8
		public RallyClassificationData([TupleElementNames(new string[] { "rally", "wasChosen" })] List<ValueTuple<Rally, bool>> rallies)
		{
			this.Rallies = rallies.ToDictionary(([TupleElementNames(new string[] { "rally", "wasChosen" })] ValueTuple<Rally, bool> r) => rallies.IndexOf(r), ([TupleElementNames(new string[] { "rally", "wasChosen" })] ValueTuple<Rally, bool> r) => new ClassifiedRally(rallies.IndexOf(r), r.Item1, r.Item2));
		}
	}
}
