using System;
using System.ComponentModel;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class LineExtendedParameter : IShapeParameter
    {
        protected UnitPoint mStartPoint;

        protected UnitPoint mEndPoint;

        [Description("Start Point of Line")]
        [Category("Points")]
        [DisplayName("Start Point")]
        public UnitPoint StartPoint
        {
            get => mStartPoint; set => mStartPoint = value;
        }

        [Description("End Point of Line")]
        [Category("Points")]
        [DisplayName("End Point")]
        public UnitPoint EndPoint
        {
            get => mEndPoint; set => mEndPoint = value;
        }

        [Browsable(false)]
        public override UnitPoint[] Points
        {
            get => [StartPoint, EndPoint];
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                StartPoint = value[0];
                EndPoint = value[1];
            }
        }

        public LineExtendedParameter(UnitPoint P1, UnitPoint P2)
        {
            StartPoint = P1;
            EndPoint = P2;
        }

        public LineExtendedParameter(LineExtendedParameter P1)
            : this((P1 ?? throw new System.ArgumentNullException(nameof(P1))).StartPoint, P1.EndPoint)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            StartPoint += offset;
            EndPoint += offset;
        }

        public override IShapeParameter CloneParameter()
        {
            return new LineExtendedParameter(this);
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            switch (pointToChange)
            {
                case 0:
                    StartPoint = new UnitPoint(point.X, point.Y);
                    break;
                case 1:
                    EndPoint = new UnitPoint(point.X, point.Y);
                    break;
                default:
                    EndPoint = new UnitPoint(point.X, point.Y);
                    break;
            }
        }

        public override void ChangeParameterOrder()
        {
            (EndPoint, StartPoint) = (StartPoint, EndPoint);
        }
    }
}
