using System;
using System.Collections.Generic;

namespace CameraCollector2
{
	// Token: 0x02000018 RID: 24
	public class Camera
	{
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000244D File Offset: 0x0000064D
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00002455 File Offset: 0x00000655
		public int CameraId { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000095 RID: 149 RVA: 0x0000245E File Offset: 0x0000065E
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00002466 File Offset: 0x00000666
		public string IP { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000246F File Offset: 0x0000066F
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00002477 File Offset: 0x00000677
		public int Port { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002480 File Offset: 0x00000680
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00002488 File Offset: 0x00000688
		public int AppPort { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00002491 File Offset: 0x00000691
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00002499 File Offset: 0x00000699
		public string Username { get; set; } = "admin";

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000024A2 File Offset: 0x000006A2
		// (set) Token: 0x0600009E RID: 158 RVA: 0x000024AA File Offset: 0x000006AA
		public string Password { get; set; } = "";

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000024B3 File Offset: 0x000006B3
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x000024BB File Offset: 0x000006BB
		public string DDNS_DomainName { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x000024C4 File Offset: 0x000006C4
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000024CC File Offset: 0x000006CC
		public string DDNS_HostName { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000024D5 File Offset: 0x000006D5
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x000024DD File Offset: 0x000006DD
		public int NumberUsers { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000024E6 File Offset: 0x000006E6
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x000024EE File Offset: 0x000006EE
		public string DeviceUser { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000024F7 File Offset: 0x000006F7
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000024FF File Offset: 0x000006FF
		public int DiskSize { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002508 File Offset: 0x00000708
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00002510 File Offset: 0x00000710
		public int AnalogCamera { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002519 File Offset: 0x00000719
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00002521 File Offset: 0x00000721
		public List<CameraChannel> CameraChannel { get; set; } = new List<CameraChannel>();

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000AD RID: 173 RVA: 0x0000252A File Offset: 0x0000072A
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00002532 File Offset: 0x00000732
		public int DigitalCamera { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000AF RID: 175 RVA: 0x0000253B File Offset: 0x0000073B
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00002543 File Offset: 0x00000743
		public string DeviceType { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x0000254C File Offset: 0x0000074C
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00002554 File Offset: 0x00000754
		public string DeviceID { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x0000255D File Offset: 0x0000075D
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00002565 File Offset: 0x00000765
		public string DeviceSerialNumber { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000256E File Offset: 0x0000076E
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00002576 File Offset: 0x00000776
		public int status { get; set; } = 1;

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000257F File Offset: 0x0000077F
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00002587 File Offset: 0x00000787
		public DateTime CreateAt { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00002590 File Offset: 0x00000790
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00002598 File Offset: 0x00000798
		public DateTime UpdateAt { get; set; }
	}
}
