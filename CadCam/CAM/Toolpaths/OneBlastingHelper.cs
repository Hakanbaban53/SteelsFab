using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    internal static class OneBlastingHelper
    {
        internal static void Smethod_0(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, BevelCuttingType bevelCuttingType)
        {
            if (firstCloseShape == null || secondCloseShape == null || bevelCuttingType == BevelCuttingType.Side || secondCloseShape.CloseShapeParam.DrawingObjects.Count == 0 || secondCloseShape.CloseShapeParam.DrawingObjects.Count == 1)
            {
                return;
            }
            List<IDrawObject>? list = secondCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            ShapeHelper.ConvertArcToCurve(list, bool0: true);
            bool isOuterShape;
            CommonEnums.EArc3PDirection eArc3PDirection_ = (!(isOuterShape = firstCloseShape.IsOuterShape)) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            List<IDrawObject> drawObjects = [];
            if (LoopHelper.HasLoops(firstCloseShape))
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(firstCloseShape, bool0: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                drawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, eArc3PDirection_, bool0: true);
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                _ = LoopHelper.DeleteLoopsAutomatic(closeShapeTool);
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                drawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            else
            {
                drawObjects = firstCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            drawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawObjects, eArc3PDirection_, bool0: true);
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject secondDrawObject = list[i];
                if (secondDrawObject != null)
                {
                    IDrawObject? drawObject = drawObjects.FirstOrDefault(drawObject2 => drawObject2.Id == secondDrawObject.Id);
                    if (drawObject != null)
                    {
                        ShapeHelper.OrderShape(drawObject, secondDrawObject);
                    }
                }
            }
            list = Smethod10(bevelCuttingType, list, drawObjects);
            if (Smethod1(isOuterShape, drawObjects, list, bevelCuttingType))
            {
                if (list != null && list.Count > 0)
                {
                    ShapeHelper.ConvertCurveToArc(list, bool0: true);
                }
                secondCloseShape.CloseShapeParam.DrawingObjects.Clear();
                secondCloseShape.CloseShapeParam.DrawingObjects.AddRange(list ?? throw new UnreachableException("list has no value."));
            }
        }

        private static bool Smethod1(bool isOuterShape, List<IDrawObject>? firstDrawObjects, List<IDrawObject>? secondDrawObjects, BevelCuttingType bevelCuttingType)
        {
            if (firstDrawObjects != null && secondDrawObjects != null && bevelCuttingType != BevelCuttingType.Side)
            {
                for (int i = 0; i < secondDrawObjects.Count; i++)
                {
                    IDrawObject drawObject = secondDrawObjects[i];
                    if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape && drawObject.ShapeParam.IsGeneratedObject())
                    {
                        secondDrawObjects.RemoveAt(i);
                        i--;
                    }
                }
                if (GeneratedCurveAddRemoveHelper.ShouldRemoveTransitionsForBevel(bevelCuttingType, isOuterShape))
                {
                    GeneratedCurveAddRemoveHelper.RemoveGeneratedObjects(firstDrawObjects);
                }
                for (int j = 0; j < secondDrawObjects.Count; j++)
                {
                    int num = j;
                    IDrawObject idrawObject_0 = secondDrawObjects[num];
                    if (idrawObject_0 == null)
                    {
                        continue;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(num, secondDrawObjects.Count);
                    if (nextIndex < 0)
                    {
                        continue;
                    }
                    IDrawObject idrawObject_1 = secondDrawObjects[nextIndex];
                    if (idrawObject_1 != null && (idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape || idrawObject_1.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape) && (idrawObject_1.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape || idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape) && !ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1))
                    {
                        CollisionStatus collisionStatus = Smethod8(idrawObject_0, idrawObject_1);
                        IDrawObject? drawObject2 = firstDrawObjects.FirstOrDefault(drawObject4 => drawObject4.Id == idrawObject_0.Id || drawObject4.FamilyId == idrawObject_0.FamilyId);
                        IDrawObject? drawObject3 = firstDrawObjects.FirstOrDefault(drawObject4 => drawObject4.Id == idrawObject_1.Id || drawObject4.FamilyId == idrawObject_1.FamilyId);
                        if (drawObject2 != null && drawObject3 != null && (ShapeHelper.IsBetweenNeighbours(drawObject2, drawObject3, firstDrawObjects) || collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection))
                        {
                            List<IDrawObject> list = [drawObject2, drawObject3];
                            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list);
                            _ = Smethod3(direction, idrawObject_0, idrawObject_1);
                        }
                    }
                }
                Smethod12(secondDrawObjects);
                if (ApplicationInfo.ApplicationMode != CommonEnums.EApplicationMode.PipeCam)
                {
                    Smethod13(ref secondDrawObjects);
                }
                _ = secondDrawObjects.RemoveAll(drawObject4 => drawObject4.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape);
                return true;
            }
            return false;
        }

        private static CommonEnums.PointUpdateStrategy Smethod2(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            IDrawObject drawObject = idrawObject_0.Clone();
            IDrawObject drawObject2 = idrawObject_1.Clone();
            ShapeHelper.SetShapeEndPoint(drawObject, unitPoint, bool_0: false);
            ShapeHelper.SetShapeEndPoint(drawObject2, unitPoint, bool_0: true);
            List<IDrawObject> list = [drawObject, drawObject2];
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list);
            if (direction == eArc3PDirection_0)
            {
                return CommonEnums.PointUpdateStrategy.UpdateEndPointAndStartPoint;
            }
            drawObject = idrawObject_0.Clone();
            drawObject2 = idrawObject_1.Clone();
            ShapeHelper.SetShapeEndPoint(drawObject, unitPoint, bool_0: true);
            ShapeHelper.SetShapeEndPoint(drawObject2, unitPoint, bool_0: false);
            List<IDrawObject> drawObjects = [drawObject, drawObject2];
            direction = ShapeHelper.GetDirection(drawObjects);
            return direction == eArc3PDirection_0
                ? CommonEnums.PointUpdateStrategy.UpdateStartPointAndEndPoint
                : CommonEnums.PointUpdateStrategy.UpdateEndPointAndStartPoint;
        }

        private static bool Smethod3(CommonEnums.EArc3PDirection eArc3PDirection_0, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (firstDrawObject != null && secondDrawObject != null)
            {
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool_ = (LineTool)firstDrawObject;
                    LineTool secondLine = (LineTool)secondDrawObject;
                    return Smethod4(lineTool_, secondLine, eArc3PDirection_0);
                }
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    LineTool lineTool_3 = (LineTool)firstDrawObject;
                    CurveTool curveTool_ = (CurveTool)secondDrawObject;
                    return Smethod5(lineTool_3, curveTool_);
                }
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    CurveTool curve = (CurveTool)firstDrawObject;
                    LineTool lineTool_4 = (LineTool)secondDrawObject;
                    return Smethod6(curve, lineTool_4);
                }
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool firstCurve = (CurveTool)firstDrawObject;
                    CurveTool secondCurve = (CurveTool)secondDrawObject;
                    return Smethod7(firstCurve, secondCurve);
                }
                return false;
            }
            return false;
        }

        private static bool Smethod4(LineTool firstLine, LineTool secondLine, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            double num = LineHelper.AngleBetweenTwoLines(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            if ((num % 180.0).EqualsInPrecision4(0.0))
            {
                return false;
            }
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, bool0: true, bool1: true);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            if (Smethod2(firstLine.Clone(), secondLine.Clone(), unitPoint, eArc3PDirection_0) == CommonEnums.PointUpdateStrategy.UpdateEndPointAndStartPoint)
            {
                firstLine.LineParam.EndPoint = unitPoint;
                secondLine.LineParam.StartPoint = unitPoint;
            }
            else
            {
                firstLine.LineParam.StartPoint = unitPoint;
                secondLine.LineParam.EndPoint = unitPoint;
            }
            return true;
        }

        private static bool Smethod5(LineTool line, CurveTool curve)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            if (IntersectionHelper.CurveLineIntersection(curve, line, ref unitPoint_, ref secondUnitPoint, bool0: true) != 0 && !(unitPoint_ == UnitPoint.Empty))
            {
                UnitPoint unitPoint = unitPoint_;
                line.LineParam.EndPoint = unitPoint;
                curve.CurveParam.StartPoint = unitPoint;
                return true;
            }
            return false;
        }

        private static bool Smethod6(CurveTool curve, LineTool line)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            if (IntersectionHelper.CurveLineIntersection(curve, line, ref unitPoint_, ref secondUnitPoint, bool0: false) != 0 && !(unitPoint_ == UnitPoint.Empty))
            {
                UnitPoint unitPoint = unitPoint_;
                curve.CurveParam.EndPoint = unitPoint;
                line.LineParam.StartPoint = unitPoint;
                return true;
            }
            return false;
        }

        private static bool Smethod7(CurveTool firstCurve, CurveTool secondCurve)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(firstCurve, secondCurve, ref unitPoint_, ref secondUnitPoint) != 0 && !(unitPoint_ == UnitPoint.Empty))
            {
                UnitPoint unitPoint = unitPoint_;
                if (ShapeHelper.IsObjectsConnected(firstCurve, secondCurve))
                {
                    double double_ = 0.01;
                    UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(firstCurve, secondCurve, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint != UnitPoint.Empty)
                    {
                        if (unitPoint_.EqualsInPrecision(connectionPoint, double_) && !secondUnitPoint.EqualsInPrecision(connectionPoint, double_))
                        {
                            unitPoint = secondUnitPoint;
                        }
                        else if (secondUnitPoint.EqualsInPrecision(connectionPoint, double_) && !unitPoint_.EqualsInPrecision(connectionPoint, double_))
                        {
                            unitPoint = unitPoint_;
                        }
                    }
                    else
                    {
                        unitPoint = IntersectionHelper.ChooseCurveCurveIntersection(firstCurve, secondCurve, unitPoint_, secondUnitPoint);
                    }
                }
                else
                {
                    unitPoint = IntersectionHelper.ChooseCurveCurveIntersection(firstCurve, secondCurve, unitPoint_, secondUnitPoint);
                }
                if (unitPoint == UnitPoint.Empty)
                {
                    return false;
                }
                firstCurve.CurveParam.EndPoint = unitPoint;
                secondCurve.CurveParam.StartPoint = unitPoint;
                return true;
            }
            return false;
        }

        private static CollisionStatus Smethod8(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            CollisionStatus collisionStatus = new()
            {
                Intersection = CollisionStatus.IntersectionStatus.NoIntersection
            };
            CollisionStatus collisionStatus2 = collisionStatus;
            IDrawObject drawObject = idrawObject_0.Clone();
            IDrawObject drawObject2 = idrawObject_1.Clone();
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line && drawObject2.ObjectType == CommonEnums.EShape.Line)
            {
                LineTool? lineTool = drawObject as LineTool;
                LineTool? lineTool2 = drawObject2 as LineTool;
                UnitPoint unitPoint = LineHelper.LinesIntersectPoint((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint, (lineTool2 ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.StartPoint, lineTool2.LineParam.EndPoint, bool0: false, bool1: false);
                if (unitPoint == UnitPoint.Empty)
                {
                    return collisionStatus2;
                }
                collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Line && drawObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                LineTool? lineTool_ = drawObject as LineTool;
                CurveTool curveTool_ = (CurveTool)drawObject2;
                UnitPoint unitPoint_ = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_, lineTool_, ref unitPoint_, ref unitPoint_2, bool0: true) == 0 || unitPoint_ == UnitPoint.Empty)
                {
                    return collisionStatus2;
                }
                collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve && drawObject2.ObjectType == CommonEnums.EShape.Line)
            {
                CurveTool? curve = drawObject as CurveTool;
                LineTool? lineTool_2 = drawObject2 as LineTool;
                UnitPoint unitPoint_3 = UnitPoint.Empty;
                UnitPoint unitPoint_4 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curve, lineTool_2, ref unitPoint_3, ref unitPoint_4, bool0: false) == 0 || unitPoint_3 == UnitPoint.Empty)
                {
                    return collisionStatus2;
                }
                collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve && drawObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool? firstCurve = drawObject as CurveTool;
                CurveTool secondCurve = (CurveTool)drawObject2;
                UnitPoint unitPoint_5 = UnitPoint.Empty;
                UnitPoint unitPoint_6 = UnitPoint.Empty;
                if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(firstCurve, secondCurve, ref unitPoint_5, ref unitPoint_6) == 0 || unitPoint_5 == UnitPoint.Empty)
                {
                    return collisionStatus2;
                }
                collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus2;
        }

        private static List<IDrawObject>? Smethod10(BevelCuttingType bevelCuttingType, List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            BevelVGroove bevelVGroove = new()
            {
                IsTemp = true
            };
            BevelVGroove currentBevel = bevelVGroove;
            foreach (IDrawObject item in list_1)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    item.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(currentBevel);
                }
                else
                {
                    item.ShapeParam.Bevel.IsTemp = true;
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            item.ShapeParam.Bevel.TopAngle = 0.0;
                            item.ShapeParam.Bevel.TopHeight = 0.0;
                            break;
                        case BevelCuttingType.Bottom:
                            item.ShapeParam.Bevel.BottomAngle = 0.0;
                            item.ShapeParam.Bevel.BottomHeight = 0.0;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
                item.OperationMode = new OperationInfo(CommonEnums.EOperationMode.OpenShape);
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
            if (!loops.IsNullOrEmpty())
            {
                _ = list_0.RemoveAll(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            }
            for (int num = 0; num < list_1.Count; num++)
            {
                IDrawObject gparam_ = list_1[num];
                Tuple<int, IDrawObject>? tuple = ShapeHelper.FindWithIndex(gparam_, list_0, Smethod11);
                if (tuple != null)
                {
                    list_1[num] = tuple.Item2;
                    list_0.RemoveAt(tuple.Item1);
                }
            }
            for (int index = 0; index < list_1.Count; index++)
            {
                IDrawObject drawObject = list_1[index];
                if (drawObject != null && drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.IsTemp && drawObject.ShapeParam.IsGeneratedObject())
                {
                    list_1.RemoveAt(index);
                    index--;
                }
            }
            IEnumerable<IDrawObject> enumerable = list_0.Where(drawObject3 => drawObject3.ShapeParam.IsGeneratedObject());
            if (!enumerable.IsNullOrEmpty())
            {
                foreach (IDrawObject item2 in enumerable)
                {
                    if (item2.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        continue;
                    }
                    List<int> list = ShapeHelper.GetConnectedShapeIndices(item2, list_1);
                    if (list.IsNullOrEmpty())
                    {
                        continue;
                    }
                    int num3 = list.First();
                    IDrawObject firstDrawObject = list_1[num3];
                    if (firstDrawObject != null)
                    {
                        int num4 = -1;
                        num4 = (!ShapeHelper.IsObjectsConnected(firstDrawObject, item2, bool0: true)) ? ShapeHelper.GetNextIndex(num3, list_1.Count) : num3;
                        if (num4 >= 0)
                        {
                            list_1.Insert(num4, item2);
                        }
                    }
                }
            }
            if (!loops.IsNullOrEmpty())
            {
                foreach (List<IDrawObject> item3 in loops)
                {
                    IDrawObject idrawObject_ = item3.First();
                    IDrawObject idrawObject_2 = item3.Last();
                    List<int> connectedShapeIndices = ShapeHelper.GetConnectedShapeIndices(idrawObject_, list_1);
                    if (connectedShapeIndices.IsNullOrEmpty())
                    {
                        connectedShapeIndices = ShapeHelper.GetConnectedShapeIndices(idrawObject_2, list_1);
                        if (!connectedShapeIndices.IsNullOrEmpty())
                        {
                            list_1.InsertRange(connectedShapeIndices.First(), item3);
                        }
                        continue;
                    }
                    int int_ = connectedShapeIndices.First();
                    int nextIndex = ShapeHelper.GetNextIndex(int_, list_1.Count);
                    if (nextIndex >= 0)
                    {
                        list_1.InsertRange(nextIndex, item3);
                    }
                }
            }
            return list_1;
        }

        private static bool Smethod11(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            return firstDrawObject.Id == secondDrawObject.Id || firstDrawObject.FamilyId == secondDrawObject.FamilyId;
        }

        private static void Smethod12(List<IDrawObject> drawObjects)
        {
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(drawObject, drawObjects, bool_0: false);
                if (drawObject == null || nextNonLoopShape == null || ShapeHelper.IsObjectsConnected(drawObject, nextNonLoopShape))
                {
                    continue;
                }
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                UnitPoint startPoint = ShapeHelper.GetStartPoint(nextNonLoopShape);
                if (IntersectionHelper.ContainsPointOnEdge(nextNonLoopShape, endPoint))
                {
                    if (nextNonLoopShape.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
                    {
                        ShapeHelper.SetShapeEndPoint(nextNonLoopShape, endPoint, bool_0: true);
                    }
                }
                else if (IntersectionHelper.ContainsPointOnEdge(drawObject, startPoint))
                {
                    if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
                    {
                        ShapeHelper.SetShapeEndPoint(drawObject, startPoint, bool_0: false);
                    }
                }
                else
                {
                    LineTool line = LineTool.GetLine(new LineParameter(endPoint, startPoint));
                    line.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
                    int index = drawObjects.IndexOf(nextNonLoopShape);
                    drawObjects.Insert(index, line);
                }
            }
        }

        private static void Smethod13(ref List<IDrawObject> drawObjects)
        {
            bool flag = false;
            for (int i = 0; i < drawObjects.Count - 1; i++)
            {
                LineTool? lineTool_ = null;
                CurveTool? curveTool_ = null;
                IDrawObject drawObject = drawObjects[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        curveTool_ = curve;
                        break;
                    case { ObjectType: CommonEnums.EShape.Line }:
                        lineTool_ = (LineTool)drawObject;
                        break;
                    default:
                        break;
                }
                int num = (i + 1) % drawObjects.Count;
                for (int j = num; j < drawObjects.Count; j++)
                {
                    IDrawObject drawObject2 = drawObjects[j];
                    flag = false;
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint = UnitPoint.Empty;
                    HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = HitUtil.ResolveIntersectionStatus.NonIntersecting;
                    if (drawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        resolveIntersectionStatus = HitUtil.IsIntersectsWithLine(lineTool_, drawObject2, ref unitPoint_, ref unitPoint, CommonConstants.ResolveTolerance);
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        resolveIntersectionStatus = HitUtil.IsIntersectsWithCurve(curveTool_, drawObject2, ref unitPoint_, ref unitPoint, CommonConstants.ResolveTolerance);
                    }
                    if (drawObject2.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Curve)
                    {
                    }
                    switch (resolveIntersectionStatus)
                    {
                        case HitUtil.ResolveIntersectionStatus.ShapeClosed:
                            return;
                        case HitUtil.ResolveIntersectionStatus.NonIntersecting:
                        default:
                            continue;
                        case HitUtil.ResolveIntersectionStatus.Shape1InsideShape2:
                            drawObjects.RemoveAt(i);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.Parallel:
                        case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
                            drawObjects.RemoveAt(j);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.IsIntersecting:
                        case HitUtil.ResolveIntersectionStatus.Overlaps:
                            if (ShapeHelper.IsInnerPathShorter(drawObjects, i, j))
                            {
                                ShapeHelper.SetShapeEndPoint(drawObject, unitPoint_, bool_0: false);
                                ShapeHelper.SetShapeEndPoint(drawObject2, unitPoint_, bool_0: true);
                                for (int k = i + 1; k < j; k++)
                                {
                                    drawObjects.RemoveAt(i + 1);
                                }
                            }
                            else
                            {
                                ShapeHelper.SetShapeEndPoint(drawObject, unitPoint_, bool_0: true);
                                ShapeHelper.SetShapeEndPoint(drawObject2, unitPoint_, bool_0: false);
                                if (i == 0 && j == drawObjects.Count - 1)
                                {
                                    break;
                                }
                                ShapeHelper.KeepShapesBetween(drawObjects, i, j);
                            }
                            flag = true;
                            break;
                    }
                    break;
                }
                if (flag)
                {
                    i = -1;
                }
            }
        }

        internal static void Smethod14(List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            if (firstDrawObjects == null || secondDrawObjects == null)
            {
                return;
            }
            for (int i = 0; i < firstDrawObjects.Count; i++)
            {
                IDrawObject firstDrawObject = firstDrawObjects[i];
                if (firstDrawObject.ObjectType != CommonEnums.EShape.Line)
                {
                    continue;
                }
                int nextIndex = ShapeHelper.GetNextIndex(i, firstDrawObjects.Count);
                IDrawObject idrawObject_1 = firstDrawObjects[nextIndex];
                if (idrawObject_1.ObjectType == CommonEnums.EShape.Line)
                {
                    IDrawObject? drawObject = secondDrawObjects.FirstOrDefault(drawObject3 => drawObject3.Id == firstDrawObject.Id || drawObject3.FamilyId == firstDrawObject.FamilyId);
                    IDrawObject? drawObject2 = secondDrawObjects.FirstOrDefault(drawObject3 => drawObject3.Id == idrawObject_1.Id || drawObject3.FamilyId == idrawObject_1.FamilyId);
                    if (drawObject != null && drawObject2 != null && ShapeHelper.IsBetweenNeighbours(drawObject, drawObject2, secondDrawObjects) && !ShapeHelper.IsObjectsConnected(firstDrawObject, idrawObject_1))
                    {
                        List<IDrawObject> list = [drawObject, drawObject2];
                        CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list);
                        _ = Smethod4((LineTool)firstDrawObject, (LineTool)idrawObject_1, direction);
                    }
                }
            }
        }

        internal static IDrawObject Smethod15(IDrawObject secondDrawObject, List<IDrawObject> drawObjects)
        {
            if (secondDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                IDrawObject? drawObject = drawObjects.FirstOrDefault(drawObject2 => drawObject2.Id == secondDrawObject.Id || drawObject2.FamilyId == secondDrawObject.FamilyId);
                if (drawObject != null && drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(drawObject, drawObjects);
                    IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(drawObject, drawObjects);
                    LineTool lineTool = (LineTool)ShapeHelper.CloneDrawingObjectWithSameId(secondDrawObject);
                    bool flag = Smethod16(lineTool, drawObject, previousNonLoopShape, bool_0: true);
                    bool flag2 = Smethod16(lineTool, drawObject, nextNonLoopShape, bool_0: false);
                    return !flag && !flag2 ? secondDrawObject : lineTool;
                }
                return secondDrawObject;
            }
            return secondDrawObject;
        }

        private static bool Smethod16(LineTool line, IDrawObject firstDrawObject, IDrawObject? secondDrawObject, bool bool_0)
        {
            if (secondDrawObject != null && secondDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                LineTool? lineTool = ShapeHelper.CloneDrawingObjectWithSameId(secondDrawObject) as LineTool;
                ShapeHelper.OrderShape(firstDrawObject, line);
                UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, (lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint, bool0: true, bool1: false);
                if (unitPoint == UnitPoint.Empty)
                {
                    return false;
                }
                if (!IntersectionHelper.ContainsPointOnEdge(lineTool, unitPoint))
                {
                    return false;
                }
                if (bool_0)
                {
                    line.LineParam.StartPoint = unitPoint;
                }
                else
                {
                    line.LineParam.EndPoint = unitPoint;
                }
                return true;
            }
            return false;
        }

    }
}
