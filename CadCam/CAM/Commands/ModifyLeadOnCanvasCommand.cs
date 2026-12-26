using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.CommonCut;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ModifyLeadOnCanvasCommand : BaseCommand
    {
        private SelectedLeadPoint? MSelectedLeadPoint { get; set; }

        private CommonEnums.ApplyOperationMode MApplyOperationMode { get; set; }

        private bool selectingScope;

        public ModifyLeadOnCanvasCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public ModifyLeadOnCanvasCommand(CommonEnums.ApplyOperationMode applyOperationMode)
        {
            MApplyOperationMode = applyOperationMode;
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            await HandlePointer(mousePoint, commandSenderType).ConfigureAwait(true);
        }

        public override async void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            await HandlePointer(mousePoint, commandSenderType).ConfigureAwait(true);
        }

        internal async Task HandlePointer(UnitPoint point, CommandEnums.CommandSenderType sender)
        {
            if (!CanExecute() || CurrentCanvas is not CamCanvas canvas || selectingScope)
            {
                return;
            }

            MousePoint = point;
            switch (sender)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    await EditAtPointer(canvas).ConfigureAwait(true);
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    PreviewAtPointer(canvas);
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseUp:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
            CurrentCanvas.DoInvalidate();
        }

        public override void Cancel()
        {
            if (CurrentCanvas is CamCanvas canvas && MSelectedLeadPoint is { } selection)
            {
                RestorePreview(canvas, selection);
            }

            MSelectedLeadPoint = null;
            CurrentOperationStatus = CommandEnums.CommandStatus.ModifyLeadCommandStartSelection;
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_APPLICATION_ON_THE_WINDOW"));
        }

        private static bool ValidateModifiedLead(LeadPoint lead, bool innerContour, bool leadOut)
        {
            return innerContour || lead is LastCutCloseShapeLeadPoint or LastCutEdgeLeadPoint
                || LeadHelper.CheckLeadPointInsideCanvasForModifyLead(lead, leadOut
                    ? CommonEnums.CheckLeadPointValidation.LeadOutOnly : CommonEnums.CheckLeadPointValidation.LeadInOnly);
        }

        private async Task EditAtPointer(CamCanvas canvas)
        {
            if (CurrentOperationStatus == CommandEnums.CommandStatus.ModifyLeadCommandStartSelection)
            {
                MSelectedLeadPoint = LeadSelectionHelper.GetLeadPoint(canvas, MousePoint);
                if (MSelectedLeadPoint is { } candidate && CanModifyLead(candidate.OriginalLeadPoint)
                    && (candidate.OriginalLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint || !candidate.IsLeadOutSelected
                        || !ShapeHelper.GetShapeLength(candidate.RequireOriginalChildLeadPoint().LeadOutObject).EqualsInPrecision4(0.0)))
                {
                    CurrentOperationStatus = CommandEnums.CommandStatus.ModifyLeadCommandStartEdit;
                }

                return;
            }

            if (CurrentOperationStatus != CommandEnums.CommandStatus.ModifyLeadCommandStartEdit
                || MSelectedLeadPoint is not { } selection)
            {
                return;
            }

            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            ToolPath toolPath = canvas.ToolPath;
            CommonEnums.ApplyOperationMode mode;
            selectingScope = true;
            try
            {
                mode = await canvas.SelectPartScope(MApplyOperationMode).ConfigureAwait(true);
            }
            finally
            {
                selectingScope = false;
            }

            if (!ReferenceEquals(MSelectedLeadPoint, selection) || !ReferenceEquals(canvas.ToolPath, toolPath)
                || !HasCurrentLead(toolPath, selection))
            {
                return;
            }

            MSelectedLeadPoint = null;
            CurrentOperationStatus = CommandEnums.CommandStatus.ModifyLeadCommandStartSelection;
            if (mode == CommonEnums.ApplyOperationMode.Cancel)
            {
                RestorePreview(canvas, selection);
                return;
            }

            SetApplyScope(mode);
            LeadHelper.SetLeadValidationParameters();
            UndoRedoBuffer undo = canvas.DataModel.UndoRedoBuffer;
            undo.StartNewCommandBunch();
            try
            {
                if (IsModifiedLeadValid(canvas, selection)
                    && mode is CommonEnums.ApplyOperationMode.SamePositionParts or CommonEnums.ApplyOperationMode.AllIdenticalParts)
                {
                    bool samePosition = mode == CommonEnums.ApplyOperationMode.SamePositionParts;
                    if (selection.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint { IsSliceCut: true })
                    {
                        ModifyCommonCutLeads(canvas, selection, samePosition);
                    }
                    else
                    {
                        _ = ModifyContourLeads(canvas, selection, samePosition);
                    }
                }
            }
            finally
            {
                undo.CompleteCommandBunch();
            }

            canvas.DoInvalidate();
            LeadHelper.ShowLeadDistortionWarning();
            CAxisHelper.ShowInvalidCAxisWarningMessage(canvas);
        }

        private static bool HasCurrentLead(ToolPath toolPath, SelectedLeadPoint selection)
        {
            int index = selection.LeadPointIndex;
            return index >= 0 && index < toolPath.Count
                && (ReferenceEquals(toolPath[index], selection.OriginalLeadPoint)
                    || ReferenceEquals(toolPath[index], selection.LeadPoint));
        }

        private void PreviewAtPointer(CamCanvas canvas)
        {
            if (CurrentOperationStatus == CommandEnums.CommandStatus.ModifyLeadCommandStartEdit
                && MSelectedLeadPoint is { } selection && HasCurrentLead(canvas.ToolPath, selection))
            {
                MoveLeadGeometry(selection, MousePoint);
                canvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    canvas.ToolPath[selection.LeadPointIndex] = selection.LeadPoint;
                });
            }
        }

        private void MoveLeadGeometry(SelectedLeadPoint selection, UnitPoint point)
        {
            IDrawObject? geometry = selection.LeadObject;
            if (geometry is not (LineTool or ArcTool) || geometry.ShapeParam.Points.Length == 0)
            {
                return;
            }

            bool leadOut = selection.IsLeadOutSelected;
            double angleDelta = 0;
            if (geometry is ArcTool arc)
            {
                geometry.PointToEdit = leadOut ? 3 : 2;
                geometry.OnMouseMove(CurrentCanvas, point);
                ArcParameter arcParam = arc.ArcParam;
                UnitPoint fixedPoint = leadOut ? arcParam.StartPoint : arcParam.EndPoint;
                double radius = PointHelper.Distance(arcParam.CenterPoint, point).RoundToSmallPrecision();
                double fixedAngle = leadOut ? arcParam.StartAngle : arcParam.EndAngle;
                UnitPoint onCircle = CircleHelper.PointOnCircle(arcParam.CenterPoint, radius, ConversionHelper.DegressToRadians(fixedAngle));
                UnitPoint center = new(arcParam.CenterPoint.XWhole + (fixedPoint.XWhole - onCircle.XWhole),
                    arcParam.CenterPoint.YWhole + (fixedPoint.YWhole - onCircle.YWhole));
                radius = PointHelper.Distance(center, fixedPoint).RoundToSmallPrecision();
                double movingAngle = LineHelper.LineAngle(center, point);
                UnitPoint movingPoint = CircleHelper.PointOnCircleAtAngle(center, radius, movingAngle);
                ArcParameter replacement = leadOut
                    ? new ArcParameter(center, radius, fixedPoint, movingPoint, arcParam.Direction)
                    : new ArcParameter(center, radius, movingPoint, fixedPoint, arcParam.Direction);
                ShapeHelper.AssignExistingBevelParameter(arcParam, replacement);
                geometry.ShapeParam = replacement;
            }
            else
            {
                if (leadOut)
                {
                    geometry.PointToEdit = geometry.ShapeParam.Points.Length - 1;
                }
                double originalAngle = geometry is LineTool line ? line.LineParam.Angle : 0;
                geometry.OnMouseMove(CurrentCanvas, point);
                if (geometry is LineTool editedLine)
                {
                    angleDelta = originalAngle - editedLine.LineParam.Angle;
                }
            }

            LeadPoint edited = LeadHelper.IsChildLeadContainer(selection.OriginalLeadPoint) ? selection.RequireChildLeadPoint() : selection.LeadPoint;
            if (leadOut)
            {
                edited.LeadOutObject = geometry;
            }
            else
            {
                edited.LeadInObject = geometry;
                UpdatePiercingHole(edited, CurrentCanvas.ConfigurationSettings);
            }
            AdjustBevelAngles(edited.Type, geometry, angleDelta, !leadOut);
            edited.IsModified = true;
        }

        private bool CopyToMatchingLead(CamCanvas canvas, SelectedLeadPoint selection, LeadPoint target)
        {
            LeadPoint original = selection.OriginalLeadPoint;
            LeadPoint editedChild = selection.RequireChildLeadPoint();
            bool leadIn = !selection.IsLeadOutSelected;
            switch (original)
            {
                case BevelCloseShapeLeadPoint:
                    if (target is BevelCloseShapeLeadPoint bevel && selection.LeadPoint is BevelCloseShapeLeadPoint editedBevel)
                    {
                        bool matchEdge = HasBevelledEdges(bevel);
                        if (matchEdge == HasBevelledEdges(editedBevel))
                        {
                            foreach (BevelLeadPoint edge in bevel.BevelLeadPoints)
                            {
                                if (!matchEdge || LeadHelper.AreOnSameEdges(editedChild, edge))
                                {
                                    return TransferLeadGeometry(leadIn, selection.RequireOriginalChildLeadPoint(), editedChild, edge);
                                }
                            }
                        }
                    }
                    break;

                case LastCutCloseShapeLeadPoint:
                    if (target is LastCutCloseShapeLeadPoint lastCut && editedChild is LastCutEdgeLeadPoint editedLastCut)
                    {
                        foreach (LastCutEdgeLeadPoint edge in lastCut.LastCutEdgeLeadPoints)
                        {
                            if (editedLastCut.Type == edge.Type && editedLastCut.HasLastCut == edge.HasLastCut)
                            {
                                return TransferLeadGeometry(leadIn, selection.RequireOriginalChildLeadPoint(), editedLastCut, edge);
                            }
                        }
                    }
                    break;

                case AutoOrderedCommonCutCloseShapeLeadPoint:
                    if (target is AutoOrderedCommonCutCloseShapeLeadPoint commonCut && editedChild is AutoOrderedCommonCutLeadPoint editedCommonCut)
                    {
                        foreach (AutoOrderedCommonCutLeadPoint edge in commonCut.AutoOrderedCommonCutLeadPoints)
                        {
                            if (editedCommonCut.IsOuterLead == edge.IsOuterLead && (LeadHelper.AreOnSameEdges(editedCommonCut, edge)
                                || ShapeHelper.SharesAnyFamily(editedCommonCut.OriginalDrawObject as CloseShapeTool, edge.OriginalDrawObject as CloseShapeTool)))
                            {
                                return TransferLeadGeometry(leadIn, selection.RequireOriginalChildLeadPoint(), editedCommonCut, edge);
                            }
                        }
                    }
                    break;

                case MicroJointCloseShapeLeadPoint:
                    return target is MicroJointCloseShapeLeadPoint microJoint
                        && CopyToMatchingSegment(canvas, selection, microJoint, microJoint.MicroJointLeadPoints);

                case CutEdgeNotCutEdgeCloseShapeLeadPoint:
                    return target is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdge
                        && CopyToMatchingSegment(canvas, selection, cutEdge, cutEdge.CutEdgeNotCutEdgeLeadPoints);

                default:
                    return TransferLeadGeometry(leadIn, original, selection.LeadPoint, target);
            }

            return false;
        }

        private bool CopyToMatchingSegment(CamCanvas canvas, SelectedLeadPoint selection, LeadPoint target, IEnumerable<LeadPoint> edges)
        {
            if (selection.ChildLeadPoint is not { OriginalDrawObject: CloseShapeTool contour })
            {
                return false;
            }

            UnitPoint start = selection.RequireOriginalChildLeadPoint().LeadInPoint;
            foreach (LeadPoint edge in edges)
            {
                bool matches = contour.IsOuterShape
                    ? LeadHelper.TryFindMatchingLeadOnMirroredPart(selection.ChildLeadPoint, edge, start, canvas)
                    : selection.OriginalLeadPoint.OriginalDrawObject is CloseShapeTool originalContour
                        && target.OriginalDrawObject is CloseShapeTool targetContour
                        && LeadHelper.TryFindMatchingLeadOnContour(edge, originalContour, targetContour, start, canvas);
                if (matches)
                {
                    return TransferLeadGeometry(!selection.IsLeadOutSelected, selection.RequireOriginalChildLeadPoint(), selection.ChildLeadPoint, edge);
                }
            }

            return false;
        }

        internal bool TransferLeadGeometry(bool leadIn, LeadPoint original, LeadPoint edited, LeadPoint target)
        {
            IDrawObject source = leadIn ? edited.RequireLeadInObject() : edited.RequireLeadOutObject();
            IDrawObject destination = leadIn ? target.RequireLeadInObject() : target.RequireLeadOutObject();
            IDrawObject result;
            double angleDelta = 0;
            switch (source, destination)
            {
                case (LineTool editedLine, LineTool targetLine) when (leadIn ? original.LeadInObject : original.LeadOutObject) is LineTool originalLine:
                    LineTool line = (LineTool)ShapeHelper.CloneDrawingObjectWithSameId(targetLine);
                    angleDelta = originalLine.LineParam.Angle - editedLine.LineParam.Angle;
                    double angle = targetLine.LineParam.Angle - angleDelta;
                    if (leadIn)
                    {
                        line.LineParam.StartPoint = HitUtil.LineEndpointFloating(line.LineParam.EndPoint,
                            ConversionHelper.DegressToRadians(angle + 180), editedLine.LineParam.Length, roundToWhole: false);
                    }
                    else
                    {
                        line.LineParam.EndPoint = HitUtil.LineEndpointFloating(line.LineParam.StartPoint,
                            ConversionHelper.DegressToRadians(angle), editedLine.LineParam.Length, roundToWhole: false);
                    }
                    result = line;
                    break;

                case (ArcTool editedArc, ArcTool targetArc):
                    ArcTool arc = (ArcTool)ShapeHelper.CloneDrawingObjectWithSameId(targetArc);
                    ArcParameter arcParam = arc.ArcParam;
                    (UnitPoint arcCenter, UnitPoint arcStart, UnitPoint arcEnd) = TransferCircularLead(leadIn, arcParam.CenterPoint,
                        leadIn ? arcParam.EndPoint : arcParam.StartPoint, leadIn ? arcParam.EndAngle : arcParam.StartAngle,
                        editedArc.ArcParam.Radius, editedArc.ArcParam.SweepAngle);
                    arc.ShapeParam = new ArcParameter(arcCenter, editedArc.ArcParam.Radius, arcStart, arcEnd, arcParam.Direction);
                    result = arc;
                    break;

                default:
                    return false;
            }

            if (result is ArcTool)
            {
                result.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(destination.ShapeParam.Bevel);
            }

            if (leadIn)
            {
                target.LeadInObject = result;
            }
            else
            {
                target.LeadOutObject = result;
            }

            AdjustBevelAngles(target.Type, result, angleDelta, leadIn: true);
            if (result is LineTool)
            {
                CAxisHelper.UpdateCAxisAngles(target);
            }
            if (leadIn)
            {
                UpdatePiercingHole(target, CurrentCanvas.ConfigurationSettings);
            }
            target.IsModified = true;
            return true;
        }

        private static (UnitPoint Center, UnitPoint Start, UnitPoint End) TransferCircularLead(bool leadIn,
            UnitPoint targetCenter, UnitPoint fixedPoint, double fixedAngle, double radius, double sweep)
        {
            UnitPoint radialPoint = CircleHelper.PointOnCircle(targetCenter, radius, ConversionHelper.DegressToRadians(fixedAngle));
            UnitPoint center = new(targetCenter.XWhole + (fixedPoint.XWhole - radialPoint.XWhole),
                targetCenter.YWhole + (fixedPoint.YWhole - radialPoint.YWhole));
            double angle = leadIn ? fixedAngle - sweep : fixedAngle + sweep;
            UnitPoint movingPoint = CircleHelper.PointOnCircle(center, radius, ConversionHelper.DegressToRadians(angle));
            return leadIn ? (center, movingPoint, fixedPoint) : (center, fixedPoint, movingPoint);
        }

        private bool ModifyContourLeads(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint, bool samePosition)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            List<CloseShapeTool>? otherCloseShapes = selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject is CloseShapeTool contour
                ? ShapeHelper.GetOtherInnerContours(camShape, contour, selectedLeadPoint.Type) : null;
            bool flag = ModifyLeadsOfContours(camCanvas, toolPath, otherCloseShapes, selectedLeadPoint);
            HashSet<CAMShapeTool> updatedParts = [];
            foreach (LeadPoint item in toolPath.ToList())
            {
                if (ReferenceEquals(item, selectedLeadPoint) || !CanSelectLead(selectedLeadPoint, item, samePosition))
                {
                    continue;
                }
                if (updatedParts.Add(item.RequireCamShape()))
                {
                    item.RequireCamShape().UpdateMeasurementsAndLocation();
                }
                int leadIndex = toolPath.IndexOf(item);
                if (!leadIndex.Equals(-1))
                {
                    if (item.Clone() is not LeadPoint leadPoint || !CopyToMatchingLead(camCanvas, selectedLeadPoint, leadPoint))
                    {
                        continue;
                    }
                    _ = ValidateLinkedLead(camCanvas, item, leadPoint, leadIndex, selectedLeadPoint);
                    List<CloseShapeTool>? closeShapes = otherCloseShapes == null ? null : ShapeHelper.ApplyRotationToInnerContours(item.RequireCamShape(), otherCloseShapes, selectedLeadPoint.Type);
                    _ = ModifyLeadsOfContours(camCanvas, toolPath, closeShapes, selectedLeadPoint);
                    ShapeHelper.ResetRotationAngles(closeShapes);
                }
                flag = true;
            }
            ShapeHelper.ResetRotationAngles(otherCloseShapes);
            return flag;
        }

        private void ModifyCommonCutLeads(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint, bool samePosition)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            List<AutoOrderedCommonCutCloseShapeLeadPoint> source = [.. from otherAutoOrderedCommonCutCloseShapeLeadPoint in toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()
                                                                    where otherAutoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut
                                                                    select otherAutoOrderedCommonCutCloseShapeLeadPoint];
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list = [.. from secondAutoOrderedCommonCutCloseShapeLeadPoint in source
                                                                        group secondAutoOrderedCommonCutCloseShapeLeadPoint by secondAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CommoncutGroupId into item
                                                                        select item.ToList()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> camShapes = [.. camCanvas.GetCamShapes()];
            if (selectedLeadPoint.OriginalLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint original
                || selectedLeadPoint.LeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint
                || selectedLeadPoint.ChildLeadPoint is not AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
            {
                return;
            }
            if (!autoOrderedCommonCutLeadPoint.IsOuterLead)
            {
                List<Tuple<AutoOrderedCommonCutLeadPoint, int>> pairs = [];
                for (int num = 0; num < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; num++)
                {
                    AutoOrderedCommonCutLeadPoint otherAutoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num];
                    if (otherAutoOrderedCommonCutLeadPoint != null && otherAutoOrderedCommonCutLeadPoint != autoOrderedCommonCutLeadPoint && otherAutoOrderedCommonCutLeadPoint.IsOuterLead == autoOrderedCommonCutLeadPoint.IsOuterLead)
                    {
                        CloseShapeTool? closeShapeTool = otherAutoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                        closeShapeTool ??= otherAutoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (closeShapeTool != null && ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, otherAutoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool))
                        {
                            pairs.Add(Tuple.Create(otherAutoOrderedCommonCutLeadPoint, num));
                        }
                    }
                }
                if (pairs != null && pairs.Count > 0)
                {
                    _ = ApplySliceLeadEdits(selectedLeadPoint.IsLeadOutSelected, selectedLeadPoint.LeadPointIndex, camCanvas, original, autoOrderedCommonCutCloseShapeLeadPoint, selectedLeadPoint.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, pairs, toolPath, camShapes);
                }
            }
            for (int index = 0; index < list.Count; index++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> autoOrderedCommonCutCloseShapeLeadPoints = list[index];
                if (autoOrderedCommonCutCloseShapeLeadPoints == null || autoOrderedCommonCutCloseShapeLeadPoints.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? thirdAutoOrderedCommonCutCloseShapeLeadPoint = autoOrderedCommonCutCloseShapeLeadPoints.FirstOrDefault();
                if (thirdAutoOrderedCommonCutCloseShapeLeadPoint == null || camShape.CommoncutGroupId == thirdAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CommoncutGroupId || (thirdAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().UniqueID != camShape.UniqueID && thirdAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().Id != camShape.Id && Convert.ToString(thirdAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)))
                {
                    continue;
                }
                int autoOrderedCommonCutCloseShapeLeadPoint2Index = toolPath.IndexOf(thirdAutoOrderedCommonCutCloseShapeLeadPoint);
                if (autoOrderedCommonCutCloseShapeLeadPoint2Index < 0 || (samePosition && !ShapeHelper.HasSameRotation(camShape, thirdAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape())) || thirdAutoOrderedCommonCutCloseShapeLeadPoint.Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint fourthAutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    continue;
                }
                fourthAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().UpdateMeasurementsAndLocation();
                List<Tuple<AutoOrderedCommonCutLeadPoint, int>> pendingLeads = [];
                for (int leadIndex = 0; leadIndex < fourthAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; leadIndex++)
                {
                    AutoOrderedCommonCutLeadPoint secondAutoOrderedCommonCutLeadPoint = fourthAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[leadIndex];
                    if (secondAutoOrderedCommonCutLeadPoint != null && autoOrderedCommonCutLeadPoint.IsOuterLead == secondAutoOrderedCommonCutLeadPoint.IsOuterLead)
                    {
                        CloseShapeTool? closeShape = secondAutoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                        closeShape ??= secondAutoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (closeShape != null && ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, secondAutoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool))
                        {
                            pendingLeads.Add(Tuple.Create(secondAutoOrderedCommonCutLeadPoint, leadIndex));
                        }
                    }
                }
                if (pendingLeads != null && pendingLeads.Count != 0)
                {
                    _ = ApplySliceLeadEdits(selectedLeadPoint.IsLeadOutSelected, autoOrderedCommonCutCloseShapeLeadPoint2Index, camCanvas, thirdAutoOrderedCommonCutCloseShapeLeadPoint, fourthAutoOrderedCommonCutCloseShapeLeadPoint, selectedLeadPoint.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, pendingLeads, toolPath, camShapes);
                }
            }
        }

        internal bool ApplySliceLeadEdits(bool isLeadOutSelected, int index, CamCanvas camCanvas, AutoOrderedCommonCutCloseShapeLeadPoint firstAutoOrderedCommonCutCloseShapeLeadPoint, AutoOrderedCommonCutCloseShapeLeadPoint secondAutoOrderedCommonCutCloseShapeLeadPoint, LeadPoint? leadPoint, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint, List<Tuple<AutoOrderedCommonCutLeadPoint, int>> pairs, ToolPath toolPath, List<CAMShapeTool> camShapes)
        {
            if (secondAutoOrderedCommonCutCloseShapeLeadPoint != null && leadPoint != null && autoOrderedCommonCutLeadPoint != null && pairs != null)
            {
                bool flag = false;
                int num = 0;
                while (true)
                {
                    if (num < pairs.Count)
                    {
                        int item = pairs[num].Item2;
                        AutoOrderedCommonCutLeadPoint target = pairs[num].Item1;
                        if (TransferLeadGeometry(!isLeadOutSelected, leadPoint, autoOrderedCommonCutLeadPoint, target))
                        {
                            Tuple<bool, bool> tuple = LeadHelper.ValidateEditedCommonCutLead(isLeadOutSelected, secondAutoOrderedCommonCutCloseShapeLeadPoint, target, camShapes, ref flag);
                            if (!tuple.Item1 || !tuple.Item2)
                            {
                                break;
                            }
                            secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.RemoveAt(item);
                            secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Insert(item, target);
                            num++;
                            continue;
                        }
                        return false;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        toolPath[index] = firstAutoOrderedCommonCutCloseShapeLeadPoint;
                    });
                    toolPath[index] = secondAutoOrderedCommonCutCloseShapeLeadPoint;
                    return true;
                }
                return false;
            }
            return false;
        }

        private bool ModifyLeadsOfContours(CamCanvas camCanvas, ToolPath toolPath, List<CloseShapeTool>? closeShapes, SelectedLeadPoint selectedLeadPoint)
        {
            bool result = false;
            if (closeShapes != null && closeShapes.Count != 0)
            {
                for (int i = 0; i < closeShapes.Count; i++)
                {
                    CloseShapeTool closeShapeTool = closeShapes[i];
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool.Id, selectedLeadPoint.Type);
                    if (leadPoint != null && LeadHelper.GetLeadPointType(selectedLeadPoint.OriginalLeadPoint) == LeadHelper.GetLeadPointType(leadPoint))
                    {
                        int leadIndex = toolPath.IndexOf(leadPoint);
                        if (leadPoint.Clone() is LeadPoint target && CopyToMatchingLead(camCanvas, selectedLeadPoint, target))
                        {
                            _ = ValidateLinkedLead(camCanvas, leadPoint, target, leadIndex, selectedLeadPoint);
                            result = true;
                        }
                    }
                }
                return result;
            }
            return result;
        }

        private static void AdjustBevelAngles(BevelCuttingType type, IDrawObject geometry, double angleDelta, bool leadIn)
        {
            if (type == BevelCuttingType.Side || geometry.ShapeParam.Bevel is not { } bevel)
            {
                return;
            }

            if (geometry is LineTool)
            {
                bevel.CAxisStartAngle -= angleDelta;
                bevel.CAxisEndAngle -= angleDelta;
                return;
            }

            double? sweep = geometry switch
            {
                ArcTool arc => arc.ArcParam.SweepAngle,
                _ => null
            };
            if (sweep is double angle)
            {
                if (leadIn)
                {
                    bevel.CAxisStartAngle = bevel.CAxisEndAngle - angle;
                }
                else
                {
                    bevel.CAxisEndAngle = bevel.CAxisStartAngle + angle;
                }
            }
        }

        private bool ValidateLinkedLead(CamCanvas camCanvas, LeadPoint firstLeadPoint, LeadPoint secondLeadPoint, int index, SelectedLeadPoint selection)
        {
            bool isLeadOutSelected = selection.IsLeadOutSelected;
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation = (!isLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (firstLeadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                bool flag;
                if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
                {
                    flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, secondLeadPoint.Type);
                }
                if (!flag)
                {
                    bool isInner = !bevelCloseShapeLeadPoint.RequireOriginalSideCloseShape().IsOuterShape;
                    if (secondLeadPoint is not BevelCloseShapeLeadPoint { BevelLeadPoints.Count: > 0 } otherBevelCloseShapeLeadPoint)
                    {
                        return false;
                    }
                    LeadPoint otherLeadPoint = otherBevelCloseShapeLeadPoint.BevelLeadPoints[0];
                    bool isValid;
                    if (isValid = ValidateModifiedLead(otherLeadPoint, isInner, isLeadOutSelected))
                    {
                        isValid = LeadHelper.AreLeadPointsInsideSheet(otherLeadPoint, checkLeadPointValidation);
                    }
                    if (isValid)
                    {
                        isValid = LeadStrategyHelper.TryApplyLeadBevels(otherLeadPoint);
                        CAxisHelper.UpdateCAxisAngles(otherLeadPoint);
                    }
                    if (isValid)
                    {
                        List<CAMShapeTool> secondCamShapes = [.. from CAMShapeTool camShape in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                           where camShape.UniqueID != secondLeadPoint.RequireCamShape().UniqueID
                                                           select camShape];
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(otherLeadPoint, secondCamShapes))
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[index] = firstLeadPoint;
                            });
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                camCanvas.ToolPath[index] = secondLeadPoint;
                                return true;
                            }
                            return false;
                        }
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[index] = firstLeadPoint;
                        });
                        camCanvas.ToolPath[index] = secondLeadPoint;
                        return true;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[index] = firstLeadPoint;
                    });
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[index] = firstLeadPoint;
                });
                camCanvas.ToolPath[index] = secondLeadPoint;
                return true;
            }
            if (secondLeadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                LeadPoint? thirdLeadPoint = null;
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                {
                    if (selection.ChildLeadPoint is LastCutEdgeLeadPoint originalEdge && originalEdge.Type == lastCutEdgeLeadPoint.Type && originalEdge.HasLastCut == lastCutEdgeLeadPoint.HasLastCut)
                    {
                        thirdLeadPoint = lastCutEdgeLeadPoint;
                        break;
                    }
                }
                if (thirdLeadPoint != null)
                {
                    CloseShapeTool? closeShapeTool = LastCutEdgeHelper.BuildLastCutContour(lastCutCloseShapeLeadPoint, thirdLeadPoint.Type);
                    if (lastCutCloseShapeLeadPoint.OriginalDrawObject is not CloseShapeTool contour || closeShapeTool == null)
                    {
                        return false;
                    }
                    bool isTopInner = !contour.IsOuterShape;
                    closeShapeTool.IsOuterShape = contour.IsOuterShape;
                    bool isTopValid;
                    if (isTopValid = ValidateModifiedLead(thirdLeadPoint, isTopInner, isLeadOutSelected))
                    {
                        isTopValid = LeadHelper.AreLeadPointsInsideSheet(thirdLeadPoint, checkLeadPointValidation);
                    }
                    if (isTopValid)
                    {
                        isTopValid = LeadStrategyHelper.TryApplyLeadBevels(thirdLeadPoint);
                        CAxisHelper.UpdateCAxisAngles(thirdLeadPoint);
                    }
                    if (isTopValid)
                    {
                        List<CAMShapeTool> camShapes = [.. from CAMShapeTool otherCamShape in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                            where otherCamShape.UniqueID != secondLeadPoint.RequireCamShape().UniqueID
                                                            select otherCamShape];
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(thirdLeadPoint, camShapes))
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[index] = firstLeadPoint;
                            });
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                camCanvas.ToolPath[index] = secondLeadPoint;
                                return true;
                            }
                            return false;
                        }
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[index] = firstLeadPoint;
                        });
                        camCanvas.ToolPath[index] = secondLeadPoint;
                        return true;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[index] = firstLeadPoint;
                    });
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[index] = firstLeadPoint;
                });
                camCanvas.ToolPath[index] = secondLeadPoint;
                return true;
            }
            if (secondLeadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                if (microJointCloseShapeLeadPoint.OriginalDrawObject is not CloseShapeTool contour)
                {
                    return false;
                }
                bool isBottomInner = !contour.IsOuterShape;
                // Rebuild the connecting geometry on the edited micro-joint lead.
                _ = MicroJointHelper.CreateCloseShapeFromLeadPoints(microJointCloseShapeLeadPoint, keepMicroJoints: true);
                LeadPoint? fourthLeadPoint = null;
                foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                {
                    if (LeadHelper.AreOnSameEdges(selection.ChildLeadPoint, microJointLeadPoint))
                    {
                        fourthLeadPoint = microJointLeadPoint;
                        break;
                    }
                }
                if (fourthLeadPoint != null)
                {
                    bool isBottomValid;
                    if (isBottomValid = ValidateModifiedLead(fourthLeadPoint, isBottomInner, isLeadOutSelected))
                    {
                        isBottomValid = LeadHelper.AreLeadPointsInsideSheet(fourthLeadPoint, checkLeadPointValidation);
                    }
                    if (isBottomValid)
                    {
                        isBottomValid = LeadStrategyHelper.TryApplyLeadBevels(fourthLeadPoint);
                        CAxisHelper.UpdateCAxisAngles(fourthLeadPoint);
                    }
                    if (isBottomValid)
                    {
                        List<CAMShapeTool> otherCamShapes = [.. from CAMShapeTool secondCamShape in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                            where secondCamShape.UniqueID != secondLeadPoint.RequireCamShape().UniqueID
                                                            select secondCamShape];
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(fourthLeadPoint, otherCamShapes))
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[index] = firstLeadPoint;
                            });
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                camCanvas.ToolPath[index] = secondLeadPoint;
                                return true;
                            }
                            return false;
                        }
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[index] = firstLeadPoint;
                        });
                        camCanvas.ToolPath[index] = secondLeadPoint;
                        return true;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[index] = firstLeadPoint;
                    });
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[index] = firstLeadPoint;
                });
                camCanvas.ToolPath[index] = secondLeadPoint;
                return true;
            }
            if (secondLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                if (cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject is not CloseShapeTool contour)
                {
                    return false;
                }
                bool isPlainInner = !contour.IsOuterShape;
                _ = CutEdgeNotCutEdgeHelper.ToCloseShape(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                LeadPoint? fifthLeadPoint = null;
                foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                {
                    if (LeadHelper.AreOnSameEdges(selection.ChildLeadPoint, cutEdgeNotCutEdgeLeadPoint))
                    {
                        fifthLeadPoint = cutEdgeNotCutEdgeLeadPoint;
                        break;
                    }
                }
                if (fifthLeadPoint != null)
                {
                    bool isPlainValid;
                    if (!(isPlainValid = ValidateModifiedLead(fifthLeadPoint, isPlainInner, isLeadOutSelected)))
                    {
                        LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                    }
                    isPlainValid = true;
                    if (isPlainValid = LeadHelper.AreLeadPointsInsideSheet(fifthLeadPoint, checkLeadPointValidation))
                    {
                        isPlainValid = LeadStrategyHelper.TryApplyLeadBevels(fifthLeadPoint);
                        CAxisHelper.UpdateCAxisAngles(fifthLeadPoint);
                    }
                    if (isPlainValid)
                    {
                        List<CAMShapeTool> thirdCamShapes = [.. from CAMShapeTool thirdCamShape in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                            where thirdCamShape.UniqueID != secondLeadPoint.RequireCamShape().UniqueID
                                                            select thirdCamShape];
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(fifthLeadPoint, thirdCamShapes))
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[index] = firstLeadPoint;
                            });
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                camCanvas.ToolPath[index] = secondLeadPoint;
                                return true;
                            }
                            return false;
                        }
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[index] = firstLeadPoint;
                        });
                        camCanvas.ToolPath[index] = secondLeadPoint;
                        return true;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[index] = firstLeadPoint;
                    });
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[index] = firstLeadPoint;
                });
                camCanvas.ToolPath[index] = secondLeadPoint;
                return true;
            }
            if (secondLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> fifthCamShapes = [.. from fourthCamShape in camCanvas.GetCurrentCamShapes()
                                            where fourthCamShape.UniqueID != secondLeadPoint.RequireCamShape().UniqueID && fourthCamShape.CommoncutGroupId != secondLeadPoint.RequireCamShape().CommoncutGroupId
                                            select fourthCamShape];
                bool isCommonCutInvalid = false;
                AutoOrderedCommonCutLeadPoint? leadPoint = null;
                foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                {
                    if (LeadHelper.AreOnSameEdges(selection.ChildLeadPoint, autoOrderedCommonCutLeadPoint))
                    {
                        leadPoint = autoOrderedCommonCutLeadPoint;
                        break;
                    }
                }
                if (leadPoint != null)
                {
                    Tuple<bool, bool> tuple = LeadHelper.ValidateEditedCommonCutLead(selection.IsLeadOutSelected, autoOrderedCommonCutCloseShapeLeadPoint, leadPoint, fifthCamShapes, ref isCommonCutInvalid);
                    if (tuple.Item1 && tuple.Item2)
                    {
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[index] = firstLeadPoint;
                        });
                        camCanvas.ToolPath[index] = secondLeadPoint;
                        return true;
                    }
                    if (!tuple.Item2)
                    {
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[index] = firstLeadPoint;
                        });
                        if (isCommonCutInvalid)
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                camCanvas.ToolPath[index] = secondLeadPoint;
                                return true;
                            }
                            return false;
                        }
                        return false;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[index] = firstLeadPoint;
                    });
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[index] = firstLeadPoint;
                });
                return false;
            }
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(secondLeadPoint.DrawObjects);
            if (closeShapeFromShapes is null)
            {
                return false;
            }
            bool isMicroInner = secondLeadPoint is not OuterCloseShapeLeadPoint;
            bool isMicroValid;
            if (isMicroValid = ValidateModifiedLead(secondLeadPoint, isMicroInner, isLeadOutSelected))
            {
                isMicroValid = LeadHelper.AreLeadPointsInsideSheet(secondLeadPoint, checkLeadPointValidation);
            }
            if (isMicroValid)
            {
                isMicroValid = LeadStrategyHelper.TryApplyLeadBevels(secondLeadPoint);
                CAxisHelper.UpdateCAxisAngles(secondLeadPoint);
            }
            if (isMicroValid)
            {
                List<CAMShapeTool> fourthCamShapes = [.. from CAMShapeTool fifthCamShape in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                    where fifthCamShape.UniqueID != secondLeadPoint.RequireCamShape().UniqueID
                                                    select fifthCamShape];
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(secondLeadPoint, fourthCamShapes))
                {
                    _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[index] = firstLeadPoint;
                    });
                    if (LeadPartCheckState.AllowPiercingOverlap)
                    {
                        camCanvas.ToolPath[index] = secondLeadPoint;
                        return true;
                    }
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[index] = firstLeadPoint;
                });
                camCanvas.ToolPath[index] = secondLeadPoint;
                return true;
            }
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                camCanvas.ToolPath[index] = firstLeadPoint;
            });
            return false;
        }

        private static bool IsModifiedLeadValid(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint)
        {
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation = (!selectedLeadPoint.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (selectedLeadPoint.OriginalLeadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                bool flag;
                if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
                {
                    flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, selectedLeadPoint.Type);
                }
                if (!flag)
                {
                    bool isInner = !bevelCloseShapeLeadPoint.RequireOriginalSideCloseShape().IsOuterShape;
                    LeadPoint secondLeadPoint = selectedLeadPoint.RequireChildLeadPoint();
                    bool isValid;
                    if (isValid = ValidateModifiedLead(secondLeadPoint, isInner, selectedLeadPoint.IsLeadOutSelected))
                    {
                        isValid = LeadHelper.AreLeadPointsInsideSheet(secondLeadPoint, checkLeadPointValidation);
                    }
                    if (isValid)
                    {
                        isValid = LeadStrategyHelper.TryApplyLeadBevels(secondLeadPoint);
                        CAxisHelper.UpdateCAxisAngles(secondLeadPoint);
                        if (selectedLeadPoint.RequireChildLeadPoint().IsModified)
                        {
                            LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.RequireChildLeadPoint(), selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.RequireChildLeadPoint().LeadOutObject : selectedLeadPoint.RequireChildLeadPoint().LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                        }
                    }
                    if (isValid)
                    {
                        List<CAMShapeTool> secondCamShapes = [.. from camShape in camCanvas.GetCurrentCamShapes()
                                                           where camShape.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                           select camShape];
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(secondLeadPoint, secondCamShapes))
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                            });
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                                return true;
                            }
                            return false;
                        }
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                        });
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                        return true;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                    return false;
                }
                LeadPoint childLeadPoint = selectedLeadPoint.RequireChildLeadPoint();
                bool isLoopValid;
                if (isLoopValid = LeadStrategyHelper.TryApplyLeadBevels(childLeadPoint))
                {
                    isLoopValid = LeadHelper.AreLeadPointsInsideSheet(childLeadPoint, checkLeadPointValidation);
                }
                if (isLoopValid)
                {
                    CAxisHelper.UpdateCAxisAngles(childLeadPoint);
                    if (selectedLeadPoint.RequireChildLeadPoint().IsModified)
                    {
                        LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.RequireChildLeadPoint(), selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.RequireChildLeadPoint().LeadOutObject : selectedLeadPoint.RequireChildLeadPoint().LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                }
                else
                {
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                }
                return true;
            }
            if (selectedLeadPoint.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
            {
                LeadPoint leadPoint = selectedLeadPoint.RequireChildLeadPoint();
                if (selectedLeadPoint.LeadPoint is not LastCutCloseShapeLeadPoint { OriginalDrawObject: CloseShapeTool contour } edited
                    || LastCutEdgeHelper.BuildLastCutContour(edited, leadPoint.Type) is not { } closeShapeTool)
                {
                    RestorePreview(camCanvas, selectedLeadPoint);
                    return false;
                }
                bool isTopInner = !contour.IsOuterShape;
                closeShapeTool.IsOuterShape = contour.IsOuterShape;
                bool isTopValid;
                if (isTopValid = ValidateModifiedLead(leadPoint, isTopInner, selectedLeadPoint.IsLeadOutSelected))
                {
                    isTopValid = LeadHelper.AreLeadPointsInsideSheet(leadPoint, checkLeadPointValidation);
                }
                if (isTopValid)
                {
                    isTopValid = LeadStrategyHelper.TryApplyLeadBevels(leadPoint);
                    CAxisHelper.UpdateCAxisAngles(leadPoint);
                    if (selectedLeadPoint.RequireChildLeadPoint().IsModified)
                    {
                        LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.RequireChildLeadPoint(), selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.RequireChildLeadPoint().LeadOutObject : selectedLeadPoint.RequireChildLeadPoint().LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                    }
                }
                if (isTopValid)
                {
                    List<CAMShapeTool> camShapes = [.. from otherCamShape in camCanvas.GetCurrentCamShapes()
                                                        where otherCamShape.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                        select otherCamShape];
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                    {
                        _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                        });
                        if (LeadPartCheckState.AllowPiercingOverlap)
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                            return true;
                        }
                        return false;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                    return true;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                });
                return false;
            }
            if (selectedLeadPoint.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
            {
                LeadPoint otherLeadPoint = selectedLeadPoint.RequireChildLeadPoint();
                if (selectedLeadPoint.LeadPoint is not MicroJointCloseShapeLeadPoint { OriginalDrawObject: CloseShapeTool contour } edited
                    || MicroJointHelper.CreateCloseShapeFromLeadPoints(edited, keepMicroJoints: true) is not { } closeShape)
                {
                    RestorePreview(camCanvas, selectedLeadPoint);
                    return false;
                }
                bool isBottomInner = !contour.IsOuterShape;
                closeShape.IsOuterShape = contour.IsOuterShape;
                bool isBottomValid;
                if (isBottomValid = ValidateModifiedLead(otherLeadPoint, isBottomInner, selectedLeadPoint.IsLeadOutSelected))
                {
                    isBottomValid = LeadHelper.AreLeadPointsInsideSheet(otherLeadPoint, checkLeadPointValidation);
                }
                if (isBottomValid)
                {
                    isBottomValid = LeadStrategyHelper.TryApplyLeadBevels(otherLeadPoint);
                    CAxisHelper.UpdateCAxisAngles(otherLeadPoint);
                    if (selectedLeadPoint.RequireChildLeadPoint().IsModified)
                    {
                        LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.RequireChildLeadPoint(), selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.RequireChildLeadPoint().LeadOutObject : selectedLeadPoint.RequireChildLeadPoint().LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                    }
                }
                if (isBottomValid)
                {
                    List<CAMShapeTool> otherCamShapes = [.. from secondCamShape in camCanvas.GetCurrentCamShapes()
                                                        where secondCamShape.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                        select secondCamShape];
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(otherLeadPoint, otherCamShapes))
                    {
                        _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                        });
                        if (LeadPartCheckState.AllowPiercingOverlap)
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                            return true;
                        }
                        return false;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                    return true;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                });
                return false;
            }
            if (selectedLeadPoint.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                LeadPoint thirdLeadPoint = selectedLeadPoint.RequireChildLeadPoint();
                if (selectedLeadPoint.LeadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint { OriginalDrawObject: CloseShapeTool contour } edited
                    || CutEdgeNotCutEdgeHelper.ToCloseShape(edited) is not { } otherCloseShape)
                {
                    RestorePreview(camCanvas, selectedLeadPoint);
                    return false;
                }
                bool isPlainInner = !contour.IsOuterShape;
                otherCloseShape.IsOuterShape = contour.IsOuterShape;
                bool isPlainValid;
                if (!(isPlainValid = ValidateModifiedLead(thirdLeadPoint, isPlainInner, selectedLeadPoint.IsLeadOutSelected)))
                {
                    LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                }
                isPlainValid = true;
                if (isPlainValid = LeadHelper.AreLeadPointsInsideSheet(thirdLeadPoint, checkLeadPointValidation))
                {
                    isPlainValid = LeadStrategyHelper.TryApplyLeadBevels(thirdLeadPoint);
                    CAxisHelper.UpdateCAxisAngles(thirdLeadPoint);
                    if (selectedLeadPoint.RequireChildLeadPoint().IsModified)
                    {
                        LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.RequireChildLeadPoint(), selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.RequireChildLeadPoint().LeadOutObject : selectedLeadPoint.RequireChildLeadPoint().LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                    }
                }
                if (isPlainValid)
                {
                    List<CAMShapeTool> thirdCamShapes = [.. from thirdCamShape in camCanvas.GetCurrentCamShapes()
                                                        where thirdCamShape.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                        select thirdCamShape];
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(thirdLeadPoint, thirdCamShapes))
                    {
                        _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                        });
                        if (LeadPartCheckState.AllowPiercingOverlap)
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                            return true;
                        }
                        return false;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                    return true;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                });
                return false;
            }
            if (selectedLeadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                if (selectedLeadPoint.LeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint edited
                    || selectedLeadPoint.ChildLeadPoint is not AutoOrderedCommonCutLeadPoint editedChild)
                {
                    RestorePreview(camCanvas, selectedLeadPoint);
                    return false;
                }
                List<CAMShapeTool> fifthCamShapes = [.. from fourthCamShape in camCanvas.GetCurrentCamShapes()
                                            where fourthCamShape.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID && fourthCamShape.CommoncutGroupId != selectedLeadPoint.LeadPoint.RequireCamShape().CommoncutGroupId
                                            select fourthCamShape];
                bool isCommonCutInvalid = false;
                Tuple<bool, bool> tuple = LeadHelper.ValidateEditedCommonCutLead(selectedLeadPoint.IsLeadOutSelected, edited, editedChild, fifthCamShapes, ref isCommonCutInvalid);
                if (tuple.Item1 && tuple.Item2)
                {
                    if (selectedLeadPoint.RequireChildLeadPoint().IsModified)
                    {
                        LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.RequireChildLeadPoint(), selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.RequireChildLeadPoint().LeadOutObject : selectedLeadPoint.RequireChildLeadPoint().LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                    return true;
                }
                if (!tuple.Item2)
                {
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                    if (isCommonCutInvalid)
                    {
                        _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                        if (LeadPartCheckState.AllowPiercingOverlap)
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                            return true;
                        }
                        return false;
                    }
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                });
                return false;
            }
            if (selectedLeadPoint.OriginalLeadPoint is not OpenShapeLeadPoint and not MarkingShapeLeadPoint)
            {
                CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint.LeadPoint.DrawObjects);
                if (closeShapeFromShapes is null)
                {
                    return false;
                }
                bool isMicroInner = selectedLeadPoint.LeadPoint is not OuterCloseShapeLeadPoint;
                LeadPoint fourthLeadPoint = selectedLeadPoint.LeadPoint;
                bool isMicroValid;
                if (isMicroValid = ValidateModifiedLead(fourthLeadPoint, isMicroInner, selectedLeadPoint.IsLeadOutSelected))
                {
                    isMicroValid = LeadHelper.AreLeadPointsInsideSheet(fourthLeadPoint, checkLeadPointValidation);
                }
                if (isMicroValid)
                {
                    isMicroValid = LeadStrategyHelper.TryApplyLeadBevels(fourthLeadPoint);
                    CAxisHelper.UpdateCAxisAngles(fourthLeadPoint);
                    if (selectedLeadPoint.LeadPoint.IsModified)
                    {
                        LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.LeadPoint, selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.LeadPoint.LeadOutObject : selectedLeadPoint.LeadPoint.LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                    }
                }
                if (isMicroValid)
                {
                    List<CAMShapeTool> fourthCamShapes = [.. from fifthCamShape in camCanvas.GetCurrentCamShapes()
                                                        where fifthCamShape.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                        select fifthCamShape];
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint.LeadPoint, fourthCamShapes))
                    {
                        _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                        });
                        if (LeadPartCheckState.AllowPiercingOverlap)
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                            return true;
                        }
                        return false;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                    });
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                    return true;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                });
                return false;
            }
            List<CAMShapeTool> sixthCamShapes = [.. from sixthCamShape in camCanvas.GetCurrentCamShapes()
                                                where sixthCamShape.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                select sixthCamShape];
            if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint.LeadPoint, sixthCamShapes))
            {
                _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                });
                if (LeadPartCheckState.AllowPiercingOverlap)
                {
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
                    return true;
                }
                return false;
            }
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
            });
            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.LeadPoint;
            return true;
        }

        private static void RestorePreview(CamCanvas canvas, SelectedLeadPoint selection)
        {
            ToolPath toolPath = canvas.ToolPath;
            int index = selection.LeadPointIndex;
            if (index < 0 || index >= toolPath.Count || !ReferenceEquals(toolPath[index], selection.LeadPoint))
            {
                return;
            }

            canvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                toolPath[index] = selection.OriginalLeadPoint;
            });
        }

        private static bool HasBevelledEdges(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
        {
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, bevelCloseShapeLeadPoint.Type);
            }
            if (!flag)
            {
                flag = bevelCloseShapeLeadPoint.BevelLeadPoints.Count > 1;
            }
            return flag;
        }

        private static bool CanModifyLead(LeadPoint leadPoint)
        {
            return leadPoint is not MarkingShapeLeadPoint or OpenShapeLeadPoint && IsNotCommonCutLead(leadPoint);
        }

        internal async Task ModifyLeadViaInputDialog(SelectedLeadPoint lead)
        {
            if (CurrentCanvas is not CamCanvas canvas || !IsNotCommonCutLead(lead.OriginalLeadPoint))
            {
                return;
            }

            ICommand owner = canvas.CurrentCommand;
            ToolPath toolPath = canvas.ToolPath;
            LeadLengthInputParam input = new()
            {
                LeadInLength = ShapeHelper.GetShapeLength((lead.OriginalChildLeadPoint ?? lead.OriginalLeadPoint).LeadInObject).Round(2)
            };
            if (!await canvas.EditProperties(CommonEnums.PropertyGridUserControlType.LeadLength, input, useApplyButton: true).ConfigureAwait(true)
                || !ReferenceEquals(canvas.CurrentCommand, owner) || !ReferenceEquals(canvas.ToolPath, toolPath))
            {
                return;
            }

            CommonEnums.ApplyOperationMode mode = await canvas.SelectPartScope(MApplyOperationMode).ConfigureAwait(true);
            if (mode == CommonEnums.ApplyOperationMode.Cancel || !ReferenceEquals(canvas.CurrentCommand, owner)
                || !ReferenceEquals(canvas.ToolPath, toolPath) || !HasCurrentLead(toolPath, lead))
            {
                return;
            }

            SetApplyScope(mode);
            ApplyLeadLength(lead, input.LeadInLength);
            canvas.DoInvalidate();
        }

        private void SetApplyScope(CommonEnums.ApplyOperationMode mode)
        {
            MApplyOperationMode = mode;
            if (CurrentCanvas.CurrentCommand is ModifyLeadParentCommand parent)
            {
                parent.OperationMode = mode;
            }
        }

        private static bool IsNotCommonCutLead(LeadPoint leadPoint)
        {
            return leadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint
                || leadPoint.OriginalDrawObject is not CloseShapeTool contour
                || !CommonCutHelper.HasCommonCut(contour);
        }

        private void ApplyLeadLength(SelectedLeadPoint selection, double length)
        {
            if (CurrentCanvas is not CamCanvas canvas)
            {
                return;
            }

            LeadHelper.InitializeLeadValidationParameters(canvas);
            LeadHelper.SetLeadValidationParameters();
            UndoRedoBuffer undo = canvas.DataModel.UndoRedoBuffer;
            undo.StartNewCommandBunch();
            try
            {
                if (SetLeadLength(selection, length) && IsModifiedLeadValid(canvas, selection) && MApplyOperationMode is
                    CommonEnums.ApplyOperationMode.SamePositionParts or CommonEnums.ApplyOperationMode.AllIdenticalParts)
                {
                    bool samePosition = MApplyOperationMode == CommonEnums.ApplyOperationMode.SamePositionParts;
                    if (selection.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint { IsSliceCut: true })
                    {
                        ResizeCommonCutLeads(canvas, selection, samePosition, length);
                    }
                    else
                    {
                        ResizeContourLeads(canvas, selection, samePosition, length);
                    }
                }
            }
            finally
            {
                undo.CompleteCommandBunch();
            }
        }

        private bool SetLeadLength(SelectedLeadPoint selection, double length)
        {
            LeadPoint? child = selection.ChildLeadPoint;
            LeadPoint? edited = LeadHelper.IsChildLeadContainer(selection.OriginalLeadPoint) ? child : selection.LeadPoint;
            if (selection.LeadPointIndex < 0 || edited == null)
            {
                return false;
            }

            bool leadOut = selection.IsLeadOutSelected;
            bool collapsed = length.EqualsInPrecision4(0.0);
            double? lineAngle = null;
            IDrawObject? geometry = selection.LeadObject;
            switch (geometry)
            {
                case ArcTool arc:
                    ArcParameter arcParam = (ArcParameter)arc.ArcParam.CloneParameter();
                    if (!leadOut)
                    {
                        UnitPoint start = arcParam.EndPoint;
                        if (!collapsed)
                        {
                            double sweep = ArcHelper.GetArcSweepAngle(arcParam.Radius, length);
                            start = CircleHelper.PointOnCircle(arcParam.CenterPoint, arcParam.Radius,
                                ConversionHelper.DegressToRadians(arcParam.EndAngle - sweep));
                        }
                        arcParam = new ArcParameter(arcParam.CenterPoint, arcParam.Radius, start, arcParam.EndPoint, arcParam.Direction)
                        {
                            Bevel = BevelShapeHelper.CloneBevelParameters(arc.ArcParam.Bevel)
                        };
                    }
                    geometry.ShapeParam = arcParam;
                    break;

                case LineTool line:
                    LineParameter lineParam = (LineParameter)line.LineParam.CloneParameter();
                    double angle = lineParam.Length.GreaterThanInP4(0.0)
                        ? LineHelper.LineAngle(lineParam.StartPoint, lineParam.EndPoint)
                        : (child ?? selection.LeadPoint).PreviousLeadInObjectAngle;
                    lineAngle = angle;
                    if (!leadOut)
                    {
                        lineParam.StartPoint = collapsed ? lineParam.EndPoint : HitUtil.LineEndpointFloating(
                            lineParam.EndPoint, ConversionHelper.DegressToRadians(angle + 180.0), length, roundToWhole: false);
                    }
                    geometry.ShapeParam = lineParam;
                    break;

                default:
                    return false;
            }

            if (leadOut)
            {
                LeadPoint leadOutTarget = selection.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint
                    ? selection.LeadPoint : edited;
                leadOutTarget.LeadOutObject = geometry;
                leadOutTarget.LeadOutLength = length;
            }
            else
            {
                if (lineAngle is double angle && angle != -1.0)
                {
                    edited.PreviousLeadInObjectAngle = angle;
                }
                edited.LeadInObject = geometry;
                edited.LeadInLength = length;
                UpdatePiercingHole(edited, CurrentCanvas.ConfigurationSettings);
            }
            edited.IsModified = true;
            return true;
        }

        private void ResizeContourLeads(CamCanvas camCanvas, SelectedLeadPoint selection, bool samePosition, double length)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selection.OriginalLeadPoint.RequireCamShape();
            List<CloseShapeTool>? list = selection.OriginalLeadPoint.OriginalDrawObject is CloseShapeTool contour
                ? selection.OriginalLeadPoint switch
                {
                    OpenShapeLeadPoint => ShapeHelper.GetOtherContours(selection.Type, contour, camShape.CAMShapeParam.OpenShapes),
                    MarkingShapeLeadPoint => ShapeHelper.GetOtherContours(selection.Type, contour, camShape.CAMShapeParam.MarkingShapes),
                    _ => ShapeHelper.GetOtherInnerContours(camShape, contour, selection.Type)
                }
                : null;
            ResizeLeadsOfContours(camCanvas, toolPath, list, selection, length);
            foreach (LeadPoint item in toolPath.ToList())
            {
                if (CanSelectLead(selection, item, samePosition))
                {
                    item.RequireCamShape().UpdateMeasurementsAndLocation();
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selection, item, toolPath, camCanvas);
                    if (selectedLeadPoint != null && !selectedLeadPoint.LeadPointIndex.Equals(-1) && SetLeadLength(selectedLeadPoint, length))
                    {
                        _ = IsModifiedLeadValid(camCanvas, selectedLeadPoint);
                        List<CloseShapeTool>? closeShapes = list == null ? null : selection.OriginalLeadPoint is OpenShapeLeadPoint
                            ? ShapeHelper.ApplyRotationToContours(selection.Type, list, item.RequireCamShape().CAMShapeParam.OpenShapes)
                            : (selection.OriginalLeadPoint is not MarkingShapeLeadPoint) ? ShapeHelper.ApplyRotationToInnerContours(item.RequireCamShape(), list, selection.Type) : ShapeHelper.ApplyRotationToContours(selection.Type, list, item.RequireCamShape().CAMShapeParam.MarkingShapes);
                        ResizeLeadsOfContours(camCanvas, toolPath, closeShapes, selection, length);
                        ShapeHelper.ResetRotationAngles(closeShapes);
                    }
                }
            }
            ShapeHelper.ResetRotationAngles(list);
        }

        private void ResizeCommonCutLeads(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint, bool samePosition, double length)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            List<AutoOrderedCommonCutCloseShapeLeadPoint> source = [.. from otherAutoOrderedCommonCutCloseShapeLeadPoint in toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()
                                                                    where otherAutoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut
                                                                    select otherAutoOrderedCommonCutCloseShapeLeadPoint];
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list = [.. from secondAutoOrderedCommonCutCloseShapeLeadPoint in source
                                                                        group secondAutoOrderedCommonCutCloseShapeLeadPoint by secondAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CommoncutGroupId into item
                                                                        select item.ToList()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> camShapes = [.. camCanvas.GetCamShapes()];
            if (selectedLeadPoint.OriginalLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint original
                || selectedLeadPoint.LeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint
                || selectedLeadPoint.ChildLeadPoint is not AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
            {
                return;
            }
            if (!autoOrderedCommonCutLeadPoint.IsOuterLead)
            {
                List<Tuple<AutoOrderedCommonCutLeadPoint, int>> pairs = [];
                for (int num = 0; num < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; num++)
                {
                    AutoOrderedCommonCutLeadPoint otherAutoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num];
                    if (otherAutoOrderedCommonCutLeadPoint != null && otherAutoOrderedCommonCutLeadPoint != autoOrderedCommonCutLeadPoint && otherAutoOrderedCommonCutLeadPoint.IsOuterLead == autoOrderedCommonCutLeadPoint.IsOuterLead)
                    {
                        CloseShapeTool? closeShapeTool = otherAutoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                        closeShapeTool ??= otherAutoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (closeShapeTool != null && ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, otherAutoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool))
                        {
                            pairs.Add(Tuple.Create(otherAutoOrderedCommonCutLeadPoint, num));
                        }
                    }
                }
                if (pairs != null && pairs.Count > 0)
                {
                    _ = ResizeChainedCommonCutLeads(selectedLeadPoint.IsLeadOutSelected, selectedLeadPoint.LeadPointIndex, camCanvas, original, autoOrderedCommonCutCloseShapeLeadPoint, selectedLeadPoint.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, pairs, toolPath, camShapes, length);
                }
            }
            for (int index = 0; index < list.Count; index++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> autoOrderedCommonCutCloseShapeLeadPoints = list[index];
                if (autoOrderedCommonCutCloseShapeLeadPoints == null || autoOrderedCommonCutCloseShapeLeadPoints.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? thirdAutoOrderedCommonCutCloseShapeLeadPoint = autoOrderedCommonCutCloseShapeLeadPoints.FirstOrDefault();
                if (thirdAutoOrderedCommonCutCloseShapeLeadPoint == null || camShape.CommoncutGroupId == thirdAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CommoncutGroupId || (thirdAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().UniqueID != camShape.UniqueID && thirdAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().Id != camShape.Id && Convert.ToString(thirdAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)))
                {
                    continue;
                }
                int autoOrderedCommonCutCloseShapeLeadPoint2Index = toolPath.IndexOf(thirdAutoOrderedCommonCutCloseShapeLeadPoint);
                if (autoOrderedCommonCutCloseShapeLeadPoint2Index < 0 || (samePosition && !ShapeHelper.HasSameRotation(camShape, thirdAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape())) || thirdAutoOrderedCommonCutCloseShapeLeadPoint.Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint fourthAutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    continue;
                }
                fourthAutoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().UpdateMeasurementsAndLocation();
                List<Tuple<AutoOrderedCommonCutLeadPoint, int>> pendingLeads = [];
                for (int leadIndex = 0; leadIndex < fourthAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; leadIndex++)
                {
                    AutoOrderedCommonCutLeadPoint secondAutoOrderedCommonCutLeadPoint = fourthAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[leadIndex];
                    if (secondAutoOrderedCommonCutLeadPoint != null && autoOrderedCommonCutLeadPoint.IsOuterLead == secondAutoOrderedCommonCutLeadPoint.IsOuterLead)
                    {
                        CloseShapeTool? closeShape = secondAutoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                        closeShape ??= secondAutoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (closeShape != null && ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, secondAutoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool))
                        {
                            pendingLeads.Add(Tuple.Create(secondAutoOrderedCommonCutLeadPoint, leadIndex));
                        }
                    }
                }
                if (pendingLeads != null && pendingLeads.Count != 0)
                {
                    _ = ResizeChainedCommonCutLeads(selectedLeadPoint.IsLeadOutSelected, autoOrderedCommonCutCloseShapeLeadPoint2Index, camCanvas, thirdAutoOrderedCommonCutCloseShapeLeadPoint, fourthAutoOrderedCommonCutCloseShapeLeadPoint, selectedLeadPoint.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, pendingLeads, toolPath, camShapes, length);
                }
            }
        }

        private bool ResizeChainedCommonCutLeads(bool isLeadOutSelected, int index, CamCanvas camCanvas, AutoOrderedCommonCutCloseShapeLeadPoint firstAutoOrderedCommonCutCloseShapeLeadPoint, AutoOrderedCommonCutCloseShapeLeadPoint secondAutoOrderedCommonCutCloseShapeLeadPoint, LeadPoint? leadPoint, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint, List<Tuple<AutoOrderedCommonCutLeadPoint, int>> pairs, ToolPath toolPath, List<CAMShapeTool> camShapes, double length)
        {
            if (secondAutoOrderedCommonCutCloseShapeLeadPoint != null && leadPoint != null && autoOrderedCommonCutLeadPoint != null && pairs != null)
            {
                bool flag = false;
                int num = 0;
                while (true)
                {
                    if (num < pairs.Count)
                    {
                        int item = pairs[num].Item2;
                        AutoOrderedCommonCutLeadPoint otherLeadPoint = pairs[num].Item1;
                        if (ResizeLeadObject(isLeadOutSelected, otherLeadPoint, length))
                        {
                            Tuple<bool, bool> tuple = LeadHelper.ValidateEditedCommonCutLead(isLeadOutSelected, secondAutoOrderedCommonCutCloseShapeLeadPoint, otherLeadPoint, camShapes, ref flag);
                            if (!tuple.Item1 || !tuple.Item2)
                            {
                                break;
                            }
                            secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.RemoveAt(item);
                            secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Insert(item, otherLeadPoint);
                            num++;
                            continue;
                        }
                        return false;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        toolPath[index] = firstAutoOrderedCommonCutCloseShapeLeadPoint;
                    });
                    toolPath[index] = secondAutoOrderedCommonCutCloseShapeLeadPoint;
                    return true;
                }
                return false;
            }
            return false;
        }

        private bool ResizeLeadObject(bool isLeadOutSelected, LeadPoint leadPoint, double length)
        {
            IDrawObject drawObject = isLeadOutSelected ? leadPoint.RequireLeadOutObject() : leadPoint.RequireLeadInObject();
            if (drawObject is ArcTool)
            {
                if (drawObject is not ArcTool arcTool)
                {
                    return false;
                }
                ArcParameter arcParameter = (ArcParameter)arcTool.ArcParam.CloneParameter();
                if (length.EqualsInPrecision4(0.0))
                {
                    if (!isLeadOutSelected)
                    {
                        ArcParameter otherArcParameter = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndPoint, arcParameter.EndPoint, arcParameter.Direction)
                        {
                            Bevel = BevelShapeHelper.CloneBevelParameters(arcTool.ArcParam.Bevel)
                        };
                        arcParameter = otherArcParameter;
                    }
                }
                else
                {
                    double arcSweepAngle = ArcHelper.GetArcSweepAngle(arcParameter.Radius, length);
                    if (!isLeadOutSelected)
                    {
                        double startAngle = arcParameter.EndAngle - arcSweepAngle;
                        UnitPoint a = CircleHelper.PointOnCircle(arcParameter.CenterPoint, arcParameter.Radius, ConversionHelper.DegressToRadians(startAngle));
                        ArcParameter secondArcParameter = new(arcParameter.CenterPoint, arcParameter.Radius, a, arcParameter.EndPoint, arcParameter.Direction)
                        {
                            Bevel = BevelShapeHelper.CloneBevelParameters(arcTool.ArcParam.Bevel)
                        };
                        arcParameter = secondArcParameter;
                    }
                }
                drawObject.ShapeParam = arcParameter;
            }
            else
            {
                if (drawObject is not LineTool lineTool)
                {
                    return false;
                }
                LineParameter lineParameter = (LineParameter)lineTool.LineParam.CloneParameter();
                double num = lineParameter.Length.GreaterThanInP4(0.0)
                    ? LineHelper.LineAngle(lineParameter.StartPoint, lineParameter.EndPoint)
                    : leadPoint.PreviousLeadInObjectAngle;
                if (length.EqualsInPrecision4(0.0))
                {
                    if (!isLeadOutSelected)
                    {
                        lineParameter.StartPoint = lineParameter.EndPoint;
                    }
                }
                else if (!isLeadOutSelected)
                {
                    UnitPoint startPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(num + 180.0), length, roundToWhole: false);
                    lineParameter.StartPoint = startPoint;
                }
                drawObject.ShapeParam = lineParameter;
            }
            if (isLeadOutSelected)
            {
                leadPoint.LeadOutObject = drawObject;
                leadPoint.LeadOutLength = length;
            }
            else
            {
                leadPoint.LeadInObject = drawObject;
                leadPoint.LeadInLength = length;
                UpdatePiercingHole(leadPoint, CurrentCanvas.ConfigurationSettings);
            }
            return true;
        }

        private void ResizeLeadsOfContours(CamCanvas camCanvas, ToolPath toolPath, List<CloseShapeTool>? closeShapes, SelectedLeadPoint selection, double length)
        {
            if (closeShapes == null || closeShapes.Count == 0)
            {
                return;
            }
            foreach (CloseShapeTool item in closeShapes)
            {
                LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(item.Id, selection.Type);
                if (leadPoint != null)
                {
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selection, leadPoint, toolPath, camCanvas);
                    if (selectedLeadPoint != null && SetLeadLength(selectedLeadPoint, length))
                    {
                        _ = IsModifiedLeadValid(camCanvas, selectedLeadPoint);
                    }
                }
            }
        }

        private static bool CanSelectLead(SelectedLeadPoint selectedLeadPoint, LeadPoint? leadPoint, bool samePosition)
        {
            if (leadPoint == null)
            {
                return false;
            }
            if (leadPoint is OriginLeadPoint)
            {
                return false;
            }
            if (leadPoint is RemnantLeadPoint)
            {
                return false;
            }
            if (selectedLeadPoint.Type != leadPoint.Type)
            {
                return false;
            }
            if (LeadHelper.GetLeadPointType(selectedLeadPoint.OriginalLeadPoint) != LeadHelper.GetLeadPointType(leadPoint))
            {
                return false;
            }
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            if (camShape == leadPoint.CamShape || selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject is not CloseShapeTool contour
                || leadPoint.OriginalDrawObject is not CloseShapeTool candidate)
            {
                return false;
            }
            if (samePosition)
            {
                double totalRotation = leadPoint.RequireCamShape().RotationAngle + leadPoint.RequireCamShape().RotationAngleAdjusted;
                double rotation = camShape.RotationAngle + camShape.RotationAngleAdjusted;
                bool flag = totalRotation.EqualsInPrecision4Rounded(rotation);
                _ = leadPoint.RequireCamShape().RotationAngle % 360.0;
                _ = camShape.RotationAngle % 360.0;
                if (!flag)
                {
                    return false;
                }
            }
            return candidate.FamilyId == contour.FamilyId;
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint, Configuration configuration)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                configuration ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }

    }
}
