using SteelsCAM.CadCam.CAM.Connections;
using System.Diagnostics;
namespace SteelsCAM.CadCam.Shared.Core
{
    internal class ConnectionErrorParameter : ContourErrorParameter
    {
        public CommonEnums.DisConnectedPoint DisConnectedPointType { get; set; }

        public UnitPoint TargetPoint { get; set; }

        internal double? GapDistance { get; set; }

        public IDrawObject DrawingObject { get; set; }

        public ConnectionStatus ConnectionStatus { get; set; }

        public ConnectionErrorParameter(CommonEnums.DisConnectedPoint disConnectedPointType, UnitPoint targetPoint, IDrawObject drawingObject, ConnectionStatus connectionStatus)
            : base([drawingObject])
        {
            DisConnectedPointType = disConnectedPointType;
            TargetPoint = targetPoint;
            DrawingObject = drawingObject;
            ConnectionStatus = connectionStatus;
            CreateErrorIndicatorDrawingObjects();
        }

        private ConnectionErrorParameter(CommonEnums.DisConnectedPoint disConnectedPointType, UnitPoint disconnectedPoint, IDrawObject drawingObject, IDrawObject outerDrawingObject, ConnectionStatus connectionStatus)
            : base([drawingObject])
        {
            DisConnectedPointType = disConnectedPointType;
            TargetPoint = disconnectedPoint;
            DrawingObject = drawingObject;
            OuterDrawingObject = outerDrawingObject;
            ConnectionStatus = connectionStatus;
        }

        public override IShapeParameter CloneParameter()
        {
            ConnectionErrorParameter connectionErrorParameter = new(DisConnectedPointType, TargetPoint, DrawingObject, (OuterDrawingObject ?? throw new UnreachableException("OuterDrawingObject has no value.")).Clone(), ConnectionStatus);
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
            InnerDrawingObjects = [PointTool.GetPoint(new PointParameter(TargetPoint))];
        }
    }
}
