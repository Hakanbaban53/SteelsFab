using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class CopyAsArrayHelper
    {

        private static void MoveContour(CloseShapeTool closeShape, UnitPoint offset)
        {
            closeShape.MoveShape(offset, isOffsetIncluded: true);
            closeShape.UpdateMeasurementsAndLocation();
            closeShape.BottomBevelCloseShape?.UpdateMeasurementsAndLocation();
        }

        /// <summary>Spacing of an array whose parts keep the full part distance from their neighbours' outlines.</summary>
        public static SizeF GetSizeForCopyAsArray(IEnumerable<CAMShapeTool> ienumerable0, Action? action0 = null)
        {
            double distance = Configuration.GetConfiguration().DistanceBetweenShapes;
            return MeasureArray(ienumerable0, action0, distance, offsetBothRows: false, singleTurnedRow: false, refreshAfterTurn: false, margin: 0.0);
        }

        /// <summary>Spacing where the two compared copies are both grown by half of the part distance.</summary>
        public static SizeF GetSizeForCopyAsArrayCommand(IEnumerable<CAMShapeTool> ienumerable0, Action? action0 = null)
        {
            double offset = (Configuration.GetConfiguration().DistanceBetweenShapes / 2.0) - (0.1 * CommonConstants.MMScan);
            return MeasureArray(ienumerable0, action0, offset, offsetBothRows: true, singleTurnedRow: false, refreshAfterTurn: true, margin: 0.2);
        }

        /// <summary>Spacing measured with a single turned part instead of a column of them.</summary>
        public static SizeF GetSizeForCopyAsArraySingleRow(IEnumerable<CAMShapeTool> ienumerable0, Action? action0 = null)
        {
            double offset = Configuration.GetConfiguration().DistanceBetweenShapes - (0.1 * CommonConstants.MMScan);
            return MeasureArray(ienumerable0, action0, offset, offsetBothRows: false, singleTurnedRow: true, refreshAfterTurn: true, margin: 0.2);
        }

        /// <summary>
        /// Slides a copy of the parts up to the originals to get the row step, then does the same with the
        /// parts turned by 90 degrees to get the column step.
        /// </summary>
        private static SizeF MeasureArray(IEnumerable<CAMShapeTool> parts, Action? progress, double offset, bool offsetBothRows,
            bool singleTurnedRow, bool refreshAfterTurn, double margin)
        {
            ArgumentNullException.ThrowIfNull(parts);
            double verticalScanDistance = Configuration.GetConfiguration().VerticalScanDistance;
            List<CloseShapeTool> originals = [.. parts.Select(part => part.CAMShapeParam.RequireClosedShapeOuterLayer())];
            bool hasBottomBevel = originals.Any(contour => BevelShapeHelper.HasBevelCloseShape(contour, BevelCuttingType.Bottom));

            CloseShapeTool Grow(CAMShapeTool part)
            {
                progress?.Invoke();
                CAMShapeTool copy = (CAMShapeTool)part.Clone();
                CloseShapeTool grown = copy.OffsetPart(offset, isOuterOnly: true)
                    ?? throw new InvalidOperationException("The part offset could not be created.");
                if (hasBottomBevel && part.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape != null)
                {
                    BevelOffset.OffsetBevelCloseShape(grown, BevelCuttingType.Bottom, offset, isInsideOffset: false);
                }
                return grown;
            }

            List<CloseShapeTool> moving = [.. parts.Select(Grow)];
            List<CloseShapeTool> still = originals;
            if (offsetBothRows)
            {
                still = moving;
                moving = [.. still.Select(contour => (CloseShapeTool)contour.Clone())];
            }
            RectangleF stillBounds = GetBounds(still, hasBottomBevel);
            UnitPoint start = new(0.0, stillBounds.Bottom - GetBounds(moving, hasBottomBevel).Top);
            double rowStep = SlideAgainst(still, moving, start, hasBottomBevel, verticalScanDistance, progress);

            int count = singleTurnedRow ? 1 : Convert.ToInt32(Math.Ceiling(stillBounds.Height / rowStep));
            List<CAMShapeTool> column = [];
            List<CloseShapeTool> turned = [];
            for (int i = 0; i < count; i++)
            {
                progress?.Invoke();
                UnitPoint step = new(0.0, rowStep * i);
                if (offsetBothRows)
                {
                    List<CloseShapeTool> copies = [.. still.Select(contour => (CloseShapeTool)contour.Clone())];
                    copies.ForEach(contour => MoveContour(contour, step));
                    // Only the last copy is kept here, unlike the column of parts below.
                    turned = copies;
                }
                else
                {
                    List<CAMShapeTool> copies = [.. parts.Select(part => (CAMShapeTool)part.Clone())];
                    copies.ForEach(part => MoveContour(part.CAMShapeParam.RequireClosedShapeOuterLayer(), step));
                    column.AddRange(copies);
                }
            }
            if (!offsetBothRows)
            {
                turned = [.. column.Select(part => part.CAMShapeParam.RequireClosedShapeOuterLayer())];
            }

            UnitPoint center = RectangleHelper.RectangleCenterPoint(GetBounds(turned, hasBottomBevel));
            turned.ForEach(contour =>
            {
                progress?.Invoke();
                contour.RotateShape(90.0, center);
                if (refreshAfterTurn)
                {
                    contour.ForceUpdate();
                }
                if (hasBottomBevel && contour.BottomBevelCloseShape != null)
                {
                    contour.BottomBevelCloseShape.RotateShape(90.0, center);
                    if (refreshAfterTurn)
                    {
                        contour.BottomBevelCloseShape.ForceUpdate();
                    }
                }
            });

            List<CloseShapeTool> neighbours = offsetBothRows
                ? [.. turned.Select(contour =>
                {
                    progress?.Invoke();
                    return (CloseShapeTool)contour.Clone();
                })]
                : [.. column.Select(Grow)];
            double columnStep = SlideAgainst(turned, neighbours, new UnitPoint(0.0, GetBounds(turned, hasBottomBevel).Height),
                hasBottomBevel, verticalScanDistance, progress);
            return new SizeF(columnStep + margin, rowStep + margin);
        }

        /// <summary>
        /// Moves <paramref name="moving"/> by <paramref name="start"/>, then down until it meets
        /// <paramref name="still"/>, and returns the distance between the two centres.
        /// </summary>
        private static double SlideAgainst(List<CloseShapeTool> still, List<CloseShapeTool> moving, UnitPoint start,
            bool hasBottomBevel, double verticalScanDistance, Action? progress)
        {
            RectangleF stillBounds = GetBounds(still, hasBottomBevel);
            RectangleF movingBounds = GetBounds(moving, hasBottomBevel);
            moving.ForEach(contour => MoveContour(contour, start));
            movingBounds.Y = stillBounds.Bottom;

            List<UnitPoint> points = [.. still.SelectMany(contour => contour.PolylinePoints)];
            if (hasBottomBevel)
            {
                foreach (CloseShapeTool contour in still)
                {
                    if (contour.BottomBevelCloseShape != null)
                    {
                        points.AddRange(contour.BottomBevelCloseShape.PolylinePoints);
                    }
                }
            }
            List<double> levels = [.. points.Select(point => point.YWhole).Distinct().OrderByDescending(level => level)];
            bool collided = false;
            for (int i = 0; i < levels.Count; i++)
            {
                progress?.Invoke();
                double drop = movingBounds.Top - levels[i];
                if (drop < 1.0)
                {
                    continue;
                }
                UnitPoint down = new(0.0, 0.0 - drop);
                moving.ForEach(contour => MoveContour(contour, down));
                movingBounds.Y -= drop;
                if (ShapeIntersectionRemovalHelper.IsShapeIntersectionForCopyAsArray(still, moving))
                {
                    PushApart(still, moving, verticalScanDistance, hasBottomBevel);
                    collided = true;
                    break;
                }
                levels.RemoveRange(0, i + 1);
                i = -1;
            }
            double distance = RectangleHelper.RectangleCenterPoint(GetBounds(moving, hasBottomBevel)).YWhole
                - RectangleHelper.RectangleCenterPoint(stillBounds).YWhole;
            return collided ? distance - verticalScanDistance : distance;
        }

        private static void PushApart(List<CloseShapeTool> still, List<CloseShapeTool> moving, double verticalScanDistance, bool hasBottomBevel)
        {
            double moved = PushApartOutlines(still, moving, verticalScanDistance);
            if (hasBottomBevel)
            {
                List<CloseShapeTool> stillBevels = [.. from contour in still
                                               where contour.BottomBevelCloseShape != null
                                               select contour.BottomBevelCloseShape];
                List<CloseShapeTool> movingBevels = [.. from contour in moving
                                             where contour.BottomBevelCloseShape != null
                                             select contour.BottomBevelCloseShape];
                if (moved > 0.0)
                {
                    MoveUp(movingBevels, moved, verticalScanDistance);
                }
                moved = PushApartOutlines(still, movingBevels, verticalScanDistance);
                if (moved > 0.0)
                {
                    MoveUp(moving, moved, verticalScanDistance);
                }
                moved = PushApartOutlines(stillBevels, moving, verticalScanDistance);
                if (moved > 0.0)
                {
                    MoveUp(movingBevels, moved, verticalScanDistance);
                }
                moved = PushApartOutlines(stillBevels, movingBevels, verticalScanDistance);
                if (moved > 0.0)
                {
                    MoveUp(moving, moved, verticalScanDistance);
                }
            }
        }

        private static double PushApartOutlines(List<CloseShapeTool> still, List<CloseShapeTool> moving, double verticalScanDistance)
        {
            double moved = 0.0;
            for (int i = 0; i < moving.Count; i++)
            {
                CloseShapeTool movingContour = moving[i];
                for (int j = 0; j < still.Count; j++)
                {
                    CloseShapeTool stillContour = still[j];
                    ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(stillContour, movingContour);
                    if (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                    {
                        while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                        {
                            MoveUp(moving, shapeIntersectionResult.VerticalDistance, verticalScanDistance);
                            moved += (shapeIntersectionResult.VerticalDistance < verticalScanDistance) ? verticalScanDistance : shapeIntersectionResult.VerticalDistance;
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(stillContour, movingContour);
                        }
                        i = -1;
                    }
                }
            }
            return moved;
        }

        private static void MoveUp(List<CloseShapeTool> contours, double distance, double verticalScanDistance)
        {
            double step = (distance < verticalScanDistance) ? verticalScanDistance : distance;
            contours.ForEach(contour =>
            {
                contour.MoveShape(new UnitPoint(0.0, step));
                contour.UpdateMeasurementsAndLocation();
            });
        }

        private static RectangleF GetBounds(List<CloseShapeTool> contours, bool hasBottomBevel)
        {
            RectangleF bounds = contours[0].CurrentLocation;
            for (int i = 1; i < contours.Count; i++)
            {
                bounds = RectangleF.Union(bounds, contours[i].CurrentLocation);
            }
            if (hasBottomBevel)
            {
                for (int j = 0; j < contours.Count; j++)
                {
                    if (contours[j].BottomBevelCloseShape is { } bevelContour)
                    {
                        bounds = RectangleF.Union(bounds, bevelContour.CurrentLocation);
                    }
                }
            }
            return bounds;
        }
    }
}
