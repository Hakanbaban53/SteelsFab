using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcOffsetInputDialog : PropertyDialogPanel
    {
        [CompilerGenerated]
        private OffsetShapeCadParam offsetShapeCadParam_0;

        private OffsetShapeCadParam _OffsetShapeCadParam
        {
            [CompilerGenerated]
            get
            {
                return offsetShapeCadParam_0;
            }
            [CompilerGenerated]
            set
            {
                offsetShapeCadParam_0 = value;
            }
        }

        public UcOffsetInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcOffsetInputDialog(OffsetShapeCadParam offsetShapeCadParam_1) : this()
        {
            _OffsetShapeCadParam = offsetShapeCadParam_1;
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string propertyName = string.Empty;
            string propertyDescription = string.Empty;
            if (tbKeepOriginalShape.Name == controlName)
            {
                propertyName = tbKeepOriginalShape.Text;
                propertyDescription = Resources["KeepOriginalShapeDesc"].ToString();
            }
            else if (tbOffsetBy.Name == controlName)
            {
                propertyName = tbOffsetBy.Text;
                propertyDescription = Resources["OffsetByDesc"].ToString();
            }
            SetDescription(propertyName, propertyDescription);
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _OffsetShapeCadParam;
            chkKeepOriginalShape.Focus();
        }
    }
}
