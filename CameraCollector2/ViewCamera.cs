using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CameraCollector2
{
	// Token: 0x0200001E RID: 30
	public partial class ViewCamera : Form
	{
		// Token: 0x060000DE RID: 222 RVA: 0x00008330 File Offset: 0x00006530
		public ViewCamera(int ID)
		{
			this.InitializeComponent();
			this.currentDir = Directory.GetCurrentDirectory() + "\\";
			this.ID = ID;
			using (CameraContext cameraContext = new CameraContext())
			{
				Camera camera = cameraContext.Cameras.SingleOrDefault((Camera c) => c.CameraId == this.ID);
				if (camera == null)
				{
					MessageBox.Show("حدث خطأ!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					base.Close();
				}
				this.camera = camera;
				List<CameraChannel> cameraChannel = (from cc in cameraContext.CameraChannels
				where cc.CameraId == this.ID
				select cc).ToList<CameraChannel>();
				this.camera.CameraChannel = cameraChannel;
				if (this.camera.CameraChannel.Count > 0 && File.Exists(this.currentDir + this.camera.CameraChannel[this.currentIndex].ImagePath))
				{
					this.pictureBox1.Image = Image.FromFile(this.currentDir + this.camera.CameraChannel[this.currentIndex].ImagePath);
				}
			}
			this.btnPrev.Enabled = false;
			if (this.camera.CameraChannel.Count < 2)
			{
				this.btnNext.Enabled = false;
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000233D File Offset: 0x0000053D
		private void btnExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000026DA File Offset: 0x000008DA
		private void btnNext_Click(object sender, EventArgs e)
		{
			this.NextChannel();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000853C File Offset: 0x0000673C
		private void NextChannel()
		{
			if (this.currentIndex < this.camera.CameraChannel.Count - 1)
			{
				string str = this.currentDir;
				List<CameraChannel> cameraChannel = this.camera.CameraChannel;
				int index = this.currentIndex + 1;
				this.currentIndex = index;
				if (File.Exists(str + cameraChannel[index].ImagePath))
				{
					this.pictureBox1.Image = Image.FromFile(this.currentDir + this.camera.CameraChannel[this.currentIndex].ImagePath);
				}
				this.btnPrev.Enabled = true;
			}
			if (this.currentIndex == this.camera.CameraChannel.Count - 1)
			{
				this.btnNext.Enabled = false;
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000026E2 File Offset: 0x000008E2
		private void btnPrev_Click(object sender, EventArgs e)
		{
			this.PrevChannel();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00008604 File Offset: 0x00006804
		private void PrevChannel()
		{
			if (this.currentIndex > 0)
			{
				string str = this.currentDir;
				List<CameraChannel> cameraChannel = this.camera.CameraChannel;
				int index = this.currentIndex - 1;
				this.currentIndex = index;
				if (File.Exists(str + cameraChannel[index].ImagePath))
				{
					this.pictureBox1.Image = Image.FromFile(this.currentDir + this.camera.CameraChannel[this.currentIndex].ImagePath);
				}
				this.btnNext.Enabled = true;
			}
			if (this.currentIndex == 0)
			{
				this.btnPrev.Enabled = false;
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000026EA File Offset: 0x000008EA
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == Keys.Left)
			{
				this.PrevChannel();
				return true;
			}
			if (keyData == Keys.Right)
			{
				this.NextChannel();
				return true;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000086A8 File Offset: 0x000068A8
		private void btnBookMark_Click(object sender, EventArgs e)
		{
			using (CameraContext db = new CameraContext())
			{
				Camera _camera = db.Cameras.SingleOrDefault((Camera c) => c.CameraId == this.ID);
				if (_camera != null)
				{
					_camera.status = 2;
				}
				db.SaveChanges();
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00008754 File Offset: 0x00006954
		private void btnNotBookMark_Click(object sender, EventArgs e)
		{
			using (CameraContext db = new CameraContext())
			{
				Camera _camera = db.Cameras.SingleOrDefault((Camera c) => c.CameraId == this.ID);
				if (_camera != null)
				{
					_camera.status = 3;
				}
				db.SaveChanges();
			}
		}

		// Token: 0x040000D2 RID: 210
		private int ID;

		// Token: 0x040000D3 RID: 211
		private Camera camera;

		// Token: 0x040000D4 RID: 212
		private string currentDir;

		// Token: 0x040000D5 RID: 213
		private int currentIndex;
	}
}
