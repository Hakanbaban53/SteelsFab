using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class ToolPathScope : UserControl
    {
        internal string? Title => (string?)Resources["Title"];
        internal CommonEnums.SheetOperationMode Selection { get; private set; } = CommonEnums.SheetOperationMode.Cancel;
        internal event Action? Finished;

        public ToolPathScope() : this(marking: false)
        {
        }

        internal ToolPathScope(bool marking)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, marking ? "toolpathcuttingpathstrategywindow" : "toolpathdialogwindow");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            Resources["FirstChoice"] = Resources[marking ? "AllShapesMarkingThenCut" : "ApplyForThisSheetOnly"];
            Resources["SecondChoice"] = Resources[marking ? "AllSheetsMarkingThenCut" : "ApplyForAllSheets"];
            rbtnApplyForThisSheetOnly.IsChecked = marking;
            rbtnApplyForAllSheets.IsChecked = !marking;
            if (marking)
            {
                FirstSheet.Template = SecondSheet.Template = ThirdSheet.Template =
                    (Avalonia.Controls.Templates.IControlTemplate?)Resources["MarkingSheetPreview"];
                FirstSheet[!ForegroundProperty] = SecondSheet[!ForegroundProperty] =
                    new Avalonia.Markup.Xaml.MarkupExtensions.DynamicResourceExtension("ThemeSuccess");
                ThirdSheet[!ForegroundProperty] = new Avalonia.Markup.Xaml.MarkupExtensions.DynamicResourceExtension("ThemeMuted");
            }
        }

        internal void FocusSelectedChoice()
        {
            _ = (rbtnApplyForThisSheetOnly.IsChecked == true ? rbtnApplyForThisSheetOnly : rbtnApplyForAllSheets).Focus();
        }

        private void OnApplyClick(object sender, RoutedEventArgs e)
        {
            Selection = rbtnApplyForThisSheetOnly.IsChecked == true
                ? CommonEnums.SheetOperationMode.Selected
                : CommonEnums.SheetOperationMode.All;
            Finished?.Invoke();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }
    }
}
