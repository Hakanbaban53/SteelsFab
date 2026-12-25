using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input;

namespace SteelsFab.CadCam.CAD.DrawingDialogs
{
    internal partial class UcRectanglePropertyInputControl : UcDrawingPropertyInputControlBase
    {
        public UcRectanglePropertyInputControl() : this(new RectangleParameter(new UnitPoint(0, 0), 2, 1))
        {
        }

        public UcRectanglePropertyInputControl(IShapeParameter drawingObjectParameter)
            : base(new RectangleInputParam(
                (drawingObjectParameter ?? throw new System.ArgumentNullException(nameof(drawingObjectParameter))).CloneParameter() as RectangleParameter
                    ?? throw new System.ArgumentException("Expected a RectangleParameter.", nameof(drawingObjectParameter))))
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucrectangleinputcontrol");
            SetButtonEvents(ucButtonsControl);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtStartPointX, DispatcherPriority.Render);
        }
    }
}
