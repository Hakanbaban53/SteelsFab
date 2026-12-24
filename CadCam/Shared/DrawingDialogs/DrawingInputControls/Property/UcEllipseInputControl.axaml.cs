using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcEllipseInputControl : UcDrawingPropertyInputControlBase
    {
        public UcEllipseInputControl() : this(new EllipseInputParameter(new EllipseParameter(new UnitPoint(0, 0), 2, 1, 0)))
        {
        }

        public UcEllipseInputControl(EllipseInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucellipseinputcontrol");
            DataContext = this;
            ShapeType = CommonEnums.EShape.Ellipse;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtCenterPointX, DispatcherPriority.Render);
        }
    }
}
