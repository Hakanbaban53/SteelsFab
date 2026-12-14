using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmMessageBoxExtended2 : WindowBase, IComponentConnector
{
	public bool IsDoNotShowChecked;

	private bool bool_0;

	public FrmMessageBoxExtended2(string string_0, string string_1, MessageBoxIcon messageBoxIcon_0)
	{
		InitializeComponent();
		Title = string_1;
		tbMessage.Text = string_0;
		method_1(messageBoxIcon_0);
	}

	private void method_1(MessageBoxIcon messageBoxIcon_0)
	{
		Icon icon = (Icon)typeof(SystemIcons).GetProperty(messageBoxIcon_0.ToString(), BindingFlags.Static | BindingFlags.Public).GetValue(null, null);
		BitmapSource source = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
		imgMessageBoxIcon.Source = source;
	}

	private void btnDoNotShowAgain_Click(object sender, RoutedEventArgs e)
	{
		IsDoNotShowChecked = true;
		DialogResult = true;
		Close();
	}

	private void btnYes_Click(object sender, EventArgs e)
	{
		DialogResult = true;
		Close();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
