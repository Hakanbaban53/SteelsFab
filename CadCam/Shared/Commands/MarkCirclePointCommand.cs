using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.Commands
{
    /// <summary>Marks the outline of the hole itself instead of cutting it.</summary>
    internal sealed class MarkCirclePointCommand(MarkingCommandArgs markingCommandArgs) : CamMarkingCommand(markingCommandArgs)
    {
        protected override MarkingOptions Option => MarkingOptions.MarkCirclePoint;

        protected override bool AlwaysFindsMarkedHoles => true;

        protected override MappedData MarkHole(CAMShapeTool part, CloseShapeTool hole)
        {
            hole.SetOperationMode(CommonEnums.EOperationMode.Marking);
            hole.IsMarkingCommandApplied = true;
            hole.CloseShapeParam.DrawingObjects.ForEach(shape =>
            {
                shape.SetOperationMode(CommonEnums.EOperationMode.Marking);
                shape.IsMarkingCommandApplied = true;
            });
            _ = part.CAMShapeParam.ClosedShapeInnerObjects.Remove(hole);
            part.CAMShapeParam.MarkingShapes.Add(hole);
            return new MappedData { MarkedCloseShape = hole };
        }
    }
}
