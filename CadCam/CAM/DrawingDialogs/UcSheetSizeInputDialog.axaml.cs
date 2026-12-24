using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class UcSheetSizeInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private NewSheetSize? NewSheetSize
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
