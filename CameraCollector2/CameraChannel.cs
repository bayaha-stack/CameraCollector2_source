namespace CameraCollector2;

public class CameraChannel
{
	public int CameraChannelId { get; set; }

	public bool Success { get; set; }

	public string Channel { get; set; }

	public string ImagePath { get; set; }

	public int CameraId { get; set; }

	public Camera Camera { get; set; }
}
