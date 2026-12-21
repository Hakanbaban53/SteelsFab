using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcOffsetInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private OffsetShapeCadParam _OffsetShapeCadParam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcOffsetInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcOffsetInputDialog(OffsetShapeCadParam offsetShapeCadParam1) : this()
        {
            _OffsetShapeCadParam = offsetShapeCadParam1;
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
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
            _ = chkKeepOriginalShape.Focus();
        }
    }
}
