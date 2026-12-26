using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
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

        public static void PerformRevertCam(ICanvas icanvas0, MarkingOptions markingOptions0, Dictionary<string, List<MappedData>> mappedByShape, bool isCAD)
        {
            if (isCAD)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(icanvas0);
            ArgumentNullException.ThrowIfNull(mappedByShape);
            Dictionary<string, List<MappedData>> dictionary = [];
            try
            {
                switch (markingOptions0)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        {
                            CamCanvas? wPFCamCanvas3 = icanvas0 as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item in mappedByShape)
                            {
                                string shapeId = item.Key;
                                CAMShapeTool? camShape = (wPFCamCanvas3 ?? throw new UnreachableException("wPFCamCanvas3 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(shapeId, StringComparison.Ordinal));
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
                                    _ = camShape.CAMShapeParam.MarkingShapes.RemoveAll(closeShapeTool => closeShapeTool.Id.Equals(mappedData.MarkedCloseShape.Id, StringComparison.Ordinal));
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
                                dictionary.Add(shapeId, mappedDatas);
                                camShape.SetDirtyFlagOn();
                            }
                            if (dictionary.Count != 0)
                            {
                                icanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.MarkDrillingPoint, dictionary));
                            }
                            break;
                        }
                    case MarkingOptions.PierceDrillingPoint:
                        {
                            CamCanvas? wPFCamCanvas2 = icanvas0 as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> secondEntry in mappedByShape)
                            {
                                string secondShapeId = secondEntry.Key;
                                CAMShapeTool? otherCamShape = (wPFCamCanvas2 ?? throw new UnreachableException("wPFCamCanvas2 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(secondShapeId, StringComparison.Ordinal));
                                if (otherCamShape == null)
                                {
                                    continue;
                                }
                                List<MappedData> value = secondEntry.Value;
                                if (value == null)
                                {
                                    continue;
                                }
                                value.ForEach(mappedData =>
                                {
                                    _ = otherCamShape.CAMShapeParam.OpenShapes.RemoveAll(closeShapeTool => closeShapeTool.Id.Equals(mappedData.MarkedCloseShape.Id, StringComparison.Ordinal));
                                });
                                value.ForEach(mappedData =>
                                {
                                    otherCamShape.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                    {
                                        if (closeShapeTool.CloseShapeParam.RequireMarkingMappingShapes().RemoveAll(obj => mappedData.MarkedCloseShape.Equals(obj)) > 0)
                                        {
                                            CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                        }
                                    });
                                });
                                dictionary.Add(secondShapeId, value);
                                otherCamShape.SetDirtyFlagOn();
                            }
                            if (dictionary.Count != 0)
                            {
                                icanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.PierceDrillingPoint, dictionary));
                            }
                            break;
                        }
                    case MarkingOptions.MarkCirclePoint:
                        {
                            CamCanvas? wPFCamCanvas4 = icanvas0 as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> thirdEntry in mappedByShape)
                            {
                                string thirdShapeId = thirdEntry.Key;
                                List<MappedData> otherMappedDatas = thirdEntry.Value;
                                CAMShapeTool? cAMShapeTool2 = (wPFCamCanvas4 ?? throw new UnreachableException("wPFCamCanvas4 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(thirdShapeId, StringComparison.Ordinal));
                                if (cAMShapeTool2 == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator enumerator = otherMappedDatas.GetEnumerator())
                                {
                                    while (enumerator.MoveNext())
                                    {
                                        Func<CloseShapeTool, bool>? func = null;
                                        MappedData otherMappedData = enumerator.Current;
                                        List<CloseShapeTool> markingShapes2 = cAMShapeTool2.CAMShapeParam.MarkingShapes;
                                        func = closeShapeTool => closeShapeTool.Id.Equals(otherMappedData.ParentCloseShapeId, StringComparison.Ordinal);
                                        CloseShapeTool? closeShape = markingShapes2.FirstOrDefault(func);
                                        if (closeShape != null)
                                        {
                                            closeShape.SetOperationMode(CommonEnums.EOperationMode.Cutting);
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
                                dictionary.Add(thirdShapeId, otherMappedDatas);
                                cAMShapeTool2.SetDirtyFlagOn();
                            }
                            if (dictionary.Count != 0)
                            {
                                icanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.MarkCirclePoint, dictionary));
                            }
                            break;
                        }
                    case MarkingOptions.MarkCenterCross:
                        {
                            CamCanvas? wPFCamCanvas = icanvas0 as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> fourthEntry in mappedByShape)
                            {
                                string fourthShapeId = fourthEntry.Key;
                                List<MappedData> list = [.. fourthEntry.Value];
                                CAMShapeTool? cAMShapeTool = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(fourthShapeId, StringComparison.Ordinal));
                                if (cAMShapeTool == null)
                                {
                                    continue;
                                }
                                List<MappedData> thirdMappedDatas = [];
                                fourthEntry.Value.ToList().ForEach(mappedData =>
                                {
                                    thirdMappedDatas.Add(new MappedData
                                    {
                                        ParentCloseShapeId = mappedData.ParentCloseShapeId,
                                        CrossMarkedCloseShape = [.. mappedData.CrossMarkedCloseShape]
                                    });
                                });
                                using (List<MappedData>.Enumerator otherEnumerator = list.GetEnumerator())
                                {
                                    while (otherEnumerator.MoveNext())
                                    {
                                        Predicate<CloseShapeTool>? predicate = null;
                                        MappedData thirdMappedData = otherEnumerator.Current;
                                        List<CloseShapeTool> markingShapes = cAMShapeTool.CAMShapeParam.MarkingShapes;
                                        predicate = closeShapeTool => thirdMappedData.CrossMarkedCloseShape.Any(closeShapeTool2 => closeShapeTool2.Id.Equals(closeShapeTool.Id, StringComparison.Ordinal));
                                        _ = markingShapes.RemoveAll(predicate);
                                        cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                        {
                                            if (closeShapeTool.CloseShapeParam.RequireMarkingMappingShapes().RemoveAll(closeShapeTool2 => thirdMappedData.CrossMarkedCloseShape.Any(closeShapeTool3 => closeShapeTool3.Id.Equals(closeShapeTool2.Id, StringComparison.Ordinal))) > 0)
                                            {
                                                CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                            }
                                        });
                                    }
                                }
                                dictionary.Add(fourthShapeId, thirdMappedDatas);
                                cAMShapeTool.SetDirtyFlagOn();
                            }
                            if (dictionary.Count != 0)
                            {
                                icanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.MarkCenterCross, dictionary));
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
            }
        }

        public static void PerformRevertCad(ICanvas icanvas0, UndoRedoAddMarkingOption undoRedoAddMarkingOption0, IReadOnlyList<IDrawObject> drawObjects, bool isNested)
        {
            if (!isNested)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(icanvas0);
            ArgumentNullException.ThrowIfNull(undoRedoAddMarkingOption0);
            ArgumentNullException.ThrowIfNull(drawObjects);
            try
            {
                Dictionary<string, List<IDrawObject>> dictionary = [];
                switch (undoRedoAddMarkingOption0.MarkingOptionType)
                {
                    case MarkingOptions.MarkDrillingPoint:
                    case MarkingOptions.PierceDrillingPoint:
                        {
                            foreach (IDrawObject item in drawObjects)
                            {
                                dictionary = [];
                                string shapeId = item.Id;
                                KeyValuePair<string, List<IDrawObject>> keyValuePair3 = undoRedoAddMarkingOption0.RequireDrawObjectsWithParentShapes().FirstOrDefault(entry => entry.Key.Equals(shapeId, StringComparison.Ordinal));
                                if (keyValuePair3.Value == null)
                                {
                                    continue;
                                }
                                using (List<IDrawObject>.Enumerator enumerator = keyValuePair3.Value.GetEnumerator())
                                {
                                    while (enumerator.MoveNext())
                                    {
                                        Predicate<IDrawObject>? predicate2 = null;
                                        IDrawObject otherDrawObject = enumerator.Current;
                                        List<IDrawObject> activeDrawingObjects2 = icanvas0.DataModel.ActiveDrawingObjects;
                                        predicate2 = drawObject => drawObject.Id.Equals(otherDrawObject.Id, StringComparison.Ordinal);
                                        int index2 = activeDrawingObjects2.FindIndex(predicate2);
                                        if (!index2.Equals(-1))
                                        {
                                            icanvas0.DataModel.RemoveAtSilently(index2);
                                        }
                                    }
                                }
                                dictionary.Add(keyValuePair3.Key, keyValuePair3.Value);
                                if (dictionary.Count != 0)
                                {
                                    icanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(undoRedoAddMarkingOption0.MarkingOptionType, dictionary));
                                }
                            }
                            break;
                        }
                    case MarkingOptions.MarkCirclePoint:
                        {
                            foreach (IDrawObject thirdDrawObject in drawObjects)
                            {
                                dictionary = [];
                                string secondShapeId = thirdDrawObject.Id;
                                KeyValuePair<string, List<IDrawObject>> keyValuePair2 = undoRedoAddMarkingOption0.RequireDrawObjectsWithParentShapes().FirstOrDefault(entry2 => entry2.Key.Equals(secondShapeId, StringComparison.Ordinal));
                                if (keyValuePair2.Value == null)
                                {
                                    continue;
                                }
                                foreach (IDrawObject fourthDrawObject in keyValuePair2.Value)
                                {
                                    fourthDrawObject.SetOperationMode(CommonEnums.EOperationMode.Cutting);
                                }
                                dictionary.Add(keyValuePair2.Key, keyValuePair2.Value);
                                if (dictionary.Count != 0)
                                {
                                    icanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.MarkCirclePoint, dictionary));
                                }
                            }
                            break;
                        }
                    case MarkingOptions.MarkCenterCross:
                        {
                            foreach (IDrawObject markedObject in drawObjects)
                            {
                                dictionary = [];
                                string markedId = markedObject.Id;
                                KeyValuePair<string, List<IDrawObject>> keyValuePair = undoRedoAddMarkingOption0.RequireDrawObjectsWithParentShapes().FirstOrDefault(entry3 => entry3.Key.Equals(markedId, StringComparison.Ordinal));
                                if (keyValuePair.Value == null)
                                {
                                    continue;
                                }
                                using (List<IDrawObject>.Enumerator otherEnumerator = keyValuePair.Value.GetEnumerator())
                                {
                                    while (otherEnumerator.MoveNext())
                                    {
                                        Predicate<IDrawObject>? predicate = null;
                                        IDrawObject drawObject2 = otherEnumerator.Current;
                                        List<IDrawObject> activeDrawingObjects = icanvas0.DataModel.ActiveDrawingObjects;
                                        predicate = drawObject => drawObject.Id.Equals(drawObject2.Id, StringComparison.Ordinal);
                                        int index = activeDrawingObjects.FindIndex(predicate);
                                        if (!index.Equals(-1))
                                        {
                                            icanvas0.DataModel.RemoveAtSilently(index);
                                        }
                                    }
                                }
                                dictionary.Add(keyValuePair.Key, keyValuePair.Value);
                                if (dictionary.Count != 0)
                                {
                                    icanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.MarkCenterCross, dictionary));
                                }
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
            LineParameter shapeParam2 = new(p3, p4);
            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam2);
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
                            List<CloseShapeTool> thirdCloseShapes = [.. item.CAMShapeParam.MarkingShapes.Where(contour2 => contour2.IsCircle)];
                            foreach (CloseShapeTool otherCloseShape in thirdCloseShapes)
                            {
                                foreach (IDrawObject drawingObject2 in otherCloseShape.CloseShapeParam.DrawingObjects)
                                {
                                    if (drawingObject2.ObjectTypePresentingFor != CommonEnums.EShape.Point)
                                    {
                                        if (IsCircleDiameterSmallerThan(drawingObject2.ShapeParam, valueToCheck))
                                        {
                                            closeShapes.Add(otherCloseShape);
                                        }
                                        continue;
                                    }
                                    break;
                                }
                            }
                            List<CloseShapeTool> fourthCloseShapes = [.. item.CAMShapeParam.OpenShapes.Where(contour3 => contour3.IsCircle)];
                            foreach (CloseShapeTool thirdCloseShape in fourthCloseShapes)
                            {
                                foreach (IDrawObject drawingObject3 in thirdCloseShape.CloseShapeParam.DrawingObjects)
                                {
                                    if (drawingObject3.ObjectTypePresentingFor != CommonEnums.EShape.Point)
                                    {
                                        if (IsCircleDiameterSmallerThan(drawingObject3.ShapeParam, valueToCheck))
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

        public static List<IDrawObject>? FindElligibleMarkingCadObjects(IReadOnlyList<IDrawObject> drawObjects, double valueToCheck)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count <= 0)
            {
                return null;
            }
            List<IDrawObject> list = [.. drawObjects.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Circle)];
            List<IDrawObject> otherDrawObjects = [];
            foreach (IDrawObject item in list)
            {
                if (item.ObjectTypePresentingFor != CommonEnums.EShape.Point && (item.IsMarkingCommandApplied || item.OperationMode.Mode != CommonEnums.EOperationMode.Marking) && IsCircleDiameterSmallerThan(item.ShapeParam, valueToCheck))
                {
                    otherDrawObjects.Add(item);
                }
            }
            return otherDrawObjects;
        }

        public static IDrawObject? CreateShapeWithOperationType(IDrawObject idrawObject0, CommonEnums.EOperationMode eOperationMode0, bool isCAD)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            CircleParameter? circleParameter = idrawObject0.ShapeParam as CircleParameter;
            IDrawObject drawObject = ShapeFactory.CreateShapeAt(CommonEnums.EShape.Point, (circleParameter ?? throw new UnreachableException("circleParameter has no value.")).CenterPoint);
            drawObject.SetOperationMode(eOperationMode0);
            if (!isCAD)
            {
                drawObject = ((PointTool)drawObject).GetIDrawForCAM();
            }
            return drawObject;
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

        public static void FindAndRevertPeformMarkingForCad(ICanvas icanvas0, bool isOverWrite, IList<IDrawObject> elligibleMarkingCadObjects, List<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(icanvas0);
            IList<IUndoRedoBase> allMarkingCommandsFromUndoRedoBunch = icanvas0.DataModel.UndoRedoBuffer.GetAllMarkingCommandsFromUndoRedoBunch();
            Dictionary<UndoRedoAddMarkingOption, List<string>> dictionary = [];
            List<string> list = [];
            ArgumentNullException.ThrowIfNull(elligibleMarkingCadObjects);
            foreach (IDrawObject otherDrawObject in elligibleMarkingCadObjects)
            {
                List<IUndoRedoBase> undoRedoBases = [.. allMarkingCommandsFromUndoRedoBunch.Reverse()];
                foreach (IUndoRedoBase item in undoRedoBases)
                {
                    if (list.Contains(otherDrawObject.Id))
                    {
                        continue;
                    }
                    if (item is UndoRedoAddMarkingOption undoRedoAddMarkingOption)
                    {
                        if (undoRedoAddMarkingOption.DrawObjectsWithParentShapes != null)
                        {
                            List<string> matchedIds = [.. from keyValuePair2 in undoRedoAddMarkingOption.DrawObjectsWithParentShapes
                                                  where keyValuePair2.Key.Equals(otherDrawObject.Id, StringComparison.Ordinal)
                                                  select keyValuePair2.Key];
                            if (matchedIds.Count != 0)
                            {
                                if (dictionary.TryGetValue(undoRedoAddMarkingOption, out List<string>? existingIds))
                                {
                                    existingIds.AddRange(matchedIds);
                                    dictionary[undoRedoAddMarkingOption] = existingIds;
                                }
                                else
                                {
                                    dictionary.Add(undoRedoAddMarkingOption, matchedIds);
                                }
                            }
                        }
                    }
                    if (item is not UndoRedoRemoveMarkingOption)
                    {
                        continue;
                    }
                    UndoRedoRemoveMarkingOption undoRedoRemoveMarkingOption = (UndoRedoRemoveMarkingOption)item;
                    if (undoRedoRemoveMarkingOption.DrawObjectsWithParentShapes != null)
                    {
                        List<string> removedIds = [.. from keyValuePair2 in undoRedoRemoveMarkingOption.DrawObjectsWithParentShapes
                                              where keyValuePair2.Key.Equals(otherDrawObject.Id, StringComparison.Ordinal)
                                              select keyValuePair2.Key];
                        if (removedIds.Count != 0)
                        {
                            list.AddRange(removedIds);
                        }
                    }
                }
            }
            if (dictionary.Count == 0)
            {
                return;
            }
            if (isOverWrite)
            {
                ArgumentNullException.ThrowIfNull(drawObjects);
                using Dictionary<UndoRedoAddMarkingOption, List<string>>.Enumerator enumerator = dictionary.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    Predicate<IDrawObject>? predicate = null;
                    KeyValuePair<UndoRedoAddMarkingOption, List<string>> current = enumerator.Current;
                    List<IDrawObject> otherDrawObjects = drawObjects;
                    predicate = drawObject =>
                    {
                        KeyValuePair<UndoRedoAddMarkingOption, List<string>> keyValuePair2 = current;
                        return keyValuePair2.Value.Contains(drawObject.Id);
                    };
                    List<IDrawObject> all = otherDrawObjects.FindAll(predicate);
                    if (all.Count != 0)
                    {
                        KeyValuePair<UndoRedoAddMarkingOption, List<string>> keyValuePair = current;
                        PerformRevertCad(icanvas0, keyValuePair.Key, all, isNested: true);
                    }
                }
                return;
            }
            foreach (IDrawObject thirdDrawObject in (from keyValuePair2 in dictionary
                                                     select keyValuePair2.Value into markedIds
                                                     select drawObjects.FindAll(drawObject => markedIds.Contains(drawObject.Id))).SelectMany(result => result))
            {
                _ = elligibleMarkingCadObjects.Remove(thirdDrawObject);
            }
        }

        public static void FindAndPeformRevertMarkingForCam(ICanvas icanvas0, bool isOverWrite, IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles)
        {
            if (!HasAnyHoleFound(noHoles))
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(icanvas0);
            try
            {
                ArgumentNullException.ThrowIfNull(noHoles);
                foreach (Tuple<string, List<IDrawObject>> noHole in noHoles)
                {
                    string shapeId = noHole.Item1;
                    List<IDrawObject> drawObjects = [.. noHole.Item2];
                    Dictionary<string, List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>> dictionary = [];
                    IEnumerable<CAMShapeTool> camShapes = ((CamCanvas)icanvas0).GetCamShapes();
                    CAMShapeTool? cAMShapeTool = camShapes.FirstOrDefault(camShape => camShape.UniqueID.Equals(shapeId, StringComparison.Ordinal));
                    if (cAMShapeTool != null)
                    {
                        List<CloseShapeTool> first = [.. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool2 => drawObjects.Any(drawObject => drawObject.Id.Equals(closeShapeTool2.Id, StringComparison.Ordinal)))];
                        List<CloseShapeTool> second = [.. cAMShapeTool.CAMShapeParam.MarkingShapes.Where(closeShapeTool2 => drawObjects.Any(drawObject2 => drawObject2.Id.Equals(closeShapeTool2.Id, StringComparison.Ordinal)))];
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
                                    _ = noHole.Item2.RemoveAll(drawObject3 => drawObject3.Id.Equals(closeShape.Id, StringComparison.Ordinal));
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
                                    _ = noHole.Item2.RemoveAll(drawObject4 => drawObject4.Id.Equals(closeShape.Id, StringComparison.Ordinal));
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
                        ApplyMappedMarking(icanvas0, MarkingOptions.MarkCirclePoint, entry);
                        ApplyMappedMarking(icanvas0, MarkingOptions.MarkDrillingPoint, entry);
                        ApplyMappedMarking(icanvas0, MarkingOptions.PierceDrillingPoint, entry);
                        ApplyMappedMarking(icanvas0, MarkingOptions.MarkCenterCross, entry);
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
                MappedData mappedData2 = mappedData;
                if (markingOptions == MarkingOptions.MarkCenterCross)
                {
                    mappedData2.CrossMarkedCloseShape = item.Item3;
                }
                else if (markingOptions is MarkingOptions.MarkDrillingPoint or MarkingOptions.PierceDrillingPoint)
                {
                    mappedData2.MarkedCloseShape = (item.Item3 ?? throw new UnreachableException("MarkingMappingShapes has no value.")).First();
                }
                mappedDatas.Add(mappedData2);
            }
            dictionary.Add(key, mappedDatas);
            PerformRevertCam(canvas, markingOptions, dictionary, isCAD: false);
        }

        public static bool PerformRevertOperation(ICanvas icanvas0, MarkingOptions markingOptions0, IReadOnlyList<IDrawObject> shapesToPerformMarking, double selectedMarkingValue, bool isCAD, bool isSilent, out bool hasLeadShapes)
        {
            hasLeadShapes = false;
            ArgumentNullException.ThrowIfNull(icanvas0);
            try
            {
                if (!isCAD)
                {
                    List<CAMShapeTool> otherCamShapes = [.. shapesToPerformMarking.OfType<CAMShapeTool>()];
                    List<Tuple<string, List<CloseShapeTool>>> list = FindElligibleMarkingCloseShapes(otherCamShapes, selectedMarkingValue, markingOptions0 == MarkingOptions.MarkCirclePoint && isSilent);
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
                    _ = FilterLeadGeneratedShapesForRevert(icanvas0, noHoles, out hasLeadShapes);
                    if (!HasAnyHoleFound(noHoles))
                    {
                        return false;
                    }
                    Dictionary<string, List<MappedData>> dictionary = [];
                    foreach (Tuple<string, List<IDrawObject>> noHole in noHoles)
                    {
                        string shapeId = noHole.Item1;
                        List<IDrawObject> drawObjects = [.. noHole.Item2];
                        IEnumerable<CAMShapeTool> camShapes = ((CamCanvas)icanvas0).GetCamShapes();
                        CAMShapeTool? cAMShapeTool = camShapes.FirstOrDefault(camShape => camShape.UniqueID.Equals(shapeId, StringComparison.Ordinal));
                        if (cAMShapeTool == null)
                        {
                            continue;
                        }
                        List<CloseShapeTool> first = [.. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(contour2 => drawObjects.Any(drawObject => drawObject.Id.Equals(contour2.Id, StringComparison.Ordinal)))];
                        List<CloseShapeTool> second = [.. cAMShapeTool.CAMShapeParam.MarkingShapes.Where(contour3 => drawObjects.Any(drawObject2 => drawObject2.Id.Equals(contour3.Id, StringComparison.Ordinal)))];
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
                                    if (markingOptions0 != markingOptions)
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
                                if (markingOptions0 != MarkingOptions.MarkCenterCross)
                                {
                                    continue;
                                }
                                MappedData mappedData2 = new()
                                {
                                    ParentCloseShapeId = closeShape.Id,
                                    CrossMarkedCloseShape = closeShape.CloseShapeParam.MarkingMappingShapes
                                };
                                MappedData otherMappedData = mappedData2;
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
                                if (!closeShape.IsMarkingCommandApplied || markingOptions0 != MarkingOptions.MarkCirclePoint)
                                {
                                    continue;
                                }
                                MappedData mappedData3 = new()
                                {
                                    ParentCloseShapeId = closeShape.Id,
                                    CrossMarkedCloseShape = closeShape.CloseShapeParam.MarkingMappingShapes
                                };
                                MappedData thirdMappedData = mappedData3;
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
                    PerformRevertCam(icanvas0, markingOptions0, dictionary, isCAD);
                }
                else
                {
                    List<IDrawObject> otherDrawObjects = [.. shapesToPerformMarking];
                    List<IDrawObject>? elligibleMarkingCadObjects = FindElligibleMarkingCadObjects(otherDrawObjects, selectedMarkingValue);
                    if (!HasAnyHoleFoundFromCad(elligibleMarkingCadObjects))
                    {
                        return false;
                    }
                    if (!elligibleMarkingCadObjects.IsNullOrEmpty())
                    {
                        IList<IUndoRedoBase> allMarkingCommandsFromUndoRedoBunch = icanvas0.DataModel.UndoRedoBuffer.GetAllMarkingCommandsFromUndoRedoBunch();
                        if (allMarkingCommandsFromUndoRedoBunch == null)
                        {
                            return false;
                        }
                        List<UndoRedoAddMarkingOption> undoRedoAddMarkingOptions = [.. (from undoRedoAddMarkingOption2 in allMarkingCommandsFromUndoRedoBunch.OfType<UndoRedoAddMarkingOption>()
                                                                where undoRedoAddMarkingOption2.MarkingOptionType == markingOptions0
                                                                select undoRedoAddMarkingOption2).Reverse()];
                        if (undoRedoAddMarkingOptions.Count == 0)
                        {
                            return false;
                        }
                        List<string> handledIds = [];
                        foreach (UndoRedoAddMarkingOption undoRedoAddMarkingOption in undoRedoAddMarkingOptions)
                        {
                            List<string> texts2 = [.. elligibleMarkingCadObjects.Select(drawObject3 => drawObject3.Id)];
                            List<string> first2 = [.. from entry2 in undoRedoAddMarkingOption.RequireDrawObjectsWithParentShapes().Where(entry => texts2.Contains(entry.Key)).ToList()
                                                   select entry2.Key];
                            List<string> texts3 = [.. first2.Except(handledIds)];
                            handledIds.AddRange(texts3);
                            List<IDrawObject> thirdDrawObjects = [.. otherDrawObjects.Where(drawObject4 => texts3.Contains(drawObject4.Id))];
                            if (thirdDrawObjects.Count != 0)
                            {
                                PerformRevertCad(icanvas0, undoRedoAddMarkingOption, thirdDrawObjects, isNested: true);
                            }
                        }
                    }
                }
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

        public static bool FilterLeadGeneratedShapes(ICanvas icanvas0, IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles, out bool hasLeadShapes)
        {
            hasLeadShapes = false;
            ArgumentNullException.ThrowIfNull(icanvas0);
            bool flag = false;
            bool isSkipped = false;
            CamCanvas wPFCamCanvas = (CamCanvas)icanvas0;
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
                        MessageBoxResult dialogResult2 = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD"), string.Empty, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (dialogResult2 == MessageBoxResult.No)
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

        public static bool FilterLeadGeneratedShapesForRevert(ICanvas icanvas0, IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles, out bool hasLeadShapes)
        {
            hasLeadShapes = false;
            ArgumentNullException.ThrowIfNull(icanvas0);
            bool flag = false;
            bool isSkipped = false;
            CamCanvas wPFCamCanvas = (CamCanvas)icanvas0;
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

        public static bool HasAnyHoleFoundFromCad(IReadOnlyList<IDrawObject>? drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return drawObjects.Count != 0;
        }

    }
}
