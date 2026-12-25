using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class FlyCutCommand(CommonEnums.FlyCutAxisOption flyCutAxisOption1) : BaseCommand
    {
        private readonly CommonEnums.FlyCutAxisOption flyCutAxisOption_0 = flyCutAxisOption1;

        public override void Execute()
        {
            if (CanExecute())
            {
                Method0();
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null && CurrentCanvas.DataModel.ActiveDrawingObjects.Count > 0;
        }

        private void Method0()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            bool flag = false;
            List<IDrawObject> activeDrawingObjects = wPFCamCanvas.DataModel.ActiveDrawingObjects;
            foreach (CAMShapeTool item in activeDrawingObjects.Cast<CAMShapeTool>())
            {
                List<List<IDrawObject>>? list = Method_1(item, out Dictionary<CloseShapeTool, List<IDrawObject>> dictionary_);
                if (!list.IsNullOrEmpty() && (!list[0].IsNullOrEmpty() || !list[1].IsNullOrEmpty()))
                {
                    List<IDrawObject> list_ = list[0];
                    Method2(list_);
                    flag = true;
                    List<CloseShapeTool> ienumerable_ = Method6(list_);
                    if (ienumerable_.IsNullOrEmpty())
                    {
                        return;
                    }
                    List<CloseShapeTool> list2 = [];
                    list2 = (flyCutAxisOption_0 != CommonEnums.FlyCutAxisOption.XAxisCuttingDirection) ? CuttingOrderHelper.SetCloseShapesAsStrategy2(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Negetive, ienumerable_) : CuttingOrderHelper.SetCloseShapesAsStrategy4(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Positive, ienumerable_);
                    List<IDrawObject> list_2 = list[1];
                    Method2(list_2);
                    flag = true;
                    List<CloseShapeTool> ienumerable_2 = Method6(list_2);
                    if (ienumerable_2.IsNullOrEmpty())
                    {
                        return;
                    }
                    if (flyCutAxisOption_0 != CommonEnums.FlyCutAxisOption.XAxisCuttingDirection)
                    {
                        List<CloseShapeTool> collection = CuttingOrderHelper.SetCloseShapesAsStrategy4(CommonEnums.AxisDirection.Negetive, CommonEnums.AxisDirection.Negetive, ienumerable_2);
                        list2.AddRange(collection);
                    }
                    else
                    {
                        List<CloseShapeTool> collection2 = CuttingOrderHelper.SetCloseShapesAsStrategy2(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Negetive, ienumerable_2);
                        list2.AddRange(collection2);
                    }
                    PerformManualCutOnEachElligibleShapes(list2, dictionary_);
                }
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
            if (!flag)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NO_SHAPE_FOUND_FLYCUT"), CommonFunction.GetUIMessage("NO_SHAPE_FOUND"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
        }

        private List<List<IDrawObject>>? Method_1(CAMShapeTool camshapeTool_0, out Dictionary<CloseShapeTool, List<IDrawObject>> dictionary_0)
        {
            dictionary_0 = [];
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            if (camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count == 0)
            {
                return null;
            }
            List<IDrawObject> list = [];
            List<IDrawObject> list2 = [];
            List<List<IDrawObject>> list3 = [list, list2];
            List<List<IDrawObject>> result = list3;
            List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
            foreach (CloseShapeTool item in closedShapeInnerObjects)
            {
                if (item.IsCircle)
                {
                    continue;
                }
                LeadPoint? leadPoint = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).ToolPath.FindLeadPoint(item);
                if (leadPoint != null || !item.CloseShapeParam.DrawingObjects.TrueForAll(idrawObject_0 => idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.None) || !ShapeHelper.IsRectangleOfLines(item.CloseShapeParam.DrawingObjects))
                {
                    continue;
                }
                List<List<IDrawObject>>? list4 = Method3(flyCutAxisOption_0, item.CloseShapeParam.DrawingObjects);
                if (!list4.IsNullOrEmpty())
                {
                    List<IDrawObject>? list5 = list4.FirstOrDefault();
                    if (list5 != null)
                    {
                        list.AddRange(list5);
                    }
                    List<IDrawObject>? list6 = (list4.Count > 1) ? list4[1] : null;
                    if (list6 != null)
                    {
                        list2.AddRange(list6);
                    }
                    dictionary_0.Add(item, [.. (list5 ?? throw new UnreachableException("list5 has no value.")).Union(list6 ?? throw new UnreachableException("list6 has no value."))]);
                }
            }
            return result;
        }

        private void Method2(List<IDrawObject> list_0)
        {
            foreach (IDrawObject item in list_0.ToList())
            {
                UnitPoint midPoint = ShapeHelper.GetMidPoint(item);
                Method7(midPoint);
            }
        }

        private static List<List<IDrawObject>>? Method3(CommonEnums.FlyCutAxisOption flyCutAxisOption_1, List<IDrawObject> list_0)
        {
            IEnumerable<LineTool> enumerable = list_0.Where(idrawObject_0 => !idrawObject_0.ShapeParam.IsGeneratedObject()).OfType<LineTool>();
            if (enumerable.IsNullOrEmpty())
            {
                return null;
            }
            List<IDrawObject> list = [];
            List<IDrawObject> list2 = [];
            List<List<IDrawObject>> list3 = [list, list2];
            List<List<IDrawObject>> result = list3;
            switch (flyCutAxisOption_1)
            {
                case CommonEnums.FlyCutAxisOption.XAxisCuttingDirection:
                    {
                        IOrderedEnumerable<LineTool> iorderedEnumerable_2 = from lineTool_1 in enumerable
                                                                            where ShapeHelper.IsSameAngle(lineTool_1.LineParam.Angle, 0.0)
                                                                            orderby lineTool_1.LineParam.StartPoint.X
                                                                            select lineTool_1;
                        list.AddRange(iorderedEnumerable_2);
                        IOrderedEnumerable<LineTool> collection3 = from lineTool_1 in enumerable
                                                                   where !iorderedEnumerable_2.Contains(lineTool_1) && ShapeHelper.IsSameAngle(lineTool_1.LineParam.Angle, 180.0)
                                                                   orderby lineTool_1.LineParam.StartPoint.X descending
                                                                   select lineTool_1;
                        list.AddRange(collection3);
                        IOrderedEnumerable<LineTool> iorderedEnumerable_3 = from lineTool_1 in enumerable
                                                                            where ShapeHelper.IsSameAngle(lineTool_1.LineParam.Angle, 90.0)
                                                                            orderby lineTool_1.LineParam.StartPoint.Y
                                                                            select lineTool_1;
                        list2.AddRange(iorderedEnumerable_3);
                        IOrderedEnumerable<LineTool> collection4 = from lineTool_1 in enumerable
                                                                   where !iorderedEnumerable_3.Contains(lineTool_1) && ShapeHelper.IsSameAngle(lineTool_1.LineParam.Angle, 270.0)
                                                                   orderby lineTool_1.LineParam.StartPoint.Y descending
                                                                   select lineTool_1;
                        list2.AddRange(collection4);
                        break;
                    }
                case CommonEnums.FlyCutAxisOption.YAxisCuttingDirection:
                    {
                        IOrderedEnumerable<LineTool> iorderedEnumerable_0 = from lineTool_1 in enumerable
                                                                            where ShapeHelper.IsSameAngle(lineTool_1.LineParam.Angle, 90.0)
                                                                            orderby lineTool_1.LineParam.StartPoint.Y
                                                                            select lineTool_1;
                        list.AddRange(iorderedEnumerable_0);
                        IOrderedEnumerable<LineTool> collection = from lineTool_1 in enumerable
                                                                  where !iorderedEnumerable_0.Contains(lineTool_1) && ShapeHelper.IsSameAngle(lineTool_1.LineParam.Angle, 270.0)
                                                                  orderby lineTool_1.LineParam.StartPoint.Y descending
                                                                  select lineTool_1;
                        list.AddRange(collection);
                        IOrderedEnumerable<LineTool> iorderedEnumerable_1 = from lineTool_1 in enumerable
                                                                            where ShapeHelper.IsSameAngle(lineTool_1.LineParam.Angle, 0.0)
                                                                            orderby lineTool_1.LineParam.StartPoint.X
                                                                            select lineTool_1;
                        list2.AddRange(iorderedEnumerable_1);
                        IOrderedEnumerable<LineTool> collection2 = from lineTool_1 in enumerable
                                                                   where !iorderedEnumerable_1.Contains(lineTool_1) && ShapeHelper.IsSameAngle(lineTool_1.LineParam.Angle, 180.0)
                                                                   orderby lineTool_1.LineParam.StartPoint.X descending
                                                                   select lineTool_1;
                        list2.AddRange(collection2);
                        break;
                    }
                case CommonEnums.FlyCutAxisOption.Cancel:
                default:
                    break;
            }
            return result;
        }

        private static List<CloseShapeTool> Method6(List<IDrawObject> list_0)
        {
            List<CloseShapeTool> list = [];
            try
            {
                for (int i = 0; i < list_0.Count; i++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(i, list_0.Count);
                    LineTool lineTool = (LineTool)list_0[i];
                    LineTool lineTool2 = (LineTool)list_0[nextIndex];
                    bool flag = ShapeHelper.IsObjectsConnected(lineTool, lineTool2, bool0: false, bool1: true);
                    int num = i + 1;
                    List<IDrawObject> list2 = [];
                    while (flag && lineTool.LineParam.Angle.EqualsInPrecision(lineTool2.LineParam.Angle, 0.1))
                    {
                        list2.Add(lineTool);
                        lineTool = lineTool2;
                        num++;
                        if (num < list_0.Count)
                        {
                            lineTool2 = (LineTool)list_0[num];
                            if (!(flag = ShapeHelper.IsObjectsConnected(lineTool, lineTool2, bool0: false, bool1: true)))
                            {
                                list2.Add(lineTool);
                                i = num - 1;
                                break;
                            }
                            continue;
                        }
                        list2.Add(lineTool);
                        i = num - 1;
                        break;
                    }
                    if (!list2.IsNullOrEmpty())
                    {
                        CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(bool0: false, list2)
                            ?? throw new InvalidOperationException("A fly-cut contour must contain drawing objects.");
                        closeShapeTool.UpdateLocation();
                        closeShapeTool.UpdateMeasurementsAndLocation();
                        list.Add(closeShapeTool);
                    }
                    else
                    {
                        CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromDrawObject(lineTool);
                        closeShapeTool2.UpdateLocation();
                        closeShapeTool2.UpdateMeasurementsAndLocation();
                        list.Add(closeShapeTool2);
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return list;
        }

        private void Method7(UnitPoint unitPoint_1)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }

            try
            {
                ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint_1);
                if (@class == null)
                {
                    return;
                }
                double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
                if (num > 3.0)
                {
                    num = 3.0;
                }
                ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, unitPoint_1, wPFCamCanvas, null, num, bool_0: false);
                if (class2 == null || class2.Int32_0 < 0)
                {
                    return;
                }
                CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
                if (closeShapeTool_ == null)
                {
                    return;
                }
                if (Method10(closeShapeTool_))
                {
                    wPFCamCanvas.DoInvalidate();
                    return;
                }
                IDrawObject idrawObject_ = closeShapeTool_.CloseShapeParam.DrawingObjects[class2.Int32_0];
                if (!CutEdgeNotCutEdgeHelper.CanSetMode(idrawObject_))
                {
                    return;
                }
                List<IDrawObject> list = closeShapeTool_.CloseShapeParam.DrawingObjects.CloneWithSameId(bool0: true);
                if (!CutEdgeNotCutEdgeHelper.SetCutEdge(idrawObject_, closeShapeTool_))
                {
                    closeShapeTool_.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_.CloseShapeParam.DrawingObjects.AddRange(list);
                    closeShapeTool_.InvalidateContourRegion();
                    return;
                }
                @class.CAMShapeTool_0.ShapeParam.SetDirty(isDirty: true);
                CAMShapeTool cAMShapeTool_ = class2.CAMShapeTool_0;
                List<IUndoRedoBase> list2 = [new UndoRedoCutEdgeNotCutEdge(cAMShapeTool_.UniqueID, closeShapeTool_.Id, list)];
                List<IUndoRedoBase> list3 = list2;
                if (list3 != null)
                {
                    if (list3.Count == 1)
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoCutEdgeNotCutEdge(cAMShapeTool_.UniqueID, closeShapeTool_.Id, list));
                    }
                    else if (list3.Count > 1)
                    {
                        CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        for (int i = 0; i < list3.Count; i++)
                        {
                            IUndoRedoBase undoRedoBase = list3[i];
                            if (undoRedoBase != null)
                            {
                                wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoBase);
                            }
                        }
                        CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                    }
                }
                cAMShapeTool_.InvalidateOverlayGeometry();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            wPFCamCanvas.DoInvalidate();
        }

        private static bool Method10(CloseShapeTool closeShapeTool_0)
        {
            return LeadPoint.HasSideAndBevelTransition(closeShapeTool_0);
        }

        public void PerformManualCutOnEachElligibleShapes(IReadOnlyList<CloseShapeTool> list0, Dictionary<CloseShapeTool, List<IDrawObject>> dictionary0)
        {
            if (list0.IsNullOrEmpty())
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(dictionary0);
            try
            {
                CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
                wPFCamCanvas.MCurrentShape = CommonEnums.EShape.LeadInLeadOut;
                Configuration configuration = Configuration.GetConfiguration();
                bool pipeZeroLeadInOut = configuration.PipeZeroLeadInOut;
                configuration.PipeZeroLeadInOut = true;
                LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
                bool flag = false;
                HashSet<CloseShapeTool> hashSet = [];
                foreach (CloseShapeTool item in list0)
                {
                    if (item.CloseShapeParam.DrawingObjects.FirstOrDefault() is LineTool { ObjectType: CommonEnums.EShape.Line } lineTool)
                    {
                        UnitPoint midPoint = ShapeHelper.GetMidPoint(lineTool);
                        ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, midPoint, bool_0: false, bool_1: true);
                        if (@class == null)
                        {
                            return;
                        }
                        CloseShapeTool closeShapeTool = @class.IDrawObject_0 as CloseShapeTool ?? throw new UnreachableException("IDrawObject_0 has no value.");
                        if (!hashSet.Contains(@class.IDrawObject_0))
                        {
                            _ = hashSet.Add(closeShapeTool);
                        }
                        bool boolean_ = @class.Boolean_0;
                        IDrawObject iDrawObject_ = @class.IDrawObject_0;
                        CAMShapeTool cAMShapeTool_ = @class.CAMShapeTool_0;
                        Smethod0(closeShapeTool, dictionary0, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                        lineTool.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                        item.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
                        {
                            idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                        });
                        _ = wPFCamCanvas.ToolPath.FindLeadPointIndex(iDrawObject_, midPoint);
                        LeadHelper.SetLeadValidationParameters();
                        flag = LeadHelper.TryAddLeadPointAt(iDrawObject_, cAMShapeTool_, midPoint, wPFCamCanvas, boolean_);
                    }
                }
                foreach (CloseShapeTool item2 in hashSet)
                {
                    Smethod0(item2, dictionary0, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                }
                if (!flag && !CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.ShowInvalidCAxisWarningMessage(wPFCamCanvas);
                }
                configuration.PipeZeroLeadInOut = pipeZeroLeadInOut;
                LeadHelper.ShowLeadDistortionWarning();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void Smethod0(CloseShapeTool closeShapeTool_0, Dictionary<CloseShapeTool, List<IDrawObject>> dictionary_0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode_0)
        {
            List<IDrawObject> list = dictionary_0[closeShapeTool_0];
            foreach (IDrawObject item in list)
            {
                item.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, cutEdgeNotCutEdgeMode_0);
            }
        }

        public static void CleaupAndReset(LeadPoint? leadPoint0)
        {
            if (leadPoint0 == null || leadPoint0 is not CutEdgeNotCutEdgeCloseShapeLeadPoint || leadPoint0.FlyCutData == null || leadPoint0.OriginalDrawObject is not CloseShapeTool closeShapeTool)
            {
                return;
            }
            closeShapeTool.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                if (idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Mode is CommonEnums.CutEdgeNotCutEdgeMode.CutEdge or CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge)
                {
                    idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.None);
                }
            });
            leadPoint0.RequireCamShape().ShapeParam.SetDirty(isDirty: true);
        }

    }
}
