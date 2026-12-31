using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcLineInputControl : UcDrawingPropertyInputControlBase
    {
        public new LineInputParameter InputParameter => (LineInputParameter)base.InputParameter!;

        public UcLineInputControl() : this(new LineInputParameter(new LineParameter(new UnitPoint(0, 0), new UnitPoint(1, 0))))
        {
        }

        public UcLineInputControl(LineInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "uclineinputcontrol");
            DataContext = this;
            ShapeType = CommonEnums.EShape.Line;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            FocusControl(txtStartPointX, DispatcherPriority.Render);
        }
    }
}
