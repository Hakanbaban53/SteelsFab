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
        internal static bool bool_0 = true;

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

        public static bool HasAnyBevelCloseShape(CAMShapeTool? camshapeTool0)
        {
            return camshapeTool0 != null && (HasBevelCloseShape(camshapeTool0, BevelCuttingType.Top) || HasBevelCloseShape(camshapeTool0, BevelCuttingType.Bottom));
        }

        public static bool HasAnyBevelCloseShapeForCommonCut(CAMShapeTool camshapeTool0)
        {
            return camshapeTool0 != null && (HasBevelCloseShapeForCommonCut(camshapeTool0, BevelCuttingType.Top) || HasBevelCloseShapeForCommonCut(camshapeTool0, BevelCuttingType.Bottom));
        }

        public static bool HasBevelCloseShape(CAMShapeTool? camshapeTool0, BevelCuttingType bevelCuttingType0)
        {
            if (camshapeTool0 == null)
            {
                return false;
            }
            if (HasBevelCloseShape(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, bevelCuttingType0))
            {
                return true;
            }
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects;
            int num = 0;
            while (true)
            {
                if (num < closedShapeInnerObjects.Count)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[num];
                    if (closeShapeTool != null && HasBevelCloseShape(closeShapeTool, bevelCuttingType0))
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

        public static bool HasBevelCloseShapeForCommonCut(CAMShapeTool camshapeTool0, BevelCuttingType bevelCuttingType0)
        {
            return camshapeTool0 != null && HasBevelCloseShape(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, bevelCuttingType0);
        }

        public static bool HasBevelCloseShape(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType0)
        {
            if (closeShape == null)
            {
                return false;
            }
            switch (bevelCuttingType0)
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

        public static bool IsBevelExistOnEdgesOnly(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType0)
        {
            if (closeShape == null)
            {
                return false;
            }
            List<IDrawObject> list = [.. closeShape.CloseShapeParam.DrawingObjects];
            if (!bool_0)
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
                    switch (bevelCuttingType0)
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

        public static bool CanBevelEdgesMakeCloseShapeBasedOnParameters(CloseShapeTool closeShape, BevelCuttingType bevelCuttingType0, bool bool1 = false)
        {
            return closeShape != null && CanBevelEdgesMakeCloseShapeBasedOnParametersNew(closeShape.CloseShapeParam.DrawingObjects, bevelCuttingType0, bool1);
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

        public static bool CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType0, bool bool1 = false)
        {
            if (closeShape == null)
            {
                return false;
            }
            bool result;
            if (!(result = CanBevelEdgesMakeCloseShapeBasedOnParameters(closeShape.CloseShapeParam.DrawingObjects, bevelCuttingType0, bool1)))
            {
                CloseShapeTool? bevelCloseShape = GetBevelCloseShape(closeShape, bevelCuttingType0);
                if (bevelCloseShape == null)
                {
                    return false;
                }
                result = Smethod0(bevelCuttingType0, bevelCloseShape);
            }
            return result;
        }

        private static bool Smethod0(BevelCuttingType bevelCuttingType, CloseShapeTool closeShape)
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

        public static CloseShapeTool? GetBevelCloseShape(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType0)
        {
            return bevelCuttingType0 != BevelCuttingType.Side && closeShape != null
                ? bevelCuttingType0 switch
                {
                    BevelCuttingType.Top => closeShape.TopBevelCloseShape,
                    BevelCuttingType.Bottom => closeShape.BottomBevelCloseShape,
                    BevelCuttingType.Side => null,
                    _ => null,
                }
                : null;
        }

        public static void UpdateOffsetBevelProperty(CloseShapeTool? closeShape, BevelCuttingType bevelCuttingType0, bool bool1)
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
                    switch (bevelCuttingType0)
                    {
                        case BevelCuttingType.Top:
                            item.ShapeParam.Bevel.OffsetTopBevel = bool1;
                            break;
                        case BevelCuttingType.Bottom:
                            item.ShapeParam.Bevel.OffsetBottomBevel = bool1;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                }
            }
        }

        public static List<IDrawObject> GetDistinctBevelDrawingObjects(IReadOnlyList<IDrawObject> drawObjects, BevelCuttingType bevelCuttingType0)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return bevelCuttingType0 switch
            {
                BevelCuttingType.Top => Smethod3(drawObjects),
                BevelCuttingType.Bottom => Smethod4(drawObjects),
                BevelCuttingType.Side => throw new ArgumentOutOfRangeException(nameof(bevelCuttingType0)),
                _ => throw new ArgumentOutOfRangeException(nameof(bevelCuttingType0)),
            };
        }

        private static List<IDrawObject> Smethod3(IReadOnlyList<IDrawObject> drawObjects)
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

        private static List<IDrawObject> Smethod4(IReadOnlyList<IDrawObject> drawObjects)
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

        public static void AssignBevelOnRemainingObjects(CAMShapeTool camshapeTool0, int int1)
        {
            if (camshapeTool0 == null || int1 != 2)
            {
                return;
            }
            Smethod5(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer);
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                Smethod5(closedShapeInnerObject);
            }
        }

        private static void Smethod5(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return;
            }
            IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null);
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

        internal static CloseShapeTool? Smethod_6(BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint)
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

        internal static List<IDrawObject>? Smethod7(BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint)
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

        internal static void Smethod8(CloseShapeTool cuttingContour, CloseShapeTool closeShapeTool_1)
        {
            if (closeShapeTool_1.TopBevelCloseShape == null && closeShapeTool_1.BottomBevelCloseShape == null)
            {
                return;
            }
            if (closeShapeTool_1.TopBevelCloseShape != null)
            {
                CloseShapeTool? closeShapeTool = Smethod9(cuttingContour, closeShapeTool_1.TopBevelCloseShape);
                if (closeShapeTool != null)
                {
                    cuttingContour.SetTopBevelCloseShape(closeShapeTool);
                }
            }
            if (closeShapeTool_1.BottomBevelCloseShape != null)
            {
                CloseShapeTool? closeShape = Smethod9(cuttingContour, closeShapeTool_1.BottomBevelCloseShape);
                if (closeShape != null)
                {
                    cuttingContour.SetBottomBevelCloseShape(closeShape);
                }
            }
        }

        private static CloseShapeTool? Smethod9(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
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

        internal static double Smethod10(IDrawObject drawObject, BevelCuttingType bevelCuttingType)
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

        internal static double Smethod11(IDrawObject drawObject)
        {
            return drawObject.ShapeParam.Bevel is not { } bevel || !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject)
                ? 0.0
                : bevel.TopHeight == 0.0 ? bevel.BottomOffsetValue
                : bevel.BottomHeight == 0.0 ? bevel.TopOffsetValue : 0.0;
        }

        internal static bool Smethod12(BevelCuttingType bevelCuttingType, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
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

        public static void AdjustCamShapeInsideSheet(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0)
        {
            if (wpfcamCanvas0 == null || camshapeTool0 == null)
            {
                return;
            }
            CloseShapeTool closedShapeOuterLayer = camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer();
            if (closedShapeOuterLayer.BottomBevelCloseShape == null)
            {
                return;
            }
            CloseShapeTool bottomBevelCloseShape = closedShapeOuterLayer.BottomBevelCloseShape;
            RectangleLight rectangleLight = CanvasCommandHelper.SetSheetRectange(wpfcamCanvas0);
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
            camshapeTool0.UpdateMeasurementsAndLocation();
            camshapeTool0.Move(move);
            camshapeTool0.UpdateMeasurementsAndLocation();
            ToolPath toolPath = wpfcamCanvas0.ToolPath;
            if (toolPath.Count <= 1)
            {
                return;
            }
            IReadOnlyList<LeadPoint>? leadPoints = toolPath.GetLeadPoints(camshapeTool0);
            if (leadPoints != null)
            {
                foreach (LeadPoint leadPoint in leadPoints)
                {
                    _ = leadPoint.Move(move);
                }
                toolPath.UpdateToolPathDrawing();
            }
        }

        public static void DisableSideCutting(CAMShapeTool? camshapeTool0)
        {
            if (camshapeTool0 != null)
            {
                DisableSideCutting(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer);
                camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.ForEach(DisableSideCutting);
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

        public static void EnableSideCutting(CAMShapeTool? camshapeTool0)
        {
            if (camshapeTool0 != null)
            {
                EnableSideCutting(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer);
                camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.ForEach(EnableSideCutting);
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
            CommonEnums.EOperationMode eOperationMode_ = CommonEnums.EOperationMode.Cutting;
            IBevel bevel = drawObject.ShapeParam.Bevel;
            if (bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomHeight > 0.0)
            {
                DisableSideCutting(drawObject, isOuterShape);
            }
            else if (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0))
            {
                if (!drawObject.OperationMode.Mode.Equals(CommonEnums.EOperationMode.Loop))
                {
                    drawObject.OperationMode = new OperationInfo(eOperationMode_);
                }
            }
            else if (!drawObject.OperationMode.Mode.Equals(CommonEnums.EOperationMode.Loop))
            {
                drawObject.OperationMode = new OperationInfo(eOperationMode_);
            }
        }

        internal static List<CloseShapeTool> Smethod14(List<IDrawObject> drawingObjects)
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

        internal static List<IDrawObject>? Smethod15(CAMShapeTool? camShape)
        {
            if (camShape == null)
            {
                return null;
            }
            List<IDrawObject> list = [];
            CAMShapeParameter cAMShapeParam = camShape.CAMShapeParam;
            List<IDrawObject>? drawObjects = Smethod16(BevelCuttingType.Top, cAMShapeParam.ClosedShapeOuterLayer);
            if (drawObjects != null)
            {
                list.AddRange(drawObjects);
            }
            List<IDrawObject>? otherDrawObjects = Smethod16(BevelCuttingType.Bottom, cAMShapeParam.ClosedShapeOuterLayer);
            if (otherDrawObjects != null)
            {
                list.AddRange(otherDrawObjects);
            }
            for (int i = 0; i < cAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool_ = cAMShapeParam.ClosedShapeInnerObjects[i];
                List<IDrawObject>? thirdDrawObjects = Smethod16(BevelCuttingType.Top, closeShapeTool_);
                if (thirdDrawObjects != null)
                {
                    list.AddRange(thirdDrawObjects);
                }
                List<IDrawObject>? fourthDrawObjects = Smethod16(BevelCuttingType.Bottom, closeShapeTool_);
                if (fourthDrawObjects != null)
                {
                    list.AddRange(fourthDrawObjects);
                }
            }
            return list;
        }

        internal static List<IDrawObject>? Smethod16(BevelCuttingType bevelCuttingType, CloseShapeTool? closeShape)
        {
            return GetBevelCloseShape(closeShape, bevelCuttingType)?.CloseShapeParam.DrawingObjects.ToList();
        }

        internal static List<IDrawObject> Smethod17(BevelCuttingType bevelCuttingType, double double_0, double double_1, IEnumerable<IDrawObject> secondDrawObjects)
        {
            List<IDrawObject> result = [];
            if (secondDrawObjects.IsNullOrEmpty())
            {
                return result;
            }
            IEnumerable<IDrawObject> drawObjects = secondDrawObjects.Where(drawObject => drawObject.ShapeParam.HasBevel());
            if (drawObjects.IsNullOrEmpty())
            {
                return result;
            }
            switch (bevelCuttingType)
            {
                case BevelCuttingType.Top:
                    result = Smethod18(double_0, double_1, drawObjects);
                    break;
                case BevelCuttingType.Bottom:
                    result = Smethod19(double_0, double_1, drawObjects);
                    break;
                case BevelCuttingType.Side:
                default:
                    break;
            }
            return result;
        }

        private static List<IDrawObject> Smethod18(double double_0, double double_1, IEnumerable<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawObjects)
            {
                if (item.ShapeParam.Bevel is { } bevel && bevel.TopAngle == double_0 && bevel.TopHeight == double_1)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private static List<IDrawObject> Smethod19(double double_0, double double_1, IEnumerable<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in drawObjects)
            {
                if (item.ShapeParam.Bevel is { } bevel && bevel.BottomAngle == double_0 && bevel.BottomHeight == double_1)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        internal static void Smethod20(CloseShapeTool? closeShape)
        {
            if (closeShape != null)
            {
                Smethod22(closeShape.CloseShapeParam.DrawingObjects);
            }
        }

        internal static void Smethod21(CloseShapeTool? closeShape)
        {
            if (closeShape != null)
            {
                Smethod23(closeShape.CloseShapeParam.DrawingObjects);
            }
        }

        internal static void Smethod22(List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in drawObjects)
            {
                Smethod24(item);
            }
        }

        internal static void Smethod23(List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in drawObjects)
            {
                Smethod25(item);
            }
        }

        private static void Smethod24(IDrawObject drawObject)
        {
            if (drawObject.ShapeParam.IsGenerated)
            {
                drawObject.ShapeParam.IsGenerated = false;
                drawObject.ShapeParam.IsConvertedToNormal = true;
            }
        }

        private static void Smethod25(IDrawObject drawObject)
        {
            if (drawObject.ShapeParam.IsConvertedToNormal)
            {
                drawObject.ShapeParam.IsGenerated = true;
                drawObject.ShapeParam.IsConvertedToNormal = false;
            }
        }

        public static double GetSheetThicknessBasedOnCurrentCuttingSequence(IBevel ibevel0, BevelCuttingType bevelCuttingType0, BevelSetting bevelSetting0)
        {
            ArgumentNullException.ThrowIfNull(ibevel0);
            double result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
            ArgumentNullException.ThrowIfNull(bevelSetting0);
            if (!bevelSetting0.BevelCuttingSequence.IsNullOrEmpty() && bevelSetting0.BevelCuttingSequence.Count >= 3)
            {
                List<BevelCuttingType> bevelCuttingSequence = bevelSetting0.BevelCuttingSequence;
                switch (bevelCuttingType0)
                {
                    case BevelCuttingType.Side:
                    default:
                        if ((bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Top) || (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Top && bevelCuttingSequence[2] == BevelCuttingType.Side) || (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Side))
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight;
                        }
                        else if (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Bottom)
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
                        }
                        break;
                    case BevelCuttingType.Top:
                        if ((bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Bottom) || (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Side))
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
                        }
                        else if ((bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Top) || (bevelCuttingSequence[0] == BevelCuttingType.Side && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Top))
                        {
                            result = ibevel0.TopHeight;
                        }
                        else if (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Top && bevelCuttingSequence[2] == BevelCuttingType.Side)
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight;
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if ((bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Bottom) || (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Top) || (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Top && bevelCuttingSequence[2] == BevelCuttingType.Side) || (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Side) || (bevelCuttingSequence[0] == BevelCuttingType.Side && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Top))
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
                        }
                        break;
                }
                return result;
            }
            return result;
        }

        public static double GetSheetThicknessBasedOnCurrentCuttingSequence(IBevel ibevel0, BevelCuttingType bevelCuttingType0, IReadOnlyList<BevelCuttingType> bevelCuttingTypes)
        {
            ArgumentNullException.ThrowIfNull(ibevel0);
            double result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
            if (!bevelCuttingTypes.IsNullOrEmpty() && bevelCuttingTypes.Count >= 3)
            {
                switch (bevelCuttingType0)
                {
                    case BevelCuttingType.Side:
                    default:
                        if ((bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Top) || (bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Top && bevelCuttingTypes[2] == BevelCuttingType.Side) || (bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Bottom && bevelCuttingTypes[2] == BevelCuttingType.Side))
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight;
                        }
                        else if (bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Bottom)
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
                        }
                        break;
                    case BevelCuttingType.Top:
                        if ((bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Bottom) || (bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Bottom && bevelCuttingTypes[2] == BevelCuttingType.Side))
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
                        }
                        else if ((bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Top) || (bevelCuttingTypes[0] == BevelCuttingType.Side && bevelCuttingTypes[1] == BevelCuttingType.Bottom && bevelCuttingTypes[2] == BevelCuttingType.Top))
                        {
                            result = ibevel0.TopHeight;
                        }
                        else if (bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Top && bevelCuttingTypes[2] == BevelCuttingType.Side)
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight;
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if ((bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Bottom) || (bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Side && bevelCuttingTypes[2] == BevelCuttingType.Top) || (bevelCuttingTypes[0] == BevelCuttingType.Bottom && bevelCuttingTypes[1] == BevelCuttingType.Top && bevelCuttingTypes[2] == BevelCuttingType.Side) || (bevelCuttingTypes[0] == BevelCuttingType.Top && bevelCuttingTypes[1] == BevelCuttingType.Bottom && bevelCuttingTypes[2] == BevelCuttingType.Side) || (bevelCuttingTypes[0] == BevelCuttingType.Side && bevelCuttingTypes[1] == BevelCuttingType.Bottom && bevelCuttingTypes[2] == BevelCuttingType.Top))
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
                        }
                        break;
                }
                return result;
            }
            return result;
        }

        public static void ApplyBevelForPipeMode(CAMShapeTool camshapeTool0, CamCanvas wpfcamCanvas0)
        {
            if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
            {
                ArgumentNullException.ThrowIfNull(camshapeTool0);
                ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
                camshapeTool0.NeedToPreviewBevel = true;
                Smethod27(camshapeTool0, wpfcamCanvas0);
                CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(camshapeTool0, wpfcamCanvas0.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                BevelOffset.CurrentCanvas ??= wpfcamCanvas0;
                _ = BevelOffset.ApplyBevelOffset(camshapeTool0, bool3: true, bool4: true);
                DisableSideCutting(camshapeTool0);
            }
        }

        private static void Smethod27(CAMShapeTool camShape, CamCanvas camCanvas)
        {
            _ = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count;
            string string_ = MaterialThickness.FetchThicknessByMaterialThicknessID(camCanvas.ConfigurationSettings.MaterialThicknessId);
            double sheetThickness = string_.ConvertToDoubleSafe();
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

        public static bool IsSameBevelData(IBevel? ibevel0, IBevel? ibevel1)
        {
            if (ibevel0 is null || ibevel1 is null)
            {
                return !Smethod28(ibevel0) && !Smethod28(ibevel1);
            }

            bool firstHasBevel = Smethod28(ibevel0);
            bool secondHasBevel = Smethod28(ibevel1);
            return firstHasBevel == secondHasBevel && (!firstHasBevel ||
                (ibevel0.SideHeight == ibevel1.SideHeight &&
                 ((ibevel0.TopAngle == ibevel1.TopAngle && ibevel0.BottomAngle == ibevel1.BottomAngle &&
                    ibevel0.BottomHeight == ibevel1.BottomHeight && ibevel0.TopHeight == ibevel1.TopHeight) ||
                  (ibevel0.BottomAngle != 0.0 && ibevel0.BottomAngle == ibevel1.BottomAngle &&
                    ibevel0.BottomHeight != 0.0 && ibevel0.BottomHeight == ibevel1.BottomHeight) ||
                  (ibevel0.TopAngle != 0.0 && ibevel0.TopAngle == ibevel1.TopAngle &&
                    ibevel0.TopHeight != 0.0 && ibevel0.TopHeight == ibevel1.TopHeight))));
        }

        private static bool Smethod28(IBevel? bevel)
        {
            return bevel != null && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0);
        }

        public static bool IsValidPart(CAMShapeTool camshapeTool0, CAMShapeTool? camshapeTool1, bool sameRotationOnly)
        {
            if (camshapeTool0 == camshapeTool1)
            {
                return false;
            }
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            if (camshapeTool0.FamilyId != camshapeTool1.FamilyId)
            {
                return false;
            }
            if (sameRotationOnly)
            {
                double rotation = camshapeTool0.RotationAngle + camshapeTool0.RotationAngleAdjusted;
                double otherRotation = camshapeTool1.RotationAngle + camshapeTool1.RotationAngleAdjusted;
                bool result = rotation.EqualsInPrecision4Rounded(otherRotation);
                _ = camshapeTool0.RotationAngle % 360.0;
                _ = camshapeTool1.RotationAngle % 360.0;
                return result;
            }
            return true;
        }

    }
}
