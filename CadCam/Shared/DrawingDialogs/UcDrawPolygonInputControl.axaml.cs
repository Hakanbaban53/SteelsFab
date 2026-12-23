using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcDrawPolygonInputControl : UcPolygonInputControlBase
    {
        public UcDrawPolygonInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawPolygonInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended0);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            _ = txtSides.Focus();
        }

        private void TxtCenterPointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointXLostFocus(txtCenterPointX);
        }

        private void TxtCenterPointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointYLostFocus(txtCenterPointY);
        }

        private void TxtRadiusLostFocus(object sender, RoutedEventArgs e)
        {
            OnRadiusLostFocus(txtRadius);
        }

        private void TxtSidesLostFocus(object sender, RoutedEventArgs e)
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

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Avalonia.Input.Key key)
        {
            if (key != Avalonia.Input.Key.Enter)
            {
                return;
            }
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        Control? focusedElement3 = GetFocusedElement();
                        if (focusedElement3 == null)
                        {
                            break;
                        }
                        if (focusedElement3.Equals(txtCenterPointX))
                        {
                            MoveFocus(txtCenterPointX, txtCenterPointY, CanMoveFocusFromCenterPointX(txtCenterPointX));
                            if (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtCenterPointY, txtRadius);
                                CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement3.Equals(txtCenterPointY))
                        {
                            MoveFocus(txtCenterPointY, txtRadius, CanMoveFocusFromCenterPointY(txtCenterPointY));
                            if (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                CenterPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        Control? focusedElement2 = GetFocusedElement();
                        if (focusedElement2 != null && focusedElement2.Equals(txtRadius))
                        {
                            OnRadiusLostFocus(txtRadius);
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        Control? focusedElement = GetFocusedElement();
                        if (focusedElement != null && focusedElement.Equals(txtSides) && IsValidSides(txtSides.Text.ConvertToInt32Safe()))
                        {
                            MoveFocus(txtSides, txtCenterPointX, showNext: true);
                            if (Sides.Status == CommandEnums.InputPropertyStatus.Locked)
                            {
                                UpdateControl(CommandEnums.CommandStatusExtended.Step2);
                            }
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
            UpdateControl(commandStatus);
            if (drawingObject != null)
            {
                (drawingObject.ShapeParam as PolygonParameter).Sides = Sides.Value;
            }
        }

        public override void OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
                    mousePoint = CenterPoint.Point;
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    if (drawingObject == null)
                    {
                        return mousePoint;
                    }
                    if (drawingObject.ShapeParam is not PolygonParameter polygonParameter)
                    {
                        return mousePoint;
                    }
                    if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool0: false);
                    }
                    else
                    {
                        Radius.SetValue(polygonParameter.Radius);
                    }
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanStartOnMouseLeftButtonDown()
        {
            return Sides.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        public override bool CanStartOnKeyDown()
        {
            return Sides.Status == CommandEnums.InputPropertyStatus.Locked && (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked);
        }

        public override bool CanCompleteOnKeyDown()
        {
            return Radius.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method_1(bool_1: true);
            Method0(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtSides);
                    SetFocus(txtSides);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    SetControlsVisibility(true, txtSides, txtCenterPointX, txtCenterPointY);
                    EnableDisableControls(false, txtSides);
                    SetFocus(txtCenterPointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    Method0(true);
                    EnableDisableControls(false, txtSides, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtRadius);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        private void Method0(bool visible)
        {
            txtCenterPointX.IsVisible = visible;
            txtCenterPointY.IsVisible = visible;
            txtRadius.IsVisible = visible;
            txtSides.IsVisible = visible;
            IsVisible = visible;
        }

        private void Method_1(bool bool_1)
        {
            txtCenterPointX.IsEnabled = bool_1;
            txtCenterPointY.IsEnabled = bool_1;
            txtRadius.IsEnabled = bool_1;
            txtSides.IsEnabled = bool_1;
        }

    }
}
