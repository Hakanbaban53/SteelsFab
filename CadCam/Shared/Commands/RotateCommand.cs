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
            public required string String_0 { get; set; }

            public double Double_0 { get; set; }

            public required Dictionary<int, LeadPoint> Dictionary_0 { get; set; }
        }

        public bool IsRotateWithMouse { get; set; } = bool4;
        private UnitPoint unitPoint;
        private EventHandler? eventHandler_0;

        private double double_1;

        private UnitPoint unitPoint_2;

        private UnitPoint unitPoint_3 = UnitPoint.Null;

        private bool bool_3;

        private List<RotationState>? rotationStates;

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
            List<IDrawObject> list = [.. source.Select(camShape => camShape.Clone())];
            list_1 = [.. list.Cast<CAMShapeTool>()];
            UnitPoint empty = UnitPoint.Empty;
            if (unitPoint_3.IsNull)
            {
                List<UnitPoint> unitPoints = [source.ElementAt(0).CenterOfGravityPoint];
                for (int num = 1; num < source.Count; num++)
                {
                    unitPoints.Add(source.ElementAt(num).CenterOfGravityPoint);
                }
                empty = (ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(unitPoints)) is PolyLineTool polyLineTool) ? polyLineTool.Center : source.ElementAt(0).CenterOfGravityPoint;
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
            List<CompositeDimensionTool> compositeDimensions = [];
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool camShape = list[i];
                RotationState? class2090_0 = null;
                if (!rotationStates.IsNullOrEmpty())
                {
                    class2090_0 = rotationStates.FirstOrDefault(@class => @class.String_0 == camShape.UniqueID);
                }
                if (class2090_0 != null && !class2090_0.Dictionary_0.IsNullOrEmpty())
                {
                    ToolPath toolPath = wPFCamCanvas.ToolPath;
                    CurrentCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        foreach (KeyValuePair<int, LeadPoint> item in class2090_0.Dictionary_0)
                        {
                            toolPath[item.Key] = item.Value;
                        }
                    });
                }
                if (!Method13(wPFCamCanvas, camShape))
                {
                    continue;
                }
                List<CompositeDimensionTool> ienumerable_ = DimensionHelper.FindAssociatedDimensions(camShape, compositeDimensions);
                if (ienumerable_.IsNullOrEmpty())
                {
                    ienumerable_ = DimensionHelper.FindAssociatedDimensions(wPFCamCanvas, camShape);
                    if (!ienumerable_.IsNullOrEmpty())
                    {
                        for (int num = 0; num < ienumerable_.Count; num++)
                        {
                            CompositeDimensionTool dimensionToolV = ienumerable_[num];
                            wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV.Id, double_1, unitPoint_2));
                            compositeDimensions.Add(dimensionToolV);
                        }
                    }
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(camShape.UniqueID, double_1, unitPoint_2, false, false));
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool Method13(CamCanvas camCanvas, CAMShapeTool? camShape)
        {
            if (camShape == null)
            {
                return false;
            }
            RotationState? @class = null;
            if (rotationStates != null)
            {
                @class = rotationStates.FirstOrDefault(class2090_0 => class2090_0.String_0 == camShape.UniqueID);
            }
            if (@class == null)
            {
                return true;
            }
            double num = @class.Double_0;
            double rotationAngle = camShape.RotationAngle;
            double num2 = rotationAngle - num;
            if (camCanvas.ToolPath.RotateLeadPoints(camCanvas, camShape, num2, unitPoint_2, true, true))
            {
                return true;
            }
            camCanvas.ToolPath.DeleteAllLeadsOfCamShape(camShape);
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

        private void Method15(CamCanvas? camCanvas, List<CAMShapeTool> camShapes)
        {
            rotationStates = [];
            if (camCanvas == null || camShapes == null)
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            if (toolPath == null || toolPath.Count < 2)
            {
                return;
            }
            using List<CAMShapeTool>.Enumerator enumerator = camShapes.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<LeadPoint, bool>? func = null;
                CAMShapeTool camShape = enumerator.Current;
                func = leadPoint => leadPoint.CamShape == camShape;
                List<LeadPoint> list = [.. toolPath.Where(func)];
                if (list == null || list.Count == 0)
                {
                    break;
                }
                Dictionary<int, LeadPoint> dictionary = [];
                foreach (LeadPoint otherLeadPoint in list)
                {
                    int key = toolPath.IndexOf(otherLeadPoint);
                    dictionary.Add(key, (LeadPoint)otherLeadPoint.Clone());
                }
                RotationState @class = new()
                {
                    String_0 = camShape.UniqueID,
                    Double_0 = camShape.RotationAngle,
                    Dictionary_0 = dictionary
                };
                RotationState item = @class;
                rotationStates.Add(item);
            }
        }

        private void Method16(bool isRotateWithMouse)
        {
            if (isRotateWithMouse)
            {
                List<CAMShapeTool> list = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
                if (list != null && list.Count != 0)
                {
                    unitPoint = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(list));
                    CreateGuideLine(unitPoint, MousePoint);
                }
            }
        }

    }
}
