using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ManualToolPathCommand : BaseCommand
    {
        public ManualToolPathCommand()
        {
            CaptureSnapPoint = true;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
                {
                    ManualCuttingOrderMouseDown(mousePoint);
                    CurrentOperationStatus = CommandEnums.CommandStatus.ManualCuttingOrder;
                }
                if (CaptureSnapPoint)
                {
                    CurrentCanvas.DoInvalidate();
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public void ManualCuttingOrderMouseDown(UnitPoint unitPoint)
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.MCurrentShape != CommonEnums.EShape.LeadInLeadOut)
            {
                return;
            }
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint, includeBevels: false, cuttingShapesOnly: true);
            if (@class == null)
            {
                return;
            }
            unitPoint = @class.Point;
            bool isInnerContour = @class.IsInnerContour;
            IDrawObject hitObject = @class.HitObject;
            CAMShapeTool camShape = @class.CamShape;
            int num = wPFCamCanvas.ToolPath.FindLeadPointIndex(hitObject, unitPoint);
            if (num < 0 && @class.CamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindSlicingLeadPoint(@class.CamShape);
                if (leadPoint != null)
                {
                    num = wPFCamCanvas.ToolPath.IndexOf(leadPoint);
                }
            }
            LeadHelper.SetLeadValidationParameters();
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            bool flag;
            if (num < 0)
            {
                flag = (!IsCommonCutHit(@class)) ? LeadHelper.SetLeadPointManuallyAsPerSequence(hitObject, camShape, unitPoint, wPFCamCanvas, isInnerContour) : IsValidLeadPoint(wPFCamCanvas, @class.CamShape, null, unitPoint);
            }
            else
            {
                LeadPoint otherLeadPoint = wPFCamCanvas.ToolPath[num];
                flag = (!IsCommonCutHit(@class)) ? LeadHelper.SetLeadPointManuallyAsPerSequence(otherLeadPoint.RequireOriginalDrawObject(), camShape, unitPoint, wPFCamCanvas, isInnerContour) : IsValidLeadPoint(wPFCamCanvas, @class.CamShape, otherLeadPoint, unitPoint);
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
            if (!flag && !CAxisHelper.GetCAxisStatus())
            {
                CAxisHelper.ShowInvalidCAxisWarningMessage(wPFCamCanvas);
            }
            LeadHelper.ShowLeadDistortionWarning();
        }

        private static bool IsCommonCutHit(ShapeFinder.ShapeHit shapeHit)
        {
            return shapeHit.CamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !shapeHit.IsInnerContour && !CutEdgeNotCutEdgeHelper.HasModes(shapeHit.HitObject as CloseShapeTool);
        }

        private static bool IsValidLeadPoint(CamCanvas currentCanvas, CAMShapeTool camShape, LeadPoint? secondLeadPoint, UnitPoint unitPoint)
        {
            ToolPath toolPath = currentCanvas.ToolPath;
            List<CAMShapeTool> currentCamShapes = currentCanvas.GetCurrentCamShapes();
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            double num = currentCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            if (secondLeadPoint == null)
            {
                if (LeadHelper.IsSlicingCommoncut(currentCanvas.ConfigurationSettings))
                {
                    NewLeadPointManuallyInput newLeadPointManuallyInput = new(null, camShape, currentCamShapes, leadPointValidityInput, null, currentCanvas.ConfigurationSettings, unitPoint);
                    List<CAMShapeTool> source = [.. currentCamShapes.Where(camShapeTool => camShapeTool.CommoncutGroupId == camShape.CommoncutGroupId)];
                    List<CloseShapeTool> closeShapes = [.. source.Select(camShapeTool => camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer())];
                    LeadPoint? leadPoint = LeadHelper.CreateCommonCutLeadPointForContours(newLeadPointManuallyInput, closeShapes, UnitPoint.Empty, currentCanvas);
                    if (leadPoint != null)
                    {
                        toolPath.Add(leadPoint);
                        return true;
                    }
                    return false;
                }
                List<CAMShapeTool> camShapes = [.. currentCamShapes.Where(camShapeTool => camShapeTool.CommoncutGroupId == camShape.CommoncutGroupId && camShapeTool != camShape && !CutEdgeNotCutEdgeHelper.HasModes(camShapeTool.CAMShapeParam.ClosedShapeOuterLayer))];
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(camShapes);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camShape);
                CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                _ = LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput = new(null, shapesInCuttingOrder.First(), null, leadPointValidityInput, null, currentCanvas.ConfigurationSettings);
                _ = new List<List<LeadPoint>>();
                _ = new Dictionary<int, int>();
                List<LeadPoint> list = [];
                int orderIndex = 0;
                while (true)
                {
                    if (orderIndex >= shapesInCuttingOrder.Count)
                    {
                        if (list != null && list.Count > 0)
                        {
                            toolPath.AddRange(list);
                            return true;
                        }
                        return false;
                    }
                    CAMShapeTool cAMShapeTool = newLeadPointInput.TargetCamShape = shapesInCuttingOrder[orderIndex];
                    newLeadPointInput.NestedShapes = currentCamShapes;
                    CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                    newLeadPointInput.TargetShape = closedShapeOuterLayer;
                    LeadPoint? otherLeadPoint = null;
                    if (orderIndex == 0)
                    {
                        otherLeadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLeadAt(newLeadPointInput, unitPoint);
                        otherLeadPoint ??= LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLead(newLeadPointInput);
                    }
                    else
                    {
                        otherLeadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLead(newLeadPointInput);
                    }
                    if (otherLeadPoint == null)
                    {
                        break;
                    }
                    otherLeadPoint.SetLeadObject();
                    list.Add(otherLeadPoint);
                    orderIndex++;
                }
                return false;
            }
            AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = currentCanvas;
            currentCamShapes = [.. currentCamShapes.Where(camShapeTool => camShapeTool != camShape)];
            bool result = LeadHelper.TryMoveLeadPoint(currentCanvas, secondLeadPoint, camShape, unitPoint, toolPath, num, currentCamShapes, leadPointValidityInput);
            AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = null;
            return result;
        }

    }
}
