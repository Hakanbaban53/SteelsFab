using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using static SteelsCAM.CadCam.CanvasContour;

namespace SteelsCAM.CadCam
{
    public class CamGeometry
    {
        private readonly bool _retainFigures;
        private Geometry bottomFace;
        private List<Geometry> outerBevelFaces;
        private List<Geometry> innerBevelFaces;
        private Geometry markingPoints;
        private Geometry openPoints;
        private Rect? bounds;

        internal Geometry CloseShape { get; private set; }
        private Geometry Marking { get; set; }
        private Geometry Open { get; set; }
        private Geometry Microjoint { get; set; }
        private Geometry CutEdge { get; set; }
        private Geometry NoCutEdge { get; set; }
        private Geometry TopBevel { get; set; }
        private Geometry BottomBevel { get; set; }
        private Geometry MicroJointArrows { get; set; }
        internal CAMShapeTool CamShape { get; }

        public CamGeometry(CAMShapeTool shape, bool retainFigures = false)
        {
            CamShape = shape;
            _retainFigures = retainFigures;
        }

        public void CreateCamGeometry()
        {
            CreatePaths();
            CreateBevelFaces();
            UpdateBounds();
        }

        public void SetBevelGeometry(ToolPath toolPath_0)
        {
            CloseShapeTool closedShapeOuterLayer = CamShape.CAMShapeParam.ClosedShapeOuterLayer;
            List<IDrawObject> list = new();
            List<IDrawObject> list2 = new();
            List<IDrawObject> list3 = method_1(BevelCuttingType.Bottom, toolPath_0, closedShapeOuterLayer, closedShapeOuterLayer.BottomBevelCloseShape);
            if (list3 != null && list3.Count > 0)
            {
                list.AddRange(list3);
            }
            List<IDrawObject> list4 = method_1(BevelCuttingType.Top, toolPath_0, closedShapeOuterLayer, closedShapeOuterLayer.TopBevelCloseShape);
            if (list4 != null && list4.Count > 0)
            {
                list2.AddRange(list4);
            }
            foreach (CloseShapeTool closedShapeInnerObject in CamShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                List<IDrawObject> list5 = method_1(BevelCuttingType.Bottom, toolPath_0, closedShapeInnerObject, closedShapeInnerObject.BottomBevelCloseShape);
                if (list5 != null && list5.Count > 0)
                {
                    list.AddRange(list5);
                }
                List<IDrawObject> list6 = method_1(BevelCuttingType.Top, toolPath_0, closedShapeInnerObject, closedShapeInnerObject.TopBevelCloseShape);
                if (list6 != null && list6.Count > 0)
                {
                    list2.AddRange(list6);
                }
            }
            BottomBevel = CreateGeometry(list, _retainFigures);
            TopBevel = CreateGeometry(list2, _retainFigures);
            UpdateBounds();
        }

        private List<IDrawObject> method_1(BevelCuttingType bevelCuttingType_0, ToolPath toolPath_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            if (closeShapeTool_1 == null)
            {
                return null;
            }
            List<IDrawObject> list = new();
            list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            LeadPoint leadPoint = toolPath_0?.FindLeadPointByCloseShapeID(closeShapeTool_1.Id);
            if (leadPoint == null)
            {
                leadPoint = toolPath_0?.FindLeadPointByCloseShapeID(closeShapeTool_0.Id);
                if (leadPoint != null && leadPoint is LastCutCloseShapeLeadPoint)
                {
                    List<IDrawObject> list2 = new();
                    if (leadPoint is LastCutCloseShapeLeadPoint { LastCutEdgeLeadPoints: not null } lastCutCloseShapeLeadPoint)
                    {
                        list2 = lastCutCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(bevelCuttingType_0);
                    }
                    if (list2 != null && list2.Count > 0)
                    {
                        return list2;
                    }
                }
                leadPoint = null;
            }
            if (leadPoint != null && leadPoint is BevelCloseShapeLeadPoint)
            {
                list.Clear();
                if (leadPoint is BevelCloseShapeLeadPoint { BevelLeadPoints: not null } bevelCloseShapeLeadPoint)
                {
                    list = bevelCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(bevelCloseShapeLeadPoint.Type);
                }
                if (list == null || list.Count == 0)
                {
                    list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                }
            }
            return list;
        }

        private void CreatePaths()
        {
            List<IDrawObject> list = new();
            List<IDrawObject> list2 = new();
            List<IDrawObject> list3 = new();
            List<IDrawObject> list4 = new();
            CAMShapeTool camShape = CamShape;
            if (camShape.CAMShapeParam.ClosedShapeOuterLayer == null)
            {
                return;
            }
            foreach (IDrawObject drawingObject in camShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
            {
                switch (drawingObject.ShapeParam.CutEdgeNotCutEdgeInfo.Mode)
                {
                    case CommonEnums.CutEdgeNotCutEdgeMode.CutEdge:
                        list2.Add(drawingObject);
                        continue;
                    case CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge:
                        list3.Add(drawingObject);
                        continue;
                }
                if (LeadHelper.HasMicroJoint(drawingObject) && !drawingObject.ShapeParam.HasBevel())
                {
                    list.Add(drawingObject);
                }
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    switch (drawingObject2.ShapeParam.CutEdgeNotCutEdgeInfo.Mode)
                    {
                        case CommonEnums.CutEdgeNotCutEdgeMode.CutEdge:
                            list2.Add(drawingObject2);
                            continue;
                        case CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge:
                            list3.Add(drawingObject2);
                            continue;
                    }
                    if (LeadHelper.HasMicroJoint(drawingObject2) && !drawingObject2.ShapeParam.HasBevel())
                    {
                        list.Add(drawingObject2);
                    }
                }
            }
            if (list.Any())
            {
                List<IDrawObject> list5 = method_24(camShape.CAMShapeParam.ClosedShapeOuterLayer);
                if (list5 != null && list5.Any())
                {
                    list4.AddRange(list5);
                }
                if (camShape.CAMShapeParam.ClosedShapeInnerObjects.Count > 0)
                {
                    foreach (List<IDrawObject> item in from list_4 in camShape.CAMShapeParam.ClosedShapeInnerObjects.Select(method_24)
                                                       where list_4?.Any() ?? false
                                                       select list_4)
                    {
                        list4.AddRange(item);
                    }
                }
            }
            CloseShape = CreateGeometry(camShape, _retainFigures);
            Marking = CreateGeometry(camShape.CAMShapeParam.MarkingShapes, _retainFigures);
            Open = CreateGeometry(camShape.CAMShapeParam.OpenShapes, _retainFigures);
            markingPoints = CreateGeometry(
                camShape.CAMShapeParam.MarkingShapes.Where(shape => shape.CloseShapeParam.DrawingObjects is [var marker]
                    && marker.ObjectTypePresentingFor == CommonEnums.eShape.Point && marker.ObjectType == CommonEnums.eShape.Circle)
                    .SelectMany(shape => shape.CloseShapeParam.DrawingObjects), _retainFigures);
            openPoints = CreateGeometry(
                (OpenShapeHelper.GetOpenShapesForPointTool(camShape.CAMShapeParam.OpenShapes) ?? [])
                    .SelectMany(shape => shape.CloseShapeParam.DrawingObjects), _retainFigures);
            Microjoint = CreateGeometry(list, _retainFigures);
            CutEdge = CreateGeometry(list2, _retainFigures);
            NoCutEdge = CreateGeometry(list3, _retainFigures);
            if (list4.Any())
            {
                MicroJointArrows = CreateGeometry(list4, _retainFigures);
            }
        }


        internal static void DrawLayer(CanvasRenderTarget target, IEnumerable<CamGeometry> shapes, float strokeWidth,
            Action<DrawingContext, IReadOnlyList<CamGeometry>> draw)
        {
            Rect? bounds = null;
            List<CamGeometry> visible = new();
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
            bool screenColors, IBrush fill) =>
            DrawShape(context.DrawGeometry, colors, strokeWidth, screenColors, fill,
                (settings.IsFillPartsWithColor, settings.ShowBevelSideObjects, settings.ShowBevelTopObjects, settings.ShowBevelBottomObjects));

        internal void DrawPreview(DrawingContext context, DisplayColors colors, float strokeWidth, bool fillShape)
        {
            IBrush fill = fillShape ? PartBrush(new Dictionary<string, IBrush>(), CamShape.DrawingFillColor) : null;
            DrawShape(context.DrawGeometry, colors, strokeWidth, screenColors: true, fill, (fillShape, true, true, true));
            DrawMicroJoints(context, colors, strokeWidth);
        }

        internal void DrawPrint(Action<IBrush, IPen, Geometry> drawGeometry, DisplayColors colors, float strokeWidth, bool fillShape)
        {
            IBrush fill = CamShape.IsShadowShape || !fillShape ? null : PartBrush(new Dictionary<string, IBrush>(), CamShape.DrawingFillColor);
            DrawShape(drawGeometry, colors, strokeWidth, screenColors: false, fill, (fillShape, true, true, true));
            Draw(drawGeometry, CreateGeometry(CamShape.CAMShapeParam.CommonCutObjects, _retainFigures),
                new Pen(colors.GetBrush(colors.CommonCutColor), strokeWidth));
            DrawMicroJoints(drawGeometry, colors, strokeWidth);
        }

        private void DrawShape(Action<IBrush, IPen, Geometry> drawGeometry, DisplayColors colors, float strokeWidth, bool screenColors,
            IBrush fill, (bool Fill, bool Side, bool Top, bool Bottom) options)
        {
            bool interactiveSelection = screenColors && CamShape.IsSelected;
            bool filled = !CamShape.IsShadowShape && options.Fill;
            if (options.Side)
            {
                Color outline = CamShape.IsShadowShape ? colors.ShadowShapeColor
                    : CamShape.IsSelected && (!filled || screenColors) ? colors.SelectedObjectColor : colors.DrawingColor;
                float outlineWidth = interactiveSelection ? 1.75f * strokeWidth : strokeWidth;
                IBrush highlight = interactiveSelection && filled ? colors.SelectedPartFill : null;
                Draw(drawGeometry, CloseShape, fill: filled ? fill : null);
                Draw(drawGeometry, CloseShape, fill: highlight);
                Stroke(CloseShape, outline, outlineWidth);

                if (filled && !CamShape.IsSelected && outerBevelFaces != null)
                {
                    DrawBevelFaces(drawGeometry);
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

            void Stroke(Geometry geometry, Color color, float width)
            {
                if (geometry == null)
                {
                    return;
                }

                if (screenColors && filled && options.Side && colors.GetStrokeCasing(color) is { } casing)
                {
                    Draw(drawGeometry, geometry, new Pen(casing, width + 1.5f * strokeWidth));
                }

                Draw(drawGeometry, geometry, new Pen(colors.GetBrush(color), width));
            }
        }

        internal void DrawMicroJoints(DrawingContext context, DisplayColors colors, float strokeWidth) =>
            DrawMicroJoints(context.DrawGeometry, colors, strokeWidth);

        private void DrawMicroJoints(Action<IBrush, IPen, Geometry> drawGeometry, DisplayColors colors, float strokeWidth)
        {
            Draw(drawGeometry, Microjoint, new Pen(colors.GetBrush(colors.BackgroundColor), strokeWidth));
            Draw(drawGeometry, MicroJointArrows, new Pen(colors.GetBrush(CamShape.IsSelected ? colors.BackgroundColor : colors.SelectedObjectColor), strokeWidth));
        }

        internal void DrawOutline(DrawingContext context, DisplayColors colors, float strokeWidth, IBrush fill)
        {
            Color outline = CamShape.IsShadowShape ? colors.ShadowShapeColor : colors.DrawingColor;
            Action<IBrush, IPen, Geometry> drawGeometry = (Action<IBrush, IPen, Geometry>)context.DrawGeometry;
            Draw(drawGeometry, CloseShape, new Pen(colors.GetBrush(outline), strokeWidth), fill);
            Draw(drawGeometry, Microjoint, new Pen(colors.GetBrush(colors.BackgroundColor), strokeWidth));
            Draw(drawGeometry, CutEdge, new Pen(colors.GetBrush(colors.CutEdgeColor), strokeWidth));
            Draw(drawGeometry, NoCutEdge, new Pen(colors.GetBrush(colors.NotCutEdgeColor), strokeWidth));
            Draw(drawGeometry, Marking, new Pen(colors.GetBrush(colors.MarkingColor), strokeWidth));
            Draw(drawGeometry, Open, new Pen(colors.GetBrush(colors.OpenShapeColor), strokeWidth));
        }

        internal static IBrush PartBrush(Dictionary<string, IBrush> brushes, string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return Brushes.Black;
            }

            if (!brushes.TryGetValue(text, out IBrush brush))
            {
                brushes.Add(text, brush = new SolidColorBrush(ParsePartColor(text)));
            }
            return brush;
        }

        private static Color ParsePartColor(string text)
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
                System.Drawing.Color legacy = (System.Drawing.Color)new System.Drawing.ColorConverter().ConvertFromString(text);
                return Color.FromArgb(legacy.A, legacy.R, legacy.G, legacy.B);
            }
            catch (Exception exception)
            {
                ExceptionHelper.LogError(exception);
                return Colors.Black;
            }
        }

        private static void Draw(Action<IBrush, IPen, Geometry> drawGeometry, Geometry geometry, IPen pen = null, IBrush fill = null)
        {
            if (geometry != null && (pen != null || fill != null))
            {
                drawGeometry(fill, pen, geometry);
            }
        }

        private void UpdateBounds()
        {
            bounds = null;
            foreach (Geometry geometry in new[] { CloseShape, Marking, Open, Microjoint, CutEdge, NoCutEdge, TopBevel,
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
            if (innerBevelFaces != null)
            {
                foreach (Geometry face in innerBevelFaces)
                {
                    Include(face);
                }
            }

            void Include(Geometry geometry)
            {
                if (geometry != null)
                {
                    bounds = bounds?.Union(geometry.Bounds) ?? geometry.Bounds;
                }
            }
        }

        internal Rect? GetGeometryBoundingBox()
        {
            if (CloseShape == null)
            {
                return null;
            }

            return BottomBevel != null ? CloseShape.Bounds.Union(BottomBevel.Bounds) : CloseShape.Bounds;
        }

        private void CreateBevelFaces()
        {
            if (!BevelShapeHelper.HasAnyBevelCloseShape(CamShape))
            {
                return;
            }

            List<List<Preview3DBevelHelper.PointsData>> outer = new();
            List<List<List<Preview3DBevelHelper.PointsData>>> inner = new();
            List<CAMShapeTool> camShapes = Preview3DBevelHelper.GetCamShapes(CamShape, ref outer, ref inner);
            bottomFace = CreateGeometry(camShapes[1], _retainFigures);
            outerBevelFaces = CreateOuterBevelFaces(outer[0], outer[1]);
            innerBevelFaces = inner.Select(pair => CreateInnerBevelFace(pair[0], pair[1])).ToList();
        }

        private void DrawBevelFaces(Action<IBrush, IPen, Geometry> drawGeometry)
        {
            Color fill = ParsePartColor(CamShape.DrawingFillColor);
            System.Drawing.Color baseColor = System.Drawing.Color.FromArgb(fill.A, fill.R, fill.G, fill.B);
            System.Drawing.Color light = DisplayColors.LightenPartFill(baseColor);
            System.Drawing.Color lighter = DisplayColors.LightenPartFill(light);
            System.Drawing.Color paler = DisplayColors.LightenPartFill(lighter);
            System.Drawing.Color palest = DisplayColors.LightenPartFill(paler);
            if (CamShape.CAMShapeParam.ClosedShapeOuterLayer.IsCircle)
            {
                Draw(drawGeometry, CloseShape, fill: Gradient(light, baseColor));
            }
            else
            {
                SolidColorBrush[] colors = new[] { Solid(lighter), Solid(paler), Solid(palest) };
                SolidColorBrush top = Solid(baseColor);
                for (int i = 0; i < outerBevelFaces.Count; i++)
                {
                    Draw(drawGeometry, outerBevelFaces[i], fill: i == 0 ? top : colors[i % 3]);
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

            static SolidColorBrush Solid(System.Drawing.Color color) => new(ToColor(color));
            static Color ToColor(System.Drawing.Color color) => Color.FromArgb(color.A, color.R, color.G, color.B);
            static LinearGradientBrush Gradient(System.Drawing.Color start, System.Drawing.Color end) => new()
            {
                StartPoint = new RelativePoint(100, 0, RelativeUnit.Absolute),
                EndPoint = new RelativePoint(100, 500, RelativeUnit.Absolute),
                GradientStops = [new GradientStop(ToColor(start), 0), new GradientStop(ToColor(end), 1)],
            };
        }

        private static PathFigure CreateFaceFigure(IReadOnlyList<Point> vertices) => new()
        {
            StartPoint = vertices[0],
            IsFilled = true,
            IsClosed = true,
            Segments = { new PolyLineSegment { Points = new Points(vertices.Skip(1)) } }
        };

        private static Geometry CreateFace(IReadOnlyList<Point> vertices) => new PathGeometry { Figures = { CreateFaceFigure(vertices) } };


        private static List<Geometry> CreateOuterBevelFaces(List<Preview3DBevelHelper.PointsData> list_4, List<Preview3DBevelHelper.PointsData> list_5)
        {
            List<Geometry> list = new();
            for (int num = 0; num < list_4.Count; num++)
            {
                Preview3DBevelHelper.PointsData pointsData = list_4[num];
                Preview3DBevelHelper.PointsData pointsData2 = list_5[num];
                int num2 = num + 1;
                int num3 = num - 1;
                List<Point> list2 = null;
                if (pointsData.ObjectType == CommonEnums.eShape.Circle)
                {
                    int num4 = 1;
                    int num5 = pointsData.Points.Count / 1;
                    for (int num6 = 0; num6 < num4; num6++)
                    {
                        list2 = new List<Point>();
                        int count = num5 * num6 - 1;
                        int count2 = num5 + 1;
                        list2.AddRange(from unitPoint_0 in pointsData.Points.Skip(count).Take(count2)
                                       select ToContourPoint(unitPoint_0));
                        if (num6 == num4 - 1)
                        {
                            list2.Add(ToContourPoint(pointsData.Points[0]));
                            list2.Add(ToContourPoint(pointsData2.Points[0]));
                        }
                        List<Point> list3 = (from unitPoint_0 in pointsData2.Points.Skip(count).Take(count2)
                                             select ToContourPoint(unitPoint_0)).ToList();
                        list3.Reverse();
                        list2.AddRange(list3);
                        list2.Add(list2[0]);
                        Geometry item = CreateFace(list2);
                        list.Add(item);
                    }
                    continue;
                }
                bool flag = num3 > -1 && list_5[num3].ObjectType == CommonEnums.eShape.Point;
                list2 = pointsData.Points.Select((UnitPoint unitPoint_0) => ToContourPoint(unitPoint_0)).ToList();
                if (num2 < list_4.Count)
                {
                    if (list_5[num2].ObjectType == CommonEnums.eShape.Point)
                    {
                        list2.AddRange(list_4[num2].Points.Select((UnitPoint unitPoint_0) => ToContourPoint(unitPoint_0)).ToList());
                        list2.Add(ToContourPoint(list_5[num2].Points[0]));
                        num++;
                    }
                    else if (list_5[num2].ObjectType == CommonEnums.eShape.Arc || list_5[num2].ObjectType == CommonEnums.eShape.Curve)
                    {
                        list2.AddRange(list_4[num2].Points.Select((UnitPoint unitPoint_0) => ToContourPoint(unitPoint_0)).ToList());
                        List<Point> list4 = list_5[num2].Points.Select((UnitPoint unitPoint_0) => ToContourPoint(unitPoint_0)).ToList();
                        list4.Reverse();
                        list2.AddRange(list4);
                        num++;
                    }
                }
                List<UnitPoint> list5 = pointsData2.Points.ToList();
                list5.Reverse();
                list2.AddRange(list5.Select((UnitPoint unitPoint_0) => ToContourPoint(unitPoint_0)).ToList());
                if (flag)
                {
                    if (list2.First() == list2.Last())
                    {
                        list2.Add(ToContourPoint(list_5[num3].Points[0]));
                    }
                    else
                    {
                        List<Point> list6 = list_5[num3].Points.Select((UnitPoint unitPoint_0) => ToContourPoint(unitPoint_0)).ToList();
                        list6.Reverse();
                        list2.AddRange(list6);
                    }
                }
                list2.Add(list2[0]);
                Geometry item2 = CreateFace(list2);
                list.Add(item2);
            }
            return list.OrderByDescending(face => face.Bounds.Width).ToList();
        }

        private static Geometry CreateInnerBevelFace(List<Preview3DBevelHelper.PointsData> list_4, List<Preview3DBevelHelper.PointsData> list_5)
        {
            PathGeometry pathGeometry = new();
            for (int num = 0; num < list_4.Count; num++)
            {
                Preview3DBevelHelper.PointsData pointsData = list_4[num];
                Preview3DBevelHelper.PointsData pointsData2 = list_5[num];
                int num2 = num + 1;
                List<Point> list = pointsData.Points.Select((UnitPoint unitPoint_0) => ToContourPoint(unitPoint_0)).ToList();
                if (pointsData.ObjectType == CommonEnums.eShape.Circle)
                {
                    list.Add(list[0]);
                }
                if (num2 < list_4.Count && list_5[num2].ObjectType == CommonEnums.eShape.Point)
                {
                    list.AddRange((from unitPoint_0 in list_4[num2].Points.Skip(1)
                                   select ToContourPoint(unitPoint_0)).ToList());
                    list.Add(ToContourPoint(list_5[num2].Points[0]));
                    num++;
                }
                if (pointsData2.ObjectType == CommonEnums.eShape.Point)
                {
                    list.Add(ToContourPoint(pointsData2.Points[0]));
                }
                else
                {
                    List<UnitPoint> list2 = pointsData2.Points.ToList();
                    list2.Reverse();
                    if (pointsData2.ObjectType == CommonEnums.eShape.Circle)
                    {
                        list2.Add(list2[0]);
                    }
                    list.AddRange(list2.Select((UnitPoint unitPoint_0) => ToContourPoint(unitPoint_0)).ToList());
                }
                Point point = list[0];
                list.Add(point);
                pathGeometry.Figures.Add(CreateFaceFigure(list));
            }
            return pathGeometry;
        }

        private List<IDrawObject> method_24(CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list = new();
            List<IDrawObject> list2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
            if (!closeShapeTool_0.CloseShapeParam.DrawingObjects.Any(LeadHelper.HasMicroJoint))
            {
                return null;
            }
            for (int i = 0; i < list2.Count; i++)
            {
                IDrawObject drawObject = list2[i];
                List<IDrawObject> list3 = new();
                if (i == 0 && LeadHelper.HasMicroJoint(drawObject) && !drawObject.ShapeParam.HasBevel())
                {
                    int num = list2.Count - 1;
                    IDrawObject drawObject2 = list2[num];
                    while (LeadHelper.HasMicroJoint(drawObject2))
                    {
                        list3.Add(drawObject2);
                        list2.RemoveAt(num);
                        num--;
                        if (num == 0 || list2.Count == 0)
                        {
                            break;
                        }
                        drawObject2 = list2[num];
                    }
                    list3.Reverse();
                }
                while (LeadHelper.HasMicroJoint(drawObject) && !drawObject.ShapeParam.HasBevel())
                {
                    list3.Add(drawObject);
                    i++;
                    if (i >= list2.Count)
                    {
                        break;
                    }
                    drawObject = list2[i];
                }
                if (list3.Count == 0)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = list3.First().GetPolylinePoints(isAllPoints: false);
                UnitPoint unitPoint = polylinePoints[0];
                UnitPoint unitPoint_ = polylinePoints[1];
                if (list3.Count > 1)
                {
                    UnitPoint[] polylinePoints2 = list3[1].GetPolylinePoints(isAllPoints: false);
                    if (polylinePoints2.First().EqualsInPrecision4(unitPoint) || polylinePoints2.Last().EqualsInPrecision4(unitPoint))
                    {
                        unitPoint = polylinePoints.Last();
                        unitPoint_ = polylinePoints[polylinePoints.Length - 2];
                    }
                }
                list.AddRange(CreateMicroJointArrowLines(unitPoint, unitPoint_));
                polylinePoints = list3.Last().GetPolylinePoints(isAllPoints: false);
                unitPoint = polylinePoints.Last();
                unitPoint_ = polylinePoints[polylinePoints.Length - 2];
                if (list3.Count > 1)
                {
                    UnitPoint[] polylinePoints3 = list3[list3.Count - 2].GetPolylinePoints(isAllPoints: false);
                    if (polylinePoints3.First().EqualsInPrecision4(unitPoint) || polylinePoints3.Last().EqualsInPrecision4(unitPoint))
                    {
                        unitPoint = polylinePoints[0];
                        unitPoint_ = polylinePoints[1];
                    }
                }
                list.AddRange(CreateMicroJointArrowLines(unitPoint, unitPoint_));
            }
            return list;
        }

        public List<IDrawObject> CreateMicroJointArrowLines(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            double double_ = 5.0 * CommonConstants.MMScan;
            double num = ConversionHelper.DegressToRadians(45.0);
            double num2 = LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_0, num2 + num + Math.PI, double_, bool_0: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_0, num2 - num + Math.PI, double_, bool_0: false);
            List<IDrawObject> list = new();
            list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_0, p)));
            list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_0, p2)));
            return list;
        }

    }
}
