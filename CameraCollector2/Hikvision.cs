using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Xml;

namespace CameraCollector2;

internal class Hikvision
{
	public Camera camera;

	private DigestData _DigestData;

	private string SavePath;

	public HttpClient httpClient { get; set; }

	public Hikvision(string IP, int Port, string Username, string Password)
	{
		camera = new Camera();
		camera.IP = IP;
		camera.Port = Port;
		camera.Username = Username;
		camera.Password = Password;
		SavePath = Directory.GetCurrentDirectory() + "\\data\\";
		if (!Directory.Exists(SavePath))
		{
			Directory.CreateDirectory(SavePath);
		}
	}

	public async Task<bool> LoadDeviceInfo()
	{
		bool ret = true;
		if (!(await DeviceInfo()))
		{
			ret = false;
		}
		else
		{
			List<Task> tasks = new List<Task>();
			tasks.Add(DeviceDDNSInfo());
			tasks.Add(DevicePort());
			tasks.Add(DeviceUsers());
			tasks.Add(DeviceDiskInfo());
			tasks.Add(DeviceDiskInfo());
			if (camera.DeviceType != "IPC")
			{
				tasks.Add(DeviceDigitalCamera());
				tasks.Add(DeviceAnalogCamera());
			}
			else
			{
				camera.DigitalCamera = 1;
				tasks.Add(GetIPCImage());
			}
			Task t = Task.WhenAll(tasks);
			try
			{
				t.Wait();
			}
			catch
			{
			}
			if (t.Status == TaskStatus.RanToCompletion)
			{
				ret = true;
			}
			else if (t.Status == TaskStatus.Faulted)
			{
				ret = false;
			}
		}
		return ret;
	}

	private async Task<bool> DeviceInfo()
	{
		HTTPResponse response = await GetRequest("/ISAPI/System/DeviceInfo");
		if (response.Success && response.StatusCode == 200)
		{
			_ = string.Empty;
			string DeviceType = string.Empty;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(response.Body);
			XmlNodeList DeviceNameNode = xmlDocument.GetElementsByTagName("deviceName");
			if (DeviceNameNode.Count > 0)
			{
				_ = DeviceNameNode[0].InnerText;
			}
			XmlNodeList DeviceTypeNode = xmlDocument.GetElementsByTagName("deviceType");
			if (DeviceTypeNode.Count > 0)
			{
				DeviceType = DeviceTypeNode[0].InnerText;
			}
			XmlNodeList SerialNumberNode = xmlDocument.GetElementsByTagName("serialNumber");
			if (SerialNumberNode.Count > 0)
			{
				camera.DeviceSerialNumber = SerialNumberNode[0].InnerText;
			}
			XmlNodeList DeviceIDNode = xmlDocument.GetElementsByTagName("deviceID");
			if (DeviceIDNode.Count > 0)
			{
				camera.DeviceID = DeviceIDNode[0].InnerText;
			}
			if (DeviceType.Contains("IPCamera"))
			{
				camera.DeviceType = "IPC";
			}
			else
			{
				camera.DeviceType = "DVR";
			}
			return true;
		}
		return false;
	}

	private async Task<bool> DeviceDDNSInfo()
	{
		HTTPResponse response = await GetRequest("/ISAPI/System/Network/DDNS");
		if (response.Success && response.StatusCode == 200)
		{
			bool isEnabled = false;
			XmlDocument XmlDoc = new XmlDocument();
			XmlDoc.LoadXml(response.Body);
			XmlNodeList EnabledNode = XmlDoc.GetElementsByTagName("enabled");
			if (EnabledNode.Count > 0 && EnabledNode[0].InnerText == "true")
			{
				isEnabled = true;
			}
			if (isEnabled)
			{
				XmlNodeList DeviceDomainNameNode = XmlDoc.GetElementsByTagName("deviceDomainName");
				XmlNodeList HostNameNode = XmlDoc.GetElementsByTagName("hostName");
				if (DeviceDomainNameNode.Count > 0 && HostNameNode.Count > 0)
				{
					camera.DDNS_DomainName = DeviceDomainNameNode[0].InnerText;
					camera.DDNS_HostName = HostNameNode[0].InnerText;
				}
			}
			return true;
		}
		return false;
	}

	private async Task<bool> DevicePort()
	{
		HTTPResponse response = await GetRequest("/ISAPI/Security/adminAccesses");
		if (response.Success && response.StatusCode == 200)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(response.Body);
			XmlNodeList AccessProtocolsNode = xmlDocument.GetElementsByTagName("AdminAccessProtocol");
			for (int i = 0; i < AccessProtocolsNode.Count; i++)
			{
				foreach (XmlNode childNode in AccessProtocolsNode[i].ChildNodes)
				{
					if (!(childNode.InnerText == "DEV_MANAGE"))
					{
						continue;
					}
					foreach (XmlNode xmlNode in AccessProtocolsNode[i].ChildNodes)
					{
						if (xmlNode.Name == "portNo")
						{
							camera.AppPort = int.Parse(xmlNode.InnerText);
							break;
						}
					}
				}
			}
			return true;
		}
		return false;
	}

	private async Task<bool> DeviceUsers()
	{
		HTTPResponse response = await GetRequest("/ISAPI/Security/users");
		if (response.Success && response.StatusCode == 200)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(response.Body);
			XmlNodeList UsersNode = xmlDocument.GetElementsByTagName("userName");
			this.camera.NumberUsers = UsersNode.Count;
			for (int i = 0; i < UsersNode.Count; i++)
			{
				if (i == 0)
				{
					this.camera.DeviceUser += UsersNode[i].InnerText;
					continue;
				}
				Camera camera = this.camera;
				camera.DeviceUser = camera.DeviceUser + ", " + UsersNode[i].InnerText;
			}
			return true;
		}
		return false;
	}

	private async Task<bool> DeviceDiskInfo()
	{
		HTTPResponse response = await GetRequest("/ISAPI/ContentMgmt/Storage");
		if (response.Success && response.StatusCode == 200)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(response.Body);
			XmlNodeList capacity = xmlDocument.GetElementsByTagName("capacity");
			if (capacity.Count > 0)
			{
				camera.DiskSize = int.Parse(capacity[0].InnerText) / 1024;
			}
			return true;
		}
		return false;
	}

	private async Task<bool> DeviceDigitalCamera()
	{
		HTTPResponse response = await GetRequest("/ISAPI/ContentMgmt/InputProxy/channels");
		if (response.Success && response.StatusCode == 200)
		{
			int totalChannel = 0;
			XmlDocument XmlDoc = new XmlDocument();
			XmlDoc.LoadXml(response.Body);
			XmlNodeList Channels = XmlDoc.GetElementsByTagName("InputProxyChannel");
			for (int i = 0; i < Channels.Count; i++)
			{
				_ = string.Empty;
				_ = string.Empty;
				XmlNodeList Channel = Channels[i].ChildNodes;
				for (int j = 0; j < Channel.Count; j++)
				{
					if (Channel[j].Name == "id")
					{
						string channelNum = Channel[j].InnerText + "01";
						CameraChannel cameraChannel = await GetImage(channelNum);
						if (cameraChannel.Success)
						{
							camera.CameraChannel.Add(cameraChannel);
							totalChannel++;
						}
					}
				}
			}
			camera.DigitalCamera = totalChannel;
			return true;
		}
		return false;
	}

	private async Task<bool> DeviceAnalogCamera()
	{
		HTTPResponse response = await GetRequest("/ISAPI/System/Video/Input");
		if (response.Success && response.StatusCode == 200)
		{
			int totalChannel = 0;
			XmlDocument XmlDoc = new XmlDocument();
			XmlDoc.LoadXml(response.Body);
			XmlNodeList Channels = XmlDoc.GetElementsByTagName("VideoInputChannel");
			for (int i = 0; i < Channels.Count; i++)
			{
				XmlNodeList Channel = Channels[i].ChildNodes;
				string channelNum = string.Empty;
				string resDesc = string.Empty;
				for (int j = 0; j < Channel.Count; j++)
				{
					if (Channel[j].Name == "id")
					{
						channelNum = Channel[j].InnerText + "01";
					}
					if (Channel[j].Name == "resDesc")
					{
						resDesc = Channel[j].InnerText;
					}
				}
				if (resDesc != "NO VIDEO")
				{
					totalChannel++;
					CameraChannel cameraChannel = await GetImage(channelNum);
					if (cameraChannel.Success)
					{
						camera.CameraChannel.Add(cameraChannel);
					}
				}
			}
			camera.AnalogCamera = totalChannel;
			return true;
		}
		return false;
	}

	private async Task<bool> GetIPCImage()
	{
		CameraChannel cameraChannel = await GetImage("1");
		camera.CameraChannel.Add(cameraChannel);
		return true;
	}

	public async Task<HTTPResponse> GetRequest(string Path)
	{
		string Url = $"http://{camera.IP}:{camera.Port}{Path}";
		try
		{
			if (_DigestData == null)
			{
				HttpRequestMessage _request = new HttpRequestMessage
				{
					RequestUri = new Uri(Url),
					Method = HttpMethod.Get,
					Headers = { { "UserAgent", "Mozilla/5.0 (Windows NT 10.0; WOW64; Trident/7.0; rv:11.0) like Gecko" } }
				};
				foreach (AuthenticationHeaderValue authRequest in (await httpClient.SendAsync(_request)).Headers.WwwAuthenticate)
				{
					if (authRequest.ToString().Contains("Digest"))
					{
						_DigestData = new DigestData(authRequest.ToString());
					}
				}
			}
			if (!_DigestData.ready)
			{
				HttpRequestMessage _request2 = new HttpRequestMessage
				{
					RequestUri = new Uri(Url),
					Method = HttpMethod.Get,
					Headers = { { "UserAgent", "Mozilla/5.0 (Windows NT 10.0; WOW64; Trident/7.0; rv:11.0) like Gecko" } }
				};
				foreach (AuthenticationHeaderValue authRequest2 in (await httpClient.SendAsync(_request2)).Headers.WwwAuthenticate)
				{
					if (authRequest2.ToString().Contains("Digest"))
					{
						_DigestData = new DigestData(authRequest2.ToString());
					}
				}
			}
			string AuthResponse = _DigestData.getAuthHeader(camera.Username, camera.Password, "GET", Path);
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
			HttpResponseMessage response = await httpClient.SendAsync(request);
			foreach (AuthenticationHeaderValue authRequest3 in response.Headers.WwwAuthenticate)
			{
				if (authRequest3.ToString().Contains("Digest"))
				{
					_DigestData.setHeader(authRequest3.ToString());
				}
			}
			HTTPResponse hTTPResponse = new HTTPResponse
			{
				Success = true,
				StatusCode = (int)response.StatusCode
			};
			HTTPResponse hTTPResponse2 = hTTPResponse;
			hTTPResponse2.Body = await response.Content.ReadAsStringAsync();
			return hTTPResponse;
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			return new HTTPResponse
			{
				Success = false,
				StatusCode = 0,
				Body = string.Empty
			};
		}
	}

	private async Task<CameraChannel> GetImage(string channel)
	{
		if (camera.DeviceID == string.Empty)
		{
			Guid g = Guid.NewGuid();
			camera.DeviceID = g.ToString();
		}
		string Dir = SavePath + camera.DeviceID;
		if (!Directory.Exists(Dir))
		{
			Directory.CreateDirectory(Dir);
		}
		string ImgPath = Dir + "\\" + channel + ".jpg";
		string Url = $"http://{camera.IP}:{camera.Port}/ISAPI/Streaming/channels/{channel}/picture";
		try
		{
			if (_DigestData == null)
			{
				HttpRequestMessage _request = new HttpRequestMessage
				{
					RequestUri = new Uri(Url),
					Method = HttpMethod.Get,
					Headers = { { "UserAgent", "Mozilla/5.0 (Windows NT 10.0; WOW64; Trident/7.0; rv:11.0) like Gecko" } }
				};
				foreach (AuthenticationHeaderValue authRequest in (await httpClient.SendAsync(_request)).Headers.WwwAuthenticate)
				{
					if (authRequest.ToString().Contains("Digest"))
					{
						_DigestData = new DigestData(authRequest.ToString());
					}
				}
			}
			if (!_DigestData.ready)
			{
				HttpRequestMessage _request2 = new HttpRequestMessage
				{
					RequestUri = new Uri(Url),
					Method = HttpMethod.Get,
					Headers = { { "UserAgent", "Mozilla/5.0 (Windows NT 10.0; WOW64; Trident/7.0; rv:11.0) like Gecko" } }
				};
				foreach (AuthenticationHeaderValue authRequest2 in (await httpClient.SendAsync(_request2)).Headers.WwwAuthenticate)
				{
					if (authRequest2.ToString().Contains("Digest"))
					{
						_DigestData = new DigestData(authRequest2.ToString());
					}
				}
			}
			string UrlPath = "/ISAPI/Streaming/channels/" + channel + "/picture";
			string AuthResponse = _DigestData.getAuthHeader(camera.Username, camera.Password, "GET", UrlPath);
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
			HttpResponseMessage response = await httpClient.SendAsync(request);
			foreach (AuthenticationHeaderValue authRequest3 in response.Headers.WwwAuthenticate)
			{
				if (authRequest3.ToString().Contains("Digest"))
				{
					_DigestData.setHeader(authRequest3.ToString());
				}
			}
			if (response.IsSuccessStatusCode)
			{
				if (File.Exists(ImgPath))
				{
					File.Delete(ImgPath);
				}
				Stream PictureStream = await response.Content.ReadAsStreamAsync();
				using (FileStream outputFileStream = new FileStream(ImgPath, FileMode.Create))
				{
					PictureStream.CopyTo(outputFileStream);
				}
				CameraChannel cameraChannel = new CameraChannel();
				cameraChannel.Success = true;
				cameraChannel.Channel = channel;
				cameraChannel.ImagePath = "data\\" + camera.DeviceID + "\\" + channel + ".jpg";
				return cameraChannel;
			}
			return new CameraChannel
			{
				Success = false,
				Channel = channel,
				ImagePath = string.Empty
			};
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			return new CameraChannel
			{
				Success = false,
				Channel = channel,
				ImagePath = string.Empty
			};
		}
	}
}
