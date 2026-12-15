using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using SteelsCAM.Localization;
using Buttons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using IconKind = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using Result = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmMessageBoxExtended : Window
{
	private readonly Result closeResult = Result.Cancel;
	private readonly bool requireChoice;

	internal Result Outcome { get; private set; }

	public bool IsDoNotShowChecked => cbMessage.IsChecked == true;

	public FrmMessageBoxExtended() => InitializeComponent();

	internal FrmMessageBoxExtended(string text, string caption, Buttons buttons, IconKind icon, string verification = null) : this()
	{
		Title = caption;
		FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
		tbMessage.Text = text;
		cbMessage.Content = verification;
		cbMessage.IsVisible = !string.IsNullOrEmpty(verification);
		ConfigureIcon(icon);

		switch (buttons)
		{
			case Buttons.Ok:
			case Buttons.DoNotShowAgainOk:
				ConfigureButton(btnYes, Result.Ok, "Ok", isCancel: true);
				closeResult = Result.Ok;
				break;
			case Buttons.OkCancel:
				ConfigureButton(btnYes, Result.Ok, "Ok");
				ConfigureButton(btnCancel, Result.Cancel, "Cancel", isCancel: true);
				break;
			case Buttons.ContinueCancel:
				ConfigureButton(btnYes, Result.Yes, "Continue");
				ConfigureButton(btnCancel, Result.Cancel, "Cancel", isCancel: true);
				break;
			case Buttons.YesNoCancel:
				ConfigureButton(btnYes, Result.Yes, "Yes");
				ConfigureButton(btnNo, Result.No, "No");
				ConfigureButton(btnCancel, Result.Cancel, "Cancel", isCancel: true);
				break;
			case Buttons.YesNo:
				ConfigureButton(btnYes, Result.Yes, "Yes");
				ConfigureButton(btnNo, Result.No, "No", isCancel: cbMessage.IsVisible);
				requireChoice = !cbMessage.IsVisible;
				closeResult = Result.No;
				break;
		}
	}

	protected override void OnOpened(EventArgs e)
	{
		base.OnOpened(e);
		btnYes.Focus();
	}

	protected override void OnClosing(WindowClosingEventArgs e)
	{
		if (Outcome == Result.None && requireChoice && !e.IsProgrammatic &&
			e.CloseReason is WindowCloseReason.WindowClosing or WindowCloseReason.Undefined)
		{
			e.Cancel = true;
		}
		base.OnClosing(e);
		if (!e.Cancel && Outcome == Result.None)
			Outcome = closeResult;
	}

	private void ConfigureIcon(IconKind icon)
	{
		imgMessageBoxIcon.IsVisible = icon != IconKind.None;
		var (name, color) = icon switch
		{
			IconKind.Error => ("detecterror", "ThemeDanger"),
			IconKind.Warning => ("detecterror", "ThemeWarning"),
			IconKind.Question => ("help", "ThemeAccent"),
			_ => ("about", "ThemeAccent")
		};
		imgMessageBoxIcon.IconName = name;
		imgMessageBoxIcon[!SteelsCAM.Appearance.AvaloniaCommandIcon.ForegroundProperty] = new DynamicResourceExtension(color);
	}

	private static void ConfigureButton(Button button, Result result, string label, bool isCancel = false)
	{
		button.Tag = result;
		button.Content = LocalizedText.Get(label == "Ok" ? "Common.Ok" : "Wpf.frmmessageboxextended." + label);
		button.IsCancel = isCancel;
		button.IsVisible = true;
	}

	private void ChooseResult_Click(object sender, RoutedEventArgs e)
	{
		Outcome = (Result)((Button)sender).Tag;
		Close();
	}
}
