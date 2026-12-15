using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Input;
using SteelsCAM.CadCam;
using SteelsCAM.Localization;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;

namespace SteelsCAM.Desktop;

public partial class FrmOptionDialog : Window
{
	private List<EventHandler> list_0 = new List<EventHandler>();

	private Mode mode_0;

	public WPFCamCanvas CamCanvas
	{
		get => ucOptionDialog.CamCanvas;
		set => ucOptionDialog.CamCanvas = value;
	}

	public Mode DialogMode
	{
		get => mode_0;
		set
		{
			mode_0 = value;
			if (value == Mode.OptionDialog)
				ucOptionDialog.MakeSheetOptionsDisable();
			if (value == Mode.NewJobDialog)
			{
				Title = LocalizedText.Get("Wpf.mainwindow.NewJob");
				ucOptionDialog.IsContinuous = false;
				ucOptionDialog.IsJobPreparation = true;
			}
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

	public FrmOptionDialog() : this(new List<CommonEnums.OptionDialogTabs> { CommonEnums.OptionDialogTabs.All })
	{
	}

	public FrmOptionDialog(List<CommonEnums.OptionDialogTabs> list_1, List<IPartInfo> list_2 = null, bool autosave = false)
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "mainwindow");
		this.ucOptionDialog.LoadTabs(list_1);
		if (autosave)
		{
			CanResize = true;
			Width = 1120;
			Height = 720;
			MinWidth = 820;
			MinHeight = 520;
			this.ucOptionDialog.EnableAutosaveWorkspace();
			this.ucOptionDialog.WorkspaceLanguageChanged += (sender, args) =>
			{
				DialogHelper.ApplyLocalizedResources(this, "mainwindow");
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

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			e.Handled = true;
			Close();
		}
	}

	private void method_1(object sender, WindowClosingEventArgs e)
	{
		if (!ucOptionDialog.FinishAutosaveWorkspace())
		{
			ucOptionDialog.RevertLanguageSelection();
		}
	}

	private void Window_Closed(object sender, EventArgs e) => ucOptionDialog.Dispose();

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
