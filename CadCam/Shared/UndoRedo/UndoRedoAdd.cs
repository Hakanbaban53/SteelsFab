using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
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

        private bool Method0(ICanvasLayer canvasLayer, IModel model)
        {
            if (_drawObjects.IsNullOrEmpty())
            {
                return false;
            }
            model.DeleteObjects(canvasLayer, _drawObjects);
            return true;
        }

        private bool Method_1(ICanvasLayer canvasLayer, IModel model)
        {
            if (_drawObjects.IsNullOrEmpty())
            {
                return false;
            }
            model.AddObjects(canvasLayer, _drawObjects);
            return true;
        }

        private void Method2(CamCanvas camCanvas, IEnumerable<CAMShapeTool> camShapes)
        {
            _leadObjs = [.. from camshapeTool_0 in camShapes
                         select camCanvas.ToolPath.FindAll(leadPoint => leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camshapeTool_0.UniqueID) into list_0
                         where list_0.Count > 0
                         from leadPoint_0 in list_0
                         select new UndoRedoLeadPoint
                         {
                             LeadPoint = leadPoint_0,
                             LeadPointIndex = camCanvas.ToolPath.IndexOf(leadPoint_0)
                         }];
            _leadObjs.ForEach(undoRedoLeadPoint =>
            {
                _ = camCanvas.ToolPath.Remove(undoRedoLeadPoint.LeadPoint ?? throw new UnreachableException("LeadPoint has no value."));
            });
        }

        private void Method3(CamCanvas camCanvas)
        {
            if (_leadObjs.IsNullOrEmpty())
            {
                return;
            }
            foreach (UndoRedoLeadPoint leadObj in _leadObjs)
            {
                if (leadObj.LeadPointIndex >= 0 && leadObj.LeadPointIndex <= camCanvas.ToolPath.Count)
                {
                    camCanvas.ToolPath.Insert(leadObj.LeadPointIndex, leadObj.LeadPoint ?? throw new UnreachableException("LeadPoint has no value."));
                }
            }
            _leadObjs.Clear();
        }

        private static void Method4(bool bool_0, CamCanvas camCanvas, IEnumerable<CAMShapeTool> camShapes)
        {
            camCanvas.RaiseUndoRedoPartsQuantityChanged(camShapes, !bool_0);
        }

    }
}
