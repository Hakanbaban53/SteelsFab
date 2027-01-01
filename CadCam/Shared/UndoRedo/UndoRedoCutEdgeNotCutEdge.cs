using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoCutEdgeNotCutEdge(string uniqueID, string bevelCloseShapeId, List<IDrawObject> originalShapes) : IUndoRedoBase
    {
        private readonly string _camShapeUniqId = uniqueID;

        private readonly string _closeShapeId = bevelCloseShapeId;

        private List<IDrawObject>? _modifiedShapes;

        private List<IDrawObject> _originalShapes = originalShapes;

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
            CloseShapeTool? closeShapeTool = UndoRedoHelper.FindCloseShape(model, _camShapeUniqId, _closeShapeId);
            if (closeShapeTool == null)
            {
                return false;
            }
            if (_originalShapes.Count > 0)
            {
                CAMShapeTool? camShape = UndoRedoHelper.FindCamShape(model, _camShapeUniqId);
                _modifiedShapes = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
                ReplaceDrawObjects(camShape, closeShapeTool, _originalShapes);
            }
            return true;
        }

        private bool RestoreModifiedShapes(IModel model)
        {
            CloseShapeTool? closeShapeTool = UndoRedoHelper.FindCloseShape(model, _camShapeUniqId, _closeShapeId);
            if (closeShapeTool == null)
            {
                return false;
            }
            if ((_modifiedShapes ?? throw new UnreachableException("_modifiedShapes has no value.")).Count > 0)
            {
                CAMShapeTool? camShape = UndoRedoHelper.FindCamShape(model, _camShapeUniqId);
                _originalShapes = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
                ReplaceDrawObjects(camShape, closeShapeTool, _modifiedShapes);
            }
            return true;
        }

        private static void ReplaceDrawObjects(CAMShapeTool? camShape, CloseShapeTool closeShape, List<IDrawObject>? drawObjects)
        {
            if (camShape != null && closeShape != null && drawObjects != null)
            {
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange([.. drawObjects]);
                closeShape.ForceUpdate();
                camShape.InvalidateOverlayGeometry();
                camShape.ShapeParam.SetDirty(isDirty: true);
            }
        }
    }
}
