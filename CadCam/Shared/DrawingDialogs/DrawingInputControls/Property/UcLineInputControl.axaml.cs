using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Property
{
    public partial class UcLineInputControl : UcDrawingPropertyInputControlBase
    {
        public UcLineInputControl() : this(new LineInputParameter(new LineParameter(new UnitPoint(0, 0), new UnitPoint(1, 0))))
        {
        }

        public UcLineInputControl(LineInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "uclineinputcontrol");
            DataContext = this;
            ShapeType = CommonEnums.eShape.Line;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            FocusControl(txtStartPointX, DispatcherPriority.Render);
        }
    }
}
