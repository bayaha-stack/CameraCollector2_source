using System;
using System.Collections.Generic;

namespace CameraCollector2
{
	// Token: 0x0200001B RID: 27
	internal class Settings
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00002655 File Offset: 0x00000855
		// (set) Token: 0x060000CB RID: 203 RVA: 0x0000265D File Offset: 0x0000085D
		public IList<string> IPRanges { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00002666 File Offset: 0x00000866
		// (set) Token: 0x060000CD RID: 205 RVA: 0x0000266E File Offset: 0x0000086E
		public IList<string> Passwords { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00002677 File Offset: 0x00000877
		// (set) Token: 0x060000CF RID: 207 RVA: 0x0000267F File Offset: 0x0000087F
		public string Ports { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00002688 File Offset: 0x00000888
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00002690 File Offset: 0x00000890
		public int numThreads { get; set; }
	}
}
