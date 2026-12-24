using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Input;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class TrimExtendCommand : BaseCommand
    {
        private TrimExtendParameter? CommandParam { get; set; }

        [field: CompilerGenerated]
        private List<IDrawObject>? HitList
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                Method0();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute() && commandSenderType != CommandEnums.CommandSenderType.MouseMove)
            {
                MousePoint = mousePoint;
                Method0();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                HitList = hitList;
                Method0();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public TrimExtendCommand()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.TrimExtendStarted;
        }

        private void Method0()
        {
            if (HitList == null)
            {
                return;
            }
            List<LineTool> lines = LineHelper.GetLines(HitList);
            if (lines.Count != 0 && Method_1(lines, MousePoint))
            {
                CommonFunction.HandleSelection(HitList, CurrentCanvas);
            }
            HitList = null;
        }

        private bool Method_1(List<LineTool> ilist_0, UnitPoint unitPoint_1)
        {
            if (CurrentOperationStatus == CommandEnums.CommandStatus.TrimExtendStarted)
            {
                CommandParam = new TrimExtendParameter();
                CurrentOperationStatus = CommandEnums.CommandStatus.TrimExtendSelectObjects;
            }
            if (CommandParam is not TrimExtendParameter trimOperationArgs)
            {
                return false;
            }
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
                foreach (LineTool item2 in ilist_0.Where(lineTool_0 => !trimOperationArgs.Data.OriginalLines.ContainsKey(lineTool_0)))
                {
                    trimOperationArgs.Data.OriginalLines.Add(item2, unitPoint_1);
                }
                return true;
            }
            if (CurrentCanvas.InputModifiers == KeyModifiers.Control)
            {
                foreach (LineTool item3 in ilist_0)
                {
                    if (!trimOperationArgs.Data.OriginalLines.TryAdd(item3, unitPoint_1))
                    {
                        _ = trimOperationArgs.Data.OriginalLines.Remove(item3);
                    }
                }
                return true;
            }
            if (CurrentOperationStatus != CommandEnums.CommandStatus.TrimExtendSelectTrimToLine)
            {
                return false;
            }
            trimOperationArgs.Data.ReferenceShape = ilist_0[0];
            List<IDrawObject> list = [];
            foreach (LineTool key in trimOperationArgs.Data.OriginalLines.Keys)
            {
                IDrawObject drawObject = key.Clone();
                drawObject.Id = key.Id;
                list.Add(drawObject);
            }
            RunTrim(trimOperationArgs);
            List<IDrawObject> list_ = [.. trimOperationArgs.Data.OriginalLines.Keys.Select(lineTool_1 => lineTool_1.Clone())];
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
            if (trimOperationArgs.Data.ReferenceShape is not LineTool referenceShape)
            {
                return;
            }
            LineParameter lineParameter = referenceShape.LineParam;
            foreach (KeyValuePair<LineTool, UnitPoint> originalLine in trimOperationArgs.Data.OriginalLines)
            {
                LineTool key = originalLine.Key;
                UnitPoint value = originalLine.Value;
                LineParameter lineParameter2 = key.LineParam;
                UnitPoint unitPoint = new(lineParameter2.StartPoint);
                UnitPoint unitPoint_ = new(lineParameter2.EndPoint);
                UnitPoint unitPoint_2 = new(lineParameter.StartPoint);
                UnitPoint unitPoint_3 = new(lineParameter.EndPoint);
                UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
                if (unitPoint2 == UnitPoint.Empty)
                {
                    UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool0: true, bool1: false);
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
