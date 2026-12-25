using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using ApplyMode = SteelsFab.CadCam.Shared.Core.CommonEnums.ApplyOperationMode;
using Preview = SteelsFab.CadCam.CAM.DrawingDialogs.BevelScopePreview.Operation;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class DeleteBevelInput : UserControl
    {
        private bool selectingScope;

        internal Func<Preview, Task<ApplyMode>>? SelectScope { get; set; }
        internal string? Title => (string?)Resources["Title"];
        internal ApplyMode Result { get; private set; } = ApplyMode.Cancel;
        internal int RemovalType => bevelType.SelectedIndex switch { 1 => 2, 2 => 3, _ => 0 };
        internal event Action? Finished;

        internal DeleteBevelInput(int removalType)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "frmdeletebevelinputdialog");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            bevelType.SelectedIndex = removalType switch { 2 => 1, 3 => 2, _ => 0 };
        }

        internal void FocusType()
        {
            _ = bevelType.Focus();
        }

        private async void Apply(object sender, RoutedEventArgs e)
        {
            await Confirm().ConfigureAwait(true);
        }

        internal async Task Confirm()
        {
            if (selectingScope || Result != ApplyMode.Cancel)
            {
                return;
            }

            Preview operation = RemovalType switch { 2 => Preview.RemoveBottom, 3 => Preview.RemoveAll, _ => Preview.RemoveTop };
            selectingScope = true;
            btnApply.IsEnabled = false;
            try
            {
                Result = await (SelectScope ?? throw new UnreachableException("SelectScope has no value."))(operation).ConfigureAwait(true);
                if (Result != ApplyMode.Cancel)
                {
                    Finished?.Invoke();
                }
            }
            finally
            {
                selectingScope = false;
                btnApply.IsEnabled = true;
            }
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }
    }
}
