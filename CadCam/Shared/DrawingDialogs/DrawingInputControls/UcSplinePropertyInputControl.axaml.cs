using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using System.Collections.Generic;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAD.Input;

namespace SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls
{
    internal partial class UcSplinePropertyInputControl : UcDrawingPropertyInputControlBase
    {
        public UcSplinePropertyInputControl() : this(new SplineParameter(new UnitPoint(0, 0)))
        {
        }

        public UcSplinePropertyInputControl(IShapeParameter drawingObjectParameter)
            : base(new SplineInputParam(
                (drawingObjectParameter ?? throw new System.ArgumentNullException(nameof(drawingObjectParameter))).CloneParameter() as SplineParameter
                    ?? throw new System.ArgumentException("Expected a SplineParameter.", nameof(drawingObjectParameter)))
            {
                Select = 0
            })
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucsplineinputcontrol");
            Method3(drawingObjectParameter.Points.Length);
            SetButtonEvents(ucButtonsControl);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            FocusControl(cbControlPointIndex, DispatcherPriority.Render);
        }

        private void Method3(int int_0)
        {
            List<int> list = [];
            for (int i = 0; i < int_0; i++)
            {
                list.Add(i + 1);
            }
            cbControlPointIndex.ItemsSource = list;
        }
    }
}
