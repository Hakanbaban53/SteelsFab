using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class RoundCornerCommand : BaseCommand, IToolWithSettings
    {
        private CadToolSettings? settings;

        private DrawingNumericTextBox? radiusBox;

        public CadToolSettings Settings => settings ??= CreateSettings();

        private List<IDrawObject> explodedOriginals = [];

        private List<IDrawObject> explodedEdges = [];

        private RoundCornerParam CommandParam { get; set; }

        public RoundCornerCommand()
        {
            CommandParam = new RoundCornerParam();
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            ArgumentNullException.ThrowIfNull(hitList);
            if (CanExecute())
            {
                MousePoint = mousePoint;
                PickEdge(hitList, mousePoint);
                CurrentCanvas.DoInvalidate();
                ShowCommandStatus(CurrentCommandStatusExtended);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("ROUNDCORNER",
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_FIRST_EDGE"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_SECOND_EDGE"));
            Settings.Hint = CurrentCanvas.GetStatusBarMessage(CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2
                ? "SELECT_SECOND_EDGE" : "SELECT_FIRST_EDGE");
        }

        private void PickEdge(List<IDrawObject> drawObjects, UnitPoint unitPoint)
        {
            if (drawObjects.Count == 0 || CurrentCommandStatusExtended is not (CommandEnums.CommandStatusExtended.Step1 or CommandEnums.CommandStatusExtended.Step2))
            {
                return;
            }

            List<IDrawObject> edges = ExplodeHelper.ExplodeComplexToSimple(CurrentCanvas, drawObjects);
            if (edges.Count > drawObjects.Count)
            {
                explodedOriginals.AddRange(drawObjects);
                explodedEdges.AddRange(edges);
            }
            List<IDrawObject> hits = [.. edges.Where(edge => IsRoundableEdge(edge) && edge.PointInObject(CurrentCanvas, unitPoint))];
            if (hits.Count > 1)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            else if (hits.Count == 1)
            {
                HandlePickedEdge(hits[0], unitPoint);
            }
        }

        private static bool IsRoundableEdge(IDrawObject drawObject)
        {
            return drawObject.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3;
        }

        private void HandlePickedEdge(IDrawObject pickedEdge, UnitPoint hitPoint)
        {
            Settings.ShowError(null);
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                CommandParam.FirstObject = pickedEdge;
                CommandParam.FirstLinePoint = hitPoint;
                CurrentCanvas.DataModel.AddObjectToSelectedList(pickedEdge);
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                return;
            }

            if (CommandParam.FirstObject is not IDrawObject firstEdge || firstEdge == pickedEdge)
            {
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(pickedEdge);
                CommandParam.FirstObject = null;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }

            if (!Settings.TryRead(radiusBox!, out double radius))
            {
                return;
            }

            List<IDrawObject> originals = [firstEdge.CloneDrawingObjectWithSameId(), pickedEdge.CloneDrawingObjectWithSameId()];
            bool rounded = firstEdge is LineTool { ObjectType: CommonEnums.EShape.Line } firstLine &&
                pickedEdge is LineTool { ObjectType: CommonEnums.EShape.Line } secondLine
                ? RoundLineCorner(firstLine.LineParam, secondLine.LineParam, radius)
                : RoundCurvedCorner(firstEdge, pickedEdge, radius);
            SaveRadius(radius);
            if (rounded && CommandParam.RoundCornerArc is ArcTool roundedArc)
            {
                CurrentCanvas.DataModel.AddObject(roundedArc);
                UndoRedoBunch shapeChanges = UndoRedoHelper.GetShapeChangesInUndoRedoBunch(originals, [firstEdge, pickedEdge])
                    ?? throw new InvalidOperationException("Neither edge was changed.");
                shapeChanges.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, [roundedArc]));
                if (explodedOriginals.Count != 0)
                {
                    shapeChanges.InsertUndoRedoCommand(0, new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, explodedEdges));
                    shapeChanges.InsertUndoRedoCommand(0, new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, explodedOriginals));
                    explodedOriginals = [];
                    explodedEdges = [];
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(shapeChanges);
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CommandParam = new RoundCornerParam();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
        }

        private CadToolSettings CreateSettings()
        {
            CadToolSettings created = new(CadToolSettings.Text("Wpf.mainwindow.RoundCorner"));
            radiusBox = created.AddNumber(created.AddGroup(), "toolRadius", CadToolSettings.Text("Properties.Radius"), CurrentCanvas.ConfigurationSettings.RoundCorner.Radius);
            return created;
        }

        private void SaveRadius(double radius)
        {
            if (CurrentCanvas.ConfigurationSettings.RoundCorner.Radius == radius)
            {
                return;
            }

            RoundCornerLinesInputValues used = RoundCornerLinesInputValues.DefaultSetting();
            used.Radius = radius;
            CurrentCanvas.ConfigurationSettings.RoundCorner = used;
            Configuration.Save(CurrentCanvas.ConfigurationSettings);
            CurrentCanvas.UpdateConfiguration();
        }

        private bool RoundLineCorner(LineParameter firstLine, LineParameter secondLine, double radius)
        {
            LineParameter first = (LineParameter)firstLine.CloneParameter();
            LineParameter second = (LineParameter)secondLine.CloneParameter();
            LineTool firstNormal = LineTool.GetLine((LineParameter)first.CloneParameter());
            LineTool secondNormal = LineTool.GetLine((LineParameter)second.CloneParameter());
            double firstLength = PointHelper.Distance(first.StartPoint, first.EndPoint).RoundToThreePrecision();
            double secondLength = PointHelper.Distance(second.StartPoint, second.EndPoint).RoundToThreePrecision();
            double firstAngle = LineHelper.LineAngle(first.StartPoint, first.EndPoint);
            double secondReverseAngle = LineHelper.LineAngle(second.EndPoint, second.StartPoint);
            double firstReverseAngle = LineHelper.LineAngle(first.EndPoint, first.StartPoint);
            double secondAngle = LineHelper.LineAngle(second.StartPoint, second.EndPoint);
            UnitPoint firstStart = new(first.StartPoint);
            UnitPoint firstEnd = new(first.EndPoint);
            UnitPoint secondStart = new(second.StartPoint);
            UnitPoint secondEnd = new(second.EndPoint);
            UnitPoint corner;
            if (!firstStart.IsEqual(secondStart) && !firstStart.IsEqual(secondEnd))
            {
                if (!firstEnd.IsEqual(secondStart) && !firstEnd.IsEqual(secondEnd))
                {
                    if (!firstStart.EqualsInPrecision(secondStart, 0.001) && !firstEnd.EqualsInPrecision(secondStart, 0.001) && !secondEnd.EqualsInPrecision(firstStart, 0.001) && !secondEnd.EqualsInPrecision(firstEnd, 0.001))
                    {
                        return false;
                    }
                    corner = LineHelper.LinesIntersectPoint(firstStart, firstEnd, secondStart, secondEnd, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
                }
                else
                {
                    corner = firstEnd;
                }
            }
            else
            {
                corner = firstStart;
            }
            if (corner == UnitPoint.Empty)
            {
                return false;
            }
            bool cornerAtFirstStart = PointHelper.Distance(firstEnd, corner) > PointHelper.Distance(firstStart, corner);
            bool cornerAtSecondEnd = PointHelper.Distance(secondStart, corner) > PointHelper.Distance(secondEnd, corner);
            double cornerAngle = LineHelper.AngleBetweenTwoLines(corner, (!cornerAtFirstStart) ? first.StartPoint : first.EndPoint, corner, (!cornerAtSecondEnd) ? second.EndPoint : second.StartPoint);
            double arcSweep = 180.0 - cornerAngle;
            double centerDistance = Math.Abs(radius / Math.Sin(ConversionHelper.DegressToRadians(cornerAngle / 2.0)));
            double firstRemaining = firstLength - radius;
            double secondRemaining = secondLength - radius;
            if (!(firstRemaining < 0.0) && secondRemaining >= 0.0)
            {
                if (!cornerAtFirstStart)
                {
                    first.EndPoint = HitUtil.LineEndpointFloating(first.StartPoint, ConversionHelper.DegressToRadians(firstAngle), firstRemaining, roundToWhole: false);
                    firstNormal.RotateShape(90.0, first.EndPoint);
                }
                else
                {
                    first.StartPoint = HitUtil.LineEndpointFloating(first.EndPoint, ConversionHelper.DegressToRadians(firstReverseAngle), firstRemaining, roundToWhole: false);
                    firstNormal.RotateShape(90.0, first.StartPoint);
                }
                if (!cornerAtSecondEnd)
                {
                    second.StartPoint = HitUtil.LineEndpointFloating(second.EndPoint, ConversionHelper.DegressToRadians(secondReverseAngle), secondRemaining, roundToWhole: false);
                    secondNormal.RotateShape(90.0, second.StartPoint);
                }
                else
                {
                    second.EndPoint = HitUtil.LineEndpointFloating(second.StartPoint, ConversionHelper.DegressToRadians(secondAngle), secondRemaining, roundToWhole: false);
                    secondNormal.RotateShape(90.0, second.EndPoint);
                }
                UnitPoint crossing = LineHelper.FindApparentIntersectPoint(firstNormal.LineParam.StartPoint, firstNormal.LineParam.EndPoint, secondNormal.LineParam.StartPoint, secondNormal.LineParam.EndPoint, requireOnFirst: true, requireOnSecond: true);
                if (crossing == UnitPoint.Empty)
                {
                    return false;
                }
                double bisectorAngle = LineHelper.LineAngle(corner, crossing);
                UnitPoint centerPoint = HitUtil.LineEndpointFloating(corner, ConversionHelper.DegressToRadians(bisectorAngle), centerDistance, roundToWhole: false);
                double centerToCornerAngle = LineHelper.LineAngle(centerPoint, corner);
                UnitPoint tangentPoint = HitUtil.LineEndpointFloating(centerPoint, ConversionHelper.DegressToRadians(centerToCornerAngle - (arcSweep / 2.0)), radius, roundToWhole: false);
                double tangentLength = PointHelper.Distance(tangentPoint, corner);
                CurveTool curveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(centerPoint, radius, centerToCornerAngle + (arcSweep / 2.0), centerToCornerAngle - (arcSweep / 2.0)));
                if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    curveTool.CurveParam.ChangeParameterOrder();
                }
                CurveParameter curveParam = curveTool.CurveParam;
                ArcTool roundCornerArc = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParam.CenterPoint, curveParam.Radius, curveParam.StartAngle, curveParam.EndAngle));
                firstRemaining = firstLength - tangentLength;
                secondRemaining = secondLength - tangentLength;
                if (!(firstRemaining < 0.0) && secondRemaining >= 0.0)
                {
                    if (!cornerAtFirstStart)
                    {
                        first.EndPoint = HitUtil.LineEndpointFloating(first.StartPoint, ConversionHelper.DegressToRadians(firstAngle), firstRemaining, roundToWhole: false);
                    }
                    else
                    {
                        first.StartPoint = HitUtil.LineEndpointFloating(first.EndPoint, ConversionHelper.DegressToRadians(firstReverseAngle), firstRemaining, roundToWhole: false);
                    }
                    if (!cornerAtSecondEnd)
                    {
                        second.StartPoint = HitUtil.LineEndpointFloating(second.EndPoint, ConversionHelper.DegressToRadians(secondReverseAngle), secondRemaining, roundToWhole: false);
                    }
                    else
                    {
                        second.EndPoint = HitUtil.LineEndpointFloating(second.StartPoint, ConversionHelper.DegressToRadians(secondAngle), secondRemaining, roundToWhole: false);
                    }
                    firstLine.StartPoint = first.StartPoint;
                    firstLine.EndPoint = first.EndPoint;
                    secondLine.StartPoint = second.StartPoint;
                    secondLine.EndPoint = second.EndPoint;
                    CommandParam.RoundCornerArc = roundCornerArc;
                    return true;
                }
            }
            Settings.ShowError(CommonFunction.GetUIMessage("RADIUS_IS_TOO_LARGE_FOR_SELECTED_SHAPES"));
            return false;
        }

        private bool RoundCurvedCorner(IDrawObject firstEdge, IDrawObject secondEdge, double radius)
        {
            return (firstEdge, secondEdge) switch
            {
                (LineTool { ObjectType: CommonEnums.EShape.Line } line, ArcTool { ObjectType: CommonEnums.EShape.Arc } arc) =>
                    RoundLineArcCorner(line, arc, radius),
                (ArcTool { ObjectType: CommonEnums.EShape.Arc } arc, LineTool { ObjectType: CommonEnums.EShape.Line } line) =>
                    RoundLineArcCorner(line, arc, radius),
                (LineTool { ObjectType: CommonEnums.EShape.Line } line, Arc3Tool { ObjectType: CommonEnums.EShape.Arc3 } arc) =>
                    RoundLineArc3Corner(line, arc, radius),
                (Arc3Tool { ObjectType: CommonEnums.EShape.Arc3 } arc, LineTool { ObjectType: CommonEnums.EShape.Line } line) =>
                    RoundLineArc3Corner(line, arc, radius),
                _ => false
            };
        }

        private bool RoundLineArc3Corner(LineTool line, Arc3Tool otherArc, double radius)
        {
            ArcTool arc = ArcTool.GetArc(otherArc.Arc3Param.GetArcParameter());
            bool rounded;
            if (rounded = RoundLineArcCorner(line, arc, radius))
            {
                if (otherArc.Arc3Param.Direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    otherArc.Arc3Param.StartAngle = arc.ArcParam.StartAngle;
                    otherArc.Arc3Param.EndAngle = arc.ArcParam.EndAngle;
                }
                else
                {
                    otherArc.Arc3Param.StartAngle = arc.ArcParam.EndAngle;
                    otherArc.Arc3Param.EndAngle = arc.ArcParam.StartAngle;
                }
            }
            return rounded;
        }

        private bool RoundLineArcCorner(LineTool line, ArcTool sourceArc, double radius)
        {
            LineTool offsetLine = CreateOffsetLine(sourceArc, line, radius);
            CurveTool offsetCircle = ArcHelper.ConvertArcToCurve(sourceArc);
            offsetCircle.CurveParam.Radius += radius;
            UnitPoint center = UnitPoint.Empty;
            UnitPoint otherCenter = UnitPoint.Empty;
            int hitCount = IntersectionHelper.CurveLineIntersection(offsetCircle.CurveParam, offsetLine.LineParam, CommonConstants.IntersectionTestTolerance, ref center, ref otherCenter);
            bool inward = false;
            if (hitCount == 0)
            {
                offsetLine = CreateOffsetLine(sourceArc, line, radius, otherSide: true);
                offsetCircle.CurveParam.Radius -= radius * 2.0;
                hitCount = IntersectionHelper.CurveLineIntersection(offsetCircle.CurveParam, offsetLine.LineParam, CommonConstants.IntersectionTestTolerance, ref center, ref otherCenter);
                if (hitCount == 0)
                {
                    return false;
                }
                inward = true;
            }
            if (hitCount == 2 && PointHelper.Distance(CommandParam.FirstLinePoint, center) > PointHelper.Distance(CommandParam.FirstLinePoint, otherCenter))
            {
                center = otherCenter;
            }
            UnitPoint filletCenter = center;
            UnitPoint cornerPoint = GetCornerPoint(sourceArc, line);
            if (ShapeHelper.IsStartPoint(sourceArc, cornerPoint))
            {
                UnitPoint arcTangent = ProjectOntoArc(sourceArc, filletCenter);
                UnitPoint lineTangent = GetTangentPointOnLine(line, filletCenter, radius);
                ArcTool fillet = ArcTool.GetArc(new ArcParameter(filletCenter, radius, inward ? lineTangent : arcTangent, inward ? arcTangent : lineTangent, CommonEnums.EArc3PDirection.kCCW));
                sourceArc.ArcParam.StartPoint = arcTangent;
                if (ShapeHelper.IsStartPoint(line, cornerPoint))
                {
                    line.LineParam.StartPoint = lineTangent;
                }
                else
                {
                    line.LineParam.EndPoint = lineTangent;
                }
                CommandParam.RoundCornerArc = fillet;
            }
            else
            {
                UnitPoint lineTangent = GetTangentPointOnLine(line, filletCenter, radius);
                UnitPoint arcTangent = ProjectOntoArc(sourceArc, filletCenter);
                ArcTool fillet = ArcTool.GetArc(new ArcParameter(filletCenter, radius, inward ? arcTangent : lineTangent, inward ? lineTangent : arcTangent, CommonEnums.EArc3PDirection.kCCW));
                if (ShapeHelper.IsStartPoint(line, cornerPoint))
                {
                    line.LineParam.StartPoint = lineTangent;
                }
                else
                {
                    line.LineParam.EndPoint = lineTangent;
                }
                sourceArc.ArcParam.EndPoint = arcTangent;
                CommandParam.RoundCornerArc = fillet;
            }
            return true;
        }

        private UnitPoint GetCornerPoint(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            UnitPoint corner = ShapeHelper.GetConnectionPoint(firstDrawObject, secondDrawObject);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(firstDrawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(firstDrawObject);
            UnitPoint secondStart = ShapeHelper.GetStartPoint(secondDrawObject);
            UnitPoint secondEnd = ShapeHelper.GetEndPoint(secondDrawObject);
            if ((startPoint.IsEqual(secondStart) || startPoint.IsEqual(secondEnd)) && (endPoint.IsEqual(secondStart) || endPoint.IsEqual(secondEnd)))
            {
                UnitPoint picked = CommandParam.FirstLinePoint;
                corner = (!(PointHelper.Distance(startPoint, picked) < PointHelper.Distance(endPoint, picked))) ? endPoint : startPoint;
            }
            return corner;
        }

        private LineTool CreateOffsetLine(ArcTool arc, LineTool line, double length, bool otherSide = false)
        {
            LineTool copy = (LineTool)line.Clone();
            UnitPoint cornerPoint = GetCornerPoint(arc, line);
            bool arcStartsAtCorner = ShapeHelper.IsStartPoint(arc, cornerPoint);
            bool lineStartsAtCorner = ShapeHelper.IsStartPoint(copy, cornerPoint);
            if (arcStartsAtCorner)
            {
                if (lineStartsAtCorner)
                {
                    copy.LineParam.ChangeParameterOrder();
                }
            }
            else if (!lineStartsAtCorner)
            {
                copy.LineParam.ChangeParameterOrder();
            }
            double direction = ConversionHelper.DegressToRadians(copy.LineParam.Angle);
            double angle = direction - (Math.PI / 2.0);
            if (otherSide)
            {
                angle = direction + (Math.PI / 2.0);
            }
            UnitPoint start = HitUtil.LineEndpointFloating(copy.LineParam.StartPoint, angle, length, roundToWhole: false);
            UnitPoint end = HitUtil.LineEndpointFloating(start, direction, copy.LineParam.Length, roundToWhole: false);
            return LineTool.GetLine(new LineParameter(start, end));
        }

        private static UnitPoint ProjectOntoArc(ArcTool arc, UnitPoint point)
        {
            CurveParameter curve = ArcHelper.ConvertArcToCurve(arc).CurveParam;
            return ArcHelper.GetPointOnCurveAtAngle(curve, LineHelper.LineAngle(curve.CenterPoint, point));
        }

        private static UnitPoint GetTangentPointOnLine(LineTool line, UnitPoint center, double length)
        {
            double angle = ConversionHelper.DegressToRadians(line.LineParam.Angle + 90.0);
            UnitPoint end = HitUtil.LineEndpointFloating(center, angle, length, roundToWhole: false);
            LineTool normal = LineTool.GetLine(new LineParameter(center, end));
            return LineHelper.FindApparentIntersectPoint(line, normal, requireOnFirst: true, requireOnSecond: true);
        }
    }
}
