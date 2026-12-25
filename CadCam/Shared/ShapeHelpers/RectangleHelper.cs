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
            double xWhole2 = otherUnitPoint.XWhole;
            double yWhole2 = otherUnitPoint.YWhole;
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
                if (fourthUnitPoint.XWhole > xWhole2)
                {
                    xWhole2 = fourthUnitPoint.XWhole;
                }
                if (fourthUnitPoint.YWhole > yWhole2)
                {
                    yWhole2 = fourthUnitPoint.YWhole;
                }
            }
            return RectangleLight.FromLTRB(xWhole, yWhole, xWhole2, yWhole2);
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

        public static RectangleF GetBoundingRectangle(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            return GetBoundingRectangle(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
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

        public static UnitPoint RectangleCenterPoint(RectangleLight rectangleLight0)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight0);
            return new UnitPoint(rectangleLight0.Left + (rectangleLight0.Width / 2.0), rectangleLight0.Top + (rectangleLight0.Height / 2.0));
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

        public static bool IntersectsWithHavingZeroHeightOrWidth(RectangleF rectangleF0, RectangleF rectangleF1)
        {
            bool flag = (!(rectangleF0.Width > 0.0)) ? (rectangleF1.X.EqualsInPrecision4(rectangleF0.X) || rectangleF1.Right.EqualsInPrecision4(rectangleF0.X)) : (IsClearlyLess(rectangleF1.X, rectangleF0.X + rectangleF0.Width) && rectangleF1.Right.GreaterThanInP4(rectangleF0.X));
            bool flag2 = (!(rectangleF1.Width > 0.0)) ? (rectangleF0.X.EqualsInPrecision4(rectangleF1.X) || rectangleF0.Right.EqualsInPrecision4(rectangleF1.X)) : (IsClearlyLess(rectangleF0.X, rectangleF1.X + rectangleF1.Width) && rectangleF0.Right.GreaterThanInP4(rectangleF1.X));
            bool flag3 = (!(rectangleF0.Height > 0.0)) ? (rectangleF1.Y.EqualsInPrecision4(rectangleF0.Y) || rectangleF1.Bottom.EqualsInPrecision4(rectangleF0.Y)) : (IsClearlyLess(rectangleF1.Y, rectangleF0.Y + rectangleF0.Height) && rectangleF1.Bottom.GreaterThanInP4(rectangleF0.Y));
            bool result = (rectangleF1.Height > 0.0) ? IsClearlyLess(rectangleF0.Y, rectangleF1.Y + rectangleF1.Height) : (rectangleF0.Y.EqualsInPrecision4(rectangleF1.Y) || rectangleF0.Bottom.EqualsInPrecision4(rectangleF1.Y));
            return flag && flag2 && flag3 && result;
        }

        private static bool IsClearlyLess(double double_0, double double_1)
        {
            double num = 0.0001;
            double num2 = Math.Floor(double_0 / num);
            double num3 = Math.Floor(double_1 / num);
            return num2 - num3 < -1.0;
        }

        public static bool IsPointInsideRectangle(RectangleTool rectangleTool0, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(rectangleTool0);
            return IsPointInsideRectangle(rectangleTool0.GetBoundingRect(), unitPoint);
        }

        public static bool IsPointInsideRectangleQuick(RectangleTool rectangleTool0, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(rectangleTool0);
            RectangleParameter rectangleParam = rectangleTool0.RectangleParam;
            List<UnitPoint> list =
            [
                rectangleParam.StartPoint,
                rectangleParam.SecondPoint,
                rectangleParam.EndPoint,
                rectangleParam.FirstPoint,
            ];
            List<UnitPoint> list_ = list;
            return ShapeHelper.IsPointInsidePolygon(unitPoint, list_);
        }

        public static bool IsPointInsideRectangle(RectangleF rectangleF0, UnitPoint unitPoint)
        {
            return unitPoint.X >= rectangleF0.Left && unitPoint.X <= rectangleF0.Right && unitPoint.Y >= rectangleF0.Top && unitPoint.Y <= rectangleF0.Bottom;
        }

        public static bool IsPointInsideRectangle(RectangleF rectangleF0, UnitPoint unitPoint, double num)
        {
            return unitPoint.X.GreaterOrEqualsInPrecision(rectangleF0.Left, num) && unitPoint.X.LessOrEqualsInPrecision(rectangleF0.Right, num) && unitPoint.Y.GreaterOrEqualsInPrecision(rectangleF0.Top, num) && unitPoint.Y.LessOrEqualsInPrecision(rectangleF0.Bottom, num);
        }

        public static bool IsPointOnOrInsideRectangle(RectangleF rectangleF0, UnitPoint unitPoint, double num)
        {
            return IsPointInsideRectangle(rectangleF0, unitPoint, num);
        }

        public static IReadOnlyList<UnitPoint> GetBoundingBoxPoints(RectangleF rectangleF0)
        {
            List<UnitPoint> list =
            [
                new UnitPoint(rectangleF0.Left, rectangleF0.Top),
                new UnitPoint(rectangleF0.Left, rectangleF0.Bottom),
                new UnitPoint(rectangleF0.Right, rectangleF0.Top),
                new UnitPoint(rectangleF0.Right, rectangleF0.Bottom),
            ];
            return list;
        }

        public static RectangleF Rotate(double degree, UnitPoint unitPoint, RectangleF rectangleF0)
        {
            List<UnitPoint> rectanglePoints = GetRectanglePoints(rectangleF0);
            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(rectanglePoints[0], unitPoint, degree);
            UnitPoint rotatedPoint2 = PointHelper.GetRotatedPoint(rectanglePoints[1], unitPoint, degree);
            _ = PointHelper.GetRotatedPoint(rectanglePoints[2], unitPoint, degree);
            UnitPoint rotatedPoint3 = PointHelper.GetRotatedPoint(rectanglePoints[3], unitPoint, degree);
            return new RectangleF(rotatedPoint.X, rotatedPoint.Y, rotatedPoint2.X - rotatedPoint.X, rotatedPoint3.Y - rotatedPoint.Y);
        }

        public static List<UnitPoint> GetRectanglePoints(RectangleF rectangleF0)
        {
            UnitPoint item = new(rectangleF0.X, rectangleF0.Y);
            UnitPoint unitPoint = new(rectangleF0.X, rectangleF0.Y + rectangleF0.Height);
            UnitPoint otherUnitPoint = new(rectangleF0.X + rectangleF0.Width, rectangleF0.Y + rectangleF0.Height);
            UnitPoint thirdUnitPoint = new(rectangleF0.X + rectangleF0.Width, rectangleF0.Y);
            List<UnitPoint> list = [item, unitPoint, otherUnitPoint, thirdUnitPoint];
            return list;
        }

        public static RectangleTool GetRectangleTool(RectangleF rectangleF0)
        {
            return RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(rectangleF0.Location), rectangleF0.Width, rectangleF0.Height));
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

        public static RectangleF GetBoundingRectangleIncludingBevel(CAMShapeTool? camshapeTool0)
        {
            if (camshapeTool0 == null)
            {
                return default;
            }
            RectangleF rectangleF = camshapeTool0.BoundingBox;
            if (BevelShapeHelper.HasBevelCloseShape(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
            {
                rectangleF = (camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).BoundingBox;
                if (BevelShapeHelper.IsBevelAppliedOnEdges(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    rectangleF = RectangleF.Union(rectangleF, camshapeTool0.BoundingBox);
                }
            }
            return rectangleF;
        }

        public static RectangleLight GetBoundingRectangleLightIncludingBevel(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            if (BevelShapeHelper.HasBevelCloseShape(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, BevelCuttingType.Bottom))
            {
                RectangleLight rectangleLight = GetBoundingRectangleLight((camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects);
                if (BevelShapeHelper.IsBevelAppliedOnEdges(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer))
                {
                    RectangleLight boundingRectangleLight = GetBoundingRectangleLight(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
                    rectangleLight = RectangleLight.Union(rectangleLight, boundingRectangleLight);
                }
                return rectangleLight;
            }
            return GetBoundingRectangleLight(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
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
