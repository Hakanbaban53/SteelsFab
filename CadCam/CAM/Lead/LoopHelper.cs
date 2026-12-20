using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class LoopHelper
    {
        private class Class1525
        {
            public bool bool_0;

            [CompilerGenerated]
            private bool bool_1;

            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [CompilerGenerated]
            private UnitPoint unitPoint_1;

            public bool Boolean_0
            {
                [CompilerGenerated]
                get
                {
                    return bool_1;
                }
                [CompilerGenerated]
                set
                {
                    bool_1 = value;
                }
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_0;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_0 = value;
                }
            }

            public UnitPoint UnitPoint_1
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_1;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_1 = value;
                }
            }
        }

        private class Class1526
        {
            [CompilerGenerated]
            private CloseShapeTool closeShapeTool_0;

            [CompilerGenerated]
            private bool bool_0;

            public CloseShapeTool CloseShapeTool_0
            {
                [CompilerGenerated]
                get
                {
                    return closeShapeTool_0;
                }
                [CompilerGenerated]
                set
                {
                    closeShapeTool_0 = value;
                }
            }

            public bool Boolean_0
            {
                [CompilerGenerated]
                get
                {
                    return bool_0;
                }
                [CompilerGenerated]
                set
                {
                    bool_0 = value;
                }
            }
        }

        private class Class1527
        {
            [CompilerGenerated]
            private List<Class1526> list_0;

            [CompilerGenerated]
            private List<Class1526> list_1;

            public List<Class1526> List_0
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public List<Class1526> List_1
            {
                [CompilerGenerated]
                get
                {
                    return list_1;
                }
                [CompilerGenerated]
                set
                {
                    list_1 = value;
                }
            }

            public Class1527()
            {
                List_0 = new List<Class1526>();
                List_1 = new List<Class1526>();
            }
        }

        [CompilerGenerated]
        private sealed class Class1537
        {
            private sealed class Class1538
            {

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
                }
            }

            public CloseShapeTool closeShapeTool_0;

            public CAMShapeTool camshapeTool_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                return closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId);
            }

            public bool method_1(CAMShapeTool camshapeTool_1)
            {
                return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
            }
        }

        private static double double_1 = CommonConstants.MMScan;

        private static double double_2 = CommonConstants.MMScan;

        public static bool CreateLoopsAutomatic(CloseShapeTool closeShapeTool_0, LoopSetting loopSetting_0, List<CAMShapeTool> list_0)
        {
            if (closeShapeTool_0 != null && loopSetting_0 != null)
            {
                bool flag = false;
                {
                    foreach (IDrawObject item in closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList())
                    {
                        if (!smethod_32(item))
                        {
                            continue;
                        }
                        IDrawObject drawObject = null;
                        IDrawObject drawObject2 = null;
                        int num = closeShapeTool_0.CloseShapeParam.DrawingObjects.IndexOf(item);
                        if (num == -1)
                        {
                            continue;
                        }
                        bool flag2 = false;
                        if (item.ShapeParam.IsGeneratedObject())
                        {
                            int previousIndex = ShapeHelper.GetPreviousIndex(num, closeShapeTool_0.CloseShapeParam.DrawingObjects.Count);
                            if (previousIndex < 0)
                            {
                                continue;
                            }
                            int nextIndex = ShapeHelper.GetNextIndex(num, closeShapeTool_0.CloseShapeParam.DrawingObjects.Count);
                            if (nextIndex < 0)
                            {
                                continue;
                            }
                            drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[previousIndex];
                            drawObject2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[nextIndex];
                            flag2 = true;
                        }
                        else
                        {
                            int nextIndex2 = ShapeHelper.GetNextIndex(num, closeShapeTool_0.CloseShapeParam.DrawingObjects.Count);
                            if (nextIndex2 < 0)
                            {
                                continue;
                            }
                            drawObject = item;
                            drawObject2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[nextIndex2];
                            if (drawObject2.ShapeParam.IsGeneratedObject())
                            {
                                continue;
                            }
                            num = nextIndex2;
                        }
                        if (smethod_37(drawObject, drawObject2) && (ShapeHelper.IsObjectsConnected(drawObject, drawObject2) || flag2))
                        {
                            bool flag3 = smethod_1(closeShapeTool_0, drawObject, drawObject2, num, loopSetting_0, list_0, flag2);
                            if (!flag)
                            {
                                flag = flag3;
                            }
                        }
                    }
                    return flag;
                }
            }
            return false;
        }

        public static bool CreateLoopsAutomaticOnLeadPoint(CloseShapeTool closeShapeTool_0, LoopSetting loopSetting_0, List<CAMShapeTool> list_0, bool bool_0 = false)
        {
            if (closeShapeTool_0 != null && loopSetting_0 != null)
            {
                bool flag = false;
                {
                    foreach (IDrawObject item in closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList())
                    {
                        if (!smethod_32(item))
                        {
                            continue;
                        }
                        IDrawObject drawObject = null;
                        IDrawObject drawObject2 = null;
                        int num = closeShapeTool_0.CloseShapeParam.DrawingObjects.IndexOf(item);
                        if (num == -1)
                        {
                            continue;
                        }
                        bool bool_1 = false;
                        if (item.ShapeParam.IsGeneratedObject())
                        {
                            int previousIndex = ShapeHelper.GetPreviousIndex(num, closeShapeTool_0.CloseShapeParam.DrawingObjects.Count);
                            if (previousIndex < 0)
                            {
                                continue;
                            }
                            int nextIndex = ShapeHelper.GetNextIndex(num, closeShapeTool_0.CloseShapeParam.DrawingObjects.Count);
                            if (nextIndex < 0)
                            {
                                continue;
                            }
                            drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[previousIndex];
                            drawObject2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[nextIndex];
                            bool_1 = true;
                        }
                        else
                        {
                            int nextIndex2 = ShapeHelper.GetNextIndex(num, closeShapeTool_0.CloseShapeParam.DrawingObjects.Count);
                            if (nextIndex2 < 0)
                            {
                                continue;
                            }
                            drawObject = item;
                            drawObject2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[nextIndex2];
                            if (drawObject2.ShapeParam.IsGeneratedObject())
                            {
                                continue;
                            }
                            num = nextIndex2;
                            if (bool_0)
                            {
                                int num2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                                if (closeShapeTool_0.CloseShapeParam.DrawingObjects.IndexOf(drawObject2) == 0 && num2 == closeShapeTool_0.CloseShapeParam.DrawingObjects.Count - 1)
                                {
                                    continue;
                                }
                            }
                        }
                        if (smethod_37(drawObject, drawObject2))
                        {
                            bool flag2 = smethod_1(closeShapeTool_0, drawObject, drawObject2, num, loopSetting_0, list_0, bool_1);
                            if (!flag)
                            {
                                flag = flag2;
                            }
                        }
                    }
                    return flag;
                }
            }
            return false;
        }

        public static void CreateLoopsAutomaticOnBevelOperation(CommonCanvas wpfcommonCanvas_0, CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return;
            }
            CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
            if (!HasLoops(closedShapeOuterLayer))
            {
                return;
            }
            bool flag = false;
            bool flag2 = false;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closedShapeOuterLayer, bool_0: true);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            CloseShapeTool topBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            CloseShapeTool bottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            bool flag3 = CanGenerateLoopsOnBevel(closedShapeOuterLayer, BevelCuttingType.Top);
            bool flag4 = CanGenerateLoopsOnBevel(closedShapeOuterLayer, BevelCuttingType.Bottom);
            if (!flag3 && !flag4)
            {
                return;
            }
            LoopSetting loopSetting = Configuration.GetConfiguration().LoopSetting;
            List<CAMShapeTool> list_ = (from cAMShapeTool in (wpfcommonCanvas_0 as CamCanvas).GetCamShapes()
                                        where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                        select cAMShapeTool).ToList();
            if (flag3)
            {
                List<IDrawObject> collection = ShapeHelper.ArrangeShapesInContinuousOrder(closedShapeOuterLayer.TopBevelCloseShape.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                closedShapeOuterLayer.TopBevelCloseShape.CloseShapeParam.DrawingObjects.Clear();
                closedShapeOuterLayer.TopBevelCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
            if (flag4)
            {
                List<IDrawObject> collection2 = ShapeHelper.ArrangeShapesInContinuousOrder(closedShapeOuterLayer.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                closedShapeOuterLayer.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.Clear();
                closedShapeOuterLayer.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection2);
            }
            if (flag3)
            {
                flag = CreateLoopsAutomatic(closedShapeOuterLayer.TopBevelCloseShape, loopSetting, list_);
            }
            if (flag4)
            {
                flag2 = CreateLoopsAutomatic(closedShapeOuterLayer.BottomBevelCloseShape, loopSetting, list_);
            }
            if (flag || flag2)
            {
                ShapeHelper.ConvertCurveToArc(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, bool_0: true);
                if (flag)
                {
                    ShapeHelper.ConvertCurveToArc(closedShapeOuterLayer.TopBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
                }
                if (flag2)
                {
                    ShapeHelper.ConvertCurveToArc(closedShapeOuterLayer.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
                }
                wpfcommonCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
                camshapeTool_0.InvalidateOverlayGeometry();
            }
        }

        public static bool CreateLoopsManually(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, LoopSetting loopSetting_0, int int_0, List<CAMShapeTool> list_0)
        {
            if (closeShapeTool_0 != null && loopSetting_0 != null)
            {
                bool bool_ = false;
                IDrawObject drawObject3 = closeShapeTool_0.CloseShapeParam.DrawingObjects[int_0];
                if (!smethod_32(drawObject3))
                {
                    return false;
                }
                IDrawObject drawObject;
                IDrawObject drawObject2;
                if (drawObject3.ShapeParam.IsGeneratedObject())
                {
                    int previousIndex = ShapeHelper.GetPreviousIndex(int_0, closeShapeTool_0.CloseShapeParam.DrawingObjects.Count);
                    if (previousIndex < 0)
                    {
                        return false;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(int_0, closeShapeTool_0.CloseShapeParam.DrawingObjects.Count);
                    if (nextIndex < 0)
                    {
                        return false;
                    }
                    drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[previousIndex];
                    drawObject2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[nextIndex];
                    bool_ = true;
                }
                else
                {
                    int nextIndex2 = ShapeHelper.GetNextIndex(int_0, closeShapeTool_0.CloseShapeParam.DrawingObjects.Count);
                    if (nextIndex2 < 0)
                    {
                        return false;
                    }
                    drawObject = drawObject3;
                    drawObject2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[nextIndex2];
                    if (drawObject2.ShapeParam.IsGeneratedObject())
                    {
                        return false;
                    }
                    int_0 = nextIndex2;
                }
                if (!smethod_37(drawObject, drawObject2))
                {
                    return false;
                }

                if (bevelCuttingType_0 == BevelCuttingType.Side)
                {
                    return smethod_1(closeShapeTool_0, drawObject, drawObject2, int_0, loopSetting_0, list_0, bool_);
                }
                return smethod_0(closeShapeTool_0, drawObject, drawObject2, loopSetting_0, list_0, int_0);
            }
            return false;
        }

        public static bool CreateLoopsManuallyForTransit(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, CloseShapeTool closeShapeTool_0, LoopSetting loopSetting_0, int int_0, List<CAMShapeTool> list_0)
        {
            if (closeShapeTool_0 != null && loopSetting_0 != null)
            {
                if (idrawObject_0 != null && idrawObject_1 != null)
                {
                    bool bool_ = false;
                    if (!smethod_37(idrawObject_0, idrawObject_1))
                    {
                        return false;
                    }

                    if (bevelCuttingType_0 == BevelCuttingType.Side)
                    {
                        return smethod_1(closeShapeTool_0, idrawObject_0, idrawObject_1, int_0, loopSetting_0, list_0, bool_);
                    }
                    return smethod_0(closeShapeTool_0, idrawObject_0, idrawObject_1, loopSetting_0, list_0, int_0);
                }
                return false;
            }
            return false;
        }

        private static bool smethod_0(CloseShapeTool closeShapeTool_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, LoopSetting loopSetting_0, List<CAMShapeTool> list_0, int int_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            bool bool_ = false;
            if (!ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1))
            {
                int int_1 = drawingObjects.IndexOf(idrawObject_0);
                int int_2 = drawingObjects.IndexOf(idrawObject_1);
                List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawingObjects, int_1, int_2);
                if (objectsBetweenIndexes == null || objectsBetweenIndexes.Count == 0)
                {
                    return false;
                }
                if (objectsBetweenIndexes.Count == 1)
                {
                    if (!objectsBetweenIndexes.First().ShapeParam.IsGeneratedObject())
                    {
                        return false;
                    }
                    int num = drawingObjects.IndexOf(objectsBetweenIndexes.First());
                    int_1 = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
                    if (int_1 < 0)
                    {
                        return false;
                    }
                    int_2 = ShapeHelper.GetNextIndex(num, drawingObjects.Count);
                    if (int_2 < 0)
                    {
                        return false;
                    }
                    idrawObject_0 = drawingObjects[int_1];
                    idrawObject_1 = drawingObjects[int_2];
                    bool_ = true;
                    int_0 = num;
                }
                else
                {
                    if (objectsBetweenIndexes.Count < 2 || objectsBetweenIndexes.Count > 2)
                    {
                        return false;
                    }
                    idrawObject_0 = objectsBetweenIndexes.First();
                    idrawObject_1 = objectsBetweenIndexes.Last();
                    int_0 = drawingObjects.IndexOf(idrawObject_1);
                }
            }
            else
            {
                int_0 = drawingObjects.IndexOf(idrawObject_1);
            }
            if (int_0 < 0)
            {
                return false;
            }
            if (!smethod_37(idrawObject_0, idrawObject_1))
            {
                return false;
            }
            return smethod_1(closeShapeTool_0, idrawObject_0, idrawObject_1, int_0, loopSetting_0, list_0, bool_);
        }

        private static bool smethod_1(CloseShapeTool closeShapeTool_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, int int_0, LoopSetting loopSetting_0, List<CAMShapeTool> list_0, bool bool_0)
        {
            List<IDrawObject> list = smethod_2(closeShapeTool_0, idrawObject_0, idrawObject_1, loopSetting_0);
            if (list == null)
            {
                return false;
            }
            ShapeHelper.ConvertCurveToArc(list, bool_0: true);
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(drawingObjects.CloneWithSameId());
            List<IDrawObject> list_1 = list.CloneWithSameId();
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_1);
            if (list.Count > 3)
            {
                IDrawObject item2 = closeShapeTool.CloseShapeParam.DrawingObjects.First();
                IDrawObject item3 = closeShapeTool.CloseShapeParam.DrawingObjects.Last();
                closeShapeTool.CloseShapeParam.DrawingObjects.Remove(item2);
                closeShapeTool.CloseShapeParam.DrawingObjects.Remove(item3);
            }
            List<CloseShapeTool> list2 = new();
            list2.Add(item);
            if (smethod_22(list2, closeShapeTool))
            {
                return false;
            }
            if (smethod_24(smethod_34(list_0), closeShapeTool))
            {
                return false;
            }
            if (smethod_26(idrawObject_0, idrawObject_1, list, drawingObjects))
            {
                return false;
            }
            if (bool_0)
            {
                drawingObjects.RemoveAt(int_0);
            }
            drawingObjects.InsertRange(int_0, list);
            closeShapeTool_0.ForceUpdate();
            return true;
        }

        private static List<IDrawObject> smethod_2(CloseShapeTool closeShapeTool_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, LoopSetting loopSetting_0, double double_3 = 0.01)
        {
            if (idrawObject_0 != null && idrawObject_1 != null)
            {
                if (!smethod_27(idrawObject_0, idrawObject_1))
                {
                    return null;
                }
                if (!idrawObject_0.ShapeParam.IsGeneratedObject() && !idrawObject_1.ShapeParam.IsGeneratedObject())
                {
                    if (!smethod_32(idrawObject_0))
                    {
                        return null;
                    }
                    if (!smethod_32(idrawObject_1))
                    {
                        return null;
                    }
                    _ = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                    List<IDrawObject> list = new();
                    if (idrawObject_0 is ArcTool)
                    {
                        idrawObject_0 = ArcHelper.ConvertArcToCurve(idrawObject_0 as ArcTool, bool_0: true);
                    }
                    if (idrawObject_1 is ArcTool)
                    {
                        idrawObject_1 = ArcHelper.ConvertArcToCurve(idrawObject_1 as ArcTool, bool_0: true);
                    }
                    if (idrawObject_1 is CurveTool && idrawObject_0 is LineTool)
                    {
                        CurveTool curveTool_ = idrawObject_1 as CurveTool;
                        LineTool lineTool_ = idrawObject_0 as LineTool;
                        list = smethod_5(curveTool_, lineTool_, loopSetting_0, double_3);
                    }
                    else if (idrawObject_1 is LineTool && idrawObject_0 is CurveTool)
                    {
                        LineTool lineTool_2 = idrawObject_1 as LineTool;
                        CurveTool curveTool_2 = idrawObject_0 as CurveTool;
                        list = smethod_4(lineTool_2, curveTool_2, loopSetting_0, double_3);
                    }
                    else if (idrawObject_1 is CurveTool && idrawObject_0 is CurveTool)
                    {
                        CurveTool curveTool_3 = idrawObject_1 as CurveTool;
                        CurveTool curveTool_4 = idrawObject_0 as CurveTool;
                        list = smethod_6(curveTool_3, curveTool_4, loopSetting_0, double_3);
                    }
                    else
                    {
                        LineTool lineTool_3 = idrawObject_1 as LineTool;
                        LineTool lineTool_4 = idrawObject_0 as LineTool;
                        list = smethod_3(lineTool_3, lineTool_4, loopSetting_0);
                    }
                    if (list != null && list.Count != 0)
                    {
                        list.RemoveAll((IDrawObject drawObject) => drawObject is LineTool && (drawObject as LineTool).LineParam.Length == 0.0);
                        IBevel ibevel_0 = idrawObject_0.ShapeParam.Bevel;
                        list.ForEach((IDrawObject drawObject) =>
                        {
                            drawObject.OperationMode.Mode = CommonEnums.eOperationMode.Loop;
                            drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ibevel_0);
                        });
                        list.First().BevelOperationMode = idrawObject_0.BevelOperationMode;
                        list.First().ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(idrawObject_0.ShapeParam.Bevel);
                        list.Last().BevelOperationMode = idrawObject_1.BevelOperationMode;
                        list.Last().ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(idrawObject_1.ShapeParam.Bevel);
                        if (list.Count == 5)
                        {
                            list[1].BevelOperationMode = idrawObject_0.BevelOperationMode;
                            list[1].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(idrawObject_0.ShapeParam.Bevel);
                            list[3].BevelOperationMode = idrawObject_1.BevelOperationMode;
                            list[3].ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(idrawObject_1.ShapeParam.Bevel);
                        }
                        CutEdgeNotCutEdgeHelper.smethod_14(idrawObject_0, idrawObject_1, list);
                        IDrawObject middleLoopObject = GetMiddleLoopObject(list);
                        if (middleLoopObject != null)
                        {
                            CAxisHelper.SetCAxisForIngoredObjects(list, new List<IDrawObject> { middleLoopObject });
                        }
                        return list;
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        private static List<IDrawObject> smethod_3(LineTool lineTool_0, LineTool lineTool_1, LoopSetting loopSetting_0)
        {
            if ((lineTool_0.LineParam.Angle % 180.0).Round() == (lineTool_1.LineParam.Angle % 180.0).Round())
            {
                return null;
            }
            List<IDrawObject> list = new();
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool_0, lineTool_1, bool_0: true, bool_1: true);
            if (unitPoint.IsNaN)
            {
                return null;
            }
            double num = ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle - 180.0);
            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting_0.Radius, bool_0: false);
            num = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle);
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting_0.Radius, bool_0: false);
            UnitPoint p = lineTool_1.LineParam.EndPoint;
            if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, unitPoint) > PointHelper.Distance(lineTool_1.LineParam.StartPoint, unitPoint))
            {
                p = lineTool_1.LineParam.StartPoint;
                num = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle - 180.0);
                unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting_0.Radius, bool_0: false);
            }
            UnitPoint p2 = lineTool_0.LineParam.StartPoint;
            if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint))
            {
                p2 = lineTool_0.LineParam.EndPoint;
                num = ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle);
                unitPoint_ = HitUtil.LineEndpointFloating(unitPoint, num, loopSetting_0.Radius, bool_0: false);
            }
            list.Add(LineTool.GetLine(new LineParameter(p, unitPoint)
            {
                IsGenerated = true
            }));
            list.AddRange(smethod_7(unitPoint, unitPoint_, unitPoint_2, loopSetting_0));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint, p2)
            {
                IsGenerated = true
            }));
            return list;
        }

        private static List<IDrawObject> smethod_4(LineTool lineTool_0, CurveTool curveTool_0, LoopSetting loopSetting_0, double double_3 = 0.01)
        {
            List<IDrawObject> list = new();
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            UnitPoint unitPoint;
            if (curveTool_0.CurveParam.EndPoint.EqualsInPrecision4(lineTool_0.LineParam.StartPoint))
            {
                unitPoint = lineTool_0.LineParam.StartPoint;
            }
            else
            {
                int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.XWhole, curveTool_0.CurveParam.CenterPoint.YWhole, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.XWhole, lineTool_0.LineParam.StartPoint.YWhole, lineTool_0.LineParam.EndPoint.XWhole, lineTool_0.LineParam.EndPoint.YWhole, ref double_4, ref double_5, ref double_6, ref double_7);
                if (num == 0)
                {
                    return null;
                }
                unitPoint = new UnitPoint(double_4, double_5);
                UnitPoint unitPoint_ = new(double_6, double_7);
                if (num == 2)
                {
                    unitPoint = ShapeHelper.SelectLineAndArcIntersectionPointExtended(lineTool_0, curveTool_0, unitPoint, unitPoint_, bool_0: false);
                }
            }
            double num2 = ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle - 180.0);
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint, num2, loopSetting_0.Radius, bool_0: false);
            if (unitPoint.EqualsInPrecision(curveTool_0.CurveParam.EndPoint, double_3))
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
                num2 = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve.LineParam.Angle);
            }
            else
            {
                num2 = ConversionHelper.DegressToRadians(LineHelper.LineAngle(curveTool_0.CurveParam.EndPoint, unitPoint));
            }
            UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint, num2, loopSetting_0.Radius, bool_0: false);
            list.Add(LineTool.GetLine(new LineParameter(curveTool_0.CurveParam.EndPoint, unitPoint)
            {
                IsGenerated = true
            }));
            list.AddRange(smethod_7(unitPoint, unitPoint_2, unitPoint_3, loopSetting_0));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint, lineTool_0.LineParam.StartPoint)
            {
                IsGenerated = true
            }));
            return list;
        }

        private static List<IDrawObject> smethod_5(CurveTool curveTool_0, LineTool lineTool_0, LoopSetting loopSetting_0, double double_3 = 0.01)
        {
            List<IDrawObject> list = new();
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.XWhole, curveTool_0.CurveParam.CenterPoint.YWhole, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.XWhole, lineTool_0.LineParam.StartPoint.YWhole, lineTool_0.LineParam.EndPoint.XWhole, lineTool_0.LineParam.EndPoint.YWhole, ref double_4, ref double_5, ref double_6, ref double_7);
            if (num == 0)
            {
                return null;
            }
            UnitPoint unitPoint = new(double_4, double_5);
            UnitPoint unitPoint_ = new(double_6, double_7);
            if (num == 2)
            {
                unitPoint = ShapeHelper.SelectLineAndArcIntersectionPointExtended(lineTool_0, curveTool_0, unitPoint, unitPoint_, bool_0: true);
            }
            double num2;
            if (unitPoint.EqualsInPrecision(curveTool_0.CurveParam.StartPoint, double_3))
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
                num2 = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve.LineParam.Angle - 180.0);
            }
            else
            {
                num2 = ConversionHelper.DegressToRadians(LineHelper.LineAngle(curveTool_0.CurveParam.StartPoint, unitPoint));
            }
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint, num2, loopSetting_0.Radius, bool_0: false);
            num2 = ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle);
            UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint, num2, loopSetting_0.Radius, bool_0: false);
            list.Add(LineTool.GetLine(new LineParameter(lineTool_0.LineParam.EndPoint, unitPoint)
            {
                IsGenerated = true
            }));
            list.AddRange(smethod_7(unitPoint, unitPoint_2, unitPoint_3, loopSetting_0));
            list.Add(LineTool.GetLine(new LineParameter(unitPoint, curveTool_0.CurveParam.StartPoint)
            {
                IsGenerated = true
            }));
            return list;
        }

        private static List<IDrawObject> smethod_6(CurveTool curveTool_0, CurveTool curveTool_1, LoopSetting loopSetting_0, double double_3 = 0.01)
        {
            List<IDrawObject> list = new();
            List<IDrawObject> list2 = new();
            list2.Add(curveTool_1);
            list2.Add(curveTool_0);
            List<IDrawObject> list_ = list2;
            ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
            curveTool_1 = list_[0] as CurveTool;
            curveTool_0 = list_[1] as CurveTool;
            LineTool tangentLineAtGivenAngle = ArcHelper.GetTangentLineAtGivenAngle(curveTool_1, curveTool_1.CurveParam.EndAngle, 5.0);
            LineTool tangentLineAtGivenAngle2 = ArcHelper.GetTangentLineAtGivenAngle(curveTool_0, curveTool_0.CurveParam.StartAngle, 5.0);
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(tangentLineAtGivenAngle, tangentLineAtGivenAngle2, bool_0: true, bool_1: true);
            if (unitPoint.IsNaN)
            {
                return null;
            }
            double num = unitPoint.XWhole;
            double num2 = unitPoint.YWhole;
            double num3 = unitPoint.XWhole;
            double num4 = unitPoint.YWhole;
            UnitPoint unitPoint2 = new(num, num2);
            new UnitPoint(num3, num4);
            double num5;
            if (unitPoint2.EqualsInPrecision(curveTool_0.CurveParam.StartPoint, double_3))
            {
                LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
                num5 = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve.LineParam.Angle - 180.0);
            }
            else
            {
                num5 = ConversionHelper.DegressToRadians(LineHelper.LineAngle(curveTool_0.CurveParam.StartPoint, unitPoint2));
            }
            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(unitPoint2, num5, loopSetting_0.Radius, bool_0: false);
            if (unitPoint2.EqualsInPrecision(curveTool_1.CurveParam.EndPoint, double_3))
            {
                LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: false);
                num5 = ConversionHelper.DegressToRadians(lineSegmentFragmentFromCurve2.LineParam.Angle);
            }
            else
            {
                num5 = ConversionHelper.DegressToRadians(LineHelper.LineAngle(curveTool_1.CurveParam.EndPoint, unitPoint2));
            }
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint2, num5, loopSetting_0.Radius, bool_0: false);
            if (!curveTool_1.CurveParam.EndPoint.Equals(unitPoint2))
            {
                list.Add(LineTool.GetLine(new LineParameter(curveTool_1.CurveParam.EndPoint, unitPoint2)
                {
                    IsGenerated = true
                }));
            }
            list.AddRange(smethod_7(unitPoint2, unitPoint_, unitPoint_2, loopSetting_0));
            if (!curveTool_1.CurveParam.StartPoint.Equals(unitPoint2))
            {
                list.Add(LineTool.GetLine(new LineParameter(unitPoint2, curveTool_0.CurveParam.StartPoint)
                {
                    IsGenerated = true
                }));
            }
            return list;
        }

        private static List<IDrawObject> smethod_7(UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, LoopSetting loopSetting_0)
        {
            List<IDrawObject> list = new();
            if (loopSetting_0.IsArc)
            {
                LineTool line = LineTool.GetLine(new LineParameter(unitPoint_0, unitPoint_1));
                LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint_0, unitPoint_2));
                ArcTool arcTool_ = smethod_9(line, line2, loopSetting_0);
                CurveTool item = ArcHelper.ConvertArcToCurve(arcTool_, bool_0: true);
                List<IDrawObject> list2 = new();
                list2.Add(line2);
                list2.Add(item);
                list2.Add(line);
                List<IDrawObject> list_ = list2;
                ShapeHelper.ArrangeShapesInStartEndFormat(ref list_);
                IDrawObject drawObject = list_.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0 is CurveTool);
                if (drawObject != null)
                {
                    arcTool_ = ArcHelper.ConvertCurveToArc(drawObject as CurveTool, bool_0: true);
                }
                foreach (IDrawObject item2 in list_)
                {
                    item2.OperationMode.Mode = CommonEnums.eOperationMode.Loop;
                    list.Add(item2);
                }
            }
            else
            {
                LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint_0, unitPoint_2));
                line3.OperationMode.Mode = CommonEnums.eOperationMode.Loop;
                list.Add(line3);
                LineTool line4 = LineTool.GetLine(new LineParameter(unitPoint_2, unitPoint_1));
                line4.OperationMode.Mode = CommonEnums.eOperationMode.Loop;
                list.Add(line4);
                LineTool line5 = LineTool.GetLine(new LineParameter(unitPoint_1, unitPoint_0));
                line5.OperationMode.Mode = CommonEnums.eOperationMode.Loop;
                list.Add(line5);
            }
            return list;
        }

        private static ArcTool smethod_9(LineTool lineTool_0, LineTool lineTool_1, LoopSetting loopSetting_0)
        {
            double radius = loopSetting_0.Radius;
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool_0, lineTool_1, bool_0: true, bool_1: true);
            double num = lineTool_0.LineParam.Angle - lineTool_1.LineParam.Angle;
            num %= 360.0;
            if (num < 0.0)
            {
                num = 360.0 + num;
            }
            double num2 = num / 2.0;
            double num3 = PointHelper.Distance(unitPoint, lineTool_1.LineParam.StartPoint);
            double num4 = PointHelper.Distance(unitPoint, lineTool_1.LineParam.EndPoint);
            UnitPoint unitPoint_ = (num3 > num4) ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint;
            double num5 = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle + num2);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint, num5, radius, bool_0: false);
            double num6 = PointHelper.Distance(unitPoint_, unitPoint2);
            UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(unitPoint, num5 + ConversionHelper.DegressToRadians(180.0), radius, bool_0: false);
            double num7 = PointHelper.Distance(unitPoint_, unitPoint3);
            if (num7 < num6)
            {
                unitPoint2 = unitPoint3;
                num5 += ConversionHelper.DegressToRadians(180.0);
            }
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint2, unitPoint));
            double num8 = line.LineParam.Angle + (90.0 - num2);
            double num9 = line.LineParam.Angle - (90.0 - num2);
            UnitPoint unitPoint4 = CircleHelper.PointOnCircleAtAngle(unitPoint2, radius, num8);
            UnitPoint unitPoint5 = CircleHelper.PointOnCircleAtAngle(unitPoint2, radius, num9);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint4, num5, 10.0, bool_0: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint4, p));
            UnitPoint unitPoint6 = LineHelper.FindApparentIntersectPoint(lineTool_1, line2, bool_0: true, bool_1: true);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint5, num5, 10.0, bool_0: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint5, p2));
            UnitPoint unitPoint7 = LineHelper.FindApparentIntersectPoint(lineTool_0, line3, bool_0: true, bool_1: true);
            if (num3 < num4)
            {
                lineTool_1.LineParam.EndPoint = unitPoint6;
            }
            else
            {
                lineTool_1.LineParam.StartPoint = unitPoint6;
            }
            num3 = PointHelper.Distance(unitPoint, lineTool_0.LineParam.StartPoint);
            num4 = PointHelper.Distance(unitPoint, lineTool_0.LineParam.EndPoint);
            if (num3 < num4)
            {
                lineTool_0.LineParam.EndPoint = unitPoint7;
            }
            else
            {
                lineTool_0.LineParam.StartPoint = unitPoint7;
            }
            UnitPoint unitPoint8 = unitPoint6 - unitPoint4;
            unitPoint2 += unitPoint8;
            ArcTool arc = ArcHelper.GetArc(unitPoint2, radius, unitPoint6, unitPoint7);
            UnitPoint arcCenter = arc.ArcParam.ArcCenter;
            double num10 = LineHelper.LineAngle(unitPoint2, arcCenter).Round();
            double num11 = LineHelper.LineAngle(unitPoint, unitPoint2).Round();
            if (Math.Abs(num10 - num11) % 360.0 > 1.0)
            {
                arc = ArcHelper.GetArc(unitPoint2, radius, unitPoint7, unitPoint6);
            }
            return arc;
        }

        public static bool DeleteLoopsAutomaticIncludingBevel(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            bool flag = CanDeleteLoopsFromCloseShape(closeShapeTool_0);
            bool flag2 = CanDeleteLoopsFromCloseShape(closeShapeTool_0.TopBevelCloseShape);
            bool flag3 = CanDeleteLoopsFromCloseShape(closeShapeTool_0.BottomBevelCloseShape);
            if (!flag && !flag2 && !flag3)
            {
                return false;
            }
            bool flag4 = false;
            bool flag5 = false;
            bool flag6 = false;
            if (flag)
            {
                flag4 = DeleteLoopsAutomatic(closeShapeTool_0);
            }
            if (flag2)
            {
                flag5 = DeleteLoopsAutomatic(closeShapeTool_0.TopBevelCloseShape);
            }
            if (flag3)
            {
                flag6 = DeleteLoopsAutomatic(closeShapeTool_0.BottomBevelCloseShape);
            }
            if (!flag4 && !flag5 && !flag6)
            {
                return false;
            }
            return true;
        }

        public static bool DeleteLoopsAutomatic(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0 = BevelCuttingType.Side, CloseShapeTool closeShapeTool_1 = null)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            List<List<IDrawObject>> loops = GetLoops(closeShapeTool_0);
            if (loops != null && loops.Count != 0)
            {
                bool flag = false;
                {
                    foreach (List<IDrawObject> item in loops)
                    {
                        if (item.Count < 3)
                        {
                            continue;
                        }
                        List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                        int num = drawingObjects.IndexOf(item.First());
                        if (num != -1)
                        {
                            int previousIndex = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
                            int num2 = num + item.Count;
                            if (num2 >= drawingObjects.Count)
                            {
                                num2 = 0;
                            }
                            IDrawObject idrawObject_ = drawingObjects[previousIndex];
                            IDrawObject idrawObject_2 = drawingObjects[num2];
                            bool flag2 = (bevelCuttingType_0 != BevelCuttingType.Bottom || closeShapeTool_1 == null) ? smethod_11(closeShapeTool_0, item, idrawObject_, idrawObject_2, num) : smethod_12(bevelCuttingType_0, closeShapeTool_0, item, idrawObject_, idrawObject_2, num, closeShapeTool_1);
                            if (!flag)
                            {
                                flag = flag2;
                            }
                            if (flag2)
                            {
                                closeShapeTool_0.ForceUpdate();
                            }
                        }
                    }
                    return flag;
                }
            }
            return false;
        }

        public static bool DeleteLoopsManually(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, CloseShapeTool closeShapeTool_1 = null)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            int num = drawingObjects.IndexOf(list_0.First());
            if (num == -1)
            {
                return false;
            }
            int previousIndex = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
            int num2 = num + list_0.Count;
            if (num2 >= drawingObjects.Count)
            {
                num2 = 0;
            }
            IDrawObject idrawObject_ = drawingObjects[previousIndex];
            IDrawObject idrawObject_2 = drawingObjects[num2];
            if (bevelCuttingType_0 == BevelCuttingType.Side)
            {
                return smethod_11(closeShapeTool_0, list_0, idrawObject_, idrawObject_2, num);
            }
            return smethod_10(bevelCuttingType_0, closeShapeTool_0, list_0, idrawObject_, idrawObject_2, num, closeShapeTool_1);
        }

        private static bool smethod_10(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, int int_0, CloseShapeTool closeShapeTool_1)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (!ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1))
            {
                int int_1 = drawingObjects.IndexOf(idrawObject_0);
                int int_2 = drawingObjects.IndexOf(idrawObject_1);
                List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawingObjects, int_1, int_2);
                if (objectsBetweenIndexes == null || objectsBetweenIndexes.Count == 0 || objectsBetweenIndexes.Count < 2)
                {
                    return false;
                }
                if (objectsBetweenIndexes.Any((IDrawObject drawObject) => drawObject.ShapeParam.IsReplacementObject))
                {
                    idrawObject_0 = objectsBetweenIndexes.First();
                    idrawObject_1 = objectsBetweenIndexes.Last();
                }
            }
            return smethod_12(bevelCuttingType_0, closeShapeTool_0, list_0, idrawObject_0, idrawObject_1, int_0, closeShapeTool_1);
        }

        private static bool smethod_11(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, int int_0)
        {
            list_0.ForEach((IDrawObject item) =>
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Remove(item);
            });
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_1);
            IDrawObject drawObject = null;
            if (!endPoint.IsConnected(startPoint, CommonConstants.MeetTolerance))
            {
                drawObject = smethod_14(idrawObject_0, idrawObject_1, list_0);
                if (drawObject == null)
                {
                    return false;
                }
                if (!drawObject.ShapeParam.Points.First().IsEqual(drawObject.ShapeParam.Points.Last()))
                {
                    IDrawObject drawObject2 = list_0.First();
                    drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject2.ShapeParam.Bevel);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Insert(int_0, drawObject);
                    drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode);
                }
            }
            return true;
        }

        private static bool smethod_12(BevelCuttingType bevelCuttingType_0, CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, int int_0, CloseShapeTool closeShapeTool_1)
        {
            list_0.ForEach((IDrawObject item) =>
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Remove(item);
            });
            if (bevelCuttingType_0 == BevelCuttingType.Bottom && closeShapeTool_1 == null)
            {
                return false;
            }
            if (!closeShapeTool_0.CloseShapeParam.DrawingObjects.Any())
            {
                return true;
            }
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_1);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            IDrawObject drawObject = null;
            OffsetShape offsetShape = new();
            offsetShape.KeepOriginalShape = true;
            offsetShape.OffsetBy = (bevelCuttingType_0 == BevelCuttingType.Bottom) ? idrawObject_0.ShapeParam.Bevel.BottomOffsetValue : idrawObject_0.ShapeParam.Bevel.TopOffsetValue;
            offsetShape.OffsetInside = bevelCuttingType_0 != BevelCuttingType.Bottom;
            OffsetShape offsetShape_ = offsetShape;
            if (!endPoint.IsConnected(startPoint, CommonConstants.MeetTolerance))
            {
                drawObject = smethod_16(bevelCuttingType_0, idrawObject_0, idrawObject_1, offsetShape_, direction, closeShapeTool_1);
                if (drawObject == null)
                {
                    return false;
                }
                if (!drawObject.ShapeParam.Points.First().IsEqual(drawObject.ShapeParam.Points.Last()))
                {
                    IDrawObject drawObject2 = list_0.First();
                    drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject2.ShapeParam.Bevel);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Insert(int_0, drawObject);
                    drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode);
                }
            }
            return true;
        }

        private static IDrawObject smethod_14(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0)
        {
            List<IDrawObject> list = smethod_15(idrawObject_0, idrawObject_1, list_0);
            if (list.Count > 2)
            {
                return list[1];
            }
            return null;
        }

        private static List<IDrawObject> smethod_15(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0)
        {
            List<IDrawObject> list = new();
            LineTool lineTool = list_0.FirstOrDefault() as LineTool;
            LineTool lineTool2 = list_0.LastOrDefault() as LineTool;
            if (lineTool != null && lineTool2 != null)
            {
                Class1525 @class = smethod_21(lineTool, idrawObject_0);
                if (!@class.Boolean_0)
                {
                    @class.bool_0 = true;
                    @class = smethod_21(lineTool, idrawObject_1);
                }
                Class1525 class2 = smethod_21(lineTool2, idrawObject_1);
                if (!class2.Boolean_0)
                {
                    class2.bool_0 = true;
                    class2 = smethod_21(lineTool2, idrawObject_0);
                }
                UnitPoint unitPoint = UnitPoint.Empty;
                UnitPoint endPoint = UnitPoint.Empty;
                LineTool line2;
                if (!@class.bool_0)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(@class.UnitPoint_0, @class.UnitPoint_1));
                    line2 = LineTool.GetLine(new LineParameter(line.LineParam.StartPoint, HitUtil.LineEndpointFloating(line.LineParam.StartPoint, ConversionHelper.DegressToRadians(line.LineParam.Angle - 90.0), 1.0, bool_0: false)));
                    unitPoint = line.LineParam.StartPoint;
                }
                else
                {
                    LineTool line3 = LineTool.GetLine(new LineParameter(@class.UnitPoint_0, @class.UnitPoint_1));
                    line2 = LineTool.GetLine(new LineParameter(line3.LineParam.StartPoint, HitUtil.LineEndpointFloating(line3.LineParam.StartPoint, ConversionHelper.DegressToRadians(line3.LineParam.Angle + 90.0), 1.0, bool_0: false)));
                    endPoint = line3.LineParam.StartPoint;
                }
                LineTool line5;
                if (!class2.bool_0)
                {
                    LineTool line4 = LineTool.GetLine(new LineParameter(class2.UnitPoint_0, class2.UnitPoint_1));
                    line5 = LineTool.GetLine(new LineParameter(line4.LineParam.StartPoint, HitUtil.LineEndpointFloating(line4.LineParam.StartPoint, ConversionHelper.DegressToRadians(line4.LineParam.Angle + 90.0), 1.0, bool_0: false)));
                    endPoint = line4.LineParam.StartPoint;
                }
                else
                {
                    LineTool line6 = LineTool.GetLine(new LineParameter(class2.UnitPoint_0, class2.UnitPoint_1));
                    line5 = LineTool.GetLine(new LineParameter(line6.LineParam.StartPoint, HitUtil.LineEndpointFloating(line6.LineParam.StartPoint, ConversionHelper.DegressToRadians(line6.LineParam.Angle - 90.0), 1.0, bool_0: false)));
                    unitPoint = line6.LineParam.StartPoint;
                }
                UnitPoint unitPoint_ = UnitPoint.Empty;
                if (!LineHelper.LinesIntersect(line2.LineParam.StartPoint, line2.LineParam.EndPoint, line5.LineParam.StartPoint, line5.LineParam.EndPoint, ref unitPoint_, bool_0: true, bool_1: true))
                {
                    return list;
                }
                double value = PointHelper.Distance(unitPoint_, unitPoint);
                value = Math.Round(value, 6);
                CurveParameter curveParameter = new(unitPoint_, value, unitPoint, endPoint, CommonEnums.eArc3PDirection.kCW);
                curveParameter.IsGenerated = true;
                CurveParameter shapeParam = curveParameter;
                CurveTool item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam) as CurveTool;
                list.Add(idrawObject_0);
                list.Add(item);
                list.Add(idrawObject_1);
                return list;
            }
            return list;
        }

        private static IDrawObject smethod_16(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, OffsetShape offsetShape_0, CommonEnums.eArc3PDirection eArc3PDirection_0, CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list = ConnectCloseShapeV2(bevelCuttingType_0, idrawObject_0, idrawObject_1, offsetShape_0, eArc3PDirection_0, closeShapeTool_0);
            if (list.Count > 2)
            {
                return list[1];
            }
            return null;
        }

        public static List<IDrawObject> ConnectCloseShapeV2(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, OffsetShape offsetShape_0, CommonEnums.eArc3PDirection eArc3PDirection_0, CloseShapeTool closeShapeTool_0)
        {
            IDrawObject drawObject = idrawObject_1;
            IDrawObject drawObject2 = idrawObject_0;
            if (closeShapeTool_0 != null && (bevelCuttingType_0 == BevelCuttingType.Bottom || bevelCuttingType_0 == BevelCuttingType.Side))
            {
                List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                drawObject = drawingObjects.First((IDrawObject drawObject4) => drawObject4.Id.Equals(idrawObject_1.Id)).CloneDrawingObjectWithSameId();
                drawObject2 = drawingObjects.First((IDrawObject drawObject4) => drawObject4.Id.Equals(idrawObject_0.Id)).CloneDrawingObjectWithSameId();
                if (drawObject is ArcTool)
                {
                    drawObject = ArcHelper.ConvertArcToCurve(drawObject as ArcTool);
                }
                if (drawObject2 is ArcTool)
                {
                    drawObject2 = ArcHelper.ConvertArcToCurve(drawObject2 as ArcTool);
                }
            }
            List<IDrawObject> list = new();
            IDrawObject drawObject3 = null;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                LineTool lineTool_ = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_0.ShapeParam);
                LineTool lineTool_2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_1.ShapeParam);
                UnitPoint unitPoint_ = smethod_17(drawObject2 as LineTool, drawObject as LineTool);
                list = ShapeHelper.MeetLines(lineTool_, lineTool_2, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, unitPoint_, eArc3PDirection_0);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
            {
                LineTool lineTool_3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_0.ShapeParam);
                CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_1.ShapeParam);
                UnitPoint unitPoint_2 = smethod_18(drawObject2 as LineTool, drawObject as CurveTool);
                list = ShapeHelper.MeetLineCurve(lineTool_3, curveTool_, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, unitPoint_2, eArc3PDirection_0);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                CurveTool curveTool_2 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_0.ShapeParam);
                LineTool lineTool_4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, idrawObject_1.ShapeParam);
                UnitPoint unitPoint_3 = smethod_19(drawObject2 as CurveTool, drawObject as LineTool);
                list = (drawObject3 == null) ? ShapeHelper.MeetCurveLine(curveTool_2, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, unitPoint_3, eArc3PDirection_0) : ShapeHelper.MeetCurveLine(drawObject3 as CurveTool, lineTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, unitPoint_3, eArc3PDirection_0);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
            {
                CurveTool curveTool_3 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_0.ShapeParam);
                CurveTool curveTool_4 = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, idrawObject_1.ShapeParam);
                UnitPoint unitPoint_4 = smethod_20(drawObject2 as CurveTool, drawObject as CurveTool);
                list = ShapeHelper.MeetCurveCurve(curveTool_3, curveTool_4, offsetShape_0.OffsetBy, offsetShape_0.OffsetInside, unitPoint_4, eArc3PDirection_0);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle && idrawObject_1.ObjectType == CommonEnums.eShape.Circle)
            {
                if (list == null)
                {
                    list = new List<IDrawObject>();
                }
                list.Add(idrawObject_0);
                list.Add(idrawObject_1);
            }
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            drawObject3 = list.Last();
            return list;
        }

        private static UnitPoint smethod_17(LineTool lineTool_0, LineTool lineTool_1)
        {
            if (lineTool_1 != null && lineTool_0 != null)
            {
                UnitPoint result = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
                if (result.IsNaN)
                {
                    return UnitPoint.Null;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        private static UnitPoint smethod_18(LineTool lineTool_0, CurveTool curveTool_0)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            if (lineTool_0 != null && curveTool_0 != null)
            {
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_, ref unitPoint_2, bool_0: false) == 0)
                {
                    return UnitPoint.Null;
                }
                return unitPoint_;
            }
            return UnitPoint.Null;
        }

        private static UnitPoint smethod_19(CurveTool curveTool_0, LineTool lineTool_0)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            if (curveTool_0 != null && lineTool_0 != null)
            {
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_, ref unitPoint_2, bool_0: false) == 0)
                {
                    return UnitPoint.Null;
                }
                return unitPoint_;
            }
            return UnitPoint.Null;
        }

        private static UnitPoint smethod_20(CurveTool curveTool_0, CurveTool curveTool_1)
        {
            if (curveTool_0 != null && curveTool_1 != null)
            {
                UnitPoint iP = UnitPoint.Empty;
                UnitPoint iP2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveCurveIntersection(curveTool_0.CurveParam, curveTool_1.CurveParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2) == 0)
                {
                    return UnitPoint.Null;
                }
                return iP;
            }
            return UnitPoint.Null;
        }

        private static Class1525 smethod_21(LineTool lineTool_0, IDrawObject idrawObject_0)
        {
            Class1525 @class = new();
            @class.Boolean_0 = false;
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = idrawObject_0 as CurveTool;
                        if (lineTool_0.LineParam.StartPoint.IsEqual(curveTool.CurveParam.EndPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.StartPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.EndPoint;
                        }
                        else if (lineTool_0.LineParam.StartPoint.IsEqual(curveTool.CurveParam.StartPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.StartPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.EndPoint;
                        }
                        else if (lineTool_0.LineParam.EndPoint.IsEqual(curveTool.CurveParam.EndPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.EndPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.StartPoint;
                        }
                        else if (lineTool_0.LineParam.EndPoint.IsEqual(curveTool.CurveParam.StartPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.EndPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.StartPoint;
                        }
                        break;
                    }
                case CommonEnums.eShape.Line:
                    {
                        LineTool lineTool = idrawObject_0 as LineTool;
                        if (lineTool_0.LineParam.StartPoint.IsEqual(lineTool.LineParam.EndPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.StartPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.EndPoint;
                        }
                        else if (lineTool_0.LineParam.StartPoint.IsEqual(lineTool.LineParam.StartPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.StartPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.EndPoint;
                        }
                        else if (lineTool_0.LineParam.EndPoint.IsEqual(lineTool.LineParam.EndPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.EndPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.StartPoint;
                        }
                        else if (lineTool_0.LineParam.EndPoint.IsEqual(lineTool.LineParam.StartPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.EndPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.StartPoint;
                        }
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    {
                        ArcTool arcTool = idrawObject_0 as ArcTool;
                        if (lineTool_0.LineParam.StartPoint.IsEqual(arcTool.ArcParam.EndPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.StartPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.EndPoint;
                        }
                        else if (lineTool_0.LineParam.StartPoint.IsEqual(arcTool.ArcParam.StartPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.StartPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.EndPoint;
                        }
                        else if (lineTool_0.LineParam.EndPoint.IsEqual(arcTool.ArcParam.EndPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.EndPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.StartPoint;
                        }
                        else if (lineTool_0.LineParam.EndPoint.IsEqual(arcTool.ArcParam.StartPoint))
                        {
                            @class.Boolean_0 = true;
                            @class.UnitPoint_0 = lineTool_0.LineParam.EndPoint;
                            @class.UnitPoint_1 = lineTool_0.LineParam.StartPoint;
                        }
                        break;
                    }
            }
            return @class;
        }

        internal static bool smethod_22(List<CloseShapeTool> list_0, CloseShapeTool closeShapeTool_0)
        {
            foreach (CloseShapeTool item in list_0)
            {
                IEnumerable<IDrawObject> enumerable = (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count > 3) ? closeShapeTool_0.CloseShapeParam.DrawingObjects.Skip(1).Take(3) : closeShapeTool_0.CloseShapeParam.DrawingObjects;
                foreach (IDrawObject item2 in enumerable)
                {
                    if (item.IsPointInside(item2.ShapeParam.Points.First()) && item.IsPointInside(item2.ShapeParam.Points.Last()))
                    {
                        return true;
                    }
                }
                foreach (IDrawObject drawingObject in item.CloseShapeParam.DrawingObjects)
                {
                    foreach (IDrawObject drawingObject2 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                    {
                        bool flag = false;
                        if (drawingObject.ObjectType == CommonEnums.eShape.Line && drawingObject2.ObjectType == CommonEnums.eShape.Line)
                        {
                            flag = IntersectionHelper.LineLineIntersectionOrConnected(drawingObject.ShapeParam as LineParameter, drawingObject2.ShapeParam as LineParameter);
                        }
                        else if (drawingObject.ObjectType == CommonEnums.eShape.Line && drawingObject2.ObjectType == CommonEnums.eShape.Arc)
                        {
                            flag = IntersectionHelper.LineCurveIntersectionOrConnected(drawingObject.ShapeParam as LineParameter, (drawingObject2.ShapeParam as ArcParameter).GetCurveParameter());
                        }
                        else if (drawingObject.ObjectType == CommonEnums.eShape.Line && drawingObject2.ObjectType == CommonEnums.eShape.Curve)
                        {
                            flag = IntersectionHelper.LineCurveIntersectionOrConnected(drawingObject.ShapeParam as LineParameter, drawingObject2.ShapeParam as CurveParameter);
                        }
                        else if (drawingObject.ObjectType == CommonEnums.eShape.Arc && drawingObject2.ObjectType == CommonEnums.eShape.Line)
                        {
                            flag = IntersectionHelper.LineCurveIntersectionOrConnected(drawingObject2.ShapeParam as LineParameter, (drawingObject.ShapeParam as ArcParameter).GetCurveParameter());
                        }
                        else if (drawingObject.ObjectType == CommonEnums.eShape.Arc && drawingObject2.ObjectType == CommonEnums.eShape.Arc)
                        {
                            flag = IntersectionHelper.CurveCurveIntersectionOrConnected((drawingObject.ShapeParam as ArcParameter).GetCurveParameter(), (drawingObject2.ShapeParam as ArcParameter).GetCurveParameter());
                        }
                        else if (drawingObject.ObjectType == CommonEnums.eShape.Arc && drawingObject2.ObjectType == CommonEnums.eShape.Curve)
                        {
                            flag = IntersectionHelper.CurveCurveIntersectionOrConnected((drawingObject.ShapeParam as ArcParameter).GetCurveParameter(), drawingObject2.ShapeParam as CurveParameter);
                        }
                        else if (drawingObject.ObjectType == CommonEnums.eShape.Curve && drawingObject2.ObjectType == CommonEnums.eShape.Line)
                        {
                            flag = IntersectionHelper.LineCurveIntersectionOrConnected(drawingObject2.ShapeParam as LineParameter, drawingObject.ShapeParam as CurveParameter);
                        }
                        else if (drawingObject.ObjectType == CommonEnums.eShape.Curve && drawingObject2.ObjectType == CommonEnums.eShape.Arc)
                        {
                            flag = IntersectionHelper.CurveCurveIntersectionOrConnected(drawingObject.ShapeParam as CurveParameter, (drawingObject2.ShapeParam as ArcParameter).GetCurveParameter());
                        }
                        else if (drawingObject.ObjectType == CommonEnums.eShape.Curve && drawingObject2.ObjectType == CommonEnums.eShape.Curve)
                        {
                            flag = IntersectionHelper.CurveCurveIntersectionOrConnected(drawingObject.ShapeParam as CurveParameter, drawingObject2.ShapeParam as CurveParameter);
                        }
                        if (flag)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private static bool smethod_24(List<Class1527> list_0, CloseShapeTool closeShapeTool_0)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = new();
            manualNestingCollisionResult.IntersectionResult = IntersectionDetectionHelper.IntersectionResult.NoIntersection;
            ManualNestingCollisionResult manualNestingCollisionResult2 = manualNestingCollisionResult;
            bool flag = false;
            bool flag2 = false;
            for (int i = 0; i < list_0.Count; i++)
            {
                Class1527 @class = list_0[i];
                if (@class == null)
                {
                    continue;
                }
                for (int j = 0; j < @class.List_0.Count; j++)
                {
                    Class1526 class2 = @class.List_0[j];
                    if (class2 != null)
                    {
                        manualNestingCollisionResult2 = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(class2.CloseShapeTool_0, closeShapeTool_0, class2.Boolean_0, bool_1: false);
                        if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside)
                {
                    continue;
                }
                for (int k = 0; k < @class.List_1.Count; k++)
                {
                    Class1526 class3 = @class.List_1[k];
                    if (class3 == null)
                    {
                        continue;
                    }
                    manualNestingCollisionResult2 = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(class3.CloseShapeTool_0, closeShapeTool_0, class3.Boolean_0, bool_1: false);
                    if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        if (manualNestingCollisionResult2.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside)
                        {
                            flag = false;
                            flag2 = true;
                        }
                        break;
                    }
                }
            }
            if (flag)
            {
                return true;
            }
            List<IDrawObject> list_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).ToList();
            for (int num = 0; num < list_0.Count; num++)
            {
                Class1527 class4 = list_0[num];
                if (class4 == null)
                {
                    continue;
                }
                if (!flag2)
                {
                    for (int num2 = 0; num2 < class4.List_0.Count; num2++)
                    {
                        Class1526 class5 = class4.List_0[num2];
                        if (class5 != null && smethod_25(class5.CloseShapeTool_0, list_1))
                        {
                            return true;
                        }
                    }
                    continue;
                }
                for (int num3 = 0; num3 < class4.List_1.Count; num3++)
                {
                    Class1526 class6 = class4.List_1[num3];
                    if (class6 != null && smethod_25(class6.CloseShapeTool_0, list_1))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool smethod_25(CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0)
        {
            if (closeShapeTool_0 != null && list_0 != null)
            {
                foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                {
                    if (drawingObject.ObjectType != CommonEnums.eShape.Line)
                    {
                        continue;
                    }
                    foreach (IDrawObject item in list_0)
                    {
                        if (!((item as LineTool).LineParam.Length < 0.001))
                        {
                            CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping((drawingObject as LineTool).LineParam, (item as LineTool).LineParam);
                            if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            return false;
        }

        private static bool smethod_26(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            List<IDrawObject> list = list_0.CloneWithSameId();
            List<IDrawObject> list2 = list_1.CloneWithSameId();
            foreach (IDrawObject item in list)
            {
                foreach (IDrawObject item2 in list2)
                {
                    if (item2.Id == idrawObject_0.Id || item2.Id == idrawObject_1.Id)
                    {
                        continue;
                    }
                    CollisionStatus collisionStatus = IntersectionHelper.CheckIntersection(item, item2);
                    if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection || collisionStatus.Intersection == CollisionStatus.IntersectionStatus.IsInside)
                    {
                        if (ShapeHelper.IsObjectsConnected(item, item2))
                        {
                            return false;
                        }
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool smethod_27(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                return smethod_28(idrawObject_0 as LineTool, idrawObject_1 as LineTool);
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
            {
                return smethod_29(idrawObject_0 as LineTool, idrawObject_1 as CurveTool);
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
            {
                CurveTool curveTool_ = ArcHelper.ConvertArcToCurve(idrawObject_1 as ArcTool, bool_0: true);
                return smethod_29(idrawObject_0 as LineTool, curveTool_);
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                return smethod_30(idrawObject_0 as CurveTool, idrawObject_1 as LineTool);
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                CurveTool curveTool_2 = ArcHelper.ConvertArcToCurve(idrawObject_0 as ArcTool, bool_0: true);
                return smethod_30(curveTool_2, idrawObject_1 as LineTool);
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
            {
                return smethod_31(idrawObject_0 as CurveTool, idrawObject_1 as CurveTool);
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc && idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
            {
                CurveTool curveTool_3 = ArcHelper.ConvertArcToCurve(idrawObject_0 as ArcTool, bool_0: true);
                CurveTool curveTool_4 = ArcHelper.ConvertArcToCurve(idrawObject_1 as ArcTool, bool_0: true);
                return smethod_31(curveTool_3, curveTool_4);
            }
            return false;
        }

        private static bool smethod_28(LineTool lineTool_0, LineTool lineTool_1)
        {
            LineTool lineTool_2 = lineTool_0.Clone() as LineTool;
            LineTool lineTool_3 = lineTool_1.Clone() as LineTool;
            double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool_2, lineTool_3);
            return angleBetweenLines <= 160.0;
        }

        private static bool smethod_29(LineTool lineTool_0, CurveTool curveTool_0)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
            return smethod_28(lineTool_0, lineSegmentFragmentFromCurve);
        }

        private static bool smethod_30(CurveTool curveTool_0, LineTool lineTool_0)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
            return smethod_28(lineSegmentFragmentFromCurve, lineTool_0);
        }

        private static bool smethod_31(CurveTool curveTool_0, CurveTool curveTool_1)
        {
            LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
            LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: true);
            return smethod_28(lineSegmentFragmentFromCurve, lineSegmentFragmentFromCurve2);
        }

        private static bool smethod_32(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Cutting && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider)
            {
                return false;
            }
            return true;
        }

        public static List<List<IDrawObject>> GetLoops(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            return GetLoops(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        public static List<List<IDrawObject>> GetLoops(List<IDrawObject> list_0)
        {
            List<List<IDrawObject>> list = new();
            List<IDrawObject> list2 = new();
            foreach (IDrawObject item in list_0)
            {
                if (item.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                {
                    list2.Add(item);
                }
                else if (list2.Count > 0)
                {
                    list.Add(list2.ToList());
                    list2.Clear();
                }
            }
            if (list2.Count > 0)
            {
                list.Add(list2.ToList());
                list2.Clear();
            }
            return list;
        }

        public static List<IDrawObject> GetLoop(List<IDrawObject> list_0, string string_0)
        {
            return list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop && idrawObject_0.LoopId == string_0).ToList();
        }

        public static List<List<IDrawObject>> GetConnectedLoops(List<List<IDrawObject>> list_0, IDrawObject idrawObject_0)
        {
            if (list_0 == null)
            {
                return null;
            }
            List<List<IDrawObject>> list = new();
            foreach (List<IDrawObject> item in list_0)
            {
                IDrawObject idrawObject_1 = item.First();
                bool flag;
                if (!(flag = ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1, CommonConstants.MeetTolerance)))
                {
                    IDrawObject idrawObject_2 = item.Last();
                    flag = ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_2, CommonConstants.MeetTolerance);
                }
                if (flag)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        public static List<IDrawObject> GetClickedLoop(CamCanvas wpfcamCanvas_0, List<List<IDrawObject>> list_0, UnitPoint unitPoint_0)
        {
            if (wpfcamCanvas_0 == null)
            {
                return null;
            }
            if (list_0 != null && list_0.Count != 0)
            {
                double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth() / 2.0;
                foreach (List<IDrawObject> item in list_0)
                {
                    List<IDrawObject> list = new();
                    list.AddRange(item);
                    if (!wpfcamCanvas_0.ConfigurationSettings.CuttingOffset.EqualsInPrecision4(0.0) && list.Count == 5)
                    {
                        list.Remove(list.First());
                        list.Remove(list.Last());
                    }
                    CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list);
                    if (closeShapeTool != null && closeShapeTool.IsPointOnOrInside(unitPoint_0, bool_0: false, num))
                    {
                        return item;
                    }
                }
                return null;
            }
            return null;
        }

        private static List<Class1527> smethod_34(List<CAMShapeTool> list_0)
        {
            List<Class1527> list = new();
            if (list_0 == null)
            {
                return list;
            }
            for (int i = 0; i < list_0.Count; i++)
            {
                Class1527 @class = smethod_35(list_0[i]);
                if (@class != null)
                {
                    list.Add(@class);
                }
            }
            return list;
        }

        private static Class1527 smethod_35(CAMShapeTool camshapeTool_0)
        {
            Class1527 @class = new();
            List<Class1526> list = smethod_36(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
            if (list != null && list.Count > 0)
            {
                @class.List_0.AddRange(list);
            }
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
            for (int i = 0; i < closedShapeInnerObjects.Count; i++)
            {
                List<Class1526> list2 = smethod_36(closedShapeInnerObjects[i]);
                if (list2 != null && list2.Count > 0)
                {
                    @class.List_1.AddRange(list2);
                }
            }
            return @class;
        }

        private static List<Class1526> smethod_36(CloseShapeTool closeShapeTool_0)
        {
            List<Class1526> list = new();
            if (BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom))
            {
                if (BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0))
                {
                    list.Add(new Class1526
                    {
                        CloseShapeTool_0 = closeShapeTool_0.BottomBevelCloseShape,
                        Boolean_0 = true
                    });
                    list.Add(new Class1526
                    {
                        CloseShapeTool_0 = closeShapeTool_0,
                        Boolean_0 = false
                    });
                }
                else
                {
                    list.Add(new Class1526
                    {
                        CloseShapeTool_0 = closeShapeTool_0.BottomBevelCloseShape,
                        Boolean_0 = false
                    });
                }
            }
            else
            {
                list.Add(new Class1526
                {
                    CloseShapeTool_0 = closeShapeTool_0,
                    Boolean_0 = false
                });
            }
            return list;
        }

        public static bool IsToolPathExist(CamCanvas wpfcamCanvas_0)
        {
            if (wpfcamCanvas_0 == null)
            {
                return false;
            }
            List<CAMShapeTool> list_ = wpfcamCanvas_0.DataModel.SelectedObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).OfType<CAMShapeTool>().ToList();
            return IsToolPathExist(list_, wpfcamCanvas_0.ToolPath);
        }

        public static bool IsToolPathExist(List<CAMShapeTool> list_0, ToolPath toolPath_0)
        {
            if (list_0 == null)
            {
                return false;
            }
            foreach (CAMShapeTool item in list_0)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
                if (LeadHelper.smethod_43(closedShapeOuterLayer))
                {
                    if (toolPath_0.FindLeadPointIndexByCloseShapeID(closedShapeOuterLayer.Id, BevelCuttingType.Side) != -1)
                    {
                        return true;
                    }
                    continue;
                }
                int num = toolPath_0.FindLeadPointIndexByCloseShapeID(closedShapeOuterLayer.Id, BevelCuttingType.Side);
                if (num == -1)
                {
                    if (!BevelShapeHelper.HasBevelCloseShape(closedShapeOuterLayer, BevelCuttingType.Top) || toolPath_0.FindLeadPointIndexByCloseShapeID(closedShapeOuterLayer.TopBevelCloseShape.Id, BevelCuttingType.Top) == -1)
                    {
                        if (BevelShapeHelper.HasBevelCloseShape(closedShapeOuterLayer, BevelCuttingType.Bottom) && toolPath_0.FindLeadPointIndexByCloseShapeID(closedShapeOuterLayer.BottomBevelCloseShape.Id, BevelCuttingType.Bottom) != -1)
                        {
                            return true;
                        }
                        continue;
                    }
                    return true;
                }
                return true;
            }
            return false;
        }

        public static bool HasLoops(CloseShapeTool closeShapeTool_0)
        {
            return HasLoops(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        public static bool HasLoops(List<IDrawObject> list_0)
        {
            return list_0.OfType<LineTool>().Any((LineTool lineTool_0) => lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
        }

        public static bool CanDeleteLoopsFromCloseShape(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            if (!closeShapeTool_0.IsOuterShape)
            {
                return false;
            }
            if (!HasLoops(closeShapeTool_0))
            {
                return false;
            }
            return true;
        }

        public static bool CanDeleteLoopsFromLeadPoint(SelectedLeadPoint selectedLeadPoint_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return false;
            }
            if (!(selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape)
            {
                return false;
            }
            if (selectedLeadPoint_0.LeadPoint is BevelCloseShapeLeadPoint)
            {
                return HasLoops(selectedLeadPoint_0.ChildLeadPoint.DrawObjects);
            }
            if (!(selectedLeadPoint_0.LeadPoint is LastCutCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is MicroJointCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint))
            {
                return HasLoops(selectedLeadPoint_0.LeadPoint.DrawObjects);
            }
            return HasLoops(selectedLeadPoint_0.ChildLeadPoint.DrawObjects);
        }

        public static bool CanGenerateLoopsOnBevel(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            if (!BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, bevelCuttingType_0))
            {
                return false;
            }
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, bevelCuttingType_0);
            }
            if (flag)
            {
                return BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(closeShapeTool_0, bevelCuttingType_0);
            }
            return true;
        }

        public static bool CanModifyLoopsOfLeadPoint(SelectedLeadPoint selectedLeadPoint_0)
        {
            if (selectedLeadPoint_0 == null)
            {
                return false;
            }
            if (!(selectedLeadPoint_0.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape)
            {
                return false;
            }
            if (selectedLeadPoint_0.LeadPoint is BevelCloseShapeLeadPoint)
            {
                return HasLoops(selectedLeadPoint_0.ChildLeadPoint.DrawObjects);
            }
            if (!(selectedLeadPoint_0.LeadPoint is LastCutCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is MicroJointCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint))
            {
                return HasLoops(selectedLeadPoint_0.LeadPoint.DrawObjects);
            }
            return HasLoops(selectedLeadPoint_0.ChildLeadPoint.DrawObjects);
        }

        private static bool smethod_37(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0 != null && idrawObject_1 != null)
            {
                if (idrawObject_0.ShapeParam.IsReplacementObject && !idrawObject_1.ShapeParam.IsReplacementObject)
                {
                    return false;
                }
                if (!idrawObject_0.ShapeParam.IsReplacementObject && idrawObject_1.ShapeParam.IsReplacementObject)
                {
                    return false;
                }
                if (idrawObject_0 == idrawObject_1)
                {
                    return false;
                }
                return true;
            }
            return false;
        }

        internal static void smethod_38(SelectedLeadPoint selectedLeadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            if (selectedLeadPoint_0 == null || closeShapeTool_0 == null)
            {
                return;
            }
            if (!(selectedLeadPoint_0.LeadPoint is BevelCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is LastCutCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is MicroJointCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint))
            {
                selectedLeadPoint_0.LeadPoint.DrawObjects.Clear();
                selectedLeadPoint_0.LeadPoint.DrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                return;
            }
            List<IDrawObject> list;
            if (selectedLeadPoint_0.ChildLeadPoint.Type != BevelCuttingType.Side)
            {
                bool isOuterShape = (selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                if (selectedLeadPoint_0.LeadPoint is BevelCloseShapeLeadPoint && closeShapeTool_0.CloseShapeParam.DrawingObjects.IsNullOrEmpty())
                {
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = selectedLeadPoint_0.LeadPoint as BevelCloseShapeLeadPoint;
                    bevelCloseShapeLeadPoint.BevelLeadPoints.Remove(selectedLeadPoint_0.ChildLeadPoint as BevelLeadPoint);
                    return;
                }
                bool bool_;
                if (!(bool_ = BevelShapeHelper.IsBevelAppliedOnEdges(selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool)))
                {
                    bool_ = BevelShapeHelper.IsBevelExistOnEdgesOnly(selectedLeadPoint_0.LeadPoint.OriginalDrawObject as CloseShapeTool, selectedLeadPoint_0.ChildLeadPoint.Type);
                }
                bool bool_2 = false;
                list = CAxisHelper.CalculateCAxis(closeShapeTool_0.CloseShapeParam.DrawingObjects, selectedLeadPoint_0.ChildLeadPoint.Type, isOuterShape, selectedLeadPoint_0.LeadPoint.CuttingDirection, ref bool_2, bool_);
            }
            else
            {
                list = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            }
            selectedLeadPoint_0.ChildLeadPoint.DrawObjects.Clear();
            selectedLeadPoint_0.ChildLeadPoint.DrawObjects.AddRange(list);
        }

        internal static void smethod_39(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_0 = true)
        {
            if (leadPoint_0 == null)
            {
                return;
            }
            List<IDrawObject> list;
            if (bevelCuttingType_0 != BevelCuttingType.Side)
            {
                if (bool_0)
                {
                    bool isOuterShape = (leadPoint_0.OriginalDrawObject as CloseShapeTool).IsOuterShape;
                    if (!BevelShapeHelper.IsBevelAppliedOnEdges(leadPoint_0.OriginalDrawObject as CloseShapeTool))
                    {
                        BevelShapeHelper.IsBevelExistOnEdgesOnly(leadPoint_0.OriginalDrawObject as CloseShapeTool, bevelCuttingType_0);
                    }
                    bool bool_1 = false;
                    list = CAxisHelper.CalculateCAxis(closeShapeTool_0.CloseShapeParam.DrawingObjects, bevelCuttingType_0, isOuterShape, leadPoint_0.CuttingDirection, ref bool_1);
                }
                else
                {
                    list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
                }
            }
            else
            {
                list = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            }
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list);
        }

        internal static bool smethod_40(SelectedLeadPoint selectedLeadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            if (selectedLeadPoint_0 != null && closeShapeTool_0 != null)
            {
                if (!(selectedLeadPoint_0.LeadPoint is BevelCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is LastCutCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint) && !(selectedLeadPoint_0.LeadPoint is MicroJointCloseShapeLeadPoint))
                {
                    return smethod_41(selectedLeadPoint_0.LeadPoint, closeShapeTool_0);
                }
                return smethod_41(selectedLeadPoint_0.ChildLeadPoint, closeShapeTool_0);
            }
            return false;
        }

        internal static bool smethod_41(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            if (leadPoint_0 != null && closeShapeTool_0 != null)
            {
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShapeTool_0);
                if (loopDetails != null && loopDetails.Count != 0)
                {
                    foreach (LoopDetails item in loopDetails)
                    {
                        if (!smethod_42(item, leadPoint_0))
                        {
                            return false;
                        }
                    }
                    return true;
                }
                return false;
            }
            return false;
        }

        internal static bool smethod_42(LoopDetails loopDetails_0, LeadPoint leadPoint_0)
        {
            if (loopDetails_0 != null && leadPoint_0 != null)
            {
                if (leadPoint_0.IsLiloPointOnShapeDifferent)
                {
                    if (loopDetails_0.MeetPoint.EqualsInPrecision4(leadPoint_0.LiPointOnShape))
                    {
                        return false;
                    }
                    if (loopDetails_0.MeetPoint.EqualsInPrecision4(leadPoint_0.LoPointOnShape))
                    {
                        return false;
                    }
                }
                else if (loopDetails_0.MeetPoint.EqualsInPrecision4(leadPoint_0.LiloPointOnShape))
                {
                    return false;
                }
                return true;
            }
            return false;
        }

        internal static void smethod_43(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return;
            }
            if (leadPoint_0 is MicroJointCloseShapeLeadPoint)
            {
                MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = leadPoint_0 as MicroJointCloseShapeLeadPoint;
                if (microJointCloseShapeLeadPoint.MicroJointLeadPoints != null && microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count != 0)
                {
                    CloseShapeTool closeShapeTool_ = MicroJointHelper.smethod_5(microJointCloseShapeLeadPoint, bool_0: true);
                    smethod_44(closeShapeTool_, microJointCloseShapeLeadPoint.MicroJointLeadPoints.Cast<LeadPoint>().ToList());
                }
            }
            else if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                if (cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints != null && cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count != 0)
                {
                    CloseShapeTool closeShapeTool_2 = CutEdgeNotCutEdgeHelper.smethod_20(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                    smethod_44(closeShapeTool_2, cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Cast<LeadPoint>().ToList());
                }
            }
        }

        private static void smethod_44(CloseShapeTool closeShapeTool_0, List<LeadPoint> list_0)
        {
            if (closeShapeTool_0 == null || !HasLoops(closeShapeTool_0))
            {
                return;
            }
            if (DeleteLoopsAutomatic(closeShapeTool_0) && BevelShapeHelper.HasBevelParameters(closeShapeTool_0))
            {
                GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_0);
            }
            foreach (LeadPoint item3 in list_0)
            {
                if (!HasLoops(item3.DrawObjects) || !(item3.Clone() is LeadPoint leadPoint))
                {
                    continue;
                }
                List<List<IDrawObject>> loops = GetLoops(leadPoint.DrawObjects);
                if (loops == null || loops.Count == 0)
                {
                    continue;
                }
                bool flag = false;
                foreach (List<IDrawObject> item4 in loops)
                {
                    List<IDrawObject> list_1 = item4.CloneWithSameId();
                    CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list_1);
                    if (item4.Count > 3)
                    {
                        IDrawObject item = closeShapeTool.CloseShapeParam.DrawingObjects.First();
                        IDrawObject item2 = closeShapeTool.CloseShapeParam.DrawingObjects.Last();
                        closeShapeTool.CloseShapeParam.DrawingObjects.Remove(item);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Remove(item2);
                    }
                    List<CloseShapeTool> list = new();
                    list.Add(closeShapeTool_0);
                    if (!smethod_22(list, closeShapeTool) || !(closeShapeTool_0.Clone() is CloseShapeTool closeShapeTool2))
                    {
                        continue;
                    }
                    closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(leadPoint.DrawObjects);
                    if (DeleteLoopsManually(leadPoint.Type, closeShapeTool2, item4))
                    {
                        if (BevelShapeHelper.HasBevelParameters(closeShapeTool2))
                        {
                            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool2);
                        }
                        smethod_39(leadPoint, closeShapeTool2, leadPoint.Type);
                        flag = true;
                    }
                }
                if (flag)
                {
                    item3.DrawObjects.Clear();
                    item3.DrawObjects.AddRange(leadPoint.DrawObjects);
                }
            }
        }

        public static void RemoveIntersectingLoops(CamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_0)
        {
            if (wpfcamCanvas_0.ToolPath.Count <= 1)
            {
                return;
            }
            IEnumerable<CAMShapeTool> camShapes = wpfcamCanvas_0.GetCamShapes();
            if (camShapes.Count() == 1)
            {
                return;
            }
            using List<CAMShapeTool>.Enumerator enumerator = list_0.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool> func = null;
                CAMShapeTool camshapeTool_0 = enumerator.Current;
                func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID;
                List<CAMShapeTool> list = camShapes.Where(func).ToList();
                if (list.Count == 0)
                {
                    continue;
                }
                List<LeadPoint> list2 = smethod_51(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                if (list2 == null)
                {
                    continue;
                }
                foreach (CAMShapeTool item in list)
                {
                    if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && item.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && camshapeTool_0.CommoncutGroupId == item.CommoncutGroupId)
                    {
                        continue;
                    }
                    List<LeadPoint> list3 = smethod_51(item.CAMShapeParam.ClosedShapeOuterLayer);
                    if (list3 == null)
                    {
                        List<CAMShapeTool> list4 = new();
                        list4.Add(item);
                        List<Class1527> list5 = smethod_34(list4);
                        if (list5 != null && list5.Count != 0)
                        {
                            smethod_48(list2, list5);
                        }
                    }
                    else
                    {
                        smethod_45(list2, list3);
                    }
                }
            }
        }

        private static void smethod_45(List<LeadPoint> list_0, List<LeadPoint> list_1)
        {
            foreach (LeadPoint item in list_0)
            {
                List<LeadPoint> list = smethod_52(item);
                if (list == null)
                {
                    continue;
                }
                foreach (LeadPoint item2 in list)
                {
                    foreach (LeadPoint item3 in list_1)
                    {
                        List<LeadPoint> list2 = smethod_52(item3);
                        if (list2 == null)
                        {
                            continue;
                        }
                        foreach (LeadPoint item4 in list2)
                        {
                            smethod_46(item2, item4);
                        }
                    }
                }
            }
        }

        private static void smethod_46(LeadPoint leadPoint_0, LeadPoint leadPoint_1)
        {
            if (leadPoint_0 == null || leadPoint_1 == null)
            {
                return;
            }
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects.CloneWithSameId());
            if (closeShapeTool == null)
            {
                return;
            }
            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.CloneWithSameId());
            if (closeShapeTool2 == null || !HasLoops(closeShapeTool))
            {
                return;
            }
            List<List<IDrawObject>> loops = GetLoops(closeShapeTool);
            foreach (List<IDrawObject> item3 in loops)
            {
                if (item3.Count < 3)
                {
                    continue;
                }
                CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(item3.CloneWithSameId());
                if (item3.Count > 3)
                {
                    IDrawObject item = closeShapeTool3.CloseShapeParam.DrawingObjects.First();
                    IDrawObject item2 = closeShapeTool3.CloseShapeParam.DrawingObjects.Last();
                    closeShapeTool3.CloseShapeParam.DrawingObjects.Remove(item);
                    closeShapeTool3.CloseShapeParam.DrawingObjects.Remove(item2);
                }
                List<CloseShapeTool> list = new();
                list.Add(closeShapeTool2);
                if (smethod_22(list, closeShapeTool3) && DeleteLoopsManually(leadPoint_0.Type, closeShapeTool, item3))
                {
                    if (BevelShapeHelper.HasBevelParameters(closeShapeTool))
                    {
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                    }
                    smethod_39(leadPoint_0, closeShapeTool, leadPoint_0.Type);
                }
            }
        }

        private static void smethod_48(List<LeadPoint> list_0, List<Class1527> list_1)
        {
            foreach (LeadPoint item in list_0)
            {
                List<LeadPoint> list = smethod_52(item);
                if (list == null)
                {
                    continue;
                }
                foreach (LeadPoint item2 in list)
                {
                    smethod_50(item2, list_1);
                }
            }
        }

        private static void smethod_50(LeadPoint leadPoint_0, List<Class1527> list_0)
        {
            if (leadPoint_0 == null || list_0 == null)
            {
                return;
            }
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects.CloneWithSameId());
            if (closeShapeTool == null || !HasLoops(closeShapeTool))
            {
                return;
            }
            List<List<IDrawObject>> loops = GetLoops(closeShapeTool);
            foreach (List<IDrawObject> item3 in loops)
            {
                if (item3.Count < 3)
                {
                    continue;
                }
                CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(item3.CloneWithSameId());
                if (item3.Count > 3)
                {
                    IDrawObject item = closeShapeTool2.CloseShapeParam.DrawingObjects.First();
                    IDrawObject item2 = closeShapeTool2.CloseShapeParam.DrawingObjects.Last();
                    closeShapeTool2.CloseShapeParam.DrawingObjects.Remove(item);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.Remove(item2);
                }
                if (smethod_24(list_0, closeShapeTool2) && DeleteLoopsManually(leadPoint_0.Type, closeShapeTool, item3))
                {
                    if (BevelShapeHelper.HasBevelParameters(closeShapeTool))
                    {
                        GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool);
                    }
                    smethod_39(leadPoint_0, closeShapeTool, leadPoint_0.Type);
                }
            }
        }

        private static List<LeadPoint> smethod_51(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            LeadPoint leadPoint = null;
            if (closeShapeTool_0.BottomBevelCloseShape != null)
            {
                leadPoint = closeShapeTool_0.BottomBevelCloseShape.LeadPoint;
            }
            LeadPoint leadPoint2 = closeShapeTool_0.LeadPoint;
            if (leadPoint2 == null && leadPoint == null)
            {
                return null;
            }
            List<LeadPoint> list = new();
            if (leadPoint != null)
            {
                list.Add(leadPoint);
            }
            if (leadPoint2 != null)
            {
                list.Add(leadPoint2);
            }
            return list;
        }

        private static List<LeadPoint> smethod_52(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return null;
            }
            List<LeadPoint> list = new();
            if (leadPoint_0 is MicroJointCloseShapeLeadPoint)
            {
                MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = leadPoint_0 as MicroJointCloseShapeLeadPoint;
                list.AddRange(microJointCloseShapeLeadPoint.MicroJointLeadPoints);
            }
            else if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint;
                list.AddRange(autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints);
            }
            else if (leadPoint_0 is BevelCloseShapeLeadPoint)
            {
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint_0 as BevelCloseShapeLeadPoint;
                list.AddRange(bevelCloseShapeLeadPoint.BevelLeadPoints);
            }
            else if (leadPoint_0 is LastCutCloseShapeLeadPoint)
            {
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_0 as LastCutCloseShapeLeadPoint;
                list.AddRange(lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints);
            }
            else if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                list.AddRange(cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints);
            }
            else
            {
                list.Add(leadPoint_0);
            }
            return list;
        }

        public static bool ModifyLoopSize(List<IDrawObject> list_0, UnitPoint unitPoint_0)
        {
            if (list_0 == null)
            {
                return false;
            }
            IDrawObject middleLoopObject = GetMiddleLoopObject(list_0);
            if (middleLoopObject == null)
            {
                return false;
            }
            return smethod_53(list_0, middleLoopObject, unitPoint_0);
        }

        private static bool smethod_53(List<IDrawObject> list_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
        {
            bool flag = idrawObject_0.ObjectType == CommonEnums.eShape.Line;
            IDrawObject drawObject = ShapeHelper.smethod_64(idrawObject_0, list_0, bool_0: false);
            if (drawObject == null)
            {
                return false;
            }
            IDrawObject drawObject2 = ShapeHelper.smethod_65(idrawObject_0, list_0, bool_0: false);
            if (drawObject2 == null)
            {
                return false;
            }
            LineTool lineTool = drawObject as LineTool;
            LineTool lineTool2 = drawObject2 as LineTool;
            double num = LineHelper.GetAngleBetweenLines(lineTool, lineTool2) / 2.0;
            double num2 = lineTool.LineParam.Angle + num;
            double num3 = LineHelper.LineAngle(lineTool.LineParam.StartPoint, unitPoint_0);
            if (!LineHelper.IsAngleInBetween(num3, num2 - 90.0, num2 + 90.0))
            {
                return false;
            }
            UnitPoint p = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, ConversionHelper.DegressToRadians(num2), CommonConstants.MMScan, bool_0: false);
            LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, p));
            bool flag2;
            double num4 = (flag2 = (num3 < num2) ? true : false) ? (line.LineParam.Angle + 180.0 + 90.0) : (line.LineParam.Angle + 180.0 - 90.0);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num4), CommonConstants.MMScan, bool_0: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(unitPoint_0, p2));
            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, line2.LineParam.StartPoint, line2.LineParam.EndPoint, bool_0: true, bool_1: true);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            double num5 = 90.0;
            if (!flag)
            {
                num5 = 180.0 - Math.Abs(90.0 + num);
            }
            double num6 = flag2 ? (line.LineParam.Angle + 180.0 + num5) : (line.LineParam.Angle + 180.0 - num5);
            UnitPoint p3 = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(num6), CommonConstants.MMScan, bool_0: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(unitPoint, p3));
            LineTool lineTool3 = flag2 ? lineTool : lineTool2;
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint, line3.LineParam.StartPoint, line3.LineParam.EndPoint, bool_0: true, bool_1: true);
            if (unitPoint2 == UnitPoint.Empty)
            {
                return false;
            }
            double num7 = PointHelper.Distance(unitPoint, unitPoint2);
            if (flag)
            {
                double num8 = num7 / Math.Sin(ConversionHelper.DegressToRadians(num));
                if (num8 < double_1)
                {
                    return false;
                }
            }
            else if (num7 < double_2)
            {
                return false;
            }
            if (flag)
            {
                UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(num6 + 180.0), num7, bool_0: false);
                LineTool lineTool4 = idrawObject_0 as LineTool;
                if (flag2)
                {
                    lineTool4.LineParam.StartPoint = unitPoint2;
                    lineTool4.LineParam.EndPoint = unitPoint3;
                }
                else
                {
                    lineTool4.LineParam.StartPoint = unitPoint3;
                    lineTool4.LineParam.EndPoint = unitPoint2;
                }
                lineTool.LineParam.EndPoint = lineTool4.LineParam.StartPoint;
                lineTool2.LineParam.StartPoint = lineTool4.LineParam.EndPoint;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
            {
                CurveTool curveTool = idrawObject_0 as CurveTool;
                curveTool.CurveParam.CenterPoint = unitPoint;
                curveTool.CurveParam.Radius = num7;
                lineTool.LineParam.EndPoint = curveTool.CurveParam.StartPoint;
                lineTool2.LineParam.StartPoint = curveTool.CurveParam.EndPoint;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
            {
                ArcTool arcTool = idrawObject_0 as ArcTool;
                double startAngle = arcTool.ArcParam.StartAngle;
                double endAngle = arcTool.ArcParam.EndAngle;
                CommonEnums.eArc3PDirection direction = arcTool.ArcParam.Direction;
                arcTool.ArcParam.CenterPoint = unitPoint;
                arcTool.ArcParam.Radius = num7;
                arcTool.ArcParam.StartAngle = startAngle;
                arcTool.ArcParam.EndAngle = endAngle;
                arcTool.ArcParam.Direction = direction;
                lineTool.LineParam.EndPoint = arcTool.ArcParam.StartPoint;
                lineTool2.LineParam.StartPoint = arcTool.ArcParam.EndPoint;
            }
            return true;
        }

        public static void ModifyLoopBasedOnAnotherLoop(List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            if (list_0 == null || list_1 == null)
            {
                return;
            }
            IDrawObject middleLoopObject = GetMiddleLoopObject(list_0);
            IDrawObject middleLoopObject2 = GetMiddleLoopObject(list_1);
            if (middleLoopObject == null || middleLoopObject2 == null)
            {
                return;
            }
            IDrawObject drawObject = ShapeHelper.smethod_64(middleLoopObject, list_0, bool_0: false);
            IDrawObject drawObject2 = ShapeHelper.smethod_65(middleLoopObject, list_0, bool_0: false);
            if (drawObject == null || drawObject2 == null)
            {
                return;
            }
            IDrawObject drawObject3 = ShapeHelper.smethod_64(middleLoopObject2, list_1, bool_0: false);
            IDrawObject drawObject4 = ShapeHelper.smethod_65(middleLoopObject2, list_1, bool_0: false);
            if (drawObject3 != null && drawObject4 != null)
            {
                if (middleLoopObject.ObjectType == middleLoopObject2.ObjectType)
                {
                    middleLoopObject2.ShapeParam = middleLoopObject.ShapeParam.CloneParameter();
                }
                else if (middleLoopObject.ObjectType == CommonEnums.eShape.Arc && middleLoopObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    CurveTool curveTool = ArcHelper.ConvertArcToCurve(middleLoopObject as ArcTool);
                    middleLoopObject2.ShapeParam = curveTool.ShapeParam.CloneParameter();
                }
                else if (middleLoopObject.ObjectType == CommonEnums.eShape.Curve && middleLoopObject2.ObjectType == CommonEnums.eShape.Arc)
                {
                    ArcTool arcTool = ArcHelper.ConvertCurveToArc(middleLoopObject as CurveTool);
                    middleLoopObject2.ShapeParam = arcTool.ShapeParam.CloneParameter();
                }
                drawObject3.ShapeParam = drawObject.ShapeParam.CloneParameter();
                drawObject4.ShapeParam = drawObject2.ShapeParam.CloneParameter();
            }
        }

        public static List<IDrawObject> GetMiddleLoopObjects(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                if (!HasLoops(list_0))
                {
                    return null;
                }
                List<List<IDrawObject>> loops = GetLoops(list_0);
                if (loops == null)
                {
                    return null;
                }
                List<IDrawObject> list = new();
                {
                    foreach (List<IDrawObject> item in loops)
                    {
                        IDrawObject middleLoopObject = GetMiddleLoopObject(item);
                        if (middleLoopObject != null)
                        {
                            list.Add(middleLoopObject);
                        }
                    }
                    return list;
                }
            }
            return null;
        }

        public static IDrawObject GetMiddleLoopObject(List<IDrawObject> list_0)
        {
            if (list_0.Count == 3)
            {
                return list_0[1];
            }
            if (list_0.Count == 5)
            {
                return list_0[2];
            }
            return null;
        }

        public static bool IsValidLoop(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0)
        {
            if (list_0 != null && camshapeTool_0 != null)
            {
                CloseShapeTool closeShapeTool_1 = CloseShapeTool.CreateCloseShapeFromShapes(list_0.CloneWithSameId());
                if (list_0.Count > 3)
                {
                    IDrawObject item = closeShapeTool_1.CloseShapeParam.DrawingObjects.First();
                    IDrawObject item2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.Last();
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Remove(item);
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Remove(item2);
                }
                RectangleLight rectangleLight_ = CanvasCommandHelper.SetSheetRectange(wpfcamCanvas_0);
                List<CloseShapeTool> list = new();
                list.Add(closeShapeTool_1);
                RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list);
                if (!Utils.IsInsideSheet(boundingRectangleLightCachedIncludingBevel, rectangleLight_))
                {
                    return false;
                }
                List<IDrawObject> list2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
                list2.RemoveAll((IDrawObject idrawObject_0) => closeShapeTool_1.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId));
                CloseShapeTool item3 = CloseShapeTool.CreateCloseShapeFromShapes(list2);
                List<CloseShapeTool> list3 = new();
                list3.Add(item3);
                if (smethod_22(list3, closeShapeTool_1))
                {
                    return false;
                }
                wpfcamCanvas_0.GetCamShapes();
                List<CAMShapeTool> list4 = (from cAMShapeTool in wpfcamCanvas_0.GetCamShapes()
                                            where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                            select cAMShapeTool).ToList();
                if (list4 != null && list4.Count > 0)
                {
                    foreach (CAMShapeTool item4 in list4)
                    {
                        List<LeadPoint> list5 = smethod_51(item4.CAMShapeParam.ClosedShapeOuterLayer);
                        if (list5 == null)
                        {
                            List<CAMShapeTool> list6 = new();
                            list6.Add(item4);
                            List<Class1527> list7 = smethod_34(list6);
                            if (list7 != null && list7.Count != 0 && smethod_24(list7, closeShapeTool_1))
                            {
                                return false;
                            }
                            continue;
                        }
                        foreach (LeadPoint item5 in list5)
                        {
                            List<LeadPoint> list8 = smethod_52(item5);
                            if (list8 == null)
                            {
                                continue;
                            }
                            foreach (LeadPoint item6 in list8)
                            {
                                _ = item6;
                                CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item5.DrawObjects.CloneWithSameId());
                                if (closeShapeTool != null)
                                {
                                    List<CloseShapeTool> list9 = new();
                                    list9.Add(closeShapeTool);
                                    if (smethod_22(list9, closeShapeTool_1))
                                    {
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }
                closeShapeTool_0.SetBoundingBox();
                return true;
            }
            return false;
        }

        public static bool IsValidLoop(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, SelectedLeadPoint selectedLeadPoint_0, List<IDrawObject> list_0)
        {
            BevelCuttingType bevelCuttingType_ = (selectedLeadPoint_0.ChildLeadPoint == null) ? selectedLeadPoint_0.LeadPoint.Type : selectedLeadPoint_0.ChildLeadPoint.Type;
            if (selectedLeadPoint_0.LeadPoint is BevelCloseShapeLeadPoint)
            {
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = selectedLeadPoint_0.LeadPoint as BevelCloseShapeLeadPoint;
                bool flag;
                if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
                {
                    flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, bevelCuttingType_);
                }
                if (flag)
                {
                    return true;
                }
            }
            CloseShapeTool closeShapeTool_ = LeadHelper.smethod_93(selectedLeadPoint_0.LeadPoint, bevelCuttingType_);
            if (camshapeTool_0 == null)
            {
                camshapeTool_0 = selectedLeadPoint_0.LeadPoint.CamShape;
            }
            return IsValidLoop(wpfcamCanvas_0, camshapeTool_0, closeShapeTool_, list_0);
        }

        public static LoopSetting GetLoopSetting(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count >= 3)
            {
                IDrawObject middleLoopObject = GetMiddleLoopObject(list_0);
                if (middleLoopObject == null)
                {
                    return null;
                }
                LoopSetting loopSetting = new();
                if (middleLoopObject.ObjectType == CommonEnums.eShape.Arc)
                {
                    loopSetting.IsArc = true;
                    loopSetting.Radius = (middleLoopObject as ArcTool).ArcParam.Radius;
                }
                else if (middleLoopObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    loopSetting.IsArc = true;
                    loopSetting.Radius = (middleLoopObject as CurveTool).CurveParam.Radius;
                }
                else if (middleLoopObject.ObjectType == CommonEnums.eShape.Line)
                {
                    loopSetting.IsArc = false;
                    loopSetting.Radius = (list_0.First() as LineTool).LineParam.Length;
                }
                else
                {
                    loopSetting = null;
                }
                return loopSetting;
            }
            return null;
        }

        public static UnitPoint GetConnectionPoint(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count >= 3)
            {
                if (list_0.Count == 3)
                {
                    return ShapeHelper.GetStartPoint(list_0.First());
                }
                if (list_0.Count == 5)
                {
                    return ShapeHelper.GetStartPoint(list_0[1]);
                }
                return UnitPoint.Empty;
            }
            return UnitPoint.Empty;
        }

        public static void DeleteLoopCollectionFromParentLeadPoint(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return;
            }
            List<List<IDrawObject>> list = new();
            if (leadPoint_0 is BevelCloseShapeLeadPoint)
            {
                list = (leadPoint_0 as BevelCloseShapeLeadPoint).LeadPointsObjectsCollection;
            }
            if (list.IsNullOrEmpty())
            {
                return;
            }
            foreach (List<IDrawObject> item in list)
            {
                if (!HasLoops(item))
                {
                    continue;
                }
                foreach (IDrawObject item2 in from idrawObject_0 in item.ToList()
                                              where idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop
                                              select idrawObject_0)
                {
                    item.Remove(item2);
                }
            }
        }

    }
}
