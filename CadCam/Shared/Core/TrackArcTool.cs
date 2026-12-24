using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    internal partial class TrackArcTool : ArcTool
    {
        public TrackArcTool(ArcParameter arcParameter0)
        {
            ShapeParam = new ArcParameter(arcParameter0);
        }

        public static TrackArcTool GetExtensionTrackArc(ArcParameter arcParameter0)
        {
            return Smethod0(CommonEnums.TrackingTypes.ExtentionTracking, arcParameter0, bool_0: false, bool_1: true);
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
                    CommonEnums.eDrawingColorType.TrackLineColor);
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
                neighbourDrawingObjects = ShapeFinder.Smethod20(wPFCadCanvas, neighbourDrawingObjects, mousePoint);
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
                List<ISnapPoint> list2 = [];
                UnitPoint unitPoint = SnapPointHelper.FindIntersectionSnap(canvas, this, list, mousePoint);
                if (unitPoint != UnitPoint.Empty)
                {
                    list2.Add(new IntersectSnapPoint(null, unitPoint));
                }
                _ = list2.RemoveAll(snap => TemporaryTrackSnapPointHelper.HasTrackingPoint(wPFCadCanvas, snap.SnapPoint, this));
                TemporaryTrackPointData? temporaryTrackPointData = TemporaryTrackSnapPointHelper.FindTrackData(wPFCadCanvas, this);
                if (temporaryTrackPointData != null)
                {
                    list2.InsertRange(0, temporaryTrackPointData.TemporaryTrackPoints);
                }
                return list2;
            }
            return [];
        }

        private static TrackArcTool Smethod0(CommonEnums.TrackingTypes trackingTypes_0, ArcParameter arcParameter_0, bool bool_0, bool bool_1)
        {
            ArgumentNullException.ThrowIfNull(arcParameter_0);
            TrackArcTool trackArcTool = new(arcParameter_0)
            {
                IsSelected = bool_0,
                TrackingType = trackingTypes_0
            };
            TrackArcTool trackArcTool2 = trackArcTool;
            if (!bool_1)
            {
                trackArcTool2.SetMouseHover(isTrue: false);
            }
            arcParameter_0.CloneExtraPropertiesTo(trackArcTool2.ArcParam);
            return trackArcTool2;
        }

        private void DrawTracking(CadCanvas? wPFCadCanvas, Action draw)
        {
            if (ShapeParam.HasEmptyPoint || TrackingType != CommonEnums.TrackingTypes.ExtentionTracking)
            {
                return;
            }

            IsVisibleOnCanvas = false;
            SetMouseHover(isTrue: false);
            if (!Method2(wPFCadCanvas))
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
                double double_ = LineHelper.LineAngle(ArcParam.CenterPoint, wPFCadCanvas.MousePoint);
                UnitPoint unitPoint = SnapPointHelper.FindNearestRadialPoint(double_, ArcParam.Radius, ArcParam.CenterPoint, wPFCadCanvas.MousePoint);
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
            double num2 = wPFCadCanvas.ConfigurationSettings.SnapPointSettings.PolarDistance.RoundToSmallPrecision();
            if (num2.GreaterThanInP4(0.0))
            {
                decimal num3 = Convert.ToDecimal(num);
                decimal num4 = Convert.ToDecimal(num2);
                decimal num5 = num3 % num4;
                if (Convert.ToDouble(num5).GreaterThanInP4(0.0))
                {
                    num3 -= num5;
                }
                num = Convert.ToDouble(num3).RoundToSmallPrecision();
            }
            SetMouseHover(isTrue: true);
            draw();
            string uIMessage = CommonFunction.GetUIMessage(CommonEnums.SnapPointType.ExtensionSnapPoint.ToString());
            wPFCadCanvas.ShowTrackingObjectDetails(double.NaN, num, uIMessage);
            IsVisibleOnCanvas = true;
        }

        private bool Method2([NotNullWhen(true)] CadCanvas? wpfcadCanvas_0)
        {
            if (wpfcadCanvas_0 == null)
            {
                return false;
            }
            if (!CircleHelper.IsPointInCircle(ArcParam.CenterPoint, ArcParam.Radius, wpfcadCanvas_0.MousePoint, CommonConstants.ExtensionObjectHitwidth))
            {
                return false;
            }
            double angle = LineHelper.LineAngle(ArcParam.CenterPoint, wpfcadCanvas_0.MousePoint) % 360.0;
            ArcParameter arcParameter = new(ArcParam.CenterPoint, ArcParam.Radius, ReferenceStartAngle % 360.0, ReferenceEndAngle % 360.0)
            {
                Direction = CommonEnums.eArc3PDirection.kCCW
            };
            ArcParameter arc = arcParameter;
            if (!ArcHelper.IsAngleOnArc(arc, angle, 1.0))
            {
                return false;
            }
            if (wpfcadCanvas_0.ViewPort == RectangleF.Empty)
            {
                return false;
            }
            TemporaryTrackPointData? temporaryTrackPointData = TemporaryTrackSnapPointHelper.FindTrackData(wpfcadCanvas_0, this);
            if (temporaryTrackPointData != null)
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
    }
}
