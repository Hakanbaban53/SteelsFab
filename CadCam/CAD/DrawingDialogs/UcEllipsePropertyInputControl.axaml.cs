using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input;

namespace SteelsFab.CadCam.CAD.DrawingDialogs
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
