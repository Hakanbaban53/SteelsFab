using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Property;

namespace SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls
{
    public class DrawingInputControlHelper
    {
        public static UcDrawingInputControlBase GetDrawingInputControl(CommonEnums.eShape eShape_0, CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            return eCommandType_0 switch
            {
                CommonEnums.eCommandType.EditNode => smethod_1(eShape_0, commandStatusExtended_0),
                CommonEnums.eCommandType.Draw => smethod_0(eShape_0, commandStatusExtended_0),
                _ => null,
            };
        }

        public static UcDrawingInputControlBase GetOtherInputControl(CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            return smethod_2(eCommandType_0, commandStatusExtended_0);
        }

        public static UcDrawingPropertyInputControlBase GetPropertyInputControl(CommonEnums.eShape drawingObjectType, IShapeParameter drawingObjectParameter)
        {
            return GetPropertyCommandInputControl(drawingObjectType, drawingObjectParameter);
        }

        public static UcDrawingPropertyInputControlBase GetPropertyInputControlV2(CommonEnums.eShape drawingObjectType, ShapeEditInputParameters drawingObjectParameter)
        {
            return GetPropertyCommandInputControlV2(drawingObjectType, drawingObjectParameter);
        }

        public static bool CanShowDrawingInputControl(ICommand icommand_0)
        {
            if (!(icommand_0 is DrawCommand) && !(icommand_0 is EditDrawingNodesCommand) && !(icommand_0 is MoveCommand) && !(icommand_0 is RotateCadCommand))
            {
                return false;
            }
            return true;
        }

        private static UcDrawingInputControlBase smethod_0(CommonEnums.eShape eShape_0, CommandEnums.CommandStatusExtended commandStatusExtended_0)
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
                _ => null,
            };
        }

        private static UcDrawingInputControlBase smethod_1(CommonEnums.eShape eShape_0, CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            switch (eShape_0)
            {
                case CommonEnums.eShape.Spline:
                    return new UcEditSplineInputControl(commandStatusExtended_0);
                case CommonEnums.eShape.Circle:
                    return new UcEditCircleInputControl(commandStatusExtended_0);
                case CommonEnums.eShape.Arc:
                    return new UcEditArcInputControl(commandStatusExtended_0);
                case CommonEnums.eShape.Rectangle:
                    return new UcEditRectangleInputControl(commandStatusExtended_0);
                case CommonEnums.eShape.Ellipse:
                    return new UcEditEllipseInputControl(commandStatusExtended_0);
                case CommonEnums.eShape.Line:
                case CommonEnums.eShape.PolyLine:
                    return new UcEditLineInputControl(commandStatusExtended_0);
                case CommonEnums.eShape.Polygon:
                    return new UcEditPolygonInputControl(commandStatusExtended_0);
                case CommonEnums.eShape.Arc3:
                    return new UcEditArc2InputControl(commandStatusExtended_0);
                default:
                    return null;
                case CommonEnums.eShape.JoinTool:
                    return new UcEditMultipleDrawingObjectInputControl(commandStatusExtended_0);
                case CommonEnums.eShape.Point:
                    return new UcEditPointInputControl(commandStatusExtended_0);
            }
        }

        private static UcDrawingInputControlBase smethod_2(CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0)
        {
            switch (eCommandType_0)
            {
                default:
                    return null;
                case CommonEnums.eCommandType.Rotate:
                    return new UcRotateInputControl(commandStatusExtended_0);
                case CommonEnums.eCommandType.Move:
                case CommonEnums.eCommandType.Copy:
                    return new UcMoveCopyInputControl(commandStatusExtended_0);
            }
        }

        private static UcDrawingPropertyInputControlBase GetPropertyCommandInputControl(CommonEnums.eShape drawingObjectType, IShapeParameter drawingObjectParameter)
        {
            switch (drawingObjectType)
            {
                case CommonEnums.eShape.Line:
                    return new UcLinePropertyInputControl(drawingObjectParameter);
                case CommonEnums.eShape.Circle:
                    return new UcCirclePropertyInputControl(drawingObjectParameter);
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Arc3:
                    return new UcArcPropertyInputControl(drawingObjectParameter);
                case CommonEnums.eShape.Rectangle:
                    return new UcRectanglePropertyInputControl(drawingObjectParameter);
                case CommonEnums.eShape.Ellipse:
                    return new UcEllipsePropertyInputControl(drawingObjectParameter);
                case CommonEnums.eShape.Polygon:
                    return new UcPolygonPropertyInputControl(drawingObjectParameter);
                default:
                    return null;
                case CommonEnums.eShape.Point:
                    return new UcPointPropertyInputControl(drawingObjectParameter);
                case CommonEnums.eShape.Spline:
                    return new UcSplinePropertyInputControl(drawingObjectParameter);
            }
        }

        private static UcDrawingPropertyInputControlBase GetPropertyCommandInputControlV2(CommonEnums.eShape drawingObjectType, ShapeEditInputParameters drawingObjectParameter)
        {
            switch (drawingObjectType)
            {
                case CommonEnums.eShape.Point:
                    return new UcPointInputControl(drawingObjectParameter as PointInputParameter);
                case CommonEnums.eShape.Dimension:
                    return new UcDimensionInputControl(drawingObjectParameter as DimensionInputParameter);
                case CommonEnums.eShape.Spline:
                    return new UcSplineInputControl(drawingObjectParameter as SplineInputParameter);
                case CommonEnums.eShape.Line:
                    return new UcLineInputControl(drawingObjectParameter as LineInputParameter);
                case CommonEnums.eShape.Circle:
                    return new UcCircleInputControl(drawingObjectParameter as CircleInputParameter);
                case CommonEnums.eShape.Rectangle:
                    return new UcRectangleInputControl(drawingObjectParameter as RectangleInputParameter);
                case CommonEnums.eShape.Ellipse:
                    return new UcEllipseInputControl(drawingObjectParameter as EllipseInputParameter);
                case CommonEnums.eShape.Polygon:
                    return new UcPolygonInputControl(drawingObjectParameter as PolygonInputParameter);
                default:
                    return null;
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Arc2:
                case CommonEnums.eShape.Arc3:
                    return new UcArcInputControl(drawingObjectParameter as ArcInputParameter, drawingObjectType);
            }
        }
    }
}
