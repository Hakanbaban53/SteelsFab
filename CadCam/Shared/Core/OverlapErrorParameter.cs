using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using System.Diagnostics;

namespace SteelsFab.CadCam.Shared.Core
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
            IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.PolygonUsingInputDialog, new PolygonParameter(OverlappingPoint, GetToolLength(), 3));
            PolygonInputParameter.CalculatePolygonPoints((PolygonParameter)drawObject.ShapeParam);
            OuterDrawingObject = drawObject;
        }

    }
}
