using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.Commands
{
    /// <summary>Marks a cross at the centre of the hole and leaves the hole uncut.</summary>
    internal sealed class MarkCenterCrossPointCommand(MarkingCommandArgs markingCommandArgs) : CamMarkingCommand(markingCommandArgs)
    {
        protected override MarkingOptions Option => MarkingOptions.MarkCenterCross;

        protected override MappedData MarkHole(CAMShapeTool part, CloseShapeTool hole)
        {
            CircleParameter circle = (CircleParameter)hole.CloseShapeParam.DrawingObjects.First().ShapeParam;
            List<CloseShapeTool> cross = MarkingCommandOptionHelper.CreateCrossLineCloseShape(circle.CenterPoint, circle.Radius);
            part.CAMShapeParam.MarkingShapes.AddRange(cross);
            hole.CloseShapeParam.MarkingMappingShapes = [.. cross];
            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(hole);
            return new MappedData { CrossMarkedCloseShape = cross };
        }
    }
}
