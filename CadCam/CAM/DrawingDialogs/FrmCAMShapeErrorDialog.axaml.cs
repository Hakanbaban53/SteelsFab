using SteelsFab.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmCAMShapeErrorDialog : Window
    {
        public FrmCAMShapeErrorDialog() : this(new CamShapeError())
        {
        }

        internal FrmCAMShapeErrorDialog(CamShapeError content)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            Title = content.Title;
            Content = content;
            FlowDirection = content.FlowDirection;
            content.Finished += Close;
        }
    }
}
