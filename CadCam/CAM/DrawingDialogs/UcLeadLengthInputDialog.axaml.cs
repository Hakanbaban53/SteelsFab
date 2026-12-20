using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcLeadLengthInputDialog : PropertyDialogPanel
    {
        [CompilerGenerated]
        private LeadLengthInputParam leadLengthInputParam_0;

        private LeadLengthInputParam _LeadLengthInputParam
        {
            [CompilerGenerated]
            get
            {
                return leadLengthInputParam_0;
            }
            [CompilerGenerated]
            set
            {
                leadLengthInputParam_0 = value;
            }
        }

        public UcLeadLengthInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcLeadLengthInputDialog(LeadLengthInputParam leadLengthInputParam_1) : this()
        {
            _LeadLengthInputParam = leadLengthInputParam_1;
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string propertyName = string.Empty;
            string propertyDescription = string.Empty;
            if (tbLeadLength.Name == controlName)
            {
                propertyName = tbLeadLength.Text;
                propertyDescription = Resources["LeadInLengthDesc"].ToString();
            }
            SetDescription(propertyName, propertyDescription);
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _LeadLengthInputParam;
            Configuration configuration = Configuration.GetConfiguration();
            tbMeasurementUnit.Text = configuration.MeasurementUnit.ToString().ToUpper();
            FocusControl(txtLeadLength);
        }
    }
}
