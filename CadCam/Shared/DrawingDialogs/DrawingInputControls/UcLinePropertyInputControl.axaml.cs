using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls
{
    internal partial class UcLinePropertyInputControl : UcDrawingPropertyInputControlBase
    {
        public UcLinePropertyInputControl() : this(new LineParameter(new UnitPoint(0, 0), new UnitPoint(1, 0)))
        {
        }

        public UcLinePropertyInputControl(IShapeParameter drawingObjectParameter)
            : base(new LineInputParam(
                (drawingObjectParameter ?? throw new System.ArgumentNullException(nameof(drawingObjectParameter))).CloneParameter() as LineParameter
                    ?? throw new System.ArgumentException("Expected a LineParameter.", nameof(drawingObjectParameter))))
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "uclineinputcontrol");
            SetButtonEvents(ucButtonsControl);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            FocusControl(txtStartPointX, DispatcherPriority.Render);
        }
    }
}
