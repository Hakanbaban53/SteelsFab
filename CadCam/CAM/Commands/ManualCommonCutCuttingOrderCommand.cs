using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ManualCommonCutCuttingOrderCommand : BaseCommand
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

        public void ManualCommonCutCuttingOrder(UnitPoint unitPoint1)
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.CurrentShape != CommonEnums.EShape.LeadInLeadOut)
            {
                wPFCamCanvas.CurrentShape = CommonEnums.EShape.LeadInLeadOut;
            }
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindOutlineHit(unitPoint1, wPFCamCanvas, (camshapeTool_0, idrawObject_0) => camshapeTool_0.CAMShapeParam.CommonCutObjects != null && camshapeTool_0.CAMShapeParam.CommonCutObjects.Count != 0);
            if (@class != null)
            {
                IDrawObject iDrawObject_ = @class.IDrawObject_0;
                CAMShapeTool cAMShapeTool_ = @class.CAMShapeTool_0;
                wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                LeadHelper.SetManualCommonCutCuttingOrder(cAMShapeTool_, unitPoint1, wPFCamCanvas);
                wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
        }

    }
}
