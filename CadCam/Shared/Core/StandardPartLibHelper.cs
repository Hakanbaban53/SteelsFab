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
                        CommonEnums.EShape.Line => new LineParameter(points[0], points[1]),
                        CommonEnums.EShape.Circle => new CircleParameter(points[0], segment.Radius),
                        CommonEnums.EShape.Arc => new ArcParameter(points[0], segment.Radius, segment.StartAngle, segment.EndAngle),
                        CommonEnums.EShape.Arc3 => new Arc3Parameter(CommonEnums.EArc3Type.kArc3P132, points[0], points[1], points[2]),
                        CommonEnums.EShape.Rectangle => new RectangleParameter(points[0], points[2]),
                        CommonEnums.EShape.PolyLine => new PolyLineParameter(points.ToList()),
                        CommonEnums.EShape.Ellipse
                            or CommonEnums.EShape.Polygon
                            or CommonEnums.EShape.Text
                            or CommonEnums.EShape.ClosedShape
                            or CommonEnums.EShape.LeadInLeadOut
                            or CommonEnums.EShape.CAMShape
                            or CommonEnums.EShape.CuttingTool
                            or CommonEnums.EShape.Arc2
                            or CommonEnums.EShape.BezierCurve
                            or CommonEnums.EShape.PolyBezierCurve
                            or CommonEnums.EShape.Remnant
                            or CommonEnums.EShape.Curve
                            or CommonEnums.EShape.Dimension
                            or CommonEnums.EShape.Insert
                            or CommonEnums.EShape.Spline
                            or CommonEnums.EShape.MText
                            or CommonEnums.EShape.RectangleUsingHeightWidth
                            or CommonEnums.EShape.RectangleUsingStartPointEndPoint
                            or CommonEnums.EShape.LineUsingInputDialog
                            or CommonEnums.EShape.CircleUsingInputDialog
                            or CommonEnums.EShape.PolygonUsingInputDialog
                            or CommonEnums.EShape.EllipseUsingInputDialog
                            or CommonEnums.EShape.ErrorTool
                            or CommonEnums.EShape.Point
                            or CommonEnums.EShape.Oval
                            or CommonEnums.EShape.RadiusSlot
                            or CommonEnums.EShape.CommonCutGuide
                            or CommonEnums.EShape.CommonCutLeadGuide
                            or CommonEnums.EShape.CommonCutLeadDirectionGuide
                            or CommonEnums.EShape.JoinTool
                            or CommonEnums.EShape.Square
                            or CommonEnums.EShape.EquilateralTriangle
                            or CommonEnums.EShape.Triangle
                            or CommonEnums.EShape.IrregularShape
                            or CommonEnums.EShape.Image
                            or CommonEnums.EShape.TextMark => throw new InvalidDataException("Unexpected standard part geometry."),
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
