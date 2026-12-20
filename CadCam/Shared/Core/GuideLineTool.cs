using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam
{
    public class GuideLineTool : LineTool
    {
        public GuideLineTool()
        {
        }

        private GuideLineTool(LineParameter lineParameter_0)
        {
            ShapeParam = new LineParameter(lineParameter_0);
        }

        public static GuideLineTool GetGuideLine(LineParameter lineParameter_0)
        {
            GuideLineTool guideLineTool = new(lineParameter_0);
            lineParameter_0.CloneExtraPropertiesTo(guideLineTool.LineParam);
            return guideLineTool;
        }

        public override void DrawDx(CanvasRenderTarget target, ICanvas canvas)
        {
            if (!ShapeParam.HasEmptyPoint)
            {
                DrawShapeDx(target, canvas, target.DisplayBrush.GuideLineBrush, null, target.StrokeWidth);
            }
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            Display.Instance.DrawLine(target, lineBrush, strokeStyle, strokeWidth, LineParam.StartPoint, LineParam.EndPoint);
        }

        public override bool IsGuideObject()
        {
            return true;
        }
    }
}
