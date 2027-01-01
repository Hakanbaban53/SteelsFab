using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAM.Commands
{
    /// <summary>
    /// Writes the cuts of a sheet with bevelled edges. A line is written when the next edge starts,
    /// so a move to an edge's start point carries the torch angle of the edge before it.
    /// </summary>
    internal sealed class BevelProgramWriter(StringBuilder program, UnitPoint origin, double materialSpeed,
        Func<double, double> speedForThickness)
    {
        private const string MiddleLoopOnCode = "88";
        private const string MiddleLoopOffCode = "89";

        private readonly Configuration configuration = Configuration.GetConfiguration();
        private readonly StringBuilder header = new();
        private readonly StringBuilder body = new();
        private readonly StringBuilder footer = new();
        private UnitPoint pen = origin;
        private double penX = origin.X;
        private double penY = origin.Y;
        private double writtenSpeed = -1.0;
        private double writtenAzimuth;
        private LeadPoint lead = null!;
        private BevelCuttingType cut;
        private List<BevelCuttingType> cuttingSequence = [];

        private readonly string neutralAxes = LimitTilt
            ? string.Format(CultureInfo.CurrentCulture, "#{0}+0", FormatSigned(Configuration.GetConfiguration().PipeCAxis)) : "#+0+0";

        private readonly record struct ArcPath(UnitPoint Start, UnitPoint End, UnitPoint Center, bool Clockwise);

        private static bool LimitTilt => ExportEssiCommand.LimitTilt;

        private bool IsBevelPass => cut != BevelCuttingType.Side;

        private bool IsMarking => lead.OperationMode == CommonEnums.EOperationMode.Marking;

        private bool HasArcLeadIn => lead.IsLeadInAsArcSelected && !IsMarking;

        private bool HasArcLeadOut => lead.IsLeadOutAsArcSelected && !IsMarking;

        private UnitPoint LeadInContact => lead.IsLiloPointOnShapeDifferent ? lead.LiPointOnShape : lead.LiloPointOnShape;

        private UnitPoint LeadOutContact => lead.IsLiloPointOnShapeDifferent ? lead.LoPointOnShape : lead.LiloPointOnShape;

        public void Write(IReadOnlyList<LeadPoint> leadPoints)
        {
            if (leadPoints.Count > 0)
            {
                WriteSpeed(program, materialSpeed, remember: false);
            }
            foreach (LeadPoint leadPoint in leadPoints)
            {
                if (leadPoint.DrawObjects.IsNullOrEmpty())
                {
                    continue;
                }

                lead = leadPoint;
                cut = lead.Type;
                cuttingSequence = lead.GetCuttingSequence();
                if (lead.CamShape is { } part)
                {
                    _ = program.AppendLine("3");
                    _ = program.AppendLine(CultureInfo.CurrentCulture, $"{part.Id}|{part.UniqueID}");
                    _ = program.AppendLine("4");
                }

                if (cut == BevelCuttingType.Side && lead is RemnantLeadPoint)
                {
                    WriteRemnant();
                }
                else if (cut == BevelCuttingType.Side && !LeadPoint.HasSideAndBevelTransition(lead.DrawObjects))
                {
                    WriteSideContour();
                }
                else
                {
                    WriteBevelContour();
                }
            }
        }

        private void WriteRemnant()
        {
            pen = new UnitPoint(penX, penY);
            _ = header.AppendLine("5");
            MoveTo(lead.LeadInPoint);
            _ = footer.AppendLine("6");
            EndBlock();
            _ = header.AppendLine("7");
            foreach (UnitPoint point in ((RemnantTool)lead.DrawObjects[0]).GetPolylinePoints(isAllPoints: true))
            {
                if (!ExportEssiCommand.IsSameRoundedPoint(point, pen))
                {
                    MoveTo(point);
                }
            }
            if (!IsAtPen(lead.LeadOutPoint))
            {
                MoveTo(lead.LeadOutPoint);
            }
            _ = footer.AppendLine("8");
            EndBlock();
        }

        /// <summary>A straight cut, or the straight pass of a bevelled contour.</summary>
        private void WriteSideContour()
        {
            IBevel? firstBevel = lead.DrawObjects[0].ShapeParam.Bevel;
            WriteSpeed(program, HasHeight(firstBevel) ? ThicknessSpeed(firstBevel) : materialSpeed);
            StartPiercing();
            MoveTo(lead.LeadInPoint, FormatSideLeadInAxes(lead.LeadInObject));
            StartCutting();
            if (HasArcLeadIn)
            {
                if (ExportEssiCommand.HasLength(lead.LeadInObject))
                {
                    ArcTo(LeadInContact, lead.LeadInArcCenterPoint, IsClockwise(lead.LeadInObject), neutralAxes);
                }
            }
            else if (!lead.LeadInPoint.EqualsInPrecision4(pen))
            {
                MoveTo(lead.LeadInPoint, neutralAxes);
            }

            List<IDrawObject> edges = lead.GetLeadPointDrawingBasedOnCuttingDirection(lead)
                ?? throw new LeadPointFailedException();
            ShapeHelper.ArrangeShapesInStartEndFormat(ref edges);
            double azimuth = 0.0;
            for (int i = 0; i < edges.Count; i++)
            {
                IDrawObject edge = edges[i];
                IDrawObject? previous = i > 0 ? edges[i - 1] : null;
                IBevel? bevel = edge.ShapeParam.Bevel;
                cut = BevelCuttingType.Side;
                bool followsLine = IsLine(previous);
                if (previous != null && !followsLine)
                {
                    // Edges without a bevel write the speed before the block, not inside it.
                    WriteSpeed(bevel != null ? body : program, SideSpeed(bevel));
                }

                if (TryGetArc(edge, out ArcPath arc))
                {
                    if (!IsAtPen(arc.Start))
                    {
                        MoveTo(arc.Start, neutralAxes);
                        if (followsLine && bevel is not { FeedRate: 0.0 })
                        {
                            WriteSpeed(body, SideSpeed(bevel));
                        }
                    }
                    ArcTo(arc.End, arc.Center, arc.Clockwise, neutralAxes);
                    continue;
                }
                if (edge is CircleTool { ObjectType: CommonEnums.EShape.Circle } circle)
                {
                    if (!IsAtPen(LeadInContact))
                    {
                        MoveTo(LeadInContact, FormatAxesAtMove(bevel, ref azimuth));
                    }
                    WriteCircle(circle, neutralAxes);
                    continue;
                }

                UnitPoint[] points = edge.GetPolylinePoints(isAllPoints: true);
                for (int j = 0; j < points.Length - 1; j++)
                {
                    if (IsAtPen(points[j]))
                    {
                        continue;
                    }
                    MoveTo(points[j], j == 0 && previous == null ? neutralAxes : FormatAxesAtMove(bevel, ref azimuth));
                    if (followsLine)
                    {
                        followsLine = false;
                        WriteSpeed(body, SideSpeed(bevel));
                    }
                }
                if (i == edges.Count - 1 && !IsAtPen(points[^1]))
                {
                    if (edge.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel)
                    {
                        IBevel lastBevel = EssiHelper.RequireBevel(edge);
                        cut = lastBevel.TopHeight > 0.0 ? BevelCuttingType.Top : BevelCuttingType.Bottom;
                        azimuth = lastBevel.CAxisEndAngle;
                    }
                    MoveTo(points[^1], FormatAxesAtMove(bevel, ref azimuth));
                }
            }

            if (IsMarking)
            {
                _ = footer.AppendLine("10");
            }
            else
            {
                if (lead is not MarkingShapeLeadPoint and not OpenShapeLeadPoint)
                {
                    WriteSideLeadOut(azimuth);
                }
                _ = footer.AppendLine("8");
            }
            EndBlock();
        }

        private void WriteSideLeadOut(double azimuth)
        {
            if (!HasArcLeadOut)
            {
                if (lead.LeadOutLength > 0.0)
                {
                    MoveTo(lead.LeadOutPoint, FormatBevelAxes(lead.LeadOutObject?.ShapeParam.Bevel, azimuth));
                }
                return;
            }
            if (lead.LeadOutRadius > 0.0 && lead.LeadOutLength > 0.0)
            {
                if (!IsAtPen(LeadOutContact))
                {
                    MoveTo(LeadOutContact, FormatAxesAtMove(lead.RequireLeadOutObject().ShapeParam.Bevel, ref azimuth));
                }
                ArcTo(lead.LeadOutPoint, lead.LeadOutArcCenterPoint, IsClockwise(lead.LeadOutObject),
                    FormatBevelAxes(lead.LeadOutObject?.ShapeParam.Bevel, azimuth));
            }
        }

        /// <summary>
        /// A top or bottom bevel pass or, when <see cref="cut"/> is Side, a contour that changes between
        /// straight and fully bevelled edges in one pass.
        /// </summary>
        private void WriteBevelContour()
        {
            IDrawObject leadIn = lead.RequireLeadInObject();
            if (IsBevelPass)
            {
                WriteBevelSpeed(program, EssiHelper.RequireBevel(lead.DrawObjects[0]));
            }
            else
            {
                WriteTransitionSpeed(program, leadIn);
            }
            StartPiercing();
            double azimuth = (IsBevelPass ? EssiHelper.RequireBevel(leadIn) : leadIn.ShapeParam.Bevel)?.CAxisStartAngle ?? 0.0;
            double piercingAzimuth = azimuth;
            MoveTo(lead.LeadInPoint, IsBevelPass
                ? FormatAxesAtMove(leadIn.ShapeParam.Bevel, ref piercingAzimuth) : FormatAxes(leadIn, azimuth));
            IBevel? piercingBevel = lead.LeadInLength == 0.0 ? lead.DrawObjects[0].ShapeParam.Bevel : leadIn.ShapeParam.Bevel;
            if (piercingBevel != null && lead.IsBevelPiercing)
            {
                _ = body.AppendLine("+0+0#" + FormatSigned(piercingBevel.CAxisStartAngle) +
                    FormatSigned(cut == BevelCuttingType.Top ? piercingBevel.TopAngle : piercingBevel.BottomAngle));
            }
            StartCutting();

            double endAzimuth = leadIn.ShapeParam.Bevel?.CAxisEndAngle ?? 0.0;
            writtenAzimuth = azimuth;
            if (HasArcLeadIn)
            {
                if (ExportEssiCommand.HasLength(leadIn))
                {
                    TurnTorch(leadIn, azimuth, endAzimuth);
                    ArcTo(LeadInContact, lead.LeadInArcCenterPoint, clockwise: false, FormatAxes(leadIn, endAzimuth));
                    writtenAzimuth = endAzimuth;
                }
            }
            else if (!lead.LeadInPoint.EqualsInPrecision4(pen))
            {
                TurnTorch(leadIn, azimuth, endAzimuth);
                MoveTo(lead.LeadInPoint, FormatAxes(leadIn, endAzimuth));
            }

            WriteBevelEdges(ref azimuth, ref endAzimuth);
            if (IsMarking)
            {
                _ = footer.AppendLine("10");
            }
            else
            {
                WriteBevelLeadOut(azimuth, endAzimuth);
                _ = footer.AppendLine("8");
            }
            EndBlock();
        }

        private void WriteBevelEdges(ref double azimuth, ref double endAzimuth)
        {
            List<IDrawObject> edges = lead.GetLeadPointDrawingBasedOnCuttingDirection(lead)
                ?? throw new LeadPointFailedException();
            List<IDrawObject> middleLoops = LoopHelper.GetMiddleLoopObjects(edges) ?? [];
            for (int i = 0; i < edges.Count; i++)
            {
                IDrawObject edge = edges[i];
                IDrawObject? previous = i > 0 ? edges[i - 1] : null;
                double previousAzimuth = azimuth;
                double previousEndAzimuth = endAzimuth;
                if (IsBevelPass || edge.ShapeParam.HasBevel())
                {
                    IBevel bevel = EssiHelper.RequireBevel(edge);
                    azimuth = bevel.CAxisStartAngle;
                    endAzimuth = bevel.CAxisEndAngle;
                }
                bool speedPending = IsLine(previous);
                if (previous != null && !speedPending)
                {
                    WriteEdgeSpeed(edge);
                }

                if (TryGetArc(edge, out ArcPath arc))
                {
                    if (!IsAtPen(arc.Start))
                    {
                        if (previous == null)
                        {
                            CutTo(arc.Start, lead.LeadInObject, previousAzimuth, previousEndAzimuth, markLoop: false);
                        }
                        else
                        {
                            if (!IsBevelPass)
                            {
                                WriteTransitionSpeed(body, previous);
                            }
                            else if (speedPending)
                            {
                                speedPending = false;
                                WriteEdgeSpeed(edge);
                            }
                            CutTo(arc.Start, previous, previousAzimuth, previousEndAzimuth);
                        }
                    }
                    if (speedPending)
                    {
                        WriteEdgeSpeed(edge);
                    }
                    TurnTorch(edge, azimuth, endAzimuth);
                    AppendCut(edge, ArcLine(arc.End, arc.Center, arc.Clockwise, FormatAxes(edge, endAzimuth)));
                    writtenAzimuth = endAzimuth;
                    continue;
                }
                if (edge is CircleTool { ObjectType: CommonEnums.EShape.Circle } circle)
                {
                    TurnTorch(edge, azimuth, endAzimuth);
                    MoveTo(LeadInContact, FormatAxes(edge, endAzimuth));
                    TurnTorch(edge, azimuth, endAzimuth);
                    WriteCircle(circle, FormatAxes(edge, endAzimuth));
                    writtenAzimuth = endAzimuth;
                    continue;
                }

                UnitPoint[] points = edge.GetPolylinePoints(isAllPoints: true);
                for (int j = 0; j < points.Length - 1; j++)
                {
                    if (IsAtPen(points[j]))
                    {
                        continue;
                    }
                    if (IsBevelPass)
                    {
                        CutTo(points[j], previous ?? edge, previousAzimuth, previousEndAzimuth, markLoop: previous != null);
                        if (speedPending)
                        {
                            speedPending = false;
                            WriteEdgeSpeed(edge);
                        }
                    }
                    else if (j == 0 && previous == null)
                    {
                        CutTo(points[j], lead.LeadInObject, previousAzimuth, previousEndAzimuth, markLoop: false);
                    }
                    else
                    {
                        IDrawObject cutEdge = j == 0 && previous != null ? previous : edge;
                        WriteTransitionSpeed(body, cutEdge);
                        CutTo(points[j], cutEdge, previousAzimuth, previousEndAzimuth);
                    }
                }
                if (i == edges.Count - 1 && !IsAtPen(points[^1]))
                {
                    if (!IsBevelPass || speedPending)
                    {
                        WriteEdgeSpeed(edge);
                    }
                    CutTo(points[^1], edge, azimuth, endAzimuth);
                }
            }

            void CutTo(UnitPoint point, IDrawObject? edge, double startAzimuth, double finalAzimuth, bool markLoop = true)
            {
                TurnTorch(edge, startAzimuth, finalAzimuth);
                string line = MoveLine(point, FormatAxes(edge, finalAzimuth));
                AppendCut(markLoop ? edge : null, line);
            }

            void AppendCut(IDrawObject? edge, string line)
            {
                bool isMiddleLoop = edge != null && middleLoops.Contains(edge);
                if (isMiddleLoop)
                {
                    _ = body.AppendLine(MiddleLoopOnCode);
                }
                _ = body.AppendLine(line);
                if (isMiddleLoop)
                {
                    _ = body.AppendLine(MiddleLoopOffCode);
                }
            }
        }

        private void WriteBevelLeadOut(double azimuth, double endAzimuth)
        {
            IDrawObject leadOut = lead.RequireLeadOutObject();
            if (IsBevelPass || leadOut.ShapeParam.HasBevel())
            {
                IBevel bevel = EssiHelper.RequireBevel(leadOut);
                azimuth = bevel.CAxisStartAngle;
                endAzimuth = bevel.CAxisEndAngle;
            }
            if (!HasArcLeadOut)
            {
                if (lead.LeadOutLength > 0.0)
                {
                    TurnTorch(leadOut, azimuth, endAzimuth);
                    MoveTo(lead.LeadOutPoint, FormatAxes(leadOut, endAzimuth));
                }
                return;
            }
            if (lead.LeadOutRadius > 0.0 && lead.LeadOutLength > 0.0)
            {
                if (!IsAtPen(LeadOutContact))
                {
                    MoveTo(LeadOutContact, IsBevelPass
                        ? FormatAxesAtMove(leadOut.ShapeParam.Bevel, ref azimuth) : FormatAxes(leadOut, azimuth));
                }
                TurnTorch(leadOut, azimuth, endAzimuth);
                ArcTo(lead.LeadOutPoint, lead.LeadOutArcCenterPoint, clockwise: false, FormatAxes(leadOut, endAzimuth));
            }
        }

        private void StartPiercing()
        {
            pen = new UnitPoint(penX, penY);
            _ = header.AppendLine("5");
            if (configuration.BevelSetting.HeightControl)
            {
                _ = header.AppendLine("78");
            }
        }

        private void StartCutting()
        {
            _ = footer.AppendLine("6");
            EndBlock();
            _ = header.AppendLine(IsMarking ? "9" : "7");
            if (configuration.BevelSetting.HeightControl)
            {
                _ = header.AppendLine("77");
            }
        }

        private void EndBlock()
        {
            ExportEssiCommand.AppendCutBlock(header, body, footer, program);
        }

        private void MoveTo(UnitPoint point, string axes = "")
        {
            _ = body.AppendLine(MoveLine(point, axes));
        }

        private string MoveLine(UnitPoint point, string axes)
        {
            return ExportEssiCommand.FormatMove(point, ref pen, ref penX, ref penY) + axes;
        }

        private void ArcTo(UnitPoint end, UnitPoint center, bool clockwise, string axes)
        {
            _ = body.AppendLine(ArcLine(end, center, clockwise, axes));
        }

        private string ArcLine(UnitPoint end, UnitPoint center, bool clockwise, string axes)
        {
            UnitPoint start = pen;
            return MoveLine(end, ExportEssiCommand.FormatOffset(center, ref start) + (clockwise ? "-" : "+") + axes);
        }

        private void WriteCircle(CircleTool circle, string axes)
        {
            UnitPoint start = pen;
            UnitPoint end = pen;
            _ = body.AppendLine(ExportEssiCommand.FormatOffset(end, ref end) +
                ExportEssiCommand.FormatOffset(circle.CircleParam.CenterPoint, ref start) +
                (lead.CuttingDirection == CommonEnums.ERotationDirection.CW ? "-" : "+") + axes);
        }

        private bool IsAtPen(UnitPoint point)
        {
            return ExportEssiCommand.IsSamePoint(point, pen);
        }

        private static bool IsLine(IDrawObject? edge)
        {
            return edge?.ObjectType == CommonEnums.EShape.Line;
        }

        private static bool IsClockwise(IDrawObject? leadArc)
        {
            return EssiHelper.GetLeadArcDirection(leadArc) == CommonEnums.EArc3PDirection.kCW;
        }

        private static bool TryGetArc(IDrawObject edge, out ArcPath path)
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

        private void WriteSpeed(StringBuilder target, double speed, bool remember = true)
        {
            if (speed != writtenSpeed && !(speed < 1.0))
            {
                _ = target.AppendLine("39");
                _ = target.AppendLine(speed.ToString(CultureInfo.CurrentCulture));
            }
            if (remember && speed > 0.0)
            {
                writtenSpeed = speed;
            }
        }

        private double SideSpeed(IBevel? bevel)
        {
            return bevel == null ? materialSpeed : bevel.FeedRate == 0.0 ? ThicknessSpeed(bevel) : bevel.FeedRate;
        }

        private double ThicknessSpeed(IBevel bevel)
        {
            return speedForThickness(BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevel, cut, cuttingSequence));
        }

        private void WriteEdgeSpeed(IDrawObject edge)
        {
            if (!IsBevelPass)
            {
                WriteTransitionSpeed(body, edge);
            }
            else if (edge.ShapeParam.HasBevel())
            {
                WriteBevelSpeed(body, edge.ShapeParam.Bevel);
            }
        }

        private void WriteTransitionSpeed(StringBuilder target, IDrawObject edge)
        {
            IBevel? bevel = edge.ShapeParam.Bevel;
            WriteSpeed(target, bevel is { IsTemp: false } ? bevel.FeedRate
                : HasHeight(bevel) ? ThicknessSpeed(bevel) : materialSpeed);
        }

        private void WriteBevelSpeed(StringBuilder target, IBevel bevel)
        {
            double thickness = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevel, cut, cuttingSequence);
            WriteSpeed(target, BevelOffset.GetBevelCuttingSpeed(
                cut == BevelCuttingType.Top ? bevel.TopAngle : bevel.BottomAngle, thickness));
        }

        private static bool HasHeight([NotNullWhen(true)] IBevel? bevel)
        {
            return bevel is { TopHeight: > 0.0 } or { BottomHeight: > 0.0 };
        }

        private void TurnTorch(IDrawObject? edge, double azimuth, double endAzimuth)
        {
            const string noMove = "+0+0#+0+0";
            string turn = IsBevelPass ? FormatBevelTurn(edge, azimuth)
                : writtenAzimuth == azimuth ? string.Empty
                : EssiHelper.FormatStationaryTransition(edge?.ShapeParam.Bevel, azimuth, neutralAxes, includeZeroTilt: true, LimitTilt);
            if (!string.IsNullOrWhiteSpace(turn) && turn != noMove)
            {
                _ = body.AppendLine(turn);
                writtenAzimuth = endAzimuth;
            }
        }

        private string FormatBevelTurn(IDrawObject? edge, double azimuth)
        {
            if (edge?.ShapeParam.Bevel is not { } bevel || Math.Abs(writtenAzimuth - azimuth) <= 1.2)
            {
                return string.Empty;
            }
            double tilt = EssiHelper.GetTilt(bevel, cut, LimitTilt);
            return EssiHelper.WithStationaryMove(EssiHelper.FormatAngles(tilt == 0 ? writtenAzimuth : azimuth, tilt));
        }

        private string FormatAxes(IDrawObject? edge, double azimuth)
        {
            IBevel? bevel = edge?.ShapeParam.Bevel;
            return IsBevelPass ? FormatBevelAxes(bevel, azimuth)
                : EssiHelper.FormatTransition(bevel, azimuth, neutralAxes, LimitTilt);
        }

        private string FormatBevelAxes(IBevel? bevel, double azimuth)
        {
            return EssiHelper.FormatBevel(bevel, azimuth, cut, neutralAxes, LimitTilt);
        }

        private string FormatAxesAtMove(IBevel? bevel, ref double azimuth)
        {
            if (LimitTilt)
            {
                azimuth = configuration.PipeCAxis;
                return EssiHelper.FormatAngles(azimuth, 0);
            }
            return FormatBevelAxes(bevel, azimuth);
        }

        private static string FormatSideLeadInAxes(IDrawObject? leadIn)
        {
            return LimitTilt && leadIn != null
                ? EssiHelper.FormatAngles(Configuration.GetConfiguration().PipeCAxis, BevelDAngleRange.ValidateDAngle(leadIn.ShapeParam.DAngle))
                : "#+0+0";
        }

        private static string FormatSigned(double value)
        {
            return (value >= 0.0 ? "+" : string.Empty) + value.ToString(CultureInfo.CurrentCulture);
        }
    }
}
