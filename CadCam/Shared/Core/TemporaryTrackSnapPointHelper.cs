using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAD.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class TemporaryTrackSnapPointHelper
    {
        internal static void ToggleTemporaryTrackingForDrawing(CommonCanvas canvas)
        {
            if (canvas is CadCanvas cadCanvas && cadCanvas.CurrentCommand is DrawCommand)
            {
                ToggleTemporaryTracking(cadCanvas);
            }
        }

        public static void ToggleTemporaryTracking(CadCanvas? canvas)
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

        internal static void ToggleTrackingAtCursor(CommonCanvas canvas, ISnapPoint? snap, UnitPoint cursor)
        {
            if (canvas is CadCanvas cadCanvas && snap != null && snap.SnapPoint != UnitPoint.Empty &&
                cursor != UnitPoint.Empty && snap.SnapPoint.EqualsInPrecision4(cursor))
            {
                ToggleTrackingPoint(cadCanvas, snap);
                cadCanvas.DoInvalidate();
            }
        }

        internal static void ToggleTrackingForSnap(CommonCanvas canvas, ISnapPoint? snap)
        {
            if (canvas is CadCanvas cadCanvas && snap != null && snap.SnapPoint != UnitPoint.Empty &&
                snap.Type is not CommonEnums.SnapPointType.GridSnapPoint and not CommonEnums.SnapPointType.OriginSnapPoint)
            {
                ToggleTrackingPoint(cadCanvas, snap);
            }
        }

        public static void ClearAllTrackingPointsAndObjects(CommonCanvas wpfcommonCanvas0)
        {
            if (wpfcommonCanvas0 is CadCanvas wpfcadCanvas_)
            {
                ClearAllTrackingPointsAndObjects(wpfcadCanvas_);
            }
        }

        public static void ClearAllTrackingPointsAndObjects(CadCanvas? wpfcadCanvas0)
        {
            if (wpfcadCanvas0 == null)
            {
                return;
            }
            wpfcadCanvas0.TemporaryTrackPointData.Clear();
            if (wpfcadCanvas0.DataModel.SnapPointLayer != null)
            {
                wpfcadCanvas0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(wpfcadCanvas0.DataModel.SnapPointLayer.DeleteAll);
            }
        }

        public static void ClearTemporaryTrackingPointsAndObjects(CadCanvas? canvas)
        {
            if (canvas is null)
            {
                return;
            }

            for (int i = canvas.TemporaryTrackPointData.Count - 1; i >= 0; i--)
            {
                TemporaryTrackPointData track = canvas.TemporaryTrackPointData[i];
                for (int j = track.TemporaryTrackPoints.Count - 1; j >= 0; j--)
                {
                    if (track.TemporaryTrackPoints[j].Type == CommonEnums.SnapPointType.TemporaryTrackSnapPoint)
                    {
                        track.TemporaryTrackPoints.RemoveAt(j);
                    }
                }
                if (track.TemporaryTrackPoints.Count == 0)
                {
                    canvas.TemporaryTrackPointData.RemoveAt(i);
                }
            }

            if (canvas.DataModel.SnapPointLayer is not { } layer)
            {
                return;
            }
            canvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                foreach (IDrawObject drawing in layer.Objects.ToList())
                {
                    if ((drawing is not TrackLineTool line || line.TrackingType == CommonEnums.TrackingTypes.TemporaryTracking) &&
                        (drawing is not TrackArcTool arc || arc.TrackingType == CommonEnums.TrackingTypes.TemporaryTracking))
                    {
                        layer.DeleteObject(drawing);
                    }
                }
            });
        }

        internal static TemporaryTrackPointData? FindTrackData(CadCanvas? canvas, IDrawObject? drawing)
        {
            return drawing is null ? null : canvas?.TemporaryTrackPointData.FirstOrDefault(track => track.TrackObject == drawing);
        }

        internal static void ExtendTrackingLine(RectangleF rectangleF, TrackLineTool trackLine, UnitPoint unitPoint)
        {
            if (!(rectangleF == RectangleF.Empty) && trackLine != null && (RectangleHelper.IsPointInsideRectangle(rectangleF, trackLine.LineParam.StartPoint) || RectangleHelper.IsPointInsideRectangle(rectangleF, trackLine.LineParam.EndPoint)))
            {
                double angle = trackLine.LineParam.Angle;
                double double_ = (rectangleF.Height > rectangleF.Width) ? rectangleF.Height : rectangleF.Width;
                UnitPoint startPoint = CircleHelper.PointOnCircle(unitPoint, double_, ConversionHelper.DegressToRadians(angle));
                UnitPoint endPoint = CircleHelper.PointOnCircle(unitPoint, double_, ConversionHelper.DegressToRadians(angle + 180.0));
                trackLine.LineParam.StartPoint = startPoint;
                trackLine.LineParam.EndPoint = endPoint;
            }
        }

        internal static bool HasTrackingPoint(CadCanvas? canvas, UnitPoint point, IDrawObject? drawing = null)
        {
            if (canvas is null)
            {
                return false;
            }
            foreach (TemporaryTrackPointData track in canvas.TemporaryTrackPointData)
            {
                if ((drawing != null && track.TrackObject != drawing) || track.TemporaryTrackPoints.Count == 0)
                {
                    continue;
                }
                if (track.TemporaryTrackPoints.Any(snap => point.EqualsInPrecision4(snap.SnapPoint)))
                {
                    return true;
                }
                if (drawing != null)
                {
                    break;
                }
            }
            return false;
        }

        internal static List<UnitPoint>? GetProjectedTrackingPoints(CommonCanvas canvas, bool hoveredOnly)
        {
            if (canvas is not CadCanvas cadCanvas)
            {
                return null;
            }
            List<UnitPoint> points = [];
            bool hasMatchingTrack = false;
            foreach (TemporaryTrackPointData track in cadCanvas.TemporaryTrackPointData)
            {
                if (hoveredOnly && !track.TrackObject.IsMouseHover)
                {
                    continue;
                }
                hasMatchingTrack = true;
                UnitPoint point = track.PointOnTrackObject;
                if (!point.IsEmpty && !point.IsNull)
                {
                    points.Add(point);
                }
            }
            return hasMatchingTrack ? points : null;
        }

        internal static void ClearProjectedTrackingPoints(CommonCanvas canvas)
        {
            if (canvas is CadCanvas cadCanvas)
            {
                foreach (TemporaryTrackPointData track in cadCanvas.TemporaryTrackPointData)
                {
                    track.PointOnTrackObject = UnitPoint.Empty;
                }
            }
        }

        internal static void ToggleAutomaticAcquisitionForDrawing(CommonCanvas canvas)
        {
            if (canvas is CadCanvas cadCanvas && cadCanvas.CurrentCommand is DrawCommand)
            {
                SnapPointSettings settings = cadCanvas.ConfigurationSettings.SnapPointSettings;
                settings.IsAcquisitionModeAutomatic = !settings.IsAcquisitionModeAutomatic;
                Configuration.Save(cadCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
            }
        }

        public static void InitializeCursorCrossHairLines(CadCanvas? canvas)
        {
            if (canvas?.DataModel?.CrossHairLinesLayer is not { } layer ||
                !canvas.ConfigurationSettings.IsCrossHairLinesVisible || layer.Objects.Any())
            {
                return;
            }
            canvas.UpdateViewPort();
            List<IDrawObject>? crosshairLines = Smethod14(canvas.ViewPort, [180.0, 270.0], canvas.MousePoint, bool_0: true);
            if (crosshairLines is null)
            {
                return;
            }
            foreach (IDrawObject line in crosshairLines)
            {
                canvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() => canvas.DataModel.AddObject(layer, line));
            }
        }

        internal static void UpdateCrosshairLine(RectangleF rectangleF, TrackLineTool trackLine, UnitPoint unitPoint, bool extendBothDirections)
        {
            if (!(rectangleF == RectangleF.Empty) && trackLine != null)
            {
                double angle = trackLine.LineParam.Angle;
                double double_ = (rectangleF.Height > rectangleF.Width) ? rectangleF.Height : rectangleF.Width;
                List<UnitPoint> list = Smethod16(angle, double_, unitPoint, extendBothDirections);
                if (list != null && list.Count >= 2)
                {
                    trackLine.LineParam.StartPoint = list.First();
                    trackLine.LineParam.EndPoint = list.Last();
                }
            }
        }

        public static void ClearCrossHairLines(CadCanvas wpfcadCanvas0)
        {
            if (wpfcadCanvas0 != null && wpfcadCanvas0.DataModel.CrossHairLinesLayer != null)
            {
                wpfcadCanvas0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(wpfcadCanvas0.DataModel.CrossHairLinesLayer.DeleteAll);
            }
        }

        private static void ToggleTrackingPoint(CadCanvas cadCanvas, ISnapPoint snap)
        {
            if (cadCanvas.CurrentCommand is not DrawCommand || cadCanvas.DataModel.SnapPointLayer is null)
            {
                return;
            }
            bool flag = false;
            for (int i = 0; i < cadCanvas.TemporaryTrackPointData.Count; i++)
            {
                TemporaryTrackPointData temporaryTrackPointData = cadCanvas.TemporaryTrackPointData[i];
                if (temporaryTrackPointData == null)
                {
                    continue;
                }
                if (temporaryTrackPointData.TemporaryTrackPoints.Count > 0)
                {
                    for (int j = 0; j < temporaryTrackPointData.TemporaryTrackPoints.Count; j++)
                    {
                        ISnapPoint snapPoint = temporaryTrackPointData.TemporaryTrackPoints[j];
                        if (snapPoint != null && snap.SnapPoint.EqualsInPrecision4(snapPoint.SnapPoint))
                        {
                            flag = true;
                            temporaryTrackPointData.TemporaryTrackPoints.RemoveAt(j);
                            break;
                        }
                    }
                }
                if (temporaryTrackPointData.TemporaryTrackPoints.Count != 0)
                {
                    continue;
                }
                cadCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    cadCanvas.DataModel.SnapPointLayer.DeleteObject(temporaryTrackPointData.TrackObject);
                });
                cadCanvas.TemporaryTrackPointData.RemoveAt(i);
                i--;
            }
            if (!flag)
            {
                if (cadCanvas.ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable)
                {
                    Smethod11(cadCanvas, snap);
                }
                if (cadCanvas.ConfigurationSettings.SnapPointSettings.ExtensionSnapPointEnable && snap.Type == CommonEnums.SnapPointType.VertexSnapPoint)
                {
                    Smethod12(cadCanvas, snap);
                }
            }
        }

        private static void Smethod11(CadCanvas cadCanvas, ISnapPoint snapPoint)
        {
            List<double>? list = null;
            if (cadCanvas.ConfigurationSettings.SnapPointSettings.TrackOrthogonallyOnly)
            {
                List<double> list2 = [0.0, 90.0];
                list = list2;
            }
            else
            {
                List<double> incrementAngles = cadCanvas.ConfigurationSettings.SnapPointSettings.IncrementAngles;
                if (incrementAngles == null || incrementAngles.Count == 0)
                {
                    return;
                }
                list = [];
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
                list = [.. list.Distinct()];
            }
            double halfLineWidth = 0.001;
            for (int k = 0; k < cadCanvas.TemporaryTrackPointData.Count; k++)
            {
                TemporaryTrackPointData temporaryTrackPointData = cadCanvas.TemporaryTrackPointData[k];
                if (temporaryTrackPointData == null || temporaryTrackPointData.TrackObject == null || !(temporaryTrackPointData.TrackObject is TrackLineTool { TrackingType: not CommonEnums.TrackingTypes.ExtentionTracking } trackLineTool) || !LineHelper.IsFloatingPointInLine(trackLineTool.LineParam, snapPoint.SnapPoint, halfLineWidth))
                {
                    continue;
                }
                temporaryTrackPointData.TemporaryTrackPoints.Add(new TemporaryTrackingSnapPoint(snapPoint.Owner, new UnitPoint(snapPoint.SnapPoint.X, snapPoint.SnapPoint.Y))
                {
                    Text = snapPoint.Text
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
            List<IDrawObject>? drawObjects = Smethod13(cadCanvas, list, snapPoint.SnapPoint);
            if (drawObjects == null || drawObjects.Count == 0)
            {
                return;
            }
            for (int m = 0; m < drawObjects.Count; m++)
            {
                IDrawObject trackObject = drawObjects[m];
                if (trackObject != null)
                {
                    TemporaryTrackPointData temporaryTrackPointData2 = new()
                    {
                        TrackObject = trackObject,
                        TemporaryTrackPoints =
                        {
                            new TemporaryTrackingSnapPoint(snapPoint.Owner, new UnitPoint(snapPoint.SnapPoint.X, snapPoint.SnapPoint.Y))
                            {
                                Text = snapPoint.Text
                            }
                        }
                    };
                    TemporaryTrackPointData item = temporaryTrackPointData2;
                    cadCanvas.TemporaryTrackPointData.Add(item);
                    cadCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        cadCanvas.DataModel.AddObject(cadCanvas.DataModel.SnapPointLayer, trackObject);
                    });
                }
            }
        }

        private static void Smethod12(CadCanvas cadCanvas, ISnapPoint snapPoint)
        {
            List<IDrawObject>? list = ShapeFinder.FilterPointInObject(cadCanvas, cadCanvas.DataModel.ActiveDrawingObjects, snapPoint.SnapPoint);
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<Tuple<IDrawObject, bool>> list2 = [];
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                if (drawObject == null)
                {
                    continue;
                }
                List<IDrawObject>? drawObjects = ShapeHelper.ExplodeToLines(drawObject);
                if (drawObjects == null || drawObjects.Count == 0)
                {
                    continue;
                }
                for (int j = 0; j < drawObjects.Count; j++)
                {
                    IDrawObject otherDrawObject = drawObjects[j];
                    if (otherDrawObject != null && Smethod18(otherDrawObject) && !HasArcExtensionTracking(otherDrawObject, cadCanvas.TemporaryTrackPointData))
                    {
                        if (ShapeHelper.IsStartPoint(otherDrawObject, snapPoint.SnapPoint))
                        {
                            list2.Add(Tuple.Create(otherDrawObject, item2: true));
                        }
                        else if (ShapeHelper.IsEndPoint(otherDrawObject, snapPoint.SnapPoint))
                        {
                            list2.Add(Tuple.Create(otherDrawObject, item2: false));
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
                IDrawObject? trackObject = Smethod15(cadCanvas.ViewPort, item, item2);
                if (trackObject != null)
                {
                    TemporaryTrackPointData temporaryTrackPointData = new()
                    {
                        TrackObject = trackObject,
                        TemporaryTrackPoints =
                        {
                            new TemporaryTrackingSnapPoint(snapPoint.Owner, new UnitPoint(snapPoint.SnapPoint.X, snapPoint.SnapPoint.Y), CommonEnums.SnapPointType.ExtensionSnapPoint)
                            {
                                Text = snapPoint.Text
                            }
                        }
                    };
                    TemporaryTrackPointData otherTemporaryTrackPointData = temporaryTrackPointData;
                    cadCanvas.TemporaryTrackPointData.Add(otherTemporaryTrackPointData);
                    cadCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        cadCanvas.DataModel.AddObject(cadCanvas.DataModel.SnapPointLayer, trackObject);
                    });
                }
            }
        }

        private static List<IDrawObject>? Smethod13(CadCanvas cadCanvas, List<double> list_0, UnitPoint unitPoint)
        {
            if (cadCanvas != null && list_0 != null && list_0.Count != 0)
            {
                RectangleF viewPort = cadCanvas.ViewPort;
                if (viewPort == RectangleF.Empty)
                {
                    return null;
                }
                double double_ = (viewPort.Height > viewPort.Width) ? viewPort.Height : viewPort.Width;
                List<IDrawObject> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    UnitPoint p = CircleHelper.PointOnCircle(unitPoint, double_, ConversionHelper.DegressToRadians(list_0[i]));
                    UnitPoint p2 = CircleHelper.PointOnCircle(unitPoint, double_, ConversionHelper.DegressToRadians(list_0[i] + 180.0));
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

        private static List<IDrawObject>? Smethod14(RectangleF viewPort, List<double> list_0, UnitPoint unitPoint, bool bool_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                RectangleF rectangleF = viewPort;
                if (rectangleF == RectangleF.Empty)
                {
                    return null;
                }
                double double_ = (rectangleF.Height > rectangleF.Width) ? rectangleF.Height : rectangleF.Width;
                List<IDrawObject> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    List<UnitPoint> unitPoints = Smethod16(list_0[i], double_, unitPoint, bool_0);
                    if (unitPoints != null && unitPoints.Count >= 2)
                    {
                        UnitPoint p = unitPoints.First();
                        UnitPoint p2 = unitPoints.Last();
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

        private static IDrawObject? Smethod15(RectangleF viewPort, IDrawObject? drawObject, bool bool_0)
        {
            if (drawObject == null)
            {
                return null;
            }
            if (SnapPointHelper.GetLineParameter(drawObject) is { } lineParameter)
            {
                RectangleF rectangleF = viewPort;
                if (rectangleF == RectangleF.Empty)
                {
                    return null;
                }
                double double_ = (rectangleF.Height > rectangleF.Width) ? rectangleF.Height : rectangleF.Width;
                UnitPoint unitPoint = bool_0 ? lineParameter.StartPoint : lineParameter.EndPoint;
                double num = LineHelper.LineAngle(lineParameter.StartPoint, lineParameter.EndPoint);
                if (bool_0)
                {
                    num += 180.0;
                }
                UnitPoint p = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(num), double_, roundToWhole: false);
                return TrackLineTool.GetExtensionTrackLine(new LineParameter(unitPoint, p));
            }
            ArcParameter? extension = drawObject.ShapeParam switch
            {
                Arc3Parameter arc => new ArcParameter(arc.CenterPoint, arc.Radius, arc.P3, arc.P1, CommonEnums.EArc3PDirection.kCCW),
                ArcParameter arc => new ArcParameter(arc.CenterPoint, arc.Radius, arc.EndPoint, arc.StartPoint, CommonEnums.EArc3PDirection.kCCW),
                _ => null
            };
            if (extension is null)
            {
                return null;
            }
            TrackArcTool extensionTrackArc = TrackArcTool.GetExtensionTrackArc(extension);
            extensionTrackArc.IsStartPointFixed = !bool_0;
            extensionTrackArc.ReferenceStartAngle = extensionTrackArc.ArcParam.StartAngle;
            extensionTrackArc.ReferenceEndAngle = extensionTrackArc.ArcParam.EndAngle;
            return extensionTrackArc;
        }

        private static List<UnitPoint> Smethod16(double angle, double double_1, UnitPoint unitPoint, bool bool_0)
        {
            UnitPoint empty;
            UnitPoint empty2;
            if (bool_0)
            {
                empty = CircleHelper.PointOnCircle(unitPoint, double_1, ConversionHelper.DegressToRadians(angle));
                empty2 = CircleHelper.PointOnCircle(unitPoint, double_1, ConversionHelper.DegressToRadians(angle + 180.0));
            }
            else
            {
                empty = unitPoint;
                empty2 = CircleHelper.PointOnCircle(unitPoint, double_1, ConversionHelper.DegressToRadians(angle));
            }
            List<UnitPoint> list = [empty, empty2];
            return list;
        }

        private static bool Smethod18(IDrawObject drawObject)
        {
            return drawObject.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon;
        }

        private static bool HasArcExtensionTracking(IDrawObject drawing, IReadOnlyList<TemporaryTrackPointData> tracks)
        {
            return drawing.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 &&
                tracks.Any(track => track.TemporaryTrackPoints.Any(snap =>
                    snap.Type == CommonEnums.SnapPointType.ExtensionSnapPoint && snap.Owner == drawing));
        }

    }
}
