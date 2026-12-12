using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace CameraCollector2.Migrations
{
	// Token: 0x02000020 RID: 32
	[DbContext(typeof(CameraContext))]
	[Migration("20200630063649_InitialCreate")]
	public class InitialCreate : Migration
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x0000A124 File Offset: 0x00008324
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable("Cameras", (ColumnsBuilder table) => new
			{
				CameraId = table.Column<int>(null, null, null, false, null, false, null, null, null, null, null).Annotation("Sqlite:Autoincrement", true),
				IP = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				Port = table.Column<int>(null, null, null, false, null, false, null, null, null, null, null),
				AppPort = table.Column<int>(null, null, null, false, null, false, null, null, null, null, null),
				Username = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				Password = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				DDNS_DomainName = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				DDNS_HostName = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				NumberUsers = table.Column<int>(null, null, null, false, null, false, null, null, null, null, null),
				DeviceUser = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				DiskSize = table.Column<int>(null, null, null, false, null, false, null, null, null, null, null),
				AnalogCamera = table.Column<int>(null, null, null, false, null, false, null, null, null, null, null),
				DigitalCamera = table.Column<int>(null, null, null, false, null, false, null, null, null, null, null),
				DeviceType = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				DeviceID = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				DeviceSerialNumber = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				status = table.Column<int>(null, null, null, false, null, false, null, null, null, null, null),
				CreateAt = table.Column<DateTime>(null, null, null, false, null, false, null, null, null, null, null),
				UpdateAt = table.Column<DateTime>(null, null, null, false, null, false, null, null, null, null, null)
			}, null, delegate(table)
			{
				table.PrimaryKey("PK_Cameras", (<>f__AnonymousType0<OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>> x) => x.CameraId);
			}, null);
			migrationBuilder.CreateTable("CameraChannels", (ColumnsBuilder table) => new
			{
				CameraChannelId = table.Column<int>(null, null, null, false, null, false, null, null, null, null, null).Annotation("Sqlite:Autoincrement", true),
				Success = table.Column<bool>(null, null, null, false, null, false, null, null, null, null, null),
				Channel = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				ImagePath = table.Column<string>(null, null, null, false, null, true, null, null, null, null, null),
				CameraId = table.Column<int>(null, null, null, false, null, false, null, null, null, null, null)
			}, null, delegate(table)
			{
				table.PrimaryKey("PK_CameraChannels", (<>f__AnonymousType1<OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>> x) => x.CameraChannelId);
				table.ForeignKey("FK_CameraChannels_Cameras_CameraId", (<>f__AnonymousType1<OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>, OperationBuilder<AddColumnOperation>> x) => x.CameraId, "Cameras", "CameraId", null, ReferentialAction.NoAction, ReferentialAction.Cascade);
			}, null);
			migrationBuilder.CreateIndex("IX_CameraChannels_CameraId", "CameraChannels", "CameraId", null, false, null);
			migrationBuilder.CreateIndex("IX_Cameras_DeviceSerialNumber", "Cameras", "DeviceSerialNumber", null, false, null);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00002776 File Offset: 0x00000976
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable("CameraChannels", null);
			migrationBuilder.DropTable("Cameras", null);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000A1FC File Offset: 0x000083FC
		protected override void BuildTargetModel(ModelBuilder modelBuilder)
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
