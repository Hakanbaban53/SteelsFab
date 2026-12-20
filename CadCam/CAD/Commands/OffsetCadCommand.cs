using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class OffsetCadCommand : BaseCommand
    {
        [CompilerGenerated]
        private List<IDrawObject> list_0;

        [CompilerGenerated]
        private bool bool_3;

        public List<IDrawObject> HitList
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public OffsetCadParameter CommandParam { get; set; }

        public bool IsCloseShapeOffset
        {
            [CompilerGenerated]
            get
            {
                return bool_3;
            }
            [CompilerGenerated]
            set
            {
                bool_3 = value;
            }
        }

        public OffsetCadCommand()
        {
            IsCloseShapeOffset = false;
            CommandParam = new OffsetCadParameter();
        }

        public override async void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            List<IDrawObject> list = CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension, CommonEnums.eShape.Image).ToList();
            if (list.IsNullOrEmpty())
            {
                return;
            }
            if (CurrentCanvas.DataModel.SelectedCount > 1)
            {
                IsCloseShapeOffset = true;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                HitList = list;
                await method_1(UnitPoint.Empty);
            }
            else if (CurrentCanvas.DataModel.SelectedCount == 1 && list.First().IsCloseShape)
            {
                IsCloseShapeOffset = true;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                HitList = list;
                await method_1(UnitPoint.Empty);
            }
            else if (CurrentCanvas.DataModel.SelectedCount == 1)
            {
                if (CurrentCanvas.DataModel.ActiveDrawingObjects.First() is SplineTool)
                {
                    IsCloseShapeOffset = true;
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    HitList = list;
                    await method_1(UnitPoint.Empty);
                }
                else
                {
                    IsCloseShapeOffset = false;
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    HitList = list;
                    await method_0(UnitPoint.Empty);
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
                    await method_1(MousePoint);
                }
                else
                {
                    HitList = hitList;
                    await method_0(MousePoint);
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
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas != null)
            {
                return CurrentCanvas is CadCanvas;
            }
            return false;
        }

        private void RunOffset(OffsetCadParameter offsetParam)
        {
            OffsetCadParameter.OffsetOperationData data = offsetParam.Data;
            if (data == null)
            {
                return;
            }
            foreach (IDrawObject item in from offsetData_0 in data.OffsetDrawObjs
                                         select new Class2615<OffsetCadParameter.OffsetData, IDrawObject>(offsetData_0, offsetData_0.DrawingObject) into class2615_0
                                         select smethod_0(class2615_0.drawObj, class2615_0.offsetLine.OffsetBy, class2615_0.offsetLine.OffsetSide, CurrentCanvas) into idrawObject_0
                                         where idrawObject_0 != null
                                         select idrawObject_0)
            {
                item.IsSelected = false;
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, item);
            }
        }

        private static IDrawObject smethod_0(IDrawObject idrawObject_0, double double_0, UnitPoint unitPoint_1, ICanvas icanvas_0)
        {
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Point:
                    return smethod_9(idrawObject_0 as PointTool, double_0, unitPoint_1);
                case CommonEnums.eShape.Oval:
                    return smethod_6(idrawObject_0 as OvalTool, double_0, unitPoint_1, icanvas_0);
                case CommonEnums.eShape.Spline:
                    return smethod_1(idrawObject_0 as SplineTool, double_0, unitPoint_1);
                case CommonEnums.eShape.Line:
                    return smethod_2(idrawObject_0 as LineTool, double_0, unitPoint_1);
                case CommonEnums.eShape.Arc:
                    return smethod_3(idrawObject_0 as ArcTool, double_0, unitPoint_1);
                case CommonEnums.eShape.Rectangle:
                    return smethod_5(idrawObject_0 as RectangleTool, double_0, unitPoint_1, icanvas_0);
                case CommonEnums.eShape.PolyLine:
                    return smethod_8(idrawObject_0 as PolyLineTool, double_0, unitPoint_1);
                case CommonEnums.eShape.Circle:
                case CommonEnums.eShape.Ellipse:
                case CommonEnums.eShape.Polygon:
                case CommonEnums.eShape.ClosedShape:
                    return smethod_7(idrawObject_0, double_0, unitPoint_1);
                default:
                    return null;
                case CommonEnums.eShape.Arc3:
                    return smethod_4(idrawObject_0 as Arc3Tool, double_0, unitPoint_1);
            }
        }

        private static SplineTool smethod_1(SplineTool splineTool_0, double double_0, UnitPoint unitPoint_1)
        {
            List<LineTool> list = PolyLineTool.GetLines(splineTool_0.SplineParam.ControlPoints).Cast<LineTool>().ToList();
            LineParameter lineParameter_ = new(unitPoint_1, new UnitPoint(unitPoint_1.XWhole, unitPoint_1.YWhole + 1.0));
            LineTool line = LineTool.GetLine(lineParameter_);
            double num = 0.0;
            for (int i = 0; i < list.Count; i++)
            {
                LineTool lineTool = list[i];
                if (!LineHelper.FindApparentIntersectPoint(lineTool, line, bool_0: false, bool_1: true).IsEmpty)
                {
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    num = LineHelper.LineAngle(unitPoint, unitPoint_1);
                    num -= lineTool.LineParam.Angle;
                    break;
                }
            }
            if (num == 0.0)
            {
                double num2 = splineTool_0.SplineParam.ControlPoints.Min((UnitPoint unitPoint4) => unitPoint4.XWhole);
                if (unitPoint_1.XWhole < num2)
                {
                    LineTool lineTool2 = list[0];
                    UnitPoint unitPoint2 = LineHelper.LineMidpoint(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
                    UnitPoint unitPoint_2 = HitUtil.LineEndpoint(unitPoint2, ConversionHelper.DegressToRadians(lineTool2.LineParam.Angle) + Math.PI / 2.0, double_0);
                    if (unitPoint_2.XWhole > unitPoint2.XWhole)
                    {
                        unitPoint_2 = HitUtil.LineEndpoint(unitPoint2, ConversionHelper.DegressToRadians(lineTool2.LineParam.Angle) - Math.PI / 2.0, double_0);
                    }
                    num = 0.0 - (LineHelper.LineAngle(unitPoint2, unitPoint_2) - lineTool2.LineParam.Angle);
                }
                else
                {
                    LineTool lineTool3 = list.Last();
                    UnitPoint unitPoint3 = LineHelper.LineMidpoint(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint);
                    UnitPoint unitPoint_3 = HitUtil.LineEndpoint(unitPoint3, ConversionHelper.DegressToRadians(lineTool3.LineParam.Angle) - Math.PI / 2.0, double_0);
                    if (unitPoint_3.XWhole < unitPoint3.XWhole)
                    {
                        unitPoint_3 = HitUtil.LineEndpoint(unitPoint3, ConversionHelper.DegressToRadians(lineTool3.LineParam.Angle) + Math.PI / 2.0, double_0);
                    }
                    num = LineHelper.LineAngle(unitPoint3, unitPoint_3) - lineTool3.LineParam.Angle;
                }
            }
            List<LineTool> list_0 = new();
            double double_1 = ConversionHelper.DegressToRadians(num);
            list.ForEach((LineTool lineTool5) =>
            {
                LineParameter lineParam = lineTool5.LineParam;
                double double_2 = ConversionHelper.DegressToRadians(lineParam.Angle) + double_1;
                UnitPoint unitPoint4 = LineHelper.LineMidpoint(lineParam.StartPoint, lineParam.EndPoint);
                UnitPoint unitPoint_4 = HitUtil.LineEndpoint(unitPoint4, double_2, double_0);
                LineTool item2 = smethod_2(lineTool5, double_0, unitPoint_4);
                list_0.Add(item2);
            });
            UnitPoint startPoint = list_0.First().LineParam.StartPoint;
            UnitPoint endPoint = list_0.Last().LineParam.EndPoint;
            List<UnitPoint> list2 = new();
            list2.Add(startPoint);
            List<UnitPoint> list3 = list2;
            for (int num3 = 0; num3 < list_0.Count - 1; num3++)
            {
                LineTool lineTool4 = list_0[num3];
                LineTool lineTool_ = list_0[num3 + 1];
                UnitPoint item = LineHelper.FindApparentIntersectPoint(lineTool4, lineTool_, bool_0: true, bool_1: true);
                list3.Add(item);
            }
            list3.Add(endPoint);
            IShapeParameter shapeParameter = splineTool_0.SplineParam.CloneParameter();
            shapeParameter.Points = list3.ToArray();
            return (SplineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Spline, shapeParameter);
        }

        private static LineTool smethod_2(LineTool lineTool_1, double double_0, UnitPoint unitPoint_1)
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
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(unitPoint3, num7, double_0, bool_0: false);
                UnitPoint unitPoint5 = HitUtil.LineEndpoint(unitPoint4, double_2, double_1, bool_0: false);
                LineParameter shapeParam = flag ? new LineParameter(unitPoint5, unitPoint4) : new LineParameter(unitPoint4, unitPoint5);
                return (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam);
            }
            return null;
        }

        private static ArcTool smethod_3(ArcTool arcTool_0, double double_0, UnitPoint unitPoint_1)
        {
            double num = PointHelper.Distance(arcTool_0.ArcParam.CenterPoint, unitPoint_1);
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromDrawObject(arcTool_0);
            return arcTool_0.Offset(double_0, num < arcTool_0.ArcParam.Radius, closeShape) as ArcTool;
        }

        private static Arc3Tool smethod_4(Arc3Tool arc3Tool_0, double double_0, UnitPoint unitPoint_1)
        {
            double num = PointHelper.Distance(arc3Tool_0.Arc3Param.CenterPoint, unitPoint_1);
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromDrawObject(arc3Tool_0);
            return arc3Tool_0.Offset(double_0, num < arc3Tool_0.Arc3Param.Radius, closeShape) as Arc3Tool;
        }

        private static RectangleTool smethod_5(RectangleTool rectangleTool_0, double double_0, UnitPoint unitPoint_1, ICanvas icanvas_0)
        {
            bool isInsideOffset = smethod_10(rectangleTool_0, unitPoint_1, icanvas_0.CoOrdinateSys.GetHitWidth());
            return rectangleTool_0.Offset(double_0, isInsideOffset, null) as RectangleTool;
        }

        private static OvalTool smethod_6(OvalTool ovalTool_0, double double_0, UnitPoint unitPoint_1, ICanvas icanvas_0)
        {
            bool isInsideOffset = smethod_11(ovalTool_0, unitPoint_1, icanvas_0.CoOrdinateSys.GetHitWidth());
            return ovalTool_0.Offset(double_0, isInsideOffset, null) as OvalTool;
        }

        private static IDrawObject smethod_7(IDrawObject idrawObject_0, double double_0, UnitPoint unitPoint_1)
        {
            if (idrawObject_0 is CloseShapeTool)
            {
                CloseShapeTool closeShapeTool = idrawObject_0 as CloseShapeTool;
                bool isInsideOffset = closeShapeTool.IsPointOnOrInside(unitPoint_1);
                return closeShapeTool.Offset(double_0, isInsideOffset, null);
            }
            List<IDrawObject> list = new();
            list.Add(idrawObject_0);
            CloseShapeTool closeShapeTool2 = CloseShapeTool.GetClosedShapes(list).FirstOrDefault();
            bool isInsideOffset2 = closeShapeTool2.IsPointOnOrInside(unitPoint_1);
            if (closeShapeTool2.Offset(double_0, isInsideOffset2, closeShapeTool2) is CloseShapeTool closeShapeTool3)
            {
                return closeShapeTool3.CloseShapeParam.DrawingObjects.FirstOrDefault();
            }
            return null;
        }

        private static PolyLineTool smethod_8(PolyLineTool polyLineTool_0, double double_0, UnitPoint unitPoint_1)
        {
            PolyLineTool idrawObject_ = polyLineTool_0.Clone() as PolyLineTool;
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(idrawObject_);
            bool isInsideOffset = closeShapeTool.IsPointInside(unitPoint_1);
            return polyLineTool_0.Offset(double_0, isInsideOffset, closeShapeTool) as PolyLineTool;
        }

        private static PointTool smethod_9(PointTool pointTool_0, double double_0, UnitPoint unitPoint_1)
        {
            PointTool pointTool = pointTool_0.Clone() as PointTool;
            double double_1 = LineHelper.LineAngleR(pointTool.PointParam.Point, unitPoint_1, 0.0);
            pointTool.PointParam.Point = HitUtil.LineEndpointFloating(pointTool.PointParam.Point, double_1, double_0, bool_0: false);
            return pointTool;
        }

        private static bool smethod_10(RectangleTool rectangleTool_0, UnitPoint unitPoint_1, double double_0)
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

        private static bool smethod_11(OvalTool ovalTool_0, UnitPoint unitPoint_1, double double_0)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(ovalTool_0.OvalParam.DrawingObjects);
            return closeShapeTool.IsPointInside(unitPoint_1);
        }

        private async Task method_0(UnitPoint unitPoint_1)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        if (HitList == null || HitList.Count == 0)
                        {
                            break;
                        }
                        if (HitList.Count > 1)
                        {
                            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("MULTIPLE_LINES_SELECTED"),
                                CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                            break;
                        }
                        IDrawObject idrawObject_0 = HitList.FirstOrDefault();
                        if (idrawObject_0 == null)
                        {
                            break;
                        }
                        OffsetShapeCadParam offsetShapeCadParam = await EditOffsetSettings();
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
                            OffsetCadParameter.OffsetData offsetData2 = CommandParam.Data.OffsetDrawObjs.FirstOrDefault((OffsetCadParameter.OffsetData offsetData_0) => offsetData_0.DrawingObject == idrawObject_0);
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
                                CommandParam.Data.OffsetDrawObjs.Remove(offsetData2);
                                idrawObject_0.IsSelected = false;
                            }
                        }
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        OffsetCadParameter.OffsetData offsetData = CommandParam.Data.OffsetDrawObjs.LastOrDefault();
                        if (offsetData != null)
                        {
                            offsetData.OffsetSide = unitPoint_1;
                        }
                        CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        RunOffset(CommandParam);
                        if (!CommandParam.KeepOrigianlShape)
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
            }
        }

        private async Task method_1(UnitPoint unitPoint_1)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    {
                        if (HitList == null || HitList.Count == 0)
                        {
                            break;
                        }
                        OffsetShapeCadParam offsetShapeCadParam = await EditOffsetSettings();
                        if (offsetShapeCadParam == null)
                        {
                            CurrentCanvas.SetCommand(new NoneCommand());
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                            break;
                        }
                        CommandParam.KeepOrigianlShape = offsetShapeCadParam.KeepOriginalShape;
                        CommandParam.OffsetBy = offsetShapeCadParam.OffsetBy;
                        HitList.ForEach((IDrawObject idrawObject_0) =>
                        {
                            idrawObject_0.IsSelected = true;
                        });
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                        break;
                    }
                case CommandEnums.CommandStatusExtended.Step2:
                    {
                        List<IDrawObject> list = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(HitList, bool_0: false);
                        CAMShapeTool cAMShapeTool = CurrentCanvas.CreateCAMShape(list);
                        if (cAMShapeTool == null)
                        {
                            await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"),
                                CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxIcon.Error);
                            CurrentCanvas.SetCommand(new NoneCommand());
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                            break;
                        }
                        bool offsetInside = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointInsideContour(unitPoint_1);
                        CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                        OffsetShape offsetShape = new();
                        offsetShape.KeepOriginalShape = CommandParam.KeepOrigianlShape;
                        offsetShape.OffsetBy = CommandParam.OffsetBy;
                        offsetShape.OffsetInside = offsetInside;
                        OffsetShape offsetShape_ = offsetShape;
                        OffsetCAD.ProcessOffset_SharpCorner(CurrentCanvas, cAMShapeTool, offsetShape_);
                        CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                        CurrentCanvas.DeselectShapes();
                        CurrentCanvas.SetCommand(new NoneCommand());
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                        CurrentCanvas.DoInvalidate();
                        break;
                    }
            }
        }

        private async Task<OffsetShapeCadParam> EditOffsetSettings()
        {
            OffsetShapeCadParam settings = CurrentCanvas.ConfigurationSettings.OffsetInputCadParam;
            OffsetShapeCadParam offsetShapeCadParam = new() { OffsetBy = settings.OffsetBy, KeepOriginalShape = settings.KeepOriginalShape };
            if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.OffsetCAD, offsetShapeCadParam))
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
