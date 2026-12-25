using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Media;
using static SteelsFab.CadCam.Shared.Core.CanvasContour;

namespace SteelsFab.CadCam.CAM.Rendering
{
    internal class ToolPathGeometryDrawingObjects
    {
        [CompilerGenerated]
        private IReadOnlyList<IDrawObject> list_0;

        [CompilerGenerated]
        private IReadOnlyList<IDrawObject> list_1;

        [CompilerGenerated]
        private IReadOnlyList<IDrawObject> list_2;

        [CompilerGenerated]
        private IReadOnlyList<IDrawObject> list_3;

        [CompilerGenerated]
        private IReadOnlyList<IDrawObject> list_4;

        [CompilerGenerated]
        private IReadOnlyList<IDrawObject> list_5;

        public IReadOnlyList<IDrawObject> ToolPathGeometry
        {
            [CompilerGenerated]
            get => list_0;
            [CompilerGenerated]
            set
            {
                list_0 = value;
                screenPaths = null;
            }
        }

        public IReadOnlyList<IDrawObject> LeadInDrawObjects
        {
            [CompilerGenerated]
            get => list_1;
            [CompilerGenerated]
            set
            {
                list_1 = value;
                screenPaths = null;
            }
        }

        public IReadOnlyList<IDrawObject> LeadOutDrawObjects
        {
            [CompilerGenerated]
            get => list_2;
            [CompilerGenerated]
            set
            {
                list_2 = value;
                screenPaths = null;
            }
        }

        public IReadOnlyList<IDrawObject> PiercingHoleDrawObjects
        {
            [CompilerGenerated]
            get => list_3;
            [CompilerGenerated]
            set
            {
                list_3 = value;
                screenPaths = null;
            }
        }

        public IReadOnlyList<IDrawObject> BevelPiercingHoleDrawObjects
        {
            [CompilerGenerated]
            get => list_4;
            [CompilerGenerated]
            set
            {
                list_4 = value;
                screenPaths = null;
            }
        }

        public IReadOnlyList<IDrawObject> ZeroLeadInPiercingHoleDrawObjects
        {
            [CompilerGenerated]
            get => list_5;
            [CompilerGenerated]
            set
            {
                list_5 = value;
                screenPaths = null;
            }
        }

        public ToolPathGeometryDrawingObjects()
        {
            list_0 = [];
            list_1 = [];
            list_2 = [];
            list_3 = [];
            list_4 = [];
            list_5 = [];
        }

        private ScreenPaths? screenPaths;

        internal void DrawScreen(CanvasRenderTarget target, DisplayColors colors, float strokeWidth, double leadThickness)
        {
            screenPaths ??= new ScreenPaths(this);
            float leadWidth = leadThickness > 0 ? (float)leadThickness * strokeWidth : strokeWidth;
            double margin = (5 * (Math.Max(leadWidth, 2 * strokeWidth) + (2 * strokeWidth))) + strokeWidth;
            Matrix view = target.ViewTransform;
            if (screenPaths.Bounds is not { } bounds)
            {
                return;
            }

            target.DrawAvaloniaLayer(bounds.Inflate(margin), DrawPaths);

            void DrawPaths(DrawingContext context)
            {
                Draw(context, screenPaths.ZeroHoles, colors.GetBrush(colors.ZeroPiercingHoleColor), null);
                Draw(context, screenPaths.Holes, colors.GetBrush(colors.PiercingHoleColor), null);
                Draw(context, screenPaths.BevelHoles, colors.GetBrush(colors.BevelPiercingHoleColor), null);
                DrawStrokes(context, screenPaths.Travel, colors.ToolPathColor, strokeWidth);
                DrawStrokes(context, screenPaths.LeadIn, colors.LeadInColor, leadWidth);
                DrawStrokes(context, screenPaths.LeadOut, colors.LeadOutColor, leadWidth);
            }

            void DrawStrokes(DrawingContext context, GeometryGroup[] groups, Color color, double width)
            {
                if (groups.Length == 0)
                {
                    return;
                }

                if (colors.GetStrokeCasing(color) is { } casing)
                {
                    width = Math.Max(width, 2 * strokeWidth);
                    Draw(context, groups, null, new Pen(casing, width + (2 * strokeWidth)));
                }

                Pen pen = new(colors.GetBrush(color), width);
                if (color.A == byte.MaxValue)
                {
                    Draw(context, groups, null, pen);
                    return;
                }
                foreach (GeometryGroup group in groups)
                {
                    if (target.IntersectsViewport(group.Bounds.Inflate(margin), view))
                    {
                        Draw(context, group.Children, null, pen);
                    }
                }
            }

            void Draw(DrawingContext context, IEnumerable<Geometry> geometries, IBrush? fill, IPen? pen)
            {
                foreach (Geometry geometry in geometries)
                {
                    if (target.IntersectsViewport(geometry.Bounds.Inflate(margin), view))
                    {
                        context.DrawGeometry(fill, pen, geometry);
                    }
                }
            }
        }

        // ToolPath replaces these generated objects whenever the drawing becomes dirty.
        private sealed class ScreenPaths
        {
            internal readonly Geometry[] ZeroHoles;
            internal readonly Geometry[] Holes;
            internal readonly Geometry[] BevelHoles;
            internal readonly GeometryGroup[] Travel;
            internal readonly GeometryGroup[] LeadIn;
            internal readonly GeometryGroup[] LeadOut;
            internal readonly Rect? Bounds;

            internal ScreenPaths(ToolPathGeometryDrawingObjects source)
            {
                ZeroHoles = HolesFor(source.ZeroLeadInPiercingHoleDrawObjects);
                Holes = HolesFor(source.PiercingHoleDrawObjects);
                BevelHoles = HolesFor(source.BevelPiercingHoleDrawObjects);
                Travel = StrokesFor(source.ToolPathGeometry);
                LeadIn = StrokesFor(source.LeadInDrawObjects);
                LeadOut = StrokesFor(source.LeadOutDrawObjects);
                Rect? bounds = null;
                foreach (Geometry[] batch in new Geometry[][] { ZeroHoles, Holes, BevelHoles, Travel, LeadIn, LeadOut })
                {
                    foreach (Geometry geometry in batch)
                    {
                        bounds = bounds?.Union(geometry.Bounds) ?? geometry.Bounds;
                    }
                }
                Bounds = bounds;
            }

            private static Geometry[] HolesFor(IEnumerable<IDrawObject> items)
            {
                return [.. items.Cast<CircleTool>().Select(hole => DescribeCircle(hole.CircleParam).CreateGeometry())];
            }

            private static GeometryGroup[] StrokesFor(IReadOnlyList<IDrawObject> items)
            {
                const int batchSize = 128;
                GeometryGroup[] groups = new GeometryGroup[(items.Count + batchSize - 1) / batchSize];
                for (int i = 0; i < groups.Length; i++)
                {
                    GeometryGroup group = new();
                    int end = Math.Min(items.Count, (i + 1) * batchSize);
                    for (int j = i * batchSize; j < end; j++)
                    {
                        group.Children.Add(CreateToolPathGeometry(items[j], retainFigures: false));
                    }

                    groups[i] = group;
                }
                return groups;
            }
        }

        internal DrawingGroup CreateDrawing(DisplayColors colors, float strokeWidth, double leadThickness, bool retainFigures = false)
        {
            float leadWidth = leadThickness > 0.0 ? (float)leadThickness * strokeWidth : strokeWidth;
            DrawingGroup drawing = new();

            AddPiercingHoles(ZeroLeadInPiercingHoleDrawObjects, colors.ZeroPiercingHoleColor);
            AddPiercingHoles(PiercingHoleDrawObjects, colors.PiercingHoleColor);
            AddPiercingHoles(BevelPiercingHoleDrawObjects, colors.BevelPiercingHoleColor);
            AddStrokes(ToolPathGeometry, colors.ToolPathColor, strokeWidth);
            AddStrokes(LeadInDrawObjects, colors.LeadInColor, leadWidth);
            AddStrokes(LeadOutDrawObjects, colors.LeadOutColor, leadWidth);
            return drawing;

            void AddPiercingHoles(IReadOnlyList<IDrawObject> objects, Color color)
            {
                if (objects.Count == 0)
                {
                    return;
                }

                IBrush fill = colors.GetBrush(color);
                foreach (CircleTool hole in objects.Cast<CircleTool>())
                {
                    AddGeometry(fill, null, DescribeCircle(hole.CircleParam).CreateGeometry(retainFigures));
                }
            }

            void AddStrokes(IReadOnlyList<IDrawObject> objects, Color color, float width)
            {
                if (objects.Count == 0)
                {
                    return;
                }

                Geometry[] paths = [.. objects.Select(item => CreateToolPathGeometry(item, retainFigures))];
                if (colors.GetStrokeCasing(color) is { } casing)
                {
                    width = Math.Max(width, 2f * strokeWidth);
                    Pen casingPen = new(casing, width + (2f * strokeWidth));
                    foreach (Geometry path in paths)
                    {
                        AddGeometry(null, casingPen, path);
                    }
                }
                Pen pen = new(colors.GetBrush(color), width);
                foreach (Geometry path in paths)
                {
                    AddGeometry(null, pen, path);
                }
            }

            void AddGeometry(IBrush? brush, IPen? pen, Geometry geometry)
            {
                drawing.Children.Add(new GeometryDrawing { Brush = brush, Pen = pen, Geometry = geometry });
            }
        }

        private static Geometry CreateToolPathGeometry(IDrawObject item, bool retainFigures)
        {
            return item is LineTool line
                ? new LineGeometry(ToContourPoint(line.LineParam.StartPoint), ToContourPoint(line.LineParam.EndPoint))
                : DescribeArc(((ArcTool)item).ArcParam).CreateGeometry(retainFigures);
        }
    }
}
