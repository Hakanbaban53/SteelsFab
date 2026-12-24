using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class UcSheetMarginsInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private SheetMargins? SheetMargins
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcSheetMarginsInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcSheetMarginsInputDialog(SheetMargins sheetMargins1) : this()
        {
            SheetMargins = sheetMargins1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = SheetMargins;
            FocusControl(txtTop);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
            if (tbTop.Name == controlName)
            {
                propertyName = tbTop.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "EnterTopMargin");
            }
            else if (tbBottom.Name == controlName)
            {
                propertyName = tbBottom.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "EnterBottomMargin");
            }
            else if (tbLeft.Name == controlName)
            {
                propertyName = tbLeft.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "EnterLeftMargin");
            }
            else if (tbRight.Name == controlName)
            {
                propertyName = tbRight.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "EnterRightMargin");
            }
            SetDescription(propertyName, propertyDescription);
        }
    }
}
