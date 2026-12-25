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
    internal class UndoRedoBevelOffset(string string0, string string1, List<IDrawObject> list0) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _camShapeUniqId = string0;

        [ProtoMember(2)]
        private readonly string _closeShapeId = string1;

        [ProtoMember(3, AsReference = true)]
        private List<IDrawObject>? _modifiedShapes;

        [ProtoMember(4, AsReference = true)]
        private List<IDrawObject> _originalShapes = list0;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method0(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method_1(canvas.DataModel);
        }

        private bool Method0(IModel model)
        {
            if (_originalShapes.Count > 0)
            {
                CloseShapeTool? closeShapeTool = Smethod1(model, _camShapeUniqId, _closeShapeId);
                if (closeShapeTool == null)
                {
                    return false;
                }
                CAMShapeTool cAMShapeTool = Smethod0(model, _camShapeUniqId) ?? throw new UnreachableException("cAMShapeTool has no value.");
                _modifiedShapes = closeShapeTool.CloseShapeParam.DrawingObjects;
                closeShapeTool.CloseShapeParam.DrawingObjects = _originalShapes;
                closeShapeTool.ForceUpdate();
                closeShapeTool.IsTopBevelDirty = true;
                closeShapeTool.IsBottomBevelDirty = true;
                cAMShapeTool.InvalidateOverlayGeometry();
                return true;
            }
            return false;
        }

        private bool Method_1(IModel model)
        {
            if ((_modifiedShapes ?? throw new UnreachableException("_modifiedShapes has no value.")).Count > 0)
            {
                CloseShapeTool? closeShapeTool = Smethod1(model, _camShapeUniqId, _closeShapeId);
                if (closeShapeTool == null)
                {
                    return false;
                }
                CAMShapeTool cAMShapeTool = Smethod0(model, _camShapeUniqId) ?? throw new UnreachableException("cAMShapeTool has no value.");
                _originalShapes = closeShapeTool.CloseShapeParam.DrawingObjects;
                closeShapeTool.CloseShapeParam.DrawingObjects = _modifiedShapes;
                closeShapeTool.ForceUpdate();
                closeShapeTool.IsTopBevelDirty = true;
                closeShapeTool.IsBottomBevelDirty = true;
                cAMShapeTool.InvalidateOverlayGeometry();
                return true;
            }
            return false;
        }

        private static CAMShapeTool? Smethod0(IModel model, string camShapeUniqId)
        {
            return model.DrawingObjects.Find(drawObject => drawObject is CAMShapeTool camShapeTool && camShapeTool.UniqueID.Equals(camShapeUniqId, StringComparison.OrdinalIgnoreCase)) as CAMShapeTool;
        }

        private static CloseShapeTool? Smethod1(IModel model, string camShapeUniqId, string closeShapeId)
        {
            CAMShapeTool? cAMShapeTool = Smethod0(model, camShapeUniqId);
            if (cAMShapeTool != null)
            {
                CloseShapeTool? result = null;
                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id == closeShapeId)
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                }
                else if (cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any(closeShapeTool_0 => closeShapeTool_0.Id == closeShapeId))
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Find(closeShapeTool_0 => closeShapeTool_0.Id == closeShapeId);
                }
                else if (cAMShapeTool.CAMShapeParam.MarkingShapes.Any(closeShapeTool_0 => closeShapeTool_0.Id == closeShapeId))
                {
                    result = cAMShapeTool.CAMShapeParam.MarkingShapes.Find(closeShapeTool_0 => closeShapeTool_0.Id == closeShapeId);
                }
                else if (cAMShapeTool.CAMShapeParam.OpenShapes.Any(closeShapeTool_0 => closeShapeTool_0.Id == closeShapeId))
                {
                    result = cAMShapeTool.CAMShapeParam.OpenShapes.Find(closeShapeTool_0 => closeShapeTool_0.Id == closeShapeId);
                }
                return result;
            }
            return null;
        }
    }
}
