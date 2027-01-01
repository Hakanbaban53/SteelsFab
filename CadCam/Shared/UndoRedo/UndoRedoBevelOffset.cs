using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoBevelOffset(string camShapeUniqueId, string bevelCloseShapeId, List<IDrawObject> drawObjects) : IUndoRedoBase
    {
        private readonly string _camShapeUniqId = camShapeUniqueId;

        private readonly string _closeShapeId = bevelCloseShapeId;

        private List<IDrawObject>? _modifiedShapes;

        private List<IDrawObject> _originalShapes = drawObjects;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return RestoreOriginalShapes(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return RestoreModifiedShapes(canvas.DataModel);
        }

        private bool RestoreOriginalShapes(IModel model)
        {
            if (_originalShapes.Count > 0)
            {
                CloseShapeTool? closeShapeTool = UndoRedoHelper.FindCloseShape(model, _camShapeUniqId, _closeShapeId);
                if (closeShapeTool == null)
                {
                    return false;
                }
                CAMShapeTool cAMShapeTool = UndoRedoHelper.FindCamShape(model, _camShapeUniqId) ?? throw new UnreachableException("cAMShapeTool has no value.");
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

        private bool RestoreModifiedShapes(IModel model)
        {
            if ((_modifiedShapes ?? throw new UnreachableException("_modifiedShapes has no value.")).Count > 0)
            {
                CloseShapeTool? closeShapeTool = UndoRedoHelper.FindCloseShape(model, _camShapeUniqId, _closeShapeId);
                if (closeShapeTool == null)
                {
                    return false;
                }
                CAMShapeTool cAMShapeTool = UndoRedoHelper.FindCamShape(model, _camShapeUniqId) ?? throw new UnreachableException("cAMShapeTool has no value.");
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
    }
}
