using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcPipeMarginInputDialog : PropertyDialogPanel
    {
        [CompilerGenerated]
        private SheetMargins sheetMargins_0;

        private SheetMargins _SheetMargins
        {
            [CompilerGenerated]
            get
            {
                return sheetMargins_0;
            }
            [CompilerGenerated]
            set
            {
                sheetMargins_0 = value;
            }
        }

        public UcPipeMarginInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcPipeMarginInputDialog(SheetMargins sheetMargins_1) : this()
        {
            _SheetMargins = sheetMargins_1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _SheetMargins;
            FocusControl(txtLeft);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string propertyName = string.Empty;
            string propertyDescription = string.Empty;
            if (tbLeft.Name == controlName)
            {
                propertyName = tbLeft.Text;
                propertyDescription = Resources["EnterChunkMargin"].ToString();
            }
            else if (tbRight.Name == controlName)
            {
                propertyName = tbRight.Text;
                propertyDescription = Resources["EnterEdgeMargin"].ToString();
            }
            SetDescription(propertyName, propertyDescription);
        }
    }
}
