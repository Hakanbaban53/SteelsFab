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
        private List<CloseShapeTool> list_0;

        [CompilerGenerated]
        private OriginDetails originDetails_0;

        private OriginDetails _OriginDetails
        {
            [CompilerGenerated]
            get
            {
                return originDetails_0;
            }
            [CompilerGenerated]
            set
            {
                originDetails_0 = value;
            }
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
                await EditOrigin();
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
                    await EditOrigin();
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
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private async Task EditOrigin()
        {
            if (_OriginDetails == null)
            {
                _OriginDetails = new OriginDetails(CurrentCanvas.OriginPoint);
            }
            while (await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.MoveOrigin, _OriginDetails))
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
                    CommonFunction.GetUIMessage("ORIGIN_POINT"), MessageBoxIcon.Warning);
            }
            method_3();
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private List<CloseShapeTool> method_1()
        {
            List<UsedPortionTool> list = CurrentCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>().ToList();
            return RemnantHelper.smethod_37(CurrentCanvas.CanvasRect, list);
        }

        private bool method_2()
        {
            RectangleF canvasRect = CurrentCanvas.CanvasRect;
            UnitPoint newOriginPoint = _OriginDetails.NewOriginPoint;
            if (!(newOriginPoint.X < canvasRect.Left) && newOriginPoint.X <= canvasRect.Right)
            {
                if (!(newOriginPoint.Y < canvasRect.Top) && newOriginPoint.Y <= canvasRect.Bottom)
                {
                    return true;
                }
                return false;
            }
            return false;
        }

        private void method_3()
        {
            _OriginDetails = null;
            list_0 = null;
            if (CurrentCanvas != null)
            {
                CurrentCanvas.ClearSuggestedSnapPoint();
            }
        }
    }
}
