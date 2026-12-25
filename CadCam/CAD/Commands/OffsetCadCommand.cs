using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class OffsetCadCommand : BaseCommand
    {
        private List<IDrawObject> HitList { get; set; }

        internal OffsetCadParameter CommandParam { get; }

        private bool IsCloseShapeOffset { get; set; }

        public OffsetCadCommand()
        {
            IsCloseShapeOffset = false;
            HitList = [];
            CommandParam = new OffsetCadParameter();
        }

        public override async void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Dimension, CommonEnums.EShape.Image)];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            if (CurrentCanvas.DataModel.SelectedCount > 1)
            {
                IsCloseShapeOffset = true;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                HitList = list;
                await OffsetShapes(UnitPoint.Empty).ConfigureAwait(true);
            }
            else if (CurrentCanvas.DataModel.SelectedCount == 1 && list.First().IsCloseShape)
            {
                IsCloseShapeOffset = true;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                HitList = list;
                await OffsetShapes(UnitPoint.Empty).ConfigureAwait(true);
            }
            else if (CurrentCanvas.DataModel.SelectedCount == 1)
            {
                if (CurrentCanvas.DataModel.ActiveDrawingObjects.First() is SplineTool)
                {
                    IsCloseShapeOffset = true;
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    HitList = list;
                    await OffsetShapes(UnitPoint.Empty).ConfigureAwait(true);
                }
                else
                {
                    IsCloseShapeOffset = false;
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    HitList = list;
                    await OffsetSingleShape(UnitPoint.Empty).ConfigureAwait(true);
                }
            }
            else
            {
                IsCloseShapeOffset = false;
                CurrentCanvas.SetCommand(new NoneCommand());
                ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
            }
        }

        public override async void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (IsCloseShapeOffset)
                {
                    await OffsetShapes(MousePoint).ConfigureAwait(true);
                }
                else
                {
                    HitList = hitList;
                    await OffsetSingleShape(MousePoint).ConfigureAwait(true);
                }
                ShowCommandStatus(CurrentCommandStatusExtended);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("OFFSET",
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "INPUT_THE_OFFSET_VALUE"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_OFFSET_SIDE"));
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is not null and CadCanvas;
        }

        private bool RunOffset(OffsetCadParameter offsetParam)
        {
            List<IDrawObject> results = [];
            foreach (OffsetCadParameter.OffsetData offset in offsetParam.Data.OffsetDrawObjs)
            {
                if (OffsetObject(offset.DrawingObject, offset.OffsetBy, offset.OffsetSide, CurrentCanvas) is not IDrawObject shape)
                {
                    return false;
                }
                results.Add(shape);
            }
            foreach (IDrawObject shape in results)
            {
                shape.IsSelected = false;
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, shape);
            }
            return results.Count > 0;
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
                Arc3Tool { ObjectType: CommonEnums.EShape.Arc3 } arc3 => OffsetArc3(arc3, offsetBy, unitPoint),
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
                if (!LineHelper.FindApparentIntersectPoint(segment, vertical, bool0: false, bool1: true).IsEmpty)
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
            List<UnitPoint> points = [startPoint];
            List<UnitPoint> corners = points;
            for (int index = 0; index < offsetSegments.Count - 1; index++)
            {
                LineTool current = offsetSegments[index];
                LineTool next = offsetSegments[index + 1];
                UnitPoint corner = LineHelper.FindApparentIntersectPoint(current, next, bool0: true, bool1: true);
                corners.Add(corner);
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
                UnitPoint offsetStart = HitUtil.LineEndpoint(anchor, offsetDirection, offsetBy, bool0: false);
                UnitPoint offsetEnd = HitUtil.LineEndpoint(offsetStart, alongAngle, distance, bool0: false);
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
                return closeShapeTool.Offset(offsetBy, isInsideOffset, bool1: true);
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
            int i = 0;
            while (true)
            {
                if (i < rectangleParam.Points.Length)
                {
                    if (i < rectangleParam.Points.Length - 1)
                    {
                        if (LineHelper.IsPointInLine(rectangleParam.Points[i], rectangleParam.Points[i + 1], sidePoint, pointTolerance))
                        {
                            return true;
                        }
                    }
                    else if (LineHelper.IsPointInLine(rectangleParam.Points[i], rectangleParam.Points[0], sidePoint, pointTolerance))
                    {
                        break;
                    }
                    i++;
                    continue;
                }
                return false;
            }
            return true;
        }

        private async Task OffsetSingleShape(UnitPoint offsetSide)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        if (HitList.Count == 0)
                        {
                            break;
                        }
                        if (HitList.Count > 1)
                        {
                            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"),
                                CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error).ConfigureAwait(true);
                            break;
                        }
                        IDrawObject? drawingObject = HitList.FirstOrDefault();
                        if (drawingObject == null)
                        {
                            break;
                        }
                        OffsetShapeCadParam? offsetShapeCadParam = await EditOffsetSettings().ConfigureAwait(true);
                        if (offsetShapeCadParam == null)
                        {
                            CurrentCanvas.SetCommand(new NoneCommand());
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                            break;
                        }
                        CommandParam.KeepOrigianlShape = offsetShapeCadParam.KeepOriginalShape;
                        CommandParam.OffsetBy = offsetShapeCadParam.OffsetBy;
                        if (CommandParam.Data.OffsetDrawObjs.Count == 0)
                        {
                            CommandParam.Data.OffsetDrawObjs.Add(new OffsetCadParameter.OffsetData
                            {
                                DrawingObject = drawingObject,
                                OffsetBy = offsetShapeCadParam.OffsetBy
                            });
                            drawingObject.IsSelected = true;
                        }
                        else
                        {
                            OffsetCadParameter.OffsetData? existing = CommandParam.Data.OffsetDrawObjs.FirstOrDefault(data => data.DrawingObject == drawingObject);
                            if (existing == null)
                            {
                                CommandParam.Data.OffsetDrawObjs.Add(new OffsetCadParameter.OffsetData
                                {
                                    DrawingObject = drawingObject,
                                    OffsetBy = offsetShapeCadParam.OffsetBy
                                });
                                drawingObject.IsSelected = true;
                            }
                            else
                            {
                                _ = CommandParam.Data.OffsetDrawObjs.Remove(existing);
                                drawingObject.IsSelected = false;
                            }
                        }
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        OffsetCadParameter.OffsetData? offsetData = CommandParam.Data.OffsetDrawObjs.LastOrDefault();
                        if (offsetData != null)
                        {
                            offsetData.OffsetSide = offsetSide;
                        }
                        CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        if (RunOffset(CommandParam) && !CommandParam.KeepOrigianlShape)
                        {
                            CurrentCanvas.DeleteSelectedObjets();
                        }
                        CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        CurrentCanvas.DeselectShapes();
                        CurrentCanvas.SetCommand(new NoneCommand());
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                        CurrentCanvas.DoInvalidate();
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        private async Task OffsetShapes(UnitPoint sidePoint)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        if (HitList.Count == 0)
                        {
                            break;
                        }
                        OffsetShapeCadParam? offsetShapeCadParam = await EditOffsetSettings().ConfigureAwait(true);
                        if (offsetShapeCadParam == null)
                        {
                            CurrentCanvas.SetCommand(new NoneCommand());
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                            break;
                        }
                        CommandParam.KeepOrigianlShape = offsetShapeCadParam.KeepOriginalShape;
                        CommandParam.OffsetBy = offsetShapeCadParam.OffsetBy;
                        HitList.ForEach(drawObject =>
                        {
                            drawObject.IsSelected = true;
                        });
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        List<IDrawObject> contourShapes = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(HitList, bool0: false);
                        CAMShapeTool? camShape = CommonCanvas.CreateCAMShape(contourShapes);
                        if (camShape == null)
                        {
                            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"),
                                CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxIcon.Error).ConfigureAwait(true);
                            CurrentCanvas.SetCommand(new NoneCommand());
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                            break;
                        }
                        bool offsetInside = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInsideContour(sidePoint);
                        CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        OffsetShape offsetShape = new()
                        {
                            KeepOriginalShape = CommandParam.KeepOrigianlShape,
                            OffsetBy = CommandParam.OffsetBy,
                            OffsetInside = offsetInside
                        };
                        OffsetShape settings = offsetShape;
                        OffsetCAD.ProcessOffsetSharpCorner(CurrentCanvas, camShape, settings);
                        CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        CurrentCanvas.DeselectShapes();
                        CurrentCanvas.SetCommand(new NoneCommand());
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                        CurrentCanvas.DoInvalidate();
                        break;
                    }
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        private async Task<OffsetShapeCadParam?> EditOffsetSettings()
        {
            OffsetShapeCadParam settings = CurrentCanvas.ConfigurationSettings.OffsetInputCadParam;
            OffsetShapeCadParam offsetShapeCadParam = new() { OffsetBy = settings.OffsetBy, KeepOriginalShape = settings.KeepOriginalShape };
            if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.OffsetCAD, offsetShapeCadParam).ConfigureAwait(true))
            {
                return null;
            }

            CurrentCanvas.ConfigurationSettings.OffsetInputCadParam = offsetShapeCadParam;
            Configuration.Save(CurrentCanvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            CurrentCanvas.UpdateConfiguration();
            return offsetShapeCadParam;
        }
    }
}
