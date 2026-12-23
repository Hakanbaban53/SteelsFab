using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcEditArcInputControl : UcArcInputControlBase
    {
        [field: CompilerGenerated]
        private CommandEnums.CommandStatusExtended CommandStatus
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcEditArcInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditArcInputControl(CommandEnums.CommandStatusExtended commandStatusExtended1)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended1);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = CommandStatus switch
            {
                CommandEnums.CommandStatusExtended.Step2 => txtRadius.Focus(),
                CommandEnums.CommandStatusExtended.Step3 => txtStartAngle.Focus(),
                CommandEnums.CommandStatusExtended.Step4 => txtEndAngle.Focus(),
                CommandEnums.CommandStatusExtended.None => throw new System.NotImplementedException(),
                CommandEnums.CommandStatusExtended.Select => throw new System.NotImplementedException(),
                CommandEnums.CommandStatusExtended.OperationFailed => throw new System.NotImplementedException(),
                CommandEnums.CommandStatusExtended.EditProperty => throw new System.NotImplementedException(),
                CommandEnums.CommandStatusExtended.Step1 => throw new System.NotImplementedException(),
                _ => txtCenterPointX.Focus(),
            };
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

        private void TxtStartAngleLostFocus(object sender, RoutedEventArgs e)
        {
            OnStartAngleLostFocus(txtStartAngle);
        }

        private void TxtEndAngleLostFocus(object sender, RoutedEventArgs e)
        {
            OnEndAngleLostFocus(txtEndAngle);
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
            if (StartAngle == null)
            {
                StartAngle = new DoubleProperty(txtStartAngle);
            }
            else
            {
                StartAngle.ResetStatus();
            }
            if (EndAngle == null)
            {
                EndAngle = new DoubleProperty(txtEndAngle);
            }
            else
            {
                EndAngle.ResetStatus();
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
                        if (focusedElement3 != null && focusedElement3.Equals(txtRadius))
                        {
                            MoveFocus(txtRadius, txtStartAngle, CanMoveFocusFromRadius(txtRadius));
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step3:
                    {
                        Control? focusedElement2 = GetFocusedElement();
                        if (focusedElement2 != null && focusedElement2.Equals(txtStartAngle))
                        {
                            MoveFocus(txtStartAngle, txtEndAngle, CanMoveFocusFromStartAngle(txtStartAngle));
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step4:
                    {
                        Control? focusedElement = GetFocusedElement();
                        if (focusedElement != null && focusedElement.Equals(txtEndAngle))
                        {
                            OnEndAngleLostFocus(txtEndAngle);
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                default:
                    break;
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            CommandStatus = commandStatus;
            CenterPoint.SetPoint(mousePoint.X, mousePoint.Y);
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            if (drawingObject == null)
            {
                return mousePoint;
            }
            if (drawingObject.ShapeParam is not ArcParameter arcParameter)
            {
                return mousePoint;
            }
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    if (Radius.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool0: false);
                    }
                    else
                    {
                        Radius.SetValue(arcParameter.Radius);
                    }
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    Radius.SetValue(arcParameter.Radius);
                    if (StartAngle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(StartAngle.Value), Radius.Value, bool0: false);
                        break;
                    }
                    StartAngle.SetValue(arcParameter.StartAngle);
                    mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool0: false);
                    break;
                case CommandEnums.CommandStatusExtended.Step4:
                    Radius.SetValue(arcParameter.Radius);
                    if (EndAngle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(EndAngle.Value), Radius.Value, bool0: false);
                        break;
                    }
                    EndAngle.SetValue(arcParameter.EndAngle);
                    mousePoint = HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(LineHelper.LineAngle(CenterPoint.Point, mousePoint)), Radius.Value, bool0: false);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                default:
                    break;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanCompleteOnKeyDown()
        {
            return Radius.Status == CommandEnums.InputPropertyStatus.Locked || StartAngle.Status == CommandEnums.InputPropertyStatus.Locked || EndAngle.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method_1(bool_1: true);
            Method0(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    SetControlsVisibility(true, txtRadius);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtRadius);
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    SetControlsVisibility(true, txtStartAngle);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtRadius);
                    SetFocus(txtStartAngle);
                    break;
                case CommandEnums.CommandStatusExtended.Step4:
                    SetControlsVisibility(true, txtEndAngle);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtRadius, txtStartAngle);
                    SetFocus(txtEndAngle);
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                default:
                    break;
            }
        }

        private void Method0(bool visible)
        {
            txtCenterPointX.IsVisible = visible;
            txtCenterPointY.IsVisible = visible;
            txtRadius.IsVisible = visible;
            txtStartAngle.IsVisible = visible;
            txtEndAngle.IsVisible = visible;
            IsVisible = visible;
        }

        private void Method_1(bool bool_1)
        {
            txtCenterPointX.IsEnabled = bool_1;
            txtCenterPointY.IsEnabled = bool_1;
            txtRadius.IsEnabled = bool_1;
            txtStartAngle.IsEnabled = bool_1;
            txtEndAngle.IsEnabled = bool_1;
        }

    }
}
