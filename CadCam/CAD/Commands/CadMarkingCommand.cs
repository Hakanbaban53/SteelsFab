using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal abstract class CadMarkingCommand(MarkingCommandArgs markingCommandArgs0) : MarkingCommand(markingCommandArgs0)
    {
        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            if (MarkingCommandArgs.CurrentOperationType == OperationType.Apply)
            {
                Apply();
            }
            else
            {
                Revert();
            }
        }

        protected abstract void Apply();

        protected abstract void Revert();

        protected void ShowNoMatch()
        {
            _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NOMATCH_SHAPES_FOUND_FOR_MARKING"), string.Empty,
                CommonEnums.MessageBoxButtons.Ok, CommonEnums.MessageBoxIcon.Information);
        }

        // The chosen circles that are smaller than the chosen size.
        protected List<CircleTool> SmallCircles(System.Func<IDrawObject, bool>? alsoRequire = null)
        {
            return [.. MarkingCommandArgs.ShapesToPerformMarking
                .Where(shape => shape.ObjectType == CommonEnums.EShape.Circle && (alsoRequire == null || alsoRequire(shape)))
                .Cast<CircleTool>()
                .Where(circle => IsSmallerThan(circle.CircleParam.Radius * 2.0, MarkingCommandArgs.SelectedMarkingValue))];
        }

        // Returns the marks to delete because they are drawn anew. Without overwrite, marked circles are dropped from the list instead.
        protected List<IDrawObject> ReplaceExistingMarks(List<CircleTool> circles, IReadOnlyList<IDrawObject> marks)
        {
            List<PointTool> points = [.. marks.Where(mark => mark.ObjectType == CommonEnums.EShape.Point).Cast<PointTool>()];
            List<LineTool> lines = [.. marks.Where(mark => mark.ObjectType == CommonEnums.EShape.Line).Cast<LineTool>()];
            List<IDrawObject> replaced = [];
            _ = circles.RemoveAll(circle =>
            {
                PointTool? point = points.FirstOrDefault(candidate => IsMatching(candidate.PointParam.Point, circle.CircleParam.CenterPoint));
                List<IDrawObject> found = point != null ? [point] : [.. GetCrossLinesOnCircle(circle, lines) ?? []];
                if (found.Count == 0)
                {
                    return false;
                }
                if (!MarkingCommandArgs.IsOverWrite)
                {
                    return true;
                }
                replaced.AddRange(found);
                _ = point != null ? points.Remove(point) : lines.RemoveAll(found.Contains) > 0;
                return false;
            });
            return replaced;
        }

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
