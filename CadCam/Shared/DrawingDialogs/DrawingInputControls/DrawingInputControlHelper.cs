using SteelsFab.CadCam.CAD.DrawingDialogs;
using SteelsFab.CadCam.CAD.DrawingDialogs.DrawingInputControls;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.Shared.Commands;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls
{
    internal static class DrawingInputControlHelper
    {
        private static readonly Dictionary<CommonEnums.EShape, Func<CommandEnums.CommandStatusExtended, UcDrawingInputControlBase>> DrawControls = new()
        {
            [CommonEnums.EShape.Point] = status => new UcDrawPointInputControl(status),
            [CommonEnums.EShape.Oval] = status => new UcDrawSlotInputControl(status),
            [CommonEnums.EShape.RadiusSlot] = status => new UcDrawRadiusSlotInputControl(status),
            [CommonEnums.EShape.Spline] = status => new UcDrawSplineInputControl(status),
            [CommonEnums.EShape.Line] = _ => new UcDrawLineInputControl(),
            [CommonEnums.EShape.Circle] = status => new UcDrawCircleInputControl(status),
            [CommonEnums.EShape.Arc] = status => new UcDrawArcInputControl(status),
            [CommonEnums.EShape.Rectangle] = status => new UcDrawRectangleInputControl(status),
            [CommonEnums.EShape.Ellipse] = status => new UcDrawEllipseInputControl(status),
            [CommonEnums.EShape.Polygon] = status => new UcDrawPolygonInputControl(status),
            [CommonEnums.EShape.Arc2] = status => new UcDrawArc2InputControl(status),
            [CommonEnums.EShape.Arc3] = status => new UcDrawArc3InputControl(status),
        };

        private static readonly Dictionary<CommonEnums.EShape, Func<CommandEnums.CommandStatusExtended, UcDrawingInputControlBase>> EditControls = new()
        {
            [CommonEnums.EShape.Spline] = status => new UcEditSplineInputControl(status),
            [CommonEnums.EShape.Circle] = status => new UcEditCircleInputControl(status),
            [CommonEnums.EShape.Arc] = status => new UcEditArcInputControl(status),
            [CommonEnums.EShape.Rectangle] = status => new UcEditRectangleInputControl(status),
            [CommonEnums.EShape.Ellipse] = status => new UcEditEllipseInputControl(status),
            [CommonEnums.EShape.Line] = status => new UcEditLineInputControl(status),
            [CommonEnums.EShape.PolyLine] = status => new UcEditLineInputControl(status),
            [CommonEnums.EShape.Polygon] = status => new UcEditPolygonInputControl(status),
            [CommonEnums.EShape.Arc3] = status => new UcEditArc2InputControl(status),
            [CommonEnums.EShape.JoinTool] = status => new UcEditMultipleDrawingObjectInputControl(status),
            [CommonEnums.EShape.Point] = status => new UcEditPointInputControl(status),
        };

        public static UcDrawingInputControlBase? GetDrawingInputControl(CommonEnums.EShape eShape0, CommonEnums.ECommandType eCommandType0, CommandEnums.CommandStatusExtended commandStatusExtended0)
        {
            return eCommandType0 == CommonEnums.ECommandType.EditNode ? CreateEditControl(eShape0, commandStatusExtended0)
                : eCommandType0 == CommonEnums.ECommandType.Draw ? CreateDrawControl(eShape0, commandStatusExtended0)
                : null;
        }

        public static UcDrawingInputControlBase? GetOtherInputControl(CommonEnums.ECommandType eCommandType0)
        {
            return eCommandType0 == CommonEnums.ECommandType.Rotate ? new UcRotateInputControl()
                : eCommandType0 is CommonEnums.ECommandType.Move or CommonEnums.ECommandType.Copy ? new UcMoveCopyInputControl()
                : null;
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

        private static UcDrawingInputControlBase? CreateDrawControl(CommonEnums.EShape eShape, CommandEnums.CommandStatusExtended commandStatusExtended)
        {
            return DrawControls.TryGetValue(eShape, out Func<CommandEnums.CommandStatusExtended, UcDrawingInputControlBase>? create) ? create(commandStatusExtended) : null;
        }

        private static UcDrawingInputControlBase? CreateEditControl(CommonEnums.EShape eShape, CommandEnums.CommandStatusExtended commandStatusExtended)
        {
            return EditControls.TryGetValue(eShape, out Func<CommandEnums.CommandStatusExtended, UcDrawingInputControlBase>? create) ? create(commandStatusExtended) : null;
        }

        private static UcDrawingPropertyInputControlBase GetPropertyCommandInputControlV2(CommonEnums.EShape drawingObjectType, ShapeEditInputParameters drawingObjectParameter)
        {
            return drawingObjectType switch
            {
                CommonEnums.EShape.Point => new UcPointInputControl(drawingObjectParameter as PointInputParameter
                    ?? throw new ArgumentException("Expected a PointInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Dimension => new UcDimensionInputControl(drawingObjectParameter as DimensionInputParameter
                    ?? throw new ArgumentException("Expected a DimensionInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Spline => new UcSplineInputControl(drawingObjectParameter as SplineInputParameter
                    ?? throw new ArgumentException("Expected a SplineInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Line => new UcLineInputControl(drawingObjectParameter as LineInputParameter
                    ?? throw new ArgumentException("Expected a LineInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Circle => new UcCircleInputControl(drawingObjectParameter as CircleInputParameter
                    ?? throw new ArgumentException("Expected a CircleInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Rectangle => new UcRectangleInputControl(drawingObjectParameter as RectangleInputParameter
                    ?? throw new ArgumentException("Expected a RectangleInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Ellipse => new UcEllipseInputControl(drawingObjectParameter as EllipseInputParameter
                    ?? throw new ArgumentException("Expected an EllipseInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Polygon => new UcPolygonInputControl(drawingObjectParameter as PolygonInputParameter
                    ?? throw new ArgumentException("Expected a PolygonInputParameter.", nameof(drawingObjectParameter))),
                CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 => new UcArcInputControl(drawingObjectParameter as ArcInputParameter
                    ?? throw new ArgumentException("Expected an ArcInputParameter.", nameof(drawingObjectParameter)), drawingObjectType),
                CommonEnums.EShape.PolyLine => throw new NotImplementedException(),
                CommonEnums.EShape.Text => throw new NotImplementedException(),
                CommonEnums.EShape.ClosedShape => throw new NotImplementedException(),
                CommonEnums.EShape.LeadInLeadOut => throw new NotImplementedException(),
                CommonEnums.EShape.CAMShape => throw new NotImplementedException(),
                CommonEnums.EShape.CuttingTool => throw new NotImplementedException(),
                CommonEnums.EShape.BezierCurve => throw new NotImplementedException(),
                CommonEnums.EShape.PolyBezierCurve => throw new NotImplementedException(),
                CommonEnums.EShape.Remnant => throw new NotImplementedException(),
                CommonEnums.EShape.Curve => throw new NotImplementedException(),
                CommonEnums.EShape.Insert => throw new NotImplementedException(),
                CommonEnums.EShape.MText => throw new NotImplementedException(),
                CommonEnums.EShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                CommonEnums.EShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                CommonEnums.EShape.LineUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.EShape.CircleUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.EShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.EShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.EShape.ErrorTool => throw new NotImplementedException(),
                CommonEnums.EShape.Oval => throw new NotImplementedException(),
                CommonEnums.EShape.RadiusSlot => throw new NotImplementedException(),
                CommonEnums.EShape.CommonCutGuide => throw new NotImplementedException(),
                CommonEnums.EShape.CommonCutLeadGuide => throw new NotImplementedException(),
                CommonEnums.EShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                CommonEnums.EShape.JoinTool => throw new NotImplementedException(),
                CommonEnums.EShape.Square => throw new NotImplementedException(),
                CommonEnums.EShape.EquilateralTriangle => throw new NotImplementedException(),
                CommonEnums.EShape.Triangle => throw new NotImplementedException(),
                CommonEnums.EShape.IrregularShape => throw new NotImplementedException(),
                CommonEnums.EShape.Image => throw new NotImplementedException(),
                CommonEnums.EShape.TextMark => throw new NotImplementedException(),
                _ => throw new ArgumentOutOfRangeException(nameof(drawingObjectType), drawingObjectType, "Unsupported drawing shape."),
            };
        }
    }
}
