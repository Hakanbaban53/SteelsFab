using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.Commands
{
    /// <summary>Puts a point at the centre of the hole, to mark it or to pierce it, and leaves the hole uncut.</summary>
    internal sealed class DrillingCommand(MarkingCommandArgs markingCommandArgs, CommonEnums.EOperationMode operationMode) : CamMarkingCommand(markingCommandArgs)
    {
        private bool IsMarking => operationMode == CommonEnums.EOperationMode.Marking;

        protected override MarkingOptions Option => IsMarking ? MarkingOptions.MarkDrillingPoint : MarkingOptions.PierceDrillingPoint;

        protected override bool AlwaysFindsMarkedHoles => IsMarking;

        protected override MappedData MarkHole(CAMShapeTool part, CloseShapeTool hole)
        {
            CircleParameter circle = (CircleParameter)hole.CloseShapeParam.DrawingObjects.First().ShapeParam;
            IDrawObject point = ShapeFactory.CreateShapeAt(CommonEnums.EShape.Point, circle.CenterPoint);
            point.SetOperationMode(operationMode);
            point = ((PointTool)point).GetIDrawForCAM();
            point.IsMarkingCommandApplied = IsMarking;
            CloseShapeTool mark = CloseShapeTool.CreateCloseShapeFromDrawObject(point);
            mark.IsMarkingCommandApplied = IsMarking;
            (IsMarking ? part.CAMShapeParam.MarkingShapes : part.CAMShapeParam.OpenShapes).Add(mark);
            hole.CloseShapeParam.MarkingMappingShapes = [mark];
            _ = CutEdgeNotCutEdgeHelper.MarkAllNotCutEdge(hole);
            return new MappedData { MarkedCloseShape = mark };
        }
    }
}
