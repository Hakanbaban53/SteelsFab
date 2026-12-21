using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class TrackArcTool : ArcTool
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
            DrawTracking(canvas, () => Display.DrawTrackingPath(target, CanvasContour.DescribeArc(ArcParam).CreateGeometry(),
                CommonEnums.eDrawingColorType.TrackLineColor));
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            if (!IsVisibleOnCanvas)
            {
                return null;
            }
            if (TrackingType == CommonEnums.TrackingTypes.CrossHairTracking)
            {
                return null;
            }
            if (snapPointMode == CommonEnums.SnapPointMode.Calculative && canvas is CadCanvas)
            {
                if (canvas is not CadCanvas wPFCadCanvas)
                {
                    return null;
                }
                ArgumentNullException.ThrowIfNull(snapPointSettings);
                if (!snapPointSettings.IntersectSnapPointEnable)
                {
                    return null;
                }
                List<IDrawObject> list = [];
                IEnumerable<IDrawObject> neighbourDrawingObjects = GetNeighbourDrawingObjects(excludeTargetDrawingObject: true);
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
                UnitPoint unitPoint = SnapPointHelper.Smethod5(canvas, this, list, mousePoint, canvas.CoOrdinateSys.GetHitWidth());
                if (unitPoint != UnitPoint.Empty)
                {
                    list2.Add(new IntersectSnapPoint(null, unitPoint));
                }
                if (list2 != null && list2.Count > 0)
                {
                    for (int i = 0; i < list2.Count; i++)
                    {
                        ISnapPoint snapPoint = list2[i];
                        if (snapPoint != null && TemporaryTrackSnapPointHelper.Smethod5(wPFCadCanvas, snapPoint.SnapPoint, this))
                        {
                            list2.RemoveAt(i);
                            i--;
                        }
                    }
                }
                TemporaryTrackPointData? temporaryTrackPointData = TemporaryTrackSnapPointHelper.smethod_3(wPFCadCanvas, this);
                if (temporaryTrackPointData != null && temporaryTrackPointData.TemporaryTrackPoints != null)
                {
                    list2.InsertRange(0, temporaryTrackPointData.TemporaryTrackPoints);
                }
                return list2;
            }
            return null;
        }

        private static TrackArcTool Smethod0(CommonEnums.TrackingTypes trackingTypes_0, ArcParameter arcParameter_0, bool bool_0, bool bool_1)
        {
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

        private void DrawTracking(ICanvas canvas, Action draw)
        {
            if (ShapeParam.HasEmptyPoint || TrackingType != CommonEnums.TrackingTypes.ExtentionTracking)
            {
                return;
            }

            IsVisibleOnCanvas = false;
            SetMouseHover(isTrue: false);
            CadCanvas? wPFCadCanvas = canvas as CadCanvas;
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
                UnitPoint unitPoint = SnapPointHelper.smethod_9(double_, ArcParam.Radius, ArcParam.CenterPoint, wPFCadCanvas.MousePoint);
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
            TemporaryTrackPointData? temporaryTrackPointData = TemporaryTrackSnapPointHelper.smethod_3(wpfcadCanvas_0, this);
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
    }
}
