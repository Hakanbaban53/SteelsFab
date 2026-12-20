using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam
{
    public class DataModel : IModel
    {
        private Dictionary<IDrawObject, bool> dictionary_0 = new();

        private List<IDrawObject> list_2;

        public override IEnumerable<IDrawObject> MouseHoverObjects => list_2;

        public override IEnumerable<IDrawObject> SelectedObjects => dictionary_0.Keys;

        public override int SelectedCount => dictionary_0.Count;

        public bool IsDirty => _undoBuffer.Dirty;

        public DataModel()
        {
            list_2 = new List<IDrawObject>();
        }

        public override void AddToMouseHoverList(IDrawObject drawobject)
        {
            drawobject.SetMouseHover(isTrue: true);
            list_2.Add(drawobject);
        }

        public override void ClearMouseHoverList()
        {
            foreach (IDrawObject item in list_2)
            {
                item.SetMouseHover(isTrue: false);
            }
            method_11();
        }

        public override void Insert(ICanvasLayer layer, int index, IDrawObject drawObject, bool isSilent = false)
        {
            lock (this)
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
                    if (!isSilent && _undoBuffer.CanCapture && drawObject != null)
                    {
                        _undoBuffer.AddCommand(new UndoRedoAddDimension(layer, new List<IDrawObject> { drawObject }));
                    }
                    return;
                }
                if (layer == ImageLayer)
                {
                    ImageLayer.Insert(index, drawObject);
                    if (!isSilent && _undoBuffer.CanCapture && drawObject != null)
                    {
                        _undoBuffer.AddCommand(new UndoRedoAddImage(layer, new List<IDrawObject> { drawObject }));
                    }
                    return;
                }
                int num = method_9(layer);
                if (num < 0)
                {
                    CanvasLayers.Add(layer);
                    num = method_9(layer);
                }
                CanvasLayers[num].Insert(index, drawObject);
                if (!isSilent && _undoBuffer.CanCapture && drawObject != null && layer != BackgroundLayer)
                {
                    _undoBuffer.AddCommand(new UndoRedoAdd((num < 0) ? CanvasLayers.Last() : layer, drawObject));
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
            lock (this)
            {
                if (layer.Objects.Count() <= index)
                {
                    return;
                }
                IDrawObject drawObject = layer.Objects.ElementAt(index);
                layer.RemoveAt(index);
                if (isSilent || !_undoBuffer.CanCapture)
                {
                    return;
                }
                if (layer == DimensionLayer)
                {
                    if (drawObject != null)
                    {
                        _undoBuffer.AddCommand(new UndoRedoRemoveDimension(layer, new List<IDrawObject> { drawObject }));
                    }
                }
                else if (layer == ImageLayer)
                {
                    if (drawObject != null)
                    {
                        _undoBuffer.AddCommand(new UndoRedoRemoveImage(layer, new List<IDrawObject> { drawObject }));
                    }
                }
                else
                {
                    _undoBuffer.AddCommand(new UndoRedoRemove(layer, drawObject));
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
            lock (this)
            {
                if (layer == null || drawobject == null)
                {
                    return;
                }
                switch (layer.Type)
                {
                    case CommonEnums.CanvasLayers.BackgroundLayer:
                        BackgroundLayer.AddObject(drawobject);
                        if (_undoBuffer.CanCapture && drawobject is ContourErrorTool)
                        {
                            _undoBuffer.AddCommand(new UndoRedoAddErrorTool(layer, new IDrawObject[1] { drawobject }));
                        }
                        return;
                    case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                        CrossHairLinesLayer.AddObject(drawobject);
                        return;
                    case CommonEnums.CanvasLayers.DimensionLayer:
                        DimensionLayer.AddObject(drawobject);
                        if (_undoBuffer.CanCapture)
                        {
                            _undoBuffer.AddCommand(new UndoRedoAddDimension(layer, new IDrawObject[1] { drawobject }));
                        }
                        return;
                    case CommonEnums.CanvasLayers.ImageLayer:
                        ImageLayer.AddObject(drawobject);
                        if (_undoBuffer.CanCapture)
                        {
                            _undoBuffer.AddCommand(new UndoRedoAddImage(layer, new IDrawObject[1] { drawobject }));
                        }
                        return;
                    case CommonEnums.CanvasLayers.TemporaryLayer:
                        TemporaryLayer.AddObject(drawobject);
                        return;
                }
                if (!method_8(layer))
                {
                    CanvasLayers.Add(layer);
                }
                layer.AddObject(drawobject);
                if (_undoBuffer.CanCapture)
                {
                    _undoBuffer.AddCommand(new UndoRedoAdd(layer, drawobject));
                }
            }
        }

        public override void AddObjects(List<IDrawObject> drawObjects)
        {
            lock (this)
            {
                int num = CanvasLayers.IndexOf(ActiveLayer);
                if (num < 0)
                {
                    CanvasLayers.Add(ActiveLayer);
                }
                ActiveLayer.AddObject(drawObjects);
            }
        }

        public override void AddObjects(ICanvasLayer layer, List<IDrawObject> drawobjects)
        {
            lock (this)
            {
                if (layer == null || drawobjects.IsNullOrEmpty())
                {
                    return;
                }
                switch (layer.Type)
                {
                    case CommonEnums.CanvasLayers.BackgroundLayer:
                        BackgroundLayer.AddObject(drawobjects);
                        if (_undoBuffer.CanCapture)
                        {
                            IEnumerable<ContourErrorTool> ienumerable_ = drawobjects.OfType<ContourErrorTool>();
                            if (!ienumerable_.IsNullOrEmpty())
                            {
                                _undoBuffer.AddCommand(new UndoRedoAddErrorTool(layer, ienumerable_));
                            }
                        }
                        break;
                    default:
                        if (!method_8(layer))
                        {
                            CanvasLayers.Add(layer);
                        }
                        layer.AddObject(drawobjects);
                        if (_undoBuffer.CanCapture)
                        {
                            _undoBuffer.AddCommand(new UndoRedoAdd(layer, drawobjects));
                        }
                        break;
                    case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                        CrossHairLinesLayer.AddObject(drawobjects);
                        break;
                    case CommonEnums.CanvasLayers.DimensionLayer:
                        DimensionLayer.AddObject(drawobjects);
                        if (_undoBuffer.CanCapture)
                        {
                            _undoBuffer.AddCommand(new UndoRedoAddDimension(layer, drawobjects));
                        }
                        break;
                    case CommonEnums.CanvasLayers.ImageLayer:
                        ImageLayer.AddObject(drawobjects);
                        if (_undoBuffer.CanCapture)
                        {
                            _undoBuffer.AddCommand(new UndoRedoAddImage(layer, drawobjects));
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
            lock (this)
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
            drawObject.Move(offset);
            AddObject(drawObject);
        }

        public override void AddObject(List<IDrawObject> lstShapes)
        {
            lock (this)
            {
                ActiveLayer.AddObject(lstShapes);
            }
        }

        public override void DeleteObject(IDrawObject objShape)
        {
            lock (this)
            {
                if (objShape == null)
                {
                    return;
                }
                ICanvasLayer layer = objShape.ShapeParam.Layer;
                if (layer == null)
                {
                    return;
                }
                layer.DeleteObject(objShape);
                if (_undoBuffer.CanCapture)
                {
                    switch (layer.Type)
                    {
                        case CommonEnums.CanvasLayers.ImageLayer:
                            _undoBuffer.AddCommand(new UndoRedoRemoveImage(layer, objShape));
                            break;
                        case CommonEnums.CanvasLayers.ActiveLayer:
                        case CommonEnums.CanvasLayers.InActiveLayer:
                        case CommonEnums.CanvasLayers.DimensionLayer:
                            _undoBuffer.AddCommand(new UndoRedoRemove(layer, objShape));
                            break;
                    }
                }
            }
        }

        public override void DeleteObject(ICanvasLayer layer, IDrawObject drawobject)
        {
            lock (this)
            {
                if (drawobject == null)
                {
                    return;
                }
                layer.DeleteObject(drawobject);
                if (!_undoBuffer.CanCapture)
                {
                    return;
                }
                switch (layer.Type)
                {
                    case CommonEnums.CanvasLayers.BackgroundLayer:
                        if (drawobject is ContourErrorTool)
                        {
                            _undoBuffer.AddCommand(new UndoRedoRemoveErrorTool(layer, drawobject));
                        }
                        break;
                    case CommonEnums.CanvasLayers.ActiveLayer:
                    case CommonEnums.CanvasLayers.InActiveLayer:
                        _undoBuffer.AddCommand(new UndoRedoRemove(layer, drawobject));
                        break;
                    case CommonEnums.CanvasLayers.DimensionLayer:
                        _undoBuffer.AddCommand(new UndoRedoRemoveDimension(layer, drawobject));
                        break;
                    case CommonEnums.CanvasLayers.ImageLayer:
                        _undoBuffer.AddCommand(new UndoRedoRemoveImage(layer, drawobject));
                        break;
                    case CommonEnums.CanvasLayers.InformerLayer:
                    case CommonEnums.CanvasLayers.SnapPointLayer:
                    case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                        break;
                }
            }
        }

        public override void DeleteObjects(ICanvasLayer layer, IEnumerable<IDrawObject> drawingObjects)
        {
            lock (this)
            {
                if (layer == null || drawingObjects.IsNullOrEmpty())
                {
                    return;
                }
                layer.DeleteObjects(drawingObjects);
                if (!_undoBuffer.CanCapture)
                {
                    return;
                }
                switch (layer.Type)
                {
                    case CommonEnums.CanvasLayers.BackgroundLayer:
                        {
                            List<IDrawObject> list = drawingObjects.Where((IDrawObject idrawObject_1) => idrawObject_1 is ContourErrorTool).ToList();
                            _undoBuffer.AddCommand(new UndoRedoRemoveErrorTool(layer, list));
                            break;
                        }
                    case CommonEnums.CanvasLayers.ActiveLayer:
                    case CommonEnums.CanvasLayers.InActiveLayer:
                        _undoBuffer.AddCommand(new UndoRedoRemove(layer, drawingObjects.ToList()));
                        break;
                    case CommonEnums.CanvasLayers.DimensionLayer:
                        _undoBuffer.AddCommand(new UndoRedoRemoveDimension(layer, drawingObjects.ToList()));
                        break;
                    case CommonEnums.CanvasLayers.ImageLayer:
                        _undoBuffer.AddCommand(new UndoRedoRemoveImage(layer, drawingObjects.ToList()));
                        break;
                    case CommonEnums.CanvasLayers.InformerLayer:
                    case CommonEnums.CanvasLayers.SnapPointLayer:
                    case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                        break;
                }
            }
        }

        public override void DeleteObjects(IEnumerable<IDrawObject> lstObjShapes)
        {
            lock (this)
            {
                if (lstObjShapes.IsNullOrEmpty())
                {
                    return;
                }
                List<IDrawObject> list = new();
                List<IDrawObject> list2 = new();
                List<IDrawObject> list3 = new();
                List<IDrawObject> list4 = new();
                List<IDrawObject> list5 = new();
                List<IDrawObject> list6 = new();
                List<IDrawObject> list7 = new();
                List<IDrawObject> list8 = new();
                List<IDrawObject> list9 = new();
                foreach (IDrawObject lstObjShape in lstObjShapes)
                {
                    ICanvasLayer layer = lstObjShape.ShapeParam.Layer;
                    if (layer != null)
                    {
                        switch (layer.Type)
                        {
                            case CommonEnums.CanvasLayers.ActiveLayer:
                                list.Add(lstObjShape);
                                break;
                            case CommonEnums.CanvasLayers.BackgroundLayer:
                                list2.Add(lstObjShape);
                                break;
                            case CommonEnums.CanvasLayers.InformerLayer:
                                list3.Add(lstObjShape);
                                break;
                            case CommonEnums.CanvasLayers.InActiveLayer:
                                list4.Add(lstObjShape);
                                break;
                            case CommonEnums.CanvasLayers.SnapPointLayer:
                                list5.Add(lstObjShape);
                                break;
                            case CommonEnums.CanvasLayers.CrossHairLinesLayer:
                                list6.Add(lstObjShape);
                                break;
                            case CommonEnums.CanvasLayers.DimensionLayer:
                                list7.Add(lstObjShape);
                                break;
                            case CommonEnums.CanvasLayers.ImageLayer:
                                list8.Add(lstObjShape);
                                break;
                            case CommonEnums.CanvasLayers.TemporaryLayer:
                                list9.Add(lstObjShape);
                                break;
                        }
                    }
                }
                ICanvasLayer canvasLayer = method_0(list);
                ICanvasLayer canvasLayer2 = method_0(list2);
                method_0(list3);
                ICanvasLayer canvasLayer3 = method_0(list4);
                method_0(list5);
                method_0(list6);
                ICanvasLayer canvasLayer4 = method_0(list7);
                ICanvasLayer canvasLayer5 = method_0(list8);
                method_0(list9);
                if (_undoBuffer.CanCapture)
                {
                    if (canvasLayer != null)
                    {
                        _undoBuffer.AddCommand(new UndoRedoRemove(canvasLayer, list));
                    }
                    if (canvasLayer3 != null)
                    {
                        _undoBuffer.AddCommand(new UndoRedoRemove(canvasLayer3, list4));
                    }
                    if (canvasLayer2 != null)
                    {
                        _undoBuffer.AddCommand(new UndoRedoRemove(canvasLayer2, list2));
                    }
                    if (canvasLayer4 != null)
                    {
                        _undoBuffer.AddCommand(new UndoRedoRemove(canvasLayer4, list7));
                    }
                    if (canvasLayer5 != null)
                    {
                        _undoBuffer.AddCommand(new UndoRedoRemove(canvasLayer5, list8));
                    }
                }
            }
        }

        private ICanvasLayer method_0(List<IDrawObject> list_3)
        {
            IDrawObject drawObject = list_3.FirstOrDefault();
            if (drawObject != null)
            {
                ICanvasLayer layer = drawObject.ShapeParam.Layer;
                layer.DeleteObjects(list_3);
                return layer;
            }
            return null;
        }

        public override void DeleteSelectedObjects()
        {
            lock (this)
            {
                if (SelectedObjects.IsNullOrEmpty())
                {
                    return;
                }
                foreach (ICanvasLayer allCanvasLayer in AllCanvasLayers)
                {
                    allCanvasLayer.DeleteSelectedObjects(_undoBuffer);
                }
                method_10();
                method_11();
            }
        }

        public override void DeleteShapesWithLeadPoints(IEnumerable<IDrawObject> lstDrawObjs, IEnumerable<UndoRedoLeadPoint> lstLeads)
        {
            lock (this)
            {
                if (lstDrawObjs.Count() == 0)
                {
                    return;
                }
                bool flag = false;
                Dictionary<ICanvasLayer, List<IDrawObject>> dictionary = new();
                foreach (IDrawObject lstDrawObj in lstDrawObjs)
                {
                    foreach (ICanvasLayer canvasLayer in CanvasLayers)
                    {
                        if (canvasLayer.Objects.Contains(lstDrawObj))
                        {
                            canvasLayer.DeleteObject(lstDrawObj);
                            if (!dictionary.ContainsKey(canvasLayer))
                            {
                                dictionary.Add(canvasLayer, new List<IDrawObject> { lstDrawObj });
                            }
                            else
                            {
                                dictionary[canvasLayer].Add(lstDrawObj);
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
                if (flag && _undoBuffer.CanCapture)
                {
                    UndoRedoRemove iundoRedoBase_ = (lstLeads.Count() > 0) ? new UndoRedoRemove(dictionary, lstLeads.ToList()) : new UndoRedoRemove(dictionary);
                    _undoBuffer.AddCommand(iundoRedoBase_);
                }
                method_10();
            }
        }

        public override void DeleteAllObject(bool includeInformerlayer = true)
        {
            lock (this)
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
                method_10();
                if (_undoBuffer.CanCapture && ActiveLayer.Objects.Count() > 0)
                {
                    _undoBuffer.AddCommand(new UndoRedoRemove(ActiveLayer, ActiveLayer.Objects.ToList()));
                }
            }
        }

        public override void AddObjectToSelectedList(IDrawObject drawobject)
        {
            lock (this)
            {
                if (drawobject is not (IStaticObject or ContourErrorTool or ErrorTool) &&
                    !(ApplicationInfo.IsCad() && !drawobject.CanEditInCad) && !dictionary_0.ContainsKey(drawobject))
                {
                    dictionary_0[drawobject] = true;
                    drawobject.IsSelected = true;
                    drawobject.OnSelect();
                }
            }
        }

        public override void RemoveFromSelectedObjectList(IDrawObject drawobject)
        {
            lock (this)
            {
                drawobject.IsSelected = false;
                drawobject.OnDeSelect();
                dictionary_0.Remove(drawobject);
            }
        }

        public override void RemoveFromSelectedObjectList(List<IDrawObject> drawobject)
        {
            lock (this)
            {
                foreach (IDrawObject item in drawobject)
                {
                    item.IsSelected = false;
                    item.OnDeSelect();
                    dictionary_0.Remove(item);
                }
            }
        }

        public override void RemoveSelectedObjects()
        {
            lock (this)
            {
                foreach (IDrawObject selectedObject in SelectedObjects)
                {
                    selectedObject.IsSelected = false;
                    selectedObject.OnDeSelect();
                }
                method_10();
            }
        }

        public override void DeselectedAllShapes()
        {
            lock (this)
            {
                foreach (IDrawObject selectedObject in SelectedObjects)
                {
                    selectedObject.IsSelected = false;
                    selectedObject.OnDeSelect();
                }
                method_10();
                DeselectAllDimensions();
                DeselectAllImages();
                foreach (ICanvasLayer allCanvasLayer in AllCanvasLayers)
                {
                    if (allCanvasLayer.SelectedObjects.Count <= 0)
                    {
                        continue;
                    }
                    foreach (IDrawObject selectedObject2 in allCanvasLayer.SelectedObjects)
                    {
                        selectedObject2.IsSelected = false;
                    }
                    allCanvasLayer.ClearSelectedObjects();
                }
            }
        }

        public override void DeselectAllDimensions()
        {
            DimensionLayer.Objects.ToList().ForEach((IDrawObject idrawObject_1) =>
            {
                idrawObject_1.IsSelected = false;
            });
        }

        public override void DeselectAllImages()
        {
            ImageLayer.Objects.ToList().ForEach((IDrawObject idrawObject_1) =>
            {
                idrawObject_1.IsSelected = false;
                idrawObject_1.OnDeSelect();
            });
        }

        public bool IsObjectSelected(IDrawObject idrawObject_1)
        {
            return dictionary_0.ContainsKey(idrawObject_1);
        }

        public override void AddAllToSelectedObjectList()
        {
            lock (this)
            {
                method_10();
                foreach (IDrawObject @object in ActiveLayer.Objects)
                {
                    AddObjectToSelectedList(@object);
                }
                IDrawObject drawObject = BackgroundLayer.Objects.FirstOrDefault();
                if (drawObject != null && drawObject is CAMShapeTool)
                {
                    BackgroundLayer.DeleteAll();
                }
                else
                {
                    foreach (IDrawObject object2 in BackgroundLayer.Objects)
                    {
                        AddObjectToSelectedList(object2);
                    }
                }
                if (ImageLayer.Objects.IsNullOrEmpty())
                {
                    return;
                }
                foreach (IDrawObject object3 in ImageLayer.Objects)
                {
                    AddObjectToSelectedList(object3);
                }
            }
        }

        public override void DeleteSelectedObject(ICanvasLayer canvasLayer)
        {
            method_1(canvasLayer);
        }

        private void method_1(ICanvasLayer icanvasLayer_9)
        {
            lock (this)
            {
                if (!SelectedObjects.IsNullOrEmpty())
                {
                    icanvasLayer_9.DeleteSelectedObjects(_undoBuffer);
                    method_10();
                }
            }
        }

        public override void CopyObjects(UnitPoint offset, IEnumerable<IDrawObject> objects)
        {
            lock (this)
            {
                RemoveSelectedObjects();
                List<IDrawObject> list = new();
                foreach (IDrawObject item in objects.Select((IDrawObject idrawObject_1) => idrawObject_1.Clone()))
                {
                    list.Add(item);
                    item.Move(offset);
                    ((DrawingLayer)ActiveLayer).AddObject(item);
                    AddObjectToSelectedList(item);
                }
                if (_undoBuffer.CanCapture)
                {
                    _undoBuffer.AddCommand(new UndoRedoAdd(ActiveLayer, list));
                }
            }
        }

        public override void CopyObjectsForCopyCommand(IEnumerable<IDrawObject> objects)
        {
            lock (this)
            {
                RemoveSelectedObjects();
                List<IDrawObject> list = new();
                foreach (IDrawObject item in objects.Select((IDrawObject idrawObject_1) => idrawObject_1.Clone()))
                {
                    list.Add(item);
                    ((DrawingLayer)ActiveLayer).AddObject(item);
                    AddObjectToSelectedList(item);
                }
                if (DimensionUpdateHelper.IsAnyDimensionExistOnCanvas(InactiveLayer))
                {
                    DimensionUpdateHelper.UpdateCloneObjectsInMapping(list);
                }
                if (_undoBuffer.CanCapture)
                {
                    _undoBuffer.AddCommand(new UndoRedoAdd(ActiveLayer, list));
                }
            }
        }

        public override void CopyObjectsForCopyCommandCAM(IEnumerable<IDrawObject> objects)
        {
            lock (this)
            {
                RemoveSelectedObjects();
                List<IDrawObject> list = new();
                foreach (IDrawObject item in objects.Select((IDrawObject idrawObject_1) => idrawObject_1.Clone()))
                {
                    list.Add(item);
                    ((DrawingLayer)ActiveLayer).AddObject(item);
                    AddObjectToSelectedList(item);
                }
                if (DimensionUpdateHelper.IsAnyDimensionExistOnCanvas(InactiveLayer))
                {
                    List<IDrawObject> iDrawObjectsFromCamShape = DimensionUpdateHelper.GetIDrawObjectsFromCamShape(list.Cast<IDrawObject>().ToList());
                    DimensionUpdateHelper.UpdateAssociatedDrawingObjectIds(this, iDrawObjectsFromCamShape);
                }
                if (_undoBuffer.CanCapture)
                {
                    _undoBuffer.AddCommand(new UndoRedoAdd(ActiveLayer, list));
                }
            }
        }

        public override void MoveObjects(UnitPoint offset, IEnumerable<IDrawObject> objects)
        {
            lock (this)
            {
                if (_undoBuffer.CanCapture && !offset.IsEmpty)
                {
                    _undoBuffer.AddCommand(new UndoRedoMove(offset, objects));
                }
                foreach (IDrawObject @object in objects)
                {
                    @object.Move(offset);
                }
            }
        }

        public override void CommonCutObjects(UnitPoint offset, IEnumerable<IDrawObject> objects, IEnumerable<IDrawObject> commonObjectsConsider, IEnumerable<IDrawObject> commonObjectsIgnore, int oldGroupId, int newGroupId)
        {
            lock (this)
            {
                if (_undoBuffer.CanCapture && !offset.IsEmpty)
                {
                    _undoBuffer.AddCommand(new UndoRedoCommonCut(offset, objects, commonObjectsConsider, commonObjectsIgnore, oldGroupId, newGroupId));
                }
            }
        }

        public override void RectangularCommonCutObjects(IEnumerable<IDrawObject> objects)
        {
            lock (this)
            {
                RemoveSelectedObjects();
                List<IDrawObject> list = new();
                foreach (IDrawObject @object in objects)
                {
                    list.Add(@object);
                    ((DrawingLayer)ActiveLayer).AddObject(@object);
                }
                if (_undoBuffer.CanCapture)
                {
                    _undoBuffer.AddCommand(new UndoRedoAdd(ActiveLayer, list));
                }
            }
        }

        public override List<IDrawObject> GetHitObjects(ICanvas canvas, UnitPoint point)
        {
            return method_2(canvas, point);
        }

        private List<IDrawObject> method_2(ICanvas icanvas_0, UnitPoint unitPoint_0)
        {
            List<IDrawObject> list = new();
            foreach (ICanvasLayer hitObjectLayer in icanvas_0.DataModel.HitObjectLayers)
            {
                list.AddRange(GetHitObjectsQuick(icanvas_0, hitObjectLayer, unitPoint_0));
                if (list.Count > 0)
                {
                    return list;
                }
            }
            list.AddRange(GetHitObjectsQuick(icanvas_0, icanvas_0.DataModel.DimensionLayer, unitPoint_0));
            if (list.Count > 0)
            {
                return list;
            }
            list.AddRange(GetHitObjects(icanvas_0, icanvas_0.DataModel.ImageLayer, unitPoint_0));
            return list;
        }

        public override List<IDrawObject> GetHitObjects(ICanvas canvas, ICanvasLayer canvasLayer, UnitPoint point)
        {
            List<IDrawObject> list = new();
            if (!canvasLayer.Visible)
            {
                return list;
            }
            IEnumerable<IDrawObject> enumerable = canvasLayer.Type != CommonEnums.CanvasLayers.ActiveLayer || !(canvas is CadCanvas) ? canvasLayer.Objects : MouseHoverObjects;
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
            List<IDrawObject> list = new();
            if (layer.Visible && !layer.Objects.IsNullOrEmpty())
            {
                IEnumerable<IDrawObject> enumerable = (layer.Type != CommonEnums.CanvasLayers.ActiveLayer || !(canvas is CadCanvas)) ? method_3(point, layer, canvas.CoOrdinateSys.GetHitWidth()) : MouseHoverObjects;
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

        private List<IDrawObject> method_3(UnitPoint unitPoint_0, ICanvasLayer icanvasLayer_9, double double_0 = 0.0)
        {
            IEnumerable<RTreeNode> ienumerable_ = icanvasLayer_9.RTree.Search(unitPoint_0.XWhole, unitPoint_0.YWhole, double_0);
            return RTreeHelper.ExtractIDrawObjects(ienumerable_);
        }

        public override IEnumerable<IDrawObject> GetSelectedObjects(params CommonEnums.eShape[] objectTypesToExclude)
        {
            if (objectTypesToExclude.IsNullOrEmpty())
            {
                return SelectedObjects;
            }
            List<IDrawObject> list = new();
            using (IEnumerator<IDrawObject> enumerator = SelectedObjects.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CommonEnums.eShape, bool> func = null;
                    IDrawObject idrawObject_0 = enumerator.Current;
                    func = (CommonEnums.eShape eShape_0) => eShape_0 == idrawObject_0.ObjectType;
                    if (objectTypesToExclude.Any(func))
                    {
                        list.Add(idrawObject_0);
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

        public override IDrawObject GetHitObject(ICanvas canvas, IDrawObject currentObject, UnitPoint mousePoint)
        {
            if (!(canvas is CamCanvas))
            {
                return currentObject;
            }
            CamCanvas wPFCamCanvas = canvas as CamCanvas;
            if (!wPFCamCanvas.IsBevelEdgeSelectionModeOn)
            {
                return currentObject;
            }
            CAMShapeTool cAMShapeTool = currentObject as CAMShapeTool;
            if (!string.IsNullOrEmpty(wPFCamCanvas.CurrentBevelCamShapeId) && cAMShapeTool.UniqueID != wPFCamCanvas.CurrentBevelCamShapeId)
            {
                return null;
            }
            wPFCamCanvas.CurrentBevelCamShapeId = cAMShapeTool.UniqueID;
            foreach (IDrawObject drawingObject in cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
            {
                if (method_4(drawingObject) && drawingObject.PointInObject(wPFCamCanvas, mousePoint))
                {
                    return drawingObject;
                }
            }
            foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    if (method_4(drawingObject2) && drawingObject2.PointInObject(wPFCamCanvas, mousePoint))
                    {
                        return drawingObject2;
                    }
                }
            }
            return null;
        }

        private bool method_4(IDrawObject idrawObject_1)
        {
            if (idrawObject_1.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
            {
                return false;
            }
            return true;
        }

        public override List<IDrawObject> GetHitObjects(RectangleF selection)
        {
            return method_5(selection);
        }

        public override List<IDrawObject> GetHitObjects(RectangleF selection, CommonEnums.SelectionRectangleType selectionRectangleType, bool isSearchInnerEdgeInRange = false)
        {
            return method_5(selection, selectionRectangleType, isSearchInnerEdgeInRange);
        }

        private List<IDrawObject> method_5(RectangleF rectangleF_0, CommonEnums.SelectionRectangleType selectionRectangleType_0 = CommonEnums.SelectionRectangleType.LeftToRight, bool bool_0 = false)
        {
            List<IDrawObject> list = new();
            foreach (ICanvasLayer hitObjectLayer in HitObjectLayers)
            {
                List<IDrawObject> list2 = method_6(hitObjectLayer, rectangleF_0, selectionRectangleType_0, bool_0);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
            }
            return list;
        }

        private List<IDrawObject> method_6(ICanvasLayer icanvasLayer_9, RectangleF rectangleF_0, CommonEnums.SelectionRectangleType selectionRectangleType_0, bool bool_0)
        {
            List<IDrawObject> list = new();
            Envelope envelope_ = new(rectangleF_0.X, rectangleF_0.Y, rectangleF_0.Right, rectangleF_0.Bottom);
            IEnumerable<RTreeNode> enumerable = (selectionRectangleType_0 == CommonEnums.SelectionRectangleType.RightToLeft) ? icanvasLayer_9.RTree.SearchIntersectingOrContaining(envelope_, RTreeExternalSearchMethods.IsDrawObjectIntersectsWithEnvelope, bool_0) : icanvasLayer_9.RTree.SearchContaining(envelope_);
            if (!enumerable.IsNullOrEmpty())
            {
                foreach (RTreeNode item in enumerable)
                {
                    list.Add(item.Data);
                }
            }
            return list;
        }

        public override List<IDrawObject> GetHitObjectsWithOverlap(ICanvas canvas, UnitPoint point)
        {
            if (canvas.Type == CommonEnums.CanvasType.CAD)
            {
                return (from icanvasLayer_9 in canvas.DataModel.CanvasLayers.Take(1)
                        where icanvasLayer_9.Visible
                        from idrawObject_1 in icanvasLayer_9.Objects
                        select new Class2616<ICanvasLayer, IDrawObject>(icanvasLayer_9, idrawObject_1) into class2616_0
                        where class2616_0.drawobject.PointInObject(canvas, point)
                        select class2616_0.drawobject).ToList();
            }
            List<IDrawObject> list = new();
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
                        if (!(@object is CAMShapeTool))
                        {
                            continue;
                        }
                        CAMShapeTool cAMShapeTool = @object as CAMShapeTool;
                        if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.PointInObject(canvas, point))
                        {
                            list.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape);
                        }
                        if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.PointInObject(canvas, point))
                        {
                            list.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape);
                        }
                        foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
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
            lock (this)
            {
                WriteDrawing(filePath, GetDrawingForSave());
                _undoBuffer.Dirty = false;
            }
        }

        internal void SaveCopy(string filePath, List<IDrawObject> shapes = null)
        {
            lock (this)
            {
                WriteDrawing(filePath, shapes ?? GetDrawingForSave());
            }
        }

        private List<IDrawObject> GetDrawingForSave() =>
            DrawingObjects.Union(BackgroundLayer.Objects).Union(DimensionLayer.Objects).ToList();

        private static void WriteDrawing(string path, List<IDrawObject> objects)
        {
            if (objects.Any(IsInspectionMarker))
            {
                objects = objects.Where(shape => !IsInspectionMarker(shape)).ToList();
            }

            if (!Class2453.smethod_0(path).Save(objects, path))
            {
                throw new IOException(string.Format(CultureInfo.CurrentCulture,
                    LocalizedText.Get("Drawing.SaveFailed"), Path.GetFileName(path)));
            }
        }

        public override void Save(string filePath, List<IDrawObject> lstShapes)
        {
            lock (this)
            {
                WriteDrawing(filePath, lstShapes);
                _undoBuffer.Dirty = false;
            }
        }

        private static bool IsInspectionMarker(IDrawObject shape) =>
            shape is ContourErrorTool { InspectedSources: not null };

        public override List<IDrawObject> Open(string filePath)
        {
            lock (this)
            {
                return Class2453.smethod_0(filePath).Open(filePath);
            }
        }

        public override bool CanUndo()
        {
            return _undoBuffer.CanUndo;
        }

        public override bool DoUndo(ICanvas canvas)
        {
            return _undoBuffer.DoUndo(canvas);
        }

        public override bool CanRedo()
        {
            return _undoBuffer.CanRedo;
        }

        public override bool DoRedo(ICanvas canvas)
        {
            return _undoBuffer.DoRedo(canvas);
        }

        public override void SetUndoRedoEditedNode(string shapeId, int pointToEdit, UnitPoint originalPoint, UnitPoint movedPoint)
        {
            if (_undoBuffer.CanCapture && !originalPoint.IsEqual(movedPoint))
            {
                _undoBuffer.AddCommand(new UndoRedoNodeMove(shapeId, pointToEdit, originalPoint, movedPoint));
            }
        }

        public override void SetUndoRedoRotatedShapes(IEnumerable<string> lstShapeIds, double degree, UnitPoint referencePoint)
        {
            if (_undoBuffer.CanCapture && degree != 0.0)
            {
                _undoBuffer.AddCommand(new UndoRedoRotate(lstShapeIds, degree, referencePoint));
            }
        }

        public override void SetUndoRedoMirrorShapes(IEnumerable<string> lstShapeIds, CommonEnums.eFlipType flipType)
        {
            if (_undoBuffer.CanCapture && lstShapeIds.Count() > 0)
            {
                _undoBuffer.AddCommand(new UndoRedoMirror(lstShapeIds, flipType));
            }
        }

        public override void SetUndoRedoConnectPart(CAMShapeTool shape1, CAMShapeTool shape2, CAMShapeTool newConnectedShape, Dictionary<string, UndoRedoPartConnectionData> dicShapeWithCommonCutGroupId)
        {
            if (_undoBuffer.CanCapture)
            {
                _undoBuffer.AddCommand(new UndoRedoPartConnection(shape1, shape2, newConnectedShape, dicShapeWithCommonCutGroupId));
            }
        }

        private bool method_8(ICanvasLayer icanvasLayer_9)
        {
            return CanvasLayers.Exists((ICanvasLayer canvasLayer) => canvasLayer.Id == icanvasLayer_9.Id);
        }

        private int method_9(ICanvasLayer icanvasLayer_9)
        {
            if (icanvasLayer_9 == null)
            {
                return -1;
            }
            return CanvasLayers.IndexOf(CanvasLayers.FirstOrDefault((ICanvasLayer canvasLayer) => canvasLayer.Id == icanvasLayer_9.Id));
        }

        public override void ClearAllRTree()
        {
            AllCanvasLayers.ForEach((ICanvasLayer icanvasLayer_9) =>
            {
                icanvasLayer_9.ClearRTree();
            });
        }

        private void method_10()
        {
            dictionary_0 = new Dictionary<IDrawObject, bool>();
        }

        private void method_11()
        {
            list_2 = new List<IDrawObject>();
        }

        public override void SuspendRTreeUpdate()
        {
            AllCanvasLayers.ForEach((ICanvasLayer icanvasLayer_9) =>
            {
                icanvasLayer_9.SuspendRTreeUpdate();
            });
        }

        public override void ResumeRTreeUpdate()
        {
            AllCanvasLayers.ForEach((ICanvasLayer icanvasLayer_9) =>
            {
                icanvasLayer_9.ResumeRTreeUpdate();
            });
        }

        public override void UpdateRTree()
        {
            foreach (ICanvasLayer allCanvasLayer in AllCanvasLayers)
            {
                if (allCanvasLayer.RTree != null)
                {
                    allCanvasLayer.RTree.UpdateTree();
                }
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
