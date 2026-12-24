using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.Base;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class UcStepLineInputDialog : PropertyDialogPanel
    {
        [field: CompilerGenerated]
        private DistanceInputParam? DistanceInputParam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcStepLineInputDialog()
        {
            InitializeComponent();
            LoadText();
        }

        public UcStepLineInputDialog(DistanceInputParam distanceInputParam1) : this()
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
            string? propertyDescription = DialogHelper.FindLocalizedResource(this, "SteplLineDistanceDesc");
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
