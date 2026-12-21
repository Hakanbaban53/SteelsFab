using System;
using System.Collections.Generic;
using System.Globalization;
using netDxf;
using netDxf.Entities;
using DXFLibrary;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal sealed class SolidHatch(List<List<HatchBoundaryPath.Edge>> paths, double normalZ, int edgeCount) : Entity
    {
        internal List<List<HatchBoundaryPath.Edge>> Paths { get; } = paths;
        internal double NormalZ { get; } = normalZ;
        internal int EdgeCount { get; } = edgeCount;

        internal static Entity Read(Reader reader, int sourceLine)
        {
            const int maximumEdges = 100_000;
            int remaining = maximumEdges;
            try
            {
                bool solid = false;
                double normalX = 0, normalY = 0, normalZ = 1, elevation = 0;
                while (reader.CurrentLineString != "91")
                {
                    switch (reader.CurrentLineString)
                    {
                        case "70": solid = ReadInt(70) == 1; break;
                        case "30": elevation = ReadDouble(30); break;
                        case "210": normalX = ReadDouble(210); break;
                        case "220": normalY = ReadDouble(220); break;
                        case "230": normalZ = ReadDouble(230); break;
                        default: Advance(); break;
                    }
                }
                if (!solid || elevation != 0 || normalX != 0 || normalY != 0 || normalZ == 0)
                {
                    throw new FormatException();
                }

                int pathCount = ReadCount(91, maximumEdges);
                List<List<HatchBoundaryPath.Edge>> paths = [];
                for (int index = 0; index < pathCount; index++)
                {
                    int pathType = ReadInt(92);
                    List<HatchBoundaryPath.Edge> path = (pathType & 2) != 0 ? ReadPolyline() : ReadEdges();
                    paths.Add(path);
                    if (reader.CurrentLineString == "97")
                    {
                        int sources = ReadInt(97);
                        if (sources is < 0 or > maximumEdges)
                        {
                            throw new FormatException();
                        }

                        for (int source = 0; source < sources; source++)
                        {
                            _ = ReadValue(330);
                        }
                    }
                }

                while (!reader.IsStartElement())
                {
                    switch (reader.CurrentLineString)
                    {
                        case "75":
                            if (ReadInt(75) != 0)
                            {
                                throw new FormatException();
                            }

                            break;
                        case "450":
                            if (ReadInt(450) != 0)
                            {
                                throw new FormatException();
                            }

                            break;
                        case "92":
                            throw new FormatException();
                        default:
                            Advance();
                            break;
                    }
                }
                return new SolidHatch(paths, normalZ, maximumEdges - remaining);
            }
            catch (FormatException)
            {
                while (!reader.IsStartElement())
                {
                    Advance();
                }

                return new UnsupportedEntity("HATCH", sourceLine);
            }

            List<HatchBoundaryPath.Edge> ReadPolyline()
            {
                bool hasBulges = ReadFlag(72);
                if (!ReadFlag(73))
                {
                    throw new FormatException();
                }

                int count = ReadCount(93, remaining);
                if (count < 2)
                {
                    throw new FormatException();
                }

                remaining -= count;
                Vector3[] vertices = new Vector3[count];
                for (int vertex = 0; vertex < count; vertex++)
                {
                    Vector2 point = ReadPoint(10, 20);
                    double bulge = hasBulges && reader.CurrentLineString == "42" ? ReadDouble(42) : 0;
                    vertices[vertex] = new Vector3(point.X, point.Y, bulge);
                }
                return [new HatchBoundaryPath.Polyline { Vertexes = vertices, IsClosed = true }];
            }

            List<HatchBoundaryPath.Edge> ReadEdges()
            {
                int count = ReadCount(93, remaining);
                remaining -= count;
                List<HatchBoundaryPath.Edge> edges = [];
                for (int index = 0; index < count; index++)
                {
                    edges.Add(ReadInt(72) switch
                    {
                        1 => new HatchBoundaryPath.Line { Start = ReadPoint(10, 20), End = ReadPoint(11, 21) },
                        2 => new HatchBoundaryPath.Arc
                        {
                            Center = ReadPoint(10, 20),
                            Radius = ReadPositive(40),
                            StartAngle = ReadDouble(50),
                            EndAngle = ReadDouble(51),
                            IsCounterclockwise = ReadFlag(73)
                        },
                        3 => new HatchBoundaryPath.Ellipse
                        {
                            Center = ReadPoint(10, 20),
                            EndMajorAxis = ReadPoint(11, 21),
                            MinorRatio = ReadPositive(40, 1),
                            StartAngle = ReadDouble(50),
                            EndAngle = ReadDouble(51),
                            IsCounterclockwise = ReadFlag(73)
                        },
                        _ => throw new FormatException()
                    });
                }
                return edges;
            }

            bool ReadFlag(int group)
            {
                return ReadInt(group) switch
                {
                    0 => false,
                    1 => true,
                    _ => throw new FormatException()
                };
            }

            Vector2 ReadPoint(int xCode, int yCode)
            {
                return new(ReadDouble(xCode), ReadDouble(yCode));
            }

            int ReadCount(int group, int maximum)
            {
                int count = ReadInt(group);
                return count > 0 && count <= maximum ? count : throw new FormatException();
            }

            double ReadPositive(int group, double maximum = double.PositiveInfinity)
            {
                double number = ReadDouble(group);
                return number > 0 && number <= maximum ? number : throw new FormatException();
            }

            int ReadInt(int group)
            {
                return int.TryParse(ReadValue(group), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                ? value : throw new FormatException();
            }

            double ReadDouble(int group)
            {
                string value = ReadValue(group);
                return Reader.TryReadDouble(value, out double number) && double.IsFinite(number) ? number : throw new FormatException();
            }

            string ReadValue(int group)
            {
                if (reader.CurrentLineString != group.ToString(CultureInfo.InvariantCulture))
                {
                    throw new FormatException();
                }

                string value = reader.NextLineString;
                Advance();
                return value;
            }

            void Advance()
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                if (reader.IsStartElement())
                {
                    throw new FormatException();
                }

                reader.IncreaseCurrentLineNumberBy2();
            }
        }
    }
}
