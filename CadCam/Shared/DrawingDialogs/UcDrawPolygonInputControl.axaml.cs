using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcDrawPolygonInputControl : UcPolygonInputControlBase
    {
        public UcDrawPolygonInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawPolygonInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeComponent();
            if (ScreenKeyboard.OpensOnFocus)
            {
                // The task card has a button for it.
                _ = ((Panel)txtConfirmHint.Parent!).Children.Remove(txtConfirmHint);
            }
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatus);
            DataContext = this;
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            FocusField(txtSides);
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
            CreateOrResetProperties(txtCenterPointX, txtCenterPointY, txtRadius, txtSides);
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
                        if (otherFocusedElement == null)
                        {
                            break;
                        }
                        if (otherFocusedElement.Equals(txtCenterPointX))
                        {
                            MoveFocus(txtCenterPointX, txtCenterPointY, CanMoveFocusFromCenterPointX(txtCenterPointX));
                            if (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                            {
                                MoveFocus(txtCenterPointY, txtRadius);
                                CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                            }
                        }
                        else if (otherFocusedElement.Equals(txtCenterPointY))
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
                        Control? secondFocusedElement = GetFocusedElement();
                        if (secondFocusedElement != null && secondFocusedElement.Equals(txtRadius))
                        {
                            OnRadiusLostFocus(txtRadius);
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        Control? focusedElement = GetFocusedElement();
                        bool typing = txtSides.Equals(focusedElement);
                        if ((typing || ScreenKeyboard.OpensOnFocus) && IsValidSides(txtSides.Text.ConvertToInt32Safe()))
                        {
                            if (typing)
                            {
                                MoveFocus(txtSides, txtCenterPointX, showNext: true);
                            }
                            else
                            {
                                OnSidesLostFocus(txtSides);
                            }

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
                ((PolygonParameter)drawingObject.ShapeParam).Sides = Sides.Value;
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
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, roundToWhole: false);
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
            EnableDisableControls(true, txtCenterPointX, txtCenterPointY, txtRadius, txtSides);
            ShowInputs(false);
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
                    ShowInputs(true);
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

        private void ShowInputs(bool visible)
        {
            txtCenterPointX.IsVisible = visible;
            txtCenterPointY.IsVisible = visible;
            txtRadius.IsVisible = visible;
            txtSides.IsVisible = visible;
            IsVisible = visible;
        }
    }
}
