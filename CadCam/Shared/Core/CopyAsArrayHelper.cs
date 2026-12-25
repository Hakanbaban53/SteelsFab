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
            List<CloseShapeTool> list2 = [.. ienumerable0.Select(camshapeTool_0 =>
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
            RectangleF rectangleF = Smethod7(list2, bool_0);
            RectangleF rectangleF_1 = Smethod7(list, bool_0);
            UnitPoint unitPoint_0 = default;
            ref UnitPoint reference = ref unitPoint_0;
            reference = new UnitPoint(0.0, rectangleF_1.Bottom - rectangleF.Top);
            list2.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, unitPoint_0);
            });
            rectangleF.Y = rectangleF_1.Bottom;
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
            UnitPoint unitPoint_1 = default;
            for (int num = 0; num < list4.Count; num++)
            {
                action0?.Invoke();
                double num2 = rectangleF.Top - list4[num];
                if (!(num2 < 1.0))
                {
                    ref UnitPoint reference2 = ref unitPoint_1;
                    reference2 = new UnitPoint(0.0, 0.0 - num2);
                    list2.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, unitPoint_1);
                    });
                    rectangleF.Y -= num2;
                    if (Smethod1(list, list2))
                    {
                        Smethod4(list, list2, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num + 1);
                    num = -1;
                }
            }
            rectangleF = Smethod7(list2, bool_0);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_1);
            double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
            if (flag)
            {
                num3 -= verticalScanDistance;
            }
            int num4 = Convert.ToInt32(Math.Ceiling(rectangleF_1.Height / num3));
            List<CloseShapeTool> list5 = [];
            List<CAMShapeTool> list6 = [];
            UnitPoint unitPoint_2 = default;
            for (int num5 = 0; num5 < num4; num5++)
            {
                action0?.Invoke();
                ref UnitPoint reference3 = ref unitPoint_2;
                reference3 = new UnitPoint(0.0, num3 * num5);
                List<CAMShapeTool> list7 = [.. ienumerable0.Select(camshapeTool_0 => (CAMShapeTool)camshapeTool_0.Clone())];
                list7.ForEach(camshapeTool_0 =>
                {
                    Smethod0(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), unitPoint_2);
                });
                list6.AddRange(list7);
            }
            list5 = [.. list6.Select(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer())];
            RectangleF rectangleF_2 = Smethod7(list5, bool_0);
            UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(rectangleF_2);
            list5.ForEach(closeShapeTool_0 =>
            {
                action0?.Invoke();
                closeShapeTool_0.RotateShape(90.0, referencePoint);
                if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, referencePoint);
                }
            });
            rectangleF_2 = Smethod7(list5, bool_0);
            List<CloseShapeTool> list8 = [.. list6.Select(camshapeTool_0 =>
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
            RectangleF rectangleF2 = Smethod7(list8, bool_0);
            ref UnitPoint reference4 = ref unitPoint_0;
            reference4 = new UnitPoint(0.0, rectangleF_2.Bottom - rectangleF2.Top);
            list8.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_2.Height));
            });
            rectangleF2.Y = rectangleF_2.Bottom;
            unitPoints = [.. list5.SelectMany(closeShapeTool_0 => closeShapeTool_0.PolylinePoints)];
            if (bool_0)
            {
                foreach (CloseShapeTool item2 in list5)
                {
                    if (item2.BottomBevelCloseShape != null)
                    {
                        unitPoints.AddRange(item2.BottomBevelCloseShape.PolylinePoints);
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
                    list8.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, unitPoint_4);
                    });
                    rectangleF2.Y -= num7;
                    if (Smethod1(list5, list8))
                    {
                        Smethod4(list5, list8, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num6 + 1);
                    num6 = -1;
                }
            }
            rectangleF2 = Smethod7(list8, bool_0);
            UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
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
            List<CloseShapeTool> source = [.. ienumerable0.Select(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer())];
            bool bool_0 = source.Any(closeShapeTool_0 => BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom));
            List<CloseShapeTool> list = [];
            List<CloseShapeTool> list2 = [];
            List<CloseShapeTool> list3 = [];
            ArgumentNullException.ThrowIfNull(ienumerable0);
            foreach (CAMShapeTool item2 in ienumerable0)
            {
                action0?.Invoke();
                CAMShapeTool cAMShapeTool = (CAMShapeTool)item2.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_, bool0: true)
                    ?? throw new InvalidOperationException("The part offset could not be created.");
                if (bool_0 && item2.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_, bool3: false);
                }
                list.Add(closeShapeTool);
                CloseShapeTool item = (CloseShapeTool)closeShapeTool.Clone();
                list2.Add(item);
            }
            RectangleF rectangleF = Smethod7(list2, bool_0);
            RectangleF rectangleF_1 = Smethod7(list, bool_0);
            UnitPoint unitPoint_0 = default;
            ref UnitPoint reference = ref unitPoint_0;
            reference = new UnitPoint(0.0, rectangleF_1.Bottom - rectangleF.Top);
            list2.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, unitPoint_0);
            });
            rectangleF.Y = rectangleF_1.Bottom;
            List<UnitPoint> unitPoints = [.. list.SelectMany(closeShapeTool_0 => closeShapeTool_0.PolylinePoints)];
            if (bool_0)
            {
                foreach (CloseShapeTool item3 in list)
                {
                    if (item3.BottomBevelCloseShape != null)
                    {
                        unitPoints.AddRange(item3.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            List<double> list5 = [.. from result in unitPoints.Select(unitPoint3 => unitPoint3.YWhole).Distinct()
                                  orderby result descending
                                  select result];
            bool flag = false;
            UnitPoint unitPoint_1 = default;
            for (int num = 0; num < list5.Count; num++)
            {
                action0?.Invoke();
                double num2 = rectangleF.Top - list5[num];
                if (!(num2 < 1.0))
                {
                    ref UnitPoint reference2 = ref unitPoint_1;
                    reference2 = new UnitPoint(0.0, 0.0 - num2);
                    list2.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, unitPoint_1);
                    });
                    rectangleF.Y -= num2;
                    if (Smethod1(list, list2))
                    {
                        Smethod4(list, list2, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list5.RemoveRange(0, num + 1);
                    num = -1;
                }
            }
            rectangleF = Smethod7(list2, bool_0);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_1);
            double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
            if (flag)
            {
                num3 -= verticalScanDistance;
            }
            int num4 = Convert.ToInt32(Math.Ceiling(rectangleF_1.Height / num3));
            List<CloseShapeTool> list6 = [];
            _ = new List<CAMShapeTool>();
            UnitPoint unitPoint_2 = default;
            for (int num5 = 0; num5 < num4; num5++)
            {
                action0?.Invoke();
                ref UnitPoint reference3 = ref unitPoint_2;
                reference3 = new UnitPoint(0.0, num3 * num5);
                list6 = [.. list.Select(closeShapeTool_0 => (CloseShapeTool)closeShapeTool_0.Clone())];
                list6.ForEach(closeShapeTool_0 =>
                {
                    Smethod0(closeShapeTool_0, unitPoint_2);
                });
            }
            RectangleF rectangleF_2 = Smethod7(list6, bool_0);
            UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(rectangleF_2);
            list6.ForEach(closeShapeTool_0 =>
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
            rectangleF_2 = Smethod7(list6, bool_0);
            list3 = [.. list6.Select(closeShapeTool_0 =>
            {
                action0?.Invoke();
                return (CloseShapeTool)closeShapeTool_0.Clone();
            })];
            RectangleF rectangleF2 = Smethod7(list3, bool_0);
            ref UnitPoint reference4 = ref unitPoint_0;
            reference4 = new UnitPoint(0.0, rectangleF_2.Bottom - rectangleF2.Top);
            list3.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_2.Height));
            });
            rectangleF2.Y = rectangleF_2.Bottom;
            unitPoints = [.. list6.SelectMany(closeShapeTool_0 => closeShapeTool_0.PolylinePoints)];
            if (bool_0)
            {
                foreach (CloseShapeTool item4 in list6)
                {
                    if (item4.BottomBevelCloseShape != null)
                    {
                        unitPoints.AddRange(item4.BottomBevelCloseShape.PolylinePoints);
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
                    list3.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, unitPoint_4);
                    });
                    rectangleF2.Y -= num7;
                    if (Smethod1(list6, list3))
                    {
                        Smethod4(list6, list3, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list5.RemoveRange(0, num6 + 1);
                    num6 = -1;
                }
            }
            rectangleF2 = Smethod7(list3, bool_0);
            UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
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
            List<CloseShapeTool> list2 = [.. ienumerable0.Select(camshapeTool_0 =>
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
            RectangleF rectangleF = Smethod7(list2, bool_0);
            RectangleF rectangleF_1 = Smethod7(list, bool_0);
            UnitPoint unitPoint_0 = default;
            ref UnitPoint reference = ref unitPoint_0;
            reference = new UnitPoint(0.0, rectangleF_1.Bottom - rectangleF.Top);
            list2.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, unitPoint_0);
            });
            rectangleF.Y = rectangleF_1.Bottom;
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
            UnitPoint unitPoint_1 = default;
            for (int num = 0; num < list4.Count; num++)
            {
                action0?.Invoke();
                double num2 = rectangleF.Top - list4[num];
                if (!(num2 < 1.0))
                {
                    ref UnitPoint reference2 = ref unitPoint_1;
                    reference2 = new UnitPoint(0.0, 0.0 - num2);
                    list2.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, unitPoint_1);
                    });
                    rectangleF.Y -= num2;
                    if (Smethod1(list, list2))
                    {
                        Smethod4(list, list2, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num + 1);
                    num = -1;
                }
            }
            rectangleF = Smethod7(list2, bool_0);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_1);
            double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
            if (flag)
            {
                num3 -= verticalScanDistance;
            }
            int num4 = 1;
            List<CloseShapeTool> list5 = [];
            List<CAMShapeTool> list6 = [];
            UnitPoint unitPoint_2 = default;
            for (int num5 = 0; num5 < num4; num5++)
            {
                action0?.Invoke();
                ref UnitPoint reference3 = ref unitPoint_2;
                reference3 = new UnitPoint(0.0, num3 * num5);
                List<CAMShapeTool> list7 = [.. ienumerable0.Select(camshapeTool_0 => (CAMShapeTool)camshapeTool_0.Clone())];
                list7.ForEach(camshapeTool_0 =>
                {
                    Smethod0(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), unitPoint_2);
                });
                list6.AddRange(list7);
            }
            list5 = [.. list6.Select(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer())];
            RectangleF rectangleF_2 = Smethod7(list5, bool_0);
            UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(rectangleF_2);
            list5.ForEach(closeShapeTool_0 =>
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
            rectangleF_2 = Smethod7(list5, bool_0);
            List<CloseShapeTool> list8 = [.. list6.Select(camshapeTool_0 =>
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
            RectangleF rectangleF2 = Smethod7(list8, bool_0);
            ref UnitPoint reference4 = ref unitPoint_0;
            reference4 = new UnitPoint(0.0, rectangleF_2.Bottom - rectangleF2.Top);
            list8.ForEach(closeShapeTool_0 =>
            {
                Smethod0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_2.Height));
            });
            rectangleF2.Y = rectangleF_2.Bottom;
            unitPoints = [.. list5.SelectMany(closeShapeTool_0 => closeShapeTool_0.PolylinePoints)];
            if (bool_0)
            {
                foreach (CloseShapeTool item2 in list5)
                {
                    if (item2.BottomBevelCloseShape != null)
                    {
                        unitPoints.AddRange(item2.BottomBevelCloseShape.PolylinePoints);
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
                    list8.ForEach(closeShapeTool_0 =>
                    {
                        Smethod0(closeShapeTool_0, unitPoint_4);
                    });
                    rectangleF2.Y -= num7;
                    if (Smethod1(list5, list8))
                    {
                        Smethod4(list5, list8, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num6 + 1);
                    num6 = -1;
                }
            }
            rectangleF2 = Smethod7(list8, bool_0);
            UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
            double num8 = RectangleHelper.RectangleCenterPoint(rectangleF2).YWhole - unitPoint2.YWhole;
            if (flag)
            {
                num8 -= verticalScanDistance;
            }
            num8 += 0.2;
            num3 += 0.2;
            return new SizeF(num8, num3);
        }

        private static void Smethod4(List<CloseShapeTool> list_0, List<CloseShapeTool> closeShapes, double verticalScanDistance, bool bool_0)
        {
            double num = Smethod5(list_0, closeShapes, verticalScanDistance);
            if (bool_0)
            {
                List<CloseShapeTool> list_2 = [.. from closeShapeTool_0 in list_0
                                               where closeShapeTool_0.BottomBevelCloseShape != null
                                               select closeShapeTool_0.BottomBevelCloseShape];
                List<CloseShapeTool> list = [.. from closeShapeTool_0 in closeShapes
                                             where closeShapeTool_0.BottomBevelCloseShape != null
                                             select closeShapeTool_0.BottomBevelCloseShape];
                if (num > 0.0)
                {
                    Smethod6(list, num, verticalScanDistance);
                }
                num = Smethod5(list_0, list, verticalScanDistance);
                if (num > 0.0)
                {
                    Smethod6(closeShapes, num, verticalScanDistance);
                }
                num = Smethod5(list_2, closeShapes, verticalScanDistance);
                if (num > 0.0)
                {
                    Smethod6(list, num, verticalScanDistance);
                }
                num = Smethod5(list_2, list, verticalScanDistance);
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
