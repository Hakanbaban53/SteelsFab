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
                                CAMShapeTool? camshapeTool_1 = (wPFCamCanvas3 ?? throw new UnreachableException("wPFCamCanvas3 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_2, StringComparison.Ordinal));
                                if (camshapeTool_1 == null)
                                {
                                    continue;
                                }
                                List<MappedData> value2 = item.Value;
                                if (value2 == null)
                                {
                                    continue;
                                }
                                value2.ForEach(mappedData =>
                                {
                                    _ = camshapeTool_1.CAMShapeParam.MarkingShapes.RemoveAll(closeShapeTool => closeShapeTool.Id.Equals(mappedData.MarkedCloseShape.Id, StringComparison.Ordinal));
                                });
                                value2.ForEach(mappedData =>
                                {
                                    camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                    {
                                        if (closeShapeTool.CloseShapeParam.RequireMarkingMappingShapes().RemoveAll(obj => mappedData.MarkedCloseShape.Equals(obj)) > 0)
                                        {
                                            CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                        }
                                    });
                                });
                                dictionary.Add(string_2, value2);
                                camshapeTool_1.SetDirtyFlagOn();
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
                                CAMShapeTool? camshapeTool_0 = (wPFCamCanvas2 ?? throw new UnreachableException("wPFCamCanvas2 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_1, StringComparison.Ordinal));
                                if (camshapeTool_0 == null)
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
                                    _ = camshapeTool_0.CAMShapeParam.OpenShapes.RemoveAll(closeShapeTool => closeShapeTool.Id.Equals(mappedData.MarkedCloseShape.Id, StringComparison.Ordinal));
                                });
                                value.ForEach(mappedData =>
                                {
                                    camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                    {
                                        if (closeShapeTool.CloseShapeParam.RequireMarkingMappingShapes().RemoveAll(obj => mappedData.MarkedCloseShape.Equals(obj)) > 0)
                                        {
                                            CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                        }
                                    });
                                });
                                dictionary.Add(string_1, value);
                                camshapeTool_0.SetDirtyFlagOn();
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
                                List<MappedData> value3 = item3.Value;
                                CAMShapeTool? cAMShapeTool2 = (wPFCamCanvas4 ?? throw new UnreachableException("wPFCamCanvas4 has no value.")).GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_3, StringComparison.Ordinal));
                                if (cAMShapeTool2 == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator enumerator6 = value3.GetEnumerator())
                                {
                                    while (enumerator6.MoveNext())
                                    {
                                        Func<CloseShapeTool, bool>? func = null;
                                        MappedData mappedData_1 = enumerator6.Current;
                                        List<CloseShapeTool> markingShapes2 = cAMShapeTool2.CAMShapeParam.MarkingShapes;
                                        func = closeShapeTool => closeShapeTool.Id.Equals(mappedData_1.ParentCloseShapeId, StringComparison.Ordinal);
                                        CloseShapeTool? closeShapeTool_0 = markingShapes2.FirstOrDefault(func);
                                        if (closeShapeTool_0 != null)
                                        {
                                            closeShapeTool_0.SetOperationMode(CommonEnums.EOperationMode.Cutting);
                                            closeShapeTool_0.IsMarkingCommandApplied = false;
                                            closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
                                            {
                                                drawObject.SetOperationMode(CommonEnums.EOperationMode.Cutting);
                                                drawObject.IsMarkingCommandApplied = closeShapeTool_0.IsMarkingCommandApplied;
                                            });
                                            cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool_0);
                                            _ = cAMShapeTool2.CAMShapeParam.MarkingShapes.Remove(closeShapeTool_0);
                                        }
                                    }
                                }
                                dictionary.Add(string_3, value3);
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
                                List<MappedData> list_0 = [];
                                item4.Value.ToList().ForEach(mappedData =>
                                {
                                    list_0.Add(new MappedData
                                    {
                                        ParentCloseShapeId = mappedData.ParentCloseShapeId,
                                        CrossMarkedCloseShape = [.. mappedData.CrossMarkedCloseShape]
                                    });
                                });
                                using (List<MappedData>.Enumerator enumerator2 = list.GetEnumerator())
                                {
                                    while (enumerator2.MoveNext())
                                    {
                                        Predicate<CloseShapeTool>? predicate = null;
                                        MappedData mappedData_0 = enumerator2.Current;
                                        List<CloseShapeTool> markingShapes = cAMShapeTool.CAMShapeParam.MarkingShapes;
                                        predicate = closeShapeTool => mappedData_0.CrossMarkedCloseShape.Any(closeShapeTool2 => closeShapeTool2.Id.Equals(closeShapeTool.Id, StringComparison.Ordinal));
                                        _ = markingShapes.RemoveAll(predicate);
                                        cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                        {
                                            if (closeShapeTool.CloseShapeParam.RequireMarkingMappingShapes().RemoveAll(closeShapeTool2 => mappedData_0.CrossMarkedCloseShape.Any(closeShapeTool3 => closeShapeTool3.Id.Equals(closeShapeTool2.Id, StringComparison.Ordinal))) > 0)
                                            {
                                                CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                            }
                                        });
                                    }
                                }
                                dictionary.Add(string_0, list_0);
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
                                using (List<IDrawObject>.Enumerator enumerator6 = keyValuePair3.Value.GetEnumerator())
                                {
                                    while (enumerator6.MoveNext())
                                    {
                                        Predicate<IDrawObject>? predicate2 = null;
                                        IDrawObject idrawObject_1 = enumerator6.Current;
                                        List<IDrawObject> activeDrawingObjects2 = icanvas0.DataModel.ActiveDrawingObjects;
                                        predicate2 = drawObject => drawObject.Id.Equals(idrawObject_1.Id, StringComparison.Ordinal);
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
                            foreach (IDrawObject item2 in drawObjects)
                            {
                                dictionary = [];
                                string string_1 = item2.Id;
                                KeyValuePair<string, List<IDrawObject>> keyValuePair2 = undoRedoAddMarkingOption0.RequireDrawObjectsWithParentShapes().FirstOrDefault(keyValuePair_0 => keyValuePair_0.Key.Equals(string_1, StringComparison.Ordinal));
                                if (keyValuePair2.Value == null)
                                {
                                    continue;
                                }
                                foreach (IDrawObject item3 in keyValuePair2.Value)
                                {
                                    item3.SetOperationMode(CommonEnums.EOperationMode.Cutting);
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
                                using (List<IDrawObject>.Enumerator enumerator2 = keyValuePair.Value.GetEnumerator())
                                {
                                    while (enumerator2.MoveNext())
                                    {
                                        Predicate<IDrawObject>? predicate = null;
                                        IDrawObject idrawObject_0 = enumerator2.Current;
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

        public static List<Tuple<string, List<CloseShapeTool>>> FindElligibleMarkingCloseShapes(IReadOnlyList<CAMShapeTool> list0, double valueToCheck, bool isOverWrite)
        {
            List<Tuple<string, List<CloseShapeTool>>> list = [];
            try
            {
                ArgumentNullException.ThrowIfNull(list0);
                if (list0.Count > 0)
                {
                    List<CAMShapeTool> list2 = [.. list0];
                    foreach (CAMShapeTool item in list2)
                    {
                        List<CloseShapeTool> list3 = [];
                        if (item.CAMShapeParam.ClosedShapeInnerObjects == null)
                        {
                            continue;
                        }
                        List<CloseShapeTool> list4 = [.. item.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool_0 => closeShapeTool_0.IsCircle)];
                        foreach (CloseShapeTool item2 in list4)
                        {
                            if (!item2.IsCircle)
                            {
                                continue;
                            }
                            foreach (IDrawObject drawingObject in item2.CloseShapeParam.DrawingObjects)
                            {
                                if (IsCircleDiameterSmallerThan(drawingObject.ShapeParam, valueToCheck))
                                {
                                    list3.Add(item2);
                                }
                            }
                        }
                        if (isOverWrite)
                        {
                            List<CloseShapeTool> list5 = [.. item.CAMShapeParam.MarkingShapes.Where(closeShapeTool_0 => closeShapeTool_0.IsCircle)];
                            foreach (CloseShapeTool item3 in list5)
                            {
                                foreach (IDrawObject drawingObject2 in item3.CloseShapeParam.DrawingObjects)
                                {
                                    if (drawingObject2.ObjectTypePresentingFor != CommonEnums.EShape.Point)
                                    {
                                        if (IsCircleDiameterSmallerThan(drawingObject2.ShapeParam, valueToCheck))
                                        {
                                            list3.Add(item3);
                                        }
                                        continue;
                                    }
                                    break;
                                }
                            }
                            List<CloseShapeTool> list6 = [.. item.CAMShapeParam.OpenShapes.Where(closeShapeTool_0 => closeShapeTool_0.IsCircle)];
                            foreach (CloseShapeTool item4 in list6)
                            {
                                foreach (IDrawObject drawingObject3 in item4.CloseShapeParam.DrawingObjects)
                                {
                                    if (drawingObject3.ObjectTypePresentingFor != CommonEnums.EShape.Point)
                                    {
                                        if (IsCircleDiameterSmallerThan(drawingObject3.ShapeParam, valueToCheck))
                                        {
                                            list3.Add(item4);
                                        }
                                        continue;
                                    }
                                    break;
                                }
                            }
                        }
                        if (list3.Count != 0)
                        {
                            list.Add(new Tuple<string, List<CloseShapeTool>>(item.UniqueID, list3));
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

        public static List<IDrawObject>? FindElligibleMarkingCadObjects(IReadOnlyList<IDrawObject> list0, double valueToCheck)
        {
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count <= 0)
            {
                return null;
            }
            List<IDrawObject> list = [.. list0.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Circle)];
            List<IDrawObject> list2 = [];
            foreach (IDrawObject item in list)
            {
                if (item.ObjectTypePresentingFor != CommonEnums.EShape.Point && (item.IsMarkingCommandApplied || item.OperationMode.Mode != CommonEnums.EOperationMode.Marking) && IsCircleDiameterSmallerThan(item.ShapeParam, valueToCheck))
                {
                    list2.Add(item);
                }
            }
            return list2;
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

        public static void FindAndRevertPeformMarkingForCad(ICanvas icanvas0, bool isOverWrite, IList<IDrawObject> elligibleMarkingCadObjects, List<IDrawObject> list1)
        {
            ArgumentNullException.ThrowIfNull(icanvas0);
            IList<IUndoRedoBase> allMarkingCommandsFromUndoRedoBunch = icanvas0.DataModel.UndoRedoBuffer.GetAllMarkingCommandsFromUndoRedoBunch();
            Dictionary<UndoRedoAddMarkingOption, List<string>> dictionary = [];
            List<string> list = [];
            ArgumentNullException.ThrowIfNull(elligibleMarkingCadObjects);
            foreach (IDrawObject idrawObject_0 in elligibleMarkingCadObjects)
            {
                List<IUndoRedoBase> undoRedoBases = [.. allMarkingCommandsFromUndoRedoBunch.Reverse()];
                foreach (IUndoRedoBase item in undoRedoBases)
                {
                    if (list.Contains(idrawObject_0.Id))
                    {
                        continue;
                    }
                    if (item is UndoRedoAddMarkingOption undoRedoAddMarkingOption)
                    {
                        if (undoRedoAddMarkingOption.DrawObjectsWithParentShapes != null)
                        {
                            List<string> list3 = [.. from keyValuePair2 in undoRedoAddMarkingOption.DrawObjectsWithParentShapes
                                                  where keyValuePair2.Key.Equals(idrawObject_0.Id, StringComparison.Ordinal)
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
                                              where keyValuePair2.Key.Equals(idrawObject_0.Id, StringComparison.Ordinal)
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
                ArgumentNullException.ThrowIfNull(list1);
                using Dictionary<UndoRedoAddMarkingOption, List<string>>.Enumerator enumerator = dictionary.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    Predicate<IDrawObject>? predicate = null;
                    KeyValuePair<UndoRedoAddMarkingOption, List<string>> current = enumerator.Current;
                    List<IDrawObject> list6 = list1;
                    predicate = drawObject =>
                    {
                        KeyValuePair<UndoRedoAddMarkingOption, List<string>> keyValuePair2 = current;
                        return keyValuePair2.Value.Contains(drawObject.Id);
                    };
                    List<IDrawObject> all = list6.FindAll(predicate);
                    if (all.Count != 0)
                    {
                        KeyValuePair<UndoRedoAddMarkingOption, List<string>> keyValuePair = current;
                        PerformRevertCad(icanvas0, keyValuePair.Key, all, bool0: true);
                    }
                }
                return;
            }
            foreach (IDrawObject item2 in (from keyValuePair2 in dictionary
                                           select keyValuePair2.Value into list8
                                           select list1.FindAll(drawObject => list8.Contains(drawObject.Id))).SelectMany(result => result))
            {
                _ = elligibleMarkingCadObjects.Remove(item2);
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
                        foreach (CloseShapeTool closeShapeTool_0 in enumerable)
                        {
                            MarkingOptions item = MarkingOptions.MarkCenterCross;
                            if (closeShapeTool_0.CloseShapeParam.MarkingMappingShapes != null && closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.Count != 0)
                            {
                                if (closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.Count == 1)
                                {
                                    CloseShapeTool closeShapeTool = closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.First();
                                    if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
                                    {
                                        item = MarkingOptions.PierceDrillingPoint;
                                    }
                                    else if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.Marking && !closeShapeTool_0.Id.Equals(closeShapeTool.Id, StringComparison.Ordinal))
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
                                    _ = item2.Item2.RemoveAll(idrawObject_0 => idrawObject_0.Id.Equals(closeShapeTool_0.Id, StringComparison.Ordinal));
                                    continue;
                                }
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> list =
                                [
                                    new Tuple<string, MarkingOptions, List<CloseShapeTool>?>(closeShapeTool_0.Id, item, closeShapeTool_0.CloseShapeParam.MarkingMappingShapes),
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
                                if (!closeShapeTool_0.IsMarkingCommandApplied)
                                {
                                    continue;
                                }
                                item = MarkingOptions.MarkCirclePoint;
                                if (!isOverWrite)
                                {
                                    _ = item2.Item2.RemoveAll(idrawObject_0 => idrawObject_0.Id.Equals(closeShapeTool_0.Id, StringComparison.Ordinal));
                                    continue;
                                }
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>?>> list4 =
                                [
                                    new Tuple<string, MarkingOptions, List<CloseShapeTool>?>(closeShapeTool_0.Id, item, closeShapeTool_0.CloseShapeParam.MarkingMappingShapes),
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
                    List<CAMShapeTool> list_1 = [.. shapesToPerformMarking.OfType<CAMShapeTool>()];
                    List<Tuple<string, List<CloseShapeTool>>> list = FindElligibleMarkingCloseShapes(list_1, selectedMarkingValue, markingOptions0 == MarkingOptions.MarkCirclePoint && bool1);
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
                        List<IDrawObject> list_3 = [.. item4.Item2];
                        IEnumerable<CAMShapeTool> camShapes = ((CamCanvas)icanvas0).GetCamShapes();
                        CAMShapeTool? cAMShapeTool = camShapes.FirstOrDefault(camShape => camShape.UniqueID.Equals(string_0, StringComparison.Ordinal));
                        if (cAMShapeTool == null)
                        {
                            continue;
                        }
                        List<CloseShapeTool> first = [.. cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool_0 => list_3.Any(idrawObject_0 => idrawObject_0.Id.Equals(closeShapeTool_0.Id, StringComparison.Ordinal)))];
                        List<CloseShapeTool> second = [.. cAMShapeTool.CAMShapeParam.MarkingShapes.Where(closeShapeTool_0 => list_3.Any(idrawObject_0 => idrawObject_0.Id.Equals(closeShapeTool_0.Id, StringComparison.Ordinal)))];
                        IEnumerable<CloseShapeTool> enumerable = first.Union(second);
                        foreach (CloseShapeTool item5 in enumerable)
                        {
                            List<MappedData> list2 = [];
                            if (!item5.CloseShapeParam.MarkingMappingShapes.IsNullOrEmpty())
                            {
                                MarkingOptions markingOptions = MarkingOptions.MarkCenterCross;
                                if (item5.CloseShapeParam.MarkingMappingShapes.Count == 1)
                                {
                                    CloseShapeTool closeShapeTool = item5.CloseShapeParam.MarkingMappingShapes.First();
                                    if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)
                                    {
                                        markingOptions = MarkingOptions.PierceDrillingPoint;
                                    }
                                    else if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.Marking && !item5.Id.Equals(closeShapeTool.Id, StringComparison.Ordinal))
                                    {
                                        markingOptions = MarkingOptions.MarkDrillingPoint;
                                    }
                                    if (markingOptions0 != markingOptions)
                                    {
                                        continue;
                                    }
                                    MappedData mappedData = new()
                                    {
                                        ParentCloseShapeId = item5.Id,
                                        MarkedCloseShape = closeShapeTool
                                    };
                                    MappedData item = mappedData;
                                    list2.Add(item);
                                    if (!dictionary.TryGetValue(string_0, out List<MappedData>? list3))
                                    {
                                        if (list2.Count != 0)
                                        {
                                            dictionary.Add(string_0, list2);
                                        }
                                    }
                                    else
                                    {
                                        list3.AddRange(list2);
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
                                    ParentCloseShapeId = item5.Id,
                                    CrossMarkedCloseShape = item5.CloseShapeParam.MarkingMappingShapes
                                };
                                MappedData item2 = mappedData2;
                                list2.Add(item2);
                                if (!dictionary.TryGetValue(string_0, out List<MappedData>? list4))
                                {
                                    if (list2.Count != 0)
                                    {
                                        dictionary.Add(string_0, list2);
                                    }
                                }
                                else
                                {
                                    list4.AddRange(list2);
                                }
                            }
                            else
                            {
                                if (!item5.IsMarkingCommandApplied || markingOptions0 != MarkingOptions.MarkCirclePoint)
                                {
                                    continue;
                                }
                                MappedData mappedData3 = new()
                                {
                                    ParentCloseShapeId = item5.Id,
                                    CrossMarkedCloseShape = item5.CloseShapeParam.MarkingMappingShapes
                                };
                                MappedData item3 = mappedData3;
                                list2.Add(item3);
                                if (!dictionary.TryGetValue(string_0, out List<MappedData>? list5))
                                {
                                    if (list2.Count != 0)
                                    {
                                        dictionary.Add(string_0, list2);
                                    }
                                }
                                else
                                {
                                    list5.AddRange(list2);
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
                    List<IDrawObject> list6 = [.. shapesToPerformMarking];
                    List<IDrawObject>? elligibleMarkingCadObjects = FindElligibleMarkingCadObjects(list6, selectedMarkingValue);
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
                            List<IDrawObject> list10 = [.. list6.Where(idrawObject_0 => list_5.Contains(idrawObject_0.Id))];
                            if (list10.Count != 0)
                            {
                                PerformRevertCad(icanvas0, undoRedoAddMarkingOption, list10, bool0: true);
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
