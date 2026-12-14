using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmManualCommonCutInputDialog : WindowBase, IComponentConnector
{
	private bool bool_0;

	[CompilerGenerated]
	private CommonEnums.ManualCommonCutType? nullable_0;

	[CompilerGenerated]
	private CommonEnums.ManualCommonCutLevel? nullable_1;

	public CommonEnums.ManualCommonCutType? SelectedManualCommonCutType
	{
		[CompilerGenerated]
		get
		{
			return nullable_0;
		}
		[CompilerGenerated]
		set
		{
			nullable_0 = value;
		}
	}

	public CommonEnums.ManualCommonCutLevel? SelectedManualCommonCutLevel
	{
		[CompilerGenerated]
		get
		{
			return nullable_1;
		}
		[CompilerGenerated]
		set
		{
			nullable_1 = value;
		}
	}

	public FrmManualCommonCutInputDialog()
	{
		InitializeComponent();
	}

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		SelectedManualCommonCutType = ((rbtnStrategy2.IsChecked == true) ? CommonEnums.ManualCommonCutType.RotationFirst : ((rbtnStrategy3.IsChecked == true) ? CommonEnums.ManualCommonCutType.MovementFirst : CommonEnums.ManualCommonCutType.MirrorFirst));
		SelectedManualCommonCutLevel = ((rbtnLevel2.IsChecked == true) ? CommonEnums.ManualCommonCutLevel.SingleLine : CommonEnums.ManualCommonCutLevel.MultipleLines);
		Close();
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		SelectedManualCommonCutType = null;
		SelectedManualCommonCutLevel = null;
		Close();
	}

	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		base.OnPreviewKeyDown(e);
		Key key = e.Key;
		if (key == Key.Escape)
		{
			SelectedManualCommonCutType = null;
			SelectedManualCommonCutLevel = null;
			Close();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_1(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
