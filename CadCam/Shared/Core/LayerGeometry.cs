using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Rendering;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using netDxf;
using OperationMode = SteelsFab.CadCam.Shared.Core.CommonEnums.EOperationMode;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class LayerGeometry(CanvasRenderTarget target, ICanvas canvas, ICanvasLayer layer) : LayerGeometryBase(target, canvas, layer)
    {
        private readonly Dictionary<IDrawObject, Geometry?> geometries = [];
        private readonly CanvasOperationPaths paths = new();
        private readonly Dictionary<DxfStroke, GeometryGroup> dxfPaths = [];

        private readonly record struct DxfStroke(DxfColor? Color, OperationMode Operation, bool Filled, DxfLinePattern? Pattern, double Scale, IDrawObject? Hatch);
        private readonly List<(OperationMode Mode, Geometry Geometry)> filledPoints = [];

        public override void Draw()
        {
            CanvasRenderTarget target = RenderTarget;
            float strokeWidth = RenderTarget.StrokeWidth;
            DrawScreenLayer(target, strokeWidth);
            layerToDraw.IsSelectionDirty = false;
            DrawSelection(target, strokeWidth);
        }

        internal override void DrawOnBitmap(DrawingContext context, DisplayColors colors, float strokeWidth)
        {
            if (layerToDraw.IsDirty)
            {
                UpdatePaths();
            }

            using DrawingContext.PushedState options = context.PushRenderOptions(new RenderOptions { EdgeMode = EdgeMode.Antialias });
            paths.Draw(context, strokeWidth, colors.GetBrush(colors.DrawingColor),
                colors.GetBrush(colors.MarkingColor), colors.GetBrush(colors.OpenShapeColor));
            foreach ((DxfStroke style, GeometryGroup geometry) in dxfPaths)
            {
                DrawDxfGeometry(context, colors, strokeWidth, style, geometry);
            }
        }

        public override void DeleteDrawObject(IDrawObject objectToDelete, bool createOrUpdateGeometry = true)
        {
            lock (insertRemoveLock)
            {
                _ = geometries.Remove(objectToDelete);
                if (DrawingCanvas is CadCanvas && objectToDelete is InsertTool or JoinTool)
                {
                    ArgumentNullException.ThrowIfNull(objectToDelete);
                    foreach (IDrawObject child in objectToDelete.VisibleDxfObjects())
                    {
                        _ = geometries.Remove(child);
                    }
                }
            }
        }

        public override void Clear()
        {
            lock (insertRemoveLock)
            {
                geometries.Clear();
            }

            ClearPaths();
            layerToDraw.ClearSelectedObjects();
        }

        private void ClearPaths()
        {
            paths.Clear();
            dxfPaths.Clear();
            filledPoints.Clear();
        }

        private void UpdatePaths()
        {
            ClearPaths();
            bool cad = DrawingCanvas is CadCanvas;
            foreach (IDrawObject item in layerToDraw.Objects)
            {
                if (cad && item.IsDxfHidden)
                {
                    continue;
                }

                try
                {
                    if (cad && item is InsertTool or JoinTool)
                    {
                        OperationMode? groupMode = item is JoinTool ? item.OperationMode.Mode : null;
                        foreach (IDrawObject child in item.VisibleDxfObjects())
                        {
                            AddPath(child, groupMode);
                        }

                        item.ShapeParam.SetDirty(isDirty: false);
                    }
                    else
                    {
                        AddPath(item);
                    }
                }
                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                {
                    ExceptionHelper.LogError(exception);
                }
            }
            layerToDraw.IsDirty = false;

            void AddPath(IDrawObject item, OperationMode? groupMode = null)
            {
                OperationMode mode = groupMode ?? item.OperationMode.Mode;
                GeometryGroup? group = paths.GetGroup(mode);
                bool point = item.ObjectType == CommonEnums.EShape.Point;
                if (group == null && !point)
                {
                    return;
                }

                if (!geometries.TryGetValue(item, out Geometry? geometry) || item.ShapeParam.IsDirty)
                {
                    geometry = CanvasContour.CreateGeometry(item);
                    lock (insertRemoveLock)
                    {
                        geometries[item] = geometry;
                    }

                    item.ShapeParam.SetDirty(isDirty: false);
                }
                if (geometry == null)
                {
                    return;
                }

                DxfColor? imported = item.DxfDisplayColor;
                if (imported == new DxfColor(DxfColor.DefaultIndex))
                {
                    imported = null;
                }

                DxfLinePattern? pattern = item.DxfDisplayPattern is { Segments.Length: > 0 } patterned ? patterned : null;
                if (cad && (imported.HasValue || pattern != null || item.IsDxfHatch))
                {
                    DxfStroke key = new(imported, mode, point || item.IsDxfHatch, pattern, item.DxfLinetypeScale ?? 1,
                        item.IsDxfHatch ? item : null);
                    if (!dxfPaths.TryGetValue(key, out GeometryGroup? path))
                    {
                        dxfPaths.Add(key, path = new GeometryGroup());
                    }

                    path.Children.Add(geometry);
                }
                else
                {
                    group?.Children.Add(geometry);
                    if (point)
                    {
                        filledPoints.Add((mode, geometry));
                    }
                }
            }
        }

        private void DrawScreenLayer(CanvasRenderTarget target, float strokeWidth)
        {
            if (layerToDraw.IsDirty)
            {
                UpdatePaths();
            }

            DisplayColors colors = target.DisplayBrush.DisplayColor;
            paths.DrawScreen(target, strokeWidth, colors);
            Matrix view = target.ViewTransform;
            foreach ((DxfStroke style, GeometryGroup geometry) in dxfPaths)
            {
                Rect bounds = CanvasOperationPaths.IncludeStrokeBounds(null, geometry, strokeWidth);
                if (target.IntersectsViewport(bounds, view))
                {
                    target.DrawAvaloniaLayer(bounds,
                        context => DrawDxfGeometry(context, colors, strokeWidth, style, geometry), EdgeMode.Antialias);
                }
            }
            foreach ((OperationMode mode, Geometry point) in filledPoints)
            {
                Rect bounds = CanvasOperationPaths.IncludeStrokeBounds(null, point, strokeWidth);
                if (!target.IntersectsViewport(bounds, view))
                {
                    continue;
                }

                Color color = mode switch
                {
                    OperationMode.Marking => colors.MarkingColor,
                    OperationMode.OpenShape => colors.OpenShapeColor,
                    OperationMode.Cutting
                        or OperationMode.Loop
                        or OperationMode.MicroJoint
                        or OperationMode.CommonCutConsider
                        or OperationMode.CommoncutIgnore => colors.DrawingColor,
                    _ => colors.DrawingColor
                };
                target.DrawAvaloniaLayer(bounds, context => context.DrawGeometry(colors.GetBrush(color), null, point),
                    EdgeMode.Antialias);
            }
        }

        private static void DrawDxfGeometry(DrawingContext context, DisplayColors colors, float strokeWidth,
            DxfStroke style, Geometry geometry)
        {
            Color color = style.Color switch
            {
                { Rgb: int rgb } => Color.FromRgb((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb),
                { } imported => IndexedColor(imported.Index),
                _ => style.Operation switch
                {
                    OperationMode.Marking => colors.MarkingColor,
                    OperationMode.OpenShape => colors.OpenShapeColor,
                    OperationMode.Cutting
                        or OperationMode.Loop
                        or OperationMode.MicroJoint
                        or OperationMode.CommonCutConsider
                        or OperationMode.CommoncutIgnore => colors.DrawingColor,
                    _ => colors.DrawingColor
                }
            };
            if (style.Hatch != null)
            {
                context.DrawGeometry(new SolidColorBrush(color, 0.4), null, geometry);
                return;
            }
            IBrush brush = colors.GetBrush(color);
            DashStyle? dash = style.Pattern == null || style.Filled ? null : CreateDashStyle(style.Pattern, style.Scale, strokeWidth);
            PenLineCap cap = dash != null && (style.Pattern ?? throw new UnreachableException("Pattern has no value.")).Segments.Contains(0) ? PenLineCap.Round : PenLineCap.Flat;
            context.DrawGeometry(style.Filled ? brush : null, new Pen(brush, strokeWidth, dash, cap), geometry);

            static Color IndexedColor(short index)
            {
                AciColor aci = AciColor.FromCadIndex(index);
                return Color.FromRgb(aci.R, aci.G, aci.B);
            }
        }

        private static DashStyle? CreateDashStyle(DxfLinePattern pattern, double scale, double strokeWidth)
        {
            double[] segments = pattern.Segments;
            double factor = scale / strokeWidth;
            double period = segments.Sum(double.Abs) * factor;
            if (period is <= 1 or > float.MaxValue || !double.IsFinite(period) || !Array.Exists(segments, value => value < 0))
            {
                return null;
            }

            int firstDash = Array.FindIndex(segments, value => value >= 0);
            if (firstDash < 0)
            {
                return null;
            }

            while (segments[(firstDash + segments.Length - 1) % segments.Length] >= 0)
            {
                firstDash = (firstDash + segments.Length - 1) % segments.Length;
            }

            // Avalonia takes alternating dash and gap lengths in multiples of the pen thickness.
            List<double> intervals = [0];
            double offset = 0;
            bool dash = true;
            for (int step = 0; step < segments.Length; step++)
            {
                int index = (firstDash + step) % segments.Length;
                double segment = segments[index];
                bool draw = segment >= 0;
                if (draw != dash)
                {
                    dash = draw;
                    intervals.Add(0);
                }
                double length = Math.Abs(segment) * factor;
                intervals[^1] += length;
                if (index >= firstDash)
                {
                    offset += length;
                }
            }

            return new DashStyle(intervals, firstDash == 0 ? 0 : offset);
        }

        private void DrawSelection(CanvasRenderTarget target, float strokeWidth)
        {
            // Many shapes are drawn as one path; none of them shows nodes or control points then.
            bool together = layerToDraw.SelectedObjects.Count >= 100;
            GeometryGroup outlines = new();
            foreach (IDrawObject item in layerToDraw.SelectedObjects)
            {
                if (together && IsPlainOutline(item) && geometries.TryGetValue(item, out Geometry? geometry) && geometry != null)
                {
                    outlines.Children.Add(geometry);
                    continue;
                }

                item.DrawDx(RenderTarget, DrawingCanvas);
            }

            if (outlines.Children.Count == 0)
            {
                return;
            }

            DisplayColors colors = target.DisplayBrush.DisplayColor;
            Pen pen = new(colors.GetBrush(colors.SelectedObjectColor), strokeWidth);
            Rect bounds = CanvasOperationPaths.IncludeStrokeBounds(null, outlines, strokeWidth);
            target.DrawAvaloniaLayer(bounds, context => context.DrawGeometry(null, pen, outlines), EdgeMode.Antialias);
            // The shapes stay and would keep reporting their changes to this group.
            outlines.Children.Clear();
        }

        /// <summary>Whether a selected shape looks as it does otherwise, only in another color.</summary>
        private static bool IsPlainOutline(IDrawObject item)
        {
            return item.ObjectType == CommonEnums.EShape.Spline || (!item.ShapeParam.IsDirty && !item.ShapeParam.HasEmptyPoint
                && (item.GetType() == typeof(LineTool) || item.GetType() == typeof(CircleTool) || item.GetType() == typeof(ArcTool)
                    || item.GetType() == typeof(Arc3Tool) || item.GetType() == typeof(CurveTool) || item.GetType() == typeof(EllipseTool)
                    || item.GetType() == typeof(RectangleTool) || item.GetType() == typeof(PolygonTool) || item.GetType() == typeof(PolyLineTool)));
        }
    }
}
