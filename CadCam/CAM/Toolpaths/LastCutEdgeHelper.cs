using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    internal static class LastCutEdgeHelper
    {

        public static bool IsCloseShapeEligible(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType0)
        {
            if (closeShape == null)
            {
                return false;
            }
            switch (bevelCuttingType0)
            {
                default:
                    return false;
                case BevelCuttingType.Side:
                    return true;
                case BevelCuttingType.Top:
                    if (!BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Top))
                    {
                        return false;
                    }
                    if (BevelShapeHelper.IsBevelAppliedOnEdges(closeShape))
                    {
                        return false;
                    }
                    if (BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, BevelCuttingType.Top))
                    {
                        return false;
                    }
                    return true;
                case BevelCuttingType.Bottom:
                    if (!BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Bottom))
                    {
                        return false;
                    }
                    if (BevelShapeHelper.IsBevelAppliedOnEdges(closeShape))
                    {
                        return false;
                    }
                    if (BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, BevelCuttingType.Bottom))
                    {
                        return false;
                    }
                    return true;
            }
        }

        public static bool IsDrawingObjectEligible(IDrawObject drawObject)
        {
            return drawObject != null && drawObject.ObjectType is not CommonEnums.EShape.Circle and not CommonEnums.EShape.Ellipse && (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Cutting || MicroJointHelper.IsMicroJointUsedForBevel(drawObject));
        }

        public static bool ApplyMultipleLastCut(LeadPoint? leadPoint, IDrawObject? drawObject, CloseShapeTool? closeShape, ref MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder0)
        {
            if (leadPoint == null)
            {
                return false;
            }
            if (drawObject == null)
            {
                return false;
            }
            if (closeShape == null)
            {
                return false;
            }
            switch (leadPoint.Type)
            {
                default:
                    return false;
                case BevelCuttingType.Side:
                    return Smethod2(leadPoint.Type, drawObject, closeShape, [leadPoint], multipleLastCutEdgeClickOrder0);
                case BevelCuttingType.Top:
                case BevelCuttingType.Bottom:
                    if (leadPoint is BevelCloseShapeLeadPoint { BevelLeadPoints: not null } bevelCloseShapeLeadPoint && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0)
                    {
                        BevelLeadPoint item = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
                        return Smethod2(leadPoint.Type, drawObject, closeShape, [item], multipleLastCutEdgeClickOrder0);
                    }
                    return false;
            }
        }

        public static bool ApplyMultipleLastCut(LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint0, IDrawObject? drawObject, CloseShapeTool? closeShape, bool bool0, bool bool1, bool bool2, ref bool bool3, ref MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder0)
        {
            if (lastCutCloseShapeLeadPoint0 == null)
            {
                return false;
            }
            if (drawObject == null)
            {
                return false;
            }
            if (closeShape == null)
            {
                return false;
            }
            if (lastCutCloseShapeLeadPoint0.LastCutEdgeLeadPoints != null && lastCutCloseShapeLeadPoint0.LastCutEdgeLeadPoints.Count != 0)
            {
                bool flag = false;
                bool flag2 = false;
                bool flag3 = false;
                if (bool0)
                {
                    System.ArgumentNullException.ThrowIfNull(multipleLastCutEdgeClickOrder0);
                    SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder0.SideLastCutEdges, closeShape.CloseShapeParam.DrawingObjects);
                    List<LastCutEdgeLeadPoint> list = [.. lastCutCloseShapeLeadPoint0.LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint_0 => lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Side && lastCutEdgeLeadPoint_0.HasLastCut)];
                    if (list != null && list.Count > 0)
                    {
                        if (!Smethod2(BevelCuttingType.Side, drawObject, closeShape, [.. list.Cast<LeadPoint>()], multipleLastCutEdgeClickOrder0))
                        {
                            return false;
                        }
                        flag2 = IsLastCutApplied(closeShape);
                    }
                    else
                    {
                        bool flag4;
                        if (!(flag4 = BevelShapeHelper.IsBevelAppliedOnEdges(closeShape)) && bool1)
                        {
                            flag4 = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, BevelCuttingType.Top);
                        }
                        if (!flag4 && bool2)
                        {
                            flag4 = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, BevelCuttingType.Bottom);
                        }
                        bool hasMicroJoint = MicroJointHelper.HasMicroJoint(closeShape);
                        if (flag4 && hasMicroJoint)
                        {
                            _ = Smethod2(BevelCuttingType.Side, drawObject, closeShape, [], multipleLastCutEdgeClickOrder0);
                        }
                    }
                }
                if (bool1)
                {
                    System.ArgumentNullException.ThrowIfNull(multipleLastCutEdgeClickOrder0);
                    bool flag6 = false;
                    List<LastCutEdgeLeadPoint> list2 = [.. lastCutCloseShapeLeadPoint0.LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint_0 => lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Top && lastCutEdgeLeadPoint_0.HasLastCut)];
                    SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder0.TopLastCutEdges, (closeShape.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects);
                    flag6 = (list2 == null || list2.Count <= 0) ? Smethod2(BevelCuttingType.Top, drawObject, closeShape.TopBevelCloseShape, [], multipleLastCutEdgeClickOrder0) : Smethod2(BevelCuttingType.Top, drawObject, closeShape.TopBevelCloseShape, [.. list2.Cast<LeadPoint>()], multipleLastCutEdgeClickOrder0);
                    if (!flag6 && drawObject.BevelObjects != null && drawObject.BevelObjects.TopBevelObject != null)
                    {
                        return false;
                    }
                    flag = IsLastCutApplied(closeShape.TopBevelCloseShape);
                }
                if (bool2)
                {
                    System.ArgumentNullException.ThrowIfNull(multipleLastCutEdgeClickOrder0);
                    bool flag7 = false;
                    List<LastCutEdgeLeadPoint> list3 = [.. lastCutCloseShapeLeadPoint0.LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint_0 => lastCutEdgeLeadPoint_0.Type == BevelCuttingType.Bottom && lastCutEdgeLeadPoint_0.HasLastCut)];
                    SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder0.BottomLastCutEdges, (closeShape.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects);
                    flag7 = (list3 == null || list3.Count <= 0) ? Smethod2(BevelCuttingType.Bottom, drawObject, closeShape.BottomBevelCloseShape, [], multipleLastCutEdgeClickOrder0) : Smethod2(BevelCuttingType.Bottom, drawObject, closeShape.BottomBevelCloseShape, [.. list3.Cast<LeadPoint>()], multipleLastCutEdgeClickOrder0);
                    if (!flag7 && drawObject.BevelObjects != null && drawObject.BevelObjects.BottomBevelObject != null)
                    {
                        return false;
                    }
                    flag3 = IsLastCutApplied(closeShape.BottomBevelCloseShape);
                }
                bool3 = true;
                if (flag || flag2 || flag3)
                {
                    bool3 = false;
                }
                return true;
            }
            return false;
        }

        public static bool IsLastCutApplied(CloseShapeTool? closeShape)
        {
            return closeShape != null && IsLastCutApplied(closeShape.CloseShapeParam.DrawingObjects);
        }

        public static bool IsLastCutApplied(IReadOnlyList<IDrawObject>? drawObjects)
        {
            return drawObjects != null && drawObjects.Count != 0 && drawObjects.Any(drawObject => drawObject.ShapeParam.IsLastCut);
        }

        public static List<IDrawObject>? ArrangeShapesAsPerLastCut(IList<IDrawObject> drawingObjects, bool bool0 = true)
        {
            System.ArgumentNullException.ThrowIfNull(drawingObjects);
            IDrawObject? lastCut = drawingObjects.FirstOrDefault(drawObject => drawObject.ShapeParam.IsLastCut);
            int num = lastCut == null ? -1 : drawingObjects.IndexOf(lastCut);
            if (num < 0)
            {
                return null;
            }
            int nextIndex = ShapeHelper.GetNextIndex(num, drawingObjects.Count);
            if (bool0)
            {
                List<IDrawObject> list = [];
                while (drawingObjects[nextIndex].OperationMode.Mode != CommonEnums.EOperationMode.Cutting)
                {
                    CommonEnums.EOperationMode mode = drawingObjects[nextIndex].OperationMode.Mode;
                    if (mode == CommonEnums.EOperationMode.Loop)
                    {
                        list.Add(drawingObjects[nextIndex]);
                    }
                    nextIndex = ShapeHelper.GetNextIndex(nextIndex, drawingObjects.Count);
                }
                if (list != null && list.Count > 3)
                {
                    nextIndex = ShapeHelper.GetPreviousIndex(nextIndex, drawingObjects.Count);
                }
            }
            List<IDrawObject> drawObjects = [.. drawingObjects.Skip(nextIndex)];
            drawObjects.AddRange(drawingObjects.Take(nextIndex));
            return drawObjects;
        }

        public static IReadOnlyList<List<List<IDrawObject>>>? ArrangeShapesAsPerMultipleLastCut(IReadOnlyList<IDrawObject> list0, IReadOnlyList<IDrawObject>? multipleLastCutEdgeClickOrder)
        {
            if (list0 != null && list0.Count != 0)
            {
                if (!IsLastCutApplied(list0))
                {
                    return null;
                }
                List<List<IDrawObject>> list_2 = [];
                List<IDrawObject> list = [];
                List<IDrawObject> list2 = [];
                List<IDrawObject> list3 = [];
                for (int i = 0; i < list0.Count; i++)
                {
                    IDrawObject drawObject = list0[i];
                    if (drawObject == null)
                    {
                        continue;
                    }
                    if (!drawObject.ShapeParam.IsLastCut)
                    {
                        if (list3.Count > 0)
                        {
                            list2.AddRange([.. list3]);
                            list3.Clear();
                        }
                        list.Add(drawObject);
                    }
                    else
                    {
                        if (list.Count > 0)
                        {
                            list_2.Add([.. list]);
                            list.Clear();
                        }
                        list3.Add(drawObject);
                    }
                }
                if (list.Count > 0)
                {
                    list_2.Add([.. list]);
                    list.Clear();
                }
                if (list3.Count > 0)
                {
                    list2.AddRange([.. list3]);
                    list3.Clear();
                }
                if (multipleLastCutEdgeClickOrder != null && multipleLastCutEdgeClickOrder.Count != 0)
                {
                    List<IDrawObject> list_3 = [];
                    List<List<IDrawObject>> list4 = [];
                    for (int j = 0; j < multipleLastCutEdgeClickOrder.Count; j++)
                    {
                        IDrawObject idrawObject_0 = multipleLastCutEdgeClickOrder[j];
                        if (idrawObject_0 != null)
                        {
                            IDrawObject? idrawObject_1 = list2.FirstOrDefault(drawObject4 => drawObject4.FamilyId == idrawObject_0.FamilyId);
                            if (idrawObject_1 != null && !list_3.Exists(drawObject4 => drawObject4.FamilyId == idrawObject_1.FamilyId))
                            {
                                list_3.Add(idrawObject_1);
                            }
                        }
                    }
                    if (list_3 != null && list_3.Count != 0)
                    {
                        List<List<IDrawObject>> list5 = [];
                        int num;
                        for (num = 0; num < list_3.Count; num++)
                        {
                            IDrawObject drawObject2 = list_3[num];
                            if (drawObject2.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                            {
                                list3.Add(drawObject2);
                                for (int num2 = num + 1; num2 < list_3.Count; num2++)
                                {
                                    IDrawObject drawObject3 = list_3[num2];
                                    if (drawObject3.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                                    {
                                        if (!ShapeHelper.IsObjectsConnected(drawObject2, drawObject3, bool0: false, bool1: true))
                                        {
                                            break;
                                        }
                                        list3.Add(drawObject3);
                                        drawObject2 = drawObject3;
                                        continue;
                                    }
                                    if (list3.Count > 0)
                                    {
                                        list5.Add([.. list3]);
                                        list3.ForEach(item =>
                                        {
                                            _ = list_3.Remove(item);
                                        });
                                        list3.Clear();
                                    }
                                    list5.Add([drawObject3]);
                                    _ = list_3.Remove(drawObject3);
                                    num = -1;
                                }
                                list5.Add([.. list3]);
                                list3.ForEach(item =>
                                {
                                    _ = list_3.Remove(item);
                                });
                                list3.Clear();
                                num = -1;
                            }
                            else
                            {
                                list5.Add([drawObject2]);
                                _ = list_3.Remove(drawObject2);
                                num = -1;
                            }
                        }
                        for (int num3 = 0; num3 < list_2.Count; num3++)
                        {
                            List<IDrawObject> list6 = list_2[num3];
                            if (list6 == null || list6.Count == 0)
                            {
                                continue;
                            }
                            list.AddRange([.. list6]);
                            for (int num4 = num3 + 1; num4 < list_2.Count; num4++)
                            {
                                List<IDrawObject> list7 = list_2[num4];
                                if (list7 != null && list7.Count != 0)
                                {
                                    IDrawObject idrawObject_2 = list6.Last();
                                    IDrawObject idrawObject_3 = list7.First();
                                    if (!ShapeHelper.IsObjectsConnected(idrawObject_2, idrawObject_3, bool0: false, bool1: true))
                                    {
                                        break;
                                    }
                                    list.AddRange([.. list7]);
                                    list6 = list7;
                                }
                            }
                            list4.Add([.. list]);
                            list.ForEach(item =>
                            {
                                list_2.ForEach(list11 =>
                                {
                                    _ = list11.Remove(item);
                                });
                            });
                            _ = list_2.RemoveAll(list11 => list11 == null || list11.Count == 0);
                            list.Clear();
                            num3 = -1;
                        }
                        if (list4.Count > 1)
                        {
                            List<IDrawObject> list8 = list4.First();
                            List<IDrawObject> list9 = list4.Last();
                            IDrawObject idrawObject_4 = list9.Last();
                            IDrawObject idrawObject_5 = list8.First();
                            if (ShapeHelper.IsObjectsConnected(idrawObject_4, idrawObject_5, bool0: false, bool1: true))
                            {
                                list9.AddRange([.. list8]);
                                _ = list4.Remove(list8);
                            }
                        }
                        _ = list4.RemoveAll(list11 => list11 == null || list11.Count == 0);
                        List<List<List<IDrawObject>>> list10 = [list4, list5];
                        return list10;
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        internal static bool CopyLastCutParameter(List<IDrawObject> sourceDrawingObjects, List<IDrawObject> targetDrawingObjects)
        {
            if (!IsLastCutApplied(sourceDrawingObjects))
            {
                return false;
            }
            IDrawObject? idrawObject_0 = sourceDrawingObjects.FirstOrDefault(x => x.ShapeParam.IsLastCut);
            if (idrawObject_0 == null)
            {
                return false;
            }
            IDrawObject? drawObject = targetDrawingObjects.FirstOrDefault(x => x.FamilyId == idrawObject_0.FamilyId);
            if (drawObject == null)
            {
                return false;
            }
            drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
            return true;
        }

        internal static bool CopyMultipleLastCutParameter(List<IDrawObject> sourceDrawingObjects, List<IDrawObject> targetDrawingObjects)
        {
            if (!IsLastCutApplied(sourceDrawingObjects))
            {
                return false;
            }
            List<IDrawObject> list = [.. sourceDrawingObjects.Where(x => x.ShapeParam.IsLastCut)];
            if (list != null && list.Count != 0)
            {
                bool result = false;
                for (int num = 0; num < list.Count; num++)
                {
                    IDrawObject idrawObject_0 = list[num];
                    if (idrawObject_0 != null)
                    {
                        IDrawObject? drawObject = targetDrawingObjects.FirstOrDefault(x => x.FamilyId == idrawObject_0.FamilyId);
                        if (drawObject != null)
                        {
                            drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                            result = true;
                        }
                    }
                }
                return result;
            }
            return false;
        }

        internal static CloseShapeTool? Smethod_0(LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint, BevelCuttingType bevelCuttingType)
        {
            if (lastCutCloseShapeLeadPoint == null)
            {
                return null;
            }
            List<LastCutEdgeLeadPoint> list = [.. lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint => lastCutEdgeLeadPoint.Type == bevelCuttingType)];
            if (list != null && list.Count != 0)
            {
                bool isOuterShape = list.First().RequireOriginalSideCloseShape().IsOuterShape;
                List<IDrawObject> list_0 = [];
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Side:
                        lastCutCloseShapeLeadPoint.SideLeadPointsObjectsCollection?.ForEach(list_1 =>
                            {
                                list_0.AddRange(list_1.CloneWithSameId());
                            });
                        break;
                    case BevelCuttingType.Top:
                        lastCutCloseShapeLeadPoint.TopLeadPointsObjectsCollection?.ForEach(list_1 =>
                            {
                                list_0.AddRange(list_1.CloneWithSameId());
                            });
                        break;
                    case BevelCuttingType.Bottom:
                        lastCutCloseShapeLeadPoint.BottomLeadPointsObjectsCollection?.ForEach(list_1 =>
                            {
                                list_0.AddRange(list_1.CloneWithSameId());
                            });
                        break;
                    default:
                        break;
                }
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
                if (closeShapeTool is null)
                {
                    return null;
                }
                closeShapeTool.IsOuterShape = isOuterShape;
                return closeShapeTool;
            }
            return null;
        }

        internal static List<IDrawObject> Smethod1(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint, BevelCuttingType bevelCuttingType)
        {
            List<IDrawObject> list = [];
            foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
            {
                if (lastCutEdgeLeadPoint.Type == bevelCuttingType)
                {
                    list.AddRange(lastCutEdgeLeadPoint.DrawObjects);
                }
            }
            return list;
        }

        public static MultipleLastCutEdgeClickOrder GetExistingMultipleLastCutEdgeClickOrder(LeadPoint? leadPoint)
        {
            MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder = new();
            if (leadPoint is LastCutCloseShapeLeadPoint)
            {
                if (leadPoint is not LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_)
                {
                    return multipleLastCutEdgeClickOrder;
                }
                List<LastCutEdgeLeadPoint>? list = Smethod3(lastCutCloseShapeLeadPoint_, BevelCuttingType.Side, bool_0: true);
                if (list != null && list.Count > 0)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        LastCutEdgeLeadPoint lastCutEdgeLeadPoint = list[i];
                        if (lastCutEdgeLeadPoint != null && lastCutEdgeLeadPoint.DrawObjects != null)
                        {
                            multipleLastCutEdgeClickOrder.SideLastCutEdges.AddRange([.. lastCutEdgeLeadPoint.DrawObjects]);
                        }
                    }
                }
                List<LastCutEdgeLeadPoint>? list2 = Smethod3(lastCutCloseShapeLeadPoint_, BevelCuttingType.Top, bool_0: true);
                if (list2 != null && list2.Count > 0)
                {
                    for (int j = 0; j < list2.Count; j++)
                    {
                        LastCutEdgeLeadPoint lastCutEdgeLeadPoint2 = list2[j];
                        if (lastCutEdgeLeadPoint2 != null && lastCutEdgeLeadPoint2.DrawObjects != null)
                        {
                            multipleLastCutEdgeClickOrder.TopLastCutEdges.AddRange([.. lastCutEdgeLeadPoint2.DrawObjects]);
                        }
                    }
                }
                List<LastCutEdgeLeadPoint>? list3 = Smethod3(lastCutCloseShapeLeadPoint_, BevelCuttingType.Bottom, bool_0: true);
                if (list3 != null && list3.Count > 0)
                {
                    for (int k = 0; k < list3.Count; k++)
                    {
                        LastCutEdgeLeadPoint lastCutEdgeLeadPoint3 = list3[k];
                        if (lastCutEdgeLeadPoint3 != null && lastCutEdgeLeadPoint3.DrawObjects != null)
                        {
                            multipleLastCutEdgeClickOrder.BottomLastCutEdges.AddRange([.. lastCutEdgeLeadPoint3.DrawObjects]);
                        }
                    }
                }
            }
            return multipleLastCutEdgeClickOrder;
        }

        public static MultipleLastCutEdgeClickOrder? UpdateMultipleLastCutEdgeClickOrder(MultipleLastCutEdgeClickOrder? multipleLastCutEdgeClickOrder0, IDrawObject idrawObject0, BevelCuttingType bevelCuttingType0)
        {
            if (multipleLastCutEdgeClickOrder0 == null)
            {
                return multipleLastCutEdgeClickOrder0;
            }
            System.ArgumentNullException.ThrowIfNull(idrawObject0);
            switch (bevelCuttingType0)
            {
                case BevelCuttingType.Side:
                    if (multipleLastCutEdgeClickOrder0.SideLastCutEdges != null)
                    {
                        IDrawObject? drawObject2 = multipleLastCutEdgeClickOrder0.SideLastCutEdges.FirstOrDefault(drawObject4 => drawObject4.FamilyId == idrawObject0.FamilyId);
                        if (drawObject2 != null && !idrawObject0.ShapeParam.IsLastCut)
                        {
                            _ = multipleLastCutEdgeClickOrder0.SideLastCutEdges.Remove(drawObject2);
                        }
                        else if (idrawObject0.ShapeParam.IsLastCut && !multipleLastCutEdgeClickOrder0.SideLastCutEdges.Exists(drawObject4 => drawObject4.FamilyId == idrawObject0.FamilyId))
                        {
                            multipleLastCutEdgeClickOrder0.SideLastCutEdges.Insert(0, idrawObject0);
                        }
                    }
                    break;
                case BevelCuttingType.Top:
                    if (multipleLastCutEdgeClickOrder0.TopLastCutEdges != null)
                    {
                        IDrawObject? drawObject3 = multipleLastCutEdgeClickOrder0.TopLastCutEdges.FirstOrDefault(drawObject4 => drawObject4.FamilyId == idrawObject0.FamilyId);
                        if (drawObject3 != null && !idrawObject0.ShapeParam.IsLastCut)
                        {
                            _ = multipleLastCutEdgeClickOrder0.TopLastCutEdges.Remove(drawObject3);
                        }
                        else if (idrawObject0.ShapeParam.IsLastCut && !multipleLastCutEdgeClickOrder0.TopLastCutEdges.Exists(drawObject4 => drawObject4.FamilyId == idrawObject0.FamilyId))
                        {
                            multipleLastCutEdgeClickOrder0.TopLastCutEdges.Insert(0, idrawObject0);
                        }
                    }
                    break;
                case BevelCuttingType.Bottom:
                    if (multipleLastCutEdgeClickOrder0.BottomLastCutEdges != null)
                    {
                        IDrawObject? drawObject = multipleLastCutEdgeClickOrder0.BottomLastCutEdges.FirstOrDefault(drawObject4 => drawObject4.FamilyId == idrawObject0.FamilyId);
                        if (drawObject != null && !idrawObject0.ShapeParam.IsLastCut)
                        {
                            _ = multipleLastCutEdgeClickOrder0.BottomLastCutEdges.Remove(drawObject);
                        }
                        else if (idrawObject0.ShapeParam.IsLastCut && !multipleLastCutEdgeClickOrder0.BottomLastCutEdges.Exists(drawObject4 => drawObject4.FamilyId == idrawObject0.FamilyId))
                        {
                            multipleLastCutEdgeClickOrder0.BottomLastCutEdges.Insert(0, idrawObject0);
                        }
                    }
                    break;
                default:
                    break;
            }
            return multipleLastCutEdgeClickOrder0;
        }

        public static IReadOnlyList<IDrawObject>? GetMultipleLastCutEdgeClickOrder(BevelCuttingType bevelCuttingType0, MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder0)
        {
            return multipleLastCutEdgeClickOrder0 == null
                ? null
                : bevelCuttingType0 switch
                {
                    BevelCuttingType.Side => multipleLastCutEdgeClickOrder0.SideLastCutEdges,
                    BevelCuttingType.Top => multipleLastCutEdgeClickOrder0.TopLastCutEdges,
                    BevelCuttingType.Bottom => multipleLastCutEdgeClickOrder0.BottomLastCutEdges,
                    _ => null,
                };
        }

        public static bool HasMultipleLastCutEdges(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return false;
            }
            int num = Enumerable.Count(closeShape.CloseShapeParam.DrawingObjects, drawObject => drawObject.ShapeParam.IsLastCut);
            return num > 1;
        }

        private static bool Smethod2(BevelCuttingType bevelCuttingType, IDrawObject? idrawObject_0, CloseShapeTool? closeShape, List<LeadPoint>? leadPoints, MultipleLastCutEdgeClickOrder? multipleLastCutEdgeClickOrder)
        {
            if (leadPoints == null)
            {
                return false;
            }
            if (idrawObject_0 == null)
            {
                return false;
            }
            if (closeShape == null)
            {
                return false;
            }
            LeadPoint? leadPoint = null;
            for (int i = 0; i < leadPoints.Count; i++)
            {
                LeadPoint leadPoint2 = leadPoints[i];
                if (leadPoint2 != null && leadPoint2.DrawObjects.Exists(x => x.FamilyId == idrawObject_0.FamilyId))
                {
                    leadPoint = leadPoint2;
                    break;
                }
            }
            IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(x => x.FamilyId == idrawObject_0.FamilyId);
            if (drawObject == null)
            {
                return false;
            }
            if (bevelCuttingType == BevelCuttingType.Side)
            {
                _ = drawObject.OperationMode.Mode;
            }
            drawObject.ShapeParam.IsLastCut = true;
            if (leadPoint != null)
            {
                IDrawObject? drawObject2 = leadPoint.DrawObjects.FirstOrDefault(x => x.FamilyId == idrawObject_0.FamilyId);
                if (drawObject2 != null)
                {
                    drawObject.ShapeParam.IsLastCut = !drawObject2.ShapeParam.IsLastCut;
                }
            }
            multipleLastCutEdgeClickOrder = UpdateMultipleLastCutEdgeClickOrder(multipleLastCutEdgeClickOrder, drawObject, bevelCuttingType);
            return true;
        }

        private static void SetExistingMultipleLastCutParameter(List<IDrawObject> existingLastCutEdges, List<IDrawObject> closeShapeDrawingObjects)
        {
            if (existingLastCutEdges == null || existingLastCutEdges.Count == 0 || closeShapeDrawingObjects == null || closeShapeDrawingObjects.Count == 0)
            {
                return;
            }
            for (int i = 0; i < existingLastCutEdges.Count; i++)
            {
                IDrawObject idrawObject_0 = existingLastCutEdges[i];
                if (idrawObject_0 != null)
                {
                    IDrawObject? drawObject = closeShapeDrawingObjects.FirstOrDefault(x => x.FamilyId == idrawObject_0.FamilyId);
                    if (drawObject != null)
                    {
                        drawObject.ShapeParam.IsLastCut = idrawObject_0.ShapeParam.IsLastCut;
                    }
                }
            }
        }

        private static List<LastCutEdgeLeadPoint>? Smethod3(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint, BevelCuttingType bevelCuttingType, bool bool_0)
        {
            return lastCutCloseShapeLeadPoint != null && lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints != null
                ? [.. lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint) => lastCutEdgeLeadPoint.Type == bevelCuttingType && lastCutEdgeLeadPoint.HasLastCut == bool_0)]
                : null;
        }

    }
}
