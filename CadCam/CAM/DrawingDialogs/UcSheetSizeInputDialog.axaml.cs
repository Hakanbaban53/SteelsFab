using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcSheetSizeInputDialog : PropertyDialogPanel
    {
        [CompilerGenerated]
        private NewSheetSize newSheetSize_0;

        private NewSheetSize _NewSheetSize
        {
            [CompilerGenerated]
            get
            {
                return newSheetSize_0;
            }
            [CompilerGenerated]
            set
            {
                newSheetSize_0 = value;
            }
        }

        public UcSheetSizeInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcSheetSizeInputDialog(NewSheetSize newSheetSize_1) : this()
        {
            _NewSheetSize = newSheetSize_1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _NewSheetSize;
            FocusControl(txtActualHeight);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string propertyName = string.Empty;
            string propertyDescription = Resources["EnterNewSheetSize"].ToString();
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
