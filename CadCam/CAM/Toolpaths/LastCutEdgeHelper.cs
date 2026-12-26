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

        public static bool IsCloseShapeEligible(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType)
        {
            if (closeShape == null)
            {
                return false;
            }
            switch (bevelCuttingType)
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

        public static bool ApplyMultipleLastCut(LeadPoint? leadPoint, IDrawObject? drawObject, CloseShapeTool? closeShape, ref MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder)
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
                    return TryAddLastCutPoint(leadPoint.Type, drawObject, closeShape, [leadPoint], multipleLastCutEdgeClickOrder);
                case BevelCuttingType.Top:
                case BevelCuttingType.Bottom:
                    if (leadPoint is BevelCloseShapeLeadPoint { BevelLeadPoints: not null } bevelCloseShapeLeadPoint && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0)
                    {
                        BevelLeadPoint item = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
                        return TryAddLastCutPoint(leadPoint.Type, drawObject, closeShape, [item], multipleLastCutEdgeClickOrder);
                    }
                    return false;
            }
        }

        public static bool ApplyMultipleLastCut(LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint, IDrawObject? drawObject, CloseShapeTool? closeShape, bool isAutoApplied, bool skipIfNotBevelled, bool isPreview, ref bool needsSeparateLeads, ref MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder)
        {
            if (lastCutCloseShapeLeadPoint == null)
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
            if (lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints != null && lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Count != 0)
            {
                bool flag = false;
                bool isTopApplied = false;
                bool isBottomApplied = false;
                if (isAutoApplied)
                {
                    System.ArgumentNullException.ThrowIfNull(multipleLastCutEdgeClickOrder);
                    SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder.SideLastCutEdges, closeShape.CloseShapeParam.DrawingObjects);
                    List<LastCutEdgeLeadPoint> list = [.. lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Where(lastCutEdgeLeadPoint => lastCutEdgeLeadPoint.Type == BevelCuttingType.Side && lastCutEdgeLeadPoint.HasLastCut)];
                    if (list != null && list.Count > 0)
                    {
                        if (!TryAddLastCutPoint(BevelCuttingType.Side, drawObject, closeShape, [.. list.Cast<LeadPoint>()], multipleLastCutEdgeClickOrder))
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
                            _ = TryAddLastCutPoint(BevelCuttingType.Side, drawObject, closeShape, [], multipleLastCutEdgeClickOrder);
                        }
                    }
                }
                if (skipIfNotBevelled)
                {
                    System.ArgumentNullException.ThrowIfNull(multipleLastCutEdgeClickOrder);
                    bool isTopHandled = false;
                    List<LastCutEdgeLeadPoint> lastCutEdgeLeadPoints = [.. lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Where(otherLastCutEdgeLeadPoint => otherLastCutEdgeLeadPoint.Type == BevelCuttingType.Top && otherLastCutEdgeLeadPoint.HasLastCut)];
                    SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder.TopLastCutEdges, (closeShape.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects);
                    isTopHandled = (lastCutEdgeLeadPoints == null || lastCutEdgeLeadPoints.Count <= 0) ? TryAddLastCutPoint(BevelCuttingType.Top, drawObject, closeShape.TopBevelCloseShape, [], multipleLastCutEdgeClickOrder) : TryAddLastCutPoint(BevelCuttingType.Top, drawObject, closeShape.TopBevelCloseShape, [.. lastCutEdgeLeadPoints.Cast<LeadPoint>()], multipleLastCutEdgeClickOrder);
                    if (!isTopHandled && drawObject.BevelObjects != null && drawObject.BevelObjects.TopBevelObject != null)
                    {
                        return false;
                    }
                    flag = IsLastCutApplied(closeShape.TopBevelCloseShape);
                }
                if (isPreview)
                {
                    System.ArgumentNullException.ThrowIfNull(multipleLastCutEdgeClickOrder);
                    bool isBottomHandled = false;
                    List<LastCutEdgeLeadPoint> otherLastCutEdgeLeadPoints = [.. lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints.Where(secondLastCutEdgeLeadPoint => secondLastCutEdgeLeadPoint.Type == BevelCuttingType.Bottom && secondLastCutEdgeLeadPoint.HasLastCut)];
                    SetExistingMultipleLastCutParameter(multipleLastCutEdgeClickOrder.BottomLastCutEdges, (closeShape.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects);
                    isBottomHandled = (otherLastCutEdgeLeadPoints == null || otherLastCutEdgeLeadPoints.Count <= 0) ? TryAddLastCutPoint(BevelCuttingType.Bottom, drawObject, closeShape.BottomBevelCloseShape, [], multipleLastCutEdgeClickOrder) : TryAddLastCutPoint(BevelCuttingType.Bottom, drawObject, closeShape.BottomBevelCloseShape, [.. otherLastCutEdgeLeadPoints.Cast<LeadPoint>()], multipleLastCutEdgeClickOrder);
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
                            IDrawObject? thirdDrawObject = otherDrawObjects.FirstOrDefault(fourthDrawObject => fourthDrawObject.FamilyId == otherDrawObject.FamilyId);
                            if (thirdDrawObject != null && !fourthDrawObjects.Exists(fourthDrawObject => fourthDrawObject.FamilyId == thirdDrawObject.FamilyId))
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
                        lastCutCloseShapeLeadPoint.SideLeadPointsObjectsCollection?.ForEach(otherDrawObjects =>
                            {
                                drawObjects.AddRange(otherDrawObjects.CloneWithSameId());
                            });
                        break;
                    case BevelCuttingType.Top:
                        lastCutCloseShapeLeadPoint.TopLeadPointsObjectsCollection?.ForEach(secondDrawObjects =>
                            {
                                drawObjects.AddRange(secondDrawObjects.CloneWithSameId());
                            });
                        break;
                    case BevelCuttingType.Bottom:
                        lastCutCloseShapeLeadPoint.BottomLeadPointsObjectsCollection?.ForEach(thirdDrawObjects =>
                            {
                                drawObjects.AddRange(thirdDrawObjects.CloneWithSameId());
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
                        LastCutEdgeLeadPoint otherLastCutEdgeLeadPoint = lastCutEdgeLeadPoints[j];
                        if (otherLastCutEdgeLeadPoint != null && otherLastCutEdgeLeadPoint.DrawObjects != null)
                        {
                            multipleLastCutEdgeClickOrder.TopLastCutEdges.AddRange([.. otherLastCutEdgeLeadPoint.DrawObjects]);
                        }
                    }
                }
                List<LastCutEdgeLeadPoint>? otherLastCutEdgeLeadPoints = GetLeadPointsOfType(lastCutCloseShapeLeadPoint, BevelCuttingType.Bottom, isTopSide: true);
                if (otherLastCutEdgeLeadPoints != null && otherLastCutEdgeLeadPoints.Count > 0)
                {
                    for (int k = 0; k < otherLastCutEdgeLeadPoints.Count; k++)
                    {
                        LastCutEdgeLeadPoint secondLastCutEdgeLeadPoint = otherLastCutEdgeLeadPoints[k];
                        if (secondLastCutEdgeLeadPoint != null && secondLastCutEdgeLeadPoint.DrawObjects != null)
                        {
                            multipleLastCutEdgeClickOrder.BottomLastCutEdges.AddRange([.. secondLastCutEdgeLeadPoint.DrawObjects]);
                        }
                    }
                }
            }
            return multipleLastCutEdgeClickOrder;
        }

        public static MultipleLastCutEdgeClickOrder? UpdateMultipleLastCutEdgeClickOrder(MultipleLastCutEdgeClickOrder? multipleLastCutEdgeClickOrder, IDrawObject secondDrawObject, BevelCuttingType bevelCuttingType)
        {
            if (multipleLastCutEdgeClickOrder == null)
            {
                return multipleLastCutEdgeClickOrder;
            }
            System.ArgumentNullException.ThrowIfNull(secondDrawObject);
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Side:
                    if (multipleLastCutEdgeClickOrder.SideLastCutEdges != null)
                    {
                        IDrawObject? otherDrawObject = multipleLastCutEdgeClickOrder.SideLastCutEdges.FirstOrDefault(fourthDrawObject => fourthDrawObject.FamilyId == secondDrawObject.FamilyId);
                        if (otherDrawObject != null && !secondDrawObject.ShapeParam.IsLastCut)
                        {
                            _ = multipleLastCutEdgeClickOrder.SideLastCutEdges.Remove(otherDrawObject);
                        }
                        else if (secondDrawObject.ShapeParam.IsLastCut && !multipleLastCutEdgeClickOrder.SideLastCutEdges.Exists(fourthDrawObject => fourthDrawObject.FamilyId == secondDrawObject.FamilyId))
                        {
                            multipleLastCutEdgeClickOrder.SideLastCutEdges.Insert(0, secondDrawObject);
                        }
                    }
                    break;
                case BevelCuttingType.Top:
                    if (multipleLastCutEdgeClickOrder.TopLastCutEdges != null)
                    {
                        IDrawObject? thirdDrawObject = multipleLastCutEdgeClickOrder.TopLastCutEdges.FirstOrDefault(fourthDrawObject => fourthDrawObject.FamilyId == secondDrawObject.FamilyId);
                        if (thirdDrawObject != null && !secondDrawObject.ShapeParam.IsLastCut)
                        {
                            _ = multipleLastCutEdgeClickOrder.TopLastCutEdges.Remove(thirdDrawObject);
                        }
                        else if (secondDrawObject.ShapeParam.IsLastCut && !multipleLastCutEdgeClickOrder.TopLastCutEdges.Exists(fourthDrawObject => fourthDrawObject.FamilyId == secondDrawObject.FamilyId))
                        {
                            multipleLastCutEdgeClickOrder.TopLastCutEdges.Insert(0, secondDrawObject);
                        }
                    }
                    break;
                case BevelCuttingType.Bottom:
                    if (multipleLastCutEdgeClickOrder.BottomLastCutEdges != null)
                    {
                        IDrawObject? drawObject = multipleLastCutEdgeClickOrder.BottomLastCutEdges.FirstOrDefault(fourthDrawObject => fourthDrawObject.FamilyId == secondDrawObject.FamilyId);
                        if (drawObject != null && !secondDrawObject.ShapeParam.IsLastCut)
                        {
                            _ = multipleLastCutEdgeClickOrder.BottomLastCutEdges.Remove(drawObject);
                        }
                        else if (secondDrawObject.ShapeParam.IsLastCut && !multipleLastCutEdgeClickOrder.BottomLastCutEdges.Exists(fourthDrawObject => fourthDrawObject.FamilyId == secondDrawObject.FamilyId))
                        {
                            multipleLastCutEdgeClickOrder.BottomLastCutEdges.Insert(0, secondDrawObject);
                        }
                    }
                    break;
                default:
                    break;
            }
            return multipleLastCutEdgeClickOrder;
        }

        public static IReadOnlyList<IDrawObject>? GetMultipleLastCutEdgeClickOrder(BevelCuttingType bevelCuttingType, MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder)
        {
            return multipleLastCutEdgeClickOrder == null
                ? null
                : bevelCuttingType switch
                {
                    BevelCuttingType.Side => multipleLastCutEdgeClickOrder.SideLastCutEdges,
                    BevelCuttingType.Top => multipleLastCutEdgeClickOrder.TopLastCutEdges,
                    BevelCuttingType.Bottom => multipleLastCutEdgeClickOrder.BottomLastCutEdges,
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

        private static bool TryAddLastCutPoint(BevelCuttingType bevelCuttingType, IDrawObject? secondDrawObject, CloseShapeTool? closeShape, List<LeadPoint>? leadPoints, MultipleLastCutEdgeClickOrder? multipleLastCutEdgeClickOrder)
        {
            if (leadPoints == null)
            {
                return false;
            }
            if (secondDrawObject == null)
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
                if (otherLeadPoint != null && otherLeadPoint.DrawObjects.Exists(x => x.FamilyId == secondDrawObject.FamilyId))
                {
                    leadPoint = otherLeadPoint;
                    break;
                }
            }
            IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(x => x.FamilyId == secondDrawObject.FamilyId);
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
                IDrawObject? otherDrawObject = leadPoint.DrawObjects.FirstOrDefault(x => x.FamilyId == secondDrawObject.FamilyId);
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
