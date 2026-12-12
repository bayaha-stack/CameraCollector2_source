namespace CameraCollector2
{
	// Token: 0x02000012 RID: 18
	public partial class MainForm : global::System.Windows.Forms.Form
	{
		// Token: 0x0600007A RID: 122 RVA: 0x0000235E File Offset: 0x0000055E
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00006360 File Offset: 0x00004560
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.btnOpenDB = new global::System.Windows.Forms.Button();
			this.btnExit = new global::System.Windows.Forms.Button();
			this.btnStop = new global::System.Windows.Forms.Button();
			this.btnStart = new global::System.Windows.Forms.Button();
			this.numThreads = new global::System.Windows.Forms.NumericUpDown();
			this.lbThread = new global::System.Windows.Forms.Label();
			this.btnRemovePassword = new global::System.Windows.Forms.Button();
			this.btnAddPassword = new global::System.Windows.Forms.Button();
			this.ListBoxPassword = new global::System.Windows.Forms.ListBox();
			this.lbPassword = new global::System.Windows.Forms.Label();
			this.tbPort = new global::System.Windows.Forms.TextBox();
			this.lbPort = new global::System.Windows.Forms.Label();
			this.btnRemoveIPRange = new global::System.Windows.Forms.Button();
			this.btnAddIPRange = new global::System.Windows.Forms.Button();
			this.ListBoxIPRange = new global::System.Windows.Forms.ListBox();
			this.lbIP = new global::System.Windows.Forms.Label();
			this.statusStrip1 = new global::System.Windows.Forms.StatusStrip();
			this.dataCamera = new global::System.Windows.Forms.DataGridView();
			this.txtStatus = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.ID = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.URL = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.IP = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Port = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.AppPort = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.DDNS = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Disk = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Cam = new global::System.Windows.Forms.DataGridViewButtonColumn();
			this.CamDigital = new global::System.Windows.Forms.DataGridViewButtonColumn();
			this.Users = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Password = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.groupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numThreads).BeginInit();
			this.statusStrip1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dataCamera).BeginInit();
			base.SuspendLayout();
			this.groupBox1.Controls.Add(this.btnOpenDB);
			this.groupBox1.Controls.Add(this.btnExit);
			this.groupBox1.Controls.Add(this.btnStop);
			this.groupBox1.Controls.Add(this.btnStart);
			this.groupBox1.Controls.Add(this.numThreads);
			this.groupBox1.Controls.Add(this.lbThread);
			this.groupBox1.Controls.Add(this.btnRemovePassword);
			this.groupBox1.Controls.Add(this.btnAddPassword);
			this.groupBox1.Controls.Add(this.ListBoxPassword);
			this.groupBox1.Controls.Add(this.lbPassword);
			this.groupBox1.Controls.Add(this.tbPort);
			this.groupBox1.Controls.Add(this.lbPort);
			this.groupBox1.Controls.Add(this.btnRemoveIPRange);
			this.groupBox1.Controls.Add(this.btnAddIPRange);
			this.groupBox1.Controls.Add(this.ListBoxIPRange);
			this.groupBox1.Controls.Add(this.lbIP);
			this.groupBox1.Location = new global::System.Drawing.Point(12, 12);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(676, 171);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "العدادات";
			this.btnOpenDB.Location = new global::System.Drawing.Point(575, 108);
			this.btnOpenDB.Name = "btnOpenDB";
			this.btnOpenDB.Size = new global::System.Drawing.Size(75, 23);
			this.btnOpenDB.TabIndex = 12;
			this.btnOpenDB.Text = "افتح البينات ";
			this.btnOpenDB.UseVisualStyleBackColor = true;
			this.btnOpenDB.Click += new global::System.EventHandler(this.btnOpenDB_Click);
			this.btnExit.Location = new global::System.Drawing.Point(575, 137);
			this.btnExit.Name = "btnExit";
			this.btnExit.Size = new global::System.Drawing.Size(75, 23);
			this.btnExit.TabIndex = 11;
			this.btnExit.Text = "خروج";
			this.btnExit.UseVisualStyleBackColor = true;
			this.btnExit.Click += new global::System.EventHandler(this.btnExit_Click);
			this.btnStop.Location = new global::System.Drawing.Point(575, 79);
			this.btnStop.Name = "btnStop";
			this.btnStop.Size = new global::System.Drawing.Size(75, 23);
			this.btnStop.TabIndex = 10;
			this.btnStop.Text = "توقف";
			this.btnStop.UseVisualStyleBackColor = true;
			this.btnStop.Click += new global::System.EventHandler(this.btnStop_Click);
			this.btnStart.Location = new global::System.Drawing.Point(575, 50);
			this.btnStart.Name = "btnStart";
			this.btnStart.Size = new global::System.Drawing.Size(75, 23);
			this.btnStart.TabIndex = 9;
			this.btnStart.Text = "ابدا";
			this.btnStart.UseVisualStyleBackColor = true;
			this.btnStart.Click += new global::System.EventHandler(this.btnStart_Click);
			this.numThreads.Location = new global::System.Drawing.Point(591, 17);
			this.numThreads.Name = "numThreads";
			this.numThreads.Size = new global::System.Drawing.Size(59, 23);
			this.numThreads.TabIndex = 8;
			this.numThreads.Maximum = 5000m;
			this.numThreads.Minimum = 1m;
			this.numThreads.Value = 100m;
			this.lbThread.AutoSize = true;
			this.lbThread.Location = new global::System.Drawing.Point(526, 19);
			this.lbThread.Name = "lbThread";
			this.lbThread.Size = new global::System.Drawing.Size(59, 15);
			this.lbThread.TabIndex = 7;
			this.lbThread.Text = "# الموضوع: ";
			this.btnRemovePassword.Location = new global::System.Drawing.Point(487, 81);
			this.btnRemovePassword.Name = "btnRemovePassword";
			this.btnRemovePassword.Size = new global::System.Drawing.Size(25, 25);
			this.btnRemovePassword.TabIndex = 2;
			this.btnRemovePassword.Text = "✖️";
			this.btnRemovePassword.UseVisualStyleBackColor = true;
			this.btnRemovePassword.Click += new global::System.EventHandler(this.btnRemovePassword_Click);
			this.btnAddPassword.Location = new global::System.Drawing.Point(487, 50);
			this.btnAddPassword.Name = "btnAddPassword";
			this.btnAddPassword.Size = new global::System.Drawing.Size(25, 25);
			this.btnAddPassword.TabIndex = 2;
			this.btnAddPassword.Text = "✔";
			this.btnAddPassword.UseVisualStyleBackColor = true;
			this.btnAddPassword.Click += new global::System.EventHandler(this.btnAddPassword_Click);
			this.ListBoxPassword.FormattingEnabled = true;
			this.ListBoxPassword.ItemHeight = 15;
			this.ListBoxPassword.Items.AddRange(new object[]
			{
				"abcd1234",
				"hd543211",
				"admin123",
				"admin12345",
				"Admin123",
				"Admin12345"
			});
			this.ListBoxPassword.Location = new global::System.Drawing.Point(361, 50);
			this.ListBoxPassword.Name = "ListBoxPassword";
			this.ListBoxPassword.Size = new global::System.Drawing.Size(120, 109);
			this.ListBoxPassword.TabIndex = 6;
			this.lbPassword.AutoSize = true;
			this.lbPassword.Location = new global::System.Drawing.Point(295, 50);
			this.lbPassword.Name = "lbPassword";
			this.lbPassword.Size = new global::System.Drawing.Size(60, 15);
			this.lbPassword.TabIndex = 5;
			this.lbPassword.Text = "الرقم السري:";
			this.tbPort.Location = new global::System.Drawing.Point(361, 16);
			this.tbPort.Name = "tbPort";
			this.tbPort.Size = new global::System.Drawing.Size(120, 23);
			this.tbPort.TabIndex = 4;
			this.tbPort.Text = "80-90, 8080, 8888";
			this.lbPort.AutoSize = true;
			this.lbPort.Location = new global::System.Drawing.Point(295, 19);
			this.lbPort.Name = "lbPort";
			this.lbPort.Size = new global::System.Drawing.Size(32, 15);
			this.lbPort.TabIndex = 3;
			this.lbPort.Text = "بوت (المنفذ):";
			this.btnRemoveIPRange.Location = new global::System.Drawing.Point(264, 50);
			this.btnRemoveIPRange.Name = "btnRemoveIPRange";
			this.btnRemoveIPRange.Size = new global::System.Drawing.Size(25, 25);
			this.btnRemoveIPRange.TabIndex = 2;
			this.btnRemoveIPRange.Text = "✖️";
			this.btnRemoveIPRange.UseVisualStyleBackColor = true;
			this.btnRemoveIPRange.Click += new global::System.EventHandler(this.btnRemoveIPRange_Click);
			this.btnAddIPRange.Location = new global::System.Drawing.Point(264, 19);
			this.btnAddIPRange.Name = "btnAddIPRange";
			this.btnAddIPRange.Size = new global::System.Drawing.Size(25, 25);
			this.btnAddIPRange.TabIndex = 2;
			this.btnAddIPRange.Text = "✔";
			this.btnAddIPRange.UseVisualStyleBackColor = true;
			this.btnAddIPRange.Click += new global::System.EventHandler(this.btnAddIPRange_Click);
			this.ListBoxIPRange.FormattingEnabled = true;
			this.ListBoxIPRange.ItemHeight = 15;
			this.ListBoxIPRange.Items.AddRange(new object[]
			{
				"255.255.255.255-255.255.255.255",
				"192.168.1.1/24"
			});
			this.ListBoxIPRange.Location = new global::System.Drawing.Point(65, 19);
			this.ListBoxIPRange.Name = "ListBoxIPRange";
			this.ListBoxIPRange.Size = new global::System.Drawing.Size(193, 139);
			this.ListBoxIPRange.TabIndex = 1;
			this.lbIP.AutoSize = true;
			this.lbIP.Location = new global::System.Drawing.Point(6, 19);
			this.lbIP.Name = "lbIP";
			this.lbIP.Size = new global::System.Drawing.Size(53, 15);
			this.lbIP.TabIndex = 0;
			this.lbIP.Text = "نطاق IP";
			this.statusStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.txtStatus
			});
			this.statusStrip1.Location = new global::System.Drawing.Point(0, 779);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new global::System.Drawing.Size(1308, 22);
			this.statusStrip1.TabIndex = 1;
			this.statusStrip1.Text = "statusStrip1";
			this.dataCamera.AllowUserToAddRows = false;
			this.dataCamera.AllowUserToDeleteRows = false;
			this.dataCamera.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.dataCamera.Columns.AddRange(new global::System.Windows.Forms.DataGridViewColumn[]
			{
				this.ID,
				this.URL,
				this.IP,
				this.Port,
				this.AppPort,
				this.DDNS,
				this.Disk,
				this.Cam,
				this.CamDigital,
				this.Users,
				this.Password
			});
			this.dataCamera.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle.BackColor = global::System.Drawing.SystemColors.Window;
			dataGridViewCellStyle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point);
			dataGridViewCellStyle.ForeColor = global::System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = global::System.Windows.Forms.DataGridViewTriState.False;
			this.dataCamera.DefaultCellStyle = dataGridViewCellStyle;
			this.dataCamera.Location = new global::System.Drawing.Point(13, 190);
			this.dataCamera.Name = "dataCamera";
			this.dataCamera.Size = new global::System.Drawing.Size(1283, 574);
			this.dataCamera.TabIndex = 2;
			this.dataCamera.CellContentClick += new global::System.Windows.Forms.DataGridViewCellEventHandler(this.dataCamera_CellContentClick);
			this.ID.HeaderText = "ID";
			this.ID.Name = "ID";
			this.ID.ReadOnly = true;
			this.ID.Visible = false;
			this.URL.HeaderText = "URL";
			this.URL.Name = "URL";
			this.URL.ReadOnly = true;
			this.URL.Width = 200;
			this.IP.HeaderText = "IP";
			this.IP.Name = "IP";
			this.IP.ReadOnly = true;
			this.Port.HeaderText = "المنفذ";
			this.Port.Name = "Port";
			this.Port.ReadOnly = true;
			this.AppPort.HeaderText = "منفذالتطبيق";
			this.AppPort.Name = "AppPort";
			this.AppPort.ReadOnly = true;
			this.DDNS.HeaderText = "DDNS";
			this.DDNS.Name = "DDNS";
			this.DDNS.ReadOnly = true;
			this.Disk.HeaderText = "سعة التخزين";
			this.Disk.Name = "Disk";
			this.Disk.ReadOnly = true;
			this.Cam.HeaderText = "كاميرا تناظرية";
			this.Cam.Name = "Cam";
			this.Cam.ReadOnly = true;
			this.Cam.Resizable = global::System.Windows.Forms.DataGridViewTriState.True;
			this.Cam.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
			this.CamDigital.HeaderText = "كاميرا رقمية";
			this.CamDigital.Name = "CamDigital";
			this.CamDigital.ReadOnly = true;
			this.CamDigital.Resizable = global::System.Windows.Forms.DataGridViewTriState.True;
			this.CamDigital.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
			this.Users.HeaderText = "اليوزر";
			this.Users.Name = "Users";
			this.Users.ReadOnly = true;
			this.Password.HeaderText = "الباسورد";
			this.Password.Name = "Password";
			this.Password.ReadOnly = true;
			this.txtStatus.Name = "txtStatus";
			this.txtStatus.Size = new global::System.Drawing.Size(45, 17);
			this.txtStatus.Text = "حالة telegram @cam009600: ";
			base.ClientSize = new global::System.Drawing.Size(1308, 801);
			base.Controls.Add(this.dataCamera);
			base.Controls.Add(this.statusStrip1);
			base.Controls.Add(this.groupBox1);
			this.MinimumSize = new global::System.Drawing.Size(720, 720);
			base.Name = "MainForm";
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numThreads).EndInit();
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dataCamera).EndInit();
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000073 RID: 115
		private global::System.ComponentModel.IContainer components;

		// Token: 0x04000074 RID: 116
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x04000075 RID: 117
		private global::System.Windows.Forms.ListBox ListBoxPassword;

		// Token: 0x04000076 RID: 118
		private global::System.Windows.Forms.Label lbPassword;

		// Token: 0x04000077 RID: 119
		private global::System.Windows.Forms.TextBox tbPort;

		// Token: 0x04000078 RID: 120
		private global::System.Windows.Forms.Label lbPort;

		// Token: 0x04000079 RID: 121
		private global::System.Windows.Forms.Button btnRemoveIPRange;

		// Token: 0x0400007A RID: 122
		private global::System.Windows.Forms.Button btnAddIPRange;

		// Token: 0x0400007B RID: 123
		private global::System.Windows.Forms.ListBox ListBoxIPRange;

		// Token: 0x0400007C RID: 124
		private global::System.Windows.Forms.Label lbIP;

		// Token: 0x0400007D RID: 125
		private global::System.Windows.Forms.Button btnRemovePassword;

		// Token: 0x0400007E RID: 126
		private global::System.Windows.Forms.Button btnAddPassword;

		// Token: 0x0400007F RID: 127
		private global::System.Windows.Forms.NumericUpDown numThreads;

		// Token: 0x04000080 RID: 128
		private global::System.Windows.Forms.Label lbThread;

		// Token: 0x04000081 RID: 129
		private global::System.Windows.Forms.Button btnExit;

		// Token: 0x04000082 RID: 130
		private global::System.Windows.Forms.Button btnStop;

		// Token: 0x04000083 RID: 131
		private global::System.Windows.Forms.Button btnStart;

		// Token: 0x04000084 RID: 132
		private global::System.Windows.Forms.Button btnOpenDB;

		// Token: 0x04000085 RID: 133
		private global::System.Windows.Forms.StatusStrip statusStrip1;

		// Token: 0x04000086 RID: 134
		private global::System.Windows.Forms.DataGridView dataCamera;

		// Token: 0x04000087 RID: 135
		private global::System.Windows.Forms.DataGridViewTextBoxColumn ID;

		// Token: 0x04000088 RID: 136
		private global::System.Windows.Forms.DataGridViewTextBoxColumn URL;

		// Token: 0x04000089 RID: 137
		private global::System.Windows.Forms.DataGridViewTextBoxColumn IP;

		// Token: 0x0400008A RID: 138
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Port;

		// Token: 0x0400008B RID: 139
		private global::System.Windows.Forms.DataGridViewTextBoxColumn AppPort;

		// Token: 0x0400008C RID: 140
		private global::System.Windows.Forms.DataGridViewTextBoxColumn DDNS;

		// Token: 0x0400008D RID: 141
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Disk;

		// Token: 0x0400008E RID: 142
		private global::System.Windows.Forms.DataGridViewButtonColumn Cam;

		// Token: 0x0400008F RID: 143
		private global::System.Windows.Forms.DataGridViewButtonColumn CamDigital;

		// Token: 0x04000090 RID: 144
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Users;

		// Token: 0x04000091 RID: 145
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Password;

		// Token: 0x04000092 RID: 146
		private global::System.Windows.Forms.ToolStripStatusLabel txtStatus;
	}
}
