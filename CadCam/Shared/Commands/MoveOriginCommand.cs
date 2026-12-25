using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class MoveOriginCommand : BaseCommand
    {
        private List<CloseShapeTool>? list_0;

        [field: CompilerGenerated]
        private OriginDetails? OriginDetails
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public MoveOriginCommand()
        {
            Method3();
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
            Method3();
        }

        public List<CloseShapeTool>? GetSheetCloseShapes()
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
            OriginDetails ??= new OriginDetails(CurrentCanvas.OriginPoint);
            while (await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.MoveOrigin, OriginDetails).ConfigureAwait(true))
            {
                if (OriginDetails.PickOriginPoint)
                {
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                    list_0 = Method_1();
                    ShowCommandStatus();
                    return;
                }
                if (Method2())
                {
                    CurrentCanvas.UpdateOriginPoint(OriginDetails.NewOriginPoint);
                    CurrentCanvas.DoInvalidate();
                    break;
                }
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_ORIGIN_POINT"),
                    CommonFunction.GetUIMessage("ORIGIN_POINT"), MessageBoxIcon.Warning).ConfigureAwait(true);
            }
            Method3();
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private List<CloseShapeTool>? Method_1()
        {
            List<UsedPortionTool> list = [.. CurrentCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
            return RemnantHelper.Smethod37(CurrentCanvas.CanvasRect, list);
        }

        private bool Method2()
        {
            RectangleF canvasRect = CurrentCanvas.CanvasRect;
            UnitPoint newOriginPoint = (OriginDetails ?? throw new UnreachableException("OriginDetails has no value.")).NewOriginPoint;
            return !(newOriginPoint.X < canvasRect.Left) && newOriginPoint.X <= canvasRect.Right && !(newOriginPoint.Y < canvasRect.Top) && newOriginPoint.Y <= canvasRect.Bottom;
        }

        private void Method3()
        {
            OriginDetails = null;
            list_0 = null;
            CurrentCanvas?.ClearSuggestedSnapPoint();
        }
    }
}
