using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Lead;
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
        : CutProgramWriter(program, origin, Configuration.GetConfiguration().BevelSetting.HeightControl)
    {
        private const string MiddleLoopOnCode = "88";
        private const string MiddleLoopOffCode = "89";

        private readonly Configuration configuration = Configuration.GetConfiguration();
        private double writtenSpeed = -1.0;
        private double writtenAzimuth;
        private BevelCuttingType cut;
        private List<BevelCuttingType> cuttingSequence = [];

        private readonly string neutralAxes = LimitTilt
            ? string.Format(CultureInfo.CurrentCulture, "#{0}+0", FormatSigned(Configuration.GetConfiguration().PipeCAxis)) : "#+0+0";

        private static bool LimitTilt => ExportEssiCommand.LimitTilt;

        private bool IsBevelPass => cut != BevelCuttingType.Side;

        public override void Write(IReadOnlyList<LeadPoint> leadPoints)
        {
            if (leadPoints.Count > 0)
            {
                WriteSpeed(Program, materialSpeed, remember: false);
            }
            base.Write(leadPoints);
        }

        protected override void WriteContour()
        {
            cut = Lead.Type;
            cuttingSequence = Lead.GetCuttingSequence();
            if (cut == BevelCuttingType.Side && Lead is RemnantLeadPoint)
            {
                WriteRemnant();
            }
            else if (cut == BevelCuttingType.Side && !LeadPoint.HasSideAndBevelTransition(Lead.DrawObjects))
            {
                WriteSideContour();
            }
            else
            {
                WriteBevelContour();
            }
        }

        /// <summary>A straight cut, or the straight pass of a bevelled contour.</summary>
        private void WriteSideContour()
        {
            IBevel? firstBevel = Lead.DrawObjects[0].ShapeParam.Bevel;
            WriteSpeed(Program, HasHeight(firstBevel) ? ThicknessSpeed(firstBevel) : materialSpeed);
            StartPiercing();
            MoveTo(Lead.LeadInPoint, FormatSideLeadInAxes(Lead.LeadInObject));
            StartCutting();
            if (HasArcLeadIn && HasLength(Lead.LeadInObject))
            {
                ArcTo(LeadInContact, Lead.LeadInArcCenterPoint, IsClockwise(Lead.LeadInObject), neutralAxes);
            }

            List<IDrawObject> edges = Lead.GetLeadPointDrawingBasedOnCuttingDirection(Lead)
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
                    WriteSpeed(bevel != null ? Body : Program, SideSpeed(bevel));
                }

                if (TryGetArc(edge, out ArcPath arc))
                {
                    if (!IsAtPen(arc.Start))
                    {
                        MoveTo(arc.Start, neutralAxes);
                        if (followsLine && bevel is not { FeedRate: 0.0 })
                        {
                            WriteSpeed(Body, SideSpeed(bevel));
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
                    WriteCircle(circle, Lead.CuttingDirection == CommonEnums.ERotationDirection.CW, neutralAxes);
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
                        WriteSpeed(Body, SideSpeed(bevel));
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

            if (!IsMarking && Lead is not MarkingShapeLeadPoint and not OpenShapeLeadPoint)
            {
                WriteSideLeadOut(azimuth);
            }
            FinishCutting();
        }

        private void WriteSideLeadOut(double azimuth)
        {
            if (!HasArcLeadOut)
            {
                if (Lead.LeadOutLength > 0.0)
                {
                    MoveTo(Lead.LeadOutPoint, FormatBevelAxes(Lead.LeadOutObject?.ShapeParam.Bevel, azimuth));
                }
                return;
            }
            if (Lead.LeadOutRadius > 0.0 && Lead.LeadOutLength > 0.0)
            {
                if (!IsAtPen(LeadOutContact))
                {
                    MoveTo(LeadOutContact, FormatAxesAtMove(Lead.RequireLeadOutObject().ShapeParam.Bevel, ref azimuth));
                }
                ArcTo(Lead.LeadOutPoint, Lead.LeadOutArcCenterPoint, IsClockwise(Lead.LeadOutObject),
                    FormatBevelAxes(Lead.LeadOutObject?.ShapeParam.Bevel, azimuth));
            }
        }

        /// <summary>
        /// A top or bottom bevel pass or, when <see cref="cut"/> is Side, a contour that changes between
        /// straight and fully bevelled edges in one pass.
        /// </summary>
        private void WriteBevelContour()
        {
            IDrawObject leadIn = Lead.RequireLeadInObject();
            if (IsBevelPass)
            {
                WriteBevelSpeed(Program, EssiHelper.RequireBevel(Lead.DrawObjects[0]));
            }
            else
            {
                WriteTransitionSpeed(Program, leadIn);
            }
            StartPiercing();
            double azimuth = (IsBevelPass ? EssiHelper.RequireBevel(leadIn) : leadIn.ShapeParam.Bevel)?.CAxisStartAngle ?? 0.0;
            double piercingAzimuth = azimuth;
            MoveTo(Lead.LeadInPoint, IsBevelPass
                ? FormatAxesAtMove(leadIn.ShapeParam.Bevel, ref piercingAzimuth) : FormatAxes(leadIn, azimuth));
            IBevel? piercingBevel = Lead.LeadInLength == 0.0 ? Lead.DrawObjects[0].ShapeParam.Bevel : leadIn.ShapeParam.Bevel;
            if (piercingBevel != null && Lead.IsBevelPiercing)
            {
                _ = Body.AppendLine("+0+0#" + FormatSigned(piercingBevel.CAxisStartAngle) +
                    FormatSigned(cut == BevelCuttingType.Top ? piercingBevel.TopAngle : piercingBevel.BottomAngle));
            }
            StartCutting();

            double endAzimuth = leadIn.ShapeParam.Bevel?.CAxisEndAngle ?? 0.0;
            writtenAzimuth = azimuth;
            if (HasArcLeadIn && HasLength(leadIn))
            {
                TurnTorch(leadIn, azimuth, endAzimuth);
                ArcTo(LeadInContact, Lead.LeadInArcCenterPoint, clockwise: false, FormatAxes(leadIn, endAzimuth));
                writtenAzimuth = endAzimuth;
            }

            WriteBevelEdges(ref azimuth, ref endAzimuth);
            if (!IsMarking)
            {
                WriteBevelLeadOut(azimuth, endAzimuth);
            }
            FinishCutting();
        }

        private void WriteBevelEdges(ref double azimuth, ref double endAzimuth)
        {
            List<IDrawObject> edges = Lead.GetLeadPointDrawingBasedOnCuttingDirection(Lead)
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
                            CutTo(arc.Start, Lead.LeadInObject, previousAzimuth, previousEndAzimuth, markLoop: false);
                        }
                        else
                        {
                            if (!IsBevelPass)
                            {
                                WriteTransitionSpeed(Body, previous);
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
                    WriteCircle(circle, Lead.CuttingDirection == CommonEnums.ERotationDirection.CW, FormatAxes(edge, endAzimuth));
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
                        CutTo(points[j], Lead.LeadInObject, previousAzimuth, previousEndAzimuth, markLoop: false);
                    }
                    else
                    {
                        IDrawObject cutEdge = j == 0 && previous != null ? previous : edge;
                        WriteTransitionSpeed(Body, cutEdge);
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
                    _ = Body.AppendLine(MiddleLoopOnCode);
                }
                _ = Body.AppendLine(line);
                if (isMiddleLoop)
                {
                    _ = Body.AppendLine(MiddleLoopOffCode);
                }
            }
        }

        private void WriteBevelLeadOut(double azimuth, double endAzimuth)
        {
            IDrawObject leadOut = Lead.RequireLeadOutObject();
            if (IsBevelPass || leadOut.ShapeParam.HasBevel())
            {
                IBevel bevel = EssiHelper.RequireBevel(leadOut);
                azimuth = bevel.CAxisStartAngle;
                endAzimuth = bevel.CAxisEndAngle;
            }
            if (!HasArcLeadOut)
            {
                if (Lead.LeadOutLength > 0.0)
                {
                    TurnTorch(leadOut, azimuth, endAzimuth);
                    MoveTo(Lead.LeadOutPoint, FormatAxes(leadOut, endAzimuth));
                }
                return;
            }
            if (Lead.LeadOutRadius > 0.0 && Lead.LeadOutLength > 0.0)
            {
                if (!IsAtPen(LeadOutContact))
                {
                    MoveTo(LeadOutContact, IsBevelPass
                        ? FormatAxesAtMove(leadOut.ShapeParam.Bevel, ref azimuth) : FormatAxes(leadOut, azimuth));
                }
                TurnTorch(leadOut, azimuth, endAzimuth);
                ArcTo(Lead.LeadOutPoint, Lead.LeadOutArcCenterPoint, clockwise: false, FormatAxes(leadOut, endAzimuth));
            }
        }

        private static bool IsLine(IDrawObject? edge)
        {
            return edge?.ObjectType == CommonEnums.EShape.Line;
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
                WriteTransitionSpeed(Body, edge);
            }
            else if (edge.ShapeParam.HasBevel())
            {
                WriteBevelSpeed(Body, edge.ShapeParam.Bevel);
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
                _ = Body.AppendLine(turn);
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
