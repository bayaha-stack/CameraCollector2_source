using System;

namespace CameraCollector2
{
	// Token: 0x02000011 RID: 17
	internal class HTTPResponse
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002279 File Offset: 0x00000479
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002281 File Offset: 0x00000481
		public bool Success { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600005F RID: 95 RVA: 0x0000228A File Offset: 0x0000048A
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002292 File Offset: 0x00000492
		public int StatusCode { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000061 RID: 97 RVA: 0x0000229B File Offset: 0x0000049B
		// (set) Token: 0x06000062 RID: 98 RVA: 0x000022A3 File Offset: 0x000004A3
		public string Body { get; set; }
	}
}
