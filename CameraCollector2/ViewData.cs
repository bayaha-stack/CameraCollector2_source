using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace CameraCollector2;

public class ViewData : Form
{
	private int Page = 1;

	private int Offset;

	private readonly int Limit = 100;

	private IContainer components;

	private GroupBox groupBox1;

	private ComboBox cbState;

	private Label label2;

	private TextBox txtIP;

	private Label label1;

	private Button btnExit;

	private Button btnFilter;

	private NumericUpDown numUser;

	private Label label3;

	private Label lbPage;

	private Button btnNextPage;

	private Button btnPrevPage;

	private DataGridView dataCamera;

	private DataGridViewTextBoxColumn ID;

	private DataGridViewTextBoxColumn URL;

	private DataGridViewTextBoxColumn IP;

	private DataGridViewTextBoxColumn Port;

	private DataGridViewTextBoxColumn AppPort;

	private DataGridViewTextBoxColumn DDNS;

	private DataGridViewTextBoxColumn Disk;

	private DataGridViewButtonColumn Cam;

	private DataGridViewButtonColumn CamDigital;

	private DataGridViewTextBoxColumn Users;

	private DataGridViewTextBoxColumn Password;

	private ComboBox cbOrderBy;

	private Label label4;

	public ViewData()
	{
		InitializeComponent();
		btnPrevPage.Enabled = false;
		cbState.SelectedIndex = 0;
		cbOrderBy.SelectedIndex = 0;
		lbPageCenter();
		List<Camera> cameras = GetData();
		if (cameras.Count < Limit)
		{
			btnNextPage.Enabled = false;
		}
		bindToDataGridView(cameras);
	}

	private void ViewData_Resize(object sender, EventArgs e)
	{
		lbPageCenter();
	}

	private void lbPage_SizeChanged(object sender, EventArgs e)
	{
		lbPageCenter();
	}

	private void lbPageCenter()
	{
		lbPage.Left = (ClientSize.Width - lbPage.Width) / 2;
		lbPage.Top = ClientSize.Height - 35;
		btnPrevPage.Left = (ClientSize.Width - lbPage.Width) / 2 - 10 - btnPrevPage.Width;
		btnNextPage.Left = (ClientSize.Width - lbPage.Width) / 2 + lbPage.Width + 10;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnFilter_Click(object sender, EventArgs e)
	{
		Page = 1;
		Offset = 0;
		List<Camera> cameras = GetData();
		btnPrevPage.Enabled = false;
		if (cameras.Count < Limit)
		{
			btnNextPage.Enabled = false;
		}
		else
		{
			btnNextPage.Enabled = true;
		}
		bindToDataGridView(cameras);
	}

	private void btnPrevPage_Click(object sender, EventArgs e)
	{
		if (Page > 1)
		{
			Page--;
			Offset = (Page - 1) * Limit;
			List<Camera> cameras = GetData();
			if (cameras.Count > 0)
			{
				bindToDataGridView(cameras);
			}
			if (cameras.Count < Limit)
			{
				btnNextPage.Enabled = false;
			}
			else
			{
				btnNextPage.Enabled = true;
			}
			if (Page > 1)
			{
				btnPrevPage.Enabled = true;
			}
			DisplayLabelPage();
		}
	}

	private void BtnNextPage_Click(object sender, EventArgs e)
	{
		Page++;
		Offset = (Page - 1) * Limit;
		List<Camera> data = GetData();
		if (data.Count == 0)
		{
			Page--;
			Offset = (Page - 1) * Limit;
			MessageBox.Show("telegram @cam009600", "آخر صفحة الوصول", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			btnPrevPage.Enabled = true;
			bindToDataGridView(data);
		}
		if (data.Count < Limit)
		{
			btnNextPage.Enabled = false;
		}
		else
		{
			btnNextPage.Enabled = true;
		}
		DisplayLabelPage();
	}

	private void DisplayLabelPage()
	{
		lbPage.Text = $"Page: {Page}";
	}

	private void bindToDataGridView(List<Camera> cameras)
	{
		dataCamera.Rows.Clear();
		foreach (Camera camera in cameras)
		{
			int index = dataCamera.Rows.Add();
			dataCamera.Rows[index].Cells["ID"].Value = camera.CameraId;
			dataCamera.Rows[index].Cells["URL"].Value = "http://" + camera.IP + ":" + camera.Port;
			dataCamera.Rows[index].Cells["IP"].Value = camera.IP;
			dataCamera.Rows[index].Cells["Port"].Value = camera.Port;
			dataCamera.Rows[index].Cells["AppPort"].Value = camera.AppPort;
			dataCamera.Rows[index].Cells["Password"].Value = camera.Password;
			dataCamera.Rows[index].Cells["DDNS"].Value = Utility.GetDomain(camera.DDNS_DomainName, camera.DDNS_HostName);
			dataCamera.Rows[index].Cells["Disk"].Value = camera.DiskSize + " GB";
			dataCamera.Rows[index].Cells["Users"].Value = camera.NumberUsers.ToString();
			dataCamera.Rows[index].Cells["Users"].ToolTipText = camera.DeviceUser;
			dataCamera.Rows[index].Cells["Cam"].Value = camera.AnalogCamera;
			dataCamera.Rows[index].Cells["CamDigital"].Value = camera.DigitalCamera;
		}
	}

	private List<Camera> GetData()
	{
		using CameraContext cameraContext = new CameraContext();
		string text = string.Empty;
		string text2 = string.Empty;
		if (!string.IsNullOrEmpty(txtIP.Text))
		{
			text = text + "IP LIKE '" + txtIP.Text + "%'";
		}
		if (cbState.Text == "Bookmark")
		{
			text = ((!(text == string.Empty)) ? (text + " AND status=2") : (text + "status=2"));
		}
		if (cbState.Text == "Not Bookmark")
		{
			text = ((!(text == string.Empty)) ? (text + " AND status=3") : (text + "status=3"));
		}
		if (cbOrderBy.Text == "IP")
		{
			text2 += "ORDER BY IP ASC";
		}
		if (cbOrderBy.Text == "Update")
		{
			text2 += "ORDER BY UpdateAt ASC";
		}
		if (cbOrderBy.Text == "#Users")
		{
			text2 += "ORDER BY NumberUsers DESC";
		}
		text = ((!(text == string.Empty)) ? (text + " AND NumberUsers > " + numUser.Value) : (text + " NumberUsers>" + numUser.Value));
		string sql = $"SELECT * FROM cameras WHERE {text} {text2} LIMIT {Limit} OFFSET {Offset}";
		return cameraContext.Cameras.FromSqlRaw(sql).ToList();
	}

	private void dataCamera_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView senderGrid = (DataGridView)sender;
		if (e.RowIndex >= 0 && senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
		{
			new ViewCamera(int.Parse(dataCamera.Rows[e.RowIndex].Cells["ID"].Value.ToString())).Show();
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFilter = new System.Windows.Forms.Button();
		this.numUser = new System.Windows.Forms.NumericUpDown();
		this.label3 = new System.Windows.Forms.Label();
		this.cbState = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.txtIP = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.lbPage = new System.Windows.Forms.Label();
		this.btnNextPage = new System.Windows.Forms.Button();
		this.btnPrevPage = new System.Windows.Forms.Button();
		this.dataCamera = new System.Windows.Forms.DataGridView();
		this.label4 = new System.Windows.Forms.Label();
		this.cbOrderBy = new System.Windows.Forms.ComboBox();
		this.groupBox1.SuspendLayout();
		this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.URL = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.IP = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Port = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.AppPort = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.DDNS = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Disk = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Cam = new System.Windows.Forms.DataGridViewButtonColumn();
		this.CamDigital = new System.Windows.Forms.DataGridViewButtonColumn();
		this.Users = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Password = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this.numUser).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dataCamera).BeginInit();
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
		this.groupBox1.Location = new System.Drawing.Point(13, 13);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(824, 60);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "تصفية";
		this.btnExit.Location = new System.Drawing.Point(743, 20);
		this.btnExit.Name = "btnExit";
		this.btnExit.Size = new System.Drawing.Size(75, 23);
		this.btnExit.TabIndex = 7;
		this.btnExit.Text = "خروج";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
		this.btnFilter.Location = new System.Drawing.Point(666, 20);
		this.btnFilter.Name = "btnFilter";
		this.btnFilter.Size = new System.Drawing.Size(71, 23);
		this.btnFilter.TabIndex = 6;
		this.btnFilter.Text = "تصفية";
		this.btnFilter.UseVisualStyleBackColor = true;
		this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
		this.numUser.Location = new System.Drawing.Point(445, 20);
		this.numUser.Name = "numUser";
		this.numUser.Size = new System.Drawing.Size(43, 23);
		this.numUser.TabIndex = 5;
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(348, 22);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(91, 15);
		this.label3.TabIndex = 4;
		this.label3.Text = "رقم اليوزر > ";
		this.cbState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbState.FormattingEnabled = true;
		this.cbState.Items.AddRange(new object[3] { "All", "Bookmark", "Not Bookmark" });
		this.cbState.Location = new System.Drawing.Point(200, 20);
		this.cbState.Name = "cbState";
		this.cbState.Size = new System.Drawing.Size(127, 23);
		this.cbState.TabIndex = 3;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(155, 23);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(39, 15);
		this.label2.TabIndex = 2;
		this.label2.Text = "الحاله: ";
		this.txtIP.Location = new System.Drawing.Point(33, 20);
		this.txtIP.Name = "txtIP";
		this.txtIP.Size = new System.Drawing.Size(115, 23);
		this.txtIP.TabIndex = 1;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(7, 23);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(20, 15);
		this.label1.TabIndex = 0;
		this.label1.Text = "IP:";
		this.lbPage.AutoSize = true;
		this.lbPage.Location = new System.Drawing.Point(579, 827);
		this.lbPage.Name = "lbPage";
		this.lbPage.Size = new System.Drawing.Size(45, 15);
		this.lbPage.TabIndex = 1;
		this.lbPage.Text = "الصفحة: 1";
		this.lbPage.SizeChanged += new System.EventHandler(this.lbPage_SizeChanged);
		this.btnNextPage.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnNextPage.Location = new System.Drawing.Point(630, 823);
		this.btnNextPage.Name = "btnNextPage";
		this.btnNextPage.Size = new System.Drawing.Size(75, 23);
		this.btnNextPage.TabIndex = 2;
		this.btnNextPage.Text = "الصفحة التالية";
		this.btnNextPage.UseVisualStyleBackColor = true;
		this.btnNextPage.Click += new System.EventHandler(this.BtnNextPage_Click);
		this.btnPrevPage.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnPrevPage.Location = new System.Drawing.Point(64, 823);
		this.btnPrevPage.Name = "btnPrevPage";
		this.btnPrevPage.Size = new System.Drawing.Size(75, 23);
		this.btnPrevPage.TabIndex = 3;
		this.btnPrevPage.Text = "السفحة السابقه";
		this.btnPrevPage.UseVisualStyleBackColor = true;
		this.btnPrevPage.Click += new System.EventHandler(this.btnPrevPage_Click);
		this.dataCamera.AllowUserToAddRows = false;
		this.dataCamera.AllowUserToDeleteRows = false;
		this.dataCamera.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dataCamera.Columns.AddRange(this.ID, this.URL, this.IP, this.Port, this.AppPort, this.DDNS, this.Disk, this.Cam, this.CamDigital, this.Users, this.Password);
		this.dataCamera.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dataCamera.DefaultCellStyle = dataGridViewCellStyle;
		this.dataCamera.Location = new System.Drawing.Point(12, 79);
		this.dataCamera.Name = "dataCamera";
		this.dataCamera.Size = new System.Drawing.Size(1240, 738);
		this.dataCamera.TabIndex = 4;
		this.dataCamera.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataCamera_CellContentClick);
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
		this.Cam.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.Cam.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.CamDigital.HeaderText = "كاميرا رقمية";
		this.CamDigital.Name = "CamDigital";
		this.CamDigital.ReadOnly = true;
		this.CamDigital.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.CamDigital.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this.Users.HeaderText = "اليوزر";
		this.Users.Name = "Users";
		this.Users.ReadOnly = true;
		this.Password.HeaderText = "الباسورد";
		this.Password.Name = "Password";
		this.Password.ReadOnly = true;
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(494, 24);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(59, 15);
		this.label4.TabIndex = 8;
		this.label4.Text = " ترتيب حسب : ";
		this.cbOrderBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbOrderBy.FormattingEnabled = true;
		this.cbOrderBy.Items.AddRange(new object[3] { "IP", "Update", "#Users" });
		this.cbOrderBy.Location = new System.Drawing.Point(559, 20);
		this.cbOrderBy.Name = "cbOrderBy";
		this.cbOrderBy.Size = new System.Drawing.Size(101, 23);
		this.cbOrderBy.TabIndex = 9;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1264, 862);
		base.Controls.Add(this.dataCamera);
		base.Controls.Add(this.btnPrevPage);
		base.Controls.Add(this.btnNextPage);
		base.Controls.Add(this.lbPage);
		base.Controls.Add(this.groupBox1);
		this.MinimumSize = new System.Drawing.Size(870, 860);
		base.Name = "ViewData";
		this.Text = "متصفح قاعدة بيانات الكاميرا ' telegram @cam009600 تصميم و اعداد ";
		base.Resize += new System.EventHandler(this.ViewData_Resize);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numUser).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dataCamera).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
