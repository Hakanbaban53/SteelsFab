
using SteelsCAM.CadCam.Shared.Rendering;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class MultipleParentErrorTool : ContourErrorTool
    {
        public MultipleParentErrorParameter MultipleParentErrorParameter => (MultipleParentErrorParameter)ShapeParam;

        private MultipleParentErrorTool(MultipleParentErrorParameter multipleParentErrorParameter_0)
            : base(ErrorToolType.MultipleParent, multipleParentErrorParameter_0)
        {
        }

        public static MultipleParentErrorTool GetErrorTool(MultipleParentErrorParameter multipleParentErrorParameter0)
        {
            return new MultipleParentErrorTool(multipleParentErrorParameter0);
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            if (MultipleParentErrorParameter == null || MultipleParentErrorParameter.ErrorDrawingObjects.IsNullOrEmpty())
            {
                return;
            }
            foreach (IDrawObject errorDrawingObject in MultipleParentErrorParameter.ErrorDrawingObjects)
            {
                errorDrawingObject.DrawShapeDx(target, canvas, DisplayBrushes.ErrorBrush, strokeStyle, strokeWidth);
            }
        }

        protected override IDrawObject CloneMembers()
        {
            return new MultipleParentErrorTool((MultipleParentErrorParameter)MultipleParentErrorParameter.CloneParameter());
        }
    }
}
