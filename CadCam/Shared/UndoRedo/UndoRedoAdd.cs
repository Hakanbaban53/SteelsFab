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

        private UndoRedoAdd(ICanvasLayer canvasLayer)
        {
            _CanvasLayerType = canvasLayer.Type;
            _drawObjects = [];
        }

        public UndoRedoAdd(ICanvasLayer icanvasLayer0, IDrawObject idrawObject0)
            : this(icanvasLayer0 ?? throw new ArgumentNullException(nameof(icanvasLayer0)))
        {
            _drawObjects.Add(idrawObject0);
        }

        public UndoRedoAdd(ICanvasLayer icanvasLayer0, IReadOnlyList<IDrawObject> drawObjects)
            : this(icanvasLayer0 ?? throw new ArgumentNullException(nameof(icanvasLayer0)))
        {
            _drawObjects.AddRange(drawObjects);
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
            if (RemoveObjects(layer, canvas.DataModel))
            {
                if (canvas is CamCanvas camCanvas2)
                {
                    IEnumerable<CAMShapeTool> camShapes = _drawObjects.OfType<CAMShapeTool>();
                    if (!camShapes.IsNullOrEmpty())
                    {
                        RemoveLeadPoints(camCanvas2, camShapes);
                        NotifyPartsQuantity(isAdded: true, camCanvas2, camShapes);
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
            if (AddObjects(layer, canvas.DataModel))
            {
                if (canvas is CamCanvas camCanvas2)
                {
                    IEnumerable<CAMShapeTool> camShapes = _drawObjects.OfType<CAMShapeTool>();
                    if (!camShapes.IsNullOrEmpty())
                    {
                        RestoreLeadPoints(camCanvas2);
                        NotifyPartsQuantity(isAdded: false, camCanvas2, camShapes);
                    }
                }
                return true;
            }
            return false;
        }

        private bool RemoveObjects(ICanvasLayer canvasLayer, IModel model)
        {
            if (_drawObjects.IsNullOrEmpty())
            {
                return false;
            }
            model.DeleteObjects(canvasLayer, _drawObjects);
            return true;
        }

        private bool AddObjects(ICanvasLayer canvasLayer, IModel model)
        {
            if (_drawObjects.IsNullOrEmpty())
            {
                return false;
            }
            model.AddObjects(canvasLayer, _drawObjects);
            return true;
        }

        private void RemoveLeadPoints(CamCanvas camCanvas, IEnumerable<CAMShapeTool> camShapes)
        {
            _leadObjs = [.. from camShape in camShapes
                         select camCanvas.ToolPath.FindAll(leadPoint => leadPoint.CamShape != null && leadPoint.RequireCamShape().UniqueID == camShape.UniqueID) into item
                         where item.Count > 0
                         from leadPoint2 in item
                         select new UndoRedoLeadPoint
                         {
                             LeadPoint = leadPoint2,
                             LeadPointIndex = camCanvas.ToolPath.IndexOf(leadPoint2)
                         }];
            _leadObjs.ForEach(undoRedoLeadPoint =>
            {
                _ = camCanvas.ToolPath.Remove(undoRedoLeadPoint.LeadPoint ?? throw new UnreachableException("LeadPoint has no value."));
            });
        }

        private void RestoreLeadPoints(CamCanvas camCanvas)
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

        private static void NotifyPartsQuantity(bool isAdded, CamCanvas camCanvas, IEnumerable<CAMShapeTool> camShapes)
        {
            camCanvas.RaiseUndoRedoPartsQuantityChanged(camShapes, !isAdded);
        }

    }
}
