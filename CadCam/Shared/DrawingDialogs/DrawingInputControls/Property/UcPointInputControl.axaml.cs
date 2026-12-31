using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcPointInputControl : UcDrawingPropertyInputControlBase
    {
        public new PointInputParameter InputParameter => (PointInputParameter)base.InputParameter!;

        public UcPointInputControl() : this(new PointInputParameter(new PointParameter()))
        {
        }

        public UcPointInputControl(PointInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucpolygoninputcontrol");
            ShapeType = CommonEnums.EShape.Point;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtCenterPointX, DispatcherPriority.Render);
        }
    }
}
