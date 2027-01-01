using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal static class MarkingCommandOptionHelper
    {

        public static void PerformRevertCam(ICanvas canvas, MarkingOptions markingOptions, Dictionary<string, List<MappedData>> mappedByShape)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            ArgumentNullException.ThrowIfNull(mappedByShape);
            HashSet<string> partIds = [.. ((CamCanvas)canvas).GetCamShapes().Select(part => part.UniqueID)];
            Dictionary<string, List<MappedData>> reverted = mappedByShape.Where(entry => entry.Value != null && partIds.Contains(entry.Key))
                .ToDictionary(entry => entry.Key, entry => entry.Value);
            if (reverted.Count > 0 && MarkingStep.Revert(canvas, markingOptions, shapes: null, reverted))
            {
                canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(markingOptions, reverted));
            }
        }

        public static List<IDrawObject> CreateCadCrossLineIDrawObjects(UnitPoint unitPoint, double radius)
        {
            UnitPoint p = new(unitPoint.X - radius, unitPoint.Y);
            UnitPoint p2 = new(unitPoint.X + radius, unitPoint.Y);
            UnitPoint p3 = new(unitPoint.X, unitPoint.Y + radius);
            UnitPoint p4 = new(unitPoint.X, unitPoint.Y - radius);
            LineParameter shapeParam = new(p, p2);
            IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam);
            drawObject.SetOperationMode(CommonEnums.EOperationMode.Marking);
            drawObject.IsMarkingCommandApplied = true;
            LineParameter otherShapeParam = new(p3, p4);
            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherShapeParam);
            shape.SetOperationMode(CommonEnums.EOperationMode.Marking);
            shape.IsMarkingCommandApplied = true;
            List<IDrawObject> list = [drawObject, shape];
            return list;
        }

        public static List<CloseShapeTool> CreateCrossLineCloseShape(UnitPoint unitPoint, double radius)
        {
            List<IDrawObject> list = CreateCadCrossLineIDrawObjects(unitPoint, radius);
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(list[0]);
            CloseShapeTool closeShapeFromDrawObject = CloseShapeTool.CreateCloseShapeFromDrawObject(list[1]);
            closeShapeTool.IsMarkingCommandApplied = true;
            closeShapeFromDrawObject.IsMarkingCommandApplied = true;
            List<CloseShapeTool> closeShapes = [closeShapeTool, closeShapeFromDrawObject];
            return closeShapes;
        }

        public static List<Tuple<string, List<CloseShapeTool>>> FindElligibleMarkingCloseShapes(IReadOnlyList<CAMShapeTool> camShapes, double valueToCheck, bool isOverWrite)
        {
            List<Tuple<string, List<CloseShapeTool>>> list = [];
            try
            {
                ArgumentNullException.ThrowIfNull(camShapes);
                if (camShapes.Count > 0)
                {
                    List<CAMShapeTool> otherCamShapes = [.. camShapes];
                    foreach (CAMShapeTool item in otherCamShapes)
                    {
                        List<CloseShapeTool> closeShapes = [];
                        if (item.CAMShapeParam.ClosedShapeInnerObjects == null)
                        {
                            continue;
                        }
                        List<CloseShapeTool> otherCloseShapes = [.. item.CAMShapeParam.ClosedShapeInnerObjects.Where(contour => contour.IsCircle)];
                        foreach (CloseShapeTool closeShape in otherCloseShapes)
                        {
                            if (!closeShape.IsCircle)
                            {
                                continue;
                            }
                            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
                            {
                                if (IsCircleDiameterSmallerThan(drawingObject.ShapeParam, valueToCheck))
                                {
                                    closeShapes.Add(closeShape);
                                }
                            }
                        }
                        if (isOverWrite)
                        {
                            List<CloseShapeTool> thirdCloseShapes = [.. item.CAMShapeParam.MarkingShapes.Where(otherContour => otherContour.IsCircle)];
                            foreach (CloseShapeTool otherCloseShape in thirdCloseShapes)
                            {
                                foreach (IDrawObject otherDrawingObject in otherCloseShape.CloseShapeParam.DrawingObjects)
                                {
                                    if (otherDrawingObject.ObjectTypePresentingFor != CommonEnums.EShape.Point)
                                    {
                                        if (IsCircleDiameterSmallerThan(otherDrawingObject.ShapeParam, valueToCheck))
                                        {
                                            closeShapes.Add(otherCloseShape);
                                        }
                                        continue;
                                    }
                                    break;
                                }
                            }
                            List<CloseShapeTool> fourthCloseShapes = [.. item.CAMShapeParam.OpenShapes.Where(secondContour => secondContour.IsCircle)];
                            foreach (CloseShapeTool thirdCloseShape in fourthCloseShapes)
                            {
                                foreach (IDrawObject secondDrawingObject in thirdCloseShape.CloseShapeParam.DrawingObjects)
                                {
                                    if (secondDrawingObject.ObjectTypePresentingFor != CommonEnums.EShape.Point)
                                    {
                                        if (IsCircleDiameterSmallerThan(secondDrawingObject.ShapeParam, valueToCheck))
                                        {
                                            closeShapes.Add(thirdCloseShape);
                                        }
                                        continue;
                                    }
                                    break;
                                }
                            }
                        }
                        if (closeShapes.Count != 0)
                        {
                            list.Add(new Tuple<string, List<CloseShapeTool>>(item.UniqueID, closeShapes));
                        }
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return list;
        }

        private static bool IsCircleDiameterSmallerThan(IShapeParameter? shapeParameter, double valueToCheck)
        {
            if (shapeParameter == null)
            {
                return false;
            }
            double diameter = GetDiameter(((CircleParameter)shapeParameter).Radius);
            return diameter.LessThanInPrecision(valueToCheck, 4);
        }

        private static double GetDiameter(double radius)
        {
            return ParameterHelper.IsValidValue(radius) && !radius.IsNull() ? (radius * 2.0).Round(4) : radius;
        }

        public static void FindAndPeformRevertMarkingForCam(ICanvas canvas, bool isOverWrite, IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles)
        {
            if (!HasAnyHoleFound(noHoles))
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(canvas);
            try
            {
                ArgumentNullException.ThrowIfNull(noHoles);
                foreach (Tuple<string, List<IDrawObject>> noHole in noHoles)
                {
                    string shapeId = noHole.Item1;
                    List<IDrawObject> drawObjects = [.. noHole.Item2];
                    Dictionary<string, List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>> dictionary = [];
                    IEnumerable<CAMShapeTool> camShapes = ((CamCanvas)canvas).GetCamShapes();
                    CAMShapeTool? cAMShapeTool = camShapes.FirstOrDefault(camShape => camShape.UniqueID.Equals(shapeId, StringComparison.Ordinal));
                    if (cAMShapeTool != null)
                    {
                        List<CloseShapeTool> first = [.. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(otherCloseShapeTool => drawObjects.Any(drawObject => drawObject.Id.Equals(otherCloseShapeTool.Id, StringComparison.Ordinal)))];
                        List<CloseShapeTool> second = [.. cAMShapeTool.CAMShapeParam.MarkingShapes.Where(otherCloseShapeTool => drawObjects.Any(otherDrawObject => otherDrawObject.Id.Equals(otherCloseShapeTool.Id, StringComparison.Ordinal)))];
                        IEnumerable<CloseShapeTool> enumerable = first.Union(second);
                        foreach (CloseShapeTool closeShape in enumerable)
                        {
                            MarkingOptions item = MarkingOptions.MarkCenterCross;
                            if (closeShape.CloseShapeParam.MarkingMappingShapes != null && closeShape.CloseShapeParam.MarkingMappingShapes.Count != 0)
                            {
                                if (closeShape.CloseShapeParam.MarkingMappingShapes.Count == 1)
                                {
                                    CloseShapeTool closeShapeTool = closeShape.CloseShapeParam.MarkingMappingShapes.First();
                                    if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
                                    {
                                        item = MarkingOptions.PierceDrillingPoint;
                                    }
                                    else if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.Marking && !closeShape.Id.Equals(closeShapeTool.Id, StringComparison.Ordinal))
                                    {
                                        item = MarkingOptions.MarkDrillingPoint;
                                    }
                                }
                                else
                                {
                                    item = MarkingOptions.MarkCenterCross;
                                }
                                if (!isOverWrite)
                                {
                                    _ = noHole.Item2.RemoveAll(secondDrawObject => secondDrawObject.Id.Equals(closeShape.Id, StringComparison.Ordinal));
                                    continue;
                                }
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> list =
                                [
                                    new Tuple<string, MarkingOptions, List<CloseShapeTool>?>(closeShape.Id, item, closeShape.CloseShapeParam.MarkingMappingShapes),
                                ];
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> tuples = list;
                                if (!dictionary.TryGetValue(shapeId, out List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>? existingTuples))
                                {
                                    dictionary.Add(shapeId, tuples);
                                }
                                else if (tuples.Count != 0)
                                {
                                    existingTuples.AddRange(tuples);
                                }
                            }
                            else
                            {
                                if (!closeShape.IsMarkingCommandApplied)
                                {
                                    continue;
                                }
                                item = MarkingOptions.MarkCirclePoint;
                                if (!isOverWrite)
                                {
                                    _ = noHole.Item2.RemoveAll(thirdDrawObject => thirdDrawObject.Id.Equals(closeShape.Id, StringComparison.Ordinal));
                                    continue;
                                }
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> foundTuples =
                                [
                                    new Tuple<string, MarkingOptions, List<CloseShapeTool>?>(closeShape.Id, item, closeShape.CloseShapeParam.MarkingMappingShapes),
                                ];
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> shapeTuples = foundTuples;
                                if (!dictionary.TryGetValue(shapeId, out List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>? storedTuples))
                                {
                                    if (shapeTuples.Count != 0)
                                    {
                                        dictionary.Add(shapeId, shapeTuples);
                                    }
                                }
                                else if (shapeTuples.Count != 0)
                                {
                                    storedTuples.AddRange(shapeTuples);
                                }
                            }
                        }
                    }
                    if (dictionary.Count == 0 || !isOverWrite)
                    {
                        continue;
                    }
                    foreach (KeyValuePair<string, List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>> entry in dictionary)
                    {
                        ApplyMappedMarking(canvas, MarkingOptions.MarkCirclePoint, entry);
                        ApplyMappedMarking(canvas, MarkingOptions.MarkDrillingPoint, entry);
                        ApplyMappedMarking(canvas, MarkingOptions.PierceDrillingPoint, entry);
                        ApplyMappedMarking(canvas, MarkingOptions.MarkCenterCross, entry);
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private static void ApplyMappedMarking(ICanvas canvas, MarkingOptions markingOptions, KeyValuePair<string, List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>> entry)
        {
            List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> list = [.. entry.Value.Where(pair => pair.Item2 == markingOptions)];
            if (list.Count == 0)
            {
                return;
            }
            string key = entry.Key;
            Dictionary<string, List<MappedData>> dictionary = [];
            List<MappedData> mappedDatas = [];
            foreach (Tuple<string, MarkingOptions, List<CloseShapeTool>?> item in list)
            {
                MappedData mappedData = new()
                {
                    ParentCloseShapeId = item.Item1
                };
                MappedData otherMappedData = mappedData;
                if (markingOptions == MarkingOptions.MarkCenterCross)
                {
                    otherMappedData.CrossMarkedCloseShape = item.Item3;
                }
                else if (markingOptions is MarkingOptions.MarkDrillingPoint or MarkingOptions.PierceDrillingPoint)
                {
                    otherMappedData.MarkedCloseShape = (item.Item3 ?? throw new UnreachableException("MarkingMappingShapes has no value.")).First();
                }
                mappedDatas.Add(otherMappedData);
            }
            dictionary.Add(key, mappedDatas);
            PerformRevertCam(canvas, markingOptions, dictionary);
        }

        public static bool PerformRevertOperation(ICanvas canvas, MarkingOptions otherMarkingOptions, IReadOnlyList<IDrawObject> shapesToPerformMarking, double selectedMarkingValue, bool isSilent, out bool hasLeadShapes)
        {
            hasLeadShapes = false;
            ArgumentNullException.ThrowIfNull(canvas);
            try
            {
                List<CAMShapeTool> otherCamShapes = [.. shapesToPerformMarking.OfType<CAMShapeTool>()];
                List<Tuple<string, List<CloseShapeTool>>> list = FindElligibleMarkingCloseShapes(otherCamShapes, selectedMarkingValue, otherMarkingOptions == MarkingOptions.MarkCirclePoint && isSilent);
                if (list.IsNullOrEmpty())
                {
                    return false;
                }
                List<Tuple<string, List<IDrawObject>>> noHoles = [];
                list.ForEach(pair =>
                {
                    noHoles.Add(new Tuple<string, List<IDrawObject>>(pair.Item1, pair.Item2.ConvertAll((Converter<CloseShapeTool, IDrawObject>)(contour => contour))));
                });
                IgnoreAlreadyPredefineMarkingShapes(noHoles);
                _ = FilterLeadGeneratedShapesForRevert(canvas, noHoles, out hasLeadShapes);
                if (!HasAnyHoleFound(noHoles))
                {
                    return false;
                }
                Dictionary<string, List<MappedData>> dictionary = [];
                foreach (Tuple<string, List<IDrawObject>> noHole in noHoles)
                {
                    string shapeId = noHole.Item1;
                    List<IDrawObject> drawObjects = [.. noHole.Item2];
                    IEnumerable<CAMShapeTool> camShapes = ((CamCanvas)canvas).GetCamShapes();
                    CAMShapeTool? cAMShapeTool = camShapes.FirstOrDefault(camShape => camShape.UniqueID.Equals(shapeId, StringComparison.Ordinal));
                    if (cAMShapeTool == null)
                    {
                        continue;
                    }
                    List<CloseShapeTool> first = [.. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(otherContour => drawObjects.Any(drawObject => drawObject.Id.Equals(otherContour.Id, StringComparison.Ordinal)))];
                    List<CloseShapeTool> second = [.. cAMShapeTool.CAMShapeParam.MarkingShapes.Where(secondContour => drawObjects.Any(otherDrawObject => otherDrawObject.Id.Equals(secondContour.Id, StringComparison.Ordinal)))];
                    IEnumerable<CloseShapeTool> enumerable = first.Union(second);
                    foreach (CloseShapeTool closeShape in enumerable)
                    {
                        List<MappedData> mappedDatas = [];
                        if (!closeShape.CloseShapeParam.MarkingMappingShapes.IsNullOrEmpty())
                        {
                            MarkingOptions markingOptions = MarkingOptions.MarkCenterCross;
                            if (closeShape.CloseShapeParam.MarkingMappingShapes.Count == 1)
                            {
                                CloseShapeTool closeShapeTool = closeShape.CloseShapeParam.MarkingMappingShapes.First();
                                if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
                                {
                                    markingOptions = MarkingOptions.PierceDrillingPoint;
                                }
                                else if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.Marking && !closeShape.Id.Equals(closeShapeTool.Id, StringComparison.Ordinal))
                                {
                                    markingOptions = MarkingOptions.MarkDrillingPoint;
                                }
                                if (otherMarkingOptions != markingOptions)
                                {
                                    continue;
                                }
                                MappedData mappedData = new()
                                {
                                    ParentCloseShapeId = closeShape.Id,
                                    MarkedCloseShape = closeShapeTool
                                };
                                MappedData item = mappedData;
                                mappedDatas.Add(item);
                                if (!dictionary.TryGetValue(shapeId, out List<MappedData>? otherMappedDatas))
                                {
                                    if (mappedDatas.Count != 0)
                                    {
                                        dictionary.Add(shapeId, mappedDatas);
                                    }
                                }
                                else
                                {
                                    otherMappedDatas.AddRange(mappedDatas);
                                }
                                continue;
                            }
                            markingOptions = MarkingOptions.MarkCenterCross;
                            if (otherMarkingOptions != MarkingOptions.MarkCenterCross)
                            {
                                continue;
                            }
                            MappedData secondMappedData = new()
                            {
                                ParentCloseShapeId = closeShape.Id,
                                CrossMarkedCloseShape = closeShape.CloseShapeParam.MarkingMappingShapes
                            };
                            MappedData otherMappedData = secondMappedData;
                            mappedDatas.Add(otherMappedData);
                            if (!dictionary.TryGetValue(shapeId, out List<MappedData>? thirdMappedDatas))
                            {
                                if (mappedDatas.Count != 0)
                                {
                                    dictionary.Add(shapeId, mappedDatas);
                                }
                            }
                            else
                            {
                                thirdMappedDatas.AddRange(mappedDatas);
                            }
                        }
                        else
                        {
                            if (!closeShape.IsMarkingCommandApplied || otherMarkingOptions != MarkingOptions.MarkCirclePoint)
                            {
                                continue;
                            }
                            MappedData fourthMappedData = new()
                            {
                                ParentCloseShapeId = closeShape.Id,
                                CrossMarkedCloseShape = closeShape.CloseShapeParam.MarkingMappingShapes
                            };
                            MappedData thirdMappedData = fourthMappedData;
                            mappedDatas.Add(thirdMappedData);
                            if (!dictionary.TryGetValue(shapeId, out List<MappedData>? fourthMappedDatas))
                            {
                                if (mappedDatas.Count != 0)
                                {
                                    dictionary.Add(shapeId, mappedDatas);
                                }
                            }
                            else
                            {
                                fourthMappedDatas.AddRange(mappedDatas);
                            }
                        }
                    }
                }
                if (dictionary.Count == 0)
                {
                    return false;
                }
                PerformRevertCam(canvas, otherMarkingOptions, dictionary);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return true;
        }

        public static void IgnoreAlreadyPredefineMarkingShapes(IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles)
        {
            ArgumentNullException.ThrowIfNull(noHoles);
            foreach (Tuple<string, List<IDrawObject>> item in noHoles)
            {
                for (int i = 0; i < item.Item2.Count; i++)
                {
                    IDrawObject drawObject = item.Item2[i];
                    if (drawObject != null && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Marking && !drawObject.IsMarkingCommandApplied)
                    {
                        _ = item.Item2.Remove(drawObject);
                        i--;
                    }
                }
            }
        }

        public static bool FilterLeadGeneratedShapes(ICanvas canvas, IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles, out bool hasLeadShapes)
        {
            hasLeadShapes = false;
            ArgumentNullException.ThrowIfNull(canvas);
            bool flag = false;
            bool isSkipped = false;
            CamCanvas wPFCamCanvas = (CamCanvas)canvas;
            if (wPFCamCanvas.ToolPath.Count <= 1)
            {
                return true;
            }
            ArgumentNullException.ThrowIfNull(noHoles);
            foreach (Tuple<string, List<IDrawObject>> item in noHoles)
            {
                string shapeId = item.Item1;
                if (flag && !isSkipped)
                {
                    MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD"), string.Empty, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (dialogResult == MessageBoxResult.No)
                    {
                        isSkipped = false;
                        return false;
                    }
                    isSkipped = true;
                    flag = false;
                }
                CAMShapeTool? cAMShapeTool = wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(camShape => camShape.UniqueID.Equals(shapeId, StringComparison.Ordinal));
                if (cAMShapeTool == null)
                {
                    continue;
                }
                LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id);
                if (leadPoint != null)
                {
                    hasLeadShapes = true;
                    flag = !isSkipped;
                    item.Item2.Clear();
                    continue;
                }
                for (int num = 0; num < item.Item2.Count; num++)
                {
                    IDrawObject drawObject = item.Item2[num];
                    if (flag && !isSkipped)
                    {
                        MessageBoxResult otherDialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD"), string.Empty, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (otherDialogResult == MessageBoxResult.No)
                        {
                            isSkipped = false;
                            return false;
                        }
                        isSkipped = true;
                        flag = false;
                    }
                    LeadPoint? leadPointByCloseShapeID = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(drawObject.Id);
                    if (leadPointByCloseShapeID != null)
                    {
                        hasLeadShapes = true;
                        flag = !isSkipped;
                        _ = item.Item2.Remove(drawObject);
                        num--;
                    }
                }
            }
            return !flag || isSkipped;
        }

        public static bool FilterLeadGeneratedShapesForRevert(ICanvas canvas, IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles, out bool hasLeadShapes)
        {
            hasLeadShapes = false;
            ArgumentNullException.ThrowIfNull(canvas);
            bool flag = false;
            bool isSkipped = false;
            CamCanvas wPFCamCanvas = (CamCanvas)canvas;
            if (wPFCamCanvas.ToolPath.Count <= 1)
            {
                return true;
            }
            ArgumentNullException.ThrowIfNull(noHoles);
            foreach (Tuple<string, List<IDrawObject>> item in noHoles)
            {
                Func<CAMShapeTool, bool>? func = null;
                string shapeId = item.Item1;
                IEnumerable<CAMShapeTool> source = wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>();
                func = camShape => camShape.UniqueID.Equals(shapeId, StringComparison.Ordinal);
                CAMShapeTool? cAMShapeTool = source.FirstOrDefault(func);
                if (cAMShapeTool == null)
                {
                    continue;
                }
                LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id);
                if (leadPoint != null)
                {
                    hasLeadShapes = true;
                    flag = !isSkipped;
                    item.Item2.Clear();
                    if (flag && !isSkipped)
                    {
                        _ = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD_INFO"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                        isSkipped = true;
                        flag = false;
                    }
                    continue;
                }
                for (int num = 0; num < item.Item2.Count; num++)
                {
                    IDrawObject drawObject = item.Item2[num];
                    if (flag && !isSkipped)
                    {
                        _ = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD_INFO"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                        isSkipped = true;
                        flag = false;
                    }
                    LeadPoint? leadPointByCloseShapeID = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(drawObject.Id);
                    if (leadPointByCloseShapeID != null)
                    {
                        hasLeadShapes = true;
                        flag = !isSkipped;
                        _ = item.Item2.Remove(drawObject);
                        num--;
                    }
                }
            }
            return !flag || isSkipped;
        }

        public static bool HasAnyHoleFound(IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles)
        {
            return noHoles.Any(pair => pair.Item2.Count != 0);
        }
    }
}
