using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoBevelOffsetExtended(string string0, string string1, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, List<IDrawObject> list0, LeadPoint? leadPoint0 = null) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _camShapeUniqId = string0;

        [ProtoMember(2)]
        private readonly string _closeShapeId = string1;

        [ProtoMember(3, AsReference = true)]
        private List<IDrawObject> _modifiedShapes;

        [ProtoMember(4, AsReference = true)]
        private List<IDrawObject> _originalShapes = list0;

        [ProtoMember(5, AsReference = true)]
        private CloseShapeTool mOriginalTopBevelCloseShape = closeShapeTool0;

        [ProtoMember(6, AsReference = true)]
        private CloseShapeTool mOriginalBottomBevelCloseShape = closeShapeTool1;

        [ProtoMember(7, AsReference = true)]
        private CloseShapeTool mModifiedTopBevelCloseShape;

        [ProtoMember(8, AsReference = true)]
        private CloseShapeTool mModifiedBottomBevelCloseShape;

        [ProtoMember(9, AsReference = true)]
        private readonly LeadPoint mleadPoint = leadPoint0;

        public bool DoUndo(ICanvas canvas)
        {
            method_4(canvas as CamCanvas);
            ArgumentNullException.ThrowIfNull(canvas);
            return method_0(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return method_1(canvas.DataModel);
        }

        private bool method_0(IModel imodel_0)
        {
            CloseShapeTool closeShapeTool = method_3(imodel_0, _camShapeUniqId, _closeShapeId);
            if (closeShapeTool == null)
            {
                return false;
            }
            if (_originalShapes.Count > 0)
            {
                CAMShapeTool cAMShapeTool = method_2(imodel_0, _camShapeUniqId);
                _modifiedShapes = closeShapeTool.CloseShapeParam.DrawingObjects;
                closeShapeTool.CloseShapeParam.DrawingObjects = _originalShapes;
                closeShapeTool.ForceUpdate();
                cAMShapeTool.InvalidateOverlayGeometry();
                cAMShapeTool.ShapeParam.SetDirty(isDirty: true);
            }
            mModifiedTopBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            closeShapeTool.SetTopBevelCloseShape(mOriginalTopBevelCloseShape);
            mModifiedBottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            closeShapeTool.SetBottomBevelCloseShape(mOriginalBottomBevelCloseShape);
            return true;
        }

        private bool method_1(IModel imodel_0)
        {
            CloseShapeTool closeShapeTool = method_3(imodel_0, _camShapeUniqId, _closeShapeId);
            if (closeShapeTool == null)
            {
                return false;
            }
            if (_modifiedShapes.Count > 0)
            {
                CAMShapeTool cAMShapeTool = method_2(imodel_0, _camShapeUniqId);
                _originalShapes = closeShapeTool.CloseShapeParam.DrawingObjects;
                closeShapeTool.CloseShapeParam.DrawingObjects = _modifiedShapes;
                closeShapeTool.ForceUpdate();
                cAMShapeTool.InvalidateOverlayGeometry();
                cAMShapeTool.ShapeParam.SetDirty(isDirty: true);
            }
            mOriginalTopBevelCloseShape = closeShapeTool.TopBevelCloseShape;
            closeShapeTool.SetTopBevelCloseShape(mModifiedTopBevelCloseShape);
            mOriginalBottomBevelCloseShape = closeShapeTool.BottomBevelCloseShape;
            closeShapeTool.SetBottomBevelCloseShape(mModifiedBottomBevelCloseShape);
            return true;
        }

        private static CAMShapeTool method_2(IModel imodel_0, string string_0)
        {
            return imodel_0.DrawingObjects.Find(idrawObject_0 => idrawObject_0 is CAMShapeTool && (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.OrdinalIgnoreCase)) as CAMShapeTool;
        }

        private static CloseShapeTool? method_3(IModel imodel_0, string string_0, string string_1)
        {
            CAMShapeTool cAMShapeTool = method_2(imodel_0, string_0);
            if (cAMShapeTool != null)
            {
                CloseShapeTool? result = null;
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Id == string_1)
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                }
                else if (cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any(closeShapeTool_0 => closeShapeTool_0.Id == string_1))
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Find(closeShapeTool_0 => closeShapeTool_0.Id == string_1);
                }
                else if (cAMShapeTool.CAMShapeParam.MarkingShapes.Any(closeShapeTool_0 => closeShapeTool_0.Id == string_1))
                {
                    result = cAMShapeTool.CAMShapeParam.MarkingShapes.Find(closeShapeTool_0 => closeShapeTool_0.Id == string_1);
                }
                else if (cAMShapeTool.CAMShapeParam.OpenShapes.Any(closeShapeTool_0 => closeShapeTool_0.Id == string_1))
                {
                    result = cAMShapeTool.CAMShapeParam.OpenShapes.Find(closeShapeTool_0 => closeShapeTool_0.Id == string_1);
                }
                return result;
            }
            return null;
        }

        private void method_4(CamCanvas wpfcamCanvas_0)
        {
            if (wpfcamCanvas_0 == null || mleadPoint == null)
            {
                return;
            }

            List<IDrawObject> list = (mleadPoint.OriginalDrawObject as CloseShapeTool).CloseShapeParam.DrawingObjects;
            if (list.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint unitPoint_ = list.FirstOrDefault().ShapeParam.Points[0];
            LeadPoint leadPoint = LeadSelectionHelper.FindBevelCloseShapeLeadpointBasedOnMousepoint(wpfcamCanvas_0, mleadPoint.Type, unitPoint_);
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
