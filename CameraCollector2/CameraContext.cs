using Microsoft.EntityFrameworkCore;

namespace CameraCollector2;

public class CameraContext : DbContext
{
	public DbSet<Camera> Cameras { get; set; }

	public DbSet<CameraChannel> CameraChannels { get; set; }

	protected override void OnConfiguring(DbContextOptionsBuilder options)
	{
		options.UseSqlite("Data Source=data.db");
	}
}
