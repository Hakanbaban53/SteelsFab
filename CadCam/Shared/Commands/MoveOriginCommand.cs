using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class MoveOriginCommand : BaseCommand
    {
        private List<CloseShapeTool>? list_0;

        [field: CompilerGenerated]
        private OriginDetails? _OriginDetails
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public MoveOriginCommand()
        {
            method_3();
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute()
        {
            if (CanExecute())
            {
                ShowCommandStatus();
                await EditOrigin().ConfigureAwait(false);
            }
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                if (commandSenderType == CommandEnums.CommandSenderType.MouseDown && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
                {
                    _OriginDetails.PickOriginPoint = false;
                    _OriginDetails.NewOriginPoint = mousePoint;
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    ShowCommandStatus();
                    await EditOrigin().ConfigureAwait(false);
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
            method_3();
        }

        public List<CloseShapeTool> GetSheetCloseShapes()
        {
            return list_0;
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_VARIABLES");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private async Task EditOrigin()
        {
            _OriginDetails ??= new OriginDetails(CurrentCanvas.OriginPoint);
            while (await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.MoveOrigin, _OriginDetails).ConfigureAwait(false))
            {
                if (_OriginDetails.PickOriginPoint)
                {
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                    list_0 = method_1();
                    ShowCommandStatus();
                    return;
                }
                if (method_2())
                {
                    CurrentCanvas.UpdateOriginPoint(_OriginDetails.NewOriginPoint);
                    CurrentCanvas.DoInvalidate();
                    break;
                }
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_ORIGIN_POINT"),
                    CommonFunction.GetUIMessage("ORIGIN_POINT"), MessageBoxIcon.Warning).ConfigureAwait(false);
            }
            method_3();
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private List<CloseShapeTool> method_1()
        {
            List<UsedPortionTool> list = [.. CurrentCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
            return RemnantHelper.Smethod37(CurrentCanvas.CanvasRect, list);
        }

        private bool method_2()
        {
            RectangleF canvasRect = CurrentCanvas.CanvasRect;
            UnitPoint newOriginPoint = _OriginDetails.NewOriginPoint;
            return !(newOriginPoint.X < canvasRect.Left) && newOriginPoint.X <= canvasRect.Right && !(newOriginPoint.Y < canvasRect.Top) && newOriginPoint.Y <= canvasRect.Bottom;
        }

        private void method_3()
        {
            _OriginDetails = null;
            list_0 = null;
            CurrentCanvas?.ClearSuggestedSnapPoint();
        }
    }
}
