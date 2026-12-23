using SteelsCAM.CadCam.CAD.Commands;
using SteelsCAM.CadCam.CAD.Input.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Property;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls
{
    public static class DrawingInputControlHelper
    {
        public static UcDrawingInputControlBase? GetDrawingInputControl(CommonEnums.eShape eShape0, CommonEnums.eCommandType eCommandType0, CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            return eCommandType0 switch
            {
                CommonEnums.eCommandType.EditNode => Smethod1(eShape0, commandStatusExtended0),
                CommonEnums.eCommandType.Draw => Smethod0(eShape0, commandStatusExtended0),
                CommonEnums.eCommandType.None => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Select => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Pan => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Move => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Edit => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Copy => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Rotate => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Scale => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Trim => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Offset => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.MeetLines => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.LineToArc => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.ZoomWindow => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.OffsetShape => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.CorrectContours => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.DrawRemnant => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.DeleteLeadAndAutoGenerate => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.ManualCuttingOrder => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.RotateWithMouse => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.ManualNesting => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.CopyAsArray => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.GroupObjects => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.HorizontalDimension => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.VerticalDimension => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.DiagonalDimension => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.ManualCuttingRepeatOnIdenticalParts => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Undo => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Redo => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.ConnectObjects => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.AngularDimension => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.DiameterDimension => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Delete => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Mirror => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Bevel => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.DeleteBevel => throw new System.NotImplementedException(),
                _ => null,
            };
        }

        public static UcDrawingInputControlBase? GetOtherInputControl(CommonEnums.eCommandType eCommandType0, CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            return Smethod2(eCommandType0, commandStatusExtended0);
        }

        public static UcDrawingPropertyInputControlBase? GetPropertyInputControl(CommonEnums.eShape drawingObjectType, IShapeParameter drawingObjectParameter)
        {
            return GetPropertyCommandInputControl(drawingObjectType, drawingObjectParameter);
        }

        public static UcDrawingPropertyInputControlBase GetPropertyInputControlV2(CommonEnums.eShape drawingObjectType, ShapeEditInputParameters drawingObjectParameter)
        {
            System.ArgumentNullException.ThrowIfNull(drawingObjectParameter);
            return GetPropertyCommandInputControlV2(drawingObjectType, drawingObjectParameter);
        }

        public static bool CanShowDrawingInputControl(ICommand icommand0)
        {
            return icommand0 is DrawCommand or EditDrawingNodesCommand or MoveCommand or RotateCadCommand;
        }

        private static UcDrawingInputControlBase? Smethod0(CommonEnums.eShape eShape_0, CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            return eShape_0 switch
            {
                CommonEnums.eShape.Point => new UcDrawPointInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Oval => new UcDrawSlotInputControl(commandStatusExtended_0),
                CommonEnums.eShape.RadiusSlot => new UcDrawRadiusSlotInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Spline => new UcDrawSplineInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Line => new UcDrawLineInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Circle => new UcDrawCircleInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Arc => new UcDrawArcInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Rectangle => new UcDrawRectangleInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Ellipse => new UcDrawEllipseInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Polygon => new UcDrawPolygonInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Arc2 => new UcDrawArc2InputControl(commandStatusExtended_0),
                CommonEnums.eShape.Arc3 => new UcDrawArc3InputControl(commandStatusExtended_0),
                CommonEnums.eShape.PolyLine => throw new System.NotImplementedException(),
                CommonEnums.eShape.Text => throw new System.NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new System.NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new System.NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new System.NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new System.NotImplementedException(),
                CommonEnums.eShape.Curve => throw new System.NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new System.NotImplementedException(),
                CommonEnums.eShape.Insert => throw new System.NotImplementedException(),
                CommonEnums.eShape.MText => throw new System.NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new System.NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new System.NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.JoinTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.Square => throw new System.NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.Image => throw new System.NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new System.NotImplementedException(),
                _ => null,
            };
        }

        private static UcDrawingInputControlBase? Smethod1(CommonEnums.eShape eShape_0, CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            return eShape_0 switch
            {
                CommonEnums.eShape.Spline => new UcEditSplineInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Circle => new UcEditCircleInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Arc => new UcEditArcInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Rectangle => new UcEditRectangleInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Ellipse => new UcEditEllipseInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Line or CommonEnums.eShape.PolyLine => new UcEditLineInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Polygon => new UcEditPolygonInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Arc3 => new UcEditArc2InputControl(commandStatusExtended_0),
                CommonEnums.eShape.JoinTool => new UcEditMultipleDrawingObjectInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Point => new UcEditPointInputControl(commandStatusExtended_0),
                CommonEnums.eShape.Text => throw new System.NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new System.NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.Arc2 => throw new System.NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new System.NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new System.NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new System.NotImplementedException(),
                CommonEnums.eShape.Curve => throw new System.NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new System.NotImplementedException(),
                CommonEnums.eShape.Insert => throw new System.NotImplementedException(),
                CommonEnums.eShape.MText => throw new System.NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new System.NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new System.NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.Oval => throw new System.NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.Square => throw new System.NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.Image => throw new System.NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new System.NotImplementedException(),
                _ => null,
            };
        }

        private static UcDrawingInputControlBase? Smethod2(CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            return eCommandType_0 switch
            {
                CommonEnums.eCommandType.Rotate => new UcRotateInputControl(commandStatusExtended_0),
                CommonEnums.eCommandType.Move or CommonEnums.eCommandType.Copy => new UcMoveCopyInputControl(commandStatusExtended_0),
                CommonEnums.eCommandType.None => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Select => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Pan => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Draw => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Edit => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.EditNode => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Scale => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Trim => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Offset => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.MeetLines => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.LineToArc => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.ZoomWindow => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.OffsetShape => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.CorrectContours => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.DrawRemnant => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.DeleteLeadAndAutoGenerate => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.ManualCuttingOrder => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.RotateWithMouse => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.ManualNesting => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.CopyAsArray => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.GroupObjects => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.HorizontalDimension => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.VerticalDimension => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.DiagonalDimension => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.ManualCuttingRepeatOnIdenticalParts => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Undo => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Redo => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.ConnectObjects => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.AngularDimension => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.DiameterDimension => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Delete => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Mirror => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.Bevel => throw new System.NotImplementedException(),
                CommonEnums.eCommandType.DeleteBevel => throw new System.NotImplementedException(),
                _ => null,
            };
        }

        private static UcDrawingPropertyInputControlBase? GetPropertyCommandInputControl(CommonEnums.eShape drawingObjectType, IShapeParameter drawingObjectParameter)
        {
            return drawingObjectType switch
            {
                CommonEnums.eShape.Line => new UcLinePropertyInputControl(drawingObjectParameter),
                CommonEnums.eShape.Circle => new UcCirclePropertyInputControl(drawingObjectParameter),
                CommonEnums.eShape.Arc or CommonEnums.eShape.Arc3 => new UcArcPropertyInputControl(drawingObjectParameter),
                CommonEnums.eShape.Rectangle => new UcRectanglePropertyInputControl(drawingObjectParameter),
                CommonEnums.eShape.Ellipse => new UcEllipsePropertyInputControl(drawingObjectParameter),
                CommonEnums.eShape.Polygon => new UcPolygonPropertyInputControl(drawingObjectParameter),
                CommonEnums.eShape.Point => new UcPointPropertyInputControl(drawingObjectParameter),
                CommonEnums.eShape.Spline => new UcSplinePropertyInputControl(drawingObjectParameter),
                CommonEnums.eShape.PolyLine => throw new System.NotImplementedException(),
                CommonEnums.eShape.Text => throw new System.NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new System.NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.Arc2 => throw new System.NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new System.NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new System.NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new System.NotImplementedException(),
                CommonEnums.eShape.Curve => throw new System.NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new System.NotImplementedException(),
                CommonEnums.eShape.Insert => throw new System.NotImplementedException(),
                CommonEnums.eShape.MText => throw new System.NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new System.NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new System.NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.Oval => throw new System.NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.JoinTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.Square => throw new System.NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.Image => throw new System.NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new System.NotImplementedException(),
                _ => null,
            };
        }

        private static UcDrawingPropertyInputControlBase GetPropertyCommandInputControlV2(CommonEnums.eShape drawingObjectType, ShapeEditInputParameters drawingObjectParameter)
        {
            return drawingObjectType switch
            {
                CommonEnums.eShape.Point => new UcPointInputControl(drawingObjectParameter as PointInputParameter
                    ?? throw new System.ArgumentException("Expected a PointInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.eShape.Dimension => new UcDimensionInputControl(drawingObjectParameter as DimensionInputParameter
                    ?? throw new System.ArgumentException("Expected a DimensionInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.eShape.Spline => new UcSplineInputControl(drawingObjectParameter as SplineInputParameter
                    ?? throw new System.ArgumentException("Expected a SplineInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.eShape.Line => new UcLineInputControl(drawingObjectParameter as LineInputParameter
                    ?? throw new System.ArgumentException("Expected a LineInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.eShape.Circle => new UcCircleInputControl(drawingObjectParameter as CircleInputParameter
                    ?? throw new System.ArgumentException("Expected a CircleInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.eShape.Rectangle => new UcRectangleInputControl(drawingObjectParameter as RectangleInputParameter
                    ?? throw new System.ArgumentException("Expected a RectangleInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.eShape.Ellipse => new UcEllipseInputControl(drawingObjectParameter as EllipseInputParameter
                    ?? throw new System.ArgumentException("Expected an EllipseInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.eShape.Polygon => new UcPolygonInputControl(drawingObjectParameter as PolygonInputParameter
                    ?? throw new System.ArgumentException("Expected a PolygonInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.eShape.Arc or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 => new UcArcInputControl(drawingObjectParameter as ArcInputParameter
                    ?? throw new System.ArgumentException("Expected an ArcInputParameter.", nameof(drawingObjectParameter)), drawingObjectType),
                CommonEnums.eShape.PolyLine => throw new System.NotImplementedException(),
                CommonEnums.eShape.Text => throw new System.NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new System.NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new System.NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new System.NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new System.NotImplementedException(),
                CommonEnums.eShape.Curve => throw new System.NotImplementedException(),
                CommonEnums.eShape.Insert => throw new System.NotImplementedException(),
                CommonEnums.eShape.MText => throw new System.NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new System.NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new System.NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.Oval => throw new System.NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new System.NotImplementedException(),
                CommonEnums.eShape.JoinTool => throw new System.NotImplementedException(),
                CommonEnums.eShape.Square => throw new System.NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new System.NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new System.NotImplementedException(),
                CommonEnums.eShape.Image => throw new System.NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new System.NotImplementedException(),
                _ => throw new System.ArgumentOutOfRangeException(nameof(drawingObjectType), drawingObjectType, "Unsupported drawing shape."),
            };
        }
    }
}
