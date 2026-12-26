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

        public static void ClearAllTrackingPointsAndObjects(CommonCanvas canvas)
        {
            if (canvas is CadCanvas cadCanvas)
            {
                ClearAllTrackingPointsAndObjects(cadCanvas);
            }
        }

        public static void ClearAllTrackingPointsAndObjects(CadCanvas? canvas)
        {
            if (canvas == null)
            {
                return;
            }
            canvas.TemporaryTrackPointData.Clear();
            if (canvas.DataModel.SnapPointLayer != null)
            {
                canvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(canvas.DataModel.SnapPointLayer.DeleteAll);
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

        internal static void ExtendTrackingLine(RectangleF viewPort, TrackLineTool trackLine, UnitPoint center)
        {
            if (!(viewPort == RectangleF.Empty) && trackLine != null && (RectangleHelper.IsPointInsideRectangle(viewPort, trackLine.LineParam.StartPoint) || RectangleHelper.IsPointInsideRectangle(viewPort, trackLine.LineParam.EndPoint)))
            {
                double angle = trackLine.LineParam.Angle;
                double length = (viewPort.Height > viewPort.Width) ? viewPort.Height : viewPort.Width;
                UnitPoint startPoint = CircleHelper.PointOnCircle(center, length, ConversionHelper.DegressToRadians(angle));
                UnitPoint endPoint = CircleHelper.PointOnCircle(center, length, ConversionHelper.DegressToRadians(angle + 180.0));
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
            List<IDrawObject>? crosshairLines = CreateCrosshairLines(canvas.ViewPort, [180.0, 270.0], canvas.MousePoint, bothDirections: true);
            if (crosshairLines is null)
            {
                return;
            }
            foreach (IDrawObject line in crosshairLines)
            {
                canvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() => canvas.DataModel.AddObject(layer, line));
            }
        }

        internal static void UpdateCrosshairLine(RectangleF viewPort, TrackLineTool trackLine, UnitPoint center, bool extendBothDirections)
        {
            if (!(viewPort == RectangleF.Empty) && trackLine != null)
            {
                double angle = trackLine.LineParam.Angle;
                double length = (viewPort.Height > viewPort.Width) ? viewPort.Height : viewPort.Width;
                List<UnitPoint> ends = GetLineEnds(angle, length, center, extendBothDirections);
                if (ends != null && ends.Count >= 2)
                {
                    trackLine.LineParam.StartPoint = ends.First();
                    trackLine.LineParam.EndPoint = ends.Last();
                }
            }
        }

        public static void ClearCrossHairLines(CadCanvas canvas)
        {
            if (canvas != null && canvas.DataModel.CrossHairLinesLayer != null)
            {
                canvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(canvas.DataModel.CrossHairLinesLayer.DeleteAll);
            }
        }

        private static void ToggleTrackingPoint(CadCanvas cadCanvas, ISnapPoint snap)
        {
            if (cadCanvas.CurrentCommand is not DrawCommand || cadCanvas.DataModel.SnapPointLayer is null)
            {
                return;
            }
            bool removed = false;
            for (int i = 0; i < cadCanvas.TemporaryTrackPointData.Count; i++)
            {
                TemporaryTrackPointData track = cadCanvas.TemporaryTrackPointData[i];
                if (track == null)
                {
                    continue;
                }
                if (track.TemporaryTrackPoints.Count > 0)
                {
                    for (int j = 0; j < track.TemporaryTrackPoints.Count; j++)
                    {
                        ISnapPoint snapPoint = track.TemporaryTrackPoints[j];
                        if (snapPoint != null && snap.SnapPoint.EqualsInPrecision4(snapPoint.SnapPoint))
                        {
                            removed = true;
                            track.TemporaryTrackPoints.RemoveAt(j);
                            break;
                        }
                    }
                }
                if (track.TemporaryTrackPoints.Count != 0)
                {
                    continue;
                }
                cadCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    cadCanvas.DataModel.SnapPointLayer.DeleteObject(track.TrackObject);
                });
                cadCanvas.TemporaryTrackPointData.RemoveAt(i);
                i--;
            }
            if (!removed)
            {
                if (cadCanvas.ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable)
                {
                    AddTrackingLines(cadCanvas, snap);
                }
                if (cadCanvas.ConfigurationSettings.SnapPointSettings.ExtensionSnapPointEnable && snap.Type == CommonEnums.SnapPointType.VertexSnapPoint)
                {
                    AddExtensionTracking(cadCanvas, snap);
                }
            }
        }

        private static void AddTrackingLines(CadCanvas cadCanvas, ISnapPoint snapPoint)
        {
            List<double>? angles = null;
            if (cadCanvas.ConfigurationSettings.SnapPointSettings.TrackOrthogonallyOnly)
            {
                List<double> orthogonal = [0.0, 90.0];
                angles = orthogonal;
            }
            else
            {
                List<double> incrementAngles = cadCanvas.ConfigurationSettings.SnapPointSettings.IncrementAngles;
                if (incrementAngles == null || incrementAngles.Count == 0)
                {
                    return;
                }
                angles = [];
                for (int i = 0; i < incrementAngles.Count; i++)
                {
                    if (incrementAngles[i].EqualsInPrecision4(0.0))
                    {
                        continue;
                    }
                    double count = 360.0 / incrementAngles[i] / 2.0;
                    if (count > 0.0)
                    {
                        double angle = 0.0;
                        for (int j = 0; j < count; j++)
                        {
                            angles.Add(angle);
                            angle += incrementAngles[i];
                        }
                    }
                }
                angles = [.. angles.Distinct()];
            }
            double halfLineWidth = 0.001;
            for (int k = 0; k < cadCanvas.TemporaryTrackPointData.Count; k++)
            {
                TemporaryTrackPointData track = cadCanvas.TemporaryTrackPointData[k];
                if (track == null || track.TrackObject == null || !(track.TrackObject is TrackLineTool { TrackingType: not CommonEnums.TrackingTypes.ExtentionTracking } trackLine) || !LineHelper.IsFloatingPointInLine(trackLine.LineParam, snapPoint.SnapPoint, halfLineWidth))
                {
                    continue;
                }
                track.TemporaryTrackPoints.Add(new TemporaryTrackingSnapPoint(snapPoint.Owner, new UnitPoint(snapPoint.SnapPoint.X, snapPoint.SnapPoint.Y))
                {
                    Text = snapPoint.Text
                });
                double lineAngle = trackLine.LineParam.Angle % 180.0;
                for (int l = 0; l < angles.Count; l++)
                {
                    if (angles[l].EqualsInPrecision(lineAngle, 0.001))
                    {
                        angles.RemoveAt(l);
                        l--;
                    }
                }
            }
            List<IDrawObject>? trackObjects = CreateTrackLines(cadCanvas, angles, snapPoint.SnapPoint);
            if (trackObjects == null || trackObjects.Count == 0)
            {
                return;
            }
            for (int m = 0; m < trackObjects.Count; m++)
            {
                IDrawObject trackObject = trackObjects[m];
                if (trackObject != null)
                {
                    TemporaryTrackPointData newTrack = new()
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
                    TemporaryTrackPointData added = newTrack;
                    cadCanvas.TemporaryTrackPointData.Add(added);
                    cadCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        cadCanvas.DataModel.AddObject(cadCanvas.DataModel.SnapPointLayer, trackObject);
                    });
                }
            }
        }

        private static void AddExtensionTracking(CadCanvas cadCanvas, ISnapPoint snapPoint)
        {
            List<IDrawObject>? hitObjects = ShapeFinder.FilterPointInObject(cadCanvas, cadCanvas.DataModel.ActiveDrawingObjects, snapPoint.SnapPoint);
            if (hitObjects == null || hitObjects.Count == 0)
            {
                return;
            }
            List<Tuple<IDrawObject, bool>> ends = [];
            for (int i = 0; i < hitObjects.Count; i++)
            {
                IDrawObject drawObject = hitObjects[i];
                if (drawObject == null)
                {
                    continue;
                }
                List<IDrawObject>? pieces = ShapeHelper.ExplodeToLines(drawObject);
                if (pieces == null || pieces.Count == 0)
                {
                    continue;
                }
                for (int j = 0; j < pieces.Count; j++)
                {
                    IDrawObject piece = pieces[j];
                    if (piece != null && CanExtend(piece) && !HasArcExtensionTracking(piece, cadCanvas.TemporaryTrackPointData))
                    {
                        if (ShapeHelper.IsStartPoint(piece, snapPoint.SnapPoint))
                        {
                            ends.Add(Tuple.Create(piece, item2: true));
                        }
                        else if (ShapeHelper.IsEndPoint(piece, snapPoint.SnapPoint))
                        {
                            ends.Add(Tuple.Create(piece, item2: false));
                        }
                    }
                }
            }
            if (ends == null || ends.Count == 0)
            {
                return;
            }
            for (int k = 0; k < ends.Count; k++)
            {
                Tuple<IDrawObject, bool> tuple = ends[k];
                if (tuple == null)
                {
                    continue;
                }
                IDrawObject piece = tuple.Item1;
                bool isStart = tuple.Item2;
                IDrawObject? trackObject = CreateExtensionTrack(cadCanvas.ViewPort, piece, isStart);
                if (trackObject != null)
                {
                    TemporaryTrackPointData track = new()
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
                    TemporaryTrackPointData added = track;
                    cadCanvas.TemporaryTrackPointData.Add(added);
                    cadCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        cadCanvas.DataModel.AddObject(cadCanvas.DataModel.SnapPointLayer, trackObject);
                    });
                }
            }
        }

        private static List<IDrawObject>? CreateTrackLines(CadCanvas cadCanvas, List<double> angles, UnitPoint center)
        {
            if (cadCanvas != null && angles != null && angles.Count != 0)
            {
                RectangleF viewPort = cadCanvas.ViewPort;
                if (viewPort == RectangleF.Empty)
                {
                    return null;
                }
                double length = (viewPort.Height > viewPort.Width) ? viewPort.Height : viewPort.Width;
                List<IDrawObject> trackLines = [];
                for (int i = 0; i < angles.Count; i++)
                {
                    UnitPoint start = CircleHelper.PointOnCircle(center, length, ConversionHelper.DegressToRadians(angles[i]));
                    UnitPoint end = CircleHelper.PointOnCircle(center, length, ConversionHelper.DegressToRadians(angles[i] + 180.0));
                    TrackLineTool trackLine = TrackLineTool.GetTrackLine(new LineParameter(start, end));
                    if (trackLine != null)
                    {
                        trackLines.Add(trackLine);
                    }
                }
                return trackLines;
            }
            return null;
        }

        private static List<IDrawObject>? CreateCrosshairLines(RectangleF viewPort, List<double> angles, UnitPoint center, bool bothDirections)
        {
            if (angles != null && angles.Count != 0)
            {
                RectangleF area = viewPort;
                if (area == RectangleF.Empty)
                {
                    return null;
                }
                double length = (area.Height > area.Width) ? area.Height : area.Width;
                List<IDrawObject> trackLines = [];
                for (int i = 0; i < angles.Count; i++)
                {
                    List<UnitPoint> ends = GetLineEnds(angles[i], length, center, bothDirections);
                    if (ends != null && ends.Count >= 2)
                    {
                        UnitPoint start = ends.First();
                        UnitPoint end = ends.Last();
                        TrackLineTool crossHairTrackLine = TrackLineTool.GetCrossHairTrackLine(new LineParameter(start, end));
                        if (crossHairTrackLine != null)
                        {
                            trackLines.Add(crossHairTrackLine);
                        }
                    }
                }
                return trackLines;
            }
            return null;
        }

        private static IDrawObject? CreateExtensionTrack(RectangleF viewPort, IDrawObject? drawObject, bool fromStart)
        {
            if (drawObject == null)
            {
                return null;
            }
            if (SnapPointHelper.GetLineParameter(drawObject) is { } lineParameter)
            {
                RectangleF area = viewPort;
                if (area == RectangleF.Empty)
                {
                    return null;
                }
                double length = (area.Height > area.Width) ? area.Height : area.Width;
                UnitPoint anchor = fromStart ? lineParameter.StartPoint : lineParameter.EndPoint;
                double angle = LineHelper.LineAngle(lineParameter.StartPoint, lineParameter.EndPoint);
                if (fromStart)
                {
                    angle += 180.0;
                }
                UnitPoint end = HitUtil.LineEndpointFloating(anchor, ConversionHelper.DegressToRadians(angle), length, roundToWhole: false);
                return TrackLineTool.GetExtensionTrackLine(new LineParameter(anchor, end));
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
            extensionTrackArc.IsStartPointFixed = !fromStart;
            extensionTrackArc.ReferenceStartAngle = extensionTrackArc.ArcParam.StartAngle;
            extensionTrackArc.ReferenceEndAngle = extensionTrackArc.ArcParam.EndAngle;
            return extensionTrackArc;
        }

        private static List<UnitPoint> GetLineEnds(double angle, double length, UnitPoint center, bool bothDirections)
        {
            UnitPoint start;
            UnitPoint end;
            if (bothDirections)
            {
                start = CircleHelper.PointOnCircle(center, length, ConversionHelper.DegressToRadians(angle));
                end = CircleHelper.PointOnCircle(center, length, ConversionHelper.DegressToRadians(angle + 180.0));
            }
            else
            {
                start = center;
                end = CircleHelper.PointOnCircle(center, length, ConversionHelper.DegressToRadians(angle));
            }
            List<UnitPoint> ends = [start, end];
            return ends;
        }

        private static bool CanExtend(IDrawObject drawObject)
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
