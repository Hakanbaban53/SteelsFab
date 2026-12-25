using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcSaveNestingInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private SheetFileName? SheetFileName
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcSaveNestingInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcSaveNestingInputDialog(SheetFileName sheetFileName1) : this()
        {
            SheetFileName = sheetFileName1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = SheetFileName;
            _ = txtSheetName.Focus();
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
            if (tbSheetName.Name == controlName)
            {
                propertyName = tbSheetName.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "SheetNameDesc");
            }
            SetDescription(propertyName, propertyDescription);
        }
    }
}
