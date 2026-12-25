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

        public void ManualCuttingOrderMouseDown(UnitPoint unitPoint1)
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.MCurrentShape != CommonEnums.EShape.LeadInLeadOut)
            {
                return;
            }
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint1, bool_0: false, bool_1: true);
            if (@class == null)
            {
                return;
            }
            unitPoint1 = @class.UnitPoint_0;
            bool boolean_ = @class.Boolean_0;
            IDrawObject iDrawObject_ = @class.IDrawObject_0;
            CAMShapeTool cAMShapeTool_ = @class.CAMShapeTool_0;
            int num = wPFCamCanvas.ToolPath.FindLeadPointIndex(iDrawObject_, unitPoint1);
            if (num < 0 && @class.CAMShapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindSlicingLeadPoint(@class.CAMShapeTool_0);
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
                flag = (!Method0(@class)) ? LeadHelper.SetLeadPointManuallyAsPerSequence(iDrawObject_, cAMShapeTool_, unitPoint1, wPFCamCanvas, boolean_) : Method_1(wPFCamCanvas, @class.CAMShapeTool_0, null, unitPoint1);
            }
            else
            {
                LeadPoint leadPoint2 = wPFCamCanvas.ToolPath[num];
                flag = (!Method0(@class)) ? LeadHelper.SetLeadPointManuallyAsPerSequence(leadPoint2.RequireOriginalDrawObject(), cAMShapeTool_, unitPoint1, wPFCamCanvas, boolean_) : Method_1(wPFCamCanvas, @class.CAMShapeTool_0, leadPoint2, unitPoint1);
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
            if (!flag && !CAxisHelper.GetCAxisStatus())
            {
                CAxisHelper.ShowInvalidCAxisWarningMessage(wPFCamCanvas);
            }
            LeadHelper.ShowLeadDistortionWarning();
        }

        private static bool Method0(ShapeFinder.ShapeHit class2133_0)
        {
            return class2133_0.CAMShapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !class2133_0.Boolean_0 && !CutEdgeNotCutEdgeHelper.Smethod2(class2133_0.IDrawObject_0 as CloseShapeTool);
        }

        private static bool Method_1(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, LeadPoint? leadPoint_0, UnitPoint unitPoint_1)
        {
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            if (leadPoint_0 == null)
            {
                if (LeadHelper.IsSlicingCommoncut(wpfcamCanvas_0.ConfigurationSettings))
                {
                    NewLeadPointManuallyInput newLeadPointInput_ = new(null, camshapeTool_0, currentCamShapes, leadPointValidityInput, null, wpfcamCanvas_0.ConfigurationSettings, unitPoint_1);
                    List<CAMShapeTool> source = [.. currentCamShapes.Where(cAMShapeTool3 => cAMShapeTool3.CommoncutGroupId == camshapeTool_0.CommoncutGroupId)];
                    List<CloseShapeTool> list_ = [.. source.Select(cAMShapeTool3 => cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer())];
                    LeadPoint? leadPoint = LeadHelper.CreateCommonCutLeadPointForContours(newLeadPointInput_, list_, UnitPoint.Empty, wpfcamCanvas_0);
                    if (leadPoint != null)
                    {
                        toolPath.Add(leadPoint);
                        return true;
                    }
                    return false;
                }
                List<CAMShapeTool> ienumerable_ = [.. currentCamShapes.Where(cAMShapeTool3 => cAMShapeTool3.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && cAMShapeTool3 != camshapeTool_0 && !CutEdgeNotCutEdgeHelper.Smethod2(cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer))];
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(ienumerable_);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camshapeTool_0);
                CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                _ = LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput = new(null, shapesInCuttingOrder.First(), null, leadPointValidityInput, null, wpfcamCanvas_0.ConfigurationSettings);
                _ = new List<List<LeadPoint>>();
                _ = new Dictionary<int, int>();
                List<LeadPoint> list = [];
                int num2 = 0;
                while (true)
                {
                    if (num2 >= shapesInCuttingOrder.Count)
                    {
                        if (list != null && list.Count > 0)
                        {
                            toolPath.AddRange(list);
                            return true;
                        }
                        return false;
                    }
                    CAMShapeTool cAMShapeTool = newLeadPointInput.TargetCamShape = shapesInCuttingOrder[num2];
                    newLeadPointInput.NestedShapes = currentCamShapes;
                    CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                    newLeadPointInput.TargetShape = closedShapeOuterLayer;
                    LeadPoint? leadPoint2 = null;
                    if (num2 == 0)
                    {
                        leadPoint2 = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLeadAt(newLeadPointInput, unitPoint_1);
                        leadPoint2 ??= LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLead(newLeadPointInput);
                    }
                    else
                    {
                        leadPoint2 = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLead(newLeadPointInput);
                    }
                    if (leadPoint2 == null)
                    {
                        break;
                    }
                    leadPoint2.SetLeadObject();
                    list.Add(leadPoint2);
                    num2++;
                }
                return false;
            }
            AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = wpfcamCanvas_0;
            currentCamShapes = [.. currentCamShapes.Where(cAMShapeTool3 => cAMShapeTool3 != camshapeTool_0)];
            bool result = LeadHelper.TryMoveLeadPoint(wpfcamCanvas_0, leadPoint_0, camshapeTool_0, unitPoint_1, toolPath, num, currentCamShapes, leadPointValidityInput);
            AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = null;
            return result;
        }

    }
}
