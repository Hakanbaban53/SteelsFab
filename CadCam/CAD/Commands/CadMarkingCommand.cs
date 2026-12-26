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

        protected List<CircleTool> GetDistinctCircles(IReadOnlyList<CircleTool> circles)
        {
            List<CircleTool> list = [];
            List<UnitPoint> unitPoints = [];
            using IEnumerator<CircleTool> enumerator = circles.OrderByDescending(circleTool => circleTool.CircleParam.Radius).GetEnumerator();
            while (enumerator.MoveNext())
            {
                CircleTool circle = enumerator.Current;
                bool func(UnitPoint unitPoint)
                {
                    return IsMatching(unitPoint, circle.CircleParam.CenterPoint);
                }

                if (!unitPoints.Any(func))
                {
                    list.Add(circle);
                    unitPoints.Add(circle.CircleParam.CenterPoint);
                }
            }
            return list;
        }

        protected static List<LineTool>? GetCrossLinesOnCircle(CircleTool circle, IReadOnlyList<LineTool> lines)
        {
            return lines.IsNullOrEmpty() ? null : [.. lines.Where((LineTool line) => IsLineBelongToCircle(line, circle))];
        }

        protected static bool IsLineBelongToCircle(LineTool line, CircleTool circle)
        {
            System.ArgumentNullException.ThrowIfNull(circle);
            double diameter = circle.CircleParam.Radius * 2.0;
            System.ArgumentNullException.ThrowIfNull(line);
            if (!IsMatching(line.LineParam.Length, diameter))
            {
                return false;
            }
            UnitPoint firstUnitPoint = LineHelper.LineMidpointWhole(line.LineParam.StartPoint, line.LineParam.EndPoint);
            return IsMatching(firstUnitPoint, circle.CircleParam.CenterPoint);
        }

        protected static bool IsSmallerThan(double length, double selectedMarkingValue)
        {
            return length.LessThanInPrecision(selectedMarkingValue, 2);
        }

        protected static bool IsMatching(double lineParamLength, double expectedLength)
        {
            return lineParamLength.EqualsInPrecision(expectedLength, 2.0);
        }

        protected static bool IsMatching(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return firstUnitPoint.IsConnected(secondUnitPoint, 0.001);
        }
    }
}
