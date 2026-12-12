using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Windows.Forms;

namespace CameraCollector2
{
	// Token: 0x02000012 RID: 18
	public partial class MainForm : Form
	{
		// Token: 0x06000064 RID: 100 RVA: 0x000022B4 File Offset: 0x000004B4
		public MainForm()
		{
			this.InitializeComponent();
			this.RestoreSettings();
			this.btnStop.Enabled = false;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005530 File Offset: 0x00003730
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

		// Token: 0x06000066 RID: 102 RVA: 0x000055A4 File Offset: 0x000037A4
		private void btnAddPassword_Click(object sender, EventArgs e)
		{
			string item = "123456";
			if (MainForm.InputBox("أدخل كلمة المرور", "أضف كلمة المرور", ref item, "") == DialogResult.OK)
			{
				this.ListBoxPassword.Items.Add(item);
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000055E4 File Offset: 0x000037E4
		private void btnAddIPRange_Click(object sender, EventArgs e)
		{
			string text = "";
			if (MainForm.InputBox("إضافة نطاق IP", "إضافة نطاق IP - التنسيق 123.16.0.1/16 أو 123.16.0.1-123.16.255.255", ref text, "123.16.0.1/16 أو 123.16.0.1-123.16.255.255") == DialogResult.OK)
			{
				bool flag = false;
				text = text.Replace(" ", "");
				if (text.Contains("/"))
				{
					string[] array = text.Split("/", StringSplitOptions.None);
					int num;
					if (Utility.checkIpValid(array[0]) && int.TryParse(array[1], out num) && num > 0 && num < 33)
					{
						this.ListBoxIPRange.Items.Add(text);
						flag = true;
					}
				}
				if (text.Contains("-"))
				{
					string[] array2 = text.Split("-", StringSplitOptions.None);
					if (Utility.checkIpValid(array2[0]) && Utility.checkIpValid(array2[1]) && new ManageIP(array2[0], array2[1]).StartIsLowerThanEnd())
					{
						this.ListBoxIPRange.Items.Add(text);
						flag = true;
					}
				}
				if (!flag)
				{
					MessageBox.Show("نطاق IP الذي أدخلته غير صالح!", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000022DF File Offset: 0x000004DF
		private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			this.SaveSettings();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000056E4 File Offset: 0x000038E4
		private void SaveSettings()
		{
			List<string> _IPRanges = new List<string>();
			List<string> _Passwords = new List<string>();
			foreach (object obj in this.ListBoxIPRange.Items)
			{
				string IPRange = (string)obj;
				_IPRanges.Add(IPRange);
			}
			foreach (object obj2 in this.ListBoxPassword.Items)
			{
				string Password = (string)obj2;
				_Passwords.Add(Password);
			}
			string settingsJson = JsonSerializer.Serialize<Settings>(new Settings
			{
				IPRanges = _IPRanges,
				Passwords = _Passwords,
				numThreads = int.Parse(this.numThreads.Value.ToString()),
				Ports = this.tbPort.Text
			}, null);
			File.WriteAllText(Directory.GetCurrentDirectory() + "\\settings.json", settingsJson);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005804 File Offset: 0x00003A04
		private void RestoreSettings()
		{
			if (File.Exists(Directory.GetCurrentDirectory() + "\\settings.json"))
			{
				Settings settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(Directory.GetCurrentDirectory() + "\\settings.json"), null);
				this.numThreads.Value = settings.numThreads;
				this.tbPort.Text = settings.Ports;
				this.ListBoxIPRange.Items.Clear();
				foreach (string IPRange in settings.IPRanges)
				{
					this.ListBoxIPRange.Items.Add(IPRange);
				}
				this.ListBoxPassword.Items.Clear();
				foreach (string Password in settings.Passwords)
				{
					this.ListBoxPassword.Items.Add(Password);
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000022E7 File Offset: 0x000004E7
		private void btnRemovePassword_Click(object sender, EventArgs e)
		{
			if (this.ListBoxPassword.SelectedIndex >= 0)
			{
				this.ListBoxPassword.Items.RemoveAt(this.ListBoxPassword.SelectedIndex);
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002312 File Offset: 0x00000512
		private void btnRemoveIPRange_Click(object sender, EventArgs e)
		{
			if (this.ListBoxIPRange.SelectedIndex >= 0)
			{
				this.ListBoxIPRange.Items.RemoveAt(this.ListBoxIPRange.SelectedIndex);
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000233D File Offset: 0x0000053D
		private void btnExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00005920 File Offset: 0x00003B20
		private void DisableForm()
		{
			this.ListBoxPassword.Enabled = false;
			this.tbPort.Enabled = false;
			this.btnRemoveIPRange.Enabled = false;
			this.btnAddIPRange.Enabled = false;
			this.ListBoxIPRange.Enabled = false;
			this.btnRemovePassword.Enabled = false;
			this.btnAddPassword.Enabled = false;
			this.numThreads.Enabled = false;
			this.btnStop.Enabled = true;
			this.btnStart.Enabled = false;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000059A8 File Offset: 0x00003BA8
		private void EnableForm()
		{
			this.ListBoxPassword.Enabled = true;
			this.tbPort.Enabled = true;
			this.btnRemoveIPRange.Enabled = true;
			this.btnAddIPRange.Enabled = true;
			this.ListBoxIPRange.Enabled = true;
			this.btnRemovePassword.Enabled = true;
			this.btnAddPassword.Enabled = true;
			this.numThreads.Enabled = true;
			this.btnStop.Enabled = false;
			this.btnStart.Enabled = true;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00005A30 File Offset: 0x00003C30
		private void AddToDataGridView(Camera camera, int id)
		{
			int index = this.dataCamera.Rows.Add();
			this.dataCamera.Rows[index].Cells["ID"].Value = id.ToString();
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

		// Token: 0x06000071 RID: 113 RVA: 0x00005CAC File Offset: 0x00003EAC
		private void btnStart_Click(object sender, EventArgs e)
		{
			this.cts.Dispose();
			this.cts = new CancellationTokenSource();
			this.Ports = Utility.parsePort(this.tbPort.Text);
			this.Passwords = this.GetPass();
			this.DisableForm();
			List<string> ListIPRange = new List<string>();
			foreach (object obj in this.ListBoxIPRange.Items)
			{
				string IPRange = (string)obj;
				ListIPRange.Add(IPRange);
			}
			this.mip = new ManageIP(ListIPRange);
			this.mainThread();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002345 File Offset: 0x00000545
		private void btnStop_Click(object sender, EventArgs e)
		{
			this.cts.Cancel();
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002352 File Offset: 0x00000552
		private void btnOpenDB_Click(object sender, EventArgs e)
		{
			new ViewData().Show();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00005D60 File Offset: 0x00003F60
		private void mainThread()
		{
			int TotalThread = int.Parse(this.numThreads.Value.ToString());
			this.listThreads = new List<Thread>();
			for (int i = 0; i < TotalThread; i++)
			{
				this.listThreads.Add(new Thread(delegate()
				{
					this.TheardCheck(this.cts.Token);
				}));
				this.listThreads[i].Start();
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00005DCC File Offset: 0x00003FCC
		private void TheardCheck(CancellationToken token)
		{
			MainForm.<TheardCheck>d__26 <TheardCheck>d__;
			<TheardCheck>d__.<>4__this = this;
			<TheardCheck>d__.token = token;
			<TheardCheck>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<TheardCheck>d__.<>1__state = -1;
			<TheardCheck>d__.<>t__builder.Start<MainForm.<TheardCheck>d__26>(ref <TheardCheck>d__);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00005E0C File Offset: 0x0000400C
		private int InsertOrUpdate(Camera camera)
		{
			camera.CreateAt = DateTime.Now;
			camera.UpdateAt = DateTime.Now;
			int id;
			using (CameraContext db = new CameraContext())
			{
				Camera _camera = db.Cameras.SingleOrDefault((Camera c) => c.DeviceSerialNumber == camera.DeviceSerialNumber);
				if (_camera == null)
				{
					camera.CreateAt = DateTime.Now;
					camera.UpdateAt = DateTime.Now;
					db.Add<Camera>(camera);
					db.SaveChanges();
					id = camera.CameraId;
				}
				else
				{
					id = _camera.CameraId;
					_camera.IP = camera.IP;
					_camera.Port = camera.Port;
					_camera.AppPort = camera.AppPort;
					_camera.Password = camera.Password;
					_camera.DDNS_DomainName = camera.DDNS_DomainName;
					_camera.DDNS_HostName = camera.DDNS_HostName;
					_camera.NumberUsers = camera.NumberUsers;
					_camera.DeviceUser = camera.DeviceUser;
					_camera.DiskSize = camera.DiskSize;
					_camera.AnalogCamera = camera.AnalogCamera;
					_camera.DigitalCamera = camera.DigitalCamera;
					_camera.UpdateAt = camera.UpdateAt;
					foreach (CameraChannel cameraChannel in camera.CameraChannel)
					{
						for (int i = 0; i < _camera.CameraChannel.Count; i++)
						{
							if (!(cameraChannel.Channel == _camera.CameraChannel[i].Channel))
							{
								_camera.CameraChannel.Add(cameraChannel);
							}
						}
					}
					db.SaveChanges();
				}
			}
			return id;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000060AC File Offset: 0x000042AC
		private List<string> GetPass()
		{
			List<string> passwords = new List<string>();
			foreach (object pass in this.ListBoxPassword.Items)
			{
				passwords.Add(pass.ToString());
			}
			return passwords;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00006114 File Offset: 0x00004314
		public static DialogResult InputBox(string title, string promptText, ref string value, string hintText = "")
		{
			Form form = new Form();
			Label label = new Label();
			TextBox textBox = new TextBox();
			Button button = new Button();
			Button button2 = new Button();
			form.Text = title;
			label.Text = promptText;
			textBox.PlaceholderText = hintText;
			textBox.Text = value;
			button.Text = "موافق";
			button2.Text = "الغاء";
			button.DialogResult = DialogResult.OK;
			button2.DialogResult = DialogResult.Cancel;
			label.SetBounds(9, 20, 372, 13);
			textBox.SetBounds(12, 36, 372, 20);
			button.SetBounds(228, 72, 75, 23);
			button2.SetBounds(309, 72, 75, 23);
			label.AutoSize = true;
			textBox.Anchor |= AnchorStyles.Right;
			button.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			button2.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			form.ClientSize = new Size(396, 107);
			form.Controls.AddRange(new Control[]
			{
				label,
				textBox,
				button,
				button2
			});
			form.ClientSize = new Size(Math.Max(300, label.Right + 10), form.ClientSize.Height);
			form.FormBorderStyle = FormBorderStyle.FixedDialog;
			form.StartPosition = FormStartPosition.CenterParent;
			form.MinimizeBox = false;
			form.MaximizeBox = false;
			form.AcceptButton = button;
			form.CancelButton = button2;
			DialogResult result = form.ShowDialog();
			value = textBox.Text;
			return result;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00006288 File Offset: 0x00004488
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == Keys.T)
			{
				bool stopped = true;
				for (int i = 0; i < this.listThreads.Count; i++)
				{
					if (this.listThreads[i].ThreadState == ThreadState.Running || this.listThreads[i].ThreadState == ThreadState.Background)
					{
						stopped = false;
						MessageBox.Show(string.Format("Thread {0} still running!", i));
					}
				}
				if (stopped)
				{
					this.EnableForm();
				}
				return true;
			}
			if (keyData == Keys.R)
			{
				for (int j = 0; j < this.listThreads.Count; j++)
				{
					if (this.listThreads[j].ThreadState != ThreadState.Running && this.listThreads[j].ThreadState != ThreadState.Background)
					{
						MessageBox.Show(string.Format("Thread {0} died!", j));
					}
				}
				return true;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		// Token: 0x0400006A RID: 106
		public static readonly HttpClient httpClient = new HttpClient();

		// Token: 0x0400006B RID: 107
		private List<int> Ports;

		// Token: 0x0400006C RID: 108
		private List<string> Passwords;

		// Token: 0x0400006D RID: 109
		private List<Thread> listThreads;

		// Token: 0x0400006E RID: 110
		private ManageIP mip;

		// Token: 0x0400006F RID: 111
		private CancellationTokenSource cts = new CancellationTokenSource();

		// Token: 0x04000070 RID: 112
		private int runningThreads;

		// Token: 0x04000071 RID: 113
		private int hacked;

		// Token: 0x04000072 RID: 114
		private int total;
	}
}
