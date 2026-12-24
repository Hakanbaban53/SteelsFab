using SteelsCAM.CadCam.CAM.Connections;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.Interfaces
{
    internal interface IRevertConnectionType : IShapeMovement
    {
        RevertConnectionTypes RevertConnectionType { get; set; }

        IDrawObject? PerformRevert(CAMShapeTool selectedCamshapeToDisconnect, ShapeData shapeData, List<CAMShapeTool> participantCamShapes, LineTool connectionLine1, LineTool connectionLine2);

        IRevertConnectionType Clone();
    }
}
