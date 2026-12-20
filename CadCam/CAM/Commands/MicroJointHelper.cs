using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command
{
    public class MicroJointHelper
    {
        [CompilerGenerated]
        private sealed class Class1120
        {
            public List<List<IDrawObject>> list_0;

            public void method_0(CloseShapeTool closeShapeTool_0)
            {
                list_0.Add(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            }
        }

        [CompilerGenerated]
        private sealed class Class1121
        {
            private sealed class Class1122
            {

                public Class1120 class1120_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
                }
            }

            public Class1120 class1120_0;

            public CloseShapeTool closeShapeTool_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                Class1120 class1120_0 = this.class1120_0;
                return closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId);
            }
        }

        [CompilerGenerated]
        private sealed class Class1126
        {
            private sealed class Class1127
            {
                public Class1126 class1126_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
                }
            }

            private sealed class Class1128
            {
                public Class1126 class1126_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.Id == idrawObject_0.Id;
                }
            }

            public List<IDrawObject> list_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                return list_0.Any((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId);
            }

            public bool method_1(IDrawObject idrawObject_0)
            {
                return list_0.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id);
            }
        }

        private static double double_0 = 0.01;

        public static bool IsValidObjectToGenerateMicroJoint(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Cutting && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider)
            {
                return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
            }
            return true;
        }

        public static bool IsPointsConnected(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return IsPointsConnected(unitPoint_0, unitPoint_1, double_0);
        }

        public static bool IsPointsConnected(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_1)
        {
            return unitPoint_0.IsConnected(unitPoint_1, double_1);
        }

        public static bool IsParallelLines(LineTool lineTool_0, LineTool lineTool_1, double double_1)
        {
            double double_2 = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            double double_3 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            if (lineTool_0.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint, double_1) || lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint, double_1))
            {
                double_3 = LineHelper.LineAngle(lineTool_1.LineParam.EndPoint, lineTool_1.LineParam.StartPoint);
            }
            return double_2.EqualsInPrecision(double_3, double_1);
        }

        public static bool IsSimillarArcs(ArcTool arcTool_0, ArcTool arcTool_1, double double_1)
        {
            if (!arcTool_0.ArcParam.CenterPoint.IsConnected(arcTool_1.ArcParam.CenterPoint, double_1))
            {
                return false;
            }
            if (!arcTool_0.ArcParam.Radius.EqualsInPrecision(arcTool_1.ArcParam.Radius, double_1))
            {
                return false;
            }
            return true;
        }

        public static List<IDrawObject> DeleteMicroJoints(List<IDrawObject> list_0, bool bool_0, int int_0 = -1)
        {
            int int_1 = (int_0 != -1) ? int_0 : list_0.IndexOf(list_0.Where((IDrawObject idrawObject_0) => LeadHelper.HasMicroJoint(idrawObject_0)).FirstOrDefault());
            int_0 = int_1;
            int int_2 = -1;
            GetIndexies(ref int_1, ref int_2, list_0, bool_0);
            if (int_1 != -1 && int_2 != -1)
            {
                IDrawObject drawObject = list_0[int_1];
                IDrawObject drawObject2 = list_0[int_2];
                bool flag = drawObject2.ObjectType == drawObject.ObjectType;
                List<IDrawObject> list = new();
                switch (flag)
                {
                    case false:
                        drawObject.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
                        break;
                    case true:
                        if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                        {
                            LineTool lineTool_ = drawObject2 as LineTool;
                            LineTool lineTool_2 = drawObject as LineTool;
                            list = smethod_0(lineTool_, lineTool_2);
                        }
                        else if (drawObject2.ObjectType == CommonEnums.eShape.Arc)
                        {
                            ArcTool arcTool = drawObject2 as ArcTool;
                            ArcTool arcTool_ = drawObject as ArcTool;
                            list = smethod_1(arcTool, arcTool_);
                            if (arcTool.ArcParam.StartAngle.EqualsInPrecision(arcTool.ArcParam.EndAngle, 0.1))
                            {
                                IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius));
                                drawObject3.ShapeParam.CutEdgeNotCutEdgeInfo = arcTool.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                                list_0[int_2] = drawObject3;
                            }
                        }
                        break;
                }
                {
                    foreach (IDrawObject item in list)
                    {
                        list_0.Remove(item);
                    }
                    return list_0;
                }
            }
            return list_0;
        }

        private static List<IDrawObject> smethod_0(LineTool lineTool_0, LineTool lineTool_1)
        {
            List<IDrawObject> list = new();
            if (IsParallelLines(lineTool_0, lineTool_1, double_0))
            {
                if (IsPointsConnected(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint))
                {
                    if (smethod_2(lineTool_0) && CutEdgeNotCutEdgeHelper.smethod_8(lineTool_0, lineTool_1))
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
                    if (smethod_2(lineTool_0) && CutEdgeNotCutEdgeHelper.smethod_8(lineTool_0, lineTool_1))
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
                    if (smethod_2(lineTool_0) && CutEdgeNotCutEdgeHelper.smethod_8(lineTool_0, lineTool_1))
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
                    if (smethod_2(lineTool_0) && CutEdgeNotCutEdgeHelper.smethod_8(lineTool_0, lineTool_1))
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

        private static List<IDrawObject> smethod_1(ArcTool arcTool_0, ArcTool arcTool_1)
        {
            List<IDrawObject> list = new();
            if (IsSimillarArcs(arcTool_0, arcTool_1, double_0))
            {
                if (IsPointsConnected(arcTool_0.ArcParam.EndPoint, arcTool_1.ArcParam.StartPoint))
                {
                    if (smethod_2(arcTool_0) && CutEdgeNotCutEdgeHelper.smethod_8(arcTool_0, arcTool_1))
                    {
                        arcTool_0.ArcParam.EndPoint = arcTool_1.ArcParam.EndPoint;
                        list.Add(arcTool_1);
                    }
                    else
                    {
                        arcTool_1.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(arcTool_0.ArcParam.StartPoint, arcTool_1.ArcParam.EndPoint))
                {
                    if (smethod_2(arcTool_0) && CutEdgeNotCutEdgeHelper.smethod_8(arcTool_0, arcTool_1))
                    {
                        arcTool_0.ArcParam.StartPoint = arcTool_1.ArcParam.StartPoint;
                        list.Add(arcTool_1);
                    }
                    else
                    {
                        arcTool_1.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(arcTool_0.ArcParam.StartPoint, arcTool_1.ArcParam.StartPoint))
                {
                    if (smethod_2(arcTool_0) && CutEdgeNotCutEdgeHelper.smethod_8(arcTool_0, arcTool_1))
                    {
                        UnitPoint centerPoint = arcTool_1.ArcParam.CenterPoint;
                        double radius = arcTool_1.ArcParam.Radius;
                        UnitPoint startPoint = arcTool_1.ArcParam.StartPoint;
                        UnitPoint endPoint = arcTool_1.ArcParam.EndPoint;
                        CommonEnums.eArc3PDirection dir = arcTool_1.ArcParam.Direction = arcTool_0.ArcParam.Direction;
                        ArcParameter arcParameter = new(centerPoint, radius, startPoint, endPoint, dir, arcTool_1.ArcParam.IsGenerated);
                        arcParameter.IsLastCut = arcTool_1.ArcParam.IsLastCut;
                        arcParameter.CutEdgeNotCutEdgeInfo = arcTool_1.ArcParam.CutEdgeNotCutEdgeInfo.Clone();
                        ArcTool arc = ArcTool.GetArc(arcParameter);
                        arcTool_0.ArcParam.EndPoint = arc.ArcParam.EndPoint;
                        list.Add(arcTool_1);
                    }
                    else
                    {
                        arcTool_1.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(arcTool_0.ArcParam.EndPoint, arcTool_1.ArcParam.EndPoint))
                {
                    if (smethod_2(arcTool_0) && CutEdgeNotCutEdgeHelper.smethod_8(arcTool_0, arcTool_1))
                    {
                        UnitPoint centerPoint2 = arcTool_1.ArcParam.CenterPoint;
                        double radius2 = arcTool_1.ArcParam.Radius;
                        UnitPoint startPoint2 = arcTool_1.ArcParam.StartPoint;
                        UnitPoint endPoint2 = arcTool_1.ArcParam.EndPoint;
                        CommonEnums.eArc3PDirection dir2 = arcTool_1.ArcParam.Direction = arcTool_0.ArcParam.Direction;
                        ArcParameter arcParameter2 = new(centerPoint2, radius2, startPoint2, endPoint2, dir2, arcTool_1.ArcParam.IsGenerated);
                        arcParameter2.IsLastCut = arcTool_1.ArcParam.IsLastCut;
                        arcParameter2.CutEdgeNotCutEdgeInfo = arcTool_1.ArcParam.CutEdgeNotCutEdgeInfo.Clone();
                        ArcTool arc2 = ArcTool.GetArc(arcParameter2);
                        arcTool_0.ArcParam.EndPoint = arc2.ArcParam.EndPoint;
                        list.Add(arcTool_1);
                    }
                    else
                    {
                        arcTool_1.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
                    }
                }
            }
            else
            {
                arcTool_1.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
            }
            return list;
        }

        public static void GetIndexies(ref int int_0, ref int int_1, List<IDrawObject> list_0, bool bool_0)
        {
            if (int_0 != -1)
            {
                int_1 = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
                if (LeadHelper.HasMicroJoint(list_0[int_1]) && !IsMicroJointUsedForBevel(list_0[int_1]))
                {
                    int_0 = int_1;
                    GetIndexies(ref int_0, ref int_1, list_0, bool_0);
                }
            }
        }

        public static bool HasMicroJoint(CloseShapeTool closeShapeTool_0)
        {
            return HasMicroJoint(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        public static bool HasMicroJoint(List<IDrawObject> list_0)
        {
            return list_0.Any((IDrawObject idrawObject_0) => LeadHelper.HasMicroJoint(idrawObject_0));
        }

        private static bool smethod_2(IDrawObject idrawObject_0)
        {
            return IsValidObjectToGenerateMicroJoint(idrawObject_0);
        }

        internal static void smethod_3(CloseShapeTool closeShapeTool_0, ToolPath toolPath_0)
        {
            LeadPoint leadPoint = toolPath_0.FindLeadPoint(closeShapeTool_0);
            if (leadPoint != null)
            {
                toolPath_0.Remove(leadPoint);
            }
            if (closeShapeTool_0.TopBevelCloseShape != null)
            {
                LeadPoint leadPoint2 = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool_0.TopBevelCloseShape, BevelCuttingType.Top);
                if (leadPoint2 != null)
                {
                    toolPath_0.Remove(leadPoint2);
                }
            }
            if (closeShapeTool_0.BottomBevelCloseShape != null)
            {
                LeadPoint leadPoint3 = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool_0.BottomBevelCloseShape, BevelCuttingType.Bottom);
                if (leadPoint3 != null)
                {
                    toolPath_0.Remove(leadPoint3);
                }
            }
        }

        internal static CloseShapeTool smethod_4(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0)
        {
            if (microJointCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint_0.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Count != 0)
            {
                List<IDrawObject> list_0 = new();
                microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.ForEach((MicroJointLeadPoint microJointLeadPoint_0) =>
                {
                    list_0.AddRange(microJointLeadPoint_0.DrawObjects.CloneWithSameId());
                });
                CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
                closeShapeTool.IsOuterShape = (microJointCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                return closeShapeTool;
            }
            return null;
        }

        internal static CloseShapeTool smethod_5(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, bool bool_0)
        {
            if (!bool_0)
            {
                return smethod_4(microJointCloseShapeLeadPoint_0);
            }
            if (microJointCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint_0.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Count != 0)
            {
                CloseShapeTool closeShapeTool = microJointCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool;
                CloseShapeTool closeShapeTool_ = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool_0: true);
                List<List<IDrawObject>> list = smethod_9(microJointCloseShapeLeadPoint_0, closeShapeTool_, bool_0);
                if (list != null && list.Count != 0)
                {
                    List<IDrawObject> list_0 = new();
                    list.ForEach((List<IDrawObject> collection) =>
                    {
                        list_0.AddRange(collection);
                    });
                    CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
                    closeShapeTool2.IsOuterShape = closeShapeTool.IsOuterShape;
                    return closeShapeTool2;
                }
                return null;
            }
            return null;
        }

        internal static List<IDrawObject> smethod_6(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0)
        {
            if (microJointCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint_0.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Count != 0)
            {
                List<IDrawObject> list = new();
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

        internal static List<List<IDrawObject>> smethod_9(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0, CloseShapeTool closeShapeTool_0, bool bool_0)
        {
            if (microJointCloseShapeLeadPoint_0 != null && closeShapeTool_0 != null)
            {
                List<List<IDrawObject>> list_0 = new();
                List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
                CommonEnums.eArc3PDirection eArc3PDirection_ = (!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                list_1 = ShapeHelper.ArrangeShapesInContinuousOrder(list_1, eArc3PDirection_, bool_0: true);
                List<List<IDrawObject>> list = smethod_15(list_1, bool_0);
                if (list != null && list.Count != 0)
                {
                    List<CloseShapeTool> list2 = new();
                    foreach (List<IDrawObject> item3 in list)
                    {
                        CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item3);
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
                        List<LeadPoint> list3 = new();
                        foreach (CloseShapeTool item4 in list2.ToList())
                        {
                            if (item4.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint)
                            {
                                list_0.Add(item4.CloseShapeParam.DrawingObjects.ToList());
                                continue;
                            }
                            LeadPoint leadPoint_0 = smethod_11(item4, microJointCloseShapeLeadPoint_0.MicroJointLeadPoints, list3);
                            if (leadPoint_0 != null && leadPoint_0.DrawObjects.Count < item4.CloseShapeParam.DrawingObjects.Count)
                            {
                                List<IDrawObject> drawingObjects = item4.CloseShapeParam.DrawingObjects;
                                IDrawObject item = drawingObjects.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == leadPoint_0.DrawObjects.First().FamilyId);
                                IDrawObject item2 = drawingObjects.FirstOrDefault((IDrawObject drawObject2) => drawObject2.FamilyId == leadPoint_0.DrawObjects.Last().FamilyId);
                                int count = drawingObjects.IndexOf(item);
                                int num = drawingObjects.IndexOf(item2);
                                List<IDrawObject> list4 = drawingObjects.Take(count).ToList();
                                list4.AddRange(leadPoint_0.DrawObjects.ToList());
                                list4.AddRange(drawingObjects.Skip(num + 1).ToList());
                                list_0.Add(list4);
                            }
                            else if (leadPoint_0 != null)
                            {
                                list_0.Add(leadPoint_0.DrawObjects);
                                list3.Add(leadPoint_0);
                            }
                            else
                            {
                                list_0.Add(item4.CloseShapeParam.DrawingObjects.ToList());
                            }
                            list2.Remove(item4);
                        }
                        List<IDrawObject> list5 = new();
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
                                IDrawObject drawObject = smethod_10(idrawObject_, idrawObject_3);
                                if (drawObject != null)
                                {
                                    list5.Add(drawObject);
                                    list6.Insert(0, drawObject);
                                }
                                drawObject = smethod_10(idrawObject_4, idrawObject_2);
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
                    microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.ForEach((MicroJointLeadPoint microJointLeadPoint_0) =>
                    {
                        list_0.Add(microJointLeadPoint_0.DrawObjects);
                    });
                    return list_0;
                }
                return null;
            }
            return null;
        }

        private static IDrawObject smethod_10(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1))
            {
                return null;
            }
            LineTool line = LineTool.GetLine(new LineParameter(ShapeHelper.GetEndPoint(idrawObject_0), ShapeHelper.GetStartPoint(idrawObject_1)));
            line.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
            return line;
        }

        private static LeadPoint smethod_11(CloseShapeTool closeShapeTool_0, List<MicroJointLeadPoint> list_0, List<LeadPoint> list_1)
        {
            List<IDrawObject> list_2 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            List<Tuple<LeadPoint, List<IDrawObject>>> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                MicroJointLeadPoint microJointLeadPoint_0 = list_0[i];
                if (microJointLeadPoint_0 != null && !list_1.Exists((LeadPoint leadPoint_0) => leadPoint_0 == microJointLeadPoint_0) && microJointLeadPoint_0.OriginalDrawObject is CloseShapeTool closeShapeTool)
                {
                    List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                    if (drawingObjects.Any((IDrawObject idrawObject_0) => list_2.Any((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId)))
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
                        if (tuple.Item2 != null && tuple.Item2.Any((IDrawObject idrawObject_0) => list_2.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id)))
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

        public static bool IsMicroJointUsedForBevel(IDrawObject idrawObject_0)
        {
            if (idrawObject_0 != null && idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint)
            {
                if (idrawObject_0.ShapeParam.Bevel == null)
                {
                    return false;
                }
                IBevel bevel = idrawObject_0.ShapeParam.Bevel;
                if (bevel.TopAngle > 0.0 && bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomAngle > 0.0 && bevel.BottomHeight > 0.0)
                {
                    return true;
                }
                if (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0))
                {
                    return true;
                }
                return false;
            }
            return false;
        }

        internal static List<CloseShapeTool> smethod_12(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            List<List<IDrawObject>> list = smethod_13(list_);
            if (list != null && list.Count != 0)
            {
                List<CloseShapeTool> list2 = new();
                {
                    foreach (List<IDrawObject> item in list)
                    {
                        if (item != null && item.Count != 0)
                        {
                            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item, bool_0: true);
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

        internal static List<List<IDrawObject>> smethod_13(List<IDrawObject> list_0)
        {
            List<List<IDrawObject>> list = new();
            List<IDrawObject> list2 = new();
            foreach (IDrawObject item in list_0)
            {
                if (smethod_14(item))
                {
                    if (list2.Count > 0)
                    {
                        list.Add(list2.ToList());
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
                list.Add(list2.ToList());
            }
            list?.RemoveAll((List<IDrawObject> list5) => list5 == null || list5.Count == 0);
            if (list != null && list.Count > 1)
            {
                List<IDrawObject> list3 = list.FirstOrDefault();
                List<IDrawObject> list4 = list.LastOrDefault();
                if (list3 != null && list4 != null)
                {
                    IDrawObject drawObject = list3.FirstOrDefault();
                    IDrawObject drawObject2 = list4.LastOrDefault();
                    if (drawObject != null && drawObject2 != null && ShapeHelper.IsObjectsConnected(drawObject, drawObject2, bool_0: true, bool_1: false))
                    {
                        list4.AddRange(list3.ToList());
                        list.Remove(list3);
                    }
                }
            }
            list.ForEach((List<IDrawObject> list_1) =>
            {
                smethod_16(ref list_1);
            });
            list.RemoveAll((List<IDrawObject> ienumerable_) => ienumerable_.IsNullOrEmpty());
            return list;
        }

        private static bool smethod_14(IDrawObject idrawObject_0)
        {
            return LeadHelper.HasMicroJoint(idrawObject_0);
        }

        internal static List<List<IDrawObject>> smethod_15(List<IDrawObject> list_0, bool bool_0)
        {
            if (!bool_0)
            {
                return smethod_13(list_0);
            }
            List<List<IDrawObject>> list = new();
            List<IDrawObject> list2 = new();
            List<IDrawObject> list3 = new();
            List<IDrawObject> list4 = new();
            bool flag = false;
            foreach (IDrawObject item in list_0)
            {
                if (LeadHelper.HasMicroJoint(item))
                {
                    flag = true;
                    if (list4.Count > 0 && list2.Count > 0)
                    {
                        list.Add(list4.ToList());
                        list.Add(list2.ToList());
                        list4.Clear();
                    }
                    else if (list2.Count > 0)
                    {
                        list.Add(list2.ToList());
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
                        list.Insert(0, list4.ToList());
                    }
                }
                else
                {
                    if (list4.Count > 0)
                    {
                        list.Add(list4.ToList());
                    }
                    list.Add(list2.ToList());
                }
            }
            else if (list3.Count > 0)
            {
                list.Insert(0, list3.ToList());
                if (list4.Count > 0)
                {
                    list.Insert(0, list4);
                }
            }
            if (list2.Count == 0 && list3.Count == 0 && list4.Count > 0)
            {
                list.Add(list4.ToList());
            }
            return list.Where((List<IDrawObject> list5) => list5.Count > 0).ToList();
        }

        private static void smethod_16(ref List<IDrawObject> list_0)
        {
            if (list_0.Count != 0)
            {
                while (list_0.Count > 0 && list_0[0].OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                {
                    list_0.RemoveAt(0);
                }
                while (list_0.Count > 0 && list_0.Last().OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                {
                    list_0.RemoveAt(list_0.Count - 1);
                }
            }
        }

    }
}
