using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Interfaces
{
    internal interface IRevertConnectionType : IShapeMovement
    {
        RevertConnectionTypes RevertConnectionType { get; set; }

        IDrawObject? PerformRevert(CAMShapeTool selectedCamshapeToDisconnect, ShapeData shapeData, List<CAMShapeTool> participantCamShapes, LineTool connectionLine, LineTool otherConnectionLine);

        IRevertConnectionType Clone();
    }
}
