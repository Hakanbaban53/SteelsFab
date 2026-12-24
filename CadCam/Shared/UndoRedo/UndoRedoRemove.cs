using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System.Runtime.Serialization;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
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

        public UndoRedoRemove(ICanvasLayer icanvasLayer0, List<IDrawObject> list0)
        {
            _drawObjs.Add(icanvasLayer0, list0);
        }

        public UndoRedoRemove(Dictionary<ICanvasLayer, List<IDrawObject>> dictionary0)
        {
            _drawObjs = dictionary0;
        }

        public UndoRedoRemove(Dictionary<ICanvasLayer, List<IDrawObject>> dictionary0, List<UndoRedoLeadPoint> list0)
        {
            _drawObjs = dictionary0;
            _leadObjs = list0;
        }

        public UndoRedoRemove(ICanvasLayer icanvasLayer0, IDrawObject idrawObject0)
        {
            _drawObjs.Add(icanvasLayer0, [idrawObject0]);
        }

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (Method_1(canvas.DataModel))
            {
                if (canvas is CamCanvas wPFCamCanvas)
                {
                    if (wPFCamCanvas.ToolPath.Count > 1)
                    {
                        List<UndoRedoLeadPoint> list = [.. _leadObjs.OrderBy(undoRedoLeadPoint_0 => undoRedoLeadPoint_0.LeadPointIndex)];
                        foreach (UndoRedoLeadPoint item in list)
                        {
                            if (item.LeadPointIndex >= 0 && item.LeadPointIndex <= wPFCamCanvas.ToolPath.Count)
                            {
                                wPFCamCanvas.ToolPath.Insert(item.LeadPointIndex, item.LeadPoint ?? throw new UnreachableException("LeadPoint has no value."));
                            }
                        }
                    }
                    wPFCamCanvas.RaiseUndoRedoPartsQuantityChanged(_drawObjs.Values.First().OfType<CAMShapeTool>(), bool12: true);
                }
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            if (Method2(canvas.DataModel))
            {
                if (canvas is CamCanvas camCanvas)
                {
                    _leadObjs.ForEach(undoRedoLeadPoint_0 =>
                    {
                        _ = camCanvas.ToolPath.Remove(undoRedoLeadPoint_0.LeadPoint ?? throw new UnreachableException("LeadPoint has no value."));
                    });
                    camCanvas.RaiseUndoRedoPartsQuantityChanged(_drawObjs.Values.First().OfType<CAMShapeTool>(), bool12: false);
                }
                return true;
            }
            return false;
        }

        private bool Method_1(IModel imodel_0)
        {
            foreach (KeyValuePair<ICanvasLayer, List<IDrawObject>> drawObj in _drawObjs)
            {
                ICanvasLayer? layer = imodel_0.GetLayer(drawObj.Key.Type);
                if (layer != null)
                {
                    List<IDrawObject> value = drawObj.Value;
                    value.ForEach(idrawObject_0 =>
                    {
                        idrawObject_0.IsSelected = false;
                    });
                    imodel_0.AddObjects(layer, value);
                }
            }
            return true;
        }

        private bool Method2(IModel imodel_0)
        {
            foreach (KeyValuePair<ICanvasLayer, List<IDrawObject>> drawObj in _drawObjs)
            {
                ICanvasLayer? layer = imodel_0.GetLayer(drawObj.Key.Type);
                if (layer != null)
                {
                    imodel_0.DeleteObjects(layer, drawObj.Value);
                }
            }
            return true;
        }

    }
}
