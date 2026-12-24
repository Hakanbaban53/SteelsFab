using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class UcChamferInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private DistanceInputParam? DistanceInputParam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcChamferInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcChamferInputDialog(DistanceInputParam distanceInputParam1) : this()
        {
            DistanceInputParam = distanceInputParam1;
        }

        private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = DistanceInputParam;
            FocusControl(txtFirstDistance);
        }

        public override void SetPropertyNameAndDescription(string controlName)
        {
            string? propertyName = string.Empty;
            string? propertyDescription = DialogHelper.FindLocalizedResource(this, "ChamferDistanceDesc");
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
