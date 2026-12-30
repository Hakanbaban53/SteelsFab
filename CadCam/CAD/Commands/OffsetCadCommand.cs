using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class OffsetCadCommand : BaseCommand, IToolWithSettings, IToolWithPreview
    {
        private List<IDrawObject> shapes = [];

        private bool isContour;

        private CadToolSettings? settings;

        private DrawingNumericTextBox? distance;

        private CheckBox? keepOriginal;

        private RadioButton? inside;

        private Panel? side;

        private TextBlock? sideHeading;

        private Button? apply;

        private List<CAMShapeTool>? contours;

        public IReadOnlyList<IDrawObject> Preview { get; private set; } = [];

        public CadToolSettings Settings => settings ??= CreateSettings();

        private CadToolSettings CreateSettings()
        {
            OffsetShapeCadParam saved = CurrentCanvas.ConfigurationSettings.OffsetInputCadParam;
            CadToolSettings created = new(CadToolSettings.Text("Wpf.mainwindow.Offset"));
            distance = created.AddNumber(created.AddGroup(), "toolDistance", CadToolSettings.Text("CadPanel.Distance"), saved.OffsetBy);
            sideHeading = created.Add(CadSidePanel.Heading("CadPanel.Side"));
            (side, _, inside) = created.AddChoice("toolSide", CadToolSettings.Text("CadPanel.Outside"), CadToolSettings.Text("CadPanel.Inside"));
            keepOriginal = created.AddCheck("toolKeepOriginal", CadToolSettings.Text("CadPanel.KeepOriginal"), saved.KeepOriginalShape);
            apply = created.AddApply(() =>
            {
                if (isContour)
                {
                    OffsetContours(_ => inside.IsChecked == true);
                }
            });
            distance.TextChanged += (_, _) => UpdatePreview();
            inside.IsCheckedChanged += (_, _) => UpdatePreview();
            return created;
        }

        public override void Cancel()
        {
            Preview = [];
            CurrentCanvas.DoInvalidate();
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType == CommandEnums.CommandSenderType.MouseMove && shapes.Count > 0 && !isContour)
            {
                MousePoint = mousePoint;
                UpdatePreview();
            }
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                UseShapes([.. CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Dimension, CommonEnums.EShape.Image)]);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }

            MousePoint = mousePoint;
            if (shapes.Count == 0)
            {
                UseShapes([.. hitList.Where(shape => shape.ObjectType is not (CommonEnums.EShape.Dimension or CommonEnums.EShape.Image))]);
            }
            else if (isContour)
            {
                OffsetContours(shape => shape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInsideContour(mousePoint));
            }
            else
            {
                OffsetOpenShape(mousePoint);
            }
        }

        /// <summary>Takes the shapes to offset, or waits for a pick when there are none.</summary>
        private void UseShapes(List<IDrawObject> picked)
        {
            shapes = picked;
            contours = null;
            isContour = shapes.Count > 1 || (shapes.Count == 1 && (shapes[0].IsCloseShape || shapes[0] is SplineTool));
            shapes.ForEach(shape => shape.IsSelected = true);
            _ = Settings;
            // An open line has no inside; its side is picked on the drawing.
            side!.IsVisible = isContour || shapes.Count == 0;
            side.IsEnabled = apply!.IsEnabled = isContour;
            apply.IsVisible = sideHeading!.IsVisible = side.IsVisible;
            ShowCommandStatus(shapes.Count == 0 ? CommandEnums.CommandStatusExtended.Step1 : CommandEnums.CommandStatusExtended.Step2);
            UpdatePreview();
            CurrentCanvas.DoInvalidate();
        }

        private void UpdatePreview()
        {
            Preview = [];
            if (distance == null || shapes.Count == 0 || !Settings.TryRead(distance, out double offsetBy, reportError: false))
            {
                CurrentCanvas.DoInvalidate();
                return;
            }

            if (isContour)
            {
                Preview = CreateContourOffsets(offsetBy, inside?.IsChecked == true) ?? [];
            }
            else if (OffsetObject(shapes[0], offsetBy, MousePoint, CurrentCanvas) is { } result)
            {
                Preview = [result];
            }

            CurrentCanvas.DoInvalidate();
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("OFFSET",
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_SHAPE"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_OFFSET_SIDE"));
            Settings.Hint = shapes.Count == 0 ? CurrentCanvas.GetStatusBarMessage("SELECT_SHAPE")
                : isContour ? CadToolSettings.Text("CadPanel.OffsetHint")
                : CurrentCanvas.GetStatusBarMessage("SELECT_OFFSET_SIDE");
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is not null and CadCanvas;
        }

        private void OffsetOpenShape(UnitPoint sidePoint)
        {
            if (!Settings.TryRead(distance!, out double offsetBy))
            {
                return;
            }

            if (OffsetObject(shapes[0], offsetBy, sidePoint, CurrentCanvas) is not IDrawObject result)
            {
                Settings.ShowError(CommonFunction.GetUIMessage("Offset_Failure_Warning"));
                return;
            }

            result.IsSelected = false;
            Finish([result], offsetBy);
        }

        private void OffsetContours(Func<CAMShapeTool, bool> isInside)
        {
            if (!Settings.TryRead(distance!, out double offsetBy))
            {
                return;
            }

            List<CAMShapeTool> outlines = contours ??= Contours();
            if (outlines.Count == 0)
            {
                CurrentCanvas.DeselectShapes();
                UseShapes([]);
                Settings.ShowError(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"));
                return;
            }

            bool inwards = outlines.Exists(contour => isInside(contour));
            if (CreateContourOffsets(offsetBy, inwards) is not { } results)
            {
                Settings.ShowError(CommonFunction.GetUIMessage("Offset_Failure_Warning"));
                return;
            }

            Finish(results, offsetBy);
        }

        private List<IDrawObject>? CreateContourOffsets(double offsetBy, bool inwards)
        {
            List<IDrawObject> results = [];
            foreach (CAMShapeTool contour in contours ??= Contours())
            {
                if (OffsetCAD.OffsetShapeCopy(contour, offsetBy, inwards) is not { } result)
                {
                    return null;
                }

                results.AddRange(result.GetDrawingObjects());
            }

            return results;
        }

        /// <summary>The picked shapes as outlines with their holes; holes picked without their plate each stand alone.</summary>
        private List<CAMShapeTool> Contours()
        {
            List<IDrawObject> parts = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(shapes, convertFullEllipses: false);
            List<ContourNode> outlines = ContourHierarchy.BuildTree(CloseShapeTool.GetClosedShapes([.. parts])) ?? [];
            if (outlines.Count == 1 && outlines[0].Children.All(hole => hole.Children.Count == 0))
            {
                return CommonCanvas.CreateCAMShape(parts) is { } single ? [single] : [];
            }

            List<CAMShapeTool> contours = [];
            for (int index = 0; index < outlines.Count; index++)
            {
                ContourNode outline = outlines[index];
                if (CommonCanvas.CreateCAMShape([.. outline.Shape.CloseShapeParam.DrawingObjects,
                    .. outline.Children.SelectMany(hole => hole.Shape.CloseShapeParam.DrawingObjects)]) is not { } contour)
                {
                    return [];
                }

                contours.Add(contour);
                // A plate lying in a hole is an outline again.
                outlines.AddRange(outline.Children.SelectMany(hole => hole.Children));
            }

            return contours;
        }

        /// <summary>Adds the result in one undo step, keeps the settings for next time and ends the tool.</summary>
        private void Finish(List<IDrawObject> results, double offsetBy)
        {
            Preview = [];
            OffsetShapeCadParam used = new() { OffsetBy = offsetBy, KeepOriginalShape = keepOriginal!.IsChecked == true };
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, results);
            if (!used.KeepOriginalShape)
            {
                CurrentCanvas.DataModel.DeleteObjects(CurrentCanvas.DataModel.SelectedObjects);
            }

            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CurrentCanvas.ConfigurationSettings.OffsetInputCadParam = used;
            Configuration.Save(CurrentCanvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            CurrentCanvas.UpdateConfiguration();
            CurrentCanvas.DeselectShapes();
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.SetStatusBarMessage(string.Empty);
            CurrentCanvas.DoInvalidate();
        }

        private static IDrawObject? OffsetObject(IDrawObject drawObject, double offsetBy, UnitPoint unitPoint, ICanvas canvas)
        {
            return drawObject switch
            {
                PointTool { ObjectType: CommonEnums.EShape.Point } point => OffsetPoint(point, offsetBy, unitPoint),
                OvalTool { ObjectType: CommonEnums.EShape.Oval } oval => OffsetOval(oval, offsetBy, unitPoint),
                SplineTool { ObjectType: CommonEnums.EShape.Spline } spline => OffsetSpline(spline, offsetBy, unitPoint),
                LineTool { ObjectType: CommonEnums.EShape.Line } line => OffsetLine(line, offsetBy, unitPoint),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => OffsetArc(arc, offsetBy, unitPoint),
                RectangleTool { ObjectType: CommonEnums.EShape.Rectangle } rectangle => OffsetRectangle(rectangle, offsetBy, unitPoint, canvas),
                PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyLine => OffsetPolyLine(polyLine, offsetBy, unitPoint),
                { ObjectType: CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.Polygon or CommonEnums.EShape.ClosedShape } => OffsetContour(drawObject, offsetBy, unitPoint),
                Arc3Tool { ObjectType: CommonEnums.EShape.Arc3 } otherArc => OffsetArc3(otherArc, offsetBy, unitPoint),
                _ => null,
            };
        }

        private static SplineTool? OffsetSpline(SplineTool spline, double offsetBy, UnitPoint sidePoint)
        {
            List<LineTool> segments = [.. PolyLineTool.GetLines(spline.SplineParam.ControlPoints).OfType<LineTool>()];
            if (segments.Count == 0)
            {
                return null;
            }
            LineParameter verticalParam = new(sidePoint, new UnitPoint(sidePoint.XWhole, sidePoint.YWhole + 1.0));
            LineTool vertical = LineTool.GetLine(verticalParam);
            double turnDegrees = 0.0;
            for (int i = 0; i < segments.Count; i++)
            {
                LineTool segment = segments[i];
                if (!LineHelper.FindApparentIntersectPoint(segment, vertical, requireOnFirst: false, requireOnSecond: true).IsEmpty)
                {
                    UnitPoint midpoint = LineHelper.LineMidpoint(segment.LineParam.StartPoint, segment.LineParam.EndPoint);
                    turnDegrees = LineHelper.LineAngle(midpoint, sidePoint);
                    turnDegrees -= segment.LineParam.Angle;
                    break;
                }
            }
            if (turnDegrees == 0.0)
            {
                double minX = spline.SplineParam.ControlPoints.Min(point => point.XWhole);
                if (sidePoint.XWhole < minX)
                {
                    LineTool firstSegment = segments[0];
                    UnitPoint firstMidpoint = LineHelper.LineMidpoint(firstSegment.LineParam.StartPoint, firstSegment.LineParam.EndPoint);
                    UnitPoint firstOffsetPoint = HitUtil.LineEndpoint(firstMidpoint, ConversionHelper.DegressToRadians(firstSegment.LineParam.Angle) + (Math.PI / 2.0), offsetBy);
                    if (firstOffsetPoint.XWhole > firstMidpoint.XWhole)
                    {
                        firstOffsetPoint = HitUtil.LineEndpoint(firstMidpoint, ConversionHelper.DegressToRadians(firstSegment.LineParam.Angle) - (Math.PI / 2.0), offsetBy);
                    }
                    turnDegrees = 0.0 - (LineHelper.LineAngle(firstMidpoint, firstOffsetPoint) - firstSegment.LineParam.Angle);
                }
                else
                {
                    LineTool lastSegment = segments.Last();
                    UnitPoint lastMidpoint = LineHelper.LineMidpoint(lastSegment.LineParam.StartPoint, lastSegment.LineParam.EndPoint);
                    UnitPoint lastOffsetPoint = HitUtil.LineEndpoint(lastMidpoint, ConversionHelper.DegressToRadians(lastSegment.LineParam.Angle) - (Math.PI / 2.0), offsetBy);
                    if (lastOffsetPoint.XWhole < lastMidpoint.XWhole)
                    {
                        lastOffsetPoint = HitUtil.LineEndpoint(lastMidpoint, ConversionHelper.DegressToRadians(lastSegment.LineParam.Angle) + (Math.PI / 2.0), offsetBy);
                    }
                    turnDegrees = LineHelper.LineAngle(lastMidpoint, lastOffsetPoint) - lastSegment.LineParam.Angle;
                }
            }
            List<LineTool> offsetSegments = [];
            double turn = ConversionHelper.DegressToRadians(turnDegrees);
            foreach (LineTool source in segments)
            {
                LineParameter lineParam = source.LineParam;
                double direction = ConversionHelper.DegressToRadians(lineParam.Angle) + turn;
                UnitPoint sourceMidpoint = LineHelper.LineMidpoint(lineParam.StartPoint, lineParam.EndPoint);
                UnitPoint target = HitUtil.LineEndpoint(sourceMidpoint, direction, offsetBy);
                if (OffsetLine(source, offsetBy, target) is not LineTool offsetSegment)
                {
                    return null;
                }
                offsetSegments.Add(offsetSegment);
            }
            UnitPoint startPoint = offsetSegments.First().LineParam.StartPoint;
            UnitPoint endPoint = offsetSegments.Last().LineParam.EndPoint;
            List<UnitPoint> corners = [startPoint];
            for (int index = 0; index < offsetSegments.Count - 1; index++)
            {
                corners.Add(LineHelper.FindApparentIntersectPoint(offsetSegments[index], offsetSegments[index + 1], requireOnFirst: true, requireOnSecond: true));
            }
            corners.Add(endPoint);
            IShapeParameter shapeParameter = spline.SplineParam.CloneParameter();
            shapeParameter.Points = [.. corners];
            return (SplineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Spline, shapeParameter);
        }

        private static LineTool? OffsetLine(LineTool line, double offsetBy, UnitPoint sidePoint)
        {
            UnitPoint start = new(line.LineParam.StartPoint);
            UnitPoint end = new(line.LineParam.EndPoint);
            UnitPoint side = new(sidePoint);
            double distance = PointHelper.Distance(start, end);
            double lineAngle = LineHelper.LineAngleR(start, end, 0.0);
            double baseAngle = lineAngle;
            bool reversed;
            double halfStart;
            double halfEnd;
            UnitPoint anchor;
            if (reversed = baseAngle >= Math.PI)
            {
                halfStart = baseAngle - Math.PI;
                halfEnd = baseAngle;
                anchor = end;
                baseAngle = halfStart;
            }
            else
            {
                halfStart = baseAngle;
                halfEnd = baseAngle + Math.PI;
                anchor = start;
            }
            if (sidePoint != UnitPoint.Empty)
            {
                double sideAngle = LineHelper.LineAngleR(anchor, side, 0.0);
                double testAngle = sideAngle;
                double offsetDirection = (!(testAngle >= halfStart) || testAngle > halfEnd) ? 4.71238898038469 : (Math.PI / 2.0);
                offsetDirection += baseAngle;
                double alongAngle = baseAngle;
                UnitPoint offsetStart = HitUtil.LineEndpoint(anchor, offsetDirection, offsetBy, isRounded: false);
                UnitPoint offsetEnd = HitUtil.LineEndpoint(offsetStart, alongAngle, distance, isRounded: false);
                LineParameter shapeParam = reversed ? new LineParameter(offsetEnd, offsetStart) : new LineParameter(offsetStart, offsetEnd);
                return (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam);
            }
            return null;
        }

        private static ArcTool? OffsetArc(ArcTool arc, double offsetBy, UnitPoint sidePoint)
        {
            double distance = PointHelper.Distance(arc.ArcParam.CenterPoint, sidePoint);
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromDrawObject(arc);
            return arc.Offset(offsetBy, distance < arc.ArcParam.Radius, closeShape) as ArcTool;
        }

        private static Arc3Tool? OffsetArc3(Arc3Tool arc, double offsetBy, UnitPoint sidePoint)
        {
            double distance = PointHelper.Distance(arc.Arc3Param.CenterPoint, sidePoint);
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromDrawObject(arc);
            return arc.Offset(offsetBy, distance < arc.Arc3Param.Radius, closeShape) as Arc3Tool;
        }

        private static RectangleTool? OffsetRectangle(RectangleTool rectangle, double offsetBy, UnitPoint sidePoint, ICanvas canvas)
        {
            bool isInsideOffset = IsInsideOrOnRectangle(rectangle, sidePoint, canvas.CoOrdinateSys.GetHitWidth());
            return OffsetHelper.OffsetRectangle(rectangle.RectangleParam, offsetBy, isInsideOffset) is RectangleParameter offset
                ? (RectangleTool)ShapeFactory.CreateShape(CommonEnums.EShape.Rectangle, offset)
                : null;
        }

        private static OvalTool? OffsetOval(OvalTool oval, double offsetBy, UnitPoint sidePoint)
        {
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes(oval.OvalParam.DrawingObjects);
            if (contour is null)
            {
                return null;
            }
            bool isInsideOffset = contour.IsPointInside(sidePoint);
            return OffsetHelper.OffsetOval(oval.OvalParam, offsetBy, isInsideOffset) is OvalParameter offset
                ? (OvalTool)ShapeFactory.CreateShape(CommonEnums.EShape.Oval, offset)
                : null;
        }

        private static IDrawObject? OffsetContour(IDrawObject drawObject, double offsetBy, UnitPoint sidePoint)
        {
            if (drawObject is CloseShapeTool closeShapeTool)
            {
                bool isInsideOffset = closeShapeTool.IsPointOnOrInside(sidePoint);
                return closeShapeTool.Offset(offsetBy, isInsideOffset, keepSource: true);
            }
            List<IDrawObject> list = [drawObject];
            if (CloseShapeTool.GetClosedShapes(list).FirstOrDefault() is not CloseShapeTool closeShape)
            {
                return null;
            }
            bool isInside = closeShape.IsPointOnOrInside(sidePoint);
            return closeShape.Offset(offsetBy, isInside, closeShape) is CloseShapeTool offsetContour
                ? offsetContour.CloseShapeParam.DrawingObjects.FirstOrDefault()
                : null;
        }

        private static PolyLineTool? OffsetPolyLine(PolyLineTool polyLine, double offsetBy, UnitPoint sidePoint)
        {
            PolyLineTool copy = (PolyLineTool)polyLine.Clone();
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(copy);
            bool isInsideOffset = closeShapeTool.IsPointInside(sidePoint);
            return polyLine.Offset(offsetBy, isInsideOffset, closeShapeTool) as PolyLineTool;
        }

        private static PointTool OffsetPoint(PointTool point, double length, UnitPoint sidePoint)
        {
            PointTool moved = (PointTool)point.Clone();
            double angle = LineHelper.LineAngleR(moved.PointParam.Point, sidePoint, 0.0);
            moved.PointParam.Point = HitUtil.LineEndpointFloating(moved.PointParam.Point, angle, length, roundToWhole: false);
            return moved;
        }

        private static bool IsInsideOrOnRectangle(RectangleTool rectangle, UnitPoint sidePoint, double pointTolerance)
        {
            RectangleParameter rectangleParam = rectangle.RectangleParam;
            if (ScreenUtils.GetRect(rectangleParam.Points).Contains(new PointF(sidePoint.XWhole, sidePoint.YWhole)))
            {
                return true;
            }
            if (CircleHelper.PointInPoint(rectangle.GetCenterPoint(), sidePoint, pointTolerance))
            {
                return true;
            }
            UnitPoint[] points = rectangleParam.Points;
            for (int i = 0; i < points.Length; i++)
            {
                if (LineHelper.IsPointInLine(points[i], points[(i + 1) % points.Length], sidePoint, pointTolerance))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
