using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace CameraCollector2;

internal class Utility
{
	public static bool checkIpValid(string Ip)
	{
		Ip = Ip.Replace(" ", "");
		string[] split = Ip.Split('.');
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

	public static List<int> parsePort(string ports)
	{
		List<int> retPorts = new List<int>();
		ports = ports.Replace(" ", "");
		string[] _portSplit1 = ports.Split(',');
		for (int i = 0; i < _portSplit1.Length; i++)
		{
			if (!_portSplit1[i].Contains("-"))
			{
				if (int.TryParse(_portSplit1[i], out var k))
				{
					retPorts.Add(k);
				}
				continue;
			}
			string[] _portSplit2 = _portSplit1[i].Split('-');
			if (_portSplit2.Length == 2 && int.TryParse(_portSplit2[0], out var start) && int.TryParse(_portSplit2[1], out var end))
			{
				for (int n = start; n <= end; n++)
				{
					retPorts.Add(n);
				}
			}
		}
		return retPorts;
	}

	public static bool IsFileLocked(FileInfo file)
	{
		try
		{
			using FileStream stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None);
			stream.Close();
		}
		catch (IOException)
		{
			return true;
		}
		return false;
	}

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

	public static string getIPFromDNS(string domain)
	{
		try
		{
			IPAddress[] addresslist = Dns.GetHostAddresses(domain);
			if (addresslist.Length != 0)
			{
				return addresslist[0].ToString();
			}
			return string.Empty;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	public static bool isHikvision(string IP, int Port, HttpClient httpClient)
	{
		string URL = $"http://{IP}:{Port}/";
		try
		{
			HttpResponseMessage response = httpClient.GetAsync(URL).Result;
			if (response.IsSuccessStatusCode)
			{
				if (response.Content.ReadAsStringAsync().Result.Contains("/doc/page/login.asp?_"))
				{
					return true;
				}
				return false;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static async Task<bool> CheckLogin(string IP, int Port, string Username, string Password, HttpClient httpClient)
	{
		string Path = "/ISAPI/System/DeviceInfo";
		string Url = $"http://{IP}:{Port}{Path}";
		DigestData digestData = new DigestData();
		try
		{
			HttpRequestMessage _request = new HttpRequestMessage
			{
				RequestUri = new Uri(Url),
				Method = HttpMethod.Get,
				Headers = { { "UserAgent", "Mozilla/5.0 (Windows NT 10.0; WOW64; Trident/7.0; rv:11.0) like Gecko" } }
			};
			HttpResponseMessage _response = await httpClient.SendAsync(_request);
			foreach (AuthenticationHeaderValue authRequest in _response.Headers.WwwAuthenticate)
			{
				if (authRequest.ToString().Contains("Digest"))
				{
					digestData.setHeader(authRequest.ToString());
				}
			}
			_response.Dispose();
			if (!digestData.ready)
			{
				return false;
			}
			string AuthResponse = digestData.getAuthHeader(Username, Password, "GET", Path);
			HttpRequestMessage request = new HttpRequestMessage
			{
				RequestUri = new Uri(Url),
				Method = HttpMethod.Get,
				Headers = 
				{
					{ "UserAgent", "Mozilla/5.0 (Windows NT 10.0; WOW64; Trident/7.0; rv:11.0) like Gecko" },
					{ "Authorization", AuthResponse }
				}
			};
			if ((await httpClient.SendAsync(request)).IsSuccessStatusCode)
			{
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static string GetDomain(string DomainName, string HostName)
	{
		if (!string.IsNullOrEmpty(DomainName) && !string.IsNullOrEmpty(HostName))
		{
			if (DomainName.Contains("."))
			{
				return DomainName;
			}
			return DomainName + "." + HostName;
		}
		return string.Empty;
	}
}
