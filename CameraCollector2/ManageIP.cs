using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace CameraCollector2
{
	// Token: 0x02000016 RID: 22
	internal class ManageIP
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00007848 File Offset: 0x00005A48
		public ManageIP(string _startIP, string _endIP)
		{
			this.startIP = this.parseIP(_startIP);
			this.endIP = this.parseIP(_endIP);
			this.currentIP = this.startIP;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000078A8 File Offset: 0x00005AA8
		public ManageIP(string IP, int subnet)
		{
			if (!Utility.checkIpValid(IP))
			{
				throw new Exception("Invalid IP Address!");
			}
			this.initIPSubnet(IP, subnet);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000078FC File Offset: 0x00005AFC
		private void initIPSubnet(string IP, int Subnet)
		{
			IPAddress ip = IPAddress.Parse(IP);
			uint value = ~(uint.MaxValue >> Subnet);
			byte[] ipBytes = ip.GetAddressBytes();
			byte[] maskBytes = BitConverter.GetBytes(value).Reverse<byte>().ToArray<byte>();
			byte[] startIPBytes = new byte[ipBytes.Length];
			byte[] endIPBytes = new byte[ipBytes.Length];
			for (int i = 0; i < ipBytes.Length; i++)
			{
				startIPBytes[i] = (ipBytes[i] & maskBytes[i]);
				endIPBytes[i] = (ipBytes[i] | ~maskBytes[i]);
			}
			IPAddress startIP = new IPAddress(startIPBytes);
			IPAddress endIP = new IPAddress(endIPBytes);
			this.startIP = this.parseIP(startIP.ToString());
			if (this.startIP[3] == 0)
			{
				this.startIP[3] = 1;
			}
			this.endIP = this.parseIP(endIP.ToString());
			this.currentIP = this.startIP;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000079CC File Offset: 0x00005BCC
		public ManageIP(List<string> _IPRange)
		{
			this.IPRange = _IPRange;
			this.initNewIPRange();
			this.currentIndex++;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00007A20 File Offset: 0x00005C20
		private void initNewIPRange()
		{
			if (this.IPRange.Count > this.currentIndex)
			{
				if (this.IPRange[this.currentIndex].Contains("/"))
				{
					string[] IPSubnet = this.IPRange[this.currentIndex].Split("/", StringSplitOptions.None);
					int subnet;
					if (Utility.checkIpValid(IPSubnet[0]) && int.TryParse(IPSubnet[1], out subnet) && subnet > 0 && subnet < 33)
					{
						this.initIPSubnet(IPSubnet[0], subnet);
					}
				}
				if (this.IPRange[this.currentIndex].Contains("-"))
				{
					string[] IPMinMax = this.IPRange[this.currentIndex].Split("-", StringSplitOptions.None);
					if (Utility.checkIpValid(IPMinMax[0]) && Utility.checkIpValid(IPMinMax[1]))
					{
						this.startIP = this.parseIP(IPMinMax[0]);
						this.endIP = this.parseIP(IPMinMax[1]);
						this.currentIP = this.startIP;
					}
				}
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00007B20 File Offset: 0x00005D20
		private int[] parseIP(string ip)
		{
			string[] subip = ip.Split('.', StringSplitOptions.None);
			int[] IP = new int[4];
			for (int i = 0; i < 4; i++)
			{
				IP[i] = int.Parse(subip[i]);
			}
			return IP;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000023D0 File Offset: 0x000005D0
		private bool checkEnd(int[] ip1, int[] ip2)
		{
			return ip1[0] > ip2[0] || ip1[1] > ip2[1] || ip1[2] > ip2[2] || ip1[3] > ip2[3];
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000023FB File Offset: 0x000005FB
		public bool StartIsLowerThanEnd()
		{
			return !this.checkEnd(this.startIP, this.endIP);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00007B58 File Offset: 0x00005D58
		public string getNextIP()
		{
			if (this.currentIP[3] == 254)
			{
				this.currentIP[3] = 1;
				if (this.currentIP[2] == 255)
				{
					this.currentIP[2] = 0;
					if (this.currentIP[1] == 255)
					{
						this.currentIP[1] = 0;
						if (this.currentIP[0] == 255)
						{
							return string.Empty;
						}
						this.currentIP[0] = this.currentIP[0] + 1;
					}
					else
					{
						this.currentIP[1] = this.currentIP[1] + 1;
					}
				}
				else
				{
					this.currentIP[2] = this.currentIP[2] + 1;
				}
			}
			else
			{
				this.currentIP[3] = this.currentIP[3] + 1;
			}
			if (!this.checkEnd(this.currentIP, this.endIP))
			{
				return string.Concat(new string[]
				{
					this.currentIP[0].ToString(),
					".",
					this.currentIP[1].ToString(),
					".",
					this.currentIP[2].ToString(),
					".",
					this.currentIP[3].ToString()
				});
			}
			if (this.IPRange.Count > this.currentIndex)
			{
				this.initNewIPRange();
				this.currentIndex++;
				return string.Concat(new string[]
				{
					this.currentIP[0].ToString(),
					".",
					this.currentIP[1].ToString(),
					".",
					this.currentIP[2].ToString(),
					".",
					this.currentIP[3].ToString()
				});
			}
			return string.Empty;
		}

		// Token: 0x040000A2 RID: 162
		private int[] startIP = new int[4];

		// Token: 0x040000A3 RID: 163
		private int[] endIP = new int[4];

		// Token: 0x040000A4 RID: 164
		private int[] currentIP = new int[4];

		// Token: 0x040000A5 RID: 165
		private List<string> IPRange;

		// Token: 0x040000A6 RID: 166
		private int currentIndex;
	}
}
