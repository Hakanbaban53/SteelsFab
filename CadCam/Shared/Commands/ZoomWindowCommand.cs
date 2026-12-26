using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Diagnostics;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class ZoomWindowCommand : BaseCommand
    {
        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        StartZoomWindow();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        UpdateZoomWindow();
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        FinishZoomWindow();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseUp)
                {
                    FinishZoomWindow();
                }
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Cancel()
        {
            CurrentCanvas.SelectionRectangle = null;
            CurrentCanvas.SetCommand(new SelectCommand());
        }

        private void StartZoomWindow()
        {
            if (CurrentCanvas.DirectXCanvas is not { } canvas || canvas.GetZoomValue() >= CanvasViewport.MaxScale)
            {
                return;
            }

            CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
        }

        private void UpdateZoomWindow()
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 && CurrentCanvas.SelectionRectangle != null)
            {
                CurrentCanvas.SelectionRectangle.SetMousePoint(new UnitPoint(MousePoint));
            }
        }

        private void FinishZoomWindow()
        {
            if (CurrentCanvas.SelectionRectangle != null)
            {
                ZoomToRect(CurrentCanvas.SelectionRectangle.ScreenRect());
            }
        }

        private void ZoomToRect(RectangleF rectangleF)
        {
            (CurrentCanvas.DirectXCanvas ?? throw new UnreachableException("DirectXCanvas has no value.")).FitToWindow(rectangleF);
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            CurrentCanvas.SelectionRectangle = null;
            CurrentCanvas.DirectXCanvas.DoInvalidate();
        }

        public void ZoomParticularBoundingArea(RectangleF rectangleF0)
        {
            ZoomToRect(rectangleF0);
        }
    }
}
