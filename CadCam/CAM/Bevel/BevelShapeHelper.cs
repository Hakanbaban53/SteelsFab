using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.Data;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class BevelShapeHelper
    {
        internal static bool bool_0 = true;

        public static bool HasBevelParameters(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject x) => !x.ShapeParam.IsGeneratedObject() && x.ShapeParam.HasBevel());
            if (drawObject == null)
            {
                return false;
            }
            return true;
        }

        public static bool HasAnyBevelCloseShape(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            bool flag = HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Top);
            bool flag2 = HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom);
            if (!flag && !flag2)
            {
                return false;
            }
            return true;
        }

        public static bool HasAnyBevelCloseShape(CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return false;
            }
            if (HasBevelCloseShape(camshapeTool_0, BevelCuttingType.Top))
            {
                return true;
            }
            if (HasBevelCloseShape(camshapeTool_0, BevelCuttingType.Bottom))
            {
                return true;
            }
            return false;
        }

        public static bool HasAnyBevelCloseShapeForCommonCut(CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return false;
            }
            if (HasBevelCloseShapeForCommonCut(camshapeTool_0, BevelCuttingType.Top))
            {
                return true;
            }
            if (HasBevelCloseShapeForCommonCut(camshapeTool_0, BevelCuttingType.Bottom))
            {
                return true;
            }
            return false;
        }

        public static bool HasBevelCloseShape(CAMShapeTool camshapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            if (camshapeTool_0 == null)
            {
                return false;
            }
            if (HasBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bevelCuttingType_0))
            {
                return true;
            }
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
            int num = 0;
            while (true)
            {
                if (num < closedShapeInnerObjects.Count)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[num];
                    if (closeShapeTool != null && HasBevelCloseShape(closeShapeTool, bevelCuttingType_0))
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

        public static bool HasBevelCloseShapeForCommonCut(CAMShapeTool camshapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            if (camshapeTool_0 == null)
            {
                return false;
            }
            return HasBevelCloseShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, bevelCuttingType_0);
        }

        public static bool HasBevelCloseShape(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            switch (bevelCuttingType_0)
            {
                default:
                    return false;
                case BevelCuttingType.Top:
                    if (closeShapeTool_0.TopBevelCloseShape == null)
                    {
                        return false;
                    }
                    return true;
                case BevelCuttingType.Bottom:
                    if (closeShapeTool_0.BottomBevelCloseShape == null)
                    {
                        return false;
                    }
                    return true;
            }
        }

        public static bool IsBevelAppliedOnEdges(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Circle)
            {
                IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[0];
                if (drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.AppliedOn == 0)
                {
                    return false;
                }
            }
            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ShapeParam.Bevel != null && drawingObject.ShapeParam.Bevel.AppliedOn == 0)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool IsBevelExistOnEdgesOnly(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
            if (!bool_0)
            {
                list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => !idrawObject_0.ShapeParam.IsGeneratedObject()).ToList();
            }
            if (list == null)
            {
                return false;
            }
            foreach (IDrawObject item in list)
            {
                if (item.ShapeParam.Bevel != null)
                {
                    switch (bevelCuttingType_0)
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
                    }
                    continue;
                }
                return true;
            }
            return false;
        }

        public static bool CanBevelEdgesMakeCloseShapeBasedOnParameters(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_1 = false)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            return CanBevelEdgesMakeCloseShapeBasedOnParametersNew(closeShapeTool_0.CloseShapeParam.DrawingObjects, bevelCuttingType_0, bool_1);
        }

        private static bool CanBevelEdgesMakeCloseShapeBasedOnParameters(List<IDrawObject> drawingObjects, BevelCuttingType bevelType, bool considerGeneratedObjects = false)
        {
            if (drawingObjects != null && drawingObjects.Count != 0)
            {
                IDrawObject drawObject = drawingObjects.FirstOrDefault((IDrawObject x) => x.ShapeParam.Bevel != null);
                if (drawObject == null)
                {
                    return false;
                }
                double num = 0.0;
                double num2 = 0.0;
                switch (bevelType)
                {
                    case BevelCuttingType.Top:
                        num = drawObject.ShapeParam.Bevel.TopAngle;
                        num2 = drawObject.ShapeParam.Bevel.TopHeight;
                        break;
                    case BevelCuttingType.Bottom:
                        num = drawObject.ShapeParam.Bevel.BottomAngle;
                        num2 = drawObject.ShapeParam.Bevel.BottomHeight;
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
                    }
                }
                return true;
            }
            return false;
        }

        public static bool CanBevelEdgesMakeCloseShapeBasedOnParametersNew(List<IDrawObject> drawingObjects, BevelCuttingType bevelType, bool considerGeneratedObjects = false)
        {
            if (drawingObjects != null && drawingObjects.Count != 0)
            {
                IDrawObject drawObject = drawingObjects.FirstOrDefault((IDrawObject x) => x.ShapeParam.Bevel != null && !x.ShapeParam.Bevel.IsTemp);
                if (drawObject == null)
                {
                    return false;
                }
                double num = 0.0;
                double sideHeight = drawObject.ShapeParam.Bevel.SideHeight;
                switch (bevelType)
                {
                    case BevelCuttingType.Top:
                        num = drawObject.ShapeParam.Bevel.TopHeight;
                        break;
                    case BevelCuttingType.Bottom:
                        num = drawObject.ShapeParam.Bevel.BottomHeight;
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

        public static bool CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_1 = false)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            bool result;
            if (!(result = CanBevelEdgesMakeCloseShapeBasedOnParameters(closeShapeTool_0.CloseShapeParam.DrawingObjects, bevelCuttingType_0, bool_1)))
            {
                CloseShapeTool bevelCloseShape = GetBevelCloseShape(closeShapeTool_0, bevelCuttingType_0);
                if (bevelCloseShape == null)
                {
                    return false;
                }
                result = smethod_0(bevelCuttingType_0, bevelCloseShape);
            }
            return result;
        }

        private static bool smethod_0(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (list.Count == 1 && list.First().ObjectType != CommonEnums.eShape.Circle)
            {
                return false;
            }
            list = ShapeHelper.ConvertShapesToLinesAndCurves(list, bool_0: true);
            ShapeHelper.ArrangeShapesInStartEndFormat(ref list);
            foreach (IDrawObject item in list)
            {
                IDrawObject drawObject = ShapeHelper.smethod_65(item, list, bool_0: false);
                if (ShapeHelper.IsObjectsConnected(item, drawObject, bool_0: false, bool_1: true))
                {
                    double num = 0.0;
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            num = item.ShapeParam.Bevel.BottomHeight;
                            break;
                        case BevelCuttingType.Bottom:
                            num = item.ShapeParam.Bevel.TopHeight;
                            break;
                    }
                    double sideHeight = item.ShapeParam.Bevel.SideHeight;
                    double num2 = 0.0;
                    double num3 = 0.0;
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            num2 = drawObject.ShapeParam.Bevel.BottomHeight;
                            num3 = drawObject.ShapeParam.Bevel.TopHeight;
                            break;
                        case BevelCuttingType.Bottom:
                            num2 = drawObject.ShapeParam.Bevel.TopHeight;
                            num3 = drawObject.ShapeParam.Bevel.BottomHeight;
                            break;
                    }
                    double sideHeight2 = drawObject.ShapeParam.Bevel.SideHeight;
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

        public static CloseShapeTool GetBevelCloseShape(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            if (bevelCuttingType_0 != BevelCuttingType.Side && closeShapeTool_0 != null)
            {
                return bevelCuttingType_0 switch
                {
                    BevelCuttingType.Top => closeShapeTool_0.TopBevelCloseShape,
                    BevelCuttingType.Bottom => closeShapeTool_0.BottomBevelCloseShape,
                    _ => null,
                };
            }
            return null;
        }

        public static void UpdateOffsetBevelProperty(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_1)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            foreach (IDrawObject item in drawingObjects)
            {
                if (item.ShapeParam.Bevel != null)
                {
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            item.ShapeParam.Bevel.OffsetTopBevel = bool_1;
                            break;
                        case BevelCuttingType.Bottom:
                            item.ShapeParam.Bevel.OffsetBottomBevel = bool_1;
                            break;
                    }
                }
            }
        }

        public static List<IDrawObject> GetDistinctBevelDrawingObjects(List<IDrawObject> list_0, BevelCuttingType bevelCuttingType_0)
        {
            return bevelCuttingType_0 switch
            {
                BevelCuttingType.Top => smethod_3(list_0),
                BevelCuttingType.Bottom => smethod_4(list_0),
                _ => null,
            };
        }

        private static List<IDrawObject> smethod_3(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            List<string> list2 = new();
            foreach (IDrawObject item in list_0)
            {
                IDrawObject topBevelObject = item.BevelObjects.TopBevelObject;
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

        private static List<IDrawObject> smethod_4(List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            List<string> list2 = new();
            foreach (IDrawObject item in list_0)
            {
                IDrawObject bottomBevelObject = item.BevelObjects.BottomBevelObject;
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

        public static void AssignBevelOnRemainingObjects(CAMShapeTool camshapeTool_0, int int_1)
        {
            if (camshapeTool_0 == null || int_1 != 2)
            {
                return;
            }
            smethod_5(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                smethod_5(closedShapeInnerObject);
            }
        }

        private static void smethod_5(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null);
            if (drawObject == null)
            {
                return;
            }
            IBevel bevel = drawObject.ShapeParam.Bevel;
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            foreach (IDrawObject item in drawingObjects)
            {
                if (item.ShapeParam.Bevel == null)
                {
                    item.ShapeParam.Bevel = CloneBevelParameters(bevel);
                }
            }
        }

        public static IBevel CloneBevelParameters(IBevel currentBevel)
        {
            return currentBevel?.Clone();
        }

        internal static CloseShapeTool smethod_6(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0)
        {
            if (bevelCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (bevelCloseShapeLeadPoint_0.BevelLeadPoints != null && bevelCloseShapeLeadPoint_0.BevelLeadPoints.Count != 0)
            {
                List<IDrawObject> list_0 = new();
                bevelCloseShapeLeadPoint_0.BevelLeadPoints.ForEach((BevelLeadPoint bevelLeadPoint_0) =>
                {
                    list_0.AddRange(bevelLeadPoint_0.DrawObjects.CloneWithSameId());
                });
                CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
                closeShapeTool.IsOuterShape = (bevelCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                return closeShapeTool;
            }
            return null;
        }

        internal static List<IDrawObject> smethod_7(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0)
        {
            if (bevelCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            if (bevelCloseShapeLeadPoint_0.BevelLeadPoints != null && bevelCloseShapeLeadPoint_0.BevelLeadPoints.Count != 0)
            {
                List<IDrawObject> list = new();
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

        internal static void smethod_8(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            if (closeShapeTool_1.TopBevelCloseShape == null && closeShapeTool_1.BottomBevelCloseShape == null)
            {
                return;
            }
            if (closeShapeTool_1.TopBevelCloseShape != null)
            {
                CloseShapeTool closeShapeTool = smethod_9(closeShapeTool_0, closeShapeTool_1.TopBevelCloseShape);
                if (closeShapeTool != null)
                {
                    closeShapeTool_0.SetTopBevelCloseShape(closeShapeTool);
                }
            }
            if (closeShapeTool_1.BottomBevelCloseShape != null)
            {
                CloseShapeTool closeShapeTool2 = smethod_9(closeShapeTool_0, closeShapeTool_1.BottomBevelCloseShape);
                if (closeShapeTool2 != null)
                {
                    closeShapeTool_0.SetBottomBevelCloseShape(closeShapeTool2);
                }
            }
        }

        private static CloseShapeTool smethod_9(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            if (closeShapeTool_0 != null && closeShapeTool_1 != null)
            {
                List<IDrawObject> source = closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId();
                List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                CloseShapeTool result = null;
                List<IDrawObject> list = new();
                using (List<IDrawObject>.Enumerator enumerator = drawingObjects.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<IDrawObject, bool> func = null;
                        IDrawObject idrawObject_0 = enumerator.Current;
                        func = (IDrawObject drawObject2) => drawObject2.FamilyId == idrawObject_0.FamilyId;
                        IDrawObject drawObject = source.FirstOrDefault(func);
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

        internal static double smethod_10(IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0)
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
            }
            return 0.0;
        }

        internal static double smethod_11(IDrawObject idrawObject_0)
        {
            if (!LeadPoint.IsSideAndBevelTransitionApplicable(idrawObject_0))
            {
                return 0.0;
            }
            if (idrawObject_0.ShapeParam.Bevel.TopHeight == 0.0)
            {
                return idrawObject_0.ShapeParam.Bevel.BottomOffsetValue;
            }
            if (idrawObject_0.ShapeParam.Bevel.BottomHeight == 0.0)
            {
                return idrawObject_0.ShapeParam.Bevel.TopOffsetValue;
            }
            return 0.0;
        }

        internal static bool smethod_12(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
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
                    }
                    bool flag = num == num3;
                    bool flag2 = num2 == num4;
                    if (flag && flag2)
                    {
                        return true;
                    }
                    return false;
                }
                return false;
            }
            return false;
        }

        public static void AdjustCamShapeInsideSheet(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
        {
            if (wpfcamCanvas_0 == null || camshapeTool_0 == null)
            {
                return;
            }
            CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
            if (closedShapeOuterLayer.BottomBevelCloseShape == null)
            {
                return;
            }
            CloseShapeTool bottomBevelCloseShape = closedShapeOuterLayer.BottomBevelCloseShape;
            RectangleLight rectangleLight = CanvasCommandHelper.SetSheetRectange(wpfcamCanvas_0);
            List<CloseShapeTool> list = new();
            list.Add(bottomBevelCloseShape);
            RectangleLight rectangleLight2 = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list);
            if (bottomBevelCloseShape.LeadPoint != null)
            {
                List<IDrawObject> list2 = new();
                LeadPoint leadPoint = bottomBevelCloseShape.LeadPoint;
                if (leadPoint is BevelCloseShapeLeadPoint)
                {
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint as BevelCloseShapeLeadPoint;
                    foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        list2.Add(bevelLeadPoint.LeadInObject);
                        list2.Add(bevelLeadPoint.LeadOutObject);
                    }
                }
                else if (leadPoint is LastCutCloseShapeLeadPoint)
                {
                    LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint as LastCutCloseShapeLeadPoint;
                    foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                    {
                        if (lastCutEdgeLeadPoint.Type == BevelCuttingType.Bottom)
                        {
                            list2.Add(lastCutEdgeLeadPoint.LeadInObject);
                            list2.Add(lastCutEdgeLeadPoint.LeadOutObject);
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
            camshapeTool_0.UpdateMeasurementsAndLocation();
            camshapeTool_0.Move(move);
            camshapeTool_0.UpdateMeasurementsAndLocation();
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            if (toolPath.Count <= 1)
            {
                return;
            }
            List<LeadPoint> leadPoints = toolPath.GetLeadPoints(camshapeTool_0);
            if (leadPoints != null)
            {
                leadPoints.ForEach((LeadPoint leadPoint_0) =>
                {
                    leadPoint_0.Move(move);
                });
                toolPath.UpdateToolPathDrawing();
            }
        }

        public static void DisableSideCutting(CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 != null)
            {
                DisableSideCutting(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
                {
                    DisableSideCutting(closeShapeTool_0);
                });
            }
        }

        public static void DisableSideCutting(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            if (!HasAnyBevelCloseShape(closeShapeTool_0))
            {
                EnableSideCutting(closeShapeTool_0);
                return;
            }
            bool bool_0 = closeShapeTool_0.IsOuterShape;
            closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                DisableSideCutting(idrawObject_0, bool_0);
            });
        }

        public static void DisableSideCutting(IDrawObject idrawObject_0, bool bool_1)
        {
            if (idrawObject_0 == null || !idrawObject_0.ShapeParam.HasBevel())
            {
                return;
            }
            CommonEnums.eOperationMode eOperationMode = CommonEnums.eOperationMode.MicroJoint;
            IBevel bevel = idrawObject_0.ShapeParam.Bevel;
            if (bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomHeight > 0.0)
            {
                idrawObject_0.OperationMode = new OperationInfo(eOperationMode);
            }
            else if (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0))
            {
                if (!idrawObject_0.OperationMode.Mode.Equals(CommonEnums.eOperationMode.Loop))
                {
                    idrawObject_0.OperationMode.Mode = eOperationMode;
                    idrawObject_0.OperationMode = new OperationInfo(eOperationMode);
                }
            }
            else if (idrawObject_0.OperationMode.Mode == eOperationMode)
            {
                EnableSideCutting(idrawObject_0, bool_1);
            }
        }

        public static void EnableSideCutting(CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 != null)
            {
                EnableSideCutting(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
                {
                    EnableSideCutting(closeShapeTool_0);
                });
            }
        }

        public static void EnableSideCutting(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null)
            {
                bool bool_0 = closeShapeTool_0.IsOuterShape;
                closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
                {
                    EnableSideCutting(idrawObject_0, bool_0);
                });
            }
        }

        public static void EnableSideCutting(IDrawObject idrawObject_0, bool bool_1)
        {
            if (idrawObject_0 == null || !idrawObject_0.ShapeParam.HasBevel())
            {
                return;
            }
            CommonEnums.eOperationMode eOperationMode_ = CommonEnums.eOperationMode.Cutting;
            IBevel bevel = idrawObject_0.ShapeParam.Bevel;
            if (bevel.TopHeight > 0.0 && bevel.SideHeight == 0.0 && bevel.BottomHeight > 0.0)
            {
                DisableSideCutting(idrawObject_0, bool_1);
            }
            else if (bevel.SideHeight == 0.0 && (bevel.TopHeight > 0.0 || bevel.BottomHeight > 0.0))
            {
                if (!idrawObject_0.OperationMode.Mode.Equals(CommonEnums.eOperationMode.Loop))
                {
                    idrawObject_0.OperationMode = new OperationInfo(eOperationMode_);
                }
            }
            else if (!idrawObject_0.OperationMode.Mode.Equals(CommonEnums.eOperationMode.Loop))
            {
                idrawObject_0.OperationMode = new OperationInfo(eOperationMode_);
            }
        }

        internal static List<CloseShapeTool> smethod_14(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                if (list_0.Count == 1)
                {
                    CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list_0.ToList());
                    List<CloseShapeTool> list = new();
                    list.Add(item);
                    return list;
                }
                List<CloseShapeTool> list2 = new();
                List<List<IDrawObject>> list3 = new();
                List<IDrawObject> list4 = new();
                for (int i = 0; i < list_0.Count - 1; i++)
                {
                    IDrawObject idrawObject_0 = list_0[i];
                    if (!list4.Exists((IDrawObject drawObject3) => drawObject3 == idrawObject_0))
                    {
                        list4.Add(idrawObject_0);
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
                    IDrawObject idrawObject_1 = list_0[nextIndex];
                    if (!ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1, CommonConstants.MeetTolerance))
                    {
                        list3.Add(list4.ToList());
                        list4.Clear();
                        if (!list4.Exists((IDrawObject drawObject3) => drawObject3 == idrawObject_1))
                        {
                            list4.Add(idrawObject_1);
                        }
                    }
                    else if (!list4.Exists((IDrawObject drawObject3) => drawObject3 == idrawObject_1))
                    {
                        list4.Add(idrawObject_1);
                    }
                    if (nextIndex == list_0.Count - 1)
                    {
                        list3.Add(list4.ToList());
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
                        IDrawObject drawObject = list5.LastOrDefault();
                        IDrawObject drawObject2 = list6.FirstOrDefault();
                        if (drawObject != null && drawObject2 != null && ShapeHelper.IsObjectsConnected(drawObject, drawObject2, CommonConstants.MeetTolerance))
                        {
                            list5.AddRange(list6);
                            list3.Remove(list6);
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
                        CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes(item3.ToList());
                        list2.Add(item2);
                    }
                    return list2;
                }
            }
            return new List<CloseShapeTool>();
        }

        internal static List<IDrawObject> smethod_15(CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return null;
            }
            List<IDrawObject> list = new();
            CAMShapeParameter cAMShapeParam = camshapeTool_0.CAMShapeParam;
            List<IDrawObject> list2 = smethod_16(BevelCuttingType.Top, cAMShapeParam.ClosedShapeOuterLayer);
            if (list2 != null)
            {
                list.AddRange(list2);
            }
            List<IDrawObject> list3 = smethod_16(BevelCuttingType.Bottom, cAMShapeParam.ClosedShapeOuterLayer);
            if (list3 != null)
            {
                list.AddRange(list3);
            }
            for (int i = 0; i < cAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool_ = cAMShapeParam.ClosedShapeInnerObjects[i];
                List<IDrawObject> list4 = smethod_16(BevelCuttingType.Top, closeShapeTool_);
                if (list4 != null)
                {
                    list.AddRange(list4);
                }
                List<IDrawObject> list5 = smethod_16(BevelCuttingType.Bottom, closeShapeTool_);
                if (list5 != null)
                {
                    list.AddRange(list5);
                }
            }
            return list;
        }

        internal static List<IDrawObject> smethod_16(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0)
        {
            return GetBevelCloseShape(closeShapeTool_0, bevelCuttingType_0)?.CloseShapeParam.DrawingObjects.ToList();
        }

        internal static List<IDrawObject> smethod_17(BevelCuttingType bevelCuttingType_0, double double_0, double double_1, IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> result = new();
            if (ienumerable_0.IsNullOrEmpty())
            {
                return result;
            }
            IEnumerable<IDrawObject> ienumerable_1 = ienumerable_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.HasBevel());
            if (ienumerable_1.IsNullOrEmpty())
            {
                return result;
            }
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    result = smethod_18(double_0, double_1, ienumerable_1);
                    break;
                case BevelCuttingType.Bottom:
                    result = smethod_19(double_0, double_1, ienumerable_1);
                    break;
            }
            return result;
        }

        private static List<IDrawObject> smethod_18(double double_0, double double_1, IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject item in ienumerable_0)
            {
                IBevel bevel = item.ShapeParam.Bevel;
                if (bevel.TopAngle == double_0 && bevel.TopHeight == double_1)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private static List<IDrawObject> smethod_19(double double_0, double double_1, IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject item in ienumerable_0)
            {
                IBevel bevel = item.ShapeParam.Bevel;
                if (bevel.BottomAngle == double_0 && bevel.BottomHeight == double_1)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        internal static void smethod_20(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null)
            {
                smethod_22(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            }
        }

        internal static void smethod_21(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null)
            {
                smethod_23(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            }
        }

        internal static void smethod_22(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in list_0)
            {
                smethod_24(item);
            }
        }

        internal static void smethod_23(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in list_0)
            {
                smethod_25(item);
            }
        }

        private static void smethod_24(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ShapeParam.IsGenerated)
            {
                idrawObject_0.ShapeParam.IsGenerated = false;
                idrawObject_0.ShapeParam.IsConvertedToNormal = true;
            }
        }

        private static void smethod_25(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ShapeParam.IsConvertedToNormal)
            {
                idrawObject_0.ShapeParam.IsGenerated = true;
                idrawObject_0.ShapeParam.IsConvertedToNormal = false;
            }
        }

        public static double GetSheetThicknessBasedOnCurrentCuttingSequence(IBevel ibevel_0, BevelCuttingType bevelCuttingType_0, BevelSetting bevelSetting_0)
        {
            double result = ibevel_0.TopHeight + ibevel_0.SideHeight + ibevel_0.BottomHeight;
            if (!bevelSetting_0.BevelCuttingSequence.IsNullOrEmpty() && bevelSetting_0.BevelCuttingSequence.Count >= 3)
            {
                List<BevelCuttingType> bevelCuttingSequence = bevelSetting_0.BevelCuttingSequence;
                switch (bevelCuttingType_0)
                {
                    default:
                        if ((bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Top) || (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Top && bevelCuttingSequence[2] == BevelCuttingType.Side) || (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Side))
                        {
                            result = ibevel_0.TopHeight + ibevel_0.SideHeight;
                        }
                        else if (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Bottom)
                        {
                            result = ibevel_0.TopHeight + ibevel_0.SideHeight + ibevel_0.BottomHeight;
                        }
                        break;
                    case BevelCuttingType.Top:
                        if ((bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Bottom) || (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Side))
                        {
                            result = ibevel_0.TopHeight + ibevel_0.SideHeight + ibevel_0.BottomHeight;
                        }
                        else if ((bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Top) || (bevelCuttingSequence[0] == BevelCuttingType.Side && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Top))
                        {
                            result = ibevel_0.TopHeight;
                        }
                        else if (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Top && bevelCuttingSequence[2] == BevelCuttingType.Side)
                        {
                            result = ibevel_0.TopHeight + ibevel_0.SideHeight;
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if ((bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Bottom) || (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Side && bevelCuttingSequence[2] == BevelCuttingType.Top) || (bevelCuttingSequence[0] == BevelCuttingType.Bottom && bevelCuttingSequence[1] == BevelCuttingType.Top && bevelCuttingSequence[2] == BevelCuttingType.Side) || (bevelCuttingSequence[0] == BevelCuttingType.Top && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Side) || (bevelCuttingSequence[0] == BevelCuttingType.Side && bevelCuttingSequence[1] == BevelCuttingType.Bottom && bevelCuttingSequence[2] == BevelCuttingType.Top))
                        {
                            result = ibevel_0.TopHeight + ibevel_0.SideHeight + ibevel_0.BottomHeight;
                        }
                        break;
                }
                return result;
            }
            return result;
        }

        public static double GetSheetThicknessBasedOnCurrentCuttingSequence(IBevel ibevel_0, BevelCuttingType bevelCuttingType_0, List<BevelCuttingType> list_0)
        {
            double result = ibevel_0.TopHeight + ibevel_0.SideHeight + ibevel_0.BottomHeight;
            if (!list_0.IsNullOrEmpty() && list_0.Count >= 3)
            {
                switch (bevelCuttingType_0)
                {
                    default:
                        if ((list_0[0] == BevelCuttingType.Bottom && list_0[1] == BevelCuttingType.Side && list_0[2] == BevelCuttingType.Top) || (list_0[0] == BevelCuttingType.Bottom && list_0[1] == BevelCuttingType.Top && list_0[2] == BevelCuttingType.Side) || (list_0[0] == BevelCuttingType.Top && list_0[1] == BevelCuttingType.Bottom && list_0[2] == BevelCuttingType.Side))
                        {
                            result = ibevel_0.TopHeight + ibevel_0.SideHeight;
                        }
                        else if (list_0[0] == BevelCuttingType.Top && list_0[1] == BevelCuttingType.Side && list_0[2] == BevelCuttingType.Bottom)
                        {
                            result = ibevel_0.TopHeight + ibevel_0.SideHeight + ibevel_0.BottomHeight;
                        }
                        break;
                    case BevelCuttingType.Top:
                        if ((list_0[0] == BevelCuttingType.Top && list_0[1] == BevelCuttingType.Side && list_0[2] == BevelCuttingType.Bottom) || (list_0[0] == BevelCuttingType.Top && list_0[1] == BevelCuttingType.Bottom && list_0[2] == BevelCuttingType.Side))
                        {
                            result = ibevel_0.TopHeight + ibevel_0.SideHeight + ibevel_0.BottomHeight;
                        }
                        else if ((list_0[0] == BevelCuttingType.Bottom && list_0[1] == BevelCuttingType.Side && list_0[2] == BevelCuttingType.Top) || (list_0[0] == BevelCuttingType.Side && list_0[1] == BevelCuttingType.Bottom && list_0[2] == BevelCuttingType.Top))
                        {
                            result = ibevel_0.TopHeight;
                        }
                        else if (list_0[0] == BevelCuttingType.Bottom && list_0[1] == BevelCuttingType.Top && list_0[2] == BevelCuttingType.Side)
                        {
                            result = ibevel_0.TopHeight + ibevel_0.SideHeight;
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if ((list_0[0] == BevelCuttingType.Top && list_0[1] == BevelCuttingType.Side && list_0[2] == BevelCuttingType.Bottom) || (list_0[0] == BevelCuttingType.Bottom && list_0[1] == BevelCuttingType.Side && list_0[2] == BevelCuttingType.Top) || (list_0[0] == BevelCuttingType.Bottom && list_0[1] == BevelCuttingType.Top && list_0[2] == BevelCuttingType.Side) || (list_0[0] == BevelCuttingType.Top && list_0[1] == BevelCuttingType.Bottom && list_0[2] == BevelCuttingType.Side) || (list_0[0] == BevelCuttingType.Side && list_0[1] == BevelCuttingType.Bottom && list_0[2] == BevelCuttingType.Top))
                        {
                            result = ibevel_0.TopHeight + ibevel_0.SideHeight + ibevel_0.BottomHeight;
                        }
                        break;
                }
                return result;
            }
            return result;
        }

        public static void ApplyBevelForPipeMode(CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0)
        {
            if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
            {
                camshapeTool_0.NeedToPreviewBevel = true;
                smethod_27(camshapeTool_0, wpfcamCanvas_0);
                CloseShapeCuttingSequence.SetCloseShapeCuttingSequence(camshapeTool_0, wpfcamCanvas_0.ConfigurationSettings.BevelSetting.BevelCuttingSequence);
                if (BevelOffset.CurrentCanvas == null)
                {
                    BevelOffset.CurrentCanvas = wpfcamCanvas_0;
                }
                BevelOffset.ApplyBevelOffset(camshapeTool_0, bool_3: true, bool_4: true);
                DisableSideCutting(camshapeTool_0);
            }
        }

        private static void smethod_27(CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_0)
        {
            int count = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count;
            string string_ = new MaterialThickness().FetchThicknessByMaterialThicknessID(wpfcamCanvas_0.ConfigurationSettings.MaterialThicknessId);
            double sheetThickness = string_.ConvertToDoubleSafe();
            foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
            {
                SetBevelParameter(drawingObject, sheetThickness);
            }
            count = 0;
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
                    BevelVGroove bevelVGroove = new();
                    bevelVGroove.TopAngle = num2;
                    bevelVGroove.TopHeight = num;
                    bevelVGroove.SideHeight = 0.0;
                    bevelVGroove.BottomAngle = 0.0;
                    bevelVGroove.BottomHeight = 0.0;
                    bevelVGroove.OffsetBottomBevel = false;
                    bevelVGroove.OffsetTopBevel = true;
                    bevelVGroove.AppliedOn = 0;
                    BevelVGroove bevel = bevelVGroove;
                    drawingObject.ShapeParam.Bevel = bevel;
                }
                else
                {
                    drawingObject.ShapeParam.Bevel = null;
                }
            }
        }

        public static bool IsSameBevelData(IBevel ibevel_0, IBevel ibevel_1)
        {
            if (!smethod_28(ibevel_0) && !smethod_28(ibevel_1))
            {
                return true;
            }
            if (smethod_28(ibevel_0) && !smethod_28(ibevel_1))
            {
                return false;
            }
            if (!smethod_28(ibevel_0) && smethod_28(ibevel_1))
            {
                return false;
            }
            if (ibevel_0.TopAngle == ibevel_1.TopAngle && ibevel_0.BottomAngle == ibevel_1.BottomAngle && ibevel_0.BottomHeight == ibevel_1.BottomHeight && ibevel_0.TopHeight == ibevel_1.TopHeight && ibevel_0.SideHeight == ibevel_1.SideHeight)
            {
                return true;
            }
            if (ibevel_0.BottomAngle != 0.0 && ibevel_1.BottomAngle != 0.0 && ibevel_0.BottomAngle == ibevel_1.BottomAngle && ibevel_0.BottomHeight != 0.0 && ibevel_1.BottomHeight != 0.0 && ibevel_0.BottomHeight == ibevel_1.BottomHeight && ibevel_0.SideHeight == ibevel_1.SideHeight)
            {
                return true;
            }
            if (ibevel_0.TopAngle != 0.0 && ibevel_1.TopAngle != 0.0 && ibevel_0.TopAngle == ibevel_1.TopAngle && ibevel_0.TopHeight != 0.0 && ibevel_1.TopHeight != 0.0 && ibevel_0.TopHeight == ibevel_1.TopHeight && ibevel_0.SideHeight == ibevel_1.SideHeight)
            {
                return true;
            }
            return false;
        }

        private static bool smethod_28(IBevel ibevel_0)
        {
            if (ibevel_0 == null)
            {
                return false;
            }
            if (ibevel_0.TopHeight > 0.0)
            {
                return true;
            }
            if (ibevel_0.BottomHeight > 0.0)
            {
                return true;
            }
            return false;
        }

        public static bool IsValidPart(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, bool bool_1)
        {
            if (camshapeTool_0 == camshapeTool_1)
            {
                return false;
            }
            if (camshapeTool_0.FamilyId != camshapeTool_1.FamilyId)
            {
                return false;
            }
            if (bool_1)
            {
                double double_ = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
                double double_2 = camshapeTool_1.RotationAngle + camshapeTool_1.RotationAngleAdjusted;
                bool result = double_.EqualsInPrecision4Rounded(double_2);
                _ = camshapeTool_0.RotationAngle % 360.0;
                _ = camshapeTool_1.RotationAngle % 360.0;
                return result;
            }
            return true;
        }

    }
}
