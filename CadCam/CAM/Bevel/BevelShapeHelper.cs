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

        public static bool HasBevelParameters(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null)
            {
                return false;
            }
            IDrawObject? drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects.FirstOrDefault(x => !x.ShapeParam.IsGeneratedObject() && x.ShapeParam.HasBevel());
            return drawObject != null;
        }

        public static bool HasAnyBevelCloseShape(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null)
            {
                return false;
            }
            bool flag = HasBevelCloseShape(closeShapeTool0, BevelCuttingType.Top);
            bool flag2 = HasBevelCloseShape(closeShapeTool0, BevelCuttingType.Bottom);
            return flag || flag2;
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

        public static bool HasBevelCloseShape(CloseShapeTool? closeShapeTool0, BevelCuttingType bevelCuttingType0)
        {
            if (closeShapeTool0 == null)
            {
                return false;
            }
            switch (bevelCuttingType0)
            {
                case BevelCuttingType.Side:
                default:
                    return false;
                case BevelCuttingType.Top:
                    if (closeShapeTool0.TopBevelCloseShape == null)
                    {
                        return false;
                    }
                    return true;
                case BevelCuttingType.Bottom:
                    if (closeShapeTool0.BottomBevelCloseShape == null)
                    {
                        return false;
                    }
                    return true;
            }
        }

        public static bool IsBevelAppliedOnEdges(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null)
            {
                return false;
            }
            if (closeShapeTool0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle)
            {
                IDrawObject drawObject = closeShapeTool0.CloseShapeParam.DrawingObjects[0];
                if (drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.AppliedOn == 0)
                {
                    return false;
                }
            }
            foreach (IDrawObject drawingObject in closeShapeTool0.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.Bevel != null && drawingObject.ShapeParam.Bevel.AppliedOn == 0)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsBevelExistOnEdgesOnly(CloseShapeTool? closeShapeTool0, BevelCuttingType bevelCuttingType0)
        {
            if (closeShapeTool0 == null)
            {
                return false;
            }
            List<IDrawObject> list = [.. closeShapeTool0.CloseShapeParam.DrawingObjects];
            if (!bool_0)
            {
                list = [.. closeShapeTool0.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => !idrawObject_0.ShapeParam.IsGeneratedObject())];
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

        public static bool CanBevelEdgesMakeCloseShapeBasedOnParameters(CloseShapeTool closeShapeTool0, BevelCuttingType bevelCuttingType0, bool bool1 = false)
        {
            return closeShapeTool0 != null && CanBevelEdgesMakeCloseShapeBasedOnParametersNew(closeShapeTool0.CloseShapeParam.DrawingObjects, bevelCuttingType0, bool1);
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
                double num2 = 0.0;
                switch (bevelType)
                {
                    case BevelCuttingType.Top:
                        num = bevel.TopAngle;
                        num2 = bevel.TopHeight;
                        break;
                    case BevelCuttingType.Bottom:
                        num = bevel.BottomAngle;
                        num2 = bevel.BottomHeight;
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
                            if (num != drawingObject.ShapeParam.Bevel.TopAngle || num2 != drawingObject.ShapeParam.Bevel.TopHeight)
                            {
                                return false;
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (num != drawingObject.ShapeParam.Bevel.BottomAngle || num2 != drawingObject.ShapeParam.Bevel.BottomHeight)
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
                            double num2 = 0.0;
                            switch (bevelType)
                            {
                                case BevelCuttingType.Top:
                                    num2 = drawingObject.ShapeParam.Bevel.TopHeight;
                                    break;
                                case BevelCuttingType.Bottom:
                                    num2 = drawingObject.ShapeParam.Bevel.BottomHeight;
                                    break;
                                case BevelCuttingType.Side:
                                default:
                                    break;
                            }
                            if (!(num > 0.0) || num2 != 0.0)
                            {
                                if (num == 0.0 && !(num2 <= 0.0))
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

        public static bool CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(CloseShapeTool? closeShapeTool0, BevelCuttingType bevelCuttingType0, bool bool1 = false)
        {
            if (closeShapeTool0 == null)
            {
                return false;
            }
            bool result;
            if (!(result = CanBevelEdgesMakeCloseShapeBasedOnParameters(closeShapeTool0.CloseShapeParam.DrawingObjects, bevelCuttingType0, bool1)))
            {
                CloseShapeTool? bevelCloseShape = GetBevelCloseShape(closeShapeTool0, bevelCuttingType0);
                if (bevelCloseShape == null)
                {
                    return false;
                }
                result = Smethod0(bevelCuttingType0, bevelCloseShape);
            }
            return result;
        }

        private static bool Smethod0(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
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
                    switch (bevelCuttingType_0)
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
                    double num2 = 0.0;
                    double num3 = 0.0;
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            num2 = nextBevel.BottomHeight;
                            num3 = nextBevel.TopHeight;
                            break;
                        case BevelCuttingType.Bottom:
                            num2 = nextBevel.TopHeight;
                            num3 = nextBevel.BottomHeight;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    double sideHeight2 = nextBevel.SideHeight;
                    if (sideHeight != 0.0 || !(sideHeight2 > 0.0) || num != 0.0)
                    {
                        if (!(sideHeight > 0.0) || sideHeight2 != 0.0 || num2 != 0.0)
                        {
                            if (sideHeight == 0.0 && sideHeight2 == 0.0 && num3 == 0.0 && (num != 0.0 || num2 != 0.0))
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

        public static CloseShapeTool? GetBevelCloseShape(CloseShapeTool? closeShapeTool0, BevelCuttingType bevelCuttingType0)
        {
            return bevelCuttingType0 != BevelCuttingType.Side && closeShapeTool0 != null
                ? bevelCuttingType0 switch
                {
                    BevelCuttingType.Top => closeShapeTool0.TopBevelCloseShape,
                    BevelCuttingType.Bottom => closeShapeTool0.BottomBevelCloseShape,
                    BevelCuttingType.Side => null,
                    _ => null,
                }
                : null;
        }

        public static void UpdateOffsetBevelProperty(CloseShapeTool? closeShapeTool0, BevelCuttingType bevelCuttingType0, bool bool1)
        {
            if (closeShapeTool0 == null)
            {
                return;
            }
            List<IDrawObject> drawingObjects = closeShapeTool0.CloseShapeParam.DrawingObjects;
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

        public static List<IDrawObject> GetDistinctBevelDrawingObjects(IReadOnlyList<IDrawObject> list0, BevelCuttingType bevelCuttingType0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            return bevelCuttingType0 switch
            {
                BevelCuttingType.Top => Smethod3(list0),
                BevelCuttingType.Bottom => Smethod4(list0),
                BevelCuttingType.Side => throw new ArgumentOutOfRangeException(nameof(bevelCuttingType0)),
                _ => throw new ArgumentOutOfRangeException(nameof(bevelCuttingType0)),
            };
        }

        private static List<IDrawObject> Smethod3(IReadOnlyList<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            List<string> list2 = [];
            foreach (IDrawObject item in list_0)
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
                foreach (IDrawObject item2 in topBevelAttachedObjects)
                {
                    if (item2 != null && !list2.Contains(item2.Id))
                    {
                        list.Add(item2);
                        list2.Add(item2.Id);
                    }
                }
            }
            return list;
        }

        private static List<IDrawObject> Smethod4(IReadOnlyList<IDrawObject> list_0)
        {
            List<IDrawObject> list = [];
            List<string> list2 = [];
            foreach (IDrawObject item in list_0)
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
                foreach (IDrawObject item2 in bottomBevelAttachedObjects)
                {
                    if (item2 != null && !list2.Contains(item2.Id))
                    {
                        list.Add(item2);
                        list2.Add(item2.Id);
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

        private static void Smethod5(CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            IDrawObject? drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null);
            if (drawObject == null)
            {
                return;
            }
            IBevel? bevel = drawObject.ShapeParam.Bevel;
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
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

        internal static CloseShapeTool? Smethod_6(BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint_0)
        {
            if (bevelCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (bevelCloseShapeLeadPoint_0.BevelLeadPoints != null && bevelCloseShapeLeadPoint_0.BevelLeadPoints.Count != 0)
            {
                List<IDrawObject> list_0 = [];
                bevelCloseShapeLeadPoint_0.BevelLeadPoints.ForEach(bevelLeadPoint_0 =>
                {
                    list_0.AddRange(bevelLeadPoint_0.DrawObjects.CloneWithSameId());
                });
                CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
                if (closeShapeTool is null)
                {
                    return null;
                }
                closeShapeTool.IsOuterShape = ((CloseShapeTool?)bevelCloseShapeLeadPoint_0.OriginalDrawObject ?? throw new UnreachableException("OriginalDrawObject has no value.")).IsOuterShape;
                return closeShapeTool;
            }
            return null;
        }

        internal static List<IDrawObject>? Smethod7(BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint_0)
        {
            if (bevelCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (bevelCloseShapeLeadPoint_0.BevelLeadPoints != null && bevelCloseShapeLeadPoint_0.BevelLeadPoints.Count != 0)
            {
                List<IDrawObject> list = [];
                {
                    foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint_0.BevelLeadPoints)
                    {
                        list.AddRange(bevelLeadPoint.DrawObjects);
                    }
                    return list;
                }
            }
            return null;
        }

        internal static void Smethod8(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            if (closeShapeTool_1.TopBevelCloseShape == null && closeShapeTool_1.BottomBevelCloseShape == null)
            {
                return;
            }
            if (closeShapeTool_1.TopBevelCloseShape != null)
            {
                CloseShapeTool? closeShapeTool = Smethod9(closeShapeTool_0, closeShapeTool_1.TopBevelCloseShape);
                if (closeShapeTool != null)
                {
                    closeShapeTool_0.SetTopBevelCloseShape(closeShapeTool);
                }
            }
            if (closeShapeTool_1.BottomBevelCloseShape != null)
            {
                CloseShapeTool? closeShapeTool2 = Smethod9(closeShapeTool_0, closeShapeTool_1.BottomBevelCloseShape);
                if (closeShapeTool2 != null)
                {
                    closeShapeTool_0.SetBottomBevelCloseShape(closeShapeTool2);
                }
            }
        }

        private static CloseShapeTool? Smethod9(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            if (closeShapeTool_0 != null && closeShapeTool_1 != null)
            {
                List<IDrawObject> source = closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId();
                List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                CloseShapeTool? result = null;
                List<IDrawObject> list = [];
                using (List<IDrawObject>.Enumerator enumerator = drawingObjects.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<IDrawObject, bool>? func = null;
                        IDrawObject idrawObject_0 = enumerator.Current;
                        func = drawObject2 => drawObject2.FamilyId == idrawObject_0.FamilyId;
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

        internal static double Smethod10(IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0)
        {
            if (idrawObject_0.ShapeParam.Bevel == null)
            {
                return 0.0;
            }
            IBevel bevel = idrawObject_0.ShapeParam.Bevel;
            switch (bevelCuttingType_0)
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

        internal static double Smethod11(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ShapeParam.Bevel is not { } bevel || !LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_0)
                ? 0.0
                : bevel.TopHeight == 0.0 ? bevel.BottomOffsetValue
                : bevel.BottomHeight == 0.0 ? bevel.TopOffsetValue : 0.0;
        }

        internal static bool Smethod12(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0 != null && idrawObject_1 != null)
            {
                if (idrawObject_0.ShapeParam.HasBevel(bevelCuttingType_0) && idrawObject_1.ShapeParam.HasBevel(bevelCuttingType_0))
                {
                    double num = 0.0;
                    double num2 = 0.0;
                    double num3 = 0.0;
                    double num4 = 0.0;
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            num = idrawObject_0.ShapeParam.Bevel.TopAngle;
                            num2 = idrawObject_0.ShapeParam.Bevel.TopHeight;
                            num3 = idrawObject_1.ShapeParam.Bevel.TopAngle;
                            num4 = idrawObject_1.ShapeParam.Bevel.TopHeight;
                            break;
                        case BevelCuttingType.Bottom:
                            num = idrawObject_0.ShapeParam.Bevel.BottomAngle;
                            num2 = idrawObject_0.ShapeParam.Bevel.BottomHeight;
                            num3 = idrawObject_1.ShapeParam.Bevel.BottomAngle;
                            num4 = idrawObject_1.ShapeParam.Bevel.BottomHeight;
                            break;
                        case BevelCuttingType.Side:
                        default:
                            break;
                    }
                    bool flag = num == num3;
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
                List<IDrawObject> list2 = [];
                LeadPoint leadPoint = bottomBevelCloseShape.LeadPoint;
                if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        list2.Add(bevelLeadPoint.LeadInObject ?? throw new UnreachableException("LeadInObject has no value."));
                        list2.Add(bevelLeadPoint.LeadOutObject ?? throw new UnreachableException("LeadOutObject has no value."));
                    }
                }
                else if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                {
                    foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                    {
                        if (lastCutEdgeLeadPoint.Type == BevelCuttingType.Bottom)
                        {
                            list2.Add(lastCutEdgeLeadPoint.LeadInObject ?? throw new UnreachableException("LeadInObject has no value."));
                            list2.Add(lastCutEdgeLeadPoint.LeadOutObject ?? throw new UnreachableException("LeadOutObject has no value."));
                        }
                    }
                }
                if (list2.Count > 0)
                {
                    RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list2);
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

        public static void DisableSideCutting(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null)
            {
                return;
            }
            if (!HasAnyBevelCloseShape(closeShapeTool0))
            {
                EnableSideCutting(closeShapeTool0);
                return;
            }
            bool bool_0 = closeShapeTool0.IsOuterShape;
            closeShapeTool0.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                DisableSideCutting(idrawObject_0, bool_0);
            });
        }

        public static void DisableSideCutting(IDrawObject idrawObject0, bool bool1)
        {
            if (idrawObject0 == null || !idrawObject0.ShapeParam.HasBevel())
            {
                return;
            }
            CommonEnums.EOperationMode eOperationMode = CommonEnums.EOperationMode.MicroJoint;
            IBevel bevel = idrawObject0.ShapeParam.Bevel;
            if (bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomHeight > 0.0)
            {
                idrawObject0.OperationMode = new OperationInfo(eOperationMode);
            }
            else if (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0))
            {
                if (!idrawObject0.OperationMode.Mode.Equals(CommonEnums.EOperationMode.Loop))
                {
                    idrawObject0.OperationMode.Mode = eOperationMode;
                    idrawObject0.OperationMode = new OperationInfo(eOperationMode);
                }
            }
            else if (idrawObject0.OperationMode.Mode == eOperationMode)
            {
                EnableSideCutting(idrawObject0, bool1);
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

        public static void EnableSideCutting(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 != null)
            {
                bool bool_0 = closeShapeTool0.IsOuterShape;
                closeShapeTool0.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
                {
                    EnableSideCutting(idrawObject_0, bool_0);
                });
            }
        }

        public static void EnableSideCutting(IDrawObject idrawObject0, bool bool1)
        {
            if (idrawObject0 == null || !idrawObject0.ShapeParam.HasBevel())
            {
                return;
            }
            CommonEnums.EOperationMode eOperationMode_ = CommonEnums.EOperationMode.Cutting;
            IBevel bevel = idrawObject0.ShapeParam.Bevel;
            if (bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomHeight > 0.0)
            {
                DisableSideCutting(idrawObject0, bool1);
            }
            else if (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0))
            {
                if (!idrawObject0.OperationMode.Mode.Equals(CommonEnums.EOperationMode.Loop))
                {
                    idrawObject0.OperationMode = new OperationInfo(eOperationMode_);
                }
            }
            else if (!idrawObject0.OperationMode.Mode.Equals(CommonEnums.EOperationMode.Loop))
            {
                idrawObject0.OperationMode = new OperationInfo(eOperationMode_);
            }
        }

        internal static List<CloseShapeTool> Smethod14(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                if (list_0.Count == 1)
                {
                    CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes([.. list_0])
                        ?? throw new InvalidOperationException("A non-empty shape list must produce a close shape.");
                    List<CloseShapeTool> list = [item];
                    return list;
                }
                List<CloseShapeTool> list2 = [];
                List<List<IDrawObject>> list3 = [];
                List<IDrawObject> list4 = [];
                for (int i = 0; i < list_0.Count - 1; i++)
                {
                    IDrawObject idrawObject_0 = list_0[i];
                    if (!list4.Exists(drawObject3 => drawObject3 == idrawObject_0))
                    {
                        list4.Add(idrawObject_0);
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
                    IDrawObject idrawObject_1 = list_0[nextIndex];
                    if (!ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1, CommonConstants.MeetTolerance))
                    {
                        list3.Add([.. list4]);
                        list4.Clear();
                        if (!list4.Exists(drawObject3 => drawObject3 == idrawObject_1))
                        {
                            list4.Add(idrawObject_1);
                        }
                    }
                    else if (!list4.Exists(drawObject3 => drawObject3 == idrawObject_1))
                    {
                        list4.Add(idrawObject_1);
                    }
                    if (nextIndex == list_0.Count - 1)
                    {
                        list3.Add([.. list4]);
                    }
                }
                int num = list3.Count - 1;
                for (int num2 = 0; num2 < list3.Count; num2++)
                {
                    int nextIndex2 = ShapeHelper.GetNextIndex(num, list3.Count);
                    if (num != nextIndex2)
                    {
                        List<IDrawObject> list5 = list3[num];
                        List<IDrawObject> list6 = list3[nextIndex2];
                        IDrawObject? drawObject = list5.LastOrDefault();
                        IDrawObject? drawObject2 = list6.FirstOrDefault();
                        if (drawObject != null && drawObject2 != null && ShapeHelper.IsObjectsConnected(drawObject, drawObject2, CommonConstants.MeetTolerance))
                        {
                            list5.AddRange(list6);
                            _ = list3.Remove(list6);
                            num2 = -1;
                            num = list3.Count - 1;
                        }
                        else
                        {
                            num = nextIndex2;
                        }
                    }
                }
                {
                    foreach (List<IDrawObject> item3 in list3)
                    {
                        CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes([.. item3])
                            ?? throw new InvalidOperationException("A connected shape group must not be empty.");
                        list2.Add(item2);
                    }
                    return list2;
                }
            }
            return [];
        }

        internal static List<IDrawObject>? Smethod15(CAMShapeTool? camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return null;
            }
            List<IDrawObject> list = [];
            CAMShapeParameter cAMShapeParam = camshapeTool_0.CAMShapeParam;
            List<IDrawObject>? list2 = Smethod16(BevelCuttingType.Top, cAMShapeParam.ClosedShapeOuterLayer);
            if (list2 != null)
            {
                list.AddRange(list2);
            }
            List<IDrawObject>? list3 = Smethod16(BevelCuttingType.Bottom, cAMShapeParam.ClosedShapeOuterLayer);
            if (list3 != null)
            {
                list.AddRange(list3);
            }
            for (int i = 0; i < cAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool_ = cAMShapeParam.ClosedShapeInnerObjects[i];
                List<IDrawObject>? list4 = Smethod16(BevelCuttingType.Top, closeShapeTool_);
                if (list4 != null)
                {
                    list.AddRange(list4);
                }
                List<IDrawObject>? list5 = Smethod16(BevelCuttingType.Bottom, closeShapeTool_);
                if (list5 != null)
                {
                    list.AddRange(list5);
                }
            }
            return list;
        }

        internal static List<IDrawObject>? Smethod16(BevelCuttingType bevelCuttingType_0, CloseShapeTool? closeShapeTool_0)
        {
            return GetBevelCloseShape(closeShapeTool_0, bevelCuttingType_0)?.CloseShapeParam.DrawingObjects.ToList();
        }

        internal static List<IDrawObject> Smethod17(BevelCuttingType bevelCuttingType_0, double double_0, double double_1, IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> result = [];
            if (ienumerable_0.IsNullOrEmpty())
            {
                return result;
            }
            IEnumerable<IDrawObject> ienumerable_1 = ienumerable_0.Where(idrawObject_0 => idrawObject_0.ShapeParam.HasBevel());
            if (ienumerable_1.IsNullOrEmpty())
            {
                return result;
            }
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    result = Smethod18(double_0, double_1, ienumerable_1);
                    break;
                case BevelCuttingType.Bottom:
                    result = Smethod19(double_0, double_1, ienumerable_1);
                    break;
                case BevelCuttingType.Side:
                default:
                    break;
            }
            return result;
        }

        private static List<IDrawObject> Smethod18(double double_0, double double_1, IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in ienumerable_0)
            {
                if (item.ShapeParam.Bevel is { } bevel && bevel.TopAngle == double_0 && bevel.TopHeight == double_1)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private static List<IDrawObject> Smethod19(double double_0, double double_1, IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject item in ienumerable_0)
            {
                if (item.ShapeParam.Bevel is { } bevel && bevel.BottomAngle == double_0 && bevel.BottomHeight == double_1)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        internal static void Smethod20(CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 != null)
            {
                Smethod22(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            }
        }

        internal static void Smethod21(CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 != null)
            {
                Smethod23(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            }
        }

        internal static void Smethod22(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in list_0)
            {
                Smethod24(item);
            }
        }

        internal static void Smethod23(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in list_0)
            {
                Smethod25(item);
            }
        }

        private static void Smethod24(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ShapeParam.IsGenerated)
            {
                idrawObject_0.ShapeParam.IsGenerated = false;
                idrawObject_0.ShapeParam.IsConvertedToNormal = true;
            }
        }

        private static void Smethod25(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ShapeParam.IsConvertedToNormal)
            {
                idrawObject_0.ShapeParam.IsGenerated = true;
                idrawObject_0.ShapeParam.IsConvertedToNormal = false;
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

        public static double GetSheetThicknessBasedOnCurrentCuttingSequence(IBevel ibevel0, BevelCuttingType bevelCuttingType0, IReadOnlyList<BevelCuttingType> list0)
        {
            ArgumentNullException.ThrowIfNull(ibevel0);
            double result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
            if (!list0.IsNullOrEmpty() && list0.Count >= 3)
            {
                switch (bevelCuttingType0)
                {
                    case BevelCuttingType.Side:
                    default:
                        if ((list0[0] == BevelCuttingType.Bottom && list0[1] == BevelCuttingType.Side && list0[2] == BevelCuttingType.Top) || (list0[0] == BevelCuttingType.Bottom && list0[1] == BevelCuttingType.Top && list0[2] == BevelCuttingType.Side) || (list0[0] == BevelCuttingType.Top && list0[1] == BevelCuttingType.Bottom && list0[2] == BevelCuttingType.Side))
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight;
                        }
                        else if (list0[0] == BevelCuttingType.Top && list0[1] == BevelCuttingType.Side && list0[2] == BevelCuttingType.Bottom)
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
                        }
                        break;
                    case BevelCuttingType.Top:
                        if ((list0[0] == BevelCuttingType.Top && list0[1] == BevelCuttingType.Side && list0[2] == BevelCuttingType.Bottom) || (list0[0] == BevelCuttingType.Top && list0[1] == BevelCuttingType.Bottom && list0[2] == BevelCuttingType.Side))
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight + ibevel0.BottomHeight;
                        }
                        else if ((list0[0] == BevelCuttingType.Bottom && list0[1] == BevelCuttingType.Side && list0[2] == BevelCuttingType.Top) || (list0[0] == BevelCuttingType.Side && list0[1] == BevelCuttingType.Bottom && list0[2] == BevelCuttingType.Top))
                        {
                            result = ibevel0.TopHeight;
                        }
                        else if (list0[0] == BevelCuttingType.Bottom && list0[1] == BevelCuttingType.Top && list0[2] == BevelCuttingType.Side)
                        {
                            result = ibevel0.TopHeight + ibevel0.SideHeight;
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if ((list0[0] == BevelCuttingType.Top && list0[1] == BevelCuttingType.Side && list0[2] == BevelCuttingType.Bottom) || (list0[0] == BevelCuttingType.Bottom && list0[1] == BevelCuttingType.Side && list0[2] == BevelCuttingType.Top) || (list0[0] == BevelCuttingType.Bottom && list0[1] == BevelCuttingType.Top && list0[2] == BevelCuttingType.Side) || (list0[0] == BevelCuttingType.Top && list0[1] == BevelCuttingType.Bottom && list0[2] == BevelCuttingType.Side) || (list0[0] == BevelCuttingType.Side && list0[1] == BevelCuttingType.Bottom && list0[2] == BevelCuttingType.Top))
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

        private static void Smethod27(CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0)
        {
            _ = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count;
            string string_ = MaterialThickness.FetchThicknessByMaterialThicknessID(wpfcamCanvas_0.ConfigurationSettings.MaterialThicknessId);
            double sheetThickness = string_.ConvertToDoubleSafe();
            foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                SetBevelParameter(drawingObject, sheetThickness);
            }
            int count = 0;
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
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
                double num2 = drawingObject.ShapeParam.DAngle % 360.0;
                if (num2 != 0.0 && num != 0.0)
                {
                    BevelVGroove bevelVGroove = new()
                    {
                        TopAngle = num2,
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

        private static bool Smethod28(IBevel? ibevel_0)
        {
            return ibevel_0 != null && (ibevel_0.TopHeight > 0.0 || ibevel_0.BottomHeight > 0.0);
        }

        public static bool IsValidPart(CAMShapeTool camshapeTool0, CAMShapeTool? camshapeTool1, bool bool1)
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
            if (bool1)
            {
                double double_ = camshapeTool0.RotationAngle + camshapeTool0.RotationAngleAdjusted;
                double double_2 = camshapeTool1.RotationAngle + camshapeTool1.RotationAngleAdjusted;
                bool result = double_.EqualsInPrecision4Rounded(double_2);
                _ = camshapeTool0.RotationAngle % 360.0;
                _ = camshapeTool1.RotationAngle % 360.0;
                return result;
            }
            return true;
        }

    }
}
