using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal static class MicroJointHelper
    {

        private const double double_0 = 0.01;

        public static bool IsValidObjectToGenerateMicroJoint(IDrawObject idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            return idrawObject0.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore;
        }

        public static bool IsPointsConnected(UnitPoint unitPoint0, UnitPoint unitPoint1)
        {
            return IsPointsConnected(unitPoint0, unitPoint1, double_0);
        }

        public static bool IsPointsConnected(UnitPoint unitPoint0, UnitPoint unitPoint1, double double1)
        {
            return unitPoint0.IsConnected(unitPoint1, double1);
        }

        public static bool IsParallelLines(LineTool lineTool0, LineTool lineTool1, double double1)
        {
            ArgumentNullException.ThrowIfNull(lineTool0);
            double double_2 = LineHelper.LineAngle(lineTool0.LineParam.StartPoint, lineTool0.LineParam.EndPoint);
            ArgumentNullException.ThrowIfNull(lineTool1);
            double double_3 = LineHelper.LineAngle(lineTool1.LineParam.StartPoint, lineTool1.LineParam.EndPoint);
            if (lineTool0.LineParam.StartPoint.IsConnected(lineTool1.LineParam.StartPoint, double1) || lineTool0.LineParam.EndPoint.IsConnected(lineTool1.LineParam.EndPoint, double1))
            {
                double_3 = LineHelper.LineAngle(lineTool1.LineParam.EndPoint, lineTool1.LineParam.StartPoint);
            }
            return double_2.EqualsInPrecision(double_3, double1);
        }

        public static bool IsSimillarArcs(ArcTool arcTool0, ArcTool arcTool1, double double1)
        {
            ArgumentNullException.ThrowIfNull(arcTool0);
            ArgumentNullException.ThrowIfNull(arcTool1);
            return arcTool0.ArcParam.CenterPoint.IsConnected(arcTool1.ArcParam.CenterPoint, double1) && arcTool0.ArcParam.Radius.EqualsInPrecision(arcTool1.ArcParam.Radius, double1);
        }

        public static List<IDrawObject> DeleteMicroJoints(List<IDrawObject> list0, bool bool0, int int0 = -1)
        {
            ArgumentNullException.ThrowIfNull(list0);
            int int_1 = (int0 != -1) ? int0 : list0.FindIndex(LeadHelper.HasMicroJoint);
            int0 = int_1;
            int int_2 = -1;
            GetIndexies(ref int_1, ref int_2, list0, bool0);
            if (int_1 != -1 && int_2 != -1)
            {
                IDrawObject drawObject = list0[int_1];
                IDrawObject drawObject2 = list0[int_2];
                bool flag = drawObject2.ObjectType == drawObject.ObjectType;
                List<IDrawObject> list = [];
                switch (flag)
                {
                    case false:
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                        break;
                    case true:
                        if (drawObject2.ObjectType == CommonEnums.EShape.Line)
                        {
                            LineTool lineTool_ = drawObject2 as LineTool ?? throw new UnreachableException("drawObject2 has no value.");
                            LineTool lineTool_2 = drawObject as LineTool ?? throw new UnreachableException("drawObject has no value.");
                            list = Smethod0(lineTool_, lineTool_2);
                        }
                        else if (drawObject2.ObjectType == CommonEnums.EShape.Arc)
                        {
                            ArcTool arcTool = (ArcTool)drawObject2;
                            ArcTool arcTool_ = drawObject as ArcTool ?? throw new UnreachableException("drawObject has no value.");
                            list = Smethod1(arcTool, arcTool_);
                            if (arcTool.ArcParam.StartAngle.EqualsInPrecision(arcTool.ArcParam.EndAngle, 0.1))
                            {
                                IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius));
                                drawObject3.ShapeParam.CutEdgeNotCutEdgeInfo = arcTool.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                                list0[int_2] = drawObject3;
                            }
                        }
                        break;
                }
                {
                    foreach (IDrawObject item in list)
                    {
                        _ = list0.Remove(item);
                    }
                    return list0;
                }
            }
            return list0;
        }

        private static List<IDrawObject> Smethod0(LineTool lineTool_0, LineTool lineTool_1)
        {
            List<IDrawObject> list = [];
            if (IsParallelLines(lineTool_0, lineTool_1, double_0))
            {
                if (IsPointsConnected(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint))
                {
                    if (Smethod2(lineTool_0) && CutEdgeNotCutEdgeHelper.HaveSameMode(lineTool_0, lineTool_1))
                    {
                        lineTool_0.LineParam.EndPoint = lineTool_1.LineParam.EndPoint;
                        list.Add(lineTool_1);
                    }
                    else
                    {
                        lineTool_1.OperationMode.Mode = lineTool_1.OperationMode.PreviousMode;
                    }
                }
                else if (IsPointsConnected(lineTool_0.LineParam.StartPoint, lineTool_1.LineParam.EndPoint))
                {
                    if (Smethod2(lineTool_0) && CutEdgeNotCutEdgeHelper.HaveSameMode(lineTool_0, lineTool_1))
                    {
                        lineTool_0.LineParam.StartPoint = lineTool_1.LineParam.StartPoint;
                        list.Add(lineTool_1);
                    }
                    else
                    {
                        lineTool_1.OperationMode.Mode = lineTool_1.OperationMode.PreviousMode;
                    }
                }
                else if (IsPointsConnected(lineTool_0.LineParam.StartPoint, lineTool_1.LineParam.StartPoint))
                {
                    if (Smethod2(lineTool_0) && CutEdgeNotCutEdgeHelper.HaveSameMode(lineTool_0, lineTool_1))
                    {
                        LineTool line = LineTool.GetLine(new LineParameter(lineTool_1.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                        lineTool_0.LineParam.StartPoint = line.LineParam.StartPoint;
                        list.Add(lineTool_1);
                    }
                    else
                    {
                        lineTool_1.OperationMode.Mode = lineTool_1.OperationMode.PreviousMode;
                    }
                }
                else if (IsPointsConnected(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.EndPoint))
                {
                    if (Smethod2(lineTool_0) && CutEdgeNotCutEdgeHelper.HaveSameMode(lineTool_0, lineTool_1))
                    {
                        LineTool line2 = LineTool.GetLine(new LineParameter(lineTool_1.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                        lineTool_0.LineParam.EndPoint = line2.LineParam.EndPoint;
                        list.Add(lineTool_1);
                    }
                    else
                    {
                        lineTool_1.OperationMode.Mode = lineTool_1.OperationMode.PreviousMode;
                    }
                }
            }
            else
            {
                lineTool_1.OperationMode.Mode = lineTool_1.OperationMode.PreviousMode;
            }
            return list;
        }

        private static List<IDrawObject> Smethod1(ArcTool arcTool_0, ArcTool arcTool_1)
        {
            List<IDrawObject> list = [];
            if (IsSimillarArcs(arcTool_0, arcTool_1, double_0))
            {
                if (IsPointsConnected(arcTool_0.ArcParam.EndPoint, arcTool_1.ArcParam.StartPoint))
                {
                    if (Smethod2(arcTool_0) && CutEdgeNotCutEdgeHelper.HaveSameMode(arcTool_0, arcTool_1))
                    {
                        arcTool_0.ArcParam.EndPoint = arcTool_1.ArcParam.EndPoint;
                        list.Add(arcTool_1);
                    }
                    else
                    {
                        arcTool_1.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(arcTool_0.ArcParam.StartPoint, arcTool_1.ArcParam.EndPoint))
                {
                    if (Smethod2(arcTool_0) && CutEdgeNotCutEdgeHelper.HaveSameMode(arcTool_0, arcTool_1))
                    {
                        arcTool_0.ArcParam.StartPoint = arcTool_1.ArcParam.StartPoint;
                        list.Add(arcTool_1);
                    }
                    else
                    {
                        arcTool_1.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(arcTool_0.ArcParam.StartPoint, arcTool_1.ArcParam.StartPoint))
                {
                    if (Smethod2(arcTool_0) && CutEdgeNotCutEdgeHelper.HaveSameMode(arcTool_0, arcTool_1))
                    {
                        UnitPoint centerPoint = arcTool_1.ArcParam.CenterPoint;
                        double radius = arcTool_1.ArcParam.Radius;
                        UnitPoint startPoint = arcTool_1.ArcParam.StartPoint;
                        UnitPoint endPoint = arcTool_1.ArcParam.EndPoint;
                        CommonEnums.EArc3PDirection dir = arcTool_1.ArcParam.Direction = arcTool_0.ArcParam.Direction;
                        ArcParameter arcParameter = new(centerPoint, radius, startPoint, endPoint, dir, arcTool_1.ArcParam.IsGenerated)
                        {
                            IsLastCut = arcTool_1.ArcParam.IsLastCut,
                            CutEdgeNotCutEdgeInfo = arcTool_1.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
                        };
                        ArcTool arc = ArcTool.GetArc(arcParameter);
                        arcTool_0.ArcParam.EndPoint = arc.ArcParam.EndPoint;
                        list.Add(arcTool_1);
                    }
                    else
                    {
                        arcTool_1.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(arcTool_0.ArcParam.EndPoint, arcTool_1.ArcParam.EndPoint))
                {
                    if (Smethod2(arcTool_0) && CutEdgeNotCutEdgeHelper.HaveSameMode(arcTool_0, arcTool_1))
                    {
                        UnitPoint centerPoint2 = arcTool_1.ArcParam.CenterPoint;
                        double radius2 = arcTool_1.ArcParam.Radius;
                        UnitPoint startPoint2 = arcTool_1.ArcParam.StartPoint;
                        UnitPoint endPoint2 = arcTool_1.ArcParam.EndPoint;
                        CommonEnums.EArc3PDirection dir2 = arcTool_1.ArcParam.Direction = arcTool_0.ArcParam.Direction;
                        ArcParameter arcParameter2 = new(centerPoint2, radius2, startPoint2, endPoint2, dir2, arcTool_1.ArcParam.IsGenerated)
                        {
                            IsLastCut = arcTool_1.ArcParam.IsLastCut,
                            CutEdgeNotCutEdgeInfo = arcTool_1.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
                        };
                        ArcTool arc2 = ArcTool.GetArc(arcParameter2);
                        arcTool_0.ArcParam.EndPoint = arc2.ArcParam.EndPoint;
                        list.Add(arcTool_1);
                    }
                    else
                    {
                        arcTool_1.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
            }
            else
            {
                arcTool_1.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
            }
            return list;
        }

        public static void GetIndexies(ref int int0, ref int int1, IReadOnlyList<IDrawObject> list0, bool bool0)
        {
            if (int0 != -1)
            {
                ArgumentNullException.ThrowIfNull(list0);
                int1 = ShapeHelper.GetPreviousIndex(int0, list0.Count);
                if (LeadHelper.HasMicroJoint(list0[int1]) && !IsMicroJointUsedForBevel(list0[int1]))
                {
                    int0 = int1;
                    GetIndexies(ref int0, ref int1, list0, bool0);
                }
            }
        }

        public static bool HasMicroJoint(CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            return HasMicroJoint(closeShapeTool0.CloseShapeParam.DrawingObjects);
        }

        public static bool HasMicroJoint(IReadOnlyList<IDrawObject> list0)
        {
            return list0.Any(LeadHelper.HasMicroJoint);
        }

        private static bool Smethod2(IDrawObject idrawObject_0)
        {
            return IsValidObjectToGenerateMicroJoint(idrawObject_0);
        }

        internal static void Smethod_3(CloseShapeTool closeShapeTool_0, ToolPath toolPath_0)
        {
            LeadPoint? leadPoint = toolPath_0.FindLeadPoint(closeShapeTool_0);
            if (leadPoint != null)
            {
                _ = toolPath_0.Remove(leadPoint);
            }
            if (closeShapeTool_0.TopBevelCloseShape != null)
            {
                LeadPoint? leadPoint2 = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool_0.TopBevelCloseShape, BevelCuttingType.Top);
                if (leadPoint2 != null)
                {
                    _ = toolPath_0.Remove(leadPoint2);
                }
            }
            if (closeShapeTool_0.BottomBevelCloseShape != null)
            {
                LeadPoint? leadPoint3 = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool_0.BottomBevelCloseShape, BevelCuttingType.Bottom);
                if (leadPoint3 != null)
                {
                    _ = toolPath_0.Remove(leadPoint3);
                }
            }
        }

        internal static CloseShapeTool? Smethod_4(MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint_0)
        {
            if (microJointCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint_0.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Count != 0)
            {
                List<IDrawObject> list_0 = [];
                microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.ForEach(microJointLeadPoint_0 =>
                {
                    list_0.AddRange(microJointLeadPoint_0.DrawObjects.CloneWithSameId());
                });
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
                if (closeShapeTool is null)
                {
                    return null;
                }
                closeShapeTool.IsOuterShape = ((CloseShapeTool)(microJointCloseShapeLeadPoint_0.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value."))).IsOuterShape;
                return closeShapeTool;
            }
            return null;
        }

        internal static CloseShapeTool? Smethod5(MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint_0, bool bool_0)
        {
            if (!bool_0)
            {
                return Smethod_4(microJointCloseShapeLeadPoint_0);
            }
            if (microJointCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint_0.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Count != 0)
            {
                CloseShapeTool? closeShapeTool = microJointCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool;
                CloseShapeTool? closeShapeTool_ = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool0: true);
                List<List<IDrawObject>>? list = Smethod_9(microJointCloseShapeLeadPoint_0, closeShapeTool_, bool_0);
                if (list != null && list.Count != 0)
                {
                    List<IDrawObject> list_0 = [];
                    list.ForEach(list_0.AddRange);
                    CloseShapeTool? closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
                    if (closeShapeTool2 is null || closeShapeTool is null)
                    {
                        return null;
                    }
                    closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
                    return closeShapeTool2;
                }
                return null;
            }
            return null;
        }

        internal static List<IDrawObject>? Smethod_6(MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint_0)
        {
            if (microJointCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint_0.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Count != 0)
            {
                List<IDrawObject> list = [];
                {
                    foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint_0.MicroJointLeadPoints)
                    {
                        list.AddRange(microJointLeadPoint.DrawObjects);
                    }
                    return list;
                }
            }
            return null;
        }

        internal static List<List<IDrawObject>>? Smethod_9(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, CloseShapeTool? closeShapeTool_0, bool bool_0)
        {
            if (microJointCloseShapeLeadPoint_0 != null && closeShapeTool_0 != null)
            {
                List<List<IDrawObject>> list_0 = [];
                List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
                CommonEnums.EArc3PDirection eArc3PDirection_ = (!closeShapeTool_0.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, eArc3PDirection_, bool0: true);
                List<List<IDrawObject>> list = Smethod15(list_1, bool_0);
                if (list != null && list.Count != 0)
                {
                    List<CloseShapeTool> list2 = [];
                    foreach (List<IDrawObject> item3 in list)
                    {
                        CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item3);
                        if (closeShapeTool != null)
                        {
                            closeShapeTool.OperationMode.Mode = item3.First().OperationMode.Mode;
                            list2.Add(closeShapeTool);
                            continue;
                        }
                        return null;
                    }
                    if (list2 != null && list2.Count != 0)
                    {
                        List<LeadPoint> list3 = [];
                        foreach (CloseShapeTool item4 in list2.ToList())
                        {
                            if (item4.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
                            {
                                list_0.Add([.. item4.CloseShapeParam.DrawingObjects]);
                                continue;
                            }
                            LeadPoint? leadPoint_0 = Smethod11(item4, microJointCloseShapeLeadPoint_0.MicroJointLeadPoints, list3);
                            if (leadPoint_0 != null && leadPoint_0.DrawObjects.Count < item4.CloseShapeParam.DrawingObjects.Count)
                            {
                                List<IDrawObject> drawingObjects = item4.CloseShapeParam.DrawingObjects;
                                int count = drawingObjects.FindIndex(drawObject2 => drawObject2.FamilyId == leadPoint_0.DrawObjects.First().FamilyId);
                                int num = drawingObjects.FindIndex(drawObject2 => drawObject2.FamilyId == leadPoint_0.DrawObjects.Last().FamilyId);
                                List<IDrawObject> list4 = [.. drawingObjects.Take(count)];
                                list4.AddRange([.. leadPoint_0.DrawObjects]);
                                list4.AddRange([.. drawingObjects.Skip(num + 1)]);
                                list_0.Add(list4);
                            }
                            else if (leadPoint_0 != null)
                            {
                                list_0.Add(leadPoint_0.DrawObjects);
                                list3.Add(leadPoint_0);
                            }
                            else
                            {
                                list_0.Add([.. item4.CloseShapeParam.DrawingObjects]);
                            }
                            _ = list2.Remove(item4);
                        }
                        List<IDrawObject> list5 = [];
                        for (int num2 = 0; num2 < list_0.Count; num2++)
                        {
                            List<IDrawObject> list6 = list_0[num2];
                            if (!LeadHelper.HasMicroJoint(list6.First()))
                            {
                                continue;
                            }
                            int previousIndex = ShapeHelper.GetPreviousIndex(num2, list_0.Count);
                            List<IDrawObject> list7 = list_0[previousIndex];
                            int nextIndex = ShapeHelper.GetNextIndex(num2, list_0.Count);
                            List<IDrawObject> list8 = list_0[nextIndex];
                            if (list7 != null && list8 != null)
                            {
                                IDrawObject idrawObject_ = list7.Last();
                                IDrawObject idrawObject_2 = list8.First();
                                IDrawObject idrawObject_3 = list6.First();
                                IDrawObject idrawObject_4 = list6.Last();
                                IDrawObject? drawObject = Smethod10(idrawObject_, idrawObject_3);
                                if (drawObject != null)
                                {
                                    list5.Add(drawObject);
                                    list6.Insert(0, drawObject);
                                }
                                drawObject = Smethod10(idrawObject_4, idrawObject_2);
                                if (drawObject != null)
                                {
                                    list5.Add(drawObject);
                                    list6.Add(drawObject);
                                }
                            }
                        }
                        microJointCloseShapeLeadPoint_0.ConnectingMicroJointObjects = list5;
                        return list_0;
                    }
                    microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.ForEach(microJointLeadPoint_0 =>
                    {
                        list_0.Add(microJointLeadPoint_0.DrawObjects);
                    });
                    return list_0;
                }
                return null;
            }
            return null;
        }

        private static LineTool? Smethod10(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1))
            {
                return null;
            }
            LineTool line = LineTool.GetLine(new LineParameter(ShapeHelper.GetEndPoint(idrawObject_0), ShapeHelper.GetStartPoint(idrawObject_1)));
            line.OperationMode.Mode = CommonEnums.EOperationMode.MicroJoint;
            return line;
        }

        private static LeadPoint? Smethod11(CloseShapeTool closeShapeTool_0, List<MicroJointLeadPoint> list_0, List<LeadPoint> list_1)
        {
            List<IDrawObject> list_2 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            List<Tuple<LeadPoint, List<IDrawObject>>> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                MicroJointLeadPoint microJointLeadPoint_0 = list_0[i];
                if (microJointLeadPoint_0 != null && !list_1.Exists(leadPoint_0 => leadPoint_0 == microJointLeadPoint_0) && microJointLeadPoint_0.OriginalDrawObject is CloseShapeTool closeShapeTool)
                {
                    List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                    if (drawingObjects.Any(idrawObject_0 => list_2.Any(drawObject => drawObject.FamilyId == idrawObject_0.FamilyId)))
                    {
                        list.Add(Tuple.Create((LeadPoint)microJointLeadPoint_0, drawingObjects));
                    }
                }
            }
            if (list != null && list.Count != 0)
            {
                if (list.Count == 1)
                {
                    return list.First().Item1;
                }
                int num = 0;
                Tuple<LeadPoint, List<IDrawObject>> tuple;
                while (true)
                {
                    if (num < list.Count)
                    {
                        tuple = list[num];
                        if (tuple.Item2 != null && tuple.Item2.Any(idrawObject_0 => list_2.Any(drawObject => drawObject.Id == idrawObject_0.Id)))
                        {
                            break;
                        }
                        num++;
                        continue;
                    }
                    return list.First().Item1;
                }
                return tuple.Item1;
            }
            return null;
        }

        public static bool IsMicroJointUsedForBevel(IDrawObject idrawObject0)
        {
            if (idrawObject0 != null && idrawObject0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
            {
                if (idrawObject0.ShapeParam.Bevel == null)
                {
                    return false;
                }
                IBevel bevel = idrawObject0.ShapeParam.Bevel;
                return (bevel.TopAngle > 0.0 && bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomAngle > 0.0 && bevel.BottomHeight > 0.0) || (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0));
            }
            return false;
        }

        internal static List<CloseShapeTool>? Smethod12(CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            List<List<IDrawObject>> list = Smethod13(list_);
            if (list != null && list.Count != 0)
            {
                List<CloseShapeTool> list2 = [];
                {
                    foreach (List<IDrawObject> item in list)
                    {
                        if (item != null && item.Count != 0)
                        {
                            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item, bool0: true);
                            if (closeShapeTool != null)
                            {
                                closeShapeTool.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                list2.Add(closeShapeTool);
                            }
                        }
                    }
                    return list2;
                }
            }
            return null;
        }

        internal static List<List<IDrawObject>> Smethod13(List<IDrawObject> list_0)
        {
            List<List<IDrawObject>> list = [];
            List<IDrawObject> list2 = [];
            foreach (IDrawObject item in list_0)
            {
                if (Smethod14(item))
                {
                    if (list2.Count > 0)
                    {
                        list.Add([.. list2]);
                    }
                    list2.Clear();
                }
                else
                {
                    list2.Add(item);
                }
            }
            if (list2.Count > 0)
            {
                list.Add([.. list2]);
            }
            _ = (list?.RemoveAll(list5 => list5 == null || list5.Count == 0));
            if (list != null && list.Count > 1)
            {
                List<IDrawObject>? list3 = list.FirstOrDefault();
                List<IDrawObject>? list4 = list.LastOrDefault();
                if (list3 != null && list4 != null)
                {
                    IDrawObject? drawObject = list3.FirstOrDefault();
                    IDrawObject? drawObject2 = list4.LastOrDefault();
                    if (drawObject != null && drawObject2 != null && ShapeHelper.IsObjectsConnected(drawObject, drawObject2, bool0: true, bool1: false))
                    {
                        list4.AddRange([.. list3]);
                        _ = list.Remove(list3);
                    }
                }
            }
            (list ?? throw new UnreachableException("list has no value.")).ForEach(list_1 =>
            {
                Smethod16(ref list_1);
            });
            _ = list.RemoveAll(ienumerable_ => ienumerable_.IsNullOrEmpty());
            return list;
        }

        private static bool Smethod14(IDrawObject idrawObject_0)
        {
            return LeadHelper.HasMicroJoint(idrawObject_0);
        }

        internal static List<List<IDrawObject>> Smethod15(List<IDrawObject> list_0, bool bool_0)
        {
            if (!bool_0)
            {
                return Smethod13(list_0);
            }
            List<List<IDrawObject>> list = [];
            List<IDrawObject> list2 = [];
            List<IDrawObject> list3 = [];
            List<IDrawObject> list4 = [];
            bool flag = false;
            foreach (IDrawObject item in list_0)
            {
                if (LeadHelper.HasMicroJoint(item))
                {
                    flag = true;
                    if (list4.Count > 0 && list2.Count > 0)
                    {
                        list.Add([.. list4]);
                        list.Add([.. list2]);
                        list4.Clear();
                    }
                    else if (list2.Count > 0)
                    {
                        list.Add([.. list2]);
                    }
                    list4.Add(item);
                    list2.Clear();
                }
                else if (!flag)
                {
                    list3.Add(item);
                }
                else
                {
                    list2.Add(item);
                }
            }
            if (list2.Count > 0)
            {
                if (list3.Count > 0)
                {
                    list2.AddRange(list3);
                    list.Insert(0, list2);
                    if (list4.Count > 0)
                    {
                        list.Insert(0, [.. list4]);
                    }
                }
                else
                {
                    if (list4.Count > 0)
                    {
                        list.Add([.. list4]);
                    }
                    list.Add([.. list2]);
                }
            }
            else if (list3.Count > 0)
            {
                list.Insert(0, [.. list3]);
                if (list4.Count > 0)
                {
                    list.Insert(0, list4);
                }
            }
            if (list2.Count == 0 && list3.Count == 0 && list4.Count > 0)
            {
                list.Add([.. list4]);
            }
            return [.. list.Where(list5 => list5.Count > 0)];
        }

        private static void Smethod16(ref List<IDrawObject> list_0)
        {
            if (list_0.Count != 0)
            {
                while (list_0.Count > 0 && list_0[0].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    list_0.RemoveAt(0);
                }
                while (list_0.Count > 0 && list_0.Last().OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    list_0.RemoveAt(list_0.Count - 1);
                }
            }
        }

    }
}
