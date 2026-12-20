using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcEditPolygonInputControl : UcPolygonInputControlBase
    {
        public UcEditPolygonInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditPolygonInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended_0);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            txtRadius.Focus();
        }

        private void txtCenterPointX_LostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointXLostFocus(txtCenterPointX);
        }

        private void txtCenterPointY_LostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointYLostFocus(txtCenterPointY);
        }

        private void txtRadius_LostFocus(object sender, RoutedEventArgs e)
        {
            OnRadiusLostFocus(txtRadius);
        }

        private void txtSides_LostFocus(object sender, RoutedEventArgs e)
        {
            OnSidesLostFocus(txtSides);
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        protected override void InitializeProperties()
        {
            if (CenterPoint == null)
            {
                CenterPoint = new UnitPointProperty(txtCenterPointX, txtCenterPointY);
            }
            else
            {
                CenterPoint.ResetStatus();
            }
            if (Radius == null)
            {
                Radius = new DoubleProperty(txtRadius);
            }
            else
            {
                Radius.ResetStatus();
            }
            if (Sides == null)
            {
                Sides = new IntProperty(txtSides);
                Sides.SetValue(6);
            }
            else
            {
                Sides.ResetStatus();
            }
        }

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject, Avalonia.Input.Key key)
        {
            if ((key == Avalonia.Input.Key.Enter) && commandStatus == CommandEnums.CommandStatusExtended.Step2)
            {
                Control focusedElement = GetFocusedElement();
                if (focusedElement != null && focusedElement.Equals(txtRadius))
                {
                    OnRadiusLostFocus(txtRadius);
                }
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
        {
            CenterPoint.SetPoint(mousePoint.X, mousePoint.Y);
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
        {
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    if (drawingObject == null)
                    {
                        return mousePoint;
                    }
                    if (!(drawingObject.ShapeParam is PolygonParameter polygonParameter))
                    {
                        return mousePoint;
                    }
                    if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool_0: false);
                    }
                    else
                    {
                        Radius.SetValue(polygonParameter.Radius);
                    }
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    CenterPoint.SetPoint(mousePoint.X, mousePoint.Y);
                    mousePoint = CenterPoint.Point;
                    break;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanCompleteOnKeyDown()
        {
            if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
            {
                return true;
            }
            return false;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            method_0(false);
            if (commandStatus == CommandEnums.CommandStatusExtended.Step2)
            {
                SetControlsVisibility(true, txtRadius);
                EnableDisableControls(false, txtSides, txtCenterPointX, txtCenterPointY);
                SetFocus(txtRadius);
            }
        }

        private void method_0(bool visible)
        {
            txtCenterPointX.IsVisible = visible;
            txtCenterPointY.IsVisible = visible;
            txtRadius.IsVisible = visible;
            txtSides.IsVisible = visible;
            IsVisible = visible;
        }

    }
}
