using System.Globalization;
using Avalonia.Controls;
using Avalonia.Media;
using SteelsFab.Localization;

namespace SteelsFab.Desktop.Windows
{
    internal partial class StartupSplash : Window
    {
        public StartupSplash()
        {
            InitializeComponent();
            CultureInfo culture = CultureInfo.CurrentUICulture;
            FlowDirection = culture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            Tagline.Text = LocalizedText.GetRequired("Splash.Tagline", culture);
        }
    }
}
