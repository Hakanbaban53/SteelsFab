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
    internal class UndoRedoCutEdgeNotCutEdge(string uniqueID, string bevelCloseShapeId, List<IDrawObject> originalShapes) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _camShapeUniqId = uniqueID;

        [ProtoMember(2)]
        private readonly string _closeShapeId = bevelCloseShapeId;

        [ProtoMember(3, AsReference = true)]
        private List<IDrawObject>? _modifiedShapes;

        [ProtoMember(4, AsReference = true)]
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
            CloseShapeTool? closeShapeTool = FindCloseShape(model, _camShapeUniqId, _closeShapeId);
            if (closeShapeTool == null)
            {
                return false;
            }
            if (_originalShapes.Count > 0)
            {
                CAMShapeTool? camShape = FindCamShape(model, _camShapeUniqId);
                _modifiedShapes = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
                ReplaceDrawObjects(camShape, closeShapeTool, _originalShapes);
            }
            return true;
        }

        private bool RestoreModifiedShapes(IModel model)
        {
            CloseShapeTool? closeShapeTool = FindCloseShape(model, _camShapeUniqId, _closeShapeId);
            if (closeShapeTool == null)
            {
                return false;
            }
            if ((_modifiedShapes ?? throw new UnreachableException("_modifiedShapes has no value.")).Count > 0)
            {
                CAMShapeTool? camShape = FindCamShape(model, _camShapeUniqId);
                _originalShapes = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
                ReplaceDrawObjects(camShape, closeShapeTool, _modifiedShapes);
            }
            return true;
        }

        private static CAMShapeTool? FindCamShape(IModel model, string camShapeUniqId)
        {
            return model.DrawingObjects.Find(drawObject => drawObject is CAMShapeTool camShapeTool && camShapeTool.UniqueID.Equals(camShapeUniqId, StringComparison.OrdinalIgnoreCase)) as CAMShapeTool;
        }

        private static CloseShapeTool? FindCloseShape(IModel model, string camShapeUniqId, string closeShapeId)
        {
            CAMShapeTool? cAMShapeTool = FindCamShape(model, camShapeUniqId);
            if (cAMShapeTool != null)
            {
                CloseShapeTool? result = null;
                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id == closeShapeId)
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                }
                else if (cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any(contour => contour.Id == closeShapeId))
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Find(otherContour => otherContour.Id == closeShapeId);
                }
                else if (cAMShapeTool.CAMShapeParam.MarkingShapes.Any(secondContour => secondContour.Id == closeShapeId))
                {
                    result = cAMShapeTool.CAMShapeParam.MarkingShapes.Find(thirdContour => thirdContour.Id == closeShapeId);
                }
                else if (cAMShapeTool.CAMShapeParam.OpenShapes.Any(fourthContour => fourthContour.Id == closeShapeId))
                {
                    result = cAMShapeTool.CAMShapeParam.OpenShapes.Find(fifthContour => fifthContour.Id == closeShapeId);
                }
                return result;
            }
            return null;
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
