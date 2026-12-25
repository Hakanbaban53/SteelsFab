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

        public static void PerformRevertCam(ICanvas icanvas0, MarkingOptions markingOptions0, Dictionary<string, List<MappedData>> dictionary0, bool isCAD)
        {
            if (isCAD)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(icanvas0);
            ArgumentNullException.ThrowIfNull(dictionary0);
            Dictionary<string, List<MappedData>> dictionary = [];
            try
            {
                switch (markingOptions0)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        {
                            CamCanvas? wPFCamCanvas3 = icanvas0 as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item in dictionary0)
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
                                dictionary.Add(string_2, mappedDatas);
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
                            foreach (KeyValuePair<string, List<MappedData>> item2 in dictionary0)
                            {
                                string string_1 = item2.Key;
                                CAMShapeTool? otherCamShape = (wPFCamCanvas2 ?? throw new UnreachableException("wPFCamCanvas2 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_1, StringComparison.Ordinal));
                                if (otherCamShape == null)
                                {
                                    continue;
                                }
                                List<MappedData> value = item2.Value;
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
                                dictionary.Add(string_1, value);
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
                            foreach (KeyValuePair<string, List<MappedData>> item3 in dictionary0)
                            {
                                string string_3 = item3.Key;
                                List<MappedData> otherMappedDatas = item3.Value;
                                CAMShapeTool? cAMShapeTool2 = (wPFCamCanvas4 ?? throw new UnreachableException("wPFCamCanvas4 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_3, StringComparison.Ordinal));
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
                                dictionary.Add(string_3, otherMappedDatas);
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
                            foreach (KeyValuePair<string, List<MappedData>> item4 in dictionary0)
                            {
                                string string_0 = item4.Key;
                                List<MappedData> list = [.. item4.Value];
                                CAMShapeTool? cAMShapeTool = (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_0, StringComparison.Ordinal));
                                if (cAMShapeTool == null)
                                {
                                    continue;
                                }
                                List<MappedData> thirdMappedDatas = [];
                                item4.Value.ToList().ForEach(mappedData =>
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
                                dictionary.Add(string_0, thirdMappedDatas);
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static void PerformRevertCad(ICanvas icanvas0, UndoRedoAddMarkingOption undoRedoAddMarkingOption0, IReadOnlyList<IDrawObject> drawObjects, bool bool0)
        {
            if (!bool0)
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
                                string string_2 = item.Id;
                                KeyValuePair<string, List<IDrawObject>> keyValuePair3 = undoRedoAddMarkingOption0.RequireDrawObjectsWithParentShapes().FirstOrDefault(keyValuePair_0 => keyValuePair_0.Key.Equals(string_2, StringComparison.Ordinal));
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
                                string string_1 = thirdDrawObject.Id;
                                KeyValuePair<string, List<IDrawObject>> keyValuePair2 = undoRedoAddMarkingOption0.RequireDrawObjectsWithParentShapes().FirstOrDefault(keyValuePair_0 => keyValuePair_0.Key.Equals(string_1, StringComparison.Ordinal));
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
                            foreach (IDrawObject item4 in drawObjects)
                            {
                                dictionary = [];
                                string string_0 = item4.Id;
                                KeyValuePair<string, List<IDrawObject>> keyValuePair = undoRedoAddMarkingOption0.RequireDrawObjectsWithParentShapes().FirstOrDefault(keyValuePair_0 => keyValuePair_0.Key.Equals(string_0, StringComparison.Ordinal));
                                if (keyValuePair.Value == null)
                                {
                                    continue;
                                }
                                using (List<IDrawObject>.Enumerator otherEnumerator = keyValuePair.Value.GetEnumerator())
                                {
                                    while (otherEnumerator.MoveNext())
                                    {
                                        Predicate<IDrawObject>? predicate = null;
                                        IDrawObject idrawObject_0 = otherEnumerator.Current;
                                        List<IDrawObject> activeDrawingObjects = icanvas0.DataModel.ActiveDrawingObjects;
                                        predicate = drawObject => drawObject.Id.Equals(idrawObject_0.Id, StringComparison.Ordinal);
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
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
                        List<CloseShapeTool> otherCloseShapes = [.. item.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool_0 => closeShapeTool_0.IsCircle)];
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
                            List<CloseShapeTool> thirdCloseShapes = [.. item.CAMShapeParam.MarkingShapes.Where(closeShapeTool_0 => closeShapeTool_0.IsCircle)];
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
                            List<CloseShapeTool> fourthCloseShapes = [.. item.CAMShapeParam.OpenShapes.Where(closeShapeTool_0 => closeShapeTool_0.IsCircle)];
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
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
            double double_ = Smethod0(((CircleParameter)shapeParameter).Radius);
            return double_.LessThanInPrecision(valueToCheck, 4);
        }

        private static double Smethod0(double radius)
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
                            List<string> list3 = [.. from keyValuePair2 in undoRedoAddMarkingOption.DrawObjectsWithParentShapes
                                                  where keyValuePair2.Key.Equals(otherDrawObject.Id, StringComparison.Ordinal)
                                                  select keyValuePair2.Key];
                            if (list3.Count != 0)
                            {
                                if (dictionary.TryGetValue(undoRedoAddMarkingOption, out List<string>? list4))
                                {
                                    list4.AddRange(list3);
                                    dictionary[undoRedoAddMarkingOption] = list4;
                                }
                                else
                                {
                                    dictionary.Add(undoRedoAddMarkingOption, list3);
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
                        List<string> list5 = [.. from keyValuePair2 in undoRedoRemoveMarkingOption.DrawObjectsWithParentShapes
                                              where keyValuePair2.Key.Equals(otherDrawObject.Id, StringComparison.Ordinal)
                                              select keyValuePair2.Key];
                        if (list5.Count != 0)
                        {
                            list.AddRange(list5);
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
                        PerformRevertCad(icanvas0, keyValuePair.Key, all, bool0: true);
                    }
                }
                return;
            }
            foreach (IDrawObject thirdDrawObject in (from keyValuePair2 in dictionary
                                                     select keyValuePair2.Value into list8
                                                     select drawObjects.FindAll(drawObject => list8.Contains(drawObject.Id))).SelectMany(result => result))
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
                foreach (Tuple<string, List<IDrawObject>> item2 in noHoles)
                {
                    string string_0 = item2.Item1;
                    List<IDrawObject> drawObjects = [.. item2.Item2];
                    Dictionary<string, List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>> dictionary = [];
                    IEnumerable<CAMShapeTool> camShapes = ((CamCanvas)icanvas0).GetCamShapes();
                    CAMShapeTool? cAMShapeTool = camShapes.FirstOrDefault(camShape => camShape.UniqueID.Equals(string_0, StringComparison.Ordinal));
                    if (cAMShapeTool != null)
                    {
                        List<CloseShapeTool> first = [.. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool2 => drawObjects.Any(idrawObject_0 => idrawObject_0.Id.Equals(closeShapeTool2.Id, StringComparison.Ordinal)))];
                        List<CloseShapeTool> second = [.. cAMShapeTool.CAMShapeParam.MarkingShapes.Where(closeShapeTool2 => drawObjects.Any(idrawObject_0 => idrawObject_0.Id.Equals(closeShapeTool2.Id, StringComparison.Ordinal)))];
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
                                    _ = item2.Item2.RemoveAll(idrawObject_0 => idrawObject_0.Id.Equals(closeShape.Id, StringComparison.Ordinal));
                                    continue;
                                }
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> list =
                                [
                                    new Tuple<string, MarkingOptions, List<CloseShapeTool>?>(closeShape.Id, item, closeShape.CloseShapeParam.MarkingMappingShapes),
                                ];
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> list2 = list;
                                if (!dictionary.TryGetValue(string_0, out List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>? list3))
                                {
                                    dictionary.Add(string_0, list2);
                                }
                                else if (list2.Count != 0)
                                {
                                    list3.AddRange(list2);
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
                                    _ = item2.Item2.RemoveAll(idrawObject_0 => idrawObject_0.Id.Equals(closeShape.Id, StringComparison.Ordinal));
                                    continue;
                                }
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> list4 =
                                [
                                    new Tuple<string, MarkingOptions, List<CloseShapeTool>?>(closeShape.Id, item, closeShape.CloseShapeParam.MarkingMappingShapes),
                                ];
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> list5 = list4;
                                if (!dictionary.TryGetValue(string_0, out List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>? list6))
                                {
                                    if (list5.Count != 0)
                                    {
                                        dictionary.Add(string_0, list5);
                                    }
                                }
                                else if (list5.Count != 0)
                                {
                                    list6.AddRange(list5);
                                }
                            }
                        }
                    }
                    if (dictionary.Count == 0 || !isOverWrite)
                    {
                        continue;
                    }
                    foreach (KeyValuePair<string, List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>> item3 in dictionary)
                    {
                        Smethod1(icanvas0, MarkingOptions.MarkCirclePoint, item3);
                        Smethod1(icanvas0, MarkingOptions.MarkDrillingPoint, item3);
                        Smethod1(icanvas0, MarkingOptions.PierceDrillingPoint, item3);
                        Smethod1(icanvas0, MarkingOptions.MarkCenterCross, item3);
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void Smethod1(ICanvas canvas, MarkingOptions markingOptions, KeyValuePair<string, List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>>> keyValuePair_0)
        {
            List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> list = [.. keyValuePair_0.Value.Where(tuple_0 => tuple_0.Item2 == markingOptions)];
            if (list.Count == 0)
            {
                return;
            }
            string key = keyValuePair_0.Key;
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

        public static bool PerformRevertOperation(ICanvas icanvas0, MarkingOptions markingOptions0, IReadOnlyList<IDrawObject> shapesToPerformMarking, double selectedMarkingValue, bool isCAD, bool bool1, out bool bool2)
        {
            bool2 = false;
            ArgumentNullException.ThrowIfNull(icanvas0);
            try
            {
                if (!isCAD)
                {
                    List<CAMShapeTool> otherCamShapes = [.. shapesToPerformMarking.OfType<CAMShapeTool>()];
                    List<Tuple<string, List<CloseShapeTool>>> list = FindElligibleMarkingCloseShapes(otherCamShapes, selectedMarkingValue, markingOptions0 == MarkingOptions.MarkCirclePoint && bool1);
                    if (list.IsNullOrEmpty())
                    {
                        return false;
                    }
                    List<Tuple<string, List<IDrawObject>>> noHoles = [];
                    list.ForEach(tuple_0 =>
                    {
                        noHoles.Add(new Tuple<string, List<IDrawObject>>(tuple_0.Item1, tuple_0.Item2.ConvertAll((Converter<CloseShapeTool, IDrawObject>)(closeShapeTool_0 => closeShapeTool_0))));
                    });
                    IgnoreAlreadyPredefineMarkingShapes(noHoles);
                    _ = FilterLeadGeneratedShapesForRevert(icanvas0, noHoles, out bool2);
                    if (!HasAnyHoleFound(noHoles))
                    {
                        return false;
                    }
                    Dictionary<string, List<MappedData>> dictionary = [];
                    foreach (Tuple<string, List<IDrawObject>> item4 in noHoles)
                    {
                        string string_0 = item4.Item1;
                        List<IDrawObject> drawObjects = [.. item4.Item2];
                        IEnumerable<CAMShapeTool> camShapes = ((CamCanvas)icanvas0).GetCamShapes();
                        CAMShapeTool? cAMShapeTool = camShapes.FirstOrDefault(camShape => camShape.UniqueID.Equals(string_0, StringComparison.Ordinal));
                        if (cAMShapeTool == null)
                        {
                            continue;
                        }
                        List<CloseShapeTool> first = [.. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool_0 => drawObjects.Any(idrawObject_0 => idrawObject_0.Id.Equals(closeShapeTool_0.Id, StringComparison.Ordinal)))];
                        List<CloseShapeTool> second = [.. cAMShapeTool.CAMShapeParam.MarkingShapes.Where(closeShapeTool_0 => drawObjects.Any(idrawObject_0 => idrawObject_0.Id.Equals(closeShapeTool_0.Id, StringComparison.Ordinal)))];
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
                                    if (!dictionary.TryGetValue(string_0, out List<MappedData>? otherMappedDatas))
                                    {
                                        if (mappedDatas.Count != 0)
                                        {
                                            dictionary.Add(string_0, mappedDatas);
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
                                if (!dictionary.TryGetValue(string_0, out List<MappedData>? thirdMappedDatas))
                                {
                                    if (mappedDatas.Count != 0)
                                    {
                                        dictionary.Add(string_0, mappedDatas);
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
                                if (!dictionary.TryGetValue(string_0, out List<MappedData>? fourthMappedDatas))
                                {
                                    if (mappedDatas.Count != 0)
                                    {
                                        dictionary.Add(string_0, mappedDatas);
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
                        List<UndoRedoAddMarkingOption> undoRedoAddMarkingOptions = [.. (from undoRedoAddMarkingOption_0 in allMarkingCommandsFromUndoRedoBunch.OfType<UndoRedoAddMarkingOption>()
                                                                where undoRedoAddMarkingOption_0.MarkingOptionType == markingOptions0
                                                                select undoRedoAddMarkingOption_0).Reverse()];
                        if (undoRedoAddMarkingOptions.Count == 0)
                        {
                            return false;
                        }
                        List<string> list9 = [];
                        foreach (UndoRedoAddMarkingOption undoRedoAddMarkingOption in undoRedoAddMarkingOptions)
                        {
                            List<string> list_4 = [.. elligibleMarkingCadObjects.Select(idrawObject_0 => idrawObject_0.Id)];
                            List<string> first2 = [.. from keyValuePair_0 in undoRedoAddMarkingOption.RequireDrawObjectsWithParentShapes().Where(keyValuePair_0 => list_4.Contains(keyValuePair_0.Key)).ToList()
                                                   select keyValuePair_0.Key];
                            List<string> list_5 = [.. first2.Except(list9)];
                            list9.AddRange(list_5);
                            List<IDrawObject> thirdDrawObjects = [.. otherDrawObjects.Where(idrawObject_0 => list_5.Contains(idrawObject_0.Id))];
                            if (thirdDrawObjects.Count != 0)
                            {
                                PerformRevertCad(icanvas0, undoRedoAddMarkingOption, thirdDrawObjects, bool0: true);
                            }
                        }
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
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

        public static bool FilterLeadGeneratedShapes(ICanvas icanvas0, IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles, out bool bool0)
        {
            bool0 = false;
            ArgumentNullException.ThrowIfNull(icanvas0);
            bool flag = false;
            bool flag2 = false;
            CamCanvas wPFCamCanvas = (CamCanvas)icanvas0;
            if (wPFCamCanvas.ToolPath.Count <= 1)
            {
                return true;
            }
            ArgumentNullException.ThrowIfNull(noHoles);
            foreach (Tuple<string, List<IDrawObject>> item in noHoles)
            {
                string string_0 = item.Item1;
                if (flag && !flag2)
                {
                    MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD"), string.Empty, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (dialogResult == MessageBoxResult.No)
                    {
                        flag2 = false;
                        return false;
                    }
                    flag2 = true;
                    flag = false;
                }
                CAMShapeTool? cAMShapeTool = wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(camShape => camShape.UniqueID.Equals(string_0, StringComparison.Ordinal));
                if (cAMShapeTool == null)
                {
                    continue;
                }
                LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id);
                if (leadPoint != null)
                {
                    bool0 = true;
                    flag = !flag2;
                    item.Item2.Clear();
                    continue;
                }
                for (int num = 0; num < item.Item2.Count; num++)
                {
                    IDrawObject drawObject = item.Item2[num];
                    if (flag && !flag2)
                    {
                        MessageBoxResult dialogResult2 = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD"), string.Empty, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (dialogResult2 == MessageBoxResult.No)
                        {
                            flag2 = false;
                            return false;
                        }
                        flag2 = true;
                        flag = false;
                    }
                    LeadPoint? leadPointByCloseShapeID = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(drawObject.Id);
                    if (leadPointByCloseShapeID != null)
                    {
                        bool0 = true;
                        flag = !flag2;
                        _ = item.Item2.Remove(drawObject);
                        num--;
                    }
                }
            }
            return !flag || flag2;
        }

        public static bool FilterLeadGeneratedShapesForRevert(ICanvas icanvas0, IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles, out bool bool0)
        {
            bool0 = false;
            ArgumentNullException.ThrowIfNull(icanvas0);
            bool flag = false;
            bool flag2 = false;
            CamCanvas wPFCamCanvas = (CamCanvas)icanvas0;
            if (wPFCamCanvas.ToolPath.Count <= 1)
            {
                return true;
            }
            ArgumentNullException.ThrowIfNull(noHoles);
            foreach (Tuple<string, List<IDrawObject>> item in noHoles)
            {
                Func<CAMShapeTool, bool>? func = null;
                string string_0 = item.Item1;
                IEnumerable<CAMShapeTool> source = wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>();
                func = camShape => camShape.UniqueID.Equals(string_0, StringComparison.Ordinal);
                CAMShapeTool? cAMShapeTool = source.FirstOrDefault(func);
                if (cAMShapeTool == null)
                {
                    continue;
                }
                LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id);
                if (leadPoint != null)
                {
                    bool0 = true;
                    flag = !flag2;
                    item.Item2.Clear();
                    if (flag && !flag2)
                    {
                        _ = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD_INFO"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                        flag2 = true;
                        flag = false;
                    }
                    continue;
                }
                for (int num = 0; num < item.Item2.Count; num++)
                {
                    IDrawObject drawObject = item.Item2[num];
                    if (flag && !flag2)
                    {
                        _ = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD_INFO"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                        flag2 = true;
                        flag = false;
                    }
                    LeadPoint? leadPointByCloseShapeID = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(drawObject.Id);
                    if (leadPointByCloseShapeID != null)
                    {
                        bool0 = true;
                        flag = !flag2;
                        _ = item.Item2.Remove(drawObject);
                        num--;
                    }
                }
            }
            return !flag || flag2;
        }

        public static bool HasAnyHoleFound(IReadOnlyList<Tuple<string, List<IDrawObject>>> noHoles)
        {
            return noHoles.Any(tuple_0 => tuple_0.Item2.Count != 0);
        }

        public static bool HasAnyHoleFoundFromCad(IReadOnlyList<IDrawObject>? drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return drawObjects.Count != 0;
        }

    }
}
