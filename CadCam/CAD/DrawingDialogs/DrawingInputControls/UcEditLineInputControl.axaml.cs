using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls
{
    public partial class UcEditLineInputControl : UcLineInputControlBase
    {
        public UcEditLineInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditLineInputControl(CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended0);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            _ = txtLength.Focus();
        }

        private void TxtStartPointXLostFocus(object sender, RoutedEventArgs e)
        {
            OnStartPointXLostFocus(txtStartPointX);
        }

        private void TxtStartPointYLostFocus(object sender, RoutedEventArgs e)
        {
            OnStartPointYLostFocus(txtStartPointY);
        }

        private void TxtLengthLostFocus(object sender, RoutedEventArgs e)
        {
            OnLengthLostFocus(txtLength);
        }

        private void TxtAngleLostFocus(object sender, RoutedEventArgs e)
        {
            OnAngleLostFocus(txtAngle);
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            InitializeProperties();
            UpdateControl(commandStatus);
        }

        protected override void InitializeProperties()
        {
            if (StartPoint == null)
            {
                StartPoint = new UnitPointProperty(txtStartPointX, txtStartPointY);
            }
            else
            {
                StartPoint.ResetStatus();
            }
            if (Length == null)
            {
                Length = new DoubleProperty(txtLength);
            }
            else
            {
                Length.ResetStatus();
            }
            if (Angle == null)
            {
                Angle = new DoubleProperty(txtAngle);
            }
            else
            {
                Angle.ResetStatus();
            }
        }

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Avalonia.Input.Key key)
        {
            if (key != Avalonia.Input.Key.Enter || commandStatus != CommandEnums.CommandStatusExtended.Step2)
            {
                return;
            }
            Control? focusedElement = GetFocusedElement();
            if (focusedElement != null)
            {
                if (focusedElement.Equals(txtLength))
                {
                    MoveFocus(txtLength, txtAngle, CanMoveFocusFromAngle(txtAngle));
                }
                else if (focusedElement.Equals(txtAngle))
                {
                    OnAngleLostFocus(txtAngle);
                }
            }
        }

        public override void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            StartPoint.SetPoint(mousePoint.X, mousePoint.Y);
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
                    if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Locked && Angle.Status == CommandEnums.InputPropertyStatus.Unlocked)
                    {
                        Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                    }
                    else if (Length.Status == CommandEnums.InputPropertyStatus.Unlocked && Angle.Status == CommandEnums.InputPropertyStatus.Locked)
                    {
                        Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
                        mousePoint = HitUtil.LineEndpointFloating(StartPoint.Point, ConversionHelper.DegressToRadians(Angle.Value), Length.Value, bool0: false);
                    }
                    else
                    {
                        Length.SetValue(PointHelper.Distance(StartPoint.Point, mousePoint));
                        Angle.SetValue(LineHelper.LineAngle(StartPoint.Point, mousePoint));
                    }
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Step1:
                    StartPoint.SetPoint(mousePoint.X, mousePoint.Y);
                    mousePoint = StartPoint.Point;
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

        public override bool CanCompleteOnKeyDown()
        {
            return Length.Status == CommandEnums.InputPropertyStatus.Locked || Angle.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method0(false);
            if (commandStatus == CommandEnums.CommandStatusExtended.Step2)
            {
                SetControlsVisibility(true, txtLength, txtAngle);
                EnableDisableControls(false, txtStartPointX, txtStartPointY);
                SetFocus(txtLength);
            }
        }

        private void Method0(bool visible)
        {
            txtStartPointX.IsVisible = visible;
            txtStartPointY.IsVisible = visible;
            txtLength.IsVisible = visible;
            txtAngle.IsVisible = visible;
            IsVisible = visible;
        }

    }
}
