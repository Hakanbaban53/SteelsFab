using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsFab.Data;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Core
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
            return SerializationHelper.JsonSerialize(shapeToSave, filePath);
        }

        public static PartLibShape? DeserializePart(string filePath)
        {
            return SerializationHelper.JsonDeserialize<PartLibShape>(filePath);
        }
    }
}
