using SteelsCAM.CadCam.CAM.Remnants;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class RemnantLeadPoint : LeadPoint
    {
        public RemnantLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        public RemnantLeadPoint(RemnantTool remnantTool0)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            ArgumentNullException.ThrowIfNull(remnantTool0);
            if (ShapeHelper.GetDirection(remnantTool0.RemnantParam.Points) == CommonEnums.EArc3PDirection.kCW)
            {
                remnantTool0.RemnantParam.Points = [.. remnantTool0.RemnantParam.Points.Reverse()];
            }
            IsLiloPointOnShapeDifferent = true;
            DrawObjects = [remnantTool0.Clone()];
            OriginalDrawObject = remnantTool0;
            RemnantParameter remnantParam = remnantTool0.RemnantParam;
            int num = remnantTool0.RemnantParam.Points.Length;
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(remnantParam.Points[0], remnantParam.Points[1]));
            LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(remnantParam.Points[num - 2], remnantParam.Points[num - 1]));
            LiPointOnShape = lineTool.LineParam.StartPoint;
            LeadInPoint = lineTool.LineParam.StartPoint;
            LeadOutPoint = lineTool2.LineParam.EndPoint;
            LoPointOnShape = lineTool2.LineParam.EndPoint;
        }

        public RemnantLeadPoint(RemnantTool remnantTool0, UpdateLeadPointInput updateLeadPointInput0)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CCW;
            SetManualCuttingDirectionSettings(updateLeadPointInput0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            List<IDrawObject> source = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.CloneWithSameId();
            RemnantTool remnantTool = source.FirstOrDefault() as RemnantTool ?? throw new LeadPointFailedException();
            if (ShapeHelper.GetDirection(remnantTool.RemnantParam.Points) != CommonEnums.EArc3PDirection.kCW || LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW)
            {
                remnantTool.RemnantParam.Points = [.. remnantTool.RemnantParam.Points.Reverse()];
            }
            IsLiloPointOnShapeDifferent = true;
            DrawObjects = [remnantTool];
            OriginalDrawObject = remnantTool0;
            RemnantParameter remnantParam = remnantTool.RemnantParam;
            int num = remnantTool.RemnantParam.Points.Length;
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(remnantParam.Points[0], remnantParam.Points[1]));
            LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(remnantParam.Points[num - 2], remnantParam.Points[num - 1]));
            LiPointOnShape = lineTool.LineParam.StartPoint;
            LeadInPoint = lineTool.LineParam.StartPoint;
            LeadOutPoint = lineTool2.LineParam.EndPoint;
            LoPointOnShape = lineTool2.LineParam.EndPoint;
        }

        public override bool Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            return true;
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            LiloPointOnShape += offset;
            LeadInPoint += offset;
            LeadOutPoint += offset;
            if (IsLeadInAsArcSelected)
            {
                LeadInArcCenterPoint += offset;
            }
            if (IsLeadOutAsArcSelected)
            {
                LeadOutArcCenterPoint += offset;
            }
            DrawObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.Move(offset);
            });
            LeadInObject?.Move(offset);
            LeadOutObject?.Move(offset);
            return true;
        }

        protected override LeadPoint CloneMember()
        {
            return new RemnantLeadPoint(this);
        }
    }
}
