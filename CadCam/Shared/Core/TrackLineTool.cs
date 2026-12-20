using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Input;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class TrackLineTool : LineTool
    {
        public TrackLineTool()
        {
        }

        private TrackLineTool(LineParameter lineParameter_0)
        {
            ShapeParam = new LineParameter(lineParameter_0);
        }

        public static TrackLineTool GetTrackLine(LineParameter lineParameter_0)
        {
            return smethod_1(CommonEnums.TrackingTypes.TemporaryTracking, lineParameter_0, bool_0: false, bool_1: true);
        }

        public static TrackLineTool GetCrossHairTrackLine(LineParameter lineParameter_0)
        {
            return smethod_1(CommonEnums.TrackingTypes.CrossHairTracking, lineParameter_0, bool_0: false, bool_1: false);
        }

        public static TrackLineTool GetExtensionTrackLine(LineParameter lineParameter_0)
        {
            return smethod_1(CommonEnums.TrackingTypes.ExtentionTracking, lineParameter_0, bool_0: false, bool_1: true);
        }

        public override void DrawDx(CanvasRenderTarget target, ICanvas canvas) =>
            DrawTracking(canvas, color => Display.DrawTrackingPath(target, CanvasContour.CreateGeometry(this), color));

        private void DrawTracking(ICanvas canvas, Action<CommonEnums.eDrawingColorType> draw)
        {
            if (ShapeParam.HasEmptyPoint)
            {
                return;
            }

            CadCanvas cadCanvas = canvas as CadCanvas;
            switch (TrackingType)
            {
                case CommonEnums.TrackingTypes.TemporaryTracking:
                    DrawTemporaryTracking(cadCanvas, draw);
                    break;
                case CommonEnums.TrackingTypes.CrossHairTracking:
                    DrawCrossHair(cadCanvas, draw);
                    break;
                case CommonEnums.TrackingTypes.ExtentionTracking:
                    DrawExtension(cadCanvas, draw);
                    break;
            }
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            if (TrackingType == CommonEnums.TrackingTypes.CrossHairTracking)
            {
                return null;
            }
            if (snapPointMode == CommonEnums.SnapPointMode.Calculative && canvas is CadCanvas)
            {
                if (!(canvas is CadCanvas wPFCadCanvas))
                {
                    return null;
                }
                if (!snapPointSettings.IntersectSnapPointEnable)
                {
                    return null;
                }
                List<IDrawObject> list = new();
                IEnumerable<IDrawObject> neighbourDrawingObjects = GetNeighbourDrawingObjects(excludeTargetDrawingObject: true);
                neighbourDrawingObjects = ShapeFinder.smethod_20(wPFCadCanvas, neighbourDrawingObjects, mousePoint);
                if (!neighbourDrawingObjects.IsNullOrEmpty())
                {
                    list.AddRange(neighbourDrawingObjects);
                }
                if (canvas.DataModel.ActiveDrawingObjects.Count > 1)
                {
                    List<IDrawObject> list2 = canvas.DataModel.ActiveDrawingObjects.ToList();
                    if (list2 != null && list2.Count > 0)
                    {
                        list.AddRange(list2);
                    }
                }
                List<ISnapPoint> list3 = new();
                UnitPoint unitPoint = SnapPointHelper.smethod_5(canvas, this, list, mousePoint, canvas.CoOrdinateSys.GetHitWidth());
                if (unitPoint != UnitPoint.Empty)
                {
                    list3.Add(new IntersectSnapPoint(null, unitPoint));
                }
                if (list3 != null && list3.Count > 0)
                {
                    for (int i = 0; i < list3.Count; i++)
                    {
                        ISnapPoint snapPoint = list3[i];
                        if (snapPoint != null && TemporaryTrackSnapPointHelper.smethod_5(wPFCadCanvas, snapPoint.SnapPoint, this))
                        {
                            list3.RemoveAt(i);
                            i--;
                        }
                    }
                }
                TemporaryTrackPointData temporaryTrackPointData = TemporaryTrackSnapPointHelper.smethod_3(wPFCadCanvas, this);
                if (temporaryTrackPointData != null && temporaryTrackPointData.TemporaryTrackPoints != null)
                {
                    // A tracking line is an acquisition aid. It may project the cursor only
                    // while the cursor is close enough to that guide. Projecting every mouse
                    // position makes a line preview grow along a distant guide unexpectedly.
                    bool cursorNearTrack = LineHelper.IsPointInLine(LineParam, mousePoint, canvas.CoOrdinateSys.GetHitWidth());
                    if (cursorNearTrack)
                    {
                        UnitPoint currentIntersection = CalculateTrackingIntersection(wPFCadCanvas, temporaryTrackPointData, mousePoint, out ISnapPoint sourcePoint);
                        temporaryTrackPointData.PointOnTrackObject = currentIntersection;
                        if (!currentIntersection.IsEmpty && !currentIntersection.IsNull)
                        {
                            list3.Insert(0, new TemporaryTrackingSnapPoint(sourcePoint?.Owner ?? this, currentIntersection)
                            {
                                Text = sourcePoint?.Text
                            });
                        }
                        else
                        {
                            list3.InsertRange(0, temporaryTrackPointData.TemporaryTrackPoints);
                        }
                    }
                    else
                    {
                        list3.InsertRange(0, temporaryTrackPointData.TemporaryTrackPoints);
                    }
                }
                return list3;
            }
            return null;
        }

        private static TrackLineTool smethod_1(CommonEnums.TrackingTypes trackingTypes_0, LineParameter lineParameter_0, bool bool_0, bool bool_1)
        {
            TrackLineTool trackLineTool = new(lineParameter_0);
            trackLineTool.IsSelected = bool_0;
            trackLineTool.TrackingType = trackingTypes_0;
            TrackLineTool trackLineTool2 = trackLineTool;
            if (!bool_1)
            {
                trackLineTool2.SetMouseHover(isTrue: false);
            }
            lineParameter_0.CloneExtraPropertiesTo(trackLineTool2.LineParam);
            return trackLineTool2;
        }

        private void DrawTemporaryTracking(CadCanvas cadCanvas, Action<CommonEnums.eDrawingColorType> draw)
        {
            SetMouseHover(isTrue: false);
            if (method_6(cadCanvas))
            {
                SetMouseHover(isTrue: true);
                draw(CommonEnums.eDrawingColorType.TrackLineColor);
                method_9(cadCanvas);
            }
        }

        private void DrawCrossHair(CadCanvas cadCanvas, Action<CommonEnums.eDrawingColorType> draw)
        {
            if (method_7(cadCanvas))
            {
                TemporaryTrackSnapPointHelper.smethod_9(cadCanvas.ViewPort, this, cadCanvas.MousePoint, bool_0: true);
                draw(CommonEnums.eDrawingColorType.CrossHairLinesColor);
            }
        }

        private void DrawExtension(CadCanvas cadCanvas, Action<CommonEnums.eDrawingColorType> draw)
        {
            SetMouseHover(isTrue: false);
            if (!method_8(cadCanvas))
            {
                return;
            }
            UnitPoint empty = !LineHelper.IsPointInLine(LineParam, cadCanvas.MousePoint, 0.0001) ? LineHelper.NearestPointOnLine(LineParam.StartPoint, LineParam.EndPoint, cadCanvas.MousePoint, bool_0: true) : cadCanvas.MousePoint;
            if (empty == UnitPoint.Empty)
            {
                return;
            }
            double double_ = LineHelper.LineAngle(LineParam.StartPoint, empty).Round(1);
            double num = PointHelper.Distance(LineParam.StartPoint, empty).RoundToSmallPrecision();
            double num2 = cadCanvas.ConfigurationSettings.SnapPointSettings.PolarDistance.RoundToSmallPrecision();
            bool flag = false;
            if (num2.GreaterThanInP4(0.0))
            {
                flag = true;
                decimal num3 = Convert.ToDecimal(num);
                decimal num4 = Convert.ToDecimal(num2);
                decimal num5 = num3 % num4;
                if (Convert.ToDouble(num5).GreaterThanInP4(0.0))
                {
                    num3 -= num5;
                }
                num = Convert.ToDouble(num3).RoundToSmallPrecision();
            }
            if (flag)
            {
                empty = HitUtil.LineEndpointFloating(LineParam.StartPoint, ConversionHelper.DegressToRadians(double_), num, bool_0: false);
            }
            LineParam.EndPoint = empty;
            SetMouseHover(isTrue: true);
            draw(CommonEnums.eDrawingColorType.TrackLineColor);
            string uIMessage = CommonFunction.GetUIMessage(CommonEnums.SnapPointType.ExtensionSnapPoint.ToString());
            cadCanvas.ShowTrackingObjectDetails(double_, num, uIMessage);
        }

        private bool method_6(CadCanvas wpfcadCanvas_0)
        {
            if (wpfcadCanvas_0 == null)
            {
                return false;
            }
            if (!ShapeFinder.smethod_21(wpfcadCanvas_0, this, wpfcadCanvas_0.MousePoint))
            {
                return false;
            }
            if (wpfcadCanvas_0.ViewPort == RectangleF.Empty)
            {
                return false;
            }
            TemporaryTrackPointData temporaryTrackPointData = TemporaryTrackSnapPointHelper.smethod_3(wpfcadCanvas_0, this);
            if (temporaryTrackPointData != null && temporaryTrackPointData.TemporaryTrackPoints != null)
            {
                temporaryTrackPointData.PointOnTrackObject = UnitPoint.Empty;
                bool flag = false;
                ISnapPoint snapPoint = null;
                for (int i = 0; i < temporaryTrackPointData.TemporaryTrackPoints.Count; i++)
                {
                    ISnapPoint snapPoint2 = temporaryTrackPointData.TemporaryTrackPoints[i];
                    if (!snapPoint2.SnapPoint.EqualsInPrecision4(wpfcadCanvas_0.MousePoint))
                    {
                        if (RectangleHelper.IsPointInsideRectangle(wpfcadCanvas_0.ViewPort, snapPoint2.SnapPoint))
                        {
                            snapPoint = snapPoint2;
                            flag = true;
                            break;
                        }
                        continue;
                    }
                    return false;
                }
                if (flag && snapPoint != null)
                {
                    TemporaryTrackSnapPointHelper.smethod_4(wpfcadCanvas_0.ViewPort, this, snapPoint.SnapPoint);
                }
                return flag;
            }
            return false;
        }

        private bool method_7(CadCanvas wpfcadCanvas_0)
        {
            if (wpfcadCanvas_0 == null)
            {
                return false;
            }
            if (wpfcadCanvas_0.InputModifiers != KeyModifiers.Control)
            {
                return false;
            }
            wpfcadCanvas_0.UpdateViewPort();
            if (wpfcadCanvas_0.ViewPort == RectangleF.Empty)
            {
                return false;
            }
            if (!RectangleHelper.IsPointInsideRectangle(wpfcadCanvas_0.ViewPort, wpfcadCanvas_0.MousePoint))
            {
                return false;
            }
            return true;
        }

        private bool method_8(CadCanvas wpfcadCanvas_0)
        {
            if (wpfcadCanvas_0 == null)
            {
                return false;
            }
            if (!(Clone() is LineTool lineTool))
            {
                return false;
            }
            double double_ = lineTool.LineParam.Length + PointHelper.Distance(lineTool.LineParam.StartPoint, wpfcadCanvas_0.MousePoint);
            UnitPoint endPoint = HitUtil.LineEndpoint(lineTool.LineParam.StartPoint, ConversionHelper.DegressToRadians(lineTool.LineParam.Angle), double_);
            lineTool.LineParam.EndPoint = endPoint;
            if (!LineHelper.IsPointInLine(lineTool.LineParam, wpfcadCanvas_0.MousePoint, CommonConstants.ExtensionObjectHitwidth))
            {
                return false;
            }
            if (wpfcadCanvas_0.ViewPort == RectangleF.Empty)
            {
                return false;
            }
            TemporaryTrackPointData temporaryTrackPointData = TemporaryTrackSnapPointHelper.smethod_3(wpfcadCanvas_0, this);
            if (temporaryTrackPointData != null && temporaryTrackPointData.TemporaryTrackPoints != null)
            {
                temporaryTrackPointData.PointOnTrackObject = UnitPoint.Empty;
                bool result = false;
                for (int i = 0; i < temporaryTrackPointData.TemporaryTrackPoints.Count; i++)
                {
                    ISnapPoint snapPoint = temporaryTrackPointData.TemporaryTrackPoints[i];
                    if (!snapPoint.SnapPoint.EqualsInPrecision4(wpfcadCanvas_0.MousePoint))
                    {
                        if (RectangleHelper.IsPointInsideRectangle(wpfcadCanvas_0.ViewPort, snapPoint.SnapPoint))
                        {
                            result = true;
                            break;
                        }
                        continue;
                    }
                    return false;
                }
                return result;
            }
            return false;
        }

        private void method_9(CadCanvas wpfcadCanvas_0)
        {
            if (wpfcadCanvas_0 == null)
            {
                return;
            }
            TemporaryTrackPointData temporaryTrackPointData = TemporaryTrackSnapPointHelper.smethod_3(wpfcadCanvas_0, this);
            if (temporaryTrackPointData == null)
            {
                return;
            }
            UnitPoint empty = CalculateTrackingIntersection(wpfcadCanvas_0, temporaryTrackPointData, wpfcadCanvas_0.MousePoint, out ISnapPoint snapPoint);
            if (snapPoint == null || empty.IsEmpty || empty.IsNull)
            {
                return;
            }
            double double_ = LineHelper.LineAngle(snapPoint.SnapPoint, empty).Round(1);
            double num = PointHelper.Distance(snapPoint.SnapPoint, empty).RoundToSmallPrecision();
            wpfcadCanvas_0.ShowTrackingObjectDetails(double_, num, snapPoint.Text);
            temporaryTrackPointData.PointOnTrackObject = empty;
        }

        private UnitPoint CalculateTrackingIntersection(CadCanvas canvas, TemporaryTrackPointData trackData, UnitPoint mousePoint, out ISnapPoint sourcePoint)
        {
            sourcePoint = null;
            if (canvas == null || trackData?.TemporaryTrackPoints.IsNullOrEmpty() != false)
            {
                return UnitPoint.Empty;
            }

            UnitPoint cursorPoint = mousePoint;
            if (!LineHelper.IsPointInLine(LineParam, mousePoint, 0.0001))
            {
                mousePoint = LineHelper.NearestPointOnLine(LineParam.StartPoint, LineParam.EndPoint, mousePoint, bool_0: false);
            }
            if (mousePoint == UnitPoint.Empty || mousePoint == UnitPoint.Null)
            {
                return UnitPoint.Empty;
            }

            sourcePoint = SnapPointHelper.smethod_6(trackData.TemporaryTrackPoints, cursorPoint);
            if (sourcePoint == null)
            {
                return UnitPoint.Empty;
            }

            double angle = LineHelper.LineAngle(sourcePoint.SnapPoint, mousePoint).Round(1);
            double distance = PointHelper.Distance(sourcePoint.SnapPoint, mousePoint).RoundToSmallPrecision();
            double polarDistance = canvas.ConfigurationSettings.SnapPointSettings.PolarDistance.RoundToSmallPrecision();
            if (polarDistance.GreaterThanInP4(0.0))
            {
                decimal distanceValue = Convert.ToDecimal(distance);
                decimal polarValue = Convert.ToDecimal(polarDistance);
                decimal remainder = distanceValue % polarValue;
                if (Convert.ToDouble(remainder).GreaterThanInP4(0.0))
                {
                    distanceValue -= remainder;
                }
                distance = Convert.ToDouble(distanceValue).RoundToSmallPrecision();
                mousePoint = HitUtil.LineEndpointFloating(sourcePoint.SnapPoint, ConversionHelper.DegressToRadians(angle), distance, bool_0: false);
            }

            return mousePoint;
        }
    }
}
