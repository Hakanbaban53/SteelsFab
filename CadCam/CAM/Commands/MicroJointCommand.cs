using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class MicroJointCommand : BaseCommand
    {
        private class MicroJointShapes
        {
            [field: CompilerGenerated]
            public required List<IDrawObject> List_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public required List<IDrawObject> List_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public required List<IDrawObject>? List_2
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public required CloseShapeTool CloseShapeTool_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public required CAMShapeTool CAMShapeTool_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private readonly double double_0 = 0.01;

        public MicroJointCommand()
        {
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CaptureSnapPoint)
            {
                CurrentCanvas.DoInvalidate();
            }
            ShowCommandStatus();
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CurrentCanvas is CamCanvas canvas && CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseUp)
            {
                Method0(canvas, mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("SELECT_ANY_POINT_ON_THE_CUTTING_PATH");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private void Method0(CamCanvas wPFCamCanvas, UnitPoint unitPoint_1)
        {
            double hitWidth = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint_1, bool_0: false);
            if (@class?.IDrawObject_0 is not CloseShapeTool closeShapeTool)
            {
                return;
            }
            LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(closeShapeTool);
            if (leadPoint == null && closeShapeTool.IsOuterShape)
            {
                leadPoint = wPFCamCanvas.ToolPath.FindSlicingLeadPoint(@class.CAMShapeTool_0);
            }
            if (leadPoint != null)
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("DELETE_LEAD_TO_PERFORM_THIS_OPERATION"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information);
                return;
            }
            ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, unitPoint_1, wPFCamCanvas, null, hitWidth, bool_0: false);
            if (class2 == null || class2.Int32_0 < 0)
            {
                return;
            }
            CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
            if (closeShapeTool_ == null)
            {
                return;
            }
            IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects[class2.Int32_0];
            if (drawObject.ShapeParam.HasBevel())
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("MICROJOINT_CAN_NOT_PERFORM_ON_BEVEL"), CommonFunction.GetUIMessage("OPERATION_FAILED"), MessageBoxIcon.Information);
                return;
            }
            List<CAMShapeTool> list_ = [];
            if (closeShapeTool.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore))
            {
                if (!Method3(wPFCamCanvas, @class.CAMShapeTool_0, unitPoint_1, wPFCamCanvas.ConfigurationSettings.MicroJointLength, out list_))
                {
                    return;
                }
                @class.CAMShapeTool_0.ShapeParam.SetDirty(isDirty: true);
                if (!list_.IsNullOrEmpty())
                {
                    foreach (CAMShapeTool item in list_)
                    {
                        item.CAMShapeParam.SetDirty(isDirty: true);
                    }
                }
                CurrentCanvas.DoInvalidate();
            }
            else
            {
                double microJointLength = wPFCamCanvas.ConfigurationSettings.MicroJointLength;
                if (Method2(wPFCamCanvas, @class.CAMShapeTool_0, closeShapeTool, unitPoint_1, microJointLength))
                {
                    closeShapeTool.InvalidateContourRegion();
                    @class.CAMShapeTool_0.ShapeParam.SetDirty(isDirty: true);
                    CurrentCanvas.DoInvalidate();
                }
            }
        }

        private bool Method2(ICanvas icanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_1, double double_1)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (drawingObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore))
            {
                return false;
            }
            if (Method4(icanvas_0, camshapeTool_0, closeShapeTool_0, drawingObjects, unitPoint_1, double_1))
            {
                closeShapeTool_0.LineCurvesLight.Clear();
                closeShapeTool_0.LineCurves.Clear();
                return true;
            }
            return false;
        }

        private bool Method3(CamCanvas icanvas_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_1, double double_1, out List<CAMShapeTool> list_0)
        {
            List<CAMShapeTool> source = [.. from CAMShapeTool cAMShapeTool in icanvas_0.DataModel.DrawingObjects.Where(idrawObject_0 => idrawObject_0 is CAMShapeTool)
                                         where cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId
                                         select cAMShapeTool];
            list_0 = [.. source.Where(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0.PointInObject(icanvas_0, unitPoint_1)))];
            bool flag = false;
            List<MicroJointShapes> list = [];
            foreach (CAMShapeTool item in list_0)
            {
                CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                List<IDrawObject> drawingObjects = closedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                List<IDrawObject> list_1 = drawingObjects.CloneWithSameId();
                List<IDrawObject>? list2 = Method6(icanvas_0, drawingObjects, unitPoint_1, double_1);
                list.Add(new MicroJointShapes
                {
                    List_0 = drawingObjects,
                    List_1 = list_1,
                    List_2 = list2,
                    CloseShapeTool_0 = closedShapeOuterLayer,
                    CAMShapeTool_0 = item
                });
                if (list2 == null)
                {
                    flag = true;
                    break;
                }
            }
            if (flag)
            {
                foreach (MicroJointShapes item2 in list)
                {
                    item2.List_0.Clear();
                    item2.List_0.AddRange(item2.List_1);
                }
                return false;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (MicroJointShapes item3 in list)
            {
                UndoRedoMicroJoint iundoRedoBase_ = new(item3.CAMShapeTool_0.UniqueID, item3.CloseShapeTool_0.Id, item3.List_2 ?? throw new UnreachableException("List_2 has no value."), item3.List_1);
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                item3.CloseShapeTool_0.LineCurvesLight.Clear();
                item3.CloseShapeTool_0.LineCurves.Clear();
                item3.CloseShapeTool_0.InvalidateContourRegion();
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            return true;
        }

        private bool Method4(ICanvas icanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0, UnitPoint unitPoint_1, double double_1)
        {
            List<IDrawObject> list = list_0.CloneWithSameId();
            List<IDrawObject>? list2 = Method6(icanvas_0, list_0, unitPoint_1, double_1);
            if (list2 == null)
            {
                list_0.Clear();
                list_0.AddRange(list);
                return false;
            }
            UndoRedoMicroJoint iundoRedoBase_ = new(camshapeTool_0.UniqueID, closeShapeTool_0.Id, list2, list);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
            return true;
        }

        private bool Method5(IDrawObject idrawObject_0)
        {
            bool result;
            if (!(result = MicroJointHelper.IsValidObjectToGenerateMicroJoint(idrawObject_0)))
            {
                CurrentCanvas.SetStatusBarMessage(string.Empty);
                CurrentCanvas.SetStatusBarMessage(CommonFunction.GetUIMessage("MICRO_JOINT_NOT_VALID_AT_THIS_POINT"));
            }
            else
            {
                CurrentCanvas.SetStatusBarMessage(string.Empty);
                CurrentCanvas.SetStatusBarMessage(CurrentCanvas.GetStatusBarMessage("SELECT_ANY_POINT_ON_THE_CUTTING_PATH"));
            }
            return result;
        }

        private List<IDrawObject>? Method6(ICanvas icanvas_0, List<IDrawObject> list_0, UnitPoint unitPoint_1, double double_1)
        {
            double num = double_1 / 2.0;
            int num2 = -1;
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject is EllipseTool)
                {
                    List<IDrawObject> lines = PolyLineTool.GetLines(drawObject.GetPolylinePoints(isAllPoints: true));
                    if (list_0.Count == i + 1)
                    {
                        list_0.RemoveAt(i);
                        list_0.AddRange(lines);
                    }
                    else
                    {
                        list_0.RemoveAt(i);
                        list_0.InsertRange(i, lines);
                    }
                    i += lines.Count;
                }
            }
            for (int j = 0; j < list_0.Count; j++)
            {
                IDrawObject drawObject2 = list_0[j];
                if (Method5(drawObject2) && drawObject2.PointInObject(icanvas_0, unitPoint_1))
                {
                    num2 = j;
                    break;
                }
            }
            int num3;
            switch (num2)
            {
                case -1:
                    return null;
                default:
                    num3 = num2 - 1;
                    break;
                case 0:
                    num3 = list_0.Count - 1;
                    break;
            }
            int num4 = num3;
            IDrawObject idrawObject_ = list_0[num2];
            unitPoint_1 = Method10(idrawObject_, unitPoint_1);
            List<IDrawObject> list_1 = Method9(idrawObject_, ref unitPoint_1);
            if (list_1.IsNullOrEmpty())
            {
                return null;
            }
            Method_12(list_0[num4], ref list_1);
            list_0.RemoveAt(num2);
            list_0.InsertRange(num2, list_1);
            double num5 = num;
            int num6 = num2 + 1;
            if (list_1.Count == 1)
            {
                UnitPoint[] polylinePoints = list_0[num4].GetPolylinePoints(isAllPoints: false);
                if (Method14(polylinePoints.First(), unitPoint_1) || Method14(polylinePoints.Last(), unitPoint_1))
                {
                    num6 = num2;
                    num2 = num4;
                    num4 = (num2 == 0) ? (list_0.Count - 1) : (num2 - 1);
                }
            }
            double num7 = num5;
            int num8 = 0;
            List<IDrawObject> list = [];
            for (int k = num6; k < list_0.Count; k++)
            {
                num8 = k;
                IDrawObject drawObject3 = list_0[k];
                if (Method5(drawObject3))
                {
                    double num9 = Method11(drawObject3);
                    num5 -= num9;
                    if (num5 <= 0.0)
                    {
                        break;
                    }
                    num7 -= num9;
                    num6 = k;
                    list.Add(drawObject3);
                    continue;
                }
                return null;
            }
            if (num5 > 0.0)
            {
                num6 = 0;
                for (int l = 0; l < list_0.Count; l++)
                {
                    num8 = l;
                    IDrawObject drawObject4 = list_0[l];
                    if (Method5(drawObject4))
                    {
                        double num10 = Method11(drawObject4);
                        num5 -= num10;
                        if (num5 <= 0.0)
                        {
                            break;
                        }
                        num7 -= num10;
                        num6 = l;
                        list.Add(drawObject4);
                        continue;
                    }
                    return null;
                }
            }
            IDrawObject drawObject5 = list_0[num8];
            UnitPoint unitPoint = unitPoint_1;
            if (num8 != num2 + 1)
            {
                UnitPoint empty = UnitPoint.Empty;
                empty = (num8 != 0) ? Method13(list_0[num8], list_0[num8 - 1]) : Method13(list_0[num8], list_0.Last());
                if (!empty.IsEmpty && !empty.IsNaN && !empty.IsNull)
                {
                    unitPoint = empty;
                }
            }
            UnitPoint unitPoint_2 = Method8(list_0[num8], num7, unitPoint);
            List<IDrawObject> list_2 = Method9(list_0[num8], ref unitPoint_2);
            num4 = (num8 == 0) ? (list_0.Count - 1) : (num8 - 1);
            Method_12(list_0[num4], ref list_2);
            if (list_2.Count > 1)
            {
                UnitPoint[] polylinePoints2 = list_2[0].GetPolylinePoints(isAllPoints: false);
                if (!Method14(polylinePoints2.First(), unitPoint) && !Method14(polylinePoints2.Last(), unitPoint))
                {
                    list_2[1].OperationMode = Method7(list_2[1].OperationMode);
                }
                else
                {
                    list_2[0].OperationMode = Method7(list_2[0].OperationMode);
                }
            }
            list_0.RemoveAt(num8);
            list_0.InsertRange(num8, list_2);
            if (num8 < num2)
            {
                num2++;
            }
            num5 = num;
            num6 = num2;
            double num11 = num5;
            int num12 = 0;
            int num13 = num2;
            while (num13 > -1)
            {
                num12 = num13;
                IDrawObject drawObject6 = list_0[num13];
                if (Method5(drawObject6))
                {
                    double num14 = Method11(drawObject6);
                    num5 -= num14;
                    if (num5 <= 0.0)
                    {
                        break;
                    }
                    num11 -= num14;
                    num6 = num13;
                    list.Add(drawObject6);
                    num13--;
                    continue;
                }
                return null;
            }
            if (num5 > 0.0)
            {
                num6 = list_0.Count - 1;
                int num15 = num6;
                while (num15 > -1)
                {
                    num12 = num15;
                    IDrawObject drawObject7 = list_0[num15];
                    if (Method5(drawObject7))
                    {
                        double num16 = Method11(drawObject7);
                        num5 -= num16;
                        if (num5 <= 0.0)
                        {
                            break;
                        }
                        num11 -= num16;
                        num6 = num15;
                        list.Add(drawObject7);
                        num15--;
                        continue;
                    }
                    return null;
                }
            }
            drawObject5 = list_0[num12];
            unitPoint = Method10(drawObject5, unitPoint_1);
            if (num12 != num2)
            {
                UnitPoint empty2 = UnitPoint.Empty;
                empty2 = (num12 != list_0.Count - 1) ? Method13(list_0[num12], list_0[num12 + 1]) : Method13(list_0[num12], list_0[0]);
                if (!empty2.IsEmpty && !empty2.IsNaN && !empty2.IsNull)
                {
                    unitPoint = empty2;
                }
            }
            unitPoint_2 = Method8(list_0[num12], num11, unitPoint);
            list_2 = Method9(list_0[num12], ref unitPoint_2);
            num4 = (num12 == 0) ? (list_0.Count - 1) : (num12 - 1);
            Method_12(list_0[num4], ref list_2);
            if (list_2.Count > 1)
            {
                UnitPoint[] polylinePoints3 = list_2[0].GetPolylinePoints(isAllPoints: false);
                if (!Method14(polylinePoints3.First(), unitPoint) && !Method14(polylinePoints3.Last(), unitPoint))
                {
                    list_2[1].OperationMode = Method7(list_2[1].OperationMode);
                }
                else
                {
                    list_2[0].OperationMode = Method7(list_2[0].OperationMode);
                }
            }
            list_0.RemoveAt(num12);
            list_0.InsertRange(num12, list_2);
            list.ForEach(drawObject8 =>
            {
                drawObject8.OperationMode = Method7(drawObject8.OperationMode);
            });
            return list_0;
        }

        private static OperationInfo Method7(OperationInfo operationInfo_0)
        {
            OperationInfo operationInfo = operationInfo_0.Clone();
            operationInfo.Mode = CommonEnums.EOperationMode.MicroJoint;
            return operationInfo;
        }

        private UnitPoint Method8(IDrawObject idrawObject_0, double double_1, UnitPoint unitPoint_1)
        {
            UnitPoint result = UnitPoint.Empty;
            double currentHitWidth = CurrentCanvas.CoOrdinateSys.CurrentHitWidth;
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParameter = (CurveParameter)idrawObject_0.ShapeParam;
                        if (Method15(curveParameter.StartPoint, unitPoint_1, currentHitWidth))
                        {
                            double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveParameter.Radius, double_1);
                            double angle = curveParameter.StartAngle + arcSweepAngle;
                            if (!curveParameter.IsAngleOnCurve(angle, 0.1))
                            {
                                angle = curveParameter.StartAngle - arcSweepAngle;
                            }
                            double num = ConversionHelper.DegressToRadians(angle);
                            result = HitUtil.LineEndpointFloating(curveParameter.CenterPoint, num, curveParameter.Radius, bool0: false);
                        }
                        else
                        {
                            double arcSweepAngle2 = ArcHelper.GetArcSweepAngle(curveParameter.Radius, double_1);
                            double angle2 = curveParameter.EndAngle - arcSweepAngle2;
                            if (!curveParameter.IsAngleOnCurve(angle2, 0.1))
                            {
                                angle2 = curveParameter.EndAngle + arcSweepAngle2;
                            }
                            double num = ConversionHelper.DegressToRadians(angle2);
                            result = HitUtil.LineEndpointFloating(curveParameter.CenterPoint, num, curveParameter.Radius, bool0: false);
                        }
                        break;
                    }
                case CommonEnums.EShape.Line:
                    {
                        LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
                        if (Method15(lineParameter.StartPoint, unitPoint_1, currentHitWidth))
                        {
                            double num = LineHelper.LineAngleR(lineParameter.StartPoint, lineParameter.EndPoint, 0.0);
                            result = HitUtil.LineEndpointFloating(lineParameter.StartPoint, num, double_1, bool0: false);
                        }
                        else
                        {
                            double num = LineHelper.LineAngleR(lineParameter.EndPoint, lineParameter.StartPoint, 0.0);
                            result = HitUtil.LineEndpointFloating(lineParameter.EndPoint, num, double_1, bool0: false);
                        }
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        ArcParameter arcParameter = (ArcParameter)idrawObject_0.ShapeParam;
                        if (Method15(arcParameter.StartPoint, unitPoint_1, currentHitWidth))
                        {
                            double arcSweepAngle3 = ArcHelper.GetArcSweepAngle(arcParameter.Radius, double_1);
                            double num = ConversionHelper.DegressToRadians(arcSweepAngle3 + arcParameter.StartAngle);
                            result = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, num, arcParameter.Radius, bool0: false);
                        }
                        else
                        {
                            double arcSweepAngle4 = ArcHelper.GetArcSweepAngle(arcParameter.Radius, double_1);
                            double num = ConversionHelper.DegressToRadians(arcParameter.EndAngle - arcSweepAngle4);
                            result = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, num, arcParameter.Radius, bool0: false);
                        }
                        break;
                    }
                case CommonEnums.EShape.PolyLine:
                    {
                        PolyLineParameter polyLineParameter = (PolyLineParameter)idrawObject_0.ShapeParam;
                        List<UnitPoint> polylinePoints = polyLineParameter.PolylinePoints;
                        for (int i = 0; i < polylinePoints.Count - 1; i++)
                        {
                            UnitPoint unitPoint_2 = polylinePoints[i];
                            UnitPoint unitPoint_3 = polylinePoints[i + 1];
                            double num;
                            if (!Method15(unitPoint_2, unitPoint_1, currentHitWidth))
                            {
                                if (Method15(unitPoint_3, unitPoint_1, currentHitWidth))
                                {
                                    num = LineHelper.LineAngleR(unitPoint_3, unitPoint_2, 0.0);
                                    result = HitUtil.LineEndpointFloating(unitPoint_3, num, double_1, bool0: false);
                                    break;
                                }
                                continue;
                            }
                            num = LineHelper.LineAngleR(unitPoint_2, unitPoint_3, 0.0);
                            result = HitUtil.LineEndpointFloating(unitPoint_2, num, double_1, bool0: false);
                            break;
                        }
                        break;
                    }
                case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                    CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                    CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            return result;
        }

        private List<IDrawObject> Method9(IDrawObject idrawObject_0, ref UnitPoint unitPoint_1)
        {
            List<IDrawObject> list = [];
            IDrawObject? drawObject = null;
            IDrawObject? drawObject2 = null;
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParameter = (CurveParameter)idrawObject_0.ShapeParam;
                        double angle = LineHelper.LineAngle(curveParameter.CenterPoint, unitPoint_1);
                        unitPoint_1 = HitUtil.LineEndpointFloating(curveParameter.CenterPoint, ConversionHelper.DegressToRadians(angle), curveParameter.Radius, bool0: false);
                        if (!Method14(unitPoint_1, curveParameter.StartPoint) && !Method14(unitPoint_1, curveParameter.EndPoint))
                        {
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartPoint, unitPoint_1, curveParameter.Direction)
                            {
                                IsGenerated = curveParameter.IsGenerated
                            });
                            drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(curveParameter.CenterPoint, curveParameter.Radius, unitPoint_1, curveParameter.EndPoint, curveParameter.Direction)
                            {
                                IsGenerated = curveParameter.IsGenerated
                            });
                        }
                        else
                        {
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter);
                        }
                        break;
                    }
                case CommonEnums.EShape.Line:
                    {
                        LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
                        UnitPoint startPoint = lineParameter.StartPoint;
                        UnitPoint endPoint = lineParameter.EndPoint;
                        unitPoint_1 = LineHelper.NearestPointOnLineShortExtended(startPoint.XWhole, startPoint.YWhole, endPoint.XWhole, endPoint.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole, bool0: false);
                        if (!Method14(unitPoint_1, lineParameter.StartPoint) && !Method14(unitPoint_1, lineParameter.EndPoint))
                        {
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineParameter.StartPoint, unitPoint_1));
                            drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint_1, lineParameter.EndPoint));
                        }
                        else
                        {
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                        }
                        break;
                    }
                case CommonEnums.EShape.Circle:
                    {
                        CircleParameter circleParameter = (CircleParameter)idrawObject_0.ShapeParam;
                        double num3 = LineHelper.LineAngle(circleParameter.CenterPoint, unitPoint_1);
                        double num4 = num3 + 180.0;
                        drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(circleParameter.CenterPoint, circleParameter.Radius, num3, num4));
                        drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(circleParameter.CenterPoint, circleParameter.Radius, num4, num3));
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        ArcParameter arcParameter = (ArcParameter)idrawObject_0.ShapeParam;
                        double angle = LineHelper.LineAngle(arcParameter.CenterPoint, unitPoint_1);
                        unitPoint_1 = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, ConversionHelper.DegressToRadians(angle), arcParameter.Radius, bool0: false);
                        if (!Method14(unitPoint_1, arcParameter.StartPoint) && !Method14(unitPoint_1, arcParameter.EndPoint))
                        {
                            if (ArcHelper.IsAngleOnArc(arcParameter, angle, 0.0))
                            {
                                drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, unitPoint_1, arcParameter.Direction, arcParameter.IsGenerated));
                                drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, unitPoint_1, arcParameter.EndPoint, arcParameter.Direction, arcParameter.IsGenerated));
                            }
                        }
                        else
                        {
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter);
                        }
                        break;
                    }
                case CommonEnums.EShape.PolyLine:
                    {
                        PolyLineParameter polyLineParameter = (PolyLineParameter)idrawObject_0.ShapeParam;
                        List<UnitPoint> polylinePoints = polyLineParameter.PolylinePoints;
                        double num = CurrentCanvas.CoOrdinateSys.GetHitWidth();
                        if (num > 3.0)
                        {
                            num = 3.0;
                        }
                        int num2 = -1;
                        for (int i = 0; i < polylinePoints.Count - 1; i++)
                        {
                            if (LineHelper.IsPointInLine(polylinePoints[i], polylinePoints[i + 1], unitPoint_1, num))
                            {
                                num2 = i + 1;
                                break;
                            }
                        }
                        if (num2 != -1)
                        {
                            if (!Method14(unitPoint_1, polylinePoints.First()) && !Method14(unitPoint_1, polylinePoints.Last()))
                            {
                                List<UnitPoint> list2 = [.. polylinePoints.Take(num2)];
                                list2.Add(unitPoint_1);
                                drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(list2));
                                List<UnitPoint> list3 = [.. polylinePoints.Skip(num2)];
                                list3.Insert(0, unitPoint_1);
                                drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(list3));
                            }
                            else
                            {
                                drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, polyLineParameter);
                            }
                        }
                        break;
                    }
                case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.Polygon or
                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            if (drawObject != null)
            {
                drawObject.OperationMode = new OperationInfo(idrawObject_0.OperationMode.Mode);
                if (idrawObject_0.ShapeParam.Bevel != null)
                {
                    drawObject.ShapeParam.Bevel = idrawObject_0.ShapeParam.Bevel.Clone();
                }
                drawObject.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                list.Add(drawObject);
            }
            if (drawObject2 != null)
            {
                drawObject2.OperationMode = new OperationInfo(idrawObject_0.OperationMode.Mode);
                if (idrawObject_0.ShapeParam.Bevel != null)
                {
                    drawObject2.ShapeParam.Bevel = idrawObject_0.ShapeParam.Bevel.Clone();
                }
                drawObject2.ShapeParam.CutEdgeNotCutEdgeInfo = idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.Clone();
                list.Add(drawObject2);
            }
            return list;
        }

        private UnitPoint Method10(IDrawObject idrawObject_0, UnitPoint unitPoint_1)
        {
            double num;
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParameter = (CurveParameter)idrawObject_0.ShapeParam;
                        num = LineHelper.LineAngle(curveParameter.CenterPoint, unitPoint_1);
                        unitPoint_1 = HitUtil.LineEndpointFloating(curveParameter.CenterPoint, ConversionHelper.DegressToRadians(num), curveParameter.Radius, bool0: false);
                        if (!ArcHelper.IsPointOnCurve(curveParameter, unitPoint_1, 0.0))
                        {
                            double double_ = Math.Abs(LineHelper.LineAngle(curveParameter.CenterPoint, curveParameter.StartPoint) - num);
                            double double_2 = Math.Abs(LineHelper.LineAngle(curveParameter.CenterPoint, curveParameter.EndPoint) - num);
                            unitPoint_1 = (!double_.LessThanInP4(double_2)) ? curveParameter.EndPoint : curveParameter.StartPoint;
                        }
                        break;
                    }
                case CommonEnums.EShape.Line:
                    {
                        LineParameter lineParameter = (LineParameter)idrawObject_0.ShapeParam;
                        unitPoint_1 = LineHelper.NearestPointOnLine(lineParameter.StartPoint, lineParameter.EndPoint, unitPoint_1);
                        if (!LineHelper.IsFloatingPointInLine(lineParameter, unitPoint_1, 0.0001))
                        {
                            unitPoint_1 = (!PointHelper.Distance(lineParameter.StartPoint, unitPoint_1).LessThanInP4(PointHelper.Distance(lineParameter.EndPoint, unitPoint_1))) ? lineParameter.EndPoint : lineParameter.StartPoint;
                        }
                        break;
                    }
                case CommonEnums.EShape.Circle:
                    {
                        CircleParameter circleParameter = (CircleParameter)idrawObject_0.ShapeParam;
                        num = LineHelper.LineAngle(circleParameter.CenterPoint, unitPoint_1);
                        unitPoint_1 = HitUtil.LineEndpointFloating(circleParameter.CenterPoint, ConversionHelper.DegressToRadians(num), circleParameter.Radius, bool0: false);
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        ArcParameter arcParameter = (ArcParameter)idrawObject_0.ShapeParam;
                        num = LineHelper.LineAngle(arcParameter.CenterPoint, unitPoint_1);
                        unitPoint_1 = HitUtil.LineEndpointFloating(arcParameter.CenterPoint, ConversionHelper.DegressToRadians(num), arcParameter.Radius, bool0: false);
                        if (!ArcHelper.IsPointOnArc(arcParameter, unitPoint_1, 0.0))
                        {
                            double double_3 = Math.Abs(LineHelper.LineAngle(arcParameter.CenterPoint, arcParameter.StartPoint) - num);
                            double double_4 = Math.Abs(LineHelper.LineAngle(arcParameter.CenterPoint, arcParameter.EndPoint) - num);
                            unitPoint_1 = (!double_3.LessThanInP4(double_4)) ? arcParameter.EndPoint : arcParameter.StartPoint;
                        }
                        break;
                    }
                case CommonEnums.EShape.PolyLine:
                    {
                        PolyLineParameter polyLineParameter = (PolyLineParameter)idrawObject_0.ShapeParam;
                        List<UnitPoint> polylinePoints = polyLineParameter.PolylinePoints;
                        for (int i = 0; i < polylinePoints.Count - 1; i++)
                        {
                            UnitPoint unitPoint = polylinePoints[i];
                            UnitPoint unitPoint2 = polylinePoints[i + 1];
                            double currentHitWidth = CurrentCanvas.CoOrdinateSys.CurrentHitWidth;
                            if (LineHelper.IsPointInLine(unitPoint, unitPoint2, unitPoint_1, currentHitWidth))
                            {
                                unitPoint_1 = LineHelper.NearestPointOnLine(unitPoint, unitPoint2, unitPoint_1);
                                if (!LineHelper.IsFloatingPointInLine(unitPoint, unitPoint2, unitPoint_1, 0.0))
                                {
                                    unitPoint_1 = (!PointHelper.Distance(unitPoint, unitPoint_1).LessThanInP4(PointHelper.Distance(unitPoint2, unitPoint_1))) ? unitPoint2 : unitPoint;
                                }
                                break;
                            }
                        }
                        break;
                    }
                case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.Polygon or
                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            return unitPoint_1;
        }

        private static double Method11(IDrawObject idrawObject_0)
        {
            switch (idrawObject_0)
            {
                case { ObjectType: CommonEnums.EShape.Curve }:
                    return ArcHelper.GetCurveLenght(idrawObject_0.ShapeParam as CurveParameter);
                case { ObjectType: CommonEnums.EShape.Line }:
                    return ((LineParameter)idrawObject_0.ShapeParam).Length;
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter? circleParameter = idrawObject_0.ShapeParam as CircleParameter;
                        return Math.PI * 2.0 * (circleParameter ?? throw new UnreachableException("circleParameter has no value.")).Radius;
                    }
                case { ObjectType: CommonEnums.EShape.Arc }:
                    return ArcHelper.GetArcLenght(idrawObject_0.ShapeParam as ArcParameter ?? throw new UnreachableException("ShapeParam has no value."));
                default:
                    return 0.0;
                case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.EShape.PolyLine:
                    {
                        List<LineTool> source = PolylineHelper.DividePolyLineToLines(polyLine);
                        return source.Sum(lineTool_1 => lineTool_1.LineParam.Length);
                    }
            }
        }

        private static void Method_12(IDrawObject idrawObject_0, ref List<IDrawObject> list_0)
        {
            if (!idrawObject_0.IsCloseShape && list_0.Count >= 2)
            {
                UnitPoint[] unitPoint_0 = idrawObject_0.GetPolylinePoints(isAllPoints: false);
                UnitPoint[] polylinePoints = list_0[1].GetPolylinePoints(isAllPoints: false);
                if (polylinePoints.Any(unitPoint_1 => Method15(unitPoint_1, unitPoint_0.First(), 0.009) || Method15(unitPoint_1, unitPoint_0.Last(), 0.009)))
                {
                    list_0.Reverse();
                }
            }
        }

        private static UnitPoint Method13(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
            UnitPoint[] polylinePoints2 = idrawObject_1.GetPolylinePoints(isAllPoints: false);
            UnitPoint result = polylinePoints.First();
            UnitPoint result2 = polylinePoints.Last();
            UnitPoint unitPoint_ = polylinePoints2.First();
            UnitPoint unitPoint_2 = polylinePoints2.Last();
            double num = PointHelper.Distance(result, unitPoint_);
            double num2 = PointHelper.Distance(result, unitPoint_2);
            if (num > num2)
            {
                num = num2;
            }
            double num3 = PointHelper.Distance(result2, unitPoint_);
            num2 = PointHelper.Distance(result2, unitPoint_2);
            if (num3 > num2)
            {
                num3 = num2;
            }
            return !(num < num3) ? result2 : result;
        }

        private bool Method14(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            return Method15(unitPoint_1, unitPoint_2, double_0);
        }

        private static bool Method15(UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_1)
        {
            return unitPoint_1.IsConnected(unitPoint_2, double_1);
        }

    }
}
