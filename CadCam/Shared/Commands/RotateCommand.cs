using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class RotateCommand(bool bool4) : BaseCommand
    {
        private class RotationState
        {
            [field: CompilerGenerated]
            public required string String_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Double_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public required Dictionary<int, LeadPoint> Dictionary_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        public bool IsRotateWithMouse { get; set; } = bool4;
        private UnitPoint unitPoint_1;
        private EventHandler? eventHandler_0;

        private double double_1;

        private UnitPoint unitPoint_2;

        private UnitPoint unitPoint_3 = UnitPoint.Null;

        private bool bool_3;

        private List<RotationState>? list_0;

        private List<CAMShapeTool>? list_1;

        public event EventHandler OnManualNestingPartRotated
        {
            add
            {
                EventHandler? eventHandler = eventHandler_0;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = eventHandler_0;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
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
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseMove)
                {
                    Method0();
                }
                else
                {
                    DeleteGuideLine();
                    Method11();
                    CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
                    CurrentCanvas.SetCommand(new NoneCommand());
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Cancel()
        {
            if (CurrentCanvas is not null and CamCanvas)
            {
                Method11();
            }
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return false;
            }
            return true;
        }

        private void Method0()
        {
            if (CurrentCanvas is not CamCanvas)
            {
                return;
            }
            if (IsRotateWithMouse)
            {
                if (!bool_3)
                {
                    List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
                    if (list != null && list.Count > 0)
                    {
                        Method15(CurrentCanvas as CamCanvas, list);
                    }
                    Method16(IsRotateWithMouse);
                    bool_3 = true;
                    Method_1();
                }
                Method9();
            }
            else
            {
                Method14();
                CurrentCanvas.DoInvalidate();
            }
            CurrentOperationStatus = CommandEnums.CommandStatus.RotateCamShape;
        }

        private void Method_1()
        {
            List<CAMShapeTool> source = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            List<IDrawObject> list = [.. source.Select(camshapeTool_0 => camshapeTool_0.Clone())];
            list_1 = [.. list.Cast<CAMShapeTool>()];
            UnitPoint empty = UnitPoint.Empty;
            if (unitPoint_3.IsNull)
            {
                List<UnitPoint> list2 = [source.ElementAt(0).CenterOfGravityPoint];
                for (int num = 1; num < source.Count; num++)
                {
                    list2.Add(source.ElementAt(num).CenterOfGravityPoint);
                }
                empty = (ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(list2)) is PolyLineTool polyLineTool) ? polyLineTool.Center : source.ElementAt(0).CenterOfGravityPoint;
                unitPoint_3 = empty;
            }
            else
            {
                empty = unitPoint_3;
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, list);
        }

        private void Method9()
        {
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                return;
            }
            List<CAMShapeTool> source = list_1 ?? throw new UnreachableException("list_1 has no value.");
            UnitPoint empty;
            if (unitPoint_3.IsNull)
            {
                List<UnitPoint> list = [source.ElementAt(0).CenterOfGravityPoint];
                for (int i = 1; i < source.Count; i++)
                {
                    list.Add(source.ElementAt(i).CenterOfGravityPoint);
                }
                empty = unitPoint_3 = (ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(list)) is PolyLineTool polyLineTool) ? polyLineTool.Center : source.ElementAt(0).CenterOfGravityPoint;
            }
            else
            {
                empty = unitPoint_3;
            }
            double angle = LineHelper.LineAngle(empty, MousePoint);
            CurrentCanvas.Other1 = angle;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle = angle;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowRotationReferencePoint = empty;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint = empty;
            unitPoint_2 = empty;
            double_1 += angle;
            if (IsRotateWithMouse)
            {
                UpdateGuideLine(bool3: false, MousePoint);
            }
            CurrentCanvas.DoInvalidate();
        }

        private void Method11()
        {
            if (!IsRotateWithMouse)
            {
                return;
            }
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            List<CAMShapeTool> list = [.. (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            double_1 = wPFCamCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle;
            UnitPoint rotationReferencePoint = wPFCamCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint;
            RotationHelper.RotateParts(CurrentCanvas as CamCanvas, list, double_1, rotationReferencePoint, bool0: false, bool1: false, bool2: false);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            DimensionUpdateHelper.RotationAngle = 0.0;
            DimensionUpdateHelper.ReferencePoint = unitPoint_2;
            List<CompositeDimensionTool> list2 = [];
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool camshapeTool_0 = list[i];
                RotationState? class2090_0 = null;
                if (!list_0.IsNullOrEmpty())
                {
                    class2090_0 = list_0.FirstOrDefault(@class => @class.String_0 == camshapeTool_0.UniqueID);
                }
                if (class2090_0 != null && !class2090_0.Dictionary_0.IsNullOrEmpty())
                {
                    ToolPath toolPath_0 = wPFCamCanvas.ToolPath;
                    CurrentCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        foreach (KeyValuePair<int, LeadPoint> item in class2090_0.Dictionary_0)
                        {
                            toolPath_0[item.Key] = item.Value;
                        }
                    });
                }
                if (!Method13(wPFCamCanvas, camshapeTool_0))
                {
                    continue;
                }
                List<CompositeDimensionTool> ienumerable_ = DimensionHelper.FindAssociatedDimensions(camshapeTool_0, list2);
                if (ienumerable_.IsNullOrEmpty())
                {
                    ienumerable_ = DimensionHelper.FindAssociatedDimensions(wPFCamCanvas, camshapeTool_0);
                    if (!ienumerable_.IsNullOrEmpty())
                    {
                        for (int num = 0; num < ienumerable_.Count; num++)
                        {
                            CompositeDimensionTool dimensionToolV = ienumerable_[num];
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV.Id, double_1, unitPoint_2));
                            list2.Add(dimensionToolV);
                        }
                    }
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(camshapeTool_0.UniqueID, double_1, unitPoint_2, false, false));
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool Method13(CamCanvas wpfcamCanvas_0, CAMShapeTool? camshapeTool_0)
        {
            if (camshapeTool_0 == null)
            {
                return false;
            }
            RotationState? @class = null;
            if (list_0 != null)
            {
                @class = list_0.FirstOrDefault(class2090_0 => class2090_0.String_0 == camshapeTool_0.UniqueID);
            }
            if (@class == null)
            {
                return true;
            }
            double num = @class.Double_0;
            double rotationAngle = camshapeTool_0.RotationAngle;
            double num2 = rotationAngle - num;
            if (wpfcamCanvas_0.ToolPath.RotateLeadPoints(wpfcamCanvas_0, camshapeTool_0, num2, unitPoint_2, true, true))
            {
                return true;
            }
            wpfcamCanvas_0.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_0);
            return true;
        }

        private void Method14()
        {
            if (ManualNesting.CurrentShape == null && CurrentCanvas.DataModel.SelectedCount == 0)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(CommonEnums.ECommandType.Select);
                return;
            }
            Rotation rotation = new()
            {
                Degree = CurrentCanvas.ConfigurationSettings.RotationAngle
            };
            List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            RotationHelper.RotateParts(CurrentCanvas as CamCanvas, list, rotation.Degree, bool0: true);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private void Method15(CamCanvas? wpfcamCanvas_0, List<CAMShapeTool> list_2)
        {
            list_0 = [];
            if (wpfcamCanvas_0 == null || list_2 == null)
            {
                return;
            }
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            if (toolPath == null || toolPath.Count < 2)
            {
                return;
            }
            using List<CAMShapeTool>.Enumerator enumerator = list_2.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<LeadPoint, bool>? func = null;
                CAMShapeTool camshapeTool_0 = enumerator.Current;
                func = leadPoint_0 => leadPoint_0.CamShape == camshapeTool_0;
                List<LeadPoint> list = [.. toolPath.Where(func)];
                if (list == null || list.Count == 0)
                {
                    break;
                }
                Dictionary<int, LeadPoint> dictionary = [];
                foreach (LeadPoint item2 in list)
                {
                    int key = toolPath.IndexOf(item2);
                    dictionary.Add(key, (LeadPoint)item2.Clone());
                }
                RotationState @class = new()
                {
                    String_0 = camshapeTool_0.UniqueID,
                    Double_0 = camshapeTool_0.RotationAngle,
                    Dictionary_0 = dictionary
                };
                RotationState item = @class;
                list_0.Add(item);
            }
        }

        private void Method16(bool bool_4)
        {
            if (bool_4)
            {
                List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
                if (list != null && list.Count != 0)
                {
                    unitPoint_1 = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(list));
                    CreateGuideLine(unitPoint_1, MousePoint);
                }
            }
        }

    }
}
