using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcPipeSizeInputDialog : PropertyDialogPanel
    {
        [CompilerGenerated]
        private NewSheetSize newSheetSize_0;

        private NewSheetSize SheetSize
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

        public UcPipeSizeInputDialog()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucpipemargininputdialog");
            LoadText();
        }

        public UcPipeSizeInputDialog(NewSheetSize newSheetSize_1) : this()
        {
            SheetSize = newSheetSize_1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = SheetSize;
            FocusControl(txtPipeLength);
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
