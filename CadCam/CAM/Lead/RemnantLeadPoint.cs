using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class RemnantLeadPoint : LeadPoint
    {
        public RemnantLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
        }

        public RemnantLeadPoint(RemnantTool remnantTool_0)
        {
            CuttingDirection = CommonEnums.eRotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            if (ShapeHelper.GetDirection(remnantTool_0.RemnantParam.Points) == CommonEnums.eArc3PDirection.kCW)
            {
                remnantTool_0.RemnantParam.Points = remnantTool_0.RemnantParam.Points.Reverse().ToArray();
            }
            IsLiloPointOnShapeDifferent = true;
            DrawObjects = new List<IDrawObject> { remnantTool_0.Clone() };
            OriginalDrawObject = remnantTool_0;
            RemnantParameter remnantParam = remnantTool_0.RemnantParam;
            int num = remnantTool_0.RemnantParam.Points.Length;
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(remnantParam.Points[0], remnantParam.Points[1]));
            LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(remnantParam.Points[num - 2], remnantParam.Points[num - 1]));
            LiPointOnShape = lineTool.LineParam.StartPoint;
            LeadInPoint = lineTool.LineParam.StartPoint;
            LeadOutPoint = lineTool2.LineParam.EndPoint;
            LoPointOnShape = lineTool2.LineParam.EndPoint;
        }

        public RemnantLeadPoint(RemnantTool remnantTool_0, UpdateLeadPointInput updateLeadPointInput_0)
        {
            CuttingDirection = CommonEnums.eRotationDirection.CCW;
            SetManualCuttingDirectionSettings(updateLeadPointInput_0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
            List<IDrawObject> source = updateLeadPointInput_0.OldLeadPoint.DrawObjects.CloneWithSameId();
            RemnantTool remnantTool = source.FirstOrDefault() as RemnantTool;
            if (ShapeHelper.GetDirection(remnantTool.RemnantParam.Points) != CommonEnums.eArc3PDirection.kCW || LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW)
            {
                remnantTool.RemnantParam.Points = remnantTool.RemnantParam.Points.Reverse().ToArray();
            }
            IsLiloPointOnShapeDifferent = true;
            DrawObjects = new List<IDrawObject> { remnantTool };
            OriginalDrawObject = remnantTool_0;
            RemnantParameter remnantParam = remnantTool.RemnantParam;
            int num = remnantTool.RemnantParam.Points.Length;
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(remnantParam.Points[0], remnantParam.Points[1]));
            LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(remnantParam.Points[num - 2], remnantParam.Points[num - 1]));
            LiPointOnShape = lineTool.LineParam.StartPoint;
            LeadInPoint = lineTool.LineParam.StartPoint;
            LeadOutPoint = lineTool2.LineParam.EndPoint;
            LoPointOnShape = lineTool2.LineParam.EndPoint;
        }

        public override bool Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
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
            DrawObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.Move(offset);
            });
            if (LeadInObject != null)
            {
                LeadInObject.Move(offset);
            }
            if (LeadOutObject != null)
            {
                LeadOutObject.Move(offset);
            }
            return true;
        }

        protected override LeadPoint CloneMember()
        {
            return new RemnantLeadPoint(this);
        }
    }
}
