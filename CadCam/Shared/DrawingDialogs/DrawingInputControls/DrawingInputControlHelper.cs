using SteelsFab.CadCam.CAD.DrawingDialogs;
using SteelsFab.CadCam.CAD.DrawingDialogs.DrawingInputControls;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls
{
    internal static class DrawingInputControlHelper
    {
        public static UcDrawingInputControlBase? GetDrawingInputControl(CommonEnums.EShape eShape0, CommonEnums.ECommandType eCommandType0, CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            return eCommandType0 switch
            {
                CommonEnums.ECommandType.EditNode => Smethod1(eShape0, commandStatusExtended0),
                CommonEnums.ECommandType.Draw => Smethod0(eShape0, commandStatusExtended0),
                CommonEnums.ECommandType.None => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Select => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Pan => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Move => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Edit => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Copy => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Rotate => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Scale => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Trim => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Offset => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.MeetLines => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.LineToArc => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.ZoomWindow => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.OffsetShape => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.CorrectContours => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.DrawRemnant => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.DeleteLeadAndAutoGenerate => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.ManualCuttingOrder => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.RotateWithMouse => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.ManualNesting => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.CopyAsArray => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.GroupObjects => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.HorizontalDimension => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.VerticalDimension => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.DiagonalDimension => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.ManualCuttingRepeatOnIdenticalParts => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Undo => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Redo => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.ConnectObjects => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.AngularDimension => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.DiameterDimension => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Delete => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Mirror => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Bevel => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.DeleteBevel => throw new System.NotImplementedException(),
                _ => null,
            };
        }

        public static UcDrawingInputControlBase? GetOtherInputControl(CommonEnums.ECommandType eCommandType0)
        {
            return Smethod2(eCommandType0);
        }

        public static UcDrawingPropertyInputControlBase? GetPropertyInputControl(CommonEnums.EShape drawingObjectType, IShapeParameter drawingObjectParameter)
        {
            return GetPropertyCommandInputControl(drawingObjectType, drawingObjectParameter);
        }

        public static UcDrawingPropertyInputControlBase GetPropertyInputControlV2(CommonEnums.EShape drawingObjectType, ShapeEditInputParameters drawingObjectParameter)
        {
            System.ArgumentNullException.ThrowIfNull(drawingObjectParameter);
            return GetPropertyCommandInputControlV2(drawingObjectType, drawingObjectParameter);
        }

        public static bool CanShowDrawingInputControl(ICommand icommand0)
        {
            return icommand0 is DrawCommand or EditDrawingNodesCommand or MoveCommand or RotateCadCommand;
        }

        private static UcDrawingInputControlBase? Smethod0(CommonEnums.EShape eShape_0, CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            return eShape_0 switch
            {
                CommonEnums.EShape.Point => new UcDrawPointInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Oval => new UcDrawSlotInputControl(commandStatusExtended_0),
                CommonEnums.EShape.RadiusSlot => new UcDrawRadiusSlotInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Spline => new UcDrawSplineInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Line => new UcDrawLineInputControl(),
                CommonEnums.EShape.Circle => new UcDrawCircleInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Arc => new UcDrawArcInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Rectangle => new UcDrawRectangleInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Ellipse => new UcDrawEllipseInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Polygon => new UcDrawPolygonInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Arc2 => new UcDrawArc2InputControl(commandStatusExtended_0),
                CommonEnums.EShape.Arc3 => new UcDrawArc3InputControl(commandStatusExtended_0),
                CommonEnums.EShape.PolyLine => throw new System.NotImplementedException(),
                CommonEnums.EShape.Text => throw new System.NotImplementedException(),
                CommonEnums.EShape.ClosedShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.LeadInLeadOut => throw new System.NotImplementedException(),
                CommonEnums.EShape.CAMShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.CuttingTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.BezierCurve => throw new System.NotImplementedException(),
                CommonEnums.EShape.PolyBezierCurve => throw new System.NotImplementedException(),
                CommonEnums.EShape.Remnant => throw new System.NotImplementedException(),
                CommonEnums.EShape.Curve => throw new System.NotImplementedException(),
                CommonEnums.EShape.Dimension => throw new System.NotImplementedException(),
                CommonEnums.EShape.Insert => throw new System.NotImplementedException(),
                CommonEnums.EShape.MText => throw new System.NotImplementedException(),
                CommonEnums.EShape.RectangleUsingHeightWidth => throw new System.NotImplementedException(),
                CommonEnums.EShape.RectangleUsingStartPointEndPoint => throw new System.NotImplementedException(),
                CommonEnums.EShape.LineUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.CircleUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.PolygonUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.EllipseUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.ErrorTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutLeadGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutLeadDirectionGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.JoinTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.Square => throw new System.NotImplementedException(),
                CommonEnums.EShape.EquilateralTriangle => throw new System.NotImplementedException(),
                CommonEnums.EShape.Triangle => throw new System.NotImplementedException(),
                CommonEnums.EShape.IrregularShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.Image => throw new System.NotImplementedException(),
                CommonEnums.EShape.TextMark => throw new System.NotImplementedException(),
                _ => null,
            };
        }

        private static UcDrawingInputControlBase? Smethod1(CommonEnums.EShape eShape_0, CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            return eShape_0 switch
            {
                CommonEnums.EShape.Spline => new UcEditSplineInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Circle => new UcEditCircleInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Arc => new UcEditArcInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Rectangle => new UcEditRectangleInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Ellipse => new UcEditEllipseInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Line or CommonEnums.EShape.PolyLine => new UcEditLineInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Polygon => new UcEditPolygonInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Arc3 => new UcEditArc2InputControl(commandStatusExtended_0),
                CommonEnums.EShape.JoinTool => new UcEditMultipleDrawingObjectInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Point => new UcEditPointInputControl(commandStatusExtended_0),
                CommonEnums.EShape.Text => throw new System.NotImplementedException(),
                CommonEnums.EShape.ClosedShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.LeadInLeadOut => throw new System.NotImplementedException(),
                CommonEnums.EShape.CAMShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.CuttingTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.Arc2 => throw new System.NotImplementedException(),
                CommonEnums.EShape.BezierCurve => throw new System.NotImplementedException(),
                CommonEnums.EShape.PolyBezierCurve => throw new System.NotImplementedException(),
                CommonEnums.EShape.Remnant => throw new System.NotImplementedException(),
                CommonEnums.EShape.Curve => throw new System.NotImplementedException(),
                CommonEnums.EShape.Dimension => throw new System.NotImplementedException(),
                CommonEnums.EShape.Insert => throw new System.NotImplementedException(),
                CommonEnums.EShape.MText => throw new System.NotImplementedException(),
                CommonEnums.EShape.RectangleUsingHeightWidth => throw new System.NotImplementedException(),
                CommonEnums.EShape.RectangleUsingStartPointEndPoint => throw new System.NotImplementedException(),
                CommonEnums.EShape.LineUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.CircleUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.PolygonUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.EllipseUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.ErrorTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.Oval => throw new System.NotImplementedException(),
                CommonEnums.EShape.RadiusSlot => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutLeadGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutLeadDirectionGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.Square => throw new System.NotImplementedException(),
                CommonEnums.EShape.EquilateralTriangle => throw new System.NotImplementedException(),
                CommonEnums.EShape.Triangle => throw new System.NotImplementedException(),
                CommonEnums.EShape.IrregularShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.Image => throw new System.NotImplementedException(),
                CommonEnums.EShape.TextMark => throw new System.NotImplementedException(),
                _ => null,
            };
        }

        private static UcDrawingInputControlBase? Smethod2(CommonEnums.ECommandType eCommandType_0)
        {
            return eCommandType_0 switch
            {
                CommonEnums.ECommandType.Rotate => new UcRotateInputControl(),
                CommonEnums.ECommandType.Move or CommonEnums.ECommandType.Copy => new UcMoveCopyInputControl(),
                CommonEnums.ECommandType.None => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Select => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Pan => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Draw => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Edit => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.EditNode => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Scale => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Trim => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Offset => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.MeetLines => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.LineToArc => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.ZoomWindow => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.OffsetShape => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.CorrectContours => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.DrawRemnant => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.DeleteLeadAndAutoGenerate => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.ManualCuttingOrder => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.RotateWithMouse => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.ManualNesting => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.CopyAsArray => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.GroupObjects => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.HorizontalDimension => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.VerticalDimension => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.DiagonalDimension => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.ManualCuttingRepeatOnIdenticalParts => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Undo => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Redo => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.ConnectObjects => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.AngularDimension => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.DiameterDimension => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Delete => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Mirror => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.Bevel => throw new System.NotImplementedException(),
                CommonEnums.ECommandType.DeleteBevel => throw new System.NotImplementedException(),
                _ => null,
            };
        }

        private static UcDrawingPropertyInputControlBase? GetPropertyCommandInputControl(CommonEnums.EShape drawingObjectType, IShapeParameter drawingObjectParameter)
        {
            return drawingObjectType switch
            {
                CommonEnums.EShape.Line => new UcLinePropertyInputControl(drawingObjectParameter),
                CommonEnums.EShape.Circle => new UcCirclePropertyInputControl(drawingObjectParameter),
                CommonEnums.EShape.Arc or CommonEnums.EShape.Arc3 => new UcArcPropertyInputControl(drawingObjectParameter),
                CommonEnums.EShape.Rectangle => new UcRectanglePropertyInputControl(drawingObjectParameter),
                CommonEnums.EShape.Ellipse => new UcEllipsePropertyInputControl(drawingObjectParameter),
                CommonEnums.EShape.Polygon => new UcPolygonPropertyInputControl(drawingObjectParameter),
                CommonEnums.EShape.Point => new UcPointPropertyInputControl(drawingObjectParameter),
                CommonEnums.EShape.Spline => new UcSplinePropertyInputControl(drawingObjectParameter),
                CommonEnums.EShape.PolyLine => throw new System.NotImplementedException(),
                CommonEnums.EShape.Text => throw new System.NotImplementedException(),
                CommonEnums.EShape.ClosedShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.LeadInLeadOut => throw new System.NotImplementedException(),
                CommonEnums.EShape.CAMShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.CuttingTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.Arc2 => throw new System.NotImplementedException(),
                CommonEnums.EShape.BezierCurve => throw new System.NotImplementedException(),
                CommonEnums.EShape.PolyBezierCurve => throw new System.NotImplementedException(),
                CommonEnums.EShape.Remnant => throw new System.NotImplementedException(),
                CommonEnums.EShape.Curve => throw new System.NotImplementedException(),
                CommonEnums.EShape.Dimension => throw new System.NotImplementedException(),
                CommonEnums.EShape.Insert => throw new System.NotImplementedException(),
                CommonEnums.EShape.MText => throw new System.NotImplementedException(),
                CommonEnums.EShape.RectangleUsingHeightWidth => throw new System.NotImplementedException(),
                CommonEnums.EShape.RectangleUsingStartPointEndPoint => throw new System.NotImplementedException(),
                CommonEnums.EShape.LineUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.CircleUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.PolygonUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.EllipseUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.ErrorTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.Oval => throw new System.NotImplementedException(),
                CommonEnums.EShape.RadiusSlot => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutLeadGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutLeadDirectionGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.JoinTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.Square => throw new System.NotImplementedException(),
                CommonEnums.EShape.EquilateralTriangle => throw new System.NotImplementedException(),
                CommonEnums.EShape.Triangle => throw new System.NotImplementedException(),
                CommonEnums.EShape.IrregularShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.Image => throw new System.NotImplementedException(),
                CommonEnums.EShape.TextMark => throw new System.NotImplementedException(),
                _ => null,
            };
        }

        private static UcDrawingPropertyInputControlBase GetPropertyCommandInputControlV2(CommonEnums.EShape drawingObjectType, ShapeEditInputParameters drawingObjectParameter)
        {
            return drawingObjectType switch
            {
                CommonEnums.EShape.Point => new UcPointInputControl(drawingObjectParameter as PointInputParameter
                    ?? throw new System.ArgumentException("Expected a PointInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Dimension => new UcDimensionInputControl(drawingObjectParameter as DimensionInputParameter
                    ?? throw new System.ArgumentException("Expected a DimensionInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Spline => new UcSplineInputControl(drawingObjectParameter as SplineInputParameter
                    ?? throw new System.ArgumentException("Expected a SplineInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Line => new UcLineInputControl(drawingObjectParameter as LineInputParameter
                    ?? throw new System.ArgumentException("Expected a LineInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Circle => new UcCircleInputControl(drawingObjectParameter as CircleInputParameter
                    ?? throw new System.ArgumentException("Expected a CircleInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Rectangle => new UcRectangleInputControl(drawingObjectParameter as RectangleInputParameter
                    ?? throw new System.ArgumentException("Expected a RectangleInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Ellipse => new UcEllipseInputControl(drawingObjectParameter as EllipseInputParameter
                    ?? throw new System.ArgumentException("Expected an EllipseInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Polygon => new UcPolygonInputControl(drawingObjectParameter as PolygonInputParameter
                    ?? throw new System.ArgumentException("Expected a PolygonInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 => new UcArcInputControl(drawingObjectParameter as ArcInputParameter
                    ?? throw new System.ArgumentException("Expected an ArcInputParameter.", nameof(drawingObjectParameter)), drawingObjectType),
                CommonEnums.EShape.PolyLine => throw new System.NotImplementedException(),
                CommonEnums.EShape.Text => throw new System.NotImplementedException(),
                CommonEnums.EShape.ClosedShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.LeadInLeadOut => throw new System.NotImplementedException(),
                CommonEnums.EShape.CAMShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.CuttingTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.BezierCurve => throw new System.NotImplementedException(),
                CommonEnums.EShape.PolyBezierCurve => throw new System.NotImplementedException(),
                CommonEnums.EShape.Remnant => throw new System.NotImplementedException(),
                CommonEnums.EShape.Curve => throw new System.NotImplementedException(),
                CommonEnums.EShape.Insert => throw new System.NotImplementedException(),
                CommonEnums.EShape.MText => throw new System.NotImplementedException(),
                CommonEnums.EShape.RectangleUsingHeightWidth => throw new System.NotImplementedException(),
                CommonEnums.EShape.RectangleUsingStartPointEndPoint => throw new System.NotImplementedException(),
                CommonEnums.EShape.LineUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.CircleUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.PolygonUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.EllipseUsingInputDialog => throw new System.NotImplementedException(),
                CommonEnums.EShape.ErrorTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.Oval => throw new System.NotImplementedException(),
                CommonEnums.EShape.RadiusSlot => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutLeadGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.CommonCutLeadDirectionGuide => throw new System.NotImplementedException(),
                CommonEnums.EShape.JoinTool => throw new System.NotImplementedException(),
                CommonEnums.EShape.Square => throw new System.NotImplementedException(),
                CommonEnums.EShape.EquilateralTriangle => throw new System.NotImplementedException(),
                CommonEnums.EShape.Triangle => throw new System.NotImplementedException(),
                CommonEnums.EShape.IrregularShape => throw new System.NotImplementedException(),
                CommonEnums.EShape.Image => throw new System.NotImplementedException(),
                CommonEnums.EShape.TextMark => throw new System.NotImplementedException(),
                _ => throw new System.ArgumentOutOfRangeException(nameof(drawingObjectType), drawingObjectType, "Unsupported drawing shape."),
            };
        }
    }
}
