using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class TrackArcTool : ArcTool
    {
        public TrackArcTool(ArcParameter arcParameter)
        {
            ShapeParam = new ArcParameter(arcParameter);
        }

        public static TrackArcTool GetExtensionTrackArc(ArcParameter arcParameter)
        {
            return CreateTrackArc(CommonEnums.TrackingTypes.ExtentionTracking, arcParameter, isSelected: false, isExtension: true);
        }

        public override void DrawDx(CanvasRenderTarget target, ICanvas canvas)
        {
            if (canvas is not CadCanvas cadCanvas)
            {
                return;
            }

            void Draw()
            {
                Display.DrawTrackingPath(target, CanvasContour.DescribeArc(ArcParam).CreateGeometry(),
                    CommonEnums.EDrawingColorType.TrackLineColor);
            }

            DrawTracking(cadCanvas, Draw);
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            if (!IsVisibleOnCanvas)
            {
                return [];
            }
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
                    List<IDrawObject> activeDrawingObjects = canvas.DataModel.ActiveDrawingObjects;
                    if (activeDrawingObjects != null && activeDrawingObjects.Count > 0)
                    {
                        list.AddRange(activeDrawingObjects);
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
                    snapPoints.InsertRange(0, temporaryTrackPointData.TemporaryTrackPoints);
                }
                return snapPoints;
            }
            return [];
        }

        private static TrackArcTool CreateTrackArc(CommonEnums.TrackingTypes trackingType, ArcParameter arcParameter, bool isSelected, bool isExtension)
        {
            ArgumentNullException.ThrowIfNull(arcParameter);
            TrackArcTool trackArcTool = new(arcParameter)
            {
                IsSelected = isSelected,
                TrackingType = trackingType
            };
            TrackArcTool otherTrackArcTool = trackArcTool;
            if (!isExtension)
            {
                otherTrackArcTool.SetMouseHover(isTrue: false);
            }
            arcParameter.CloneExtraPropertiesTo(otherTrackArcTool.ArcParam);
            return otherTrackArcTool;
        }

        private void DrawTracking(CadCanvas? wPFCadCanvas, Action draw)
        {
            if (ShapeParam.HasEmptyPoint || TrackingType != CommonEnums.TrackingTypes.ExtentionTracking)
            {
                return;
            }

            IsVisibleOnCanvas = false;
            SetMouseHover(isTrue: false);
            if (!TrackFromCenter(wPFCadCanvas))
            {
                return;
            }
            UnitPoint empty;
            if (ArcHelper.IsPointOnArc(ArcParam, wPFCadCanvas.MousePoint, 0.0001))
            {
                empty = wPFCadCanvas.MousePoint;
            }
            else
            {
                double angle = LineHelper.LineAngle(ArcParam.CenterPoint, wPFCadCanvas.MousePoint);
                UnitPoint unitPoint = SnapPointHelper.FindNearestRadialPoint(angle, ArcParam.Radius, ArcParam.CenterPoint, wPFCadCanvas.MousePoint);
                empty = unitPoint;
            }
            if (empty == UnitPoint.Empty)
            {
                return;
            }
            if (IsStartPointFixed)
            {
                ArcParam.EndPoint = empty;
            }
            else
            {
                ArcParam.StartPoint = empty;
            }
            double num = ArcHelper.GetArcLenght(ArcParam).RoundToSmallPrecision();
            double polarDistance = wPFCadCanvas.ConfigurationSettings.SnapPointSettings.PolarDistance.RoundToSmallPrecision();
            if (polarDistance.GreaterThanInP4(0.0))
            {
                decimal angleDecimal = Convert.ToDecimal(num);
                decimal stepDecimal = Convert.ToDecimal(polarDistance);
                decimal remainder = angleDecimal % stepDecimal;
                if (Convert.ToDouble(remainder).GreaterThanInP4(0.0))
                {
                    angleDecimal -= remainder;
                }
                num = Convert.ToDouble(angleDecimal).RoundToSmallPrecision();
            }
            SetMouseHover(isTrue: true);
            draw();
            string uIMessage = CommonFunction.GetUIMessage(CommonEnums.SnapPointType.ExtensionSnapPoint.ToString());
            wPFCadCanvas.ShowTrackingObjectDetails(double.NaN, num, uIMessage);
            IsVisibleOnCanvas = true;
        }

        private bool TrackFromCenter([NotNullWhen(true)] CadCanvas? cadCanvas)
        {
            if (cadCanvas == null)
            {
                return false;
            }
            if (!CircleHelper.IsPointInCircle(ArcParam.CenterPoint, ArcParam.Radius, cadCanvas.MousePoint, CommonConstants.ExtensionObjectHitwidth))
            {
                return false;
            }
            double angle = LineHelper.LineAngle(ArcParam.CenterPoint, cadCanvas.MousePoint) % 360.0;
            ArcParameter arcParameter = new(ArcParam.CenterPoint, ArcParam.Radius, ReferenceStartAngle % 360.0, ReferenceEndAngle % 360.0)
            {
                Direction = CommonEnums.EArc3PDirection.kCCW
            };
            ArcParameter arc = arcParameter;
            if (!ArcHelper.IsAngleOnArc(arc, angle, 1.0))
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
    }
}
