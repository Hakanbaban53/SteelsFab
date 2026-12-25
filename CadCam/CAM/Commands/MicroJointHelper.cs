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

        public static bool IsValidObjectToGenerateMicroJoint(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            return drawObject.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore;
        }

        public static bool IsPointsConnected(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return IsPointsConnected(firstUnitPoint, secondUnitPoint, double_0);
        }

        public static bool IsPointsConnected(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double double1)
        {
            return firstUnitPoint.IsConnected(secondUnitPoint, double1);
        }

        public static bool IsParallelLines(LineTool firstLine, LineTool secondLine, double double1)
        {
            ArgumentNullException.ThrowIfNull(firstLine);
            double double_2 = LineHelper.LineAngle(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
            ArgumentNullException.ThrowIfNull(secondLine);
            double double_3 = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            if (firstLine.LineParam.StartPoint.IsConnected(secondLine.LineParam.StartPoint, double1) || firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.EndPoint, double1))
            {
                double_3 = LineHelper.LineAngle(secondLine.LineParam.EndPoint, secondLine.LineParam.StartPoint);
            }
            return double_2.EqualsInPrecision(double_3, double1);
        }

        public static bool IsSimillarArcs(ArcTool arcTool0, ArcTool arcTool1, double double1)
        {
            ArgumentNullException.ThrowIfNull(arcTool0);
            ArgumentNullException.ThrowIfNull(arcTool1);
            return arcTool0.ArcParam.CenterPoint.IsConnected(arcTool1.ArcParam.CenterPoint, double1) && arcTool0.ArcParam.Radius.EqualsInPrecision(arcTool1.ArcParam.Radius, double1);
        }

        public static List<IDrawObject> DeleteMicroJoints(List<IDrawObject> drawObjects, bool isOuterShape, int int0 = -1)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            int int_1 = (int0 != -1) ? int0 : drawObjects.FindIndex(LeadHelper.HasMicroJoint);
            int0 = int_1;
            int previousIndex = -1;
            GetIndexies(ref int_1, ref previousIndex, drawObjects, isOuterShape);
            if (int_1 != -1 && previousIndex != -1)
            {
                IDrawObject drawObject = drawObjects[int_1];
                IDrawObject otherDrawObject = drawObjects[previousIndex];
                bool flag = otherDrawObject.ObjectType == drawObject.ObjectType;
                List<IDrawObject> list = [];
                switch (flag)
                {
                    case false:
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                        break;
                    case true:
                        if (otherDrawObject.ObjectType == CommonEnums.EShape.Line)
                        {
                            LineTool lineTool_ = otherDrawObject as LineTool ?? throw new UnreachableException("drawObject2 has no value.");
                            LineTool line = drawObject as LineTool ?? throw new UnreachableException("drawObject has no value.");
                            list = Smethod0(lineTool_, line);
                        }
                        else if (otherDrawObject.ObjectType == CommonEnums.EShape.Arc)
                        {
                            ArcTool arcTool = (ArcTool)otherDrawObject;
                            ArcTool arcTool_ = drawObject as ArcTool ?? throw new UnreachableException("drawObject has no value.");
                            list = Smethod1(arcTool, arcTool_);
                            if (arcTool.ArcParam.StartAngle.EqualsInPrecision(arcTool.ArcParam.EndAngle, 0.1))
                            {
                                IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius));
                                shape.ShapeParam.CutEdgeNotCutEdgeInfo = arcTool.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                                drawObjects[previousIndex] = shape;
                            }
                        }
                        break;
                }
                {
                    foreach (IDrawObject item in list)
                    {
                        _ = drawObjects.Remove(item);
                    }
                    return drawObjects;
                }
            }
            return drawObjects;
        }

        private static List<IDrawObject> Smethod0(LineTool firstLine, LineTool secondLine)
        {
            List<IDrawObject> list = [];
            if (IsParallelLines(firstLine, secondLine, double_0))
            {
                if (IsPointsConnected(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint))
                {
                    if (Smethod2(firstLine) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstLine, secondLine))
                    {
                        firstLine.LineParam.EndPoint = secondLine.LineParam.EndPoint;
                        list.Add(secondLine);
                    }
                    else
                    {
                        secondLine.OperationMode.Mode = secondLine.OperationMode.PreviousMode;
                    }
                }
                else if (IsPointsConnected(firstLine.LineParam.StartPoint, secondLine.LineParam.EndPoint))
                {
                    if (Smethod2(firstLine) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstLine, secondLine))
                    {
                        firstLine.LineParam.StartPoint = secondLine.LineParam.StartPoint;
                        list.Add(secondLine);
                    }
                    else
                    {
                        secondLine.OperationMode.Mode = secondLine.OperationMode.PreviousMode;
                    }
                }
                else if (IsPointsConnected(firstLine.LineParam.StartPoint, secondLine.LineParam.StartPoint))
                {
                    if (Smethod2(firstLine) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstLine, secondLine))
                    {
                        LineTool line = LineTool.GetLine(new LineParameter(secondLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                        firstLine.LineParam.StartPoint = line.LineParam.StartPoint;
                        list.Add(secondLine);
                    }
                    else
                    {
                        secondLine.OperationMode.Mode = secondLine.OperationMode.PreviousMode;
                    }
                }
                else if (IsPointsConnected(firstLine.LineParam.EndPoint, secondLine.LineParam.EndPoint))
                {
                    if (Smethod2(firstLine) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstLine, secondLine))
                    {
                        LineTool line2 = LineTool.GetLine(new LineParameter(secondLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                        firstLine.LineParam.EndPoint = line2.LineParam.EndPoint;
                        list.Add(secondLine);
                    }
                    else
                    {
                        secondLine.OperationMode.Mode = secondLine.OperationMode.PreviousMode;
                    }
                }
            }
            else
            {
                secondLine.OperationMode.Mode = secondLine.OperationMode.PreviousMode;
            }
            return list;
        }

        private static List<IDrawObject> Smethod1(ArcTool firstArc, ArcTool secondArc)
        {
            List<IDrawObject> list = [];
            if (IsSimillarArcs(firstArc, secondArc, double_0))
            {
                if (IsPointsConnected(firstArc.ArcParam.EndPoint, secondArc.ArcParam.StartPoint))
                {
                    if (Smethod2(firstArc) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstArc, secondArc))
                    {
                        firstArc.ArcParam.EndPoint = secondArc.ArcParam.EndPoint;
                        list.Add(secondArc);
                    }
                    else
                    {
                        secondArc.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(firstArc.ArcParam.StartPoint, secondArc.ArcParam.EndPoint))
                {
                    if (Smethod2(firstArc) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstArc, secondArc))
                    {
                        firstArc.ArcParam.StartPoint = secondArc.ArcParam.StartPoint;
                        list.Add(secondArc);
                    }
                    else
                    {
                        secondArc.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(firstArc.ArcParam.StartPoint, secondArc.ArcParam.StartPoint))
                {
                    if (Smethod2(firstArc) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstArc, secondArc))
                    {
                        UnitPoint centerPoint = secondArc.ArcParam.CenterPoint;
                        double radius = secondArc.ArcParam.Radius;
                        UnitPoint startPoint = secondArc.ArcParam.StartPoint;
                        UnitPoint endPoint = secondArc.ArcParam.EndPoint;
                        CommonEnums.EArc3PDirection dir = secondArc.ArcParam.Direction = firstArc.ArcParam.Direction;
                        ArcParameter arcParameter = new(centerPoint, radius, startPoint, endPoint, dir, secondArc.ArcParam.IsGenerated)
                        {
                            IsLastCut = secondArc.ArcParam.IsLastCut,
                            CutEdgeNotCutEdgeInfo = secondArc.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
                        };
                        ArcTool arc = ArcTool.GetArc(arcParameter);
                        firstArc.ArcParam.EndPoint = arc.ArcParam.EndPoint;
                        list.Add(secondArc);
                    }
                    else
                    {
                        secondArc.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
                else if (IsPointsConnected(firstArc.ArcParam.EndPoint, secondArc.ArcParam.EndPoint))
                {
                    if (Smethod2(firstArc) && CutEdgeNotCutEdgeHelper.HaveSameMode(firstArc, secondArc))
                    {
                        UnitPoint centerPoint2 = secondArc.ArcParam.CenterPoint;
                        double radius2 = secondArc.ArcParam.Radius;
                        UnitPoint startPoint2 = secondArc.ArcParam.StartPoint;
                        UnitPoint endPoint2 = secondArc.ArcParam.EndPoint;
                        CommonEnums.EArc3PDirection dir2 = secondArc.ArcParam.Direction = firstArc.ArcParam.Direction;
                        ArcParameter arcParameter2 = new(centerPoint2, radius2, startPoint2, endPoint2, dir2, secondArc.ArcParam.IsGenerated)
                        {
                            IsLastCut = secondArc.ArcParam.IsLastCut,
                            CutEdgeNotCutEdgeInfo = secondArc.ArcParam.CutEdgeNotCutEdgeInfo.Clone()
                        };
                        ArcTool arc2 = ArcTool.GetArc(arcParameter2);
                        firstArc.ArcParam.EndPoint = arc2.ArcParam.EndPoint;
                        list.Add(secondArc);
                    }
                    else
                    {
                        secondArc.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }
                }
            }
            else
            {
                secondArc.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
            }
            return list;
        }

        public static void GetIndexies(ref int int0, ref int previousIndex, IReadOnlyList<IDrawObject> drawObjects, bool isOuterShape)
        {
            if (int0 != -1)
            {
                ArgumentNullException.ThrowIfNull(drawObjects);
                previousIndex = ShapeHelper.GetPreviousIndex(int0, drawObjects.Count);
                if (LeadHelper.HasMicroJoint(drawObjects[previousIndex]) && !IsMicroJointUsedForBevel(drawObjects[previousIndex]))
                {
                    int0 = previousIndex;
                    GetIndexies(ref int0, ref previousIndex, drawObjects, isOuterShape);
                }
            }
        }

        public static bool HasMicroJoint(CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            return HasMicroJoint(closeShape.CloseShapeParam.DrawingObjects);
        }

        public static bool HasMicroJoint(IReadOnlyList<IDrawObject> drawObjects)
        {
            return drawObjects.Any(LeadHelper.HasMicroJoint);
        }

        private static bool Smethod2(IDrawObject drawObject)
        {
            return IsValidObjectToGenerateMicroJoint(drawObject);
        }

        internal static void Smethod_3(CloseShapeTool closeShape, ToolPath toolPath)
        {
            LeadPoint? leadPoint = toolPath.FindLeadPoint(closeShape);
            if (leadPoint != null)
            {
                _ = toolPath.Remove(leadPoint);
            }
            if (closeShape.TopBevelCloseShape != null)
            {
                LeadPoint? leadPointByCloseShapeID = toolPath.FindLeadPointByCloseShapeID(closeShape.TopBevelCloseShape, BevelCuttingType.Top);
                if (leadPointByCloseShapeID != null)
                {
                    _ = toolPath.Remove(leadPointByCloseShapeID);
                }
            }
            if (closeShape.BottomBevelCloseShape != null)
            {
                LeadPoint? otherLeadPointByCloseShapeID = toolPath.FindLeadPointByCloseShapeID(closeShape.BottomBevelCloseShape, BevelCuttingType.Bottom);
                if (otherLeadPointByCloseShapeID != null)
                {
                    _ = toolPath.Remove(otherLeadPointByCloseShapeID);
                }
            }
        }

        internal static CloseShapeTool? Smethod_4(MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint)
        {
            if (microJointCloseShapeLeadPoint == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
            {
                List<IDrawObject> drawObjects = [];
                microJointCloseShapeLeadPoint.MicroJointLeadPoints.ForEach(microJointLeadPoint =>
                {
                    drawObjects.AddRange(microJointLeadPoint.DrawObjects.CloneWithSameId());
                });
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                if (closeShapeTool is null)
                {
                    return null;
                }
                closeShapeTool.IsOuterShape = ((CloseShapeTool)(microJointCloseShapeLeadPoint.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value."))).IsOuterShape;
                return closeShapeTool;
            }
            return null;
        }

        internal static CloseShapeTool? Smethod5(MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint, bool bool_0)
        {
            if (!bool_0)
            {
                return Smethod_4(microJointCloseShapeLeadPoint);
            }
            if (microJointCloseShapeLeadPoint == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
            {
                CloseShapeTool? closeShapeTool = microJointCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool;
                CloseShapeTool? closeShapeTool_ = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool, bool0: true);
                List<List<IDrawObject>>? list = Smethod_9(microJointCloseShapeLeadPoint, closeShapeTool_, bool_0);
                if (list != null && list.Count != 0)
                {
                    List<IDrawObject> drawObjects = [];
                    list.ForEach(drawObjects.AddRange);
                    CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                    if (closeShapeFromShapes is null || closeShapeTool is null)
                    {
                        return null;
                    }
                    closeShapeFromShapes.IsOuterShape = closeShapeTool.IsOuterShape;
                    return closeShapeFromShapes;
                }
                return null;
            }
            return null;
        }

        internal static List<IDrawObject>? Smethod_6(MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint)
        {
            if (microJointCloseShapeLeadPoint == null)
            {
                return null;
            }
            if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
            {
                List<IDrawObject> list = [];
                {
                    foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                    {
                        list.AddRange(microJointLeadPoint.DrawObjects);
                    }
                    return list;
                }
            }
            return null;
        }

        internal static List<List<IDrawObject>>? Smethod_9(MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint, CloseShapeTool? closeShape, bool bool_0)
        {
            if (microJointCloseShapeLeadPoint != null && closeShape != null)
            {
                List<List<IDrawObject>> drawObjects = [];
                List<IDrawObject> otherDrawObjects = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
                CommonEnums.EArc3PDirection eArc3PDirection_ = (!closeShape.IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                otherDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(otherDrawObjects, eArc3PDirection_, bool0: true);
                List<List<IDrawObject>> list = Smethod15(otherDrawObjects, bool_0);
                if (list != null && list.Count != 0)
                {
                    List<CloseShapeTool> closeShapes = [];
                    foreach (List<IDrawObject> thirdDrawObjects in list)
                    {
                        CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(thirdDrawObjects);
                        if (closeShapeTool != null)
                        {
                            closeShapeTool.OperationMode.Mode = thirdDrawObjects.First().OperationMode.Mode;
                            closeShapes.Add(closeShapeTool);
                            continue;
                        }
                        return null;
                    }
                    if (closeShapes != null && closeShapes.Count != 0)
                    {
                        List<LeadPoint> leadPoints = [];
                        foreach (CloseShapeTool otherCloseShape in closeShapes.ToList())
                        {
                            if (otherCloseShape.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
                            {
                                drawObjects.Add([.. otherCloseShape.CloseShapeParam.DrawingObjects]);
                                continue;
                            }
                            LeadPoint? leadPoint = Smethod11(otherCloseShape, microJointCloseShapeLeadPoint.MicroJointLeadPoints, leadPoints);
                            if (leadPoint != null && leadPoint.DrawObjects.Count < otherCloseShape.CloseShapeParam.DrawingObjects.Count)
                            {
                                List<IDrawObject> drawingObjects = otherCloseShape.CloseShapeParam.DrawingObjects;
                                int count = drawingObjects.FindIndex(drawObject2 => drawObject2.FamilyId == leadPoint.DrawObjects.First().FamilyId);
                                int num = drawingObjects.FindIndex(drawObject2 => drawObject2.FamilyId == leadPoint.DrawObjects.Last().FamilyId);
                                List<IDrawObject> fourthDrawObjects = [.. drawingObjects.Take(count)];
                                fourthDrawObjects.AddRange([.. leadPoint.DrawObjects]);
                                fourthDrawObjects.AddRange([.. drawingObjects.Skip(num + 1)]);
                                drawObjects.Add(fourthDrawObjects);
                            }
                            else if (leadPoint != null)
                            {
                                drawObjects.Add(leadPoint.DrawObjects);
                                leadPoints.Add(leadPoint);
                            }
                            else
                            {
                                drawObjects.Add([.. otherCloseShape.CloseShapeParam.DrawingObjects]);
                            }
                            _ = closeShapes.Remove(otherCloseShape);
                        }
                        List<IDrawObject> connectingMicroJointObjects = [];
                        for (int index = 0; index < drawObjects.Count; index++)
                        {
                            List<IDrawObject> list6 = drawObjects[index];
                            if (!LeadHelper.HasMicroJoint(list6.First()))
                            {
                                continue;
                            }
                            int previousIndex = ShapeHelper.GetPreviousIndex(index, drawObjects.Count);
                            List<IDrawObject> list7 = drawObjects[previousIndex];
                            int nextIndex = ShapeHelper.GetNextIndex(index, drawObjects.Count);
                            List<IDrawObject> list8 = drawObjects[nextIndex];
                            if (list7 != null && list8 != null)
                            {
                                IDrawObject idrawObject_ = list7.Last();
                                IDrawObject secondDrawObject = list8.First();
                                IDrawObject otherSecondDrawObject = list6.First();
                                IDrawObject firstDrawObject = list6.Last();
                                IDrawObject? drawObject = Smethod10(idrawObject_, otherSecondDrawObject);
                                if (drawObject != null)
                                {
                                    connectingMicroJointObjects.Add(drawObject);
                                    list6.Insert(0, drawObject);
                                }
                                drawObject = Smethod10(firstDrawObject, secondDrawObject);
                                if (drawObject != null)
                                {
                                    connectingMicroJointObjects.Add(drawObject);
                                    list6.Add(drawObject);
                                }
                            }
                        }
                        microJointCloseShapeLeadPoint.ConnectingMicroJointObjects = connectingMicroJointObjects;
                        return drawObjects;
                    }
                    microJointCloseShapeLeadPoint.MicroJointLeadPoints.ForEach(microJointLeadPoint =>
                    {
                        drawObjects.Add(microJointLeadPoint.DrawObjects);
                    });
                    return drawObjects;
                }
                return null;
            }
            return null;
        }

        private static LineTool? Smethod10(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject))
            {
                return null;
            }
            LineTool line = LineTool.GetLine(new LineParameter(ShapeHelper.GetEndPoint(firstDrawObject), ShapeHelper.GetStartPoint(secondDrawObject)));
            line.OperationMode.Mode = CommonEnums.EOperationMode.MicroJoint;
            return line;
        }

        private static LeadPoint? Smethod11(CloseShapeTool closeShape, List<MicroJointLeadPoint> microJointLeadPoints, List<LeadPoint> leadPoints)
        {
            List<IDrawObject> drawObjects = closeShape.CloseShapeParam.DrawingObjects;
            List<Tuple<LeadPoint, List<IDrawObject>>> list = [];
            for (int i = 0; i < microJointLeadPoints.Count; i++)
            {
                MicroJointLeadPoint microJointLeadPoint = microJointLeadPoints[i];
                if (microJointLeadPoint != null && !leadPoints.Exists(leadPoint => leadPoint == microJointLeadPoint) && microJointLeadPoint.OriginalDrawObject is CloseShapeTool closeShapeTool)
                {
                    List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                    if (drawingObjects.Any(idrawObject_0 => drawObjects.Any(drawObject => drawObject.FamilyId == idrawObject_0.FamilyId)))
                    {
                        list.Add(Tuple.Create((LeadPoint)microJointLeadPoint, drawingObjects));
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
                        if (tuple.Item2 != null && tuple.Item2.Any(idrawObject_0 => drawObjects.Any(drawObject => drawObject.Id == idrawObject_0.Id)))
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

        public static bool IsMicroJointUsedForBevel(IDrawObject drawObject)
        {
            if (drawObject != null && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
            {
                if (drawObject.ShapeParam.Bevel == null)
                {
                    return false;
                }
                IBevel bevel = drawObject.ShapeParam.Bevel;
                return (bevel.TopAngle > 0.0 && bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomAngle > 0.0 && bevel.BottomHeight > 0.0) || (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0));
            }
            return false;
        }

        internal static List<CloseShapeTool>? Smethod12(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            List<IDrawObject> list_ = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            List<List<IDrawObject>> list = Smethod13(list_);
            if (list != null && list.Count != 0)
            {
                List<CloseShapeTool> closeShapes = [];
                {
                    foreach (List<IDrawObject> item in list)
                    {
                        if (item != null && item.Count != 0)
                        {
                            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item, bool0: true);
                            if (closeShapeTool != null)
                            {
                                closeShapeTool.IsOuterShape = closeShape.IsOuterShape;
                                closeShapes.Add(closeShapeTool);
                            }
                        }
                    }
                    return closeShapes;
                }
            }
            return null;
        }

        internal static List<List<IDrawObject>> Smethod13(List<IDrawObject> list_0)
        {
            List<List<IDrawObject>> list = [];
            List<IDrawObject> drawObjects = [];
            foreach (IDrawObject item in list_0)
            {
                if (Smethod14(item))
                {
                    if (drawObjects.Count > 0)
                    {
                        list.Add([.. drawObjects]);
                    }
                    drawObjects.Clear();
                }
                else
                {
                    drawObjects.Add(item);
                }
            }
            if (drawObjects.Count > 0)
            {
                list.Add([.. drawObjects]);
            }
            _ = (list?.RemoveAll(list5 => list5 == null || list5.Count == 0));
            if (list != null && list.Count > 1)
            {
                List<IDrawObject>? otherDrawObjects = list.FirstOrDefault();
                List<IDrawObject>? thirdDrawObjects = list.LastOrDefault();
                if (otherDrawObjects != null && thirdDrawObjects != null)
                {
                    IDrawObject? drawObject = otherDrawObjects.FirstOrDefault();
                    IDrawObject? secondDrawObject = thirdDrawObjects.LastOrDefault();
                    if (drawObject != null && secondDrawObject != null && ShapeHelper.IsObjectsConnected(drawObject, secondDrawObject, bool0: true, bool1: false))
                    {
                        thirdDrawObjects.AddRange([.. otherDrawObjects]);
                        _ = list.Remove(otherDrawObjects);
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

        private static bool Smethod14(IDrawObject drawObject)
        {
            return LeadHelper.HasMicroJoint(drawObject);
        }

        internal static List<List<IDrawObject>> Smethod15(List<IDrawObject> list_0, bool bool_0)
        {
            if (!bool_0)
            {
                return Smethod13(list_0);
            }
            List<List<IDrawObject>> list = [];
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> otherDrawObjects = [];
            List<IDrawObject> thirdDrawObjects = [];
            bool flag = false;
            foreach (IDrawObject item in list_0)
            {
                if (LeadHelper.HasMicroJoint(item))
                {
                    flag = true;
                    if (thirdDrawObjects.Count > 0 && drawObjects.Count > 0)
                    {
                        list.Add([.. thirdDrawObjects]);
                        list.Add([.. drawObjects]);
                        thirdDrawObjects.Clear();
                    }
                    else if (drawObjects.Count > 0)
                    {
                        list.Add([.. drawObjects]);
                    }
                    thirdDrawObjects.Add(item);
                    drawObjects.Clear();
                }
                else if (!flag)
                {
                    otherDrawObjects.Add(item);
                }
                else
                {
                    drawObjects.Add(item);
                }
            }
            if (drawObjects.Count > 0)
            {
                if (otherDrawObjects.Count > 0)
                {
                    drawObjects.AddRange(otherDrawObjects);
                    list.Insert(0, drawObjects);
                    if (thirdDrawObjects.Count > 0)
                    {
                        list.Insert(0, [.. thirdDrawObjects]);
                    }
                }
                else
                {
                    if (thirdDrawObjects.Count > 0)
                    {
                        list.Add([.. thirdDrawObjects]);
                    }
                    list.Add([.. drawObjects]);
                }
            }
            else if (otherDrawObjects.Count > 0)
            {
                list.Insert(0, [.. otherDrawObjects]);
                if (thirdDrawObjects.Count > 0)
                {
                    list.Insert(0, thirdDrawObjects);
                }
            }
            if (drawObjects.Count == 0 && otherDrawObjects.Count == 0 && thirdDrawObjects.Count > 0)
            {
                list.Add([.. thirdDrawObjects]);
            }
            return [.. list.Where(list5 => list5.Count > 0)];
        }

        private static void Smethod16(ref List<IDrawObject> drawObjects)
        {
            if (drawObjects.Count != 0)
            {
                while (drawObjects.Count > 0 && drawObjects[0].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    drawObjects.RemoveAt(0);
                }
                while (drawObjects.Count > 0 && drawObjects.Last().OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    drawObjects.RemoveAt(drawObjects.Count - 1);
                }
            }
        }

    }
}
