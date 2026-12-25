using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property
{
    internal partial class UcSplineInputControl : UcDrawingPropertyInputControlBase
    {
        private bool bool_0;

        [field: CompilerGenerated]
        public int ControlPointsMatchCount
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool HasControlPointMatched
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int CheckPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public bool IsEnableControl
        {
            get => bool_0;
            set
            {
                bool_0 = value;
                OnPropertyChanged(nameof(IsEnableControl));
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
            ShapeType = CommonEnums.EShape.Spline;
            System.ArgumentNullException.ThrowIfNull(drawingObjectParameter);
            CheckPoint = (drawingObjectParameter.SplineInputParamActual.SplinePoints.Count > 0) ? drawingObjectParameter.SplineInputParamActual.Points.Length : (-1);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            Method3(CheckPoint);
            FocusControl(cbControlPointIndex, DispatcherPriority.Render);
        }

        private void Method3(int int_2)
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
                cbControlPointIndex.ItemsSource = new List<string> { ControlPointsMatchCount.ToString(System.Globalization.CultureInfo.CurrentCulture) };
                cbControlPointIndex.SelectedIndex = 0;
                return;
            }
            List<int> list = [];
            for (int i = 0; i < int_2; i++)
            {
                list.Add(i + 1);
            }
            cbControlPointIndex.ItemsSource = list;
            IsEnableControl = true;
        }
    }
}
