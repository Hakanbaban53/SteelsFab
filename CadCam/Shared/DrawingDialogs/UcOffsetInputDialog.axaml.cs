using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs
{
    internal partial class UcOffsetInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private OffsetShapeCadParam? OffsetShapeCadParam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcOffsetInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcOffsetInputDialog(OffsetShapeCadParam offsetShapeCadParam1) : this()
        {
            OffsetShapeCadParam = offsetShapeCadParam1;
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
            _ = chkKeepOriginalShape.Focus();
        }
    }
}
