using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class LightLineParameter : IShapeParameter
    {
        [ProtoMember(1)]
        public double X1;

        [ProtoMember(2)]
        public double Y1;

        [ProtoMember(3)]
        public double X2;

        [ProtoMember(4)]
        public double Y2;

        public override UnitPoint[] Points
        {
            get
            {
                return new UnitPoint[2]
                {
                    new(X1, Y1),
                    new(X2, Y2)
                };
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        public LightLineParameter(UnitPoint p1, UnitPoint p2)
            : this(p1.XWhole, p1.YWhole, p2.XWhole, p2.YWhole)
        {
        }

        public LightLineParameter(double x1, double y1, double x2, double y2)
        {
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
        }

        public LightLineParameter(LineParameter p1)
            : this(p1.StartPoint, p1.EndPoint)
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

        public override void SetPoint(int pointtochange, UnitPoint point)
        {
            throw new NotImplementedException();
        }

        public static IEnumerable<LightLineParameter> GetLines(IList<UnitPoint> unitPoints)
        {
            List<LightLineParameter> list = new();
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
            return new LightLineParameter(line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole);
        }

        public static LightLineParameter NewLine(LightLineParameter line)
        {
            return new LightLineParameter(line.X1, line.Y1, line.X2, line.Y2);
        }

        public UnitPoint GetLowerPoint()
        {
            if (!(Y1 < Y2))
            {
                return new UnitPoint(X2, Y2);
            }
            return new UnitPoint(X1, Y1);
        }

        public UnitPoint GetUpperPoint()
        {
            if (!(Y1 > Y2))
            {
                return new UnitPoint(X2, Y2);
            }
            return new UnitPoint(X1, Y1);
        }
    }
}
