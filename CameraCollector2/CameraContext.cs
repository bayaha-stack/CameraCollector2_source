using System;
using Microsoft.EntityFrameworkCore;

namespace CameraCollector2
{
	// Token: 0x02000017 RID: 23
	public class CameraContext : DbContext
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00002414 File Offset: 0x00000614
		// (set) Token: 0x0600008E RID: 142 RVA: 0x0000241C File Offset: 0x0000061C
		public DbSet<Camera> Cameras { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002425 File Offset: 0x00000625
		// (set) Token: 0x06000090 RID: 144 RVA: 0x0000242D File Offset: 0x0000062D
		public DbSet<CameraChannel> CameraChannels { get; set; }

		// Token: 0x06000091 RID: 145 RVA: 0x00002436 File Offset: 0x00000636
		protected override void OnConfiguring(DbContextOptionsBuilder options)
		{
			options.UseSqlite("Data Source=data.db", null);
		}
	}
}
