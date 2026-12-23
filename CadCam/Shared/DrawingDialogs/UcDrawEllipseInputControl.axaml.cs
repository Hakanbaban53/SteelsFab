using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcDrawEllipseInputControl : UcEllipseInputControlBase
    {
        public UcDrawEllipseInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawEllipseInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended0);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = txtCenterPointX.Focus();
        }

        private void TxtCenterPointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointXLostFocus(txtCenterPointX);
        }

        private void TxtCenterPointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnCenterPointYLostFocus(txtCenterPointY);
        }

        private void TxtXRadiusLostFocus(object sender, RoutedEventArgs e)
        {
            OnXRadiusLostFocus(txtXRadius);
        }

        private void TxtYRadiusLostFocus(object sender, RoutedEventArgs e)
        {
            OnYRadiusLostFocus(txtYRadius);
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
            if (XRadius == null)
            {
                XRadius = new DoubleProperty(txtXRadius);
            }
            else
            {
                XRadius.ResetStatus();
            }
            if (YRadius == null)
            {
                YRadius = new DoubleProperty(txtYRadius);
            }
            else
            {
                YRadius.ResetStatus();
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
                        Control? focusedElement2 = GetFocusedElement();
                        if (focusedElement2 != null && focusedElement2.Equals(txtYRadius))
                        {
                            MoveFocus(txtYRadius, txtXRadius, CanMoveFocusFromYRadius(txtYRadius));
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        Control? focusedElement3 = GetFocusedElement();
                        if (focusedElement3 != null && focusedElement3.Equals(txtXRadius))
                        {
                            OnXRadiusLostFocus(txtXRadius);
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        Control? focusedElement = GetFocusedElement();
                        if (focusedElement == null)
                        {
                            break;
                        }
                        if (focusedElement.Equals(txtCenterPointX))
                        {
                            MoveFocus(txtCenterPointX, txtCenterPointY, CanMoveFocusFromCenterPointX(txtCenterPointX));
                            if (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtCenterPointY, txtYRadius);
                                CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtCenterPointY))
                        {
                            MoveFocus(txtCenterPointY, txtYRadius, CanMoveFocusFromCenterPointY(txtCenterPointY));
                            if (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                CenterPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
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
            if (commandStatus == CommandEnums.CommandStatusExtended.Step1)
            {
                CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
            }
            UpdateControl(commandStatus);
            if (drawingObject != null)
            {
                EllipseParameter? ellipseParameter = drawingObject.ShapeParam as EllipseParameter;
                ellipseParameter.YRadius = GetRadius(YRadius.Value);
                ellipseParameter.XRadius = GetRadius(XRadius.Value);
            }
        }

        public override void OnContinue(CommandEnums.CommandStatusExtended commandStatus)
        {
            UpdateControl(commandStatus);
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
                    if (drawingObject == null)
                    {
                        return mousePoint;
                    }
                    if (drawingObject.ShapeParam is not EllipseParameter ellipseParameter2)
                    {
                        return mousePoint;
                    }
                    if (YRadius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        XRadius.SetValue(GetDiameter(PointHelper.Distance(CenterPoint.Point, mousePoint)));
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), GetRadius(YRadius.Value), bool0: false);
                    }
                    else
                    {
                        YRadius.SetValue(GetDiameter(ellipseParameter2.YRadius));
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    if (drawingObject == null)
                    {
                        return mousePoint;
                    }
                    if (drawingObject.ShapeParam is not EllipseParameter ellipseParameter)
                    {
                        return mousePoint;
                    }
                    if (XRadius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), GetRadius(XRadius.Value), bool0: false);
                    }
                    else
                    {
                        XRadius.SetValue(GetDiameter(ellipseParameter.XRadius));
                    }
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
                    mousePoint = CenterPoint.Point;
                    break;
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanStartOnKeyDown()
        {
            return CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked;
        }

        public override bool CanContinueOnKeyDown(CommandEnums.CommandStatusExtended commandStatus)
        {
            return commandStatus == CommandEnums.CommandStatusExtended.Step2 && YRadius.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return XRadius.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method_1(bool_1: true);
            Method0(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtCenterPointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    SetControlsVisibility(true, txtCenterPointX, txtCenterPointY, txtYRadius);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtYRadius);
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    Method0(true);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtYRadius);
                    SetFocus(txtXRadius);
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
            txtXRadius.IsVisible = visible;
            txtYRadius.IsVisible = visible;
            IsVisible = visible;
        }

        private void Method_1(bool bool_1)
        {
            txtCenterPointX.IsEnabled = bool_1;
            txtCenterPointY.IsEnabled = bool_1;
            txtXRadius.IsEnabled = bool_1;
            txtYRadius.IsEnabled = bool_1;
        }
    }
}
