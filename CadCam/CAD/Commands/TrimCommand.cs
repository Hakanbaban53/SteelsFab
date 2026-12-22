using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    public class TrimCommand : BaseCommand
    {
        [field: CompilerGenerated]
        public IDrawObject SelectedObjectToTrim
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<IDrawObject> CuttingObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus();
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                Method0(hitList, mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("TRIM");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_UNWANTED_OBJECTS");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step2:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        public TrimCommand()
        {
            CuttingObjects = [];
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        private void Method0(List<IDrawObject> hits, UnitPoint unitPoint_1)
        {
            if (hits.Count > 0)
            {
                MousePoint = unitPoint_1;
                SelectedObjectToTrim = hits[0];
                CuttingObjects = [.. CurrentCanvas.DataModel.DrawingObjects];
                _ = CuttingObjects.Remove(SelectedObjectToTrim);
                if (!CuttingObjects.Contains(SelectedObjectToTrim))
                {
                    CurrentCanvas.DataModel.RemoveFromSelectedObjectList(SelectedObjectToTrim);
                    CurrentCanvas.DataModel.ClearMouseHoverList();
                    Method_1();
                }
            }
        }

        private void Method_1()
        {
            CuttingObjects = GetObjectInLineCurveForm(CuttingObjects);
            switch (SelectedObjectToTrim.ObjectType)
            {
                case CommonEnums.eShape.Line:
                    Method3();
                    break;
                case CommonEnums.eShape.Rectangle:
                    Method6();
                    break;
                case CommonEnums.eShape.Ellipse:
                    Method9();
                    break;
                case CommonEnums.eShape.PolyLine:
                    Method8();
                    break;
                case CommonEnums.eShape.Polygon:
                    Method7();
                    break;
                case CommonEnums.eShape.Arc2:
                case CommonEnums.eShape.Arc3:
                    Method4();
                    break;
                case CommonEnums.eShape.Circle:
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Curve:
                    Method5();
                    break;
                case CommonEnums.eShape.Spline:
                    Method2();
                    break;
                case CommonEnums.eShape.Text:
                case CommonEnums.eShape.ClosedShape:
                case CommonEnums.eShape.LeadInLeadOut:
                case CommonEnums.eShape.CAMShape:
                case CommonEnums.eShape.CuttingTool:
                case CommonEnums.eShape.BezierCurve:
                case CommonEnums.eShape.PolyBezierCurve:
                case CommonEnums.eShape.Remnant:
                case CommonEnums.eShape.Dimension:
                case CommonEnums.eShape.Insert:
                    break;
                case CommonEnums.eShape.MText or CommonEnums.eShape.RectangleUsingHeightWidth or
                    CommonEnums.eShape.RectangleUsingStartPointEndPoint or CommonEnums.eShape.LineUsingInputDialog or
                    CommonEnums.eShape.CircleUsingInputDialog or CommonEnums.eShape.PolygonUsingInputDialog or
                    CommonEnums.eShape.EllipseUsingInputDialog or CommonEnums.eShape.ErrorTool or
                    CommonEnums.eShape.Point or CommonEnums.eShape.Oval or CommonEnums.eShape.RadiusSlot or
                    CommonEnums.eShape.CommonCutGuide or CommonEnums.eShape.CommonCutLeadGuide or
                    CommonEnums.eShape.CommonCutLeadDirectionGuide or CommonEnums.eShape.JoinTool or
                    CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or
                    CommonEnums.eShape.Triangle or CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                    CommonEnums.eShape.TextMark:
                default:
                    break;
            }
        }

        private void Method2()
        {
            SplineTool? splineTool = SelectedObjectToTrim as SplineTool;
            List<UnitPoint> splinePoints = splineTool.SplineParam.SplinePoints;
            PolyLineTool polyLine = PolyLineTool.GetPolyLine([.. splinePoints]);
            List<IDrawObject> list = [polyLine];
            List<IDrawObject> ienumerable_ = CorrectContourCommand.CorrectShapesForCam(list);
            List<IDrawObject> list_ = [.. GetObjectInLineCurveForm(ienumerable_)];
            Method10(list_, polyLine);
        }

        private void Method3()
        {
            List<LineParameter> list = Method_12(SelectedObjectToTrim as LineTool);
            if (list.Count == 0)
            {
                return;
            }
            int num = -1;
            for (int i = 0; i < list.Count; i++)
            {
                LineParameter line = list[i];
                if (LineHelper.IsPointInLine(line, MousePoint, CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth))
                {
                    num = i;
                    break;
                }
            }
            List<LineParameter> list2 = [.. list.Take(num)];
            List<LineParameter> list3 = [.. list.Skip(num + 1)];
            if (list2.Count == 0 && list3.Count == 0)
            {
                return;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            CurrentCanvas.DataModel.DeleteObject(SelectedObjectToTrim);
            List<IDrawObject> list4 = [SelectedObjectToTrim];
            List<IDrawObject> list5 = [];
            if (list2.Count > 0)
            {
                if (list2.Count == 1)
                {
                    LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, list2[0]);
                    CurrentCanvas.DataModel.AddObject(lineTool);
                    lineTool.IsSelected = false;
                    list5.Add(lineTool);
                }
                else
                {
                    LineParameter shapeParam = new(list2[0].StartPoint, list2.Last().EndPoint);
                    LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam);
                    CurrentCanvas.DataModel.AddObject(lineTool2);
                    lineTool2.IsSelected = false;
                    list5.Add(lineTool2);
                }
            }
            if (list3.Count > 0)
            {
                if (list3.Count == 1)
                {
                    LineTool lineTool3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, list3[0]);
                    CurrentCanvas.DataModel.AddObject(lineTool3);
                    lineTool3.IsSelected = false;
                    list5.Add(lineTool3);
                }
                else
                {
                    LineParameter shapeParam2 = new(list3[0].StartPoint, list3.Last().EndPoint);
                    LineTool lineTool4 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam2);
                    CurrentCanvas.DataModel.AddObject(lineTool4);
                    lineTool4.IsSelected = false;
                    list5.Add(lineTool4);
                }
            }
            Method19(list5, list4);
            CurrentCanvas.DoInvalidate();
        }

        private void Method4()
        {
            CommonEnums.eShape objectType = SelectedObjectToTrim.ObjectType;
            if (objectType is not CommonEnums.eShape.Arc2 and not CommonEnums.eShape.Arc3)
            {
                return;
            }
            Arc3Tool? arc3Tool = SelectedObjectToTrim as Arc3Tool;
            List<Arc3Parameter> list = Method14(arc3Tool);
            if (list.Count == 0)
            {
                return;
            }
            int num = -1;
            for (int i = 0; i < list.Count; i++)
            {
                Arc3Parameter arc3Parameter = list[i];
                double currentHitWidth = CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth;
                if (ArcHelper.IsPointOnArc(arc3Parameter.GetArcParameter(), MousePoint, currentHitWidth))
                {
                    num = i;
                    break;
                }
            }
            List<Arc3Parameter> list2 = [.. list.Take(num)];
            List<Arc3Parameter> list3 = [.. list.Skip(num + 1)];
            if (list2.Count == 0 && list3.Count == 0)
            {
                return;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            CurrentCanvas.DataModel.DeleteObject(SelectedObjectToTrim);
            List<IDrawObject> list4 = [SelectedObjectToTrim];
            List<IDrawObject> list5 = [];
            double radius = list[0].Radius;
            UnitPoint centerPoint = list[0].CenterPoint;
            if (list2.Count > 0)
            {
                if (list2.Count == 1)
                {
                    Arc3Tool? arc3Tool2 = ShapeFactory.CreateShape(objectType, list2[0]) as Arc3Tool;
                    CurrentCanvas.DataModel.AddObject(arc3Tool2);
                    arc3Tool2.IsSelected = false;
                    list5.Add(arc3Tool2);
                }
                else
                {
                    Arc3Parameter shapeParam = new(arc3Tool.Arc3Param.Arc3Type, centerPoint, radius, list2[0].StartAngle, list2.Last().EndAngle, list2[0].Direction);
                    Arc3Tool? arc3Tool3 = ShapeFactory.CreateShape(objectType, shapeParam) as Arc3Tool;
                    CurrentCanvas.DataModel.AddObject(arc3Tool3);
                    arc3Tool3.IsSelected = false;
                    list5.Add(arc3Tool3);
                }
            }
            if (list3.Count > 0)
            {
                if (list3.Count == 1)
                {
                    Arc3Tool? arc3Tool4 = ShapeFactory.CreateShape(objectType, list3[0]) as Arc3Tool;
                    CurrentCanvas.DataModel.AddObject(arc3Tool4);
                    arc3Tool4.IsSelected = false;
                    list5.Add(arc3Tool4);
                }
                else
                {
                    Arc3Parameter shapeParam2 = new(arc3Tool.Arc3Param.Arc3Type, centerPoint, radius, list3[0].StartAngle, list3.Last().EndAngle, list3[0].Direction);
                    Arc3Tool? arc3Tool5 = ShapeFactory.CreateShape(objectType, shapeParam2) as Arc3Tool;
                    CurrentCanvas.DataModel.AddObject(arc3Tool5);
                    arc3Tool5.IsSelected = false;
                    list5.Add(arc3Tool5);
                }
            }
            Method19(list5, list4);
            CurrentCanvas.DoInvalidate();
        }

        private void Method5()
        {
            List<ArcParameter> list = SelectedObjectToTrim.ObjectType switch
            {
                CommonEnums.eShape.Circle => Method16(SelectedObjectToTrim as CircleTool),
                CommonEnums.eShape.Arc => Method13(SelectedObjectToTrim as ArcTool),
                CommonEnums.eShape.Line => throw new NotImplementedException(),
                CommonEnums.eShape.Rectangle => throw new NotImplementedException(),
                CommonEnums.eShape.Ellipse => throw new NotImplementedException(),
                CommonEnums.eShape.PolyLine => throw new NotImplementedException(),
                CommonEnums.eShape.Polygon => throw new NotImplementedException(),
                CommonEnums.eShape.Text => throw new NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                CommonEnums.eShape.Arc2 => throw new NotImplementedException(),
                CommonEnums.eShape.Arc3 => throw new NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new NotImplementedException(),
                CommonEnums.eShape.Curve => throw new NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                CommonEnums.eShape.Insert => throw new NotImplementedException(),
                CommonEnums.eShape.Spline => throw new NotImplementedException(),
                CommonEnums.eShape.MText => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
                CommonEnums.eShape.Point => throw new NotImplementedException(),
                CommonEnums.eShape.Oval => throw new NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                CommonEnums.eShape.JoinTool => throw new NotImplementedException(),
                CommonEnums.eShape.Square => throw new NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new NotImplementedException(),
                CommonEnums.eShape.Image => throw new NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                _ => Method15(SelectedObjectToTrim as CurveTool),
            };
            if (list.Count == 0)
            {
                return;
            }
            int num = -1;
            for (int i = 0; i < list.Count; i++)
            {
                ArcParameter arc = list[i];
                double currentHitWidth = CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth;
                if (ArcHelper.IsPointOnArc(arc, MousePoint, currentHitWidth))
                {
                    num = i;
                    break;
                }
            }
            List<ArcParameter> list2 = [.. list.Take(num)];
            List<ArcParameter> list3 = [.. list.Skip(num + 1)];
            if (list2.Count == 0 && list3.Count == 0)
            {
                return;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            CurrentCanvas.DataModel.DeleteObject(SelectedObjectToTrim);
            List<IDrawObject> list4 = [SelectedObjectToTrim];
            List<IDrawObject> list5 = [];
            double radius = list[0].Radius;
            UnitPoint centerPoint = list[0].CenterPoint;
            if (list2.Count > 0)
            {
                if (list2.Count == 1)
                {
                    ArcTool arcTool = (ArcTool)ShapeFactory.CreateShape(CommonEnums.eShape.Arc, list2[0]);
                    CurrentCanvas.DataModel.AddObject(arcTool);
                    arcTool.IsSelected = false;
                    list5.Add(arcTool);
                }
                else
                {
                    ArcParameter shapeParam = new(centerPoint, radius, list2[0].StartAngle, list2.Last().EndAngle);
                    ArcTool arcTool2 = (ArcTool)ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam);
                    CurrentCanvas.DataModel.AddObject(arcTool2);
                    arcTool2.IsSelected = false;
                    list5.Add(arcTool2);
                }
            }
            if (list3.Count > 0)
            {
                if (list3.Count == 1)
                {
                    ArcTool arcTool3 = (ArcTool)ShapeFactory.CreateShape(CommonEnums.eShape.Arc, list3[0]);
                    CurrentCanvas.DataModel.AddObject(arcTool3);
                    arcTool3.IsSelected = false;
                    list5.Add(arcTool3);
                }
                else
                {
                    ArcParameter shapeParam2 = new(centerPoint, radius, list3[0].StartAngle, list3.Last().EndAngle);
                    ArcTool arcTool4 = (ArcTool)ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam2);
                    CurrentCanvas.DataModel.AddObject(arcTool4);
                    arcTool4.IsSelected = false;
                    list5.Add(arcTool4);
                }
            }
            Method19(list5, list4);
            CurrentCanvas.DoInvalidate();
        }

        private void Method6()
        {
            RectangleTool? item = SelectedObjectToTrim as RectangleTool;
            List<IDrawObject> list = [item];
            List<IDrawObject> ienumerable_ = list;
            List<IDrawObject> objectInLineCurveForm = GetObjectInLineCurveForm(ienumerable_);
            List<UnitPoint> list_0 = [];
            objectInLineCurveForm.ForEach(idrawObject_0 =>
            {
                list_0.Add((idrawObject_0.ShapeParam as LineParameter).StartPoint);
            });
            list_0.Add(list_0[0]);
            PolyLineTool polyLineTool_ = (PolyLineTool)ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list_0));
            Method10(objectInLineCurveForm, polyLineTool_);
        }

        private void Method7()
        {
            PolygonTool? item = SelectedObjectToTrim as PolygonTool;
            List<IDrawObject> list = [item];
            List<IDrawObject> ienumerable_ = list;
            List<IDrawObject> objectInLineCurveForm = GetObjectInLineCurveForm(ienumerable_);
            List<UnitPoint> list_0 = [];
            objectInLineCurveForm.ForEach(idrawObject_0 =>
            {
                list_0.Add((idrawObject_0.ShapeParam as LineParameter).StartPoint);
            });
            list_0.Add(list_0[0]);
            PolyLineTool polyLineTool_ = (PolyLineTool)ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list_0));
            Method10(objectInLineCurveForm, polyLineTool_);
        }

        private void Method8()
        {
            PolyLineTool? polyLineTool = SelectedObjectToTrim as PolyLineTool;
            List<IDrawObject> list = [polyLineTool];
            List<IDrawObject> ienumerable_ = list;
            List<IDrawObject> list_ = [.. GetObjectInLineCurveForm(ienumerable_)];
            Method10(list_, polyLineTool);
        }

        private void Method9()
        {
            EllipseTool? item = SelectedObjectToTrim as EllipseTool;
            List<IDrawObject> list = [item];
            List<IDrawObject> ienumerable_ = list;
            List<IDrawObject> objectInLineCurveForm = GetObjectInLineCurveForm(ienumerable_);
            List<UnitPoint> list_0 = [];
            objectInLineCurveForm.ForEach(idrawObject_0 =>
            {
                list_0.Add((idrawObject_0.ShapeParam as LineParameter).StartPoint);
            });
            list_0.Add(list_0[0]);
            PolyLineTool polyLineTool_ = (PolyLineTool)ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list_0));
            Method10(objectInLineCurveForm, polyLineTool_);
        }

        private void Method10(List<IDrawObject> list_1, PolyLineTool polyLineTool_0)
        {
            ShapeHelper.ArrangeShapesInStartEndFormat(ref list_1);
            List<IShapeParameter> list = [];
            for (int i = 0; i < list_1.Count; i++)
            {
                LineTool? lineTool = list_1[i] as LineTool;
                List<LineParameter> list2 = Method_12(lineTool);
                if (list2.Count == 0)
                {
                    list.Add(lineTool.LineParam);
                }
                else
                {
                    list.AddRange(list2);
                }
            }
            if (list.Count < 2)
            {
                return;
            }
            List<IDrawObject> list_2 = [];
            list.ForEach(p =>
            {
                list_2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, p));
            });
            int num = -1;
            for (int num2 = 0; num2 < list_2.Count; num2++)
            {
                LineTool? lineTool2 = list_2[num2] as LineTool;
                if (lineTool2.GetPointInShape(CurrentCanvas, MousePoint))
                {
                    num = num2;
                    break;
                }
            }
            if (num == -1)
            {
                return;
            }
            LineTool? lineTool_0 = list_2[num] as LineTool;
            int num3 = num;
            for (int num4 = num - 1; num4 >= 0; num4--)
            {
                LineTool? line = list_2[num4] as LineTool;
                if (!line.LineParam.IsConnected(lineTool_0.LineParam, CommonConstants.MeetTolerance))
                {
                    break;
                }
                if (polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, lineTool_0.LineParam.StartPoint)))
                {
                    if (Method17(line.LineParam.StartPoint, lineTool_0.LineParam.StartPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line.LineParam.StartPoint)))
                    {
                        lineTool_0 = line;
                        num3 = num4;
                        continue;
                    }
                    if (Method17(line.LineParam.EndPoint, lineTool_0.LineParam.StartPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line.LineParam.EndPoint)))
                    {
                        lineTool_0 = line;
                        num3 = num4;
                        continue;
                    }
                }
                if (!polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, lineTool_0.LineParam.EndPoint)))
                {
                    break;
                }
                if (Method17(line.LineParam.StartPoint, lineTool_0.LineParam.EndPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => unitPoint_0.IsEqual(line.LineParam.StartPoint)) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => unitPoint_0.IsEqual(line.LineParam.StartPoint)))
                {
                    lineTool_0 = line;
                    num3 = num4;
                    continue;
                }
                if (!Method17(line.LineParam.EndPoint, lineTool_0.LineParam.EndPoint) || !polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line.LineParam.EndPoint)))
                {
                    break;
                }
                lineTool_0 = line;
                num3 = num4;
            }
            if (num3 == 0)
            {
                for (int num5 = list_2.Count - 1; num5 > num3; num5--)
                {
                    LineTool? line2 = list_2[num5] as LineTool;
                    if (!line2.LineParam.IsConnected(lineTool_0.LineParam, CommonConstants.MeetTolerance))
                    {
                        break;
                    }
                    if (polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, lineTool_0.LineParam.StartPoint)))
                    {
                        if (Method17(line2.LineParam.StartPoint, lineTool_0.LineParam.StartPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line2.LineParam.StartPoint)))
                        {
                            lineTool_0 = list_2[num5] as LineTool;
                            list_2.RemoveAt(num5);
                            continue;
                        }
                        if (Method17(line2.LineParam.EndPoint, lineTool_0.LineParam.StartPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line2.LineParam.EndPoint)))
                        {
                            lineTool_0 = list_2[num5] as LineTool;
                            list_2.RemoveAt(num5);
                            continue;
                        }
                    }
                    if (!polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, lineTool_0.LineParam.EndPoint)))
                    {
                        break;
                    }
                    if (Method17(line2.LineParam.StartPoint, lineTool_0.LineParam.EndPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line2.LineParam.StartPoint)))
                    {
                        lineTool_0 = list_2[num5] as LineTool;
                        list_2.RemoveAt(num5);
                        continue;
                    }
                    if (!Method17(line2.LineParam.EndPoint, lineTool_0.LineParam.EndPoint) || !polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line2.LineParam.EndPoint)))
                    {
                        break;
                    }
                    lineTool_0 = list_2[num5] as LineTool;
                    list_2.RemoveAt(num5);
                }
            }
            if (num > list_2.Count - 1)
            {
                return;
            }
            int num6 = num;
            lineTool_0 = list_2[num] as LineTool;
            for (int num7 = num + 1; num7 < list_2.Count; num7++)
            {
                LineTool? line3 = list_2[num7] as LineTool;
                if (!line3.LineParam.IsConnected(lineTool_0.LineParam, CommonConstants.MeetTolerance))
                {
                    break;
                }
                if (polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, lineTool_0.LineParam.StartPoint)))
                {
                    if (Method17(line3.LineParam.StartPoint, lineTool_0.LineParam.StartPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line3.LineParam.StartPoint)))
                    {
                        lineTool_0 = line3;
                        num6 = num7;
                        continue;
                    }
                    if (Method17(line3.LineParam.EndPoint, lineTool_0.LineParam.StartPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line3.LineParam.EndPoint)))
                    {
                        lineTool_0 = line3;
                        num6 = num7;
                        continue;
                    }
                }
                if (!polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, lineTool_0.LineParam.EndPoint)))
                {
                    break;
                }
                if (Method17(line3.LineParam.StartPoint, lineTool_0.LineParam.EndPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line3.LineParam.StartPoint)))
                {
                    lineTool_0 = line3;
                    num6 = num7;
                    continue;
                }
                if (!Method17(line3.LineParam.EndPoint, lineTool_0.LineParam.EndPoint) || !polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line3.LineParam.EndPoint)))
                {
                    break;
                }
                lineTool_0 = line3;
                num6 = num7;
            }
            if (num6 == list_2.Count - 1)
            {
                int num8;
                for (num8 = 0; num8 < num3; num8++)
                {
                    LineTool? line4 = list_2[num8] as LineTool;
                    if (!line4.LineParam.IsConnected(lineTool_0.LineParam, CommonConstants.MeetTolerance))
                    {
                        break;
                    }
                    if (polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, lineTool_0.LineParam.StartPoint)))
                    {
                        if (Method17(line4.LineParam.StartPoint, lineTool_0.LineParam.StartPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line4.LineParam.StartPoint)))
                        {
                            lineTool_0 = list_2[num8] as LineTool;
                            list_2.RemoveAt(num8);
                            if (num3 > num8)
                            {
                                num3--;
                            }
                            num8--;
                            continue;
                        }
                        if (Method17(line4.LineParam.EndPoint, lineTool_0.LineParam.StartPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line4.LineParam.EndPoint)))
                        {
                            lineTool_0 = list_2[num8] as LineTool;
                            list_2.RemoveAt(num8);
                            if (num3 > num8)
                            {
                                num3--;
                            }
                            num8--;
                            continue;
                        }
                    }
                    if (!polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, lineTool_0.LineParam.EndPoint)))
                    {
                        break;
                    }
                    if (Method17(line4.LineParam.StartPoint, lineTool_0.LineParam.EndPoint) && polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line4.LineParam.StartPoint)))
                    {
                        lineTool_0 = list_2[num8] as LineTool;
                        list_2.RemoveAt(num8);
                        if (num3 > num8)
                        {
                            num3--;
                        }
                        num8--;
                        continue;
                    }
                    if (!Method17(line4.LineParam.EndPoint, lineTool_0.LineParam.EndPoint) || !polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, line4.LineParam.EndPoint)))
                    {
                        break;
                    }
                    lineTool_0 = list_2[num8] as LineTool;
                    list_2.RemoveAt(num8);
                    if (num3 > num8)
                    {
                        num3--;
                    }
                    num8--;
                }
                num6 = list_2.Count - 1;
            }
            List<UnitPoint> list_3 = [];
            for (int num9 = 0; num9 < num3; num9++)
            {
                LineTool? lineTool3 = list_2[num9] as LineTool;
                list_3.Add(lineTool3.LineParam.StartPoint);
                if (num9 == num3 - 1)
                {
                    list_3.Add(lineTool3.LineParam.EndPoint);
                }
            }
            int int_0;
            for (int_0 = 1; int_0 < list_3.Count - 1; int_0++)
            {
                if (!polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, list_3[int_0])))
                {
                    list_3.RemoveAt(int_0);
                    int_0--;
                }
            }
            List<UnitPoint> list_4 = [];
            for (int num10 = num6 + 1; num10 < list_2.Count; num10++)
            {
                LineTool? lineTool4 = list_2[num10] as LineTool;
                list_4.Add(lineTool4.LineParam.StartPoint);
                if (num10 == list_2.Count - 1)
                {
                    list_4.Add(lineTool4.LineParam.EndPoint);
                }
            }
            int int_1;
            for (int_1 = 1; int_1 < list_4.Count - 1; int_1++)
            {
                if (!polyLineTool_0.PolyLineParam.Points.Any(unitPoint_0 => Method17(unitPoint_0, list_4[int_1])))
                {
                    list_4.RemoveAt(int_1);
                    int_1--;
                }
            }
            if (list_3.Count != 0 || list_4.Count != 0)
            {
                Method11([list_3, list_4]);
            }
        }

        private void Method11(IEnumerable<List<UnitPoint>> ienumerable_0)
        {
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
            CurrentCanvas.DataModel.DeleteObject(SelectedObjectToTrim);
            List<IDrawObject> list = [SelectedObjectToTrim];
            List<IDrawObject> list2 = [];
            if (SelectedObjectToTrim.ObjectType == CommonEnums.eShape.Ellipse)
            {
                EllipseParameter? ellipseParameter = SelectedObjectToTrim.ShapeParam as EllipseParameter;
                UnitPoint centerPoint = ellipseParameter.CenterPoint;
                List<List<UnitPoint>> list3 = [.. ienumerable_0];
                _ = list3.RemoveAll(list_1 => list_1.Count == 0);
                if (list3.Count > 1)
                {
                    List<UnitPoint> list4 = list3.Last();
                    List<UnitPoint> list5 = list3.First();
                    if (list4.Last().IsConnected(list5.First()))
                    {
                        list4.AddRange(list5);
                        list3.RemoveAt(0);
                    }
                }
                foreach (List<UnitPoint> item in list3)
                {
                    if (item.Count != 0)
                    {
                        double num = LineHelper.LineAngle(centerPoint, item.First());
                        double num2 = LineHelper.LineAngle(centerPoint, item.Last());
                        if (num.Round() != num2.Round())
                        {
                            double startAngleR = (num - ellipseParameter.Angle) * (Math.PI / 180.0);
                            double endangleR = (num2 - ellipseParameter.Angle) * (Math.PI / 180.0);
                            EllipseParameter shapeParam = new(centerPoint, ellipseParameter.XRadius, ellipseParameter.YRadius, ellipseParameter.Angle, startAngleR, endangleR);
                            EllipseTool ellipseTool = (EllipseTool)ShapeFactory.CreateShape(CommonEnums.eShape.Ellipse, shapeParam);
                            CurrentCanvas.DataModel.AddObject(ellipseTool);
                            ellipseTool.IsSelected = false;
                            list2.Add(ellipseTool);
                        }
                    }
                }
            }
            else
            {
                foreach (List<UnitPoint> item2 in ienumerable_0)
                {
                    if (item2.Count != 0)
                    {
                        PolyLineParameter shapeParam2 = new(item2);
                        IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam2);
                        CurrentCanvas.DataModel.AddObject(drawObject);
                        drawObject.IsSelected = false;
                        list2.Add(drawObject);
                    }
                }
            }
            Method19(list2, list);
            CurrentCanvas.DoInvalidate();
        }

        public static List<IDrawObject> GetObjectInLineCurveForm(IEnumerable<IDrawObject> ienumerable0)
        {
            IEnumerable<IShapeParameter> lineCurvesLightWeightWithoutOrder = CloseShapeTool.GetLineCurvesLightWeightWithoutOrder(ienumerable0.ToList().GetFilterCloseShapeIDrawObjects());
            List<IDrawObject> list = [];
            foreach (IShapeParameter item2 in lineCurvesLightWeightWithoutOrder)
            {
                if (item2 is LineParameter lineParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                    list.Add(item);
                }
                else if (item2 is LightLineParameter lightLineParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(new UnitPoint(lightLineParameter.X1, lightLineParameter.Y1), new UnitPoint(lightLineParameter.X2, lightLineParameter.Y2)));
                    list.Add(item);
                }
                else if (item2 is ArcParameter arcParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter);
                    list.Add(item);
                }
                else if (item2 is Arc3Parameter arc3Parameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc3, arc3Parameter);
                    list.Add(item);
                }
                else if (item2 is CurveParameter curveParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter);
                    list.Add(item);
                }
                else if (item2 is LightCurveParameter lightCurveParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, lightCurveParameter.GetCurveParameter());
                    list.Add(item);
                }
                else if (item2 is CircleParameter circleParameter)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, circleParameter);
                    list.Add(item);
                }
            }
            return list;
        }

        private List<LineParameter> Method_12(LineTool lineTool_1)
        {
            List<UnitPoint> list = [];
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int num = 0;
                UnitPoint iP = UnitPoint.Null;
                UnitPoint iP2 = UnitPoint.Null;
                UnitPoint ciP = UnitPoint.Null;
                UnitPoint ciP2 = UnitPoint.Null;
                switch (cuttingObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter? lineParameter = cuttingObject.ShapeParam as LineParameter;
                            UnitPoint unitPoint = LineHelper.LinesIntersectPoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, lineParameter.StartPoint, lineParameter.EndPoint);
                            if (unitPoint == UnitPoint.Empty)
                            {
                                if (LineHelper.IsPointInLine(lineTool_1.LineParam, lineParameter.StartPoint, CommonConstants.IntersectionTestTolerance))
                                {
                                    unitPoint = lineParameter.StartPoint;
                                }
                                else
                                {
                                    if (!LineHelper.IsPointInLine(lineTool_1.LineParam, lineParameter.EndPoint, CommonConstants.IntersectionTestTolerance))
                                    {
                                        break;
                                    }
                                    unitPoint = lineParameter.EndPoint;
                                }
                            }
                            if (!Method17(unitPoint, lineTool_1.LineParam.StartPoint) && !Method17(unitPoint, lineTool_1.LineParam.EndPoint))
                            {
                                num = 1;
                                iP = unitPoint;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleParameter? circle = cuttingObject.ShapeParam as CircleParameter;
                            num = IntersectionHelper.CircleLineIntersection(circle, lineTool_1.LineParam, ref iP, ref iP2, ref ciP, ref ciP2);
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter? arc = (cuttingObject.ObjectType != CommonEnums.eShape.Arc) ? (cuttingObject.ShapeParam as CurveParameter) : (cuttingObject.ShapeParam as ArcParameter).GetCurveParameter();
                            num = IntersectionHelper.CurveLineIntersection(arc, lineTool_1.LineParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                            if (num > 0 && (Method17(iP, lineTool_1.LineParam.StartPoint) || Method17(iP, lineTool_1.LineParam.EndPoint)))
                            {
                                num--;
                                iP = iP2;
                            }
                            if (num > 0 && (Method17(iP2, lineTool_1.LineParam.StartPoint) || Method17(iP2, lineTool_1.LineParam.EndPoint)))
                            {
                                num--;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Rectangle or CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or
                        CommonEnums.eShape.Polygon or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                        CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
                if (num != 0)
                {
                    list.Add(iP);
                    if (num == 2)
                    {
                        list.Add(iP2);
                    }
                }
            }
            List<LineParameter> list2 = [];
            List<UnitPoint> list3 = [.. list.OrderBy(unitPoint_0 => PointHelper.Distance(lineTool_1.LineParam.StartPoint, unitPoint_0))];
            list3.Insert(0, lineTool_1.LineParam.StartPoint);
            list3.Add(lineTool_1.LineParam.EndPoint);
            for (int num2 = 0; num2 < list3.Count - 1; num2++)
            {
                UnitPoint p = list3[num2];
                UnitPoint p2 = list3[num2 + 1];
                list2.Add(new LineParameter(p, p2));
            }
            return list2;
        }

        private List<ArcParameter> Method13(ArcTool arcTool_0)
        {
            CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, arcTool_0.ArcParam.GetCurveParameter());
            return Method15(curveTool_);
        }

        private List<Arc3Parameter> Method14(Arc3Tool arc3Tool_0)
        {
            CurveTool curveTool_ = (CurveTool)ShapeFactory.CreateShape(CommonEnums.eShape.Curve, arc3Tool_0.Arc3Param.GetCurveParameter());
            List<ArcParameter> list = Method15(curveTool_);
            List<Arc3Parameter> list2 = [];
            CommonEnums.eArc3Type arc3Type = arc3Tool_0.Arc3Param.Arc3Type;
            for (int i = 0; i < list.Count; i++)
            {
                ArcParameter param = list[i];
                Arc3Parameter item = ArcHelper.ConvertArcParamToArc3Param(arc3Type, param);
                list2.Add(item);
            }
            return list2;
        }

        private List<ArcParameter> Method15(CurveTool curveTool_0)
        {
            List<UnitPoint> list = [];
            CurveParameter selectedCurveParam = curveTool_0.CurveParam;
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int num = 0;
                UnitPoint iP = UnitPoint.Null;
                UnitPoint iP2 = UnitPoint.Null;
                UnitPoint c = UnitPoint.Null;
                UnitPoint c2 = UnitPoint.Null;
                switch (cuttingObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter? lineParameter = cuttingObject.ShapeParam as LineParameter;
                            num = IntersectionHelper.CurveLineIntersection(selectedCurveParam, lineParameter, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                            if (num != 0)
                            {
                                break;
                            }
                            iP = UnitPoint.Null;
                            iP2 = UnitPoint.Null;
                            if (ArcHelper.IsPointOnCurve(selectedCurveParam, lineParameter.StartPoint))
                            {
                                iP = lineParameter.StartPoint;
                                num = 1;
                            }
                            if (ArcHelper.IsPointOnCurve(selectedCurveParam, lineParameter.EndPoint))
                            {
                                if (num == 0)
                                {
                                    iP = lineParameter.EndPoint;
                                    num++;
                                }
                                else
                                {
                                    iP2 = lineParameter.EndPoint;
                                    num++;
                                }
                            }
                            break;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleParameter? second = cuttingObject.ShapeParam as CircleParameter;
                            num = IntersectionHelper.CurveCircleIntersection(selectedCurveParam, second, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter? first = (cuttingObject.ObjectType != CommonEnums.eShape.Arc) ? (cuttingObject.ShapeParam as CurveParameter) : (cuttingObject.ShapeParam as ArcParameter).GetCurveParameter();
                            num = IntersectionHelper.CurveCurveIntersection(first, selectedCurveParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                            break;
                        }
                    case CommonEnums.eShape.Rectangle or CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or
                        CommonEnums.eShape.Polygon or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                        CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
                if (num > 0 && (Method17(iP, selectedCurveParam.StartPoint) || Method17(iP, selectedCurveParam.EndPoint)))
                {
                    num--;
                    iP = iP2;
                }
                if (num > 0 && (Method17(iP2, selectedCurveParam.StartPoint) || Method17(iP2, selectedCurveParam.EndPoint)))
                {
                    num--;
                }
                if (num != 0)
                {
                    list.Add(iP);
                    if (num == 2)
                    {
                        list.Add(iP2);
                    }
                }
            }
            List<ArcParameter> list2 = [];
            List<double> list3 = [.. list.Select(unitPoint_0 => LineHelper.LineAngle(selectedCurveParam.CenterPoint, unitPoint_0))];
            if (list3.Count == 0)
            {
                return list2;
            }
            ArcParameter arcParameter = (selectedCurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? new ArcParameter(selectedCurveParam.CenterPoint, selectedCurveParam.Radius, selectedCurveParam.EndAngle, selectedCurveParam.StartAngle) : new ArcParameter(selectedCurveParam.CenterPoint, selectedCurveParam.Radius, selectedCurveParam.StartAngle, selectedCurveParam.EndAngle);
            if (arcParameter.Direction == CommonEnums.eArc3PDirection.kCW)
            {
                arcParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
            }
            if (arcParameter.EndAngle < arcParameter.StartAngle)
            {
                arcParameter.EndAngle += 360.0;
            }
            double num2 = arcParameter.StartAngle.Round(2);
            double num3 = arcParameter.EndAngle.Round(2);
            for (int num4 = 0; num4 < list3.Count; num4++)
            {
                double num5 = list3[num4].Round(2);
                if (num5 < num2 && num5 + 360.0 <= num3)
                {
                    list3[num4] += 360.0;
                }
            }
            List<double> list4 = [.. list3.OrderBy(double_0 => double_0)];
            double num6 = 0.019;
            if (list4[0].Round(2) == arcParameter.StartAngle.Round(2))
            {
                double num7 = list4[0];
                if (num7 > arcParameter.StartAngle)
                {
                    double arcLenght = ArcHelper.GetArcLenght(new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartAngle, num7));
                    if (arcLenght.RoundToThreePrecision() > num6)
                    {
                        list4.Insert(0, arcParameter.StartAngle);
                    }
                    else
                    {
                        list4[0] = arcParameter.StartAngle;
                    }
                }
            }
            else
            {
                list4.Insert(0, arcParameter.StartAngle);
            }
            if (list4.Last().Round(2) == arcParameter.EndAngle.Round(2))
            {
                double num8 = list4.Last();
                if (num8 < arcParameter.EndAngle)
                {
                    double arcLenght2 = ArcHelper.GetArcLenght(new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, num8, arcParameter.EndAngle));
                    if (arcLenght2.RoundToThreePrecision() > num6)
                    {
                        list4.Add(arcParameter.EndAngle);
                    }
                    else
                    {
                        list4[^1] = arcParameter.EndAngle;
                    }
                }
            }
            else
            {
                list4.Add(arcParameter.EndAngle);
            }
            for (int num9 = 0; num9 < list4.Count - 1; num9++)
            {
                double sAngle = list4[num9];
                double eAngle = list4[num9 + 1];
                list2.Add(new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, sAngle, eAngle));
            }
            return list2;
        }

        private List<ArcParameter> Method16(CircleTool circleTool_0)
        {
            List<UnitPoint> list = [];
            CircleParameter selectedCircleParam = circleTool_0.CircleParam;
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int num = 0;
                UnitPoint iP = UnitPoint.Null;
                UnitPoint iP2 = UnitPoint.Null;
                UnitPoint c = UnitPoint.Null;
                UnitPoint c2 = UnitPoint.Null;
                switch (cuttingObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter? lineParameter = cuttingObject.ShapeParam as LineParameter;
                            num = IntersectionHelper.CircleLineIntersection(selectedCircleParam, lineParameter, ref iP, ref iP2, ref c, ref c2);
                            if (num != 0)
                            {
                                break;
                            }
                            if (CircleHelper.IsPointInCircle(selectedCircleParam.CenterPoint, selectedCircleParam.Radius, lineParameter.StartPoint, CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth))
                            {
                                iP = lineParameter.StartPoint;
                                num++;
                            }
                            if (CircleHelper.IsPointInCircle(selectedCircleParam.CenterPoint, selectedCircleParam.Radius, lineParameter.EndPoint, CurrentCanvas.MCoOrdinateSystem.CurrentHitWidth))
                            {
                                if (num == 0)
                                {
                                    iP = lineParameter.EndPoint;
                                    num++;
                                }
                                else
                                {
                                    iP2 = lineParameter.EndPoint;
                                    num++;
                                }
                            }
                            break;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleParameter? movingCircle = cuttingObject.ShapeParam as CircleParameter;
                            num = IntersectionHelper.CircleCircleIntersection(selectedCircleParam, movingCircle, ref iP, ref iP2);
                            if (num > 0)
                            {
                                num = 2;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter? first = (cuttingObject.ObjectType != CommonEnums.eShape.Arc) ? (cuttingObject.ShapeParam as CurveParameter) : (cuttingObject.ShapeParam as ArcParameter).GetCurveParameter();
                            num = IntersectionHelper.CurveCircleIntersection(first, selectedCircleParam, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref c, ref c2);
                            break;
                        }
                    case CommonEnums.eShape.Rectangle or CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or
                        CommonEnums.eShape.Polygon or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                        CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
                if (num != 0)
                {
                    list.Add(iP);
                    if (num == 2)
                    {
                        list.Add(iP2);
                    }
                }
            }
            List<ArcParameter> list2 = [];
            if (list.Count < 2)
            {
                return list2;
            }
            List<double> source = [.. list.Select(unitPoint_0 => LineHelper.LineAngle(selectedCircleParam.CenterPoint, unitPoint_0))];
            List<double> source2 = [.. source.OrderBy(double_0 => double_0)];
            source2 = [.. source2.Distinct()];
            double num3;
            double num4;
            for (int num2 = 0; num2 < source2.Count - 1; num2++)
            {
                num3 = source2[num2];
                num4 = source2[num2 + 1];
                if (num3 % 360.0 != num4 % 360.0)
                {
                    list2.Add(new ArcParameter(selectedCircleParam.CenterPoint, selectedCircleParam.Radius, num3, num4));
                }
            }
            num3 = source2.Last();
            num4 = source2.First();
            if (num3 > num4)
            {
                num4 += 360.0;
            }
            list2.Add(new ArcParameter(selectedCircleParam.CenterPoint, selectedCircleParam.Radius, num3, num4));
            return list2;
        }

        private static bool Method17(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            return unitPoint_1.IsConnected(unitPoint_2, CommonConstants.IntersectionTestTolerance);
        }

        private void Method19(List<IDrawObject> list_1, List<IDrawObject> list_2)
        {
            CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = true;
            UndoRedoAdd item = new(CurrentCanvas.DataModel.ActiveLayer, list_1);
            UndoRedoRemove item2 = new(CurrentCanvas.DataModel.ActiveLayer, list_2);
            List<IUndoRedoBase> list = [item, item2];
            List<IUndoRedoBase> ienumerable_ = list;
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBunch(ienumerable_));
        }

    }
}
