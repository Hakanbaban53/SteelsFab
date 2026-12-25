using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Skia;
using SkiaSharp;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class TextHelper
    {
        internal static CadFont DefaultFont()
        {
            string family = IsStyleAvailable(CadFont.DefaultFamily, CadFontStyle.Regular)
                ? CadFont.DefaultFamily : FontManager.Current.DefaultFontFamily.Name;
            return new CadFont(family, 10f);
        }

        internal static List<string> SystemFontNames(string selectedFamily)
        {
            List<string> names = [.. FontManager.Current.SystemFonts.Select(family => family.Name).Where(name => !string.IsNullOrWhiteSpace(name))];
            if (!string.IsNullOrWhiteSpace(selectedFamily) && !names.Contains(selectedFamily))
            {
                names.Add(selectedFamily);
            }

            return names;
        }

        internal static bool IsStyleAvailable(string familyName, CadFontStyle style)
        {
            if (string.IsNullOrEmpty(familyName))
            {
                return false;
            }

            FontStyle slant = (style & CadFontStyle.Italic) != 0 ? FontStyle.Italic : FontStyle.Normal;
            FontWeight weight = (style & CadFontStyle.Bold) != 0 ? FontWeight.Bold : FontWeight.Normal;
            return FontManager.Current.SystemFonts.TryGetGlyphTypeface(familyName, slant, weight, FontStretch.Normal, out GlyphTypeface? face)
                && string.Equals(face.FamilyName, familyName, StringComparison.OrdinalIgnoreCase)
                && face.Style == slant
                && face.Weight == weight
                && face.FontSimulations == FontSimulations.None;
        }

        internal static SKPath GetOutline(string? text, string family, double size, CadFontStyle style)
        {
            using SKPath path = new();
            if (string.IsNullOrWhiteSpace(text) || !double.IsFinite(size) || size <= 0)
            {
                return new SKPath();
            }

            FontStyle slant = style == CadFontStyle.Italic ? FontStyle.Italic : FontStyle.Normal;
            FontWeight weight = style == CadFontStyle.Bold ? FontWeight.Bold : FontWeight.Normal;
            FormattedText formatted = new(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface(new FontFamily(family), slant, weight), size, Brushes.Black);
            if (style == CadFontStyle.Underline)
            {
                formatted.SetTextDecorations(TextDecorations.Underline);
            }
            else if (style == CadFontStyle.Strikeout)
            {
                formatted.SetTextDecorations(TextDecorations.Strikethrough);
            }

            DrawingGroup drawing = new();
            using (DrawingContext context = drawing.Open())
            {
                context.DrawText(formatted, default);
            }

            AddDrawing(drawing, Matrix.Identity);
            return path.Simplify() ?? new SKPath(path);

            void AddDrawing(Drawing item, Matrix transform)
            {
                switch (item)
                {
                    case DrawingGroup group:
                        Matrix matrix = (group.Transform?.Value ?? Matrix.Identity) * transform;
                        foreach (Drawing child in group.Children)
                        {
                            AddDrawing(child, matrix);
                        }

                        break;
                    case GlyphRunDrawing { GlyphRun: { } run }:
                        AddGlyphs(run, transform);
                        break;
                    case GeometryDrawing { Geometry: { } geometry, Pen: { } pen }:
                        Rect bounds = geometry.GetRenderBounds(pen);
                        using (SKPath decoration = new())
                        {
                            decoration.AddRect(new SKRect((float)bounds.Left, (float)bounds.Top, (float)bounds.Right, (float)bounds.Bottom));
                            decoration.Transform(transform.ToSKMatrix());
                            path.AddPath(decoration);
                        }
                        break;
                    default:
                        break;
                }
            }

            void AddGlyphs(GlyphRun run, Matrix transform)
            {
                GlyphTypeface face = run.GlyphTypeface;
                using SKFontStyle fontStyle = new((int)face.Weight, (int)face.Stretch, face.Style.ToSkia());
                using SKTypeface typeface = SKFontManager.Default.MatchFamily(face.FamilyName, fontStyle);
                using SKFont font = new(typeface ?? SKTypeface.Default, (float)run.FontRenderingEmSize)
                {
                    Hinting = SKFontHinting.None,
                    LinearMetrics = true,
                    Embolden = face.FontSimulations.HasFlag(FontSimulations.Bold),
                    SkewX = face.FontSimulations.HasFlag(FontSimulations.Oblique) ? -0.3f : 0
                };
                double x = run.BaselineOrigin.X;
                foreach (GlyphInfo glyph in run.GlyphInfos)
                {
                    using SKPath outline = font.GetGlyphPath(glyph.GlyphIndex);
                    if (outline is { IsEmpty: false })
                    {
                        Vector offset = glyph.GlyphOffset;
                        outline.Transform((Matrix.CreateTranslation(x + offset.X, run.BaselineOrigin.Y + offset.Y) * transform).ToSKMatrix());
                        path.AddPath(outline);
                    }
                    x += glyph.GlyphAdvance;
                }
            }
        }

        internal static List<List<Point>> FlattenOutline(SKPath path, Matrix transform, double tolerance = 0.001)
        {
            List<List<Point>> contours = [];
            List<Point>? contour = null;
            using SKPath.RawIterator iterator = path.CreateRawIterator();
            Span<SKPoint> points = stackalloc SKPoint[4];
            SKPathVerb verb;
            while ((verb = iterator.Next(points)) != SKPathVerb.Done)
            {
                switch (verb)
                {
                    case SKPathVerb.Move:
                        FinishContour();
                        contour = [Convert(points[0])];
                        break;
                    case SKPathVerb.Line:
                        (contour ?? throw new UnreachableException("contour has no value.")).Add(Convert(points[1]));
                        break;
                    case SKPathVerb.Quad:
                        AddQuadratic(points[0], points[1], points[2]);
                        break;
                    case SKPathVerb.Conic:
                        SKPoint[] quads = SKPath.ConvertConicToQuads(points[0], points[1], points[2], iterator.ConicWeight(), 4);
                        for (int i = 0; i + 2 < quads.Length; i += 2)
                        {
                            AddQuadratic(quads[i], quads[i + 1], quads[i + 2]);
                        }

                        break;
                    case SKPathVerb.Cubic:
                        AddCurve(Convert(points[0]), Convert(points[1]), Convert(points[2]), Convert(points[3]), 0);
                        break;
                    case SKPathVerb.Close:
                        FinishContour();
                        break;
                    case SKPathVerb.Done:
                    default:
                        break;
                }
            }
            FinishContour();
            return contours;

            Point Convert(SKPoint point)
            {
                return transform.Transform(new Point(point.X, point.Y));
            }

            void FinishContour()
            {
                if (contour is { Count: > 2 })
                {
                    if (contour[0] != contour[^1])
                    {
                        contour.Add(contour[0]);
                    }

                    contours.Add(contour);
                }
                contour = null;
            }

            void AddQuadratic(SKPoint a, SKPoint b, SKPoint c)
            {
                Point start = Convert(a);
                Point middle = Convert(b);
                Point end = Convert(c);
                AddCurve(start, start + ((middle - start) * (2.0 / 3.0)), end + ((middle - end) * (2.0 / 3.0)), end, 0);
            }

            void AddCurve(Point a, Point b, Point c, Point d, int depth)
            {
                if (depth == 16 || (DistanceToChord(b, a, d) <= tolerance && DistanceToChord(c, a, d) <= tolerance))
                {
                    (contour ?? throw new UnreachableException("contour has no value.")).Add(d);
                    return;
                }

                Point ab = a + ((b - a) / 2);
                Point bc = b + ((c - b) / 2);
                Point cd = c + ((d - c) / 2);
                Point left = ab + ((bc - ab) / 2);
                Point right = bc + ((cd - bc) / 2);
                Point middle = left + ((right - left) / 2);
                AddCurve(a, ab, left, middle, depth + 1);
                AddCurve(middle, right, cd, d, depth + 1);
            }

            static double DistanceToChord(Point point, Point start, Point end)
            {
                Point chord = end - start;
                Point offset = point - start;
                double squaredLength = (chord.X * chord.X) + (chord.Y * chord.Y);
                double fraction = squaredLength == 0 ? 0 : Math.Clamp(((offset.X * chord.X) + (offset.Y * chord.Y)) / squaredLength, 0, 1);
                Point distance = offset - (chord * fraction);
                return double.Hypot(distance.X, distance.Y);
            }
        }
    }
}
