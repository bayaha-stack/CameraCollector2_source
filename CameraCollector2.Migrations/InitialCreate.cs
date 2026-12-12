using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace CameraCollector2.Migrations;

[DbContext(typeof(CameraContext))]
[Migration("20200630063649_InitialCreate")]
public class InitialCreate : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("Cameras", (ColumnsBuilder table) => new
		{
			CameraId = table.Column<int>().Annotation("Sqlite:Autoincrement", true),
			IP = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			Port = table.Column<int>(),
			AppPort = table.Column<int>(),
			Username = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			Password = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			DDNS_DomainName = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			DDNS_HostName = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			NumberUsers = table.Column<int>(),
			DeviceUser = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			DiskSize = table.Column<int>(),
			AnalogCamera = table.Column<int>(),
			DigitalCamera = table.Column<int>(),
			DeviceType = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			DeviceID = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			DeviceSerialNumber = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			status = table.Column<int>(),
			CreateAt = table.Column<DateTime>(),
			UpdateAt = table.Column<DateTime>()
		}, null, table =>
		{
			table.PrimaryKey("PK_Cameras", x => x.CameraId);
		});
		migrationBuilder.CreateTable("CameraChannels", (ColumnsBuilder table) => new
		{
			CameraChannelId = table.Column<int>().Annotation("Sqlite:Autoincrement", true),
			Success = table.Column<bool>(),
			Channel = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			ImagePath = table.Column<string>(null, null, null, rowVersion: false, null, nullable: true),
			CameraId = table.Column<int>()
		}, null, table =>
		{
			table.PrimaryKey("PK_CameraChannels", x => x.CameraChannelId);
			table.ForeignKey("FK_CameraChannels_Cameras_CameraId", x => x.CameraId, "Cameras", "CameraId", null, ReferentialAction.NoAction, ReferentialAction.Cascade);
		});
		migrationBuilder.CreateIndex("IX_CameraChannels_CameraId", "CameraChannels", "CameraId");
		migrationBuilder.CreateIndex("IX_Cameras_DeviceSerialNumber", "Cameras", "DeviceSerialNumber");
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("CameraChannels");
		migrationBuilder.DropTable("Cameras");
	}

	protected override void BuildTargetModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "3.1.5");
		modelBuilder.Entity("CameraCollector2.Camera", (EntityTypeBuilder b) =>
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
			b.HasKey("CameraId");
			b.ToTable("Cameras");
		});
		modelBuilder.Entity("CameraCollector2.CameraChannel", (EntityTypeBuilder b) =>
		{
			b.Property<int>("CameraChannelId").ValueGeneratedOnAdd().HasColumnType("INTEGER");
			b.Property<int>("CameraId").HasColumnType("INTEGER");
			b.Property<string>("Channel").HasColumnType("TEXT");
			b.Property<string>("ImagePath").HasColumnType("TEXT");
			b.Property<bool>("Success").HasColumnType("INTEGER");
			b.HasKey("CameraChannelId");
			b.HasIndex("CameraId");
			b.ToTable("CameraChannels");
		});
		modelBuilder.Entity("CameraCollector2.CameraChannel", (EntityTypeBuilder b) =>
		{
			b.HasOne("CameraCollector2.Camera", "Camera").WithMany("CameraChannel").HasForeignKey("CameraId")
				.OnDelete(DeleteBehavior.Cascade)
				.IsRequired();
		});
	}
}
