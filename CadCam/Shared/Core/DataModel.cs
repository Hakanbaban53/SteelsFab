using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class DataModel : IModel
    {
        private readonly object drawingLock = new();

        private Dictionary<IDrawObject, bool> selection = [];

        private List<IDrawObject> hovered;

        public override IEnumerable<IDrawObject> MouseHoverObjects => hovered;

        public override IEnumerable<IDrawObject> SelectedObjects => selection.Keys;

        public override int SelectedCount => selection.Count;

        public bool IsDirty => UndoRedoBuffer.Dirty;

        public DataModel()
        {
            hovered = [];
        }

        public override void AddToMouseHoverList(IDrawObject drawobject)
        {
            ArgumentNullException.ThrowIfNull(drawobject);
            drawobject.SetMouseHover(isTrue: true);
            hovered.Add(drawobject);
        }

        public override void ClearMouseHoverList()
        {
            foreach (IDrawObject item in hovered)
            {
                item.SetMouseHover(isTrue: false);
            }
            ResetHover();
        }

        public override void Insert(ICanvasLayer layer, int index, IDrawObject drawObject, bool isSilent = false)
        {
            lock (drawingLock)
            {
                if (layer == BackgroundLayer)
                {
                    BackgroundLayer.Insert(index, drawObject);
                    return;
                }
                if (layer == CrossHairLinesLayer)
                {
                    CrossHairLinesLayer.Insert(index, drawObject);
                    return;
                }
                if (layer == DimensionLayer)
                {
                    DimensionLayer.Insert(index, drawObject);
                    if (!isSilent && UndoRedoBuffer.CanCapture && drawObject != null)
                    {
                        UndoRedoBuffer.AddCommand(new UndoRedoAddDimension(layer, [drawObject]));
                    }
                    return;
                }
                if (layer == ImageLayer)
                {
                    ImageLayer.Insert(index, drawObject);
                    if (!isSilent && UndoRedoBuffer.CanCapture && drawObject != null)
                    {
                        UndoRedoBuffer.AddCommand(new UndoRedoAddImage(layer, [drawObject]));
                    }
                    return;
                }
                int num = IndexOfLayer(layer);
                if (num < 0)
                {
                    CanvasLayers.Add(layer);
                    num = IndexOfLayer(layer);
                }
                CanvasLayers[num].Insert(index, drawObject);
                if (!isSilent && UndoRedoBuffer.CanCapture && drawObject != null && layer != BackgroundLayer)
                {
                    UndoRedoBuffer.AddCommand(new UndoRedoAdd((num < 0) ? CanvasLayers.Last() : layer, drawObject));
                }
            }
        }

        public override void Insert(int index, IDrawObject drawObject)
        {
            Insert(ActiveLayer, index, drawObject);
        }

        public override void InsertSilently(int index, IDrawObject drawObject)
        {
            Insert(ActiveLayer, index, drawObject, isSilent: true);
        }

        public override void RemoveAt(ICanvasLayer layer, int index, bool isSilent = false)
        {
            lock (drawingLock)
            {
                ArgumentNullException.ThrowIfNull(layer);
                if (layer.Objects.Count() <= index)
                {
                    return;
                }
                IDrawObject drawObject = layer.Objects.ElementAt(index);
                layer.RemoveAt(index);
                if (isSilent || !UndoRedoBuffer.CanCapture)
                {
                    return;
                }
                if (layer == DimensionLayer)
                {
                    if (drawObject != null)
                    {
                        UndoRedoBuffer.AddCommand(new UndoRedoRemoveDimension(layer, [drawObject]));
                    }
                }
                else if (layer == ImageLayer)
                {
                    if (drawObject != null)
                    {
                        UndoRedoBuffer.AddCommand(new UndoRedoRemoveImage(layer, [drawObject]));
                    }
                }
                else
                {
                    UndoRedoBuffer.AddCommand(new UndoRedoRemove(layer, drawObject));
                }
            }
        }

        public override void RemoveAt(int index)
        {
            RemoveAt(ActiveLayer, index);
        }

        public override void RemoveAtSilently(int index)
        {
            RemoveAt(ActiveLayer, index, isSilent: true);
        }

        public override void AddObject(ICanvasLayer layer, IDrawObject drawobject)
        {
            lock (drawingLock)
            {
                if (layer == null || drawobject == null)
                {
                    return;
                }
                switch (layer.Type)
                {
                    case CommonEnums.CanvasLayers.BackgroundLayer:
                        BackgroundLayer.AddObject(drawobject);
                        if (UndoRedoBuffer.CanCapture && drawobject is ContourErrorTool)
                        {
                            UndoRedoBuffer.AddCommand(new UndoRedoAddErrorTool(layer, [drawobject]));
                        }
                        return;
                    case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                        CrossHairLinesLayer.AddObject(drawobject);
                        return;
                    case CommonEnums.CanvasLayers.DimensionLayer:
                        DimensionLayer.AddObject(drawobject);
                        if (UndoRedoBuffer.CanCapture)
                        {
                            UndoRedoBuffer.AddCommand(new UndoRedoAddDimension(layer, [drawobject]));
                        }
                        return;
                    case CommonEnums.CanvasLayers.ImageLayer:
                        ImageLayer.AddObject(drawobject);
                        if (UndoRedoBuffer.CanCapture)
                        {
                            UndoRedoBuffer.AddCommand(new UndoRedoAddImage(layer, [drawobject]));
                        }
                        return;
                    case CommonEnums.CanvasLayers.TemporaryLayer:
                        TemporaryLayer.AddObject(drawobject);
                        return;
                    case CommonEnums.CanvasLayers.ActiveLayer:
                    case CommonEnums.CanvasLayers.InformerLayer:
                    case CommonEnums.CanvasLayers.InActiveLayer:
                    case CommonEnums.CanvasLayers.SnapPointLayer:
                    default:
                        break;
                }
                if (!HasLayer(layer))
                {
                    CanvasLayers.Add(layer);
                }
                layer.AddObject(drawobject);
                if (UndoRedoBuffer.CanCapture)
                {
                    UndoRedoBuffer.AddCommand(new UndoRedoAdd(layer, drawobject));
                }
            }
        }

        public override void AddObjects(IReadOnlyList<IDrawObject>? drawObjects)
        {
            lock (drawingLock)
            {
                int num = CanvasLayers.IndexOf(ActiveLayer);
                if (num < 0)
                {
                    CanvasLayers.Add(ActiveLayer);
                }
                ActiveLayer.AddObject(drawObjects);
            }
        }

        public override void AddObjects(ICanvasLayer layer, IReadOnlyList<IDrawObject>? drawobjects)
        {
            lock (drawingLock)
            {
                if (layer == null || drawobjects.IsNullOrEmpty())
                {
                    return;
                }
                switch (layer.Type)
                {
                    case CommonEnums.CanvasLayers.BackgroundLayer:
                        BackgroundLayer.AddObject(drawobjects);
                        if (UndoRedoBuffer.CanCapture)
                        {
                            IEnumerable<ContourErrorTool> nodes = drawobjects.OfType<ContourErrorTool>();
                            if (!nodes.IsNullOrEmpty())
                            {
                                UndoRedoBuffer.AddCommand(new UndoRedoAddErrorTool(layer, nodes));
                            }
                        }
                        break;
                    case CommonEnums.CanvasLayers.ActiveLayer:
                    case CommonEnums.CanvasLayers.InformerLayer:
                    case CommonEnums.CanvasLayers.InActiveLayer:
                    case CommonEnums.CanvasLayers.SnapPointLayer:
                    default:
                        if (!HasLayer(layer))
                        {
                            CanvasLayers.Add(layer);
                        }
                        layer.AddObject(drawobjects);
                        if (UndoRedoBuffer.CanCapture)
                        {
                            UndoRedoBuffer.AddCommand(new UndoRedoAdd(layer, drawobjects));
                        }
                        break;
                    case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                        CrossHairLinesLayer.AddObject(drawobjects);
                        break;
                    case CommonEnums.CanvasLayers.DimensionLayer:
                        DimensionLayer.AddObject(drawobjects);
                        if (UndoRedoBuffer.CanCapture)
                        {
                            UndoRedoBuffer.AddCommand(new UndoRedoAddDimension(layer, drawobjects));
                        }
                        break;
                    case CommonEnums.CanvasLayers.ImageLayer:
                        ImageLayer.AddObject(drawobjects);
                        if (UndoRedoBuffer.CanCapture)
                        {
                            UndoRedoBuffer.AddCommand(new UndoRedoAddImage(layer, drawobjects));
                        }
                        break;
                    case CommonEnums.CanvasLayers.TemporaryLayer:
                        TemporaryLayer.AddObject(drawobjects);
                        break;
                }
            }
        }

        public override void AddObject(IDrawObject drawObject)
        {
            lock (drawingLock)
            {
                int num = CanvasLayers.IndexOf(ActiveLayer);
                if (num < 0)
                {
                    CanvasLayers.Add(ActiveLayer);
                }
                ActiveLayer.AddObject(drawObject);
            }
        }

        public override void AddObject(IDrawObject drawObject, UnitPoint offset)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            drawObject.Move(offset);
            AddObject(drawObject);
        }

        public override void AddObject(IReadOnlyList<IDrawObject>? lstShapes)
        {
            lock (drawingLock)
            {
                ActiveLayer.AddObject(lstShapes);
            }
        }

        public override void DeleteObject(IDrawObject objShape)
        {
            lock (drawingLock)
            {
                if (objShape == null)
                {
                    return;
                }
                ICanvasLayer? layer = objShape.ShapeParam.Layer;
                if (layer == null)
                {
                    return;
                }
                layer.DeleteObject(objShape);
                if (UndoRedoBuffer.CanCapture)
                {
                    switch (layer.Type)
                    {
                        case CommonEnums.CanvasLayers.ImageLayer:
                            UndoRedoBuffer.AddCommand(new UndoRedoRemoveImage(layer, objShape));
                            break;
                        case CommonEnums.CanvasLayers.ActiveLayer:
                        case CommonEnums.CanvasLayers.InActiveLayer:
                        case CommonEnums.CanvasLayers.DimensionLayer:
                            UndoRedoBuffer.AddCommand(new UndoRedoRemove(layer, objShape));
                            break;
                        case CommonEnums.CanvasLayers.BackgroundLayer:
                        case CommonEnums.CanvasLayers.InformerLayer:
                        case CommonEnums.CanvasLayers.SnapPointLayer:
                        case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                        case CommonEnums.CanvasLayers.TemporaryLayer:
                        default:
                            break;
                    }
                }
            }
        }

        public override void DeleteObject(ICanvasLayer layer, IDrawObject drawobject)
        {
            lock (drawingLock)
            {
                if (drawobject == null)
                {
                    return;
                }
                ArgumentNullException.ThrowIfNull(layer);
                layer.DeleteObject(drawobject);
                if (!UndoRedoBuffer.CanCapture)
                {
                    return;
                }
                switch (layer.Type)
                {
                    case CommonEnums.CanvasLayers.BackgroundLayer:
                        if (drawobject is ContourErrorTool)
                        {
                            UndoRedoBuffer.AddCommand(new UndoRedoRemoveErrorTool(layer, drawobject));
                        }
                        break;
                    case CommonEnums.CanvasLayers.ActiveLayer:
                    case CommonEnums.CanvasLayers.InActiveLayer:
                        UndoRedoBuffer.AddCommand(new UndoRedoRemove(layer, drawobject));
                        break;
                    case CommonEnums.CanvasLayers.DimensionLayer:
                        UndoRedoBuffer.AddCommand(new UndoRedoRemoveDimension(layer, drawobject));
                        break;
                    case CommonEnums.CanvasLayers.ImageLayer:
                        UndoRedoBuffer.AddCommand(new UndoRedoRemoveImage(layer, drawobject));
                        break;
                    case CommonEnums.CanvasLayers.InformerLayer:
                    case CommonEnums.CanvasLayers.SnapPointLayer:
                    case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                        break;
                    case CommonEnums.CanvasLayers.TemporaryLayer:
                    default:
                        break;
                }
            }
        }

        public override void DeleteObjects(ICanvasLayer layer, IEnumerable<IDrawObject> drawingObjects)
        {
            lock (drawingLock)
            {
                if (layer == null || drawingObjects.IsNullOrEmpty())
                {
                    return;
                }
                layer.DeleteObjects(drawingObjects);
                if (!UndoRedoBuffer.CanCapture)
                {
                    return;
                }
                switch (layer.Type)
                {
                    case CommonEnums.CanvasLayers.BackgroundLayer:
                        {
                            List<IDrawObject> list = [.. drawingObjects.Where(drawObject => drawObject is ContourErrorTool)];
                            UndoRedoBuffer.AddCommand(new UndoRedoRemoveErrorTool(layer, list));
                            break;
                        }
                    case CommonEnums.CanvasLayers.ActiveLayer:
                    case CommonEnums.CanvasLayers.InActiveLayer:
                        UndoRedoBuffer.AddCommand(new UndoRedoRemove(layer, [.. drawingObjects]));
                        break;
                    case CommonEnums.CanvasLayers.DimensionLayer:
                        UndoRedoBuffer.AddCommand(new UndoRedoRemoveDimension(layer, [.. drawingObjects]));
                        break;
                    case CommonEnums.CanvasLayers.ImageLayer:
                        UndoRedoBuffer.AddCommand(new UndoRedoRemoveImage(layer, [.. drawingObjects]));
                        break;
                    case CommonEnums.CanvasLayers.InformerLayer:
                    case CommonEnums.CanvasLayers.SnapPointLayer:
                    case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                        break;
                    case CommonEnums.CanvasLayers.TemporaryLayer:
                    default:
                        break;
                }
            }
        }

        public override void DeleteObjects(IEnumerable<IDrawObject> lstObjShapes)
        {
            lock (drawingLock)
            {
                if (lstObjShapes.IsNullOrEmpty())
                {
                    return;
                }
                List<IDrawObject> active = [];
                List<IDrawObject> background = [];
                List<IDrawObject> informer = [];
                List<IDrawObject> inactive = [];
                List<IDrawObject> snapPoints = [];
                List<IDrawObject> crossHairs = [];
                List<IDrawObject> dimensions = [];
                List<IDrawObject> images = [];
                List<IDrawObject> temporary = [];
                foreach (IDrawObject shape in lstObjShapes)
                {
                    ICanvasLayer? layer = shape.ShapeParam.Layer;
                    if (layer != null)
                    {
                        switch (layer.Type)
                        {
                            case CommonEnums.CanvasLayers.ActiveLayer:
                                active.Add(shape);
                                break;
                            case CommonEnums.CanvasLayers.BackgroundLayer:
                                background.Add(shape);
                                break;
                            case CommonEnums.CanvasLayers.InformerLayer:
                                informer.Add(shape);
                                break;
                            case CommonEnums.CanvasLayers.InActiveLayer:
                                inactive.Add(shape);
                                break;
                            case CommonEnums.CanvasLayers.SnapPointLayer:
                                snapPoints.Add(shape);
                                break;
                            case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                                crossHairs.Add(shape);
                                break;
                            case CommonEnums.CanvasLayers.DimensionLayer:
                                dimensions.Add(shape);
                                break;
                            case CommonEnums.CanvasLayers.ImageLayer:
                                images.Add(shape);
                                break;
                            case CommonEnums.CanvasLayers.TemporaryLayer:
                                temporary.Add(shape);
                                break;
                            default:
                                break;
                        }
                    }
                }
                ICanvasLayer? activeLayer = DeleteFromLayer(active);
                ICanvasLayer? backgroundLayer = DeleteFromLayer(background);
                _ = DeleteFromLayer(informer);
                ICanvasLayer? inactiveLayer = DeleteFromLayer(inactive);
                _ = DeleteFromLayer(snapPoints);
                _ = DeleteFromLayer(crossHairs);
                ICanvasLayer? dimensionLayer = DeleteFromLayer(dimensions);
                ICanvasLayer? imageLayer = DeleteFromLayer(images);
                _ = DeleteFromLayer(temporary);
                if (UndoRedoBuffer.CanCapture)
                {
                    if (activeLayer != null)
                    {
                        UndoRedoBuffer.AddCommand(new UndoRedoRemove(activeLayer, active));
                    }
                    if (inactiveLayer != null)
                    {
                        UndoRedoBuffer.AddCommand(new UndoRedoRemove(inactiveLayer, inactive));
                    }
                    if (backgroundLayer != null)
                    {
                        UndoRedoBuffer.AddCommand(new UndoRedoRemove(backgroundLayer, background));
                    }
                    if (dimensionLayer != null)
                    {
                        UndoRedoBuffer.AddCommand(new UndoRedoRemove(dimensionLayer, dimensions));
                    }
                    if (imageLayer != null)
                    {
                        UndoRedoBuffer.AddCommand(new UndoRedoRemove(imageLayer, images));
                    }
                }
            }
        }

        private static ICanvasLayer? DeleteFromLayer(List<IDrawObject> drawObjects)
        {
            IDrawObject? drawObject = drawObjects.FirstOrDefault();
            if (drawObject != null)
            {
                if (drawObject.ShapeParam.Layer is { } layer)
                {
                    layer.DeleteObjects(drawObjects);
                    return layer;
                }
            }
            return null;
        }

        public override void DeleteSelectedObjects()
        {
            lock (drawingLock)
            {
                if (SelectedObjects.IsNullOrEmpty())
                {
                    return;
                }
                foreach (ICanvasLayer allCanvasLayer in AllCanvasLayers)
                {
                    allCanvasLayer.DeleteSelectedObjects(UndoRedoBuffer);
                }
                ResetSelection();
                ResetHover();
            }
        }

        public override void DeleteShapesWithLeadPoints(IEnumerable<IDrawObject> lstDrawObjs, IEnumerable<UndoRedoLeadPoint> lstLeads)
        {
            lock (drawingLock)
            {
                List<IDrawObject> shapesToDelete = [.. lstDrawObjs];
                if (shapesToDelete.Count == 0)
                {
                    return;
                }
                bool flag = false;
                Dictionary<ICanvasLayer, List<IDrawObject>> dictionary = [];
                foreach (IDrawObject lstDrawObj in shapesToDelete)
                {
                    foreach (ICanvasLayer canvasLayer in CanvasLayers)
                    {
                        if (canvasLayer.Objects.Contains(lstDrawObj))
                        {
                            canvasLayer.DeleteObject(lstDrawObj);
                            if (!dictionary.TryGetValue(canvasLayer, out List<IDrawObject>? value))
                            {
                                dictionary.Add(canvasLayer, [lstDrawObj]);
                            }
                            else
                            {
                                value.Add(lstDrawObj);
                            }
                            flag = true;
                            break;
                        }
                    }
                    if (!flag)
                    {
                        BackgroundLayer.DeleteObject(lstDrawObj);
                    }
                }
                if (flag && UndoRedoBuffer.CanCapture)
                {
                    UndoRedoRemove undoRedoRemove = lstLeads.Any() ? new UndoRedoRemove(dictionary, [.. lstLeads]) : new UndoRedoRemove(dictionary);
                    UndoRedoBuffer.AddCommand(undoRedoRemove);
                }
                ResetSelection();
            }
        }

        public override void DeleteAllObject(bool includeInformerlayer = true)
        {
            lock (drawingLock)
            {
                ActiveLayer.DeleteAll();
                DimensionLayer.DeleteAll();
                InactiveLayer.DeleteAll();
                ImageLayer.DeleteAll();
                if (includeInformerlayer)
                {
                    InformerLayer.DeleteAll();
                }
                BackgroundLayer.DeleteAll();
                ResetSelection();
                if (UndoRedoBuffer.CanCapture && ActiveLayer.Objects.Any())
                {
                    UndoRedoBuffer.AddCommand(new UndoRedoRemove(ActiveLayer, [.. ActiveLayer.Objects]));
                }
            }
        }

        public override void AddObjectToSelectedList(IDrawObject drawobject)
        {
            ArgumentNullException.ThrowIfNull(drawobject);
            lock (drawingLock)
            {
                if (drawobject is not (IStaticObject or ContourErrorTool or ErrorTool) &&
                    !(ApplicationInfo.IsCad() && !drawobject.CanEditInCad) && !selection.ContainsKey(drawobject))
                {
                    selection[drawobject] = true;
                    drawobject.IsSelected = true;
                    drawobject.OnSelect();
                }
            }
        }

        public override void RemoveFromSelectedObjectList(IDrawObject drawobject)
        {
            lock (drawingLock)
            {
                ArgumentNullException.ThrowIfNull(drawobject);
                drawobject.IsSelected = false;
                drawobject.OnDeSelect();
                _ = selection.Remove(drawobject);
            }
        }

        public override void RemoveFromSelectedObjectList(IEnumerable<IDrawObject> drawobject)
        {
            ArgumentNullException.ThrowIfNull(drawobject);
            lock (drawingLock)
            {
                foreach (IDrawObject item in drawobject)
                {
                    item.IsSelected = false;
                    item.OnDeSelect();
                    _ = selection.Remove(item);
                }
            }
        }

        public override void RemoveSelectedObjects()
        {
            lock (drawingLock)
            {
                foreach (IDrawObject selectedObject in SelectedObjects)
                {
                    selectedObject.IsSelected = false;
                    selectedObject.OnDeSelect();
                }
                ResetSelection();
            }
        }

        public override void DeselectedAllShapes()
        {
            lock (drawingLock)
            {
                foreach (IDrawObject selectedObject in SelectedObjects)
                {
                    selectedObject.IsSelected = false;
                    selectedObject.OnDeSelect();
                }
                ResetSelection();
                DeselectAllDimensions();
                DeselectAllImages();
                foreach (ICanvasLayer allCanvasLayer in AllCanvasLayers)
                {
                    if (allCanvasLayer.SelectedObjects.Count <= 0)
                    {
                        continue;
                    }
                    foreach (IDrawObject otherSelectedObject in allCanvasLayer.SelectedObjects)
                    {
                        otherSelectedObject.IsSelected = false;
                    }
                    allCanvasLayer.ClearSelectedObjects();
                }
            }
        }

        public override void DeselectAllDimensions()
        {
            DimensionLayer.Objects.ToList().ForEach(drawObject =>
            {
                drawObject.IsSelected = false;
            });
        }

        public override void DeselectAllImages()
        {
            ImageLayer.Objects.ToList().ForEach(drawObject =>
            {
                drawObject.IsSelected = false;
                drawObject.OnDeSelect();
            });
        }

        public bool IsObjectSelected(IDrawObject drawObject)
        {
            return selection.ContainsKey(drawObject);
        }

        public override void AddAllToSelectedObjectList()
        {
            lock (drawingLock)
            {
                ResetSelection();
                foreach (IDrawObject @object in ActiveLayer.Objects)
                {
                    AddObjectToSelectedList(@object);
                }
                IDrawObject? drawObject = BackgroundLayer.Objects.FirstOrDefault();
                if (drawObject is not null and CAMShapeTool)
                {
                    BackgroundLayer.DeleteAll();
                }
                else
                {
                    foreach (IDrawObject drawobject in BackgroundLayer.Objects)
                    {
                        AddObjectToSelectedList(drawobject);
                    }
                }
                if (ImageLayer.Objects.IsNullOrEmpty())
                {
                    return;
                }
                foreach (IDrawObject imageObject in ImageLayer.Objects)
                {
                    AddObjectToSelectedList(imageObject);
                }
            }
        }

        public override void DeleteSelectedObject(ICanvasLayer canvasLayer)
        {
            ArgumentNullException.ThrowIfNull(canvasLayer);
            lock (drawingLock)
            {
                if (!SelectedObjects.IsNullOrEmpty())
                {
                    canvasLayer.DeleteSelectedObjects(UndoRedoBuffer);
                    ResetSelection();
                }
            }
        }

        public override void CopyObjects(UnitPoint offset, IEnumerable<IDrawObject> objects)
        {
            lock (drawingLock)
            {
                RemoveSelectedObjects();
                List<IDrawObject> list = [];
                foreach (IDrawObject item in objects.Select(drawObject => drawObject.Clone()))
                {
                    list.Add(item);
                    item.Move(offset);
                    ((DrawingLayer)ActiveLayer).AddObject(item);
                    AddObjectToSelectedList(item);
                }
                if (UndoRedoBuffer.CanCapture)
                {
                    UndoRedoBuffer.AddCommand(new UndoRedoAdd(ActiveLayer, list));
                }
            }
        }

        public override void CopyObjectsForCopyCommand(IEnumerable<IDrawObject> objects)
        {
            lock (drawingLock)
            {
                RemoveSelectedObjects();
                List<IDrawObject> list = [];
                foreach (IDrawObject item in objects.Select(drawObject => drawObject.Clone()))
                {
                    list.Add(item);
                    ((DrawingLayer)ActiveLayer).AddObject(item);
                    AddObjectToSelectedList(item);
                }
                if (DimensionUpdateHelper.IsAnyDimensionExistOnCanvas(InactiveLayer))
                {
                    DimensionUpdateHelper.UpdateCloneObjectsInMapping(list);
                }
                if (UndoRedoBuffer.CanCapture)
                {
                    UndoRedoBuffer.AddCommand(new UndoRedoAdd(ActiveLayer, list));
                }
            }
        }

        public override void CopyObjectsForCopyCommandCAM(IEnumerable<IDrawObject> objects)
        {
            lock (drawingLock)
            {
                RemoveSelectedObjects();
                List<IDrawObject> list = [];
                foreach (IDrawObject item in objects.Select(drawObject => drawObject.Clone()))
                {
                    list.Add(item);
                    ((DrawingLayer)ActiveLayer).AddObject(item);
                    AddObjectToSelectedList(item);
                }
                if (DimensionUpdateHelper.IsAnyDimensionExistOnCanvas(InactiveLayer))
                {
                    IReadOnlyList<IDrawObject> iDrawObjectsFromCamShape = DimensionUpdateHelper.GetIDrawObjectsFromCamShape([.. list.Cast<IDrawObject>()]);
                    DimensionUpdateHelper.UpdateAssociatedDrawingObjectIds(this, iDrawObjectsFromCamShape);
                }
                if (UndoRedoBuffer.CanCapture)
                {
                    UndoRedoBuffer.AddCommand(new UndoRedoAdd(ActiveLayer, list));
                }
            }
        }

        public override void MoveObjects(UnitPoint offset, IEnumerable<IDrawObject> objects)
        {
            lock (drawingLock)
            {
                if (UndoRedoBuffer.CanCapture && !offset.IsEmpty)
                {
                    UndoRedoBuffer.AddCommand(new UndoRedoMove(offset, objects));
                }
                ArgumentNullException.ThrowIfNull(objects);
                foreach (IDrawObject @object in objects)
                {
                    @object.Move(offset);
                }
            }
        }

        public override void CommonCutObjects(UnitPoint offset, IEnumerable<IDrawObject> objects, IEnumerable<IDrawObject> commonObjectsConsider, IEnumerable<IDrawObject> commonObjectsIgnore, int oldGroupId, int newGroupId)
        {
            lock (drawingLock)
            {
                if (UndoRedoBuffer.CanCapture && !offset.IsEmpty)
                {
                    UndoRedoBuffer.AddCommand(new UndoRedoCommonCut(offset, objects, commonObjectsConsider, commonObjectsIgnore, oldGroupId, newGroupId));
                }
            }
        }

        public override void RectangularCommonCutObjects(IEnumerable<IDrawObject> objects)
        {
            lock (drawingLock)
            {
                RemoveSelectedObjects();
                List<IDrawObject> list = [];
                ArgumentNullException.ThrowIfNull(objects);
                foreach (IDrawObject @object in objects)
                {
                    list.Add(@object);
                    ((DrawingLayer)ActiveLayer).AddObject(@object);
                }
                if (UndoRedoBuffer.CanCapture)
                {
                    UndoRedoBuffer.AddCommand(new UndoRedoAdd(ActiveLayer, list));
                }
            }
        }

        public override List<IDrawObject> GetHitObjects(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return HitTest(canvas, point);
        }

        private List<IDrawObject> HitTest(ICanvas canvas, UnitPoint unitPoint)
        {
            List<IDrawObject> list = [];
            foreach (ICanvasLayer hitObjectLayer in canvas.DataModel.HitObjectLayers)
            {
                list.AddRange(GetHitObjectsQuick(canvas, hitObjectLayer, unitPoint));
                if (list.Count > 0)
                {
                    return list;
                }
            }
            list.AddRange(GetHitObjectsQuick(canvas, canvas.DataModel.DimensionLayer, unitPoint));
            if (list.Count > 0)
            {
                return list;
            }
            list.AddRange(GetHitObjects(canvas, canvas.DataModel.ImageLayer, unitPoint));
            return list;
        }

        public override List<IDrawObject> GetHitObjects(ICanvas canvas, ICanvasLayer canvasLayer, UnitPoint point)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(canvasLayer);
            if (!canvasLayer.Visible)
            {
                return list;
            }
            IEnumerable<IDrawObject> enumerable = canvasLayer.Type != CommonEnums.CanvasLayers.ActiveLayer || canvas is not CadCanvas ? canvasLayer.Objects : MouseHoverObjects;
            foreach (IDrawObject item in enumerable)
            {
                if (item.PointInObject(canvas, point))
                {
                    list.Add(item);
                    return list;
                }
            }
            return list;
        }

        public override List<IDrawObject> GetHitObjectsQuick(ICanvas canvas, ICanvasLayer layer, UnitPoint point)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(canvas);
            ArgumentNullException.ThrowIfNull(layer);
            if (layer.Visible && !layer.Objects.IsNullOrEmpty())
            {
                IEnumerable<IDrawObject> enumerable = (layer.Type != CommonEnums.CanvasLayers.ActiveLayer || canvas is not CadCanvas) ? SearchLayer(point, layer, canvas.CoOrdinateSys.GetHitWidth()) : MouseHoverObjects;
                {
                    foreach (IDrawObject item in enumerable)
                    {
                        if (item.PointInObject(canvas, point))
                        {
                            list.Add(item);
                            return list;
                        }
                    }
                    return list;
                }
            }
            return list;
        }

        private static List<IDrawObject> SearchLayer(UnitPoint unitPoint, ICanvasLayer canvasLayer, double tolerance = 0.0)
        {
            IEnumerable<RTreeNode> nodes = canvasLayer.RTree.Search(unitPoint.XWhole, unitPoint.YWhole, tolerance);
            return RTreeHelper.ExtractIDrawObjects(nodes);
        }

        public override IEnumerable<IDrawObject> GetSelectedObjects(params CommonEnums.EShape[] objectTypesToExclude)
        {
            if (objectTypesToExclude.IsNullOrEmpty())
            {
                return SelectedObjects;
            }
            List<IDrawObject> list = [];
            using (IEnumerator<IDrawObject> enumerator = SelectedObjects.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CommonEnums.EShape, bool>? func = null;
                    IDrawObject drawObject = enumerator.Current;
                    func = eShape => eShape == drawObject.ObjectType;
                    if (objectTypesToExclude.Any(func))
                    {
                        list.Add(drawObject);
                    }
                }
            }
            if (list.IsNullOrEmpty())
            {
                return SelectedObjects;
            }
            foreach (IDrawObject item in list)
            {
                RemoveFromSelectedObjectList(item);
            }
            return SelectedObjects;
        }

        public override IDrawObject? GetHitObject(ICanvas canvas, IDrawObject currentObject, UnitPoint mousePoint)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (canvas is not CamCanvas)
            {
                return currentObject;
            }
            CamCanvas? camCanvas = canvas as CamCanvas;
            if (!(camCanvas ?? throw new UnreachableException("camCanvas has no value.")).IsBevelEdgeSelectionModeOn)
            {
                return currentObject;
            }
            CAMShapeTool? part = currentObject as CAMShapeTool;
            ArgumentNullException.ThrowIfNull(part);
            if (!string.IsNullOrEmpty(camCanvas.CurrentBevelCamShapeId) && part.UniqueID != camCanvas.CurrentBevelCamShapeId)
            {
                return null;
            }
            camCanvas.CurrentBevelCamShapeId = part.UniqueID;
            foreach (IDrawObject drawingObject in part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                if (IsSelectableBevelEdge(drawingObject) && drawingObject.PointInObject(camCanvas, mousePoint))
                {
                    return drawingObject;
                }
            }
            foreach (CloseShapeTool closedShapeInnerObject in part.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject otherDrawingObject in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    if (IsSelectableBevelEdge(otherDrawingObject) && otherDrawingObject.PointInObject(camCanvas, mousePoint))
                    {
                        return otherDrawingObject;
                    }
                }
            }
            return null;
        }

        private static bool IsSelectableBevelEdge(IDrawObject drawObject)
        {
            return drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop;
        }

        public override List<IDrawObject> GetHitObjects(RectangleF selection)
        {
            return SelectInRectangle(selection);
        }

        public override List<IDrawObject> GetHitObjects(RectangleF selection, CommonEnums.SelectionRectangleType selectionRectangleType, bool isSearchInnerEdgeInRange = false)
        {
            return SelectInRectangle(selection, selectionRectangleType, isSearchInnerEdgeInRange);
        }

        private List<IDrawObject> SelectInRectangle(RectangleF rectangleF, CommonEnums.SelectionRectangleType selectionRectangleType = CommonEnums.SelectionRectangleType.LeftToRight, bool isSearchInnerEdgeInRange = false)
        {
            List<IDrawObject> list = [];
            foreach (ICanvasLayer hitObjectLayer in HitObjectLayers)
            {
                List<IDrawObject> drawObjects = SelectOnLayer(hitObjectLayer, rectangleF, selectionRectangleType, isSearchInnerEdgeInRange);
                if (!drawObjects.IsNullOrEmpty())
                {
                    list.AddRange(drawObjects);
                }
            }
            return list;
        }

        private static List<IDrawObject> SelectOnLayer(ICanvasLayer canvasLayer, RectangleF rectangleF, CommonEnums.SelectionRectangleType selectionRectangleType, bool isSearchInnerEdgeInRange)
        {
            List<IDrawObject> list = [];
            Envelope envelope = new(rectangleF.X, rectangleF.Y, rectangleF.Right, rectangleF.Bottom);
            IEnumerable<RTreeNode> enumerable = (selectionRectangleType == CommonEnums.SelectionRectangleType.RightToLeft) ? canvasLayer.RTree.SearchIntersectingOrContaining(envelope, RTreeExternalSearchMethods.IsDrawObjectIntersectsWithEnvelope, isSearchInnerEdgeInRange) : canvasLayer.RTree.SearchContaining(envelope);
            if (!enumerable.IsNullOrEmpty())
            {
                foreach (RTreeNode item in enumerable)
                {
                    if (item.Data is { } data)
                    {
                        list.Add(data);
                    }
                }
            }
            return list;
        }

        public override List<IDrawObject> GetHitObjectsWithOverlap(ICanvas canvas, UnitPoint point)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (canvas.Type == CommonEnums.CanvasType.CAD)
            {
                return [.. from layer in canvas.DataModel.CanvasLayers.Take(1)
                        where layer.Visible
                        from shape in layer.Objects
                        where shape.PointInObject(canvas, point)
                        select shape];
            }
            List<IDrawObject> list = [];
            foreach (ICanvasLayer canvasLayer in canvas.DataModel.CanvasLayers)
            {
                if (!canvasLayer.Visible)
                {
                    continue;
                }
                foreach (IDrawObject @object in canvasLayer.Objects)
                {
                    if (@object.PointInObject(canvas, point))
                    {
                        list.Add(@object);
                    }
                    else
                    {
                        if (@object is not CAMShapeTool part)
                        {
                            continue;
                        }
                        if (part.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape is { } topBevelCloseShape && topBevelCloseShape.PointInObject(canvas, point))
                        {
                            list.Add(topBevelCloseShape);
                        }
                        if (part.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape is { } bottomBevelCloseShape && bottomBevelCloseShape.PointInObject(canvas, point))
                        {
                            list.Add(bottomBevelCloseShape);
                        }
                        foreach (CloseShapeTool closedShapeInnerObject in part.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            if (closedShapeInnerObject.TopBevelCloseShape != null && closedShapeInnerObject.TopBevelCloseShape.PointInObject(canvas, point))
                            {
                                list.Add(closedShapeInnerObject.TopBevelCloseShape);
                            }
                            if (closedShapeInnerObject.BottomBevelCloseShape != null && closedShapeInnerObject.BottomBevelCloseShape.PointInObject(canvas, point))
                            {
                                list.Add(closedShapeInnerObject.BottomBevelCloseShape);
                            }
                        }
                    }
                }
            }
            return list;
        }

        public override void Save(string filePath)
        {
            lock (drawingLock)
            {
                WriteDrawing(filePath, GetDrawingForSave());
                UndoRedoBuffer.Dirty = false;
            }
        }

        internal void SaveCopy(string filePath, List<IDrawObject>? shapes = null)
        {
            lock (drawingLock)
            {
                WriteDrawing(filePath, shapes ?? GetDrawingForSave());
            }
        }

        private List<IDrawObject> GetDrawingForSave()
        {
            return [.. DrawingObjects.Union(BackgroundLayer.Objects).Union(DimensionLayer.Objects)];
        }

        private static void WriteDrawing(string path, List<IDrawObject> objects)
        {
            if (objects.Any(IsInspectionMarker))
            {
                objects = [.. objects.Where(shape => !IsInspectionMarker(shape))];
            }

            if (!DrawingFileFormats.ForPath(path).Save(objects, path))
            {
                throw new IOException(string.Format(CultureInfo.CurrentCulture,
                    LocalizedText.GetRequired("Drawing.SaveFailed"), Path.GetFileName(path)));
            }
        }

        public override void Save(string filePath, List<IDrawObject> lstShapes)
        {
            lock (drawingLock)
            {
                WriteDrawing(filePath, lstShapes);
                UndoRedoBuffer.Dirty = false;
            }
        }

        private static bool IsInspectionMarker(IDrawObject shape)
        {
            return shape is ContourErrorTool { InspectedSources: not null };
        }

        public override List<IDrawObject> Open(string filePath)
        {
            lock (drawingLock)
            {
                return DrawingFileFormats.ForPath(filePath).Open(filePath);
            }
        }

        public override bool CanUndo()
        {
            return UndoRedoBuffer.CanUndo;
        }

        public override bool DoUndo(ICanvas canvas)
        {
            // New shapes are drawn apart from the layer until it is built again.
            if (canvas is CadCanvas { CurrentCommand: DrawCommand draw })
            {
                draw.UpdateLayerGeometry();
            }
            bool done = UndoRedoBuffer.DoUndo(canvas);
            ForgetRemovedShapes(canvas);
            return done;
        }

        public override bool CanRedo()
        {
            return UndoRedoBuffer.CanRedo;
        }

        public override bool DoRedo(ICanvas canvas)
        {
            bool done = UndoRedoBuffer.DoRedo(canvas);
            ForgetRemovedShapes(canvas);
            return done;
        }

        public override void SetUndoRedoEditedNode(string shapeId, int pointToEdit, UnitPoint originalPoint, UnitPoint movedPoint)
        {
            if (UndoRedoBuffer.CanCapture && !originalPoint.IsEqual(movedPoint))
            {
                UndoRedoBuffer.AddCommand(new UndoRedoNodeMove(shapeId, pointToEdit, originalPoint, movedPoint));
            }
        }

        public override void SetUndoRedoRotatedShapes(IEnumerable<string> lstShapeIds, double degree, UnitPoint referencePoint)
        {
            if (UndoRedoBuffer.CanCapture && degree != 0.0)
            {
                UndoRedoBuffer.AddCommand(new UndoRedoRotate(lstShapeIds, degree, referencePoint));
            }
        }

        public override void SetUndoRedoMirrorShapes(IEnumerable<string> lstShapeIds, CommonEnums.EFlipType flipType)
        {
            if (UndoRedoBuffer.CanCapture && lstShapeIds.Any())
            {
                UndoRedoBuffer.AddCommand(new UndoRedoMirror(lstShapeIds, flipType));
            }
        }

        public override void SetUndoRedoConnectPart(CAMShapeTool shape, CAMShapeTool otherShape, CAMShapeTool newConnectedShape, Dictionary<string, UndoRedoPartConnectionData> dicShapeWithCommonCutGroupId)
        {
            if (UndoRedoBuffer.CanCapture)
            {
                UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(shape, otherShape, newConnectedShape, dicShapeWithCommonCutGroupId));
            }
        }

        private bool HasLayer(ICanvasLayer layer)
        {
            return CanvasLayers.Exists(canvasLayer => canvasLayer.Id == layer.Id);
        }

        private int IndexOfLayer(ICanvasLayer layer)
        {
            return layer == null
                ? -1
                : CanvasLayers.FindIndex(canvasLayer => canvasLayer.Id == layer.Id);
        }

        public override void ClearAllRTree()
        {
            AllCanvasLayers.ForEach(canvasLayer =>
            {
                canvasLayer.ClearRTree();
            });
        }

        /// <summary>
        /// Shapes under the pointer and selected ones are drawn on top of the drawing, so one that undo took away would stay visible
        /// and look selected. In CAM the selection can also hold edges, which are in no layer.
        /// </summary>
        private void ForgetRemovedShapes(ICanvas canvas)
        {
            if (canvas is not CadCanvas cad)
            {
                return;
            }

            cad.TurnedShape = null;

            ClearMouseHoverList();
            if (SelectedCount == 0)
            {
                return;
            }

            HashSet<IDrawObject> present = [.. AllCanvasLayers.Append(DimensionLayer).Append(ImageLayer)
                .Where(layer => layer?.Objects != null).SelectMany(layer => layer.Objects)];
            foreach (IDrawObject removed in SelectedObjects.Where(shape => !present.Contains(shape)).ToList())
            {
                RemoveFromSelectedObjectList(removed);
            }
        }

        private void ResetSelection()
        {
            selection = [];
        }

        private void ResetHover()
        {
            hovered = [];
        }

        public override void SuspendRTreeUpdate()
        {
            AllCanvasLayers.ForEach(canvasLayer =>
            {
                canvasLayer.SuspendRTreeUpdate();
            });
        }

        public override void ResumeRTreeUpdate()
        {
            AllCanvasLayers.ForEach(canvasLayer =>
            {
                canvasLayer.ResumeRTreeUpdate();
            });
        }

        public override void UpdateRTree()
        {
            foreach (ICanvasLayer allCanvasLayer in AllCanvasLayers)
            {
                allCanvasLayer.RTree?.UpdateTree();
            }
        }

        public override void ClearTemporaryLayer()
        {
            TemporaryLayer.DeleteAll();
        }

        public override void SetLayerGeometryUpdateRequired(bool updateRequired)
        {
            foreach (ICanvasLayer allCanvasLayer in AllCanvasLayers)
            {
                if (allCanvasLayer != null && allCanvasLayer.LayerGeometry != null)
                {
                    allCanvasLayer.LayerGeometry.SetLayerGeometryUpdateRequired(updateRequired);
                }
            }
        }

        public override void UpdateAllLayerGeometries()
        {
            foreach (ICanvasLayer allCanvasLayer in AllCanvasLayers)
            {
                if (allCanvasLayer != null && allCanvasLayer.LayerGeometry != null)
                {
                    allCanvasLayer.LayerGeometry.UpdateGeometry();
                }
            }
        }

    }
}
