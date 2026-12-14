using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CommonResources;

namespace SteelsCAM.Desktop;

public partial class FrmOptionDialog : WindowBase, IComponentConnector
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
			ucOptionDialog.SettingsChanged += value;
		}
		remove
		{
			list_0.Remove(value);
			ucOptionDialog.SettingsChanged -= value;
		}
	}

	public event EventHandler LanguageChanged;

	public FrmOptionDialog(List<CommonEnums.OptionDialogTabs> list_1, List<IPartInfo> list_2 = null, bool autosave = false)
	{
		InitializeComponent();
		this.ucOptionDialog.LoadTabs(list_1);
		if (autosave)
		{
			ResizeMode = ResizeMode.CanResize;
			Width = 1120;
			Height = 720;
			MinWidth = 820;
			MinHeight = 520;
			this.ucOptionDialog.EnableAutosaveWorkspace();
			this.ucOptionDialog.WorkspaceLanguageChanged += (sender, args) =>
			{
				SetLanguangeDictionary();
				LanguageChanged?.Invoke(this, args);
			};
		}
		if (list_2 != null)
		{
			this.ucOptionDialog.LoadPartInfo(list_2);
		}
		UcOptionDialog ucOptionDialog = this.ucOptionDialog;
		ucOptionDialog.CloseWindowHandler = (UcOptionDialog.CloseWindowDelegate)Delegate.Combine(ucOptionDialog.CloseWindowHandler, new UcOptionDialog.CloseWindowDelegate(Close));
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		if (DialogMode == Mode.OptionDialog)
		{
			ucOptionDialog.MakeSheetOptionsDisable();
		}
		if (DialogMode == Mode.NewJobDialog)
		{
			ucOptionDialog.IsContinuous = false;
			ucOptionDialog.IsJobPreparation = true;
		}
		ucOptionDialog.CamCanvas = CamCanvas;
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
		if (!ucOptionDialog.FinishAutosaveWorkspace())
		{
			ucOptionDialog.RevertLanguageSelection();
		}
		ucOptionDialog.Dispose();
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
