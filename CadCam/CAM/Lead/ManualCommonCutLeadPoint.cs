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

        private void BuildFromInput(LeadPointInput leadPointInput_0, bool bool_0)
        {
            IDrawObject targetShape = leadPointInput_0.RequireTargetShape();
            CAMShapeTool targetCamShape = leadPointInput_0.RequireTargetCamShape();
            _ = leadPointInput_0.NestedShapesOrEmpty;
            bool isAllowedToValidate = leadPointInput_0.IsAllowedToValidate;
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
                leadPointInput_0.IsValid = LeadValidationHelper.IsValidLeadInOutPoints(closedShapeOuterLayer, ref leadPoint_, bool0: false);
            }
        }

        public static bool GetCommonCutLeadPoint(UnitPoint[] unitPoint0, LeadPoint leadPoint0)
        {
            UnitPoint liPointOnShape = unitPoint0.First();
            UnitPoint loPointOnShape = unitPoint0.Last();
            ArgumentNullException.ThrowIfNull(leadPoint0);
            leadPoint0.LiPointOnShape = liPointOnShape;
            leadPoint0.LoPointOnShape = loPointOnShape;
            leadPoint0.IsLiloPointOnShapeDifferent = true;
            ((CommonCutLeadPoint)leadPoint0).SetLeadObject();
            return true;
        }

        protected override LeadPoint CloneMember()
        {
            return new ManualCommonCutLeadPoint(this);
        }
    }
}
