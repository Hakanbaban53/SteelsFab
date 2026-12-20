using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class CutEdgeNotCutEdgeHelper
    {
        public enum RemoveCutEdgeNotCutEdgeMode
        {
            CutEdge,
            NotCutEdge,
            Both
        }

        [CompilerGenerated]
        private sealed class Class818
        {
            private sealed class Class819
            {
                public Class818 class818_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.Id == idrawObject_0.Id;
                }
            }

            private sealed class Class820
            {
                public Class818 class818_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.FamilyId == idrawObject_0.FamilyId;
                }
            }

            public List<IDrawObject> list_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                return list_0.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id);
            }

            public bool method_1(IDrawObject idrawObject_0)
            {
                return list_0.Any((IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId);
            }
        }

        internal static bool smethod_0(IDrawObject idrawObject_0)
        {
            if (idrawObject_0 == null)
            {
                return false;
            }
            if (idrawObject_0.ObjectType != CommonEnums.eShape.Line && idrawObject_0.ObjectType != CommonEnums.eShape.Arc && idrawObject_0.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_0.ObjectType != CommonEnums.eShape.Arc3 && idrawObject_0.ObjectType != CommonEnums.eShape.Curve && idrawObject_0.ObjectType != CommonEnums.eShape.Circle)
            {
                return false;
            }
            if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Cutting && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
            {
                return false;
            }
            if (idrawObject_0.ShapeParam.IsGenerated)
            {
                return false;
            }
            return true;
        }

        internal static bool smethod_1(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList();
            if (list != null && list.Count != 0)
            {
                list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsGenerated);
                if (list != null && list.Count != 0)
                {
                    bool flag = false;
                    for (int num = 0; num < list.Count; num++)
                    {
                        IDrawObject drawObject = list[num];
                        if (drawObject != null && drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode != CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                        {
                            flag = true;
                            break;
                        }
                    }
                    return !flag;
                }
                return false;
            }
            return false;
        }

        internal static bool smethod_2(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            return smethod_5(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        internal static bool smethod_3(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            return smethod_6(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        internal static bool smethod_5(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                return list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge || idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
            }
            return false;
        }

        internal static bool smethod_6(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                return list_0.Exists((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
            }
            return false;
        }

        internal static bool smethod_8(params IDrawObject[] idrawObject_0)
        {
            List<IDrawObject> list = idrawObject_0.ToListExtended();
            if (list != null && list.Count != 0)
            {
                CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode = list[0].ShapeParam.CutEdgeNotCutEdgeInfo.Mode;
                int num = 1;
                while (true)
                {
                    if (num < list.Count)
                    {
                        CommonEnums.CutEdgeNotCutEdgeMode mode = list[num].ShapeParam.CutEdgeNotCutEdgeInfo.Mode;
                        if (cutEdgeNotCutEdgeMode != mode)
                        {
                            break;
                        }
                        cutEdgeNotCutEdgeMode = mode;
                        num++;
                        continue;
                    }
                    return true;
                }
                return false;
            }
            return false;
        }

        internal static bool smethod_9(CloseShapeTool closeShapeTool_0)
        {
            return smethod_21(CommonEnums.CutEdgeNotCutEdgeMode.CutEdge, closeShapeTool_0);
        }

        internal static bool smethod_10(CloseShapeTool closeShapeTool_0)
        {
            return smethod_21(CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool_0);
        }

        internal static bool smethod_11(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0)
        {
            return smethod_22(CommonEnums.CutEdgeNotCutEdgeMode.CutEdge, idrawObject_0, closeShapeTool_0);
        }

        internal static bool smethod_12(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0)
        {
            return smethod_22(CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge, idrawObject_0, closeShapeTool_0);
        }

        internal static bool smethod_13(bool bool_0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            return smethod_23(bool_0, cutEdgeNotCutEdgeMode_0, closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        internal static void smethod_14(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0)
        {
            CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0 = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode;
            if (idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode != idrawObject_1.ShapeParam.CutEdgeNotCutEdgeInfo.Mode)
            {
                if (cutEdgeNotCutEdgeMode_0 == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                {
                    cutEdgeNotCutEdgeMode_0 = idrawObject_1.ShapeParam.CutEdgeNotCutEdgeInfo.Mode;
                    if (cutEdgeNotCutEdgeMode_0 == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                    {
                        return;
                    }
                }
                else if (idrawObject_1.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.None)
                {
                    cutEdgeNotCutEdgeMode_0 = idrawObject_1.ShapeParam.CutEdgeNotCutEdgeInfo.Mode;
                }
            }
            list_0.ForEach((IDrawObject drawObject) =>
            {
                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, cutEdgeNotCutEdgeMode_0);
            });
        }

        internal static void smethod_15(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null && smethod_2(closeShapeTool_0))
            {
                List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsGenerated).ToList();
                smethod_24(list_, closeShapeTool_0.CloseShapeParam.DrawingObjects);
            }
        }

        internal static void smethod_16(IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2)
        {
            CommonEnums.CutEdgeNotCutEdgeMode mode = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode;
            if (idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode != idrawObject_1.ShapeParam.CutEdgeNotCutEdgeInfo.Mode && mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
            {
                mode = idrawObject_1.ShapeParam.CutEdgeNotCutEdgeInfo.Mode;
                if (mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                {
                    return;
                }
            }
            idrawObject_2.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, mode);
        }

        internal static void smethod_17(CAMShapeTool camshapeTool_0)
        {
            smethod_29(RemoveCutEdgeNotCutEdgeMode.Both, camshapeTool_0);
        }

        internal static List<IDrawObject> smethod_18(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                for (int i = 0; i < list_0.Count; i++)
                {
                    IDrawObject drawObject = list_0[i];
                    if (drawObject == null)
                    {
                        continue;
                    }
                    if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode != CommonEnums.CutEdgeNotCutEdgeMode.None)
                    {
                        if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore)
                        {
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                        }
                    }
                    else
                    {
                        drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                    }
                }
                return list_0;
            }
            return list_0;
        }

        internal static Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>> smethod_19(List<IDrawObject> list_0, bool bool_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<List<IDrawObject>> list = new();
                List<IDrawObject> list2 = new();
                List<List<IDrawObject>> list3 = new();
                List<List<IDrawObject>> list_1 = new();
                if (bool_0)
                {
                    list2 = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).ToList();
                    if (list2 != null && list2.Count > 0)
                    {
                        List<List<IDrawObject>> list_2 = new();
                        list2.ForEach((IDrawObject idrawObject_0) =>
                        {
                            list_2.Add(new List<IDrawObject> { idrawObject_0 });
                        });
                        list_2 = ShapeHelper.MergeShapesAccordingToConnection(list_2, bool_0: false, bool_1: true, CommonConstants.MeetTolerance);
                        if (list_2 != null && list_2.Count > 0)
                        {
                            list_2.ForEach((List<IDrawObject> item) =>
                            {
                                list_1.Add(item);
                            });
                        }
                    }
                    List<List<IDrawObject>> list4 = MicroJointHelper.smethod_13(list_0.ToList());
                    if (list4 != null && list4.Count > 0)
                    {
                        list.AddRange(list4);
                    }
                }
                else
                {
                    list.Add(list_0.ToList());
                }
                for (int num = 0; num < list.Count; num++)
                {
                    List<IDrawObject> list5 = list[num];
                    if (list5 == null || list5.Count == 0)
                    {
                        continue;
                    }
                    Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>> tuple = smethod_27(list5);
                    if (tuple == null)
                    {
                        if (!smethod_6(list5))
                        {
                            list_1.Add(list5);
                        }
                        continue;
                    }
                    if (tuple.Item1 != null && tuple.Item1.Count > 0)
                    {
                        list3.AddRange(tuple.Item1);
                    }
                    if (tuple.Item2 == null || tuple.Item2.Count <= 0)
                    {
                        continue;
                    }
                    List<List<IDrawObject>> list6 = ShapeHelper.MergeShapesAccordingToConnection(tuple.Item2, bool_0: false, bool_1: true, CommonConstants.MeetTolerance);
                    if (list6 != null && list6.Count > 0)
                    {
                        list6.ForEach((List<IDrawObject> item) =>
                        {
                            list_1.Add(item);
                        });
                    }
                }
                return new Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>>(list3, list_1);
            }
            return null;
        }

        internal static CloseShapeTool smethod_20(CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0)
        {
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            List<IDrawObject> leadPointDrawingObjectsToDraw = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPointDrawingObjectsToDraw);
            closeShapeTool.IsOuterShape = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.OriginalSideCloseShape.IsOuterShape;
            return closeShapeTool;
        }

        private static bool smethod_21(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null && closeShapeTool_0.CloseShapeParam.DrawingObjects != null)
            {
                List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
                for (int i = 0; i < list.Count; i++)
                {
                    IDrawObject drawObject = list[i];
                    if (drawObject != null)
                    {
                        bool bool_ = cutEdgeNotCutEdgeMode_0 == CommonEnums.CutEdgeNotCutEdgeMode.None;
                        drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_, cutEdgeNotCutEdgeMode_0);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool smethod_22(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0)
        {
            if (idrawObject_0 != null && closeShapeTool_0 != null)
            {
                List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
                IDrawObject drawObject = list.FirstOrDefault((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id);
                if (drawObject == null)
                {
                    return false;
                }
                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: false, cutEdgeNotCutEdgeMode_0);
                List<IDrawObject> list2 = list.Where((IDrawObject drawObject2) => drawObject2.Id != idrawObject_0.Id).ToList();
                if (list2 != null && list2.Count > 0)
                {
                    bool flag = list2.Exists((IDrawObject drawObject2) => drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                    bool flag2 = list2.Exists((IDrawObject drawObject2) => drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                    CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_1 = CommonEnums.CutEdgeNotCutEdgeMode.None;
                    switch (cutEdgeNotCutEdgeMode_0)
                    {
                        case CommonEnums.CutEdgeNotCutEdgeMode.CutEdge:
                            cutEdgeNotCutEdgeMode_1 = CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge;
                            break;
                        case CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge:
                            cutEdgeNotCutEdgeMode_1 = CommonEnums.CutEdgeNotCutEdgeMode.CutEdge;
                            break;
                    }
                    bool flag3 = false;
                    if (cutEdgeNotCutEdgeMode_1 == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                    {
                        if (!flag)
                        {
                            flag3 = true;
                        }
                    }
                    else if (cutEdgeNotCutEdgeMode_1 == CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge && !flag2)
                    {
                        flag3 = true;
                    }
                    if (flag3)
                    {
                        List<IDrawObject> list3 = list2.Where((IDrawObject drawObject2) => !drawObject2.ShapeParam.IsGenerated && drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList();
                        for (int num = 0; num < list3.Count; num++)
                        {
                            smethod_26(bool_0: true, cutEdgeNotCutEdgeMode_1, list3[num]);
                        }
                    }
                    else if (cutEdgeNotCutEdgeMode_1 == CommonEnums.CutEdgeNotCutEdgeMode.None)
                    {
                        List<IDrawObject> list4 = list2.Where((IDrawObject drawObject2) => drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge || drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge).ToList();
                        if (list4 != null && list4.Count > 0 && !list4.Exists((IDrawObject drawObject2) => drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint))
                        {
                            list4.ForEach((IDrawObject drawObject2) =>
                            {
                                drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, cutEdgeNotCutEdgeMode_1);
                            });
                        }
                    }
                    List<List<IDrawObject>> list_ = LoopHelper.HasLoops(list) ? LoopHelper.GetLoops(list) : null;
                    smethod_25(list_, list);
                    List<IDrawObject> list_2 = list2.Where((IDrawObject drawObject2) => drawObject2.ShapeParam.IsGenerated).ToList();
                    smethod_24(list_2, list);
                }
                return true;
            }
            return false;
        }

        private static bool smethod_23(bool bool_0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<IDrawObject> list = list_0.Where((IDrawObject idrawObject_0) => !idrawObject_0.ShapeParam.IsGenerated && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop).ToList();
                if (list != null && list.Count > 0)
                {
                    for (int num = 0; num < list.Count; num++)
                    {
                        smethod_26(bool_0, cutEdgeNotCutEdgeMode_0, list[num]);
                    }
                }
                List<List<IDrawObject>> list_1 = LoopHelper.HasLoops(list_0) ? LoopHelper.GetLoops(list_0) : null;
                smethod_25(list_1, list_0);
                List<IDrawObject> list_2 = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.IsGenerated).ToList();
                smethod_24(list_2, list_0);
                return true;
            }
            return false;
        }

        private static void smethod_24(List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            if (list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
            {
                return;
            }
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject == null)
                {
                    continue;
                }
                int num = list_1.IndexOf(drawObject);
                if (num < 0)
                {
                    continue;
                }
                IDrawObject drawObject2 = list_1[ShapeHelper.GetPreviousIndex(num, list_1.Count)];
                if (drawObject2 != null)
                {
                    IDrawObject drawObject3 = list_1[ShapeHelper.GetNextIndex(num, list_1.Count)];
                    if (drawObject3 != null)
                    {
                        smethod_16(drawObject2, drawObject3, drawObject);
                    }
                }
            }
        }

        private static void smethod_25(List<List<IDrawObject>> list_0, List<IDrawObject> list_1)
        {
            if (list_0 == null || list_0.Count == 0 || list_1 == null || list_1.Count == 0)
            {
                return;
            }
            for (int i = 0; i < list_0.Count; i++)
            {
                List<IDrawObject> list = list_0[i];
                if (list == null || list.Count < 3)
                {
                    continue;
                }
                int num = list_1.IndexOf(list.FirstOrDefault());
                if (num < 0)
                {
                    continue;
                }
                int num2 = list_1.IndexOf(list.LastOrDefault());
                if (num2 < 0)
                {
                    continue;
                }
                IDrawObject drawObject = list_1[ShapeHelper.GetPreviousIndex(num, list_1.Count)];
                if (drawObject != null)
                {
                    IDrawObject drawObject2 = list_1[ShapeHelper.GetNextIndex(num2, list_1.Count)];
                    if (drawObject2 != null)
                    {
                        smethod_14(drawObject, drawObject2, list);
                    }
                }
            }
        }

        private static void smethod_26(bool bool_0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, IDrawObject idrawObject_0)
        {
            if (idrawObject_0 != null)
            {
                if (idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint)
                {
                    idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                }
                else if (idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.IsAppliedAutomatically)
                {
                    idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0, cutEdgeNotCutEdgeMode_0);
                }
            }
        }

        private static Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>> smethod_27(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<List<IDrawObject>> list = new();
                List<IDrawObject> list2 = new();
                List<List<IDrawObject>> list3 = new();
                List<IDrawObject> list4 = new();
                bool flag = LoopHelper.HasLoops(list_0);
                bool flag2 = CommonCutHelper.HasCommonCut(list_0);
                bool flag3 = false;
                if (flag2 && flag3)
                {
                    bool flag4 = false;
                    List<IDrawObject> list5 = list_0.Where((IDrawObject drawObject8) => drawObject8.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider || drawObject8.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList();
                    if (list5 != null && list5.Count > 0)
                    {
                        for (int num = 0; num < list5.Count; num++)
                        {
                            IDrawObject drawObject = list5[num];
                            if (drawObject != null)
                            {
                                if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore && drawObject.OperationMode.PreviousMode == CommonEnums.eOperationMode.CommonCutConsider && drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                                {
                                    flag4 = true;
                                    drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                                }
                                else if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider && drawObject.OperationMode.PreviousMode == CommonEnums.eOperationMode.CommoncutIgnore && drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.IsAppliedAutomatically && drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge)
                                {
                                    flag4 = true;
                                    drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                                }
                            }
                        }
                    }
                    if (flag && flag4)
                    {
                        List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
                        if (loops != null && loops.Count > 0)
                        {
                            for (int num2 = 0; num2 < loops.Count; num2++)
                            {
                                List<IDrawObject> list6 = loops[num2];
                                if (list6 == null || list6.Count < 3)
                                {
                                    continue;
                                }
                                IDrawObject idrawObject_ = list6.FirstOrDefault();
                                IDrawObject idrawObject_2 = list6.LastOrDefault();
                                IDrawObject drawObject2 = ShapeHelper.smethod_52(idrawObject_, bool_0: true, bool_1: false, list_0, CommonConstants.MeetTolerance);
                                IDrawObject drawObject3 = ShapeHelper.smethod_52(idrawObject_2, bool_0: false, bool_1: true, list_0, CommonConstants.MeetTolerance);
                                if (drawObject2 != null && drawObject3 != null)
                                {
                                    smethod_14(drawObject2, drawObject3, list6);
                                    continue;
                                }
                                list6.ForEach((IDrawObject drawObject8) =>
                                {
                                    drawObject8.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                                });
                            }
                        }
                    }
                    if (flag4)
                    {
                        List<IDrawObject> list7 = list_0.Where((IDrawObject drawObject8) => drawObject8.ShapeParam.IsGenerated).ToList();
                        if (list7 != null && list7.Count > 0)
                        {
                            for (int num3 = 0; num3 < list7.Count; num3++)
                            {
                                IDrawObject drawObject4 = list7[num3];
                                if (drawObject4 != null)
                                {
                                    IDrawObject drawObject5 = ShapeHelper.smethod_52(drawObject4, bool_0: true, bool_1: false, list_0, CommonConstants.MeetTolerance);
                                    IDrawObject drawObject6 = ShapeHelper.smethod_52(drawObject4, bool_0: false, bool_1: true, list_0, CommonConstants.MeetTolerance);
                                    if (drawObject5 != null && drawObject6 != null)
                                    {
                                        smethod_16(drawObject5, drawObject6, drawObject4);
                                    }
                                    else
                                    {
                                        drawObject4.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                                    }
                                }
                            }
                        }
                    }
                }
                for (int num4 = 0; num4 < list_0.Count; num4++)
                {
                    IDrawObject drawObject7 = list_0[num4];
                    if (drawObject7 == null)
                    {
                        continue;
                    }
                    if (drawObject7.ShapeParam.CutEdgeNotCutEdgeInfo.Mode != CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                    {
                        if (list2.Count > 0)
                        {
                            list.Add(list2.ToList());
                            list2.Clear();
                        }
                        list4.Add(drawObject7);
                    }
                    else
                    {
                        if (list4.Count > 0)
                        {
                            list3.Add(list4.ToList());
                            list4.Clear();
                        }
                        list2.Add(drawObject7);
                    }
                }
                if (list4.Count > 0)
                {
                    list3.Add(list4.ToList());
                    list4.Clear();
                }
                if (list2.Count > 0)
                {
                    list.Add(list2.ToList());
                    list2.Clear();
                }
                if (list != null && list.Count != 0)
                {
                    List<List<IDrawObject>> list8 = ShapeHelper.MergeShapesAccordingToConnection(list, bool_0: false, bool_1: true, CommonConstants.MeetTolerance);
                    if (list8 != null && list8.Count != 0)
                    {
                        List<List<IDrawObject>> list9 = list3;
                        list9?.RemoveAll((List<IDrawObject> list10) => list10 == null || list10.Count == 0);
                        return new Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>>(list8, list9);
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        private static void smethod_29(RemoveCutEdgeNotCutEdgeMode removeCutEdgeNotCutEdgeMode_0, CAMShapeTool camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return;
            }
            RemoveCutEdgeNotCutEdge(removeCutEdgeNotCutEdgeMode_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
            if (closedShapeInnerObjects != null && closedShapeInnerObjects.Count != 0)
            {
                for (int i = 0; i < closedShapeInnerObjects.Count; i++)
                {
                    RemoveCutEdgeNotCutEdge(removeCutEdgeNotCutEdgeMode_0, closedShapeInnerObjects[i]);
                }
            }
        }

        public static void RemoveCutEdgeNotCutEdge(RemoveCutEdgeNotCutEdgeMode removeCutEdgeNotCutEdgeMode_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null)
            {
                smethod_30(removeCutEdgeNotCutEdgeMode_0, closeShapeTool_0.CloseShapeParam.DrawingObjects);
            }
        }

        private static void smethod_30(RemoveCutEdgeNotCutEdgeMode removeCutEdgeNotCutEdgeMode_0, List<IDrawObject> list_0)
        {
            if (list_0 == null || list_0.Count == 0 || !smethod_5(list_0))
            {
                return;
            }
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject != null)
                {
                    CommonEnums.CutEdgeNotCutEdgeMode mode = drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode;
                    if ((removeCutEdgeNotCutEdgeMode_0 != RemoveCutEdgeNotCutEdgeMode.CutEdge || mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge) && (removeCutEdgeNotCutEdgeMode_0 != RemoveCutEdgeNotCutEdgeMode.NotCutEdge || mode == CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge))
                    {
                        drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0: true, CommonEnums.CutEdgeNotCutEdgeMode.None);
                    }
                }
            }
        }

    }
}
