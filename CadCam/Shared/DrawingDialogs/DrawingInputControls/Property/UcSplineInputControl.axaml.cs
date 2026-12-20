using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Property
{
    public partial class UcSplineInputControl : UcDrawingPropertyInputControlBase
    {
        private bool bool_0;
        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private bool bool_2;

        [CompilerGenerated]
        private int int_1;

        public int ControlPointsMatchCount
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public bool HasControlPointMatched
        {
            [CompilerGenerated]
            get
            {
                return bool_2;
            }
            [CompilerGenerated]
            set
            {
                bool_2 = value;
            }
        }

        public int CheckPoint
        {
            [CompilerGenerated]
            get
            {
                return int_1;
            }
            [CompilerGenerated]
            set
            {
                int_1 = value;
            }
        }

        public bool IsEnableControl
        {
            get
            {
                return bool_0;
            }
            set
            {
                bool_0 = value;
                OnPropertyChanged("IsEnableControl");
            }
        }

        public UcSplineInputControl() : this(new SplineInputParameter(new SplineParameter(new UnitPoint(0, 0))))
        {
        }

        public UcSplineInputControl(SplineInputParameter drawingObjectParameter)
            : base(drawingObjectParameter)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucsplineinputcontrol");
            ShapeType = CommonEnums.eShape.Spline;
            CheckPoint = (drawingObjectParameter.SplineInputParamActual.SplinePoints.Count > 0) ? drawingObjectParameter.SplineInputParamActual.Points.Count() : (-1);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            method_3(CheckPoint);
            FocusControl(cbControlPointIndex, DispatcherPriority.Render);
        }

        private void method_3(int int_2)
        {
            if (int_2.Equals(-1) && !HasControlPointMatched)
            {
                IsEnableControl = false;
                cbControlPointIndex.ItemsSource = new List<string> { "*VARIES*" };
                cbControlPointIndex.SelectedIndex = 0;
                return;
            }
            if (HasControlPointMatched && ControlPointsMatchCount > 0)
            {
                IsEnableControl = false;
                cbControlPointIndex.ItemsSource = new List<string> { ControlPointsMatchCount.ToString() };
                cbControlPointIndex.SelectedIndex = 0;
                return;
            }
            List<int> list = new();
            for (int i = 0; i < int_2; i++)
            {
                list.Add(i + 1);
            }
            cbControlPointIndex.ItemsSource = list;
            IsEnableControl = true;
        }
    }
}
