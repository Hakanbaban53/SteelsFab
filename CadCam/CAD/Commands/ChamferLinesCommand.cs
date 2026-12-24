using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class ChamferLinesCommand : BaseCommand
    {
        private ChamferInputValues? chamferInputValues_0;

        private List<IDrawObject> list_0 = [];

        private List<IDrawObject> list_1 = [];

        private ChamferLinesParam CommandLinesParam { get; set; }

        public ChamferLinesCommand()
        {
            CommandLinesParam = new ChamferLinesParam();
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
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("CHAMFER");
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
                CommandLinesParam.FirstLine = pickedLine;
                CurrentCanvas.DataModel.AddObjectToSelectedList(pickedLine);
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                return;
            }
            if (CommandLinesParam.FirstLine is not LineTool firstLine)
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            if (firstLine == pickedLine)
            {
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(pickedLine);
                CommandLinesParam.FirstLine = null;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            List<IDrawObject> originals = [firstLine.CloneDrawingObjectWithSameId(), pickedLine.CloneDrawingObjectWithSameId()];
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
            if (await Method3(firstLine.LineParam, pickedLine.LineParam).ConfigureAwait(true) && CommandLinesParam.NewLine is LineTool newLine)
            {
                CurrentCanvas.DataModel.AddObject(newLine);
                UndoRedoBunch shapeChangesInUndoRedoBunch = UndoRedoHelper.GetShapeChangesInUndoRedoBunch(originals, [firstLine, pickedLine])
                    ?? throw new InvalidOperationException("Neither edge was changed.");
                shapeChangesInUndoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, [newLine]));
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
            CommandLinesParam = new ChamferLinesParam();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
        }

        private void Method2()
        {
            CurrentCanvas.DataModel.RemoveSelectedObjects();
        }

        private async Task<bool> Method3(LineParameter lineParameter, LineParameter lineParameter2)
        {
            double num = PointHelper.Distance(lineParameter.StartPoint, lineParameter.EndPoint).RoundToThreePrecision();
            double num2 = PointHelper.Distance(lineParameter2.StartPoint, lineParameter2.EndPoint).RoundToThreePrecision();
            double double_ = LineHelper.LineAngle(lineParameter.StartPoint, lineParameter.EndPoint);
            double double_2 = LineHelper.LineAngle(lineParameter2.EndPoint, lineParameter2.StartPoint);
            double double_3 = LineHelper.LineAngle(lineParameter.EndPoint, lineParameter.StartPoint);
            double double_4 = LineHelper.LineAngle(lineParameter2.StartPoint, lineParameter2.EndPoint);
            UnitPoint unitPoint_ = new(lineParameter.StartPoint);
            UnitPoint unitPoint_2 = new(lineParameter.EndPoint);
            UnitPoint unitPoint = new(lineParameter2.StartPoint);
            UnitPoint unitPoint_3 = new(lineParameter2.EndPoint);
            if (!unitPoint_.EqualsInPrecision(unitPoint, 0.001) && !unitPoint_2.EqualsInPrecision(unitPoint, 0.001) && !unitPoint_3.EqualsInPrecision(unitPoint_, 0.001) && !unitPoint_3.EqualsInPrecision(unitPoint_2, 0.001))
            {
                return false;
            }
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint_, unitPoint_2, unitPoint, unitPoint_3, bool0: true, bool1: true);
            if (unitPoint2 == UnitPoint.Empty)
            {
                return false;
            }
            bool flag = PointHelper.Distance(unitPoint_2, unitPoint2) > PointHelper.Distance(unitPoint_, unitPoint2);
            bool flag2 = PointHelper.Distance(unitPoint, unitPoint2) > PointHelper.Distance(unitPoint_3, unitPoint2);
            if (chamferInputValues_0 == null)
            {
                ChamferInputValues chamfer = CurrentCanvas.ConfigurationSettings.Chamfer;
                DistanceInputParam distanceInputParam = new()
                {
                    Distance1 = chamfer.XDim,
                    Distance2 = chamfer.YDim
                };
                if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.Chamfer, distanceInputParam).ConfigureAwait(true))
                {
                    return false;
                }

                ChamferInputValues chamferInputValues = ChamferInputValues.DefaultSetting();
                chamferInputValues.XDim = distanceInputParam.Distance1;
                chamferInputValues.YDim = distanceInputParam.Distance2;
                chamferInputValues_0 = chamferInputValues;
                CurrentCanvas.ConfigurationSettings.Chamfer = chamferInputValues_0;
                Configuration.Save(CurrentCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
                CurrentCanvas.UpdateConfiguration();
            }
            double num3 = num - chamferInputValues_0.XDim;
            double num4 = num2 - chamferInputValues_0.YDim;
            if (!(num3 < 0.0) && num4 >= 0.0)
            {
                if (!flag)
                {
                    lineParameter.EndPoint = HitUtil.LineEndpointFloating(lineParameter.StartPoint, ConversionHelper.DegressToRadians(double_), num3, bool0: false);
                }
                else
                {
                    lineParameter.StartPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(double_3), num3, bool0: false);
                }
                if (!flag2)
                {
                    lineParameter2.StartPoint = HitUtil.LineEndpointFloating(lineParameter2.EndPoint, ConversionHelper.DegressToRadians(double_2), num4, bool0: false);
                }
                else
                {
                    lineParameter2.EndPoint = HitUtil.LineEndpointFloating(lineParameter2.StartPoint, ConversionHelper.DegressToRadians(double_4), num4, bool0: false);
                }
                CommandLinesParam.NewLine = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter((!flag) ? lineParameter.EndPoint : lineParameter.StartPoint, (!flag2) ? lineParameter2.StartPoint : lineParameter2.EndPoint));
                return true;
            }
            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("DISTANCE_IS_TOO_LARGE_FOR_SELECTED_SHAPES"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Error).ConfigureAwait(true);
            return false;
        }
    }
}
