using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract(SkipConstructor = true)]
    internal class ManualCommonCutLeadPoint : CommonCutLeadPoint
    {
        public ManualCommonCutLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        public ManualCommonCutLeadPoint(NewLeadPointInput newLeadPointInput0)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings())
        {
            BuildFromInput(newLeadPointInput0, bool_0: false);
        }

        public ManualCommonCutLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool bool0)
            : base((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).RequireOldLeadPoint())
        {
            BuildFromInput(updateLeadPointInput0, bool0);
        }

        private void BuildFromInput(LeadPointInput leadPointInput, bool bool_0)
        {
            IDrawObject targetShape = leadPointInput.RequireTargetShape();
            CAMShapeTool targetCamShape = leadPointInput.RequireTargetCamShape();
            _ = leadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = leadPointInput.IsAllowedToValidate;
            CamShape = targetCamShape;
            CloseShapeTool closedShapeOuterLayer = targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            IDrawObject drawObject = targetShape.Clone();
            drawObject.Id = targetShape.Id;
            List<IDrawObject> list = [drawObject];
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(list)
                ?? throw new LeadPointFailedException();
            UnitPoint[] polylinePoints = targetShape.GetPolylinePoints(isAllPoints: true);
            if (bool_0)
            {
                closeShapeTool.CloseShapeParam.DrawingObjects.First().ShapeParam.ChangeParameterOrder();
                polylinePoints = closeShapeTool.CloseShapeParam.DrawingObjects.First().GetPolylinePoints(isAllPoints: true);
            }
            closeShapeTool.Id = targetShape.Id;
            DrawObjects = [targetShape.Clone()];
            OriginalDrawObject = targetShape;
            if (!GetCommonCutLeadPoint(polylinePoints, this))
            {
                throw new LeadPointFailedException();
            }
            if (isAllowedToValidate)
            {
                LeadPoint leadPoint_ = this;
                leadPointInput.IsValid = LeadValidationHelper.IsValidLeadInOutPoints(closedShapeOuterLayer, ref leadPoint_, bool0: false);
            }
        }

        public static bool GetCommonCutLeadPoint(UnitPoint[] unitPoints, LeadPoint leadPoint)
        {
            UnitPoint liPointOnShape = unitPoints.First();
            UnitPoint loPointOnShape = unitPoints.Last();
            ArgumentNullException.ThrowIfNull(leadPoint);
            leadPoint.LiPointOnShape = liPointOnShape;
            leadPoint.LoPointOnShape = loPointOnShape;
            leadPoint.IsLiloPointOnShapeDifferent = true;
            ((CommonCutLeadPoint)leadPoint).SetLeadObject();
            return true;
        }

        protected override LeadPoint CloneMember()
        {
            return new ManualCommonCutLeadPoint(this);
        }
    }
}
