using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class CuttingOrderHelper
    {
        public static List<CloseShapeTool> GetInnerCloseShapesInCuttingOrder(IEnumerable<CloseShapeTool> items, Configuration configuration)
        {
            _ = new List<CAMShapeTool>();
            ArgumentNullException.ThrowIfNull(items);
            foreach (CloseShapeTool item in items)
            {
                item.Children.Clear();
            }
            ArgumentNullException.ThrowIfNull(configuration);
            return SortContoursByStrategy(configuration.InnerCuttingStrategy, configuration.InnerXAxisDirection, configuration.InnerYAxisDirection, items);
        }

        public static List<CloseShapeTool> OrderShapesAccordingToNearestNeighborAlgorithm(CommonEnums.AxisDirection axisDirection, CommonEnums.AxisDirection otherAxisDirection, IReadOnlyList<CloseShapeTool> closeShapes)
        {
            return SortContoursByShortestPath(axisDirection, otherAxisDirection, closeShapes);
        }

        internal static List<CAMShapeTool>? BuildPartNesting(List<CAMShapeTool> camShapes)
        {
            if (camShapes.Count != 0)
            {
                List<CAMShapeTool> list = [];
                List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(camShapeTool => camShapeTool.HasHoles)];
                for (int num = 0; num < otherCamShapes.Count; num++)
                {
                    CAMShapeTool cAMShapeTool = otherCamShapes[num];
                    if (cAMShapeTool == null)
                    {
                        continue;
                    }
                    List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                    if (closedShapeInnerObjects != null && closedShapeInnerObjects.Count != 0)
                    {
                        for (int index = 0; index < closedShapeInnerObjects.Count; index++)
                        {
                            closedShapeInnerObjects[index]?.Children.Clear();
                        }
                    }
                }
                for (int shapeIndex = 0; shapeIndex < camShapes.Count; shapeIndex++)
                {
                    CAMShapeTool camShape = camShapes[shapeIndex];
                    if (camShape == null)
                    {
                        continue;
                    }
                    CloseShapeTool? closeShape = null;
                    foreach (CloseShapeTool item in otherCamShapes.SelectMany(camShapeTool => from closeShapeTool in camShapeTool.CAMShapeParam.ClosedShapeInnerObjects
                                                                                              where closeShapeTool.BoundingBox.ContainsIn4Precision(camShape.BoundingBox)
                                                                                              where closeShape == null || closeShape.BoundingBox.ContainsIn4Precision(closeShapeTool.BoundingBox)
                                                                                              select closeShapeTool))
                    {
                        closeShape = item;
                    }
                    if (closeShape != null)
                    {
                        closeShape.Children.Add(camShape);
                    }
                    else
                    {
                        list.Add(camShape);
                    }
                }
                return list;
            }
            return null;
        }

        public static List<CAMShapeTool> GetShapesInCuttingOrder(IEnumerable<CAMShapeTool>? items)
        {
            IReadOnlyList<CAMShapeTool> shapes = items as IReadOnlyList<CAMShapeTool> ?? [.. items ?? []];
            if (shapes.Count > 0)
            {
                Configuration configuration = Configuration.GetConfiguration();
                List<CAMShapeTool> list = [];
                foreach (CAMShapeTool item in shapes.Where(shape => shape.HasHoles))
                {
                    foreach (CloseShapeTool closedShapeInnerObject in item.CAMShapeParam.ClosedShapeInnerObjects)
                    {
                        closedShapeInnerObject.Children.Clear();
                    }
                    list.Add(item);
                }
                List<CAMShapeTool> camShapes = [];
                foreach (CAMShapeTool shape in shapes)
                {
                    CloseShapeTool? closeShape = null;
                    foreach (CloseShapeTool otherCloseShape in list.SelectMany(camShape => from closeShapeTool in camShape.CAMShapeParam.ClosedShapeInnerObjects
                                                                                           where closeShapeTool.BoundingBox.ContainsIn4Precision(shape.BoundingBox)
                                                                                           where closeShape == null || closeShape.BoundingBox.ContainsIn4Precision(closeShapeTool.BoundingBox)
                                                                                           select closeShapeTool))
                    {
                        closeShape = otherCloseShape;
                    }
                    if (closeShape != null)
                    {
                        closeShape.Children.Add(shape);
                    }
                    else
                    {
                        camShapes.Add(shape);
                    }
                }
                camShapes = SetShapesInOrder(camShapes, configuration);
                List<CAMShapeTool> otherCamShapes = [];
                GetShapes(camShapes, ref otherCamShapes);
                return otherCamShapes;
            }
            return [];
        }

        public static List<CAMShapeTool> SetShapesInOrder(IEnumerable<CAMShapeTool> items, Configuration configuration)
        {
            if (!items.Any())
            {
                return [.. items];
            }

            ArgumentNullException.ThrowIfNull(configuration);
            List<CAMShapeTool> list = configuration.CuttingStrategy switch
            {
                CommonEnums.CuttingStrategy.Strategy1 => SortByColumns(items, part => part.BoundingBox, configuration.XAxisDirection, configuration.YAxisDirection),
                CommonEnums.CuttingStrategy.Strategy2 => SortByColumnsZigZag(items, part => part.BoundingBox, configuration.XAxisDirection, configuration.YAxisDirection),
                CommonEnums.CuttingStrategy.Strategy3 => SortByRows(items, part => part.BoundingBox, configuration.XAxisDirection, configuration.YAxisDirection),
                CommonEnums.CuttingStrategy.Strategy4 => SortByRowsZigZag(items, part => part.BoundingBox, configuration.XAxisDirection, configuration.YAxisDirection),
                CommonEnums.CuttingStrategy.Strategy5 => [.. items],
                _ => [.. items],
            };
            foreach (CAMShapeTool item in list.Where(camShape => camShape.CAMShapeParam.ClosedShapeInnerObjects.Count > 0))
            {
                List<CloseShapeTool> closeShapes = SortContoursByStrategy(configuration.InnerCuttingStrategy, configuration.InnerXAxisDirection, configuration.InnerYAxisDirection, item.CAMShapeParam.ClosedShapeInnerObjects);
                item.CAMShapeParam.ClosedShapeInnerObjects.Clear();
                item.CAMShapeParam.ClosedShapeInnerObjects.AddRange(closeShapes);
                foreach (CloseShapeTool closeShape in closeShapes.Where(contour => contour.Children.Count > 0))
                {
                    List<CAMShapeTool> collection = SetShapesInOrder(closeShape.Children, configuration);
                    closeShape.Children.Clear();
                    closeShape.Children.AddRange(collection);
                }
                List<CloseShapeTool> otherCollection = SortContoursByStrategy(CommonEnums.CuttingStrategy.Strategy5, configuration.InnerXAxisDirection, configuration.InnerYAxisDirection, item.CAMShapeParam.MarkingShapes);
                item.CAMShapeParam.MarkingShapes.Clear();
                item.CAMShapeParam.MarkingShapes.AddRange(otherCollection);
                List<CloseShapeTool> secondCollection = SortContoursByStrategy(CommonEnums.CuttingStrategy.Strategy5, configuration.InnerXAxisDirection, configuration.InnerYAxisDirection, item.CAMShapeParam.OpenShapes);
                item.CAMShapeParam.OpenShapes.Clear();
                item.CAMShapeParam.OpenShapes.AddRange(secondCollection);
            }
            return list;
        }

        internal static List<CAMShapeTool> OrderCamShapesByStrategy(CommonEnums.CuttingStrategy cuttingStrategy, CommonEnums.AxisDirection firstAxisDirection, CommonEnums.AxisDirection secondAxisDirection, List<CAMShapeTool> camShapes)
        {
            if (camShapes.Count >= 2)
            {
                List<CAMShapeTool> result = camShapes;
                switch (cuttingStrategy)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        result = SortByColumns(camShapes, part => part.BoundingBox, firstAxisDirection, secondAxisDirection);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        result = SortByColumnsZigZag(camShapes, part => part.BoundingBox, firstAxisDirection, secondAxisDirection);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        result = SortByRows(camShapes, part => part.BoundingBox, firstAxisDirection, secondAxisDirection);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        result = SortByRowsZigZag(camShapes, part => part.BoundingBox, firstAxisDirection, secondAxisDirection);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy5:
                    default:
                        break;
                }
                return result;
            }
            return camShapes;
        }

        internal static List<CAMShapeTool> OrderInnerCamShapesByStrategy(CommonEnums.CuttingStrategy cuttingStrategy, CommonEnums.AxisDirection firstAxisDirection, CommonEnums.AxisDirection secondAxisDirection, List<CAMShapeTool> camShapes)
        {
            if (camShapes.Count >= 2)
            {
                List<CAMShapeTool> result = camShapes;
                switch (cuttingStrategy)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        result = SortByColumns(camShapes, part => part.BoundingBox, firstAxisDirection, secondAxisDirection);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        result = SortByColumnsZigZag(camShapes, part => part.BoundingBox, firstAxisDirection, secondAxisDirection);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        result = SortByRows(camShapes, part => part.BoundingBox, firstAxisDirection, secondAxisDirection);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        result = SortByRowsZigZag(camShapes, part => part.BoundingBox, firstAxisDirection, secondAxisDirection);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy5:
                        result = SortByNearestNeighbour(firstAxisDirection, secondAxisDirection, camShapes);
                        break;
                    default:
                        break;
                }
                return result;
            }
            return camShapes;
        }

        internal static List<CloseShapeTool> OrderCloseShapesByStrategy(CommonEnums.CuttingStrategy cuttingStrategy, CommonEnums.AxisDirection firstAxisDirection, CommonEnums.AxisDirection secondAxisDirection, List<CloseShapeTool> closeShapes)
        {
            if (closeShapes.Count >= 2)
            {
                List<CloseShapeTool> result = closeShapes;
                switch (cuttingStrategy)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        result = SortByColumns(closeShapes, contour => contour.BoundingBox, firstAxisDirection, secondAxisDirection);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        result = SetCloseShapesAsStrategy2(firstAxisDirection, secondAxisDirection, closeShapes);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        result = SortByRows(closeShapes, contour => contour.BoundingBox, firstAxisDirection, secondAxisDirection);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        result = SetCloseShapesAsStrategy4(firstAxisDirection, secondAxisDirection, closeShapes);
                        break;
                    case CommonEnums.CuttingStrategy.Strategy5:
                        result = SortContoursByShortestPath(firstAxisDirection, secondAxisDirection, closeShapes);
                        break;
                    default:
                        break;
                }
                return result;
            }
            return closeShapes;
        }

        /// <summary>
        /// Shortens the rapids of a zigzag order without giving up its sweep. A part moves elsewhere in the order only
        /// when that shortens the path, never past a part lying wholly behind or ahead of it, and the first part stays.
        /// The other strategies keep their order: a plain one cuts every column or row the same way on purpose.
        /// </summary>
        internal static List<CAMShapeTool> ShortenZigZagRapids(List<CAMShapeTool> camShapes, Configuration configuration)
        {
            bool right = configuration.XAxisDirection == CommonEnums.AxisDirection.Positive;
            bool up = configuration.YAxisDirection == CommonEnums.AxisDirection.Positive;
            Func<RectangleF, RectangleF, bool>? isBehind = configuration.CuttingStrategy switch
            {
                CommonEnums.CuttingStrategy.Strategy2 => right
                    ? (part, other) => part.Right.Round() <= other.Left.Round()
                    : (part, other) => part.Left.Round() >= other.Right.Round(),
                // Top is the smaller Y of a box.
                CommonEnums.CuttingStrategy.Strategy4 => up
                    ? (part, other) => part.Bottom.Round() <= other.Top.Round()
                    : (part, other) => part.Top.Round() >= other.Bottom.Round(),
                CommonEnums.CuttingStrategy.Strategy1 or CommonEnums.CuttingStrategy.Strategy3 or CommonEnums.CuttingStrategy.Strategy5 => null,
                _ => null,
            };
            if (isBehind == null)
            {
                return camShapes;
            }

            List<CAMShapeTool> ordered = [.. camShapes];
            double Rapid(int from, CAMShapeTool to)
            {
                return PointHelper.Distance(ordered[from].CenterOfGravityPoint, to.CenterOfGravityPoint);
            }
            // The path added by cutting the part right after the one at this index.
            double Detour(int index, CAMShapeTool part)
            {
                return index + 1 < ordered.Count
                    ? Rapid(index, part) + Rapid(index + 1, part) - Rapid(index, ordered[index + 1])
                    : Rapid(index, part);
            }

            bool improved = true;
            while (improved)
            {
                improved = false;
                for (int i = 1; i < ordered.Count; i++)
                {
                    CAMShapeTool part = ordered[i];
                    double saved = Rapid(i - 1, part);
                    if (i + 1 < ordered.Count)
                    {
                        saved += Rapid(i + 1, part) - Rapid(i - 1, ordered[i + 1]);
                    }
                    int target = i;
                    double cost = saved - 0.001;
                    // Later places: right after ordered[j], as long as the part need not come before it.
                    for (int j = i + 1; j < ordered.Count && !isBehind(part.BoundingBox, ordered[j].BoundingBox); j++)
                    {
                        if (Detour(j, part) < cost)
                        {
                            (target, cost) = (j, Detour(j, part));
                        }
                    }
                    // Earlier places: right before ordered[j], as long as that one need not come first.
                    for (int j = i - 1; j > 0 && !isBehind(ordered[j].BoundingBox, part.BoundingBox); j--)
                    {
                        if (Detour(j - 1, part) < cost)
                        {
                            (target, cost) = (j, Detour(j - 1, part));
                        }
                    }
                    if (target != i)
                    {
                        ordered.RemoveAt(i);
                        ordered.Insert(target, part);
                        improved = true;
                    }
                }
            }
            return ordered;
        }

        /// <summary>Plain order: column by column (left to right for a positive X axis), each along the Y axis.</summary>
        private static List<T> SortByColumns<T>(IEnumerable<T> shapes, Func<T, RectangleF> box, CommonEnums.AxisDirection xDirection, CommonEnums.AxisDirection yDirection)
        {
            double Left(T shape)
            {
                return box(shape).Left.Round();
            }
            double Right(T shape)
            {
                return box(shape).Right.Round();
            }
            double Top(T shape)
            {
                return box(shape).Top.Round();
            }
            double Bottom(T shape)
            {
                return box(shape).Bottom.Round();
            }
            return (xDirection == CommonEnums.AxisDirection.Positive, yDirection == CommonEnums.AxisDirection.Positive) switch
            {
                (true, true) => [.. shapes.OrderBy(Left).ThenBy(Top).ThenBy(Right).ThenBy(Bottom)],
                (true, false) => [.. shapes.OrderBy(Left).ThenByDescending(Bottom).ThenBy(Right).ThenBy(Top)],
                // Contours that share their right and top edges keep the order they came in.
                (false, true) when shapes is IEnumerable<CloseShapeTool> => [.. shapes.OrderByDescending(Right).ThenBy(Top)],
                (false, true) => [.. shapes.OrderByDescending(Right).ThenBy(Top).ThenByDescending(Left).ThenBy(Bottom)],
                _ => [.. shapes.OrderByDescending(Right).ThenByDescending(Bottom)]
            };
        }

        /// <summary>Plain order: row by row (following the Y axis), each along the X axis.</summary>
        private static List<T> SortByRows<T>(IEnumerable<T> shapes, Func<T, RectangleF> box, CommonEnums.AxisDirection xDirection, CommonEnums.AxisDirection yDirection)
        {
            double Left(T shape)
            {
                return box(shape).Left.Round();
            }
            double Right(T shape)
            {
                return box(shape).Right.Round();
            }
            double Top(T shape)
            {
                return box(shape).Top.Round();
            }
            double Bottom(T shape)
            {
                return box(shape).Bottom.Round();
            }
            return (xDirection == CommonEnums.AxisDirection.Positive, yDirection == CommonEnums.AxisDirection.Positive) switch
            {
                (true, true) => [.. shapes.OrderBy(Top).ThenBy(Left).ThenBy(Right).ThenBy(Bottom)],
                (true, false) => [.. shapes.OrderByDescending(Bottom).ThenBy(Left).ThenBy(Right).ThenBy(Top)],
                (false, true) => [.. shapes.OrderBy(Top).ThenByDescending(Right).ThenBy(Left).ThenBy(Bottom)],
                _ => [.. shapes.OrderByDescending(Bottom).ThenByDescending(Right).ThenBy(Left).ThenBy(Top)]
            };
        }

        /// <summary>
        /// Zigzag by columns: walks a column along the Y axis, comes back on the next one, and so on.
        /// </summary>
        private static List<T> SortByColumnsZigZag<T>(IEnumerable<T> shapes, Func<T, RectangleF> box, CommonEnums.AxisDirection xDirection, CommonEnums.AxisDirection yDirection)
        {
            bool right = xDirection == CommonEnums.AxisDirection.Positive;
            bool up = yDirection == CommonEnums.AxisDirection.Positive;
            double Column(T shape)
            {
                return right ? box(shape).Left.Round() : -box(shape).Right.Round();
            }
            double Y(T shape)
            {
                return up ? box(shape).Top.Round() : -box(shape).Bottom.Round();
            }
            double ReturnY(T shape)
            {
                return up ? -box(shape).Bottom.Round() : box(shape).Top.Round();
            }
            return SortZigZag(shapes,
                remaining => remaining.OrderBy(Column).ThenBy(Y),
                (next, last) => up ? !(box(next).Y < box(last).Y) : !(box(next).Y > box(last).Y),
                remaining => remaining.OrderBy(Column).ThenBy(ReturnY),
                (next, last) => up ? box(next).Bottom <= box(last).Bottom : !(box(next).Bottom < box(last).Bottom),
                restartEveryTime: up);
        }

        /// <summary>
        /// Zigzag by rows: walks a row along the X axis, comes back on the next one, and so on.
        /// </summary>
        private static List<T> SortByRowsZigZag<T>(IEnumerable<T> shapes, Func<T, RectangleF> box, CommonEnums.AxisDirection xDirection, CommonEnums.AxisDirection yDirection)
        {
            bool right = xDirection == CommonEnums.AxisDirection.Positive;
            bool up = yDirection == CommonEnums.AxisDirection.Positive;
            double Row(T shape)
            {
                return up ? box(shape).Top.Round() : -box(shape).Bottom.Round();
            }
            double X(T shape)
            {
                return right ? box(shape).Left.Round() : -box(shape).Right.Round();
            }
            double ReturnX(T shape)
            {
                return right ? -box(shape).Right.Round() : box(shape).Left.Round();
            }
            return SortZigZag(shapes,
                remaining => remaining.OrderBy(Row).ThenBy(X),
                (next, last) => right ? !(box(next).X < box(last).X) : !(box(next).Right > box(last).Right),
                remaining => remaining.OrderBy(Row).ThenBy(ReturnX),
                (next, last) => right ? box(next).Right <= box(last).Right : !(box(next).X < box(last).X),
                restartEveryTime: up);
        }

        /// <summary>
        /// Takes shapes in a forward pass while they keep advancing, then in a return pass, until none are left.
        /// With restartEveryTime every later forward pass also starts by taking the first shape of its order.
        /// </summary>
        private static List<T> SortZigZag<T>(IEnumerable<T> shapes,
            Func<IEnumerable<T>, IEnumerable<T>> forwardOrder, Func<T, T, bool> continuesForward,
            Func<IEnumerable<T>, IEnumerable<T>> returnOrder, Func<T, T, bool> continuesBack,
            bool restartEveryTime)
        {
            List<T> sorted = [];
            List<T> remaining = [.. shapes];
            void TakeFirst()
            {
                sorted.Add(remaining[0]);
                remaining.RemoveAt(0);
            }
            while (remaining.Count > 0)
            {
                remaining = [.. forwardOrder(remaining)];
                if (sorted.Count == 0 || restartEveryTime)
                {
                    TakeFirst();
                }
                while (remaining.Count > 0 && continuesForward(remaining[0], sorted[^1]))
                {
                    TakeFirst();
                }
                if (remaining.Count == 0)
                {
                    break;
                }
                remaining = [.. returnOrder(remaining)];
                TakeFirst();
                while (remaining.Count > 0 && continuesBack(remaining[0], sorted[^1]))
                {
                    TakeFirst();
                }
            }
            return sorted;
        }

        private static List<CAMShapeTool> SortByNearestNeighbour(CommonEnums.AxisDirection firstAxisDirection, CommonEnums.AxisDirection secondAxisDirection, IEnumerable<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> source = [.. camShapes];
            IOrderedEnumerable<CAMShapeTool> rows = secondAxisDirection != CommonEnums.AxisDirection.Positive
                ? source.OrderByDescending(shape => shape.BoundingBox.Bottom.Round())
                : source.OrderBy(shape => shape.BoundingBox.Top.Round());
            source = [.. firstAxisDirection != CommonEnums.AxisDirection.Positive
                ? rows.ThenByDescending(shape => shape.BoundingBox.Right.Round())
                : rows.ThenBy(shape => shape.BoundingBox.Left.Round())];
            if (source.Count <= 2)
            {
                return source;
            }
            List<CAMShapeTool> list = [];
            CAMShapeTool? cAMShapeTool = null;
            double num = 0.0;
            int nearestIndex = 0;
            CAMShapeTool camShapeTool = source[0];
            list.Add(camShapeTool);
            source.RemoveAt(0);
            while (source.Count > 0)
            {
                for (; nearestIndex < source.Count; nearestIndex++)
                {
                    CAMShapeTool otherCamShapeTool = source[nearestIndex];
                    double distance = PointHelper.Distance(camShapeTool.CenterOfGravityPoint, otherCamShapeTool.CenterOfGravityPoint);
                    if (num == 0.0 || num > distance)
                    {
                        num = distance;
                        cAMShapeTool = otherCamShapeTool;
                    }
                }
                if (cAMShapeTool == null)
                {
                    throw new UnreachableException("The nearest shape was not found.");
                }
                _ = source.Remove(cAMShapeTool);
                list.Add(cAMShapeTool);
                camShapeTool = cAMShapeTool;
                num = 0.0;
                nearestIndex = 0;
                if (source.Count == 0)
                {
                    break;
                }
            }
            return list;
        }

        private static List<CloseShapeTool> SortContoursByStrategy(CommonEnums.CuttingStrategy cuttingStrategy, CommonEnums.AxisDirection firstAxisDirection, CommonEnums.AxisDirection secondAxisDirection, IEnumerable<CloseShapeTool> closeShapes)
        {
            return cuttingStrategy switch
            {
                CommonEnums.CuttingStrategy.Strategy1 => SortByColumns(closeShapes, contour => contour.BoundingBox, firstAxisDirection, secondAxisDirection),
                CommonEnums.CuttingStrategy.Strategy2 => SetCloseShapesAsStrategy2(firstAxisDirection, secondAxisDirection, closeShapes),
                CommonEnums.CuttingStrategy.Strategy3 => SortByRows(closeShapes, contour => contour.BoundingBox, firstAxisDirection, secondAxisDirection),
                CommonEnums.CuttingStrategy.Strategy4 => SetCloseShapesAsStrategy4(firstAxisDirection, secondAxisDirection, closeShapes),
                CommonEnums.CuttingStrategy.Strategy5 => SortContoursByShortestPath(firstAxisDirection, secondAxisDirection, closeShapes),
                _ => SortByColumns(closeShapes, contour => contour.BoundingBox, firstAxisDirection, secondAxisDirection),
            };
        }

        public static List<CloseShapeTool> SetCloseShapesAsStrategy2(CommonEnums.AxisDirection axisDirection, CommonEnums.AxisDirection otherAxisDirection, IEnumerable<CloseShapeTool> items)
        {
            bool fromLeft = axisDirection == CommonEnums.AxisDirection.Positive;
            bool topFirst = otherAxisDirection == CommonEnums.AxisDirection.Positive;
            Func<CloseShapeTool, double> column = fromLeft ? shape => shape.BoundingBox.Left.Round() : shape => -shape.BoundingBox.Right.Round();
            static double ascending(CloseShapeTool shape)
            {
                return shape.BoundingBox.Top.Round();
            }
            static double descending(CloseShapeTool shape)
            {
                return -shape.BoundingBox.Bottom.Round();
            }
            static bool turnsUp(CloseShapeTool next, CloseShapeTool last)
            {
                return next.BoundingBox.Y < last.BoundingBox.Y;
            }
            static bool turnsDown(CloseShapeTool next, CloseShapeTool last)
            {
                return next.BoundingBox.Y > last.BoundingBox.Y;
            }
            static bool leavesTop(CloseShapeTool next, CloseShapeTool last)
            {
                return next.BoundingBox.Bottom > last.BoundingBox.Bottom;
            }
            static bool leavesBottom(CloseShapeTool next, CloseShapeTool last)
            {
                return next.BoundingBox.Bottom < last.BoundingBox.Bottom;
            }
            return Zigzag(items,
                shapes => shapes.OrderBy(column).ThenBy<CloseShapeTool, double>(topFirst ? ascending : descending), topFirst ? turnsUp : turnsDown,
                shapes => shapes.OrderBy(column).ThenBy<CloseShapeTool, double>(topFirst ? descending : ascending), topFirst ? leavesTop : leavesBottom,
                restartEveryPass: !fromLeft && topFirst);
        }

        public static List<CloseShapeTool> SetCloseShapesAsStrategy4(CommonEnums.AxisDirection axisDirection, CommonEnums.AxisDirection otherAxisDirection, IEnumerable<CloseShapeTool> items)
        {
            bool fromLeft = axisDirection == CommonEnums.AxisDirection.Positive;
            bool topFirst = otherAxisDirection == CommonEnums.AxisDirection.Positive;
            Func<CloseShapeTool, double> row = topFirst ? shape => shape.BoundingBox.Top.Round() : shape => -shape.BoundingBox.Bottom.Round();
            static double ascending(CloseShapeTool shape)
            {
                return shape.BoundingBox.Left.Round();
            }
            static double descending(CloseShapeTool shape)
            {
                return -shape.BoundingBox.Right.Round();
            }
            static bool turnsLeft(CloseShapeTool next, CloseShapeTool last)
            {
                return next.BoundingBox.X < last.BoundingBox.X;
            }
            static bool turnsRight(CloseShapeTool next, CloseShapeTool last)
            {
                return next.BoundingBox.Right > last.BoundingBox.Right;
            }
            return Zigzag(items,
                shapes => shapes.OrderBy(row).ThenBy<CloseShapeTool, double>(fromLeft ? ascending : descending), fromLeft ? turnsLeft : turnsRight,
                shapes => shapes.OrderBy(row).ThenBy<CloseShapeTool, double>(fromLeft ? descending : ascending), fromLeft ? turnsRight : turnsLeft,
                restartEveryPass: !fromLeft && topFirst);
        }

        // Cuts one way until the next shape would turn back, then the other way, until no shape is left.
        private static List<CloseShapeTool> Zigzag(IEnumerable<CloseShapeTool> shapes,
            Func<IEnumerable<CloseShapeTool>, IEnumerable<CloseShapeTool>> orderForward, Func<CloseShapeTool, CloseShapeTool, bool> endsForward,
            Func<IEnumerable<CloseShapeTool>, IEnumerable<CloseShapeTool>> orderBackward, Func<CloseShapeTool, CloseShapeTool, bool> endsBackward,
            bool restartEveryPass)
        {
            List<CloseShapeTool> remaining = [.. shapes];
            List<CloseShapeTool> ordered = [];

            void TakeFirst()
            {
                ordered.Add(remaining[0]);
                remaining.RemoveAt(0);
            }

            void TakeRun(Func<CloseShapeTool, CloseShapeTool, bool> ends)
            {
                while (remaining.Count > 0 && !ends(remaining[0], ordered[^1]))
                {
                    TakeFirst();
                }
            }

            while (remaining.Count > 0)
            {
                remaining = [.. orderForward(remaining)];
                if (ordered.Count == 0 || restartEveryPass)
                {
                    TakeFirst();
                }
                TakeRun(endsForward);
                if (remaining.Count == 0)
                {
                    break;
                }
                remaining = [.. orderBackward(remaining)];
                TakeFirst();
                TakeRun(endsBackward);
            }
            return ordered;
        }

        private static List<CloseShapeTool> SortContoursByShortestPath(CommonEnums.AxisDirection firstAxisDirection, CommonEnums.AxisDirection secondAxisDirection, IEnumerable<CloseShapeTool> closeShapes)
        {
            return SortContoursByNearestNeighbour(firstAxisDirection, secondAxisDirection, closeShapes);
        }

        private static List<CloseShapeTool> SortContoursByNearestNeighbour(CommonEnums.AxisDirection firstAxisDirection, CommonEnums.AxisDirection secondAxisDirection, IEnumerable<CloseShapeTool> closeShapes)
        {
            if (!closeShapes.Any())
            {
                return [.. closeShapes];
            }
            List<CloseShapeTool> source = [.. closeShapes];
            IOrderedEnumerable<CloseShapeTool> rows = secondAxisDirection != CommonEnums.AxisDirection.Positive
                ? source.OrderByDescending(shape => shape.BoundingBox.Bottom.Round())
                : source.OrderBy(shape => shape.BoundingBox.Top.Round());
            source = [.. firstAxisDirection != CommonEnums.AxisDirection.Positive
                ? rows.ThenByDescending(shape => shape.BoundingBox.Right.Round())
                : rows.ThenBy(shape => shape.BoundingBox.Left.Round())];
            if (source.Count <= 2)
            {
                return source;
            }
            List<CloseShapeTool> list = [];
            CloseShapeTool? closeShapeTool = null;
            Dictionary<string, UnitPoint> dictionary = [];
            double num = 0.0;
            int nearestIndex = 0;
            CloseShapeTool closeShape = source[0];
            list.Add(closeShape);
            source.RemoveAt(0);
            while (source.Count > 0)
            {
                UnitPoint unitPoint = GetCachedCenter(closeShape, dictionary);
                for (; nearestIndex < source.Count; nearestIndex++)
                {
                    CloseShapeTool otherCloseShape = source[nearestIndex];
                    UnitPoint otherUnitPoint = UnitPoint.Null;
                    if (dictionary.TryGetValue(otherCloseShape.Id, out UnitPoint value))
                    {
                        otherUnitPoint = value;
                    }
                    else
                    {
                        otherUnitPoint = RectangleHelper.RectangleCenterPoint(otherCloseShape.BoundingBox);
                        dictionary.Add(otherCloseShape.Id, otherUnitPoint);
                    }
                    double distance = PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, isRounded: true);
                    if (closeShapeTool == null)
                    {
                        num = distance;
                        closeShapeTool = otherCloseShape;
                    }
                    else if (num.Round() == distance.Round())
                    {
                        if (unitPoint.XWhole.GreaterThanInP4(otherUnitPoint.XWhole))
                        {
                            num = distance;
                            closeShapeTool = otherCloseShape;
                        }
                        else if (unitPoint.XWhole.EqualsInPrecision4(otherUnitPoint.XWhole) && unitPoint.YWhole.GreaterThanInP4(otherUnitPoint.YWhole))
                        {
                            num = distance;
                            closeShapeTool = otherCloseShape;
                        }
                    }
                    else if (num == 0.0 || num > distance)
                    {
                        num = distance;
                        closeShapeTool = otherCloseShape;
                    }
                }
                if (closeShapeTool == null)
                {
                    throw new UnreachableException("The nearest shape was not found.");
                }
                _ = source.Remove(closeShapeTool);
                list.Add(closeShapeTool);
                closeShape = closeShapeTool;
                closeShapeTool = null;
                num = 0.0;
                nearestIndex = 0;
                if (source.Count == 0)
                {
                    break;
                }
            }
            return list;
        }

        private static UnitPoint GetCachedCenter(CloseShapeTool closeShape, Dictionary<string, UnitPoint> dictionary)
        {
            if (dictionary.TryGetValue(closeShape.Id, out UnitPoint value))
            {
                return value;
            }
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(closeShape.BoundingBox);
            dictionary.Add(closeShape.Id, unitPoint);
            return unitPoint;
        }

        public static void GetShapes(IEnumerable<CAMShapeTool> items, ref List<CAMShapeTool> camShapes)
        {
            ArgumentNullException.ThrowIfNull(items);
            foreach (CAMShapeTool item in items)
            {
                if (!item.HasHoles)
                {
                    ArgumentNullException.ThrowIfNull(camShapes);
                    camShapes.Add(item);
                    continue;
                }
                for (int i = 0; i < item.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    GetShapes(item.CAMShapeParam.ClosedShapeInnerObjects[i].Children, ref camShapes);
                }
                ArgumentNullException.ThrowIfNull(camShapes);
                camShapes.Add(item);
            }
        }

        public static List<IDrawObject> GetBottomRightObjects(CloseShapeTool closeShape, List<IDrawObject> drawObjects, bool bottomRight = false)
        {
            if (bottomRight)
            {
                drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)];
            }
            if (drawObjects.Count == 1 && drawObjects[0].ObjectType == CommonEnums.EShape.Circle)
            {
                return drawObjects;
            }
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(drawObjects);
            ArgumentNullException.ThrowIfNull(closeShape);
            List<UnitPoint> source = [.. from point in closeShape.GetPolylinePoints(isAllPoints: true)
                                      where Math.Abs(point.Y - boundingRectangleCached.Top) < CommonConstants.MMScan
                                      select point];
            List<UnitPoint> list = [.. source.OrderByDescending(sortedPoint => sortedPoint.XWhole)];
            List<IDrawObject> otherDrawObjects = [];
            foreach (UnitPoint item in list)
            {
                foreach (IDrawObject drawObject in drawObjects)
                {
                    if (otherDrawObjects.Contains(drawObject))
                    {
                        continue;
                    }
                    switch (drawObject)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                            if (ArcHelper.IsPointOnCurve(curve.CurveParam, item, 4.0))
                            {
                                otherDrawObjects.Add(drawObject);
                            }
                            break;
                        case { ObjectType: CommonEnums.EShape.Line }:
                            if (LineHelper.IsPointInLine(((LineTool)drawObject).LineParam, item, 4.0))
                            {
                                otherDrawObjects.Add(drawObject);
                            }
                            break;
                        case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                            {
                                CircleParameter circleParam = circle.CircleParam;
                                if (CircleHelper.IsPointInCircle(circleParam.CenterPoint, circleParam.Radius, item, 4.0))
                                {
                                    otherDrawObjects.Add(drawObject);
                                }
                                break;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            if (ArcHelper.IsPointOnArc(arc.ArcParam, item, 4.0))
                            {
                                otherDrawObjects.Add(drawObject);
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            bool flag = false;
            if (otherDrawObjects.Count == 0)
            {
                flag = true;
                otherDrawObjects.AddRange(drawObjects);
            }
            Dictionary<string, UnitPoint[]> lookup = [];
            foreach (IDrawObject otherDrawObject in otherDrawObjects)
            {
                lookup.Add(otherDrawObject.Id, otherDrawObject.GetPolylinePoints(isAllPoints: true));
            }
            otherDrawObjects = [.. from thirdDrawObject in otherDrawObjects
                      orderby lookup[thirdDrawObject.Id].Min(minYPoint => minYPoint.Y.RoundToThreePrecision()), lookup[thirdDrawObject.Id].Max(minXPoint => minXPoint.X.RoundToThreePrecision()) descending
                      select thirdDrawObject];
            if (!flag)
            {
                drawObjects.ForEach(fourthDrawObject =>
                {
                    if (!otherDrawObjects.Contains(fourthDrawObject))
                    {
                        otherDrawObjects.Add(fourthDrawObject);
                    }
                });
            }
            return otherDrawObjects;
        }

        public static List<IDrawObject> GetRightBottomObjects(List<IDrawObject> drawObjects, bool bottomRight = false)
        {
            return ArrangeObjectsByLeadLocation(CommonEnums.LeadLocationStrategy.BottomRight, drawObjects, bottomRight);
        }

        internal static CommonEnums.LeadLocationStrategy GetDefaultLeadLocation()
        {
            return CommonEnums.LeadLocationStrategy.BottomRight;
        }

        internal static CommonEnums.LeadLocationStrategy GetLeadLocationStrategy(CommonEnums.CuttingStrategy cuttingStrategy, CommonEnums.AxisDirection firstAxisDirection, CommonEnums.AxisDirection secondAxisDirection, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, bool canGenerateLeadOppositeToCuttingStrategy)
        {
            return canGenerateLeadOppositeToCuttingStrategy && !firstUnitPoint.IsEmpty && !(firstUnitPoint == UnitPoint.Empty)
                ? GetLeadLocationForTravel(cuttingStrategy, firstAxisDirection, secondAxisDirection, firstUnitPoint, secondUnitPoint)
                : GetDefaultLeadLocation();
        }

        internal static UnitPoint GetTopLeftCorner(CloseShapeTool closeShape)
        {
            RectangleF boundingRect = closeShape.GetBoundingRect();
            return new UnitPoint(boundingRect.Left, boundingRect.Top);
        }

        internal static UnitPoint GetPreferredLeadPoint(CommonEnums.LeadLocationStrategy leadLocationStrategy, IDrawObject? drawObject, CommonEnums.TryLeadAt tryLeadAt, bool preferEnd = false)
        {
            List<UnitPoint> list = [];
            switch (drawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (preferEnd)
                        {
                            list.Add(curve.CurveParam.StartPoint);
                            list.Add(curve.CurveParam.EndPoint);
                            break;
                        }
                        if (drawObject.ShapeParam.IsGeneratedObject())
                        {
                            list.Add(curve.CurveParam.StartPoint);
                            list.Add(curve.CurveParam.EndPoint);
                            break;
                        }
                        CurveParameter curveParam = curve.CurveParam;
                        switch (tryLeadAt)
                        {
                            case CommonEnums.TryLeadAt.PointAt315Angle:
                                {
                                    UnitPoint unitPoint = GetCornerPointByStrategy(leadLocationStrategy, drawObject);
                                    if (unitPoint != UnitPoint.Empty)
                                    {
                                        return unitPoint;
                                    }
                                    break;
                                }
                            case CommonEnums.TryLeadAt.MidPoint:
                                return curve.CurveParam.ArcCenter;
                            case CommonEnums.TryLeadAt.StartPoint:
                            case CommonEnums.TryLeadAt.EndPoint:
                            case CommonEnums.TryLeadAt.IntersectionPoint:
                            default:
                                break;
                        }
                        list.Add(curveParam.StartPoint);
                        list.Add(curveParam.EndPoint);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    list.Add(((LineTool)drawObject).LineParam.StartPoint);
                    list.Add(((LineTool)drawObject).LineParam.EndPoint);
                    break;
                default:
                    break;
            }
            list = SortByCoordinates(leadLocationStrategy, list, 0);
            return list.FirstOrDefault();
        }

        internal static UnitPoint GetCornerPointByStrategy(CommonEnums.LeadLocationStrategy leadLocationStrategy, IDrawObject? drawObject)
        {
            if (drawObject == null)
            {
                return UnitPoint.Empty;
            }
            RectangleF boundingRect = drawObject.GetBoundingRect();
            Tuple<double, LineTool> tuple = GetDirectionLine(leadLocationStrategy, boundingRect);
            double item = tuple.Item1;
            LineTool line = tuple.Item2;
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                return LineHelper.FindApparentIntersectPoint((LineTool)drawObject, line, requireOnFirst: false, requireOnSecond: false);
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool = (CurveTool)drawObject;
                UnitPoint startPoint = curveTool.CurveParam.StartPoint;
                UnitPoint endPoint = curveTool.CurveParam.EndPoint;
                double pointTolerance = 0.01;
                UnitPoint pointOnCurveAtAngle = ArcHelper.GetPointOnCurveAtAngle(curveTool.CurveParam, item, MidpointRounding.AwayFromZero);
                if (pointOnCurveAtAngle.IsEmpty && !(pointOnCurveAtAngle != UnitPoint.Empty))
                {
                    UnitPoint firstUnitPoint = UnitPoint.Empty;
                    UnitPoint unitPoint = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool, line, ref firstUnitPoint, ref unitPoint, nearLineEnd: false) == 0)
                    {
                        return UnitPoint.Empty;
                    }
                    if (!ArcHelper.IsPointOnCurve(curveTool.CurveParam, firstUnitPoint, MidpointRounding.AwayFromZero))
                    {
                        firstUnitPoint = UnitPoint.Empty;
                    }
                    if (!ArcHelper.IsPointOnCurve(curveTool.CurveParam, unitPoint, MidpointRounding.AwayFromZero))
                    {
                        unitPoint = UnitPoint.Empty;
                    }
                    if ((!firstUnitPoint.IsEmpty && !(firstUnitPoint == UnitPoint.Empty)) || (!unitPoint.IsEmpty && !(unitPoint == UnitPoint.Empty)))
                    {
                        if ((!firstUnitPoint.IsEmpty && !(firstUnitPoint == UnitPoint.Empty)) || (unitPoint.IsEmpty && !(unitPoint != UnitPoint.Empty)))
                        {
                            if ((firstUnitPoint.IsEmpty && !(firstUnitPoint != UnitPoint.Empty)) || (!unitPoint.IsEmpty && !(unitPoint == UnitPoint.Empty)))
                            {
                                if (firstUnitPoint.EqualsInPrecision4(unitPoint))
                                {
                                    return firstUnitPoint;
                                }
                                pointOnCurveAtAngle = (!(PointHelper.Distance(line.LineParam.StartPoint, firstUnitPoint) < PointHelper.Distance(line.LineParam.StartPoint, unitPoint))) ? unitPoint : firstUnitPoint;
                                return startPoint.EqualsInPrecision(pointOnCurveAtAngle, pointTolerance)
                                    ? startPoint
                                    : endPoint.EqualsInPrecision(pointOnCurveAtAngle, pointTolerance) ? endPoint : pointOnCurveAtAngle;
                            }
                            return firstUnitPoint;
                        }
                        return unitPoint;
                    }
                    return UnitPoint.Empty;
                }
                return startPoint.EqualsInPrecision(pointOnCurveAtAngle, pointTolerance)
                    ? startPoint
                    : endPoint.EqualsInPrecision(pointOnCurveAtAngle, pointTolerance) ? endPoint : pointOnCurveAtAngle;
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Circle)
            {
                CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                return CircleHelper.PointOnCircleAtAngle(circleParameter.CenterPoint, circleParameter.Radius, item);
            }
            return UnitPoint.Empty;
        }

        internal static List<IDrawObject> ArrangeObjectsByLeadLocation(CommonEnums.LeadLocationStrategy leadLocationStrategy, List<IDrawObject> drawObjects, bool reverseOrder = false)
        {
            if (!drawObjects.IsNullOrEmpty() && drawObjects.Count != 1)
            {
                if (reverseOrder)
                {
                    drawObjects = [.. drawObjects.Where(otherDrawObject => otherDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)];
                }
                List<UnitPoint> list = [];
                List<Tuple<IDrawObject, List<UnitPoint>>> tuples = [];
                for (int num = 0; num < drawObjects.Count; num++)
                {
                    IDrawObject drawObject = drawObjects[num];
                    if (drawObject != null)
                    {
                        UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: false);
                        if (polylinePoints != null && polylinePoints.Length != 0)
                        {
                            list.AddRange([.. polylinePoints]);
                            tuples.Add(Tuple.Create(drawObject, polylinePoints.ToList()));
                        }
                    }
                }
                if (list != null && list.Count != 0)
                {
                    list = [.. list.Distinct()];
                    list = SortByCoordinates(leadLocationStrategy, list, 6);
                    List<IDrawObject> otherDrawObjects = [];
                    for (int index = 0; index < list.Count; index++)
                    {
                        UnitPoint otherUnitPoint = list[index];
                        if (otherUnitPoint.IsEmpty || otherUnitPoint == UnitPoint.Empty)
                        {
                            continue;
                        }
                        List<Tuple<IDrawObject, List<UnitPoint>>> matches = [.. tuples.Where(pair => pair.Item2.Exists(point => point.EqualsInPrecision4(otherUnitPoint)))];
                        if (matches == null || matches.Count == 0)
                        {
                            continue;
                        }
                        if (matches.Count == 1)
                        {
                            Tuple<IDrawObject, List<UnitPoint>> tuple = matches.First();
                            otherDrawObjects.Add(tuple.Item1);
                            _ = tuples.Remove(tuple);
                            continue;
                        }
                        RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(matches.Select(otherPair => otherPair.Item1).ToList());
                        Tuple<double, LineTool> otherTuple = GetDirectionLine(leadLocationStrategy, boundingRectangleCached);
                        LineTool item = otherTuple.Item2;
                        List<Tuple<IDrawObject, List<UnitPoint>>> remaining = [];
                        for (int matchIndex = 0; matchIndex < matches.Count; matchIndex++)
                        {
                            Tuple<IDrawObject, List<UnitPoint>> secondTuple = matches[matchIndex];
                            if (secondTuple == null)
                            {
                                continue;
                            }
                            if (secondTuple.Item1.ObjectType == CommonEnums.EShape.Line)
                            {
                                UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint((LineTool)secondTuple.Item1, item, requireOnFirst: false, requireOnSecond: false);
                                if (unitPoint.IsEmpty || unitPoint == UnitPoint.Empty)
                                {
                                    LineTool lineTool = (LineTool)secondTuple.Item1;
                                    if (!(PointHelper.Distance(lineTool.LineParam.StartPoint, item.LineParam.EndPoint) <= CommonConstants.ConnectionTolerance) && !(PointHelper.Distance(lineTool.LineParam.EndPoint, item.LineParam.EndPoint) <= CommonConstants.ConnectionTolerance))
                                    {
                                        continue;
                                    }
                                }
                                remaining.Add(secondTuple);
                            }
                            else if (secondTuple.Item1.ObjectType == CommonEnums.EShape.Curve)
                            {
                                UnitPoint firstUnitPoint = UnitPoint.Empty;
                                UnitPoint secondUnitPoint = UnitPoint.Empty;
                                if (IntersectionHelper.CurveLineIntersection((CurveTool)secondTuple.Item1, item, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: false) != 0)
                                {
                                    remaining.Add(secondTuple);
                                }
                            }
                        }
                        if (remaining != null && remaining.Count != 0)
                        {
                            if (remaining.Count == 1)
                            {
                                Tuple<IDrawObject, List<UnitPoint>> thirdTuple = remaining.First();
                                otherDrawObjects.Add(thirdTuple.Item1);
                                _ = tuples.Remove(thirdTuple);
                                continue;
                            }
                            List<Tuple<Tuple<IDrawObject, List<UnitPoint>>, double>> distances = [];
                            for (int remainingIndex = 0; remainingIndex < remaining.Count; remainingIndex++)
                            {
                                Tuple<IDrawObject, List<UnitPoint>> fourthTuple = remaining[remainingIndex];
                                double distance = PointHelper.Distance(otherUnitPoint, ShapeHelper.GetStartPoint(fourthTuple.Item1));
                                distances.Add(Tuple.Create(fourthTuple, distance));
                            }
                            Tuple<Tuple<IDrawObject, List<UnitPoint>>, double>? fifthTuple = distances.OrderBy(secondPair => secondPair.Item2).FirstOrDefault();
                            if (fifthTuple != null)
                            {
                                otherDrawObjects.Add(fifthTuple.Item1.Item1);
                                _ = tuples.Remove(fifthTuple.Item1);
                            }
                        }
                        else
                        {
                            Tuple<IDrawObject, List<UnitPoint>> sixthTuple = matches.First();
                            otherDrawObjects.Add(sixthTuple.Item1);
                            _ = tuples.Remove(sixthTuple);
                        }
                    }
                    return otherDrawObjects != null && otherDrawObjects.Count != 0 ? otherDrawObjects : drawObjects;
                }
                return drawObjects;
            }
            return drawObjects;
        }

        private static CommonEnums.LeadLocationStrategy GetLeadLocationForTravel(CommonEnums.CuttingStrategy cuttingStrategy, CommonEnums.AxisDirection firstAxisDirection, CommonEnums.AxisDirection secondAxisDirection, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            if (firstAxisDirection == CommonEnums.AxisDirection.Positive && secondAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                switch (cuttingStrategy)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        return CommonEnums.LeadLocationStrategy.TopRight;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double deltaY = firstUnitPoint.Y - secondUnitPoint.Y;
                            return deltaY.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.TopRight : CommonEnums.LeadLocationStrategy.BottomRight;
                        }
                        return CommonEnums.LeadLocationStrategy.TopRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double deltaX = firstUnitPoint.X - secondUnitPoint.X;
                            return deltaX.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomRight : CommonEnums.LeadLocationStrategy.BottomLeft;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy5:
                    default:
                        break;
                }
            }
            else if (firstAxisDirection == CommonEnums.AxisDirection.Positive && secondAxisDirection == CommonEnums.AxisDirection.Negetive)
            {
                switch (cuttingStrategy)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double verticalOffset = secondUnitPoint.Y - firstUnitPoint.Y;
                            return verticalOffset.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomRight : CommonEnums.LeadLocationStrategy.TopRight;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double horizontalOffset = firstUnitPoint.X - secondUnitPoint.X;
                            return horizontalOffset.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomRight : CommonEnums.LeadLocationStrategy.BottomLeft;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy5:
                    default:
                        break;
                }
            }
            else if (firstAxisDirection == CommonEnums.AxisDirection.Negetive && secondAxisDirection == CommonEnums.AxisDirection.Positive)
            {
                switch (cuttingStrategy)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        return CommonEnums.LeadLocationStrategy.TopRight;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double downOffset = firstUnitPoint.Y - secondUnitPoint.Y;
                            return downOffset.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.TopRight : CommonEnums.LeadLocationStrategy.BottomRight;
                        }
                        return CommonEnums.LeadLocationStrategy.TopRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomLeft;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double rightOffset = secondUnitPoint.X - firstUnitPoint.X;
                            return rightOffset.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomLeft : CommonEnums.LeadLocationStrategy.BottomRight;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomLeft;
                    case CommonEnums.CuttingStrategy.Strategy5:
                    default:
                        break;
                }
            }
            else if (firstAxisDirection == CommonEnums.AxisDirection.Negetive && secondAxisDirection == CommonEnums.AxisDirection.Negetive)
            {
                switch (cuttingStrategy)
                {
                    case CommonEnums.CuttingStrategy.Strategy1:
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy2:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double upOffset = secondUnitPoint.Y - firstUnitPoint.Y;
                            return upOffset.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomRight : CommonEnums.LeadLocationStrategy.TopRight;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomLeft;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double forwardOffset = secondUnitPoint.X - firstUnitPoint.X;
                            return forwardOffset.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomLeft : CommonEnums.LeadLocationStrategy.BottomRight;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomLeft;
                    case CommonEnums.CuttingStrategy.Strategy5:
                    default:
                        break;
                }
            }
            return CommonEnums.LeadLocationStrategy.BottomRight;
        }

        private static List<UnitPoint> SortByCoordinates(CommonEnums.LeadLocationStrategy leadLocationStrategy, List<UnitPoint> unitPoints, int num)
        {
            return leadLocationStrategy switch
            {
                CommonEnums.LeadLocationStrategy.BottomRight => [.. from point in unitPoints
                                                                 orderby point.YWhole.Round(num), point.XWhole.Round(num) descending
                                                                 select point],
                CommonEnums.LeadLocationStrategy.RightBottom => [.. from rightBottomCandidate in unitPoints
                                                                 orderby rightBottomCandidate.XWhole.Round(num) descending, rightBottomCandidate.YWhole.Round(num)
                                                                 select rightBottomCandidate],
                CommonEnums.LeadLocationStrategy.BottomLeft => [.. from bottomLeftCandidate in unitPoints
                                                                orderby bottomLeftCandidate.YWhole.Round(num), bottomLeftCandidate.XWhole.Round(num)
                                                                select bottomLeftCandidate],
                CommonEnums.LeadLocationStrategy.LeftBottom => [.. from leftBottomCandidate in unitPoints
                                                                orderby leftBottomCandidate.XWhole.Round(num), leftBottomCandidate.YWhole.Round(num)
                                                                select leftBottomCandidate],
                CommonEnums.LeadLocationStrategy.TopLeft => [.. from topLeftCandidate in unitPoints
                                                             orderby topLeftCandidate.YWhole.Round(num) descending, topLeftCandidate.XWhole.Round(num)
                                                             select topLeftCandidate],
                CommonEnums.LeadLocationStrategy.LeftTop => [.. from leftTopCandidate in unitPoints
                                                             orderby leftTopCandidate.XWhole.Round(num), leftTopCandidate.YWhole.Round(num) descending
                                                             select leftTopCandidate],
                CommonEnums.LeadLocationStrategy.TopRight => [.. from topRightCandidate in unitPoints
                                                              orderby topRightCandidate.YWhole.Round(num) descending, topRightCandidate.XWhole.Round(num) descending
                                                              select topRightCandidate],
                CommonEnums.LeadLocationStrategy.RightTop => [.. from rightTopCandidate in unitPoints
                                                              orderby rightTopCandidate.XWhole.Round(num) descending, rightTopCandidate.YWhole.Round(num) descending
                                                              select rightTopCandidate],
                _ => unitPoints,
            };
        }

        private static Tuple<double, LineTool> GetDirectionLine(CommonEnums.LeadLocationStrategy leadLocationStrategy, RectangleF rectangleF)
        {
            double length = Math.Sqrt((rectangleF.Width * rectangleF.Width) + (rectangleF.Height * rectangleF.Height));
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint p = UnitPoint.Empty;
            double item = 0.0;
            switch (leadLocationStrategy)
            {
                case CommonEnums.LeadLocationStrategy.BottomRight:
                case CommonEnums.LeadLocationStrategy.RightBottom:
                    item = 315.0;
                    unitPoint = new UnitPoint(rectangleF.Right, rectangleF.Top);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(135.0), length, roundToWhole: false);
                    break;
                case CommonEnums.LeadLocationStrategy.BottomLeft:
                case CommonEnums.LeadLocationStrategy.LeftBottom:
                    item = 225.0;
                    unitPoint = new UnitPoint(rectangleF.Left, rectangleF.Top);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(45.0), length, roundToWhole: false);
                    break;
                case CommonEnums.LeadLocationStrategy.TopLeft:
                case CommonEnums.LeadLocationStrategy.LeftTop:
                    item = 135.0;
                    unitPoint = new UnitPoint(rectangleF.Left, rectangleF.Bottom);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(315.0), length, roundToWhole: false);
                    break;
                case CommonEnums.LeadLocationStrategy.TopRight:
                case CommonEnums.LeadLocationStrategy.RightTop:
                    item = 45.0;
                    unitPoint = new UnitPoint(rectangleF.Right, rectangleF.Bottom);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(225.0), length, roundToWhole: false);
                    break;
                default:
                    break;
            }
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint, p));
            return Tuple.Create(item, line);
        }

        public static List<IDrawObject> ArrangeLineObjectsAccordingToWiderAngle(bool useShapeLines, List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return drawObjects;
            }
            double num = -1.0;
            IDrawObject? item = null;
            IDrawObject? otherDrawObject = null;
            for (int i = 0; i < drawObjects.Count; i++)
            {
                int previousIndex = ShapeHelper.GetPreviousIndex(i, drawObjects.Count);
                IDrawObject drawObject = drawObjects[i];
                IDrawObject thirdDrawObject = drawObjects[previousIndex];
                LineTool? lineTool = null;
                LineTool? line = null;
                if (drawObject.ObjectType == CommonEnums.EShape.Line && thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    lineTool = drawObject as LineTool;
                    line = thirdDrawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Line && thirdDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (thirdDrawObject.ShapeParam.IsGeneratedObject())
                    {
                        IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(thirdDrawObject, drawObjects);
                        if ((previousNonLoopShape ?? throw new UnreachableException("drawObject3 has no value.")).ObjectType == CommonEnums.EShape.Line)
                        {
                            lineTool = drawObject as LineTool;
                            line = previousNonLoopShape as LineTool;
                        }
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve && thirdDrawObject.ObjectType == CommonEnums.EShape.Line && drawObject.ShapeParam.IsGeneratedObject())
                {
                    IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(drawObject, drawObjects);
                    if ((nextNonLoopShape ?? throw new UnreachableException("drawObject4 has no value.")).ObjectType == CommonEnums.EShape.Line)
                    {
                        lineTool = nextNonLoopShape as LineTool;
                        line = thirdDrawObject as LineTool;
                    }
                }
                if (lineTool != null && line != null && !lineTool.LineParam.Angle.LessOrEqualsInPrecision(line.LineParam.Angle, 2.0))
                {
                    UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(lineTool, line);
                    double lineAngle = (!connectionPoint.IsEmpty) ? LineHelper.GetAngleBetweenLines(useShapeLines, isSigned: true, connectionPoint, lineTool, line) : LineHelper.GetAngleBetweenLines(useShapeLines, isSigned: true, lineTool, line);
                    if (!(lineAngle < 0.0) && (num < 0.0 || lineAngle.GreaterThanInPrecision(num, 1)))
                    {
                        num = lineAngle;
                        item = line;
                        otherDrawObject = lineTool;
                    }
                }
            }
            if (item == null || otherDrawObject == null)
            {
                return drawObjects;
            }
            int otherDrawObjectIndex = drawObjects.IndexOf(otherDrawObject);
            int itemIndex = drawObjects.IndexOf(item);
            List<IDrawObject> list = [];
            if (otherDrawObjectIndex < itemIndex)
            {
                list.AddRange([.. drawObjects.Skip(otherDrawObjectIndex).Take(itemIndex)]);
                list.AddRange([.. drawObjects.Skip(itemIndex)]);
                list.AddRange([.. drawObjects.Skip(0).Take(otherDrawObjectIndex)]);
            }
            else
            {
                list.AddRange([.. drawObjects.Skip(otherDrawObjectIndex)]);
                list.AddRange([.. drawObjects.Skip(0).Take(itemIndex + 1)]);
                list.AddRange([.. drawObjects.Skip(itemIndex + 1).Take(otherDrawObjectIndex - itemIndex - 1)]);
            }
            return list;
        }

        public static List<IDrawObject> ArrangeDrawingObjectsAccordingToConvexArcOrCurve(CloseShapeTool closeShape, List<IDrawObject> drawObjects, bool skipGenerated = true)
        {
            if (closeShape != null && !drawObjects.IsNullOrEmpty())
            {
                if (!drawObjects.Exists(otherDrawObject => otherDrawObject.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve))
                {
                    return drawObjects;
                }
                int num = -1;
                for (int index = 0; index < drawObjects.Count; index++)
                {
                    IDrawObject drawObject = drawObjects[index];
                    if (drawObject != null && (!skipGenerated || !drawObject.ShapeParam.IsGeneratedObject()))
                    {
                        bool flag = false;
                        if (drawObject.ObjectType == CommonEnums.EShape.Arc)
                        {
                            flag = ArcHelper.IsConvexArc((ArcTool)drawObject, closeShape);
                        }
                        else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                        {
                            flag = ArcHelper.IsConvexCurve((CurveTool)drawObject, closeShape);
                        }
                        if (flag)
                        {
                            num = index;
                            break;
                        }
                    }
                }
                return num < 0 ? drawObjects : ShapeHelper.ReOrderShapes(num, drawObjects);
            }
            return drawObjects;
        }

        public static List<IDrawObject> ArrangeDrawingObjectsAccordingToLongestLine(List<IDrawObject> drawObjects, bool skipGenerated = true)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return drawObjects;
            }
            if (!drawObjects.Exists(otherDrawObject => otherDrawObject.ObjectType == CommonEnums.EShape.Line))
            {
                return drawObjects;
            }
            double num = -1.0;
            int longestIndex = -1;
            for (int index = 0; index < drawObjects.Count; index++)
            {
                IDrawObject drawObject = drawObjects[index];
                if (drawObject != null && drawObject.ObjectType == CommonEnums.EShape.Line && (!skipGenerated || !drawObject.ShapeParam.IsGeneratedObject()))
                {
                    double length = ((LineParameter)drawObject.ShapeParam).Length;
                    if (length.GreaterThanInP4(num))
                    {
                        longestIndex = index;
                        num = length;
                    }
                }
            }
            return !(num < 0.0) && longestIndex >= 0 ? ShapeHelper.ReOrderShapes(longestIndex, drawObjects) : drawObjects;
        }

    }
}
