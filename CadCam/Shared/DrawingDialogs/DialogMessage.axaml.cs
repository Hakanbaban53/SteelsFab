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

namespace SteelsCAM.CadCam.DrawingDialogs
{
    internal partial class DialogMessage : UserControl
    {
        internal Result CloseResult { get; } = Result.Cancel;
        internal bool RequireChoice { get; }
        internal event Action? Finished;

        internal Result Outcome { get; private set; }

        public bool IsDoNotShowChecked => cbMessage.IsChecked == true;

        public DialogMessage()
        {
            InitializeComponent();
        }

        internal DialogMessage(string? text, Buttons buttons, IconKind icon, string? verification = null,
            bool noIsCancel = false) : this()
        {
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
                    CloseResult = Result.Ok;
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
                    bool canDismiss = noIsCancel || cbMessage.IsVisible;
                    ConfigureButton(btnYes, Result.Yes, "Yes");
                    ConfigureButton(btnNo, Result.No, "No", isCancel: canDismiss);
                    RequireChoice = !canDismiss;
                    CloseResult = Result.No;
                    break;
                default:
                    break;
            }
        }

        internal void FocusPrimaryAction()
        {
            _ = btnYes.Focus();
        }

        internal void SetChoiceLabels(string primary, string secondary)
        {
            btnYes.Content = primary;
            btnNo.Content = secondary;
        }

        private void ConfigureIcon(IconKind icon)
        {
            imgMessageBoxIcon.IsVisible = icon != IconKind.None;
            (string name, string color) = icon switch
            {
                IconKind.Error => ("detecterror", "ThemeDanger"),
                IconKind.Warning => ("detecterror", "ThemeWarning"),
                IconKind.Question => ("help", "ThemeAccent"),
                IconKind.None => throw new NotImplementedException(),
                IconKind.Information => throw new NotImplementedException(),
                _ => ("about", "ThemeAccent")
            };
            imgMessageBoxIcon.IconName = name;
            imgMessageBoxIcon[!Appearance.AvaloniaCommandIcon.ForegroundProperty] = new DynamicResourceExtension(color);
        }

        private static void ConfigureButton(Button button, Result result, string label, bool isCancel = false)
        {
            button.Tag = result;
            button.Content = LocalizedText.Get(label == "Ok" ? "Common.Ok" : "Wpf.frmmessageboxextended." + label);
            button.IsCancel = isCancel;
            button.IsVisible = true;
        }

        private void ChooseResult_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: Result result })
            {
                Outcome = result;
                Finished?.Invoke();
            }
        }
    }
}
