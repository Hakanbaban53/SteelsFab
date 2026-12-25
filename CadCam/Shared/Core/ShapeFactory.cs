using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Remnants;
using System;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class ShapeFactory
    {
        public static IDrawObject CreateShape(CommonEnums.EShape enShape, IShapeParameter shapeParam)
        {
            IDrawObject? drawObject = null;
            switch (enShape)
            {
                case CommonEnums.EShape.Arc:
                    drawObject = ArcTool.GetArc((ArcParameter)shapeParam);
                    break;
                case CommonEnums.EShape.PolyLine:
                    drawObject = PolyLineTool.GetPolyLine((PolyLineParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Text:
                    drawObject = TextTool.GetText((TextParameter)shapeParam);
                    break;
                case CommonEnums.EShape.ClosedShape:
                    drawObject = CloseShapeTool.GetClosedShape((CloseShapeParameter)shapeParam);
                    break;
                case CommonEnums.EShape.CuttingTool:
                    drawObject = CuttingTool.GetCuttingTool((CuttingToolParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                    drawObject = Arc3Tool.GetArc((Arc3Parameter)shapeParam);
                    break;
                case CommonEnums.EShape.BezierCurve:
                    drawObject = BezierCurve.GetBezierCurve((BezierCurveParameter)shapeParam);
                    break;
                case CommonEnums.EShape.PolyBezierCurve:
                    drawObject = PolyBezierCurve.GetPolyBezierCurve((PolyBezierCurveParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Remnant:
                    drawObject = RemnantTool.GetRemnantShape((RemnantParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Curve:
                    drawObject = CurveTool.GetCurve((CurveParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Dimension:
                    drawObject = DimensionTool.GetDimesion((DimensionParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Insert:
                    drawObject = InsertTool.GetInsert((InsertParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Spline:
                    drawObject = SplineTool.GetSpline((SplineParameter)shapeParam);
                    break;
                case CommonEnums.EShape.MText:
                    drawObject = MTextTool.GetMText((MTextParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Rectangle:
                case CommonEnums.EShape.RectangleUsingHeightWidth:
                case CommonEnums.EShape.RectangleUsingStartPointEndPoint:
                    drawObject = RectangleTool.GetRectangle((RectangleParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.LineUsingInputDialog:
                    drawObject = LineTool.GetLine((LineParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Circle:
                case CommonEnums.EShape.CircleUsingInputDialog:
                    drawObject = CircleTool.GetCircle((CircleParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Polygon:
                case CommonEnums.EShape.PolygonUsingInputDialog:
                    drawObject = PolygonTool.GetPolygon((PolygonParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Ellipse:
                case CommonEnums.EShape.EllipseUsingInputDialog:
                    drawObject = EllipseTool.GetEllipse((EllipseParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Point:
                    drawObject = PointTool.GetPoint((PointParameter)shapeParam);
                    break;
                case CommonEnums.EShape.Oval:
                    drawObject = OvalTool.GetOval((OvalParameter)shapeParam);
                    break;
                case CommonEnums.EShape.RadiusSlot:
                    drawObject = RadiusSlotTool.GetRadiusSlot((RadiusSlotParameter)shapeParam);
                    break;
                case CommonEnums.EShape.JoinTool:
                    drawObject = JoinTool.GetJoinTool((JointToolParameter)shapeParam);
                    break;
                case CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.ErrorTool or CommonEnums.EShape.CommonCutGuide or
                    CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            if (drawObject == null)
            {
                throw new NotSupportedException("ShapeFactory: Invalid Shape Request. Please add Shape in Factory.");
            }
            ArgumentNullException.ThrowIfNull(shapeParam);
            shapeParam.CloneExtraPropertiesTo(drawObject.ShapeParam);
            return drawObject;
        }

        public static IDrawObject CreateShape(CommonEnums.EShape enShape, IShapeParameter shapeParam, short color)
        {
            IDrawObject drawObject = CreateShape(enShape, shapeParam);
            drawObject.OperationMode.Mode = OperationInfo.ToOperationMode(color);
            return drawObject;
        }

        internal static IDrawObject CreateShapeAt(CommonEnums.EShape shape, UnitPoint point)
        {
            return shape switch
            {
                CommonEnums.EShape.Line => CreateShape(shape, new LineParameter(point, default)),
                CommonEnums.EShape.Circle => CreateShape(shape, new CircleParameter(point, 0.0)),
                CommonEnums.EShape.Arc => CreateShape(shape, new ArcParameter(point, 0.0)),
                CommonEnums.EShape.Rectangle => CreateShape(shape, new RectangleParameter(point, UnitPoint.Empty)),
                CommonEnums.EShape.Ellipse => CreateShape(shape, new EllipseParameter(point)),
                CommonEnums.EShape.PolyLine => CreateShape(shape, new PolyLineParameter([point])),
                CommonEnums.EShape.Polygon => CreateShape(shape, new PolygonParameter(point, 0.0, 0)),
                CommonEnums.EShape.Text => CreateShape(shape, new TextParameter(point)),
                CommonEnums.EShape.CuttingTool => CreateShape(shape, new CuttingToolParameter()),
                CommonEnums.EShape.Arc2 => CreateShape(shape, new Arc3Parameter(CommonEnums.EArc3Type.kArc3P132, point, point, point)),
                CommonEnums.EShape.Arc3 => CreateShape(shape, new Arc3Parameter(CommonEnums.EArc3Type.kArc3P123, point, point, point)),
                CommonEnums.EShape.BezierCurve => CreateShape(shape, new BezierCurveParameter(point, UnitPoint.Empty, UnitPoint.Empty, UnitPoint.Empty)),
                CommonEnums.EShape.PolyBezierCurve => CreateShape(shape, new PolyBezierCurveParameter([point])),
                CommonEnums.EShape.Remnant => CreateShape(shape, new RemnantParameter([point])),
                CommonEnums.EShape.Curve => CreateShape(shape, new CurveParameter(point, 0.0)),
                CommonEnums.EShape.Spline => CreateShape(shape, new SplineParameter(point)),
                CommonEnums.EShape.Point => CreateShape(shape, new PointParameter(point)),
                CommonEnums.EShape.Oval => CreateShape(shape, new OvalParameter(point)),
                CommonEnums.EShape.RadiusSlot => CreateShape(shape, new RadiusSlotParameter(point)),
                CommonEnums.EShape.ClosedShape
                    or CommonEnums.EShape.LeadInLeadOut
                    or CommonEnums.EShape.CAMShape
                    or CommonEnums.EShape.Dimension
                    or CommonEnums.EShape.Insert
                    or CommonEnums.EShape.MText
                    or CommonEnums.EShape.RectangleUsingHeightWidth
                    or CommonEnums.EShape.RectangleUsingStartPointEndPoint
                    or CommonEnums.EShape.LineUsingInputDialog
                    or CommonEnums.EShape.CircleUsingInputDialog
                    or CommonEnums.EShape.PolygonUsingInputDialog
                    or CommonEnums.EShape.EllipseUsingInputDialog
                    or CommonEnums.EShape.ErrorTool
                    or CommonEnums.EShape.CommonCutGuide
                    or CommonEnums.EShape.CommonCutLeadGuide
                    or CommonEnums.EShape.CommonCutLeadDirectionGuide
                    or CommonEnums.EShape.JoinTool
                    or CommonEnums.EShape.Square
                    or CommonEnums.EShape.EquilateralTriangle
                    or CommonEnums.EShape.Triangle
                    or CommonEnums.EShape.IrregularShape
                    or CommonEnums.EShape.Image
                    or CommonEnums.EShape.TextMark => throw new NotSupportedException("ShapeFactory: Invalid Shape Request.  Please add Shape in Factory."),
                _ => throw new NotSupportedException("ShapeFactory: Invalid Shape Request.  Please add Shape in Factory."),
            };
        }
    }
}
