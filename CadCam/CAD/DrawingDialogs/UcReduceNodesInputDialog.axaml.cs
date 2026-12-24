using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class UcReduceNodesInputDialog : PropertyDialogPanel
    {
        private bool usesInches;

        public UcReduceNodesInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcReduceNodesInputDialog(ReduceNodesInputParam input) : this()
        {
            DataContext = input;
        }

        private void ReduceNodes_Loaded(object sender, RoutedEventArgs e)
        {
            usesInches = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.INCH;
            tbMeasurementUnit.Text = usesInches ? "in" : "mm";
            SetPropertyNameAndDescription(nameof(tbTolerance));
            FocusControl(txtTolerance);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string resource = controlName switch
            {
                nameof(tbNodesNumber) => "NodesNumberDesc",
                nameof(tbContoursNumber) => "ContoursNymberDesc",
                _ => "ToleranceDesc"
            };
            string hint = DialogHelper.FindLocalizedResource(this, resource)
                ?? throw new System.InvalidOperationException($"Localized resource '{resource}' was not found.");
            txtFieldHint.Text = usesInches
                ? hint.Replace("0.1mm", "0.004 in", System.StringComparison.Ordinal)
                    .Replace("0.1MM", "0.004 in", System.StringComparison.Ordinal)
                    .Replace("0.1 mm", "0.004 in", System.StringComparison.Ordinal)
                    .Replace("0,1 mm", "0,004 in", System.StringComparison.Ordinal)
                : hint;
        }
    }
}
