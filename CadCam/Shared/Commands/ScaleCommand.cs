using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal class ScaleCommand : BaseCommand
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        public UnitPoint OriginPoint
        {
            [CompilerGenerated]
            get => unitPoint_1; [CompilerGenerated]
            set => unitPoint_1 = value;
        }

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
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        _ = EditScaleAsync();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        CurrentCanvas.DoInvalidate();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseUp:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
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
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("SCALE");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_SCALE_VALUE");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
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
                Method_1();
                return;
            }

            canvas.ConfigurationSettings.ScaleInput = draft;
            Configuration.Save(canvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            canvas.UpdateConfiguration();
            List<IDrawObject> list = ScaleShapes(canvas.DataModel.SelectedObjects, OriginPoint, draft.ScalingFactor, draft.ScalingFactor);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            list.ForEach(idrawObject_0 =>
            {
                idrawObject_0.IsSelected = false;
            });
            List<IDrawObject> list2 = [.. list.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Image)];
            if (!list2.IsNullOrEmpty())
            {
                list = [.. list.Except(list2)];
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ImageLayer, list2);
            }
            if (!list.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list);
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CurrentCanvas.DoInvalidate();
            Method_1();
        }

        private void Method_1()
        {
            CurrentCanvas.SetCommand(new NoneCommand());
            ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
        }

        public static List<IDrawObject> ScaleShapes(IEnumerable<IDrawObject> ienumerable0, UnitPoint unitPoint2, double double0, double double1)
        {
            return [.. ienumerable0.Select(idrawObject_0 => Smethod0(idrawObject_0, unitPoint2, double0, double1))];
        }

        private static IDrawObject Smethod0(IDrawObject idrawObject_0, UnitPoint unitPoint_2, double double_0, double double_1)
        {
            UnitPoint unitPoint_3 = unitPoint_2;
            if (idrawObject_0 is InsertTool insert)
            {
                List<IDrawObject> scaledChildren = ScaleShapes(insert.InsertParam.InsertObjects, unitPoint_2, double_0, double_1);
                InsertTool scaled = InsertTool.GetInsert(new InsertParameter(0, 0, scaledChildren, moveObjects: false));
                scaled.SetProperties(insert);
                return scaled;
            }
            if (idrawObject_0 is JoinTool joinTool)
            {
                List<IDrawObject> drawingObjects = [.. joinTool.JointToolParameter.DrawingObjects.Select(idrawObject_1 => Smethod0(idrawObject_1, unitPoint_2, double_0, double_1))];
                JointToolParameter jointToolParameter = new()
                {
                    DrawingObjects = drawingObjects
                };
                JoinTool scaled = JoinTool.GetJoinTool(jointToolParameter);
                scaled.SetProperties(joinTool);
                return scaled;
            }
            if (idrawObject_0 is LineTool)
            {
                LineTool lineTool = (LineTool)idrawObject_0.CloneDrawingObjectWithSameId();
                lineTool.LineParam.StartPoint = Smethod1(unitPoint_3, lineTool.LineParam.StartPoint, double_0, double_1);
                lineTool.LineParam.EndPoint = Smethod1(unitPoint_3, lineTool.LineParam.EndPoint, double_0, double_1);
                return lineTool;
            }
            if (idrawObject_0 is ArcTool arc)
            {
                return ScaleArc(arc, unitPoint_3, double_0, double_1);
            }

            if (idrawObject_0 is Arc3Tool)
            {
                Arc3Tool arc3Tool = (Arc3Tool)idrawObject_0.CloneDrawingObjectWithSameId();
                Arc3Parameter arc3Param = arc3Tool.Arc3Param;
                UnitPoint p3 = Smethod1(unitPoint_3, arc3Param.P1, double_0, double_1);
                UnitPoint p4 = Smethod1(unitPoint_3, arc3Param.P2, double_0, double_1);
                UnitPoint p5 = Smethod1(unitPoint_3, arc3Param.P3, double_0, double_1);
                arc3Param.P1 = p3;
                arc3Param.P2 = p4;
                arc3Param.P3 = p5;
                return arc3Tool;
            }
            if (idrawObject_0 is CurveTool)
            {
                CurveTool curveTool = (CurveTool)idrawObject_0.CloneDrawingObjectWithSameId();
                CurveParameter curveParam = curveTool.CurveParam;
                curveParam.CenterPoint = Smethod1(unitPoint_3, curveParam.CenterPoint, double_0, double_1);
                curveParam.Radius *= Math.Max(double_0, double_1);
                return curveTool;
            }
            if (idrawObject_0 is CircleTool)
            {
                CircleTool circleTool = (CircleTool)idrawObject_0.CloneDrawingObjectWithSameId();
                CircleParameter circleParam = circleTool.CircleParam;
                UnitPoint center = Smethod1(unitPoint_3, circleParam.CenterPoint, double_0, double_1);
                double radiusX = circleParam.Radius * Math.Abs(double_0);
                double radiusY = circleParam.Radius * Math.Abs(double_1);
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
            if (idrawObject_0 is RectangleTool)
            {
                RectangleTool rectangleTool = (RectangleTool)idrawObject_0.CloneDrawingObjectWithSameId();
                RectangleParameter rectangleParam = rectangleTool.RectangleParam;
                rectangleParam.Points = [.. rectangleParam.Points.Select(unitPoint_4 => Smethod1(unitPoint_3, unitPoint_4, double_0, double_1))];
                return rectangleTool;
            }
            if (idrawObject_0 is PolyLineTool)
            {
                PolyLineTool polyLineTool = (PolyLineTool)idrawObject_0.CloneDrawingObjectWithSameId();
                PolyLineParameter polyLineParam = polyLineTool.PolyLineParam;
                polyLineParam.PolylinePoints = [.. polyLineParam.PolylinePoints.Select(unitPoint_4 => Smethod1(unitPoint_3, unitPoint_4, double_0, double_1))];
                return polyLineTool;
            }
            if (idrawObject_0 is PolygonTool)
            {
                PolygonTool polygonTool = (PolygonTool)idrawObject_0.CloneDrawingObjectWithSameId();
                PolygonParameter polygonParam = polygonTool.PolygonParam;
                polygonParam.PolygonPoints = [.. polygonParam.PolygonPoints.Select(unitPoint_4 => Smethod1(unitPoint_3, unitPoint_4, double_0, double_1))];
                polygonParam.CenterPoint = Smethod1(unitPoint_3, polygonParam.CenterPoint, double_0, double_1);
                polygonParam.Radius *= Math.Max(double_0, double_1);
                return polygonTool;
            }
            if (idrawObject_0 is PointTool)
            {
                PointTool pointTool = (PointTool)idrawObject_0.CloneDrawingObjectWithSameId();
                PointParameter pointParam = pointTool.PointParam;
                pointParam.Point = Smethod1(unitPoint_3, pointParam.Point, double_0, double_1);
                return pointTool;
            }
            if (idrawObject_0 is EllipseTool)
            {
                EllipseTool ellipseTool = (EllipseTool)idrawObject_0.CloneDrawingObjectWithSameId();
                EllipseHelper.Scale(ellipseTool.EllipseParam, unitPoint_3, double_0, double_1);
                return ellipseTool;
            }
            if (idrawObject_0 is TextTool)
            {
                TextTool textTool = (TextTool)idrawObject_0.CloneDrawingObjectWithSameId();
                TextParameter textParam = textTool.TextParam;
                textParam.FontSize *= Math.Max(double_0, double_1);
                textParam.Points = [.. textParam.Points.Select(unitPoint_4 => Smethod1(unitPoint_3, unitPoint_4, double_0, double_1))];
                textParam.TextWidth *= Math.Max(double_0, double_1);
                textParam.CalculatePoints();
                return textTool;
            }
            if (idrawObject_0 is SplineTool)
            {
                SplineTool splineTool = (SplineTool)idrawObject_0.CloneDrawingObjectWithSameId();
                UnitPoint[] points = [.. splineTool.SplineParam.Points.Select(unitPoint_4 => Smethod1(unitPoint_3, unitPoint_4, double_0, double_1))];
                splineTool.ShapeParam.Points = points;
                return splineTool;
            }
            if (idrawObject_0 is MTextTool text && double_0 == double_1 && double_0 > 0)
            {
                MTextTool scaled = (MTextTool)text.CloneDrawingObjectWithSameId();
                MTextParameter parameter = scaled.MTextParam;
                parameter.Points = [.. parameter.Points.Select(point => Smethod1(unitPoint_3, point, double_0, double_1))];
                parameter.FontSize *= double_0;
                return scaled;
            }
            if (idrawObject_0 is ImageTool)
            {
                ImageTool imageTool = (ImageTool)idrawObject_0.CloneDrawingObjectWithSameId();
                imageTool.Scale(unitPoint_3, double_0, double_1);
                return imageTool;
            }
            return idrawObject_0;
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

        private static UnitPoint Smethod1(UnitPoint unitPoint_2, UnitPoint unitPoint_3, double double_0, double double_1)
        {
            return PointHelper.GetScaledPoint(unitPoint_2, unitPoint_3, double_0, double_1);
        }

    }
}
