using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SteelsCAM.CadCam;

namespace SteelsCAM.Desktop;

public partial class CommonCutInput : Window
{
	private bool bool_0;

	[CompilerGenerated]
	private CommonEnums.CommonCutType commonCutType_0;

	public CommonEnums.CommonCutType SelectedCommonCutType
	{
		[CompilerGenerated]
		get
		{
			return commonCutType_0;
		}
		[CompilerGenerated]
		set
		{
			commonCutType_0 = value;
		}
	}

	public CommonCutInput()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "commoncutinput");
		AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);
	}

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		SelectedCommonCutType = ((rbtnStrategy1.IsChecked == true) ? CommonEnums.CommonCutType.Type1 : CommonEnums.CommonCutType.Type2);
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		SelectedCommonCutType = CommonEnums.CommonCutType.None;
		Close();
	}

	private void OnPreviewKeyDown(object sender, KeyEventArgs e)
	{
		Key key = e.Key;
		if (key == Key.Escape)
		{
			e.Handled = true;
			SelectedCommonCutType = CommonEnums.CommonCutType.None;
			Close();
		}
	}
}
