using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcDrawCircleInputControl : UcCircleInputControlBase
    {
        public UcDrawCircleInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawCircleInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatus);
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

        private void TxtRadiusLostFocus(object sender, RoutedEventArgs e)
        {
            OnRadiusLostFocus(txtRadius);
        }

        private void TxtDiameterLostFocus(object sender, RoutedEventArgs e)
        {
            OnDiameterLostFocus(txtDiameter);
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        protected override void InitializeProperties()
        {
            CreateOrResetProperties(txtCenterPointX, txtCenterPointY, txtRadius, txtDiameter);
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
                        Control? otherFocusedElement = GetFocusedElement();
                        if (otherFocusedElement != null)
                        {
                            if (otherFocusedElement.Equals(txtDiameter))
                            {
                                MoveFocus(txtDiameter, txtRadius, CanMoveFocusFromDiameter(txtDiameter));
                            }
                            else if (otherFocusedElement.Equals(txtRadius))
                            {
                                OnRadiusLostFocus(txtRadius);
                            }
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
                                MoveFocus(txtCenterPointY, txtRadius);
                                CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (focusedElement.Equals(txtCenterPointY))
                        {
                            MoveFocus(txtCenterPointY, txtRadius, CanMoveFocusFromCenterPointY(txtCenterPointY));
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
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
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
                    if (drawingObject.ShapeParam is not CircleParameter circleParameter)
                    {
                        return mousePoint;
                    }
                    if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, roundToWhole: false);
                        break;
                    }
                    Radius.SetValue(circleParameter.Radius);
                    Diameter.SetValue(Radius.Value * 2.0);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
                    mousePoint = CenterPoint.Point;
                    break;
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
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

        public override bool CanCompleteOnKeyDown()
        {
            return Radius.Status == CommandEnums.InputPropertyStatus.Locked || Diameter.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            EnableDisableControls(true, txtCenterPointX, txtCenterPointY, txtRadius, txtDiameter);
            ShowInputs(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    SetControlsVisibility(true, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtCenterPointX);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    ShowInputs(true);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtDiameter);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        private void ShowInputs(bool visible)
        {
            txtCenterPointX.IsVisible = visible;
            txtCenterPointY.IsVisible = visible;
            txtRadius.IsVisible = visible;
            txtDiameter.IsVisible = visible;
            IsVisible = visible;
        }
    }
}
