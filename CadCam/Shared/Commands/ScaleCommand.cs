using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class ScaleCommand : BaseCommand
    {
        public UnitPoint OriginPoint { get; set; }

        public ScaleCommand()
        {
            CaptureSnapPoint = true;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
                {
                    _ = EditScaleAsync();
                }
                else if (commandSenderType == CommandEnums.CommandSenderType.MouseMove)
                {
                    CurrentCanvas.DoInvalidate();
                }
                ShowCommandStatus(CurrentCommandStatusExtended);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            Execute(mousePoint, commandSenderType);
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("SCALE",
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_REFERENCE_POINT"),
                (CommandEnums.CommandStatusExtended.Step2, "INPUT_SCALE_VALUE"));
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas is not null and CadCanvas)
            {
                if (CurrentCanvas.DataModel.SelectedCount == 0)
                {
                    CurrentCanvas.SetCommand(new NoneCommand());
                    _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"),
                        CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                    return false;
                }
                return true;
            }
            return false;
        }

        private async Task EditScaleAsync()
        {
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step1)
            {
                return;
            }
            OriginPoint = MousePoint;
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            CadCanvas canvas = (CadCanvas)CurrentCanvas;
            ScaleInputParam saved = canvas.ConfigurationSettings.ScaleInput;
            ScaleInputParam draft = new()
            {
                CurrentScalingFactor = saved.CurrentScalingFactor,
                DesiredScalingFactor = saved.DesiredScalingFactor,
                ScalingFactor = saved.ScalingFactor
            };
            bool accepted;
            if (canvas.PresentScaleInput is { } present)
            {
                accepted = await present(draft).ConfigureAwait(true);
            }
            else if (canvas.GetOwnerWindow() is { IsVisible: true } owner)
            {
                DrawingInputWindow window = new(draft, showMouseInput: true, inlineActions: false);
                DialogHelper.ApplyDialogResources(window, "frminputdialogv2");
                DialogHelper.FitToWorkingArea(owner, window);
                await window.ShowDialog(owner).ConfigureAwait(true);
                accepted = window.Accepted;
            }
            else
            {
                accepted = false;
            }

            if (canvas.CurrentCommand != this)
            {
                return;
            }

            if (!accepted)
            {
                Finish();
                return;
            }

            canvas.ConfigurationSettings.ScaleInput = draft;
            Configuration.Save(canvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            canvas.UpdateConfiguration();
            List<IDrawObject> list = ScaleShapes(canvas.DataModel.SelectedObjects, OriginPoint, draft.ScalingFactor, draft.ScalingFactor);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            list.ForEach(shape =>
            {
                shape.IsSelected = false;
            });
            List<IDrawObject> images = [.. list.Where(shape => shape.ObjectType == CommonEnums.EShape.Image)];
            if (!images.IsNullOrEmpty())
            {
                list = [.. list.Except(images)];
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ImageLayer, images);
            }
            if (!list.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CurrentCanvas.DoInvalidate();
            Finish();
        }

        private void Finish()
        {
            CurrentCanvas.SetCommand(new NoneCommand());
            ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
        }

        public static List<IDrawObject> ScaleShapes(IEnumerable<IDrawObject> drawObjects, UnitPoint origin, double scaleX, double scaleY)
        {
            return [.. drawObjects.Select(drawObject => ScaleShape(drawObject, origin, scaleX, scaleY))];
        }

        private static IDrawObject ScaleShape(IDrawObject source, UnitPoint origin, double scaleX, double scaleY)
        {
            if (source is InsertTool insert)
            {
                List<IDrawObject> scaledChildren = ScaleShapes(insert.InsertParam.InsertObjects, origin, scaleX, scaleY);
                InsertTool scaled = InsertTool.GetInsert(new InsertParameter(0, 0, scaledChildren, moveObjects: false));
                scaled.SetProperties(insert);
                return scaled;
            }
            if (source is JoinTool joinTool)
            {
                List<IDrawObject> drawingObjects = [.. joinTool.JointToolParameter.DrawingObjects.Select(child => ScaleShape(child, origin, scaleX, scaleY))];
                JointToolParameter jointToolParameter = new()
                {
                    DrawingObjects = drawingObjects
                };
                JoinTool scaled = JoinTool.GetJoinTool(jointToolParameter);
                scaled.SetProperties(joinTool);
                return scaled;
            }
            if (source is LineTool)
            {
                LineTool lineTool = (LineTool)source.CloneDrawingObjectWithSameId();
                lineTool.LineParam.StartPoint = PointHelper.GetScaledPoint(origin, lineTool.LineParam.StartPoint, scaleX, scaleY);
                lineTool.LineParam.EndPoint = PointHelper.GetScaledPoint(origin, lineTool.LineParam.EndPoint, scaleX, scaleY);
                return lineTool;
            }
            if (source is ArcTool arc)
            {
                return ScaleArc(arc, origin, scaleX, scaleY);
            }

            if (source is Arc3Tool)
            {
                Arc3Tool arc3Tool = (Arc3Tool)source.CloneDrawingObjectWithSameId();
                Arc3Parameter arc3Param = arc3Tool.Arc3Param;
                UnitPoint first = PointHelper.GetScaledPoint(origin, arc3Param.P1, scaleX, scaleY);
                UnitPoint second = PointHelper.GetScaledPoint(origin, arc3Param.P2, scaleX, scaleY);
                UnitPoint third = PointHelper.GetScaledPoint(origin, arc3Param.P3, scaleX, scaleY);
                arc3Param.P1 = first;
                arc3Param.P2 = second;
                arc3Param.P3 = third;
                return arc3Tool;
            }
            if (source is CurveTool)
            {
                CurveTool curveTool = (CurveTool)source.CloneDrawingObjectWithSameId();
                CurveParameter curveParam = curveTool.CurveParam;
                curveParam.CenterPoint = PointHelper.GetScaledPoint(origin, curveParam.CenterPoint, scaleX, scaleY);
                curveParam.Radius *= Math.Max(scaleX, scaleY);
                return curveTool;
            }
            if (source is CircleTool)
            {
                CircleTool circleTool = (CircleTool)source.CloneDrawingObjectWithSameId();
                CircleParameter circleParam = circleTool.CircleParam;
                UnitPoint center = PointHelper.GetScaledPoint(origin, circleParam.CenterPoint, scaleX, scaleY);
                double radiusX = circleParam.Radius * Math.Abs(scaleX);
                double radiusY = circleParam.Radius * Math.Abs(scaleY);
                if (radiusX != radiusY)
                {
                    IDrawObject ellipse = ShapeFactory.CreateShape(CommonEnums.EShape.Ellipse, new EllipseParameter(center, radiusX, radiusY, 0));
                    ellipse.SetProperties(circleTool);
                    ellipse.Id = circleTool.Id;
                    return ellipse;
                }
                circleParam.CenterPoint = center;
                circleParam.Radius = radiusX;
                return circleTool;
            }
            if (source is RectangleTool)
            {
                RectangleTool rectangleTool = (RectangleTool)source.CloneDrawingObjectWithSameId();
                RectangleParameter rectangleParam = rectangleTool.RectangleParam;
                rectangleParam.Points = [.. rectangleParam.Points.Select(point => PointHelper.GetScaledPoint(origin, point, scaleX, scaleY))];
                return rectangleTool;
            }
            if (source is PolyLineTool)
            {
                PolyLineTool polyLineTool = (PolyLineTool)source.CloneDrawingObjectWithSameId();
                PolyLineParameter polyLineParam = polyLineTool.PolyLineParam;
                polyLineParam.PolylinePoints = [.. polyLineParam.PolylinePoints.Select(point => PointHelper.GetScaledPoint(origin, point, scaleX, scaleY))];
                return polyLineTool;
            }
            if (source is PolygonTool)
            {
                PolygonTool polygonTool = (PolygonTool)source.CloneDrawingObjectWithSameId();
                PolygonParameter polygonParam = polygonTool.PolygonParam;
                polygonParam.PolygonPoints = [.. polygonParam.PolygonPoints.Select(point => PointHelper.GetScaledPoint(origin, point, scaleX, scaleY))];
                polygonParam.CenterPoint = PointHelper.GetScaledPoint(origin, polygonParam.CenterPoint, scaleX, scaleY);
                polygonParam.Radius *= Math.Max(scaleX, scaleY);
                return polygonTool;
            }
            if (source is PointTool)
            {
                PointTool pointTool = (PointTool)source.CloneDrawingObjectWithSameId();
                PointParameter pointParam = pointTool.PointParam;
                pointParam.Point = PointHelper.GetScaledPoint(origin, pointParam.Point, scaleX, scaleY);
                return pointTool;
            }
            if (source is EllipseTool)
            {
                EllipseTool ellipseTool = (EllipseTool)source.CloneDrawingObjectWithSameId();
                EllipseHelper.Scale(ellipseTool.EllipseParam, origin, scaleX, scaleY);
                return ellipseTool;
            }
            if (source is TextTool)
            {
                TextTool textTool = (TextTool)source.CloneDrawingObjectWithSameId();
                TextParameter textParam = textTool.TextParam;
                textParam.FontSize *= Math.Max(scaleX, scaleY);
                textParam.Points = [.. textParam.Points.Select(point => PointHelper.GetScaledPoint(origin, point, scaleX, scaleY))];
                textParam.TextWidth *= Math.Max(scaleX, scaleY);
                textParam.CalculatePoints();
                return textTool;
            }
            if (source is SplineTool)
            {
                SplineTool splineTool = (SplineTool)source.CloneDrawingObjectWithSameId();
                UnitPoint[] points = [.. splineTool.SplineParam.Points.Select(point => PointHelper.GetScaledPoint(origin, point, scaleX, scaleY))];
                splineTool.ShapeParam.Points = points;
                return splineTool;
            }
            if (source is MTextTool text && scaleX == scaleY && scaleX > 0)
            {
                MTextTool scaled = (MTextTool)text.CloneDrawingObjectWithSameId();
                MTextParameter parameter = scaled.MTextParam;
                parameter.Points = [.. parameter.Points.Select(point => PointHelper.GetScaledPoint(origin, point, scaleX, scaleY))];
                parameter.FontSize *= scaleX;
                return scaled;
            }
            if (source is ImageTool)
            {
                ImageTool imageTool = (ImageTool)source.CloneDrawingObjectWithSameId();
                imageTool.Scale(origin, scaleX, scaleY);
                return imageTool;
            }
            return source;
        }

        private static IDrawObject ScaleArc(ArcTool source, UnitPoint origin, double scaleX, double scaleY)
        {
            ArcParameter arc = source.ArcParam;
            UnitPoint center = PointHelper.GetScaledPoint(origin, arc.CenterPoint, scaleX, scaleY);
            bool mirrored = (scaleX < 0) != (scaleY < 0);
            if (Math.Abs(scaleX) == Math.Abs(scaleY))
            {
                ArcTool circle = (ArcTool)source.CloneDrawingObjectWithSameId();
                circle.ArcParam.CenterPoint = center;
                circle.ArcParam.Radius = arc.Radius * Math.Abs(scaleX);
                if (scaleX < 0 || scaleY < 0)
                {
                    circle.ArcParam.StartAngle = TransformAngle(mirrored ? arc.EndAngle : arc.StartAngle);
                    circle.ArcParam.EndAngle = TransformAngle(mirrored ? arc.StartAngle : arc.EndAngle);
                    circle.ArcParam.Direction = arc.Direction;
                }
                return circle;
            }

            double start = ConversionHelper.DegressToRadians(arc.StartAngle);
            double end = ConversionHelper.DegressToRadians(arc.EndAngle);
            if (arc.Direction == CommonEnums.EArc3PDirection.kCW)
            {
                (start, end) = (end, start);
            }

            EllipseParameter parameter = new(arc.CenterPoint, arc.Radius, arc.Radius, 0, start, end);
            EllipseHelper.Scale(parameter, origin, scaleX, scaleY);
            EllipseTool ellipse = EllipseTool.GetEllipse(parameter);
            ellipse.SetProperties(source);
            ellipse.Id = source.Id;
            return ellipse;

            double TransformAngle(double angle)
            {
                (double sin, double cos) = Math.SinCos(ConversionHelper.DegressToRadians(angle));
                double transformed = Math.Atan2(scaleY * sin, scaleX * cos) * (180 / Math.PI);
                return netDxf.MathHelper.NormalizeAngle(transformed);
            }
        }

    }
}
