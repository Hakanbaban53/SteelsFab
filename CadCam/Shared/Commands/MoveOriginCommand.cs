using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class MoveOriginCommand : BaseCommand
    {
        private List<CloseShapeTool>? closeShapes;

        private OriginDetails? OriginDetails { get; set; }

        public MoveOriginCommand()
        {
            ResetOriginSelection();
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute()
        {
            if (CanExecute())
            {
                ShowCommandStatus();
                await EditOrigin().ConfigureAwait(true);
            }
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                if (commandSenderType == CommandEnums.CommandSenderType.MouseDown && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
                {
                    (OriginDetails ?? throw new UnreachableException("OriginDetails has no value.")).PickOriginPoint = false;
                    OriginDetails.NewOriginPoint = mousePoint;
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    ShowCommandStatus();
                    await EditOrigin().ConfigureAwait(true);
                }
                ShowCommandStatus();
                CurrentCanvas.DoInvalidate();
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        public override void Cancel()
        {
            ResetOriginSelection();
        }

        public List<CloseShapeTool>? GetSheetCloseShapes()
        {
            return closeShapes;
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "INPUT_VARIABLES"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_REFERENCE_POINT"));
        }

        private async Task EditOrigin()
        {
            OriginDetails ??= new OriginDetails(CurrentCanvas.OriginPoint);
            while (await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.MoveOrigin, OriginDetails).ConfigureAwait(true))
            {
                if (OriginDetails.PickOriginPoint)
                {
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                    closeShapes = GetFreeStockContours();
                    ShowCommandStatus();
                    return;
                }
                if (IsNewOriginInsideCanvas())
                {
                    CurrentCanvas.UpdateOriginPoint(OriginDetails.NewOriginPoint);
                    CurrentCanvas.DoInvalidate();
                    break;
                }
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_ORIGIN_POINT"),
                    CommonFunction.GetUIMessage("ORIGIN_POINT"), MessageBoxIcon.Warning).ConfigureAwait(true);
            }
            ResetOriginSelection();
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private List<CloseShapeTool>? GetFreeStockContours()
        {
            List<UsedPortionTool> list = [.. CurrentCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
            return RemnantHelper.GetFreeStockContours(CurrentCanvas.CanvasRect, list);
        }

        private bool IsNewOriginInsideCanvas()
        {
            RectangleF canvasRect = CurrentCanvas.CanvasRect;
            UnitPoint newOriginPoint = (OriginDetails ?? throw new UnreachableException("OriginDetails has no value.")).NewOriginPoint;
            return !(newOriginPoint.X < canvasRect.Left) && newOriginPoint.X <= canvasRect.Right && !(newOriginPoint.Y < canvasRect.Top) && newOriginPoint.Y <= canvasRect.Bottom;
        }

        private void ResetOriginSelection()
        {
            OriginDetails = null;
            closeShapes = null;
            CurrentCanvas?.ClearSuggestedSnapPoint();
        }
    }
}
