using SteelsFab.CadCam.Shared.Core;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsFab.Desktop.Windows
{
    internal partial class CommonCutSelection : UserControl
    {
        internal event Action? Finished;
        internal CommonEnums.CommonCutType SelectedCommonCutType { get; private set; } = CommonEnums.CommonCutType.None;

        public CommonCutSelection()
        {
            InitializeComponent();
            // The two options sit in separate columns, so they need a group of their own.
            rbtnStrategy1.GroupName = rbtnStrategy2.GroupName = Guid.NewGuid().ToString();
            DialogHelper.ApplyLocalizedResources(this, "commoncutinput");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }

        internal void FocusStrategy()
        {
            _ = rbtnStrategy1.Focus();
        }

        private void OkButton_Click(object? sender, RoutedEventArgs e)
        {
            SelectedCommonCutType = rbtnStrategy1.IsChecked == true ? CommonEnums.CommonCutType.Type1 : CommonEnums.CommonCutType.Type2;
            Finished?.Invoke();
        }

        private void CancelButton_Click(object? sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }
    }
}
