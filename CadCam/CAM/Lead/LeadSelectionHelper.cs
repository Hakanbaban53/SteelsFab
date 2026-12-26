using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LeadSelectionHelper
    {
        public static SelectedLeadPoint? GetLeadPoint(CamCanvas? wpfcamCanvas0, UnitPoint unitPoint)
        {
            return wpfcamCanvas0 is null ? null : GetLeadPoint(wpfcamCanvas0, wpfcamCanvas0.ToolPath, unitPoint);
        }

        public static SelectedLeadPoint? GetLeadPoint(CamCanvas? wpfcamCanvas0, ToolPath toolPath0, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(toolPath0);
            if (wpfcamCanvas0 == null || toolPath0.Count < 2)
            {
                return null;
            }

            foreach (LeadPoint lead in toolPath0)
            {
                if (lead is not { LeadInObject: not null, LeadOutObject: not null })
                {
                    continue;
                }

                SelectedLeadPoint? selection;
                if (GetChildren(lead) is { } children)
                {
                    selection = FindChildLeadGeometry(wpfcamCanvas0, toolPath0, lead, children, unitPoint);
                }
                else if (lead is MarkingShapeLeadPoint)
                {
                    selection = HitsDrawing(lead, wpfcamCanvas0, unitPoint)
                        ? CreateSelection(toolPath0, lead, leadOut: false) : null;
                }
                else
                {
                    bool hitLeadIn = HitsPiercingHole(lead, unitPoint) || lead.RequireLeadInObject().PointInObject(wpfcamCanvas0, unitPoint);
                    selection = hitLeadIn || lead.RequireLeadOutObject().PointInObject(wpfcamCanvas0, unitPoint)
                        ? CreateSelection(toolPath0, lead, leadOut: !hitLeadIn) : null;
                }

                if (selection != null)
                {
                    return selection;
                }
            }

            return null;
        }

        public static SelectedLeadPoint? GetLeadPointBasedOnLeadDrawingObjects(CamCanvas? wpfcamCanvas0, UnitPoint unitPoint)
        {
            return wpfcamCanvas0 is null ? null : GetLeadPointBasedOnLeadDrawingObjects(wpfcamCanvas0, wpfcamCanvas0.ToolPath, unitPoint);
        }

        public static SelectedLeadPoint? GetLeadPointBasedOnLeadDrawingObjects(CamCanvas? wpfcamCanvas0, ToolPath toolPath0, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(toolPath0);
            return wpfcamCanvas0 != null && toolPath0.Count >= 2
                ? FindDrawingGeometry(wpfcamCanvas0, toolPath0, unitPoint, skipOrigin: true) : null;
        }

        public static SelectedLeadPoint? GetLeadPointBasedOnPiercingHole(CamCanvas? wpfcamCanvas0, UnitPoint unitPoint)
        {
            return wpfcamCanvas0 is null ? null : GetLeadPointBasedOnPiercingHole(wpfcamCanvas0, wpfcamCanvas0.ToolPath, unitPoint);
        }

        public static SelectedLeadPoint? GetLeadPointBasedOnPiercingHole(CamCanvas? wpfcamCanvas0, ToolPath toolPath0, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(toolPath0);
            if (wpfcamCanvas0 == null || toolPath0.Count < 2)
            {
                return null;
            }

            foreach (LeadPoint lead in toolPath0)
            {
                if (lead is null or OriginLeadPoint)
                {
                    continue;
                }

                if (GetChildren(lead) is { } children)
                {
                    for (int index = 0; index < children.Count; index++)
                    {
                        if (HitsPiercingHole(children[index], unitPoint)
                            && CreateSelection(toolPath0, lead, leadOut: false, index) is { } selection)
                        {
                            return selection;
                        }
                    }
                }
                else if (HitsPiercingHole(lead, unitPoint))
                {
                    return CreateSelection(toolPath0, lead, leadOut: false);
                }
            }

            return null;
        }

        internal static ShapeFinder.ShapeHit? GetSelectedContour(SelectedLeadPoint? selection, UnitPoint point)
        {
            if (selection?.LeadPoint is not { OriginalDrawObject: CloseShapeTool contour, CamShape: { } part } lead)
            {
                return null;
            }

            IDrawObject geometry = contour;
            IDrawObject? sideContour = null;
            BevelCuttingType type = BevelCuttingType.Side;
            if (lead is BevelCloseShapeLeadPoint bevel)
            {
                type = selection.Type;
                sideContour = bevel.OriginalSideCloseShape;
            }
            else if (lead is LastCutCloseShapeLeadPoint lastCut && selection.ChildLeadPoint is { } child)
            {
                type = child.Type;
                geometry = type switch
                {
                    BevelCuttingType.Top => contour.TopBevelCloseShape ?? contour,
                    BevelCuttingType.Bottom => contour.BottomBevelCloseShape ?? contour,
                    BevelCuttingType.Side => contour,
                    _ => contour
                };
                sideContour = lastCut.OriginalSideCloseShape;
            }

            return new ShapeFinder.ShapeHit(geometry, point, part, 0, !contour.IsOuterShape, type, sideContour);
        }

        public static SelectedLeadPoint? ConvertLeadPointToSelectedLeadPoint(SelectedLeadPoint? selectedLeadPoint0, LeadPoint leadPoint, ToolPath toolPath0, CamCanvas wpfcamCanvas0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(toolPath0);
            if (selectedLeadPoint0 == null)
            {
                return null;
            }

            if (GetChildren(leadPoint) is not { } children
                || !MatchesParentType(selectedLeadPoint0.OriginalLeadPoint, leadPoint))
            {
                return CreateSelection(toolPath0, leadPoint, selectedLeadPoint0.IsLeadOutSelected);
            }

            if (selectedLeadPoint0.ChildLeadPoint is not { } edited)
            {
                return null;
            }

            bool matchBevelEdge = leadPoint is BevelCloseShapeLeadPoint bevel && HasSeparateBevelEdges(bevel);
            if (leadPoint is BevelCloseShapeLeadPoint
                && (selectedLeadPoint0.LeadPoint is not BevelCloseShapeLeadPoint sourceBevel
                    || matchBevelEdge != HasSeparateBevelEdges(sourceBevel)))
            {
                return null;
            }

            for (int index = 0; index < children.Count; index++)
            {
                if (children[index] is not { } candidate)
                {
                    continue;
                }

                bool matches = leadPoint switch
                {
                    BevelCloseShapeLeadPoint => !matchBevelEdge || LeadHelper.AreOnSameEdges(edited, candidate),
                    LastCutCloseShapeLeadPoint => edited is LastCutEdgeLeadPoint oldEdge && candidate is LastCutEdgeLeadPoint newEdge
                        && oldEdge.Type == newEdge.Type && oldEdge.HasLastCut == newEdge.HasLastCut,
                    AutoOrderedCommonCutCloseShapeLeadPoint { IsSliceCut: true } => ShapeHelper.SharesAnyFamily(
                        edited.OriginalDrawObject as CloseShapeTool, candidate.OriginalDrawObject as CloseShapeTool),
                    AutoOrderedCommonCutCloseShapeLeadPoint => LeadHelper.AreOnSameEdges(edited, candidate),
                    _ => MatchesSegment(selectedLeadPoint0, leadPoint, edited, candidate, wpfcamCanvas0)
                };
                if (matches)
                {
                    return CreateSelection(toolPath0, leadPoint, selectedLeadPoint0.IsLeadOutSelected, index);
                }
            }

            return null;
        }

        private static bool MatchesParentType(LeadPoint source, LeadPoint target)
        {
            return (source, target) is (BevelCloseShapeLeadPoint, BevelCloseShapeLeadPoint)
                or (LastCutCloseShapeLeadPoint, LastCutCloseShapeLeadPoint)
                or (MicroJointCloseShapeLeadPoint, MicroJointCloseShapeLeadPoint)
                or (CutEdgeNotCutEdgeCloseShapeLeadPoint, CutEdgeNotCutEdgeCloseShapeLeadPoint)
                or (AutoOrderedCommonCutCloseShapeLeadPoint, AutoOrderedCommonCutCloseShapeLeadPoint);
        }

        private static bool MatchesSegment(SelectedLeadPoint selection, LeadPoint target, LeadPoint editedChild, LeadPoint candidate, CamCanvas canvas)
        {
            return editedChild.OriginalDrawObject is CloseShapeTool contour && selection.OriginalChildLeadPoint is { } originalChild
                && (contour.IsOuterShape
                    ? LeadHelper.TryFindMatchingLeadOnMirroredPart(editedChild, candidate, originalChild.LeadInPoint, canvas)
                    : selection.OriginalLeadPoint.OriginalDrawObject is CloseShapeTool sourceContour
                        && target.OriginalDrawObject is CloseShapeTool targetContour
                        && LeadHelper.TryFindMatchingLeadOnContour(candidate, sourceContour, targetContour, originalChild.LeadInPoint, canvas));
        }

        public static SelectedLeadPoint? FindLeadPointBasedOnLeadPointOnly(CamCanvas wpfcamCanvas0, ToolPath toolPath0, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(toolPath0);
            return FindDrawingGeometry(wpfcamCanvas0, toolPath0, unitPoint, skipOrigin: false);
        }

        public static LeadPoint? FindBevelCloseShapeLeadpointBasedOnMousepoint(CamCanvas wpfcamCanvas0, BevelCuttingType bevelCuttingType0, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            foreach (LeadPoint lead in wpfcamCanvas0.ToolPath)
            {
                if (lead is BevelCloseShapeLeadPoint { OriginalDrawObject: CloseShapeTool contour } && lead.Type == bevelCuttingType0
                    && contour.CloseShapeParam.DrawingObjects.Any(edge => edge.PointInObject(wpfcamCanvas0, unitPoint)))
                {
                    return lead;
                }
            }

            return null;
        }

        private static SelectedLeadPoint? FindDrawingGeometry(CamCanvas canvas, ToolPath toolPath, UnitPoint point, bool skipOrigin)
        {
            foreach (LeadPoint lead in toolPath)
            {
                if (lead == null || (skipOrigin && lead is OriginLeadPoint))
                {
                    continue;
                }

                if (GetChildren(lead) is { } children)
                {
                    for (int index = 0; index < children.Count; index++)
                    {
                        if (children[index] is { } child && HitsDrawing(child, canvas, point)
                            && CreateSelection(toolPath, lead, leadOut: false, index) is { } selection)
                        {
                            return selection;
                        }
                    }
                }
                else if (HitsDrawing(lead, canvas, point))
                {
                    return CreateSelection(toolPath, lead, leadOut: false);
                }
            }

            return null;
        }

        private static SelectedLeadPoint? FindChildLeadGeometry(CamCanvas canvas, ToolPath path, LeadPoint parent,
            IReadOnlyList<LeadPoint> children, UnitPoint point)
        {
            if (parent is AutoOrderedCommonCutCloseShapeLeadPoint
                && parent.DrawObjects.Any(edge => edge.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint))
            {
                return null;
            }

            for (int index = 0; index < children.Count; index++)
            {
                if (children[index] is not { } child)
                {
                    continue;
                }

                if (HitsPiercingHole(child, point) || child.LeadInObject?.PointInObject(canvas, point) == true)
                {
                    return CreateSelection(path, parent, leadOut: false, index);
                }

                if (child.LeadOutObject?.PointInObject(canvas, point) != true)
                {
                    continue;
                }

                if (parent is MicroJointCloseShapeLeadPoint && !canvas.ConfigurationSettings.UseManualLeadInLeadOutSettings)
                {
                    return null;
                }
                if (parent is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    double length = ShapeHelper.GetShapeLength(child.LeadOutObject);
                    if (length == -1.0 || length.EqualsInPrecision4(0.0))
                    {
                        return null;
                    }
                }

                return CreateSelection(path, parent, leadOut: true, index);
            }

            return null;
        }

        private static bool HitsDrawing(LeadPoint lead, CamCanvas canvas, UnitPoint point)
        {
            return lead.DrawObjects?.Any(edge => edge?.PointInObject(canvas, point) == true) == true;
        }

        private static bool HitsPiercingHole(LeadPoint? lead, UnitPoint point)
        {
            return lead != null && CircleHelper.IsPointInsideCircle(lead.PiercingHoleCenterPoint, lead.PiercingHoleRadius, point);
        }

        private static IReadOnlyList<LeadPoint>? GetChildren(LeadPoint lead)
        {
            return lead switch
            {
                BevelCloseShapeLeadPoint bevel => bevel.BevelLeadPoints ?? [],
                LastCutCloseShapeLeadPoint lastCut => lastCut.LastCutEdgeLeadPoints ?? [],
                MicroJointCloseShapeLeadPoint microJoint => microJoint.MicroJointLeadPoints ?? [],
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdge => cutEdge.CutEdgeNotCutEdgeLeadPoints ?? [],
                AutoOrderedCommonCutCloseShapeLeadPoint commonCut => commonCut.AutoOrderedCommonCutLeadPoints ?? [],
                _ => null
            };
        }

        internal static SelectedLeadPoint? CreateSelection(ToolPath path, LeadPoint original, bool leadOut, int? childIndex = null)
        {
            LeadPoint edited = (LeadPoint)original.Clone();
            SelectedLeadPoint selection = new()
            {
                OriginalLeadPoint = original,
                LeadPoint = edited,
                LeadPointIndex = path.IndexOf(original),
                IsLeadOutSelected = leadOut,
                Type = edited.Type,
                IsOuterCloseShapeLead = original.OriginalDrawObject is CloseShapeTool { IsOuterShape: true }
            };
            if (childIndex is int index)
            {
                if (index < 0 || GetChildren(original) is not { } originalChildren || index >= originalChildren.Count
                    || GetChildren(edited) is not { } editedChildren || editedChildren.Count != originalChildren.Count
                    || originalChildren[index] is not { } child || editedChildren[index] is not { } childDraft)
                {
                    return null;
                }

                selection.OriginalChildLeadPoint = child;
                selection.ChildLeadPoint = childDraft;
                selection.ChildLeadPointIndex = index;
                selection.IsOuterCloseShapeLead |= original is AutoOrderedCommonCutCloseShapeLeadPoint;
                selection.LeadObject = leadOut ? childDraft.LeadOutObject : childDraft.LeadInObject;
            }
            else
            {
                selection.LeadObject = leadOut ? edited.LeadOutObject : edited.LeadInObject;
            }

            return selection;
        }

        private static bool HasSeparateBevelEdges(BevelCloseShapeLeadPoint lead)
        {
            return BevelShapeHelper.IsBevelAppliedOnEdges(lead.OriginalSideCloseShape)
                || BevelShapeHelper.IsBevelExistOnEdgesOnly(lead.OriginalSideCloseShape, lead.Type)
                || lead.BevelLeadPoints.Count > 1;
        }

        /// <summary>Where <paramref name="point"/> is for each of the four configured part rotations.</summary>
        internal static (UnitPoint First, UnitPoint Second, UnitPoint Third, UnitPoint Fourth) GetPointPerRotation(Configuration configuration,
            UnitPoint center, UnitPoint point, double rotationAngle, int rotation, out double baseRotation)
        {
            double[] rotations = [configuration.FirstRotation, configuration.SecondRotation, configuration.ThirdRotation, configuration.FourthRotation];
            if (rotationAngle != 0.0)
            {
                baseRotation = rotationAngle;
                return (Turn(rotations[0] - rotationAngle), Turn(rotations[1] - rotationAngle), Turn(rotations[2] - rotationAngle), Turn(rotations[3] - rotationAngle));
            }
            // Rotation 0 and 1 both mean the first one; the point given stays as it is for the rotation the part has.
            int current = rotation == 0 ? 0 : rotation - 1;
            if (current is < 0 or > 3)
            {
                baseRotation = 0.0;
                return (UnitPoint.Empty, UnitPoint.Empty, UnitPoint.Empty, UnitPoint.Empty);
            }
            baseRotation = rotations[current];
            return (TurnFromCurrent(0), TurnFromCurrent(1), TurnFromCurrent(2), TurnFromCurrent(3));

            UnitPoint Turn(double angle)
            {
                return PointHelper.GetRotatedPoint(point, center, angle);
            }

            UnitPoint TurnFromCurrent(int index)
            {
                return index == current ? point : Turn(rotations[index] - rotations[current]);
            }
        }
    }
}
