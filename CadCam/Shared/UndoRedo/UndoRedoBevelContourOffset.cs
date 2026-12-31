using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoBevelContourOffset(string uniqueID, string closeShapeId, CloseShapeTool? otherCloseShapeTool, CloseShapeTool? secondCloseShapeTool, IEnumerable<IDrawObject>? drawObjects, LeadPoint? otherLeadPoint = null) : IUndoRedoBase
    {
        private readonly string _camShapeUniqId = uniqueID;

        private readonly string _closeShapeId = closeShapeId;

        private List<IDrawObject>? _modifiedShapes;

        private List<IDrawObject>? _originalShapes = drawObjects as List<IDrawObject> ?? drawObjects?.ToList();

        private CloseShapeTool? mOriginalTopBevelCloseShape = otherCloseShapeTool;

        private CloseShapeTool? mOriginalBottomBevelCloseShape = secondCloseShapeTool;

        private CloseShapeTool? mModifiedTopBevelCloseShape;

        private CloseShapeTool? mModifiedBottomBevelCloseShape;

        private readonly LeadPoint? mleadPoint = otherLeadPoint;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            RestoreLeadSource(canvas as CamCanvas);
            return RestoreBeforeOffset(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return RestoreAfterOffset(canvas.DataModel);
        }

        private bool RestoreBeforeOffset(IModel model)
        {
            CAMShapeTool? camShape = FindPart(model, _camShapeUniqId);
            if (camShape is null || FindContour(camShape, _closeShapeId) is not { } closeShapeTool)
            {
                return false;
            }
            if (_originalShapes is { Count: > 0 })
            {
                _modifiedShapes = closeShapeTool.CloseShapeParam.DrawingObjects;
                closeShapeTool.CloseShapeParam.DrawingObjects = _originalShapes;
                closeShapeTool.ForceUpdate();
                camShape.InvalidateOverlayGeometry();
                camShape.ShapeParam.SetDirty(isDirty: true);
            }
            mModifiedTopBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            closeShapeTool.SetTopBevelCloseShape(mOriginalTopBevelCloseShape);
            mModifiedBottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            closeShapeTool.SetBottomBevelCloseShape(mOriginalBottomBevelCloseShape);
            return true;
        }

        private bool RestoreAfterOffset(IModel model)
        {
            CAMShapeTool? camShape = FindPart(model, _camShapeUniqId);
            if (camShape is null || FindContour(camShape, _closeShapeId) is not { } closeShapeTool)
            {
                return false;
            }
            if (_modifiedShapes is { Count: > 0 })
            {
                _originalShapes = closeShapeTool.CloseShapeParam.DrawingObjects;
                closeShapeTool.CloseShapeParam.DrawingObjects = _modifiedShapes;
                closeShapeTool.ForceUpdate();
                camShape.InvalidateOverlayGeometry();
                camShape.ShapeParam.SetDirty(isDirty: true);
            }
            mOriginalTopBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            closeShapeTool.SetTopBevelCloseShape(mModifiedTopBevelCloseShape);
            mOriginalBottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            closeShapeTool.SetBottomBevelCloseShape(mModifiedBottomBevelCloseShape);
            return true;
        }

        private static CAMShapeTool? FindPart(IModel model, string partId)
        {
            return model.DrawingObjects.OfType<CAMShapeTool>()
                .FirstOrDefault(part => string.Equals(part.UniqueID, partId, StringComparison.OrdinalIgnoreCase));
        }

        private static CloseShapeTool? FindContour(CAMShapeTool part, string contourId)
        {
            CAMShapeParameter shape = part.CAMShapeParam;
            return shape.RequireClosedShapeOuterLayer().Id == contourId
                ? shape.ClosedShapeOuterLayer
                : shape.ClosedShapeInnerObjects.Find(contour => contour.Id == contourId)
                    ?? shape.MarkingShapes.Find(contour => contour.Id == contourId)
                    ?? shape.OpenShapes.Find(contour => contour.Id == contourId);
        }

        private void RestoreLeadSource(CamCanvas? canvas)
        {
            if (canvas is null || mleadPoint?.OriginalDrawObject is not CloseShapeTool originalContour)
            {
                return;
            }

            List<IDrawObject> shapes = originalContour.CloseShapeParam.DrawingObjects;
            if (shapes.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint point = shapes[0].ShapeParam.Points[0];
            LeadPoint? leadPoint = LeadSelectionHelper.FindBevelCloseShapeLeadpointBasedOnMousepoint(canvas, mleadPoint.Type, point);
            if (leadPoint != null && leadPoint.Type == mleadPoint.Type)
            {
                if (leadPoint.Type == BevelCuttingType.Bottom)
                {
                    leadPoint.OriginalDrawObject = mOriginalBottomBevelCloseShape;
                }
                else if (leadPoint.Type == BevelCuttingType.Top)
                {
                    leadPoint.OriginalDrawObject = mOriginalTopBevelCloseShape;
                }
            }
        }
    }
}
