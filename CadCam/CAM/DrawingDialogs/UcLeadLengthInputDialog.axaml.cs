using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcLeadLengthInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private LeadLengthInputParam? LeadLengthInputParam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcLeadLengthInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcLeadLengthInputDialog(LeadLengthInputParam leadLengthInputParam1) : this()
        {
            LeadLengthInputParam = leadLengthInputParam1;
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
            if (tbLeadLength.Name == controlName)
            {
                propertyName = tbLeadLength.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "LeadInLengthDesc");
            }
            SetDescription(propertyName, propertyDescription);
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = LeadLengthInputParam;
            Configuration configuration = Configuration.GetConfiguration();
            tbMeasurementUnit.Text = configuration.MeasurementUnit.ToString().ToUpper(System.Globalization.CultureInfo.CurrentCulture);
            FocusControl(txtLeadLength);
        }
    }
}
