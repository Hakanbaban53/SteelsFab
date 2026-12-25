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
        internal static void Smethod_0(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, BevelCuttingType bevelCuttingType_0)
        {
            if (closeShapeTool_0 == null || closeShapeTool_1 == null || bevelCuttingType_0 == BevelCuttingType.Side || closeShapeTool_1.CloseShapeParam.DrawingObjects.Count == 0 || closeShapeTool_1.CloseShapeParam.DrawingObjects.Count == 1)
            {
                return;
            }
            List<IDrawObject>? list = closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId();
            ShapeHelper.ConvertArcToCurve(list, bool0: true);
            bool isOuterShape;
            CommonEnums.EArc3PDirection eArc3PDirection_ = (!(isOuterShape = closeShapeTool_0.IsOuterShape)) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
            List<IDrawObject> list2 = [];
            if (LoopHelper.HasLoops(closeShapeTool_0))
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true);
                List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                drawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, eArc3PDirection_, bool0: true);
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                _ = LoopHelper.DeleteLoopsAutomatic(closeShapeTool);
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                list2 = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            else
            {
                list2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            list2 = ShapeHelper.ArrangeShapesInContinuousOrder(list2, eArc3PDirection_, bool0: true);
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject idrawObject_0 = list[i];
                if (idrawObject_0 != null)
                {
                    IDrawObject? drawObject = list2.FirstOrDefault(drawObject2 => drawObject2.Id == idrawObject_0.Id);
                    if (drawObject != null)
                    {
                        ShapeHelper.OrderShape(drawObject, idrawObject_0);
                    }
                }
            }
            list = Smethod10(bevelCuttingType_0, list, list2);
            if (Smethod1(isOuterShape, list2, list, bevelCuttingType_0))
            {
                if (list != null && list.Count > 0)
                {
                    ShapeHelper.ConvertCurveToArc(list, bool0: true);
                }
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list ?? throw new UnreachableException("list has no value."));
            }
        }

        private static bool Smethod1(bool bool_0, List<IDrawObject>? list_0, List<IDrawObject>? list_1, BevelCuttingType bevelCuttingType_0)
        {
            if (list_0 != null && list_1 != null && bevelCuttingType_0 != BevelCuttingType.Side)
            {
                for (int i = 0; i < list_1.Count; i++)
                {
                    IDrawObject drawObject = list_1[i];
                    if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape && drawObject.ShapeParam.IsGeneratedObject())
                    {
                        list_1.RemoveAt(i);
                        i--;
                    }
                }
                if (GeneratedCurveAddRemoveHelper.ShouldRemoveTransitionsForBevel(bevelCuttingType_0, bool_0))
                {
                    GeneratedCurveAddRemoveHelper.RemoveGeneratedObjects(list_0);
                }
                for (int j = 0; j < list_1.Count; j++)
                {
                    int num = j;
                    IDrawObject idrawObject_0 = list_1[num];
                    if (idrawObject_0 == null)
                    {
                        continue;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(num, list_1.Count);
                    if (nextIndex < 0)
                    {
                        continue;
                    }
                    IDrawObject idrawObject_1 = list_1[nextIndex];
                    if (idrawObject_1 != null && (idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape || idrawObject_1.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape) && (idrawObject_1.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape || idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape) && !ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1))
                    {
                        CollisionStatus collisionStatus = Smethod8(idrawObject_0, idrawObject_1);
                        IDrawObject? drawObject2 = list_0.FirstOrDefault(drawObject4 => drawObject4.Id == idrawObject_0.Id || drawObject4.FamilyId == idrawObject_0.FamilyId);
                        IDrawObject? drawObject3 = list_0.FirstOrDefault(drawObject4 => drawObject4.Id == idrawObject_1.Id || drawObject4.FamilyId == idrawObject_1.FamilyId);
                        if (drawObject2 != null && drawObject3 != null && (ShapeHelper.IsBetweenNeighbours(drawObject2, drawObject3, list_0) || collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection))
                        {
                            List<IDrawObject> list = [drawObject2, drawObject3];
                            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list);
                            _ = Smethod3(direction, idrawObject_0, idrawObject_1);
                        }
                    }
                }
                Smethod12(list_1);
                if (ApplicationInfo.ApplicationMode != CommonEnums.EApplicationMode.PipeCam)
                {
                    Smethod13(ref list_1);
                }
                _ = list_1.RemoveAll(drawObject4 => drawObject4.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape);
                return true;
            }
            return false;
        }

        private static CommonEnums.PointUpdateStrategy Smethod2(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            IDrawObject drawObject = idrawObject_0.Clone();
            IDrawObject drawObject2 = idrawObject_1.Clone();
            ShapeHelper.SetShapeEndPoint(drawObject, unitPoint_0, bool_0: false);
            ShapeHelper.SetShapeEndPoint(drawObject2, unitPoint_0, bool_0: true);
            List<IDrawObject> list = [drawObject, drawObject2];
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list);
            if (direction == eArc3PDirection_0)
            {
                return CommonEnums.PointUpdateStrategy.UpdateEndPointAndStartPoint;
            }
            drawObject = idrawObject_0.Clone();
            drawObject2 = idrawObject_1.Clone();
            ShapeHelper.SetShapeEndPoint(drawObject, unitPoint_0, bool_0: true);
            ShapeHelper.SetShapeEndPoint(drawObject2, unitPoint_0, bool_0: false);
            List<IDrawObject> list2 = [drawObject, drawObject2];
            direction = ShapeHelper.GetDirection(list2);
            return direction == eArc3PDirection_0
                ? CommonEnums.PointUpdateStrategy.UpdateStartPointAndEndPoint
                : CommonEnums.PointUpdateStrategy.UpdateEndPointAndStartPoint;
        }

        private static bool Smethod3(CommonEnums.EArc3PDirection eArc3PDirection_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0 != null && idrawObject_1 != null)
            {
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line && idrawObject_1.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool_ = (LineTool)idrawObject_0;
                    LineTool lineTool_2 = (LineTool)idrawObject_1;
                    return Smethod4(lineTool_, lineTool_2, eArc3PDirection_0);
                }
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line && idrawObject_1.ObjectType == CommonEnums.EShape.Curve)
                {
                    LineTool lineTool_3 = (LineTool)idrawObject_0;
                    CurveTool curveTool_ = (CurveTool)idrawObject_1;
                    return Smethod5(lineTool_3, curveTool_);
                }
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve && idrawObject_1.ObjectType == CommonEnums.EShape.Line)
                {
                    CurveTool curveTool_2 = (CurveTool)idrawObject_0;
                    LineTool lineTool_4 = (LineTool)idrawObject_1;
                    return Smethod6(curveTool_2, lineTool_4);
                }
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve && idrawObject_1.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool_3 = (CurveTool)idrawObject_0;
                    CurveTool curveTool_4 = (CurveTool)idrawObject_1;
                    return Smethod7(curveTool_3, curveTool_4);
                }
                return false;
            }
            return false;
        }

        private static bool Smethod4(LineTool lineTool_0, LineTool lineTool_1, CommonEnums.EArc3PDirection eArc3PDirection_0)
        {
            double num = LineHelper.AngleBetweenTwoLines(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
            if ((num % 180.0).EqualsInPrecision4(0.0))
            {
                return false;
            }
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, bool0: true, bool1: true);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            if (Smethod2(lineTool_0.Clone(), lineTool_1.Clone(), unitPoint, eArc3PDirection_0) == CommonEnums.PointUpdateStrategy.UpdateEndPointAndStartPoint)
            {
                lineTool_0.LineParam.EndPoint = unitPoint;
                lineTool_1.LineParam.StartPoint = unitPoint;
            }
            else
            {
                lineTool_0.LineParam.StartPoint = unitPoint;
                lineTool_1.LineParam.EndPoint = unitPoint;
            }
            return true;
        }

        private static bool Smethod5(LineTool lineTool_0, CurveTool curveTool_0)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_, ref unitPoint_2, bool0: true) != 0 && !(unitPoint_ == UnitPoint.Empty))
            {
                UnitPoint unitPoint = unitPoint_;
                lineTool_0.LineParam.EndPoint = unitPoint;
                curveTool_0.CurveParam.StartPoint = unitPoint;
                return true;
            }
            return false;
        }

        private static bool Smethod6(CurveTool curveTool_0, LineTool lineTool_0)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_, ref unitPoint_2, bool0: false) != 0 && !(unitPoint_ == UnitPoint.Empty))
            {
                UnitPoint unitPoint = unitPoint_;
                curveTool_0.CurveParam.EndPoint = unitPoint;
                lineTool_0.LineParam.StartPoint = unitPoint;
                return true;
            }
            return false;
        }

        private static bool Smethod7(CurveTool curveTool_0, CurveTool curveTool_1)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(curveTool_0, curveTool_1, ref unitPoint_, ref unitPoint_2) != 0 && !(unitPoint_ == UnitPoint.Empty))
            {
                UnitPoint unitPoint = unitPoint_;
                if (ShapeHelper.IsObjectsConnected(curveTool_0, curveTool_1))
                {
                    double double_ = 0.01;
                    UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(curveTool_0, curveTool_1, CommonConstants.CamCorrectCountourTolerance);
                    if (connectionPoint != UnitPoint.Empty)
                    {
                        if (unitPoint_.EqualsInPrecision(connectionPoint, double_) && !unitPoint_2.EqualsInPrecision(connectionPoint, double_))
                        {
                            unitPoint = unitPoint_2;
                        }
                        else if (unitPoint_2.EqualsInPrecision(connectionPoint, double_) && !unitPoint_.EqualsInPrecision(connectionPoint, double_))
                        {
                            unitPoint = unitPoint_;
                        }
                    }
                    else
                    {
                        unitPoint = IntersectionHelper.ChooseCurveCurveIntersection(curveTool_0, curveTool_1, unitPoint_, unitPoint_2);
                    }
                }
                else
                {
                    unitPoint = IntersectionHelper.ChooseCurveCurveIntersection(curveTool_0, curveTool_1, unitPoint_, unitPoint_2);
                }
                if (unitPoint == UnitPoint.Empty)
                {
                    return false;
                }
                curveTool_0.CurveParam.EndPoint = unitPoint;
                curveTool_1.CurveParam.StartPoint = unitPoint;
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
                CurveTool? curveTool_2 = drawObject as CurveTool;
                LineTool? lineTool_2 = drawObject2 as LineTool;
                UnitPoint unitPoint_3 = UnitPoint.Empty;
                UnitPoint unitPoint_4 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_2, lineTool_2, ref unitPoint_3, ref unitPoint_4, bool0: false) == 0 || unitPoint_3 == UnitPoint.Empty)
                {
                    return collisionStatus2;
                }
                collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve && drawObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool? curveTool_3 = drawObject as CurveTool;
                CurveTool curveTool_4 = (CurveTool)drawObject2;
                UnitPoint unitPoint_5 = UnitPoint.Empty;
                UnitPoint unitPoint_6 = UnitPoint.Empty;
                if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(curveTool_3, curveTool_4, ref unitPoint_5, ref unitPoint_6) == 0 || unitPoint_5 == UnitPoint.Empty)
                {
                    return collisionStatus2;
                }
                collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
            }
            return collisionStatus2;
        }

        private static List<IDrawObject>? Smethod10(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, List<IDrawObject> list_1)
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
                    switch (bevelCuttingType_0)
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
            for (int num2 = 0; num2 < list_1.Count; num2++)
            {
                IDrawObject drawObject = list_1[num2];
                if (drawObject != null && drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.IsTemp && drawObject.ShapeParam.IsGeneratedObject())
                {
                    list_1.RemoveAt(num2);
                    num2--;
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
                    IDrawObject drawObject2 = list_1[num3];
                    if (drawObject2 != null)
                    {
                        int num4 = -1;
                        num4 = (!ShapeHelper.IsObjectsConnected(drawObject2, item2, bool0: true)) ? ShapeHelper.GetNextIndex(num3, list_1.Count) : num3;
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
                    List<int> list2 = ShapeHelper.GetConnectedShapeIndices(idrawObject_, list_1);
                    if (list2.IsNullOrEmpty())
                    {
                        list2 = ShapeHelper.GetConnectedShapeIndices(idrawObject_2, list_1);
                        if (!list2.IsNullOrEmpty())
                        {
                            list_1.InsertRange(list2.First(), item3);
                        }
                        continue;
                    }
                    int int_ = list2.First();
                    int nextIndex = ShapeHelper.GetNextIndex(int_, list_1.Count);
                    if (nextIndex >= 0)
                    {
                        list_1.InsertRange(nextIndex, item3);
                    }
                }
            }
            return list_1;
        }

        private static bool Smethod11(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            return idrawObject_0.Id == idrawObject_1.Id || idrawObject_0.FamilyId == idrawObject_1.FamilyId;
        }

        private static void Smethod12(List<IDrawObject> list_0)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                IDrawObject? drawObject2 = ShapeHelper.GetNextNonLoopShape(drawObject, list_0, bool_0: false);
                if (drawObject == null || drawObject2 == null || ShapeHelper.IsObjectsConnected(drawObject, drawObject2))
                {
                    continue;
                }
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
                if (IntersectionHelper.ContainsPointOnEdge(drawObject2, endPoint))
                {
                    if (drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
                    {
                        ShapeHelper.SetShapeEndPoint(drawObject2, endPoint, bool_0: true);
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
                    int index = list_0.IndexOf(drawObject2);
                    list_0.Insert(index, line);
                }
            }
        }

        private static void Smethod13(ref List<IDrawObject> list_0)
        {
            bool flag = false;
            for (int i = 0; i < list_0.Count - 1; i++)
            {
                LineTool? lineTool_ = null;
                CurveTool? curveTool_ = null;
                IDrawObject drawObject = list_0[i];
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
                int num = (i + 1) % list_0.Count;
                for (int j = num; j < list_0.Count; j++)
                {
                    IDrawObject drawObject2 = list_0[j];
                    flag = false;
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = HitUtil.ResolveIntersectionStatus.NonIntersecting;
                    if (drawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        resolveIntersectionStatus = HitUtil.IsIntersectsWithLine(lineTool_, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
                    }
                    else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        resolveIntersectionStatus = HitUtil.IsIntersectsWithCurve(curveTool_, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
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
                            list_0.RemoveAt(i);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.Parallel:
                        case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
                            list_0.RemoveAt(j);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.IsIntersecting:
                        case HitUtil.ResolveIntersectionStatus.Overlaps:
                            if (ShapeHelper.IsInnerPathShorter(list_0, i, j))
                            {
                                ShapeHelper.SetShapeEndPoint(drawObject, unitPoint_, bool_0: false);
                                ShapeHelper.SetShapeEndPoint(drawObject2, unitPoint_, bool_0: true);
                                for (int k = i + 1; k < j; k++)
                                {
                                    list_0.RemoveAt(i + 1);
                                }
                            }
                            else
                            {
                                ShapeHelper.SetShapeEndPoint(drawObject, unitPoint_, bool_0: true);
                                ShapeHelper.SetShapeEndPoint(drawObject2, unitPoint_, bool_0: false);
                                if (i == 0 && j == list_0.Count - 1)
                                {
                                    break;
                                }
                                ShapeHelper.KeepShapesBetween(list_0, i, j);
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

        internal static void Smethod14(List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            if (list_0 == null || list_1 == null)
            {
                return;
            }
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject idrawObject_0 = list_0[i];
                if (idrawObject_0.ObjectType != CommonEnums.EShape.Line)
                {
                    continue;
                }
                int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
                IDrawObject idrawObject_1 = list_0[nextIndex];
                if (idrawObject_1.ObjectType == CommonEnums.EShape.Line)
                {
                    IDrawObject? drawObject = list_1.FirstOrDefault(drawObject3 => drawObject3.Id == idrawObject_0.Id || drawObject3.FamilyId == idrawObject_0.FamilyId);
                    IDrawObject? drawObject2 = list_1.FirstOrDefault(drawObject3 => drawObject3.Id == idrawObject_1.Id || drawObject3.FamilyId == idrawObject_1.FamilyId);
                    if (drawObject != null && drawObject2 != null && ShapeHelper.IsBetweenNeighbours(drawObject, drawObject2, list_1) && !ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1))
                    {
                        List<IDrawObject> list = [drawObject, drawObject2];
                        CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list);
                        _ = Smethod4((LineTool)idrawObject_0, (LineTool)idrawObject_1, direction);
                    }
                }
            }
        }

        internal static IDrawObject Smethod15(IDrawObject idrawObject_0, List<IDrawObject> list_0)
        {
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                IDrawObject? drawObject = list_0.FirstOrDefault(drawObject2 => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId);
                if (drawObject != null && drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    IDrawObject? idrawObject_1 = ShapeHelper.GetPreviousNonLoopShape(drawObject, list_0);
                    IDrawObject? idrawObject_2 = ShapeHelper.GetNextNonLoopShape(drawObject, list_0);
                    LineTool lineTool = (LineTool)ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_0);
                    bool flag = Smethod16(lineTool, drawObject, idrawObject_1, bool_0: true);
                    bool flag2 = Smethod16(lineTool, drawObject, idrawObject_2, bool_0: false);
                    return !flag && !flag2 ? idrawObject_0 : lineTool;
                }
                return idrawObject_0;
            }
            return idrawObject_0;
        }

        private static bool Smethod16(LineTool lineTool_0, IDrawObject idrawObject_0, IDrawObject? idrawObject_1, bool bool_0)
        {
            if (idrawObject_1 != null && idrawObject_1.ObjectType == CommonEnums.EShape.Line)
            {
                LineTool? lineTool = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_1) as LineTool;
                ShapeHelper.OrderShape(idrawObject_0, lineTool_0);
                UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, (lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint, lineTool.LineParam.EndPoint, bool0: true, bool1: false);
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
                    lineTool_0.LineParam.StartPoint = unitPoint;
                }
                else
                {
                    lineTool_0.LineParam.EndPoint = unitPoint;
                }
                return true;
            }
            return false;
        }

    }
}
