using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAD.DrawingDialogs
{
    internal partial class UcConvertToArcsInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private ConvertToArcsInputParam? ConvertToArcsInputParam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcConvertToArcsInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcConvertToArcsInputDialog(ConvertToArcsInputParam convertToArcsInputParam1) : this()
        {

            Configuration configuration = Configuration.GetConfiguration();
            tbMeasurementUnit.Text = configuration.MeasurementUnit.ToString().ToUpper(System.Globalization.CultureInfo.CurrentCulture);
            ConvertToArcsInputParam = convertToArcsInputParam1;
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? text = string.Empty;
            if (tbNodesNumber.Name == controlName)
            {
                propertyName = tbNodesNumber.Text;
                text = DialogHelper.FindLocalizedResource(this, "NodesNumberDesc");
            }
            else if (tbContoursNumber.Name == controlName)
            {
                propertyName = tbContoursNumber.Text;
                text = DialogHelper.FindLocalizedResource(this, "ContoursNymberDesc");
            }
            else if (tbTolerance.Name == controlName)
            {
                propertyName = tbTolerance.Text;
                text = DialogHelper.FindLocalizedResource(this, "ToleranceDesc");
            }
            else if (tbLines.Name == controlName)
            {
                propertyName = tbLines.Text;
                text = DialogHelper.FindLocalizedResource(this, "LinesDesc");
            }
            else if (tbArcs.Name == controlName)
            {
                propertyName = tbArcs.Text;
                text = DialogHelper.FindLocalizedResource(this, "ArcsDesc");
            }
            else if (tbPolylines.Name == controlName)
            {
                propertyName = tbPolylines.Text;
                text = DialogHelper.FindLocalizedResource(this, "PolylinesDesc");
            }
            else if (tbSplines.Name == controlName)
            {
                propertyName = tbSplines.Text;
                text = DialogHelper.FindLocalizedResource(this, "SplinesDesc");
            }
            else if (tbTotalVector.Name == controlName)
            {
                propertyName = tbTotalVector.Text;
                text = DialogHelper.FindLocalizedResource(this, "TotalVectorDesc");
            }
            if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
            {
                text = text?.Replace("0.5mm", "0.02 INCH", System.StringComparison.Ordinal);
            }
            SetDescription(propertyName, text);
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = ConvertToArcsInputParam;
            FocusControl(txtTolerance);
        }
    }
}
