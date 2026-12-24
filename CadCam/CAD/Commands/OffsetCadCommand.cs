using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class OffsetCadCommand : BaseCommand
    {
        [field: CompilerGenerated]
        private List<IDrawObject> HitList
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        internal OffsetCadParameter CommandParam { get; }

        [field: CompilerGenerated]
        private bool IsCloseShapeOffset
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("OFFSET");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_THE_OFFSET_VALUE");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_OFFSET_SIDE");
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

        private static IDrawObject? Smethod0(IDrawObject idrawObject_0, double double_0, UnitPoint unitPoint_1, ICanvas icanvas_0)
        {
            return idrawObject_0 switch
            {
                PointTool { ObjectType: CommonEnums.EShape.Point } point => Smethod9(point, double_0, unitPoint_1),
                OvalTool { ObjectType: CommonEnums.EShape.Oval } oval => Smethod6(oval, double_0, unitPoint_1),
                SplineTool { ObjectType: CommonEnums.EShape.Spline } spline => Smethod1(spline, double_0, unitPoint_1),
                LineTool { ObjectType: CommonEnums.EShape.Line } line => Smethod2(line, double_0, unitPoint_1),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => Smethod3(arc, double_0, unitPoint_1),
                RectangleTool { ObjectType: CommonEnums.EShape.Rectangle } rectangle => Smethod5(rectangle, double_0, unitPoint_1, icanvas_0),
                PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyLine => Smethod8(polyLine, double_0, unitPoint_1),
                { ObjectType: CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.Polygon or CommonEnums.EShape.ClosedShape } => Smethod7(idrawObject_0, double_0, unitPoint_1),
                Arc3Tool { ObjectType: CommonEnums.EShape.Arc3 } arc3 => Smethod4(arc3, double_0, unitPoint_1),
                _ => null,
            };
        }

        private static SplineTool? Smethod1(SplineTool splineTool_0, double double_0, UnitPoint unitPoint_1)
        {
            List<LineTool> list = [.. PolyLineTool.GetLines(splineTool_0.SplineParam.ControlPoints).OfType<LineTool>()];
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
                double num2 = splineTool_0.SplineParam.ControlPoints.Min(unitPoint4 => unitPoint4.XWhole);
                if (unitPoint_1.XWhole < num2)
                {
                    LineTool lineTool2 = list[0];
                    UnitPoint unitPoint2 = LineHelper.LineMidpoint(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
                    UnitPoint unitPoint_2 = HitUtil.LineEndpoint(unitPoint2, ConversionHelper.DegressToRadians(lineTool2.LineParam.Angle) + (Math.PI / 2.0), double_0);
                    if (unitPoint_2.XWhole > unitPoint2.XWhole)
                    {
                        unitPoint_2 = HitUtil.LineEndpoint(unitPoint2, ConversionHelper.DegressToRadians(lineTool2.LineParam.Angle) - (Math.PI / 2.0), double_0);
                    }
                    num = 0.0 - (LineHelper.LineAngle(unitPoint2, unitPoint_2) - lineTool2.LineParam.Angle);
                }
                else
                {
                    LineTool lineTool3 = list.Last();
                    UnitPoint unitPoint3 = LineHelper.LineMidpoint(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint);
                    UnitPoint unitPoint_3 = HitUtil.LineEndpoint(unitPoint3, ConversionHelper.DegressToRadians(lineTool3.LineParam.Angle) - (Math.PI / 2.0), double_0);
                    if (unitPoint_3.XWhole < unitPoint3.XWhole)
                    {
                        unitPoint_3 = HitUtil.LineEndpoint(unitPoint3, ConversionHelper.DegressToRadians(lineTool3.LineParam.Angle) + (Math.PI / 2.0), double_0);
                    }
                    num = LineHelper.LineAngle(unitPoint3, unitPoint_3) - lineTool3.LineParam.Angle;
                }
            }
            List<LineTool> list_0 = [];
            double double_1 = ConversionHelper.DegressToRadians(num);
            foreach (LineTool lineTool5 in list)
            {
                LineParameter lineParam = lineTool5.LineParam;
                double double_2 = ConversionHelper.DegressToRadians(lineParam.Angle) + double_1;
                UnitPoint unitPoint4 = LineHelper.LineMidpoint(lineParam.StartPoint, lineParam.EndPoint);
                UnitPoint unitPoint_4 = HitUtil.LineEndpoint(unitPoint4, double_2, double_0);
                if (Smethod2(lineTool5, double_0, unitPoint_4) is not LineTool offsetSegment)
                {
                    return null;
                }
                list_0.Add(offsetSegment);
            }
            UnitPoint startPoint = list_0.First().LineParam.StartPoint;
            UnitPoint endPoint = list_0.Last().LineParam.EndPoint;
            List<UnitPoint> list2 = [startPoint];
            List<UnitPoint> list3 = list2;
            for (int num3 = 0; num3 < list_0.Count - 1; num3++)
            {
                LineTool lineTool4 = list_0[num3];
                LineTool lineTool_ = list_0[num3 + 1];
                UnitPoint item = LineHelper.FindApparentIntersectPoint(lineTool4, lineTool_, bool0: true, bool1: true);
                list3.Add(item);
            }
            list3.Add(endPoint);
            IShapeParameter shapeParameter = splineTool_0.SplineParam.CloneParameter();
            shapeParameter.Points = [.. list3];
            return (SplineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Spline, shapeParameter);
        }

        private static LineTool? Smethod2(LineTool lineTool_1, double double_0, UnitPoint unitPoint_1)
        {
            UnitPoint unitPoint = new(lineTool_1.LineParam.StartPoint);
            UnitPoint unitPoint2 = new(lineTool_1.LineParam.EndPoint);
            UnitPoint unitPoint_2 = new(unitPoint_1);
            double double_1 = PointHelper.Distance(unitPoint, unitPoint2);
            double num = LineHelper.LineAngleR(unitPoint, unitPoint2, 0.0);
            double num2 = num;
            bool flag;
            double num3;
            double num4;
            UnitPoint unitPoint3;
            if (flag = num2 >= Math.PI)
            {
                num3 = num2 - Math.PI;
                num4 = num2;
                unitPoint3 = unitPoint2;
                num2 = num3;
            }
            else
            {
                num3 = num2;
                num4 = num2 + Math.PI;
                unitPoint3 = unitPoint;
            }
            if (unitPoint_1 != UnitPoint.Empty)
            {
                double num5 = LineHelper.LineAngleR(unitPoint3, unitPoint_2, 0.0);
                double num6 = num5;
                double num7 = (!(num6 >= num3) || num6 > num4) ? 4.71238898038469 : (Math.PI / 2.0);
                num7 += num2;
                double double_2 = num2;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(unitPoint3, num7, double_0, bool0: false);
                UnitPoint unitPoint5 = HitUtil.LineEndpoint(unitPoint4, double_2, double_1, bool0: false);
                LineParameter shapeParam = flag ? new LineParameter(unitPoint5, unitPoint4) : new LineParameter(unitPoint4, unitPoint5);
                return (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam);
            }
            return null;
        }

        private static ArcTool? Smethod3(ArcTool arcTool_0, double double_0, UnitPoint unitPoint_1)
        {
            double num = PointHelper.Distance(arcTool_0.ArcParam.CenterPoint, unitPoint_1);
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromDrawObject(arcTool_0);
            return arcTool_0.Offset(double_0, num < arcTool_0.ArcParam.Radius, closeShape) as ArcTool;
        }

        private static Arc3Tool? Smethod4(Arc3Tool arc3Tool_0, double double_0, UnitPoint unitPoint_1)
        {
            double num = PointHelper.Distance(arc3Tool_0.Arc3Param.CenterPoint, unitPoint_1);
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromDrawObject(arc3Tool_0);
            return arc3Tool_0.Offset(double_0, num < arc3Tool_0.Arc3Param.Radius, closeShape) as Arc3Tool;
        }

        private static RectangleTool? Smethod5(RectangleTool rectangleTool_0, double double_0, UnitPoint unitPoint_1, ICanvas icanvas_0)
        {
            bool isInsideOffset = Smethod10(rectangleTool_0, unitPoint_1, icanvas_0.CoOrdinateSys.GetHitWidth());
            return OffsetHelper.OffsetRectangle(rectangleTool_0.RectangleParam, double_0, isInsideOffset) is RectangleParameter offset
                ? (RectangleTool)ShapeFactory.CreateShape(CommonEnums.EShape.Rectangle, offset)
                : null;
        }

        private static OvalTool? Smethod6(OvalTool ovalTool_0, double double_0, UnitPoint unitPoint_1)
        {
            CloseShapeTool? contour = CloseShapeTool.CreateCloseShapeFromShapes(ovalTool_0.OvalParam.DrawingObjects);
            if (contour is null)
            {
                return null;
            }
            bool isInsideOffset = contour.IsPointInside(unitPoint_1);
            return OffsetHelper.OffsetOval(ovalTool_0.OvalParam, double_0, isInsideOffset) is OvalParameter offset
                ? (OvalTool)ShapeFactory.CreateShape(CommonEnums.EShape.Oval, offset)
                : null;
        }

        private static IDrawObject? Smethod7(IDrawObject idrawObject_0, double double_0, UnitPoint unitPoint_1)
        {
            if (idrawObject_0 is CloseShapeTool closeShapeTool)
            {
                bool isInsideOffset = closeShapeTool.IsPointOnOrInside(unitPoint_1);
                return closeShapeTool.Offset(double_0, isInsideOffset, bool1: true);
            }
            List<IDrawObject> list = [idrawObject_0];
            if (CloseShapeTool.GetClosedShapes(list).FirstOrDefault() is not CloseShapeTool closeShapeTool2)
            {
                return null;
            }
            bool isInsideOffset2 = closeShapeTool2.IsPointOnOrInside(unitPoint_1);
            return closeShapeTool2.Offset(double_0, isInsideOffset2, closeShapeTool2) is CloseShapeTool closeShapeTool3
                ? closeShapeTool3.CloseShapeParam.DrawingObjects.FirstOrDefault()
                : null;
        }

        private static PolyLineTool? Smethod8(PolyLineTool polyLineTool_0, double double_0, UnitPoint unitPoint_1)
        {
            PolyLineTool idrawObject_ = (PolyLineTool)polyLineTool_0.Clone();
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(idrawObject_);
            bool isInsideOffset = closeShapeTool.IsPointInside(unitPoint_1);
            return polyLineTool_0.Offset(double_0, isInsideOffset, closeShapeTool) as PolyLineTool;
        }

        private static PointTool Smethod9(PointTool pointTool_0, double double_0, UnitPoint unitPoint_1)
        {
            PointTool pointTool = (PointTool)pointTool_0.Clone();
            double double_1 = LineHelper.LineAngleR(pointTool.PointParam.Point, unitPoint_1, 0.0);
            pointTool.PointParam.Point = HitUtil.LineEndpointFloating(pointTool.PointParam.Point, double_1, double_0, bool0: false);
            return pointTool;
        }

        private static bool Smethod10(RectangleTool rectangleTool_0, UnitPoint unitPoint_1, double double_0)
        {
            RectangleParameter rectangleParam = rectangleTool_0.RectangleParam;
            if (ScreenUtils.GetRect(rectangleParam.Points).Contains(new PointF(unitPoint_1.XWhole, unitPoint_1.YWhole)))
            {
                return true;
            }
            if (CircleHelper.PointInPoint(rectangleTool_0.GetCenterPoint(), unitPoint_1, double_0))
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
                        if (LineHelper.IsPointInLine(rectangleParam.Points[num], rectangleParam.Points[num + 1], unitPoint_1, double_0))
                        {
                            return true;
                        }
                    }
                    else if (LineHelper.IsPointInLine(rectangleParam.Points[num], rectangleParam.Points[0], unitPoint_1, double_0))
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

        private async Task Method0(UnitPoint unitPoint_1)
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
                        IDrawObject? idrawObject_0 = HitList.FirstOrDefault();
                        if (idrawObject_0 == null)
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
                                DrawingObject = idrawObject_0,
                                OffsetBy = offsetShapeCadParam.OffsetBy
                            });
                            idrawObject_0.IsSelected = true;
                        }
                        else
                        {
                            OffsetCadParameter.OffsetData? offsetData2 = CommandParam.Data.OffsetDrawObjs.FirstOrDefault(offsetData_0 => offsetData_0.DrawingObject == idrawObject_0);
                            if (offsetData2 == null)
                            {
                                CommandParam.Data.OffsetDrawObjs.Add(new OffsetCadParameter.OffsetData
                                {
                                    DrawingObject = idrawObject_0,
                                    OffsetBy = offsetShapeCadParam.OffsetBy
                                });
                                idrawObject_0.IsSelected = true;
                            }
                            else
                            {
                                _ = CommandParam.Data.OffsetDrawObjs.Remove(offsetData2);
                                idrawObject_0.IsSelected = false;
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
                            offsetData.OffsetSide = unitPoint_1;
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

        private async Task Method_1(UnitPoint unitPoint_1)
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
                        HitList.ForEach(idrawObject_0 =>
                        {
                            idrawObject_0.IsSelected = true;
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
                        bool offsetInside = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInsideContour(unitPoint_1);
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
