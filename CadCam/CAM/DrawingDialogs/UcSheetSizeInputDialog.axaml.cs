using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcSheetSizeInputDialog : PropertyDialogPanel
    {
        private NewSheetSize? NewSheetSize { get; set; }

        public UcSheetSizeInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcSheetSizeInputDialog(NewSheetSize newSheetSize1) : this()
        {
            NewSheetSize = newSheetSize1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = NewSheetSize;
            FocusControl(txtActualHeight);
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
