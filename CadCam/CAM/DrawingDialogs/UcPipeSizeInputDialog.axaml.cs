using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class UcPipeSizeInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private NewSheetSize? SheetSize
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
