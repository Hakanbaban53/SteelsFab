using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class MeetLinesCommand : BaseCommand
    {
        [field: CompilerGenerated]
        public List<IDrawObject> HitList
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public MeetLinesParam CommandParam
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public MeetLinesCommand()
        {
            CommandParam = new MeetLinesParam();
            CurrentOperationStatus = CommandEnums.CommandStatus.MeetLinesStarted;
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                HitList = hitList;
                method_0(HitList, MousePoint);
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        private void method_0(List<IDrawObject> list_1, UnitPoint unitPoint_1)
        {
            if (list_1 != null && list_1.Count != 0)
            {
                List<LineTool> lines = LineHelper.GetLines(list_1);
                if (lines.Count == 0)
                {
                }
                else if (lines.Count > 1)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else
                {
                    method_1(lines[0], unitPoint_1);
                }
            }
        }

        private void method_1(LineTool lineTool_1, UnitPoint unitPoint_1)
        {
            if (CurrentOperationStatus == CommandEnums.CommandStatus.MeetLinesStarted)
            {
                CurrentOperationStatus = CommandEnums.CommandStatus.MeetLinesSelectLine1;
            }
            if (CurrentOperationStatus == CommandEnums.CommandStatus.MeetLinesSelectLine1)
            {
                CommandParam.FirstLine = lineTool_1;
                CommandParam.FirstLinePoint = unitPoint_1;
                lineTool_1.IsSelected = true;
                CurrentOperationStatus = CommandEnums.CommandStatus.MeetLinesSelectLine2;
                return;
            }
            if (CommandParam.FirstLine == lineTool_1)
            {
                lineTool_1.IsSelected = false;
                CommandParam.FirstLine = null;
                CurrentOperationStatus = CommandEnums.CommandStatus.MeetLinesSelectLine1;
                return;
            }
            CommandParam.SecondLine = lineTool_1;
            CommandParam.SecondLinePoint = unitPoint_1;
            List<IDrawObject> list = [];
            IDrawObject drawObject = CommandParam.FirstLine.Clone();
            drawObject.Id = CommandParam.FirstLine.Id;
            list.Add(drawObject);
            IDrawObject drawObject2 = CommandParam.SecondLine.Clone();
            drawObject2.Id = CommandParam.SecondLine.Id;
            list.Add(drawObject2);
            method_3();
            List<IDrawObject> list2 = [CommandParam.FirstLine, CommandParam.SecondLine];
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(UndoRedoHelper.GetShapeChangesInUndoRedoBunch(list, list2));
            method_2();
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private void method_2()
        {
            IEnumerable<IDrawObject> enumerable = CurrentCanvas.DataModel.DrawingObjects.Where(idrawObject_0 => idrawObject_0.IsSelected);
            foreach (IDrawObject item in enumerable)
            {
                item.IsSelected = false;
            }
        }

        private void method_3()
        {
            LineParameter lineParameter = CommandParam.FirstLine.ShapeParam as LineParameter;
            LineParameter lineParameter2 = CommandParam.SecondLine.ShapeParam as LineParameter;
            UnitPoint unitPoint = new(lineParameter.StartPoint);
            UnitPoint unitPoint_ = new(lineParameter.EndPoint);
            UnitPoint unitPoint_2 = new(lineParameter2.StartPoint);
            UnitPoint unitPoint_3 = new(lineParameter2.EndPoint);
            UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
            if (unitPoint2 == UnitPoint.Empty)
            {
                UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool_0: true, bool_1: true);
                if (unitPoint3 == UnitPoint.Empty)
                {
                    _ = Common.ShowMessage(Localization.LocalizedText.Get("Cad.ParallelLines"));
                    return;
                }
                lineParameter.ExtendLineToPoint(unitPoint3);
                lineParameter2.ExtendLineToPoint(unitPoint3);
            }
            else
            {
                lineParameter.AdjustEndPointsToInsterSection(CommandParam.FirstLinePoint, unitPoint2);
                lineParameter2.AdjustEndPointsToInsterSection(CommandParam.SecondLinePoint, unitPoint2);
            }
        }

    }
}
