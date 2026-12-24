using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.Data;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal static partial class StandardPartLibHelper
    {
        public static readonly string Stdpartpath = ApplicationPaths.StandardPartsDirectory;

        internal static IEnumerable<string> EnumeratePartFiles(string directory)
        {
            return Directory.EnumerateFiles(directory)
                .Where(path => Path.GetExtension(path).Equals(".cca", StringComparison.OrdinalIgnoreCase));
        }

        public static List<IDrawObject> ReadStandradPart(string fileName)
        {
            PartLibShape partLibShape = DeserializePart(fileName) ?? throw new UnreachableException("The standard part has no value.");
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
                        CommonEnums.eShape.Ellipse
                            or CommonEnums.eShape.Polygon
                            or CommonEnums.eShape.Text
                            or CommonEnums.eShape.ClosedShape
                            or CommonEnums.eShape.LeadInLeadOut
                            or CommonEnums.eShape.CAMShape
                            or CommonEnums.eShape.CuttingTool
                            or CommonEnums.eShape.Arc2
                            or CommonEnums.eShape.BezierCurve
                            or CommonEnums.eShape.PolyBezierCurve
                            or CommonEnums.eShape.Remnant
                            or CommonEnums.eShape.Curve
                            or CommonEnums.eShape.Dimension
                            or CommonEnums.eShape.Insert
                            or CommonEnums.eShape.Spline
                            or CommonEnums.eShape.MText
                            or CommonEnums.eShape.RectangleUsingHeightWidth
                            or CommonEnums.eShape.RectangleUsingStartPointEndPoint
                            or CommonEnums.eShape.LineUsingInputDialog
                            or CommonEnums.eShape.CircleUsingInputDialog
                            or CommonEnums.eShape.PolygonUsingInputDialog
                            or CommonEnums.eShape.EllipseUsingInputDialog
                            or CommonEnums.eShape.ErrorTool
                            or CommonEnums.eShape.Point
                            or CommonEnums.eShape.Oval
                            or CommonEnums.eShape.RadiusSlot
                            or CommonEnums.eShape.CommonCutGuide
                            or CommonEnums.eShape.CommonCutLeadGuide
                            or CommonEnums.eShape.CommonCutLeadDirectionGuide
                            or CommonEnums.eShape.JoinTool
                            or CommonEnums.eShape.Square
                            or CommonEnums.eShape.EquilateralTriangle
                            or CommonEnums.eShape.Triangle
                            or CommonEnums.eShape.IrregularShape
                            or CommonEnums.eShape.Image
                            or CommonEnums.eShape.TextMark => throw new InvalidDataException("Unexpected standard part geometry."),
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

        public static PartLibShape? DeserializePart(string filePath)
        {
            return SerializationHelper.ProtoDeserialize<PartLibShape>(filePath);
        }
    }
}
