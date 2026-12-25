using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class StepLinesCommand : BaseCommand
    {
        private StepLinesInputValues? stepLinesInputValues_0;

        private List<IDrawObject> list_0 = [];

        private List<IDrawObject> list_1 = [];

        private StepLinesParam CommandParam { get; set; }

        public StepLinesCommand()
        {
            CommandParam = new StepLinesParam();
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
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("STEPLINE");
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
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_THE_DIMENSION");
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
            List<LineTool> hits = [.. LineHelper.GetLines(edges).Where(line => LineHelper.IsPointInLine(
                line.LineParam, unitPoint_1, CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth))];
            if (hits.Count > 1)
            {
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error).ConfigureAwait(true);
            }
            else if (hits.Count == 1)
            {
                await Method_1(hits[0]).ConfigureAwait(true);
            }
        }

        private async Task Method_1(LineTool pickedLine)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                Method2();
                CommandParam.FirstLine = pickedLine;
                CurrentCanvas.DataModel.AddObjectToSelectedList(pickedLine);
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                return;
            }
            if (CommandParam.FirstLine is not LineTool firstLine)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            if (firstLine == pickedLine)
            {
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(pickedLine);
                CommandParam.FirstLine = null;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            List<IDrawObject> originals = [firstLine.CloneDrawingObjectWithSameId(), pickedLine.CloneDrawingObjectWithSameId()];
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
            if (await Method3(firstLine.LineParam, pickedLine.LineParam).ConfigureAwait(true) && CommandParam.NewLines is { Count: > 0 } newLines)
            {
                newLines.ForEach(CurrentCanvas.DataModel.AddObject);
                UndoRedoBunch shapeChangesInUndoRedoBunch = UndoRedoHelper.GetShapeChangesInUndoRedoBunch(originals, [firstLine, pickedLine])
                    ?? throw new InvalidOperationException("Neither edge was changed.");
                shapeChangesInUndoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, [.. newLines]));
                if (list_0.Count != 0)
                {
                    shapeChangesInUndoRedoBunch.InsertUndoRedoCommand(0, new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, list_1));
                    shapeChangesInUndoRedoBunch.InsertUndoRedoCommand(0, new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, list_0));
                    list_0 = [];
                    list_1 = [];
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(shapeChangesInUndoRedoBunch);
            }
            Method2();
            CommandParam = new StepLinesParam();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
        }

        private void Method2()
        {
            CurrentCanvas.DataModel.RemoveSelectedObjects();
        }

        private async Task<bool> Method3(LineParameter firstLine, LineParameter secondLine)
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
            if (stepLinesInputValues_0 == null)
            {
                StepLinesInputValues stepLine = CurrentCanvas.ConfigurationSettings.StepLine;
                DistanceInputParam distanceInputParam = new()
                {
                    Distance1 = stepLine.XDim,
                    Distance2 = stepLine.YDim
                };
                if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.StepLine, distanceInputParam).ConfigureAwait(true))
                {
                    return false;
                }

                StepLinesInputValues stepLinesInputValues = StepLinesInputValues.DefaultSetting();
                stepLinesInputValues.XDim = distanceInputParam.Distance1;
                stepLinesInputValues.YDim = distanceInputParam.Distance2;
                stepLinesInputValues_0 = stepLinesInputValues;
                CurrentCanvas.ConfigurationSettings.StepLine = stepLinesInputValues_0;
                Configuration.Save(CurrentCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
                CurrentCanvas.UpdateConfiguration();
            }
            double num3 = num - stepLinesInputValues_0.XDim;
            double num4 = num2 - stepLinesInputValues_0.YDim;
            if (!(num3 < 0.0) && num4 >= 0.0)
            {
                if (!flag)
                {
                    lineParameter.EndPoint = HitUtil.LineEndpointFloating(lineParameter.StartPoint, ConversionHelper.DegressToRadians(double_), num3, bool0: false);
                    line.RotateShape(90.0, lineParameter.EndPoint);
                }
                else
                {
                    lineParameter.StartPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(double_3), num3, bool0: false);
                    line.RotateShape(90.0, lineParameter.StartPoint);
                }
                if (!flag2)
                {
                    lineParameter2.StartPoint = HitUtil.LineEndpointFloating(lineParameter2.EndPoint, ConversionHelper.DegressToRadians(double_2), num4, bool0: false);
                    line2.RotateShape(90.0, lineParameter2.StartPoint);
                }
                else
                {
                    lineParameter2.EndPoint = HitUtil.LineEndpointFloating(lineParameter2.StartPoint, ConversionHelper.DegressToRadians(double_4), num4, bool0: false);
                    line2.RotateShape(90.0, lineParameter2.EndPoint);
                }
                UnitPoint unitPoint5 = LineHelper.FindApparentIntersectPoint(line.LineParam.StartPoint, line.LineParam.EndPoint, line2.LineParam.StartPoint, line2.LineParam.EndPoint, bool0: true, bool1: true);
                if (unitPoint5 == UnitPoint.Empty)
                {
                    return false;
                }
                CommandParam.NewLines =
                [
                    (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter((!flag) ? lineParameter.EndPoint : lineParameter.StartPoint, unitPoint5)),
                    (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter((!flag2) ? lineParameter2.StartPoint : lineParameter2.EndPoint, unitPoint5)),
                ];
                firstLine.StartPoint = lineParameter.StartPoint;
                firstLine.EndPoint = lineParameter.EndPoint;
                secondLine.StartPoint = lineParameter2.StartPoint;
                secondLine.EndPoint = lineParameter2.EndPoint;
                return true;
            }
            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("DISTANCE_IS_TOO_LARGE_FOR_SELECTED_SHAPES"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Error).ConfigureAwait(true);
            return false;
        }
    }
}
