using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAM.Commands
{
    /// <summary>
    /// Writes the cuts of a sheet or pipe without bevels. On a pipe every move carries the torch tilt
    /// of the last finished edge, also across contours.
    /// </summary>
    internal sealed class PlainProgramWriter(StringBuilder program, UnitPoint origin, bool isPipe)
        : CutProgramWriter(program, origin, heightControl: false)
    {
        private string axes = string.Empty;

        protected override string FormatPartLabel(CAMShapeTool part)
        {
            return isPipe ? part.Id : base.FormatPartLabel(part);
        }

        protected override void WriteContour()
        {
            if (Lead is RemnantLeadPoint)
            {
                WriteRemnant();
                return;
            }

            StartPiercing();
            MoveTo(Lead.LeadInPoint);
            StartCutting();
            if (HasArcLeadIn && HasLength(Lead.LeadInObject))
            {
                ArcTo(LeadInContact, Lead.LeadInArcCenterPoint, IsClockwise(Lead.LeadInObject), axes);
            }
            WriteEdges();
            if (!IsMarking && Lead is not MarkingShapeLeadPoint and not OpenShapeLeadPoint)
            {
                WriteLeadOut();
            }
            FinishCutting();
        }

        private void WriteEdges()
        {
            List<IDrawObject> edges = Lead.GetLeadPointDrawingBasedOnCuttingDirection(Lead)
                ?? throw new LeadPointFailedException();
            ShapeHelper.ArrangeShapesInStartEndFormat(ref edges);
            for (int i = 0; i < edges.Count; i++)
            {
                IDrawObject edge = edges[i];
                if (i > 0)
                {
                    SetAxes(edges[i - 1]);
                }

                if (TryGetArc(edge, out ArcPath arc))
                {
                    MoveToIfAway(arc.Start);
                    SetAxes(edge);
                    ArcTo(arc.End, arc.Center, arc.Clockwise, axes);
                    continue;
                }
                if (edge is CircleTool { ObjectType: CommonEnums.EShape.Circle } circle)
                {
                    MoveToIfAway(LeadInContact);
                    WriteCircle(circle, Lead.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW, axes);
                    continue;
                }

                UnitPoint[] points = edge.GetPolylinePoints(isAllPoints: true);
                for (int j = 0; j < points.Length - 1; j++)
                {
                    MoveToIfAway(points[j]);
                }
                if (i == edges.Count - 1)
                {
                    SetAxes(edge);
                    MoveToIfAway(points[^1]);
                }
            }
        }

        private void WriteLeadOut()
        {
            if (!HasArcLeadOut)
            {
                if (Lead.LeadOutLength > 0.0)
                {
                    MoveTo(Lead.LeadOutPoint, axes);
                }
            }
            else if (Lead.LeadOutRadius > 0.0 && Lead.LeadOutLength > 0.0)
            {
                MoveToIfAway(LeadOutContact);
                ArcTo(Lead.LeadOutPoint, Lead.LeadOutArcCenterPoint, IsClockwise(Lead.LeadOutObject), axes);
            }
        }

        private void MoveToIfAway(UnitPoint point)
        {
            if (!IsAtPen(point))
            {
                MoveTo(point, axes);
            }
        }

        private void SetAxes(IDrawObject edge)
        {
            if (isPipe)
            {
                double tilt = BevelDAngleRange.ValidateDAngle(edge.ShapeParam.DAngle);
                axes = "#+0" + (tilt >= 0.0 ? "+" : string.Empty) + tilt.ToString(CultureInfo.CurrentCulture);
            }
        }
    }
}
