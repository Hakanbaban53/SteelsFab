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
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("ROUNDCORNER");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_FIRST_EDGE");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_SECOND_EDGE");
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_RADIUS");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        private async Task Method0(List<IDrawObject> list_3, UnitPoint unitPoint_1)
        {
            if (list_3.Count == 0 || CurrentCommandStatusExtended is not (CommandEnums.CommandStatusExtended.Step1 or CommandEnums.CommandStatusExtended.Step2))
            {
                return;
            }

            List<IDrawObject> edges = ExplodeHelper.ExplodeComplexToSimple(CurrentCanvas, list_3);
            if (edges.Count > list_3.Count)
            {
                list_0.AddRange(list_3);
                list_1.AddRange(edges);
            }
            List<IDrawObject> hits = [.. edges.Where(edge => Method_1(edge) && edge.PointInObject(CurrentCanvas, unitPoint_1))];
            if (hits.Count > 1)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            else if (hits.Count == 1)
            {
                await Method2(hits[0], unitPoint_1).ConfigureAwait(true);
            }
        }

        private static bool Method_1(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3;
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
            LineParameter lineParameter2 = (LineParameter)secondLine.CloneParameter();
            LineTool line = LineTool.GetLine((LineParameter)lineParameter.CloneParameter());
            LineTool line2 = LineTool.GetLine((LineParameter)lineParameter2.CloneParameter());
            double num = PointHelper.Distance(lineParameter.StartPoint, lineParameter.EndPoint).RoundToThreePrecision();
            double num2 = PointHelper.Distance(lineParameter2.StartPoint, lineParameter2.EndPoint).RoundToThreePrecision();
            double double_ = LineHelper.LineAngle(lineParameter.StartPoint, lineParameter.EndPoint);
            double double_2 = LineHelper.LineAngle(lineParameter2.EndPoint, lineParameter2.StartPoint);
            double double_3 = LineHelper.LineAngle(lineParameter.EndPoint, lineParameter.StartPoint);
            double double_4 = LineHelper.LineAngle(lineParameter2.StartPoint, lineParameter2.EndPoint);
            UnitPoint unitPoint = new(lineParameter.StartPoint);
            UnitPoint unitPoint2 = new(lineParameter.EndPoint);
            UnitPoint unitPoint3 = new(lineParameter2.StartPoint);
            UnitPoint unitPoint_ = new(lineParameter2.EndPoint);
            UnitPoint unitPoint4;
            if (!unitPoint.IsEqual(unitPoint3) && !unitPoint.IsEqual(unitPoint_))
            {
                if (!unitPoint2.IsEqual(unitPoint3) && !unitPoint2.IsEqual(unitPoint_))
                {
                    if (!unitPoint.EqualsInPrecision(unitPoint3, 0.001) && !unitPoint2.EqualsInPrecision(unitPoint3, 0.001) && !unitPoint_.EqualsInPrecision(unitPoint, 0.001) && !unitPoint_.EqualsInPrecision(unitPoint2, 0.001))
                    {
                        return false;
                    }
                    unitPoint4 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint2, unitPoint3, unitPoint_, bool0: true, bool1: true);
                }
                else
                {
                    unitPoint4 = unitPoint2;
                }
            }
            else
            {
                unitPoint4 = unitPoint;
            }
            if (unitPoint4 == UnitPoint.Empty)
            {
                return false;
            }
            bool flag = PointHelper.Distance(unitPoint2, unitPoint4) > PointHelper.Distance(unitPoint, unitPoint4);
            bool flag2 = PointHelper.Distance(unitPoint3, unitPoint4) > PointHelper.Distance(unitPoint_, unitPoint4);
            roundCornerLinesInputValues_0 ??= await ReadRadius().ConfigureAwait(true);
            if (roundCornerLinesInputValues_0 == null)
            {
                return false;
            }
            double radius = roundCornerLinesInputValues_0.Radius;
            double num3 = LineHelper.AngleBetweenTwoLines(unitPoint4, (!flag) ? lineParameter.StartPoint : lineParameter.EndPoint, unitPoint4, (!flag2) ? lineParameter2.EndPoint : lineParameter2.StartPoint);
            double num4 = 180.0 - num3;
            double double_5 = Math.Abs(radius / Math.Sin(ConversionHelper.DegressToRadians(num3 / 2.0)));
            double num5 = num - radius;
            double num6 = num2 - radius;
            if (!(num5 < 0.0) && num6 >= 0.0)
            {
                if (!flag)
                {
                    lineParameter.EndPoint = HitUtil.LineEndpointFloating(lineParameter.StartPoint, ConversionHelper.DegressToRadians(double_), num5, bool0: false);
                    line.RotateShape(90.0, lineParameter.EndPoint);
                }
                else
                {
                    lineParameter.StartPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(double_3), num5, bool0: false);
                    line.RotateShape(90.0, lineParameter.StartPoint);
                }
                if (!flag2)
                {
                    lineParameter2.StartPoint = HitUtil.LineEndpointFloating(lineParameter2.EndPoint, ConversionHelper.DegressToRadians(double_2), num6, bool0: false);
                    line2.RotateShape(90.0, lineParameter2.StartPoint);
                }
                else
                {
                    lineParameter2.EndPoint = HitUtil.LineEndpointFloating(lineParameter2.StartPoint, ConversionHelper.DegressToRadians(double_4), num6, bool0: false);
                    line2.RotateShape(90.0, lineParameter2.EndPoint);
                }
                UnitPoint unitPoint5 = LineHelper.FindApparentIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, line2.LineParam.StartPoint, line2.LineParam.EndPoint, bool0: true, bool1: true);
                if (unitPoint5 == UnitPoint.Empty)
                {
                    return false;
                }
                double double_6 = LineHelper.LineAngle(unitPoint4, unitPoint5);
                UnitPoint centerPoint = HitUtil.LineEndpointFloating(unitPoint4, ConversionHelper.DegressToRadians(double_6), double_5, bool0: false);
                double num7 = LineHelper.LineAngle(centerPoint, unitPoint4);
                UnitPoint unitPoint6 = HitUtil.LineEndpointFloating(centerPoint, ConversionHelper.DegressToRadians(num7 - (num4 / 2.0)), radius, bool0: false);
                double num8 = PointHelper.Distance(unitPoint6, unitPoint4);
                CurveTool curveTool = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(centerPoint, radius, num7 + (num4 / 2.0), num7 - (num4 / 2.0)));
                if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    curveTool.CurveParam.ChangeParameterOrder();
                }
                CurveParameter curveParam = curveTool.CurveParam;
                ArcTool roundCornerArc = (ArcTool)ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParam.CenterPoint, curveParam.Radius, curveParam.StartAngle, curveParam.EndAngle));
                num5 = num - num8;
                num6 = num2 - num8;
                if (!(num5 < 0.0) && num6 >= 0.0)
                {
                    if (!flag)
                    {
                        lineParameter.EndPoint = HitUtil.LineEndpointFloating(lineParameter.StartPoint, ConversionHelper.DegressToRadians(double_), num5, bool0: false);
                    }
                    else
                    {
                        lineParameter.StartPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(double_3), num5, bool0: false);
                    }
                    if (!flag2)
                    {
                        lineParameter2.StartPoint = HitUtil.LineEndpointFloating(lineParameter2.EndPoint, ConversionHelper.DegressToRadians(double_2), num6, bool0: false);
                    }
                    else
                    {
                        lineParameter2.EndPoint = HitUtil.LineEndpointFloating(lineParameter2.StartPoint, ConversionHelper.DegressToRadians(double_4), num6, bool0: false);
                    }
                    firstLine.StartPoint = lineParameter.StartPoint;
                    firstLine.EndPoint = lineParameter.EndPoint;
                    secondLine.StartPoint = lineParameter2.StartPoint;
                    secondLine.EndPoint = lineParameter2.EndPoint;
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

        private bool Method9(LineTool lineTool_1, Arc3Tool arc3Tool_0, double double_0)
        {
            ArcTool arc = ArcTool.GetArc(arc3Tool_0.Arc3Param.GetArcParameter());
            bool result;
            if (result = Method10(lineTool_1, arc, double_0))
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

        private bool Method10(LineTool lineTool_1, ArcTool arcTool_0, double double_0)
        {
            LineTool lineTool = Method_12(arcTool_0, lineTool_1, double_0);
            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool_0);
            curveTool.CurveParam.Radius += double_0;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int num = IntersectionHelper.CurveLineIntersection(curveTool.CurveParam, lineTool.LineParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
            bool flag = false;
            if (num == 0)
            {
                lineTool = Method_12(arcTool_0, lineTool_1, double_0, bool_3: true);
                curveTool.CurveParam.Radius -= double_0 * 2.0;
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
            UnitPoint unitPoint2 = Method11(arcTool_0, lineTool_1);
            if (ShapeHelper.IsStartPoint(arcTool_0, unitPoint2))
            {
                UnitPoint unitPoint3 = Method13(arcTool_0, unitPoint);
                UnitPoint unitPoint4 = Method15(lineTool_1, unitPoint, double_0);
                ArcTool arc = ArcTool.GetArc(new ArcParameter(unitPoint, double_0, unitPoint3, unitPoint4, CommonEnums.EArc3PDirection.kCCW));
                if (flag)
                {
                    arc = ArcTool.GetArc(new ArcParameter(unitPoint, double_0, unitPoint4, unitPoint3, CommonEnums.EArc3PDirection.kCCW));
                }
                arcTool_0.ArcParam.StartPoint = unitPoint3;
                if (ShapeHelper.IsStartPoint(lineTool_1, unitPoint2))
                {
                    lineTool_1.LineParam.StartPoint = unitPoint4;
                }
                else
                {
                    lineTool_1.LineParam.EndPoint = unitPoint4;
                }
                CommandParam.RoundCornerArc = arc;
            }
            else
            {
                UnitPoint unitPoint5 = Method15(lineTool_1, unitPoint, double_0);
                UnitPoint unitPoint6 = Method13(arcTool_0, unitPoint);
                ArcTool arc2 = ArcTool.GetArc(new ArcParameter(unitPoint, double_0, unitPoint5, unitPoint6, CommonEnums.EArc3PDirection.kCCW));
                if (flag)
                {
                    arc2 = ArcTool.GetArc(new ArcParameter(unitPoint, double_0, unitPoint6, unitPoint5, CommonEnums.EArc3PDirection.kCCW));
                }
                if (ShapeHelper.IsStartPoint(lineTool_1, unitPoint2))
                {
                    lineTool_1.LineParam.StartPoint = unitPoint5;
                }
                else
                {
                    lineTool_1.LineParam.EndPoint = unitPoint5;
                }
                arcTool_0.ArcParam.EndPoint = unitPoint6;
                CommandParam.RoundCornerArc = arc2;
            }
            return true;
        }

        private UnitPoint Method11(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            UnitPoint result = ShapeHelper.GetConnectionPoint(idrawObject_0, idrawObject_1);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
            UnitPoint startPoint2 = ShapeHelper.GetStartPoint(idrawObject_1);
            UnitPoint endPoint2 = ShapeHelper.GetEndPoint(idrawObject_1);
            if ((startPoint.IsEqual(startPoint2) || startPoint.IsEqual(endPoint2)) && (endPoint.IsEqual(startPoint2) || endPoint.IsEqual(endPoint2)))
            {
                UnitPoint firstLinePoint = CommandParam.FirstLinePoint;
                result = (!(PointHelper.Distance(startPoint, firstLinePoint) < PointHelper.Distance(endPoint, firstLinePoint))) ? endPoint : startPoint;
            }
            return result;
        }

        private LineTool Method_12(ArcTool arcTool_0, LineTool lineTool_1, double double_0, bool bool_3 = false)
        {
            LineTool lineTool = (LineTool)lineTool_1.Clone();
            UnitPoint unitPoint = Method11(arcTool_0, lineTool_1);
            bool flag = ShapeHelper.IsStartPoint(arcTool_0, unitPoint);
            bool flag2 = ShapeHelper.IsStartPoint(lineTool, unitPoint);
            if (flag)
            {
                if (flag2)
                {
                    lineTool.LineParam.ChangeParameterOrder();
                }
            }
            else if (!flag2)
            {
                lineTool.LineParam.ChangeParameterOrder();
            }
            double num = ConversionHelper.DegressToRadians(lineTool.LineParam.Angle);
            double double_1 = num - (Math.PI / 2.0);
            if (bool_3)
            {
                double_1 = num + (Math.PI / 2.0);
            }
            UnitPoint p = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, double_1, double_0, bool0: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(p, num, lineTool.LineParam.Length, bool0: false);
            return LineTool.GetLine(new LineParameter(p, p2));
        }

        private static UnitPoint Method13(ArcTool arcTool_0, UnitPoint unitPoint_1)
        {
            CurveTool curveTool_ = ArcHelper.ConvertArcToCurve(arcTool_0);
            return Method14(curveTool_, unitPoint_1);
        }

        private static UnitPoint Method14(CurveTool curveTool_0, UnitPoint unitPoint_1)
        {
            double angle = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, unitPoint_1);
            return ArcHelper.GetPointOnCurveAtAngle(curveTool_0.CurveParam, angle);
        }

        private static UnitPoint Method15(LineTool lineTool_1, UnitPoint unitPoint_1, double double_0)
        {
            double double_1 = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle + 90.0);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_1, double_1, double_0, bool0: false);
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint_1, p));
            return LineHelper.FindApparentIntersectPoint(lineTool_1, line, bool0: true, bool1: true);
        }

    }
}
