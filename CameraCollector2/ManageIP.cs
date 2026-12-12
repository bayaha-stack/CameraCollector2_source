using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace CameraCollector2;

internal class ManageIP
{
	private int[] startIP = new int[4];

	private int[] endIP = new int[4];

	private int[] currentIP = new int[4];

	private List<string> IPRange;

	private int currentIndex;

	public ManageIP(string _startIP, string _endIP)
	{
		startIP = parseIP(_startIP);
		endIP = parseIP(_endIP);
		currentIP = startIP;
	}

	public ManageIP(string IP, int subnet)
	{
		if (!Utility.checkIpValid(IP))
		{
			throw new Exception("Invalid IP Address!");
		}
		initIPSubnet(IP, subnet);
	}

	private void initIPSubnet(string IP, int Subnet)
	{
		IPAddress ip = IPAddress.Parse(IP);
		int value = ~(-1 >>> Subnet);
		byte[] ipBytes = ip.GetAddressBytes();
		byte[] maskBytes = Enumerable.Reverse(BitConverter.GetBytes((uint)value)).ToArray();
		byte[] startIPBytes = new byte[ipBytes.Length];
		byte[] endIPBytes = new byte[ipBytes.Length];
		for (int i = 0; i < ipBytes.Length; i++)
		{
			startIPBytes[i] = (byte)(ipBytes[i] & maskBytes[i]);
			endIPBytes[i] = (byte)(ipBytes[i] | ~maskBytes[i]);
		}
		IPAddress startIP = new IPAddress(startIPBytes);
		IPAddress endIP = new IPAddress(endIPBytes);
		this.startIP = parseIP(startIP.ToString());
		if (this.startIP[3] == 0)
		{
			this.startIP[3] = 1;
		}
		this.endIP = parseIP(endIP.ToString());
		currentIP = this.startIP;
	}

	public ManageIP(List<string> _IPRange)
	{
		IPRange = _IPRange;
		initNewIPRange();
		currentIndex++;
	}

	private void initNewIPRange()
	{
		if (IPRange.Count <= currentIndex)
		{
			return;
		}
		if (IPRange[currentIndex].Contains("/"))
		{
			string[] IPSubnet = IPRange[currentIndex].Split("/");
			if (Utility.checkIpValid(IPSubnet[0]) && int.TryParse(IPSubnet[1], out var subnet) && subnet > 0 && subnet < 33)
			{
				initIPSubnet(IPSubnet[0], subnet);
			}
		}
		if (IPRange[currentIndex].Contains("-"))
		{
			string[] IPMinMax = IPRange[currentIndex].Split("-");
			if (Utility.checkIpValid(IPMinMax[0]) && Utility.checkIpValid(IPMinMax[1]))
			{
				startIP = parseIP(IPMinMax[0]);
				endIP = parseIP(IPMinMax[1]);
				currentIP = startIP;
			}
		}
	}

	private int[] parseIP(string ip)
	{
		string[] subip = ip.Split('.');
		int[] IP = new int[4];
		for (int i = 0; i < 4; i++)
		{
			IP[i] = int.Parse(subip[i]);
		}
		return IP;
	}

	private bool checkEnd(int[] ip1, int[] ip2)
	{
		if (ip1[0] > ip2[0])
		{
			return true;
		}
		if (ip1[1] > ip2[1])
		{
			return true;
		}
		if (ip1[2] > ip2[2])
		{
			return true;
		}
		if (ip1[3] > ip2[3])
		{
			return true;
		}
		return false;
	}

	public bool StartIsLowerThanEnd()
	{
		if (checkEnd(startIP, endIP))
		{
			return false;
		}
		return true;
	}

	public string getNextIP()
	{
		if (currentIP[3] == 254)
		{
			currentIP[3] = 1;
			if (currentIP[2] == 255)
			{
				currentIP[2] = 0;
				if (currentIP[1] == 255)
				{
					currentIP[1] = 0;
					if (currentIP[0] == 255)
					{
						return string.Empty;
					}
					currentIP[0] = currentIP[0] + 1;
				}
				else
				{
					currentIP[1] = currentIP[1] + 1;
				}
			}
			else
			{
				currentIP[2] = currentIP[2] + 1;
			}
		}
		else
		{
			currentIP[3] = currentIP[3] + 1;
		}
		if (!checkEnd(currentIP, endIP))
		{
			return currentIP[0] + "." + currentIP[1] + "." + currentIP[2] + "." + currentIP[3];
		}
		if (IPRange.Count > currentIndex)
		{
			initNewIPRange();
			currentIndex++;
			return currentIP[0] + "." + currentIP[1] + "." + currentIP[2] + "." + currentIP[3];
		}
		return string.Empty;
	}
}
