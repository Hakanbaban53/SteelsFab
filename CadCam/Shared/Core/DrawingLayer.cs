using ProtoBuf;
using SteelsCAM.CadCam.Shared.ImportExport;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SteelsCAM.CadCam.Shared.Core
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
            Method_1(drawObject);
            Method5(drawObject);
            IsDirty = true;
        }

        public void RemoveAt(int index)
        {
            IDrawObject drawObject = mlstIdrawObjects[index];
            mlstIdrawObjects.RemoveAt(index);
            Method3(drawObject);
            Method7(drawObject);
            ClearDrawingObjectLayerReference(drawObject);
            _ = SelectedObjects.Remove(drawObject);
            IsDirty = true;
        }

        public void AddObject(IDrawObject drawobject)
        {
            mlstIdrawObjects.Add(drawobject);
            ArgumentNullException.ThrowIfNull(drawobject);
            drawobject.ShapeParam.Layer = this;
            Method_1(drawobject);
            Method5(drawobject);
            IsDirty = true;
        }

        public void AddObject(IReadOnlyList<IDrawObject>? lstDrawObject)
        {
            if (lstDrawObject.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in lstDrawObject)
            {
                mlstIdrawObjects.Add(item);
                item.ShapeParam.Layer = this;
                Method5(item);
            }
            Method2(lstDrawObject);
            IsDirty = true;
        }

        public void DeleteObject(IDrawObject? drawobject)
        {
            if (drawobject != null)
            {
                Method7(drawobject);
                Method3(drawobject);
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
                Method8(removed);
                Method4([.. removed]);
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
            Method8(SelectedObjects);
            Method4([.. SelectedObjects]);
            ClearDrawingObjectsLayerReference(SelectedObjects);
            _ = mlstIdrawObjects.RemoveAll(idrawObject_0 => idrawObject_0.IsSelected);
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
                Method9();
            }
        }

        public void DeleteAll()
        {
            ClearRTree();
            Method9();
            mlstIdrawObjects = [];
            GuideObjects = [];
            ClearSelectedObjects();
            IsDirty = true;
        }

        public static void ClearDrawingObjectsLayerReference(IEnumerable<IDrawObject> ienumerable0)
        {
            ArgumentNullException.ThrowIfNull(ienumerable0);
            foreach (IDrawObject item in ienumerable0)
            {
                ClearDrawingObjectLayerReference(item);
            }
        }

        public static void ClearDrawingObjectLayerReference(IDrawObject? idrawObject0)
        {
            if (idrawObject0 != null)
            {
                idrawObject0.ShapeParam.Layer = null;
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

        private void Method_1(IDrawObject idrawObject_0)
        {
            if (_CanUpdate)
            {
                RTree.Insert(new RTreeNode(idrawObject_0, idrawObject_0.GetEnvelope()));
            }
        }

        private void Method2(IReadOnlyList<IDrawObject> list_0)
        {
            if (_CanUpdate)
            {
                int count = list_0.Count;
                RTreeNode[] rtreeNode_0 = new RTreeNode[count];
                _ = Parallel.For(0, count, int_0 =>
                {
                    IDrawObject drawObject = list_0[int_0];
                    Envelope envelope = drawObject.GetEnvelope();
                    RTreeNode rTreeNode = new(drawObject, envelope);
                    rtreeNode_0[int_0] = rTreeNode;
                });
                RTree.Insert(rtreeNode_0);
            }
        }

        private void Method3(IDrawObject idrawObject_0)
        {
            if (_CanUpdate)
            {
                RTree.Remove(idrawObject_0);
            }
        }

        private void Method4(List<IDrawObject> list_0)
        {
            if (_CanUpdate)
            {
                if (Objects.Count() == list_0.Count)
                {
                    ClearRTree();
                }
                else
                {
                    RTree.Remove(list_0);
                }
            }
        }

        private void Method5(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.IsSelected && !SelectedObjects.Contains(idrawObject_0))
            {
                _ = SelectedObjects.Add(idrawObject_0);
            }
        }

        private void Method7(IDrawObject idrawObject_0)
        {
            LayerGeometry?.DeleteDrawObject(idrawObject_0);
        }

        private void Method8(IEnumerable<IDrawObject> ienumerable_0)
        {
            if (LayerGeometry == null)
            {
                return;
            }
            foreach (IDrawObject item in ienumerable_0)
            {
                LayerGeometry.DeleteDrawObject(item, createOrUpdateGeometry: false);
            }
            LayerGeometry.CreateOrUpdateGeometry();
        }

        private void Method9()
        {
            LayerGeometry?.Clear();
        }

    }
}
