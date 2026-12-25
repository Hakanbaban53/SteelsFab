using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class CopyAsArrayHelper
    {

        private static void Smethod0(CloseShapeTool closeShape, UnitPoint unitPoint)
        {
            closeShape.MoveShape(unitPoint, bool0: true);
            closeShape.UpdateMeasurementsAndLocation();
            closeShape.BottomBevelCloseShape?.UpdateMeasurementsAndLocation();
        }

        private static bool Smethod1(List<CloseShapeTool> firstCloseShapes, List<CloseShapeTool> secondCloseShapes)
        {
            return ShapeIntersectionRemovalHelper.IsShapeIntersectionForCopyAsArray(firstCloseShapes, secondCloseShapes);
        }

        public static SizeF GetSizeForCopyAsArray(IEnumerable<CAMShapeTool> ienumerable0, Action? action0 = null)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double verticalScanDistance = configuration.VerticalScanDistance;
            double distanceBetweenShapes = configuration.DistanceBetweenShapes;
            List<CloseShapeTool> list = [.. ienumerable0.Select(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer())];
            bool bool_0 = list.Any(closeShapeTool_0 => BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom));
            List<CloseShapeTool> closeShapes = [.. ienumerable0.Select(camshapeTool_0 =>
            {
                action0?.Invoke();
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(distanceBetweenShapes, bool0: true)
                    ?? throw new InvalidOperationException("The part offset could not be created.");
                if (bool_0 && camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, distanceBetweenShapes, bool3: false);
                }
                return closeShapeTool;
            })];
            RectangleF rectangleF = Smethod7(closeShapes, bool_0);
            RectangleF rectangle = Smethod7(list, bool_0);
            UnitPoint otherUnitPoint = default;
            ref UnitPoint reference = ref otherUnitPoint;
            reference = new UnitPoint(0.0, rectangle.Bottom - rectangleF.Top);
            closeShapes.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, otherUnitPoint);
            });
            rectangleF.Y = rectangle.Bottom;
            List<UnitPoint> unitPoints = [.. list.SelectMany(closeShapeTool_0 => closeShapeTool_0.PolylinePoints)];
            if (bool_0)
            {
                foreach (CloseShapeTool item in list)
                {
                    if (item.BottomBevelCloseShape != null)
                    {
                        unitPoints.AddRange(item.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            List<double> list4 = [.. from result in unitPoints.Select(unitPoint3 => unitPoint3.YWhole).Distinct()
                                  orderby result descending
                                  select result];
            bool flag = false;
            UnitPoint thirdUnitPoint = default;
            for (int num = 0; num < list4.Count; num++)
            {
                action0?.Invoke();
                double num2 = rectangleF.Top - list4[num];
                if (!(num2 < 1.0))
                {
                    ref UnitPoint reference2 = ref thirdUnitPoint;
                    reference2 = new UnitPoint(0.0, 0.0 - num2);
                    closeShapes.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, thirdUnitPoint);
                    });
                    rectangleF.Y -= num2;
                    if (Smethod1(list, closeShapes))
                    {
                        Smethod4(list, closeShapes, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num + 1);
                    num = -1;
                }
            }
            rectangleF = Smethod7(closeShapes, bool_0);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangle);
            double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
            if (flag)
            {
                num3 -= verticalScanDistance;
            }
            int num4 = Convert.ToInt32(Math.Ceiling(rectangle.Height / num3));
            List<CloseShapeTool> otherCloseShapes = [];
            List<CAMShapeTool> camShapes = [];
            UnitPoint fourthUnitPoint = default;
            for (int num5 = 0; num5 < num4; num5++)
            {
                action0?.Invoke();
                ref UnitPoint reference3 = ref fourthUnitPoint;
                reference3 = new UnitPoint(0.0, num3 * num5);
                List<CAMShapeTool> otherCamShapes = [.. ienumerable0.Select(camshapeTool_0 => (CAMShapeTool)camshapeTool_0.Clone())];
                otherCamShapes.ForEach(camshapeTool_0 =>
                {
                    Smethod0(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), fourthUnitPoint);
                });
                camShapes.AddRange(otherCamShapes);
            }
            otherCloseShapes = [.. camShapes.Select(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer())];
            RectangleF otherRectangle = Smethod7(otherCloseShapes, bool_0);
            UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(otherRectangle);
            otherCloseShapes.ForEach(closeShapeTool_0 =>
            {
                action0?.Invoke();
                closeShapeTool_0.RotateShape(90.0, referencePoint);
                if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, referencePoint);
                }
            });
            otherRectangle = Smethod7(otherCloseShapes, bool_0);
            List<CloseShapeTool> thirdCloseShapes = [.. camShapes.Select(camshapeTool_0 =>
            {
                action0?.Invoke();
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(distanceBetweenShapes, bool0: true)
                    ?? throw new InvalidOperationException("The part offset could not be created.");
                if (bool_0 && camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, distanceBetweenShapes, bool3: false);
                }
                return closeShapeTool;
            })];
            RectangleF rectangleF2 = Smethod7(thirdCloseShapes, bool_0);
            ref UnitPoint reference4 = ref otherUnitPoint;
            reference4 = new UnitPoint(0.0, otherRectangle.Bottom - rectangleF2.Top);
            thirdCloseShapes.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, new UnitPoint(0.0, otherRectangle.Height));
            });
            rectangleF2.Y = otherRectangle.Bottom;
            unitPoints = [.. otherCloseShapes.SelectMany(closeShapeTool_0 => closeShapeTool_0.PolylinePoints)];
            if (bool_0)
            {
                foreach (CloseShapeTool closeShape in otherCloseShapes)
                {
                    if (closeShape.BottomBevelCloseShape != null)
                    {
                        unitPoints.AddRange(closeShape.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            list4 = [.. from result in unitPoints.Select(unitPoint3 => unitPoint3.YWhole).Distinct()
                     orderby result descending
                     select result];
            flag = false;
            UnitPoint unitPoint_4 = default;
            for (int num6 = 0; num6 < list4.Count; num6++)
            {
                action0?.Invoke();
                double num7 = rectangleF2.Top - list4[num6];
                if (!(num7 < 1.0))
                {
                    ref UnitPoint reference5 = ref unitPoint_4;
                    reference5 = new UnitPoint(0.0, 0.0 - num7);
                    thirdCloseShapes.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, unitPoint_4);
                    });
                    rectangleF2.Y -= num7;
                    if (Smethod1(otherCloseShapes, thirdCloseShapes))
                    {
                        Smethod4(otherCloseShapes, thirdCloseShapes, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num6 + 1);
                    num6 = -1;
                }
            }
            rectangleF2 = Smethod7(thirdCloseShapes, bool_0);
            UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(otherRectangle);
            double num8 = RectangleHelper.RectangleCenterPoint(rectangleF2).YWhole - unitPoint2.YWhole;
            if (flag)
            {
                num8 -= verticalScanDistance;
            }
            return new SizeF(num8, num3);
        }

        public static SizeF GetSizeForCopyAsArrayCommand(IEnumerable<CAMShapeTool> ienumerable0, Action? action0 = null)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double verticalScanDistance = configuration.VerticalScanDistance;
            double double_ = (configuration.DistanceBetweenShapes / 2.0) - (0.1 * CommonConstants.MMScan);
            List<CloseShapeTool> source = [.. ienumerable0.Select(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer())];
            bool bool_0 = source.Any(closeShapeTool_0 => BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom));
            List<CloseShapeTool> list = [];
            List<CloseShapeTool> closeShapes = [];
            List<CloseShapeTool> otherCloseShapes = [];
            ArgumentNullException.ThrowIfNull(ienumerable0);
            foreach (CAMShapeTool otherCamShape in ienumerable0)
            {
                action0?.Invoke();
                CAMShapeTool cAMShapeTool = (CAMShapeTool)otherCamShape.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_, bool0: true)
                    ?? throw new InvalidOperationException("The part offset could not be created.");
                if (bool_0 && otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_, bool3: false);
                }
                list.Add(closeShapeTool);
                CloseShapeTool item = (CloseShapeTool)closeShapeTool.Clone();
                closeShapes.Add(item);
            }
            RectangleF rectangleF = Smethod7(closeShapes, bool_0);
            RectangleF rectangle = Smethod7(list, bool_0);
            UnitPoint otherUnitPoint = default;
            ref UnitPoint reference = ref otherUnitPoint;
            reference = new UnitPoint(0.0, rectangle.Bottom - rectangleF.Top);
            closeShapes.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, otherUnitPoint);
            });
            rectangleF.Y = rectangle.Bottom;
            List<UnitPoint> unitPoints = [.. list.SelectMany(closeShapeTool_0 => closeShapeTool_0.PolylinePoints)];
            if (bool_0)
            {
                foreach (CloseShapeTool closeShape in list)
                {
                    if (closeShape.BottomBevelCloseShape != null)
                    {
                        unitPoints.AddRange(closeShape.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            List<double> list5 = [.. from result in unitPoints.Select(unitPoint3 => unitPoint3.YWhole).Distinct()
                                  orderby result descending
                                  select result];
            bool flag = false;
            UnitPoint thirdUnitPoint = default;
            for (int num = 0; num < list5.Count; num++)
            {
                action0?.Invoke();
                double num2 = rectangleF.Top - list5[num];
                if (!(num2 < 1.0))
                {
                    ref UnitPoint reference2 = ref thirdUnitPoint;
                    reference2 = new UnitPoint(0.0, 0.0 - num2);
                    closeShapes.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, thirdUnitPoint);
                    });
                    rectangleF.Y -= num2;
                    if (Smethod1(list, closeShapes))
                    {
                        Smethod4(list, closeShapes, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list5.RemoveRange(0, num + 1);
                    num = -1;
                }
            }
            rectangleF = Smethod7(closeShapes, bool_0);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangle);
            double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
            if (flag)
            {
                num3 -= verticalScanDistance;
            }
            int num4 = Convert.ToInt32(Math.Ceiling(rectangle.Height / num3));
            List<CloseShapeTool> thirdCloseShapes = [];
            _ = new List<CAMShapeTool>();
            UnitPoint fourthUnitPoint = default;
            for (int num5 = 0; num5 < num4; num5++)
            {
                action0?.Invoke();
                ref UnitPoint reference3 = ref fourthUnitPoint;
                reference3 = new UnitPoint(0.0, num3 * num5);
                thirdCloseShapes = [.. list.Select(closeShapeTool_0 => (CloseShapeTool)closeShapeTool_0.Clone())];
                thirdCloseShapes.ForEach(closeShapeTool_0 =>
                {
                    Smethod0(closeShapeTool_0, fourthUnitPoint);
                });
            }
            RectangleF otherRectangle = Smethod7(thirdCloseShapes, bool_0);
            UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(otherRectangle);
            thirdCloseShapes.ForEach(closeShapeTool_0 =>
            {
                action0?.Invoke();
                closeShapeTool_0.RotateShape(90.0, referencePoint);
                closeShapeTool_0.ForceUpdate();
                if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, referencePoint);
                    closeShapeTool_0.BottomBevelCloseShape.ForceUpdate();
                }
            });
            otherRectangle = Smethod7(thirdCloseShapes, bool_0);
            otherCloseShapes = [.. thirdCloseShapes.Select(closeShapeTool_0 =>
            {
                action0?.Invoke();
                return (CloseShapeTool)closeShapeTool_0.Clone();
            })];
            RectangleF rectangleF2 = Smethod7(otherCloseShapes, bool_0);
            ref UnitPoint reference4 = ref otherUnitPoint;
            reference4 = new UnitPoint(0.0, otherRectangle.Bottom - rectangleF2.Top);
            otherCloseShapes.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, new UnitPoint(0.0, otherRectangle.Height));
            });
            rectangleF2.Y = otherRectangle.Bottom;
            unitPoints = [.. thirdCloseShapes.SelectMany(closeShapeTool_0 => closeShapeTool_0.PolylinePoints)];
            if (bool_0)
            {
                foreach (CloseShapeTool otherCloseShape in thirdCloseShapes)
                {
                    if (otherCloseShape.BottomBevelCloseShape != null)
                    {
                        unitPoints.AddRange(otherCloseShape.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            list5 = [.. from result in unitPoints.Select(unitPoint3 => unitPoint3.YWhole).Distinct()
                     orderby result descending
                     select result];
            flag = false;
            UnitPoint unitPoint_4 = default;
            for (int num6 = 0; num6 < list5.Count; num6++)
            {
                action0?.Invoke();
                double num7 = rectangleF2.Top - list5[num6];
                if (!(num7 < 1.0))
                {
                    ref UnitPoint reference5 = ref unitPoint_4;
                    reference5 = new UnitPoint(0.0, 0.0 - num7);
                    otherCloseShapes.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, unitPoint_4);
                    });
                    rectangleF2.Y -= num7;
                    if (Smethod1(thirdCloseShapes, otherCloseShapes))
                    {
                        Smethod4(thirdCloseShapes, otherCloseShapes, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list5.RemoveRange(0, num6 + 1);
                    num6 = -1;
                }
            }
            rectangleF2 = Smethod7(otherCloseShapes, bool_0);
            UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(otherRectangle);
            double num8 = RectangleHelper.RectangleCenterPoint(rectangleF2).YWhole - unitPoint2.YWhole;
            if (flag)
            {
                num8 -= verticalScanDistance;
            }
            num8 += 0.2;
            num3 += 0.2;
            return new SizeF(num8, num3);
        }

        public static SizeF GetSizeForCopyAsArraySingleRow(IEnumerable<CAMShapeTool> ienumerable0, Action? action0 = null)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double verticalScanDistance = configuration.VerticalScanDistance;
            double offsetBy = configuration.DistanceBetweenShapes - (0.1 * CommonConstants.MMScan);
            List<CloseShapeTool> list = [.. ienumerable0.Select(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer())];
            bool bool_0 = list.Any(closeShapeTool_0 => BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom));
            List<CloseShapeTool> closeShapes = [.. ienumerable0.Select(camshapeTool_0 =>
            {
                action0?.Invoke();
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(offsetBy, bool0: true)
                    ?? throw new InvalidOperationException("The part offset could not be created.");
                if (bool_0 && camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, offsetBy, bool3: false);
                }
                return closeShapeTool;
            })];
            RectangleF rectangleF = Smethod7(closeShapes, bool_0);
            RectangleF rectangle = Smethod7(list, bool_0);
            UnitPoint otherUnitPoint = default;
            ref UnitPoint reference = ref otherUnitPoint;
            reference = new UnitPoint(0.0, rectangle.Bottom - rectangleF.Top);
            closeShapes.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, otherUnitPoint);
            });
            rectangleF.Y = rectangle.Bottom;
            List<UnitPoint> unitPoints = [.. list.SelectMany(closeShapeTool_0 => closeShapeTool_0.PolylinePoints)];
            if (bool_0)
            {
                foreach (CloseShapeTool item in list)
                {
                    if (item.BottomBevelCloseShape != null)
                    {
                        unitPoints.AddRange(item.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            List<double> list4 = [.. from result in unitPoints.Select(unitPoint3 => unitPoint3.YWhole).Distinct()
                                  orderby result descending
                                  select result];
            bool flag = false;
            UnitPoint thirdUnitPoint = default;
            for (int num = 0; num < list4.Count; num++)
            {
                action0?.Invoke();
                double num2 = rectangleF.Top - list4[num];
                if (!(num2 < 1.0))
                {
                    ref UnitPoint reference2 = ref thirdUnitPoint;
                    reference2 = new UnitPoint(0.0, 0.0 - num2);
                    closeShapes.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, thirdUnitPoint);
                    });
                    rectangleF.Y -= num2;
                    if (Smethod1(list, closeShapes))
                    {
                        Smethod4(list, closeShapes, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num + 1);
                    num = -1;
                }
            }
            rectangleF = Smethod7(closeShapes, bool_0);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangle);
            double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
            if (flag)
            {
                num3 -= verticalScanDistance;
            }
            int num4 = 1;
            List<CloseShapeTool> otherCloseShapes = [];
            List<CAMShapeTool> camShapes = [];
            UnitPoint fourthUnitPoint = default;
            for (int num5 = 0; num5 < num4; num5++)
            {
                action0?.Invoke();
                ref UnitPoint reference3 = ref fourthUnitPoint;
                reference3 = new UnitPoint(0.0, num3 * num5);
                List<CAMShapeTool> otherCamShapes = [.. ienumerable0.Select(camshapeTool_0 => (CAMShapeTool)camshapeTool_0.Clone())];
                otherCamShapes.ForEach(camshapeTool_0 =>
                {
                    Smethod0(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), fourthUnitPoint);
                });
                camShapes.AddRange(otherCamShapes);
            }
            otherCloseShapes = [.. camShapes.Select(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer())];
            RectangleF otherRectangle = Smethod7(otherCloseShapes, bool_0);
            UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(otherRectangle);
            otherCloseShapes.ForEach(closeShapeTool_0 =>
            {
                action0?.Invoke();
                closeShapeTool_0.RotateShape(90.0, referencePoint);
                closeShapeTool_0.ForceUpdate();
                if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, referencePoint);
                    closeShapeTool_0.BottomBevelCloseShape.ForceUpdate();
                }
            });
            otherRectangle = Smethod7(otherCloseShapes, bool_0);
            List<CloseShapeTool> thirdCloseShapes = [.. camShapes.Select(camshapeTool_0 =>
            {
                action0?.Invoke();
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(offsetBy, bool0: true)
                    ?? throw new InvalidOperationException("The part offset could not be created.");
                if (bool_0 && camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, offsetBy, bool3: false);
                }
                return closeShapeTool;
            })];
            RectangleF rectangleF2 = Smethod7(thirdCloseShapes, bool_0);
            ref UnitPoint reference4 = ref otherUnitPoint;
            reference4 = new UnitPoint(0.0, otherRectangle.Bottom - rectangleF2.Top);
            thirdCloseShapes.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, new UnitPoint(0.0, otherRectangle.Height));
            });
            rectangleF2.Y = otherRectangle.Bottom;
            unitPoints = [.. otherCloseShapes.SelectMany(closeShapeTool_0 => closeShapeTool_0.PolylinePoints)];
            if (bool_0)
            {
                foreach (CloseShapeTool closeShape in otherCloseShapes)
                {
                    if (closeShape.BottomBevelCloseShape != null)
                    {
                        unitPoints.AddRange(closeShape.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            list4 = [.. from result in unitPoints.Select(unitPoint3 => unitPoint3.YWhole).Distinct()
                     orderby result descending
                     select result];
            flag = false;
            UnitPoint unitPoint_4 = default;
            for (int num6 = 0; num6 < list4.Count; num6++)
            {
                action0?.Invoke();
                double num7 = rectangleF2.Top - list4[num6];
                if (!(num7 < 1.0))
                {
                    ref UnitPoint reference5 = ref unitPoint_4;
                    reference5 = new UnitPoint(0.0, 0.0 - num7);
                    thirdCloseShapes.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, unitPoint_4);
                    });
                    rectangleF2.Y -= num7;
                    if (Smethod1(otherCloseShapes, thirdCloseShapes))
                    {
                        Smethod4(otherCloseShapes, thirdCloseShapes, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num6 + 1);
                    num6 = -1;
                }
            }
            rectangleF2 = Smethod7(thirdCloseShapes, bool_0);
            UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(otherRectangle);
            double num8 = RectangleHelper.RectangleCenterPoint(rectangleF2).YWhole - unitPoint2.YWhole;
            if (flag)
            {
                num8 -= verticalScanDistance;
            }
            num8 += 0.2;
            num3 += 0.2;
            return new SizeF(num8, num3);
        }

        private static void Smethod4(List<CloseShapeTool> firstCloseShapes, List<CloseShapeTool> closeShapes, double verticalScanDistance, bool bool_0)
        {
            double num = Smethod5(firstCloseShapes, closeShapes, verticalScanDistance);
            if (bool_0)
            {
                List<CloseShapeTool> otherFirstCloseShapes = [.. from closeShapeTool_0 in firstCloseShapes
                                               where closeShapeTool_0.BottomBevelCloseShape != null
                                               select closeShapeTool_0.BottomBevelCloseShape];
                List<CloseShapeTool> list = [.. from closeShapeTool_0 in closeShapes
                                             where closeShapeTool_0.BottomBevelCloseShape != null
                                             select closeShapeTool_0.BottomBevelCloseShape];
                if (num > 0.0)
                {
                    Smethod6(list, num, verticalScanDistance);
                }
                num = Smethod5(firstCloseShapes, list, verticalScanDistance);
                if (num > 0.0)
                {
                    Smethod6(closeShapes, num, verticalScanDistance);
                }
                num = Smethod5(otherFirstCloseShapes, closeShapes, verticalScanDistance);
                if (num > 0.0)
                {
                    Smethod6(list, num, verticalScanDistance);
                }
                num = Smethod5(otherFirstCloseShapes, list, verticalScanDistance);
                if (num > 0.0)
                {
                    Smethod6(closeShapes, num, verticalScanDistance);
                }
            }
        }

        private static double Smethod5(List<CloseShapeTool> firstCloseShapes, List<CloseShapeTool> secondCloseShapes, double verticalScanDistance)
        {
            double num = 0.0;
            for (int i = 0; i < secondCloseShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool_ = secondCloseShapes[i];
                for (int j = 0; j < firstCloseShapes.Count; j++)
                {
                    CloseShapeTool closeShape = firstCloseShapes[j];
                    ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShape, closeShapeTool_);
                    if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                    {
                        while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                        {
                            Smethod6(secondCloseShapes, shapeIntersectionResult.VerticalDistance, verticalScanDistance);
                            num += (shapeIntersectionResult.VerticalDistance < verticalScanDistance) ? verticalScanDistance : shapeIntersectionResult.VerticalDistance;
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShape, closeShapeTool_);
                        }
                        i = -1;
                    }
                }
            }
            return num;
        }

        private static void Smethod6(List<CloseShapeTool> closeShapes, double num, double verticalScanDistance)
        {
            double double_2 = (num < verticalScanDistance) ? verticalScanDistance : num;
            closeShapes.ForEach(closeShape =>
            {
                closeShape.MoveShape(new UnitPoint(0.0, double_2));
                closeShape.UpdateMeasurementsAndLocation();
            });
        }

        private static RectangleF Smethod7(List<CloseShapeTool> closeShapes, bool bool_0)
        {
            RectangleF rectangleF = closeShapes[0].CurrentLocation;
            for (int i = 1; i < closeShapes.Count; i++)
            {
                rectangleF = RectangleF.Union(rectangleF, closeShapes[i].CurrentLocation);
            }
            if (bool_0)
            {
                for (int j = 0; j < closeShapes.Count; j++)
                {
                    if (closeShapes[j].BottomBevelCloseShape is { } bottomBevelCloseShape)
                    {
                        rectangleF = RectangleF.Union(rectangleF, bottomBevelCloseShape.CurrentLocation);
                    }
                }
            }
            return rectangleF;
        }
    }
}
