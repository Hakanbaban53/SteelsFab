using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Canvases;

using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoAdd : IUndoRedoBase
    {
        [CompilerGenerated]
        private sealed class Class2204
        {
            private sealed class Class2205
            {
                public Class2204 class2204_0;

                public CAMShapeTool camshapeTool_0;

                public bool method_0(LeadPoint leadPoint_0)
                {
                    if (leadPoint_0.CamShape != null)
                    {
                        return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
                    }
                    return false;
                }
            }

            public CamCanvas camCanvas;

            public List<LeadPoint> method_0(CAMShapeTool camshapeTool_0)
            {
                return camCanvas.ToolPath.FindAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID);
            }

            public UndoRedoLeadPoint method_1(List<LeadPoint> list_0, LeadPoint leadPoint_0)
            {
                return new UndoRedoLeadPoint
                {
                    LeadPoint = leadPoint_0,
                    LeadPointIndex = camCanvas.ToolPath.IndexOf(leadPoint_0)
                };
            }
        }

        [ProtoMember(1, AsReference = true)]
        private List<IDrawObject> _drawObjects;

        [ProtoMember(2, AsReference = true)]
        private List<UndoRedoLeadPoint> _leadObjs;

        [ProtoMember(3)]
        private CommonEnums.CanvasLayers _CanvasLayerType;

        private UndoRedoAdd(ICanvasLayer icanvasLayer_0)
        {
            _CanvasLayerType = icanvasLayer_0.Type;
            _drawObjects = new List<IDrawObject>();
        }

        public UndoRedoAdd(ICanvasLayer icanvasLayer_0, IDrawObject idrawObject_0)
            : this(icanvasLayer_0)
        {
            _drawObjects.Add(idrawObject_0);
        }

        public UndoRedoAdd(ICanvasLayer icanvasLayer_0, List<IDrawObject> list_0)
            : this(icanvasLayer_0)
        {
            _drawObjects.AddRange(list_0);
        }

        public IDrawObject GetFirstDrawingObject()
        {
            if (_drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            return _drawObjects.FirstOrDefault();
        }

        public bool DoUndo(ICanvas canvas)
        {
            ICanvasLayer layer = canvas.DataModel.GetLayer(_CanvasLayerType);
            if (layer == null)
            {
                return false;
            }
            if (method_0(layer, canvas.DataModel))
            {
                if (canvas is CamCanvas wpfcamCanvas_)
                {
                    IEnumerable<CAMShapeTool> ienumerable_ = _drawObjects.OfType<CAMShapeTool>();
                    if (!ienumerable_.IsNullOrEmpty())
                    {
                        method_2(wpfcamCanvas_, ienumerable_);
                        method_4(bool_0: true, wpfcamCanvas_, ienumerable_);
                    }
                }
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ICanvasLayer layer = canvas.DataModel.GetLayer(_CanvasLayerType);
            if (layer == null)
            {
                return false;
            }
            if (method_1(layer, canvas.DataModel))
            {
                if (canvas is CamCanvas wpfcamCanvas_)
                {
                    IEnumerable<CAMShapeTool> ienumerable_ = _drawObjects.OfType<CAMShapeTool>();
                    if (!ienumerable_.IsNullOrEmpty())
                    {
                        method_3(wpfcamCanvas_);
                        method_4(bool_0: false, wpfcamCanvas_, ienumerable_);
                    }
                }
                return true;
            }
            return false;
        }

        private bool method_0(ICanvasLayer icanvasLayer_0, IModel imodel_0)
        {
            if (_drawObjects.IsNullOrEmpty())
            {
                return false;
            }
            imodel_0.DeleteObjects(icanvasLayer_0, _drawObjects);
            return true;
        }

        private bool method_1(ICanvasLayer icanvasLayer_0, IModel imodel_0)
        {
            if (_drawObjects.IsNullOrEmpty())
            {
                return false;
            }
            imodel_0.AddObjects(icanvasLayer_0, _drawObjects);
            return true;
        }

        private void method_2(CamCanvas wpfcamCanvas_0, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            _leadObjs = (from camshapeTool_0 in ienumerable_0
                         select wpfcamCanvas_0.ToolPath.FindAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID) into list_0
                         where list_0.Count > 0
                         from leadPoint_0 in list_0
                         select new UndoRedoLeadPoint
                         {
                             LeadPoint = leadPoint_0,
                             LeadPointIndex = wpfcamCanvas_0.ToolPath.IndexOf(leadPoint_0)
                         }).ToList();
            _leadObjs.ForEach((UndoRedoLeadPoint undoRedoLeadPoint_0) =>
            {
                wpfcamCanvas_0.ToolPath.Remove(undoRedoLeadPoint_0.LeadPoint);
            });
        }

        private void method_3(CamCanvas wpfcamCanvas_0)
        {
            if (_leadObjs.IsNullOrEmpty())
            {
                return;
            }
            foreach (UndoRedoLeadPoint leadObj in _leadObjs)
            {
                if (leadObj.LeadPointIndex >= 0 && leadObj.LeadPointIndex <= wpfcamCanvas_0.ToolPath.Count)
                {
                    wpfcamCanvas_0.ToolPath.Insert(leadObj.LeadPointIndex, leadObj.LeadPoint);
                }
            }
            _leadObjs.Clear();
        }

        private void method_4(bool bool_0, CamCanvas wpfcamCanvas_0, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            wpfcamCanvas_0.RaiseUndoRedoPartsQuantityChanged(ienumerable_0, !bool_0);
        }

    }
}
