using ProtoBuf;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class DrawingLayer : ICanvasLayer
    {
        [field: ProtoMember(10)]
        [LegacyName("_isSelectionDirty")]
        public bool IsSelectionDirty { get; set; }

        [field: ProtoMember(12, AsReference = true)]
        [LegacyName("_guideObjects")]
        public List<IDrawObject> GuideObjects { get; private set; } = [];

        [field: NonSerialized]
        [LegacyName("_RTree")]
        public RTree RTree { get; private set; } = new();

        [field: NonSerialized]
        [LegacyName("_LayerGeometry")]
        public LayerGeometryBase? LayerGeometry { get; set; }

        [field: ProtoMember(7, AsReference = true)]
        [LegacyName("_SelectedObjects")]
        public HashSet<IDrawObject> SelectedObjects { get; private set; } = [];

        public void AddGuideObject(IDrawObject guideObject)
        {
            GuideObjects.Add(guideObject);
        }

        public void DeleteGuideObject(IDrawObject guideObject)
        {
            _ = GuideObjects.Remove(guideObject);
        }

        public void Insert(int index, IDrawObject drawObject)
        {
            mlstIdrawObjects.Insert(index, drawObject);
            ArgumentNullException.ThrowIfNull(drawObject);
            drawObject.ShapeParam.Layer = this;
            AddToTree(drawObject);
            TrackSelection(drawObject);
            IsDirty = true;
        }

        public void RemoveAt(int index)
        {
            IDrawObject drawObject = mlstIdrawObjects[index];
            mlstIdrawObjects.RemoveAt(index);
            RemoveFromTree(drawObject);
            RemoveGeometry(drawObject);
            ClearDrawingObjectLayerReference(drawObject);
            _ = SelectedObjects.Remove(drawObject);
            IsDirty = true;
        }

        public void AddObject(IDrawObject drawobject)
        {
            mlstIdrawObjects.Add(drawobject);
            ArgumentNullException.ThrowIfNull(drawobject);
            drawobject.ShapeParam.Layer = this;
            AddToTree(drawobject);
            TrackSelection(drawobject);
            IsDirty = true;
        }

        public void AddObject(IReadOnlyList<IDrawObject>? drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in drawObjects)
            {
                mlstIdrawObjects.Add(item);
                item.ShapeParam.Layer = this;
                TrackSelection(item);
            }
            AddAllToTree(drawObjects);
            IsDirty = true;
        }

        public void DeleteObject(IDrawObject? drawobject)
        {
            if (drawobject != null)
            {
                RemoveGeometry(drawobject);
                RemoveFromTree(drawobject);
                ClearDrawingObjectLayerReference(drawobject);
                _ = mlstIdrawObjects.Remove(drawobject);
                _ = SelectedObjects.Remove(drawobject);
                IsDirty = true;
            }
        }

        public void DeleteObjects(IEnumerable<IDrawObject>? drawobjects)
        {
            if (drawobjects == null)
            {
                return;
            }
            List<IDrawObject> removed = [.. drawobjects];
            if (removed.Count != 0)
            {
                if (removed.Count == 1)
                {
                    DeleteObject(removed[0]);
                    return;
                }
                RemoveGeometries(removed);
                RemoveAllFromTree([.. removed]);
                ClearDrawingObjectsLayerReference(removed);
                mlstIdrawObjects = [.. mlstIdrawObjects.Except(removed)];
                SelectedObjects = [.. SelectedObjects.Except(removed)];
                IsDirty = true;
            }
        }

        public void DeleteSelectedObjects(UndoRedoBuffer undoRedoBuffer)
        {
            if (SelectedObjects.IsNullOrEmpty())
            {
                return;
            }
            RemoveGeometries(SelectedObjects);
            RemoveAllFromTree([.. SelectedObjects]);
            ClearDrawingObjectsLayerReference(SelectedObjects);
            _ = mlstIdrawObjects.RemoveAll(drawObject => drawObject.IsSelected);
            ArgumentNullException.ThrowIfNull(undoRedoBuffer);
            if (undoRedoBuffer.CanCapture)
            {
                switch (Type)
                {
                    case CommonEnums.CanvasLayers.ImageLayer:
                        undoRedoBuffer.AddCommand(new UndoRedoRemoveImage(this, [.. SelectedObjects]));
                        break;
                    case CommonEnums.CanvasLayers.ActiveLayer:
                    case CommonEnums.CanvasLayers.InActiveLayer:
                    case CommonEnums.CanvasLayers.DimensionLayer:
                        undoRedoBuffer.AddCommand(new UndoRedoRemove(this, [.. SelectedObjects]));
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
            ClearSelectedObjects();
            IsDirty = true;
            if (!Objects.Any())
            {
                ClearGeometry();
            }
        }

        public void DeleteAll()
        {
            ClearRTree();
            ClearGeometry();
            mlstIdrawObjects = [];
            GuideObjects = [];
            ClearSelectedObjects();
            IsDirty = true;
        }

        public static void ClearDrawingObjectsLayerReference(IEnumerable<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
            {
                ClearDrawingObjectLayerReference(item);
            }
        }

        public static void ClearDrawingObjectLayerReference(IDrawObject? drawObject)
        {
            if (drawObject != null)
            {
                drawObject.ShapeParam.Layer = null;
            }
        }

        public void ClearRTree()
        {
            if (_CanUpdate)
            {
                if (RTree == null)
                {
                    RTree = new RTree();
                }
                else
                {
                    RTree.Clear();
                }
            }
        }

        public void SuspendRTreeUpdate()
        {
            if (_CanSuspendResumeRTreeUpdate)
            {
                _CanUpdate = false;
            }
        }

        public void ResumeRTreeUpdate()
        {
            if (_CanSuspendResumeRTreeUpdate)
            {
                _CanUpdate = true;
            }
        }

        public void ClearSelectedObjects()
        {
            SelectedObjects = [];
            GuideObjects = [];
        }

        private void AddToTree(IDrawObject drawObject)
        {
            if (_CanUpdate)
            {
                RTree.Insert(new RTreeNode(drawObject, drawObject.GetEnvelope()));
            }
        }

        private void AddAllToTree(IReadOnlyList<IDrawObject> drawObjects)
        {
            if (_CanUpdate)
            {
                int count = drawObjects.Count;
                RTreeNode[] nodes = new RTreeNode[count];
                _ = Parallel.For(0, count, index =>
                {
                    IDrawObject drawObject = drawObjects[index];
                    Envelope envelope = drawObject.GetEnvelope();
                    RTreeNode rTreeNode = new(drawObject, envelope);
                    nodes[index] = rTreeNode;
                });
                RTree.Insert(nodes);
            }
        }

        private void RemoveFromTree(IDrawObject drawObject)
        {
            if (_CanUpdate)
            {
                RTree.Remove(drawObject);
            }
        }

        private void RemoveAllFromTree(List<IDrawObject> drawObjects)
        {
            if (_CanUpdate)
            {
                if (Objects.Count() == drawObjects.Count)
                {
                    ClearRTree();
                }
                else
                {
                    RTree.Remove(drawObjects);
                }
            }
        }

        private void TrackSelection(IDrawObject drawObject)
        {
            if (drawObject.IsSelected && !SelectedObjects.Contains(drawObject))
            {
                _ = SelectedObjects.Add(drawObject);
            }
        }

        private void RemoveGeometry(IDrawObject drawObject)
        {
            LayerGeometry?.DeleteDrawObject(drawObject);
        }

        private void RemoveGeometries(IEnumerable<IDrawObject> drawObjects)
        {
            if (LayerGeometry == null)
            {
                return;
            }
            foreach (IDrawObject item in drawObjects)
            {
                LayerGeometry.DeleteDrawObject(item, createOrUpdateGeometry: false);
            }
            LayerGeometry.CreateOrUpdateGeometry();
        }

        private void ClearGeometry()
        {
            LayerGeometry?.Clear();
        }

    }
}
