using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcRoundedCornerInputDialog : PropertyDialogPanel
    {
        [CompilerGenerated]
        private DistanceInputParam distanceInputParam_0;

        private DistanceInputParam _DistanceInputParam
        {
            [CompilerGenerated]
            get
            {
                return distanceInputParam_0;
            }
            [CompilerGenerated]
            set
            {
                distanceInputParam_0 = value;
            }
        }

        public UcRoundedCornerInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcRoundedCornerInputDialog(DistanceInputParam distanceInputParam_1) : this()
        {
            _DistanceInputParam = distanceInputParam_1;
        }

        private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _DistanceInputParam;
            FocusControl(txtRadius);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string text = tbRadius.Text;
            string propertyDescription = Resources["RadiusDesc"].ToString();
            SetDescription(text, propertyDescription);
        }
    }
}
