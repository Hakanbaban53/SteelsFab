using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls
{
    public partial class UcSplinePropertyInputControl : UcDrawingPropertyInputControlBase
    {
        public UcSplinePropertyInputControl() : this(new SplineParameter(new UnitPoint(0, 0)))
        {
        }

        public UcSplinePropertyInputControl(IShapeParameter drawingObjectParameter)
            : base(new SplineInputParam(drawingObjectParameter.CloneParameter() as SplineParameter)
            {
                Select = 0
            })
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucsplineinputcontrol");
            method_3(drawingObjectParameter.Points.Count());
            SetButtonEvents(ucButtonsControl);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            FocusControl(cbControlPointIndex, DispatcherPriority.Render);
        }

        private void method_3(int int_0)
        {
            List<int> list = new();
            for (int i = 0; i < int_0; i++)
            {
                list.Add(i + 1);
            }
            cbControlPointIndex.ItemsSource = list;
        }
    }
}
