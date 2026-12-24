using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class LightLineParameter(double x1, double y1, double x2, double y2) : IShapeParameter
    {
        [ProtoMember(1)]
        public double X1 = x1;

        [ProtoMember(2)]
        public double Y1 = y1;

        [ProtoMember(3)]
        public double X2 = x2;

        [ProtoMember(4)]
        public double Y2 = y2;

        public override UnitPoint[] Points
        {
            get => [
                  new(X1, Y1),
                    new(X2, Y2)
              ]; set => throw new NotImplementedException();
        }

        public LightLineParameter(UnitPoint p1, UnitPoint p2)
            : this(p1.XWhole, p1.YWhole, p2.XWhole, p2.YWhole)
        {
        }

        public LightLineParameter(LineParameter? p1)
            : this((p1 ?? throw new ArgumentNullException(nameof(p1))).StartPoint, p1.EndPoint)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            X1 += offset.XWhole;
            Y1 += offset.YWhole;
            X2 += offset.XWhole;
            Y2 += offset.YWhole;
        }

        public override IShapeParameter CloneParameter()
        {
            return NewLine(this);
        }

        public override void ChangeParameterOrder()
        {
            throw new NotImplementedException();
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            throw new NotImplementedException();
        }

        public static IEnumerable<LightLineParameter> GetLines(IList<UnitPoint> unitPoints)
        {
            List<LightLineParameter> list = [];
            ArgumentNullException.ThrowIfNull(unitPoints);
            if (unitPoints.Count < 2)
            {
                return list;
            }
            for (int i = 1; i < unitPoints.Count; i++)
            {
                list.Add(new LightLineParameter(unitPoints[i - 1], unitPoints[i]));
            }
            return list;
        }

        public static LightLineParameter NewLine(LineParameter line)
        {
            ArgumentNullException.ThrowIfNull(line);
            return new LightLineParameter(line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole);
        }

        public static LightLineParameter NewLine(LightLineParameter line)
        {
            ArgumentNullException.ThrowIfNull(line);
            return new LightLineParameter(line.X1, line.Y1, line.X2, line.Y2);
        }

        public UnitPoint GetLowerPoint()
        {
            return !(Y1 < Y2) ? new UnitPoint(X2, Y2) : new UnitPoint(X1, Y1);
        }

        public UnitPoint GetUpperPoint()
        {
            return !(Y1 > Y2) ? new UnitPoint(X2, Y2) : new UnitPoint(X1, Y1);
        }
    }
}
