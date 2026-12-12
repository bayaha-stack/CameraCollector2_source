using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace CameraCollector2
{
	// Token: 0x0200001F RID: 31
	public partial class ViewData : Form
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x00008C18 File Offset: 0x00006E18
		public ViewData()
		{
			this.InitializeComponent();
			this.btnPrevPage.Enabled = false;
			this.cbState.SelectedIndex = 0;
			this.cbOrderBy.SelectedIndex = 0;
			this.lbPageCenter();
			List<Camera> cameras = this.GetData();
			if (cameras.Count < this.Limit)
			{
				this.btnNextPage.Enabled = false;
			}
			this.bindToDataGridView(cameras);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000272D File Offset: 0x0000092D
		private void ViewData_Resize(object sender, EventArgs e)
		{
			this.lbPageCenter();
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000272D File Offset: 0x0000092D
		private void lbPage_SizeChanged(object sender, EventArgs e)
		{
			this.lbPageCenter();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00008C94 File Offset: 0x00006E94
		private void lbPageCenter()
		{
			this.lbPage.Left = (base.ClientSize.Width - this.lbPage.Width) / 2;
			this.lbPage.Top = base.ClientSize.Height - 35;
			this.btnPrevPage.Left = (base.ClientSize.Width - this.lbPage.Width) / 2 - 10 - this.btnPrevPage.Width;
			this.btnNextPage.Left = (base.ClientSize.Width - this.lbPage.Width) / 2 + this.lbPage.Width + 10;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000233D File Offset: 0x0000053D
		private void btnExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00008D50 File Offset: 0x00006F50
		private void btnFilter_Click(object sender, EventArgs e)
		{
			this.Page = 1;
			this.Offset = 0;
			List<Camera> cameras = this.GetData();
			this.btnPrevPage.Enabled = false;
			if (cameras.Count < this.Limit)
			{
				this.btnNextPage.Enabled = false;
			}
			else
			{
				this.btnNextPage.Enabled = true;
			}
			this.bindToDataGridView(cameras);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00008DB0 File Offset: 0x00006FB0
		private void btnPrevPage_Click(object sender, EventArgs e)
		{
			if (this.Page > 1)
			{
				this.Page--;
				this.Offset = (this.Page - 1) * this.Limit;
				List<Camera> cameras = this.GetData();
				if (cameras.Count > 0)
				{
					this.bindToDataGridView(cameras);
				}
				if (cameras.Count < this.Limit)
				{
					this.btnNextPage.Enabled = false;
				}
				else
				{
					this.btnNextPage.Enabled = true;
				}
				if (this.Page > 1)
				{
					this.btnPrevPage.Enabled = true;
				}
				this.DisplayLabelPage();
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00008E44 File Offset: 0x00007044
		private void BtnNextPage_Click(object sender, EventArgs e)
		{
			this.Page++;
			this.Offset = (this.Page - 1) * this.Limit;
			List<Camera> data = this.GetData();
			if (data.Count == 0)
			{
				this.Page--;
				this.Offset = (this.Page - 1) * this.Limit;
				MessageBox.Show("telegram @cam009600", "آخر صفحة الوصول", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				this.btnPrevPage.Enabled = true;
				this.bindToDataGridView(data);
			}
			if (data.Count < this.Limit)
			{
				this.btnNextPage.Enabled = false;
			}
			else
			{
				this.btnNextPage.Enabled = true;
			}
			this.DisplayLabelPage();
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00002735 File Offset: 0x00000935
		private void DisplayLabelPage()
		{
			this.lbPage.Text = string.Format("Page: {0}", this.Page);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00008EFC File Offset: 0x000070FC
		private void bindToDataGridView(List<Camera> cameras)
		{
			this.dataCamera.Rows.Clear();
			foreach (Camera camera in cameras)
			{
				int index = this.dataCamera.Rows.Add();
				this.dataCamera.Rows[index].Cells["ID"].Value = camera.CameraId;
				this.dataCamera.Rows[index].Cells["URL"].Value = "http://" + camera.IP + ":" + camera.Port.ToString();
				this.dataCamera.Rows[index].Cells["IP"].Value = camera.IP;
				this.dataCamera.Rows[index].Cells["Port"].Value = camera.Port;
				this.dataCamera.Rows[index].Cells["AppPort"].Value = camera.AppPort;
				this.dataCamera.Rows[index].Cells["Password"].Value = camera.Password;
				this.dataCamera.Rows[index].Cells["DDNS"].Value = Utility.GetDomain(camera.DDNS_DomainName, camera.DDNS_HostName);
				this.dataCamera.Rows[index].Cells["Disk"].Value = camera.DiskSize.ToString() + " GB";
				this.dataCamera.Rows[index].Cells["Users"].Value = camera.NumberUsers.ToString();
				this.dataCamera.Rows[index].Cells["Users"].ToolTipText = camera.DeviceUser;
				this.dataCamera.Rows[index].Cells["Cam"].Value = camera.AnalogCamera;
				this.dataCamera.Rows[index].Cells["CamDigital"].Value = camera.DigitalCamera;
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000091D8 File Offset: 0x000073D8
		private List<Camera> GetData()
		{
			List<Camera> result;
			using (CameraContext cameraContext = new CameraContext())
			{
				string text = string.Empty;
				string text2 = string.Empty;
				if (!string.IsNullOrEmpty(this.txtIP.Text))
				{
					text = text + "IP LIKE '" + this.txtIP.Text + "%'";
				}
				if (this.cbState.Text == "Bookmark")
				{
					if (text == string.Empty)
					{
						text += "status=2";
					}
					else
					{
						text += " AND status=2";
					}
				}
				if (this.cbState.Text == "Not Bookmark")
				{
					if (text == string.Empty)
					{
						text += "status=3";
					}
					else
					{
						text += " AND status=3";
					}
				}
				if (this.cbOrderBy.Text == "IP")
				{
					text2 += "ORDER BY IP ASC";
				}
				if (this.cbOrderBy.Text == "Update")
				{
					text2 += "ORDER BY UpdateAt ASC";
				}
				if (this.cbOrderBy.Text == "#Users")
				{
					text2 += "ORDER BY NumberUsers DESC";
				}
				if (text == string.Empty)
				{
					text = text + " NumberUsers>" + this.numUser.Value.ToString();
				}
				else
				{
					text = text + " AND NumberUsers > " + this.numUser.Value.ToString();
				}
				string sql = string.Format("SELECT * FROM cameras WHERE {0} {1} LIMIT {2} OFFSET {3}", new object[]
				{
					text,
					text2,
					this.Limit,
					this.Offset
				});
				result = cameraContext.Cameras.FromSqlRaw(sql, Array.Empty<object>()).ToList<Camera>();
			}
			return result;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000093D0 File Offset: 0x000075D0
		private void dataCamera_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			DataGridView senderGrid = (DataGridView)sender;
			if (e.RowIndex < 0)
			{
				return;
			}
			if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
			{
				new ViewCamera(int.Parse(this.dataCamera.Rows[e.RowIndex].Cells["ID"].Value.ToString())).Show();
			}
		}

		// Token: 0x040000DD RID: 221
		private int Page = 1;

		// Token: 0x040000DE RID: 222
		private int Offset;

		// Token: 0x040000DF RID: 223
		private readonly int Limit = 100;
	}
}
