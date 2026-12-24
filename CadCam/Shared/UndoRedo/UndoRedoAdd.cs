using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoAdd : IUndoRedoBase
    {

        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _drawObjects;

        [ProtoMember(2, AsReference = true)]
        private List<UndoRedoLeadPoint>? _leadObjs;

        [ProtoMember(3)]
        private readonly CommonEnums.CanvasLayers _CanvasLayerType;

        private UndoRedoAdd(ICanvasLayer icanvasLayer_0)
        {
            _CanvasLayerType = icanvasLayer_0.Type;
            _drawObjects = [];
        }

        public UndoRedoAdd(ICanvasLayer icanvasLayer0, IDrawObject idrawObject0)
            : this(icanvasLayer0 ?? throw new ArgumentNullException(nameof(icanvasLayer0)))
        {
            _drawObjects.Add(idrawObject0);
        }

        public UndoRedoAdd(ICanvasLayer icanvasLayer0, IReadOnlyList<IDrawObject> list0)
            : this(icanvasLayer0 ?? throw new ArgumentNullException(nameof(icanvasLayer0)))
        {
            _drawObjects.AddRange(list0);
        }

        public IDrawObject? GetFirstDrawingObject()
        {
            return _drawObjects.IsNullOrEmpty() ? null : _drawObjects.FirstOrDefault();
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            ICanvasLayer? layer = canvas.DataModel.GetLayer(_CanvasLayerType);
            if (layer == null)
            {
                return false;
            }
            if (Method0(layer, canvas.DataModel))
            {
                if (canvas is CamCanvas wpfcamCanvas_)
                {
                    IEnumerable<CAMShapeTool> ienumerable_ = _drawObjects.OfType<CAMShapeTool>();
                    if (!ienumerable_.IsNullOrEmpty())
                    {
                        Method2(wpfcamCanvas_, ienumerable_);
                        Method4(bool_0: true, wpfcamCanvas_, ienumerable_);
                    }
                }
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            ICanvasLayer? layer = canvas.DataModel.GetLayer(_CanvasLayerType);
            if (layer == null)
            {
                return false;
            }
            if (Method_1(layer, canvas.DataModel))
            {
                if (canvas is CamCanvas wpfcamCanvas_)
                {
                    IEnumerable<CAMShapeTool> ienumerable_ = _drawObjects.OfType<CAMShapeTool>();
                    if (!ienumerable_.IsNullOrEmpty())
                    {
                        Method3(wpfcamCanvas_);
                        Method4(bool_0: false, wpfcamCanvas_, ienumerable_);
                    }
                }
                return true;
            }
            return false;
        }

        private bool Method0(ICanvasLayer icanvasLayer_0, IModel imodel_0)
        {
            if (_drawObjects.IsNullOrEmpty())
            {
                return false;
            }
            imodel_0.DeleteObjects(icanvasLayer_0, _drawObjects);
            return true;
        }

        private bool Method_1(ICanvasLayer icanvasLayer_0, IModel imodel_0)
        {
            if (_drawObjects.IsNullOrEmpty())
            {
                return false;
            }
            imodel_0.AddObjects(icanvasLayer_0, _drawObjects);
            return true;
        }

        private void Method2(CamCanvas wpfcamCanvas_0, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            _leadObjs = [.. from camshapeTool_0 in ienumerable_0
                         select wpfcamCanvas_0.ToolPath.FindAll(leadPoint_0 => leadPoint_0.CamShape != null && leadPoint_0.RequireCamShape().UniqueID == camshapeTool_0.UniqueID) into list_0
                         where list_0.Count > 0
                         from leadPoint_0 in list_0
                         select new UndoRedoLeadPoint
                         {
                             LeadPoint = leadPoint_0,
                             LeadPointIndex = wpfcamCanvas_0.ToolPath.IndexOf(leadPoint_0)
                         }];
            _leadObjs.ForEach(undoRedoLeadPoint_0 =>
            {
                _ = wpfcamCanvas_0.ToolPath.Remove(undoRedoLeadPoint_0.LeadPoint ?? throw new UnreachableException("LeadPoint has no value."));
            });
        }

        private void Method3(CamCanvas wpfcamCanvas_0)
        {
            if (_leadObjs.IsNullOrEmpty())
            {
                return;
            }
            foreach (UndoRedoLeadPoint leadObj in _leadObjs)
            {
                if (leadObj.LeadPointIndex >= 0 && leadObj.LeadPointIndex <= wpfcamCanvas_0.ToolPath.Count)
                {
                    wpfcamCanvas_0.ToolPath.Insert(leadObj.LeadPointIndex, leadObj.LeadPoint ?? throw new UnreachableException("LeadPoint has no value."));
                }
            }
            _leadObjs.Clear();
        }

        private static void Method4(bool bool_0, CamCanvas wpfcamCanvas_0, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            wpfcamCanvas_0.RaiseUndoRedoPartsQuantityChanged(ienumerable_0, !bool_0);
        }

    }
}
