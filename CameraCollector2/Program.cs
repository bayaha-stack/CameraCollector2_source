using System;
using System.Windows.Forms;

namespace CameraCollector2
{
	// Token: 0x0200001A RID: 26
	internal static class Program
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x00002637 File Offset: 0x00000837
		[STAThread]
		private static void Main()
		{
			Application.SetHighDpiMode(HighDpiMode.SystemAware);
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new MainForm());
		}
	}
}
