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
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class RotateCommand(bool isRotateWithMouse) : BaseCommand
    {
        private class RotationState
        {
            public required string CamShapeId { get; set; }

            public double Angle { get; set; }

            public required Dictionary<int, LeadPoint> LeadsByIndex { get; set; }
        }

        public bool IsRotateWithMouse { get; set; } = isRotateWithMouse;
        private UnitPoint guideStart;

        private double totalAngle;

        private UnitPoint pivot;

        private UnitPoint referencePoint = UnitPoint.Null;

        private bool isPreviewStarted;

        private List<RotationState>? rotationStates;

        private List<CAMShapeTool>? previewShapes;

        public override void Execute()
        {
            if (CanExecute())
            {
                Rotate();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseMove)
                {
                    Rotate();
                }
                else
                {
                    DeleteGuideLine();
                    ApplyMouseRotation();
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
                ApplyMouseRotation();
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

        private void Rotate()
        {
            if (CurrentCanvas is not CamCanvas)
            {
                return;
            }
            if (IsRotateWithMouse)
            {
                if (!isPreviewStarted)
                {
                    List<CAMShapeTool> selected = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
                    if (selected != null && selected.Count > 0)
                    {
                        SaveLeadStates(CurrentCanvas as CamCanvas, selected);
                    }
                    CreateRotationGuide(IsRotateWithMouse);
                    isPreviewStarted = true;
                    ShowPreviewShapes();
                }
                TrackMouseAngle();
            }
            else
            {
                RotateByConfiguredAngle();
                CurrentCanvas.DoInvalidate();
            }
            CurrentOperationStatus = CommandEnums.CommandStatus.RotateCamShape;
        }

        private void ShowPreviewShapes()
        {
            List<CAMShapeTool> selected = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            List<IDrawObject> clones = [.. selected.Select(camShape => camShape.Clone())];
            previewShapes = [.. clones.Cast<CAMShapeTool>()];
            UnitPoint center = UnitPoint.Empty;
            if (referencePoint.IsNull)
            {
                List<UnitPoint> centers = [selected.ElementAt(0).CenterOfGravityPoint];
                for (int i = 1; i < selected.Count; i++)
                {
                    centers.Add(selected.ElementAt(i).CenterOfGravityPoint);
                }
                center = (ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(centers)) is PolyLineTool polyLineTool) ? polyLineTool.Center : selected.ElementAt(0).CenterOfGravityPoint;
                referencePoint = center;
            }
            else
            {
                center = referencePoint;
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, clones);
        }

        private void TrackMouseAngle()
        {
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                return;
            }
            List<CAMShapeTool> shapes = previewShapes ?? throw new UnreachableException("list_1 has no value.");
            UnitPoint center;
            if (referencePoint.IsNull)
            {
                List<UnitPoint> centers = [shapes.ElementAt(0).CenterOfGravityPoint];
                for (int i = 1; i < shapes.Count; i++)
                {
                    centers.Add(shapes.ElementAt(i).CenterOfGravityPoint);
                }
                center = referencePoint = (ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(centers)) is PolyLineTool polyLineTool) ? polyLineTool.Center : shapes.ElementAt(0).CenterOfGravityPoint;
            }
            else
            {
                center = referencePoint;
            }
            double angle = LineHelper.LineAngle(center, MousePoint);
            CurrentCanvas.Other1 = angle;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle = angle;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowRotationReferencePoint = center;
            CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint = center;
            pivot = center;
            totalAngle += angle;
            if (IsRotateWithMouse)
            {
                UpdateGuideLine(bool3: false, MousePoint);
            }
            CurrentCanvas.DoInvalidate();
        }

        private void ApplyMouseRotation()
        {
            if (!IsRotateWithMouse)
            {
                return;
            }
            CamCanvas? camCanvas = CurrentCanvas as CamCanvas;
            List<CAMShapeTool> selected = [.. (camCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            totalAngle = camCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle;
            UnitPoint rotationReferencePoint = camCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint;
            RotationHelper.RotateParts(CurrentCanvas as CamCanvas, selected, totalAngle, rotationReferencePoint, bool0: false, bool1: false, bool2: false);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            DimensionUpdateHelper.RotationAngle = 0.0;
            DimensionUpdateHelper.ReferencePoint = pivot;
            List<CompositeDimensionTool> compositeDimensions = [];
            for (int i = 0; i < selected.Count; i++)
            {
                CAMShapeTool camShape = selected[i];
                RotationState? state = null;
                if (!rotationStates.IsNullOrEmpty())
                {
                    state = rotationStates.FirstOrDefault(candidate => candidate.CamShapeId == camShape.UniqueID);
                }
                if (state != null && !state.LeadsByIndex.IsNullOrEmpty())
                {
                    ToolPath toolPath = camCanvas.ToolPath;
                    CurrentCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        foreach (KeyValuePair<int, LeadPoint> item in state.LeadsByIndex)
                        {
                            toolPath[item.Key] = item.Value;
                        }
                    });
                }
                if (!RestoreRotatedLeads(camCanvas, camShape))
                {
                    continue;
                }
                List<CompositeDimensionTool> dimensions = DimensionHelper.FindAssociatedDimensions(camShape, compositeDimensions);
                if (dimensions.IsNullOrEmpty())
                {
                    dimensions = DimensionHelper.FindAssociatedDimensions(camCanvas, camShape);
                    if (!dimensions.IsNullOrEmpty())
                    {
                        for (int j = 0; j < dimensions.Count; j++)
                        {
                            CompositeDimensionTool dimension = dimensions[j];
                            camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimension.Id, totalAngle, pivot));
                            compositeDimensions.Add(dimension);
                        }
                    }
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(camShape.UniqueID, totalAngle, pivot, false, false));
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private bool RestoreRotatedLeads(CamCanvas camCanvas, CAMShapeTool? camShape)
        {
            if (camShape == null)
            {
                return false;
            }
            RotationState? state = null;
            if (rotationStates != null)
            {
                state = rotationStates.FirstOrDefault(candidate => candidate.CamShapeId == camShape.UniqueID);
            }
            if (state == null)
            {
                return true;
            }
            double savedAngle = state.Angle;
            double rotationAngle = camShape.RotationAngle;
            double delta = rotationAngle - savedAngle;
            if (camCanvas.ToolPath.RotateLeadPoints(camCanvas, camShape, delta, pivot, true, true))
            {
                return true;
            }
            camCanvas.ToolPath.DeleteAllLeadsOfCamShape(camShape);
            return true;
        }

        private void RotateByConfiguredAngle()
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
            List<CAMShapeTool> selected = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            RotationHelper.RotateParts(CurrentCanvas as CamCanvas, selected, rotation.Degree, bool0: true);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private void SaveLeadStates(CamCanvas? camCanvas, List<CAMShapeTool> camShapes)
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
                List<LeadPoint> leads = [.. toolPath.Where(func)];
                if (leads == null || leads.Count == 0)
                {
                    break;
                }
                Dictionary<int, LeadPoint> leadsByIndex = [];
                foreach (LeadPoint lead in leads)
                {
                    int index = toolPath.IndexOf(lead);
                    leadsByIndex.Add(index, (LeadPoint)lead.Clone());
                }
                RotationState state = new()
                {
                    CamShapeId = camShape.UniqueID,
                    Angle = camShape.RotationAngle,
                    LeadsByIndex = leadsByIndex
                };
                RotationState item = state;
                rotationStates.Add(item);
            }
        }

        private void CreateRotationGuide(bool isRotateWithMouse)
        {
            if (isRotateWithMouse)
            {
                List<CAMShapeTool> selected = [.. CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
                if (selected != null && selected.Count != 0)
                {
                    guideStart = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(selected));
                    CreateGuideLine(guideStart, MousePoint);
                }
            }
        }

    }
}
