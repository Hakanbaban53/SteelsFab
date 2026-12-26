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

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions, Dictionary<string, List<CloseShapeTool>> camShapeAndMakedShapes)
        {
            MarkingOptionType = markingOptions;
            CamShapeAndMakedShapes = camShapeAndMakedShapes;
        }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions, Dictionary<string, List<IDrawObject>> drawObjectsWithParentShapes)
        {
            MarkingOptionType = markingOptions;
            DrawObjectsWithParentShapes = drawObjectsWithParentShapes;
        }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions, Dictionary<string, List<MappedData>> camShapeAndMarkedShapesMapping)
        {
            MarkingOptionType = markingOptions;
            CamShapeAndMarkedShapesMapping = camShapeAndMarkedShapesMapping;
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
                            CamCanvas? camCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string camShapeId = item.Key;
                                CAMShapeTool? camShapeTool = (camCanvas ?? throw new UnreachableException("wPFCamCanvas3 has no value.")).DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(camShape => camShape.UniqueID.Equals(camShapeId, StringComparison.Ordinal));
                                if (camShapeTool == null)
                                {
                                    continue;
                                }
                                List<MappedData> mappedDatas = item.Value;
                                List<CloseShapeTool> otherCollection = [.. mappedDatas.Select(mappedData => mappedData.MarkedCloseShape)];
                                camShapeTool.CAMShapeParam.MarkingShapes.AddRange(otherCollection);
                                foreach (MappedData otherMappedData in item.Value)
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject in camShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (closedShapeInnerObject.Id.Equals(otherMappedData.ParentCloseShapeId, StringComparison.Ordinal))
                                        {
                                            closedShapeInnerObject.CloseShapeParam.RequireMarkingMappingShapes().Add(otherMappedData.MarkedCloseShape);
                                            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(closedShapeInnerObject);
                                            break;
                                        }
                                    }
                                }
                                camShapeTool.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.PierceDrillingPoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> otherDrawObjectsWithParentShape in RequireDrawObjectsWithParentShapes())
                                {
                                    if (otherDrawObjectsWithParentShape.Value != null)
                                    {
                                        canvas.DataModel.AddObjects(otherDrawObjectsWithParentShape.Value);
                                    }
                                }
                                break;
                            }
                            CamCanvas? otherCamCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> markedEntry in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string markedShapeId = markedEntry.Key;
                                CAMShapeTool? otherCamShapeTool = (otherCamCanvas ?? throw new UnreachableException("wPFCamCanvas2 has no value.")).GetCamShapes().FirstOrDefault(otherCamShape => otherCamShape.UniqueID.Equals(markedShapeId, StringComparison.Ordinal));
                                if (otherCamShapeTool == null)
                                {
                                    continue;
                                }
                                List<MappedData> otherMappedDatas = markedEntry.Value;
                                List<CloseShapeTool> collection = [.. otherMappedDatas.Select(mappedData => mappedData.MarkedCloseShape)];
                                otherCamShapeTool.CAMShapeParam.OpenShapes.AddRange(collection);
                                foreach (MappedData thirdMappedData in markedEntry.Value)
                                {
                                    foreach (CloseShapeTool otherClosedShapeInnerObject in otherCamShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (otherClosedShapeInnerObject.Id.Equals(thirdMappedData.ParentCloseShapeId, StringComparison.Ordinal))
                                        {
                                            otherClosedShapeInnerObject.CloseShapeParam.RequireMarkingMappingShapes().Add(thirdMappedData.MarkedCloseShape);
                                            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(otherClosedShapeInnerObject);
                                            break;
                                        }
                                    }
                                }
                                otherCamShapeTool.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCirclePoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> secondDrawObjectsWithParentShape in RequireDrawObjectsWithParentShapes())
                                {
                                    if (secondDrawObjectsWithParentShape.Value == null)
                                    {
                                        continue;
                                    }
                                    foreach (IDrawObject drawObject in secondDrawObjectsWithParentShape.Value)
                                    {
                                        drawObject.SetOperationMode(CommonEnums.EOperationMode.Marking);
                                    }
                                }
                                break;
                            }
                            CamCanvas? secondCamCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> otherMarkedEntry in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string otherShapeId = otherMarkedEntry.Key;
                                CAMShapeTool? secondCamShapeTool = (secondCamCanvas ?? throw new UnreachableException("wPFCamCanvas4 has no value.")).GetCamShapes().FirstOrDefault(secondCamShape => secondCamShape.UniqueID.Equals(otherShapeId, StringComparison.Ordinal));
                                if (secondCamShapeTool == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator enumerator = otherMarkedEntry.Value.GetEnumerator())
                                {
                                    while (enumerator.MoveNext())
                                    {
                                        Func<CloseShapeTool, bool>? func = null;
                                        MappedData fourthMappedData = enumerator.Current;
                                        List<CloseShapeTool> closedShapeInnerObjects = secondCamShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                                        func = closeShapeTool => closeShapeTool.Id.Equals(fourthMappedData.ParentCloseShapeId, StringComparison.Ordinal);
                                        CloseShapeTool? closeShape = closedShapeInnerObjects.FirstOrDefault(func);
                                        if (closeShape != null)
                                        {
                                            closeShape.SetOperationMode(CommonEnums.EOperationMode.Marking);
                                            closeShape.IsMarkingCommandApplied = true;
                                            closeShape.CloseShapeParam.DrawingObjects.ForEach(otherDrawObject =>
                                            {
                                                otherDrawObject.SetOperationMode(CommonEnums.EOperationMode.Marking);
                                                otherDrawObject.IsMarkingCommandApplied = closeShape.IsMarkingCommandApplied;
                                            });
                                            _ = secondCamShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Remove(closeShape);
                                            secondCamShapeTool.CAMShapeParam.MarkingShapes.Add(closeShape);
                                        }
                                    }
                                }
                                secondCamShapeTool.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCenterCross:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> thirdDrawObjectsWithParentShape in RequireDrawObjectsWithParentShapes())
                                {
                                    if (thirdDrawObjectsWithParentShape.Value != null)
                                    {
                                        canvas.DataModel.AddObjects(thirdDrawObjectsWithParentShape.Value);
                                    }
                                }
                                break;
                            }
                            CamCanvas? wPFCamCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> thirdMarkedEntry in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string thirdShapeId = thirdMarkedEntry.Key;
                                List<MappedData> value = thirdMarkedEntry.Value;
                                CAMShapeTool? cAMShapeTool = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).GetCamShapes().FirstOrDefault(thirdCamShape => thirdCamShape.UniqueID.Equals(thirdShapeId, StringComparison.Ordinal));
                                if (cAMShapeTool == null)
                                {
                                    continue;
                                }
                                foreach (MappedData markedData in value)
                                {
                                    cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange(markedData.CrossMarkedCloseShape);
                                    foreach (CloseShapeTool secondClosedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (secondClosedShapeInnerObject.Id.Equals(markedData.ParentCloseShapeId, StringComparison.Ordinal))
                                        {
                                            secondClosedShapeInnerObject.CloseShapeParam.RequireMarkingMappingShapes().AddRange(markedData.CrossMarkedCloseShape);
                                            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(secondClosedShapeInnerObject);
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
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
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
                                        Predicate<IDrawObject>? otherPredicate = null;
                                        IDrawObject otherDrawObject = enumerator.Current;
                                        List<IDrawObject> otherActiveDrawingObjects = canvas.DataModel.ActiveDrawingObjects;
                                        otherPredicate = drawObject => drawObject.Id.Equals(otherDrawObject.Id, StringComparison.Ordinal);
                                        int otherIndex = otherActiveDrawingObjects.FindIndex(otherPredicate);
                                        if (!otherIndex.Equals(-1))
                                        {
                                            canvas.DataModel.RemoveAtSilently(otherIndex);
                                        }
                                    }
                                }
                                break;
                            }
                            CamCanvas? camCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string camShapeId = item.Key;
                                CAMShapeTool? camShape = (camCanvas ?? throw new UnreachableException("wPFCamCanvas3 has no value.")).GetCamShapes().FirstOrDefault(camShapeTool => camShapeTool.UniqueID.Equals(camShapeId, StringComparison.Ordinal));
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
                                foreach (KeyValuePair<string, List<IDrawObject>> otherDrawObjectsWithParentShape in RequireDrawObjectsWithParentShapes())
                                {
                                    if (otherDrawObjectsWithParentShape.Value == null)
                                    {
                                        continue;
                                    }
                                    using List<IDrawObject>.Enumerator otherEnumerator = otherDrawObjectsWithParentShape.Value.GetEnumerator();
                                    while (otherEnumerator.MoveNext())
                                    {
                                        Predicate<IDrawObject>? secondPredicate = null;
                                        IDrawObject thirdDrawObject = otherEnumerator.Current;
                                        List<IDrawObject> secondActiveDrawingObjects = canvas.DataModel.ActiveDrawingObjects;
                                        secondPredicate = drawObject => drawObject.Id.Equals(thirdDrawObject.Id, StringComparison.Ordinal);
                                        int secondIndex = secondActiveDrawingObjects.FindIndex(secondPredicate);
                                        if (!secondIndex.Equals(-1))
                                        {
                                            canvas.DataModel.RemoveAtSilently(secondIndex);
                                        }
                                    }
                                }
                                break;
                            }
                            CamCanvas? otherCamCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> markedEntry in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string markedShapeId = markedEntry.Key;
                                CAMShapeTool? otherCamShape = (otherCamCanvas ?? throw new UnreachableException("wPFCamCanvas2 has no value.")).GetCamShapes().FirstOrDefault(camShapeTool => camShapeTool.UniqueID.Equals(markedShapeId, StringComparison.Ordinal));
                                if (otherCamShape == null)
                                {
                                    continue;
                                }
                                List<MappedData> otherMappedDatas = markedEntry.Value;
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
                                foreach (KeyValuePair<string, List<IDrawObject>> secondDrawObjectsWithParentShape in RequireDrawObjectsWithParentShapes())
                                {
                                    if (secondDrawObjectsWithParentShape.Value == null)
                                    {
                                        continue;
                                    }
                                    foreach (IDrawObject fourthDrawObject in secondDrawObjectsWithParentShape.Value)
                                    {
                                        fourthDrawObject.SetOperationMode(CommonEnums.EOperationMode.Cutting);
                                    }
                                }
                                break;
                            }
                            CamCanvas? secondCamCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> otherMarkedEntry in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string otherShapeId = otherMarkedEntry.Key;
                                CAMShapeTool? otherCamShapeTool = (secondCamCanvas ?? throw new UnreachableException("wPFCamCanvas4 has no value.")).GetCamShapes().FirstOrDefault(camShapeTool => camShapeTool.UniqueID.Equals(otherShapeId, StringComparison.Ordinal));
                                if (otherCamShapeTool == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator thirdEnumerator = otherMarkedEntry.Value.GetEnumerator())
                                {
                                    while (thirdEnumerator.MoveNext())
                                    {
                                        Func<CloseShapeTool, bool>? func = null;
                                        MappedData otherMappedData = thirdEnumerator.Current;
                                        List<CloseShapeTool> otherMarkingShapes = otherCamShapeTool.CAMShapeParam.MarkingShapes;
                                        func = closeShapeTool => closeShapeTool.Id.Equals(otherMappedData.ParentCloseShapeId, StringComparison.Ordinal);
                                        CloseShapeTool? closeShape = otherMarkingShapes.FirstOrDefault(func);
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
                                            otherCamShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShape);
                                            _ = otherCamShapeTool.CAMShapeParam.MarkingShapes.Remove(closeShape);
                                        }
                                    }
                                }
                                otherCamShapeTool.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCenterCross:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.EApplicationMode.CAM and not CommonEnums.EApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> thirdDrawObjectsWithParentShape in RequireDrawObjectsWithParentShapes())
                                {
                                    if (thirdDrawObjectsWithParentShape.Value == null)
                                    {
                                        continue;
                                    }
                                    using List<IDrawObject>.Enumerator fourthEnumerator = thirdDrawObjectsWithParentShape.Value.GetEnumerator();
                                    while (fourthEnumerator.MoveNext())
                                    {
                                        Predicate<IDrawObject>? predicate = null;
                                        IDrawObject secondDrawObject = fourthEnumerator.Current;
                                        List<IDrawObject> activeDrawingObjects = canvas.DataModel.ActiveDrawingObjects;
                                        predicate = drawObject => drawObject.Id.Equals(secondDrawObject.Id, StringComparison.Ordinal);
                                        int index = activeDrawingObjects.FindIndex(predicate);
                                        canvas.DataModel.RemoveAtSilently(index);
                                    }
                                }
                                break;
                            }
                            CamCanvas? wPFCamCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> thirdMarkedEntry in RequireCamShapeAndMarkedShapesMapping())
                            {
                                string thirdShapeId = thirdMarkedEntry.Key;
                                List<MappedData> value = thirdMarkedEntry.Value;
                                CAMShapeTool? cAMShapeTool = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).GetCamShapes().FirstOrDefault(camShapeTool => camShapeTool.UniqueID.Equals(thirdShapeId, StringComparison.Ordinal));
                                if (cAMShapeTool == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator markedEnumerator = value.GetEnumerator())
                                {
                                    while (markedEnumerator.MoveNext())
                                    {
                                        Predicate<CloseShapeTool>? thirdPredicate = null;
                                        MappedData thirdMappedData = markedEnumerator.Current;
                                        List<CloseShapeTool> markingShapes = cAMShapeTool.CAMShapeParam.MarkingShapes;
                                        thirdPredicate = closeShapeTool => thirdMappedData.CrossMarkedCloseShape.Any(otherCloseShapeTool => otherCloseShapeTool.Id.Equals(closeShapeTool.Id, StringComparison.Ordinal));
                                        _ = markingShapes.RemoveAll(thirdPredicate);
                                        cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                        {
                                            if (closeShapeTool.CloseShapeParam.RequireMarkingMappingShapes().RemoveAll(otherCloseShapeTool => thirdMappedData.CrossMarkedCloseShape.Any(secondCloseShapeTool => secondCloseShapeTool.Id.Equals(otherCloseShapeTool.Id, StringComparison.Ordinal))) > 0)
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
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
            return true;
        }

    }
}
