using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal abstract class CadMarkingCommand(MarkingCommandArgs markingCommandArgs) : MarkingCommand(markingCommandArgs)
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
            ShapesByPlace<PointTool> points = new();
            foreach (PointTool point in marks.Where(mark => mark.ObjectType == CommonEnums.EShape.Point).Cast<PointTool>())
            {
                points.Add(point.PointParam.Point, point);
            }
            List<LineTool> lines = [.. marks.Where(mark => mark.ObjectType == CommonEnums.EShape.Line).Cast<LineTool>()];
            List<IDrawObject> replaced = [];
            _ = circles.RemoveAll(circle =>
            {
                PointTool? point = points.Find(circle.CircleParam.CenterPoint);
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
                if (point != null)
                {
                    points.Remove(point.PointParam.Point, point);
                }
                else
                {
                    _ = lines.RemoveAll(found.Contains);
                }
                return false;
            });
            return replaced;
        }

        // Of circles around the same center only the largest gets a mark.
        protected static List<CircleTool> GetDistinctCircles(IReadOnlyList<CircleTool> circles)
        {
            ShapesByPlace<CircleTool> distinct = new();
            List<CircleTool> list = [];
            foreach (CircleTool circle in circles.OrderByDescending(circle => circle.CircleParam.Radius))
            {
                if (distinct.Find(circle.CircleParam.CenterPoint) == null)
                {
                    distinct.Add(circle.CircleParam.CenterPoint, circle);
                    list.Add(circle);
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

        /// <summary>Finds the shape at a place without comparing it with all others. Cells are wider than the distance that still matches.</summary>
        private sealed class ShapesByPlace<T> where T : class
        {
            private const double CellSize = 0.01;
            private readonly Dictionary<(long Column, long Row), List<(UnitPoint Place, T Shape)>> cells = [];

            public void Add(UnitPoint place, T shape)
            {
                (long, long) cell = CellOf(place);
                if (!cells.TryGetValue(cell, out List<(UnitPoint, T)>? entries))
                {
                    cells[cell] = entries = [];
                }
                entries.Add((place, shape));
            }

            public void Remove(UnitPoint place, T shape)
            {
                _ = cells[CellOf(place)].RemoveAll(entry => entry.Shape == shape);
            }

            public T? Find(UnitPoint place)
            {
                (long column, long row) = CellOf(place);
                for (long x = column - 1; x <= column + 1; x++)
                {
                    for (long y = row - 1; y <= row + 1; y++)
                    {
                        if (cells.TryGetValue((x, y), out List<(UnitPoint Place, T Shape)>? entries)
                            && entries.Find(entry => IsMatching(entry.Place, place)).Shape is { } shape)
                        {
                            return shape;
                        }
                    }
                }
                return null;
            }

            private static (long Column, long Row) CellOf(UnitPoint place)
            {
                return ((long)System.Math.Floor(place.XWhole / CellSize), (long)System.Math.Floor(place.YWhole / CellSize));
            }
        }
    }
}
