using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class OverlapErrorParameter : ContourErrorParameter
    {
        public bool IsFullOverlap { get; set; }

        public UnitPoint OverlappingPoint { get; set; }

        public IDrawObject DrawingObject { get; set; }

        public IDrawObject OverlappingDrawingObject { get; set; }

        public OverlapErrorParameter(bool isFullOverlap, UnitPoint overlappingPoint, IDrawObject drawingObject, IDrawObject overlappingDrawingObject)
            : base([drawingObject, overlappingDrawingObject])
        {
            IsFullOverlap = isFullOverlap;
            OverlappingPoint = overlappingPoint;
            DrawingObject = drawingObject;
            OverlappingDrawingObject = overlappingDrawingObject;
            CreateErrorIndicatorDrawingObjects();
        }

        private OverlapErrorParameter(bool isFullOverlap, UnitPoint overlappingPoint, IDrawObject drawingObject, IDrawObject overlappingDrawingObject, IDrawObject outerDrawingObject)
            : base([drawingObject, overlappingDrawingObject])
        {
            IsFullOverlap = isFullOverlap;
            OverlappingPoint = overlappingPoint;
            DrawingObject = drawingObject;
            OverlappingDrawingObject = overlappingDrawingObject;
            OuterDrawingObject = outerDrawingObject;
        }

        public override IShapeParameter CloneParameter()
        {
            OverlapErrorParameter overlapErrorParameter = new(IsFullOverlap, OverlappingPoint, DrawingObject, OverlappingDrawingObject, (OuterDrawingObject ?? throw new UnreachableException("OuterDrawingObject has no value.")).Clone());
            CloneExtraPropertiesTo(overlapErrorParameter);
            return overlapErrorParameter;
        }

        private void CreateErrorIndicatorDrawingObjects()
        {
            IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolygonUsingInputDialog, new PolygonParameter(OverlappingPoint, GetToolLength(), 3));
            CalculatePolygonPoints((PolygonParameter)drawObject.ShapeParam);
            OuterDrawingObject = drawObject;
        }

        private static void CalculatePolygonPoints(PolygonParameter polygonParameter)
        {
            int num = 360 / polygonParameter.Sides;
            UnitPoint[] array = new UnitPoint[polygonParameter.Sides];
            for (int i = 0; i < polygonParameter.Sides; i++)
            {
                double double_ = polygonParameter.InclinedAngle + (i * num);
                double num2 = ConversionHelper.DegressToRadians(double_);
                double double_2 = polygonParameter.CenterPoint.XWhole + (polygonParameter.Radius * Math.Cos(num2));
                double double_3 = polygonParameter.CenterPoint.YWhole + (polygonParameter.Radius * Math.Sin(num2));
                ref UnitPoint reference = ref array[i];
                reference = new UnitPoint(double_2, double_3);
            }
            polygonParameter.PolygonPoints = [.. array];
            polygonParameter.PolygonPoints.Add(polygonParameter.CenterPoint);
        }
    }
}
