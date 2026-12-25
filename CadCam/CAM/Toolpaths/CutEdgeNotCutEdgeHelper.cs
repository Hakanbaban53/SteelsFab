using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.CommonCut;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    internal static class CutEdgeNotCutEdgeHelper
    {
        public enum RemoveCutEdgeNotCutEdgeMode
        {
            CutEdge,
            NotCutEdge,
            Both
        }

        internal static bool Smethod_0(IDrawObject idrawObject_0)
        {
            return idrawObject_0 != null && idrawObject_0.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve or CommonEnums.EShape.Circle && idrawObject_0.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore && !idrawObject_0.ShapeParam.IsGenerated;
        }

        internal static bool Smethod1(CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            List<IDrawObject> list = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.EOperationMode.Cutting or CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore)];
            if (list != null && list.Count != 0)
            {
                _ = list.RemoveAll(idrawObject_0 => idrawObject_0.ShapeParam.IsGenerated);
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

        internal static bool Smethod2(CloseShapeTool? closeShapeTool_0)
        {
            return closeShapeTool_0 != null && Smethod5(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        internal static bool Smethod_3(CloseShapeTool closeShapeTool_0)
        {
            return closeShapeTool_0 != null && Smethod_6(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        internal static bool Smethod5(List<IDrawObject> list_0)
        {
            return list_0 != null && list_0.Count != 0 && list_0.Exists(idrawObject_0 => idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode is CommonEnums.CutEdgeNotCutEdgeMode.CutEdge or CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
        }

        internal static bool Smethod_6(List<IDrawObject> list_0)
        {
            return list_0 != null && list_0.Count != 0 && list_0.Exists(idrawObject_0 => idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
        }

        internal static bool Smethod8(params IDrawObject[] idrawObject_0)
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

        internal static bool Smethod_9(CloseShapeTool closeShapeTool_0)
        {
            return Smethod21(CommonEnums.CutEdgeNotCutEdgeMode.CutEdge, closeShapeTool_0);
        }

        internal static bool Smethod10(CloseShapeTool closeShapeTool_0)
        {
            return Smethod21(CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool_0);
        }

        internal static bool Smethod11(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0)
        {
            return Smethod22(CommonEnums.CutEdgeNotCutEdgeMode.CutEdge, idrawObject_0, closeShapeTool_0);
        }

        internal static bool Smethod12(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0)
        {
            return Smethod22(CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge, idrawObject_0, closeShapeTool_0);
        }

        internal static bool Smethod13(bool bool_0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, CloseShapeTool closeShapeTool_0)
        {
            return closeShapeTool_0 != null && Smethod23(bool_0, cutEdgeNotCutEdgeMode_0, closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        internal static void Smethod14(IDrawObject idrawObject_0, IDrawObject idrawObject_1, List<IDrawObject> list_0)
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
            list_0.ForEach(drawObject =>
            {
                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, cutEdgeNotCutEdgeMode_0);
            });
        }

        internal static void Smethod15(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null && Smethod2(closeShapeTool_0))
            {
                List<IDrawObject> list_ = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ShapeParam.IsGenerated)];
                Smethod24(list_, closeShapeTool_0.CloseShapeParam.DrawingObjects);
            }
        }

        internal static void Smethod16(IDrawObject idrawObject_0, IDrawObject idrawObject_1, IDrawObject idrawObject_2)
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
            idrawObject_2.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, mode);
        }

        internal static void Smethod17(CAMShapeTool camshapeTool_0)
        {
            Smethod29(RemoveCutEdgeNotCutEdgeMode.Both, camshapeTool_0);
        }

        internal static List<IDrawObject> Smethod18(List<IDrawObject> list_0)
        {
            if (list_0.Count != 0)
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
                        if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore)
                        {
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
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

        internal static Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>>? Smethod19(List<IDrawObject> list_0, bool bool_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<List<IDrawObject>> list = [];
                List<IDrawObject> list2 = [];
                List<List<IDrawObject>> list3 = [];
                List<List<IDrawObject>> list_1 = [];
                if (bool_0)
                {
                    list2 = [.. list_0.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)];
                    if (list2 != null && list2.Count > 0)
                    {
                        List<List<IDrawObject>>? list_2 = [];
                        list2.ForEach(idrawObject_0 =>
                        {
                            list_2.Add([idrawObject_0]);
                        });
                        list_2 = ShapeHelper.MergeShapesAccordingToConnection(list_2, bool0: false, bool1: true, CommonConstants.MeetTolerance);
                        if (list_2 != null && list_2.Count > 0)
                        {
                            list_2.ForEach(list_1.Add);
                        }
                    }
                    List<List<IDrawObject>> list4 = MicroJointHelper.Smethod13([.. list_0]);
                    if (list4 != null && list4.Count > 0)
                    {
                        list.AddRange(list4);
                    }
                }
                else
                {
                    list.Add([.. list_0]);
                }
                for (int num = 0; num < list.Count; num++)
                {
                    List<IDrawObject> list5 = list[num];
                    if (list5 == null || list5.Count == 0)
                    {
                        continue;
                    }
                    Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>>? tuple = Smethod27(list5);
                    if (tuple == null)
                    {
                        if (!Smethod_6(list5))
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
                    List<List<IDrawObject>>? list6 = ShapeHelper.MergeShapesAccordingToConnection(tuple.Item2, bool0: false, bool1: true, CommonConstants.MeetTolerance);
                    if (list6 != null && list6.Count > 0)
                    {
                        list6.ForEach(list_1.Add);
                    }
                }
                return new Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>>(list3, list_1);
            }
            return null;
        }

        internal static CloseShapeTool? Smethod20(CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint_0)
        {
            if (cutEdgeNotCutEdgeCloseShapeLeadPoint_0 == null)
            {
                return null;
            }
            List<IDrawObject>? leadPointDrawingObjectsToDraw = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPointDrawingObjectsToDraw);
            if (closeShapeTool is null)
            {
                return null;
            }
            closeShapeTool.IsOuterShape = cutEdgeNotCutEdgeCloseShapeLeadPoint_0.RequireOriginalSideCloseShape().IsOuterShape;
            return closeShapeTool;
        }

        private static bool Smethod21(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null && closeShapeTool_0.CloseShapeParam.DrawingObjects != null)
            {
                List<IDrawObject> list = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects];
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

        private static bool Smethod22(CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0)
        {
            if (idrawObject_0 != null && closeShapeTool_0 != null)
            {
                List<IDrawObject> list = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects];
                IDrawObject? drawObject = list.FirstOrDefault(drawObject2 => drawObject2.Id == idrawObject_0.Id);
                if (drawObject == null)
                {
                    return false;
                }
                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: false, cutEdgeNotCutEdgeMode_0);
                List<IDrawObject> list2 = [.. list.Where(drawObject2 => drawObject2.Id != idrawObject_0.Id)];
                if (list2 != null && list2.Count > 0)
                {
                    bool flag = list2.Exists(drawObject2 => drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                    bool flag2 = list2.Exists(drawObject2 => drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                    CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_1 = CommonEnums.CutEdgeNotCutEdgeMode.None;
                    switch (cutEdgeNotCutEdgeMode_0)
                    {
                        case CommonEnums.CutEdgeNotCutEdgeMode.CutEdge:
                            cutEdgeNotCutEdgeMode_1 = CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge;
                            break;
                        case CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge:
                            cutEdgeNotCutEdgeMode_1 = CommonEnums.CutEdgeNotCutEdgeMode.CutEdge;
                            break;
                        case CommonEnums.CutEdgeNotCutEdgeMode.None:
                        default:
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
                        List<IDrawObject> list3 = [.. list2.Where(drawObject2 => !drawObject2.ShapeParam.IsGenerated && drawObject2.OperationMode.Mode != CommonEnums.EOperationMode.Loop)];
                        for (int num = 0; num < list3.Count; num++)
                        {
                            Smethod26(bool_0: true, cutEdgeNotCutEdgeMode_1, list3[num]);
                        }
                    }
                    else if (cutEdgeNotCutEdgeMode_1 == CommonEnums.CutEdgeNotCutEdgeMode.None)
                    {
                        List<IDrawObject> list4 = [.. list2.Where(drawObject2 => drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode is CommonEnums.CutEdgeNotCutEdgeMode.CutEdge or CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge)];
                        if (list4 != null && list4.Count > 0 && !list4.Exists(drawObject2 => drawObject2.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint))
                        {
                            list4.ForEach(drawObject2 =>
                            {
                                drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, cutEdgeNotCutEdgeMode_1);
                            });
                        }
                    }
                    List<List<IDrawObject>>? list_ = LoopHelper.HasLoops(list) ? LoopHelper.GetLoops(list) : null;
                    Smethod25(list_, list);
                    List<IDrawObject> list_2 = [.. list2.Where(drawObject2 => drawObject2.ShapeParam.IsGenerated)];
                    Smethod24(list_2, list);
                }
                return true;
            }
            return false;
        }

        private static bool Smethod23(bool bool_0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<IDrawObject> list = [.. list_0.Where(idrawObject_0 => !idrawObject_0.ShapeParam.IsGenerated && idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.Loop)];
                if (list != null && list.Count > 0)
                {
                    for (int num = 0; num < list.Count; num++)
                    {
                        Smethod26(bool_0, cutEdgeNotCutEdgeMode_0, list[num]);
                    }
                }
                List<List<IDrawObject>>? list_1 = LoopHelper.HasLoops(list_0) ? LoopHelper.GetLoops(list_0) : null;
                Smethod25(list_1, list_0);
                List<IDrawObject> list_2 = [.. list_0.Where(idrawObject_0 => idrawObject_0.ShapeParam.IsGenerated)];
                Smethod24(list_2, list_0);
                return true;
            }
            return false;
        }

        private static void Smethod24(List<IDrawObject> list_0, List<IDrawObject> list_1)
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
                        Smethod16(drawObject2, drawObject3, drawObject);
                    }
                }
            }
        }

        private static void Smethod25(List<List<IDrawObject>>? list_0, List<IDrawObject> list_1)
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
                int num = list_1.IndexOf(list[0]);
                if (num < 0)
                {
                    continue;
                }
                int num2 = list_1.IndexOf(list[^1]);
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
                        Smethod14(drawObject, drawObject2, list);
                    }
                }
            }
        }

        private static void Smethod26(bool bool_0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0, IDrawObject? idrawObject_0)
        {
            if (idrawObject_0 != null)
            {
                if (idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
                {
                    idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                }
                else if (idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.IsAppliedAutomatically)
                {
                    idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool_0, cutEdgeNotCutEdgeMode_0);
                }
            }
        }

        private static Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>>? Smethod27(List<IDrawObject> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<List<IDrawObject>> list = [];
                List<IDrawObject> list2 = [];
                List<List<IDrawObject>> list3 = [];
                List<IDrawObject> list4 = [];
                bool flag = LoopHelper.HasLoops(list_0);
                bool flag2 = CommonCutHelper.HasCommonCut(list_0);
                bool flag3 = false;
                if (flag2 && flag3)
                {
                    bool flag4 = false;
                    List<IDrawObject> list5 = [.. list_0.Where(drawObject8 => drawObject8.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore)];
                    if (list5 != null && list5.Count > 0)
                    {
                        for (int num = 0; num < list5.Count; num++)
                        {
                            IDrawObject drawObject = list5[num];
                            if (drawObject != null)
                            {
                                if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore && drawObject.OperationMode.PreviousMode == CommonEnums.EOperationMode.CommonCutConsider && drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.CutEdge)
                                {
                                    flag4 = true;
                                    drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                                }
                                else if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && drawObject.OperationMode.PreviousMode == CommonEnums.EOperationMode.CommoncutIgnore && drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.IsAppliedAutomatically && drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge)
                                {
                                    flag4 = true;
                                    drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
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
                                IDrawObject? idrawObject_ = list6.FirstOrDefault();
                                IDrawObject? idrawObject_2 = list6.LastOrDefault();
                                IDrawObject? drawObject2 = ShapeHelper.FindConnectedShape(idrawObject_, bool_0: true, bool_1: false, list_0, CommonConstants.MeetTolerance);
                                IDrawObject? drawObject3 = ShapeHelper.FindConnectedShape(idrawObject_2, bool_0: false, bool_1: true, list_0, CommonConstants.MeetTolerance);
                                if (drawObject2 != null && drawObject3 != null)
                                {
                                    Smethod14(drawObject2, drawObject3, list6);
                                    continue;
                                }
                                list6.ForEach(drawObject8 =>
                                {
                                    drawObject8.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                                });
                            }
                        }
                    }
                    if (flag4)
                    {
                        List<IDrawObject> list7 = [.. list_0.Where(drawObject8 => drawObject8.ShapeParam.IsGenerated)];
                        if (list7 != null && list7.Count > 0)
                        {
                            for (int num3 = 0; num3 < list7.Count; num3++)
                            {
                                IDrawObject drawObject4 = list7[num3];
                                if (drawObject4 != null)
                                {
                                    IDrawObject? drawObject5 = ShapeHelper.FindConnectedShape(drawObject4, bool_0: true, bool_1: false, list_0, CommonConstants.MeetTolerance);
                                    IDrawObject? drawObject6 = ShapeHelper.FindConnectedShape(drawObject4, bool_0: false, bool_1: true, list_0, CommonConstants.MeetTolerance);
                                    if (drawObject5 != null && drawObject6 != null)
                                    {
                                        Smethod16(drawObject5, drawObject6, drawObject4);
                                    }
                                    else
                                    {
                                        drawObject4.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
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
                            list.Add([.. list2]);
                            list2.Clear();
                        }
                        list4.Add(drawObject7);
                    }
                    else
                    {
                        if (list4.Count > 0)
                        {
                            list3.Add([.. list4]);
                            list4.Clear();
                        }
                        list2.Add(drawObject7);
                    }
                }
                if (list4.Count > 0)
                {
                    list3.Add([.. list4]);
                    list4.Clear();
                }
                if (list2.Count > 0)
                {
                    list.Add([.. list2]);
                    list2.Clear();
                }
                if (list != null && list.Count != 0)
                {
                    List<List<IDrawObject>>? list8 = ShapeHelper.MergeShapesAccordingToConnection(list, bool0: false, bool1: true, CommonConstants.MeetTolerance);
                    if (list8 != null && list8.Count != 0)
                    {
                        List<List<IDrawObject>> list9 = list3;
                        _ = list9.RemoveAll(list10 => list10 == null || list10.Count == 0);
                        return new Tuple<List<List<IDrawObject>>, List<List<IDrawObject>>>(list8, list9);
                    }
                    return null;
                }
                return null;
            }
            return null;
        }

        private static void Smethod29(RemoveCutEdgeNotCutEdgeMode removeCutEdgeNotCutEdgeMode_0, CAMShapeTool? camshapeTool_0)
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

        public static void RemoveCutEdgeNotCutEdge(RemoveCutEdgeNotCutEdgeMode removeCutEdgeNotCutEdgeMode0, CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 != null)
            {
                Smethod30(removeCutEdgeNotCutEdgeMode0, closeShapeTool0.CloseShapeParam.DrawingObjects);
            }
        }

        private static void Smethod30(RemoveCutEdgeNotCutEdgeMode removeCutEdgeNotCutEdgeMode_0, List<IDrawObject> list_0)
        {
            if (list_0 == null || list_0.Count == 0 || !Smethod5(list_0))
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
                        drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.None);
                    }
                }
            }
        }

    }
}
