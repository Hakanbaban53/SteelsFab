using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class CopyAsArrayCadCommand : BaseCommand
    {
        private class Class1959
        {
            [CompilerGenerated]
            private int int_0;

            [LocCategory("")]
            [LocalizedDisplayName("ENTER_QUNATITY")]
            public int Int32_0
            {
                [CompilerGenerated]
                get
                {
                    return int_0;
                }
                [CompilerGenerated]
                set
                {
                    int_0 = value;
                }
            }

            public Class1959()
            {
                Int32_0 = 0;
            }
        }

        private class Class1960
        {
            private double double_0;

            private double double_1;

            [LocalizedDisplayName("Distance_Between")]
            [LocalizedDescription("Distance_Between")]
            [LocCategory("")]
            public double Double_0
            {
                get
                {
                    return double_0;
                }
                set
                {
                    double_0 = value.RoundToThreePrecision();
                }
            }

            [LocalizedDescription("Angle")]
            [LocalizedDisplayName("Angle")]
            [LocCategory("")]
            public double Angle
            {
                get
                {
                    return double_1;
                }
                set
                {
                    double_1 = value.RoundToThreePrecision();
                }
            }
        }

        private int int_0 = 1;

        private UnitPoint unitPoint_1;

        private List<List<IDrawObject>> list_0 = new();

        private UnitPoint unitPoint_2;

        private LineTool lineTool_1;

        public override void Execute()
        {
            if (CanExecute())
            {
                if (CurrentCanvas is CadCanvas && !smethod_0(ref int_0))
                {
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return;
                }
                method_0();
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
                        method_1();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        method_2();
                        break;
                    case CommandEnums.CommandSenderType.MouseDownRight:
                        method_4(mousePoint);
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
                        method_1();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        method_2();
                        break;
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Cancel()
        {
            CurrentCanvas.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsCopyAsArrayObject).ToList().ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
            CurrentCanvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsCopyAsArrayObject).ToList().ForEach((IDrawObject idrawObject_0) =>
            {
                CurrentCanvas.DataModel.DeleteObject(idrawObject_0);
            });
            CurrentCanvas.DataModel.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.IsCopyAsArrayOriginal = false;
            });
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas != null && CurrentCanvas is CadCanvas)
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

        private void method_0()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInit;
            for (int i = 0; i < int_0; i++)
            {
                List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.BackgroundLayer, list);
                list_0.Add(list);
            }
        }

        private void method_1()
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
                List<IDrawObject> list = CurrentCanvas.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsCopyAsArrayObject).ToList();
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

        private void method_2()
        {
            if (CurrentOperationStatus == CommandEnums.CommandStatus.CopyAsArrayCadInited && CurrentCanvas.DataModel.SelectedObjects.Count() != 0)
            {
                if (CurrentCanvas.CanDrawStraight)
                {
                    MousePoint = CanvasCommandHelper.GetAngleSnapPoints(lineTool_1.LineParam.StartPoint, MousePoint);
                }
                UnitPoint unitPoint_ = MousePoint - unitPoint_2;
                method_3(list_0, unitPoint_, bool_3: true);
                lineTool_1.LineParam.EndPoint = MousePoint;
                unitPoint_2 = MousePoint;
                CurrentCanvas.DoInvalidate();
            }
        }

        private static bool smethod_0(ref int int_1)
        {
            Class1959 @class = new();
            @class.Int32_0 = int_1;
            Class1959 gparam_ = @class;
            Class1959 dialogInputV = DialogHelper.GetDialogInputV2(gparam_);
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

        private void method_3(List<List<IDrawObject>> list_1, UnitPoint unitPoint_3, bool bool_3)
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

        private void method_4(UnitPoint unitPoint_3)
        {
            MousePoint = unitPoint_3;
            Class1960 @class = new();
            @class.Double_0 = 0.0;
            @class.Angle = 0.0;
            Class1960 gparam_ = @class;
            Class1960 dialogInputV = DialogHelper.GetDialogInputV2(gparam_);
            if (dialogInputV != null)
            {
                UnitPoint unitPoint = MousePoint = new UnitPoint(0.0, 0.0);
                CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_1);
                List<IDrawObject> list = CurrentCanvas.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsCopyAsArrayObject).ToList();
                list.ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
                list_0.Clear();
                method_0();
                CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInit;
                method_1();
                CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInited;
                double angle = dialogInputV.Angle;
                double double_ = dialogInputV.Double_0;
                double double_2 = ConversionHelper.DegressToRadians(angle);
                UnitPoint mousePoint = HitUtil.LineEndpointFloating(unitPoint, double_2, double_, bool_0: false);
                unitPoint_2 = MousePoint;
                MousePoint = mousePoint;
                method_2();
                method_1();
            }
        }

    }
}
