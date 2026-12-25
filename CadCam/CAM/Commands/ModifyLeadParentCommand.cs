using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ModifyLeadParentCommand : BaseCommand
    {
        private ModifyLeadOnCanvasCommand? runningEditor;
        private bool handlingClick;

        internal CommonEnums.ApplyOperationMode OperationMode { get; set; }

        public ModifyLeadParentCommand()
        {
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public ModifyLeadParentCommand(CommonEnums.ApplyOperationMode applyOperationMode1)
        {
            CaptureSnapPoint = true;
            OperationMode = applyOperationMode1;
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute() || CurrentCanvas is not CamCanvas canvas || handlingClick)
            {
                return;
            }
            ShowCommandStatus();
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    handlingClick = true;
                    try
                    {
                        await HandleClick(canvas, mousePoint).ConfigureAwait(true);
                    }
                    finally
                    {
                        handlingClick = false;
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    if (runningEditor is { CurrentOperationStatus: CommandEnums.CommandStatus.ModifyLeadCommandStartEdit } editor)
                    {
                        editor.Execute(mousePoint, CommandEnums.CommandSenderType.MouseMove);
                    }
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseUp:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
            if (CaptureSnapPoint)
            {
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Cancel()
        {
            runningEditor?.Cancel();
            runningEditor = null;
        }

        public override void ShowCommandStatus()
        {
            string key = CurrentCanvas is CamCanvas { PresentPartScope: not null }
                ? "EDIT_LEAD_TOUCH"
                : "SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD";
            CurrentCanvas.SetStatusBarMessage(string.Empty, CurrentCanvas.GetStatusBarMessage(key));
        }

        internal async Task<bool> ModifyLeadViaInputDialog(UnitPoint point)
        {
            if (CurrentCanvas is not CamCanvas canvas || LeadSelectionHelper.GetLeadPointBasedOnPiercingHole(canvas, point) == null)
            {
                return false;
            }

            Cancel();
            if (LeadSelectionHelper.GetLeadPointBasedOnPiercingHole(canvas, point) is { } lead)
            {
                await CreateLeadEditor().ModifyLeadViaInputDialog(lead).ConfigureAwait(true);
            }

            return true;
        }

        private ModifyLeadOnCanvasCommand CreateLeadEditor()
        {
            return new(OperationMode)
            {
                CurrentCanvas = CurrentCanvas,
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1,
                CurrentOperationStatus = CommandEnums.CommandStatus.ModifyLeadCommandStartSelection
            };
        }

        private async Task HandleClick(CamCanvas canvas, UnitPoint point)
        {
            if (runningEditor is { } editor)
            {
                if (editor.CurrentOperationStatus == CommandEnums.CommandStatus.ModifyLeadCommandStartEdit)
                {
                    await editor.HandlePointer(point, CommandEnums.CommandSenderType.MouseDown).ConfigureAwait(true);
                }
                runningEditor = null;
                return;
            }
            if (canvas.PresentPartScope != null && await ModifyLeadViaInputDialog(point).ConfigureAwait(true))
            {
                return;
            }

            ModifyLeadOnCanvasCommand pending = CreateLeadEditor();
            await pending.HandlePointer(point, CommandEnums.CommandSenderType.MouseDown).ConfigureAwait(true);
            if (pending.CurrentOperationStatus != CommandEnums.CommandStatus.ModifyLeadCommandStartSelection)
            {
                LeadHelper.InitializeLeadValidationParameters(canvas);
                runningEditor = pending;
                return;
            }
            if (ShapeFinder.FindOutlineHit(point, canvas) != null)
            {
                LeadHelper.InitializeLeadValidationParameters(canvas);
                canvas.SetDrawingShape(CommonEnums.EShape.LeadInLeadOut);
                MoveLeadCommand move = new(OperationMode) { CurrentCanvas = canvas };
                await move.MoveAt(point).ConfigureAwait(true);
            }
        }
    }
}
