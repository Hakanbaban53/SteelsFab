using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Input;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class TrimExtendCommand : BaseCommand
    {
        private TrimExtendParameter? CommandParam { get; set; }

        private List<IDrawObject>? HitList { get; set; }

        public override void Execute()
        {
            if (CanExecute())
            {
                TrimAtHit();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute() && commandSenderType != CommandEnums.CommandSenderType.MouseMove)
            {
                MousePoint = mousePoint;
                TrimAtHit();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                HitList = hitList;
                TrimAtHit();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public TrimExtendCommand()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.TrimExtendStarted;
        }

        private void TrimAtHit()
        {
            if (HitList == null)
            {
                return;
            }
            List<LineTool> lines = LineHelper.GetLines(HitList);
            if (lines.Count != 0 && TrimOrExtendLines(lines, MousePoint))
            {
                CommonFunction.HandleSelection(HitList, CurrentCanvas);
            }
            HitList = null;
        }

        private bool TrimOrExtendLines(List<LineTool> lines, UnitPoint unitPoint)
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
                foreach (LineTool item in lines)
                {
                    trimOperationArgs.Data.OriginalLines.Add(item, unitPoint);
                }
                CurrentOperationStatus = CommandEnums.CommandStatus.TrimExtendSelectTrimToLine;
                return true;
            }
            if (CurrentCanvas.InputModifiers == KeyModifiers.Shift)
            {
                foreach (LineTool line in lines.Where(lineTool => !trimOperationArgs.Data.OriginalLines.ContainsKey(lineTool)))
                {
                    trimOperationArgs.Data.OriginalLines.Add(line, unitPoint);
                }
                return true;
            }
            if (CurrentCanvas.InputModifiers == KeyModifiers.Control)
            {
                foreach (LineTool otherLine in lines)
                {
                    if (!trimOperationArgs.Data.OriginalLines.TryAdd(otherLine, unitPoint))
                    {
                        _ = trimOperationArgs.Data.OriginalLines.Remove(otherLine);
                    }
                }
                return true;
            }
            if (CurrentOperationStatus != CommandEnums.CommandStatus.TrimExtendSelectTrimToLine)
            {
                return false;
            }
            trimOperationArgs.Data.ReferenceShape = lines[0];
            List<IDrawObject> list = [];
            foreach (LineTool key in trimOperationArgs.Data.OriginalLines.Keys)
            {
                IDrawObject drawObject = key.Clone();
                drawObject.Id = key.Id;
                list.Add(drawObject);
            }
            RunTrim(trimOperationArgs);
            List<IDrawObject> drawObjects = [.. trimOperationArgs.Data.OriginalLines.Keys.Select(otherLineTool => otherLineTool.Clone())];
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(UndoRedoHelper.GetShapeChangesInUndoRedoBunch(list, drawObjects));
            CurrentCanvas.DeselectShapes();
            CurrentCanvas.SetCurrentOperationStatus(CommonEnums.EOperationStatus.TrimExtendStarted);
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
                LineParameter otherLineParameter = key.LineParam;
                UnitPoint unitPoint = new(otherLineParameter.StartPoint);
                UnitPoint endPoint = new(otherLineParameter.EndPoint);
                UnitPoint otherUnitPoint = new(lineParameter.StartPoint);
                UnitPoint thirdUnitPoint = new(lineParameter.EndPoint);
                UnitPoint intersectionPoint = LineHelper.LinesIntersectPoint(unitPoint, endPoint, otherUnitPoint, thirdUnitPoint);
                if (intersectionPoint == UnitPoint.Empty)
                {
                    UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(unitPoint, endPoint, otherUnitPoint, thirdUnitPoint, requireOnFirst: true, requireOnSecond: false);
                    if (!(apparentIntersectPoint == UnitPoint.Empty))
                    {
                        otherLineParameter.ExtendLineToPoint(apparentIntersectPoint);
                    }
                }
                else
                {
                    otherLineParameter.AdjustEndPointsToInsterSection(value, intersectionPoint);
                }
            }
        }

    }
}
