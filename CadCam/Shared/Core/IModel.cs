using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public abstract class IModel
    {
        private List<ICanvasLayer> list_0 = new();

        private List<ICanvasLayer> list_1 = new();

        private ICanvasLayer icanvasLayer_0;

        private ICanvasLayer icanvasLayer_1;

        private ICanvasLayer icanvasLayer_2;

        private ICanvasLayer icanvasLayer_3;

        private ICanvasLayer icanvasLayer_4;

        private ICanvasLayer icanvasLayer_5;

        private ICanvasLayer icanvasLayer_6;

        private ICanvasLayer icanvasLayer_7;

        private ICanvasLayer icanvasLayer_8;

        private IDrawObject idrawObject_0;

        protected UndoRedoBuffer _undoBuffer = new();

        public IDrawObject ObjectToEdit
        {
            get
            {
                return idrawObject_0;
            }
            set
            {
                idrawObject_0 = value;
            }
        }

        public List<IDrawObject> DrawingObjects
        {
            get
            {
                List<IDrawObject> list = new();
                foreach (ICanvasLayer canvasLayer in CanvasLayers)
                {
                    list.AddRange(canvasLayer.Objects);
                }
                return list;
            }
        }

        public List<IDrawObject> ActiveDrawingObjects => ActiveLayer.Objects.ToList();

        public List<IDrawObject> InformerDrawingObjects => InformerLayer.Objects.ToList();

        public List<ICanvasLayer> CanvasLayers => list_0;

        public List<ICanvasLayer> AllCanvasLayers => list_1;

        public List<ICanvasLayer> HitObjectLayers
        {
            get
            {
                List<ICanvasLayer> list = new();
                list.Add(InactiveLayer);
                list.AddRange(list_0.Take(1));
                list.Add(BackgroundLayer);
                return list;
            }
        }

        public ICanvasLayer ActiveLayer
        {
            get
            {
                if (icanvasLayer_0 == null)
                {
                    if (CanvasLayers.Count > 0)
                    {
                        icanvasLayer_0 = CanvasLayers[0];
                    }
                    else
                    {
                        icanvasLayer_0 = new DrawingLayer(CommonEnums.CanvasLayers.ActiveLayer, bool_0: true);
                        CanvasLayers.Add(icanvasLayer_0);
                        list_1.Add(icanvasLayer_0);
                    }
                }
                return icanvasLayer_0;
            }
            set
            {
                icanvasLayer_0 = value;
            }
        }

        public ICanvasLayer InformerLayer
        {
            get
            {
                if (icanvasLayer_1 == null)
                {
                    if (CanvasLayers.Count > 1)
                    {
                        icanvasLayer_1 = CanvasLayers[1];
                    }
                    else
                    {
                        icanvasLayer_1 = new DrawingLayer(CommonEnums.CanvasLayers.InformerLayer, bool_0: false);
                        if (ActiveLayer != null)
                        {
                            CanvasLayers.Insert(1, icanvasLayer_1);
                        }
                        list_1.Add(icanvasLayer_1);
                    }
                }
                return icanvasLayer_1;
            }
            set
            {
                icanvasLayer_1 = value;
            }
        }

        public ICanvasLayer BackgroundLayer
        {
            get
            {
                if (icanvasLayer_2 == null)
                {
                    icanvasLayer_2 = new DrawingLayer(CommonEnums.CanvasLayers.BackgroundLayer, bool_0: false);
                    list_1.Add(icanvasLayer_2);
                }
                return icanvasLayer_2;
            }
            set
            {
                icanvasLayer_2 = value;
            }
        }

        public ICanvasLayer InactiveLayer
        {
            get
            {
                if (icanvasLayer_3 == null)
                {
                    icanvasLayer_3 = new DrawingLayer(CommonEnums.CanvasLayers.InActiveLayer, bool_0: false);
                    list_1.Add(icanvasLayer_3);
                }
                return icanvasLayer_3;
            }
            set
            {
                icanvasLayer_3 = value;
            }
        }

        public ICanvasLayer DimensionLayer
        {
            get
            {
                if (icanvasLayer_7 == null)
                {
                    icanvasLayer_7 = new DrawingLayer(CommonEnums.CanvasLayers.DimensionLayer, bool_0: true);
                    list_1.Add(icanvasLayer_7);
                }
                return icanvasLayer_7;
            }
            set
            {
                icanvasLayer_7 = value;
            }
        }

        public ICanvasLayer ImageLayer
        {
            get
            {
                if (icanvasLayer_8 == null)
                {
                    icanvasLayer_8 = new DrawingLayer(CommonEnums.CanvasLayers.ImageLayer, bool_0: false);
                    list_1.Add(icanvasLayer_8);
                }
                return icanvasLayer_8;
            }
            set
            {
                icanvasLayer_8 = value;
            }
        }

        public ICanvasLayer SnapPointLayer
        {
            get
            {
                if (icanvasLayer_4 == null)
                {
                    icanvasLayer_4 = new DrawingLayer(CommonEnums.CanvasLayers.SnapPointLayer, bool_0: true);
                    list_1.Add(icanvasLayer_4);
                }
                return icanvasLayer_4;
            }
            set
            {
                icanvasLayer_4 = value;
            }
        }

        public ICanvasLayer CrossHairLinesLayer
        {
            get
            {
                if (icanvasLayer_5 == null)
                {
                    icanvasLayer_5 = new DrawingLayer(CommonEnums.CanvasLayers.CrossHairLinesLayer, bool_0: false)
                    {
                        Visible = false
                    };
                    list_1.Add(icanvasLayer_5);
                }
                return icanvasLayer_5;
            }
            set
            {
                icanvasLayer_5 = value;
            }
        }

        public ICanvasLayer TemporaryLayer
        {
            get
            {
                if (icanvasLayer_6 == null)
                {
                    icanvasLayer_6 = new DrawingLayer(CommonEnums.CanvasLayers.TemporaryLayer, bool_0: false);
                    list_1.Add(icanvasLayer_6);
                }
                return icanvasLayer_6;
            }
            set
            {
                icanvasLayer_6 = value;
            }
        }

        public UndoRedoBuffer UndoRedoBuffer => _undoBuffer;

        public abstract IEnumerable<IDrawObject> SelectedObjects { get; }

        public abstract IEnumerable<IDrawObject> MouseHoverObjects { get; }

        public abstract int SelectedCount { get; }

        public void Clear()
        {
            CanvasLayers.ForEach((ICanvasLayer icanvasLayer_9) =>
            {
                icanvasLayer_9.DeleteAll();
            });
        }

        public void SetUndoRedoBuffer(UndoRedoBuffer undoRedoBuffer_0)
        {
            _undoBuffer = undoRedoBuffer_0;
        }

        public abstract void Insert(ICanvasLayer layer, int index, IDrawObject drawObject, bool isSilent = false);

        public abstract void Insert(int index, IDrawObject drawObject);

        public abstract void InsertSilently(int index, IDrawObject drawObject);

        public abstract void RemoveAt(ICanvasLayer layer, int index, bool isSilent = false);

        public abstract void RemoveAt(int index);

        public abstract void RemoveAtSilently(int index);

        public abstract void AddObject(ICanvasLayer layer, IDrawObject drawobject);

        public abstract void AddObjects(List<IDrawObject> drawObjects);

        public abstract void AddObjects(ICanvasLayer layer, List<IDrawObject> drawobjects);

        public abstract void DeleteSelectedObject(ICanvasLayer canvasLayer);

        public abstract void DeleteSelectedObjects();

        public abstract void DeleteShapesWithLeadPoints(IEnumerable<IDrawObject> lstDrawObjs, IEnumerable<UndoRedoLeadPoint> lstLeads);

        public abstract void MoveObjects(UnitPoint offset, IEnumerable<IDrawObject> objects);

        public abstract void CommonCutObjects(UnitPoint offset, IEnumerable<IDrawObject> objects, IEnumerable<IDrawObject> commonObjectsConsider, IEnumerable<IDrawObject> commonObjectsIgnore, int oldGroupId, int newGroupId);

        public abstract void RectangularCommonCutObjects(IEnumerable<IDrawObject> objects);

        public abstract void CopyObjects(UnitPoint offset, IEnumerable<IDrawObject> objects);

        public abstract void CopyObjectsForCopyCommand(IEnumerable<IDrawObject> objects);

        public abstract void CopyObjectsForCopyCommandCAM(IEnumerable<IDrawObject> objects);

        public abstract void AddObjectToSelectedList(IDrawObject drawobject);

        public abstract void RemoveFromSelectedObjectList(IDrawObject drawobject);

        public abstract void RemoveFromSelectedObjectList(List<IDrawObject> drawobject);

        public abstract void AddToMouseHoverList(IDrawObject drawobject);

        public abstract void ClearMouseHoverList();

        public abstract void RemoveSelectedObjects();

        public abstract void AddAllToSelectedObjectList();

        public abstract void DeleteAllObject(bool includeInformerlayer = true);

        public abstract void DeleteObject(IDrawObject objShape);

        public abstract void DeleteObject(ICanvasLayer layer, IDrawObject drawobject);

        public abstract void DeleteObjects(ICanvasLayer layer, IEnumerable<IDrawObject> drawingObjects);

        public abstract void DeleteObjects(IEnumerable<IDrawObject> lstObjShapes);

        public abstract void AddObject(IDrawObject drawObject);

        public abstract void AddObject(IDrawObject drawObject, UnitPoint offset);

        public abstract void AddObject(List<IDrawObject> lstShapes);

        public abstract void Save(string filePath);

        public abstract void Save(string filePath, List<IDrawObject> lstShapes);

        public abstract List<IDrawObject> Open(string filePath);

        public abstract List<IDrawObject> GetHitObjects(RectangleF selection);

        public abstract List<IDrawObject> GetHitObjects(RectangleF selection, CommonEnums.SelectionRectangleType selectionRectangleType, bool isSearchInnerEdgeInRange = false);

        public abstract List<IDrawObject> GetHitObjects(ICanvas canvas, UnitPoint point);

        public abstract List<IDrawObject> GetHitObjects(ICanvas canvas, ICanvasLayer canvasLayer, UnitPoint point);

        public abstract List<IDrawObject> GetHitObjectsQuick(ICanvas canvas, ICanvasLayer layer, UnitPoint point);

        public abstract IDrawObject GetHitObject(ICanvas canvas, IDrawObject currentObject, UnitPoint mousePoint);

        public abstract List<IDrawObject> GetHitObjectsWithOverlap(ICanvas canvas, UnitPoint point);

        public abstract IEnumerable<IDrawObject> GetSelectedObjects(params CommonEnums.eShape[] objectTypesToExclude);

        public abstract bool CanUndo();

        public abstract bool CanRedo();

        public abstract bool DoUndo(ICanvas canvas);

        public abstract bool DoRedo(ICanvas canvas);

        public abstract void SetUndoRedoEditedNode(string shapeId, int pointToEdit, UnitPoint originalPoint, UnitPoint movedPoint);

        public abstract void SetUndoRedoRotatedShapes(IEnumerable<string> lstShapeIds, double degree, UnitPoint referencePoint);

        public abstract void SetUndoRedoMirrorShapes(IEnumerable<string> lstShapeIds, CommonEnums.eFlipType flipType);

        public abstract void SetUndoRedoConnectPart(CAMShapeTool shape1, CAMShapeTool shape2, CAMShapeTool newConnectedShape, Dictionary<string, UndoRedoPartConnectionData> dicShapeWithCommonCutGroupId);

        public abstract void DeselectedAllShapes();

        public abstract void DeselectAllDimensions();

        public abstract void DeselectAllImages();

        public abstract void ClearTemporaryLayer();

        public abstract void ClearAllRTree();

        public abstract void SuspendRTreeUpdate();

        public abstract void ResumeRTreeUpdate();

        public abstract void UpdateRTree();

        public ICanvasLayer GetLayer(CommonEnums.CanvasLayers canvasLayers_0)
        {
            return canvasLayers_0 switch
            {
                CommonEnums.CanvasLayers.ActiveLayer => ActiveLayer,
                CommonEnums.CanvasLayers.BackgroundLayer => BackgroundLayer,
                CommonEnums.CanvasLayers.InformerLayer => InformerLayer,
                CommonEnums.CanvasLayers.InActiveLayer => InactiveLayer,
                CommonEnums.CanvasLayers.SnapPointLayer => SnapPointLayer,
                CommonEnums.CanvasLayers.CrossHairLinesLayer => CrossHairLinesLayer,
                CommonEnums.CanvasLayers.DimensionLayer => DimensionLayer,
                CommonEnums.CanvasLayers.ImageLayer => ImageLayer,
                CommonEnums.CanvasLayers.TemporaryLayer => TemporaryLayer,
                _ => null,
            };
        }

        public abstract void SetLayerGeometryUpdateRequired(bool updateRequired);

        public abstract void UpdateAllLayerGeometries();

    }
}
