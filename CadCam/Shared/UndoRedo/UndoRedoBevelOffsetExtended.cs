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
    public class UndoRedoBevelOffsetExtended : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _camShapeUniqId;

        [ProtoMember(2)]
        private readonly string _closeShapeId;

        [ProtoMember(3, AsReference = true)]
        private List<IDrawObject> _modifiedShapes;

        [ProtoMember(4, AsReference = true)]
        private List<IDrawObject> _originalShapes;

        [ProtoMember(5, AsReference = true)]
        private CloseShapeTool mOriginalTopBevelCloseShape;

        [ProtoMember(6, AsReference = true)]
        private CloseShapeTool mOriginalBottomBevelCloseShape;

        [ProtoMember(7, AsReference = true)]
        private CloseShapeTool mModifiedTopBevelCloseShape;

        [ProtoMember(8, AsReference = true)]
        private CloseShapeTool mModifiedBottomBevelCloseShape;

        [ProtoMember(9, AsReference = true)]
        private LeadPoint mleadPoint;

        public UndoRedoBevelOffsetExtended(string string_0, string string_1, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<IDrawObject> list_0, LeadPoint leadPoint_0 = null)
        {
            _camShapeUniqId = string_0;
            _closeShapeId = string_1;
            _originalShapes = list_0;
            mOriginalTopBevelCloseShape = closeShapeTool_0;
            mOriginalBottomBevelCloseShape = closeShapeTool_1;
            mleadPoint = leadPoint_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            method_4(canvas as CamCanvas);
            return method_0(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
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

        private CAMShapeTool method_2(IModel imodel_0, string string_0)
        {
            return imodel_0.DrawingObjects.Find((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool && (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase)) as CAMShapeTool;
        }

        private CloseShapeTool method_3(IModel imodel_0, string string_0, string string_1)
        {
            CAMShapeTool cAMShapeTool = method_2(imodel_0, string_0);
            if (cAMShapeTool != null)
            {
                CloseShapeTool result = null;
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Id == string_1)
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                }
                else if (cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1))
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Find((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1);
                }
                else if (cAMShapeTool.CAMShapeParam.MarkingShapes.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1))
                {
                    result = cAMShapeTool.CAMShapeParam.MarkingShapes.Find((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1);
                }
                else if (cAMShapeTool.CAMShapeParam.OpenShapes.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1))
                {
                    result = cAMShapeTool.CAMShapeParam.OpenShapes.Find((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1);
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
