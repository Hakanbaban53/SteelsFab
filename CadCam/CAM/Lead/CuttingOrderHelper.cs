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
        public static List<CloseShapeTool> GetInnerCloseShapesInCuttingOrder(IEnumerable<CloseShapeTool> ienumerable0, Configuration configuration0)
        {
            _ = new List<CAMShapeTool>();
            ArgumentNullException.ThrowIfNull(ienumerable0);
            foreach (CloseShapeTool item in ienumerable0)
            {
                item.Children.Clear();
            }
            ArgumentNullException.ThrowIfNull(configuration0);
            return SortContoursByStrategy(configuration0.InnerCuttingStrategy, configuration0.InnerXAxisDirection, configuration0.InnerYAxisDirection, ienumerable0);
        }

        public static List<CloseShapeTool> OrderShapesAccordingToNearestNeighborAlgorithm(CommonEnums.AxisDirection axisDirection0, CommonEnums.AxisDirection axisDirection1, IReadOnlyList<CloseShapeTool> closeShapes)
        {
            return SortContoursByShortestPath(axisDirection0, axisDirection1, closeShapes);
        }

        internal static List<CAMShapeTool>? BuildPartNesting(List<CAMShapeTool> camShapes)
        {
            if (camShapes.Count != 0)
            {
                List<CAMShapeTool> list = [];
                List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(cAMShapeTool2 => cAMShapeTool2.HasHoles)];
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
                        for (int num2 = 0; num2 < closedShapeInnerObjects.Count; num2++)
                        {
                            closedShapeInnerObjects[num2]?.Children.Clear();
                        }
                    }
                }
                for (int num3 = 0; num3 < camShapes.Count; num3++)
                {
                    CAMShapeTool camShape = camShapes[num3];
                    if (camShape == null)
                    {
                        continue;
                    }
                    CloseShapeTool? closeShape = null;
                    foreach (CloseShapeTool item in otherCamShapes.SelectMany(cAMShapeTool2 => from closeShapeTool in cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects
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

        public static List<CAMShapeTool> GetShapesInCuttingOrder(IEnumerable<CAMShapeTool>? ienumerable0)
        {
            IReadOnlyList<CAMShapeTool> shapes = ienumerable0 as IReadOnlyList<CAMShapeTool> ?? [.. ienumerable0 ?? []];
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
                List<CAMShapeTool> list_ = [];
                GetShapes(camShapes, ref list_);
                return list_;
            }
            return [];
        }

        public static List<CAMShapeTool> SetShapesInOrder(IEnumerable<CAMShapeTool> ienumerable0, Configuration configuration0)
        {
            if (!ienumerable0.Any())
            {
                return [.. ienumerable0];
            }

            ArgumentNullException.ThrowIfNull(configuration0);
            List<CAMShapeTool> list = configuration0.CuttingStrategy switch
            {
                CommonEnums.CuttingStrategy.Strategy1 => SortByColumns(ienumerable0, part => part.BoundingBox, configuration0.XAxisDirection, configuration0.YAxisDirection),
                CommonEnums.CuttingStrategy.Strategy2 => SortByColumnsZigZag(ienumerable0, part => part.BoundingBox, configuration0.XAxisDirection, configuration0.YAxisDirection),
                CommonEnums.CuttingStrategy.Strategy3 => SortByRows(ienumerable0, part => part.BoundingBox, configuration0.XAxisDirection, configuration0.YAxisDirection),
                CommonEnums.CuttingStrategy.Strategy4 => SortByRowsZigZag(ienumerable0, part => part.BoundingBox, configuration0.XAxisDirection, configuration0.YAxisDirection),
                CommonEnums.CuttingStrategy.Strategy5 => [.. ienumerable0],
                _ => [.. ienumerable0],
            };
            foreach (CAMShapeTool item in list.Where(camShape => camShape.CAMShapeParam.ClosedShapeInnerObjects.Count > 0))
            {
                List<CloseShapeTool> closeShapes = SortContoursByStrategy(configuration0.InnerCuttingStrategy, configuration0.InnerXAxisDirection, configuration0.InnerYAxisDirection, item.CAMShapeParam.ClosedShapeInnerObjects);
                item.CAMShapeParam.ClosedShapeInnerObjects.Clear();
                item.CAMShapeParam.ClosedShapeInnerObjects.AddRange(closeShapes);
                foreach (CloseShapeTool closeShape in closeShapes.Where(closeShapeTool_0 => closeShapeTool_0.Children.Count > 0))
                {
                    List<CAMShapeTool> collection = SetShapesInOrder(closeShape.Children, configuration0);
                    closeShape.Children.Clear();
                    closeShape.Children.AddRange(collection);
                }
                List<CloseShapeTool> collection2 = SortContoursByStrategy(CommonEnums.CuttingStrategy.Strategy5, configuration0.InnerXAxisDirection, configuration0.InnerYAxisDirection, item.CAMShapeParam.MarkingShapes);
                item.CAMShapeParam.MarkingShapes.Clear();
                item.CAMShapeParam.MarkingShapes.AddRange(collection2);
                List<CloseShapeTool> collection3 = SortContoursByStrategy(CommonEnums.CuttingStrategy.Strategy5, configuration0.InnerXAxisDirection, configuration0.InnerYAxisDirection, item.CAMShapeParam.OpenShapes);
                item.CAMShapeParam.OpenShapes.Clear();
                item.CAMShapeParam.OpenShapes.AddRange(collection3);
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
            if (firstAxisDirection != CommonEnums.AxisDirection.Positive)
            {
                source = (secondAxisDirection != CommonEnums.AxisDirection.Positive) ? [.. from camshapeTool_0 in source
                                                                                    orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Right.Round() descending
                                                                                    select camshapeTool_0] : [.. from camshapeTool_0 in source
                                                                                                                       orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round() descending
                                                                                                                       select camshapeTool_0];
            }
            else
            {
                source = (secondAxisDirection != CommonEnums.AxisDirection.Positive) ? [.. from camshapeTool_0 in source
                                                                                    orderby camshapeTool_0.BoundingBox.Bottom.Round() descending, camshapeTool_0.BoundingBox.Left.Round()
                                                                                    select camshapeTool_0] : [.. from camshapeTool_0 in source
                                                                                                                       orderby camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Left.Round()
                                                                                                                       select camshapeTool_0];
            }
            if (source.Count <= 2)
            {
                return source;
            }
            List<CAMShapeTool> list = [];
            CAMShapeTool? cAMShapeTool = null;
            double num = 0.0;
            int num2 = 0;
            CAMShapeTool cAMShapeTool2 = source[0];
            list.Add(cAMShapeTool2);
            source.RemoveAt(0);
            while (source.Count > 0)
            {
                for (; num2 < source.Count; num2++)
                {
                    CAMShapeTool cAMShapeTool3 = source[num2];
                    double distance = PointHelper.Distance(cAMShapeTool2.CenterOfGravityPoint, cAMShapeTool3.CenterOfGravityPoint);
                    if (num == 0.0 || num > distance)
                    {
                        num = distance;
                        cAMShapeTool = cAMShapeTool3;
                    }
                }
                if (cAMShapeTool == null)
                {
                    throw new UnreachableException("The nearest shape was not found.");
                }
                _ = source.Remove(cAMShapeTool);
                list.Add(cAMShapeTool);
                cAMShapeTool2 = cAMShapeTool;
                num = 0.0;
                num2 = 0;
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

        public static List<CloseShapeTool> SetCloseShapesAsStrategy2(CommonEnums.AxisDirection axisDirection0, CommonEnums.AxisDirection axisDirection1, IEnumerable<CloseShapeTool> ienumerable0)
        {
            bool fromLeft = axisDirection0 == CommonEnums.AxisDirection.Positive;
            bool topFirst = axisDirection1 == CommonEnums.AxisDirection.Positive;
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
            return Zigzag(ienumerable0,
                shapes => shapes.OrderBy(column).ThenBy<CloseShapeTool, double>(topFirst ? ascending : descending), topFirst ? turnsUp : turnsDown,
                shapes => shapes.OrderBy(column).ThenBy<CloseShapeTool, double>(topFirst ? descending : ascending), topFirst ? leavesTop : leavesBottom,
                restartEveryPass: !fromLeft && topFirst);
        }

        public static List<CloseShapeTool> SetCloseShapesAsStrategy4(CommonEnums.AxisDirection axisDirection0, CommonEnums.AxisDirection axisDirection1, IEnumerable<CloseShapeTool> ienumerable0)
        {
            bool fromLeft = axisDirection0 == CommonEnums.AxisDirection.Positive;
            bool topFirst = axisDirection1 == CommonEnums.AxisDirection.Positive;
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
            return Zigzag(ienumerable0,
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
            if (firstAxisDirection != CommonEnums.AxisDirection.Positive)
            {
                source = (secondAxisDirection != CommonEnums.AxisDirection.Positive) ? [.. from closeShapeTool_0 in source
                                                                                    orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Right.Round() descending
                                                                                    select closeShapeTool_0] : [.. from closeShapeTool_0 in source
                                                                                                                         orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Right.Round() descending
                                                                                                                         select closeShapeTool_0];
            }
            else
            {
                source = (secondAxisDirection != CommonEnums.AxisDirection.Positive) ? [.. from closeShapeTool_0 in source
                                                                                    orderby closeShapeTool_0.BoundingBox.Bottom.Round() descending, closeShapeTool_0.BoundingBox.Left.Round()
                                                                                    select closeShapeTool_0] : [.. from closeShapeTool_0 in source
                                                                                                                         orderby closeShapeTool_0.BoundingBox.Top.Round(), closeShapeTool_0.BoundingBox.Left.Round()
                                                                                                                         select closeShapeTool_0];
            }
            if (source.Count <= 2)
            {
                return source;
            }
            List<CloseShapeTool> list = [];
            CloseShapeTool? closeShapeTool = null;
            Dictionary<string, UnitPoint> dictionary = [];
            double num = 0.0;
            int num2 = 0;
            CloseShapeTool closeShape = source[0];
            list.Add(closeShape);
            source.RemoveAt(0);
            while (source.Count > 0)
            {
                UnitPoint unitPoint = GetCachedCenter(closeShape, dictionary);
                for (; num2 < source.Count; num2++)
                {
                    CloseShapeTool otherCloseShape = source[num2];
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
                    double distance = PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole, bool0: true);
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
                num2 = 0;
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

        public static void GetShapes(IEnumerable<CAMShapeTool> ienumerable0, ref List<CAMShapeTool> camShapes)
        {
            ArgumentNullException.ThrowIfNull(ienumerable0);
            foreach (CAMShapeTool item in ienumerable0)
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

        public static List<IDrawObject> GetBottomRightObjects(CloseShapeTool closeShape, List<IDrawObject> drawObjects, bool bool0 = false)
        {
            if (bool0)
            {
                drawObjects = [.. drawObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.Loop)];
            }
            if (drawObjects.Count == 1 && drawObjects[0].ObjectType == CommonEnums.EShape.Circle)
            {
                return drawObjects;
            }
            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(drawObjects);
            ArgumentNullException.ThrowIfNull(closeShape);
            List<UnitPoint> source = [.. from unitPoint_0 in closeShape.GetPolylinePoints(isAllPoints: true)
                                      where Math.Abs(unitPoint_0.Y - boundingRectangleCached.Top) < CommonConstants.MMScan
                                      select unitPoint_0];
            List<UnitPoint> list = [.. source.OrderByDescending(unitPoint_0 => unitPoint_0.XWhole)];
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
            Dictionary<string, UnitPoint[]> dictionary_0 = [];
            foreach (IDrawObject otherDrawObject in otherDrawObjects)
            {
                dictionary_0.Add(otherDrawObject.Id, otherDrawObject.GetPolylinePoints(isAllPoints: true));
            }
            otherDrawObjects = [.. from idrawObject_0 in otherDrawObjects
                      orderby dictionary_0[idrawObject_0.Id].Min(unitPoint_0 => unitPoint_0.Y.RoundToThreePrecision()), dictionary_0[idrawObject_0.Id].Max(unitPoint_0 => unitPoint_0.X.RoundToThreePrecision()) descending
                      select idrawObject_0];
            if (!flag)
            {
                drawObjects.ForEach(idrawObject_0 =>
                {
                    if (!otherDrawObjects.Contains(idrawObject_0))
                    {
                        otherDrawObjects.Add(idrawObject_0);
                    }
                });
            }
            return otherDrawObjects;
        }

        public static List<IDrawObject> GetRightBottomObjects(List<IDrawObject> drawObjects, bool bool0 = false)
        {
            return ArrangeObjectsByLeadLocation(CommonEnums.LeadLocationStrategy.BottomRight, drawObjects, bool0);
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

        internal static UnitPoint GetPreferredLeadPoint(CommonEnums.LeadLocationStrategy leadLocationStrategy, IDrawObject? drawObject, CommonEnums.TryLeadAt tryLeadAt, bool bool_0 = false)
        {
            List<UnitPoint> list = [];
            switch (drawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (bool_0)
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
                return LineHelper.FindApparentIntersectPoint((LineTool)drawObject, line, bool0: false, bool1: false);
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool = (CurveTool)drawObject;
                UnitPoint startPoint = curveTool.CurveParam.StartPoint;
                UnitPoint endPoint = curveTool.CurveParam.EndPoint;
                double double_ = 0.01;
                UnitPoint pointOnCurveAtAngle = ArcHelper.GetPointOnCurveAtAngle(curveTool.CurveParam, item, MidpointRounding.AwayFromZero);
                if (pointOnCurveAtAngle.IsEmpty && !(pointOnCurveAtAngle != UnitPoint.Empty))
                {
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool, line, ref unitPoint_, ref unitPoint, nearLineEnd: false) == 0)
                    {
                        return UnitPoint.Empty;
                    }
                    if (!ArcHelper.IsPointOnCurve(curveTool.CurveParam, unitPoint_, MidpointRounding.AwayFromZero))
                    {
                        unitPoint_ = UnitPoint.Empty;
                    }
                    if (!ArcHelper.IsPointOnCurve(curveTool.CurveParam, unitPoint, MidpointRounding.AwayFromZero))
                    {
                        unitPoint = UnitPoint.Empty;
                    }
                    if ((!unitPoint_.IsEmpty && !(unitPoint_ == UnitPoint.Empty)) || (!unitPoint.IsEmpty && !(unitPoint == UnitPoint.Empty)))
                    {
                        if ((!unitPoint_.IsEmpty && !(unitPoint_ == UnitPoint.Empty)) || (unitPoint.IsEmpty && !(unitPoint != UnitPoint.Empty)))
                        {
                            if ((unitPoint_.IsEmpty && !(unitPoint_ != UnitPoint.Empty)) || (!unitPoint.IsEmpty && !(unitPoint == UnitPoint.Empty)))
                            {
                                if (unitPoint_.EqualsInPrecision4(unitPoint))
                                {
                                    return unitPoint_;
                                }
                                pointOnCurveAtAngle = (!(PointHelper.Distance(line.LineParam.StartPoint, unitPoint_) < PointHelper.Distance(line.LineParam.StartPoint, unitPoint))) ? unitPoint : unitPoint_;
                                return startPoint.EqualsInPrecision(pointOnCurveAtAngle, double_)
                                    ? startPoint
                                    : endPoint.EqualsInPrecision(pointOnCurveAtAngle, double_) ? endPoint : pointOnCurveAtAngle;
                            }
                            return unitPoint_;
                        }
                        return unitPoint;
                    }
                    return UnitPoint.Empty;
                }
                return startPoint.EqualsInPrecision(pointOnCurveAtAngle, double_)
                    ? startPoint
                    : endPoint.EqualsInPrecision(pointOnCurveAtAngle, double_) ? endPoint : pointOnCurveAtAngle;
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Circle)
            {
                CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                return CircleHelper.PointOnCircleAtAngle(circleParameter.CenterPoint, circleParameter.Radius, item);
            }
            return UnitPoint.Empty;
        }

        internal static List<IDrawObject> ArrangeObjectsByLeadLocation(CommonEnums.LeadLocationStrategy leadLocationStrategy, List<IDrawObject> drawObjects, bool bool_0 = false)
        {
            if (!drawObjects.IsNullOrEmpty() && drawObjects.Count != 1)
            {
                if (bool_0)
                {
                    drawObjects = [.. drawObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.Loop)];
                }
                List<UnitPoint> list = [];
                List<Tuple<IDrawObject, List<UnitPoint>>> list2 = [];
                for (int num = 0; num < drawObjects.Count; num++)
                {
                    IDrawObject drawObject = drawObjects[num];
                    if (drawObject != null)
                    {
                        UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: false);
                        if (polylinePoints != null && polylinePoints.Length != 0)
                        {
                            list.AddRange([.. polylinePoints]);
                            list2.Add(Tuple.Create(drawObject, polylinePoints.ToList()));
                        }
                    }
                }
                if (list != null && list.Count != 0)
                {
                    list = [.. list.Distinct()];
                    list = SortByCoordinates(leadLocationStrategy, list, 6);
                    List<IDrawObject> otherDrawObjects = [];
                    for (int num2 = 0; num2 < list.Count; num2++)
                    {
                        UnitPoint otherUnitPoint = list[num2];
                        if (otherUnitPoint.IsEmpty || otherUnitPoint == UnitPoint.Empty)
                        {
                            continue;
                        }
                        List<Tuple<IDrawObject, List<UnitPoint>>> list4 = [.. list2.Where(tuple_0 => tuple_0.Item2.Exists(unitPoint_3 => unitPoint_3.EqualsInPrecision4(otherUnitPoint)))];
                        if (list4 == null || list4.Count == 0)
                        {
                            continue;
                        }
                        if (list4.Count == 1)
                        {
                            Tuple<IDrawObject, List<UnitPoint>> tuple = list4.First();
                            otherDrawObjects.Add(tuple.Item1);
                            _ = list2.Remove(tuple);
                            continue;
                        }
                        RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list4.Select(tuple_0 => tuple_0.Item1).ToList());
                        Tuple<double, LineTool> tuple2 = GetDirectionLine(leadLocationStrategy, boundingRectangleCached);
                        LineTool item = tuple2.Item2;
                        List<Tuple<IDrawObject, List<UnitPoint>>> list5 = [];
                        for (int num3 = 0; num3 < list4.Count; num3++)
                        {
                            Tuple<IDrawObject, List<UnitPoint>> tuple3 = list4[num3];
                            if (tuple3 == null)
                            {
                                continue;
                            }
                            if (tuple3.Item1.ObjectType == CommonEnums.EShape.Line)
                            {
                                UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint((LineTool)tuple3.Item1, item, bool0: false, bool1: false);
                                if (unitPoint.IsEmpty || unitPoint == UnitPoint.Empty)
                                {
                                    LineTool lineTool = (LineTool)tuple3.Item1;
                                    if (!(PointHelper.Distance(lineTool.LineParam.StartPoint, item.LineParam.EndPoint) <= CommonConstants.ConnectionTolerance) && !(PointHelper.Distance(lineTool.LineParam.EndPoint, item.LineParam.EndPoint) <= CommonConstants.ConnectionTolerance))
                                    {
                                        continue;
                                    }
                                }
                                list5.Add(tuple3);
                            }
                            else if (tuple3.Item1.ObjectType == CommonEnums.EShape.Curve)
                            {
                                UnitPoint firstUnitPoint = UnitPoint.Empty;
                                UnitPoint secondUnitPoint = UnitPoint.Empty;
                                if (IntersectionHelper.CurveLineIntersection((CurveTool)tuple3.Item1, item, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: false) != 0)
                                {
                                    list5.Add(tuple3);
                                }
                            }
                        }
                        if (list5 != null && list5.Count != 0)
                        {
                            if (list5.Count == 1)
                            {
                                Tuple<IDrawObject, List<UnitPoint>> tuple4 = list5.First();
                                otherDrawObjects.Add(tuple4.Item1);
                                _ = list2.Remove(tuple4);
                                continue;
                            }
                            List<Tuple<Tuple<IDrawObject, List<UnitPoint>>, double>> list6 = [];
                            for (int num4 = 0; num4 < list5.Count; num4++)
                            {
                                Tuple<IDrawObject, List<UnitPoint>> tuple5 = list5[num4];
                                double distance = PointHelper.Distance(otherUnitPoint, ShapeHelper.GetStartPoint(tuple5.Item1));
                                list6.Add(Tuple.Create(tuple5, distance));
                            }
                            Tuple<Tuple<IDrawObject, List<UnitPoint>>, double>? tuple6 = list6.OrderBy(tuple_0 => tuple_0.Item2).FirstOrDefault();
                            if (tuple6 != null)
                            {
                                otherDrawObjects.Add(tuple6.Item1.Item1);
                                _ = list2.Remove(tuple6.Item1);
                            }
                        }
                        else
                        {
                            Tuple<IDrawObject, List<UnitPoint>> tuple7 = list4.First();
                            otherDrawObjects.Add(tuple7.Item1);
                            _ = list2.Remove(tuple7);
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
                            double double_2 = firstUnitPoint.Y - secondUnitPoint.Y;
                            return double_2.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.TopRight : CommonEnums.LeadLocationStrategy.BottomRight;
                        }
                        return CommonEnums.LeadLocationStrategy.TopRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double double_ = firstUnitPoint.X - secondUnitPoint.X;
                            return double_.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomRight : CommonEnums.LeadLocationStrategy.BottomLeft;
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
                            double double_4 = secondUnitPoint.Y - firstUnitPoint.Y;
                            return double_4.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomRight : CommonEnums.LeadLocationStrategy.TopRight;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double double_3 = firstUnitPoint.X - secondUnitPoint.X;
                            return double_3.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomRight : CommonEnums.LeadLocationStrategy.BottomLeft;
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
                            double double_6 = firstUnitPoint.Y - secondUnitPoint.Y;
                            return double_6.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.TopRight : CommonEnums.LeadLocationStrategy.BottomRight;
                        }
                        return CommonEnums.LeadLocationStrategy.TopRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomLeft;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double double_5 = secondUnitPoint.X - firstUnitPoint.X;
                            return double_5.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomLeft : CommonEnums.LeadLocationStrategy.BottomRight;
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
                            double double_8 = secondUnitPoint.Y - firstUnitPoint.Y;
                            return double_8.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomRight : CommonEnums.LeadLocationStrategy.TopRight;
                        }
                        return CommonEnums.LeadLocationStrategy.BottomRight;
                    case CommonEnums.CuttingStrategy.Strategy3:
                        return CommonEnums.LeadLocationStrategy.BottomLeft;
                    case CommonEnums.CuttingStrategy.Strategy4:
                        if (!secondUnitPoint.IsEmpty && !(secondUnitPoint == UnitPoint.Empty))
                        {
                            double double_7 = secondUnitPoint.X - firstUnitPoint.X;
                            return double_7.GreaterThanInP4(0.0) ? CommonEnums.LeadLocationStrategy.BottomLeft : CommonEnums.LeadLocationStrategy.BottomRight;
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
                CommonEnums.LeadLocationStrategy.BottomRight => [.. from unitPoint_0 in unitPoints
                                                                 orderby unitPoint_0.YWhole.Round(num), unitPoint_0.XWhole.Round(num) descending
                                                                 select unitPoint_0],
                CommonEnums.LeadLocationStrategy.RightBottom => [.. from unitPoint_0 in unitPoints
                                                                 orderby unitPoint_0.XWhole.Round(num) descending, unitPoint_0.YWhole.Round(num)
                                                                 select unitPoint_0],
                CommonEnums.LeadLocationStrategy.BottomLeft => [.. from unitPoint_0 in unitPoints
                                                                orderby unitPoint_0.YWhole.Round(num), unitPoint_0.XWhole.Round(num)
                                                                select unitPoint_0],
                CommonEnums.LeadLocationStrategy.LeftBottom => [.. from unitPoint_0 in unitPoints
                                                                orderby unitPoint_0.XWhole.Round(num), unitPoint_0.YWhole.Round(num)
                                                                select unitPoint_0],
                CommonEnums.LeadLocationStrategy.TopLeft => [.. from unitPoint_0 in unitPoints
                                                             orderby unitPoint_0.YWhole.Round(num) descending, unitPoint_0.XWhole.Round(num)
                                                             select unitPoint_0],
                CommonEnums.LeadLocationStrategy.LeftTop => [.. from unitPoint_0 in unitPoints
                                                             orderby unitPoint_0.XWhole.Round(num), unitPoint_0.YWhole.Round(num) descending
                                                             select unitPoint_0],
                CommonEnums.LeadLocationStrategy.TopRight => [.. from unitPoint_0 in unitPoints
                                                              orderby unitPoint_0.YWhole.Round(num) descending, unitPoint_0.XWhole.Round(num) descending
                                                              select unitPoint_0],
                CommonEnums.LeadLocationStrategy.RightTop => [.. from unitPoint_0 in unitPoints
                                                              orderby unitPoint_0.XWhole.Round(num) descending, unitPoint_0.YWhole.Round(num) descending
                                                              select unitPoint_0],
                _ => unitPoints,
            };
        }

        private static Tuple<double, LineTool> GetDirectionLine(CommonEnums.LeadLocationStrategy leadLocationStrategy, RectangleF rectangleF)
        {
            double double_ = Math.Sqrt((rectangleF.Width * rectangleF.Width) + (rectangleF.Height * rectangleF.Height));
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint p = UnitPoint.Empty;
            double item = 0.0;
            switch (leadLocationStrategy)
            {
                case CommonEnums.LeadLocationStrategy.BottomRight:
                case CommonEnums.LeadLocationStrategy.RightBottom:
                    item = 315.0;
                    unitPoint = new UnitPoint(rectangleF.Right, rectangleF.Top);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(135.0), double_, roundToWhole: false);
                    break;
                case CommonEnums.LeadLocationStrategy.BottomLeft:
                case CommonEnums.LeadLocationStrategy.LeftBottom:
                    item = 225.0;
                    unitPoint = new UnitPoint(rectangleF.Left, rectangleF.Top);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(45.0), double_, roundToWhole: false);
                    break;
                case CommonEnums.LeadLocationStrategy.TopLeft:
                case CommonEnums.LeadLocationStrategy.LeftTop:
                    item = 135.0;
                    unitPoint = new UnitPoint(rectangleF.Left, rectangleF.Bottom);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(315.0), double_, roundToWhole: false);
                    break;
                case CommonEnums.LeadLocationStrategy.TopRight:
                case CommonEnums.LeadLocationStrategy.RightTop:
                    item = 45.0;
                    unitPoint = new UnitPoint(rectangleF.Right, rectangleF.Bottom);
                    p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(225.0), double_, roundToWhole: false);
                    break;
                default:
                    break;
            }
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint, p));
            return Tuple.Create(item, line);
        }

        public static List<IDrawObject> ArrangeLineObjectsAccordingToWiderAngle(bool bool0, List<IDrawObject> drawObjects)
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
                    double num2 = (!connectionPoint.IsEmpty) ? LineHelper.GetAngleBetweenLines(bool0, bool1: true, connectionPoint, lineTool, line) : LineHelper.GetAngleBetweenLines(bool0, bool1: true, lineTool, line);
                    if (!(num2 < 0.0) && (num < 0.0 || num2.GreaterThanInPrecision(num, 1)))
                    {
                        num = num2;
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

        public static List<IDrawObject> ArrangeDrawingObjectsAccordingToConvexArcOrCurve(CloseShapeTool closeShape, List<IDrawObject> drawObjects, bool bool0 = true)
        {
            if (closeShape != null && !drawObjects.IsNullOrEmpty())
            {
                if (!drawObjects.Exists(idrawObject_0 => idrawObject_0.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve))
                {
                    return drawObjects;
                }
                int num = -1;
                for (int index = 0; index < drawObjects.Count; index++)
                {
                    IDrawObject drawObject = drawObjects[index];
                    if (drawObject != null && (!bool0 || !drawObject.ShapeParam.IsGeneratedObject()))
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

        public static List<IDrawObject> ArrangeDrawingObjectsAccordingToLongestLine(List<IDrawObject> drawObjects, bool bool0 = true)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return drawObjects;
            }
            if (!drawObjects.Exists(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line))
            {
                return drawObjects;
            }
            double num = -1.0;
            int num2 = -1;
            for (int index = 0; index < drawObjects.Count; index++)
            {
                IDrawObject drawObject = drawObjects[index];
                if (drawObject != null && drawObject.ObjectType == CommonEnums.EShape.Line && (!bool0 || !drawObject.ShapeParam.IsGeneratedObject()))
                {
                    double length = ((LineParameter)drawObject.ShapeParam).Length;
                    if (length.GreaterThanInP4(num))
                    {
                        num2 = index;
                        num = length;
                    }
                }
            }
            return !(num < 0.0) && num2 >= 0 ? ShapeHelper.ReOrderShapes(num2, drawObjects) : drawObjects;
        }

    }
}
