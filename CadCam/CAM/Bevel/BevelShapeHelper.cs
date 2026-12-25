using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.Data;

namespace SteelsFab.CadCam.CAM.Bevel
{
    internal static class BevelShapeHelper
    {
        internal static bool includeGeneratedObjects = true;

        public static bool HasBevelParameters(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return false;
            }
            IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(x => !x.ShapeParam.IsGeneratedObject() && x.ShapeParam.HasBevel());
            return drawObject != null;
        }

        public static bool HasAnyBevelCloseShape(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return false;
            }
            bool flag = HasBevelCloseShape(closeShape, BevelCuttingType.Top);
            bool hasBevelCloseShape = HasBevelCloseShape(closeShape, BevelCuttingType.Bottom);
            return flag || hasBevelCloseShape;
        }

        public static bool HasAnyBevelCloseShape(CAMShapeTool? camShape)
        {
            return camShape != null && (HasBevelCloseShape(camShape, BevelCuttingType.Top) || HasBevelCloseShape(camShape, BevelCuttingType.Bottom));
        }

        public static bool HasAnyBevelCloseShapeForCommonCut(CAMShapeTool camShape)
        {
            return camShape != null && (HasBevelCloseShapeForCommonCut(camShape, BevelCuttingType.Top) || HasBevelCloseShapeForCommonCut(camShape, BevelCuttingType.Bottom));
        }

        public static bool HasBevelCloseShape(CAMShapeTool? camShape, BevelCuttingType bevelType)
        {
            if (camShape == null)
            {
                return false;
            }
            if (HasBevelCloseShape(camShape.CAMShapeParam.ClosedShapeOuterLayer, bevelType))
            {
                return true;
            }
            List<CloseShapeTool> closedShapeInnerObjects = camShape.CAMShapeParam.ClosedShapeInnerObjects;
            int num = 0;
            while (true)
            {
                if (num < closedShapeInnerObjects.Count)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[num];
                    if (closeShapeTool != null && HasBevelCloseShape(closeShapeTool, bevelType))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return false;
            }
            return true;
        }

        public static bool HasBevelCloseShapeForCommonCut(CAMShapeTool camShape, BevelCuttingType bevelType)
        {
            return camShape != null && HasBevelCloseShape(camShape.CAMShapeParam.ClosedShapeOuterLayer, bevelType);
        }

        public static bool HasBevelCloseShape(CloseShapeTool? closeShape, BevelCuttingType bevelType)
        {
            if (closeShape == null)
            {
                return false;
            }
            switch (bevelType)
            {
                case BevelCuttingType.Side:
                default:
                    return false;
                case BevelCuttingType.Top:
                    if (closeShape.TopBevelCloseShape == null)
                    {
                        return false;
                    }
                    return true;
                case BevelCuttingType.Bottom:
                    if (closeShape.BottomBevelCloseShape == null)
                    {
                        return false;
                    }
                    return true;
            }
        }

        public static bool IsBevelAppliedOnEdges(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return false;
            }
            if (closeShape.CloseShapeParam.DrawingObjects.Count == 1 && closeShape.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle)
            {
                IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[0];
                if (drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.AppliedOn == 0)
                {
                    return false;
                }
            }
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.Bevel != null && drawingObject.ShapeParam.Bevel.AppliedOn == 0)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsBevelExistOnEdgesOnly(CloseShapeTool? closeShape, BevelCuttingType bevelType)
        {
            if (closeShape == null)
            {
                return false;
            }
            List<IDrawObject> list = [.. closeShape.CloseShapeParam.DrawingObjects];
            if (!includeGeneratedObjects)
            {
                list = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => !drawObject.ShapeParam.IsGeneratedObject())];
            }
            if (list == null)
            {
                return false;
            }
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.Bevel != null)
                {
                    switch (bevelType)
                    {
                        case BevelCuttingType.Top:
                            if (item.ShapeParam.Bevel.TopAngle != 0.0 || item.ShapeParam.Bevel.TopHeight != 0.0)
                            {
                                if (item.ShapeParam.Bevel.TopAngle == 0.0 || item.ShapeParam.Bevel.TopHeight == 0.0)
                                {
                                    return true;
                                }
                                break;
                            }
                            return false;
                        case BevelCuttingType.Bottom:
                            if (item.ShapeParam.Bevel.BottomAngle != 0.0 || item.ShapeParam.Bevel.BottomHeight != 0.0)
                            {
                                if (item.ShapeParam.Bevel.BottomAngle == 0.0 || item.ShapeParam.Bevel.BottomHeight == 0.0)
                                {
                                    return true;
                                }
                                break;
                            }
                            return false;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    continue;
                }
                return true;
            }
            return false;
        }

        public static bool CanBevelEdgesMakeCloseShapeBasedOnParameters(CloseShapeTool closeShape, BevelCuttingType bevelType, bool considerGeneratedObjects = false)
        {
            return closeShape != null && CanBevelEdgesMakeCloseShapeBasedOnParametersNew(closeShape.CloseShapeParam.DrawingObjects, bevelType, considerGeneratedObjects);
        }

        private static bool CanBevelEdgesMakeCloseShapeBasedOnParameters(List<IDrawObject> drawingObjects, BevelCuttingType bevelType, bool considerGeneratedObjects = false)
        {
            if (drawingObjects != null && drawingObjects.Count != 0)
            {
                IBevel? bevel = drawingObjects.Select(shape => shape.ShapeParam.Bevel).OfType<IBevel>().FirstOrDefault();
                if (bevel == null)
                {
                    return false;
                }
                double num = 0.0;
                double topHeight = 0.0;
                switch (bevelType)
                {
                    case BevelCuttingType.Top:
                        num = bevel.TopAngle;
                        topHeight = bevel.TopHeight;
                        break;
                    case BevelCuttingType.Bottom:
                        num = bevel.BottomAngle;
                        topHeight = bevel.BottomHeight;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
                foreach (IDrawObject drawingObject in drawingObjects)
                {
                    if (drawingObject.ShapeParam.IsGeneratedObject())
                    {
                        if (considerGeneratedObjects && drawingObject.ShapeParam.Bevel == null)
                        {
                            return false;
                        }
                        if (drawingObject.ShapeParam.Bevel == null)
                        {
                            continue;
                        }
                    }
                    else if (drawingObject.ShapeParam.Bevel == null)
                    {
                        return false;
                    }
                    switch (bevelType)
                    {
                        case BevelCuttingType.Top:
                            if (num != drawingObject.ShapeParam.Bevel.TopAngle || topHeight != drawingObject.ShapeParam.Bevel.TopHeight)
                            {
                                return false;
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (num != drawingObject.ShapeParam.Bevel.BottomAngle || topHeight != drawingObject.ShapeParam.Bevel.BottomHeight)
                            {
                                return false;
                            }
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
                return true;
            }
            return false;
        }

        public static bool CanBevelEdgesMakeCloseShapeBasedOnParametersNew(IReadOnlyList<IDrawObject> drawingObjects, BevelCuttingType bevelType, bool considerGeneratedObjects = false)
        {
            if (drawingObjects != null && drawingObjects.Count != 0)
            {
                IDrawObject? drawObject = drawingObjects.FirstOrDefault(shape => shape.ShapeParam.Bevel is { IsTemp: false });
                if (drawObject?.ShapeParam.Bevel is not { } bevel)
                {
                    return false;
                }
                double num = 0.0;
                double sideHeight = bevel.SideHeight;
                switch (bevelType)
                {
                    case BevelCuttingType.Top:
                        num = bevel.TopHeight;
                        break;
                    case BevelCuttingType.Bottom:
                        num = bevel.BottomHeight;
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
                foreach (IDrawObject drawingObject in drawingObjects)
                {
                    if (drawingObject == drawObject)
                    {
                        continue;
                    }
                    if (drawingObject.ShapeParam.IsGeneratedObject())
                    {
                        if (considerGeneratedObjects && (drawingObject.ShapeParam.Bevel == null || drawingObject.ShapeParam.Bevel.IsTemp))
                        {
                            return false;
                        }
                        if (drawingObject.ShapeParam.Bevel == null || drawingObject.ShapeParam.Bevel.IsTemp)
                        {
                            continue;
                        }
                    }
                    else if (drawingObject.ShapeParam.Bevel == null || drawingObject.ShapeParam.Bevel.IsTemp)
                    {
                        return false;
                    }
                    double sideHeight2 = drawingObject.ShapeParam.Bevel.SideHeight;
                    if (!(sideHeight > 0.0) || sideHeight2 != 0.0)
                    {
                        if (sideHeight != 0.0 || sideHeight2 <= 0.0)
                        {
                            double topHeight = 0.0;
                            switch (bevelType)
                            {
                                case BevelCuttingType.Top:
                                    topHeight = drawingObject.ShapeParam.Bevel.TopHeight;
                                    break;
                                case BevelCuttingType.Bottom:
                                    topHeight = drawingObject.ShapeParam.Bevel.BottomHeight;
                                    break;
                                case BevelCuttingType.Side:
                                default:
                                    break;
                            }
                            if (!(num > 0.0) || topHeight != 0.0)
                            {
                                if (num == 0.0 && !(topHeight <= 0.0))
                                {
                                    return false;
                                }
                                continue;
                            }
                            return false;
                        }
                        return false;
                    }
                    return false;
                }
                return true;
            }
            return false;
        }

        public static bool CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(CloseShapeTool? closeShape, BevelCuttingType bevelType, bool considerGeneratedObjects = false)
        {
            if (closeShape == null)
            {
                return false;
            }
            bool result;
            if (!(result = CanBevelEdgesMakeCloseShapeBasedOnParameters(closeShape.CloseShapeParam.DrawingObjects, bevelType, considerGeneratedObjects)))
            {
                CloseShapeTool? bevelCloseShape = GetBevelCloseShape(closeShape, bevelType);
                if (bevelCloseShape == null)
                {
                    return false;
                }
                result = HaveCompatibleNeighbourBevels(bevelType, bevelCloseShape);
            }
            return result;
        }

        private static bool HaveCompatibleNeighbourBevels(BevelCuttingType bevelCuttingType, CloseShapeTool closeShape)
        {
            List<IDrawObject> list = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (list.Count == 1 && list.First().ObjectType != CommonEnums.EShape.Circle)
            {
                return false;
            }
            list = ShapeHelper.ConvertShapesToLinesAndCurves(list, bool0: true);
            ShapeHelper.ArrangeShapesInStartEndFormat(ref list);
            foreach (IDrawObject item in list)
            {
                IDrawObject? drawObject = ShapeHelper.GetNextNonLoopShape(item, list, bool_0: false);
                if (drawObject != null && ShapeHelper.IsObjectsConnected(item, drawObject, bool0: false, bool1: true))
                {
                    if (item.ShapeParam.Bevel is not { } firstBevel || drawObject.ShapeParam.Bevel is not { } nextBevel)
                    {
                        return false;
                    }

                    double num = 0.0;
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            num = firstBevel.BottomHeight;
                            break;
                        case BevelCuttingType.Bottom:
                            num = firstBevel.TopHeight;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    double sideHeight = firstBevel.SideHeight;
                    double bottomHeight = 0.0;
                    double topHeight = 0.0;
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            bottomHeight = nextBevel.BottomHeight;
                            topHeight = nextBevel.TopHeight;
                            break;
                        case BevelCuttingType.Bottom:
                            bottomHeight = nextBevel.TopHeight;
                            topHeight = nextBevel.BottomHeight;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    double sideHeight2 = nextBevel.SideHeight;
                    if (sideHeight != 0.0 || !(sideHeight2 > 0.0) || num != 0.0)
                    {
                        if (!(sideHeight > 0.0) || sideHeight2 != 0.0 || bottomHeight != 0.0)
                        {
                            if (sideHeight == 0.0 && sideHeight2 == 0.0 && topHeight == 0.0 && (num != 0.0 || bottomHeight != 0.0))
                            {
                                return false;
                            }
                            continue;
                        }
                        return false;
                    }
                    return false;
                }
                return false;
            }
            return true;
        }

        public static CloseShapeTool? GetBevelCloseShape(CloseShapeTool? closeShape, BevelCuttingType bevelType)
        {
            return bevelType != BevelCuttingType.Side && closeShape != null
                ? bevelType switch
                {
                    BevelCuttingType.Top => closeShape.TopBevelCloseShape,
                    BevelCuttingType.Bottom => closeShape.BottomBevelCloseShape,
                    BevelCuttingType.Side => null,
                    _ => null,
                }
                : null;
        }

        public static void UpdateOffsetBevelProperty(CloseShapeTool? closeShape, BevelCuttingType bevelType, bool isOffset)
        {
            if (closeShape == null)
            {
                return;
            }
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            foreach (IDrawObject item in drawingObjects)
            {
                if (item.ShapeParam.Bevel != null)
                {
                    switch (bevelType)
                    {
                        case BevelCuttingType.Top:
                            item.ShapeParam.Bevel.OffsetTopBevel = isOffset;
                            break;
                        case BevelCuttingType.Bottom:
                            item.ShapeParam.Bevel.OffsetBottomBevel = isOffset;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
            }
        }

        public static List<IDrawObject> GetDistinctBevelDrawingObjects(IReadOnlyList<IDrawObject> drawObjects, BevelCuttingType bevelType)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return bevelType switch
            {
                BevelCuttingType.Top => GetDistinctTopBevelObjects(drawObjects),
                BevelCuttingType.Bottom => GetDistinctBottomBevelObjects(drawObjects),
                BevelCuttingType.Side => throw new ArgumentOutOfRangeException(nameof(bevelType)),
                _ => throw new ArgumentOutOfRangeException(nameof(bevelType)),
            };
        }

        private static List<IDrawObject> GetDistinctTopBevelObjects(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            List<string> list2 = [];
            foreach (IDrawObject item in drawObjects)
            {
                IDrawObject? topBevelObject = item.BevelObjects.TopBevelObject;
                List<IDrawObject> topBevelAttachedObjects = item.BevelObjects.TopBevelAttachedObjects;
                if (topBevelObject != null && !list2.Contains(topBevelObject.Id))
                {
                    list.Add(topBevelObject);
                    list2.Add(topBevelObject.Id);
                }
                if (topBevelAttachedObjects.IsNullOrEmpty())
                {
                    continue;
                }
                foreach (IDrawObject drawObject in topBevelAttachedObjects)
                {
                    if (drawObject != null && !list2.Contains(drawObject.Id))
                    {
                        list.Add(drawObject);
                        list2.Add(drawObject.Id);
                    }
                }
            }
            return list;
        }

        private static List<IDrawObject> GetDistinctBottomBevelObjects(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            List<string> list2 = [];
            foreach (IDrawObject item in drawObjects)
            {
                IDrawObject? bottomBevelObject = item.BevelObjects.BottomBevelObject;
                List<IDrawObject> bottomBevelAttachedObjects = item.BevelObjects.BottomBevelAttachedObjects;
                if (bottomBevelObject != null && !list2.Contains(bottomBevelObject.Id))
                {
                    list.Add(bottomBevelObject);
                    list2.Add(bottomBevelObject.Id);
                }
                if (bottomBevelAttachedObjects.IsNullOrEmpty())
                {
                    continue;
                }
                foreach (IDrawObject drawObject in bottomBevelAttachedObjects)
                {
                    if (drawObject != null && !list2.Contains(drawObject.Id))
                    {
                        list.Add(drawObject);
                        list2.Add(drawObject.Id);
                    }
                }
            }
            return list;
        }

        public static void AssignBevelOnRemainingObjects(CAMShapeTool camShape, int bevelMode)
        {
            if (camShape == null || bevelMode != 2)
            {
                return;
            }
            FillMissingBevels(camShape.CAMShapeParam.ClosedShapeOuterLayer);
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                FillMissingBevels(closedShapeInnerObject);
            }
        }

        private static void FillMissingBevels(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return;
            }
            IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject => drawObject.ShapeParam.Bevel != null);
            if (drawObject == null)
            {
                return;
            }
            IBevel? bevel = drawObject.ShapeParam.Bevel;
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            foreach (IDrawObject item in drawingObjects)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    item.ShapeParam.Bevel = CloneBevelParameters(bevel);
                }
            }
        }

        [return: NotNullIfNotNull(nameof(currentBevel))]
        public static IBevel? CloneBevelParameters(IBevel? currentBevel)
        {
            return currentBevel?.Clone();
        }

        internal static CloseShapeTool? CreateCloseShapeFromLeadPoints(BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint)
        {
            if (bevelCloseShapeLeadPoint == null)
            {
                return null;
            }
            if (bevelCloseShapeLeadPoint.BevelLeadPoints != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0)
            {
                List<IDrawObject> drawObjects = [];
                bevelCloseShapeLeadPoint.BevelLeadPoints.ForEach(bevelLeadPoint =>
                {
                    drawObjects.AddRange(bevelLeadPoint.DrawObjects.CloneWithSameId());
                });
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(drawObjects);
                if (closeShapeTool is null)
                {
                    return null;
                }
                closeShapeTool.IsOuterShape = ((CloseShapeTool?)bevelCloseShapeLeadPoint.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value.")).IsOuterShape;
                return closeShapeTool;
            }
            return null;
        }

        internal static List<IDrawObject>? GetLeadPointDrawObjects(BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint)
        {
            if (bevelCloseShapeLeadPoint == null)
            {
                return null;
            }
            if (bevelCloseShapeLeadPoint.BevelLeadPoints != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count != 0)
            {
                List<IDrawObject> list = [];
                {
                    foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        list.AddRange(bevelLeadPoint.DrawObjects);
                    }
                    return list;
                }
            }
            return null;
        }

        internal static void CopyBevelCloseShapes(CloseShapeTool cuttingContour, CloseShapeTool source)
        {
            if (source.TopBevelCloseShape == null && source.BottomBevelCloseShape == null)
            {
                return;
            }
            if (source.TopBevelCloseShape != null)
            {
                CloseShapeTool? closeShapeTool = MatchBevelShapeToContour(cuttingContour, source.TopBevelCloseShape);
                if (closeShapeTool != null)
                {
                    cuttingContour.SetTopBevelCloseShape(closeShapeTool);
                }
            }
            if (source.BottomBevelCloseShape != null)
            {
                CloseShapeTool? closeShape = MatchBevelShapeToContour(cuttingContour, source.BottomBevelCloseShape);
                if (closeShape != null)
                {
                    cuttingContour.SetBottomBevelCloseShape(closeShape);
                }
            }
        }

        private static CloseShapeTool? MatchBevelShapeToContour(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            if (firstCloseShape != null && secondCloseShape != null)
            {
                List<IDrawObject> source = secondCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
                List<IDrawObject> drawingObjects = firstCloseShape.CloseShapeParam.DrawingObjects;
                CloseShapeTool? result = null;
                List<IDrawObject> list = [];
                using (List<IDrawObject>.Enumerator enumerator = drawingObjects.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<IDrawObject, bool>? func = null;
                        IDrawObject otherDrawObject = enumerator.Current;
                        func = drawObject2 => drawObject2.FamilyId == otherDrawObject.FamilyId;
                        IDrawObject? drawObject = source.FirstOrDefault(func);
                        if (drawObject != null)
                        {
                            list.Add(drawObject);
                        }
                    }
                }
                if (list != null && list.Count > 0)
                {
                    result = CloseShapeTool.CreateCloseShapeFromShapes(list);
                }
                return result;
            }
            return null;
        }

        internal static double GetBevelOffset(IDrawObject drawObject, BevelCuttingType bevelCuttingType)
        {
            if (drawObject.ShapeParam.Bevel == null)
            {
                return 0.0;
            }
            IBevel bevel = drawObject.ShapeParam.Bevel;
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Top:
                    return bevel.TopOffsetValue;
                case BevelCuttingType.Bottom:
                    return bevel.BottomOffsetValue;
                case BevelCuttingType.Side:
                    if (bevel.SideHeight != 0.0)
                    {
                        return 0.0;
                    }
                    if (bevel.TopHeight != 0.0 && bevel.BottomHeight != 0.0)
                    {
                        return 0.0;
                    }
                    if (bevel.TopHeight != 0.0)
                    {
                        return bevel.TopOffsetValue;
                    }
                    if (bevel.BottomHeight != 0.0)
                    {
                        return bevel.BottomOffsetValue;
                    }
                    break;
                default:
                    break;
            }
            return 0.0;
        }

        internal static double GetTransitionBevelOffset(IDrawObject drawObject)
        {
            return drawObject.ShapeParam.Bevel is not { } bevel || !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject)
                ? 0.0
                : bevel.TopHeight == 0.0 ? bevel.BottomOffsetValue
                : bevel.BottomHeight == 0.0 ? bevel.TopOffsetValue : 0.0;
        }

        internal static bool HaveSameBevelAngleAndHeight(BevelCuttingType bevelCuttingType, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (firstDrawObject != null && secondDrawObject != null)
            {
                if (firstDrawObject.ShapeParam.HasBevel(bevelCuttingType) && secondDrawObject.ShapeParam.HasBevel(bevelCuttingType))
                {
                    double num = 0.0;
                    double num2 = 0.0;
                    double topAngle = 0.0;
                    double num4 = 0.0;
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Top:
                            num = firstDrawObject.ShapeParam.Bevel.TopAngle;
                            num2 = firstDrawObject.ShapeParam.Bevel.TopHeight;
                            topAngle = secondDrawObject.ShapeParam.Bevel.TopAngle;
                            num4 = secondDrawObject.ShapeParam.Bevel.TopHeight;
                            break;
                        case BevelCuttingType.Bottom:
                            num = firstDrawObject.ShapeParam.Bevel.BottomAngle;
                            num2 = firstDrawObject.ShapeParam.Bevel.BottomHeight;
                            topAngle = secondDrawObject.ShapeParam.Bevel.BottomAngle;
                            num4 = secondDrawObject.ShapeParam.Bevel.BottomHeight;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    bool flag = num == topAngle;
                    bool flag2 = num2 == num4;
                    return flag && flag2;
                }
                return false;
            }
            return false;
        }

        public static void AdjustCamShapeInsideSheet(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            if (camCanvas == null || camShape == null)
            {
                return;
            }
            CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            if (closedShapeOuterLayer.BottomBevelCloseShape == null)
            {
                return;
            }
            CloseShapeTool bottomBevelCloseShape = closedShapeOuterLayer.BottomBevelCloseShape;
            RectangleLight rectangleLight = CanvasCommandHelper.SetSheetRectange(camCanvas);
            List<CloseShapeTool> list = [bottomBevelCloseShape];
            RectangleLight rectangleLight2 = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list);
            if (bottomBevelCloseShape.LeadPoint != null)
            {
                List<IDrawObject> drawObjects = [];
                LeadPoint leadPoint = bottomBevelCloseShape.LeadPoint;
                if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        drawObjects.Add(bevelLeadPoint.LeadInObject ?? throw new UnreachableException("LeadInObject has no value."));
                        drawObjects.Add(bevelLeadPoint.LeadOutObject ?? throw new UnreachableException("LeadOutObject has no value."));
                    }
                }
                else if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                {
                    foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                    {
                        if (lastCutEdgeLeadPoint.Type == BevelCuttingType.Bottom)
                        {
                            drawObjects.Add(lastCutEdgeLeadPoint.LeadInObject ?? throw new UnreachableException("LeadInObject has no value."));
                            drawObjects.Add(lastCutEdgeLeadPoint.LeadOutObject ?? throw new UnreachableException("LeadOutObject has no value."));
                        }
                    }
                }
                if (drawObjects.Count > 0)
                {
                    RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(drawObjects);
                    rectangleLight2 = RectangleLight.Union(rectangleLight2, boundingRectangleLight);
                }
            }
            if (Utils.IsInsideSheet(rectangleLight2, rectangleLight))
            {
                return;
            }
            double num = 0.0;
            double num2 = 0.0;
            if (rectangleLight2.Left < rectangleLight.Left && !(rectangleLight2.Right > rectangleLight.Right))
            {
                num = rectangleLight.Left - rectangleLight2.Left;
            }
            else if (rectangleLight2.Right > rectangleLight.Right && !(rectangleLight2.Left < rectangleLight.Left))
            {
                num = rectangleLight.Right - rectangleLight2.Right;
            }
            if (rectangleLight2.Top < rectangleLight.Top && !(rectangleLight2.Bottom > rectangleLight.Bottom))
            {
                num2 = rectangleLight.Top - rectangleLight2.Top;
            }
            else if (rectangleLight2.Bottom > rectangleLight.Bottom && !(rectangleLight2.Top < rectangleLight.Top))
            {
                num2 = rectangleLight.Bottom - rectangleLight2.Bottom;
            }
            if (num == 0.0 && num2 == 0.0)
            {
                return;
            }
            UnitPoint move = default;
            ref UnitPoint reference = ref move;
            reference = new UnitPoint(num, num2);
            camShape.UpdateMeasurementsAndLocation();
            camShape.Move(move);
            camShape.UpdateMeasurementsAndLocation();
            ToolPath toolPath = camCanvas.ToolPath;
            if (toolPath.Count <= 1)
            {
                return;
            }
            IReadOnlyList<LeadPoint>? leadPoints = toolPath.GetLeadPoints(camShape);
            if (leadPoints != null)
            {
                foreach (LeadPoint leadPoint in leadPoints)
                {
                    _ = leadPoint.Move(move);
                }
                toolPath.UpdateToolPathDrawing();
            }
        }

        public static void DisableSideCutting(CAMShapeTool? camShape)
        {
            if (camShape != null)
            {
                DisableSideCutting(camShape.CAMShapeParam.ClosedShapeOuterLayer);
                camShape.CAMShapeParam.ClosedShapeInnerObjects.ForEach(DisableSideCutting);
            }
        }

        public static void DisableSideCutting(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return;
            }
            if (!HasAnyBevelCloseShape(closeShape))
            {
                EnableSideCutting(closeShape);
                return;
            }
            bool isOuterShape = closeShape.IsOuterShape;
            closeShape.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
            {
                DisableSideCutting(drawObject, isOuterShape);
            });
        }

        public static void DisableSideCutting(IDrawObject drawObject, bool isOuterShape)
        {
            if (drawObject == null || !drawObject.ShapeParam.HasBevel())
            {
                return;
            }
            CommonEnums.EOperationMode eOperationMode = CommonEnums.EOperationMode.MicroJoint;
            IBevel bevel = drawObject.ShapeParam.Bevel;
            if (bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomHeight > 0.0)
            {
                drawObject.OperationMode = new OperationInfo(eOperationMode);
            }
            else if (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0))
            {
                if (!drawObject.OperationMode.Mode.Equals(CommonEnums.EOperationMode.Loop))
                {
                    drawObject.OperationMode.Mode = eOperationMode;
                    drawObject.OperationMode = new OperationInfo(eOperationMode);
                }
            }
            else if (drawObject.OperationMode.Mode == eOperationMode)
            {
                EnableSideCutting(drawObject, isOuterShape);
            }
        }

        public static void EnableSideCutting(CAMShapeTool? camShape)
        {
            if (camShape != null)
            {
                EnableSideCutting(camShape.CAMShapeParam.ClosedShapeOuterLayer);
                camShape.CAMShapeParam.ClosedShapeInnerObjects.ForEach(EnableSideCutting);
            }
        }

        public static void EnableSideCutting(CloseShapeTool? closeShape)
        {
            if (closeShape != null)
            {
                bool isOuterShape = closeShape.IsOuterShape;
                closeShape.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
                {
                    EnableSideCutting(drawObject, isOuterShape);
                });
            }
        }

        public static void EnableSideCutting(IDrawObject drawObject, bool isOuterShape)
        {
            if (drawObject == null || !drawObject.ShapeParam.HasBevel())
            {
                return;
            }
            CommonEnums.EOperationMode operationMode = CommonEnums.EOperationMode.Cutting;
            IBevel bevel = drawObject.ShapeParam.Bevel;
            if (bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomHeight > 0.0)
            {
                DisableSideCutting(drawObject, isOuterShape);
            }
            else if (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0))
            {
                if (!drawObject.OperationMode.Mode.Equals(CommonEnums.EOperationMode.Loop))
                {
                    drawObject.OperationMode = new OperationInfo(operationMode);
                }
            }
            else if (!drawObject.OperationMode.Mode.Equals(CommonEnums.EOperationMode.Loop))
            {
                drawObject.OperationMode = new OperationInfo(operationMode);
            }
        }

        internal static List<CloseShapeTool> GroupIntoCloseShapes(List<IDrawObject> drawingObjects)
        {
            if (drawingObjects != null && drawingObjects.Count != 0)
            {
                if (drawingObjects.Count == 1)
                {
                    CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. drawingObjects])
                        ?? throw new InvalidOperationException("A non-empty shape list must produce a close shape.");
                    List<CloseShapeTool> list = [item];
                    return list;
                }
                List<CloseShapeTool> closeShapes = [];
                List<List<IDrawObject>> drawObjects = [];
                List<IDrawObject> otherDrawObjects = [];
                for (int i = 0; i < drawingObjects.Count - 1; i++)
                {
                    IDrawObject firstDrawObject = drawingObjects[i];
                    if (!otherDrawObjects.Exists(drawObject3 => drawObject3 == firstDrawObject))
                    {
                        otherDrawObjects.Add(firstDrawObject);
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(i, drawingObjects.Count);
                    IDrawObject secondDrawObject = drawingObjects[nextIndex];
                    if (!ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject, CommonConstants.MeetTolerance))
                    {
                        drawObjects.Add([.. otherDrawObjects]);
                        otherDrawObjects.Clear();
                        if (!otherDrawObjects.Exists(drawObject3 => drawObject3 == secondDrawObject))
                        {
                            otherDrawObjects.Add(secondDrawObject);
                        }
                    }
                    else if (!otherDrawObjects.Exists(drawObject3 => drawObject3 == secondDrawObject))
                    {
                        otherDrawObjects.Add(secondDrawObject);
                    }
                    if (nextIndex == drawingObjects.Count - 1)
                    {
                        drawObjects.Add([.. otherDrawObjects]);
                    }
                }
                int num = drawObjects.Count - 1;
                for (int index = 0; index < drawObjects.Count; index++)
                {
                    int nextIndex2 = ShapeHelper.GetNextIndex(num, drawObjects.Count);
                    if (num != nextIndex2)
                    {
                        List<IDrawObject> thirdDrawObjects = drawObjects[num];
                        List<IDrawObject> fourthDrawObjects = drawObjects[nextIndex2];
                        IDrawObject? drawObject = thirdDrawObjects.LastOrDefault();
                        IDrawObject? otherSecondDrawObject = fourthDrawObjects.FirstOrDefault();
                        if (drawObject != null && otherSecondDrawObject != null && ShapeHelper.IsObjectsConnected(drawObject, otherSecondDrawObject, CommonConstants.MeetTolerance))
                        {
                            thirdDrawObjects.AddRange(fourthDrawObjects);
                            _ = drawObjects.Remove(fourthDrawObjects);
                            index = -1;
                            num = drawObjects.Count - 1;
                        }
                        else
                        {
                            num = nextIndex2;
                        }
                    }
                }
                {
                    foreach (List<IDrawObject> item3 in drawObjects)
                    {
                        CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. item3])
                            ?? throw new InvalidOperationException("A connected shape group must not be empty.");
                        closeShapes.Add(closeShape);
                    }
                    return closeShapes;
                }
            }
            return [];
        }

        internal static List<IDrawObject>? GetBevelDrawObjects(CAMShapeTool? camShape)
        {
            if (camShape == null)
            {
                return null;
            }
            List<IDrawObject> list = [];
            CAMShapeParameter cAMShapeParam = camShape.CAMShapeParam;
            List<IDrawObject>? drawObjects = GetBevelDrawObjects(BevelCuttingType.Top, cAMShapeParam.ClosedShapeOuterLayer);
            if (drawObjects != null)
            {
                list.AddRange(drawObjects);
            }
            List<IDrawObject>? otherDrawObjects = GetBevelDrawObjects(BevelCuttingType.Bottom, cAMShapeParam.ClosedShapeOuterLayer);
            if (otherDrawObjects != null)
            {
                list.AddRange(otherDrawObjects);
            }
            for (int i = 0; i < cAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool_ = cAMShapeParam.ClosedShapeInnerObjects[i];
                List<IDrawObject>? thirdDrawObjects = GetBevelDrawObjects(BevelCuttingType.Top, closeShapeTool_);
                if (thirdDrawObjects != null)
                {
                    list.AddRange(thirdDrawObjects);
                }
                List<IDrawObject>? fourthDrawObjects = GetBevelDrawObjects(BevelCuttingType.Bottom, closeShapeTool_);
                if (fourthDrawObjects != null)
                {
                    list.AddRange(fourthDrawObjects);
                }
            }
            return list;
        }

        internal static List<IDrawObject>? GetBevelDrawObjects(BevelCuttingType bevelCuttingType, CloseShapeTool? closeShape)
        {
            return GetBevelCloseShape(closeShape, bevelCuttingType)?.CloseShapeParam.DrawingObjects.ToList();
        }

        internal static List<IDrawObject> FindEdgesWithBevel(BevelCuttingType bevelCuttingType, double angle, double height, IEnumerable<IDrawObject> drawObjects)
        {
            List<IDrawObject> result = [];
            if (drawObjects.IsNullOrEmpty())
            {
                return result;
            }
            IEnumerable<IDrawObject> beveled = drawObjects.Where(drawObject => drawObject.ShapeParam.HasBevel());
            if (beveled.IsNullOrEmpty())
            {
                return result;
            }
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Top:
                    result = FindEdgesWithTopBevel(angle, height, beveled);
                    break;
                case BevelCuttingType.Bottom:
                    result = FindEdgesWithBottomBevel(angle, height, beveled);
                    break;
                case BevelCuttingType.Side:
                default:
                    break;
            }
            return result;
        }

        private static List<IDrawObject> FindEdgesWithTopBevel(double angle, double height, IEnumerable<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawObjects)
            {
                if (item.ShapeParam.Bevel is { } bevel && bevel.TopAngle == angle && bevel.TopHeight == height)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private static List<IDrawObject> FindEdgesWithBottomBevel(double angle, double height, IEnumerable<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawObjects)
            {
                if (item.ShapeParam.Bevel is { } bevel && bevel.BottomAngle == angle && bevel.BottomHeight == height)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        internal static void ConvertToNormal(CloseShapeTool? closeShape)
        {
            if (closeShape != null)
            {
                ConvertToNormal(closeShape.CloseShapeParam.DrawingObjects);
            }
        }

        internal static void RestoreGenerated(CloseShapeTool? closeShape)
        {
            if (closeShape != null)
            {
                RestoreGenerated(closeShape.CloseShapeParam.DrawingObjects);
            }
        }

        internal static void ConvertToNormal(List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in drawObjects)
            {
                ConvertToNormal(item);
            }
        }

        internal static void RestoreGenerated(List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in drawObjects)
            {
                RestoreGenerated(item);
            }
        }

        private static void ConvertToNormal(IDrawObject drawObject)
        {
            if (drawObject.ShapeParam.IsGenerated)
            {
                drawObject.ShapeParam.IsGenerated = false;
                drawObject.ShapeParam.IsConvertedToNormal = true;
            }
        }

        private static void RestoreGenerated(IDrawObject drawObject)
        {
            if (drawObject.ShapeParam.IsConvertedToNormal)
            {
                drawObject.ShapeParam.IsGenerated = true;
                drawObject.ShapeParam.IsConvertedToNormal = false;
            }
        }

        public static double GetSheetThicknessBasedOnCurrentCuttingSequence(IBevel bevel, BevelCuttingType bevelType, BevelSetting bevelSetting)
        {
            ArgumentNullException.ThrowIfNull(bevel);
            double result = bevel.TopHeight + bevel.SideHeight + bevel.BottomHeight;
            ArgumentNullException.ThrowIfNull(bevelSetting);
            if (!bevelSetting.BevelCuttingSequence.IsNullOrEmpty() && bevelSetting.BevelCuttingSequence.Count >= 3)
            {
                List<BevelCuttingType> bevelCuttingSequence = bevelSetting.BevelCuttingSequence;
                switch (bevelType)
                {
                    case BevelCuttingType.Side:
                    default:
                        if ((bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Top) || (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Top && bevelCuttingSequence[2] == BevelCuttingType.Side) || (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Side))
                        {
                            result = bevel.TopHeight + bevel.SideHeight;
                        }
                        else if (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Bottom)
                        {
                            result = bevel.TopHeight + bevel.SideHeight + bevel.BottomHeight;
                        }
                        break;
                    case BevelCuttingType.Top:
                        if ((bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Bottom) || (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Side))
                        {
                            result = bevel.TopHeight + bevel.SideHeight + bevel.BottomHeight;
                        }
                        else if ((bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Top) || (bevelCuttingSequence[0] == BevelCuttingType.Side && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Top))
                        {
                            result = bevel.TopHeight;
                        }
                        else if (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Top && bevelCuttingSequence[2] == BevelCuttingType.Side)
                        {
                            result = bevel.TopHeight + bevel.SideHeight;
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if ((bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Bottom) || (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Top) || (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Top && bevelCuttingSequence[2] == BevelCuttingType.Side) || (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Side) || (bevelCuttingSequence[0] == BevelCuttingType.Side && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Top))
                        {
                            result = bevel.TopHeight + bevel.SideHeight + bevel.BottomHeight;
                        }
                        break;
                }
                return result;
            }
            return result;
        }

        public static double GetSheetThicknessBasedOnCurrentCuttingSequence(IBevel bevel, BevelCuttingType bevelType, IReadOnlyList<BevelCuttingType> bevelCuttingTypes)
        {
            ArgumentNullException.ThrowIfNull(bevel);
            double result = bevel.TopHeight + bevel.SideHeight + bevel.BottomHeight;
            if (!bevelCuttingTypes.IsNullOrEmpty() && bevelCuttingTypes.Count >= 3)
            {
                switch (bevelType)
                {
                    case BevelCuttingType.Side:
                    default:
                        if ((bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Top) || (bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Top && bevelCuttingTypes[2] == BevelCuttingType.Side) || (bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Bottom && bevelCuttingTypes[2] == BevelCuttingType.Side))
                        {
                            result = bevel.TopHeight + bevel.SideHeight;
                        }
                        else if (bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Bottom)
                        {
                            result = bevel.TopHeight + bevel.SideHeight + bevel.BottomHeight;
                        }
                        break;
                    case BevelCuttingType.Top:
                        if ((bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Bottom) || (bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Bottom && bevelCuttingTypes[2] == BevelCuttingType.Side))
                        {
                            result = bevel.TopHeight + bevel.SideHeight + bevel.BottomHeight;
                        }
                        else if ((bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Top) || (bevelCuttingTypes[0] == BevelCuttingType.Side && bevelCuttingTypes[1] == BevelCuttingType.Bottom && bevelCuttingTypes[2] == BevelCuttingType.Top))
                        {
                            result = bevel.TopHeight;
                        }
                        else if (bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Top && bevelCuttingTypes[2] == BevelCuttingType.Side)
                        {
                            result = bevel.TopHeight + bevel.SideHeight;
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if ((bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Bottom) || (bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Top) || (bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Top && bevelCuttingTypes[2] == BevelCuttingType.Side) || (bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Bottom && bevelCuttingTypes[2] == BevelCuttingType.Side) || (bevelCuttingTypes[0] == BevelCuttingType.Side && bevelCuttingTypes[1] == BevelCuttingType.Bottom && bevelCuttingTypes[2] == BevelCuttingType.Top))
                        {
                            result = bevel.TopHeight + bevel.SideHeight + bevel.BottomHeight;
                        }
                        break;
                }
                return result;
            }
            return result;
        }

        public static void ApplyBevelForPipeMode(CAMShapeTool camShape, CamCanvas camCanvas)
        {
            if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
            {
                ArgumentNullException.ThrowIfNull(camShape);
                ArgumentNullException.ThrowIfNull(camCanvas);
                camShape.NeedToPreviewBevel = true;
                ApplyPipeBevelParameters(camShape, camCanvas);
                CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(camShape, camCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                BevelOffset.CurrentCanvas ??= camCanvas;
                _ = BevelOffset.ApplyBevelOffset(camShape, bool3: true, bool4: true);
                DisableSideCutting(camShape);
            }
        }

        private static void ApplyPipeBevelParameters(CAMShapeTool camShape, CamCanvas camCanvas)
        {
            _ = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count;
            string thicknessText = MaterialThickness.FetchThicknessByMaterialThicknessID(camCanvas.ConfigurationSettings.MaterialThicknessId);
            double sheetThickness = thicknessText.ConvertToDoubleSafe();
            foreach (IDrawObject drawingObject in camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                SetBevelParameter(drawingObject, sheetThickness);
            }
            int count = 0;
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                count += closedShapeInnerObject.CloseShapeParam.DrawingObjects.Count;
                foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    SetBevelParameter(drawingObject2, sheetThickness);
                }
            }
        }

        private static void SetBevelParameter(IDrawObject drawingObject, double sheetThickness)
        {
            if (drawingObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode != CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge)
            {
                double num = sheetThickness.ConvertToDoubleSafe();
                double topAngle = drawingObject.ShapeParam.DAngle % 360.0;
                if (topAngle != 0.0 && num != 0.0)
                {
                    BevelVGroove bevelVGroove = new()
                    {
                        TopAngle = topAngle,
                        TopHeight = num,
                        SideHeight = 0.0,
                        BottomAngle = 0.0,
                        BottomHeight = 0.0,
                        OffsetBottomBevel = false,
                        OffsetTopBevel = true,
                        AppliedOn = 0
                    };
                    BevelVGroove bevel = bevelVGroove;
                    drawingObject.ShapeParam.Bevel = bevel;
                }
                else
                {
                    drawingObject.ShapeParam.Bevel = null;
                }
            }
        }

        public static bool IsSameBevelData(IBevel? first, IBevel? second)
        {
            if (first is null || second is null)
            {
                return !HasBevelHeight(first) && !HasBevelHeight(second);
            }

            bool firstHasBevel = HasBevelHeight(first);
            bool secondHasBevel = HasBevelHeight(second);
            return firstHasBevel == secondHasBevel && (!firstHasBevel ||
                (first.SideHeight == second.SideHeight &&
                 ((first.TopAngle == second.TopAngle && first.BottomAngle == second.BottomAngle &&
                    first.BottomHeight == second.BottomHeight && first.TopHeight == second.TopHeight) ||
                  (first.BottomAngle != 0.0 && first.BottomAngle == second.BottomAngle &&
                    first.BottomHeight != 0.0 && first.BottomHeight == second.BottomHeight) ||
                  (first.TopAngle != 0.0 && first.TopAngle == second.TopAngle &&
                    first.TopHeight != 0.0 && first.TopHeight == second.TopHeight))));
        }

        private static bool HasBevelHeight(IBevel? bevel)
        {
            return bevel != null && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0);
        }

        public static bool IsValidPart(CAMShapeTool camShape, CAMShapeTool? otherCamShape, bool sameRotationOnly)
        {
            if (camShape == otherCamShape)
            {
                return false;
            }
            ArgumentNullException.ThrowIfNull(camShape);
            ArgumentNullException.ThrowIfNull(otherCamShape);
            if (camShape.FamilyId != otherCamShape.FamilyId)
            {
                return false;
            }
            if (sameRotationOnly)
            {
                double rotation = camShape.RotationAngle + camShape.RotationAngleAdjusted;
                double otherRotation = otherCamShape.RotationAngle + otherCamShape.RotationAngleAdjusted;
                bool result = rotation.EqualsInPrecision4Rounded(otherRotation);
                _ = camShape.RotationAngle % 360.0;
                _ = otherCamShape.RotationAngle % 360.0;
                return result;
            }
            return true;
        }

    }
}
