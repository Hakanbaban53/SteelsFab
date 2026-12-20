using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.Command.CommandHelper;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class RoundCornerLinesCommand : BaseCommand
    {
        private RoundCornerLinesInputValues roundCornerLinesInputValues_0;

        private int int_0;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        [CompilerGenerated]
        private RoundCornerLinesParam roundCornerLinesParam_0;

        public List<IDrawObject> HitList
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public RoundCornerLinesParam CommandParam
        {
            [CompilerGenerated]
            get
            {
                return roundCornerLinesParam_0;
            }
            [CompilerGenerated]
            set
            {
                roundCornerLinesParam_0 = value;
            }
        }

        public RoundCornerLinesCommand()
        {
            CommandParam = new RoundCornerLinesParam();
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

        private async Task method_0(List<IDrawObject> list_1, UnitPoint unitPoint_1)
        {
            if (list_1 != null && list_1.Count != 0)
            {
                List<IDrawObject> ienumerable_ = ExplodeHelper.ExplodeComplexToSimple(CurrentCanvas, list_1);
                List<LineTool> list = (from lineTool_0 in LineHelper.GetLines(ienumerable_)
                                       where LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_1, CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth)
                                       select lineTool_0).ToList();
                if (list.Count == 0)
                {
                    list_1 = null;
                }
                else if (list.Count > 1)
                {
                    await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                }
                else
                {
                    await method_1(list[0], unitPoint_1);
                }
            }
        }

        private async Task method_1(LineTool lineTool_1, UnitPoint unitPoint_1)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                CommandParam.FirstLine = lineTool_1;
                CommandParam.FirstLinePoint = unitPoint_1;
                lineTool_1.IsSelected = true;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                return;
            }
            if (CommandParam.FirstLine == lineTool_1)
            {
                lineTool_1.IsSelected = false;
                CommandParam.FirstLine = null;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            CommandParam.SecondLine = lineTool_1;
            CommandParam.SecondLinePoint = unitPoint_1;
            List<IDrawObject> list = new();
            IDrawObject drawObject = CommandParam.FirstLine.Clone();
            drawObject.Id = CommandParam.FirstLine.Id;
            list.Add(drawObject);
            IDrawObject drawObject2 = CommandParam.SecondLine.Clone();
            drawObject2.Id = CommandParam.SecondLine.Id;
            list.Add(drawObject2);
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
            await method_3();
            if (CommandParam.RoundCorner != null)
            {
                CurrentCanvas.DataModel.AddObject(CommandParam.RoundCorner);
                List<IDrawObject> list2 = new();
                list2.Add(CommandParam.FirstLine);
                list2.Add(CommandParam.SecondLine);
                List<IDrawObject> list_ = list2;
                UndoRedoBunch shapeChangesInUndoRedoBunch = UndoRedoHelper.GetShapeChangesInUndoRedoBunch(list, list_);
                shapeChangesInUndoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, new List<IDrawObject> { CommandParam.RoundCorner }));
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(shapeChangesInUndoRedoBunch);
            }
            method_2();
            CommandParam = new RoundCornerLinesParam();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
        }

        private void method_2()
        {
            IEnumerable<IDrawObject> enumerable = CurrentCanvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsSelected);
            foreach (IDrawObject item in enumerable)
            {
                item.IsSelected = false;
            }
        }

        private async Task<bool> method_3()
        {
            LineParameter lineParameter = CommandParam.FirstLine.ShapeParam as LineParameter;
            LineParameter lineParameter2 = CommandParam.SecondLine.ShapeParam as LineParameter;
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
                RoundCornerLinesInputValues roundCorner = CurrentCanvas.ConfigurationSettings.RoundCorner;
                DistanceInputParam distanceInputParam = new();
                distanceInputParam.Distance1 = roundCorner.Radius;
                if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.RoundCorner, distanceInputParam))
                {
                    return false;
                }

                RoundCornerLinesInputValues roundCornerLinesInputValues = RoundCornerLinesInputValues.DefaultSetting();
                roundCornerLinesInputValues.Radius = distanceInputParam.Distance1;
                roundCornerLinesInputValues_0 = roundCornerLinesInputValues;
                CurrentCanvas.ConfigurationSettings.RoundCorner = roundCornerLinesInputValues_0;
                Configuration.Save(CurrentCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
                CurrentCanvas.UpdateConfiguration();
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
                ArcTool roundCorner2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParam.CenterPoint, curveParam.Radius, curveParam.StartAngle, curveParam.EndAngle)) as ArcTool;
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
                    CommandParam.RoundCorner = roundCorner2;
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

    }
}
