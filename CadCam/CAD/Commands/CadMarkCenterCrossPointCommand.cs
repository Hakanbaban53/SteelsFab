using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    // Marks each circle with two crossing lines through its centre.
    internal class CadMarkCenterCrossPointCommand(MarkingCommandArgs markingCommandArgs0) : CadMarkShapeCommand(markingCommandArgs0)
    {
        protected override List<IDrawObject> CreateMarks(IReadOnlyList<CircleTool> circles)
        {
            List<IDrawObject> marks = [];
            foreach (CircleTool circle in circles)
            {
                UnitPoint center = circle.CircleParam.CenterPoint;
                double radius = circle.CircleParam.Radius;
                marks.Add(Mark(new UnitPoint(center.XWhole - radius, center.YWhole), new UnitPoint(center.XWhole + radius, center.YWhole)));
                marks.Add(Mark(new UnitPoint(center.XWhole, center.YWhole - radius), new UnitPoint(center.XWhole, center.YWhole + radius)));
            }
            return marks;
        }

        private static IDrawObject Mark(UnitPoint start, UnitPoint end)
        {
            IDrawObject line = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(start, end));
            line.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
            line.IsMarkingCommandApplied = true;
            return line;
        }

        protected override List<IDrawObject> TakeMarks(IReadOnlyList<CircleTool> circles, List<IDrawObject> drawn)
        {
            List<LineTool> lines = [.. drawn.Where(shape => shape.ObjectType == CommonEnums.EShape.Line).Cast<LineTool>()];
            List<IDrawObject> marks = [];
            foreach (CircleTool circle in circles)
            {
                List<LineTool> found = GetCrossLinesOnCircle(circle, lines) ?? [];
                marks.AddRange(found);
                _ = lines.RemoveAll(found.Contains);
            }
            return marks;
        }
    }
}
