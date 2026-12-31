using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal abstract class IModel
    {
        private ICanvasLayer? activeLayer;

        private ICanvasLayer? informerLayer;

        private ICanvasLayer? backgroundLayer;

        private ICanvasLayer? inactiveLayer;

        private ICanvasLayer? snapPointLayer;

        private ICanvasLayer? crossHairLinesLayer;

        private ICanvasLayer? temporaryLayer;

        private ICanvasLayer? dimensionLayer;

        private ICanvasLayer? imageLayer;

        public IDrawObject? ObjectToEdit { get; set; }

        public List<IDrawObject> DrawingObjects
        {
            get
            {
                List<IDrawObject> list = [];
                foreach (ICanvasLayer canvasLayer in CanvasLayers)
                {
                    list.AddRange(canvasLayer.Objects);
                }
                return list;
            }
        }

        /// <summary>A copy of the shapes, which stays as it is while the drawing changes.</summary>
        public List<IDrawObject> ActiveDrawingObjects => [.. ActiveLayer.Objects];

        /// <summary>The number of shapes, without copying them.</summary>
        public int ActiveDrawingObjectCount => ActiveLayer.Objects.Count();

        public List<IDrawObject> InformerDrawingObjects => [.. InformerLayer.Objects];

        public List<ICanvasLayer> CanvasLayers { get; } = [];

        public List<ICanvasLayer> AllCanvasLayers { get; } = [];

        public List<ICanvasLayer> HitObjectLayers
        {
            get
            {
                List<ICanvasLayer> list = [InactiveLayer, .. CanvasLayers.Take(1), BackgroundLayer];
                return list;
            }
        }

        public ICanvasLayer ActiveLayer
        {
            get
            {
                if (activeLayer == null)
                {
                    if (CanvasLayers.Count > 0)
                    {
                        activeLayer = CanvasLayers[0];
                    }
                    else
                    {
                        activeLayer = new DrawingLayer(CommonEnums.CanvasLayers.ActiveLayer, isSelectable: true);
                        CanvasLayers.Add(activeLayer);
                        AllCanvasLayers.Add(activeLayer);
                    }
                }
                return activeLayer;
            }

            set => activeLayer = value;
        }

        public ICanvasLayer InformerLayer
        {
            get
            {
                if (informerLayer == null)
                {
                    if (CanvasLayers.Count > 1)
                    {
                        informerLayer = CanvasLayers[1];
                    }
                    else
                    {
                        informerLayer = new DrawingLayer(CommonEnums.CanvasLayers.InformerLayer, isSelectable: false);
                        _ = ActiveLayer;
                        CanvasLayers.Insert(1, informerLayer);
                        AllCanvasLayers.Add(informerLayer);
                    }
                }
                return informerLayer;
            }

            set => informerLayer = value;
        }

        public ICanvasLayer BackgroundLayer
        {
            get
            {
                if (backgroundLayer == null)
                {
                    backgroundLayer = new DrawingLayer(CommonEnums.CanvasLayers.BackgroundLayer, isSelectable: false);
                    AllCanvasLayers.Add(backgroundLayer);
                }
                return backgroundLayer;
            }

            set => backgroundLayer = value;
        }

        public ICanvasLayer InactiveLayer
        {
            get
            {
                if (inactiveLayer == null)
                {
                    inactiveLayer = new DrawingLayer(CommonEnums.CanvasLayers.InActiveLayer, isSelectable: false);
                    AllCanvasLayers.Add(inactiveLayer);
                }
                return inactiveLayer;
            }

            set => inactiveLayer = value;
        }

        public ICanvasLayer DimensionLayer
        {
            get
            {
                if (dimensionLayer == null)
                {
                    dimensionLayer = new DrawingLayer(CommonEnums.CanvasLayers.DimensionLayer, isSelectable: true);
                    AllCanvasLayers.Add(dimensionLayer);
                }
                return dimensionLayer;
            }

            set => dimensionLayer = value;
        }

        public ICanvasLayer ImageLayer
        {
            get
            {
                if (imageLayer == null)
                {
                    imageLayer = new DrawingLayer(CommonEnums.CanvasLayers.ImageLayer, isSelectable: false);
                    AllCanvasLayers.Add(imageLayer);
                }
                return imageLayer;
            }

            set => imageLayer = value;
        }

        public ICanvasLayer SnapPointLayer
        {
            get
            {
                if (snapPointLayer == null)
                {
                    snapPointLayer = new DrawingLayer(CommonEnums.CanvasLayers.SnapPointLayer, isSelectable: true);
                    AllCanvasLayers.Add(snapPointLayer);
                }
                return snapPointLayer;
            }

            set => snapPointLayer = value;
        }

        public ICanvasLayer CrossHairLinesLayer
        {
            get
            {
                if (crossHairLinesLayer == null)
                {
                    crossHairLinesLayer = new DrawingLayer(CommonEnums.CanvasLayers.CrossHairLinesLayer, isSelectable: false)
                    {
                        Visible = false
                    };
                    AllCanvasLayers.Add(crossHairLinesLayer);
                }
                return crossHairLinesLayer;
            }

            set => crossHairLinesLayer = value;
        }

        public ICanvasLayer TemporaryLayer
        {
            get
            {
                if (temporaryLayer == null)
                {
                    temporaryLayer = new DrawingLayer(CommonEnums.CanvasLayers.TemporaryLayer, isSelectable: false);
                    AllCanvasLayers.Add(temporaryLayer);
                }
                return temporaryLayer;
            }

            set => temporaryLayer = value;
        }

        public UndoRedoBuffer UndoRedoBuffer { get; private set; } = new();

        public abstract IEnumerable<IDrawObject> SelectedObjects { get; }

        public abstract IEnumerable<IDrawObject> MouseHoverObjects { get; }

        public abstract int SelectedCount { get; }

        public void Clear()
        {
            CanvasLayers.ForEach(canvasLayer =>
            {
                canvasLayer.DeleteAll();
            });
        }

        public void SetUndoRedoBuffer(UndoRedoBuffer undoRedoBuffer)
        {
            ArgumentNullException.ThrowIfNull(undoRedoBuffer);
            UndoRedoBuffer = undoRedoBuffer;
        }

        public abstract void Insert(ICanvasLayer layer, int index, IDrawObject drawObject, bool isSilent = false);

        public abstract void Insert(int index, IDrawObject drawObject);

        public abstract void InsertSilently(int index, IDrawObject drawObject);

        public abstract void RemoveAt(ICanvasLayer layer, int index, bool isSilent = false);

        public abstract void RemoveAt(int index);

        public abstract void RemoveAtSilently(int index);

        public abstract void AddObject(ICanvasLayer layer, IDrawObject drawobject);

        public abstract void AddObjects(IReadOnlyList<IDrawObject>? drawObjects);

        public abstract void AddObjects(ICanvasLayer layer, IReadOnlyList<IDrawObject>? drawobjects);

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

        public abstract void RemoveFromSelectedObjectList(IEnumerable<IDrawObject> drawobject);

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

        public abstract void AddObject(IReadOnlyList<IDrawObject>? lstShapes);

        public abstract void Save(string filePath);

        public abstract void Save(string filePath, List<IDrawObject> lstShapes);

        public abstract List<IDrawObject> Open(string filePath);

        public abstract List<IDrawObject> GetHitObjects(RectangleF selection);

        public abstract List<IDrawObject> GetHitObjects(RectangleF selection, CommonEnums.SelectionRectangleType selectionRectangleType, bool isSearchInnerEdgeInRange = false);

        public abstract List<IDrawObject> GetHitObjects(ICanvas canvas, UnitPoint point);

        public abstract List<IDrawObject> GetHitObjects(ICanvas canvas, ICanvasLayer canvasLayer, UnitPoint point);

        public abstract List<IDrawObject> GetHitObjectsQuick(ICanvas canvas, ICanvasLayer layer, UnitPoint point);

        public abstract IDrawObject? GetHitObject(ICanvas canvas, IDrawObject currentObject, UnitPoint mousePoint);

        public abstract List<IDrawObject> GetHitObjectsWithOverlap(ICanvas canvas, UnitPoint point);

        public abstract IEnumerable<IDrawObject> GetSelectedObjects(params CommonEnums.EShape[] objectTypesToExclude);

        public abstract bool CanUndo();

        public abstract bool CanRedo();

        public abstract bool DoUndo(ICanvas canvas);

        public abstract bool DoRedo(ICanvas canvas);

        public abstract void SetUndoRedoEditedNode(string shapeId, int pointToEdit, UnitPoint originalPoint, UnitPoint movedPoint);

        public abstract void SetUndoRedoRotatedShapes(IEnumerable<string> lstShapeIds, double degree, UnitPoint referencePoint);

        public abstract void SetUndoRedoMirrorShapes(IEnumerable<string> lstShapeIds, CommonEnums.EFlipType flipType);

        public abstract void SetUndoRedoConnectPart(CAMShapeTool shape, CAMShapeTool otherShape, CAMShapeTool newConnectedShape, Dictionary<string, UndoRedoPartConnectionData> dicShapeWithCommonCutGroupId);

        public abstract void DeselectedAllShapes();

        public abstract void DeselectAllDimensions();

        public abstract void DeselectAllImages();

        public abstract void ClearTemporaryLayer();

        public abstract void ClearAllRTree();

        public abstract void SuspendRTreeUpdate();

        public abstract void ResumeRTreeUpdate();

        public abstract void UpdateRTree();

        public ICanvasLayer? GetLayer(CommonEnums.CanvasLayers canvasLayers)
        {
            return canvasLayers switch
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
