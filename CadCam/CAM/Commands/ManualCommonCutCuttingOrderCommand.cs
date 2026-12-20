using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class ManualCommonCutCuttingOrderCommand : BaseCommand
    {
        public override void Execute()
        {
            if (CanExecute() && CurrentCanvas.DataModel.SelectedCount == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                ManualCommonCutCuttingOrder(mousePoint);
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        public void ManualCommonCutCuttingOrder(UnitPoint unitPoint_1)
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.CurrentShape != CommonEnums.eShape.LeadInLeadOut)
            {
                wPFCamCanvas.CurrentShape = CommonEnums.eShape.LeadInLeadOut;
            }
            ShapeFinder.Class2133 @class = ShapeFinder.smethod_1(unitPoint_1, wPFCamCanvas, (CAMShapeTool camshapeTool_0, IDrawObject idrawObject_0) => (camshapeTool_0.CAMShapeParam.CommonCutObjects != null && camshapeTool_0.CAMShapeParam.CommonCutObjects.Count != 0) ? true : false);
            if (@class != null)
            {
                IDrawObject iDrawObject_ = @class.IDrawObject_0;
                CAMShapeTool cAMShapeTool_ = @class.CAMShapeTool_0;
                wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                LeadHelper.SetManualCommonCutCuttingOrder(cAMShapeTool_, unitPoint_1, wPFCamCanvas);
                wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
        }

    }
}
