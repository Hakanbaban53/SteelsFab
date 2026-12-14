using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmMessageBoxExtended : WindowBase, IComponentConnector
{
	public bool IsDoNotShowChecked;

	private bool bool_0;

	[CompilerGenerated]
	private CommonEnums.MessageBoxButtons messageBoxButtons_0;

	private CommonEnums.MessageBoxButtons _MessageBoxButtons
	{
		[CompilerGenerated]
		get
		{
			return messageBoxButtons_0;
		}
		[CompilerGenerated]
		set
		{
			messageBoxButtons_0 = value;
		}
	}

	public FrmMessageBoxExtended(string string_0, string string_1, string string_2, MessageBoxIcon messageBoxIcon_0, CommonEnums.MessageBoxButtons messageBoxButtons_1, bool bool_1 = true)
	{
		InitializeComponent();
		Title = string_1;
		tbMessage.Text = string_0;
		cbMessage.Content = string_2;
		_MessageBoxButtons = messageBoxButtons_1;
		if (!bool_1)
		{
			cbMessage.Visibility = Visibility.Collapsed;
		}
		method_1(messageBoxIcon_0);
	}

	private void method_1(MessageBoxIcon messageBoxIcon_0)
	{
		Icon icon = (Icon)typeof(SystemIcons).GetProperty(messageBoxIcon_0.ToString(), BindingFlags.Static | BindingFlags.Public).GetValue(null, null);
		BitmapSource source = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
		imgMessageBoxIcon.Source = source;
	}

	private void method_2(CommonEnums.MessageBoxButtons messageBoxButtons_1)
	{
		switch (messageBoxButtons_1)
		{
		case CommonEnums.MessageBoxButtons.OkCancel:
			btnYes.Content = FindResource("Ok");
			btnNo.Content = FindResource("Cancel");
			break;
		default:
			btnYes.Content = FindResource("Yes");
			btnNo.Content = FindResource("No");
			break;
		case CommonEnums.MessageBoxButtons.ContinueCancel:
			btnYes.Content = FindResource("Continue");
			btnNo.Content = FindResource("Cancel");
			break;
		}
	}

	private void WindowBase_Loaded(object sender, RoutedEventArgs e)
	{
		method_2(_MessageBoxButtons);
	}

	private void btnYes_Click(object sender, EventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void cbMessage_Checked(object sender, RoutedEventArgs e)
	{
		IsDoNotShowChecked = cbMessage.IsChecked.Value;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_3(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
