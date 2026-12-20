using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class CopyAsArrayHelper
    {
        [CompilerGenerated]
        private sealed class Class1497
        {
            private sealed class Class1498
            {

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(CloseShapeTool closeShapeTool_1)
                {
                    return closeShapeTool_0.CompareContour(closeShapeTool_1) == ContourRelation.Disjoint;
                }
            }

            public List<CloseShapeTool> list_0;

            public bool method_0(CloseShapeTool closeShapeTool_0)
            {
                return list_0.All((CloseShapeTool closeShapeTool) => closeShapeTool_0.CompareContour(closeShapeTool) == ContourRelation.Disjoint);
            }
        }

        private static void smethod_0(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0)
        {
            closeShapeTool_0.MoveShape(unitPoint_0, bool_0: true);
            closeShapeTool_0.UpdateMeasurementsAndLocation();
            if (closeShapeTool_0.BottomBevelCloseShape != null)
            {
                closeShapeTool_0.BottomBevelCloseShape.UpdateMeasurementsAndLocation();
            }
        }

        private static bool smethod_1(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1)
        {
            return ShapeIntersectionRemovalHelper.IsShapeIntersectionForCopyAsArray(list_0, list_1);
        }

        public static SizeF GetSizeForCopyAsArray(IEnumerable<CAMShapeTool> ienumerable_0, RectangleF rectangleF_0, Action action_0 = null)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double verticalScanDistance = configuration.VerticalScanDistance;
            double double_0 = configuration.DistanceBetweenShapes;
            List<CloseShapeTool> list = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
            bool bool_0 = list.Any((CloseShapeTool closeShapeTool_0) => BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom));
            List<CloseShapeTool> list2 = ienumerable_0.Select((CAMShapeTool camshapeTool_0) =>
            {
                if (action_0 != null)
                {
                    action_0();
                }
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
                if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
                }
                return closeShapeTool;
            }).ToList();
            RectangleF rectangleF = smethod_7(list2, bool_0);
            RectangleF rectangleF_1 = smethod_7(list, bool_0);
            UnitPoint unitPoint_0 = default;
            ref UnitPoint reference = ref unitPoint_0;
            reference = new UnitPoint(0.0, rectangleF_1.Bottom - rectangleF.Top);
            list2.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                smethod_0(closeShapeTool_0, unitPoint_0);
            });
            rectangleF.Y = rectangleF_1.Bottom;
            List<UnitPoint> list3 = list.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
            if (bool_0)
            {
                foreach (CloseShapeTool item in list)
                {
                    if (item.BottomBevelCloseShape != null)
                    {
                        list3.AddRange(item.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            List<double> list4 = (from result in list3.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
                                  orderby result descending
                                  select result).ToList();
            bool flag = false;
            UnitPoint unitPoint_1 = default;
            for (int num = 0; num < list4.Count; num++)
            {
                if (action_0 != null)
                {
                    action_0();
                }
                double num2 = rectangleF.Top - list4[num];
                if (!(num2 < 1.0))
                {
                    ref UnitPoint reference2 = ref unitPoint_1;
                    reference2 = new UnitPoint(0.0, 0.0 - num2);
                    list2.ForEach((CloseShapeTool closeShapeTool_0) =>
                    {
                        smethod_0(closeShapeTool_0, unitPoint_1);
                    });
                    rectangleF.Y -= num2;
                    if (smethod_1(list, list2))
                    {
                        smethod_4(list, list2, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num + 1);
                    num = -1;
                }
            }
            rectangleF = smethod_7(list2, bool_0);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_1);
            double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
            if (flag)
            {
                num3 -= verticalScanDistance;
            }
            int num4 = Convert.ToInt32(Math.Ceiling(rectangleF_1.Height / num3));
            List<CloseShapeTool> list5 = new();
            List<CAMShapeTool> list6 = new();
            UnitPoint unitPoint_2 = default;
            for (int num5 = 0; num5 < num4; num5++)
            {
                if (action_0 != null)
                {
                    action_0();
                }
                ref UnitPoint reference3 = ref unitPoint_2;
                reference3 = new UnitPoint(0.0, num3 * num5);
                List<CAMShapeTool> list7 = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.Clone() as CAMShapeTool).ToList();
                list7.ForEach((CAMShapeTool camshapeTool_0) =>
                {
                    smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_2);
                });
                list6.AddRange(list7);
            }
            list5 = list6.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
            RectangleF rectangleF_2 = smethod_7(list5, bool_0);
            UnitPoint unitPoint_3 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
            list5.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                if (action_0 != null)
                {
                    action_0();
                }
                closeShapeTool_0.RotateShape(90.0, unitPoint_3);
                if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, unitPoint_3);
                }
            });
            rectangleF_2 = smethod_7(list5, bool_0);
            List<CloseShapeTool> list8 = list6.Select((CAMShapeTool camshapeTool_0) =>
            {
                if (action_0 != null)
                {
                    action_0();
                }
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
                if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
                }
                return closeShapeTool;
            }).ToList();
            RectangleF rectangleF2 = smethod_7(list8, bool_0);
            ref UnitPoint reference4 = ref unitPoint_0;
            reference4 = new UnitPoint(0.0, rectangleF_2.Bottom - rectangleF2.Top);
            list8.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                smethod_0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_2.Height));
            });
            rectangleF2.Y = rectangleF_2.Bottom;
            list3 = list5.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
            if (bool_0)
            {
                foreach (CloseShapeTool item2 in list5)
                {
                    if (item2.BottomBevelCloseShape != null)
                    {
                        list3.AddRange(item2.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            list4 = (from result in list3.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
                     orderby result descending
                     select result).ToList();
            flag = false;
            UnitPoint unitPoint_4 = default;
            for (int num6 = 0; num6 < list4.Count; num6++)
            {
                if (action_0 != null)
                {
                    action_0();
                }
                double num7 = rectangleF2.Top - list4[num6];
                if (!(num7 < 1.0))
                {
                    ref UnitPoint reference5 = ref unitPoint_4;
                    reference5 = new UnitPoint(0.0, 0.0 - num7);
                    list8.ForEach((CloseShapeTool closeShapeTool_0) =>
                    {
                        smethod_0(closeShapeTool_0, unitPoint_4);
                    });
                    rectangleF2.Y -= num7;
                    if (smethod_1(list5, list8))
                    {
                        smethod_4(list5, list8, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num6 + 1);
                    num6 = -1;
                }
            }
            rectangleF2 = smethod_7(list8, bool_0);
            UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
            double num8 = RectangleHelper.RectangleCenterPoint(rectangleF2).YWhole - unitPoint2.YWhole;
            if (flag)
            {
                num8 -= verticalScanDistance;
            }
            return new SizeF(num8, num3);
        }

        public static SizeF GetSizeForCopyAsArrayCommand(IEnumerable<CAMShapeTool> ienumerable_0, RectangleF rectangleF_0, Action action_0 = null)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double verticalScanDistance = configuration.VerticalScanDistance;
            double double_ = configuration.DistanceBetweenShapes / 2.0 - 0.1 * CommonConstants.MMScan;
            List<CloseShapeTool> source = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
            bool bool_0 = source.Any((CloseShapeTool closeShapeTool_0) => BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom));
            List<CloseShapeTool> list = new();
            List<CloseShapeTool> list2 = new();
            List<CloseShapeTool> list3 = new();
            foreach (CAMShapeTool item2 in ienumerable_0)
            {
                if (action_0 != null)
                {
                    action_0();
                }
                CAMShapeTool cAMShapeTool = (CAMShapeTool)item2.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_, bool_0: true);
                if (bool_0 && item2.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_, bool_3: false);
                }
                list.Add(closeShapeTool);
                CloseShapeTool item = (CloseShapeTool)closeShapeTool.Clone();
                list2.Add(item);
            }
            RectangleF rectangleF = smethod_7(list2, bool_0);
            RectangleF rectangleF_1 = smethod_7(list, bool_0);
            UnitPoint unitPoint_0 = default;
            ref UnitPoint reference = ref unitPoint_0;
            reference = new UnitPoint(0.0, rectangleF_1.Bottom - rectangleF.Top);
            list2.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                smethod_0(closeShapeTool_0, unitPoint_0);
            });
            rectangleF.Y = rectangleF_1.Bottom;
            List<UnitPoint> list4 = list.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
            if (bool_0)
            {
                foreach (CloseShapeTool item3 in list)
                {
                    if (item3.BottomBevelCloseShape != null)
                    {
                        list4.AddRange(item3.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            List<double> list5 = (from result in list4.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
                                  orderby result descending
                                  select result).ToList();
            bool flag = false;
            UnitPoint unitPoint_1 = default;
            for (int num = 0; num < list5.Count; num++)
            {
                if (action_0 != null)
                {
                    action_0();
                }
                double num2 = rectangleF.Top - list5[num];
                if (!(num2 < 1.0))
                {
                    ref UnitPoint reference2 = ref unitPoint_1;
                    reference2 = new UnitPoint(0.0, 0.0 - num2);
                    list2.ForEach((CloseShapeTool closeShapeTool_0) =>
                    {
                        smethod_0(closeShapeTool_0, unitPoint_1);
                    });
                    rectangleF.Y -= num2;
                    if (smethod_1(list, list2))
                    {
                        smethod_4(list, list2, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list5.RemoveRange(0, num + 1);
                    num = -1;
                }
            }
            rectangleF = smethod_7(list2, bool_0);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_1);
            double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
            if (flag)
            {
                num3 -= verticalScanDistance;
            }
            int num4 = Convert.ToInt32(Math.Ceiling(rectangleF_1.Height / num3));
            List<CloseShapeTool> list6 = new();
            new List<CAMShapeTool>();
            UnitPoint unitPoint_2 = default;
            for (int num5 = 0; num5 < num4; num5++)
            {
                if (action_0 != null)
                {
                    action_0();
                }
                ref UnitPoint reference3 = ref unitPoint_2;
                reference3 = new UnitPoint(0.0, num3 * num5);
                list6 = list.Select((CloseShapeTool closeShapeTool_0) => (CloseShapeTool)closeShapeTool_0.Clone()).ToList();
                list6.ForEach((CloseShapeTool closeShapeTool_0) =>
                {
                    smethod_0(closeShapeTool_0, unitPoint_2);
                });
            }
            RectangleF rectangleF_2 = smethod_7(list6, bool_0);
            UnitPoint unitPoint_3 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
            list6.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                if (action_0 != null)
                {
                    action_0();
                }
                closeShapeTool_0.RotateShape(90.0, unitPoint_3);
                closeShapeTool_0.ForceUpdate();
                if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, unitPoint_3);
                    closeShapeTool_0.BottomBevelCloseShape.ForceUpdate();
                }
            });
            rectangleF_2 = smethod_7(list6, bool_0);
            list3 = list6.Select((CloseShapeTool closeShapeTool_0) =>
            {
                if (action_0 != null)
                {
                    action_0();
                }
                return (CloseShapeTool)closeShapeTool_0.Clone();
            }).ToList();
            RectangleF rectangleF2 = smethod_7(list3, bool_0);
            ref UnitPoint reference4 = ref unitPoint_0;
            reference4 = new UnitPoint(0.0, rectangleF_2.Bottom - rectangleF2.Top);
            list3.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                smethod_0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_2.Height));
            });
            rectangleF2.Y = rectangleF_2.Bottom;
            list4 = list6.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
            if (bool_0)
            {
                foreach (CloseShapeTool item4 in list6)
                {
                    if (item4.BottomBevelCloseShape != null)
                    {
                        list4.AddRange(item4.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            list5 = (from result in list4.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
                     orderby result descending
                     select result).ToList();
            flag = false;
            UnitPoint unitPoint_4 = default;
            for (int num6 = 0; num6 < list5.Count; num6++)
            {
                if (action_0 != null)
                {
                    action_0();
                }
                double num7 = rectangleF2.Top - list5[num6];
                if (!(num7 < 1.0))
                {
                    ref UnitPoint reference5 = ref unitPoint_4;
                    reference5 = new UnitPoint(0.0, 0.0 - num7);
                    list3.ForEach((CloseShapeTool closeShapeTool_0) =>
                    {
                        smethod_0(closeShapeTool_0, unitPoint_4);
                    });
                    rectangleF2.Y -= num7;
                    if (smethod_1(list6, list3))
                    {
                        smethod_4(list6, list3, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list5.RemoveRange(0, num6 + 1);
                    num6 = -1;
                }
            }
            rectangleF2 = smethod_7(list3, bool_0);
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

        public static SizeF GetSizeForCopyAsArraySingleRow(IEnumerable<CAMShapeTool> ienumerable_0, RectangleF rectangleF_0, Action action_0 = null)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double verticalScanDistance = configuration.VerticalScanDistance;
            double double_0 = configuration.DistanceBetweenShapes - 0.1 * CommonConstants.MMScan;
            List<CloseShapeTool> list = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
            bool bool_0 = list.Any((CloseShapeTool closeShapeTool_0) => BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom));
            List<CloseShapeTool> list2 = ienumerable_0.Select((CAMShapeTool camshapeTool_0) =>
            {
                if (action_0 != null)
                {
                    action_0();
                }
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
                if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
                }
                return closeShapeTool;
            }).ToList();
            RectangleF rectangleF = smethod_7(list2, bool_0);
            RectangleF rectangleF_1 = smethod_7(list, bool_0);
            UnitPoint unitPoint_0 = default;
            ref UnitPoint reference = ref unitPoint_0;
            reference = new UnitPoint(0.0, rectangleF_1.Bottom - rectangleF.Top);
            list2.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                smethod_0(closeShapeTool_0, unitPoint_0);
            });
            rectangleF.Y = rectangleF_1.Bottom;
            List<UnitPoint> list3 = list.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
            if (bool_0)
            {
                foreach (CloseShapeTool item in list)
                {
                    if (item.BottomBevelCloseShape != null)
                    {
                        list3.AddRange(item.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            List<double> list4 = (from result in list3.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
                                  orderby result descending
                                  select result).ToList();
            bool flag = false;
            UnitPoint unitPoint_1 = default;
            for (int num = 0; num < list4.Count; num++)
            {
                if (action_0 != null)
                {
                    action_0();
                }
                double num2 = rectangleF.Top - list4[num];
                if (!(num2 < 1.0))
                {
                    ref UnitPoint reference2 = ref unitPoint_1;
                    reference2 = new UnitPoint(0.0, 0.0 - num2);
                    list2.ForEach((CloseShapeTool closeShapeTool_0) =>
                    {
                        smethod_0(closeShapeTool_0, unitPoint_1);
                    });
                    rectangleF.Y -= num2;
                    if (smethod_1(list, list2))
                    {
                        smethod_4(list, list2, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num + 1);
                    num = -1;
                }
            }
            rectangleF = smethod_7(list2, bool_0);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_1);
            double num3 = RectangleHelper.RectangleCenterPoint(rectangleF).YWhole - unitPoint.YWhole;
            if (flag)
            {
                num3 -= verticalScanDistance;
            }
            int num4 = 1;
            List<CloseShapeTool> list5 = new();
            List<CAMShapeTool> list6 = new();
            UnitPoint unitPoint_2 = default;
            for (int num5 = 0; num5 < num4; num5++)
            {
                if (action_0 != null)
                {
                    action_0();
                }
                ref UnitPoint reference3 = ref unitPoint_2;
                reference3 = new UnitPoint(0.0, num3 * num5);
                List<CAMShapeTool> list7 = ienumerable_0.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.Clone() as CAMShapeTool).ToList();
                list7.ForEach((CAMShapeTool camshapeTool_0) =>
                {
                    smethod_0(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_2);
                });
                list6.AddRange(list7);
            }
            list5 = list6.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
            RectangleF rectangleF_2 = smethod_7(list5, bool_0);
            UnitPoint unitPoint_3 = RectangleHelper.RectangleCenterPoint(rectangleF_2);
            list5.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                if (action_0 != null)
                {
                    action_0();
                }
                closeShapeTool_0.RotateShape(90.0, unitPoint_3);
                closeShapeTool_0.ForceUpdate();
                if (bool_0 && closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    closeShapeTool_0.BottomBevelCloseShape.RotateShape(90.0, unitPoint_3);
                    closeShapeTool_0.BottomBevelCloseShape.ForceUpdate();
                }
            });
            rectangleF_2 = smethod_7(list5, bool_0);
            List<CloseShapeTool> list8 = list6.Select((CAMShapeTool camshapeTool_0) =>
            {
                if (action_0 != null)
                {
                    action_0();
                }
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
                CloseShapeTool closeShapeTool = cAMShapeTool.OffsetPart(double_0, bool_0: true);
                if (bool_0 && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom, double_0, bool_3: false);
                }
                return closeShapeTool;
            }).ToList();
            RectangleF rectangleF2 = smethod_7(list8, bool_0);
            ref UnitPoint reference4 = ref unitPoint_0;
            reference4 = new UnitPoint(0.0, rectangleF_2.Bottom - rectangleF2.Top);
            list8.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                smethod_0(closeShapeTool_0, new UnitPoint(0.0, rectangleF_2.Height));
            });
            rectangleF2.Y = rectangleF_2.Bottom;
            list3 = list5.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.PolylinePoints).ToList();
            if (bool_0)
            {
                foreach (CloseShapeTool item2 in list5)
                {
                    if (item2.BottomBevelCloseShape != null)
                    {
                        list3.AddRange(item2.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            list4 = (from result in list3.Select((UnitPoint unitPoint3) => unitPoint3.YWhole).Distinct()
                     orderby result descending
                     select result).ToList();
            flag = false;
            UnitPoint unitPoint_4 = default;
            for (int num6 = 0; num6 < list4.Count; num6++)
            {
                if (action_0 != null)
                {
                    action_0();
                }
                double num7 = rectangleF2.Top - list4[num6];
                if (!(num7 < 1.0))
                {
                    ref UnitPoint reference5 = ref unitPoint_4;
                    reference5 = new UnitPoint(0.0, 0.0 - num7);
                    list8.ForEach((CloseShapeTool closeShapeTool_0) =>
                    {
                        smethod_0(closeShapeTool_0, unitPoint_4);
                    });
                    rectangleF2.Y -= num7;
                    if (smethod_1(list5, list8))
                    {
                        smethod_4(list5, list8, verticalScanDistance, bool_0);
                        flag = true;
                        break;
                    }
                    list4.RemoveRange(0, num6 + 1);
                    num6 = -1;
                }
            }
            rectangleF2 = smethod_7(list8, bool_0);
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

        private static void smethod_4(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, double double_0, bool bool_0)
        {
            double num = smethod_5(list_0, list_1, double_0);
            if (bool_0)
            {
                List<CloseShapeTool> list_2 = (from closeShapeTool_0 in list_0
                                               where closeShapeTool_0.BottomBevelCloseShape != null
                                               select closeShapeTool_0.BottomBevelCloseShape).ToList();
                List<CloseShapeTool> list = (from closeShapeTool_0 in list_1
                                             where closeShapeTool_0.BottomBevelCloseShape != null
                                             select closeShapeTool_0.BottomBevelCloseShape).ToList();
                if (num > 0.0)
                {
                    smethod_6(list, num, double_0);
                }
                num = smethod_5(list_0, list, double_0);
                if (num > 0.0)
                {
                    smethod_6(list_1, num, double_0);
                }
                num = smethod_5(list_2, list_1, double_0);
                if (num > 0.0)
                {
                    smethod_6(list, num, double_0);
                }
                num = smethod_5(list_2, list, double_0);
                if (num > 0.0)
                {
                    smethod_6(list_1, num, double_0);
                }
            }
        }

        private static double smethod_5(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, double double_0)
        {
            double num = 0.0;
            for (int i = 0; i < list_1.Count; i++)
            {
                CloseShapeTool closeShapeTool_ = list_1[i];
                for (int j = 0; j < list_0.Count; j++)
                {
                    CloseShapeTool closeShapeTool_2 = list_0[j];
                    ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_2, closeShapeTool_);
                    if (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
                    {
                        while (shapeIntersectionResult.IntersectionResult != CommonEnums.eIntersectionResult.NotIntersect)
                        {
                            smethod_6(list_1, shapeIntersectionResult.VerticalDistance, double_0);
                            num += (shapeIntersectionResult.VerticalDistance < double_0) ? double_0 : shapeIntersectionResult.VerticalDistance;
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(closeShapeTool_2, closeShapeTool_);
                        }
                        i = -1;
                    }
                }
            }
            return num;
        }

        private static void smethod_6(List<CloseShapeTool> list_0, double double_0, double double_1)
        {
            double double_2 = (double_0 < double_1) ? double_1 : double_0;
            list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.MoveShape(new UnitPoint(0.0, double_2));
                closeShapeTool_0.UpdateMeasurementsAndLocation();
            });
        }

        private static RectangleF smethod_7(List<CloseShapeTool> list_0, bool bool_0)
        {
            RectangleF rectangleF = list_0[0].CurrentLocation;
            for (int i = 1; i < list_0.Count; i++)
            {
                rectangleF = RectangleF.Union(rectangleF, list_0[i].CurrentLocation);
            }
            if (bool_0)
            {
                for (int j = 0; j < list_0.Count; j++)
                {
                    if (list_0[j].BottomBevelCloseShape != null)
                    {
                        rectangleF = RectangleF.Union(rectangleF, list_0[j].BottomBevelCloseShape.CurrentLocation);
                    }
                }
            }
            return rectangleF;
        }
    }
}
