using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcPolygonInputControl : UcDrawingPropertyInputControlBase
    {
        public new PolygonInputParameter InputParameter => (PolygonInputParameter)base.InputParameter!;

        public UcPolygonInputControl()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucpolygoninputcontrol");
        }

        public UcPolygonInputControl(PolygonInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucpolygoninputcontrol");
            ShapeType = CommonEnums.EShape.Polygon;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            FocusControl(txtSides, DispatcherPriority.Render);
        }
    }
}
