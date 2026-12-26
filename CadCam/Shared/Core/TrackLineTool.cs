using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using Avalonia.Input;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class TrackLineTool : LineTool
    {
        public TrackLineTool()
        {
        }

        private TrackLineTool(LineParameter lineParameter)
        {
            ShapeParam = new LineParameter(lineParameter);
        }

        public static TrackLineTool GetTrackLine(LineParameter lineParameter)
        {
            return CreateTrackLine(CommonEnums.TrackingTypes.TemporaryTracking, lineParameter, isSelected: false, isCrossHair: true);
        }

        public static TrackLineTool GetCrossHairTrackLine(LineParameter lineParameter)
        {
            return CreateTrackLine(CommonEnums.TrackingTypes.CrossHairTracking, lineParameter, isSelected: false, isCrossHair: false);
        }

        public static TrackLineTool GetExtensionTrackLine(LineParameter lineParameter)
        {
            return CreateTrackLine(CommonEnums.TrackingTypes.ExtentionTracking, lineParameter, isSelected: false, isCrossHair: true);
        }

        public override void DrawDx(CanvasRenderTarget target, ICanvas canvas)
        {
            DrawTracking(canvas, color => Display.DrawTrackingPath(target, CanvasContour.CreateGeometry(this), color));
        }

        private void DrawTracking(ICanvas canvas, Action<CommonEnums.EDrawingColorType> draw)
        {
            if (ShapeParam.HasEmptyPoint)
            {
                return;
            }

            CadCanvas? cadCanvas = canvas as CadCanvas;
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
                default:
                    break;
            }
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            if (TrackingType == CommonEnums.TrackingTypes.CrossHairTracking)
            {
                return [];
            }
            if (snapPointMode == CommonEnums.SnapPointMode.Calculative && canvas is CadCanvas wPFCadCanvas)
            {
                ArgumentNullException.ThrowIfNull(snapPointSettings);
                if (!snapPointSettings.IntersectSnapPointEnable)
                {
                    return [];
                }
                List<IDrawObject> list = [];
                IEnumerable<IDrawObject> neighbourDrawingObjects = GetNeighbourDrawingObjects(excludeTargetDrawingObject: true) ?? [];
                neighbourDrawingObjects = ShapeFinder.FilterUnderPoint(wPFCadCanvas, neighbourDrawingObjects, mousePoint);
                if (!neighbourDrawingObjects.IsNullOrEmpty())
                {
                    list.AddRange(neighbourDrawingObjects);
                }
                if (canvas.DataModel.ActiveDrawingObjects.Count > 1)
                {
                    List<IDrawObject> drawObjects = [.. canvas.DataModel.ActiveDrawingObjects];
                    if (drawObjects != null && drawObjects.Count > 0)
                    {
                        list.AddRange(drawObjects);
                    }
                }
                List<ISnapPoint> snapPoints = [];
                UnitPoint unitPoint = SnapPointHelper.FindIntersectionSnap(canvas, this, list, mousePoint);
                if (unitPoint != UnitPoint.Empty)
                {
                    snapPoints.Add(new IntersectSnapPoint(null, unitPoint));
                }
                _ = snapPoints.RemoveAll(snap => TemporaryTrackSnapPointHelper.HasTrackingPoint(wPFCadCanvas, snap.SnapPoint, this));
                TemporaryTrackPointData? temporaryTrackPointData = TemporaryTrackSnapPointHelper.FindTrackData(wPFCadCanvas, this);
                if (temporaryTrackPointData != null)
                {
                    // A tracking line is an acquisition aid. It may project the cursor only
                    // while the cursor is close enough to that guide. Projecting every mouse
                    // position makes a line preview grow along a distant guide unexpectedly.
                    bool cursorNearTrack = LineHelper.IsPointInLine(LineParam, mousePoint, canvas.CoOrdinateSys.GetHitWidth());
                    if (cursorNearTrack)
                    {
                        UnitPoint currentIntersection = CalculateTrackingIntersection(wPFCadCanvas, temporaryTrackPointData, mousePoint, out ISnapPoint? sourcePoint);
                        temporaryTrackPointData.PointOnTrackObject = currentIntersection;
                        if (!currentIntersection.IsEmpty && !currentIntersection.IsNull)
                        {
                            snapPoints.Insert(0, new TemporaryTrackingSnapPoint(sourcePoint?.Owner ?? this, currentIntersection)
                            {
                                Text = sourcePoint?.Text ?? string.Empty
                            });
                        }
                        else
                        {
                            snapPoints.InsertRange(0, temporaryTrackPointData.TemporaryTrackPoints);
                        }
                    }
                    else
                    {
                        snapPoints.InsertRange(0, temporaryTrackPointData.TemporaryTrackPoints);
                    }
                }
                return snapPoints;
            }
            return [];
        }

        private static TrackLineTool CreateTrackLine(CommonEnums.TrackingTypes trackingType, LineParameter lineParameter, bool isSelected, bool isCrossHair)
        {
            ArgumentNullException.ThrowIfNull(lineParameter);
            TrackLineTool trackLineTool = new(lineParameter)
            {
                IsSelected = isSelected,
                TrackingType = trackingType
            };
            TrackLineTool otherTrackLineTool = trackLineTool;
            if (!isCrossHair)
            {
                otherTrackLineTool.SetMouseHover(isTrue: false);
            }
            lineParameter.CloneExtraPropertiesTo(otherTrackLineTool.LineParam);
            return otherTrackLineTool;
        }

        private void DrawTemporaryTracking(CadCanvas? cadCanvas, Action<CommonEnums.EDrawingColorType> draw)
        {
            SetMouseHover(isTrue: false);
            if (TrackTemporaryPoint(cadCanvas))
            {
                SetMouseHover(isTrue: true);
                draw(CommonEnums.EDrawingColorType.TrackLineColor);
                TrackIntersection(cadCanvas);
            }
        }

        private void DrawCrossHair(CadCanvas? cadCanvas, Action<CommonEnums.EDrawingColorType> draw)
        {
            if (IsControlHoverInViewPort(cadCanvas))
            {
                TemporaryTrackSnapPointHelper.UpdateCrosshairLine(cadCanvas.ViewPort, this, cadCanvas.MousePoint, extendBothDirections: true);
                draw(CommonEnums.EDrawingColorType.CrossHairLinesColor);
            }
        }

        private void DrawExtension(CadCanvas? cadCanvas, Action<CommonEnums.EDrawingColorType> draw)
        {
            SetMouseHover(isTrue: false);
            if (!TrackExtension(cadCanvas))
            {
                return;
            }
            UnitPoint empty = !LineHelper.IsPointInLine(LineParam, cadCanvas.MousePoint, 0.0001) ? LineHelper.NearestPointOnLine(LineParam.StartPoint, LineParam.EndPoint, cadCanvas.MousePoint, isUnbounded: true) : cadCanvas.MousePoint;
            if (empty == UnitPoint.Empty)
            {
                return;
            }
            double naN = LineHelper.LineAngle(LineParam.StartPoint, empty).Round(1);
            double num = PointHelper.Distance(LineParam.StartPoint, empty).RoundToSmallPrecision();
            double polarDistance = cadCanvas.ConfigurationSettings.SnapPointSettings.PolarDistance.RoundToSmallPrecision();
            bool flag = false;
            if (polarDistance.GreaterThanInP4(0.0))
            {
                flag = true;
                decimal angleDecimal = Convert.ToDecimal(num);
                decimal stepDecimal = Convert.ToDecimal(polarDistance);
                decimal remainder = angleDecimal % stepDecimal;
                if (Convert.ToDouble(remainder).GreaterThanInP4(0.0))
                {
                    angleDecimal -= remainder;
                }
                num = Convert.ToDouble(angleDecimal).RoundToSmallPrecision();
            }
            if (flag)
            {
                empty = HitUtil.LineEndpointFloating(LineParam.StartPoint, ConversionHelper.DegressToRadians(naN), num, roundToWhole: false);
            }
            LineParam.EndPoint = empty;
            SetMouseHover(isTrue: true);
            draw(CommonEnums.EDrawingColorType.TrackLineColor);
            string uIMessage = CommonFunction.GetUIMessage(CommonEnums.SnapPointType.ExtensionSnapPoint.ToString());
            cadCanvas.ShowTrackingObjectDetails(naN, num, uIMessage);
        }

        private bool TrackTemporaryPoint(CadCanvas? cadCanvas)
        {
            if (cadCanvas == null)
            {
                return false;
            }
            if (!ShapeFinder.IsUnderPoint(cadCanvas, this, cadCanvas.MousePoint))
            {
                return false;
            }
            if (cadCanvas.ViewPort == RectangleF.Empty)
            {
                return false;
            }
            TemporaryTrackPointData? temporaryTrackPointData = TemporaryTrackSnapPointHelper.FindTrackData(cadCanvas, this);
            if (temporaryTrackPointData != null)
            {
                temporaryTrackPointData.PointOnTrackObject = UnitPoint.Empty;
                bool flag = false;
                ISnapPoint? snapPoint = null;
                for (int i = 0; i < temporaryTrackPointData.TemporaryTrackPoints.Count; i++)
                {
                    ISnapPoint otherSnapPoint = temporaryTrackPointData.TemporaryTrackPoints[i];
                    if (!otherSnapPoint.SnapPoint.EqualsInPrecision4(cadCanvas.MousePoint))
                    {
                        if (RectangleHelper.IsPointInsideRectangle(cadCanvas.ViewPort, otherSnapPoint.SnapPoint))
                        {
                            snapPoint = otherSnapPoint;
                            flag = true;
                            break;
                        }
                        continue;
                    }
                    return false;
                }
                if (flag && snapPoint != null)
                {
                    TemporaryTrackSnapPointHelper.ExtendTrackingLine(cadCanvas.ViewPort, this, snapPoint.SnapPoint);
                }
                return flag;
            }
            return false;
        }

        private static bool IsControlHoverInViewPort([NotNullWhen(true)] CadCanvas? cadCanvas)
        {
            if (cadCanvas == null)
            {
                return false;
            }
            if (cadCanvas.InputModifiers != KeyModifiers.Control)
            {
                return false;
            }
            cadCanvas.UpdateViewPort();
            return cadCanvas.ViewPort != RectangleF.Empty && RectangleHelper.IsPointInsideRectangle(cadCanvas.ViewPort, cadCanvas.MousePoint);
        }

        private bool TrackExtension([NotNullWhen(true)] CadCanvas? cadCanvas)
        {
            if (cadCanvas == null)
            {
                return false;
            }
            if (Clone() is not LineTool lineTool)
            {
                return false;
            }
            double offsetBy = lineTool.LineParam.Length + PointHelper.Distance(lineTool.LineParam.StartPoint, cadCanvas.MousePoint);
            UnitPoint endPoint = HitUtil.LineEndpoint(lineTool.LineParam.StartPoint, ConversionHelper.DegressToRadians(lineTool.LineParam.Angle), offsetBy);
            lineTool.LineParam.EndPoint = endPoint;
            if (!LineHelper.IsPointInLine(lineTool.LineParam, cadCanvas.MousePoint, CommonConstants.ExtensionObjectHitwidth))
            {
                return false;
            }
            if (cadCanvas.ViewPort == RectangleF.Empty)
            {
                return false;
            }
            TemporaryTrackPointData? temporaryTrackPointData = TemporaryTrackSnapPointHelper.FindTrackData(cadCanvas, this);
            if (temporaryTrackPointData != null)
            {
                temporaryTrackPointData.PointOnTrackObject = UnitPoint.Empty;
                bool result = false;
                for (int i = 0; i < temporaryTrackPointData.TemporaryTrackPoints.Count; i++)
                {
                    ISnapPoint snapPoint = temporaryTrackPointData.TemporaryTrackPoints[i];
                    if (!snapPoint.SnapPoint.EqualsInPrecision4(cadCanvas.MousePoint))
                    {
                        if (RectangleHelper.IsPointInsideRectangle(cadCanvas.ViewPort, snapPoint.SnapPoint))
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

        private void TrackIntersection(CadCanvas? cadCanvas)
        {
            if (cadCanvas == null)
            {
                return;
            }
            TemporaryTrackPointData? temporaryTrackPointData = TemporaryTrackSnapPointHelper.FindTrackData(cadCanvas, this);
            if (temporaryTrackPointData == null)
            {
                return;
            }
            UnitPoint empty = CalculateTrackingIntersection(cadCanvas, temporaryTrackPointData, cadCanvas.MousePoint, out ISnapPoint? snapPoint);
            if (snapPoint == null || empty.IsEmpty || empty.IsNull)
            {
                return;
            }
            double naN = LineHelper.LineAngle(snapPoint.SnapPoint, empty).Round(1);
            double num = PointHelper.Distance(snapPoint.SnapPoint, empty).RoundToSmallPrecision();
            cadCanvas.ShowTrackingObjectDetails(naN, num, snapPoint.Text);
            temporaryTrackPointData.PointOnTrackObject = empty;
        }

        private UnitPoint CalculateTrackingIntersection(CadCanvas canvas, TemporaryTrackPointData trackData, UnitPoint mousePoint, out ISnapPoint? sourcePoint)
        {
            sourcePoint = null;
            if (trackData.TemporaryTrackPoints.Count == 0)
            {
                return UnitPoint.Empty;
            }

            UnitPoint cursorPoint = mousePoint;
            if (!LineHelper.IsPointInLine(LineParam, mousePoint, 0.0001))
            {
                mousePoint = LineHelper.NearestPointOnLine(LineParam.StartPoint, LineParam.EndPoint, mousePoint, isUnbounded: false);
            }
            if (mousePoint == UnitPoint.Empty || mousePoint == UnitPoint.Null)
            {
                return UnitPoint.Empty;
            }

            sourcePoint = SnapPointHelper.FindNearestTrackingPoint(trackData.TemporaryTrackPoints, cursorPoint);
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
                mousePoint = HitUtil.LineEndpointFloating(sourcePoint.SnapPoint, ConversionHelper.DegressToRadians(angle), distance, roundToWhole: false);
            }

            return mousePoint;
        }
    }
}
