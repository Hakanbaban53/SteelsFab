using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Rendering;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class ManualNestingCommand : BaseCommand
    {
        public EventHandler? OnManualNestingPartAdded { get; set; }

        private bool bool_3;

        private UnitPoint unitPoint_1 = UnitPoint.Empty;

        private UnitPoint unitPoint_2 = UnitPoint.Empty;

        private UnitPoint unitPoint_3 = UnitPoint.Empty;

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseMove:
                    if (bool_3)
                    {
                        Method2(mousePoint);
                    }
                    else
                    {
                        _ = CurrentCanvas.MCommandHelper.HandleMouseMoveForManualNestingExtended(ref mousePoint);
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    Method0();
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseDown:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
            CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseMove:
                        _ = CurrentCanvas.MCommandHelper.HandleMouseMoveForManualNestingExtended(ref mousePoint);
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        Method0();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseDown:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        private void Method0()
        {
            if (bool_3)
            {
                ToggleShapeRotation();
            }
            if (CurrentCanvas.MCommandHelper.HandleMouseUpForManualNestingExtended() && OnManualNestingPartAdded != null)
            {
                OnManualNestingPartAdded(null, EventArgs.Empty);
            }
        }

        public void ToggleShapeRotation()
        {
            CAMShapeTool? currentShape = ManualNesting.CurrentShape;
            CAMShapeTool? currentShapeShadow = ManualNesting.CurrentShapeShadow;
            CloseShapeTool? currentShapeOffsetted = ManualNesting.CurrentShapeOffsetted;
            if (currentShape == null || currentShapeShadow == null || currentShapeOffsetted == null)
            {
                return;
            }

            bool_3 = !bool_3;
            if (bool_3)
            {
                currentShapeShadow.UpdateMeasurementsAndLocation();
                currentShape.UpdateMeasurementsAndLocation();
                currentShapeOffsetted.UpdateMeasurementsAndLocation();
                unitPoint_1 = RectangleHelper.RectangleCenterPoint(currentShapeShadow.CurrentLocation);
                unitPoint_2 = RectangleHelper.RectangleCenterPoint(currentShape.CurrentLocation);
                unitPoint_3 = RectangleHelper.RectangleCenterPoint(currentShapeOffsetted.CurrentLocation);
                return;
            }
            UnitPoint offset = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset;
            CanvasCommandHelper.MoveExceptOuter(currentShape, offset);
            CanvasCommandHelper.MoveExceptOuter(currentShapeShadow, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
            currentShapeShadow.UpdateMeasurementsAndLocation();
            currentShape.UpdateMeasurementsAndLocation();
            Method_1();
            currentShapeShadow.UpdateMeasurementsAndLocation();
            currentShape.UpdateMeasurementsAndLocation();
            currentShapeOffsetted.UpdateMeasurementsAndLocation();
            unitPoint_1 = UnitPoint.Empty;
            unitPoint_2 = UnitPoint.Empty;
            unitPoint_3 = UnitPoint.Empty;
            if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry is TempCamLayerGeometry tempCamLayerGeometry)
            {
                CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Method_1();
                tempCamLayerGeometry.UpdateGeometry();
            }
        }

        private void Method_1()
        {
            double rotationAngle = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle;
            ManualNesting.RequireCurrentShapeShadow().RotateShape(rotationAngle, unitPoint_1);
            ManualNesting.RequireCurrentShape().RotateShape(rotationAngle, unitPoint_2);
            ManualNesting.RequireCurrentShapeOffsetted().RotateShape(rotationAngle, unitPoint_3);
        }

        private void Method2(UnitPoint unitPoint_4)
        {
            _ = ManualNesting.CurrentShapeShadow;
            _ = ManualNesting.CurrentShape;
            _ = ManualNesting.CurrentShapeOffsetted;
            double rotationAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint_1, unitPoint_4, 0.0));
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle = rotationAngle;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowRotationReferencePoint = unitPoint_1;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint = unitPoint_2;
            CurrentCanvas.DoInvalidate();
        }
    }
}
