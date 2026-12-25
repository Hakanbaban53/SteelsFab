using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAD.DrawingDialogs
{
    internal partial class UcRoundedCornerInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private DistanceInputParam? DistanceInputParam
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
            DistanceInputParam = distanceInputParam1;
        }

        private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = DistanceInputParam;
            FocusControl(txtRadius);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? text = tbRadius.Text;
            string? propertyDescription = DialogHelper.FindLocalizedResource(this, "RadiusDesc");
            SetDescription(text, propertyDescription);
        }
    }
}
