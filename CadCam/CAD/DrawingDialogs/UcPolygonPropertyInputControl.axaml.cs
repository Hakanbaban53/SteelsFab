using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input;

namespace SteelsCAM.CadCam.CAD.DrawingDialogs
{
    internal partial class UcPolygonPropertyInputControl : UcDrawingPropertyInputControlBase
    {
        public UcPolygonPropertyInputControl() : this(new PolygonParameter(new UnitPoint(0, 0), 1, 3))
        {
        }

        public UcPolygonPropertyInputControl(IShapeParameter drawingObjectParameter)
            : base(new PolygonInputParam(
                (drawingObjectParameter ?? throw new System.ArgumentNullException(nameof(drawingObjectParameter))).CloneParameter() as PolygonParameter
                    ?? throw new System.ArgumentException("Expected a PolygonParameter.", nameof(drawingObjectParameter))))
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucpolygoninputcontrol");
            SetButtonEvents(ucButtonsControl);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtSides, DispatcherPriority.Render);
        }
    }
}
