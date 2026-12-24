using System.Collections.Generic;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;

namespace SteelsCAM.CadCam.Interfaces
{
    public interface IRevertConnectionType : IShapeMovement
    {
        RevertConnectionTypes RevertConnectionType { get; set; }

        IDrawObject? PerformRevert(CAMShapeTool selectedCamshapeToDisconnect, ShapeData shapeData, List<CAMShapeTool> participantCamShapes, LineTool connectionLine1, LineTool connectionLine2);

        IRevertConnectionType Clone();
    }
}
