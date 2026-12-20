using Avalonia.Controls;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base
{
    public class UcArcInputControlBase : UcDrawingInputControlBase
    {
        private UnitPointProperty unitPointProperty_0;

        private DoubleProperty doubleProperty_0;

        private DoubleProperty doubleProperty_1;

        private DoubleProperty doubleProperty_2;

        public UnitPointProperty CenterPoint
        {
            get
            {
                return unitPointProperty_0;
            }
            protected set
            {
                unitPointProperty_0 = value;
                OnPropertyChanged("CenterPoint");
            }
        }

        public DoubleProperty Radius
        {
            get
            {
                return doubleProperty_0;
            }
            protected set
            {
                doubleProperty_0 = value;
                OnPropertyChanged("Radius");
            }
        }

        public DoubleProperty StartAngle
        {
            get
            {
                return doubleProperty_1;
            }
            protected set
            {
                doubleProperty_1 = value;
                OnPropertyChanged("StartAngle");
            }
        }

        public DoubleProperty EndAngle
        {
            get
            {
                return doubleProperty_2;
            }
            protected set
            {
                doubleProperty_2 = value;
                OnPropertyChanged("EndAngle");
            }
        }

        protected virtual bool CanMoveFocusFromCenterPointX(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.X.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual bool CanMoveFocusFromCenterPointY(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.Y.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual bool CanMoveFocusFromRadius(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((Radius.Status == CommandEnums.InputPropertyStatus.Unlocked || Radius.Status == CommandEnums.InputPropertyStatus.Locked) && !Radius.Value.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual bool CanMoveFocusFromStartAngle(TextBox textBox_0)
        {
            if (!IsLostFocusEligible(textBox_0))
            {
                return false;
            }
            if ((StartAngle.Status == CommandEnums.InputPropertyStatus.Unlocked || StartAngle.Status == CommandEnums.InputPropertyStatus.Locked) && !StartAngle.Value.EqualsInPrecision4(textBox_0.Text.ConvertToDoubleSafe()))
            {
                return true;
            }
            return false;
        }

        protected virtual void OnCenterPointXLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                CenterPoint.UpdatePointX();
            }
        }

        protected virtual void OnCenterPointYLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                CenterPoint.UpdatePointY();
            }
        }

        protected virtual void OnRadiusLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                Radius.UpdateValue();
            }
        }

        protected virtual void OnStartAngleLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                StartAngle.UpdateValue();
            }
        }

        protected virtual void OnEndAngleLostFocus(TextBox textBox_0)
        {
            if (IsLostFocusEligible(textBox_0))
            {
                EndAngle.UpdateValue();
            }
        }

        protected UnitPoint GetStartPoint()
        {
            return HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(StartAngle.Value), Radius.Value, bool_0: false);
        }

        protected UnitPoint GetEndPoint()
        {
            return HitUtil.LineEndpointFloating(CenterPoint.Point, ConversionHelper.DegressToRadians(EndAngle.Value), Radius.Value, bool_0: false);
        }
    }
}
