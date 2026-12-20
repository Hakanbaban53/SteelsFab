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
    public class ChamferLinesCommand : BaseCommand
    {
        private ChamferInputValues chamferInputValues_0;

        private int int_0;

        private List<IDrawObject> list_0 = new();

        private List<IDrawObject> list_1 = new();

        [CompilerGenerated]
        private List<IDrawObject> list_2;

        [CompilerGenerated]
        private ChamferLinesParam chamferLinesParam_0;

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

        public ChamferLinesParam CommandLinesParam
        {
            [CompilerGenerated]
            get
            {
                return chamferLinesParam_0;
            }
            [CompilerGenerated]
            set
            {
                chamferLinesParam_0 = value;
            }
        }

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
                List<LineTool> list2 = (from lineTool_0 in LineHelper.GetLines(list)
                                        where LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_1, CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth)
                                        select lineTool_0).ToList();
                if (list2.Count == 0)
                {
                    list_3 = null;
                }
                else if (list2.Count > 1)
                {
                    await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                }
                else
                {
                    await method_1(list2[0], unitPoint_1);
                }
            }
        }

        private async Task method_1(LineTool lineTool_1, UnitPoint unitPoint_1)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                method_2();
                CommandLinesParam.FirstLine = lineTool_1;
                CommandLinesParam.FirstLinePoint = unitPoint_1;
                CurrentCanvas.DataModel.AddObjectToSelectedList(lineTool_1);
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                return;
            }
            if (CommandLinesParam.FirstLine == lineTool_1)
            {
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(lineTool_1);
                CommandLinesParam.FirstLine = null;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                return;
            }
            CommandLinesParam.SecondLine = lineTool_1;
            CommandLinesParam.SecondLinePoint = unitPoint_1;
            List<IDrawObject> list = new();
            IDrawObject drawObject = CommandLinesParam.FirstLine.Clone();
            drawObject.Id = CommandLinesParam.FirstLine.Id;
            list.Add(drawObject);
            IDrawObject drawObject2 = CommandLinesParam.SecondLine.Clone();
            drawObject2.Id = CommandLinesParam.SecondLine.Id;
            list.Add(drawObject2);
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
            await method_3();
            if (CommandLinesParam.NewLine != null)
            {
                CurrentCanvas.DataModel.AddObject(CommandLinesParam.NewLine);
                List<IDrawObject> list2 = new();
                list2.Add(CommandLinesParam.FirstLine);
                list2.Add(CommandLinesParam.SecondLine);
                List<IDrawObject> list3 = list2;
                UndoRedoBunch shapeChangesInUndoRedoBunch = UndoRedoHelper.GetShapeChangesInUndoRedoBunch(list, list3);
                shapeChangesInUndoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, new List<IDrawObject> { CommandLinesParam.NewLine }));
                if (list_0.Any())
                {
                    shapeChangesInUndoRedoBunch.InsertUndoRedoCommand(0, new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, list_1));
                    shapeChangesInUndoRedoBunch.InsertUndoRedoCommand(0, new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, list_0));
                    list_0 = new List<IDrawObject>();
                    list_1 = new List<IDrawObject>();
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(shapeChangesInUndoRedoBunch);
            }
            method_2();
            CommandLinesParam = new ChamferLinesParam();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
        }

        private void method_2()
        {
            CurrentCanvas.DataModel.RemoveSelectedObjects();
        }

        private async Task<bool> method_3()
        {
            LineParameter lineParameter = CommandLinesParam.FirstLine.ShapeParam as LineParameter;
            LineParameter lineParameter2 = CommandLinesParam.SecondLine.ShapeParam as LineParameter;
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
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint_, unitPoint_2, unitPoint, unitPoint_3, bool_0: true, bool_1: true);
            if (unitPoint2 == UnitPoint.Empty)
            {
                return false;
            }
            bool flag = PointHelper.Distance(unitPoint_2, unitPoint2) > PointHelper.Distance(unitPoint_, unitPoint2);
            bool flag2 = PointHelper.Distance(unitPoint, unitPoint2) > PointHelper.Distance(unitPoint_3, unitPoint2);
            if (chamferInputValues_0 == null)
            {
                ChamferInputValues chamfer = CurrentCanvas.ConfigurationSettings.Chamfer;
                DistanceInputParam distanceInputParam = new();
                distanceInputParam.Distance1 = chamfer.XDim;
                distanceInputParam.Distance2 = chamfer.YDim;
                if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.Chamfer, distanceInputParam))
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
            if (!(num3 < int_0) && num4 >= int_0)
            {
                if (!flag)
                {
                    lineParameter.EndPoint = HitUtil.LineEndpointFloating(lineParameter.StartPoint, ConversionHelper.DegressToRadians(double_), num3, bool_0: false);
                }
                else
                {
                    lineParameter.StartPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(double_3), num3, bool_0: false);
                }
                if (!flag2)
                {
                    lineParameter2.StartPoint = HitUtil.LineEndpointFloating(lineParameter2.EndPoint, ConversionHelper.DegressToRadians(double_2), num4, bool_0: false);
                }
                else
                {
                    lineParameter2.EndPoint = HitUtil.LineEndpointFloating(lineParameter2.StartPoint, ConversionHelper.DegressToRadians(double_4), num4, bool_0: false);
                }
                CommandLinesParam.NewLine = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter((!flag) ? lineParameter.EndPoint : lineParameter.StartPoint, (!flag2) ? lineParameter2.StartPoint : lineParameter2.EndPoint)) as LineTool;
                return true;
            }
            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("DISTANCE_IS_TOO_LARGE_FOR_SELECTED_SHAPES"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Error);
            return false;
        }
    }
}
