using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmInvalidCAxisMessageBox : Window
    {
        public FrmInvalidCAxisMessageBox() : this(false, null)
        {
        }

        public FrmInvalidCAxisMessageBox(bool fillShape, CAMShapeTool? shape)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            InvalidCAxisWarning content = new(fillShape, shape);
            Content = content;
            Title = content.Title;
            FlowDirection = content.FlowDirection;
            Opened += (_, _) => content.FocusAction();
            content.Finished += Close;
            Closed += (_, _) => content.Finished -= Close;
        }
    }
}
