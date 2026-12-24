using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcPointInputControl : UcDrawingPropertyInputControlBase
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
