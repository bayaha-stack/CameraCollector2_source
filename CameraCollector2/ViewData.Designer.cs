namespace CameraCollector2
{
	// Token: 0x0200001F RID: 31
	public partial class ViewData : global::System.Windows.Forms.Form
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x00002757 File Offset: 0x00000957
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00009444 File Offset: 0x00007644
		private void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.btnExit = new global::System.Windows.Forms.Button();
			this.btnFilter = new global::System.Windows.Forms.Button();
			this.numUser = new global::System.Windows.Forms.NumericUpDown();
			this.label3 = new global::System.Windows.Forms.Label();
			this.cbState = new global::System.Windows.Forms.ComboBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.txtIP = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			this.lbPage = new global::System.Windows.Forms.Label();
			this.btnNextPage = new global::System.Windows.Forms.Button();
			this.btnPrevPage = new global::System.Windows.Forms.Button();
			this.dataCamera = new global::System.Windows.Forms.DataGridView();
			this.label4 = new global::System.Windows.Forms.Label();
			this.cbOrderBy = new global::System.Windows.Forms.ComboBox();
			this.groupBox1.SuspendLayout();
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
			((global::System.ComponentModel.ISupportInitialize)this.numUser).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.dataCamera).BeginInit();
			base.SuspendLayout();
			this.groupBox1.Controls.Add(this.cbOrderBy);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.btnExit);
			this.groupBox1.Controls.Add(this.btnFilter);
			this.groupBox1.Controls.Add(this.numUser);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.cbState);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.txtIP);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Location = new global::System.Drawing.Point(13, 13);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(824, 60);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "تصفية";
			this.btnExit.Location = new global::System.Drawing.Point(743, 20);
			this.btnExit.Name = "btnExit";
			this.btnExit.Size = new global::System.Drawing.Size(75, 23);
			this.btnExit.TabIndex = 7;
			this.btnExit.Text = "خروج";
			this.btnExit.UseVisualStyleBackColor = true;
			this.btnExit.Click += new global::System.EventHandler(this.btnExit_Click);
			this.btnFilter.Location = new global::System.Drawing.Point(666, 20);
			this.btnFilter.Name = "btnFilter";
			this.btnFilter.Size = new global::System.Drawing.Size(71, 23);
			this.btnFilter.TabIndex = 6;
			this.btnFilter.Text = "تصفية";
			this.btnFilter.UseVisualStyleBackColor = true;
			this.btnFilter.Click += new global::System.EventHandler(this.btnFilter_Click);
			this.numUser.Location = new global::System.Drawing.Point(445, 20);
			this.numUser.Name = "numUser";
			this.numUser.Size = new global::System.Drawing.Size(43, 23);
			this.numUser.TabIndex = 5;
			this.label3.AutoSize = true;
			this.label3.Location = new global::System.Drawing.Point(348, 22);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(91, 15);
			this.label3.TabIndex = 4;
			this.label3.Text = "رقم اليوزر > ";
			this.cbState.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbState.FormattingEnabled = true;
			this.cbState.Items.AddRange(new object[]
			{
				"All",
				"Bookmark",
				"Not Bookmark"
			});
			this.cbState.Location = new global::System.Drawing.Point(200, 20);
			this.cbState.Name = "cbState";
			this.cbState.Size = new global::System.Drawing.Size(127, 23);
			this.cbState.TabIndex = 3;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(155, 23);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(39, 15);
			this.label2.TabIndex = 2;
			this.label2.Text = "الحاله: ";
			this.txtIP.Location = new global::System.Drawing.Point(33, 20);
			this.txtIP.Name = "txtIP";
			this.txtIP.Size = new global::System.Drawing.Size(115, 23);
			this.txtIP.TabIndex = 1;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(7, 23);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(20, 15);
			this.label1.TabIndex = 0;
			this.label1.Text = "IP:";
			this.lbPage.AutoSize = true;
			this.lbPage.Location = new global::System.Drawing.Point(579, 827);
			this.lbPage.Name = "lbPage";
			this.lbPage.Size = new global::System.Drawing.Size(45, 15);
			this.lbPage.TabIndex = 1;
			this.lbPage.Text = "الصفحة: 1";
			this.lbPage.SizeChanged += new global::System.EventHandler(this.lbPage_SizeChanged);
			this.btnNextPage.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.btnNextPage.Location = new global::System.Drawing.Point(630, 823);
			this.btnNextPage.Name = "btnNextPage";
			this.btnNextPage.Size = new global::System.Drawing.Size(75, 23);
			this.btnNextPage.TabIndex = 2;
			this.btnNextPage.Text = "الصفحة التالية";
			this.btnNextPage.UseVisualStyleBackColor = true;
			this.btnNextPage.Click += new global::System.EventHandler(this.BtnNextPage_Click);
			this.btnPrevPage.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnPrevPage.Location = new global::System.Drawing.Point(64, 823);
			this.btnPrevPage.Name = "btnPrevPage";
			this.btnPrevPage.Size = new global::System.Drawing.Size(75, 23);
			this.btnPrevPage.TabIndex = 3;
			this.btnPrevPage.Text = "السفحة السابقه";
			this.btnPrevPage.UseVisualStyleBackColor = true;
			this.btnPrevPage.Click += new global::System.EventHandler(this.btnPrevPage_Click);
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
			this.dataCamera.Location = new global::System.Drawing.Point(12, 79);
			this.dataCamera.Name = "dataCamera";
			this.dataCamera.Size = new global::System.Drawing.Size(1240, 738);
			this.dataCamera.TabIndex = 4;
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
			this.AppPort.HeaderText = "منفذ التطبيق";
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
			this.label4.AutoSize = true;
			this.label4.Location = new global::System.Drawing.Point(494, 24);
			this.label4.Name = "label4";
			this.label4.Size = new global::System.Drawing.Size(59, 15);
			this.label4.TabIndex = 8;
			this.label4.Text = " ترتيب حسب : ";
			this.cbOrderBy.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbOrderBy.FormattingEnabled = true;
			this.cbOrderBy.Items.AddRange(new object[]
			{
				"IP",
				"Update",
				"#Users"
			});
			this.cbOrderBy.Location = new global::System.Drawing.Point(559, 20);
			this.cbOrderBy.Name = "cbOrderBy";
			this.cbOrderBy.Size = new global::System.Drawing.Size(101, 23);
			this.cbOrderBy.TabIndex = 9;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1264, 862);
			base.Controls.Add(this.dataCamera);
			base.Controls.Add(this.btnPrevPage);
			base.Controls.Add(this.btnNextPage);
			base.Controls.Add(this.lbPage);
			base.Controls.Add(this.groupBox1);
			this.MinimumSize = new global::System.Drawing.Size(870, 860);
			base.Name = "ViewData";
			this.Text = "متصفح قاعدة بيانات الكاميرا ' telegram @cam009600 تصميم و اعداد ";
			base.Resize += new global::System.EventHandler(this.ViewData_Resize);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.numUser).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.dataCamera).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000E0 RID: 224
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040000E1 RID: 225
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x040000E2 RID: 226
		private global::System.Windows.Forms.ComboBox cbState;

		// Token: 0x040000E3 RID: 227
		private global::System.Windows.Forms.Label label2;

		// Token: 0x040000E4 RID: 228
		private global::System.Windows.Forms.TextBox txtIP;

		// Token: 0x040000E5 RID: 229
		private global::System.Windows.Forms.Label label1;

		// Token: 0x040000E6 RID: 230
		private global::System.Windows.Forms.Button btnExit;

		// Token: 0x040000E7 RID: 231
		private global::System.Windows.Forms.Button btnFilter;

		// Token: 0x040000E8 RID: 232
		private global::System.Windows.Forms.NumericUpDown numUser;

		// Token: 0x040000E9 RID: 233
		private global::System.Windows.Forms.Label label3;

		// Token: 0x040000EA RID: 234
		private global::System.Windows.Forms.Label lbPage;

		// Token: 0x040000EB RID: 235
		private global::System.Windows.Forms.Button btnNextPage;

		// Token: 0x040000EC RID: 236
		private global::System.Windows.Forms.Button btnPrevPage;

		// Token: 0x040000ED RID: 237
		private global::System.Windows.Forms.DataGridView dataCamera;

		// Token: 0x040000EE RID: 238
		private global::System.Windows.Forms.DataGridViewTextBoxColumn ID;

		// Token: 0x040000EF RID: 239
		private global::System.Windows.Forms.DataGridViewTextBoxColumn URL;

		// Token: 0x040000F0 RID: 240
		private global::System.Windows.Forms.DataGridViewTextBoxColumn IP;

		// Token: 0x040000F1 RID: 241
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Port;

		// Token: 0x040000F2 RID: 242
		private global::System.Windows.Forms.DataGridViewTextBoxColumn AppPort;

		// Token: 0x040000F3 RID: 243
		private global::System.Windows.Forms.DataGridViewTextBoxColumn DDNS;

		// Token: 0x040000F4 RID: 244
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Disk;

		// Token: 0x040000F5 RID: 245
		private global::System.Windows.Forms.DataGridViewButtonColumn Cam;

		// Token: 0x040000F6 RID: 246
		private global::System.Windows.Forms.DataGridViewButtonColumn CamDigital;

		// Token: 0x040000F7 RID: 247
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Users;

		// Token: 0x040000F8 RID: 248
		private global::System.Windows.Forms.DataGridViewTextBoxColumn Password;

		// Token: 0x040000F9 RID: 249
		private global::System.Windows.Forms.ComboBox cbOrderBy;

		// Token: 0x040000FA RID: 250
		private global::System.Windows.Forms.Label label4;
	}
}
