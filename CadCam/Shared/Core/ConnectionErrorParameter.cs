using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class ConnectionErrorParameter : ContourErrorParameter
    {
        public CommonEnums.DisConnectedPoint DisConnectedPointType { get; set; }

        public UnitPoint TargetPoint { get; set; }

        internal double? GapDistance { get; set; }

        public IDrawObject DrawingObject { get; set; }

        public ConnectionStatus ConnectionStatus { get; set; }

        public ConnectionErrorParameter(CommonEnums.DisConnectedPoint disConnectedPointType, UnitPoint targetPoint, IDrawObject drawingObject, ConnectionStatus connectionStatus)
        {
            DisConnectedPointType = disConnectedPointType;
            TargetPoint = targetPoint;
            DrawingObject = drawingObject;
            ConnectionStatus = connectionStatus;
            ErrorDrawingObjects = new List<IDrawObject> { DrawingObject };
            CreateErrorIndicatorDrawingObjects();
        }

        private ConnectionErrorParameter(CommonEnums.DisConnectedPoint disConnectedPointType, UnitPoint disconnectedPoint, IDrawObject drawingObject, IDrawObject outerDrawingObject, ConnectionStatus connectionStatus)
        {
            DisConnectedPointType = disConnectedPointType;
            TargetPoint = disconnectedPoint;
            DrawingObject = drawingObject;
            OuterDrawingObject = outerDrawingObject;
            ConnectionStatus = connectionStatus;
            ErrorDrawingObjects = new List<IDrawObject> { DrawingObject };
        }

        public override IShapeParameter CloneParameter()
        {
            ConnectionErrorParameter connectionErrorParameter = new(DisConnectedPointType, TargetPoint, DrawingObject, OuterDrawingObject.Clone(), ConnectionStatus);
            CloneExtraPropertiesTo(connectionErrorParameter);
            return connectionErrorParameter;
        }

        private void CreateErrorIndicatorDrawingObjects()
        {
            CircleTool circle = CircleTool.GetCircle(new CircleParameter(TargetPoint, GetToolLength()));
            if (circle != null)
            {
                OuterDrawingObject = circle;
            }
            InnerDrawingObjects = new List<IDrawObject>();
            InnerDrawingObjects.Add(PointTool.GetPoint(new PointParameter(TargetPoint)));
        }
    }
}
