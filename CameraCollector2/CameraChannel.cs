using System;

namespace CameraCollector2
{
	// Token: 0x02000019 RID: 25
	public class CameraChannel
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000025D1 File Offset: 0x000007D1
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000025D9 File Offset: 0x000007D9
		public int CameraChannelId { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000025E2 File Offset: 0x000007E2
		// (set) Token: 0x060000BF RID: 191 RVA: 0x000025EA File Offset: 0x000007EA
		public bool Success { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000025F3 File Offset: 0x000007F3
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x000025FB File Offset: 0x000007FB
		public string Channel { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00002604 File Offset: 0x00000804
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x0000260C File Offset: 0x0000080C
		public string ImagePath { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002615 File Offset: 0x00000815
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x0000261D File Offset: 0x0000081D
		public int CameraId { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00002626 File Offset: 0x00000826
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x0000262E File Offset: 0x0000082E
		public Camera Camera { get; set; }
	}
}
