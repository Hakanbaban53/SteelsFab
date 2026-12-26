using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract(SkipConstructor = true)]
    internal class RemnantLeadPoint : LeadPoint
    {
        public RemnantLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
        }

        public RemnantLeadPoint(RemnantTool remnantTool)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            ArgumentNullException.ThrowIfNull(remnantTool);
            if (ShapeHelper.GetDirection(remnantTool.RemnantParam.Points) == CommonEnums.EArc3PDirection.kCW)
            {
                remnantTool.RemnantParam.Points = [.. remnantTool.RemnantParam.Points.Reverse()];
            }
            IsLiloPointOnShapeDifferent = true;
            DrawObjects = [remnantTool.Clone()];
            OriginalDrawObject = remnantTool;
            RemnantParameter remnantParam = remnantTool.RemnantParam;
            int num = remnantTool.RemnantParam.Points.Length;
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(remnantParam.Points[0], remnantParam.Points[1]));
            LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(remnantParam.Points[num - 2], remnantParam.Points[num - 1]));
            LiPointOnShape = lineTool.LineParam.StartPoint;
            LeadInPoint = lineTool.LineParam.StartPoint;
            LeadOutPoint = shape.LineParam.EndPoint;
            LoPointOnShape = shape.LineParam.EndPoint;
        }

        public RemnantLeadPoint(RemnantTool otherRemnantTool, UpdateLeadPointInput updateLeadPointInput)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CCW;
            SetManualCuttingDirectionSettings(updateLeadPointInput);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            List<IDrawObject> source = updateLeadPointInput.RequireOldLeadPoint().DrawObjects.CloneWithSameId();
            RemnantTool remnantTool = source.FirstOrDefault() as RemnantTool ?? throw new LeadPointFailedException();
            if (ShapeHelper.GetDirection(remnantTool.RemnantParam.Points) != CommonEnums.EArc3PDirection.kCW || LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW)
            {
                remnantTool.RemnantParam.Points = [.. remnantTool.RemnantParam.Points.Reverse()];
            }
            IsLiloPointOnShapeDifferent = true;
            DrawObjects = [remnantTool];
            OriginalDrawObject = otherRemnantTool;
            RemnantParameter remnantParam = remnantTool.RemnantParam;
            int num = remnantTool.RemnantParam.Points.Length;
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(remnantParam.Points[0], remnantParam.Points[1]));
            LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(remnantParam.Points[num - 2], remnantParam.Points[num - 1]));
            LiPointOnShape = lineTool.LineParam.StartPoint;
            LeadInPoint = lineTool.LineParam.StartPoint;
            LeadOutPoint = shape.LineParam.EndPoint;
            LoPointOnShape = shape.LineParam.EndPoint;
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
            DrawObjects.ForEach(drawObject =>
            {
                drawObject.Move(offset);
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
