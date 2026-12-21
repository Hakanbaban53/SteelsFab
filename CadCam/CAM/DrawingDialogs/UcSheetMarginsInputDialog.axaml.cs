using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcSheetMarginsInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private SheetMargins _SheetMargins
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
            _SheetMargins = sheetMargins1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _SheetMargins;
            FocusControl(txtTop);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
            if (tbTop.Name == controlName)
            {
                propertyName = tbTop.Text;
                propertyDescription = Resources["EnterTopMargin"].ToString();
            }
            else if (tbBottom.Name == controlName)
            {
                propertyName = tbBottom.Text;
                propertyDescription = Resources["EnterBottomMargin"].ToString();
            }
            else if (tbLeft.Name == controlName)
            {
                propertyName = tbLeft.Text;
                propertyDescription = Resources["EnterLeftMargin"].ToString();
            }
            else if (tbRight.Name == controlName)
            {
                propertyName = tbRight.Text;
                propertyDescription = Resources["EnterRightMargin"].ToString();
            }
            SetDescription(propertyName, propertyDescription);
        }
    }
}
