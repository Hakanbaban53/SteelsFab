using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class TemporaryTrackSnapPointHelper
    {
        internal static void smethod_0(CommonCanvas wpfcommonCanvas_0)
        {
            if (wpfcommonCanvas_0 is CadCanvas && wpfcommonCanvas_0 is CadCanvas wPFCadCanvas)
            {
                if (wPFCadCanvas.CurrentCommand is DrawCommand)
                {
                    ToggleTemporaryTracking(wPFCadCanvas);
                }
            }
        }

        public static void ToggleTemporaryTracking(CadCanvas canvas)
        {
            if (canvas == null)
            {
                return;
            }

            SnapPointSettings settings = canvas.ConfigurationSettings.SnapPointSettings;
            settings.TemporaryTrackSnapPointEnable = !settings.TemporaryTrackSnapPointEnable;
            Configuration.Save(canvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            canvas.SetSnapPointStatus();
            if (!settings.TemporaryTrackSnapPointEnable)
            {
                ClearAllTrackingPointsAndObjects(canvas);
            }
        }

        internal static void smethod_1(CommonCanvas wpfcommonCanvas_0, ISnapPoint isnapPoint_0, UnitPoint unitPoint_0)
        {
            if (wpfcommonCanvas_0 is CadCanvas && isnapPoint_0 != null && !(isnapPoint_0.SnapPoint == UnitPoint.Empty) && !(unitPoint_0 == UnitPoint.Empty) && isnapPoint_0.SnapPoint.EqualsInPrecision4(unitPoint_0))
            {
                smethod_10(wpfcommonCanvas_0 as CadCanvas, isnapPoint_0);
                wpfcommonCanvas_0.DoInvalidate();
            }
        }

        internal static void smethod_2(CommonCanvas wpfcommonCanvas_0, ISnapPoint isnapPoint_0)
        {
            if (wpfcommonCanvas_0 is CadCanvas && isnapPoint_0 != null && !(isnapPoint_0.SnapPoint == UnitPoint.Empty) && isnapPoint_0.Type != CommonEnums.SnapPointType.GridSnapPoint && isnapPoint_0.Type != CommonEnums.SnapPointType.OriginSnapPoint)
            {
                smethod_10(wpfcommonCanvas_0 as CadCanvas, isnapPoint_0);
            }
        }

        public static void ClearAllTrackingPointsAndObjects(CommonCanvas wpfcommonCanvas_0)
        {
            if (wpfcommonCanvas_0 is CadCanvas)
            {
                CadCanvas wpfcadCanvas_ = wpfcommonCanvas_0 as CadCanvas;
                ClearAllTrackingPointsAndObjects(wpfcadCanvas_);
            }
        }

        public static void ClearAllTrackingPointsAndObjects(CadCanvas wpfcadCanvas_0)
        {
            if (wpfcadCanvas_0 == null)
            {
                return;
            }
            if (wpfcadCanvas_0.TemporaryTrackPointData != null)
            {
                wpfcadCanvas_0.TemporaryTrackPointData.Clear();
            }
            if (wpfcadCanvas_0.DataModel.SnapPointLayer != null)
            {
                wpfcadCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wpfcadCanvas_0.DataModel.SnapPointLayer.DeleteAll();
                });
            }
        }

        public static void ClearTemporaryTrackingPointsAndObjects(CadCanvas wpfcadCanvas_0)
        {
            if (wpfcadCanvas_0 == null)
            {
                return;
            }
            if (wpfcadCanvas_0.TemporaryTrackPointData != null)
            {
                for (int i = 0; i < wpfcadCanvas_0.TemporaryTrackPointData.Count; i++)
                {
                    TemporaryTrackPointData temporaryTrackPointData = wpfcadCanvas_0.TemporaryTrackPointData[i];
                    if (temporaryTrackPointData != null && temporaryTrackPointData.TemporaryTrackPoints != null && temporaryTrackPointData.TemporaryTrackPoints.Count != 0)
                    {
                        for (int j = 0; j < temporaryTrackPointData.TemporaryTrackPoints.Count; j++)
                        {
                            if (temporaryTrackPointData.TemporaryTrackPoints[j].Type == CommonEnums.SnapPointType.TemporaryTrackSnapPoint)
                            {
                                temporaryTrackPointData.TemporaryTrackPoints.RemoveAt(j);
                                if (temporaryTrackPointData.TemporaryTrackPoints.Count == 0)
                                {
                                    break;
                                }
                                j--;
                            }
                        }
                        if (temporaryTrackPointData.TemporaryTrackPoints == null || temporaryTrackPointData.TemporaryTrackPoints.Count == 0)
                        {
                            wpfcadCanvas_0.TemporaryTrackPointData.RemoveAt(i);
                            i--;
                        }
                    }
                    else
                    {
                        wpfcadCanvas_0.TemporaryTrackPointData.RemoveAt(i);
                        i--;
                    }
                }
            }
            if (wpfcadCanvas_0.DataModel.SnapPointLayer == null)
            {
                return;
            }
            wpfcadCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                foreach (IDrawObject item in wpfcadCanvas_0.DataModel.SnapPointLayer.Objects.ToList())
                {
                    if ((!(item is TrackLineTool) || (item as TrackLineTool).TrackingType == CommonEnums.TrackingTypes.TemporaryTracking) && (!(item is TrackArcTool) || (item as TrackArcTool).TrackingType == CommonEnums.TrackingTypes.TemporaryTracking))
                    {
                        wpfcadCanvas_0.DataModel.SnapPointLayer.DeleteObject(item);
                    }
                }
            });
        }

        internal static TemporaryTrackPointData smethod_3(CadCanvas wpfcadCanvas_0, IDrawObject idrawObject_0)
        {
            if (wpfcadCanvas_0 != null && wpfcadCanvas_0.TemporaryTrackPointData != null && idrawObject_0 != null)
            {
                int num = 0;
                TemporaryTrackPointData temporaryTrackPointData;
                while (true)
                {
                    if (num < wpfcadCanvas_0.TemporaryTrackPointData.Count)
                    {
                        temporaryTrackPointData = wpfcadCanvas_0.TemporaryTrackPointData[num];
                        if (temporaryTrackPointData != null && temporaryTrackPointData.TrackObject != null && temporaryTrackPointData.TrackObject == idrawObject_0)
                        {
                            break;
                        }
                        num++;
                        continue;
                    }
                    return null;
                }
                return temporaryTrackPointData;
            }
            return null;
        }

        internal static void smethod_4(RectangleF rectangleF_0, TrackLineTool trackLineTool_0, UnitPoint unitPoint_0)
        {
            if (!(rectangleF_0 == RectangleF.Empty) && trackLineTool_0 != null && (RectangleHelper.IsPointInsideRectangle(rectangleF_0, trackLineTool_0.LineParam.StartPoint) || RectangleHelper.IsPointInsideRectangle(rectangleF_0, trackLineTool_0.LineParam.EndPoint)))
            {
                double angle = trackLineTool_0.LineParam.Angle;
                double double_ = (rectangleF_0.Height > rectangleF_0.Width) ? rectangleF_0.Height : rectangleF_0.Width;
                UnitPoint startPoint = CircleHelper.PointOnCircle(unitPoint_0, double_, ConversionHelper.DegressToRadians(angle));
                UnitPoint endPoint = CircleHelper.PointOnCircle(unitPoint_0, double_, ConversionHelper.DegressToRadians(angle + 180.0));
                trackLineTool_0.LineParam.StartPoint = startPoint;
                trackLineTool_0.LineParam.EndPoint = endPoint;
            }
        }

        internal static bool smethod_5(CadCanvas wpfcadCanvas_0, UnitPoint unitPoint_0, IDrawObject idrawObject_0 = null)
        {
            if (wpfcadCanvas_0 != null && wpfcadCanvas_0.TemporaryTrackPointData != null)
            {
                for (int i = 0; i < wpfcadCanvas_0.TemporaryTrackPointData.Count; i++)
                {
                    TemporaryTrackPointData temporaryTrackPointData = wpfcadCanvas_0.TemporaryTrackPointData[i];
                    if (temporaryTrackPointData == null || (idrawObject_0 != null && temporaryTrackPointData.TrackObject != null && temporaryTrackPointData.TrackObject != idrawObject_0) || temporaryTrackPointData.TemporaryTrackPoints == null || temporaryTrackPointData.TemporaryTrackPoints.Count == 0)
                    {
                        continue;
                    }
                    for (int j = 0; j < temporaryTrackPointData.TemporaryTrackPoints.Count; j++)
                    {
                        if (unitPoint_0.EqualsInPrecision4(temporaryTrackPointData.TemporaryTrackPoints[j].SnapPoint))
                        {
                            return true;
                        }
                    }
                    if (idrawObject_0 != null)
                    {
                        break;
                    }
                }
                return false;
            }
            return false;
        }

        internal static List<UnitPoint> smethod_6(CommonCanvas wpfcommonCanvas_0, bool bool_0)
        {
            if (!(wpfcommonCanvas_0 is CadCanvas))
            {
                return null;
            }
            if (!(wpfcommonCanvas_0 is CadCanvas wPFCadCanvas))
            {
                return null;
            }
            if (wPFCadCanvas.TemporaryTrackPointData != null && wPFCadCanvas.TemporaryTrackPointData.Count != 0)
            {
                List<UnitPoint> list = null;
                list = (!bool_0) ? wPFCadCanvas.TemporaryTrackPointData.Select((TemporaryTrackPointData temporaryTrackPointData_0) => temporaryTrackPointData_0.PointOnTrackObject).ToList() : (from temporaryTrackPointData_0 in wPFCadCanvas.TemporaryTrackPointData
                                                                                                                                                                                                where temporaryTrackPointData_0.TrackObject.IsMouseHover
                                                                                                                                                                                                select temporaryTrackPointData_0.PointOnTrackObject).ToList();
                if (list != null && list.Count != 0)
                {
                    list.RemoveAll((UnitPoint unitPoint_0) => unitPoint_0 == UnitPoint.Empty || unitPoint_0 == UnitPoint.Null);
                    return list;
                }
                return null;
            }
            return null;
        }

        internal static void smethod_7(CommonCanvas wpfcommonCanvas_0)
        {
            if (wpfcommonCanvas_0 is CadCanvas && wpfcommonCanvas_0 is CadCanvas { TemporaryTrackPointData: not null } wPFCadCanvas && wPFCadCanvas.TemporaryTrackPointData.Count != 0)
            {
                for (int i = 0; i < wPFCadCanvas.TemporaryTrackPointData.Count; i++)
                {
                    wPFCadCanvas.TemporaryTrackPointData[i].PointOnTrackObject = UnitPoint.Empty;
                }
            }
        }

        internal static void smethod_8(CommonCanvas wpfcommonCanvas_0)
        {
            if (wpfcommonCanvas_0 is CadCanvas && wpfcommonCanvas_0 is CadCanvas wPFCadCanvas && wPFCadCanvas.CurrentCommand is DrawCommand)
            {
                wPFCadCanvas.ConfigurationSettings.SnapPointSettings.IsAcquisitionModeAutomatic = !wPFCadCanvas.ConfigurationSettings.SnapPointSettings.IsAcquisitionModeAutomatic;
                Configuration.Save(wPFCadCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
        }

        public static void InitializeCursorCrossHairLines(CadCanvas wpfcadCanvas_0)
        {
            if (wpfcadCanvas_0 == null || wpfcadCanvas_0.DataModel == null || !wpfcadCanvas_0.ConfigurationSettings.IsCrossHairLinesVisible || (wpfcadCanvas_0.DataModel.CrossHairLinesLayer != null && wpfcadCanvas_0.DataModel.CrossHairLinesLayer.Objects != null && wpfcadCanvas_0.DataModel.CrossHairLinesLayer.Objects.Count() > 0))
            {
                return;
            }
            wpfcadCanvas_0.UpdateViewPort();
            List<IDrawObject> list = smethod_14(wpfcadCanvas_0.ViewPort, new List<double> { 180.0, 270.0 }, wpfcadCanvas_0.MousePoint, bool_0: true);
            if (list == null || list.Count == 0)
            {
                return;
            }
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject idrawObject_0 = list[i];
                if (idrawObject_0 != null)
                {
                    wpfcadCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wpfcadCanvas_0.DataModel.AddObject(wpfcadCanvas_0.DataModel.CrossHairLinesLayer, idrawObject_0);
                    });
                }
            }
        }

        internal static void smethod_9(RectangleF rectangleF_0, TrackLineTool trackLineTool_0, UnitPoint unitPoint_0, bool bool_0)
        {
            if (!(rectangleF_0 == RectangleF.Empty) && trackLineTool_0 != null)
            {
                double angle = trackLineTool_0.LineParam.Angle;
                double double_ = (rectangleF_0.Height > rectangleF_0.Width) ? rectangleF_0.Height : rectangleF_0.Width;
                List<UnitPoint> list = smethod_16(angle, double_, unitPoint_0, bool_0);
                if (list != null && list.Count >= 2)
                {
                    trackLineTool_0.LineParam.StartPoint = list.First();
                    trackLineTool_0.LineParam.EndPoint = list.Last();
                }
            }
        }

        public static void ClearCrossHairLines(CadCanvas wpfcadCanvas_0)
        {
            if (wpfcadCanvas_0 != null && wpfcadCanvas_0.DataModel.CrossHairLinesLayer != null)
            {
                wpfcadCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wpfcadCanvas_0.DataModel.CrossHairLinesLayer.DeleteAll();
                });
            }
        }

        private static void smethod_10(CadCanvas wpfcadCanvas_0, ISnapPoint isnapPoint_0)
        {
            if (wpfcadCanvas_0 == null || !(wpfcadCanvas_0.CurrentCommand is DrawCommand))
            {
                return;
            }
            if (wpfcadCanvas_0.TemporaryTrackPointData == null)
            {
                wpfcadCanvas_0.TemporaryTrackPointData = new List<TemporaryTrackPointData>();
            }
            bool flag = false;
            for (int i = 0; i < wpfcadCanvas_0.TemporaryTrackPointData.Count; i++)
            {
                TemporaryTrackPointData temporaryTrackPointData_0 = wpfcadCanvas_0.TemporaryTrackPointData[i];
                if (temporaryTrackPointData_0 == null)
                {
                    continue;
                }
                if (temporaryTrackPointData_0.TemporaryTrackPoints != null && temporaryTrackPointData_0.TemporaryTrackPoints.Count > 0)
                {
                    for (int j = 0; j < temporaryTrackPointData_0.TemporaryTrackPoints.Count; j++)
                    {
                        ISnapPoint snapPoint = temporaryTrackPointData_0.TemporaryTrackPoints[j];
                        if (snapPoint != null && isnapPoint_0.SnapPoint.EqualsInPrecision4(snapPoint.SnapPoint))
                        {
                            flag = true;
                            temporaryTrackPointData_0.TemporaryTrackPoints.RemoveAt(j);
                            break;
                        }
                    }
                }
                if (temporaryTrackPointData_0.TemporaryTrackPoints != null && temporaryTrackPointData_0.TemporaryTrackPoints.Count != 0)
                {
                    continue;
                }
                if (temporaryTrackPointData_0.TrackObject != null)
                {
                    wpfcadCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wpfcadCanvas_0.DataModel.SnapPointLayer.DeleteObject(temporaryTrackPointData_0.TrackObject);
                    });
                }
                wpfcadCanvas_0.TemporaryTrackPointData.RemoveAt(i);
                i--;
            }
            if (!flag)
            {
                if (wpfcadCanvas_0.ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable)
                {
                    smethod_11(wpfcadCanvas_0, isnapPoint_0);
                }
                if (wpfcadCanvas_0.ConfigurationSettings.SnapPointSettings.ExtensionSnapPointEnable && isnapPoint_0.Type == CommonEnums.SnapPointType.VertexSnapPoint)
                {
                    smethod_12(wpfcadCanvas_0, isnapPoint_0);
                }
            }
        }

        private static void smethod_11(CadCanvas wpfcadCanvas_0, ISnapPoint isnapPoint_0)
        {
            if (wpfcadCanvas_0.TemporaryTrackPointData == null)
            {
                wpfcadCanvas_0.TemporaryTrackPointData = new List<TemporaryTrackPointData>();
            }
            List<double> list = null;
            if (wpfcadCanvas_0.ConfigurationSettings.SnapPointSettings.TrackOrthogonallyOnly)
            {
                List<double> list2 = new();
                list2.Add(0.0);
                list2.Add(90.0);
                list = list2;
            }
            else
            {
                List<double> incrementAngles = wpfcadCanvas_0.ConfigurationSettings.SnapPointSettings.IncrementAngles;
                if (incrementAngles == null || incrementAngles.Count == 0)
                {
                    return;
                }
                list = new List<double>();
                for (int i = 0; i < incrementAngles.Count; i++)
                {
                    if (incrementAngles[i].EqualsInPrecision4(0.0))
                    {
                        continue;
                    }
                    double num = 360.0 / incrementAngles[i] / 2.0;
                    if (num > 0.0)
                    {
                        double num2 = 0.0;
                        for (int j = 0; j < num; j++)
                        {
                            list.Add(num2);
                            num2 += incrementAngles[i];
                        }
                    }
                }
                list = list.Distinct().ToList();
            }
            double halfLineWidth = 0.001;
            for (int k = 0; k < wpfcadCanvas_0.TemporaryTrackPointData.Count; k++)
            {
                TemporaryTrackPointData temporaryTrackPointData = wpfcadCanvas_0.TemporaryTrackPointData[k];
                if (temporaryTrackPointData == null || temporaryTrackPointData.TrackObject == null || !(temporaryTrackPointData.TrackObject is TrackLineTool { TrackingType: not CommonEnums.TrackingTypes.ExtentionTracking } trackLineTool) || !LineHelper.IsFloatingPointInLine(trackLineTool.LineParam, isnapPoint_0.SnapPoint, halfLineWidth))
                {
                    continue;
                }
                temporaryTrackPointData.TemporaryTrackPoints.Add(new TemporaryTrackingSnapPoint(isnapPoint_0.Owner, new UnitPoint(isnapPoint_0.SnapPoint.X, isnapPoint_0.SnapPoint.Y))
                {
                    Text = isnapPoint_0.Text
                });
                double double_ = trackLineTool.LineParam.Angle % 180.0;
                for (int l = 0; l < list.Count; l++)
                {
                    if (list[l].EqualsInPrecision(double_, 0.001))
                    {
                        list.RemoveAt(l);
                        l--;
                    }
                }
            }
            List<IDrawObject> list3 = smethod_13(wpfcadCanvas_0, list, isnapPoint_0.SnapPoint);
            if (list3 == null || list3.Count == 0)
            {
                return;
            }
            for (int m = 0; m < list3.Count; m++)
            {
                IDrawObject idrawObject_0 = list3[m];
                if (idrawObject_0 != null)
                {
                    TemporaryTrackPointData temporaryTrackPointData2 = new();
                    temporaryTrackPointData2.TrackObject = idrawObject_0;
                    temporaryTrackPointData2.TemporaryTrackPoints = new List<ISnapPoint>
                    {
                        new TemporaryTrackingSnapPoint(isnapPoint_0.Owner, new UnitPoint(isnapPoint_0.SnapPoint.X, isnapPoint_0.SnapPoint.Y))
                        {
                            Text = isnapPoint_0.Text
                        }
                    };
                    TemporaryTrackPointData item = temporaryTrackPointData2;
                    wpfcadCanvas_0.TemporaryTrackPointData.Add(item);
                    wpfcadCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wpfcadCanvas_0.DataModel.AddObject(wpfcadCanvas_0.DataModel.SnapPointLayer, idrawObject_0);
                    });
                }
            }
        }

        private static void smethod_12(CadCanvas wpfcadCanvas_0, ISnapPoint isnapPoint_0)
        {
            if (wpfcadCanvas_0.TemporaryTrackPointData == null)
            {
                wpfcadCanvas_0.TemporaryTrackPointData = new List<TemporaryTrackPointData>();
            }
            List<IDrawObject> list = ShapeFinder.smethod_22(wpfcadCanvas_0, wpfcadCanvas_0.DataModel.ActiveDrawingObjects, isnapPoint_0.SnapPoint);
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<Tuple<IDrawObject, bool>> list2 = new();
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                if (drawObject == null)
                {
                    continue;
                }
                List<IDrawObject> list3 = ShapeHelper.smethod_89(drawObject);
                if (list3 == null || list3.Count == 0)
                {
                    continue;
                }
                for (int j = 0; j < list3.Count; j++)
                {
                    IDrawObject drawObject2 = list3[j];
                    if (drawObject2 != null && smethod_18(drawObject2) && !smethod_19(drawObject2, wpfcadCanvas_0.TemporaryTrackPointData))
                    {
                        if (ShapeHelper.smethod_66(drawObject2, isnapPoint_0.SnapPoint))
                        {
                            list2.Add(Tuple.Create(drawObject2, item2: true));
                        }
                        else if (ShapeHelper.smethod_67(drawObject2, isnapPoint_0.SnapPoint))
                        {
                            list2.Add(Tuple.Create(drawObject2, item2: false));
                        }
                    }
                }
            }
            if (list2 == null || list2.Count == 0)
            {
                return;
            }
            for (int k = 0; k < list2.Count; k++)
            {
                Tuple<IDrawObject, bool> tuple = list2[k];
                if (tuple == null)
                {
                    continue;
                }
                IDrawObject item = tuple.Item1;
                bool item2 = tuple.Item2;
                IDrawObject idrawObject_0 = smethod_15(wpfcadCanvas_0.ViewPort, item, item2);
                if (idrawObject_0 != null)
                {
                    TemporaryTrackPointData temporaryTrackPointData = new();
                    temporaryTrackPointData.TrackObject = idrawObject_0;
                    temporaryTrackPointData.TemporaryTrackPoints = new List<ISnapPoint>
                    {
                        new TemporaryTrackingSnapPoint(isnapPoint_0.Owner, new UnitPoint(isnapPoint_0.SnapPoint.X, isnapPoint_0.SnapPoint.Y), CommonEnums.SnapPointType.ExtensionSnapPoint)
                        {
                            Text = isnapPoint_0.Text
                        }
                    };
                    TemporaryTrackPointData item3 = temporaryTrackPointData;
                    wpfcadCanvas_0.TemporaryTrackPointData.Add(item3);
                    wpfcadCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wpfcadCanvas_0.DataModel.AddObject(wpfcadCanvas_0.DataModel.SnapPointLayer, idrawObject_0);
                    });
                }
            }
        }

        private static List<IDrawObject> smethod_13(CadCanvas wpfcadCanvas_0, List<double> list_0, UnitPoint unitPoint_0)
        {
            if (wpfcadCanvas_0 != null && list_0 != null && list_0.Count != 0)
            {
                RectangleF viewPort = wpfcadCanvas_0.ViewPort;
                if (viewPort == RectangleF.Empty)
                {
                    return null;
                }
                double double_ = (viewPort.Height > viewPort.Width) ? viewPort.Height : viewPort.Width;
                List<IDrawObject> list = new();
                for (int i = 0; i < list_0.Count; i++)
                {
                    UnitPoint p = CircleHelper.PointOnCircle(unitPoint_0, double_, ConversionHelper.DegressToRadians(list_0[i]));
                    UnitPoint p2 = CircleHelper.PointOnCircle(unitPoint_0, double_, ConversionHelper.DegressToRadians(list_0[i] + 180.0));
                    TrackLineTool trackLine = TrackLineTool.GetTrackLine(new LineParameter(p, p2));
                    if (trackLine != null)
                    {
                        list.Add(trackLine);
                    }
                }
                return list;
            }
            return null;
        }

        private static List<IDrawObject> smethod_14(RectangleF rectangleF_0, List<double> list_0, UnitPoint unitPoint_0, bool bool_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                RectangleF rectangleF = rectangleF_0;
                if (rectangleF == RectangleF.Empty)
                {
                    return null;
                }
                double double_ = (rectangleF.Height > rectangleF.Width) ? rectangleF.Height : rectangleF.Width;
                List<IDrawObject> list = new();
                for (int i = 0; i < list_0.Count; i++)
                {
                    List<UnitPoint> list2 = smethod_16(list_0[i], double_, unitPoint_0, bool_0);
                    if (list2 != null && list2.Count >= 2)
                    {
                        UnitPoint p = list2.First();
                        UnitPoint p2 = list2.Last();
                        TrackLineTool crossHairTrackLine = TrackLineTool.GetCrossHairTrackLine(new LineParameter(p, p2));
                        if (crossHairTrackLine != null)
                        {
                            list.Add(crossHairTrackLine);
                        }
                    }
                }
                return list;
            }
            return null;
        }

        private static IDrawObject smethod_15(RectangleF rectangleF_0, IDrawObject idrawObject_0, bool bool_0)
        {
            if (idrawObject_0 == null)
            {
                return null;
            }
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                RectangleF rectangleF = rectangleF_0;
                if (rectangleF == RectangleF.Empty)
                {
                    return null;
                }
                double double_ = (rectangleF.Height > rectangleF.Width) ? rectangleF.Height : rectangleF.Width;
                LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
                UnitPoint unitPoint = bool_0 ? lineParameter.StartPoint : lineParameter.EndPoint;
                double num = LineHelper.LineAngle(lineParameter.StartPoint, lineParameter.EndPoint);
                if (bool_0)
                {
                    num += 180.0;
                }
                UnitPoint p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(num), double_, bool_0: false);
                return TrackLineTool.GetExtensionTrackLine(new LineParameter(unitPoint, p));
            }
            if (idrawObject_0.ObjectType != CommonEnums.eShape.Arc && idrawObject_0.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_0.ObjectType != CommonEnums.eShape.Arc3)
            {
                return null;
            }

            double num2;
            UnitPoint empty;
            UnitPoint empty2;
            UnitPoint empty3;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc3)
            {
                Arc3Parameter arc3Parameter = idrawObject_0.ShapeParam as Arc3Parameter;
                empty2 = arc3Parameter.P3;
                empty3 = arc3Parameter.P1;
                empty = arc3Parameter.CenterPoint;
                num2 = arc3Parameter.Radius;
            }
            else
            {
                ArcParameter arcParameter = idrawObject_0.ShapeParam as ArcParameter;
                empty2 = arcParameter.EndPoint;
                empty3 = arcParameter.StartPoint;
                empty = arcParameter.CenterPoint;
                num2 = arcParameter.Radius;
            }
            TrackArcTool extensionTrackArc = TrackArcTool.GetExtensionTrackArc(new ArcParameter(empty, num2, empty2, empty3, CommonEnums.eArc3PDirection.kCCW));
            if (extensionTrackArc == null)
            {
                return null;
            }
            extensionTrackArc.IsStartPointFixed = !bool_0;
            extensionTrackArc.ReferenceStartAngle = extensionTrackArc.ArcParam.StartAngle;
            extensionTrackArc.ReferenceEndAngle = extensionTrackArc.ArcParam.EndAngle;
            return extensionTrackArc;
        }

        private static List<UnitPoint> smethod_16(double double_0, double double_1, UnitPoint unitPoint_0, bool bool_0)
        {
            UnitPoint empty;
            UnitPoint empty2;
            if (bool_0)
            {
                empty = CircleHelper.PointOnCircle(unitPoint_0, double_1, ConversionHelper.DegressToRadians(double_0));
                empty2 = CircleHelper.PointOnCircle(unitPoint_0, double_1, ConversionHelper.DegressToRadians(double_0 + 180.0));
            }
            else
            {
                empty = unitPoint_0;
                empty2 = CircleHelper.PointOnCircle(unitPoint_0, double_1, ConversionHelper.DegressToRadians(double_0));
            }
            List<UnitPoint> list = new();
            list.Add(empty);
            list.Add(empty2);
            return list;
        }

        private static bool smethod_18(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ObjectType != CommonEnums.eShape.Line && idrawObject_0.ObjectType != CommonEnums.eShape.Arc && idrawObject_0.ObjectType != CommonEnums.eShape.Arc2 && idrawObject_0.ObjectType != CommonEnums.eShape.Arc3 && idrawObject_0.ObjectType != CommonEnums.eShape.Rectangle && idrawObject_0.ObjectType != CommonEnums.eShape.PolyLine && idrawObject_0.ObjectType != CommonEnums.eShape.Polygon)
            {
                return false;
            }
            return true;
        }

        private static bool smethod_19(IDrawObject idrawObject_0, List<TemporaryTrackPointData> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Arc2 || idrawObject_0.ObjectType == CommonEnums.eShape.Arc3)
                {
                    for (int i = 0; i < list_0.Count; i++)
                    {
                        TemporaryTrackPointData temporaryTrackPointData = list_0[i];
                        if (temporaryTrackPointData == null || temporaryTrackPointData.TemporaryTrackPoints == null || temporaryTrackPointData.TemporaryTrackPoints.Count == 0)
                        {
                            continue;
                        }
                        List<ISnapPoint> list = temporaryTrackPointData.TemporaryTrackPoints.Where((ISnapPoint isnapPoint_0) => isnapPoint_0.Type == CommonEnums.SnapPointType.ExtensionSnapPoint).ToList();
                        if (list == null || list.Count == 0)
                        {
                            continue;
                        }
                        for (int num = 0; num < list.Count; num++)
                        {
                            ISnapPoint snapPoint = list[num];
                            if (snapPoint != null && snapPoint.Owner != null && snapPoint.Owner == idrawObject_0)
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            return false;
        }

    }
}
