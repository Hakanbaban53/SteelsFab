using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Input;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;

namespace SteelsCAM.CadCam.Command
{
    public class TrimExtendCommand : BaseCommand
    {
        [CompilerGenerated]
        private List<IDrawObject> list_0;

        public TrimExtendParameter CommandParam { get; set; }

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

        public override void Execute()
        {
            if (CanExecute())
            {
                method_0();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute() && commandSenderType != CommandEnums.CommandSenderType.MouseMove)
            {
                MousePoint = mousePoint;
                method_0();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                HitList = hitList;
                method_0();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public TrimExtendCommand()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.TrimExtendStarted;
        }

        private void method_0()
        {
            if (HitList == null)
            {
                return;
            }
            List<LineTool> lines = LineHelper.GetLines(HitList);
            if (HitList.Count != 0)
            {
                if (method_1(lines, MousePoint))
                {
                    CommonFunction.HandleSelection(HitList, CurrentCanvas);
                }
                HitList = null;
            }
        }

        private bool method_1(IList<LineTool> ilist_0, UnitPoint unitPoint_1)
        {
            if (CurrentOperationStatus == CommandEnums.CommandStatus.TrimExtendStarted)
            {
                CommandParam = new TrimExtendParameter();
                CurrentOperationStatus = CommandEnums.CommandStatus.TrimExtendSelectObjects;
            }
            TrimExtendParameter trimOperationArgs = CommandParam;
            if (trimOperationArgs.Data.OriginalLines.Count == 0)
            {
                foreach (LineTool item in ilist_0)
                {
                    trimOperationArgs.Data.OriginalLines.Add(item, unitPoint_1);
                }
                CurrentOperationStatus = CommandEnums.CommandStatus.TrimExtendSelectTrimToLine;
                return true;
            }
            if (CurrentCanvas.InputModifiers == KeyModifiers.Shift)
            {
                foreach (LineTool item2 in ilist_0.Where((LineTool lineTool_0) => !trimOperationArgs.Data.OriginalLines.ContainsKey(lineTool_0)))
                {
                    trimOperationArgs.Data.OriginalLines.Add(item2, unitPoint_1);
                }
                return true;
            }
            if (CurrentCanvas.InputModifiers == KeyModifiers.Control)
            {
                foreach (LineTool item3 in ilist_0)
                {
                    if (trimOperationArgs.Data.OriginalLines.ContainsKey(item3))
                    {
                        trimOperationArgs.Data.OriginalLines.Remove(item3);
                    }
                    else
                    {
                        trimOperationArgs.Data.OriginalLines.Add(item3, unitPoint_1);
                    }
                }
                return true;
            }
            if (CurrentOperationStatus != CommandEnums.CommandStatus.TrimExtendSelectTrimToLine)
            {
                return false;
            }
            trimOperationArgs.Data.ReferenceShape = ilist_0[0];
            trimOperationArgs.Data.ReferencePoint = unitPoint_1;
            List<IDrawObject> list = new();
            foreach (LineTool key in trimOperationArgs.Data.OriginalLines.Keys)
            {
                IDrawObject drawObject = key.Clone();
                drawObject.Id = key.Id;
                list.Add(drawObject);
            }
            RunTrim(trimOperationArgs);
            List<IDrawObject> list_ = trimOperationArgs.Data.OriginalLines.Keys.Select((LineTool lineTool_1) => lineTool_1.Clone()).ToList();
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(UndoRedoHelper.GetShapeChangesInUndoRedoBunch(list, list_));
            CurrentCanvas.DeselectShapes();
            CurrentCanvas.SetCurrentOperationStatus(CommonEnums.eOperationStatus.TrimExtendStarted);
            CurrentOperationStatus = CommandEnums.CommandStatus.TrimExtendStarted;
            CommandParam = null;
            CurrentCanvas.DoInvalidate();
            return false;
        }

        private static void RunTrim(TrimExtendParameter trimOperationArgs)
        {
            LineParameter lineParameter = trimOperationArgs.Data.ReferenceShape.ShapeParam as LineParameter;
            foreach (KeyValuePair<LineTool, UnitPoint> originalLine in trimOperationArgs.Data.OriginalLines)
            {
                LineTool key = originalLine.Key;
                UnitPoint value = originalLine.Value;
                LineParameter lineParameter2 = key.ShapeParam as LineParameter;
                UnitPoint unitPoint = new(lineParameter2.StartPoint);
                UnitPoint unitPoint_ = new(lineParameter2.EndPoint);
                UnitPoint unitPoint_2 = new(lineParameter.StartPoint);
                UnitPoint unitPoint_3 = new(lineParameter.EndPoint);
                UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
                if (unitPoint2 == UnitPoint.Empty)
                {
                    UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool_0: true, bool_1: false);
                    if (!(unitPoint3 == UnitPoint.Empty))
                    {
                        lineParameter2.ExtendLineToPoint(unitPoint3);
                    }
                }
                else
                {
                    lineParameter2.AdjustEndPointsToInsterSection(value, unitPoint2);
                }
            }
        }

    }
}
