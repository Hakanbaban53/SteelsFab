using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class CopyAsArrayCadCommand : BaseCommand
    {
        private class CopyAsArrayQuantityInput
        {
            [field: CompilerGenerated]
            [LocCategory("")]
            [LocalizedDisplayName("ENTER_QUNATITY")]
            public int Int32_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public CopyAsArrayQuantityInput()
            {
                Int32_0 = 0;
            }
        }

        private class CopyAsArraySpacingInput
        {
            private double double_0;

            private double double_1;

            [LocalizedDisplayName("Distance_Between")]
            [LocalizedDescription("Distance_Between")]
            [LocCategory("")]
            public double Double_0
            {
                get => double_0; set => double_0 = value.RoundToThreePrecision();
            }

            [LocalizedDescription("Angle")]
            [LocalizedDisplayName("Angle")]
            [LocCategory("")]
            public double Angle
            {
                get => double_1; set => double_1 = value.RoundToThreePrecision();
            }
        }

        private int int_0 = 1;

        private UnitPoint unitPoint_1;

        private readonly List<List<IDrawObject>> list_0 = [];

        private UnitPoint unitPoint_2;

        private LineTool? lineTool_1;

        public override void Execute()
        {
            if (CanExecute())
            {
                if (CurrentCanvas is CadCanvas && !Smethod0(ref int_0))
                {
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return;
                }
                Method0();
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
                        Method_1();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        Method2();
                        break;
                    case CommandEnums.CommandSenderType.MouseDownRight:
                        Method4(mousePoint);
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
                        Method_1();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        Method2();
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
            CurrentCanvas.DataModel.BackgroundLayer.Objects.Where(idrawObject_0 => idrawObject_0.IsCopyAsArrayObject).ToList().ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
            CurrentCanvas.DataModel.DrawingObjects.Where(idrawObject_0 => idrawObject_0.IsCopyAsArrayObject).ToList().ForEach(CurrentCanvas.DataModel.DeleteObject);
            CurrentCanvas.DataModel.DrawingObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.IsCopyAsArrayOriginal = false;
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

        private void Method0()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInit;
            for (int i = 0; i < int_0; i++)
            {
                List<IDrawObject> list = [.. CurrentCanvas.DataModel.SelectedObjects.Select(idrawObject_0 => idrawObject_0.Clone())];
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.BackgroundLayer, list);
                list_0.Add(list);
            }
        }

        private void Method_1()
        {
            if (CurrentOperationStatus == CommandEnums.CommandStatus.CopyAsArrayCadInit)
            {
                unitPoint_1 = MousePoint;
                unitPoint_2 = MousePoint;
                lineTool_1 = LineTool.GetLine(new LineParameter(unitPoint_1, MousePoint));
                lineTool_1.Id = CommonConstants.ReferenceLineId;
                lineTool_1.IsSelected = false;
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, lineTool_1);
                CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInited;
            }
            else
            {
                if (CurrentOperationStatus != CommandEnums.CommandStatus.CopyAsArrayCadInited)
                {
                    return;
                }
                CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_1);
                List<IDrawObject> list = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.Where(idrawObject_0 => idrawObject_0.IsCopyAsArrayObject)];
                list.ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
                CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                foreach (IDrawObject item in list)
                {
                    item.IsCopyAsArrayObject = false;
                    item.IsCopyAsArrayOriginal = false;
                    item.IsSelected = false;
                    CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, item);
                }
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                CurrentOperationStatus = CommandEnums.CommandStatus.None;
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.DoInvalidate();
            }
        }

        private void Method2()
        {
            if (CurrentOperationStatus == CommandEnums.CommandStatus.CopyAsArrayCadInited && CurrentCanvas.DataModel.SelectedObjects.Any())
            {
                if (CurrentCanvas.CanDrawStraight)
                {
                    MousePoint = CanvasCommandHelper.GetAngleSnapPoints((lineTool_1 ?? throw new UnreachableException("lineTool_1 has no value.")).LineParam.StartPoint, MousePoint);
                }
                UnitPoint unitPoint_ = MousePoint - unitPoint_2;
                Method3(list_0, unitPoint_, bool_3: true);
                (lineTool_1 ?? throw new UnreachableException("lineTool_1 has no value.")).LineParam.EndPoint = MousePoint;
                unitPoint_2 = MousePoint;
                CurrentCanvas.DoInvalidate();
            }
        }

        private static bool Smethod0(ref int int_1)
        {
            CopyAsArrayQuantityInput @class = new()
            {
                Int32_0 = int_1
            };
            CopyAsArrayQuantityInput gparam_ = @class;
            CopyAsArrayQuantityInput? dialogInputV = DialogHelper.GetDialogInputV2(gparam_);
            if (dialogInputV != null)
            {
                if (dialogInputV.Int32_0 <= 0)
                {
                    return false;
                }
                int_1 = dialogInputV.Int32_0;
                return true;
            }
            return false;
        }

        private static void Method3(List<List<IDrawObject>> list_1, UnitPoint unitPoint_3, bool bool_3)
        {
            for (int i = 1; i <= list_1.Count; i++)
            {
                UnitPoint offSet = unitPoint_3 * i;
                foreach (IDrawObject item in list_1[i - 1])
                {
                    item.Move(offSet);
                    item.IsCopyAsArrayObject = bool_3;
                }
            }
        }

        private void Method4(UnitPoint unitPoint_3)
        {
            MousePoint = unitPoint_3;
            CopyAsArraySpacingInput @class = new()
            {
                Double_0 = 0.0,
                Angle = 0.0
            };
            CopyAsArraySpacingInput gparam_ = @class;
            CopyAsArraySpacingInput? dialogInputV = DialogHelper.GetDialogInputV2(gparam_);
            if (dialogInputV != null)
            {
                UnitPoint unitPoint = MousePoint = new UnitPoint(0.0, 0.0);
                CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_1);
                List<IDrawObject> list = [.. CurrentCanvas.DataModel.BackgroundLayer.Objects.Where(idrawObject_0 => idrawObject_0.IsCopyAsArrayObject)];
                list.ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
                list_0.Clear();
                Method0();
                CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInit;
                Method_1();
                CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInited;
                double angle = dialogInputV.Angle;
                double double_ = dialogInputV.Double_0;
                double double_2 = ConversionHelper.DegressToRadians(angle);
                UnitPoint mousePoint = HitUtil.LineEndpointFloating(unitPoint, double_2, double_, bool0: false);
                unitPoint_2 = MousePoint;
                MousePoint = mousePoint;
                Method2();
                Method_1();
            }
        }

    }
}
