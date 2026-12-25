using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    // Marks each circle with a point: a marking point for drilling, an open shape point for piercing before drilling.
    internal class CadDrillingCommand(MarkingCommandArgs markingCommandArgs0, CommonEnums.EOperationMode pointMode) : CadMarkShapeCommand(markingCommandArgs0)
    {
        protected override List<IDrawObject> CreateMarks(IReadOnlyList<CircleTool> circles)
        {
            return [.. circles.Select(circle =>
            {
                PointTool point = (PointTool)ShapeFactory.CreateShape(CommonEnums.EShape.Point, new PointParameter(circle.CircleParam.CenterPoint));
                point.OperationMode.Mode = pointMode;
                point.IsMarkingCommandApplied = true;
                return (IDrawObject)point;
            })];
        }

        protected override List<IDrawObject> TakeMarks(IReadOnlyList<CircleTool> circles, List<IDrawObject> drawn)
        {
            List<PointTool> points = [.. drawn.Where(shape => shape.ObjectType == CommonEnums.EShape.Point && shape.OperationMode.Mode == pointMode).Cast<PointTool>()];
            List<IDrawObject> marks = [];
            foreach (CircleTool circle in circles)
            {
                PointTool? point = points.FirstOrDefault(candidate => IsMatching(candidate.PointParam.Point, circle.CircleParam.CenterPoint));
                if (point != null)
                {
                    marks.Add(point);
                    _ = points.Remove(point);
                }
            }
            return marks;
        }
    }
}
