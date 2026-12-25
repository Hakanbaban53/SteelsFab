using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcDrawRadiusSlotInputControl : UcDrawingInputControlBase
    {
        private UnitPointProperty? centerPointProperty;

        public UnitPointProperty CenterPoint
        {
            get => centerPointProperty ?? throw new UnreachableException("CenterPoint has no value.");
            private set
            {
                centerPointProperty = value;
                OnPropertyChanged(nameof(CenterPoint));
            }
        }

        public UcDrawRadiusSlotInputControl() : this(CommandEnums.CommandStatusExtended.Step1)
        {
        }

        public UcDrawRadiusSlotInputControl(CommandEnums.CommandStatusExtended commandStatus)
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

        private void OnCenterPointXLostFocus(object sender, RoutedEventArgs e)
        {
            if (IsLostFocusEligible(txtCenterPointX))
            {
                CenterPoint.UpdatePointX();
            }
        }

        private void OnCenterPointYLostFocus(object sender, RoutedEventArgs e)
        {
            if (IsLostFocusEligible(txtCenterPointY))
            {
                CenterPoint.UpdatePointY();
            }
        }

        protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            ResetInputs();
            UpdateControl(commandStatus);
        }

        public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject, Avalonia.Input.Key key)
        {
            if (key != Avalonia.Input.Key.Enter || (commandStatus != CommandEnums.CommandStatusExtended.None && commandStatus != CommandEnums.CommandStatusExtended.Step1))
            {
                return;
            }
            Control? focusedElement = GetFocusedElement();
            if (focusedElement == null)
            {
                return;
            }
            if (focusedElement.Equals(txtCenterPointX))
            {
                MoveFocus(txtCenterPointX, txtCenterPointY, HasNewValue(txtCenterPointX, CenterPoint.Point.X));
                if (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
                {
                    MoveFocus(txtCenterPointY, null);
                    CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
            else if (focusedElement.Equals(txtCenterPointY))
            {
                MoveFocus(txtCenterPointY, null);
                if (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
                {
                    CenterPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
                }
            }
        }

        public override void OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended commandStatus)
        {
            ResetInputs();
            UpdateControl(commandStatus);
        }

        public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject? drawingObject)
        {
            if (commandStatus is CommandEnums.CommandStatusExtended.None or CommandEnums.CommandStatusExtended.Step1)
            {
                CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
                mousePoint = CenterPoint.Point;
            }
            SelectAllText(GetFocusedElement());
            return mousePoint;
        }

        public override bool CanStartOnKeyDown()
        {
            return CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked;
        }

        protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
        {
            EnableDisableControls(true, txtCenterPointX, txtCenterPointY);
        }

        private void ResetInputs()
        {
            if (centerPointProperty == null)
            {
                CenterPoint = new UnitPointProperty(txtCenterPointX, txtCenterPointY);
            }
            else
            {
                centerPointProperty.ResetStatus();
            }
        }
    }
}
