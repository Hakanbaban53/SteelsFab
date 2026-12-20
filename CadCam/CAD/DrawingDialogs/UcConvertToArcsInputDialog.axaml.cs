using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcConvertToArcsInputDialog : PropertyDialogPanel
    {
        [CompilerGenerated]
        private ConvertToArcsInputParam convertToArcsInputParam_0;

        private ConvertToArcsInputParam _ConvertToArcsInputParam
        {
            [CompilerGenerated]
            get
            {
                return convertToArcsInputParam_0;
            }
            [CompilerGenerated]
            set
            {
                convertToArcsInputParam_0 = value;
            }
        }

        public UcConvertToArcsInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcConvertToArcsInputDialog(ConvertToArcsInputParam convertToArcsInputParam_1) : this()
        {

            Configuration configuration = Configuration.GetConfiguration();
            tbMeasurementUnit.Text = configuration.MeasurementUnit.ToString().ToUpper();
            _ConvertToArcsInputParam = convertToArcsInputParam_1;
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string propertyName = string.Empty;
            string text = string.Empty;
            if (tbNodesNumber.Name == controlName)
            {
                propertyName = tbNodesNumber.Text;
                text = Resources["NodesNumberDesc"].ToString();
            }
            else if (tbContoursNumber.Name == controlName)
            {
                propertyName = tbContoursNumber.Text;
                text = Resources["ContoursNymberDesc"].ToString();
            }
            else if (tbTolerance.Name == controlName)
            {
                propertyName = tbTolerance.Text;
                text = Resources["ToleranceDesc"].ToString();
            }
            else if (tbLines.Name == controlName)
            {
                propertyName = tbLines.Text;
                text = Resources["LinesDesc"].ToString();
            }
            else if (tbArcs.Name == controlName)
            {
                propertyName = tbArcs.Text;
                text = Resources["ArcsDesc"].ToString();
            }
            else if (tbPolylines.Name == controlName)
            {
                propertyName = tbPolylines.Text;
                text = Resources["PolylinesDesc"].ToString();
            }
            else if (tbSplines.Name == controlName)
            {
                propertyName = tbSplines.Text;
                text = Resources["SplinesDesc"].ToString();
            }
            else if (tbTotalVector.Name == controlName)
            {
                propertyName = tbTotalVector.Text;
                text = Resources["TotalVectorDesc"].ToString();
            }
            if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
            {
                text = text.Replace("0.5mm", "0.02 INCH");
            }
            SetDescription(propertyName, text);
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = _ConvertToArcsInputParam;
            FocusControl(txtTolerance);
        }
    }
}
