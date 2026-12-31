using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal partial class RectangleHelper
    {
        public static RectangleLight GetBoundingRectangleLight(IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count == 0)
            {
                return RectangleLight.Zero;
            }
            IDrawObject drawObject = drawObjects[0];
            UnitPoint unitPoint = drawObject.Minimum();
            UnitPoint otherUnitPoint = drawObject.Maximum();
            double xWhole = unitPoint.XWhole;
            double yWhole = unitPoint.YWhole;
            double otherXWhole = otherUnitPoint.XWhole;
            double otherYWhole = otherUnitPoint.YWhole;
            for (int i = 1; i < drawObjects.Count; i++)
            {
                drawObject = drawObjects[i];
                UnitPoint thirdUnitPoint = drawObject.Minimum();
                UnitPoint fourthUnitPoint = drawObject.Maximum();
                if (thirdUnitPoint.XWhole < xWhole)
                {
                    xWhole = thirdUnitPoint.XWhole;
                }
                if (thirdUnitPoint.YWhole < yWhole)
                {
                    yWhole = thirdUnitPoint.YWhole;
                }
                if (fourthUnitPoint.XWhole > otherXWhole)
                {
                    otherXWhole = fourthUnitPoint.XWhole;
                }
                if (fourthUnitPoint.YWhole > otherYWhole)
                {
                    otherYWhole = fourthUnitPoint.YWhole;
                }
            }
            return RectangleLight.FromLTRB(xWhole, yWhole, otherXWhole, otherYWhole);
        }

        public static RectangleLight GetBoundingRectangleLight(CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            return GetBoundingRectangleLight(closeShape.CloseShapeParam.DrawingObjects);
        }

        public static RectangleLight GetBoundingRectangleLight(IReadOnlyList<CAMShapeTool> camShapes)
        {
            List<RectangleLight> rectangleLights = [.. camShapes.Select(camShape => GetBoundingRectangleLight(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects))];
            return RectangleLight.UnionAll(rectangleLights);
        }

        public static RectangleLight GetBoundingRectangleLightCached(IReadOnlyList<CAMShapeTool> camShapes)
        {
            List<RectangleLight> rectangleLights = [.. camShapes.Select(camShape => RectangleLight.New(camShape.CurrentLocation))];
            return RectangleLight.UnionAll(rectangleLights);
        }

        public static RectangleLight GetBoundingRectangleLightCached(IReadOnlyList<CloseShapeTool> closeShapes)
        {
            List<RectangleLight> rectangleLights = [.. closeShapes.Select(closeShape => RectangleLight.New(closeShape.CurrentLocation))];
            return RectangleLight.UnionAll(rectangleLights);
        }

        /// <summary>The bounds of all shapes without the margin that hit tests add.</summary>
        internal static RectangleF GetExactBounds(IReadOnlyList<IDrawObject> shapes)
        {
            return shapes.Skip(1).Aggregate(shapes[0].GetBoundingRectWOThreshold(),
                (bounds, shape) => RectangleF.Union(bounds, shape.GetBoundingRectWOThreshold()));
        }

        public static RectangleF GetBoundingRectangle(List<IDrawObject> drawObjects)
        {
            RectangleF rectangleF;
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count > 0)
            {
                List<IDrawObject> list = [.. drawObjects.Where(drawObject => drawObject.ObjectType is not CommonEnums.EShape.MText and not CommonEnums.EShape.Insert and not CommonEnums.EShape.Text and not CommonEnums.EShape.Dimension)];
                if (list.Count == 0)
                {
                    list = drawObjects;
                }
                rectangleF = list[0].GetBoundingRect();
                for (int num = 1; num < list.Count; num++)
                {
                    rectangleF = RectangleF.Union(rectangleF, list[num].GetBoundingRect());
                }
            }
            else
            {
                rectangleF = default;
            }
            return rectangleF;
        }

        public static RectangleF GetFullBoundingRectangle(IReadOnlyList<IDrawObject> drawObjects)
        {
            RectangleF rectangleF;
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count > 0)
            {
                List<IDrawObject> list = [.. drawObjects];
                rectangleF = list[0].GetBoundingRect();
                for (int i = 1; i < list.Count; i++)
                {
                    rectangleF = RectangleF.Union(rectangleF, list[i].GetBoundingRect());
                }
            }
            else
            {
                rectangleF = default;
            }
            return rectangleF;
        }

        public static RectangleF GetBoundingRectangle(CAMShapeTool camShapeTool)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            return GetBoundingRectangle(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
        }

        public static RectangleF GetBoundingRectangle(IReadOnlyList<CAMShapeTool> camShapes)
        {
            RectangleF rectangleF;
            ArgumentNullException.ThrowIfNull(camShapes);
            if (camShapes.Count > 0)
            {
                rectangleF = camShapes[0].BoundingBox;
                for (int i = 1; i < camShapes.Count; i++)
                {
                    rectangleF = RectangleF.Union(rectangleF, camShapes[i].BoundingBox);
                }
            }
            else
            {
                rectangleF = default;
            }
            return rectangleF;
        }

        public static RectangleF GetBoundingRectangleCached(IReadOnlyList<CAMShapeTool> camShapes)
        {
            if (camShapes != null && camShapes.Count != 0)
            {
                RectangleF rectangleF = camShapes[0].BoundingBox;
                for (int i = 1; i < camShapes.Count; i++)
                {
                    rectangleF = RectangleF.Union(rectangleF, camShapes[i].BoundingBox);
                }
                return rectangleF;
            }
            return default;
        }

        public static UnitPoint RectangleCenterPoint(RectangleLight rectangleLight)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight);
            return new UnitPoint(rectangleLight.Left + (rectangleLight.Width / 2.0), rectangleLight.Top + (rectangleLight.Height / 2.0));
        }

        public static RectangleF GetBoundingRectangleCached(List<IDrawObject> drawObjects)
        {
            RectangleF rectangleF;
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count > 0)
            {
                List<IDrawObject> list = [.. drawObjects.Where(drawObject => drawObject.ObjectType is not CommonEnums.EShape.MText and not CommonEnums.EShape.Insert and not CommonEnums.EShape.Text and not CommonEnums.EShape.Dimension)];
                if (list.Count == 0)
                {
                    list = drawObjects;
                }
                rectangleF = list[0] is CAMShapeTool
                    ? ((CAMShapeTool)list[0]).BoundingBox
                    : (list[0] is not CloseShapeTool) ? list[0].GetBoundingRect() : ((CloseShapeTool)list[0]).BoundingBox;
                for (int num = 1; num < list.Count; num++)
                {
                    rectangleF = list[num] is not CloseShapeTool
                        ? (list[num] is not CAMShapeTool) ? RectangleF.Union(rectangleF, list[num].GetBoundingRect()) : RectangleF.Union(rectangleF, ((CAMShapeTool)list[num]).BoundingBox)
                        : RectangleF.Union(rectangleF, ((CloseShapeTool)list[num]).BoundingBox);
                }
            }
            else
            {
                rectangleF = default;
            }
            return rectangleF;
        }

        public static bool IntersectsWithHavingZeroHeightOrWidth(RectangleF boundingRect, RectangleF other)
        {
            bool flag = (!(boundingRect.Width > 0.0)) ? (other.X.EqualsInPrecision4(boundingRect.X) || other.Right.EqualsInPrecision4(boundingRect.X)) : (IsClearlyLess(other.X, boundingRect.X + boundingRect.Width) && other.Right.GreaterThanInP4(boundingRect.X));
            bool overlapsInWidth = (!(other.Width > 0.0)) ? (boundingRect.X.EqualsInPrecision4(other.X) || boundingRect.Right.EqualsInPrecision4(other.X)) : (IsClearlyLess(boundingRect.X, other.X + other.Width) && boundingRect.Right.GreaterThanInP4(other.X));
            bool overlapsInHeight = (!(boundingRect.Height > 0.0)) ? (other.Y.EqualsInPrecision4(boundingRect.Y) || other.Bottom.EqualsInPrecision4(boundingRect.Y)) : (IsClearlyLess(other.Y, boundingRect.Y + boundingRect.Height) && other.Bottom.GreaterThanInP4(boundingRect.Y));
            bool result = (other.Height > 0.0) ? IsClearlyLess(boundingRect.Y, other.Y + other.Height) : (boundingRect.Y.EqualsInPrecision4(other.Y) || boundingRect.Bottom.EqualsInPrecision4(other.Y));
            return flag && overlapsInWidth && overlapsInHeight && result;
        }

        private static bool IsClearlyLess(double first, double second)
        {
            double num = 0.0001;
            double firstSteps = Math.Floor(first / num);
            double secondSteps = Math.Floor(second / num);
            return firstSteps - secondSteps < -1.0;
        }

        public static bool IsPointInsideRectangle(RectangleTool rectangleTool, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(rectangleTool);
            return IsPointInsideRectangle(rectangleTool.GetBoundingRect(), unitPoint);
        }

        public static bool IsPointInsideRectangleQuick(RectangleTool rectangleTool, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(rectangleTool);
            RectangleParameter rectangleParam = rectangleTool.RectangleParam;
            List<UnitPoint> list =
            [
                rectangleParam.StartPoint,
                rectangleParam.SecondPoint,
                rectangleParam.EndPoint,
                rectangleParam.FirstPoint,
            ];
            List<UnitPoint> points = list;
            return ShapeHelper.IsPointInsidePolygon(unitPoint, points);
        }

        public static bool IsPointInsideRectangle(RectangleF rectangle, UnitPoint unitPoint)
        {
            return unitPoint.X >= rectangle.Left && unitPoint.X <= rectangle.Right && unitPoint.Y >= rectangle.Top && unitPoint.Y <= rectangle.Bottom;
        }

        public static bool IsPointInsideRectangle(RectangleF quadrant, UnitPoint unitPoint, double num)
        {
            return unitPoint.X.GreaterOrEqualsInPrecision(quadrant.Left, num) && unitPoint.X.LessOrEqualsInPrecision(quadrant.Right, num) && unitPoint.Y.GreaterOrEqualsInPrecision(quadrant.Top, num) && unitPoint.Y.LessOrEqualsInPrecision(quadrant.Bottom, num);
        }

        public static bool IsPointOnOrInsideRectangle(RectangleF quadrant, UnitPoint unitPoint, double num)
        {
            return IsPointInsideRectangle(quadrant, unitPoint, num);
        }

        public static IReadOnlyList<UnitPoint> GetBoundingBoxPoints(RectangleF rectangle)
        {
            List<UnitPoint> list =
            [
                new UnitPoint(rectangle.Left, rectangle.Top),
                new UnitPoint(rectangle.Left, rectangle.Bottom),
                new UnitPoint(rectangle.Right, rectangle.Top),
                new UnitPoint(rectangle.Right, rectangle.Bottom),
            ];
            return list;
        }

        public static RectangleF Rotate(double degree, UnitPoint unitPoint, RectangleF rectangleF)
        {
            List<UnitPoint> rectanglePoints = GetRectanglePoints(rectangleF);
            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(rectanglePoints[0], unitPoint, degree);
            UnitPoint otherRotatedPoint = PointHelper.GetRotatedPoint(rectanglePoints[1], unitPoint, degree);
            _ = PointHelper.GetRotatedPoint(rectanglePoints[2], unitPoint, degree);
            UnitPoint secondRotatedPoint = PointHelper.GetRotatedPoint(rectanglePoints[3], unitPoint, degree);
            return new RectangleF(rotatedPoint.X, rotatedPoint.Y, otherRotatedPoint.X - rotatedPoint.X, secondRotatedPoint.Y - rotatedPoint.Y);
        }

        public static List<UnitPoint> GetRectanglePoints(RectangleF rectangleF)
        {
            UnitPoint item = new(rectangleF.X, rectangleF.Y);
            UnitPoint unitPoint = new(rectangleF.X, rectangleF.Y + rectangleF.Height);
            UnitPoint otherUnitPoint = new(rectangleF.X + rectangleF.Width, rectangleF.Y + rectangleF.Height);
            UnitPoint thirdUnitPoint = new(rectangleF.X + rectangleF.Width, rectangleF.Y);
            List<UnitPoint> list = [item, unitPoint, otherUnitPoint, thirdUnitPoint];
            return list;
        }

        public static RectangleTool GetRectangleTool(RectangleF boundingBox)
        {
            return RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(boundingBox.Location), boundingBox.Width, boundingBox.Height));
        }

        public static RectangleF GetBoundingRectangleIncludingBevel(IReadOnlyList<CAMShapeTool> camShapes)
        {
            if (camShapes != null && camShapes.Count != 0)
            {
                RectangleF rectangleF = RectangleF.Empty;
                {
                    foreach (CAMShapeTool item in camShapes)
                    {
                        RectangleF boundingRectangleIncludingBevel = GetBoundingRectangleIncludingBevel(item);
                        rectangleF = (!(rectangleF == RectangleF.Empty)) ? RectangleF.Union(rectangleF, boundingRectangleIncludingBevel) : boundingRectangleIncludingBevel;
                    }
                    return rectangleF;
                }
            }
            return default;
        }

        public static RectangleF GetBoundingRectangleIncludingBevel(CAMShapeTool? camShapeTool)
        {
            if (camShapeTool == null)
            {
                return default;
            }
            RectangleF rectangleF = camShapeTool.BoundingBox;
            if (BevelShapeHelper.HasBevelCloseShape(camShapeTool.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
            {
                rectangleF = (camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).BoundingBox;
                if (BevelShapeHelper.IsBevelAppliedOnEdges(camShapeTool.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    rectangleF = RectangleF.Union(rectangleF, camShapeTool.BoundingBox);
                }
            }
            return rectangleF;
        }

        public static RectangleLight GetBoundingRectangleLightIncludingBevel(CAMShapeTool camShapeTool)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            if (BevelShapeHelper.HasBevelCloseShape(camShapeTool.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
            {
                RectangleLight rectangleLight = GetBoundingRectangleLight((camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects);
                if (BevelShapeHelper.IsBevelAppliedOnEdges(camShapeTool.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    RectangleLight boundingRectangleLight = GetBoundingRectangleLight(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
                    rectangleLight = RectangleLight.Union(rectangleLight, boundingRectangleLight);
                }
                return rectangleLight;
            }
            return GetBoundingRectangleLight(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
        }

        public static RectangleLight GetBoundingRectangleLightCachedIncludingBevel(IReadOnlyList<CAMShapeTool> camShapes)
        {
            List<RectangleLight> list = [];
            ArgumentNullException.ThrowIfNull(camShapes);
            foreach (CAMShapeTool item in camShapes)
            {
                RectangleLight rectangleLight = RectangleLight.New(item.CurrentLocation);
                if (BevelShapeHelper.HasBevelCloseShape(item.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
                {
                    rectangleLight = RectangleLight.New((item.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CurrentLocation);
                    if (BevelShapeHelper.IsBevelAppliedOnEdges(item.CAMShapeParam.ClosedShapeOuterLayer))
                    {
                        rectangleLight = RectangleLight.Union(rectangleLight, RectangleLight.New(item.CurrentLocation));
                    }
                }
                list.Add(rectangleLight);
            }
            return RectangleLight.UnionAll(list);
        }

        public static RectangleLight GetBoundingRectangleLightCachedIncludingBevel(IReadOnlyList<CloseShapeTool> closeShapes)
        {
            List<RectangleLight> list = [];
            ArgumentNullException.ThrowIfNull(closeShapes);
            foreach (CloseShapeTool item in closeShapes)
            {
                RectangleLight rectangleLight = RectangleLight.New(item.CurrentLocation);
                if (BevelShapeHelper.HasBevelCloseShape(item, BevelCuttingType.Bottom))
                {
                    rectangleLight = RectangleLight.New((item.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CurrentLocation);
                    if (BevelShapeHelper.IsBevelAppliedOnEdges(item))
                    {
                        rectangleLight = RectangleLight.Union(rectangleLight, RectangleLight.New(item.CurrentLocation));
                    }
                }
                list.Add(rectangleLight);
            }
            return RectangleLight.UnionAll(list);
        }

        public static RectangleLight GetBoundingRectangleLightIncludingBevel(IReadOnlyList<CAMShapeTool> camShapes)
        {
            List<RectangleLight> list = [];
            ArgumentNullException.ThrowIfNull(camShapes);
            foreach (CAMShapeTool item in camShapes)
            {
                RectangleLight rectangleLight = GetBoundingRectangleLight(item.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
                if (BevelShapeHelper.HasBevelCloseShape(item.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
                {
                    rectangleLight = GetBoundingRectangleLight((item.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects);
                    if (BevelShapeHelper.IsBevelAppliedOnEdges(item.CAMShapeParam.ClosedShapeOuterLayer))
                    {
                        rectangleLight = RectangleLight.Union(rectangleLight, GetBoundingRectangleLight(item.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects));
                    }
                }
                list.Add(rectangleLight);
            }
            return RectangleLight.UnionAll(list);
        }

    }
}
