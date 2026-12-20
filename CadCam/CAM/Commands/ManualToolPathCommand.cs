using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class ManualToolPathCommand : BaseCommand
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
                    ManualCuttingOrder_MouseDown(mousePoint);
                    CurrentOperationStatus = CommandEnums.CommandStatus.ManualCuttingOrder;
                }
                if (CaptureSnapPoint)
                {
                    CurrentCanvas.DoInvalidate();
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public void ManualCuttingOrder_MouseDown(UnitPoint unitPoint_1)
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.MCurrentShape != CommonEnums.eShape.LeadInLeadOut)
            {
                return;
            }
            ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wPFCamCanvas, unitPoint_1, bool_0: false, bool_1: true);
            if (@class == null)
            {
                return;
            }
            unitPoint_1 = @class.UnitPoint_0;
            bool boolean_ = @class.Boolean_0;
            IDrawObject iDrawObject_ = @class.IDrawObject_0;
            CAMShapeTool cAMShapeTool_ = @class.CAMShapeTool_0;
            int num = wPFCamCanvas.ToolPath.FindLeadPointIndex(iDrawObject_, unitPoint_1);
            if (num < 0 && @class.CAMShapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                LeadPoint leadPoint = wPFCamCanvas.ToolPath.FindSlicingLeadPoint(@class.CAMShapeTool_0);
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
                flag = (!method_0(@class)) ? LeadHelper.SetLeadPointManuallyAsPerSequence(iDrawObject_, cAMShapeTool_, unitPoint_1, wPFCamCanvas, boolean_) : method_1(wPFCamCanvas, @class.CAMShapeTool_0, null, unitPoint_1);
            }
            else
            {
                LeadPoint leadPoint2 = wPFCamCanvas.ToolPath[num];
                flag = (!method_0(@class)) ? LeadHelper.SetLeadPointManuallyAsPerSequence(leadPoint2.OriginalDrawObject, cAMShapeTool_, unitPoint_1, wPFCamCanvas, boolean_) : method_1(wPFCamCanvas, @class.CAMShapeTool_0, leadPoint2, unitPoint_1);
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            wPFCamCanvas.DoInvalidate();
            if (!flag && !CAxisHelper.GetCAxisStatus())
            {
                CAxisHelper.ShowInvalidCAxisWarningMessage(wPFCamCanvas);
            }
            LeadHelper.smethod_5();
        }

        private bool method_0(ShapeFinder.Class2133 class2133_0)
        {
            if (class2133_0.CAMShapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !class2133_0.Boolean_0)
            {
                return !CutEdgeNotCutEdgeHelper.smethod_2(class2133_0.IDrawObject_0 as CloseShapeTool);
            }
            return false;
        }

        private bool method_1(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, LeadPoint leadPoint_0, UnitPoint unitPoint_1)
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
                    List<CAMShapeTool> source = currentCamShapes.Where((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.CommoncutGroupId == camshapeTool_0.CommoncutGroupId).ToList();
                    List<CloseShapeTool> list_ = source.Select((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer).ToList();
                    LeadPoint leadPoint = LeadHelper.smethod_35(newLeadPointInput_, list_, UnitPoint.Empty, wpfcamCanvas_0);
                    if (leadPoint != null)
                    {
                        toolPath.Add(leadPoint);
                        return true;
                    }
                    return false;
                }
                List<CAMShapeTool> ienumerable_ = currentCamShapes.Where((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && cAMShapeTool3 != camshapeTool_0 && !CutEdgeNotCutEdgeHelper.smethod_2(cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer)).ToList();
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(ienumerable_);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camshapeTool_0);
                commonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput = new(null, shapesInCuttingOrder.First(), null, leadPointValidityInput, null, wpfcamCanvas_0.ConfigurationSettings);
                new List<List<LeadPoint>>();
                new Dictionary<int, int>();
                List<LeadPoint> list = new();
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
                    CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                    newLeadPointInput.TargetShape = closedShapeOuterLayer;
                    LeadPoint leadPoint2 = null;
                    if (num2 == 0)
                    {
                        leadPoint2 = LeadPointFactory.smethod_27(newLeadPointInput, unitPoint_1);
                        if (leadPoint2 == null)
                        {
                            leadPoint2 = LeadPointFactory.smethod_25(newLeadPointInput);
                        }
                    }
                    else
                    {
                        leadPoint2 = LeadPointFactory.smethod_25(newLeadPointInput);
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
            currentCamShapes = currentCamShapes.Where((CAMShapeTool cAMShapeTool3) => cAMShapeTool3 != camshapeTool_0).ToList();
            bool result = LeadHelper.smethod_7(wpfcamCanvas_0, leadPoint_0, camshapeTool_0, unitPoint_1, toolPath, num, currentCamShapes, leadPointValidityInput);
            AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = null;
            return result;
        }

    }
}
