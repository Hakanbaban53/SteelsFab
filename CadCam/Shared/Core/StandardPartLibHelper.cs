using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.Data;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam
{
    public static partial class StandardPartLibHelper
    {
        public static readonly string Stdpartpath = ApplicationPaths.StandardPartsDirectory;

        internal static IEnumerable<string> EnumeratePartFiles(string directory)
        {
            return Directory.EnumerateFiles(directory)
                .Where(path => Path.GetExtension(path).Equals(".cca", StringComparison.OrdinalIgnoreCase));
        }

        public static List<IDrawObject> ReadStandradPart(string fileName)
        {
            PartLibShape partLibShape = DeserializePart(fileName);
            return GetCamShapeOfPartLibShape(partLibShape);
        }

        public static List<IDrawObject> GetCamShapeOfPartLibShape(PartLibShape partLibShape)
        {
            ArgumentNullException.ThrowIfNull(partLibShape);
            try
            {
                return [.. Evaluate(partLibShape).Select(segment =>
                {
                    UnitPoint[] points = segment.Points;
                    IShapeParameter parameters = segment.Kind switch
                    {
                        CommonEnums.eShape.Line => new LineParameter(points[0], points[1]),
                        CommonEnums.eShape.Circle => new CircleParameter(points[0], segment.Radius),
                        CommonEnums.eShape.Arc => new ArcParameter(points[0], segment.Radius, segment.StartAngle, segment.EndAngle),
                        CommonEnums.eShape.Arc3 => new Arc3Parameter(CommonEnums.eArc3Type.kArc3P132, points[0], points[1], points[2]),
                        CommonEnums.eShape.Rectangle => new RectangleParameter(points[0], points[2]),
                        CommonEnums.eShape.PolyLine => new PolyLineParameter(points.ToList()),
                        CommonEnums.eShape.Ellipse => throw new NotImplementedException(),
                        CommonEnums.eShape.Polygon => throw new NotImplementedException(),
                        CommonEnums.eShape.Text => throw new NotImplementedException(),
                        CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                        CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                        CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                        CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                        CommonEnums.eShape.Arc2 => throw new NotImplementedException(),
                        CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                        CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                        CommonEnums.eShape.Remnant => throw new NotImplementedException(),
                        CommonEnums.eShape.Curve => throw new NotImplementedException(),
                        CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                        CommonEnums.eShape.Insert => throw new NotImplementedException(),
                        CommonEnums.eShape.Spline => throw new NotImplementedException(),
                        CommonEnums.eShape.MText => throw new NotImplementedException(),
                        CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                        CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                        CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                        CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                        CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                        CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
                        CommonEnums.eShape.Point => throw new NotImplementedException(),
                        CommonEnums.eShape.Oval => throw new NotImplementedException(),
                        CommonEnums.eShape.RadiusSlot => throw new NotImplementedException(),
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
                        _ => throw new InvalidDataException("Unexpected standard part geometry.")
                    };
                    return ShapeFactory.CreateShape(segment.Kind, parameters);
                }).Where(shape => shape != null)];
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS_SAVING_FAILED"),
                    CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS"));
                return [];
            }
        }

        public static bool SerializePart(PartLibShape shapeToSave, string filePath)
        {
            return SerializationHelper.ProtoSerialize(shapeToSave, filePath);
        }

        public static PartLibShape DeserializePart(string filePath)
        {
            return SerializationHelper.ProtoDeserialize<PartLibShape>(filePath);
        }
    }
}
