using Avalonia.Controls;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class FrmCAMShapeErrorDialog : Window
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
