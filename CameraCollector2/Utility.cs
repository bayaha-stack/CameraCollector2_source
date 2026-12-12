using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace CameraCollector2
{
	// Token: 0x0200001C RID: 28
	internal class Utility
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x00007D40 File Offset: 0x00005F40
		public static bool checkIpValid(string Ip)
		{
			Ip = Ip.Replace(" ", "");
			string[] split = Ip.Split('.', StringSplitOptions.None);
			if (split.Length != 4)
			{
				return false;
			}
			for (int i = 0; i < 4; i++)
			{
				int sub = int.Parse(split[i]);
				if (sub > 255 || sub < 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00007D98 File Offset: 0x00005F98
		public static List<int> parsePort(string ports)
		{
			List<int> retPorts = new List<int>();
			ports = ports.Replace(" ", "");
			string[] _portSplit = ports.Split(',', StringSplitOptions.None);
			for (int i = 0; i < _portSplit.Length; i++)
			{
				if (!_portSplit[i].Contains("-"))
				{
					int j;
					if (int.TryParse(_portSplit[i], out j))
					{
						retPorts.Add(j);
					}
				}
				else
				{
					string[] _portSplit2 = _portSplit[i].Split('-', StringSplitOptions.None);
					int start;
					int end;
					if (_portSplit2.Length == 2 && int.TryParse(_portSplit2[0], out start) && int.TryParse(_portSplit2[1], out end))
					{
						for (int k = start; k <= end; k++)
						{
							retPorts.Add(k);
						}
					}
				}
			}
			return retPorts;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00007E44 File Offset: 0x00006044
		public static bool IsFileLocked(FileInfo file)
		{
			try
			{
				using (FileStream stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None))
				{
					stream.Close();
				}
			}
			catch (IOException)
			{
				return true;
			}
			return false;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00007E94 File Offset: 0x00006094
		public static bool CheckPortOpen(string ip, int port)
		{
			TcpClient client = new TcpClient();
			IAsyncResult result = client.BeginConnect(ip, port, null, null);
			try
			{
				if (!result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(1.0)))
				{
					return false;
				}
				client.EndConnect(result);
			}
			catch (Exception)
			{
				client.Close();
				return false;
			}
			finally
			{
				client.Close();
			}
			return true;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00007F0C File Offset: 0x0000610C
		public static string getIPFromDNS(string domain)
		{
			string result;
			try
			{
				IPAddress[] addresslist = Dns.GetHostAddresses(domain);
				if (addresslist.Length != 0)
				{
					result = addresslist[0].ToString();
				}
				else
				{
					result = string.Empty;
				}
			}
			catch (Exception)
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00007F54 File Offset: 0x00006154
		public static bool isHikvision(string IP, int Port, HttpClient httpClient)
		{
			string URL = string.Format("http://{0}:{1}/", IP, Port);
			bool result;
			try
			{
				HttpResponseMessage response = httpClient.GetAsync(URL).Result;
				if (response.IsSuccessStatusCode)
				{
					if (response.Content.ReadAsStringAsync().Result.Contains("/doc/page/login.asp?_"))
					{
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = false;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00007FC8 File Offset: 0x000061C8
		public static Task<bool> CheckLogin(string IP, int Port, string Username, string Password, HttpClient httpClient)
		{
			Utility.<CheckLogin>d__6 <CheckLogin>d__;
			<CheckLogin>d__.IP = IP;
			<CheckLogin>d__.Port = Port;
			<CheckLogin>d__.Username = Username;
			<CheckLogin>d__.Password = Password;
			<CheckLogin>d__.httpClient = httpClient;
			<CheckLogin>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<CheckLogin>d__.<>1__state = -1;
			<CheckLogin>d__.<>t__builder.Start<Utility.<CheckLogin>d__6>(ref <CheckLogin>d__);
			return <CheckLogin>d__.<>t__builder.Task;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00002699 File Offset: 0x00000899
		public static string GetDomain(string DomainName, string HostName)
		{
			if (string.IsNullOrEmpty(DomainName) || string.IsNullOrEmpty(HostName))
			{
				return string.Empty;
			}
			if (DomainName.Contains("."))
			{
				return DomainName;
			}
			return DomainName + "." + HostName;
		}
	}
}
