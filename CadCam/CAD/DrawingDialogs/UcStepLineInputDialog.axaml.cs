using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcStepLineInputDialog : PropertyDialogPanel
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

        public UcStepLineInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcStepLineInputDialog(DistanceInputParam distanceInputParam_1) : this()
        {
            _DistanceInputParam = distanceInputParam_1;
        }

        private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _DistanceInputParam;
            FocusControl(txtFirstDistance);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string propertyName = string.Empty;
            string propertyDescription = Resources["SteplLineDistanceDesc"].ToString();
            if (tbFirstDistance.Name == controlName)
            {
                propertyName = tbFirstDistance.Text;
            }
            else if (tbSecondDistance.Name == controlName)
            {
                propertyName = tbSecondDistance.Text;
            }
            SetDescription(propertyName, propertyDescription);
        }
    }
}
