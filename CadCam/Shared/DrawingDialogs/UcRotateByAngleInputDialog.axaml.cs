using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcRotateByAngleInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private Rotation _Rotation
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcRotateByAngleInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcRotateByAngleInputDialog(Rotation rotation1) : this()
        {
            _Rotation = rotation1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _Rotation;
            FocusControl(txtAngle);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
            if (tbAngle.Name == controlName)
            {
                propertyName = tbAngle.Text;
                propertyDescription = Resources["DegreeDesc"].ToString();
            }
            SetDescription(propertyName, propertyDescription);
        }
    }
}
