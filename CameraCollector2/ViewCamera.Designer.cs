namespace CameraCollector2
{
	// Token: 0x0200001E RID: 30
	public partial class ViewCamera : global::System.Windows.Forms.Form
	{
		// Token: 0x060000E7 RID: 231 RVA: 0x0000270E File Offset: 0x0000090E
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00008800 File Offset: 0x00006A00
		private void InitializeComponent()
		{
			this.btnPrev = new global::System.Windows.Forms.Button();
			this.btnNext = new global::System.Windows.Forms.Button();
			this.btnExit = new global::System.Windows.Forms.Button();
			this.btnBookMark = new global::System.Windows.Forms.Button();
			this.btnNotBookMark = new global::System.Windows.Forms.Button();
			this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			this.btnPrev.Location = new global::System.Drawing.Point(13, 12);
			this.btnPrev.Name = "btnPrev";
			this.btnPrev.Size = new global::System.Drawing.Size(75, 23);
			this.btnPrev.TabIndex = 0;
			this.btnPrev.Text = "رجوع";
			this.btnPrev.UseVisualStyleBackColor = true;
			this.btnPrev.Click += new global::System.EventHandler(this.btnPrev_Click);
			this.btnNext.Location = new global::System.Drawing.Point(577, 12);
			this.btnNext.Name = "btnNext";
			this.btnNext.Size = new global::System.Drawing.Size(75, 23);
			this.btnNext.TabIndex = 1;
			this.btnNext.Text = "التالي";
			this.btnNext.UseVisualStyleBackColor = true;
			this.btnNext.Click += new global::System.EventHandler(this.btnNext_Click);
			this.btnExit.Location = new global::System.Drawing.Point(496, 12);
			this.btnExit.Name = "btnExit";
			this.btnExit.Size = new global::System.Drawing.Size(75, 23);
			this.btnExit.TabIndex = 2;
			this.btnExit.Text = "خروج";
			this.btnExit.UseVisualStyleBackColor = true;
			this.btnExit.Click += new global::System.EventHandler(this.btnExit_Click);
			this.btnBookMark.Location = new global::System.Drawing.Point(317, 12);
			this.btnBookMark.Name = "btnBookMark";
			this.btnBookMark.Size = new global::System.Drawing.Size(75, 23);
			this.btnBookMark.TabIndex = 3;
			this.btnBookMark.Text = "إشارة مرجعية";
			this.btnBookMark.UseVisualStyleBackColor = true;
			this.btnBookMark.Click += new global::System.EventHandler(this.btnBookMark_Click);
			this.btnNotBookMark.Location = new global::System.Drawing.Point(398, 12);
			this.btnNotBookMark.Name = "btnNotBookMark";
			this.btnNotBookMark.Size = new global::System.Drawing.Size(92, 23);
			this.btnNotBookMark.TabIndex = 4;
			this.btnNotBookMark.Text = "ليست إشارة مرجعية";
			this.btnNotBookMark.UseVisualStyleBackColor = true;
			this.btnNotBookMark.Click += new global::System.EventHandler(this.btnNotBookMark_Click);
			this.pictureBox1.Location = new global::System.Drawing.Point(13, 42);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new global::System.Drawing.Size(640, 480);
			this.pictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 5;
			this.pictureBox1.TabStop = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(664, 533);
			base.Controls.Add(this.pictureBox1);
			base.Controls.Add(this.btnNotBookMark);
			base.Controls.Add(this.btnBookMark);
			base.Controls.Add(this.btnExit);
			base.Controls.Add(this.btnNext);
			base.Controls.Add(this.btnPrev);
			base.MaximizeBox = false;
			this.MaximumSize = new global::System.Drawing.Size(680, 572);
			this.MinimumSize = new global::System.Drawing.Size(680, 572);
			base.Name = "ViewCamera";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "عرض الكاميرا";
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040000D6 RID: 214
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040000D7 RID: 215
		private global::System.Windows.Forms.Button btnPrev;

		// Token: 0x040000D8 RID: 216
		private global::System.Windows.Forms.Button btnNext;

		// Token: 0x040000D9 RID: 217
		private global::System.Windows.Forms.Button btnExit;

		// Token: 0x040000DA RID: 218
		private global::System.Windows.Forms.Button btnBookMark;

		// Token: 0x040000DB RID: 219
		private global::System.Windows.Forms.Button btnNotBookMark;

		// Token: 0x040000DC RID: 220
		private global::System.Windows.Forms.PictureBox pictureBox1;
	}
}
