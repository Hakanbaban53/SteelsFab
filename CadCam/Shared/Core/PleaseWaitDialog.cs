using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal sealed class PleaseWaitDialog : Window
    {
        internal PleaseWaitDialog()
        {
            Title = LocalizedText.Get("PleaseWait.$this.Text");
            Width = 434;
            Height = 89;
            ShowInTaskbar = false;
            WindowDecorations = WindowDecorations.BorderOnly;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            CanResize = false;
            Topmost = true;
            this[!BackgroundProperty] = new DynamicResourceExtension("ThemeSurface");
            Content = new TextBlock
            {
                Text = LocalizedText.Get("Common.PleaseWait"),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 20
            };
            DialogHelper.ApplyDialogResources(this);
        }
    }
}
