using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using Avalonia.Controls;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcOffsetInputDialog : PropertyDialogPanel
    {
        private OffsetShapeCadParam? OffsetShapeCadParam { get; set; }

        public UcOffsetInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcOffsetInputDialog(OffsetShapeCadParam offsetShapeCadParam) : this()
        {
            OffsetShapeCadParam = offsetShapeCadParam;
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
            if (tbKeepOriginalShape.Name == controlName)
            {
                propertyName = tbKeepOriginalShape.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "KeepOriginalShapeDesc");
            }
            else if (tbOffsetBy.Name == controlName)
            {
                propertyName = tbOffsetBy.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "OffsetByDesc");
            }
            SetDescription(propertyName, propertyDescription);
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = OffsetShapeCadParam;
            if (TopLevel.GetTopLevel(this) is Window window)
            {
                window.Activate();
            }
            FocusControl(txtOffsetBy);
        }
    }
}
