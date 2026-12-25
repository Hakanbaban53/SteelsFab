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
        public static RectangleLight GetBoundingRectangleLight(IReadOnlyList<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count == 0)
            {
                return RectangleLight.Zero;
            }
            IDrawObject drawObject = list0[0];
            UnitPoint unitPoint = drawObject.Minimum();
            UnitPoint unitPoint2 = drawObject.Maximum();
            double xWhole = unitPoint.XWhole;
            double yWhole = unitPoint.YWhole;
            double xWhole2 = unitPoint2.XWhole;
            double yWhole2 = unitPoint2.YWhole;
            for (int i = 1; i < list0.Count; i++)
            {
                drawObject = list0[i];
                UnitPoint unitPoint3 = drawObject.Minimum();
                UnitPoint unitPoint4 = drawObject.Maximum();
                if (unitPoint3.XWhole < xWhole)
                {
                    xWhole = unitPoint3.XWhole;
                }
                if (unitPoint3.YWhole < yWhole)
                {
                    yWhole = unitPoint3.YWhole;
                }
                if (unitPoint4.XWhole > xWhole2)
                {
                    xWhole2 = unitPoint4.XWhole;
                }
                if (unitPoint4.YWhole > yWhole2)
                {
                    yWhole2 = unitPoint4.YWhole;
                }
            }
            return RectangleLight.FromLTRB(xWhole, yWhole, xWhole2, yWhole2);
        }

        public static RectangleLight GetBoundingRectangleLight(CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            return GetBoundingRectangleLight(closeShapeTool0.CloseShapeParam.DrawingObjects);
        }

        public static RectangleLight GetBoundingRectangleLight(IReadOnlyList<CAMShapeTool> list0)
        {
            List<RectangleLight> list_1 = [.. list0.Select(camshapeTool_0 => GetBoundingRectangleLight(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects))];
            return RectangleLight.UnionAll(list_1);
        }

        public static RectangleLight GetBoundingRectangleLightCached(IReadOnlyList<CAMShapeTool> list0)
        {
            List<RectangleLight> list_1 = [.. list0.Select(camshapeTool_0 => RectangleLight.New(camshapeTool_0.CurrentLocation))];
            return RectangleLight.UnionAll(list_1);
        }

        public static RectangleLight GetBoundingRectangleLightCached(IReadOnlyList<CloseShapeTool> list0)
        {
            List<RectangleLight> list_1 = [.. list0.Select(closeShapeTool_0 => RectangleLight.New(closeShapeTool_0.CurrentLocation))];
            return RectangleLight.UnionAll(list_1);
        }

        public static RectangleF GetBoundingRectangle(List<IDrawObject> list0)
        {
            RectangleF rectangleF;
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count > 0)
            {
                List<IDrawObject> list = [.. list0.Where(idrawObject_0 => idrawObject_0.ObjectType is not CommonEnums.EShape.MText and not CommonEnums.EShape.Insert and not CommonEnums.EShape.Text and not CommonEnums.EShape.Dimension)];
                if (list.Count == 0)
                {
                    list = list0;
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

        public static RectangleF GetFullBoundingRectangle(IReadOnlyList<IDrawObject> list0)
        {
            RectangleF rectangleF;
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count > 0)
            {
                List<IDrawObject> list = [.. list0];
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

        public static RectangleF GetBoundingRectangle(IReadOnlyList<CAMShapeTool> list0)
        {
            RectangleF rectangleF;
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count > 0)
            {
                rectangleF = list0[0].BoundingBox;
                for (int i = 1; i < list0.Count; i++)
                {
                    rectangleF = RectangleF.Union(rectangleF, list0[i].BoundingBox);
                }
            }
            else
            {
                rectangleF = default;
            }
            return rectangleF;
        }

        public static RectangleF GetBoundingRectangleCached(IReadOnlyList<CAMShapeTool> list0)
        {
            if (list0 != null && list0.Count != 0)
            {
                RectangleF rectangleF = list0[0].BoundingBox;
                for (int i = 1; i < list0.Count; i++)
                {
                    rectangleF = RectangleF.Union(rectangleF, list0[i].BoundingBox);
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

        public static RectangleF GetBoundingRectangleCached(List<IDrawObject> list0)
        {
            RectangleF rectangleF;
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count > 0)
            {
                List<IDrawObject> list = [.. list0.Where(idrawObject_0 => idrawObject_0.ObjectType is not CommonEnums.EShape.MText and not CommonEnums.EShape.Insert and not CommonEnums.EShape.Text and not CommonEnums.EShape.Dimension)];
                if (list.Count == 0)
                {
                    list = list0;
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

        public static bool IsPointInsideRectangle(RectangleTool rectangleTool0, UnitPoint unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(rectangleTool0);
            return IsPointInsideRectangle(rectangleTool0.GetBoundingRect(), unitPoint0);
        }

        public static bool IsPointInsideRectangleQuick(RectangleTool rectangleTool0, UnitPoint unitPoint0)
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
            return ShapeHelper.IsPointInsidePolygon(unitPoint0, list_);
        }

        public static bool IsPointInsideRectangle(RectangleF rectangleF0, UnitPoint unitPoint0)
        {
            return unitPoint0.X >= rectangleF0.Left && unitPoint0.X <= rectangleF0.Right && unitPoint0.Y >= rectangleF0.Top && unitPoint0.Y <= rectangleF0.Bottom;
        }

        public static bool IsPointInsideRectangle(RectangleF rectangleF0, UnitPoint unitPoint0, double double0)
        {
            return unitPoint0.X.GreaterOrEqualsInPrecision(rectangleF0.Left, double0) && unitPoint0.X.LessOrEqualsInPrecision(rectangleF0.Right, double0) && unitPoint0.Y.GreaterOrEqualsInPrecision(rectangleF0.Top, double0) && unitPoint0.Y.LessOrEqualsInPrecision(rectangleF0.Bottom, double0);
        }

        public static bool IsPointOnOrInsideRectangle(RectangleF rectangleF0, UnitPoint unitPoint0, double double0)
        {
            return IsPointInsideRectangle(rectangleF0, unitPoint0, double0);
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

        public static RectangleF Rotate(double double0, UnitPoint unitPoint0, RectangleF rectangleF0)
        {
            List<UnitPoint> rectanglePoints = GetRectanglePoints(rectangleF0);
            UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(rectanglePoints[0], unitPoint0, double0);
            UnitPoint rotatedPoint2 = PointHelper.GetRotatedPoint(rectanglePoints[1], unitPoint0, double0);
            _ = PointHelper.GetRotatedPoint(rectanglePoints[2], unitPoint0, double0);
            UnitPoint rotatedPoint3 = PointHelper.GetRotatedPoint(rectanglePoints[3], unitPoint0, double0);
            return new RectangleF(rotatedPoint.X, rotatedPoint.Y, rotatedPoint2.X - rotatedPoint.X, rotatedPoint3.Y - rotatedPoint.Y);
        }

        public static List<UnitPoint> GetRectanglePoints(RectangleF rectangleF0)
        {
            UnitPoint item = new(rectangleF0.X, rectangleF0.Y);
            UnitPoint item2 = new(rectangleF0.X, rectangleF0.Y + rectangleF0.Height);
            UnitPoint item3 = new(rectangleF0.X + rectangleF0.Width, rectangleF0.Y + rectangleF0.Height);
            UnitPoint item4 = new(rectangleF0.X + rectangleF0.Width, rectangleF0.Y);
            List<UnitPoint> list = [item, item2, item3, item4];
            return list;
        }

        public static RectangleTool GetRectangleTool(RectangleF rectangleF0)
        {
            return RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(rectangleF0.Location), rectangleF0.Width, rectangleF0.Height));
        }

        public static RectangleF GetBoundingRectangleIncludingBevel(IReadOnlyList<CAMShapeTool> list0)
        {
            if (list0 != null && list0.Count != 0)
            {
                RectangleF rectangleF = RectangleF.Empty;
                {
                    foreach (CAMShapeTool item in list0)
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

        public static RectangleLight GetBoundingRectangleLightCachedIncludingBevel(IReadOnlyList<CAMShapeTool> list0)
        {
            List<RectangleLight> list = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (CAMShapeTool item in list0)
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

        public static RectangleLight GetBoundingRectangleLightCachedIncludingBevel(IReadOnlyList<CloseShapeTool> list0)
        {
            List<RectangleLight> list = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (CloseShapeTool item in list0)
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

        public static RectangleLight GetBoundingRectangleLightIncludingBevel(IReadOnlyList<CAMShapeTool> list0)
        {
            List<RectangleLight> list = [];
            ArgumentNullException.ThrowIfNull(list0);
            foreach (CAMShapeTool item in list0)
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
