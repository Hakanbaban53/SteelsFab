using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class ModifyLeadParentCommand : BaseCommand
    {
        [CompilerGenerated]
        private ICommand icommand_0;

        [CompilerGenerated]
        private CommonEnums.ApplyOperationMode applyOperationMode_0;

        public ICommand RunningCommand
        {
            [CompilerGenerated]
            get
            {
                return icommand_0;
            }
            [CompilerGenerated]
            set
            {
                icommand_0 = value;
            }
        }

        private CommonEnums.ApplyOperationMode mApplyOperationMode
        {
            [CompilerGenerated]
            get
            {
                return applyOperationMode_0;
            }
            [CompilerGenerated]
            set
            {
                applyOperationMode_0 = value;
            }
        }

        public ModifyLeadParentCommand()
        {
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public ModifyLeadParentCommand(CommonEnums.ApplyOperationMode applyOperationMode_1)
        {
            CaptureSnapPoint = true;
            mApplyOperationMode = applyOperationMode_1;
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
                    await HandleClick(mousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    if (RunningCommand != null && RunningCommand is ModifyLeadOnCanvasCommand && RunningCommand.CurrentOperationStatus == CommandEnums.CommandStatus.ModifyLeadCommandStartEdit)
                    {
                        RunningCommand.Execute(mousePoint, CommandEnums.CommandSenderType.MouseMove);
                    }
                    break;
            }
            if (CaptureSnapPoint)
            {
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Cancel()
        {
            if (RunningCommand != null && RunningCommand is ModifyLeadOnCanvasCommand)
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

        public void SetOperationMode(CommonEnums.ApplyOperationMode applyOperationMode_1)
        {
            mApplyOperationMode = applyOperationMode_1;
        }

        public CommonEnums.ApplyOperationMode GetOperationMode()
        {
            return mApplyOperationMode;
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
                await CreateLeadEditor().ModifyLeadViaInputDialog(lead);
            }

            return true;
        }

        private ModifyLeadOnCanvasCommand CreateLeadEditor() => new(mApplyOperationMode)
        {
            CurrentCanvas = CurrentCanvas,
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1,
            CurrentOperationStatus = CommandEnums.CommandStatus.ModifyLeadCommandStartSelection
        };

        private async Task HandleClick(UnitPoint point)
        {
            if (RunningCommand is ModifyLeadOnCanvasCommand editor)
            {
                if (editor.CurrentOperationStatus == CommandEnums.CommandStatus.ModifyLeadCommandStartEdit)
                {
                    await editor.HandlePointer(point, CommandEnums.CommandSenderType.MouseDown);
                }

                RunningCommand = null;
                return;
            }
            CamCanvas canvas = (CamCanvas)CurrentCanvas;
            if (canvas.PresentPartScope != null && await ModifyLeadViaInputDialog(point))
            {
                return;
            }

            ModifyLeadOnCanvasCommand pending = CreateLeadEditor();
            await pending.HandlePointer(point, CommandEnums.CommandSenderType.MouseDown);
            if (pending.CurrentOperationStatus != CommandEnums.CommandStatus.ModifyLeadCommandStartSelection)
            {
                LeadHelper.InitializeLeadValidationParameters(canvas);
                RunningCommand = pending;
                return;
            }
            if (ShapeFinder.smethod_1(point, canvas) != null)
            {
                LeadHelper.InitializeLeadValidationParameters(canvas);
                canvas.SetDrawingShape(CommonEnums.eShape.LeadInLeadOut);
                MoveLeadCommand move = new(mApplyOperationMode) { CurrentCanvas = canvas };
                await move.MoveAt(point);
            }
        }
    }
}
