using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Rendering;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ManualNestingCommand : BaseCommand
    {
        public EventHandler? OnManualNestingPartAdded { get; set; }

        private bool flag;

        private UnitPoint referencePoint = UnitPoint.Empty;

        private UnitPoint otherReferencePoint = UnitPoint.Empty;

        private UnitPoint secondReferencePoint = UnitPoint.Empty;

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseMove:
                    if (flag)
                    {
                        RotateTowards(mousePoint);
                    }
                    else
                    {
                        _ = CurrentCanvas.MCommandHelper.HandleMouseMoveForManualNestingExtended(ref mousePoint);
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    PlaceCurrentPart();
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
                        PlaceCurrentPart();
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

        private void PlaceCurrentPart()
        {
            if (flag)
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

            flag = !flag;
            if (flag)
            {
                currentShapeShadow.UpdateMeasurementsAndLocation();
                currentShape.UpdateMeasurementsAndLocation();
                currentShapeOffsetted.UpdateMeasurementsAndLocation();
                referencePoint = RectangleHelper.RectangleCenterPoint(currentShapeShadow.CurrentLocation);
                otherReferencePoint = RectangleHelper.RectangleCenterPoint(currentShape.CurrentLocation);
                secondReferencePoint = RectangleHelper.RectangleCenterPoint(currentShapeOffsetted.CurrentLocation);
                return;
            }
            UnitPoint offset = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset;
            CanvasCommandHelper.MoveExceptOuter(currentShape, offset);
            CanvasCommandHelper.MoveExceptOuter(currentShapeShadow, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
            currentShapeShadow.UpdateMeasurementsAndLocation();
            currentShape.UpdateMeasurementsAndLocation();
            ApplyCurrentRotation();
            currentShapeShadow.UpdateMeasurementsAndLocation();
            currentShape.UpdateMeasurementsAndLocation();
            currentShapeOffsetted.UpdateMeasurementsAndLocation();
            referencePoint = UnitPoint.Empty;
            otherReferencePoint = UnitPoint.Empty;
            secondReferencePoint = UnitPoint.Empty;
            if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry is TempCamLayerGeometry tempCamLayerGeometry)
            {
                CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.CommitOffset();
                tempCamLayerGeometry.UpdateGeometry();
            }
        }

        private void ApplyCurrentRotation()
        {
            double rotationAngle = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle;
            ManualNesting.RequireCurrentShapeShadow().RotateShape(rotationAngle, referencePoint);
            ManualNesting.RequireCurrentShape().RotateShape(rotationAngle, otherReferencePoint);
            ManualNesting.RequireCurrentShapeOffsetted().RotateShape(rotationAngle, secondReferencePoint);
        }

        private void RotateTowards(UnitPoint unitPoint)
        {
            _ = ManualNesting.CurrentShapeShadow;
            _ = ManualNesting.CurrentShape;
            _ = ManualNesting.CurrentShapeOffsetted;
            double rotationAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(referencePoint, unitPoint, 0.0));
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle = rotationAngle;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowRotationReferencePoint = referencePoint;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint = otherReferencePoint;
            CurrentCanvas.DoInvalidate();
        }
    }
}
