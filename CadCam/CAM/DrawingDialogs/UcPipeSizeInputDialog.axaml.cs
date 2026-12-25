using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcPipeSizeInputDialog : PropertyDialogPanel
    {
        private NewSheetSize? SheetSize { get; set; }

        public UcPipeSizeInputDialog()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucpipemargininputdialog");
            LoadText();
        }

        public UcPipeSizeInputDialog(NewSheetSize newSheetSize1) : this()
        {
            SheetSize = newSheetSize1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = SheetSize;
            FocusControl(txtPipeLength);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = DialogHelper.FindLocalizedResource(this, "EnterNewSheetSize");
            if (tbWidth.Name == controlName)
            {
                propertyName = tbWidth.Text;
            }
            else if (tbHeight.Name == controlName)
            {
                propertyName = tbHeight.Text;
            }
            SetDescription(propertyName, propertyDescription);
        }
    }
}
