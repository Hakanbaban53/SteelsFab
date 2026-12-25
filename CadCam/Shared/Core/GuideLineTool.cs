
using SteelsFab.CadCam.Shared.Rendering;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class GuideLineTool : LineTool
    {
        public GuideLineTool()
        {
        }

        private GuideLineTool(LineParameter lineParameter_0)
        {
            ShapeParam = new LineParameter(lineParameter_0);
        }

        public static GuideLineTool GetGuideLine(LineParameter lineParameter)
        {
            GuideLineTool guideLineTool = new(lineParameter);
            System.ArgumentNullException.ThrowIfNull(lineParameter);
            lineParameter.CloneExtraPropertiesTo(guideLineTool.LineParam);
            return guideLineTool;
        }

        public override void DrawDx(CanvasRenderTarget target, ICanvas canvas)
        {
            if (!ShapeParam.HasEmptyPoint)
            {
                System.ArgumentNullException.ThrowIfNull(target);
                DrawShapeDx(target, canvas, target.DisplayBrush.GuideLineBrush, null, target.StrokeWidth);
            }
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            Display.DrawLine(target, lineBrush, strokeStyle, strokeWidth, LineParam.StartPoint, LineParam.EndPoint);
        }

        public override bool IsGuideObject()
        {
            return true;
        }
    }
}
