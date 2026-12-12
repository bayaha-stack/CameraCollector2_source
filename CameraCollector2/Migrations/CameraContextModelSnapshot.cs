using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CameraCollector2.Migrations
{
	// Token: 0x02000022 RID: 34
	[DbContext(typeof(CameraContext))]
	internal class CameraContextModelSnapshot : ModelSnapshot
	{
		// Token: 0x06000104 RID: 260 RVA: 0x0000AA54 File Offset: 0x00008C54
		protected override void BuildModel(ModelBuilder modelBuilder)
		{
			modelBuilder.HasAnnotation("ProductVersion", "3.1.5");
			modelBuilder.Entity("CameraCollector2.Camera", delegate(EntityTypeBuilder b)
			{
				b.Property<int>("CameraId").ValueGeneratedOnAdd().HasColumnType("INTEGER");
				b.Property<int>("AnalogCamera").HasColumnType("INTEGER");
				b.Property<int>("AppPort").HasColumnType("INTEGER");
				b.Property<DateTime>("CreateAt").HasColumnType("TEXT");
				b.Property<string>("DDNS_DomainName").HasColumnType("TEXT");
				b.Property<string>("DDNS_HostName").HasColumnType("TEXT");
				b.Property<string>("DeviceID").HasColumnType("TEXT");
				b.Property<string>("DeviceSerialNumber").HasColumnType("TEXT");
				b.Property<string>("DeviceType").HasColumnType("TEXT");
				b.Property<string>("DeviceUser").HasColumnType("TEXT");
				b.Property<int>("DigitalCamera").HasColumnType("INTEGER");
				b.Property<int>("DiskSize").HasColumnType("INTEGER");
				b.Property<string>("IP").HasColumnType("TEXT");
				b.Property<int>("NumberUsers").HasColumnType("INTEGER");
				b.Property<string>("Password").HasColumnType("TEXT");
				b.Property<int>("Port").HasColumnType("INTEGER");
				b.Property<DateTime>("UpdateAt").HasColumnType("TEXT");
				b.Property<string>("Username").HasColumnType("TEXT");
				b.Property<int>("status").HasColumnType("INTEGER");
				b.HasKey(new string[]
				{
					"CameraId"
				});
				b.ToTable("Cameras");
			});
			modelBuilder.Entity("CameraCollector2.CameraChannel", delegate(EntityTypeBuilder b)
			{
				b.Property<int>("CameraChannelId").ValueGeneratedOnAdd().HasColumnType("INTEGER");
				b.Property<int>("CameraId").HasColumnType("INTEGER");
				b.Property<string>("Channel").HasColumnType("TEXT");
				b.Property<string>("ImagePath").HasColumnType("TEXT");
				b.Property<bool>("Success").HasColumnType("INTEGER");
				b.HasKey(new string[]
				{
					"CameraChannelId"
				});
				b.HasIndex(new string[]
				{
					"CameraId"
				});
				b.ToTable("CameraChannels");
			});
			modelBuilder.Entity("CameraCollector2.CameraChannel", delegate(EntityTypeBuilder b)
			{
				b.HasOne("CameraCollector2.Camera", "Camera").WithMany("CameraChannel").HasForeignKey(new string[]
				{
					"CameraId"
				}).OnDelete(DeleteBehavior.Cascade).IsRequired(true);
			});
		}
	}
}
