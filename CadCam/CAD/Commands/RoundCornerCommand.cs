using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class RoundCornerCommand : BaseCommand
    {
        private RoundCornerLinesInputValues? roundCornerLinesInputValues_0;

        private List<IDrawObject> list_0 = [];

        private List<IDrawObject> list_1 = [];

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

        public override async void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            ArgumentNullException.ThrowIfNull(hitList);
            if (CanExecute())
            {
                MousePoint = mousePoint;
                await Method0(hitList, mousePoint).ConfigureAwait(true);
                CurrentCanvas.DoInvalidate();
                ShowCommandStatus(CurrentCommandStatusExtended);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("ROUNDCORNER",
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_FIRST_EDGE"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_SECOND_EDGE"),
                (CommandEnums.CommandStatusExtended.Step3, "INPUT_RADIUS"));
        }

        private async Task Method0(List<IDrawObject> drawObjects, UnitPoint unitPoint)
        {
            if (drawObjects.Count == 0 || CurrentCommandStatusExtended is not (CommandEnums.CommandStatusExtended.Step1 or CommandEnums.CommandStatusExtended.Step2))
            {
                return;
            }

            List<IDrawObject> edges = ExplodeHelper.ExplodeComplexToSimple(CurrentCanvas, drawObjects);
            if (edges.Count > drawObjects.Count)
            {
                list_0.AddRange(drawObjects);
                list_1.AddRange(edges);
            }
            List<IDrawObject> hits = [.. edges.Where(edge => Method_1(edge) && edge.PointInObject(CurrentCanvas, unitPoint))];
            if (hits.Count > 1)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            else if (hits.Count == 1)
            {
                await Method2(hits[0], unitPoint).ConfigureAwait(true);
            }
        }

        private static bool Method_1(IDrawObject drawObject)
        {
            return drawObject.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3;
        }

        private async Task Method2(IDrawObject pickedEdge, UnitPoint hitPoint)
        {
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

            List<IDrawObject> originals = [firstEdge.CloneDrawingObjectWithSameId(), pickedEdge.CloneDrawingObjectWithSameId()];
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
            bool rounded = firstEdge is LineTool { ObjectType: CommonEnums.EShape.Line } firstLine &&
                pickedEdge is LineTool { ObjectType: CommonEnums.EShape.Line } secondLine
                ? await Method7(firstLine.LineParam, secondLine.LineParam).ConfigureAwait(true)
                : await Method8(firstEdge, pickedEdge).ConfigureAwait(true);
            if (rounded && CommandParam.RoundCornerArc is ArcTool roundedArc)
            {
                CurrentCanvas.DataModel.AddObject(roundedArc);
                UndoRedoBunch shapeChanges = UndoRedoHelper.GetShapeChangesInUndoRedoBunch(originals, [firstEdge, pickedEdge])
                    ?? throw new InvalidOperationException("Neither edge was changed.");
                shapeChanges.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, [roundedArc]));
                if (list_0.Count != 0)
                {
                    shapeChanges.InsertUndoRedoCommand(0, new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, list_1));
                    shapeChanges.InsertUndoRedoCommand(0, new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, list_0));
                    list_0 = [];
                    list_1 = [];
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(shapeChanges);
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CommandParam = new RoundCornerParam();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
        }

        private async Task<RoundCornerLinesInputValues?> ReadRadius()
        {
            RoundCornerLinesInputValues roundCorner = CurrentCanvas.ConfigurationSettings.RoundCorner;
            DistanceInputParam distanceInputParam = new()
            {
                Distance1 = roundCorner.Radius
            };
            if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.RoundCorner, distanceInputParam).ConfigureAwait(true))
            {
                return null;
            }

            RoundCornerLinesInputValues roundCornerLinesInputValues = RoundCornerLinesInputValues.DefaultSetting();
            roundCornerLinesInputValues.Radius = distanceInputParam.Distance1;
            CurrentCanvas.ConfigurationSettings.RoundCorner = roundCornerLinesInputValues;
            Configuration.Save(CurrentCanvas.ConfigurationSettings);
            CurrentCanvas.UpdateConfiguration();
            return roundCornerLinesInputValues;
        }

        private async Task<bool> Method7(LineParameter firstLine, LineParameter secondLine)
        {
            LineParameter lineParameter = (LineParameter)firstLine.CloneParameter();
            LineParameter otherLineParameter = (LineParameter)secondLine.CloneParameter();
            LineTool line = LineTool.GetLine((LineParameter)lineParameter.CloneParameter());
            LineTool line2 = LineTool.GetLine((LineParameter)otherLineParameter.CloneParameter());
            double num = PointHelper.Distance(lineParameter.StartPoint, lineParameter.EndPoint).RoundToThreePrecision();
            double num2 = PointHelper.Distance(otherLineParameter.StartPoint, otherLineParameter.EndPoint).RoundToThreePrecision();
            double double_ = LineHelper.LineAngle(lineParameter.StartPoint, lineParameter.EndPoint);
            double double_2 = LineHelper.LineAngle(otherLineParameter.EndPoint, otherLineParameter.StartPoint);
            double double_3 = LineHelper.LineAngle(lineParameter.EndPoint, lineParameter.StartPoint);
            double double_4 = LineHelper.LineAngle(otherLineParameter.StartPoint, otherLineParameter.EndPoint);
            UnitPoint unitPoint = new(lineParameter.StartPoint);
            UnitPoint otherUnitPoint = new(lineParameter.EndPoint);
            UnitPoint thirdUnitPoint = new(otherLineParameter.StartPoint);
            UnitPoint unitPoint_ = new(otherLineParameter.EndPoint);
            UnitPoint secondUnitPoint;
            if (!unitPoint.IsEqual(thirdUnitPoint) && !unitPoint.IsEqual(unitPoint_))
            {
                if (!otherUnitPoint.IsEqual(thirdUnitPoint) && !otherUnitPoint.IsEqual(unitPoint_))
                {
                    if (!unitPoint.EqualsInPrecision(thirdUnitPoint, 0.001) && !otherUnitPoint.EqualsInPrecision(thirdUnitPoint, 0.001) && !unitPoint_.EqualsInPrecision(unitPoint, 0.001) && !unitPoint_.EqualsInPrecision(otherUnitPoint, 0.001))
                    {
                        return false;
                    }
                    secondUnitPoint = LineHelper.LinesIntersectPoint(unitPoint, otherUnitPoint, thirdUnitPoint, unitPoint_, bool0: true, bool1: true);
                }
                else
                {
                    secondUnitPoint = otherUnitPoint;
                }
            }
            else
            {
                secondUnitPoint = unitPoint;
            }
            if (secondUnitPoint == UnitPoint.Empty)
            {
                return false;
            }
            bool flag = PointHelper.Distance(otherUnitPoint, secondUnitPoint) > PointHelper.Distance(unitPoint, secondUnitPoint);
            bool flag2 = PointHelper.Distance(thirdUnitPoint, secondUnitPoint) > PointHelper.Distance(unitPoint_, secondUnitPoint);
            roundCornerLinesInputValues_0 ??= await ReadRadius().ConfigureAwait(true);
            if (roundCornerLinesInputValues_0 == null)
            {
                return false;
            }
            double radius = roundCornerLinesInputValues_0.Radius;
            double num3 = LineHelper.AngleBetweenTwoLines(secondUnitPoint, (!flag) ? lineParameter.StartPoint : lineParameter.EndPoint, secondUnitPoint, (!flag2) ? otherLineParameter.EndPoint : otherLineParameter.StartPoint);
            double num4 = 180.0 - num3;
            double double_5 = Math.Abs(radius / Math.Sin(ConversionHelper.DegressToRadians(num3 / 2.0)));
            double num5 = num - radius;
            double num6 = num2 - radius;
            if (!(num5 < 0.0) && num6 >= 0.0)
            {
                if (!flag)
                {
                    lineParameter.EndPoint = HitUtil.LineEndpointFloating(lineParameter.StartPoint, ConversionHelper.DegressToRadians(double_), num5, roundToWhole: false);
                    line.RotateShape(90.0, lineParameter.EndPoint);
                }
                else
                {
                    lineParameter.StartPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(double_3), num5, roundToWhole: false);
                    line.RotateShape(90.0, lineParameter.StartPoint);
                }
                if (!flag2)
                {
                    otherLineParameter.StartPoint = HitUtil.LineEndpointFloating(otherLineParameter.EndPoint, ConversionHelper.DegressToRadians(double_2), num6, roundToWhole: false);
                    line2.RotateShape(90.0, otherLineParameter.StartPoint);
                }
                else
                {
                    otherLineParameter.EndPoint = HitUtil.LineEndpointFloating(otherLineParameter.StartPoint, ConversionHelper.DegressToRadians(double_4), num6, roundToWhole: false);
                    line2.RotateShape(90.0, otherLineParameter.EndPoint);
                }
                UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, line2.LineParam.StartPoint, line2.LineParam.EndPoint, bool0: true, bool1: true);
                if (apparentIntersectPoint == UnitPoint.Empty)
                {
                    return false;
                }
                double double_6 = LineHelper.LineAngle(secondUnitPoint, apparentIntersectPoint);
                UnitPoint centerPoint = HitUtil.LineEndpointFloating(secondUnitPoint, ConversionHelper.DegressToRadians(double_6), double_5, roundToWhole: false);
                double num7 = LineHelper.LineAngle(centerPoint, secondUnitPoint);
                UnitPoint firstUnitPoint = HitUtil.LineEndpointFloating(centerPoint, ConversionHelper.DegressToRadians(num7 - (num4 / 2.0)), radius, roundToWhole: false);
                double distance = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
                CurveTool curveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(centerPoint, radius, num7 + (num4 / 2.0), num7 - (num4 / 2.0)));
                if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    curveTool.CurveParam.ChangeParameterOrder();
                }
                CurveParameter curveParam = curveTool.CurveParam;
                ArcTool roundCornerArc = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParam.CenterPoint, curveParam.Radius, curveParam.StartAngle, curveParam.EndAngle));
                num5 = num - distance;
                num6 = num2 - distance;
                if (!(num5 < 0.0) && num6 >= 0.0)
                {
                    if (!flag)
                    {
                        lineParameter.EndPoint = HitUtil.LineEndpointFloating(lineParameter.StartPoint, ConversionHelper.DegressToRadians(double_), num5, roundToWhole: false);
                    }
                    else
                    {
                        lineParameter.StartPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(double_3), num5, roundToWhole: false);
                    }
                    if (!flag2)
                    {
                        otherLineParameter.StartPoint = HitUtil.LineEndpointFloating(otherLineParameter.EndPoint, ConversionHelper.DegressToRadians(double_2), num6, roundToWhole: false);
                    }
                    else
                    {
                        otherLineParameter.EndPoint = HitUtil.LineEndpointFloating(otherLineParameter.StartPoint, ConversionHelper.DegressToRadians(double_4), num6, roundToWhole: false);
                    }
                    firstLine.StartPoint = lineParameter.StartPoint;
                    firstLine.EndPoint = lineParameter.EndPoint;
                    secondLine.StartPoint = otherLineParameter.StartPoint;
                    secondLine.EndPoint = otherLineParameter.EndPoint;
                    CommandParam.RoundCornerArc = roundCornerArc;
                    return true;
                }
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("RADIUS_IS_TOO_LARGE_FOR_SELECTED_SHAPES"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Error).ConfigureAwait(true);
                return false;
            }
            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("RADIUS_IS_TOO_LARGE_FOR_SELECTED_SHAPES"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Error).ConfigureAwait(true);
            return false;
        }

        private async Task<bool> Method8(IDrawObject firstEdge, IDrawObject secondEdge)
        {
            roundCornerLinesInputValues_0 ??= await ReadRadius().ConfigureAwait(true);
            return roundCornerLinesInputValues_0 is RoundCornerLinesInputValues settings && (firstEdge, secondEdge) switch
            {
                (LineTool { ObjectType: CommonEnums.EShape.Line } line, ArcTool { ObjectType: CommonEnums.EShape.Arc } arc) =>
                    Method10(line, arc, settings.Radius),
                (ArcTool { ObjectType: CommonEnums.EShape.Arc } arc, LineTool { ObjectType: CommonEnums.EShape.Line } line) =>
                    Method10(line, arc, settings.Radius),
                (LineTool { ObjectType: CommonEnums.EShape.Line } line, Arc3Tool { ObjectType: CommonEnums.EShape.Arc3 } arc) =>
                    Method9(line, arc, settings.Radius),
                (Arc3Tool { ObjectType: CommonEnums.EShape.Arc3 } arc, LineTool { ObjectType: CommonEnums.EShape.Line } line) =>
                    Method9(line, arc, settings.Radius),
                _ => false
            };
        }

        private bool Method9(LineTool line, Arc3Tool arc3Tool_0, double radius)
        {
            ArcTool arc = ArcTool.GetArc(arc3Tool_0.Arc3Param.GetArcParameter());
            bool result;
            if (result = Method10(line, arc, radius))
            {
                if (arc3Tool_0.Arc3Param.Direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    arc3Tool_0.Arc3Param.StartAngle = arc.ArcParam.StartAngle;
                    arc3Tool_0.Arc3Param.EndAngle = arc.ArcParam.EndAngle;
                }
                else
                {
                    arc3Tool_0.Arc3Param.StartAngle = arc.ArcParam.EndAngle;
                    arc3Tool_0.Arc3Param.EndAngle = arc.ArcParam.StartAngle;
                }
            }
            return result;
        }

        private bool Method10(LineTool line, ArcTool arcTool_0, double radius)
        {
            LineTool lineTool = Method_12(arcTool_0, line, radius);
            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool_0);
            curveTool.CurveParam.Radius += radius;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int num = IntersectionHelper.CurveLineIntersection(curveTool.CurveParam, lineTool.LineParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
            bool flag = false;
            if (num == 0)
            {
                lineTool = Method_12(arcTool_0, line, radius, bool_3: true);
                curveTool.CurveParam.Radius -= radius * 2.0;
                num = IntersectionHelper.CurveLineIntersection(curveTool.CurveParam, lineTool.LineParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                if (num == 0)
                {
                    return false;
                }
                flag = true;
            }
            if (num == 2 && PointHelper.Distance(CommandParam.FirstLinePoint, iP) > PointHelper.Distance(CommandParam.FirstLinePoint, iP2))
            {
                iP = iP2;
            }
            UnitPoint unitPoint = iP;
            UnitPoint otherUnitPoint = Method11(arcTool_0, line);
            if (ShapeHelper.IsStartPoint(arcTool_0, otherUnitPoint))
            {
                UnitPoint startPoint = Method13(arcTool_0, unitPoint);
                UnitPoint thirdUnitPoint = Method15(line, unitPoint, radius);
                ArcTool arc = ArcTool.GetArc(new ArcParameter(unitPoint, radius, startPoint, thirdUnitPoint, CommonEnums.EArc3PDirection.kCCW));
                if (flag)
                {
                    arc = ArcTool.GetArc(new ArcParameter(unitPoint, radius, thirdUnitPoint, startPoint, CommonEnums.EArc3PDirection.kCCW));
                }
                arcTool_0.ArcParam.StartPoint = startPoint;
                if (ShapeHelper.IsStartPoint(line, otherUnitPoint))
                {
                    line.LineParam.StartPoint = thirdUnitPoint;
                }
                else
                {
                    line.LineParam.EndPoint = thirdUnitPoint;
                }
                CommandParam.RoundCornerArc = arc;
            }
            else
            {
                UnitPoint fourthUnitPoint = Method15(line, unitPoint, radius);
                UnitPoint endPoint = Method13(arcTool_0, unitPoint);
                ArcTool arc2 = ArcTool.GetArc(new ArcParameter(unitPoint, radius, fourthUnitPoint, endPoint, CommonEnums.EArc3PDirection.kCCW));
                if (flag)
                {
                    arc2 = ArcTool.GetArc(new ArcParameter(unitPoint, radius, endPoint, fourthUnitPoint, CommonEnums.EArc3PDirection.kCCW));
                }
                if (ShapeHelper.IsStartPoint(line, otherUnitPoint))
                {
                    line.LineParam.StartPoint = fourthUnitPoint;
                }
                else
                {
                    line.LineParam.EndPoint = fourthUnitPoint;
                }
                arcTool_0.ArcParam.EndPoint = endPoint;
                CommandParam.RoundCornerArc = arc2;
            }
            return true;
        }

        private UnitPoint Method11(IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            UnitPoint result = ShapeHelper.GetConnectionPoint(firstDrawObject, secondDrawObject);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(firstDrawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(firstDrawObject);
            UnitPoint startPoint2 = ShapeHelper.GetStartPoint(secondDrawObject);
            UnitPoint endPoint2 = ShapeHelper.GetEndPoint(secondDrawObject);
            if ((startPoint.IsEqual(startPoint2) || startPoint.IsEqual(endPoint2)) && (endPoint.IsEqual(startPoint2) || endPoint.IsEqual(endPoint2)))
            {
                UnitPoint firstLinePoint = CommandParam.FirstLinePoint;
                result = (!(PointHelper.Distance(startPoint, firstLinePoint) < PointHelper.Distance(endPoint, firstLinePoint))) ? endPoint : startPoint;
            }
            return result;
        }

        private LineTool Method_12(ArcTool arc, LineTool line, double length, bool bool_3 = false)
        {
            LineTool lineTool = (LineTool)line.Clone();
            UnitPoint unitPoint = Method11(arc, line);
            bool flag = ShapeHelper.IsStartPoint(arc, unitPoint);
            bool isStartPoint = ShapeHelper.IsStartPoint(lineTool, unitPoint);
            if (flag)
            {
                if (isStartPoint)
                {
                    lineTool.LineParam.ChangeParameterOrder();
                }
            }
            else if (!isStartPoint)
            {
                lineTool.LineParam.ChangeParameterOrder();
            }
            double num = ConversionHelper.DegressToRadians(lineTool.LineParam.Angle);
            double angle = num - (Math.PI / 2.0);
            if (bool_3)
            {
                angle = num + (Math.PI / 2.0);
            }
            UnitPoint p = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, angle, length, roundToWhole: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(p, num, lineTool.LineParam.Length, roundToWhole: false);
            return LineTool.GetLine(new LineParameter(p, p2));
        }

        private static UnitPoint Method13(ArcTool arc, UnitPoint unitPoint)
        {
            CurveTool curveTool_ = ArcHelper.ConvertArcToCurve(arc);
            return Method14(curveTool_, unitPoint);
        }

        private static UnitPoint Method14(CurveTool curve, UnitPoint unitPoint)
        {
            double angle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, unitPoint);
            return ArcHelper.GetPointOnCurveAtAngle(curve.CurveParam, angle);
        }

        private static UnitPoint Method15(LineTool lineTool_1, UnitPoint unitPoint, double length)
        {
            double angle = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle + 90.0);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint, angle, length, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint, p));
            return LineHelper.FindApparentIntersectPoint(lineTool_1, line, bool0: true, bool1: true);
        }

    }
}
