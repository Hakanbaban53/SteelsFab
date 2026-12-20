using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcSaveNestingInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private SheetFileName _SheetFileName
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

        public UcSaveNestingInputDialog(SheetFileName sheetFileName_1) : this()
        {
            _SheetFileName = sheetFileName_1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _SheetFileName;
            _ = txtSheetName.Focus();
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string propertyName = string.Empty;
            string propertyDescription = string.Empty;
            if (tbSheetName.Name == controlName)
            {
                propertyName = tbSheetName.Text;
                propertyDescription = Resources["SheetNameDesc"].ToString();
            }
            SetDescription(propertyName, propertyDescription);
        }
    }
}
