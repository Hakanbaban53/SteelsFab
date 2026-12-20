using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;

namespace SteelsCAM.CadCam.Command
{
    public class ExtendCommand : BaseCommand
    {
        private IDrawObject idrawObject_0;

        private IDrawObject idrawObject_1;

        [CompilerGenerated]
        private IDrawObject idrawObject_2;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        public IDrawObject SelectedObjectToTrim
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_2;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_2 = value;
            }
        }

        public List<IDrawObject> CuttingObjects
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

        public override void Execute()
        {
            if (CanExecute())
            {
                method_10();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                ShowCommandStatus();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                method_0(hitList, mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("EXTEND");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_THE_OBJECT_TO_BE_EXTENDED_TO");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_THE_OBJECT_TO_EXTEND");
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        public ExtendCommand()
        {
            CuttingObjects = new List<IDrawObject>();
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        private void method_0(IEnumerable<IDrawObject> ienumerable_0, UnitPoint unitPoint_1)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                if (ienumerable_0.Count() == 0)
                {
                    return;
                }
                IDrawObject drawObject = ienumerable_0.First();
                if (!CuttingObjects.Contains(drawObject))
                {
                    CuttingObjects.Add(drawObject);
                    CurrentCanvas.DataModel.AddObjectToSelectedList(drawObject);
                    CurrentCanvas.DoInvalidate();
                }
            }
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 && ienumerable_0.Count() != 0)
            {
                MousePoint = unitPoint_1;
                SelectedObjectToTrim = ienumerable_0.First();
                if (!CuttingObjects.Contains(SelectedObjectToTrim))
                {
                    method_1();
                }
            }
        }

        private void method_1()
        {
            if (SelectedObjectToTrim.IsCloseShape)
            {
                return;
            }
            List<IDrawObject> list = new();
            IDrawObject drawObject = SelectedObjectToTrim.Clone();
            drawObject.Id = SelectedObjectToTrim.Id;
            list.Add(drawObject);
            idrawObject_0 = null;
            idrawObject_1 = null;
            CuttingObjects = method_2(CuttingObjects);
            bool flag = false;
            switch (SelectedObjectToTrim.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    flag = method_7(SelectedObjectToTrim as CurveTool);
                    break;
                case CommonEnums.eShape.Arc2:
                case CommonEnums.eShape.Arc3:
                    flag = method_5(SelectedObjectToTrim as Arc3Tool);
                    break;
                case CommonEnums.eShape.Line:
                    flag = method_4(SelectedObjectToTrim as LineTool);
                    break;
                case CommonEnums.eShape.Arc:
                    flag = method_6(SelectedObjectToTrim as ArcTool);
                    break;
                case CommonEnums.eShape.Ellipse:
                    flag = method_9(SelectedObjectToTrim as EllipseTool);
                    break;
                case CommonEnums.eShape.PolyLine:
                    flag = method_8(SelectedObjectToTrim as PolyLineTool);
                    break;
            }
            if (flag)
            {
                SelectedObjectToTrim.UpdateInRTreeDirect();
                List<IDrawObject> list2 = new();
                IDrawObject drawObject2 = SelectedObjectToTrim.Clone();
                drawObject2.Id = SelectedObjectToTrim.Id;
                list2.Add(drawObject2);
                UndoRedoAdd item = new(CurrentCanvas.DataModel.ActiveLayer, list2);
                UndoRedoRemove item2 = new(CurrentCanvas.DataModel.ActiveLayer, list);
                List<IUndoRedoBase> list3 = new();
                list3.Add(item);
                list3.Add(item2);
                List<IUndoRedoBase> list4 = list3;
                if (idrawObject_1 != null && idrawObject_0 != null)
                {
                    UndoRedoAdd item3 = new(CurrentCanvas.DataModel.ActiveLayer, new List<IDrawObject> { idrawObject_0 });
                    UndoRedoRemove item4 = new(CurrentCanvas.DataModel.ActiveLayer, new List<IDrawObject> { idrawObject_1 });
                    list4.Add(item3);
                    list4.Add(item4);
                }
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBunch(list4));
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CurrentCanvas.DoInvalidate();
        }

        private List<IDrawObject> method_2(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> list_0 = new();
            List<IDrawObject> list = ienumerable_0.ToList();
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        list_0.Add(drawObject);
                        continue;
                    case CommonEnums.eShape.Arc3:
                        {
                            CurveTool curve = CurveTool.GetCurve((drawObject as Arc3Tool).Arc3Param.GetCurveParameter());
                            list_0.Add(curve);
                            continue;
                        }
                    case CommonEnums.eShape.Line:
                        list_0.Add(drawObject);
                        continue;
                    case CommonEnums.eShape.Circle:
                        {
                            CircleParameter circleParameter_ = (CircleParameter)drawObject.ShapeParam;
                            list_0.Add(CircleTool.GetCircle(circleParameter_));
                            continue;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            CurveTool item = ArcHelper.ConvertArcToCurve(drawObject as ArcTool);
                            list_0.Add(item);
                            continue;
                        }
                    case CommonEnums.eShape.Ellipse:
                        list_0.Add(drawObject);
                        continue;
                    case CommonEnums.eShape.Polygon:
                        {
                            List<LineTool> list2 = PolylineHelper.DividePolyLineToLines(drawObject.GetPolyLine());
                            list2.ForEach((LineTool lineTool_0) =>
                            {
                                list_0.Add(lineTool_0);
                            });
                            continue;
                        }
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> list3;
                if (polylinePoints[0].IsConnected(polylinePoints[polylinePoints.Length - 1]))
                {
                    list3 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
                    list3.Add(polylinePoints[0]);
                }
                else
                {
                    list3 = polylinePoints.Distinct().ToList();
                }
                List<IDrawObject> lines = PolyLineTool.GetLines(list3);
                lines.ForEach((IDrawObject idrawObject_0) =>
                {
                    list_0.Add(idrawObject_0);
                });
            }
            return list_0;
        }

        private void method_3(Dictionary<LineTool, UnitPoint> dictionary_0, UnitPoint unitPoint_1)
        {
            LineTool key = dictionary_0.FirstOrDefault((KeyValuePair<LineTool, UnitPoint> keyValuePair_0) => keyValuePair_0.Value.EqualsInPrecision4(unitPoint_1)).Key;
            if (key != null && !LineHelper.IsFloatingPointInLine(key.LineParam, unitPoint_1, CurrentCanvas.MCoOrdinateSystem.GetHitWidth()))
            {
                if (CurrentCanvas.DataModel.ActiveDrawingObjects.IndexOf(key) != -1)
                {
                    idrawObject_1 = key.Clone();
                    idrawObject_0 = key;
                }
                double double_ = LineHelper.LineAngle(key.LineParam.StartPoint, unitPoint_1);
                if (double_.Round().Equals(key.LineParam.Angle.Round()))
                {
                    key.LineParam.EndPoint = unitPoint_1;
                }
                else
                {
                    key.LineParam.StartPoint = unitPoint_1;
                }
            }
        }

        private bool method_4(LineTool lineTool_1)
        {
            List<UnitPoint> list = new();
            LineParameter lineParam = lineTool_1.LineParam;
            double double_0 = CommonConstants.IntersectionTestTolerance;
            Dictionary<LineTool, UnitPoint> dictionary = new();
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int num = 0;
                UnitPoint iP = UnitPoint.Null;
                UnitPoint iP2 = UnitPoint.Null;
                switch (cuttingObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter line = cuttingObject.ShapeParam as LineParameter;
                            num = WillLineLineIntersect(line, lineParam, ref iP, ref iP2);
                            if (num > 0)
                            {
                                LineTool key = cuttingObject as LineTool;
                                if (!dictionary.ContainsKey(key))
                                {
                                    dictionary.Add(key, iP);
                                }
                            }
                            break;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleParameter circle = cuttingObject.ShapeParam as CircleParameter;
                            num = WillCircleLineIntersect(circle, lineParam, ref iP, ref iP2);
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter arc = (cuttingObject.ObjectType != CommonEnums.eShape.Arc) ? (cuttingObject.ShapeParam as CurveParameter) : (cuttingObject.ShapeParam as ArcParameter).GetCurveParameter();
                            num = WillCurveLineIntersect(arc, lineParam, double_0, ref iP, ref iP2, isLineToExtend: true);
                            break;
                        }
                    case CommonEnums.eShape.Ellipse:
                        {
                            List<UnitPoint> list_ = new();
                            num = method_11(cuttingObject as EllipseTool, lineTool_1, ref list_);
                            if (num > 0)
                            {
                                list.AddRange(list_);
                                num = 0;
                            }
                            break;
                        }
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
            list.RemoveAll((UnitPoint unitPoint_0) => LineHelper.IsFloatingPointInLine(lineParam, unitPoint_0, double_0));
            if (list.Count == 0)
            {
                return false;
            }
            if (PointHelper.Distance(lineParam.StartPoint, MousePoint) > PointHelper.Distance(MousePoint, lineParam.EndPoint))
            {
                list.RemoveAll((UnitPoint unitPoint_0) => LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, unitPoint_0).Round() != LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).Round());
                list = list.OrderBy((UnitPoint unitPoint_0) => PointHelper.Distance(lineTool_1.LineParam.EndPoint, unitPoint_0)).ToList();
                for (int num2 = 0; num2 < list.Count; num2++)
                {
                    UnitPoint unitPoint = list[num2];
                    if (!LineHelper.IsFloatingPointInLine(lineTool_1.LineParam, unitPoint, double_0))
                    {
                        lineTool_1.LineParam.EndPoint = unitPoint;
                        break;
                    }
                }
                method_3(dictionary, lineTool_1.LineParam.EndPoint);
            }
            else
            {
                list.RemoveAll((UnitPoint unitPoint_0) => LineHelper.LineAngle(lineTool_1.LineParam.EndPoint, unitPoint_0).Round() != LineHelper.LineAngle(lineTool_1.LineParam.EndPoint, lineTool_1.LineParam.StartPoint).Round());
                list = list.OrderBy((UnitPoint unitPoint_0) => PointHelper.Distance(lineTool_1.LineParam.StartPoint, unitPoint_0)).ToList();
                for (int num3 = 0; num3 < list.Count; num3++)
                {
                    UnitPoint unitPoint2 = list[num3];
                    if (!LineHelper.IsFloatingPointInLine(lineTool_1.LineParam, unitPoint2, double_0))
                    {
                        lineTool_1.LineParam.StartPoint = unitPoint2;
                        break;
                    }
                }
                method_3(dictionary, lineTool_1.LineParam.StartPoint);
            }
            return true;
        }

        private bool method_5(Arc3Tool arc3Tool_0)
        {
            CurveTool curveTool = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, arc3Tool_0.Arc3Param.GetCurveParameter()) as CurveTool;
            if (method_7(curveTool))
            {
                if (curveTool.CurveParam.Direction == arc3Tool_0.Arc3Param.Direction)
                {
                    arc3Tool_0.Arc3Param.StartAngle = curveTool.CurveParam.StartAngle;
                    arc3Tool_0.Arc3Param.EndAngle = curveTool.CurveParam.EndAngle;
                }
                else
                {
                    arc3Tool_0.Arc3Param.StartAngle = curveTool.CurveParam.EndAngle;
                    arc3Tool_0.Arc3Param.EndAngle = curveTool.CurveParam.StartAngle;
                }
                return true;
            }
            return false;
        }

        private bool method_6(ArcTool arcTool_0)
        {
            CurveTool curveTool = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, arcTool_0.ArcParam.GetCurveParameter()) as CurveTool;
            if (method_7(curveTool))
            {
                if (curveTool.CurveParam.Direction == arcTool_0.ArcParam.Direction)
                {
                    arcTool_0.ArcParam.StartAngle = curveTool.CurveParam.StartAngle;
                    arcTool_0.ArcParam.EndAngle = curveTool.CurveParam.EndAngle;
                }
                else
                {
                    arcTool_0.ArcParam.StartAngle = curveTool.CurveParam.EndAngle;
                    arcTool_0.ArcParam.EndAngle = curveTool.CurveParam.StartAngle;
                }
                return true;
            }
            return false;
        }

        private bool method_7(CurveTool curveTool_0)
        {
            List<UnitPoint> list = new();
            CurveParameter selectedCurveParam = curveTool_0.CurveParam;
            double double_0 = CommonConstants.IntersectionTestTolerance;
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                int num = 0;
                UnitPoint iP = UnitPoint.Null;
                UnitPoint iP2 = UnitPoint.Null;
                switch (cuttingObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter line = cuttingObject.ShapeParam as LineParameter;
                            num = WillCurveLineIntersect(curveTool_0.CurveParam, line, double_0, ref iP, ref iP2, isLineToExtend: false);
                            break;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleParameter circle = cuttingObject.ShapeParam as CircleParameter;
                            num = WillCircleCurveIntersect(circle, curveTool_0.CurveParam, ref iP, ref iP2);
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curve = (cuttingObject.ObjectType != CommonEnums.eShape.Arc) ? (cuttingObject.ShapeParam as CurveParameter) : (cuttingObject.ShapeParam as ArcParameter).GetCurveParameter();
                            num = WillCurveCurveIntersect(curve, curveTool_0.CurveParam, ref iP, ref iP2);
                            break;
                        }
                    case CommonEnums.eShape.Ellipse:
                        {
                            List<UnitPoint> list_ = new();
                            num = method_11(cuttingObject as EllipseTool, curveTool_0, ref list_);
                            if (num > 0)
                            {
                                list.AddRange(list_);
                                num = 0;
                            }
                            break;
                        }
                }
                if (num > 0 && (iP.IsEqual(selectedCurveParam.StartPoint) || iP.IsEqual(selectedCurveParam.EndPoint)))
                {
                    num--;
                    iP = iP2;
                }
                if (num > 0 && (iP2.IsEqual(selectedCurveParam.StartPoint) || iP2.IsEqual(selectedCurveParam.EndPoint)))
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
            list.RemoveAll((UnitPoint unitPoint_0) => ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0));
            if (list.Count == 0)
            {
                return false;
            }
            List<double> list2 = list.Select((UnitPoint unitPoint_0) => LineHelper.LineAngle(selectedCurveParam.CenterPoint, unitPoint_0)).ToList();
            list2.RemoveAll((double angle) => curveTool_0.CurveParam.IsAngleOnCurve(angle, double_0));
            if (list2.Count == 0)
            {
                return false;
            }
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, MousePoint);
            CurveParameter curveParam = curveTool_0.CurveParam;
            double num3 = curveParam.StartAngle;
            double num4 = curveParam.EndAngle;
            double num5 = num2;
            if (curveParam.Direction == CommonEnums.eArc3PDirection.kCW)
            {
                if (num3 < num4)
                {
                    num3 += 360.0;
                }
                if (num5 < num4)
                {
                    num5 += 360.0;
                }
            }
            else
            {
                if (num4 < num3)
                {
                    num4 += 360.0;
                }
                if (num5 < num3)
                {
                    num5 += 360.0;
                }
            }
            if (Math.Abs(num5 - num3) < Math.Abs(num5 - num4))
            {
                CurveTool curveTool = curveTool_0.Clone() as CurveTool;
                curveTool.CurveParam.StartAngle = list2[0];
                for (int num6 = 1; num6 < list2.Count; num6++)
                {
                    double startAngle = list2[num6];
                    CurveTool curveTool2 = curveTool.Clone() as CurveTool;
                    curveTool2.CurveParam.StartAngle = startAngle;
                    if (ArcHelper.GetCurveLenght(curveTool.CurveParam) > ArcHelper.GetCurveLenght(curveTool2.CurveParam))
                    {
                        curveTool.CurveParam.StartAngle = startAngle;
                    }
                }
                curveTool_0.CurveParam.StartAngle = curveTool.CurveParam.StartAngle;
                curveTool_0.CurveParam.UpdatePointFromRAndPoints();
            }
            else
            {
                CurveTool curveTool3 = curveTool_0.Clone() as CurveTool;
                curveTool3.CurveParam.EndAngle = list2[0];
                for (int num7 = 1; num7 < list2.Count; num7++)
                {
                    double endAngle = list2[num7];
                    CurveTool curveTool4 = curveTool3.Clone() as CurveTool;
                    curveTool4.CurveParam.EndAngle = endAngle;
                    if (ArcHelper.GetCurveLenght(curveTool3.CurveParam) > ArcHelper.GetCurveLenght(curveTool4.CurveParam))
                    {
                        curveTool3.CurveParam.EndAngle = endAngle;
                    }
                }
                curveTool_0.CurveParam.EndAngle = curveTool3.CurveParam.EndAngle;
                curveTool_0.CurveParam.UpdatePointFromRAndPoints();
            }
            return true;
        }

        private bool method_8(PolyLineTool polyLineTool_0)
        {
            List<IDrawObject> list = new();
            list.Add(polyLineTool_0);
            List<IDrawObject> objectInLineCurveForm = TrimCommand.GetObjectInLineCurveForm(list);
            LineTool lineTool = objectInLineCurveForm[0] as LineTool;
            if (method_4(lineTool))
            {
                UnitPoint unitPoint = polyLineTool_0.PolyLineParam.Points[0];
                UnitPoint unitPoint2 = lineTool.LineParam.StartPoint;
                UnitPoint endPoint = lineTool.LineParam.EndPoint;
                if (PointHelper.Distance(unitPoint, unitPoint2) < PointHelper.Distance(unitPoint, endPoint))
                {
                    unitPoint2 = endPoint;
                }
                polyLineTool_0.PolyLineParam.Points[0] = unitPoint2;
                polyLineTool_0.PolyLineParam.SetPoint(0, unitPoint2);
                return true;
            }
            lineTool = objectInLineCurveForm.Last() as LineTool;
            if (method_4(lineTool))
            {
                UnitPoint unitPoint3 = polyLineTool_0.PolyLineParam.Points.Last();
                UnitPoint startPoint = lineTool.LineParam.StartPoint;
                UnitPoint unitPoint4 = lineTool.LineParam.EndPoint;
                if (PointHelper.Distance(unitPoint3, startPoint) > PointHelper.Distance(unitPoint3, unitPoint4))
                {
                    unitPoint4 = startPoint;
                }
                polyLineTool_0.PolyLineParam.Points[polyLineTool_0.PolyLineParam.Points.Length - 1] = unitPoint4;
                polyLineTool_0.PolyLineParam.SetPoint(polyLineTool_0.PolyLineParam.PolylinePoints.Count - 1, unitPoint4);
                return true;
            }
            return false;
        }

        private bool method_9(EllipseTool ellipseTool_0)
        {
            EllipseTool ellipseTool = ellipseTool_0.Clone() as EllipseTool;
            ellipseTool.EllipseParam.StartAngleR = 0.0;
            ellipseTool.EllipseParam.EndAngleR = Math.PI * 2.0;
            List<UnitPoint> list = new();
            foreach (IDrawObject cuttingObject in CuttingObjects)
            {
                List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipseTool, cuttingObject, bool_0: true, bool_1: true);
                intersectionPoint.RemoveAll((UnitPoint unitPoint_0) => EllipseHelper.IsPointOnEllipse(ellipseTool_0.EllipseParam, unitPoint_0));
                list.AddRange(intersectionPoint);
            }
            if (list.Count == 0)
            {
                return false;
            }
            double angleOnEllipse = EllipseHelper.GetAngleOnEllipse(ellipseTool_0.EllipseParam, MousePoint);
            double double_0 = ellipseTool_0.EllipseParam.StartAngleR * (180.0 / Math.PI);
            double double_1 = ellipseTool_0.EllipseParam.EndAngleR * (180.0 / Math.PI);
            bool flag = false;
            if (Math.Abs(angleOnEllipse - double_0) > Math.Abs(angleOnEllipse - double_1))
            {
                flag = true;
            }
            List<double> list2 = list.Select((UnitPoint unitPoint_0) => EllipseHelper.GetAngleOnEllipse(ellipseTool_0.EllipseParam, unitPoint_0)).ToList();
            if (flag)
            {
                for (int num = 0; num < list2.Count; num++)
                {
                    double num2 = list2[num];
                    if (num2 < double_1)
                    {
                        num2 += 360.0;
                    }
                }
                double double_2 = list2.Min((double num7) => Math.Abs(num7 - double_1));
                double num3 = list2.First((double num7) => Math.Abs(num7 - double_1).EqualsInPrecision4(double_2));
                ellipseTool_0.EllipseParam.EndAngleR = num3 * (Math.PI / 180.0);
            }
            else
            {
                for (int num4 = 0; num4 < list2.Count; num4++)
                {
                    double num5 = list2[num4];
                    if (num5 > double_0)
                    {
                        num5 -= 360.0;
                    }
                }
                double double_3 = list2.Min((double num7) => Math.Abs(double_0 - num7));
                double num6 = list2.First((double num7) => Math.Abs(double_0 - num7).EqualsInPrecision4(double_3));
                ellipseTool_0.EllipseParam.StartAngleR = num6 * (Math.PI / 180.0);
            }
            return true;
        }

        private void method_10()
        {
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
        }

        private int WillCurveLineIntersect(CurveParameter arc, LineParameter line, double tolerance, ref UnitPoint iP1, ref UnitPoint iP2, bool isLineToExtend)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(arc.CenterPoint.XWhole, arc.CenterPoint.YWhole, arc.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return 0;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            if (isLineToExtend)
            {
                if (num == 1)
                {
                    if (!ArcHelper.IsPointOnCurve(arc, iP1, tolerance))
                    {
                        return 0;
                    }
                    return 1;
                }
                int num2 = 0;
                if (ArcHelper.IsPointOnCurve(arc, iP1, tolerance))
                {
                    num2++;
                }
                else
                {
                    iP1 = iP2;
                }
                return num2 + (ArcHelper.IsPointOnCurve(arc, iP2, tolerance) ? 1 : 0);
            }
            if (num == 1)
            {
                if (!LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0))
                {
                    return 0;
                }
                return 1;
            }
            int num3 = 0;
            if (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP1, 0.0))
            {
                num3++;
            }
            else
            {
                iP1 = iP2;
            }
            return num3 + (LineHelper.IsFloatingPointInLine(line.StartPoint, line.EndPoint, iP2, 0.0) ? 1 : 0);
        }

        private int WillCircleLineIntersect(CircleParameter circle, LineParameter line, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, line.StartPoint.XWhole, line.StartPoint.YWhole, line.EndPoint.XWhole, line.EndPoint.YWhole, ref double_, ref double_2, ref double_3, ref double_4);
            if (num == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            return 2;
        }

        private int WillCircleCurveIntersect(CircleParameter circle, CurveParameter curve, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int result = 0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius, circle.CenterPoint.XWhole, circle.CenterPoint.YWhole, circle.Radius, ref double_, ref double_2, ref double_3, ref double_4) == 0)
            {
                return result;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            return 2;
        }

        private int WillLineLineIntersect(LineParameter line1, LineParameter lineToExtend, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(line1.StartPoint, line1.EndPoint, lineToExtend.StartPoint, lineToExtend.EndPoint, bool_0: true, bool_1: true);
            if (unitPoint == UnitPoint.Empty)
            {
                return 0;
            }
            iP1 = unitPoint;
            iP2 = unitPoint;
            return 1;
        }

        private int WillCurveCurveIntersect(CurveParameter curve1, CurveParameter curveToExtend, ref UnitPoint iP1, ref UnitPoint iP2)
        {
            int num = 0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curve1.CenterPoint.XWhole, curve1.CenterPoint.YWhole, curve1.Radius, curveToExtend.CenterPoint.XWhole, curveToExtend.CenterPoint.YWhole, curveToExtend.Radius, ref double_, ref double_2, ref double_3, ref double_4) == 0)
            {
                return num;
            }
            iP1 = new UnitPoint(double_, double_2);
            iP2 = new UnitPoint(double_3, double_4);
            if (ArcHelper.IsPointOnCurve(curve1, iP1))
            {
                num++;
            }
            if (ArcHelper.IsPointOnCurve(curve1, iP2))
            {
                num++;
            }
            return num;
        }

        private int method_11(EllipseTool ellipseTool_0, IDrawObject idrawObject_3, ref List<UnitPoint> list_1)
        {
            list_1 = EllipseHelper.GetIntersectionPoint(ellipseTool_0, idrawObject_3, bool_0: true, bool_1: false);
            return list_1.Count;
        }
    }
}
