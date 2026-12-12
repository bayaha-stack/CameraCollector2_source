using System.Collections.Generic;

namespace CameraCollector2;

internal class Settings
{
	public IList<string> IPRanges { get; set; }

	public IList<string> Passwords { get; set; }

	public string Ports { get; set; }

	public int numThreads { get; set; }
}
