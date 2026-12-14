using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SteelsCAM.Printing.Properties;

namespace SteelsCAM.Printing.Controls.LoadScreen;

public class LoadScreen : Form
{
	private IContainer components = null;

	private PictureBox pictureBox1;

	private Label label1;

	public LoadScreen()
	{
		BackColor = (TransparencyKey = Color.White);
		InitializeComponent();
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
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.label1 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		base.SuspendLayout();
		this.pictureBox1.Image = SteelsCAM.Printing.Properties.Resources.loading;
		this.pictureBox1.Location = new System.Drawing.Point(41, 2);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(59, 60);
		this.pictureBox1.TabIndex = 0;
		this.pictureBox1.TabStop = false;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.Color.DarkRed;
		this.label1.Location = new System.Drawing.Point(12, 65);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(128, 24);
		this.label1.TabIndex = 1;
		this.label1.Text = SteelsCAM.Localization.LocalizedText.Get("Common.PleaseWait");
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(148, 95);
		base.ControlBox = false;
		base.Controls.Add(this.label1);
		base.Controls.Add(this.pictureBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "LoadScreen";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
