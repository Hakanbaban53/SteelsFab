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
                    return TryAddLastCutPoint(leadPoint.Type, drawObject, closeShape, [leadPoint], multipleLastCutEdgeClickOrder0);
                case BevelCuttingType.Top:
                case BevelCuttingType.Bottom:
                    if (leadPoint is BevelCloseShapeLeadPoint { BevelLeadPoints: not null } bevelCloseShapeLeadPoint && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0)
                    {
                        BevelLeadPoint item = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
                        return TryAddLastCutPoint(leadPoint.Type, drawObject, closeShape, [item], multipleLastCutEdgeClickOrder0);
                    }
                    return false;
            }
        }

        public static bool ApplyMultipleLastCut(LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint0, IDrawObject? drawObject, CloseShapeTool? closeShape, bool isAutoApplied, bool skipIfNotBevelled, bool isPreview, ref bool needsSeparateLeads, ref MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder0)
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
                bool isTopApplied = false;
                bool isBottomApplied = false;
                if (isAutoApplied)
                {
                    System.ArgumentNullException.ThrowIfNull(multipleLastCutEdgeClickOrder0);
                    SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder0.SideLastCutEdges, closeShape.CloseShapeParam.DrawingObjects);
                    List<LastCutEdgeLeadPoint> list = [.. lastCutCloseShapeLeadPoint0.LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint => lastCutEdgeLeadPoint.Type == BevelCuttingType.Side && lastCutEdgeLeadPoint.HasLastCut)];
                    if (list != null && list.Count > 0)
                    {
                        if (!TryAddLastCutPoint(BevelCuttingType.Side, drawObject, closeShape, [.. list.Cast<LeadPoint>()], multipleLastCutEdgeClickOrder0))
                        {
                            return false;
                        }
                        isTopApplied = IsLastCutApplied(closeShape);
                    }
                    else
                    {
                        bool isBevelAppliedOnEdges;
                        if (!(isBevelAppliedOnEdges = BevelShapeHelper.IsBevelAppliedOnEdges(closeShape)) && skipIfNotBevelled)
                        {
                            isBevelAppliedOnEdges = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, BevelCuttingType.Top);
                        }
                        if (!isBevelAppliedOnEdges && isPreview)
                        {
                            isBevelAppliedOnEdges = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, BevelCuttingType.Bottom);
                        }
                        bool hasMicroJoint = MicroJointHelper.HasMicroJoint(closeShape);
                        if (isBevelAppliedOnEdges && hasMicroJoint)
                        {
                            _ = TryAddLastCutPoint(BevelCuttingType.Side, drawObject, closeShape, [], multipleLastCutEdgeClickOrder0);
                        }
                    }
                }
                if (skipIfNotBevelled)
                {
                    System.ArgumentNullException.ThrowIfNull(multipleLastCutEdgeClickOrder0);
                    bool isTopHandled = false;
                    List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [.. lastCutCloseShapeLeadPoint0.LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint2 => lastCutEdgeLeadPoint2.Type == BevelCuttingType.Top && lastCutEdgeLeadPoint2.HasLastCut)];
                    SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder0.TopLastCutEdges, (closeShape.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects);
                    isTopHandled = (lastCutEdgeLeadPoints == null || lastCutEdgeLeadPoints.Count <= 0) ? TryAddLastCutPoint(BevelCuttingType.Top, drawObject, closeShape.TopBevelCloseShape, [], multipleLastCutEdgeClickOrder0) : TryAddLastCutPoint(BevelCuttingType.Top, drawObject, closeShape.TopBevelCloseShape, [.. lastCutEdgeLeadPoints.Cast<LeadPoint>()], multipleLastCutEdgeClickOrder0);
                    if (!isTopHandled && drawObject.BevelObjects != null && drawObject.BevelObjects.TopBevelObject != null)
                    {
                        return false;
                    }
                    flag = IsLastCutApplied(closeShape.TopBevelCloseShape);
                }
                if (isPreview)
                {
                    System.ArgumentNullException.ThrowIfNull(multipleLastCutEdgeClickOrder0);
                    bool isBottomHandled = false;
                    List<LastCutEdgeLeadPoint> otherLastCutEdgeLeadPoints = [.. lastCutCloseShapeLeadPoint0.LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint3 => lastCutEdgeLeadPoint3.Type == BevelCuttingType.Bottom && lastCutEdgeLeadPoint3.HasLastCut)];
                    SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder0.BottomLastCutEdges, (closeShape.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects);
                    isBottomHandled = (otherLastCutEdgeLeadPoints == null || otherLastCutEdgeLeadPoints.Count <= 0) ? TryAddLastCutPoint(BevelCuttingType.Bottom, drawObject, closeShape.BottomBevelCloseShape, [], multipleLastCutEdgeClickOrder0) : TryAddLastCutPoint(BevelCuttingType.Bottom, drawObject, closeShape.BottomBevelCloseShape, [.. otherLastCutEdgeLeadPoints.Cast<LeadPoint>()], multipleLastCutEdgeClickOrder0);
                    if (!isBottomHandled && drawObject.BevelObjects != null && drawObject.BevelObjects.BottomBevelObject != null)
                    {
                        return false;
                    }
                    isBottomApplied = IsLastCutApplied(closeShape.BottomBevelCloseShape);
                }
                needsSeparateLeads = true;
                if (flag || isTopApplied || isBottomApplied)
                {
                    needsSeparateLeads = false;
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

        public static List<IDrawObject>? ArrangeShapesAsPerLastCut(IList<IDrawObject> drawingObjects, bool isPreview = true)
        {
            System.ArgumentNullException.ThrowIfNull(drawingObjects);
            IDrawObject? lastCut = drawingObjects.FirstOrDefault(drawObject => drawObject.ShapeParam.IsLastCut);
            int num = lastCut == null ? -1 : drawingObjects.IndexOf(lastCut);
            if (num < 0)
            {
                return null;
            }
            int nextIndex = ShapeHelper.GetNextIndex(num, drawingObjects.Count);
            if (isPreview)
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

        public static IReadOnlyList<List<List<IDrawObject>>>? ArrangeShapesAsPerMultipleLastCut(IReadOnlyList<IDrawObject> drawingEdges, IReadOnlyList<IDrawObject>? multipleLastCutEdgeClickOrder)
        {
            if (drawingEdges != null && drawingEdges.Count != 0)
            {
                if (!IsLastCutApplied(drawingEdges))
                {
                    return null;
                }
                List<List<IDrawObject>> drawObjects = [];
                List<IDrawObject> list = [];
                List<IDrawObject> otherDrawObjects = [];
                List<IDrawObject> thirdDrawObjects = [];
                for (int i = 0; i < drawingEdges.Count; i++)
                {
                    IDrawObject drawObject = drawingEdges[i];
                    if (drawObject == null)
                    {
                        continue;
                    }
                    if (!drawObject.ShapeParam.IsLastCut)
                    {
                        if (thirdDrawObjects.Count > 0)
                        {
                            otherDrawObjects.AddRange([.. thirdDrawObjects]);
                            thirdDrawObjects.Clear();
                        }
                        list.Add(drawObject);
                    }
                    else
                    {
                        if (list.Count > 0)
                        {
                            drawObjects.Add([.. list]);
                            list.Clear();
                        }
                        thirdDrawObjects.Add(drawObject);
                    }
                }
                if (list.Count > 0)
                {
                    drawObjects.Add([.. list]);
                    list.Clear();
                }
                if (thirdDrawObjects.Count > 0)
                {
                    otherDrawObjects.AddRange([.. thirdDrawObjects]);
                    thirdDrawObjects.Clear();
                }
                if (multipleLastCutEdgeClickOrder != null && multipleLastCutEdgeClickOrder.Count != 0)
                {
                    List<IDrawObject> fourthDrawObjects = [];
                    List<List<IDrawObject>> pendingRuns = [];
                    for (int j = 0; j < multipleLastCutEdgeClickOrder.Count; j++)
                    {
                        IDrawObject otherDrawObject = multipleLastCutEdgeClickOrder[j];
                        if (otherDrawObject != null)
                        {
                            IDrawObject? thirdDrawObject = otherDrawObjects.FirstOrDefault(drawObject4 => drawObject4.FamilyId == otherDrawObject.FamilyId);
                            if (thirdDrawObject != null && !fourthDrawObjects.Exists(drawObject4 => drawObject4.FamilyId == thirdDrawObject.FamilyId))
                            {
                                fourthDrawObjects.Add(thirdDrawObject);
                            }
                        }
                    }
                    if (fourthDrawObjects != null && fourthDrawObjects.Count != 0)
                    {
                        List<List<IDrawObject>> closingRuns = [];
                        int num;
                        for (num = 0; num < fourthDrawObjects.Count; num++)
                        {
                            IDrawObject firstDrawObject = fourthDrawObjects[num];
                            if (firstDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                            {
                                thirdDrawObjects.Add(firstDrawObject);
                                for (int index = num + 1; index < fourthDrawObjects.Count; index++)
                                {
                                    IDrawObject secondDrawObject = fourthDrawObjects[index];
                                    if (secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint)
                                    {
                                        if (!ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, useFirstStart: false, useSecondStart: true))
                                        {
                                            break;
                                        }
                                        thirdDrawObjects.Add(secondDrawObject);
                                        firstDrawObject = secondDrawObject;
                                        continue;
                                    }
                                    if (thirdDrawObjects.Count > 0)
                                    {
                                        closingRuns.Add([.. thirdDrawObjects]);
                                        thirdDrawObjects.ForEach(item =>
                                        {
                                            _ = fourthDrawObjects.Remove(item);
                                        });
                                        thirdDrawObjects.Clear();
                                    }
                                    closingRuns.Add([secondDrawObject]);
                                    _ = fourthDrawObjects.Remove(secondDrawObject);
                                    num = -1;
                                }
                                closingRuns.Add([.. thirdDrawObjects]);
                                thirdDrawObjects.ForEach(item =>
                                {
                                    _ = fourthDrawObjects.Remove(item);
                                });
                                thirdDrawObjects.Clear();
                                num = -1;
                            }
                            else
                            {
                                closingRuns.Add([firstDrawObject]);
                                _ = fourthDrawObjects.Remove(firstDrawObject);
                                num = -1;
                            }
                        }
                        for (int runIndex = 0; runIndex < drawObjects.Count; runIndex++)
                        {
                            List<IDrawObject> currentRun = drawObjects[runIndex];
                            if (currentRun == null || currentRun.Count == 0)
                            {
                                continue;
                            }
                            list.AddRange([.. currentRun]);
                            for (int otherIndex = runIndex + 1; otherIndex < drawObjects.Count; otherIndex++)
                            {
                                List<IDrawObject> otherRun = drawObjects[otherIndex];
                                if (otherRun != null && otherRun.Count != 0)
                                {
                                    IDrawObject otherFirstDrawObject = currentRun.Last();
                                    IDrawObject otherSecondDrawObject = otherRun.First();
                                    if (!ShapeHelper.IsObjectsConnected(otherFirstDrawObject, otherSecondDrawObject, useFirstStart: false, useSecondStart: true))
                                    {
                                        break;
                                    }
                                    list.AddRange([.. otherRun]);
                                    currentRun = otherRun;
                                }
                            }
                            pendingRuns.Add([.. list]);
                            list.ForEach(item =>
                            {
                                drawObjects.ForEach(run =>
                                {
                                    _ = run.Remove(item);
                                });
                            });
                            _ = drawObjects.RemoveAll(run => run == null || run.Count == 0);
                            list.Clear();
                            runIndex = -1;
                        }
                        if (pendingRuns.Count > 1)
                        {
                            List<IDrawObject> firstRun = pendingRuns.First();
                            List<IDrawObject> lastRun = pendingRuns.Last();
                            IDrawObject thirdFirstDrawObject = lastRun.Last();
                            IDrawObject thirdSecondDrawObject = firstRun.First();
                            if (ShapeHelper.IsObjectsConnected(thirdFirstDrawObject, thirdSecondDrawObject, useFirstStart: false, useSecondStart: true))
                            {
                                lastRun.AddRange([.. firstRun]);
                                _ = pendingRuns.Remove(firstRun);
                            }
                        }
                        _ = pendingRuns.RemoveAll(run => run == null || run.Count == 0);
                        List<List<List<IDrawObject>>> arrangedSides = [pendingRuns, closingRuns];
                        return arrangedSides;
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
            IDrawObject? otherDrawObject = sourceDrawingObjects.FirstOrDefault(x => x.ShapeParam.IsLastCut);
            if (otherDrawObject == null)
            {
                return false;
            }
            IDrawObject? drawObject = targetDrawingObjects.FirstOrDefault(x => x.FamilyId == otherDrawObject.FamilyId);
            if (drawObject == null)
            {
                return false;
            }
            drawObject.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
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
                    IDrawObject otherDrawObject = list[num];
                    if (otherDrawObject != null)
                    {
                        IDrawObject? drawObject = targetDrawingObjects.FirstOrDefault(x => x.FamilyId == otherDrawObject.FamilyId);
                        if (drawObject != null)
                        {
                            drawObject.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = otherDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                            result = true;
                        }
                    }
                }
                return result;
            }
            return false;
        }

        internal static CloseShapeTool? BuildLastCutContour(LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint, BevelCuttingType bevelCuttingType)
        {
            if (lastCutCloseShapeLeadPoint == null)
            {
                return null;
            }
            List<LastCutEdgeLeadPoint> list = [.. lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint => lastCutEdgeLeadPoint.Type == bevelCuttingType)];
            if (list != null && list.Count != 0)
            {
                bool isOuterShape = list.First().RequireOriginalSideCloseShape().IsOuterShape;
                List<IDrawObject> drawObjects = [];
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Side:
                        lastCutCloseShapeLeadPoint.SideLeadPointsObjectsCollection?.ForEach(drawObjects7 =>
                            {
                                drawObjects.AddRange(drawObjects7.CloneWithSameId());
                            });
                        break;
                    case BevelCuttingType.Top:
                        lastCutCloseShapeLeadPoint.TopLeadPointsObjectsCollection?.ForEach(drawObjects8 =>
                            {
                                drawObjects.AddRange(drawObjects8.CloneWithSameId());
                            });
                        break;
                    case BevelCuttingType.Bottom:
                        lastCutCloseShapeLeadPoint.BottomLeadPointsObjectsCollection?.ForEach(drawObjects9 =>
                            {
                                drawObjects.AddRange(drawObjects9.CloneWithSameId());
                            });
                        break;
                    default:
                        break;
                }
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                if (closeShapeTool is null)
                {
                    return null;
                }
                closeShapeTool.IsOuterShape = isOuterShape;
                return closeShapeTool;
            }
            return null;
        }

        internal static List<IDrawObject> CollectDrawObjects(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint, BevelCuttingType bevelCuttingType)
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
                if (leadPoint is not LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                {
                    return multipleLastCutEdgeClickOrder;
                }
                List<LastCutEdgeLeadPoint>? list = GetLeadPointsOfType(lastCutCloseShapeLeadPoint, BevelCuttingType.Side, isTopSide: true);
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
                List<LastCutEdgeLeadPoint>? lastCutEdgeLeadPoints = GetLeadPointsOfType(lastCutCloseShapeLeadPoint, BevelCuttingType.Top, isTopSide: true);
                if (lastCutEdgeLeadPoints != null && lastCutEdgeLeadPoints.Count > 0)
                {
                    for (int j = 0; j < lastCutEdgeLeadPoints.Count; j++)
                    {
                        LastCutEdgeLeadPoint lastCutEdgeLeadPoint2 = lastCutEdgeLeadPoints[j];
                        if (lastCutEdgeLeadPoint2 != null && lastCutEdgeLeadPoint2.DrawObjects != null)
                        {
                            multipleLastCutEdgeClickOrder.TopLastCutEdges.AddRange([.. lastCutEdgeLeadPoint2.DrawObjects]);
                        }
                    }
                }
                List<LastCutEdgeLeadPoint>? otherLastCutEdgeLeadPoints = GetLeadPointsOfType(lastCutCloseShapeLeadPoint, BevelCuttingType.Bottom, isTopSide: true);
                if (otherLastCutEdgeLeadPoints != null && otherLastCutEdgeLeadPoints.Count > 0)
                {
                    for (int k = 0; k < otherLastCutEdgeLeadPoints.Count; k++)
                    {
                        LastCutEdgeLeadPoint lastCutEdgeLeadPoint3 = otherLastCutEdgeLeadPoints[k];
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
                        IDrawObject? otherDrawObject = multipleLastCutEdgeClickOrder0.SideLastCutEdges.FirstOrDefault(drawObject4 => drawObject4.FamilyId == idrawObject0.FamilyId);
                        if (otherDrawObject != null && !idrawObject0.ShapeParam.IsLastCut)
                        {
                            _ = multipleLastCutEdgeClickOrder0.SideLastCutEdges.Remove(otherDrawObject);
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
                        IDrawObject? thirdDrawObject = multipleLastCutEdgeClickOrder0.TopLastCutEdges.FirstOrDefault(drawObject4 => drawObject4.FamilyId == idrawObject0.FamilyId);
                        if (thirdDrawObject != null && !idrawObject0.ShapeParam.IsLastCut)
                        {
                            _ = multipleLastCutEdgeClickOrder0.TopLastCutEdges.Remove(thirdDrawObject);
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

        private static bool TryAddLastCutPoint(BevelCuttingType bevelCuttingType, IDrawObject? drawObject2, CloseShapeTool? closeShape, List<LeadPoint>? leadPoints, MultipleLastCutEdgeClickOrder? multipleLastCutEdgeClickOrder)
        {
            if (leadPoints == null)
            {
                return false;
            }
            if (drawObject2 == null)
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
                LeadPoint otherLeadPoint = leadPoints[i];
                if (otherLeadPoint != null && otherLeadPoint.DrawObjects.Exists(x => x.FamilyId == drawObject2.FamilyId))
                {
                    leadPoint = otherLeadPoint;
                    break;
                }
            }
            IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(x => x.FamilyId == drawObject2.FamilyId);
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
                IDrawObject? otherDrawObject = leadPoint.DrawObjects.FirstOrDefault(x => x.FamilyId == drawObject2.FamilyId);
                if (otherDrawObject != null)
                {
                    drawObject.ShapeParam.IsLastCut = !otherDrawObject.ShapeParam.IsLastCut;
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
                IDrawObject otherDrawObject = existingLastCutEdges[i];
                if (otherDrawObject != null)
                {
                    IDrawObject? drawObject = closeShapeDrawingObjects.FirstOrDefault(x => x.FamilyId == otherDrawObject.FamilyId);
                    if (drawObject != null)
                    {
                        drawObject.ShapeParam.IsLastCut = otherDrawObject.ShapeParam.IsLastCut;
                    }
                }
            }
        }

        private static List<LastCutEdgeLeadPoint>? GetLeadPointsOfType(LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint, BevelCuttingType bevelCuttingType, bool isTopSide)
        {
            return lastCutCloseShapeLeadPoint != null && lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints != null
                ? [.. lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Where((LastCutEdgeLeadPoint lastCutEdgeLeadPoint) => lastCutEdgeLeadPoint.Type == bevelCuttingType && lastCutEdgeLeadPoint.HasLastCut == isTopSide)]
                : null;
        }

    }
}
