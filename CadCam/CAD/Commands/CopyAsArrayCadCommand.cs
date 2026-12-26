using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class CopyAsArrayCadCommand : BaseCommand
    {
        private class CopyAsArrayQuantityInput
        {
            [LocCategory("")]
            [LocalizedDisplayName("ENTER_QUNATITY")]
            public int Quantity { get; set; }

            public CopyAsArrayQuantityInput()
            {
                Quantity = 0;
            }
        }

        private class CopyAsArraySpacingInput
        {
            private double distance;

            private double angle;

            [LocalizedDisplayName("Distance_Between")]
            [LocalizedDescription("Distance_Between")]
            [LocCategory("")]
            public double Distance
            {
                get => distance; set => distance = value.RoundToThreePrecision();
            }

            [LocalizedDescription("Angle")]
            [LocalizedDisplayName("Angle")]
            [LocCategory("")]
            public double Angle
            {
                get => angle; set => angle = value.RoundToThreePrecision();
            }
        }

        private int quantity = 1;

        private UnitPoint startPoint;

        private readonly List<List<IDrawObject>> copyGroups = [];

        private UnitPoint lastPoint;

        private LineTool? line;

        public override void Execute()
        {
            if (CanExecute())
            {
                if (CurrentCanvas is CadCanvas && !TryAskQuantity(ref quantity))
                {
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return;
                }
                CreateCopies();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        HandleClick();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        PreviewAtMouse();
                        break;
                    case CommandEnums.CommandSenderType.MouseDownRight:
                        PlaceBySpacing(mousePoint);
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseUp:
                    default:
                        break;
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        HandleClick();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        PreviewAtMouse();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseUp:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Cancel()
        {
            CurrentCanvas.DataModel.BackgroundLayer.Objects.Where(drawObject => drawObject.IsCopyAsArrayObject).ToList().ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
            CurrentCanvas.DataModel.DrawingObjects.Where(drawObject => drawObject.IsCopyAsArrayObject).ToList().ForEach(CurrentCanvas.DataModel.DeleteObject);
            CurrentCanvas.DataModel.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.IsCopyAsArrayOriginal = false;
            });
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas is not null and CadCanvas)
            {
                if (CurrentCanvas.DataModel.SelectedCount == 0)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return false;
                }
                return true;
            }
            return false;
        }

        public CopyAsArrayCadCommand()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInit;
        }

        private void CreateCopies()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInit;
            for (int i = 0; i < quantity; i++)
            {
                List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects.Select(drawObject => drawObject.Clone())];
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.BackgroundLayer, list);
                copyGroups.Add(list);
            }
        }

        private void HandleClick()
        {
            if (CurrentOperationStatus == CommandEnums.CommandStatus.CopyAsArrayCadInit)
            {
                startPoint = MousePoint;
                lastPoint = MousePoint;
                line = LineTool.GetLine(new LineParameter(startPoint, MousePoint));
                line.Id = CommonConstants.ReferenceLineId;
                line.IsSelected = false;
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, line);
                CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInited;
            }
            else
            {
                if (CurrentOperationStatus != CommandEnums.CommandStatus.CopyAsArrayCadInited)
                {
                    return;
                }
                CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(line);
                List<IDrawObject> copies = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.Where(drawObject => drawObject.IsCopyAsArrayObject)];
                copies.ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
                CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                foreach (IDrawObject copy in copies)
                {
                    copy.IsCopyAsArrayObject = false;
                    copy.IsCopyAsArrayOriginal = false;
                    copy.IsSelected = false;
                    CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, copy);
                }
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                CurrentOperationStatus = CommandEnums.CommandStatus.None;
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.DoInvalidate();
            }
        }

        private void PreviewAtMouse()
        {
            if (CurrentOperationStatus == CommandEnums.CommandStatus.CopyAsArrayCadInited && CurrentCanvas.DataModel.SelectedObjects.Any())
            {
                if (CurrentCanvas.CanDrawStraight)
                {
                    MousePoint = CanvasCommandHelper.GetAngleSnapPoints((line ?? throw new UnreachableException("The command has no reference line.")).LineParam.StartPoint, MousePoint);
                }
                UnitPoint step = MousePoint - lastPoint;
                MoveCopyGroups(copyGroups, step, isCopyAsArrayObject: true);
                (line ?? throw new UnreachableException("The command has no reference line.")).LineParam.EndPoint = MousePoint;
                lastPoint = MousePoint;
                CurrentCanvas.DoInvalidate();
            }
        }

        private static bool TryAskQuantity(ref int quantity)
        {
            CopyAsArrayQuantityInput input = new()
            {
                Quantity = quantity
            };
            CopyAsArrayQuantityInput request = input;
            CopyAsArrayQuantityInput? result = DialogHelper.GetDialogInputV2(request);
            if (result != null)
            {
                if (result.Quantity <= 0)
                {
                    return false;
                }
                quantity = result.Quantity;
                return true;
            }
            return false;
        }

        private static void MoveCopyGroups(List<List<IDrawObject>> groups, UnitPoint step, bool isCopyAsArrayObject)
        {
            for (int i = 1; i <= groups.Count; i++)
            {
                UnitPoint offset = step * i;
                foreach (IDrawObject item in groups[i - 1])
                {
                    item.Move(offset);
                    item.IsCopyAsArrayObject = isCopyAsArrayObject;
                }
            }
        }

        private void PlaceBySpacing(UnitPoint mousePoint)
        {
            MousePoint = mousePoint;
            CopyAsArraySpacingInput input = new()
            {
                Distance = 0.0,
                Angle = 0.0
            };
            CopyAsArraySpacingInput request = input;
            CopyAsArraySpacingInput? result = DialogHelper.GetDialogInputV2(request);
            if (result != null)
            {
                UnitPoint origin = MousePoint = new UnitPoint(0.0, 0.0);
                CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(line);
                List<IDrawObject> previews = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.Where(drawObject => drawObject.IsCopyAsArrayObject)];
                previews.ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
                copyGroups.Clear();
                CreateCopies();
                CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInit;
                HandleClick();
                CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInited;
                double degrees = result.Angle;
                double spacing = result.Distance;
                double radians = ConversionHelper.DegressToRadians(degrees);
                UnitPoint target = HitUtil.LineEndpointFloating(origin, radians, spacing, roundToWhole: false);
                lastPoint = MousePoint;
                MousePoint = target;
                PreviewAtMouse();
                HandleClick();
            }
        }

    }
}
