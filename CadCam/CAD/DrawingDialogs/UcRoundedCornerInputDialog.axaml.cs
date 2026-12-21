using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcRoundedCornerInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private DistanceInputParam _DistanceInputParam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcRoundedCornerInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcRoundedCornerInputDialog(DistanceInputParam distanceInputParam1) : this()
        {
            _DistanceInputParam = distanceInputParam1;
        }

        private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _DistanceInputParam;
            FocusControl(txtRadius);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? text = tbRadius.Text;
            string? propertyDescription = Resources["RadiusDesc"].ToString();
            SetDescription(text, propertyDescription);
        }
    }
}
