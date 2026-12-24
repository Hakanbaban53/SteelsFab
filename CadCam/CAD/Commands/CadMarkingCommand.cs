using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal abstract class CadMarkingCommand(MarkingCommandArgs markingCommandArgs0) : MarkingCommand(markingCommandArgs0)
    {
        protected List<CircleTool> GetDistinctCircles(IReadOnlyList<CircleTool> list0)
        {
            List<CircleTool> list = [];
            List<UnitPoint> list2 = [];
            using IEnumerator<CircleTool> enumerator = list0.OrderByDescending(circleTool_0 => circleTool_0.CircleParam.Radius).GetEnumerator();
            while (enumerator.MoveNext())
            {
                CircleTool circle = enumerator.Current;
                bool func(UnitPoint unitPoint_0)
                {
                    return IsMatching(unitPoint_0, circle.CircleParam.CenterPoint);
                }

                if (!list2.Any(func))
                {
                    list.Add(circle);
                    list2.Add(circle.CircleParam.CenterPoint);
                }
            }
            return list;
        }

        protected static List<LineTool>? GetCrossLinesOnCircle(CircleTool circleTool0, IReadOnlyList<LineTool> list0)
        {
            return list0.IsNullOrEmpty() ? null : [.. list0.Where((LineTool lineTool_0) => IsLineBelongToCircle(lineTool_0, circleTool0))];
        }

        protected static bool IsLineBelongToCircle(LineTool lineTool1, CircleTool circleTool0)
        {
            System.ArgumentNullException.ThrowIfNull(circleTool0);
            double double_ = circleTool0.CircleParam.Radius * 2.0;
            System.ArgumentNullException.ThrowIfNull(lineTool1);
            if (!IsMatching(lineTool1.LineParam.Length, double_))
            {
                return false;
            }
            UnitPoint unitPoint_ = LineHelper.LineMidpointWhole(lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint);
            return IsMatching(unitPoint_, circleTool0.CircleParam.CenterPoint);
        }

        protected static bool IsSmallerThan(double double0, double double1)
        {
            return double0.LessThanInPrecision(double1, 2);
        }

        protected static bool IsMatching(double double0, double double1)
        {
            return double0.EqualsInPrecision(double1, 2.0);
        }

        protected static bool IsMatching(UnitPoint unitPoint1, UnitPoint unitPoint2)
        {
            return unitPoint1.IsConnected(unitPoint2, 0.001);
        }
    }
}
