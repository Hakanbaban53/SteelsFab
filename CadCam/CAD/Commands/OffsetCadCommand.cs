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
                await Method_1(UnitPoint.Empty).ConfigureAwait(true);
            }
            else if (CurrentCanvas.DataModel.SelectedCount == 1 && list.First().IsCloseShape)
            {
                IsCloseShapeOffset = true;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                HitList = list;
                await Method_1(UnitPoint.Empty).ConfigureAwait(true);
            }
            else if (CurrentCanvas.DataModel.SelectedCount == 1)
            {
                if (CurrentCanvas.DataModel.ActiveDrawingObjects.First() is SplineTool)
                {
                    IsCloseShapeOffset = true;
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    HitList = list;
                    await Method_1(UnitPoint.Empty).ConfigureAwait(true);
                }
                else
                {
                    IsCloseShapeOffset = false;
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    HitList = list;
                    await Method0(UnitPoint.Empty).ConfigureAwait(true);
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
                    await Method_1(MousePoint).ConfigureAwait(true);
                }
                else
                {
                    HitList = hitList;
                    await Method0(MousePoint).ConfigureAwait(true);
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
                if (Smethod0(offset.DrawingObject, offset.OffsetBy, offset.OffsetSide, CurrentCanvas) is not IDrawObject shape)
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

        private static IDrawObject? Smethod0(IDrawObject drawObject, double offsetBy, UnitPoint unitPoint, ICanvas canvas)
        {
            return drawObject switch
            {
                PointTool { ObjectType: CommonEnums.EShape.Point } point => Smethod9(point, offsetBy, unitPoint),
                OvalTool { ObjectType: CommonEnums.EShape.Oval } oval => Smethod6(oval, offsetBy, unitPoint),
                SplineTool { ObjectType: CommonEnums.EShape.Spline } spline => Smethod1(spline, offsetBy, unitPoint),
                LineTool { ObjectType: CommonEnums.EShape.Line } line => Smethod2(line, offsetBy, unitPoint),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => Smethod3(arc, offsetBy, unitPoint),
                RectangleTool { ObjectType: CommonEnums.EShape.Rectangle } rectangle => Smethod5(rectangle, offsetBy, unitPoint, canvas),
                PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyLine => Smethod8(polyLine, offsetBy, unitPoint),
                { ObjectType: CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.Polygon or CommonEnums.EShape.ClosedShape } => Smethod7(drawObject, offsetBy, unitPoint),
                Arc3Tool { ObjectType: CommonEnums.EShape.Arc3 } arc3 => Smethod4(arc3, offsetBy, unitPoint),
                _ => null,
            };
        }

        private static SplineTool? Smethod1(SplineTool spline, double offsetBy, UnitPoint unitPoint_1)
        {
            List<LineTool> list = [.. PolyLineTool.GetLines(spline.SplineParam.ControlPoints).OfType<LineTool>()];
            if (list.Count == 0)
            {
                return null;
            }
            LineParameter lineParameter_ = new(unitPoint_1, new UnitPoint(unitPoint_1.XWhole, unitPoint_1.YWhole + 1.0));
            LineTool line = LineTool.GetLine(lineParameter_);
            double num = 0.0;
            for (int i = 0; i < list.Count; i++)
            {
                LineTool lineTool = list[i];
                if (!LineHelper.FindApparentIntersectPoint(lineTool, line, bool0: false, bool1: true).IsEmpty)
                {
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    num = LineHelper.LineAngle(unitPoint, unitPoint_1);
                    num -= lineTool.LineParam.Angle;
                    break;
                }
            }
            if (num == 0.0)
            {
                double num2 = spline.SplineParam.ControlPoints.Min(unitPoint4 => unitPoint4.XWhole);
                if (unitPoint_1.XWhole < num2)
                {
                    LineTool otherLine = list[0];
                    UnitPoint otherUnitPoint = LineHelper.LineMidpoint(otherLine.LineParam.StartPoint, otherLine.LineParam.EndPoint);
                    UnitPoint secondUnitPoint = HitUtil.LineEndpoint(otherUnitPoint, ConversionHelper.DegressToRadians(otherLine.LineParam.Angle) + (Math.PI / 2.0), offsetBy);
                    if (secondUnitPoint.XWhole > otherUnitPoint.XWhole)
                    {
                        secondUnitPoint = HitUtil.LineEndpoint(otherUnitPoint, ConversionHelper.DegressToRadians(otherLine.LineParam.Angle) - (Math.PI / 2.0), offsetBy);
                    }
                    num = 0.0 - (LineHelper.LineAngle(otherUnitPoint, secondUnitPoint) - otherLine.LineParam.Angle);
                }
                else
                {
                    LineTool thirdLine = list.Last();
                    UnitPoint thirdUnitPoint = LineHelper.LineMidpoint(thirdLine.LineParam.StartPoint, thirdLine.LineParam.EndPoint);
                    UnitPoint otherSecondUnitPoint = HitUtil.LineEndpoint(thirdUnitPoint, ConversionHelper.DegressToRadians(thirdLine.LineParam.Angle) - (Math.PI / 2.0), offsetBy);
                    if (otherSecondUnitPoint.XWhole < thirdUnitPoint.XWhole)
                    {
                        otherSecondUnitPoint = HitUtil.LineEndpoint(thirdUnitPoint, ConversionHelper.DegressToRadians(thirdLine.LineParam.Angle) + (Math.PI / 2.0), offsetBy);
                    }
                    num = LineHelper.LineAngle(thirdUnitPoint, otherSecondUnitPoint) - thirdLine.LineParam.Angle;
                }
            }
            List<LineTool> lines = [];
            double double_1 = ConversionHelper.DegressToRadians(num);
            foreach (LineTool fourthLine in list)
            {
                LineParameter lineParam = fourthLine.LineParam;
                double double_2 = ConversionHelper.DegressToRadians(lineParam.Angle) + double_1;
                UnitPoint fourthUnitPoint = LineHelper.LineMidpoint(lineParam.StartPoint, lineParam.EndPoint);
                UnitPoint unitPoint_4 = HitUtil.LineEndpoint(fourthUnitPoint, double_2, offsetBy);
                if (Smethod2(fourthLine, offsetBy, unitPoint_4) is not LineTool offsetSegment)
                {
                    return null;
                }
                lines.Add(offsetSegment);
            }
            UnitPoint startPoint = lines.First().LineParam.StartPoint;
            UnitPoint endPoint = lines.Last().LineParam.EndPoint;
            List<UnitPoint> unitPoints = [startPoint];
            List<UnitPoint> otherUnitPoints = unitPoints;
            for (int index = 0; index < lines.Count - 1; index++)
            {
                LineTool firstLine = lines[index];
                LineTool lineTool_ = lines[index + 1];
                UnitPoint item = LineHelper.FindApparentIntersectPoint(firstLine, lineTool_, bool0: true, bool1: true);
                otherUnitPoints.Add(item);
            }
            otherUnitPoints.Add(endPoint);
            IShapeParameter shapeParameter = spline.SplineParam.CloneParameter();
            shapeParameter.Points = [.. otherUnitPoints];
            return (SplineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Spline, shapeParameter);
        }

        private static LineTool? Smethod2(LineTool line, double offsetBy, UnitPoint unitPoint_1)
        {
            UnitPoint unitPoint = new(line.LineParam.StartPoint);
            UnitPoint secondUnitPoint = new(line.LineParam.EndPoint);
            UnitPoint otherSecondUnitPoint = new(unitPoint_1);
            double distance = PointHelper.Distance(unitPoint, secondUnitPoint);
            double num = LineHelper.LineAngleR(unitPoint, secondUnitPoint, 0.0);
            double num2 = num;
            bool flag;
            double num3;
            double num4;
            UnitPoint otherUnitPoint;
            if (flag = num2 >= Math.PI)
            {
                num3 = num2 - Math.PI;
                num4 = num2;
                otherUnitPoint = secondUnitPoint;
                num2 = num3;
            }
            else
            {
                num3 = num2;
                num4 = num2 + Math.PI;
                otherUnitPoint = unitPoint;
            }
            if (unitPoint_1 != UnitPoint.Empty)
            {
                double num5 = LineHelper.LineAngleR(otherUnitPoint, otherSecondUnitPoint, 0.0);
                double num6 = num5;
                double num7 = (!(num6 >= num3) || num6 > num4) ? 4.71238898038469 : (Math.PI / 2.0);
                num7 += num2;
                double double_2 = num2;
                UnitPoint thirdUnitPoint = HitUtil.LineEndpoint(otherUnitPoint, num7, offsetBy, bool0: false);
                UnitPoint fourthUnitPoint = HitUtil.LineEndpoint(thirdUnitPoint, double_2, distance, bool0: false);
                LineParameter shapeParam = flag ? new LineParameter(fourthUnitPoint, thirdUnitPoint) : new LineParameter(thirdUnitPoint, fourthUnitPoint);
                return (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam);
            }
            return null;
        }

        private static ArcTool? Smethod3(ArcTool arc, double offsetBy, UnitPoint unitPoint)
        {
            double num = PointHelper.Distance(arc.ArcParam.CenterPoint, unitPoint);
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromDrawObject(arc);
            return arc.Offset(offsetBy, num < arc.ArcParam.Radius, closeShape) as ArcTool;
        }

        private static Arc3Tool? Smethod4(Arc3Tool arc3Tool_0, double offsetBy, UnitPoint unitPoint)
        {
            double num = PointHelper.Distance(arc3Tool_0.Arc3Param.CenterPoint, unitPoint);
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromDrawObject(arc3Tool_0);
            return arc3Tool_0.Offset(offsetBy, num < arc3Tool_0.Arc3Param.Radius, closeShape) as Arc3Tool;
        }

        private static RectangleTool? Smethod5(RectangleTool rectangle, double offsetBy, UnitPoint unitPoint, ICanvas canvas)
        {
            bool isInsideOffset = Smethod10(rectangle, unitPoint, canvas.CoOrdinateSys.GetHitWidth());
            return OffsetHelper.OffsetRectangle(rectangle.RectangleParam, offsetBy, isInsideOffset) is RectangleParameter offset
                ? (RectangleTool)ShapeFactory.CreateShape(CommonEnums.EShape.Rectangle, offset)
                : null;
        }

        private static OvalTool? Smethod6(OvalTool oval, double offsetBy, UnitPoint unitPoint)
        {
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes(oval.OvalParam.DrawingObjects);
            if (contour is null)
            {
                return null;
            }
            bool isInsideOffset = contour.IsPointInside(unitPoint);
            return OffsetHelper.OffsetOval(oval.OvalParam, offsetBy, isInsideOffset) is OvalParameter offset
                ? (OvalTool)ShapeFactory.CreateShape(CommonEnums.EShape.Oval, offset)
                : null;
        }

        private static IDrawObject? Smethod7(IDrawObject drawObject, double offsetBy, UnitPoint unitPoint)
        {
            if (drawObject is CloseShapeTool closeShapeTool)
            {
                bool isInsideOffset = closeShapeTool.IsPointOnOrInside(unitPoint);
                return closeShapeTool.Offset(offsetBy, isInsideOffset, bool1: true);
            }
            List<IDrawObject> list = [drawObject];
            if (CloseShapeTool.GetClosedShapes(list).FirstOrDefault() is not CloseShapeTool closeShape)
            {
                return null;
            }
            bool isInsideOffset2 = closeShape.IsPointOnOrInside(unitPoint);
            return closeShape.Offset(offsetBy, isInsideOffset2, closeShape) is CloseShapeTool otherCloseShape
                ? otherCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault()
                : null;
        }

        private static PolyLineTool? Smethod8(PolyLineTool polyLine, double offsetBy, UnitPoint unitPoint)
        {
            PolyLineTool idrawObject_ = (PolyLineTool)polyLine.Clone();
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(idrawObject_);
            bool isInsideOffset = closeShapeTool.IsPointInside(unitPoint);
            return polyLine.Offset(offsetBy, isInsideOffset, closeShapeTool) as PolyLineTool;
        }

        private static PointTool Smethod9(PointTool point, double length, UnitPoint unitPoint)
        {
            PointTool pointTool = (PointTool)point.Clone();
            double angle = LineHelper.LineAngleR(pointTool.PointParam.Point, unitPoint, 0.0);
            pointTool.PointParam.Point = HitUtil.LineEndpointFloating(pointTool.PointParam.Point, angle, length, roundToWhole: false);
            return pointTool;
        }

        private static bool Smethod10(RectangleTool rectangle, UnitPoint unitPoint, double pointTolerance)
        {
            RectangleParameter rectangleParam = rectangle.RectangleParam;
            if (ScreenUtils.GetRect(rectangleParam.Points).Contains(new PointF(unitPoint.XWhole, unitPoint.YWhole)))
            {
                return true;
            }
            if (CircleHelper.PointInPoint(rectangle.GetCenterPoint(), unitPoint, pointTolerance))
            {
                return true;
            }
            int num = 0;
            while (true)
            {
                if (num < rectangleParam.Points.Length)
                {
                    if (num < rectangleParam.Points.Length - 1)
                    {
                        if (LineHelper.IsPointInLine(rectangleParam.Points[num], rectangleParam.Points[num + 1], unitPoint, pointTolerance))
                        {
                            return true;
                        }
                    }
                    else if (LineHelper.IsPointInLine(rectangleParam.Points[num], rectangleParam.Points[0], unitPoint, pointTolerance))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return false;
            }
            return true;
        }

        private async Task Method0(UnitPoint offsetSide)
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
                            OffsetCadParameter.OffsetData? offsetData2 = CommandParam.Data.OffsetDrawObjs.FirstOrDefault(offsetData_0 => offsetData_0.DrawingObject == drawingObject);
                            if (offsetData2 == null)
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
                                _ = CommandParam.Data.OffsetDrawObjs.Remove(offsetData2);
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

        private async Task Method_1(UnitPoint unitPoint)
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
                        List<IDrawObject> list = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(HitList, bool0: false);
                        CAMShapeTool? cAMShapeTool = CommonCanvas.CreateCAMShape(list);
                        if (cAMShapeTool == null)
                        {
                            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"),
                                CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxIcon.Error).ConfigureAwait(true);
                            CurrentCanvas.SetCommand(new NoneCommand());
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                            break;
                        }
                        bool offsetInside = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInsideContour(unitPoint);
                        CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        OffsetShape offsetShape = new()
                        {
                            KeepOriginalShape = CommandParam.KeepOrigianlShape,
                            OffsetBy = CommandParam.OffsetBy,
                            OffsetInside = offsetInside
                        };
                        OffsetShape offsetShape_ = offsetShape;
                        OffsetCAD.ProcessOffsetSharpCorner(CurrentCanvas, cAMShapeTool, offsetShape_);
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
