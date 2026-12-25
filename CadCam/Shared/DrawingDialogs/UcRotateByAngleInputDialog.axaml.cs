using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcRotateByAngleInputDialog : PropertyDialogPanel
    {
        private Rotation? Rotation { get; set; }

        public UcRotateByAngleInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcRotateByAngleInputDialog(Rotation rotation1) : this()
        {
            Rotation = rotation1;
        }

        private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = Rotation;
            FocusControl(txtAngle);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = string.Empty;
            if (tbAngle.Name == controlName)
            {
                propertyName = tbAngle.Text;
                propertyDescription = DialogHelper.FindLocalizedResource(this, "DegreeDesc");
            }
            SetDescription(propertyName, propertyDescription);
        }
    }
}
