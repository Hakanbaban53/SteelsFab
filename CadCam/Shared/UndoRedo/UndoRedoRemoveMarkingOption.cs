using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRemoveMarkingOption : IUndoRedoBase
    {

        [ProtoMember(4)]
        public Dictionary<string, List<MappedData>>? CamShapeAndMarkedShapesMapping;

        [ProtoMember(1)]
        public MarkingOptions MarkingOptionType { get; set; }

        [ProtoMember(2)]
        public Dictionary<string, List<CloseShapeTool>>? CamShapeAndMakedShapes { get; set; }

        [ProtoMember(3)]
        public Dictionary<string, List<IDrawObject>>? DrawObjectsWithParentShapes { get; set; }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions0, Dictionary<string, List<CloseShapeTool>> dictionary0)
        {
            MarkingOptionType = markingOptions0;
            CamShapeAndMakedShapes = dictionary0;
        }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions0, Dictionary<string, List<IDrawObject>> dictionary0)
        {
            MarkingOptionType = markingOptions0;
            DrawObjectsWithParentShapes = dictionary0;
        }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions0, Dictionary<string, List<MappedData>> dictionary0)
        {
            MarkingOptionType = markingOptions0;
            CamShapeAndMarkedShapesMapping = dictionary0;
        }

        private Dictionary<string, List<IDrawObject>> RequireDrawObjectsWithParentShapes()
        {
            return DrawObjectsWithParentShapes ?? throw new UnreachableException("DrawObjectsWithParentShapes has no value.");
        }

        private Dictionary<string, List<MappedData>> RequireCamShapeAndMarkedShapesMapping()
        {
            return CamShapeAndMarkedShapesMapping ?? throw new UnreachableException("CamShapeAndMarkedShapesMapping has no value.");
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            try
            {
                switch (MarkingOptionType)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape in RequireDrawObjectsWithParentShapes())
                                {
                                    if (drawObjectsWithParentShape.Value != null)
                                    {
                                        canvas.DataModel.AddObjects(drawObjectsWithParentShape.Value);
                                    }
                                }
                                break;
                            }
                            CamCanvas? wPFCamCanvas3 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string string_2 = item.Key;
                                CAMShapeTool? cAMShapeTool3 = (wPFCamCanvas3 ?? throw new UnreachableException("wPFCamCanvas3 has no value.")).DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(camshapeTool_0 => camshapeTool_0.UniqueID.Equals(string_2, StringComparison.Ordinal));
                                if (cAMShapeTool3 == null)
                                {
                                    continue;
                                }
                                List<MappedData> mappedDatas = item.Value;
                                List<CloseShapeTool> collection2 = [.. mappedDatas.Select(mappedData => mappedData.MarkedCloseShape)];
                                cAMShapeTool3.CAMShapeParam.MarkingShapes.AddRange(collection2);
                                foreach (MappedData otherMappedData in item.Value)
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (closedShapeInnerObject.Id.Equals(otherMappedData.ParentCloseShapeId, StringComparison.Ordinal))
                                        {
                                            closedShapeInnerObject.CloseShapeParam.RequireMarkingMappingShapes().Add(otherMappedData.MarkedCloseShape);
                                            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(closedShapeInnerObject);
                                            break;
                                        }
                                    }
                                }
                                cAMShapeTool3.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.PierceDrillingPoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape2 in RequireDrawObjectsWithParentShapes())
                                {
                                    if (drawObjectsWithParentShape2.Value != null)
                                    {
                                        canvas.DataModel.AddObjects(drawObjectsWithParentShape2.Value);
                                    }
                                }
                                break;
                            }
                            CamCanvas? wPFCamCanvas2 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item3 in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string string_1 = item3.Key;
                                CAMShapeTool? cAMShapeTool2 = (wPFCamCanvas2 ?? throw new UnreachableException("wPFCamCanvas2 has no value.")).GetCamShapes().FirstOrDefault(camshapeTool_0 => camshapeTool_0.UniqueID.Equals(string_1, StringComparison.Ordinal));
                                if (cAMShapeTool2 == null)
                                {
                                    continue;
                                }
                                List<MappedData> otherMappedDatas = item3.Value;
                                List<CloseShapeTool> collection = [.. otherMappedDatas.Select(mappedData => mappedData.MarkedCloseShape)];
                                cAMShapeTool2.CAMShapeParam.OpenShapes.AddRange(collection);
                                foreach (MappedData thirdMappedData in item3.Value)
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject2 in cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (closedShapeInnerObject2.Id.Equals(thirdMappedData.ParentCloseShapeId, StringComparison.Ordinal))
                                        {
                                            closedShapeInnerObject2.CloseShapeParam.RequireMarkingMappingShapes().Add(thirdMappedData.MarkedCloseShape);
                                            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(closedShapeInnerObject2);
                                            break;
                                        }
                                    }
                                }
                                cAMShapeTool2.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCirclePoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape3 in RequireDrawObjectsWithParentShapes())
                                {
                                    if (drawObjectsWithParentShape3.Value == null)
                                    {
                                        continue;
                                    }
                                    foreach (IDrawObject drawObject in drawObjectsWithParentShape3.Value)
                                    {
                                        drawObject.SetOperationMode(CommonEnums.EOperationMode.Marking);
                                    }
                                }
                                break;
                            }
                            CamCanvas? wPFCamCanvas4 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item6 in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string string_3 = item6.Key;
                                CAMShapeTool? cAMShapeTool4 = (wPFCamCanvas4 ?? throw new UnreachableException("wPFCamCanvas4 has no value.")).GetCamShapes().FirstOrDefault(camshapeTool_0 => camshapeTool_0.UniqueID.Equals(string_3, StringComparison.Ordinal));
                                if (cAMShapeTool4 == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator enumerator = item6.Value.GetEnumerator())
                                {
                                    while (enumerator.MoveNext())
                                    {
                                        Func<CloseShapeTool, bool>? func = null;
                                        MappedData fourthMappedData = enumerator.Current;
                                        List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool4.CAMShapeParam.ClosedShapeInnerObjects;
                                        func = closeShapeTool => closeShapeTool.Id.Equals(fourthMappedData.ParentCloseShapeId, StringComparison.Ordinal);
                                        CloseShapeTool? closeShape = closedShapeInnerObjects.FirstOrDefault(func);
                                        if (closeShape != null)
                                        {
                                            closeShape.SetOperationMode(CommonEnums.EOperationMode.Marking);
                                            closeShape.IsMarkingCommandApplied = true;
                                            closeShape.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
                                            {
                                                idrawObject_0.SetOperationMode(CommonEnums.EOperationMode.Marking);
                                                idrawObject_0.IsMarkingCommandApplied = closeShape.IsMarkingCommandApplied;
                                            });
                                            _ = cAMShapeTool4.CAMShapeParam.ClosedShapeInnerObjects.Remove(closeShape);
                                            cAMShapeTool4.CAMShapeParam.MarkingShapes.Add(closeShape);
                                        }
                                    }
                                }
                                cAMShapeTool4.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCenterCross:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape4 in RequireDrawObjectsWithParentShapes())
                                {
                                    if (drawObjectsWithParentShape4.Value != null)
                                    {
                                        canvas.DataModel.AddObjects(drawObjectsWithParentShape4.Value);
                                    }
                                }
                                break;
                            }
                            CamCanvas? wPFCamCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item7 in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string string_0 = item7.Key;
                                List<MappedData> value = item7.Value;
                                CAMShapeTool? cAMShapeTool = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).GetCamShapes().FirstOrDefault(camshapeTool_0 => camshapeTool_0.UniqueID.Equals(string_0, StringComparison.Ordinal));
                                if (cAMShapeTool == null)
                                {
                                    continue;
                                }
                                foreach (MappedData item8 in value)
                                {
                                    cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange(item8.CrossMarkedCloseShape);
                                    foreach (CloseShapeTool closedShapeInnerObject3 in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (closedShapeInnerObject3.Id.Equals(item8.ParentCloseShapeId, StringComparison.Ordinal))
                                        {
                                            closedShapeInnerObject3.CloseShapeParam.RequireMarkingMappingShapes().AddRange(item8.CrossMarkedCloseShape);
                                            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(closedShapeInnerObject3);
                                            break;
                                        }
                                    }
                                }
                                cAMShapeTool.SetDirtyFlagOn();
                            }
                            break;
                        }
                    default:
                        break;
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            try
            {
                switch (MarkingOptionType)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape in RequireDrawObjectsWithParentShapes())
                                {
                                    if (drawObjectsWithParentShape.Value == null)
                                    {
                                        continue;
                                    }
                                    using List<IDrawObject>.Enumerator enumerator = drawObjectsWithParentShape.Value.GetEnumerator();
                                    while (enumerator.MoveNext())
                                    {
                                        Predicate<IDrawObject>? predicate4 = null;
                                        IDrawObject otherDrawObject = enumerator.Current;
                                        List<IDrawObject> activeDrawingObjects3 = canvas.DataModel.ActiveDrawingObjects;
                                        predicate4 = drawObject => drawObject.Id.Equals(otherDrawObject.Id, StringComparison.Ordinal);
                                        int index3 = activeDrawingObjects3.FindIndex(predicate4);
                                        if (!index3.Equals(-1))
                                        {
                                            canvas.DataModel.RemoveAtSilently(index3);
                                        }
                                    }
                                }
                                break;
                            }
                            CamCanvas? wPFCamCanvas3 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string string_2 = item.Key;
                                CAMShapeTool? camShape = (wPFCamCanvas3 ?? throw new UnreachableException("wPFCamCanvas3 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_2, StringComparison.Ordinal));
                                if (camShape == null)
                                {
                                    continue;
                                }
                                List<MappedData> mappedDatas = item.Value;
                                if (mappedDatas == null)
                                {
                                    continue;
                                }
                                mappedDatas.ForEach(mappedData =>
                                {
                                    _ = camShape.CAMShapeParam.MarkingShapes.Remove(mappedData.MarkedCloseShape);
                                });
                                mappedDatas.ForEach(mappedData =>
                                {
                                    camShape.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                    {
                                        if (closeShapeTool.CloseShapeParam.RequireMarkingMappingShapes().RemoveAll(obj => mappedData.MarkedCloseShape.Equals(obj)) > 0)
                                        {
                                            CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                        }
                                    });
                                });
                                camShape.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.PierceDrillingPoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape2 in RequireDrawObjectsWithParentShapes())
                                {
                                    if (drawObjectsWithParentShape2.Value == null)
                                    {
                                        continue;
                                    }
                                    using List<IDrawObject>.Enumerator otherEnumerator = drawObjectsWithParentShape2.Value.GetEnumerator();
                                    while (otherEnumerator.MoveNext())
                                    {
                                        Predicate<IDrawObject>? predicate3 = null;
                                        IDrawObject thirdDrawObject = otherEnumerator.Current;
                                        List<IDrawObject> activeDrawingObjects2 = canvas.DataModel.ActiveDrawingObjects;
                                        predicate3 = drawObject => drawObject.Id.Equals(thirdDrawObject.Id, StringComparison.Ordinal);
                                        int index2 = activeDrawingObjects2.FindIndex(predicate3);
                                        if (!index2.Equals(-1))
                                        {
                                            canvas.DataModel.RemoveAtSilently(index2);
                                        }
                                    }
                                }
                                break;
                            }
                            CamCanvas? wPFCamCanvas2 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item2 in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string string_1 = item2.Key;
                                CAMShapeTool? otherCamShape = (wPFCamCanvas2 ?? throw new UnreachableException("wPFCamCanvas2 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_1, StringComparison.Ordinal));
                                if (otherCamShape == null)
                                {
                                    continue;
                                }
                                List<MappedData> otherMappedDatas = item2.Value;
                                if (otherMappedDatas == null)
                                {
                                    continue;
                                }
                                otherMappedDatas.ForEach(mappedData =>
                                {
                                    _ = otherCamShape.CAMShapeParam.OpenShapes.Remove(mappedData.MarkedCloseShape);
                                });
                                otherMappedDatas.ForEach(mappedData =>
                                {
                                    otherCamShape.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                    {
                                        if (closeShapeTool.CloseShapeParam.RequireMarkingMappingShapes().RemoveAll(obj => mappedData.MarkedCloseShape.Equals(obj)) > 0)
                                        {
                                            CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                        }
                                    });
                                });
                                otherCamShape.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCirclePoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape3 in RequireDrawObjectsWithParentShapes())
                                {
                                    if (drawObjectsWithParentShape3.Value == null)
                                    {
                                        continue;
                                    }
                                    foreach (IDrawObject fourthDrawObject in drawObjectsWithParentShape3.Value)
                                    {
                                        fourthDrawObject.SetOperationMode(CommonEnums.EOperationMode.Cutting);
                                    }
                                }
                                break;
                            }
                            CamCanvas? wPFCamCanvas4 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item4 in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string string_3 = item4.Key;
                                CAMShapeTool? cAMShapeTool2 = (wPFCamCanvas4 ?? throw new UnreachableException("wPFCamCanvas4 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_3, StringComparison.Ordinal));
                                if (cAMShapeTool2 == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator thirdEnumerator = item4.Value.GetEnumerator())
                                {
                                    while (thirdEnumerator.MoveNext())
                                    {
                                        Func<CloseShapeTool, bool>? func = null;
                                        MappedData otherMappedData = thirdEnumerator.Current;
                                        List<CloseShapeTool> markingShapes2 = cAMShapeTool2.CAMShapeParam.MarkingShapes;
                                        func = closeShapeTool => closeShapeTool.Id.Equals(otherMappedData.ParentCloseShapeId, StringComparison.Ordinal);
                                        CloseShapeTool? closeShape = markingShapes2.FirstOrDefault(func);
                                        if (closeShape != null)
                                        {
                                            closeShape.SetOperationMode(CommonEnums.EOperationMode.Cutting);
                                            closeShape.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
                                            {
                                                drawObject.SetOperationMode(CommonEnums.EOperationMode.Cutting);
                                            });
                                            closeShape.IsMarkingCommandApplied = false;
                                            closeShape.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
                                            {
                                                drawObject.SetOperationMode(CommonEnums.EOperationMode.Cutting);
                                                drawObject.IsMarkingCommandApplied = closeShape.IsMarkingCommandApplied;
                                            });
                                            cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShape);
                                            _ = cAMShapeTool2.CAMShapeParam.MarkingShapes.Remove(closeShape);
                                        }
                                    }
                                }
                                cAMShapeTool2.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCenterCross:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape4 in RequireDrawObjectsWithParentShapes())
                                {
                                    if (drawObjectsWithParentShape4.Value == null)
                                    {
                                        continue;
                                    }
                                    using List<IDrawObject>.Enumerator fourthEnumerator = drawObjectsWithParentShape4.Value.GetEnumerator();
                                    while (fourthEnumerator.MoveNext())
                                    {
                                        Predicate<IDrawObject>? predicate = null;
                                        IDrawObject idrawObject_0 = fourthEnumerator.Current;
                                        List<IDrawObject> activeDrawingObjects = canvas.DataModel.ActiveDrawingObjects;
                                        predicate = drawObject => drawObject.Id.Equals(idrawObject_0.Id, StringComparison.Ordinal);
                                        int index = activeDrawingObjects.FindIndex(predicate);
                                        canvas.DataModel.RemoveAtSilently(index);
                                    }
                                }
                                break;
                            }
                            CamCanvas? wPFCamCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item5 in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string string_0 = item5.Key;
                                List<MappedData> value = item5.Value;
                                CAMShapeTool? cAMShapeTool = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_0, StringComparison.Ordinal));
                                if (cAMShapeTool == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator enumerator4 = value.GetEnumerator())
                                {
                                    while (enumerator4.MoveNext())
                                    {
                                        Predicate<CloseShapeTool>? predicate2 = null;
                                        MappedData thirdMappedData = enumerator4.Current;
                                        List<CloseShapeTool> markingShapes = cAMShapeTool.CAMShapeParam.MarkingShapes;
                                        predicate2 = closeShapeTool => thirdMappedData.CrossMarkedCloseShape.Any(closeShapeTool2 => closeShapeTool2.Id.Equals(closeShapeTool.Id, StringComparison.Ordinal));
                                        _ = markingShapes.RemoveAll(predicate2);
                                        cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                        {
                                            if (closeShapeTool.CloseShapeParam.RequireMarkingMappingShapes().RemoveAll(closeShapeTool2 => thirdMappedData.CrossMarkedCloseShape.Any(closeShapeTool3 => closeShapeTool3.Id.Equals(closeShapeTool2.Id, StringComparison.Ordinal))) > 0)
                                            {
                                                CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                            }
                                        });
                                    }
                                }
                                cAMShapeTool.SetDirtyFlagOn();
                            }
                            break;
                        }
                    default:
                        break;
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

    }
}
