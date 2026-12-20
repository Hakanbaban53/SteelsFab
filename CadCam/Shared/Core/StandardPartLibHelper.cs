using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.Command;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam
{
    public partial class StandardPartLibHelper
    {
        public static string Stdpartpath = ApplicationPaths.StandardPartsDirectory;

        internal static IEnumerable<string> EnumeratePartFiles(string directory) =>
            Directory.EnumerateFiles(directory)
                .Where(path => Path.GetExtension(path).Equals(".cca", StringComparison.OrdinalIgnoreCase));

        public static List<IDrawObject> ReadStandradPart(string fileName)
        {
            PartLibShape partLibShape = DeserializePart(fileName);
            return GetCamShapeOfPartLibShape(partLibShape);
        }

        public static List<IDrawObject> GetCamShapeOfPartLibShape(PartLibShape partLibShape)
        {
            try
            {
                return Evaluate(partLibShape).Select(segment =>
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
                        _ => throw new InvalidDataException("Unexpected standard part geometry.")
                    };
                    return ShapeFactory.CreateShape(segment.Kind, parameters);
                }).Where(shape => shape != null).ToList();
            }
            catch (Exception exception)
            {
                ExceptionHelper.LogError(exception);
                Common.ShowMessage(CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS_SAVING_FAILED"),
                    CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS"));
                return new List<IDrawObject>();
            }
        }

        public static bool SerializePart(PartLibShape shapeToSave, string filePath) =>
            SerializationHelper.ProtoSerialize(shapeToSave, filePath);

        public static PartLibShape DeserializePart(string filePath) =>
            SerializationHelper.ProtoDeserialize<PartLibShape>(filePath);
    }
}
