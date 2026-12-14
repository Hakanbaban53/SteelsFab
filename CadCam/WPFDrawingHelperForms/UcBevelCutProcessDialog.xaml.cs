using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcBevelCutProcessDialog : WindowBase, IComponentConnector
{
	private const uint uint_0 = 0u;

	private const uint uint_1 = 1u;

	private const int int_0 = 61536;

	private const int int_1 = 24;

	private const int int_2 = 16;

	private bool bool_0;

	[CompilerGenerated]
	private BevelCutProcessType bevelCutProcessType_0;

	public BevelCutProcessType SelectedBevelCutProcess
	{
		[CompilerGenerated]
		get
		{
			return bevelCutProcessType_0;
		}
		[CompilerGenerated]
		private set
		{
			bevelCutProcessType_0 = value;
		}
	}

	public UcBevelCutProcessDialog()
	{
		InitializeComponent();
		if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
		{
			rbtnOnePiercing.IsChecked = true;
		}
	}

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	[DllImport("user32.dll")]
	private static extern IntPtr GetSystemMenu(IntPtr intptr_0, bool bool_1);

	[DllImport("user32.dll")]
	private static extern bool EnableMenuItem(IntPtr intptr_0, uint uint_2, uint uint_3);

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		if (PresentationSource.FromVisual(this) is HwndSource hwndSource)
		{
			hwndSource.AddHook(method_1);
		}
	}

	private IntPtr method_1(IntPtr intptr_0, int int_3, IntPtr intptr_1, IntPtr intptr_2, ref bool bool_1)
	{
		if (int_3 == 24)
		{
			IntPtr systemMenu = GetSystemMenu(intptr_0, bool_1: false);
			if (systemMenu != IntPtr.Zero)
			{
				EnableMenuItem(systemMenu, 61536u, 1u);
			}
		}
		return IntPtr.Zero;
	}

	private void rbtnFewPiercing_Checked(object sender, RoutedEventArgs e)
	{
		SelectedBevelCutProcess = BevelCutProcessType.FewPiercing;
	}

	private void rbtnOnePiercing_Checked(object sender, RoutedEventArgs e)
	{
		SelectedBevelCutProcess = BevelCutProcessType.OnePiercing;
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
