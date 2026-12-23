using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcEditEllipseInputControl : UcEllipseInputControlBase
    {
        [field: CompilerGenerated]
        private CommandEnums.CommandStatusExtended CommandStatus
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcEditEllipseInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcEditEllipseInputControl(CommandEnums.CommandStatusExtended commandStatusExtended1)
        {
            InitializeComponent();
            SetLanguangeDictionary();
            InitializeDrawingInputControl(commandStatusExtended1);
        }

        private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            DataContext = this;
            if (CommandStatus == CommandEnums.CommandStatusExtended.Step2)
            {
                _ = txtYRadius.Focus();
            }
            else if (CommandStatus == CommandEnums.CommandStatusExtended.Step3)
            {
                _ = txtXRadius.Focus();
            }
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
                        Control? focusedElement = GetFocusedElement();
                        if (focusedElement != null && focusedElement.Equals(txtXRadius))
                        {
                            OnXRadiusLostFocus(txtXRadius);
                        }
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step1:
                case CommandEnums.CommandStatusExtended.Step4:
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

        public override bool CanCompleteOnKeyDown()
        {
            return XRadius.Status == CommandEnums.InputPropertyStatus.Locked || YRadius.Status == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            Method_1(bool_1: true);
            Method0(false);
            switch (commandStatus)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    SetControlsVisibility(true, txtYRadius);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY);
                    SetFocus(txtYRadius);
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    SetControlsVisibility(true, txtXRadius);
                    EnableDisableControls(false, txtCenterPointX, txtCenterPointY, txtYRadius);
                    SetFocus(txtXRadius);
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
