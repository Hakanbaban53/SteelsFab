using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoRemove : IUndoRedoBase
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            _leadObjs ??= [];
        }

        [ProtoMember(1)]
        private readonly Dictionary<ICanvasLayer, List<IDrawObject>> _drawObjs = [];

        [ProtoMember(2, AsReference = true)]
        private List<UndoRedoLeadPoint> _leadObjs = [];

        public UndoRedoRemove(ICanvasLayer icanvasLayer0, List<IDrawObject> drawObjects)
        {
            _drawObjs.Add(icanvasLayer0, drawObjects);
        }

        public UndoRedoRemove(Dictionary<ICanvasLayer, List<IDrawObject>> drawObjs)
        {
            _drawObjs = drawObjs;
        }

        public UndoRedoRemove(Dictionary<ICanvasLayer, List<IDrawObject>> drawObjs, List<UndoRedoLeadPoint> leadObjs)
        {
            _drawObjs = drawObjs;
            _leadObjs = leadObjs;
        }

        public UndoRedoRemove(ICanvasLayer icanvasLayer0, IDrawObject idrawObject0)
        {
            _drawObjs.Add(icanvasLayer0, [idrawObject0]);
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (AddObjects(canvas.DataModel))
            {
                if (canvas is CamCanvas wPFCamCanvas)
                {
                    if (wPFCamCanvas.ToolPath.Count > 1)
                    {
                        List<UndoRedoLeadPoint> list = [.. _leadObjs.OrderBy(undoRedoLeadPoint => undoRedoLeadPoint.LeadPointIndex)];
                        foreach (UndoRedoLeadPoint item in list)
                        {
                            if (item.LeadPointIndex >= 0 && item.LeadPointIndex <= wPFCamCanvas.ToolPath.Count)
                            {
                                wPFCamCanvas.ToolPath.Insert(item.LeadPointIndex, item.LeadPoint ?? throw new UnreachableException("LeadPoint has no value."));
                            }
                        }
                    }
                    wPFCamCanvas.RaiseUndoRedoPartsQuantityChanged(_drawObjs.Values.First().OfType<CAMShapeTool>(), isUndo: true);
                }
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (RemoveObjects(canvas.DataModel))
            {
                if (canvas is CamCanvas camCanvas)
                {
                    _leadObjs.ForEach(undoRedoLeadPoint =>
                    {
                        _ = camCanvas.ToolPath.Remove(undoRedoLeadPoint.LeadPoint ?? throw new UnreachableException("LeadPoint has no value."));
                    });
                    camCanvas.RaiseUndoRedoPartsQuantityChanged(_drawObjs.Values.First().OfType<CAMShapeTool>(), isUndo: false);
                }
                return true;
            }
            return false;
        }

        private bool AddObjects(IModel model)
        {
            foreach (KeyValuePair<ICanvasLayer, List<IDrawObject>> drawObj in _drawObjs)
            {
                ICanvasLayer? layer = model.GetLayer(drawObj.Key.Type);
                if (layer != null)
                {
                    List<IDrawObject> value = drawObj.Value;
                    value.ForEach(drawObject =>
                    {
                        drawObject.IsSelected = false;
                    });
                    model.AddObjects(layer, value);
                }
            }
            return true;
        }

        private bool RemoveObjects(IModel model)
        {
            foreach (KeyValuePair<ICanvasLayer, List<IDrawObject>> drawObj in _drawObjs)
            {
                ICanvasLayer? layer = model.GetLayer(drawObj.Key.Type);
                if (layer != null)
                {
                    model.DeleteObjects(layer, drawObj.Value);
                }
            }
            return true;
        }

    }
}
