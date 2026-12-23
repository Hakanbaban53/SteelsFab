using System;

namespace SteelsCAM.CadCam
{
    public static class ShapeFactory
    {
        public static IDrawObject CreateShape(CommonEnums.eShape enShape, IShapeParameter shapeParam)
        {
            IDrawObject? drawObject = null;
            switch (enShape)
            {
                case CommonEnums.eShape.Arc:
                    drawObject = ArcTool.GetArc((ArcParameter)shapeParam);
                    break;
                case CommonEnums.eShape.PolyLine:
                    drawObject = PolyLineTool.GetPolyLine((PolyLineParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Text:
                    drawObject = TextTool.GetText((TextParameter)shapeParam);
                    break;
                case CommonEnums.eShape.ClosedShape:
                    drawObject = CloseShapeTool.GetClosedShape((CloseShapeParameter)shapeParam);
                    break;
                case CommonEnums.eShape.CuttingTool:
                    drawObject = CuttingTool.GetCuttingTool((CuttingToolParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Arc2:
                case CommonEnums.eShape.Arc3:
                    drawObject = Arc3Tool.GetArc((Arc3Parameter)shapeParam);
                    break;
                case CommonEnums.eShape.BezierCurve:
                    drawObject = BezierCurve.GetBezierCurve((BezierCurveParameter)shapeParam);
                    break;
                case CommonEnums.eShape.PolyBezierCurve:
                    drawObject = PolyBezierCurve.GetPolyBezierCurve((PolyBezierCurveParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Remnant:
                    drawObject = RemnantTool.GetRemnantShape((RemnantParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Curve:
                    drawObject = CurveTool.GetCurve((CurveParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Dimension:
                    drawObject = DimensionTool.GetDimesion((DimensionParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Insert:
                    drawObject = InsertTool.GetInsert((InsertParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Spline:
                    drawObject = SplineTool.GetSpline((SplineParameter)shapeParam);
                    break;
                case CommonEnums.eShape.MText:
                    drawObject = MTextTool.GetMText((MTextParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Rectangle:
                case CommonEnums.eShape.RectangleUsingHeightWidth:
                case CommonEnums.eShape.RectangleUsingStartPointEndPoint:
                    drawObject = RectangleTool.GetRectangle((RectangleParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Line:
                case CommonEnums.eShape.LineUsingInputDialog:
                    drawObject = LineTool.GetLine((LineParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Circle:
                case CommonEnums.eShape.CircleUsingInputDialog:
                    drawObject = CircleTool.GetCircle((CircleParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Polygon:
                case CommonEnums.eShape.PolygonUsingInputDialog:
                    drawObject = PolygonTool.GetPolygon((PolygonParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Ellipse:
                case CommonEnums.eShape.EllipseUsingInputDialog:
                    drawObject = EllipseTool.GetEllipse((EllipseParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Point:
                    drawObject = PointTool.GetPoint((PointParameter)shapeParam);
                    break;
                case CommonEnums.eShape.Oval:
                    drawObject = OvalTool.GetOval((OvalParameter)shapeParam);
                    break;
                case CommonEnums.eShape.RadiusSlot:
                    drawObject = RadiusSlotTool.GetRadiusSlot((RadiusSlotParameter)shapeParam);
                    break;
                case CommonEnums.eShape.JoinTool:
                    drawObject = JoinTool.GetJoinTool((JointToolParameter)shapeParam);
                    break;
                case CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                    CommonEnums.eShape.ErrorTool or CommonEnums.eShape.CommonCutGuide or
                    CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                    CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or
                    CommonEnums.eShape.Triangle or CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                    CommonEnums.eShape.TextMark:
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

        public static IDrawObject CreateShape(CommonEnums.eShape enShape, IShapeParameter shapeParam, short color)
        {
            IDrawObject drawObject = CreateShape(enShape, shapeParam);
            drawObject.OperationMode.Mode = OperationInfo.ToOperationMode(color);
            return drawObject;
        }

        internal static IDrawObject Smethod_0(CommonEnums.eShape eShape_0, UnitPoint unitPoint_0)
        {
            return eShape_0 switch
            {
                CommonEnums.eShape.Line => CreateShape(eShape_0, new LineParameter(unitPoint_0, default)),
                CommonEnums.eShape.Circle => CreateShape(eShape_0, new CircleParameter(unitPoint_0, 0.0)),
                CommonEnums.eShape.Arc => CreateShape(eShape_0, new ArcParameter(unitPoint_0, 0.0)),
                CommonEnums.eShape.Rectangle => CreateShape(eShape_0, new RectangleParameter(unitPoint_0, UnitPoint.Empty)),
                CommonEnums.eShape.Ellipse => CreateShape(eShape_0, new EllipseParameter(unitPoint_0)),
                CommonEnums.eShape.PolyLine => CreateShape(eShape_0, new PolyLineParameter([unitPoint_0])),
                CommonEnums.eShape.Polygon => CreateShape(eShape_0, new PolygonParameter(unitPoint_0, 0.0, 0)),
                CommonEnums.eShape.Text => CreateShape(eShape_0, new TextParameter(unitPoint_0)),
                CommonEnums.eShape.CuttingTool => CreateShape(eShape_0, new CuttingToolParameter()),
                CommonEnums.eShape.Arc2 => CreateShape(eShape_0, new Arc3Parameter(CommonEnums.eArc3Type.kArc3P132, unitPoint_0, unitPoint_0, unitPoint_0)),
                CommonEnums.eShape.Arc3 => CreateShape(eShape_0, new Arc3Parameter(CommonEnums.eArc3Type.kArc3P123, unitPoint_0, unitPoint_0, unitPoint_0)),
                CommonEnums.eShape.BezierCurve => CreateShape(eShape_0, new BezierCurveParameter(unitPoint_0, UnitPoint.Empty, UnitPoint.Empty, UnitPoint.Empty)),
                CommonEnums.eShape.PolyBezierCurve => CreateShape(eShape_0, new PolyBezierCurveParameter([unitPoint_0])),
                CommonEnums.eShape.Remnant => CreateShape(eShape_0, new RemnantParameter([unitPoint_0])),
                CommonEnums.eShape.Curve => CreateShape(eShape_0, new CurveParameter(unitPoint_0, 0.0)),
                CommonEnums.eShape.Spline => CreateShape(eShape_0, new SplineParameter(unitPoint_0)),
                CommonEnums.eShape.Point => CreateShape(eShape_0, new PointParameter(unitPoint_0)),
                CommonEnums.eShape.Oval => CreateShape(eShape_0, new OvalParameter(unitPoint_0)),
                CommonEnums.eShape.RadiusSlot => CreateShape(eShape_0, new RadiusSlotParameter(unitPoint_0)),
                CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                CommonEnums.eShape.Insert => throw new NotImplementedException(),
                CommonEnums.eShape.MText => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                CommonEnums.eShape.JoinTool => throw new NotImplementedException(),
                CommonEnums.eShape.Square => throw new NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new NotImplementedException(),
                CommonEnums.eShape.Image => throw new NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                _ => throw new NotSupportedException("ShapeFactory: Invalid Shape Request.  Please add Shape in Factory."),
            };
        }
    }
}
