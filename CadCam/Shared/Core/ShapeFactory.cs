using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Remnants;
using System;

namespace SteelsCAM.CadCam.Shared.Core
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

        internal static IDrawObject Smethod_0(CommonEnums.EShape eShape_0, UnitPoint unitPoint_0)
        {
            return eShape_0 switch
            {
                CommonEnums.EShape.Line => CreateShape(eShape_0, new LineParameter(unitPoint_0, default)),
                CommonEnums.EShape.Circle => CreateShape(eShape_0, new CircleParameter(unitPoint_0, 0.0)),
                CommonEnums.EShape.Arc => CreateShape(eShape_0, new ArcParameter(unitPoint_0, 0.0)),
                CommonEnums.EShape.Rectangle => CreateShape(eShape_0, new RectangleParameter(unitPoint_0, UnitPoint.Empty)),
                CommonEnums.EShape.Ellipse => CreateShape(eShape_0, new EllipseParameter(unitPoint_0)),
                CommonEnums.EShape.PolyLine => CreateShape(eShape_0, new PolyLineParameter([unitPoint_0])),
                CommonEnums.EShape.Polygon => CreateShape(eShape_0, new PolygonParameter(unitPoint_0, 0.0, 0)),
                CommonEnums.EShape.Text => CreateShape(eShape_0, new TextParameter(unitPoint_0)),
                CommonEnums.EShape.CuttingTool => CreateShape(eShape_0, new CuttingToolParameter()),
                CommonEnums.EShape.Arc2 => CreateShape(eShape_0, new Arc3Parameter(CommonEnums.EArc3Type.kArc3P132, unitPoint_0, unitPoint_0, unitPoint_0)),
                CommonEnums.EShape.Arc3 => CreateShape(eShape_0, new Arc3Parameter(CommonEnums.EArc3Type.kArc3P123, unitPoint_0, unitPoint_0, unitPoint_0)),
                CommonEnums.EShape.BezierCurve => CreateShape(eShape_0, new BezierCurveParameter(unitPoint_0, UnitPoint.Empty, UnitPoint.Empty, UnitPoint.Empty)),
                CommonEnums.EShape.PolyBezierCurve => CreateShape(eShape_0, new PolyBezierCurveParameter([unitPoint_0])),
                CommonEnums.EShape.Remnant => CreateShape(eShape_0, new RemnantParameter([unitPoint_0])),
                CommonEnums.EShape.Curve => CreateShape(eShape_0, new CurveParameter(unitPoint_0, 0.0)),
                CommonEnums.EShape.Spline => CreateShape(eShape_0, new SplineParameter(unitPoint_0)),
                CommonEnums.EShape.Point => CreateShape(eShape_0, new PointParameter(unitPoint_0)),
                CommonEnums.EShape.Oval => CreateShape(eShape_0, new OvalParameter(unitPoint_0)),
                CommonEnums.EShape.RadiusSlot => CreateShape(eShape_0, new RadiusSlotParameter(unitPoint_0)),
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
