using System;
using System.Collections.Generic;
using System.Text;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAM.Commands
{
    /// <summary>
    /// The moves, arcs and cut blocks that every ESSI program shares. Moves are relative, so the pen
    /// position is tracked both exactly and as the sum of the written moves.
    /// </summary>
    internal abstract class CutProgramWriter(StringBuilder program, UnitPoint origin, bool heightControl)
    {
        private readonly StringBuilder footer = new();
        private UnitPoint pen = origin;
        private double penX = origin.X;
        private double penY = origin.Y;

        protected readonly record struct ArcPath(UnitPoint Start, UnitPoint End, UnitPoint Center, bool Clockwise);

        protected StringBuilder Program { get; } = program;

        protected StringBuilder Header { get; } = new();

        protected StringBuilder Body { get; } = new();

        protected LeadPoint Lead { get; private set; } = null!;

        protected bool IsMarking => Lead.OperationMode == CommonEnums.EOperationMode.Marking;

        protected bool HasArcLeadIn => Lead.IsLeadInAsArcSelected && !IsMarking;

        protected bool HasArcLeadOut => Lead.IsLeadOutAsArcSelected && !IsMarking;

        protected UnitPoint LeadInContact => Lead.IsLiloPointOnShapeDifferent ? Lead.LiPointOnShape : Lead.LiloPointOnShape;

        protected UnitPoint LeadOutContact => Lead.IsLiloPointOnShapeDifferent ? Lead.LoPointOnShape : Lead.LiloPointOnShape;

        public virtual void Write(IReadOnlyList<LeadPoint> leadPoints)
        {
            foreach (LeadPoint leadPoint in leadPoints)
            {
                if (leadPoint.DrawObjects.IsNullOrEmpty())
                {
                    continue;
                }

                Lead = leadPoint;
                if (Lead.CamShape is { } part)
                {
                    _ = Program.AppendLine("3");
                    _ = Program.AppendLine(FormatPartLabel(part));
                    _ = Program.AppendLine("4");
                }
                WriteContour();
            }
        }

        protected abstract void WriteContour();

        protected virtual string FormatPartLabel(CAMShapeTool part)
        {
            return $"{part.Id}|{part.UniqueID}";
        }

        protected void WriteRemnant()
        {
            pen = new UnitPoint(penX, penY);
            _ = Header.AppendLine("5");
            MoveTo(Lead.LeadInPoint);
            _ = footer.AppendLine("6");
            EndBlock();
            _ = Header.AppendLine("7");
            foreach (UnitPoint point in ((RemnantTool)Lead.DrawObjects[0]).GetPolylinePoints(isAllPoints: true))
            {
                if (!IsAtPenRounded(point))
                {
                    MoveTo(point);
                }
            }
            if (!IsAtPen(Lead.LeadOutPoint))
            {
                MoveTo(Lead.LeadOutPoint);
            }
            _ = footer.AppendLine("8");
            EndBlock();
        }

        protected void StartPiercing()
        {
            pen = new UnitPoint(penX, penY);
            _ = Header.AppendLine("5");
            if (heightControl)
            {
                _ = Header.AppendLine("78");
            }
        }

        protected void StartCutting()
        {
            _ = footer.AppendLine("6");
            EndBlock();
            _ = Header.AppendLine(IsMarking ? "9" : "7");
            if (heightControl)
            {
                _ = Header.AppendLine("77");
            }
        }

        private void EndBlock()
        {
            if (Body.Length > 0)
            {
                if (Header.Length > 0)
                {
                    _ = Program.AppendLine(Header.ToString().Trim());
                }
                _ = Program.AppendLine(Body.ToString().Trim());
                if (footer.Length > 0)
                {
                    _ = Program.AppendLine(footer.ToString().Trim());
                }
            }
            _ = Header.Clear();
            _ = Body.Clear();
            _ = footer.Clear();
        }

        protected void MoveTo(UnitPoint point, string axes = "")
        {
            _ = Body.AppendLine(MoveLine(point, axes));
        }

        protected string MoveLine(UnitPoint point, string axes)
        {
            UnitPoint move = point - pen;
            pen = point;
            penX += move.X;
            penY += move.Y;
            return FormatMove(move) + axes;
        }

        protected void ArcTo(UnitPoint end, UnitPoint center, bool clockwise, string axes)
        {
            _ = Body.AppendLine(ArcLine(end, center, clockwise, axes));
        }

        protected string ArcLine(UnitPoint end, UnitPoint center, bool clockwise, string axes)
        {
            string offset = FormatMove(center - pen);
            return MoveLine(end, offset + (clockwise ? "-" : "+") + axes);
        }

        protected void WriteCircle(CircleTool circle, bool clockwise, string axes)
        {
            _ = Body.AppendLine("+0+0" + FormatMove(circle.CircleParam.CenterPoint - pen) + (clockwise ? "-" : "+") + axes);
        }

        protected bool IsAtPen(UnitPoint point)
        {
            return point.EqualsInPrecision(pen, CommonConstants.EssiPrecision);
        }

        private bool IsAtPenRounded(UnitPoint point)
        {
            UnitPoint move = point - pen;
            return Math.Round(move.X, 1) == 0.0 && Math.Round(move.Y, 1) == 0.0;
        }

        protected static bool IsClockwise(IDrawObject? leadArc)
        {
            return EssiHelper.GetLeadArcDirection(leadArc) == CommonEnums.EArc3PDirection.kCW;
        }

        protected static bool TryGetArc(IDrawObject edge, out ArcPath path)
        {
            switch (edge)
            {
                case CurveTool { ObjectType: CommonEnums.EShape.Curve, CurveParam: var curve }:
                    path = new(curve.StartPoint, curve.EndPoint, curve.CenterPoint, curve.Direction == CommonEnums.EArc3PDirection.kCW);
                    return true;
                case ArcTool { ObjectType: CommonEnums.EShape.Arc, ArcParam: var arc }:
                    path = new(arc.StartPoint, arc.EndPoint, arc.CenterPoint, arc.Direction == CommonEnums.EArc3PDirection.kCW);
                    return true;
                default:
                    path = default;
                    return false;
            }
        }

        protected static bool HasLength(IDrawObject? edge)
        {
            if (edge == null)
            {
                return false;
            }
            double length = ShapeHelper.GetShapeLength(edge);
            return length != -1.0 && !length.EqualsInPrecision4(0.0);
        }

        protected void FinishCutting()
        {
            _ = footer.AppendLine(IsMarking ? "10" : "8");
            EndBlock();
        }

        private static string FormatMove(UnitPoint move)
        {
            return FormatUnits(move.X) + FormatUnits(move.Y);
        }

        private static string FormatUnits(double value)
        {
            double units = value * 10.0;
            return (units >= 0.0 ? "+" : string.Empty) + units.DecimalPlaceNoRounding();
        }
    }
}
