using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>A shape or command the switches do not handle is ignored, not an error.</summary>
    public class ShapeSwitchDefaultTests
    {
        [Fact]
        public void JoinSkipsShapesItCannotJoin()
        {
            LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(0.0, 0.0), new UnitPoint(10.0, 0.0)));
            IDrawObject circle = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, new CircleParameter(new UnitPoint(20.0, 0.0), 5.0));

            Assert.Equal([line], ShapeJoiner.FilterJoinableShapes([line, circle]));
        }

        [Fact]
        public void CommandsAndShapesWithoutAnInputControlGetNone()
        {
            Assert.Null(DrawingInputControlHelper.GetOtherInputControl(CommonEnums.ECommandType.Delete));
            Assert.Null(DrawingInputControlHelper.GetDrawingInputControl(CommonEnums.EShape.PolyLine, CommonEnums.ECommandType.Draw, default));
            Assert.Null(DrawingInputControlHelper.GetDrawingInputControl(CommonEnums.EShape.Line, CommonEnums.ECommandType.Delete, default));
        }
    }
}
