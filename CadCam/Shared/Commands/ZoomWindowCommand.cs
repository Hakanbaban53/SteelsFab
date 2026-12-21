using System.Collections.Generic;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command
{
    public class ZoomWindowCommand : BaseCommand
    {
        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        method_0();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        method_1();
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        method_2();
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
                    method_2();
                }
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Cancel()
        {
            CurrentCanvas.SelectionRectangle = null;
            CurrentCanvas.SetCommand(new SelectCommand());
        }

        private void method_0()
        {
            if (CurrentCanvas.DirectXCanvas is not { } canvas || canvas.GetZoomValue() >= CanvasViewport.MaxScale)
            {
                return;
            }

            CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
        }

        private void method_1()
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 && CurrentCanvas.SelectionRectangle != null)
            {
                CurrentCanvas.SelectionRectangle.SetMousePoint(new UnitPoint(MousePoint));
            }
        }

        private void method_2()
        {
            if (CurrentCanvas.SelectionRectangle != null)
            {
                method_3(CurrentCanvas.SelectionRectangle.ScreenRect());
            }
        }

        private void method_3(RectangleF rectangleF_0)
        {
            CurrentCanvas.DirectXCanvas.FitToWindow(rectangleF_0);
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            CurrentCanvas.SelectionRectangle = null;
            CurrentCanvas.DirectXCanvas.DoInvalidate();
        }

        public void ZoomParticularBoundingArea(RectangleF rectangleF0)
        {
            method_3(rectangleF0);
        }
    }
}
