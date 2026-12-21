using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class ModifyLeadParentCommand : BaseCommand
    {
        [field: CompilerGenerated]
        public ICommand RunningCommand
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private CommonEnums.ApplyOperationMode MApplyOperationMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public ModifyLeadParentCommand()
        {
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public ModifyLeadParentCommand(CommonEnums.ApplyOperationMode applyOperationMode1)
        {
            CaptureSnapPoint = true;
            MApplyOperationMode = applyOperationMode1;
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            ShowCommandStatus();
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    await HandleClick(mousePoint).ConfigureAwait(false);
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    if (RunningCommand != null && RunningCommand is ModifyLeadOnCanvasCommand && RunningCommand.CurrentOperationStatus == CommandEnums.CommandStatus.ModifyLeadCommandStartEdit)
                    {
                        RunningCommand.Execute(mousePoint, CommandEnums.CommandSenderType.MouseMove);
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
            if (RunningCommand is not null and ModifyLeadOnCanvasCommand)
            {
                RunningCommand.Cancel();
            }
        }

        public override void ShowCommandStatus()
        {
            string key = CurrentCanvas is CamCanvas { PresentPartScope: not null }
                ? "EDIT_LEAD_TOUCH"
                : "SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD";
            CurrentCanvas.SetStatusBarMessage(string.Empty, CurrentCanvas.GetStatusBarMessage(key));
        }

        public void SetOperationMode(CommonEnums.ApplyOperationMode applyOperationMode1)
        {
            MApplyOperationMode = applyOperationMode1;
        }

        public CommonEnums.ApplyOperationMode GetOperationMode()
        {
            return MApplyOperationMode;
        }

        internal async Task<bool> ModifyLeadViaInputDialog(UnitPoint point)
        {
            CamCanvas canvas = (CamCanvas)CurrentCanvas;
            if (LeadSelectionHelper.GetLeadPointBasedOnPiercingHole(canvas, point) == null)
            {
                return false;
            }

            Cancel();
            RunningCommand = null;
            if (LeadSelectionHelper.GetLeadPointBasedOnPiercingHole(canvas, point) is { } lead)
            {
                await CreateLeadEditor().ModifyLeadViaInputDialog(lead).ConfigureAwait(false);
            }

            return true;
        }

        private ModifyLeadOnCanvasCommand CreateLeadEditor()
        {
            return new(MApplyOperationMode)
            {
                CurrentCanvas = CurrentCanvas,
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1,
                CurrentOperationStatus = CommandEnums.CommandStatus.ModifyLeadCommandStartSelection
            };
        }

        private async Task HandleClick(UnitPoint point)
        {
            if (RunningCommand is ModifyLeadOnCanvasCommand editor)
            {
                if (editor.CurrentOperationStatus == CommandEnums.CommandStatus.ModifyLeadCommandStartEdit)
                {
                    await editor.HandlePointer(point, CommandEnums.CommandSenderType.MouseDown).ConfigureAwait(false);
                }

                RunningCommand = null;
                return;
            }
            CamCanvas canvas = (CamCanvas)CurrentCanvas;
            if (canvas.PresentPartScope != null && await ModifyLeadViaInputDialog(point).ConfigureAwait(false))
            {
                return;
            }

            ModifyLeadOnCanvasCommand pending = CreateLeadEditor();
            await pending.HandlePointer(point, CommandEnums.CommandSenderType.MouseDown).ConfigureAwait(false);
            if (pending.CurrentOperationStatus != CommandEnums.CommandStatus.ModifyLeadCommandStartSelection)
            {
                LeadHelper.InitializeLeadValidationParameters(canvas);
                RunningCommand = pending;
                return;
            }
            if (ShapeFinder.Smethod1(point, canvas) != null)
            {
                LeadHelper.InitializeLeadValidationParameters(canvas);
                canvas.SetDrawingShape(CommonEnums.eShape.LeadInLeadOut);
                MoveLeadCommand move = new(MApplyOperationMode) { CurrentCanvas = canvas };
                await move.MoveAt(point).ConfigureAwait(false);
            }
        }
    }
}
