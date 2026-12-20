using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.Command.CommandHelper;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class RoundCornerCommand : BaseCommand
    {
        private RoundCornerLinesInputValues roundCornerLinesInputValues_0;

        private int int_0;

        private List<IDrawObject> list_0 = new();

        private List<IDrawObject> list_1 = new();

        [CompilerGenerated]
        private List<IDrawObject> list_2;

        [CompilerGenerated]
        private RoundCornerParam roundCornerParam_0;

        public List<IDrawObject> HitList
        {
            [CompilerGenerated]
            get
            {
                return list_2;
            }
            [CompilerGenerated]
            set
            {
                list_2 = value;
            }
        }

        public RoundCornerParam CommandParam
        {
            [CompilerGenerated]
            get
            {
                return roundCornerParam_0;
            }
            [CompilerGenerated]
            set
            {
                roundCornerParam_0 = value;
            }
        }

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
            if (CanExecute())
            {
                MousePoint = mousePoint;
                HitList = hitList;
                await method_0(HitList, MousePoint);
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
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        private async Task method_0(List<IDrawObject> list_3, UnitPoint unitPoint_1)
        {
            if (list_3 != null && list_3.Count != 0)
            {
                List<IDrawObject> list = ExplodeHelper.ExplodeComplexToSimple(CurrentCanvas, list_3);
                if (list.Count > list_3.Count)
                {
                    list_0.AddRange(list_3.ToList());
                    list_1.AddRange(list.ToList());
                }
                List<IDrawObject> list2 = (from idrawObject_0 in list
                                           where method_1(idrawObject_0)
                                           where idrawObject_0.PointInObject(CurrentCanvas, unitPoint_1)
                                           select idrawObject_0).ToList();
                if (list2.Count == 0)
                {
                    list_3 = null;
                }
                else if (list2.Count > 1)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else
                {
                    await method_2(list2[0], unitPoint_1);
                }
            }
        }

        private bool method_1(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ObjectType != CommonEnums.eShape.Line && idrawObject_0.ObjectType != CommonEnums.eShape.Arc && idrawObject_0.ObjectType != CommonEnums.eShape.Arc2)
            {
                return idrawObject_0.ObjectType == CommonEnums.eShape.Arc3;
            }
            return true;
        }

        private async Task method_2(IDrawObject idrawObject_0, UnitPoint unitPoint_1)
        {
            method_4(idrawObject_0, unitPoint_1);
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step3)
            {
                return;
            }
            List<IDrawObject> list = new();
            IDrawObject item = CommandParam.FirstObject.CloneDrawingObjectWithSameId();
            list.Add(item);
            IDrawObject item2 = CommandParam.SecondObject.CloneDrawingObjectWithSameId();
            list.Add(item2);
            if (((CommandParam.FirstObject.ObjectType != CommonEnums.eShape.Line || CommandParam.SecondObject.ObjectType != CommonEnums.eShape.Line) ? await method_8() : await method_7()) && CommandParam.RoundCornerArc != null)
            {
                CurrentCanvas.DataModel.AddObject(CommandParam.RoundCornerArc);
                List<IDrawObject> list2 = new();
                list2.Add(CommandParam.FirstObject);
                list2.Add(CommandParam.SecondObject);
                List<IDrawObject> list3 = list2;
                UndoRedoBunch shapeChangesInUndoRedoBunch = UndoRedoHelper.GetShapeChangesInUndoRedoBunch(list, list3);
                shapeChangesInUndoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, new List<IDrawObject> { CommandParam.RoundCornerArc }));
                if (list_0.Any())
                {
                    shapeChangesInUndoRedoBunch.InsertUndoRedoCommand(0, new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, list_1));
                    shapeChangesInUndoRedoBunch.InsertUndoRedoCommand(0, new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, list_0));
                    list_0 = new List<IDrawObject>();
                    list_1 = new List<IDrawObject>();
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(shapeChangesInUndoRedoBunch);
            }
            method_3();
        }

        private void method_3()
        {
            method_5();
            CommandParam = new RoundCornerParam();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
        }

        private void method_4(IDrawObject idrawObject_0, UnitPoint unitPoint_1)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                method_5();
                CommandParam.FirstObject = idrawObject_0;
                CommandParam.FirstLinePoint = unitPoint_1;
                CurrentCanvas.DataModel.AddObjectToSelectedList(idrawObject_0);
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            }
            else if (CommandParam.FirstObject == idrawObject_0)
            {
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(idrawObject_0);
                CommandParam.FirstObject = null;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            }
            else
            {
                CommandParam.SecondObject = idrawObject_0;
                CommandParam.SecondLinePoint = unitPoint_1;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
            }
        }

        private void method_5()
        {
            CurrentCanvas.DataModel.RemoveSelectedObjects();
        }

        private async Task<RoundCornerLinesInputValues> ReadRadius()
        {
            RoundCornerLinesInputValues roundCorner = CurrentCanvas.ConfigurationSettings.RoundCorner;
            DistanceInputParam distanceInputParam = new();
            distanceInputParam.Distance1 = roundCorner.Radius;
            if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.RoundCorner, distanceInputParam))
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

        private async Task<bool> method_7()
        {
            LineParameter lineParameter = CommandParam.FirstObject.ShapeParam as LineParameter;
            LineParameter lineParameter2 = CommandParam.SecondObject.ShapeParam as LineParameter;
            LineTool line = LineTool.GetLine(lineParameter.CloneParameter() as LineParameter);
            LineTool line2 = LineTool.GetLine(lineParameter2.CloneParameter() as LineParameter);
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
                    unitPoint4 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint2, unitPoint3, unitPoint_, bool_0: true, bool_1: true);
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
            if (roundCornerLinesInputValues_0 == null)
            {
                roundCornerLinesInputValues_0 = await ReadRadius();
            }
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
            if (!(num5 < int_0) && num6 >= int_0)
            {
                if (!flag)
                {
                    lineParameter.EndPoint = HitUtil.LineEndpointFloating(lineParameter.StartPoint, ConversionHelper.DegressToRadians(double_), num5, bool_0: false);
                    line.RotateShape(90.0, lineParameter.EndPoint);
                }
                else
                {
                    lineParameter.StartPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(double_3), num5, bool_0: false);
                    line.RotateShape(90.0, lineParameter.StartPoint);
                }
                if (!flag2)
                {
                    lineParameter2.StartPoint = HitUtil.LineEndpointFloating(lineParameter2.EndPoint, ConversionHelper.DegressToRadians(double_2), num6, bool_0: false);
                    line2.RotateShape(90.0, lineParameter2.StartPoint);
                }
                else
                {
                    lineParameter2.EndPoint = HitUtil.LineEndpointFloating(lineParameter2.StartPoint, ConversionHelper.DegressToRadians(double_4), num6, bool_0: false);
                    line2.RotateShape(90.0, lineParameter2.EndPoint);
                }
                UnitPoint unitPoint5 = LineHelper.FindApparentIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, line2.LineParam.StartPoint, line2.LineParam.EndPoint, bool_0: true, bool_1: true);
                if (unitPoint5 == UnitPoint.Empty)
                {
                    return false;
                }
                double double_6 = LineHelper.LineAngle(unitPoint4, unitPoint5);
                UnitPoint centerPoint = HitUtil.LineEndpointFloating(unitPoint4, ConversionHelper.DegressToRadians(double_6), double_5, bool_0: false);
                double num7 = LineHelper.LineAngle(centerPoint, unitPoint4);
                UnitPoint unitPoint6 = HitUtil.LineEndpointFloating(centerPoint, ConversionHelper.DegressToRadians(num7 - num4 / 2.0), radius, bool_0: false);
                double num8 = PointHelper.Distance(unitPoint6, unitPoint4);
                CurveTool curveTool = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, new CurveParameter(centerPoint, radius, num7 + num4 / 2.0, num7 - num4 / 2.0)) as CurveTool;
                if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                {
                    curveTool.CurveParam.ChangeParameterOrder();
                }
                CurveParameter curveParam = curveTool.CurveParam;
                ArcTool roundCornerArc = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParam.CenterPoint, curveParam.Radius, curveParam.StartAngle, curveParam.EndAngle)) as ArcTool;
                num5 = num - num8;
                num6 = num2 - num8;
                if (!(num5 < int_0) && num6 >= int_0)
                {
                    if (!flag)
                    {
                        lineParameter.EndPoint = HitUtil.LineEndpointFloating(lineParameter.StartPoint, ConversionHelper.DegressToRadians(double_), num5, bool_0: false);
                    }
                    else
                    {
                        lineParameter.StartPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(double_3), num5, bool_0: false);
                    }
                    if (!flag2)
                    {
                        lineParameter2.StartPoint = HitUtil.LineEndpointFloating(lineParameter2.EndPoint, ConversionHelper.DegressToRadians(double_2), num6, bool_0: false);
                    }
                    else
                    {
                        lineParameter2.EndPoint = HitUtil.LineEndpointFloating(lineParameter2.StartPoint, ConversionHelper.DegressToRadians(double_4), num6, bool_0: false);
                    }
                    CommandParam.RoundCornerArc = roundCornerArc;
                    return true;
                }
                if (!flag)
                {
                    lineParameter.EndPoint = HitUtil.LineEndpointFloating(lineParameter.StartPoint, ConversionHelper.DegressToRadians(double_), num, bool_0: false);
                }
                else
                {
                    lineParameter.StartPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(double_3), num, bool_0: false);
                }
                if (!flag2)
                {
                    lineParameter2.StartPoint = HitUtil.LineEndpointFloating(lineParameter2.EndPoint, ConversionHelper.DegressToRadians(double_2), num2, bool_0: false);
                }
                else
                {
                    lineParameter2.EndPoint = HitUtil.LineEndpointFloating(lineParameter2.StartPoint, ConversionHelper.DegressToRadians(double_4), num2, bool_0: false);
                }
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("RADIUS_IS_TOO_LARGE_FOR_SELECTED_SHAPES"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Error);
                return false;
            }
            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("RADIUS_IS_TOO_LARGE_FOR_SELECTED_SHAPES"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Error);
            return false;
        }

        private async Task<bool> method_8()
        {
            if (roundCornerLinesInputValues_0 == null)
            {
                roundCornerLinesInputValues_0 = await ReadRadius();
            }
            if (roundCornerLinesInputValues_0 == null)
            {
                return false;
            }
            CommonEnums.eShape objectType = CommandParam.FirstObject.ObjectType;
            CommonEnums.eShape objectType2 = CommandParam.SecondObject.ObjectType;
            if (objectType == CommonEnums.eShape.Line && objectType2 == CommonEnums.eShape.Arc)
            {
                LineTool lineTool_ = CommandParam.FirstObject as LineTool;
                ArcTool arcTool_ = CommandParam.SecondObject as ArcTool;
                return method_10(lineTool_, arcTool_, roundCornerLinesInputValues_0.Radius);
            }
            if (objectType == CommonEnums.eShape.Line && objectType2 == CommonEnums.eShape.Arc3)
            {
                LineTool lineTool_2 = CommandParam.FirstObject as LineTool;
                Arc3Tool arc3Tool_ = CommandParam.SecondObject as Arc3Tool;
                return method_9(lineTool_2, arc3Tool_, roundCornerLinesInputValues_0.Radius);
            }
            if (objectType == CommonEnums.eShape.Arc3 && objectType2 == CommonEnums.eShape.Line)
            {
                LineTool lineTool_3 = CommandParam.SecondObject as LineTool;
                Arc3Tool arc3Tool_2 = CommandParam.FirstObject as Arc3Tool;
                return method_9(lineTool_3, arc3Tool_2, roundCornerLinesInputValues_0.Radius);
            }
            if (objectType == CommonEnums.eShape.Arc && objectType2 == CommonEnums.eShape.Line)
            {
                LineTool lineTool_4 = CommandParam.SecondObject as LineTool;
                ArcTool arcTool_2 = CommandParam.FirstObject as ArcTool;
                return method_10(lineTool_4, arcTool_2, roundCornerLinesInputValues_0.Radius);
            }
            return false;
        }

        private bool method_9(LineTool lineTool_1, Arc3Tool arc3Tool_0, double double_0)
        {
            ArcTool arc = ArcTool.GetArc(arc3Tool_0.Arc3Param.GetArcParameter());
            bool result;
            if (result = method_10(lineTool_1, arc, double_0))
            {
                if (arc3Tool_0.Arc3Param.Direction == CommonEnums.eArc3PDirection.kCCW)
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

        private bool method_10(LineTool lineTool_1, ArcTool arcTool_0, double double_0)
        {
            LineTool lineTool = method_12(arcTool_0, lineTool_1, double_0);
            CurveTool curveTool = ArcHelper.ConvertArcToCurve(arcTool_0);
            curveTool.CurveParam.Radius += double_0;
            UnitPoint iP = UnitPoint.Empty;
            UnitPoint iP2 = UnitPoint.Empty;
            int num = IntersectionHelper.CurveLineIntersection(curveTool.CurveParam, lineTool.LineParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
            bool flag = false;
            if (num == 0)
            {
                lineTool = method_12(arcTool_0, lineTool_1, double_0, bool_3: true);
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
            UnitPoint unitPoint2 = method_11(arcTool_0, lineTool_1);
            if (ShapeHelper.smethod_66(arcTool_0, unitPoint2))
            {
                UnitPoint unitPoint3 = method_13(arcTool_0, unitPoint);
                UnitPoint unitPoint4 = method_15(lineTool_1, unitPoint, double_0);
                ArcTool arc = ArcTool.GetArc(new ArcParameter(unitPoint, double_0, unitPoint3, unitPoint4, CommonEnums.eArc3PDirection.kCCW));
                if (flag)
                {
                    arc = ArcTool.GetArc(new ArcParameter(unitPoint, double_0, unitPoint4, unitPoint3, CommonEnums.eArc3PDirection.kCCW));
                }
                arcTool_0.ArcParam.StartPoint = unitPoint3;
                if (ShapeHelper.smethod_66(lineTool_1, unitPoint2))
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
                UnitPoint unitPoint5 = method_15(lineTool_1, unitPoint, double_0);
                UnitPoint unitPoint6 = method_13(arcTool_0, unitPoint);
                ArcTool arc2 = ArcTool.GetArc(new ArcParameter(unitPoint, double_0, unitPoint5, unitPoint6, CommonEnums.eArc3PDirection.kCCW));
                if (flag)
                {
                    arc2 = ArcTool.GetArc(new ArcParameter(unitPoint, double_0, unitPoint6, unitPoint5, CommonEnums.eArc3PDirection.kCCW));
                }
                if (ShapeHelper.smethod_66(lineTool_1, unitPoint2))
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

        private UnitPoint method_11(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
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

        private LineTool method_12(ArcTool arcTool_0, LineTool lineTool_1, double double_0, bool bool_3 = false)
        {
            LineTool lineTool = lineTool_1.Clone() as LineTool;
            UnitPoint unitPoint = method_11(arcTool_0, lineTool_1);
            bool flag = ShapeHelper.smethod_66(arcTool_0, unitPoint);
            bool flag2 = ShapeHelper.smethod_66(lineTool, unitPoint);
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
            double double_1 = num - Math.PI / 2.0;
            if (bool_3)
            {
                double_1 = num + Math.PI / 2.0;
            }
            UnitPoint p = HitUtil.LineEndpointFloating(lineTool.LineParam.StartPoint, double_1, double_0, bool_0: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(p, num, lineTool.LineParam.Length, bool_0: false);
            return LineTool.GetLine(new LineParameter(p, p2));
        }

        private UnitPoint method_13(ArcTool arcTool_0, UnitPoint unitPoint_1)
        {
            CurveTool curveTool_ = ArcHelper.ConvertArcToCurve(arcTool_0);
            return method_14(curveTool_, unitPoint_1);
        }

        private UnitPoint method_14(CurveTool curveTool_0, UnitPoint unitPoint_1)
        {
            double angle = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, unitPoint_1);
            return ArcHelper.GetPointOnCurveAtAngle(curveTool_0.CurveParam, angle);
        }

        private UnitPoint method_15(LineTool lineTool_1, UnitPoint unitPoint_1, double double_0)
        {
            double double_1 = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle + 90.0);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_1, double_1, double_0, bool_0: false);
            LineTool line = LineTool.GetLine(new LineParameter(unitPoint_1, p));
            return LineHelper.FindApparentIntersectPoint(lineTool_1, line, bool_0: true, bool_1: true);
        }

    }
}
