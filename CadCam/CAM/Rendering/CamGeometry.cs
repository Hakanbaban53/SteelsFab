using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Bevel;
using static SteelsFab.CadCam.Shared.Core.CanvasContour;

namespace SteelsFab.CadCam.CAM.Rendering
{
    internal class CamGeometry(CAMShapeTool shape, bool retainFigures = false)
    {
        private readonly bool _retainFigures = retainFigures;
        private Geometry? bottomFace;
        private List<Geometry>? outerBevelFaces;
        private List<Geometry> innerBevelFaces = [];
        private Geometry? markingPoints;
        private Geometry? openPoints;
        private Rect? bounds;

        internal Geometry? CloseShape { get; private set; }
        private Geometry? Marking { get; set; }
        private Geometry? Open { get; set; }
        private Geometry? Microjoint { get; set; }
        private Geometry? CutEdge { get; set; }
        private Geometry? NoCutEdge { get; set; }
        private Geometry? TopBevel { get; set; }
        private Geometry? BottomBevel { get; set; }
        private Geometry? MicroJointArrows { get; set; }
        internal CAMShapeTool CamShape { get; } = shape;

        public void CreateCamGeometry()
        {
            CreatePaths();
            CreateBevelFaces();
            UpdateBounds();
        }

        public void SetBevelGeometry(ToolPath? toolPath)
        {
            CloseShapeTool closedShapeOuterLayer = CamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            List<IDrawObject> list = [];
            List<IDrawObject> drawObjects = [];
            List<IDrawObject>? bevelContourObjects = GetBevelContourObjects(BevelCuttingType.Bottom, toolPath, closedShapeOuterLayer, closedShapeOuterLayer.BottomBevelCloseShape);
            if (bevelContourObjects != null && bevelContourObjects.Count > 0)
            {
                list.AddRange(bevelContourObjects);
            }
            List<IDrawObject>? otherBevelContourObjects = GetBevelContourObjects(BevelCuttingType.Top, toolPath, closedShapeOuterLayer, closedShapeOuterLayer.TopBevelCloseShape);
            if (otherBevelContourObjects != null && otherBevelContourObjects.Count > 0)
            {
                drawObjects.AddRange(otherBevelContourObjects);
            }
            foreach (CloseShapeTool closedShapeInnerObject in CamShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                List<IDrawObject>? thirdBevelContourObjects = GetBevelContourObjects(BevelCuttingType.Bottom, toolPath, closedShapeInnerObject, closedShapeInnerObject.BottomBevelCloseShape);
                if (thirdBevelContourObjects != null && thirdBevelContourObjects.Count > 0)
                {
                    list.AddRange(thirdBevelContourObjects);
                }
                List<IDrawObject>? fourthBevelContourObjects = GetBevelContourObjects(BevelCuttingType.Top, toolPath, closedShapeInnerObject, closedShapeInnerObject.TopBevelCloseShape);
                if (fourthBevelContourObjects != null && fourthBevelContourObjects.Count > 0)
                {
                    drawObjects.AddRange(fourthBevelContourObjects);
                }
            }
            BottomBevel = CreateGeometry(list, _retainFigures);
            TopBevel = CreateGeometry(drawObjects, _retainFigures);
            UpdateBounds();
        }

        private static List<IDrawObject>? GetBevelContourObjects(BevelCuttingType bevelCuttingType, ToolPath? toolPath, CloseShapeTool firstCloseShape, CloseShapeTool? secondCloseShape)
        {
            if (secondCloseShape == null)
            {
                return null;
            }
            List<IDrawObject> list = [.. secondCloseShape.CloseShapeParam.DrawingObjects];
            LeadPoint? leadPoint = toolPath?.FindLeadPointByCloseShapeID(secondCloseShape.Id);
            if (leadPoint == null)
            {
                leadPoint = toolPath?.FindLeadPointByCloseShapeID(firstCloseShape.Id);
                if (leadPoint is not null and LastCutCloseShapeLeadPoint)
                {
                    List<IDrawObject> drawObjects = [];
                    if (leadPoint is LastCutCloseShapeLeadPoint { LastCutEdgeLeadPoints: not null } lastCutCloseShapeLeadPoint)
                    {
                        drawObjects = lastCutCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(bevelCuttingType);
                    }
                    if (drawObjects != null && drawObjects.Count > 0)
                    {
                        return drawObjects;
                    }
                }
                leadPoint = null;
            }
            if (leadPoint is not null and BevelCloseShapeLeadPoint)
            {
                list.Clear();
                if (leadPoint is BevelCloseShapeLeadPoint { BevelLeadPoints: not null } bevelCloseShapeLeadPoint)
                {
                    list = bevelCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(bevelCloseShapeLeadPoint.Type) ?? [];
                }
                if (list.Count == 0)
                {
                    list.AddRange(secondCloseShape.CloseShapeParam.DrawingObjects);
                }
            }
            return list;
        }

        private void CreatePaths()
        {
            List<IDrawObject> list = [];
            List<IDrawObject> objects = [];
            List<IDrawObject> otherObjects = [];
            List<IDrawObject> thirdObjects = [];
            CAMShapeTool camShape = CamShape;
            if (camShape.CAMShapeParam.ClosedShapeOuterLayer == null)
            {
                return;
            }
            foreach (IDrawObject drawingObject in camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                switch (drawingObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode)
                {
                    case CommonEnums.CutEdgeNotCutEdgeMode.CutEdge:
                        objects.Add(drawingObject);
                        continue;
                    case CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge:
                        otherObjects.Add(drawingObject);
                        continue;
                    case CommonEnums.CutEdgeNotCutEdgeMode.None:
                    default:
                        break;
                }
                if (LeadHelper.HasMicroJoint(drawingObject) && !drawingObject.ShapeParam.HasBevel())
                {
                    list.Add(drawingObject);
                }
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject otherDrawingObject in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    switch (otherDrawingObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode)
                    {
                        case CommonEnums.CutEdgeNotCutEdgeMode.CutEdge:
                            objects.Add(otherDrawingObject);
                            continue;
                        case CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge:
                            otherObjects.Add(otherDrawingObject);
                            continue;
                        case CommonEnums.CutEdgeNotCutEdgeMode.None:
                        default:
                            break;
                    }
                    if (LeadHelper.HasMicroJoint(otherDrawingObject) && !otherDrawingObject.ShapeParam.HasBevel())
                    {
                        list.Add(otherDrawingObject);
                    }
                }
            }
            if (list.Count != 0)
            {
                List<IDrawObject>? drawObjects = GetDrawObjectsWithoutMicroJoints(camShape.CAMShapeParam.ClosedShapeOuterLayer);
                if (drawObjects != null && drawObjects.Count != 0)
                {
                    thirdObjects.AddRange(drawObjects);
                }
                if (camShape.CAMShapeParam.ClosedShapeInnerObjects.Count > 0)
                {
                    foreach (CloseShapeTool innerContour in camShape.CAMShapeParam.ClosedShapeInnerObjects)
                    {
                        if (GetDrawObjectsWithoutMicroJoints(innerContour) is { Count: > 0 } arrows)
                        {
                            thirdObjects.AddRange(arrows);
                        }
                    }
                }
            }
            CloseShape = CreateGeometry(camShape, _retainFigures);
            Marking = CreateGeometry(camShape.CAMShapeParam.MarkingShapes, _retainFigures);
            Open = CreateGeometry(camShape.CAMShapeParam.OpenShapes, _retainFigures);
            markingPoints = CreateGeometry(
                camShape.CAMShapeParam.MarkingShapes.Where(shape => shape.CloseShapeParam.DrawingObjects is [var marker]
                    && marker.ObjectTypePresentingFor == CommonEnums.EShape.Point && marker.ObjectType == CommonEnums.EShape.Circle)
                    .SelectMany(shape => shape.CloseShapeParam.DrawingObjects), _retainFigures);
            openPoints = CreateGeometry(
                (OpenShapeHelper.GetOpenShapesForPointTool(camShape.CAMShapeParam.OpenShapes) ?? [])
                    .SelectMany(shape => shape.CloseShapeParam.DrawingObjects), _retainFigures);
            Microjoint = CreateGeometry(list, _retainFigures);
            CutEdge = CreateGeometry(objects, _retainFigures);
            NoCutEdge = CreateGeometry(otherObjects, _retainFigures);
            MicroJointArrows = CreateGeometry(thirdObjects, _retainFigures);
        }


        internal static void DrawLayer(CanvasRenderTarget target, IEnumerable<CamGeometry> shapes, float strokeWidth,
            Action<DrawingContext, IReadOnlyList<CamGeometry>> draw)
        {
            Rect? bounds = null;
            List<CamGeometry> visible = [];
            PixelSize size = target.Size;
            Rect viewport = new(0, 0, size.Width, size.Height);
            Matrix view = target.ViewTransform;
            foreach (CamGeometry shape in shapes)
            {
                if (shape.bounds is not Rect area)
                {
                    continue;
                }

                area = area.Inflate(10 * strokeWidth);
                if (!viewport.Intersects(area.TransformToAABB(view)))
                {
                    continue;
                }

                bounds = bounds?.Union(area) ?? area;
                visible.Add(shape);
            }

            if (bounds is Rect layerBounds)
            {
                target.DrawAvaloniaLayer(layerBounds, context => draw(context, visible), EdgeMode.Antialias);
            }
        }

        internal void DrawShape(DrawingContext context, Configuration settings, DisplayColors colors, float strokeWidth,
            bool screenColors, IBrush? fill)
        {
            DrawShape(context.DrawGeometry, colors, strokeWidth, screenColors, fill,
                (settings.IsFillPartsWithColor, settings.ShowBevelSideObjects, settings.ShowBevelTopObjects, settings.ShowBevelBottomObjects));
        }

        internal void DrawPreview(DrawingContext context, DisplayColors colors, float strokeWidth, bool fillShape)
        {
            IBrush? fill = fillShape ? PartBrush([], CamShape.DrawingFillColor) : null;
            DrawShape(context.DrawGeometry, colors, strokeWidth, screenColors: true, fill, (fillShape, true, true, true));
            DrawMicroJoints(context, colors, strokeWidth);
        }

        internal void DrawPrint(Action<IBrush?, IPen?, Geometry> drawGeometry, DisplayColors colors, float strokeWidth, bool fillShape)
        {
            IBrush? fill = CamShape.IsShadowShape || !fillShape ? null : PartBrush([], CamShape.DrawingFillColor);
            DrawShape(drawGeometry, colors, strokeWidth, screenColors: false, fill, (fillShape, true, true, true));
            Draw(drawGeometry, CreateGeometry(CamShape.CAMShapeParam.CommonCutObjects, _retainFigures),
                new Pen(colors.GetBrush(colors.CommonCutColor), strokeWidth));
            DrawMicroJoints(drawGeometry, colors, strokeWidth);
        }

        private void DrawShape(Action<IBrush?, IPen?, Geometry> drawGeometry, DisplayColors colors, float strokeWidth, bool screenColors,
            IBrush? fill, (bool Fill, bool Side, bool Top, bool Bottom) options)
        {
            bool interactiveSelection = screenColors && CamShape.IsSelected;
            bool filled = !CamShape.IsShadowShape && options.Fill;
            if (options.Side)
            {
                Color outline = CamShape.IsShadowShape ? colors.ShadowShapeColor
                    : CamShape.IsSelected && (!filled || screenColors) ? colors.SelectedObjectColor : colors.DrawingColor;
                float outlineWidth = interactiveSelection ? 1.75f * strokeWidth : strokeWidth;
                IBrush? highlight = interactiveSelection && filled ? colors.SelectedPartFill : null;
                Draw(drawGeometry, CloseShape, fill: filled ? fill : null);
                Draw(drawGeometry, CloseShape, fill: highlight);
                Stroke(CloseShape, outline, outlineWidth);

                if (filled && !CamShape.IsSelected && outerBevelFaces is { } faces)
                {
                    DrawBevelFaces(drawGeometry, faces);
                }

                Stroke(CutEdge, colors.CutEdgeColor, 1.75f * strokeWidth);
                Stroke(NoCutEdge, colors.NotCutEdgeColor, 1.75f * strokeWidth);
                Stroke(Marking, colors.MarkingColor, strokeWidth);
                Stroke(Open, colors.OpenShapeColor, strokeWidth);
                Draw(drawGeometry, markingPoints, fill: colors.GetBrush(colors.MarkingColor));
                Draw(drawGeometry, openPoints, fill: colors.GetBrush(colors.OpenShapeColor));
            }
            if (options.Bottom)
            {
                Stroke(BottomBevel, colors.BottomBevelColor, strokeWidth);
            }

            if (options.Top)
            {
                Stroke(TopBevel, colors.TopBevelColor, strokeWidth);
            }

            void Stroke(Geometry? geometry, Color color, float width)
            {
                if (geometry == null)
                {
                    return;
                }

                if (screenColors && filled && options.Side && colors.GetStrokeCasing(color) is { } casing)
                {
                    Draw(drawGeometry, geometry, new Pen(casing, width + (1.5f * strokeWidth)));
                }

                Draw(drawGeometry, geometry, new Pen(colors.GetBrush(color), width));
            }
        }

        internal void DrawMicroJoints(DrawingContext context, DisplayColors colors, float strokeWidth)
        {
            DrawMicroJoints(context.DrawGeometry, colors, strokeWidth);
        }

        private void DrawMicroJoints(Action<IBrush?, IPen?, Geometry> drawGeometry, DisplayColors colors, float strokeWidth)
        {
            Draw(drawGeometry, Microjoint, new Pen(colors.GetBrush(colors.BackgroundColor), strokeWidth));
            Draw(drawGeometry, MicroJointArrows, new Pen(colors.GetBrush(CamShape.IsSelected ? colors.BackgroundColor : colors.SelectedObjectColor), strokeWidth));
        }

        internal void DrawOutline(DrawingContext context, DisplayColors colors, float strokeWidth, IBrush? fill)
        {
            Color outline = CamShape.IsShadowShape ? colors.ShadowShapeColor : colors.DrawingColor;
            Action<IBrush?, IPen?, Geometry> drawGeometry = context.DrawGeometry;
            Draw(drawGeometry, CloseShape, new Pen(colors.GetBrush(outline), strokeWidth), fill);
            Draw(drawGeometry, Microjoint, new Pen(colors.GetBrush(colors.BackgroundColor), strokeWidth));
            Draw(drawGeometry, CutEdge, new Pen(colors.GetBrush(colors.CutEdgeColor), strokeWidth));
            Draw(drawGeometry, NoCutEdge, new Pen(colors.GetBrush(colors.NotCutEdgeColor), strokeWidth));
            Draw(drawGeometry, Marking, new Pen(colors.GetBrush(colors.MarkingColor), strokeWidth));
            Draw(drawGeometry, Open, new Pen(colors.GetBrush(colors.OpenShapeColor), strokeWidth));
        }

        internal static IBrush PartBrush(Dictionary<string, IBrush> brushes, string? text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return Brushes.Black;
            }

            if (!brushes.TryGetValue(text, out IBrush? brush))
            {
                brushes.Add(text, brush = new SolidColorBrush(ParsePartColor(text)));
            }
            return brush;
        }

        private static Color ParsePartColor(string? text)
        {
            if (Color.TryParse(text, out Color color))
            {
                return color;
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                return Colors.Black;
            }

            try
            {
                return new System.Drawing.ColorConverter().ConvertFromString(text) is System.Drawing.Color legacy
                    ? Color.FromArgb(legacy.A, legacy.R, legacy.G, legacy.B)
                    : Colors.Black;
            }
            catch (Exception exception) when (exception is ArgumentException or FormatException or OverflowException or NotSupportedException)
            {
                ExceptionHelper.LogError(exception);
                return Colors.Black;
            }
        }

        private static void Draw(Action<IBrush?, IPen?, Geometry> drawGeometry, Geometry? geometry, IPen? pen = null, IBrush? fill = null)
        {
            if (geometry != null && (pen != null || fill != null))
            {
                drawGeometry(fill, pen, geometry);
            }
        }

        private void UpdateBounds()
        {
            bounds = null;
            foreach (Geometry? geometry in new[] { CloseShape, Marking, Open, Microjoint, CutEdge, NoCutEdge, TopBevel,
                BottomBevel, MicroJointArrows, markingPoints, openPoints, bottomFace })
            {
                Include(geometry);
            }

            if (outerBevelFaces != null)
            {
                foreach (Geometry face in outerBevelFaces)
                {
                    Include(face);
                }
            }
            foreach (Geometry face in innerBevelFaces)
            {
                Include(face);
            }

            void Include(Geometry? geometry)
            {
                if (geometry != null)
                {
                    bounds = bounds?.Union(geometry.Bounds) ?? geometry.Bounds;
                }
            }
        }

        internal Rect? GetGeometryBoundingBox()
        {
            return CloseShape == null ? null : BottomBevel != null ? CloseShape.Bounds.Union(BottomBevel.Bounds) : CloseShape.Bounds;
        }

        private void CreateBevelFaces()
        {
            if (!BevelShapeHelper.HasAnyBevelCloseShape(CamShape) ||
                Preview3DBevelHelper.GetBevelFaces(CamShape) is not { } faces)
            {
                bottomFace = null;
                outerBevelFaces = null;
                innerBevelFaces.Clear();
                return;
            }

            bottomFace = CreateGeometry(faces.TopShape, _retainFigures);
            outerBevelFaces = CreateOuterBevelFaces(faces.Outer.Side, faces.Outer.Top);
            innerBevelFaces = [.. faces.Inner.Select(pair => CreateInnerBevelFace(pair.Side, pair.Top))];
        }

        private void DrawBevelFaces(Action<IBrush?, IPen?, Geometry> drawGeometry, List<Geometry> faces)
        {
            Color fill = ParsePartColor(CamShape.DrawingFillColor);
            System.Drawing.Color baseColor = System.Drawing.Color.FromArgb(fill.A, fill.R, fill.G, fill.B);
            System.Drawing.Color light = DisplayColors.LightenPartFill(baseColor);
            System.Drawing.Color lighter = DisplayColors.LightenPartFill(light);
            System.Drawing.Color paler = DisplayColors.LightenPartFill(lighter);
            System.Drawing.Color palest = DisplayColors.LightenPartFill(paler);
            if (CamShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
            {
                Draw(drawGeometry, CloseShape, fill: Gradient(light, baseColor));
            }
            else
            {
                SolidColorBrush[] colors = [Solid(lighter), Solid(paler), Solid(palest)];
                SolidColorBrush top = Solid(baseColor);
                for (int i = 0; i < faces.Count; i++)
                {
                    Draw(drawGeometry, faces[i], fill: i == 0 ? top : colors[i % 3]);
                }
            }
            if (innerBevelFaces.Count != 0)
            {
                LinearGradientBrush innerFill = Gradient(baseColor, palest);
                foreach (Geometry face in innerBevelFaces)
                {
                    Draw(drawGeometry, face, fill: innerFill);
                }
            }
            Draw(drawGeometry, bottomFace, fill: Solid(light));

            static SolidColorBrush Solid(System.Drawing.Color color)
            {
                return new(ToColor(color));
            }

            static Color ToColor(System.Drawing.Color color)
            {
                return Color.FromArgb(color.A, color.R, color.G, color.B);
            }

            static LinearGradientBrush Gradient(System.Drawing.Color start, System.Drawing.Color end)
            {
                return new()
                {
                    StartPoint = new RelativePoint(100, 0, RelativeUnit.Absolute),
                    EndPoint = new RelativePoint(100, 500, RelativeUnit.Absolute),
                    GradientStops = [new GradientStop(ToColor(start), 0), new GradientStop(ToColor(end), 1)],
                };
            }
        }

        private static PathFigure CreateFaceFigure(IReadOnlyList<Point> vertices)
        {
            return new()
            {
                StartPoint = vertices[0],
                IsFilled = true,
                IsClosed = true,
                Segments = [new PolyLineSegment { Points = [.. vertices.Skip(1)] }]
            };
        }

        private static PathGeometry CreateFace(IReadOnlyList<Point> vertices)
        {
            return new PathGeometry { Figures = [CreateFaceFigure(vertices)] };
        }

        private static List<Geometry> CreateOuterBevelFaces(IReadOnlyList<Preview3DBevelHelper.PointsData> firstPointsDatas, IReadOnlyList<Preview3DBevelHelper.PointsData> secondPointsDatas)
        {
            List<Geometry> list = [];
            for (int num = 0; num < firstPointsDatas.Count; num++)
            {
                Preview3DBevelHelper.PointsData pointsData = firstPointsDatas[num];
                Preview3DBevelHelper.PointsData otherPointsData = secondPointsDatas[num];
                int nextIndex = num + 1;
                int previousIndex = num - 1;
                List<Point>? vertices = null;
                if (pointsData.ObjectType == CommonEnums.EShape.Circle)
                {
                    int segmentCount = 1;
                    int pointsPerSegment = pointsData.Points.Count / 1;
                    for (int index = 0; index < segmentCount; index++)
                    {
                        vertices = [];
                        int count = (pointsPerSegment * index) - 1;
                        int otherCount = pointsPerSegment + 1;
                        vertices.AddRange(from point in pointsData.Points.Skip(count).Take(otherCount)
                                          select ToContourPoint(point));
                        if (index == segmentCount - 1)
                        {
                            vertices.Add(ToContourPoint(pointsData.Points[0]));
                            vertices.Add(ToContourPoint(otherPointsData.Points[0]));
                        }
                        List<Point> points = [.. from vertex in otherPointsData.Points.Skip(count).Take(otherCount)
                                             select ToContourPoint(vertex)];
                        points.Reverse();
                        vertices.AddRange(points);
                        vertices.Add(vertices[0]);
                        Geometry item = CreateFace(vertices);
                        list.Add(item);
                    }
                    continue;
                }
                bool flag = previousIndex > -1 && secondPointsDatas[previousIndex].ObjectType == CommonEnums.EShape.Point;
                vertices = [.. pointsData.Points.Select(ToContourPoint)];
                if (nextIndex < firstPointsDatas.Count)
                {
                    if (secondPointsDatas[nextIndex].ObjectType == CommonEnums.EShape.Point)
                    {
                        vertices.AddRange([.. firstPointsDatas[nextIndex].Points.Select(ToContourPoint)]);
                        vertices.Add(ToContourPoint(secondPointsDatas[nextIndex].Points[0]));
                        num++;
                    }
                    else if (secondPointsDatas[nextIndex].ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Curve)
                    {
                        vertices.AddRange([.. firstPointsDatas[nextIndex].Points.Select(ToContourPoint)]);
                        List<Point> otherPoints = [.. secondPointsDatas[nextIndex].Points.Select(ToContourPoint)];
                        otherPoints.Reverse();
                        vertices.AddRange(otherPoints);
                        num++;
                    }
                }
                List<UnitPoint> unitPoints = [.. otherPointsData.Points];
                unitPoints.Reverse();
                vertices.AddRange([.. unitPoints.Select(ToContourPoint)]);
                if (flag)
                {
                    if (vertices.First() == vertices.Last())
                    {
                        vertices.Add(ToContourPoint(secondPointsDatas[previousIndex].Points[0]));
                    }
                    else
                    {
                        List<Point> thirdPoints = [.. secondPointsDatas[previousIndex].Points.Select(ToContourPoint)];
                        thirdPoints.Reverse();
                        vertices.AddRange(thirdPoints);
                    }
                }
                vertices.Add(vertices[0]);
                Geometry geometry = CreateFace(vertices);
                list.Add(geometry);
            }
            return [.. list.OrderByDescending(face => face.Bounds.Width)];
        }

        private static PathGeometry CreateInnerBevelFace(IReadOnlyList<Preview3DBevelHelper.PointsData> firstPointsDatas, IReadOnlyList<Preview3DBevelHelper.PointsData> secondPointsDatas)
        {
            PathFigures figures = [];
            for (int num = 0; num < firstPointsDatas.Count; num++)
            {
                Preview3DBevelHelper.PointsData pointsData = firstPointsDatas[num];
                Preview3DBevelHelper.PointsData otherPointsData = secondPointsDatas[num];
                int nextIndex = num + 1;
                List<Point> list = [.. pointsData.Points.Select(ToContourPoint)];
                if (pointsData.ObjectType == CommonEnums.EShape.Circle)
                {
                    list.Add(list[0]);
                }
                if (nextIndex < firstPointsDatas.Count && secondPointsDatas[nextIndex].ObjectType == CommonEnums.EShape.Point)
                {
                    list.AddRange([.. from vertex in firstPointsDatas[nextIndex].Points.Skip(1)
                                   select ToContourPoint(vertex)]);
                    list.Add(ToContourPoint(secondPointsDatas[nextIndex].Points[0]));
                    num++;
                }
                if (otherPointsData.ObjectType == CommonEnums.EShape.Point)
                {
                    list.Add(ToContourPoint(otherPointsData.Points[0]));
                }
                else
                {
                    List<UnitPoint> unitPoints = [.. otherPointsData.Points];
                    unitPoints.Reverse();
                    if (otherPointsData.ObjectType == CommonEnums.EShape.Circle)
                    {
                        unitPoints.Add(unitPoints[0]);
                    }
                    list.AddRange([.. unitPoints.Select(ToContourPoint)]);
                }
                Point point = list[0];
                list.Add(point);
                figures.Add(CreateFaceFigure(list));
            }
            return new PathGeometry { Figures = figures };
        }

        private static List<IDrawObject>? GetDrawObjectsWithoutMicroJoints(CloseShapeTool closeShape)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> drawObjects = [.. closeShape.CloseShapeParam.DrawingObjects];
            if (!closeShape.CloseShapeParam.DrawingObjects.Any(LeadHelper.HasMicroJoint))
            {
                return null;
            }
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                List<IDrawObject> otherDrawObjects = [];
                if (i == 0 && LeadHelper.HasMicroJoint(drawObject) && !drawObject.ShapeParam.HasBevel())
                {
                    int num = drawObjects.Count - 1;
                    IDrawObject otherDrawObject = drawObjects[num];
                    while (LeadHelper.HasMicroJoint(otherDrawObject))
                    {
                        otherDrawObjects.Add(otherDrawObject);
                        drawObjects.RemoveAt(num);
                        num--;
                        if (num == 0 || drawObjects.Count == 0)
                        {
                            break;
                        }
                        otherDrawObject = drawObjects[num];
                    }
                    otherDrawObjects.Reverse();
                }
                while (LeadHelper.HasMicroJoint(drawObject) && !drawObject.ShapeParam.HasBevel())
                {
                    otherDrawObjects.Add(drawObject);
                    i++;
                    if (i >= drawObjects.Count)
                    {
                        break;
                    }
                    drawObject = drawObjects[i];
                }
                if (otherDrawObjects.Count == 0)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = otherDrawObjects.First().GetPolylinePoints(isAllPoints: false);
                UnitPoint unitPoint = polylinePoints[0];
                UnitPoint secondUnitPoint = polylinePoints[1];
                if (otherDrawObjects.Count > 1)
                {
                    UnitPoint[] otherPolylinePoints = otherDrawObjects[1].GetPolylinePoints(isAllPoints: false);
                    if (otherPolylinePoints.First().EqualsInPrecision4(unitPoint) || otherPolylinePoints.Last().EqualsInPrecision4(unitPoint))
                    {
                        unitPoint = polylinePoints.Last();
                        secondUnitPoint = polylinePoints[^2];
                    }
                }
                list.AddRange(CreateMicroJointArrowLines(unitPoint, secondUnitPoint));
                polylinePoints = otherDrawObjects.Last().GetPolylinePoints(isAllPoints: false);
                unitPoint = polylinePoints.Last();
                secondUnitPoint = polylinePoints[^2];
                if (otherDrawObjects.Count > 1)
                {
                    UnitPoint[] secondPolylinePoints = otherDrawObjects[^2].GetPolylinePoints(isAllPoints: false);
                    if (secondPolylinePoints.First().EqualsInPrecision4(unitPoint) || secondPolylinePoints.Last().EqualsInPrecision4(unitPoint))
                    {
                        unitPoint = polylinePoints[0];
                        secondUnitPoint = polylinePoints[1];
                    }
                }
                list.AddRange(CreateMicroJointArrowLines(unitPoint, secondUnitPoint));
            }
            return list;
        }

        private static IDrawObject[] CreateMicroJointArrowLines(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double length = 5.0 * CommonConstants.MMScan;
            double num = ConversionHelper.DegressToRadians(45.0);
            double segmentAngle = LineHelper.LineAngleR(firstUnitPoint, secondUnitPoint, 0.0);
            UnitPoint p = HitUtil.LineEndpointFloating(firstUnitPoint, segmentAngle + num + Math.PI, length, roundToWhole: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(firstUnitPoint, segmentAngle - num + Math.PI, length, roundToWhole: false);
            return [
                ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstUnitPoint, p)),
                ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstUnitPoint, p2)),
            ];
        }

    }
}
