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
                        Method0();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        Method_1();
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        Method2();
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
                    Method2();
                }
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Cancel()
        {
            CurrentCanvas.SelectionRectangle = null;
            CurrentCanvas.SetCommand(new SelectCommand());
        }

        private void Method0()
        {
            if (CurrentCanvas.DirectXCanvas is not { } canvas || canvas.GetZoomValue() >= CanvasViewport.MaxScale)
            {
                return;
            }

            CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
        }

        private void Method_1()
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 && CurrentCanvas.SelectionRectangle != null)
            {
                CurrentCanvas.SelectionRectangle.SetMousePoint(new UnitPoint(MousePoint));
            }
        }

        private void Method2()
        {
            if (CurrentCanvas.SelectionRectangle != null)
            {
                Method3(CurrentCanvas.SelectionRectangle.ScreenRect());
            }
        }

        private void Method3(RectangleF rectangleF_0)
        {
            (CurrentCanvas.DirectXCanvas ?? throw new UnreachableException("DirectXCanvas has no value.")).FitToWindow(rectangleF_0);
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            CurrentCanvas.SelectionRectangle = null;
            CurrentCanvas.DirectXCanvas.DoInvalidate();
        }

        public void ZoomParticularBoundingArea(RectangleF rectangleF0)
        {
            Method3(rectangleF0);
        }
    }
}
