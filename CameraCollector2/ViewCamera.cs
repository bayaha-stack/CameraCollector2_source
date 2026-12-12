using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CameraCollector2;

public class ViewCamera : Form
{
	private int ID;

	private Camera camera;

	private string currentDir;

	private int currentIndex;

	private IContainer components;

	private Button btnPrev;

	private Button btnNext;

	private Button btnExit;

	private Button btnBookMark;

	private Button btnNotBookMark;

	private PictureBox pictureBox1;

	public ViewCamera(int ID)
	{
		InitializeComponent();
		currentDir = Directory.GetCurrentDirectory() + "\\";
		this.ID = ID;
		using (CameraContext cameraContext = new CameraContext())
		{
			Camera camera = cameraContext.Cameras.SingleOrDefault((Camera c) => c.CameraId == this.ID);
			if (camera == null)
			{
				MessageBox.Show("حدث خطأ!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				Close();
			}
			this.camera = camera;
			List<CameraChannel> cameraChannel = cameraContext.CameraChannels.Where((CameraChannel cc) => cc.CameraId == this.ID).ToList();
			this.camera.CameraChannel = cameraChannel;
			if (this.camera.CameraChannel.Count > 0 && File.Exists(currentDir + this.camera.CameraChannel[currentIndex].ImagePath))
			{
				pictureBox1.Image = Image.FromFile(currentDir + this.camera.CameraChannel[currentIndex].ImagePath);
			}
		}
		btnPrev.Enabled = false;
		if (this.camera.CameraChannel.Count < 2)
		{
			btnNext.Enabled = false;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnNext_Click(object sender, EventArgs e)
	{
		NextChannel();
	}

	private void NextChannel()
	{
		if (currentIndex < camera.CameraChannel.Count - 1)
		{
			if (File.Exists(currentDir + camera.CameraChannel[++currentIndex].ImagePath))
			{
				pictureBox1.Image = Image.FromFile(currentDir + camera.CameraChannel[currentIndex].ImagePath);
			}
			btnPrev.Enabled = true;
		}
		if (currentIndex == camera.CameraChannel.Count - 1)
		{
			btnNext.Enabled = false;
		}
	}

	private void btnPrev_Click(object sender, EventArgs e)
	{
		PrevChannel();
	}

	private void PrevChannel()
	{
		if (currentIndex > 0)
		{
			if (File.Exists(currentDir + camera.CameraChannel[--currentIndex].ImagePath))
			{
				pictureBox1.Image = Image.FromFile(currentDir + camera.CameraChannel[currentIndex].ImagePath);
			}
			btnNext.Enabled = true;
		}
		if (currentIndex == 0)
		{
			btnPrev.Enabled = false;
		}
	}

	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
	{
		switch (keyData)
		{
		case Keys.Left:
			PrevChannel();
			return true;
		case Keys.Right:
			NextChannel();
			return true;
		default:
			return base.ProcessCmdKey(ref msg, keyData);
		}
	}

	private void btnBookMark_Click(object sender, EventArgs e)
	{
		using CameraContext db = new CameraContext();
		Camera _camera = db.Cameras.SingleOrDefault((Camera c) => c.CameraId == ID);
		if (_camera != null)
		{
			_camera.status = 2;
		}
		db.SaveChanges();
	}

	private void btnNotBookMark_Click(object sender, EventArgs e)
	{
		using CameraContext db = new CameraContext();
		Camera _camera = db.Cameras.SingleOrDefault((Camera c) => c.CameraId == ID);
		if (_camera != null)
		{
			_camera.status = 3;
		}
		db.SaveChanges();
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
		this.btnPrev = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnBookMark = new System.Windows.Forms.Button();
		this.btnNotBookMark = new System.Windows.Forms.Button();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		base.SuspendLayout();
		this.btnPrev.Location = new System.Drawing.Point(13, 12);
		this.btnPrev.Name = "btnPrev";
		this.btnPrev.Size = new System.Drawing.Size(75, 23);
		this.btnPrev.TabIndex = 0;
		this.btnPrev.Text = "رجوع";
		this.btnPrev.UseVisualStyleBackColor = true;
		this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
		this.btnNext.Location = new System.Drawing.Point(577, 12);
		this.btnNext.Name = "btnNext";
		this.btnNext.Size = new System.Drawing.Size(75, 23);
		this.btnNext.TabIndex = 1;
		this.btnNext.Text = "التالي";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
		this.btnExit.Location = new System.Drawing.Point(496, 12);
		this.btnExit.Name = "btnExit";
		this.btnExit.Size = new System.Drawing.Size(75, 23);
		this.btnExit.TabIndex = 2;
		this.btnExit.Text = "خروج";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
		this.btnBookMark.Location = new System.Drawing.Point(317, 12);
		this.btnBookMark.Name = "btnBookMark";
		this.btnBookMark.Size = new System.Drawing.Size(75, 23);
		this.btnBookMark.TabIndex = 3;
		this.btnBookMark.Text = "إشارة مرجعية";
		this.btnBookMark.UseVisualStyleBackColor = true;
		this.btnBookMark.Click += new System.EventHandler(this.btnBookMark_Click);
		this.btnNotBookMark.Location = new System.Drawing.Point(398, 12);
		this.btnNotBookMark.Name = "btnNotBookMark";
		this.btnNotBookMark.Size = new System.Drawing.Size(92, 23);
		this.btnNotBookMark.TabIndex = 4;
		this.btnNotBookMark.Text = "ليست إشارة مرجعية";
		this.btnNotBookMark.UseVisualStyleBackColor = true;
		this.btnNotBookMark.Click += new System.EventHandler(this.btnNotBookMark_Click);
		this.pictureBox1.Location = new System.Drawing.Point(13, 42);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(640, 480);
		this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox1.TabIndex = 5;
		this.pictureBox1.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(664, 533);
		base.Controls.Add(this.pictureBox1);
		base.Controls.Add(this.btnNotBookMark);
		base.Controls.Add(this.btnBookMark);
		base.Controls.Add(this.btnExit);
		base.Controls.Add(this.btnNext);
		base.Controls.Add(this.btnPrev);
		base.MaximizeBox = false;
		this.MaximumSize = new System.Drawing.Size(680, 572);
		this.MinimumSize = new System.Drawing.Size(680, 572);
		base.Name = "ViewCamera";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "عرض الكاميرا";
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		base.ResumeLayout(false);
	}
}
