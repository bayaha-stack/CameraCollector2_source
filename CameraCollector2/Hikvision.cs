using System;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace CameraCollector2
{
	// Token: 0x02000005 RID: 5
	internal class Hikvision
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000021CE File Offset: 0x000003CE
		// (set) Token: 0x0600003A RID: 58 RVA: 0x000021D6 File Offset: 0x000003D6
		public HttpClient httpClient { get; set; }

		// Token: 0x0600003B RID: 59 RVA: 0x0000359C File Offset: 0x0000179C
		public Hikvision(string IP, int Port, string Username, string Password)
		{
			this.camera = new Camera();
			this.camera.IP = IP;
			this.camera.Port = Port;
			this.camera.Username = Username;
			this.camera.Password = Password;
			this.SavePath = Directory.GetCurrentDirectory() + "\\data\\";
			if (!Directory.Exists(this.SavePath))
			{
				Directory.CreateDirectory(this.SavePath);
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000361C File Offset: 0x0000181C
		public Task<bool> LoadDeviceInfo()
		{
			Hikvision.<LoadDeviceInfo>d__8 <LoadDeviceInfo>d__;
			<LoadDeviceInfo>d__.<>4__this = this;
			<LoadDeviceInfo>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<LoadDeviceInfo>d__.<>1__state = -1;
			<LoadDeviceInfo>d__.<>t__builder.Start<Hikvision.<LoadDeviceInfo>d__8>(ref <LoadDeviceInfo>d__);
			return <LoadDeviceInfo>d__.<>t__builder.Task;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003660 File Offset: 0x00001860
		private Task<bool> DeviceInfo()
		{
			Hikvision.<DeviceInfo>d__9 <DeviceInfo>d__;
			<DeviceInfo>d__.<>4__this = this;
			<DeviceInfo>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<DeviceInfo>d__.<>1__state = -1;
			<DeviceInfo>d__.<>t__builder.Start<Hikvision.<DeviceInfo>d__9>(ref <DeviceInfo>d__);
			return <DeviceInfo>d__.<>t__builder.Task;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000036A4 File Offset: 0x000018A4
		private Task<bool> DeviceDDNSInfo()
		{
			Hikvision.<DeviceDDNSInfo>d__10 <DeviceDDNSInfo>d__;
			<DeviceDDNSInfo>d__.<>4__this = this;
			<DeviceDDNSInfo>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<DeviceDDNSInfo>d__.<>1__state = -1;
			<DeviceDDNSInfo>d__.<>t__builder.Start<Hikvision.<DeviceDDNSInfo>d__10>(ref <DeviceDDNSInfo>d__);
			return <DeviceDDNSInfo>d__.<>t__builder.Task;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000036E8 File Offset: 0x000018E8
		private Task<bool> DevicePort()
		{
			Hikvision.<DevicePort>d__11 <DevicePort>d__;
			<DevicePort>d__.<>4__this = this;
			<DevicePort>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<DevicePort>d__.<>1__state = -1;
			<DevicePort>d__.<>t__builder.Start<Hikvision.<DevicePort>d__11>(ref <DevicePort>d__);
			return <DevicePort>d__.<>t__builder.Task;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000372C File Offset: 0x0000192C
		private Task<bool> DeviceUsers()
		{
			Hikvision.<DeviceUsers>d__12 <DeviceUsers>d__;
			<DeviceUsers>d__.<>4__this = this;
			<DeviceUsers>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<DeviceUsers>d__.<>1__state = -1;
			<DeviceUsers>d__.<>t__builder.Start<Hikvision.<DeviceUsers>d__12>(ref <DeviceUsers>d__);
			return <DeviceUsers>d__.<>t__builder.Task;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003770 File Offset: 0x00001970
		private Task<bool> DeviceDiskInfo()
		{
			Hikvision.<DeviceDiskInfo>d__13 <DeviceDiskInfo>d__;
			<DeviceDiskInfo>d__.<>4__this = this;
			<DeviceDiskInfo>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<DeviceDiskInfo>d__.<>1__state = -1;
			<DeviceDiskInfo>d__.<>t__builder.Start<Hikvision.<DeviceDiskInfo>d__13>(ref <DeviceDiskInfo>d__);
			return <DeviceDiskInfo>d__.<>t__builder.Task;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000037B4 File Offset: 0x000019B4
		private Task<bool> DeviceDigitalCamera()
		{
			Hikvision.<DeviceDigitalCamera>d__14 <DeviceDigitalCamera>d__;
			<DeviceDigitalCamera>d__.<>4__this = this;
			<DeviceDigitalCamera>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<DeviceDigitalCamera>d__.<>1__state = -1;
			<DeviceDigitalCamera>d__.<>t__builder.Start<Hikvision.<DeviceDigitalCamera>d__14>(ref <DeviceDigitalCamera>d__);
			return <DeviceDigitalCamera>d__.<>t__builder.Task;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000037F8 File Offset: 0x000019F8
		private Task<bool> DeviceAnalogCamera()
		{
			Hikvision.<DeviceAnalogCamera>d__15 <DeviceAnalogCamera>d__;
			<DeviceAnalogCamera>d__.<>4__this = this;
			<DeviceAnalogCamera>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<DeviceAnalogCamera>d__.<>1__state = -1;
			<DeviceAnalogCamera>d__.<>t__builder.Start<Hikvision.<DeviceAnalogCamera>d__15>(ref <DeviceAnalogCamera>d__);
			return <DeviceAnalogCamera>d__.<>t__builder.Task;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000383C File Offset: 0x00001A3C
		private Task<bool> GetIPCImage()
		{
			Hikvision.<GetIPCImage>d__16 <GetIPCImage>d__;
			<GetIPCImage>d__.<>4__this = this;
			<GetIPCImage>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<GetIPCImage>d__.<>1__state = -1;
			<GetIPCImage>d__.<>t__builder.Start<Hikvision.<GetIPCImage>d__16>(ref <GetIPCImage>d__);
			return <GetIPCImage>d__.<>t__builder.Task;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003880 File Offset: 0x00001A80
		public Task<HTTPResponse> GetRequest(string Path)
		{
			Hikvision.<GetRequest>d__17 <GetRequest>d__;
			<GetRequest>d__.<>4__this = this;
			<GetRequest>d__.Path = Path;
			<GetRequest>d__.<>t__builder = AsyncTaskMethodBuilder<HTTPResponse>.Create();
			<GetRequest>d__.<>1__state = -1;
			<GetRequest>d__.<>t__builder.Start<Hikvision.<GetRequest>d__17>(ref <GetRequest>d__);
			return <GetRequest>d__.<>t__builder.Task;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000038CC File Offset: 0x00001ACC
		private Task<CameraChannel> GetImage(string channel)
		{
			Hikvision.<GetImage>d__18 <GetImage>d__;
			<GetImage>d__.<>4__this = this;
			<GetImage>d__.channel = channel;
			<GetImage>d__.<>t__builder = AsyncTaskMethodBuilder<CameraChannel>.Create();
			<GetImage>d__.<>1__state = -1;
			<GetImage>d__.<>t__builder.Start<Hikvision.<GetImage>d__18>(ref <GetImage>d__);
			return <GetImage>d__.<>t__builder.Task;
		}

		// Token: 0x04000023 RID: 35
		public Camera camera;

		// Token: 0x04000025 RID: 37
		private DigestData _DigestData;

		// Token: 0x04000026 RID: 38
		private string SavePath;
	}
}
