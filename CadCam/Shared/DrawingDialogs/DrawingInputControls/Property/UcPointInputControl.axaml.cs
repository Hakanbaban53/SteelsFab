using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Property
{
    public partial class UcPointInputControl : UcDrawingPropertyInputControlBase
    {
        public UcPointInputControl() : this(new PointInputParameter(new PointParameter()))
        {
        }

        public UcPointInputControl(PointInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucpolygoninputcontrol");
            ShapeType = CommonEnums.eShape.Point;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtCenterPointX, DispatcherPriority.Render);
        }
    }
}
