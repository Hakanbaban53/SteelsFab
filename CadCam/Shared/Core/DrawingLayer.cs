using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsCAM.CadCam.UndoRedo;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class DrawingLayer : ICanvasLayer
    {
        [NonSerialized]
        private RTree _RTree;

        [NonSerialized]
        private LayerGeometryBase _LayerGeometry;

        public bool IsSelectionDirty
        {
            get
            {
                return _isSelectionDirty;
            }
            set
            {
                _isSelectionDirty = value;
            }
        }

        public List<IDrawObject> GuideObjects => _guideObjects;

        public RTree RTree => _RTree;

        public LayerGeometryBase LayerGeometry
        {
            get
            {
                return _LayerGeometry;
            }
            set
            {
                _LayerGeometry = value;
            }
        }

        public HashSet<IDrawObject> SelectedObjects => _SelectedObjects;

        public void AddGuideObject(IDrawObject guideObject)
        {
            _guideObjects.Add(guideObject);
        }

        public void DeleteGuideObject(IDrawObject guideObject)
        {
            _guideObjects.Remove(guideObject);
        }

        public void Insert(int index, IDrawObject drawObject)
        {
            mlstIdrawObjects.Insert(index, drawObject);
            drawObject.ShapeParam.Layer = this;
            method_1(drawObject);
            method_5(drawObject);
            _IsDirty = true;
        }

        public void RemoveAt(int index)
        {
            IDrawObject drawObject = mlstIdrawObjects[index];
            mlstIdrawObjects.RemoveAt(index);
            method_3(drawObject);
            method_7(drawObject);
            ClearDrawingObjectLayerReference(drawObject);
            _SelectedObjects.Remove(drawObject);
            _IsDirty = true;
        }

        public void AddObject(IDrawObject drawobject)
        {
            mlstIdrawObjects.Add(drawobject);
            drawobject.ShapeParam.Layer = this;
            method_1(drawobject);
            method_5(drawobject);
            _IsDirty = true;
        }

        public void AddObject(List<IDrawObject> lstDrawObject)
        {
            if (lstDrawObject.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject item in lstDrawObject)
            {
                mlstIdrawObjects.Add(item);
                item.ShapeParam.Layer = this;
                method_5(item);
            }
            method_2(lstDrawObject);
            _IsDirty = true;
        }

        public void DeleteObject(IDrawObject drawobject)
        {
            if (drawobject != null)
            {
                method_7(drawobject);
                method_3(drawobject);
                ClearDrawingObjectLayerReference(drawobject);
                mlstIdrawObjects.Remove(drawobject);
                _SelectedObjects.Remove(drawobject);
                _IsDirty = true;
            }
        }

        public void DeleteObjects(IEnumerable<IDrawObject> drawobjects)
        {
            if (!drawobjects.IsNullOrEmpty())
            {
                if (drawobjects.Count() == 1)
                {
                    DeleteObject(drawobjects.FirstOrDefault());
                    return;
                }
                method_8(drawobjects);
                method_4(drawobjects.ToList());
                ClearDrawingObjectsLayerReference(drawobjects);
                mlstIdrawObjects = mlstIdrawObjects.Except(drawobjects).ToList();
                _SelectedObjects = _SelectedObjects.Except(drawobjects).ToHashSet();
                _IsDirty = true;
            }
        }

        public void DeleteSelectedObjects(UndoRedoBuffer undoRedoBuffer)
        {
            if (_SelectedObjects.IsNullOrEmpty())
            {
                return;
            }
            method_8(_SelectedObjects);
            method_4(_SelectedObjects.ToList());
            ClearDrawingObjectsLayerReference(_SelectedObjects);
            mlstIdrawObjects.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.IsSelected);
            if (undoRedoBuffer.CanCapture)
            {
                switch (Type)
                {
                    case CommonEnums.CanvasLayers.ImageLayer:
                        undoRedoBuffer.AddCommand(new UndoRedoRemoveImage(this, _SelectedObjects.ToList()));
                        break;
                    case CommonEnums.CanvasLayers.ActiveLayer:
                    case CommonEnums.CanvasLayers.InActiveLayer:
                    case CommonEnums.CanvasLayers.DimensionLayer:
                        undoRedoBuffer.AddCommand(new UndoRedoRemove(this, _SelectedObjects.ToList()));
                        break;
                }
            }
            ClearSelectedObjects();
            _IsDirty = true;
            if (!Objects.Any())
            {
                method_9();
            }
        }

        public void DeleteAll()
        {
            ClearRTree();
            method_9();
            mlstIdrawObjects = new List<IDrawObject>();
            _guideObjects = new List<IDrawObject>();
            ClearSelectedObjects();
            _IsDirty = true;
        }

        public void ClearDrawingObjectsLayerReference(IEnumerable<IDrawObject> ienumerable_0)
        {
            foreach (IDrawObject item in ienumerable_0)
            {
                ClearDrawingObjectLayerReference(item);
            }
        }

        public void ClearDrawingObjectLayerReference(IDrawObject idrawObject_0)
        {
            if (idrawObject_0 != null)
            {
                idrawObject_0.ShapeParam.Layer = null;
            }
        }

        public void ClearRTree()
        {
            if (_CanUpdate)
            {
                if (_RTree == null)
                {
                    _RTree = new RTree();
                }
                else
                {
                    _RTree.Clear();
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
            _SelectedObjects = new HashSet<IDrawObject>();
            _guideObjects = new List<IDrawObject>();
        }

        private void method_1(IDrawObject idrawObject_0)
        {
            if (_CanUpdate)
            {
                RTree.Insert(new RTreeNode(idrawObject_0, idrawObject_0.GetEnvelope()));
            }
        }

        private void method_2(List<IDrawObject> list_0)
        {
            if (_CanUpdate)
            {
                int count = list_0.Count;
                RTreeNode[] rtreeNode_0 = new RTreeNode[count];
                Parallel.For(0, count, (int int_0) =>
                {
                    IDrawObject drawObject = list_0[int_0];
                    Envelope envelope = drawObject.GetEnvelope();
                    RTreeNode rTreeNode = new(drawObject, envelope);
                    rtreeNode_0[int_0] = rTreeNode;
                });
                RTree.Insert(rtreeNode_0);
            }
        }

        private void method_3(IDrawObject idrawObject_0)
        {
            if (_CanUpdate)
            {
                RTree.Remove(idrawObject_0);
            }
        }

        private void method_4(List<IDrawObject> list_0)
        {
            if (_CanUpdate)
            {
                if (Objects.Count() == Enumerable.Count(list_0))
                {
                    ClearRTree();
                }
                else
                {
                    RTree.Remove(list_0);
                }
            }
        }

        private void method_5(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.IsSelected && !_SelectedObjects.Contains(idrawObject_0))
            {
                _SelectedObjects.Add(idrawObject_0);
            }
        }

        private void method_7(IDrawObject idrawObject_0)
        {
            if (LayerGeometry != null)
            {
                LayerGeometry.DeleteDrawObject(idrawObject_0);
            }
        }

        private void method_8(IEnumerable<IDrawObject> ienumerable_0)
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

        private void method_9()
        {
            if (LayerGeometry != null)
            {
                LayerGeometry.Clear();
            }
        }

    }
}
