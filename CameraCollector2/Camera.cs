using System;
using System.Collections.Generic;

namespace CameraCollector2;

public class Camera
{
	public int CameraId { get; set; }

	public string IP { get; set; }

	public int Port { get; set; }

	public int AppPort { get; set; }

	public string Username { get; set; } = "admin";

	public string Password { get; set; } = "";

	public string DDNS_DomainName { get; set; }

	public string DDNS_HostName { get; set; }

	public int NumberUsers { get; set; }

	public string DeviceUser { get; set; }

	public int DiskSize { get; set; }

	public int AnalogCamera { get; set; }

	public List<CameraChannel> CameraChannel { get; set; } = new List<CameraChannel>();

	public int DigitalCamera { get; set; }

	public string DeviceType { get; set; }

	public string DeviceID { get; set; }

	public string DeviceSerialNumber { get; set; }

	public int status { get; set; } = 1;

	public DateTime CreateAt { get; set; }

	public DateTime UpdateAt { get; set; }
}
