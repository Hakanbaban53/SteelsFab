using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CommonResources;

namespace SteelsCAM.Desktop;

public partial class FrmPipeOptionDialog : WindowBase, IComponentConnector
{
	private ResourceManager resourceManager_0 = CustomResourceManager.CResourceManager();

	private List<EventHandler> list_0 = new List<EventHandler>();

	private bool bool_0;

	[CompilerGenerated]
	private WPFCamCanvas wpfcamCanvas_0;

	[CompilerGenerated]
	private Mode mode_0;

	public WPFCamCanvas CamCanvas
	{
		[CompilerGenerated]
		get
		{
			return wpfcamCanvas_0;
		}
		[CompilerGenerated]
		set
		{
			wpfcamCanvas_0 = value;
		}
	}

	public Mode DialogMode
	{
		[CompilerGenerated]
		get
		{
			return mode_0;
		}
		[CompilerGenerated]
		set
		{
			mode_0 = value;
		}
	}

	public event EventHandler SettingsChanged
	{
		add
		{
			list_0.Add(value);
			ucPipesOptionDialog.SettingsChanged += value;
		}
		remove
		{
			list_0.Remove(value);
			ucPipesOptionDialog.SettingsChanged -= value;
		}
	}

	public FrmPipeOptionDialog(List<CommonEnums.PipeOptionDialogTabs> list_1)
	{
		InitializeComponent();
		ucPipesOptionDialog.LoadTabs(list_1);
		UcPipeOptionDialog ucPipeOptionDialog = ucPipesOptionDialog;
		ucPipeOptionDialog.CloseWindowHandler = (UcPipeOptionDialog.CloseWindowDelegate)Delegate.Combine(ucPipeOptionDialog.CloseWindowHandler, new UcPipeOptionDialog.CloseWindowDelegate(Close));
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		if (DialogMode == Mode.NewPipeJobDialog)
		{
			ucPipesOptionDialog.CurrentApplicationMode = CommonEnums.eApplicationMode.PipeCam;
			ucPipesOptionDialog.IsContinuous = false;
		}
		ucPipesOptionDialog.CamCanvas = CamCanvas;
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			Close();
		}
	}

	private void method_1(object sender, CancelEventArgs e)
	{
		ucPipesOptionDialog.Dispose();
	}

	public void RemoveEventHandlers()
	{
		int num = list_0.Count - 1;
		for (int num2 = num; num2 >= 0; num2--)
		{
			EventHandler value = list_0[num2];
			SettingsChanged -= value;
		}
	}
}
