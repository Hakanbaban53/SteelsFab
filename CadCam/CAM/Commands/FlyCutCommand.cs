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
                    List<CloseShapeTool> closeShapes = [];
                    closeShapes = (flyCutAxisOption_0 != CommonEnums.FlyCutAxisOption.XAxisCuttingDirection) ? CuttingOrderHelper.SetCloseShapesAsStrategy2(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Negetive, ienumerable_) : CuttingOrderHelper.SetCloseShapesAsStrategy4(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Positive, ienumerable_);
                    List<IDrawObject> drawObjects = list[1];
                    Method2(drawObjects);
                    flag = true;
                    List<CloseShapeTool> otherCloseShapes = Method6(drawObjects);
                    if (otherCloseShapes.IsNullOrEmpty())
                    {
                        return;
                    }
                    if (flyCutAxisOption_0 != CommonEnums.FlyCutAxisOption.XAxisCuttingDirection)
                    {
                        List<CloseShapeTool> collection = CuttingOrderHelper.SetCloseShapesAsStrategy4(CommonEnums.AxisDirection.Negetive, CommonEnums.AxisDirection.Negetive, otherCloseShapes);
                        closeShapes.AddRange(collection);
                    }
                    else
                    {
                        List<CloseShapeTool> collection2 = CuttingOrderHelper.SetCloseShapesAsStrategy2(CommonEnums.AxisDirection.Positive, CommonEnums.AxisDirection.Negetive, otherCloseShapes);
                        closeShapes.AddRange(collection2);
                    }
                    PerformManualCutOnEachElligibleShapes(closeShapes, dictionary_);
                }
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
            if (!flag)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("NO_SHAPE_FOUND_FLYCUT"), CommonFunction.GetUIMessage("NO_SHAPE_FOUND"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            }
        }

        private List<List<IDrawObject>>? Method_1(CAMShapeTool camShape, out Dictionary<CloseShapeTool, List<IDrawObject>> dictionary_0)
        {
            dictionary_0 = [];
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            if (camShape.CAMShapeParam.ClosedShapeInnerObjects.Count == 0)
            {
                return null;
            }
            List<IDrawObject> list = [];
            List<IDrawObject> drawObjects = [];
            List<List<IDrawObject>> otherDrawObjects = [list, drawObjects];
            List<List<IDrawObject>> result = otherDrawObjects;
            List<CloseShapeTool> closedShapeInnerObjects = camShape.CAMShapeParam.ClosedShapeInnerObjects;
            foreach (CloseShapeTool item in closedShapeInnerObjects)
            {
                if (item.IsCircle)
                {
                    continue;
                }
                LeadPoint? leadPoint = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).ToolPath.FindLeadPoint(item);
                if (leadPoint != null || !item.CloseShapeParam.DrawingObjects.TrueForAll(drawObject => drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode == CommonEnums.CutEdgeNotCutEdgeMode.None) || !ShapeHelper.IsRectangleOfLines(item.CloseShapeParam.DrawingObjects))
                {
                    continue;
                }
                List<List<IDrawObject>>? thirdDrawObjects = Method3(flyCutAxisOption_0, item.CloseShapeParam.DrawingObjects);
                if (!thirdDrawObjects.IsNullOrEmpty())
                {
                    List<IDrawObject>? fourthDrawObjects = thirdDrawObjects.FirstOrDefault();
                    if (fourthDrawObjects != null)
                    {
                        list.AddRange(fourthDrawObjects);
                    }
                    List<IDrawObject>? list6 = (thirdDrawObjects.Count > 1) ? thirdDrawObjects[1] : null;
                    if (list6 != null)
                    {
                        drawObjects.AddRange(list6);
                    }
                    dictionary_0.Add(item, [.. (fourthDrawObjects ?? throw new UnreachableException("list5 has no value.")).Union(list6 ?? throw new UnreachableException("list6 has no value."))]);
                }
            }
            return result;
        }

        private void Method2(List<IDrawObject> drawObjects)
        {
            foreach (IDrawObject item in drawObjects.ToList())
            {
                UnitPoint midPoint = ShapeHelper.GetMidPoint(item);
                Method7(midPoint);
            }
        }

        private static List<List<IDrawObject>>? Method3(CommonEnums.FlyCutAxisOption flyCutAxisOption, List<IDrawObject> drawingObjects)
        {
            IEnumerable<LineTool> enumerable = drawingObjects.Where(drawObject => !drawObject.ShapeParam.IsGeneratedObject()).OfType<LineTool>();
            if (enumerable.IsNullOrEmpty())
            {
                return null;
            }
            List<IDrawObject> list = [];
            List<IDrawObject> drawObjects = [];
            List<List<IDrawObject>> otherDrawObjects = [list, drawObjects];
            List<List<IDrawObject>> result = otherDrawObjects;
            switch (flyCutAxisOption)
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
                        drawObjects.AddRange(iorderedEnumerable_3);
                        IOrderedEnumerable<LineTool> collection4 = from lineTool_1 in enumerable
                                                                   where !iorderedEnumerable_3.Contains(lineTool_1) && ShapeHelper.IsSameAngle(lineTool_1.LineParam.Angle, 270.0)
                                                                   orderby lineTool_1.LineParam.StartPoint.Y descending
                                                                   select lineTool_1;
                        drawObjects.AddRange(collection4);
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
                        drawObjects.AddRange(iorderedEnumerable_1);
                        IOrderedEnumerable<LineTool> collection2 = from lineTool_1 in enumerable
                                                                   where !iorderedEnumerable_1.Contains(lineTool_1) && ShapeHelper.IsSameAngle(lineTool_1.LineParam.Angle, 180.0)
                                                                   orderby lineTool_1.LineParam.StartPoint.X descending
                                                                   select lineTool_1;
                        drawObjects.AddRange(collection2);
                        break;
                    }
                case CommonEnums.FlyCutAxisOption.Cancel:
                default:
                    break;
            }
            return result;
        }

        private static List<CloseShapeTool> Method6(List<IDrawObject> drawObjects)
        {
            List<CloseShapeTool> list = [];
            try
            {
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    int nextIndex = ShapeHelper.GetNextIndex(i, drawObjects.Count);
                    LineTool lineTool = (LineTool)drawObjects[i];
                    LineTool line = (LineTool)drawObjects[nextIndex];
                    bool flag = ShapeHelper.IsObjectsConnected(lineTool, line, bool0: false, bool1: true);
                    int num = i + 1;
                    List<IDrawObject> otherDrawObjects = [];
                    while (flag && lineTool.LineParam.Angle.EqualsInPrecision(line.LineParam.Angle, 0.1))
                    {
                        otherDrawObjects.Add(lineTool);
                        lineTool = line;
                        num++;
                        if (num < drawObjects.Count)
                        {
                            line = (LineTool)drawObjects[num];
                            if (!(flag = ShapeHelper.IsObjectsConnected(lineTool, line, bool0: false, bool1: true)))
                            {
                                otherDrawObjects.Add(lineTool);
                                i = num - 1;
                                break;
                            }
                            continue;
                        }
                        otherDrawObjects.Add(lineTool);
                        i = num - 1;
                        break;
                    }
                    if (!otherDrawObjects.IsNullOrEmpty())
                    {
                        CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(bool0: false, otherDrawObjects)
                            ?? throw new InvalidOperationException("A fly-cut contour must contain drawing objects.");
                        closeShapeTool.UpdateLocation();
                        closeShapeTool.UpdateMeasurementsAndLocation();
                        list.Add(closeShapeTool);
                    }
                    else
                    {
                        CloseShapeTool closeShapeFromDrawObject = CloseShapeTool.CreateCloseShapeFromDrawObject(lineTool);
                        closeShapeFromDrawObject.UpdateLocation();
                        closeShapeFromDrawObject.UpdateMeasurementsAndLocation();
                        list.Add(closeShapeFromDrawObject);
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return list;
        }

        private void Method7(UnitPoint unitPoint)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }

            try
            {
                ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint);
                if (@class == null)
                {
                    return;
                }
                double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
                if (num > 3.0)
                {
                    num = 3.0;
                }
                ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, unitPoint, wPFCamCanvas, null, num, bool_0: false);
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
                List<IUndoRedoBase> undoRedoBases = [new UndoRedoCutEdgeNotCutEdge(cAMShapeTool_.UniqueID, closeShapeTool_.Id, list)];
                List<IUndoRedoBase> otherUndoRedoBases = undoRedoBases;
                if (otherUndoRedoBases != null)
                {
                    if (otherUndoRedoBases.Count == 1)
                    {
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoCutEdgeNotCutEdge(cAMShapeTool_.UniqueID, closeShapeTool_.Id, list));
                    }
                    else if (otherUndoRedoBases.Count > 1)
                    {
                        CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        for (int i = 0; i < otherUndoRedoBases.Count; i++)
                        {
                            IUndoRedoBase undoRedoBase = otherUndoRedoBases[i];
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

        private static bool Method10(CloseShapeTool closeShape)
        {
            return LeadPoint.HasSideAndBevelTransition(closeShape);
        }

        public void PerformManualCutOnEachElligibleShapes(IReadOnlyList<CloseShapeTool> closeShapes, Dictionary<CloseShapeTool, List<IDrawObject>> dictionary0)
        {
            if (closeShapes.IsNullOrEmpty())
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
                foreach (CloseShapeTool item in closeShapes)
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
                        lineTool.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                        item.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
                        {
                            drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                        });
                        _ = wPFCamCanvas.ToolPath.FindLeadPointIndex(iDrawObject_, midPoint);
                        LeadHelper.SetLeadValidationParameters();
                        flag = LeadHelper.TryAddLeadPointAt(iDrawObject_, cAMShapeTool_, midPoint, wPFCamCanvas, boolean_);
                    }
                }
                foreach (CloseShapeTool closeShape in hashSet)
                {
                    Smethod0(closeShape, dictionary0, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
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

        private static void Smethod0(CloseShapeTool closeShape, Dictionary<CloseShapeTool, List<IDrawObject>> dictionary_0, CommonEnums.CutEdgeNotCutEdgeMode cutEdgeNotCutEdgeMode)
        {
            List<IDrawObject> list = dictionary_0[closeShape];
            foreach (IDrawObject item in list)
            {
                item.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, cutEdgeNotCutEdgeMode);
            }
        }

        public static void CleaupAndReset(LeadPoint? leadPoint)
        {
            if (leadPoint == null || leadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint || leadPoint.FlyCutData == null || leadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool)
            {
                return;
            }
            closeShapeTool.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
            {
                if (drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode is CommonEnums.CutEdgeNotCutEdgeMode.CutEdge or CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge)
                {
                    drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.None);
                }
            });
            leadPoint.RequireCamShape().ShapeParam.SetDirty(isDirty: true);
        }

    }
}
