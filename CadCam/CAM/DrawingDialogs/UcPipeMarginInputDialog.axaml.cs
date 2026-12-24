using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class UcPipeMarginInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private SheetMargins? SheetMargins
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcPipeMarginInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcPipeMarginInputDialog(SheetMargins sheetMargins1) : this()
        {
            SheetMargins = sheetMargins1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = SheetMargins;
            FocusControl(txtLeft);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
            if (tbLeft.Name == controlName)
            {
                propertyName = tbLeft.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "EnterChunkMargin");
            }
            else if (tbRight.Name == controlName)
            {
                propertyName = tbRight.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "EnterEdgeMargin");
            }
            SetDescription(propertyName, propertyDescription);
        }
    }
}
