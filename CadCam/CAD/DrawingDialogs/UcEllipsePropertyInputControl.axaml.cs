using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class UcEllipsePropertyInputControl : UcDrawingPropertyInputControlBase
    {
        public UcEllipsePropertyInputControl() : this(new EllipseParameter(new UnitPoint(0, 0), 2, 1, 0))
        {
        }

        public UcEllipsePropertyInputControl(IShapeParameter drawingObjectParameter)
            : base(new EllipseInputParam(
                (drawingObjectParameter ?? throw new System.ArgumentNullException(nameof(drawingObjectParameter))).CloneParameter() as EllipseParameter
                    ?? throw new System.ArgumentException("Expected an EllipseParameter.", nameof(drawingObjectParameter))))
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucellipseinputcontrol");
            SetButtonEvents(ucButtonsControl);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtCenterPointX, DispatcherPriority.Render);
        }
    }
}
