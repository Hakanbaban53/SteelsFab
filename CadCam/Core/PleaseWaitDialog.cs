using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SteelsCAM.CadCam;

public class PleaseWaitDialog : Form
{
	private IContainer icontainer_0;

	public PleaseWaitDialog()
	{
		InitializeComponent();
	}

	private void PleaseWaitDialog_Load(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			Load -= PleaseWaitDialog_Load;
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SteelsCAM.CadCam.PleaseWaitDialog));
		base.SuspendLayout();
		resources.ApplyResources(this, "$this");
		Text = SteelsCAM.Localization.LocalizedText.Get("PleaseWait.$this.Text");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ControlBox = false;
		base.Name = "PleaseWaitDialog";
		base.TopMost = true;
		base.Load += new System.EventHandler(this.PleaseWaitDialog_Load);
		base.ResumeLayout(false);
	}
}
