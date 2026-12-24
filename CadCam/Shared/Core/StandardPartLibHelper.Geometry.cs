using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal partial class StandardPartLibHelper
    {
        internal readonly struct PartContour(CommonEnums.eShape kind, UnitPoint[] points,
            double radius = 0, double startAngle = 0, double endAngle = 0)
        {
            internal CommonEnums.eShape Kind { get; } = kind;
            internal UnitPoint[] Points { get; } = points;
            internal double Radius { get; } = radius;
            internal double StartAngle { get; } = startAngle;
            internal double EndAngle { get; } = endAngle;
        }

        internal static List<PartContour> Evaluate(PartLibShape template)
        {
            List<PartContour> contours = [];
            foreach (PartLibObject item in template.LibObjects)
            {
                double Value(string name)
                {
                    return Resolve(template, item.GetParamByName(name).Value);
                }

                UnitPoint Point(string x, string y)
                {
                    return new(Value(x), Value(y));
                }

                switch (item.Type.ToUpperInvariant())
                {
                    case "LINE":
                        contours.Add(Line(Point("x1", "y1"), Point("x2", "y2")));
                        break;
                    case "CIRCLE":
                        AddCircle(contours, Point("xcenter", "ycenter"), Value("diameter") / 2);
                        break;
                    case "ARC":
                        double radius = Value("radius");
                        if (!radius.EqualsInPrecision4(0))
                        {
                            contours.Add(Arc(Point("x", "y"), radius, Value("sa"), Value("ea")));
                        }

                        break;
                    case "RECTANGLE":
                        UnitPoint corner = Point("x", "y");
                        double width = Value("width");
                        double height = Value("height");
                        contours.Add(new PartContour(CommonEnums.eShape.Rectangle, [corner, corner + new UnitPoint(width, 0),
                            corner + new UnitPoint(width, height), corner + new UnitPoint(0, height)]));
                        break;
                    case "POLYLINE":
                        contours.Add(Polyline(template, item));
                        break;
                    case "CIRCLEONORBIT":
                        AddOrbit(contours, Point("xcenter", "ycenter"), Value("orbitdiameter") / 2,
                            Value("diameter") / 2, Convert.ToInt32(Value("circles repeat")));
                        break;
                    case "CIRCLEATRECTANGLECORNER":
                        AddCornerCircles(contours, Point("xcenter", "ycenter"), Value("width"), Value("height"), Value("diameter") / 2);
                        break;
                    case "RECTWITHCONCAVECORNERS":
                    case "RECTWITHROUNDCORNERS":
                        AddCornerArcs(contours, Value("width"), Value("height"), Value("radius"),
                            Convert.ToInt32(Value("count") % 4), item.Type.Equals("rectwithconcavecorners", StringComparison.OrdinalIgnoreCase));
                        break;
                    case "PLUSSYMBOL":
                        AddCross(contours, Value("W1"), Value("W2"), Value("L1"), Value("L2"));
                        break;
                    case "SHAPE22":
                        AddHexagon(contours, Value("length"));
                        break;
                    case "SHAPE23":
                        AddAlternatingArcs(contours, Value("diameter") / 2, Value("W1"), Value("W2"), Value("L1"), Value("L2"));
                        break;
                    case "SHAPE24":
                        AddNotchedRectangle(contours, Value("W1"), Value("W2"), Value("L1"), Value("L2"));
                        break;
                    case "SHAPE25":
                        AddRoundedSlot(contours, Value("length"), Value("width"), Value("radius"));
                        break;
                    default:
                        throw new InvalidDataException($"Unknown standard part geometry: {item.Type}.");
                }
            }

            return contours.Count == 0 || contours.Any(contour => contour.Points.Any(point => !IsFinite(point.XWhole) || !IsFinite(point.YWhole))
                || !IsFinite(contour.Radius) || contour.Radius < 0)
                ? throw new InvalidDataException("The standard part dimensions do not define valid geometry.")
                : contours;
        }

        private static PartContour Line(UnitPoint start, UnitPoint end)
        {
            return new(CommonEnums.eShape.Line, [start, end]);
        }

        private static PartContour Arc(UnitPoint center, double radius, double start, double end)
        {
            return new(CommonEnums.eShape.Arc, [center], radius, start, end);
        }

        private static void AddCircle(List<PartContour> contours, UnitPoint center, double radius)
        {
            if (!radius.EqualsInPrecision4(0))
            {
                contours.Add(new PartContour(CommonEnums.eShape.Circle, [center], radius));
            }
        }

        private static PartContour Polyline(PartLibShape template, PartLibObject item)
        {
            if (item.Parameters.Count < 6 || item.Parameters.Count % 2 != 0)
            {
                throw new InvalidDataException("The standard part polyline has incomplete coordinates.");
            }

            List<UnitPoint> points = [];
            UnitPoint position = new(0, 0);
            for (int i = 0; i < item.Parameters.Count; i += 2)
            {
                position += new UnitPoint(Resolve(template, item.Parameters[i].Value), Resolve(template, item.Parameters[i + 1].Value));
                points.Add(position);
            }
            points.Add(points[0]);
            return new PartContour(CommonEnums.eShape.PolyLine, [.. points]);
        }

        private static void AddOrbit(List<PartContour> contours, UnitPoint center, double orbit, double radius, int count)
        {
            for (int i = 0; i < count; i++)
            {
                AddCircle(contours, CircleHelper.PointOnCircle(center, orbit, 360.0 / count * i, true), radius);
            }
        }

        private static void AddCornerCircles(List<PartContour> contours, UnitPoint position, double width, double height, double radius)
        {
            AddCircle(contours, new UnitPoint(width - position.X, position.Y), radius);
            AddCircle(contours, position, radius);
            AddCircle(contours, new UnitPoint(position.X, height - position.Y), radius);
            AddCircle(contours, new UnitPoint(width - position.X, height - position.Y), radius);
        }

        private static void AddCornerArcs(List<PartContour> contours, double width, double height, double radius, int count, bool concave)
        {
            count = count == 0 ? 4 : count;
            UnitPoint[] corners = concave
                ? [new(0, 0), new(width, 0), new(width, height), new(0, height)]
                : [new(width, 0), new(0, 0), new(0, height), new(width, height)];
            UnitPoint[] centers = concave ? corners
                : [new(width - radius, radius), new(radius, radius), new(radius, height - radius), new(width - radius, height - radius)];
            double[] angles = concave ? [0, 90, 180, 270] : [270, 180, 90, 0];
            for (int i = 0; i < count; i++)
            {
                contours.Add(Arc(centers[i], radius, angles[i], (angles[i] + 90) % 360));
            }

            for (int i = 0; i < 4; i++)
            {
                int next = (i + 1) % 4;
                UnitPoint direction = (corners[next] - corners[i]) * (1 / (i % 2 == 0 ? width : height));
                UnitPoint start = i < count ? corners[i] + (direction * radius) : corners[i];
                UnitPoint end = next < count ? corners[next] - (direction * radius) : corners[next];
                contours.Add(Line(start, end));
            }
        }

        private static void AddCross(List<PartContour> contours, double width, double armWidth, double length, double armLength)
        {
            double left = (length / 2) - (armLength / 2);
            double right = (length / 2) + (armLength / 2);
            double bottom = (width / 2) - (armWidth / 2);
            double top = (width / 2) + (armWidth / 2);
            AddEdges(contours, [new(left, 0), new(right, 0), new(right, bottom), new(length, bottom), new(length, top),
                new(right, top), new(right, width), new(left, width), new(left, top), new(0, top), new(0, bottom), new(left, bottom), new(left, 0)]);
        }

        private static void AddHexagon(List<PartContour> contours, double side)
        {
            UnitPoint previous = new(0, 0);
            for (int i = 0; i < 6; i++)
            {
                UnitPoint next = Endpoint(previous, 60 * i, side);
                contours.Add(Line(previous, next));
                previous = next;
            }
        }

        private static void AddAlternatingArcs(List<PartContour> contours, double bore, double outside, double inside,
            double outsideAngle, double insideAngle)
        {
            UnitPoint center = new(outside, outside);
            AddCircle(contours, center, bore);
            UnitPoint first = UnitPoint.Empty;
            UnitPoint previous = UnitPoint.Empty;
            for (int i = 0; i < 16; i++)
            {
                bool outer = i % 2 == 0;
                double radius = outer ? outside : inside;
                double halfAngle = (outer ? outsideAngle : insideAngle) / 2;
                double start = (i * 22.5) - halfAngle;
                double end = (i * 22.5) + halfAngle;
                UnitPoint point = CircleHelper.PointOnCircle(center, radius, start, true);
                if (i == 0)
                {
                    first = point;
                }
                else
                {
                    contours.Add(Line(previous, point));
                }

                contours.Add(Arc(center, radius, start, end));
                previous = CircleHelper.PointOnCircle(center, radius, end, true);
            }
            contours.Add(Line(previous, first));
        }

        private static void AddNotchedRectangle(List<PartContour> contours, double width, double recess, double length, double shoulder)
        {
            double right = length - shoulder;
            double left = right - (length - (shoulder * 2));
            AddEdges(contours, [new(0, 0), new(length, 0), new(length, width), new(right, width), new(right, width - recess),
                new(left, width - recess), new(left, width), new(0, width), new(0, 0)]);
        }

        private static void AddRoundedSlot(List<PartContour> contours, double length, double width, double radius)
        {
            double halfWidth = width / 2;
            if (radius < halfWidth || radius.EqualsInPrecision4(0))
            {
                throw new InvalidDataException("The end radius must be at least half the slot width.");
            }

            double centerX = length - halfWidth;
            contours.Add(Arc(new UnitPoint(centerX, halfWidth), halfWidth, 270, 90));
            UnitPoint start = new(halfWidth, width);
            contours.Add(Line(start, new UnitPoint(centerX, width)));
            contours.Add(Line(new UnitPoint(halfWidth, 0), new UnitPoint(centerX, 0)));
            UnitPoint end = Endpoint(start, 270, width);
            double angle = LineHelper.LineAngle(start, end);
            double halfChord = PointHelper.Distance(start, end) / 2;
            double offset = Math.Sqrt(Math.Pow(radius, 2) - Math.Pow(halfChord, 2));
            UnitPoint midpoint = LineHelper.LineMidpoint(start, end);
            UnitPoint candidate = Endpoint(Endpoint(midpoint, angle + 90, offset), angle + 90, radius);
            if (HitUtil.GetDirection([start, candidate, end]) != CommonEnums.eRotationDirection.CCW)
            {
                candidate = Endpoint(Endpoint(midpoint, angle - 90, offset), angle - 90, radius);
            }

            contours.Add(new PartContour(CommonEnums.eShape.Arc3, [start, candidate, end]));
        }

        private static void AddEdges(List<PartContour> contours, UnitPoint[] vertices)
        {
            for (int i = 1; i < vertices.Length; i++)
            {
                contours.Add(Line(vertices[i - 1], vertices[i]));
            }
        }

        private static UnitPoint Endpoint(UnitPoint from, double angle, double length)
        {
            return HitUtil.LineEndpointFloating(from, ConversionHelper.DegressToRadians(angle), length, false);
        }

        private static double Resolve(PartLibShape template, string name, int depth = 0)
        {
            if (depth > template.Blocks.Count)
            {
                throw new InvalidDataException("The standard part template contains a circular dimension formula.");
            }

            PartLibShapeBlock block = template.Blocks.FirstOrDefault(value => string.Equals(value.BlockName, name, StringComparison.OrdinalIgnoreCase)) ?? throw new InvalidDataException($"Missing standard part formula: {name}.");
            List<string> parameters = block.BlockParameters;
            double At(int index)
            {
                return Resolve(template, parameters[index], depth + 1);
            }

            UnitPoint Center()
            {
                return new(At(0), At(1));
            }

            return block.BlockFunction.ToUpperInvariant() switch
            {
                "" => ReadNumber(parameters[0]),
                "INPUT" => ReadNumber(template.Inputs.First(input => string.Equals(input.InputName, parameters[0], StringComparison.OrdinalIgnoreCase)).InputValue),
                "ADD" => parameters.Sum(parameter => Resolve(template, parameter, depth + 1)),
                "SUBTRACT" => At(0) - parameters.Skip(1).Sum(parameter => Resolve(template, parameter, depth + 1)),
                "GETLINEMIDPOINT" => At(0) / 2,
                "GETREMANINGANGLE" => 360 - At(0),
                "GETXONCIRCLE" => CircleHelper.PointOnCircle(Center(), At(2), At(3), true).XWhole,
                "GETYONCIRCLE" => CircleHelper.PointOnCircle(Center(), At(2), At(3), true).YWhole,
                "GETXTANGENTPOINTONCIRCLE" => Tangent(Center(), At(2), new UnitPoint(At(3), At(4))).XWhole,
                "GETYTANGENTPOINTONCIRCLE" => Tangent(Center(), At(2), new UnitPoint(At(3), At(4))).YWhole,
                "GETTANGENTANGLEONCIRCLE" => TangentAngle(Center(), At(2), new UnitPoint(At(3), At(4))),
                "GETXINTERSECTIONOFLINES" => Intersection(Center(), At(2), new UnitPoint(At(3), At(4)), At(5)).XWhole,
                "GETYINTERSECTIONOFLINES" => Intersection(Center(), At(2), new UnitPoint(At(3), At(4)), At(5)).YWhole,
                _ => throw new InvalidDataException($"Unknown standard part formula: {block.BlockFunction}.")
            };
        }

        public static bool TryReadDimension(string text, out double number)
        {
            if (text != null && text.Contains(',', StringComparison.Ordinal) && text.IndexOf('.', StringComparison.Ordinal) < 0)
            {
                text = text.Replace(',', '.');
            }

            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number) && IsFinite(number);
        }

        private static double ReadNumber(string text)
        {
            return TryReadDimension(text, out double value) ? value
            : throw new FormatException($"Invalid standard part dimension: {text}.");
        }

        private static bool IsFinite(double number)
        {
            return !double.IsNaN(number) && !double.IsInfinity(number);
        }

        private static UnitPoint Tangent(UnitPoint center, double radius, UnitPoint point)
        {
            UnitPoint midpoint = LineHelper.LineMidpoint(point, center);
            double distance = PointHelper.Distance(midpoint, center);
            double x1 = 0, y1 = 0, x2 = 0, y2 = 0;
            int result = CircleHelper.CircleCirlceIntersection(center.X, center.Y, radius, midpoint.X, midpoint.Y, distance,
                ref x1, ref y1, ref x2, ref y2);
            return result == 0 ? UnitPoint.Empty : y1 > y2 ? new UnitPoint(x1, y1) : new UnitPoint(x2, y2);
        }

        private static double TangentAngle(UnitPoint center, double radius, UnitPoint point)
        {
            UnitPoint tangent = Tangent(center, radius, point);
            return tangent.IsEmpty ? 0 : LineHelper.LineAngle(center, tangent);
        }

        private static UnitPoint Intersection(UnitPoint first, double leftAngle, UnitPoint second, double rightAngle)
        {
            UnitPoint result = UnitPoint.Empty;
            HitUtil.ResolveIntersectionStatus status = LineHelper.LinesIntersect(first, Endpoint(first, leftAngle % 180, 1),
                second, Endpoint(second, 180 - (rightAngle % 180), 1), ref result, true, true, true);
            return status == HitUtil.ResolveIntersectionStatus.IsIntersecting ? result : first;
        }
    }
}
