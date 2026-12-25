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

        public ModifyLeadOnCanvasCommand(CommonEnums.ApplyOperationMode applyOperationMode1)
        {
            MApplyOperationMode = applyOperationMode1;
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
                if (MSelectedLeadPoint is { } candidate && Method23(candidate.OriginalLeadPoint)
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
                if (Method20(canvas, selection)
                    && mode is CommonEnums.ApplyOperationMode.SamePositionParts or CommonEnums.ApplyOperationMode.AllIdenticalParts)
                {
                    bool samePosition = mode == CommonEnums.ApplyOperationMode.SamePositionParts;
                    if (selection.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint { IsSliceCut: true })
                    {
                        Method15(canvas, selection, samePosition);
                    }
                    else
                    {
                        _ = Method14(canvas, selection, samePosition);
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
                Method11(selection, MousePoint);
                canvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    canvas.ToolPath[selection.LeadPointIndex] = selection.LeadPoint;
                });
            }
        }

        private void Method11(SelectedLeadPoint selection, UnitPoint point)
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
                Method33(edited, CurrentCanvas.ConfigurationSettings);
            }
            Method18(edited.Type, geometry, angleDelta, !leadOut);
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
                        bool matchEdge = Method22(bevel);
                        if (matchEdge == Method22(editedBevel))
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

            Method18(target.Type, result, angleDelta, leadIn: true);
            if (result is LineTool)
            {
                CAxisHelper.UpdateCAxisAngles(target);
            }
            if (leadIn)
            {
                Method33(target, CurrentCanvas.ConfigurationSettings);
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

        private bool Method14(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint, bool bool_4)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            List<CloseShapeTool>? list_ = selectedLeadPoint.OriginalLeadPoint.OriginalDrawObject is CloseShapeTool contour
                ? ShapeHelper.GetOtherInnerContours(camShape, contour, selectedLeadPoint.Type) : null;
            bool flag = Method17(camCanvas, toolPath, list_, selectedLeadPoint);
            HashSet<CAMShapeTool> updatedParts = [];
            foreach (LeadPoint item in toolPath.ToList())
            {
                if (ReferenceEquals(item, selectedLeadPoint) || !Smethod0(selectedLeadPoint, item, bool_4))
                {
                    continue;
                }
                if (updatedParts.Add(item.RequireCamShape()))
                {
                    item.RequireCamShape().UpdateMeasurementsAndLocation();
                }
                int int_ = toolPath.IndexOf(item);
                if (!int_.Equals(-1))
                {
                    if (item.Clone() is not LeadPoint leadPoint || !CopyToMatchingLead(camCanvas, selectedLeadPoint, leadPoint))
                    {
                        continue;
                    }
                    _ = ValidateLinkedLead(camCanvas, item, leadPoint, int_, selectedLeadPoint);
                    List<CloseShapeTool>? closeShapes = list_ == null ? null : ShapeHelper.ApplyRotationToInnerContours(item.RequireCamShape(), list_, selectedLeadPoint.Type);
                    _ = Method17(camCanvas, toolPath, closeShapes, selectedLeadPoint);
                    ShapeHelper.ResetRotationAngles(closeShapes);
                }
                flag = true;
            }
            ShapeHelper.ResetRotationAngles(list_);
            return flag;
        }

        private void Method15(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint, bool bool_4)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            List<AutoOrderedCommonCutCloseShapeLeadPoint> source = [.. from autoOrderedCommonCutCloseShapeLeadPoint_0 in toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()
                                                                    where autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut
                                                                    select autoOrderedCommonCutCloseShapeLeadPoint_0];
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list = [.. from autoOrderedCommonCutCloseShapeLeadPoint_0 in source
                                                                        group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId into igrouping_0
                                                                        select igrouping_0.ToList()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> list_ = [.. camCanvas.GetCamShapes()];
            if (selectedLeadPoint.OriginalLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint original
                || selectedLeadPoint.LeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint
                || selectedLeadPoint.ChildLeadPoint is not AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
            {
                return;
            }
            if (!autoOrderedCommonCutLeadPoint.IsOuterLead)
            {
                List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list2 = [];
                for (int num = 0; num < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; num++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num];
                    if (autoOrderedCommonCutLeadPoint2 != null && autoOrderedCommonCutLeadPoint2 != autoOrderedCommonCutLeadPoint && autoOrderedCommonCutLeadPoint2.IsOuterLead == autoOrderedCommonCutLeadPoint.IsOuterLead)
                    {
                        CloseShapeTool? closeShapeTool = autoOrderedCommonCutLeadPoint2.OriginalSideCloseShape;
                        closeShapeTool ??= autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool;
                        if (closeShapeTool != null && ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool))
                        {
                            list2.Add(Tuple.Create(autoOrderedCommonCutLeadPoint2, num));
                        }
                    }
                }
                if (list2 != null && list2.Count > 0)
                {
                    _ = ApplySliceLeadEdits(selectedLeadPoint.IsLeadOutSelected, selectedLeadPoint.LeadPointIndex, camCanvas, original, autoOrderedCommonCutCloseShapeLeadPoint, selectedLeadPoint.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, list2, toolPath, list_);
                }
            }
            for (int num2 = 0; num2 < list.Count; num2++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> autoOrderedCommonCutCloseShapeLeadPoints = list[num2];
                if (autoOrderedCommonCutCloseShapeLeadPoints == null || autoOrderedCommonCutCloseShapeLeadPoints.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoints.FirstOrDefault();
                if (autoOrderedCommonCutCloseShapeLeadPoint2 == null || camShape.CommoncutGroupId == autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().CommoncutGroupId || (autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().UniqueID != camShape.UniqueID && autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().Id != camShape.Id && Convert.ToString(autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)))
                {
                    continue;
                }
                int autoOrderedCommonCutCloseShapeLeadPoint2Index = toolPath.IndexOf(autoOrderedCommonCutCloseShapeLeadPoint2);
                if (autoOrderedCommonCutCloseShapeLeadPoint2Index < 0 || (bool_4 && !ShapeHelper.HasSameRotation(camShape, autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape())) || autoOrderedCommonCutCloseShapeLeadPoint2.Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint3)
                {
                    continue;
                }
                autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().UpdateMeasurementsAndLocation();
                List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list4 = [];
                for (int num4 = 0; num4 < autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints.Count; num4++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint3 = autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints[num4];
                    if (autoOrderedCommonCutLeadPoint3 != null && autoOrderedCommonCutLeadPoint.IsOuterLead == autoOrderedCommonCutLeadPoint3.IsOuterLead)
                    {
                        CloseShapeTool? closeShape = autoOrderedCommonCutLeadPoint3.OriginalSideCloseShape;
                        closeShape ??= autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool;
                        if (closeShape != null && ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool))
                        {
                            list4.Add(Tuple.Create(autoOrderedCommonCutLeadPoint3, num4));
                        }
                    }
                }
                if (list4 != null && list4.Count != 0)
                {
                    _ = ApplySliceLeadEdits(selectedLeadPoint.IsLeadOutSelected, autoOrderedCommonCutCloseShapeLeadPoint2Index, camCanvas, autoOrderedCommonCutCloseShapeLeadPoint2, autoOrderedCommonCutCloseShapeLeadPoint3, selectedLeadPoint.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, list4, toolPath, list_);
                }
            }
        }

        internal bool ApplySliceLeadEdits(bool bool_4, int int_2, CamCanvas camCanvas, AutoOrderedCommonCutCloseShapeLeadPoint firstAutoOrderedCommonCutCloseShapeLeadPoint, AutoOrderedCommonCutCloseShapeLeadPoint secondAutoOrderedCommonCutCloseShapeLeadPoint, LeadPoint? leadPoint, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0, List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list_0, ToolPath toolPath, List<CAMShapeTool> camShapes)
        {
            if (secondAutoOrderedCommonCutCloseShapeLeadPoint != null && leadPoint != null && autoOrderedCommonCutLeadPoint_0 != null && list_0 != null)
            {
                bool flag = false;
                int num = 0;
                while (true)
                {
                    if (num < list_0.Count)
                    {
                        int item = list_0[num].Item2;
                        AutoOrderedCommonCutLeadPoint item2 = list_0[num].Item1;
                        if (TransferLeadGeometry(!bool_4, leadPoint, autoOrderedCommonCutLeadPoint_0, item2))
                        {
                            Tuple<bool, bool> tuple = LeadHelper.ValidateEditedCommonCutLead(bool_4, secondAutoOrderedCommonCutCloseShapeLeadPoint, item2, camShapes, ref flag);
                            if (!tuple.Item1 || !tuple.Item2)
                            {
                                break;
                            }
                            secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.RemoveAt(item);
                            secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Insert(item, item2);
                            num++;
                            continue;
                        }
                        return false;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        toolPath[int_2] = firstAutoOrderedCommonCutCloseShapeLeadPoint;
                    });
                    toolPath[int_2] = secondAutoOrderedCommonCutCloseShapeLeadPoint;
                    return true;
                }
                return false;
            }
            return false;
        }

        private bool Method17(CamCanvas camCanvas, ToolPath toolPath, List<CloseShapeTool>? closeShapes, SelectedLeadPoint selectedLeadPoint)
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
                        int int_ = toolPath.IndexOf(leadPoint);
                        if (leadPoint.Clone() is LeadPoint leadPoint2 && CopyToMatchingLead(camCanvas, selectedLeadPoint, leadPoint2))
                        {
                            _ = ValidateLinkedLead(camCanvas, leadPoint, leadPoint2, int_, selectedLeadPoint);
                            result = true;
                        }
                    }
                }
                return result;
            }
            return result;
        }

        private static void Method18(BevelCuttingType type, IDrawObject geometry, double angleDelta, bool leadIn)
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

        private bool ValidateLinkedLead(CamCanvas camCanvas, LeadPoint leadPoint_4, LeadPoint leadPoint_5, int int_2, SelectedLeadPoint selection)
        {
            bool bool_4 = selection.IsLeadOutSelected;
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!bool_4) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (leadPoint_4 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                bool flag;
                if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
                {
                    flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, leadPoint_5.Type);
                }
                if (!flag)
                {
                    bool flag2 = !bevelCloseShapeLeadPoint.RequireOriginalSideCloseShape().IsOuterShape;
                    if (leadPoint_5 is not BevelCloseShapeLeadPoint { BevelLeadPoints.Count: > 0 } bevelCloseShapeLeadPoint2)
                    {
                        return false;
                    }
                    LeadPoint leadPoint_6 = bevelCloseShapeLeadPoint2.BevelLeadPoints[0];
                    bool flag3;
                    if (flag3 = ValidateModifiedLead(leadPoint_6, flag2, bool_4))
                    {
                        flag3 = LeadHelper.AreLeadPointsInsideSheet(leadPoint_6, checkLeadPointValidation_);
                    }
                    if (flag3)
                    {
                        flag3 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_6);
                        CAxisHelper.UpdateCAxisAngles(leadPoint_6);
                    }
                    if (flag3)
                    {
                        List<CAMShapeTool> ienumerable_ = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                           where camshapeTool_0.UniqueID != leadPoint_5.RequireCamShape().UniqueID
                                                           select camshapeTool_0];
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_6, ienumerable_))
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[int_2] = leadPoint_4;
                            });
                            if (LeadPartCheckState.bool_3)
                            {
                                camCanvas.ToolPath[int_2] = leadPoint_5;
                                return true;
                            }
                            return false;
                        }
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[int_2] = leadPoint_4;
                        });
                        camCanvas.ToolPath[int_2] = leadPoint_5;
                        return true;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[int_2] = leadPoint_4;
                    });
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[int_2] = leadPoint_4;
                });
                camCanvas.ToolPath[int_2] = leadPoint_5;
                return true;
            }
            if (leadPoint_5 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
            {
                LeadPoint? leadPoint_7 = null;
                foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
                {
                    if (selection.ChildLeadPoint is LastCutEdgeLeadPoint originalEdge && originalEdge.Type == lastCutEdgeLeadPoint.Type && originalEdge.HasLastCut == lastCutEdgeLeadPoint.HasLastCut)
                    {
                        leadPoint_7 = lastCutEdgeLeadPoint;
                        break;
                    }
                }
                if (leadPoint_7 != null)
                {
                    CloseShapeTool? closeShapeTool = LastCutEdgeHelper.Smethod_0(lastCutCloseShapeLeadPoint, leadPoint_7.Type);
                    if (lastCutCloseShapeLeadPoint.OriginalDrawObject is not CloseShapeTool contour || closeShapeTool == null)
                    {
                        return false;
                    }
                    bool flag4 = !contour.IsOuterShape;
                    closeShapeTool.IsOuterShape = contour.IsOuterShape;
                    bool flag5;
                    if (flag5 = ValidateModifiedLead(leadPoint_7, flag4, bool_4))
                    {
                        flag5 = LeadHelper.AreLeadPointsInsideSheet(leadPoint_7, checkLeadPointValidation_);
                    }
                    if (flag5)
                    {
                        flag5 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_7);
                        CAxisHelper.UpdateCAxisAngles(leadPoint_7);
                    }
                    if (flag5)
                    {
                        List<CAMShapeTool> ienumerable_2 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                            where camshapeTool_0.UniqueID != leadPoint_5.RequireCamShape().UniqueID
                                                            select camshapeTool_0];
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_7, ienumerable_2))
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[int_2] = leadPoint_4;
                            });
                            if (LeadPartCheckState.bool_3)
                            {
                                camCanvas.ToolPath[int_2] = leadPoint_5;
                                return true;
                            }
                            return false;
                        }
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[int_2] = leadPoint_4;
                        });
                        camCanvas.ToolPath[int_2] = leadPoint_5;
                        return true;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[int_2] = leadPoint_4;
                    });
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[int_2] = leadPoint_4;
                });
                camCanvas.ToolPath[int_2] = leadPoint_5;
                return true;
            }
            if (leadPoint_5 is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
            {
                if (microJointCloseShapeLeadPoint.OriginalDrawObject is not CloseShapeTool contour)
                {
                    return false;
                }
                bool flag6 = !contour.IsOuterShape;
                // Rebuild the connecting geometry on the edited micro-joint lead.
                _ = MicroJointHelper.Smethod5(microJointCloseShapeLeadPoint, bool_0: true);
                LeadPoint? leadPoint_8 = null;
                foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                {
                    if (LeadHelper.AreOnSameEdges(selection.ChildLeadPoint, microJointLeadPoint))
                    {
                        leadPoint_8 = microJointLeadPoint;
                        break;
                    }
                }
                if (leadPoint_8 != null)
                {
                    bool flag7;
                    if (flag7 = ValidateModifiedLead(leadPoint_8, flag6, bool_4))
                    {
                        flag7 = LeadHelper.AreLeadPointsInsideSheet(leadPoint_8, checkLeadPointValidation_);
                    }
                    if (flag7)
                    {
                        flag7 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_8);
                        CAxisHelper.UpdateCAxisAngles(leadPoint_8);
                    }
                    if (flag7)
                    {
                        List<CAMShapeTool> ienumerable_3 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                            where camshapeTool_0.UniqueID != leadPoint_5.RequireCamShape().UniqueID
                                                            select camshapeTool_0];
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_8, ienumerable_3))
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[int_2] = leadPoint_4;
                            });
                            if (LeadPartCheckState.bool_3)
                            {
                                camCanvas.ToolPath[int_2] = leadPoint_5;
                                return true;
                            }
                            return false;
                        }
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[int_2] = leadPoint_4;
                        });
                        camCanvas.ToolPath[int_2] = leadPoint_5;
                        return true;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[int_2] = leadPoint_4;
                    });
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[int_2] = leadPoint_4;
                });
                camCanvas.ToolPath[int_2] = leadPoint_5;
                return true;
            }
            if (leadPoint_5 is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                if (cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject is not CloseShapeTool contour)
                {
                    return false;
                }
                bool flag8 = !contour.IsOuterShape;
                _ = CutEdgeNotCutEdgeHelper.ToCloseShape(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                LeadPoint? leadPoint_9 = null;
                foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                {
                    if (LeadHelper.AreOnSameEdges(selection.ChildLeadPoint, cutEdgeNotCutEdgeLeadPoint))
                    {
                        leadPoint_9 = cutEdgeNotCutEdgeLeadPoint;
                        break;
                    }
                }
                if (leadPoint_9 != null)
                {
                    bool flag9;
                    if (!(flag9 = ValidateModifiedLead(leadPoint_9, flag8, bool_4)))
                    {
                        LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                    }
                    flag9 = true;
                    if (flag9 = LeadHelper.AreLeadPointsInsideSheet(leadPoint_9, checkLeadPointValidation_))
                    {
                        flag9 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_9);
                        CAxisHelper.UpdateCAxisAngles(leadPoint_9);
                    }
                    if (flag9)
                    {
                        List<CAMShapeTool> ienumerable_4 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                            where camshapeTool_0.UniqueID != leadPoint_5.RequireCamShape().UniqueID
                                                            select camshapeTool_0];
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_9, ienumerable_4))
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[int_2] = leadPoint_4;
                            });
                            if (LeadPartCheckState.bool_3)
                            {
                                camCanvas.ToolPath[int_2] = leadPoint_5;
                                return true;
                            }
                            return false;
                        }
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[int_2] = leadPoint_4;
                        });
                        camCanvas.ToolPath[int_2] = leadPoint_5;
                        return true;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[int_2] = leadPoint_4;
                    });
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[int_2] = leadPoint_4;
                });
                camCanvas.ToolPath[int_2] = leadPoint_5;
                return true;
            }
            if (leadPoint_5 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> list_ = [.. from camshapeTool_0 in camCanvas.GetCurrentCamShapes()
                                            where camshapeTool_0.UniqueID != leadPoint_5.RequireCamShape().UniqueID && camshapeTool_0.CommoncutGroupId != leadPoint_5.RequireCamShape().CommoncutGroupId
                                            select camshapeTool_0];
                bool flag10 = false;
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
                    Tuple<bool, bool> tuple = LeadHelper.ValidateEditedCommonCutLead(selection.IsLeadOutSelected, autoOrderedCommonCutCloseShapeLeadPoint, leadPoint, list_, ref flag10);
                    if (tuple.Item1 && tuple.Item2)
                    {
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[int_2] = leadPoint_4;
                        });
                        camCanvas.ToolPath[int_2] = leadPoint_5;
                        return true;
                    }
                    if (!tuple.Item2)
                    {
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[int_2] = leadPoint_4;
                        });
                        if (flag10)
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            if (LeadPartCheckState.bool_3)
                            {
                                camCanvas.ToolPath[int_2] = leadPoint_5;
                                return true;
                            }
                            return false;
                        }
                        return false;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[int_2] = leadPoint_4;
                    });
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[int_2] = leadPoint_4;
                });
                return false;
            }
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_5.DrawObjects);
            if (closeShapeFromShapes is null)
            {
                return false;
            }
            bool flag11 = leadPoint_5 is not OuterCloseShapeLeadPoint;
            bool flag12;
            if (flag12 = ValidateModifiedLead(leadPoint_5, flag11, bool_4))
            {
                flag12 = LeadHelper.AreLeadPointsInsideSheet(leadPoint_5, checkLeadPointValidation_);
            }
            if (flag12)
            {
                flag12 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_5);
                CAxisHelper.UpdateCAxisAngles(leadPoint_5);
            }
            if (flag12)
            {
                List<CAMShapeTool> ienumerable_5 = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
                                                    where camshapeTool_0.UniqueID != leadPoint_5.RequireCamShape().UniqueID
                                                    select camshapeTool_0];
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_5, ienumerable_5))
                {
                    _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        camCanvas.ToolPath[int_2] = leadPoint_4;
                    });
                    if (LeadPartCheckState.bool_3)
                    {
                        camCanvas.ToolPath[int_2] = leadPoint_5;
                        return true;
                    }
                    return false;
                }
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[int_2] = leadPoint_4;
                });
                camCanvas.ToolPath[int_2] = leadPoint_5;
                return true;
            }
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                camCanvas.ToolPath[int_2] = leadPoint_4;
            });
            return false;
        }

        private static bool Method20(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint)
        {
            CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = (!selectedLeadPoint.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly;
            if (selectedLeadPoint.OriginalLeadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
            {
                bool flag;
                if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
                {
                    flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, selectedLeadPoint.Type);
                }
                if (!flag)
                {
                    bool flag2 = !bevelCloseShapeLeadPoint.RequireOriginalSideCloseShape().IsOuterShape;
                    LeadPoint leadPoint_ = selectedLeadPoint.RequireChildLeadPoint();
                    bool flag3;
                    if (flag3 = ValidateModifiedLead(leadPoint_, flag2, selectedLeadPoint.IsLeadOutSelected))
                    {
                        flag3 = LeadHelper.AreLeadPointsInsideSheet(leadPoint_, checkLeadPointValidation_);
                    }
                    if (flag3)
                    {
                        flag3 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_);
                        CAxisHelper.UpdateCAxisAngles(leadPoint_);
                        if (selectedLeadPoint.RequireChildLeadPoint().IsModified)
                        {
                            LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.RequireChildLeadPoint(), selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.RequireChildLeadPoint().LeadOutObject : selectedLeadPoint.RequireChildLeadPoint().LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                        }
                    }
                    if (flag3)
                    {
                        List<CAMShapeTool> ienumerable_ = [.. from camshapeTool_0 in camCanvas.GetCurrentCamShapes()
                                                           where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                           select camshapeTool_0];
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_, ienumerable_))
                        {
                            _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                            {
                                camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                            });
                            if (LeadPartCheckState.bool_3)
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
                bool flag5;
                if (flag5 = LeadStrategyHelper.TryApplyLeadBevels(childLeadPoint))
                {
                    flag5 = LeadHelper.AreLeadPointsInsideSheet(childLeadPoint, checkLeadPointValidation_);
                }
                if (flag5)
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
                LeadPoint leadPoint_2 = selectedLeadPoint.RequireChildLeadPoint();
                if (selectedLeadPoint.LeadPoint is not LastCutCloseShapeLeadPoint { OriginalDrawObject: CloseShapeTool contour } edited
                    || LastCutEdgeHelper.Smethod_0(edited, leadPoint_2.Type) is not { } closeShapeTool)
                {
                    RestorePreview(camCanvas, selectedLeadPoint);
                    return false;
                }
                bool flag6 = !contour.IsOuterShape;
                closeShapeTool.IsOuterShape = contour.IsOuterShape;
                bool flag7;
                if (flag7 = ValidateModifiedLead(leadPoint_2, flag6, selectedLeadPoint.IsLeadOutSelected))
                {
                    flag7 = LeadHelper.AreLeadPointsInsideSheet(leadPoint_2, checkLeadPointValidation_);
                }
                if (flag7)
                {
                    flag7 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_2);
                    CAxisHelper.UpdateCAxisAngles(leadPoint_2);
                    if (selectedLeadPoint.RequireChildLeadPoint().IsModified)
                    {
                        LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.RequireChildLeadPoint(), selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.RequireChildLeadPoint().LeadOutObject : selectedLeadPoint.RequireChildLeadPoint().LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                    }
                }
                if (flag7)
                {
                    List<CAMShapeTool> ienumerable_2 = [.. from camshapeTool_0 in camCanvas.GetCurrentCamShapes()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                        select camshapeTool_0];
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_2, ienumerable_2))
                    {
                        _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                        });
                        if (LeadPartCheckState.bool_3)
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
                LeadPoint leadPoint_3 = selectedLeadPoint.RequireChildLeadPoint();
                if (selectedLeadPoint.LeadPoint is not MicroJointCloseShapeLeadPoint { OriginalDrawObject: CloseShapeTool contour } edited
                    || MicroJointHelper.Smethod5(edited, bool_0: true) is not { } closeShapeTool2)
                {
                    RestorePreview(camCanvas, selectedLeadPoint);
                    return false;
                }
                bool flag8 = !contour.IsOuterShape;
                closeShapeTool2.IsOuterShape = contour.IsOuterShape;
                bool flag9;
                if (flag9 = ValidateModifiedLead(leadPoint_3, flag8, selectedLeadPoint.IsLeadOutSelected))
                {
                    flag9 = LeadHelper.AreLeadPointsInsideSheet(leadPoint_3, checkLeadPointValidation_);
                }
                if (flag9)
                {
                    flag9 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_3);
                    CAxisHelper.UpdateCAxisAngles(leadPoint_3);
                    if (selectedLeadPoint.RequireChildLeadPoint().IsModified)
                    {
                        LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.RequireChildLeadPoint(), selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.RequireChildLeadPoint().LeadOutObject : selectedLeadPoint.RequireChildLeadPoint().LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                    }
                }
                if (flag9)
                {
                    List<CAMShapeTool> ienumerable_3 = [.. from camshapeTool_0 in camCanvas.GetCurrentCamShapes()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                        select camshapeTool_0];
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_3, ienumerable_3))
                    {
                        _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                        });
                        if (LeadPartCheckState.bool_3)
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
                LeadPoint leadPoint_4 = selectedLeadPoint.RequireChildLeadPoint();
                if (selectedLeadPoint.LeadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint { OriginalDrawObject: CloseShapeTool contour } edited
                    || CutEdgeNotCutEdgeHelper.ToCloseShape(edited) is not { } closeShapeTool3)
                {
                    RestorePreview(camCanvas, selectedLeadPoint);
                    return false;
                }
                bool flag10 = !contour.IsOuterShape;
                closeShapeTool3.IsOuterShape = contour.IsOuterShape;
                bool flag11;
                if (!(flag11 = ValidateModifiedLead(leadPoint_4, flag10, selectedLeadPoint.IsLeadOutSelected)))
                {
                    LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                }
                flag11 = true;
                if (flag11 = LeadHelper.AreLeadPointsInsideSheet(leadPoint_4, checkLeadPointValidation_))
                {
                    flag11 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_4);
                    CAxisHelper.UpdateCAxisAngles(leadPoint_4);
                    if (selectedLeadPoint.RequireChildLeadPoint().IsModified)
                    {
                        LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.RequireChildLeadPoint(), selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.RequireChildLeadPoint().LeadOutObject : selectedLeadPoint.RequireChildLeadPoint().LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                    }
                }
                if (flag11)
                {
                    List<CAMShapeTool> ienumerable_4 = [.. from camshapeTool_0 in camCanvas.GetCurrentCamShapes()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                        select camshapeTool_0];
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_4, ienumerable_4))
                    {
                        _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                        });
                        if (LeadPartCheckState.bool_3)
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
                List<CAMShapeTool> list_ = [.. from camshapeTool_0 in camCanvas.GetCurrentCamShapes()
                                            where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID && camshapeTool_0.CommoncutGroupId != selectedLeadPoint.LeadPoint.RequireCamShape().CommoncutGroupId
                                            select camshapeTool_0];
                bool flag12 = false;
                Tuple<bool, bool> tuple = LeadHelper.ValidateEditedCommonCutLead(selectedLeadPoint.IsLeadOutSelected, edited, editedChild, list_, ref flag12);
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
                    if (flag12)
                    {
                        _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                        if (LeadPartCheckState.bool_3)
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
                bool flag13 = selectedLeadPoint.LeadPoint is not OuterCloseShapeLeadPoint;
                LeadPoint leadPoint_5 = selectedLeadPoint.LeadPoint;
                bool flag14;
                if (flag14 = ValidateModifiedLead(leadPoint_5, flag13, selectedLeadPoint.IsLeadOutSelected))
                {
                    flag14 = LeadHelper.AreLeadPointsInsideSheet(leadPoint_5, checkLeadPointValidation_);
                }
                if (flag14)
                {
                    flag14 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_5);
                    CAxisHelper.UpdateCAxisAngles(leadPoint_5);
                    if (selectedLeadPoint.LeadPoint.IsModified)
                    {
                        LeadPoint.UpdateLeadObjectLength(selectedLeadPoint.LeadPoint, selectedLeadPoint.IsLeadOutSelected ? selectedLeadPoint.LeadPoint.LeadOutObject : selectedLeadPoint.LeadPoint.LeadInObject, selectedLeadPoint.IsLeadOutSelected);
                    }
                }
                if (flag14)
                {
                    List<CAMShapeTool> ienumerable_5 = [.. from camshapeTool_0 in camCanvas.GetCurrentCamShapes()
                                                        where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                        select camshapeTool_0];
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint.LeadPoint, ienumerable_5))
                    {
                        _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                        camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                        {
                            camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                        });
                        if (LeadPartCheckState.bool_3)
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
            List<CAMShapeTool> ienumerable_6 = [.. from camshapeTool_0 in camCanvas.GetCurrentCamShapes()
                                                where camshapeTool_0.UniqueID != selectedLeadPoint.LeadPoint.RequireCamShape().UniqueID
                                                select camshapeTool_0];
            if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint.LeadPoint, ienumerable_6))
            {
                _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    camCanvas.ToolPath[selectedLeadPoint.LeadPointIndex] = selectedLeadPoint.OriginalLeadPoint;
                });
                if (LeadPartCheckState.bool_3)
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

        private static bool Method22(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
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

        private static bool Method23(LeadPoint leadPoint)
        {
            return leadPoint is not MarkingShapeLeadPoint or OpenShapeLeadPoint && Method24(leadPoint);
        }

        internal async Task ModifyLeadViaInputDialog(SelectedLeadPoint lead)
        {
            if (CurrentCanvas is not CamCanvas canvas || !Method24(lead.OriginalLeadPoint))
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
            Method26(lead, input.LeadInLength);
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

        private static bool Method24(LeadPoint leadPoint)
        {
            return leadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint
                || leadPoint.OriginalDrawObject is not CloseShapeTool contour
                || !CommonCutHelper.HasCommonCut(contour);
        }

        private void Method26(SelectedLeadPoint selection, double length)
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
                if (Method27(selection, length) && Method20(canvas, selection) && MApplyOperationMode is
                    CommonEnums.ApplyOperationMode.SamePositionParts or CommonEnums.ApplyOperationMode.AllIdenticalParts)
                {
                    bool samePosition = MApplyOperationMode == CommonEnums.ApplyOperationMode.SamePositionParts;
                    if (selection.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint { IsSliceCut: true })
                    {
                        Method29(canvas, selection, samePosition, length);
                    }
                    else
                    {
                        Method28(canvas, selection, samePosition, length);
                    }
                }
            }
            finally
            {
                undo.CompleteCommandBunch();
            }
        }

        private bool Method27(SelectedLeadPoint selection, double length)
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
                Method33(edited, CurrentCanvas.ConfigurationSettings);
            }
            edited.IsModified = true;
            return true;
        }

        private void Method28(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint_1, bool bool_4, double double_0)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint_1.OriginalLeadPoint.RequireCamShape();
            List<CloseShapeTool>? list = selectedLeadPoint_1.OriginalLeadPoint.OriginalDrawObject is CloseShapeTool contour
                ? selectedLeadPoint_1.OriginalLeadPoint switch
                {
                    OpenShapeLeadPoint => ShapeHelper.GetOtherContours(selectedLeadPoint_1.Type, contour, camShape.CAMShapeParam.OpenShapes),
                    MarkingShapeLeadPoint => ShapeHelper.GetOtherContours(selectedLeadPoint_1.Type, contour, camShape.CAMShapeParam.MarkingShapes),
                    _ => ShapeHelper.GetOtherInnerContours(camShape, contour, selectedLeadPoint_1.Type)
                }
                : null;
            Method32(camCanvas, toolPath, list, selectedLeadPoint_1, double_0);
            foreach (LeadPoint item in toolPath.ToList())
            {
                if (Smethod0(selectedLeadPoint_1, item, bool_4))
                {
                    item.RequireCamShape().UpdateMeasurementsAndLocation();
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_1, item, toolPath, camCanvas);
                    if (selectedLeadPoint != null && !selectedLeadPoint.LeadPointIndex.Equals(-1) && Method27(selectedLeadPoint, double_0))
                    {
                        _ = Method20(camCanvas, selectedLeadPoint);
                        List<CloseShapeTool>? closeShapes = list == null ? null : selectedLeadPoint_1.OriginalLeadPoint is OpenShapeLeadPoint
                            ? ShapeHelper.ApplyRotationToContours(selectedLeadPoint_1.Type, list, item.RequireCamShape().CAMShapeParam.OpenShapes)
                            : (selectedLeadPoint_1.OriginalLeadPoint is not MarkingShapeLeadPoint) ? ShapeHelper.ApplyRotationToInnerContours(item.RequireCamShape(), list, selectedLeadPoint_1.Type) : ShapeHelper.ApplyRotationToContours(selectedLeadPoint_1.Type, list, item.RequireCamShape().CAMShapeParam.MarkingShapes);
                        Method32(camCanvas, toolPath, closeShapes, selectedLeadPoint_1, double_0);
                        ShapeHelper.ResetRotationAngles(closeShapes);
                    }
                }
            }
            ShapeHelper.ResetRotationAngles(list);
        }

        private void Method29(CamCanvas camCanvas, SelectedLeadPoint selectedLeadPoint, bool bool_4, double double_0)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            CAMShapeTool camShape = selectedLeadPoint.OriginalLeadPoint.RequireCamShape();
            List<AutoOrderedCommonCutCloseShapeLeadPoint> source = [.. from autoOrderedCommonCutCloseShapeLeadPoint_0 in toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()
                                                                    where autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut
                                                                    select autoOrderedCommonCutCloseShapeLeadPoint_0];
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list = [.. from autoOrderedCommonCutCloseShapeLeadPoint_0 in source
                                                                        group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId into igrouping_0
                                                                        select igrouping_0.ToList()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> list_ = [.. camCanvas.GetCamShapes()];
            if (selectedLeadPoint.OriginalLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint original
                || selectedLeadPoint.LeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint
                || selectedLeadPoint.ChildLeadPoint is not AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
            {
                return;
            }
            if (!autoOrderedCommonCutLeadPoint.IsOuterLead)
            {
                List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list2 = [];
                for (int num = 0; num < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; num++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num];
                    if (autoOrderedCommonCutLeadPoint2 != null && autoOrderedCommonCutLeadPoint2 != autoOrderedCommonCutLeadPoint && autoOrderedCommonCutLeadPoint2.IsOuterLead == autoOrderedCommonCutLeadPoint.IsOuterLead)
                    {
                        CloseShapeTool? closeShapeTool = autoOrderedCommonCutLeadPoint2.OriginalSideCloseShape;
                        closeShapeTool ??= autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool;
                        if (closeShapeTool != null && ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool))
                        {
                            list2.Add(Tuple.Create(autoOrderedCommonCutLeadPoint2, num));
                        }
                    }
                }
                if (list2 != null && list2.Count > 0)
                {
                    _ = Method30(selectedLeadPoint.IsLeadOutSelected, selectedLeadPoint.LeadPointIndex, camCanvas, original, autoOrderedCommonCutCloseShapeLeadPoint, selectedLeadPoint.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, list2, toolPath, list_, double_0);
                }
            }
            for (int num2 = 0; num2 < list.Count; num2++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> autoOrderedCommonCutCloseShapeLeadPoints = list[num2];
                if (autoOrderedCommonCutCloseShapeLeadPoints == null || autoOrderedCommonCutCloseShapeLeadPoints.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoints.FirstOrDefault();
                if (autoOrderedCommonCutCloseShapeLeadPoint2 == null || camShape.CommoncutGroupId == autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().CommoncutGroupId || (autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().UniqueID != camShape.UniqueID && autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().Id != camShape.Id && Convert.ToString(autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)))
                {
                    continue;
                }
                int autoOrderedCommonCutCloseShapeLeadPoint2Index = toolPath.IndexOf(autoOrderedCommonCutCloseShapeLeadPoint2);
                if (autoOrderedCommonCutCloseShapeLeadPoint2Index < 0 || (bool_4 && !ShapeHelper.HasSameRotation(camShape, autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape())) || autoOrderedCommonCutCloseShapeLeadPoint2.Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint3)
                {
                    continue;
                }
                autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().UpdateMeasurementsAndLocation();
                List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list4 = [];
                for (int num4 = 0; num4 < autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints.Count; num4++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint3 = autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints[num4];
                    if (autoOrderedCommonCutLeadPoint3 != null && autoOrderedCommonCutLeadPoint.IsOuterLead == autoOrderedCommonCutLeadPoint3.IsOuterLead)
                    {
                        CloseShapeTool? closeShape = autoOrderedCommonCutLeadPoint3.OriginalSideCloseShape;
                        closeShape ??= autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool;
                        if (closeShape != null && ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool))
                        {
                            list4.Add(Tuple.Create(autoOrderedCommonCutLeadPoint3, num4));
                        }
                    }
                }
                if (list4 != null && list4.Count != 0)
                {
                    _ = Method30(selectedLeadPoint.IsLeadOutSelected, autoOrderedCommonCutCloseShapeLeadPoint2Index, camCanvas, autoOrderedCommonCutCloseShapeLeadPoint2, autoOrderedCommonCutCloseShapeLeadPoint3, selectedLeadPoint.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, list4, toolPath, list_, double_0);
                }
            }
        }

        private bool Method30(bool bool_4, int int_2, CamCanvas camCanvas, AutoOrderedCommonCutCloseShapeLeadPoint firstAutoOrderedCommonCutCloseShapeLeadPoint, AutoOrderedCommonCutCloseShapeLeadPoint secondAutoOrderedCommonCutCloseShapeLeadPoint, LeadPoint? leadPoint, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0, List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list_0, ToolPath toolPath, List<CAMShapeTool> camShapes, double double_0)
        {
            if (secondAutoOrderedCommonCutCloseShapeLeadPoint != null && leadPoint != null && autoOrderedCommonCutLeadPoint_0 != null && list_0 != null)
            {
                bool flag = false;
                int num = 0;
                while (true)
                {
                    if (num < list_0.Count)
                    {
                        int item = list_0[num].Item2;
                        AutoOrderedCommonCutLeadPoint item2 = list_0[num].Item1;
                        if (Method31(bool_4, item2, double_0))
                        {
                            Tuple<bool, bool> tuple = LeadHelper.ValidateEditedCommonCutLead(bool_4, secondAutoOrderedCommonCutCloseShapeLeadPoint, item2, camShapes, ref flag);
                            if (!tuple.Item1 || !tuple.Item2)
                            {
                                break;
                            }
                            secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.RemoveAt(item);
                            secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Insert(item, item2);
                            num++;
                            continue;
                        }
                        return false;
                    }
                    camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        toolPath[int_2] = firstAutoOrderedCommonCutCloseShapeLeadPoint;
                    });
                    toolPath[int_2] = secondAutoOrderedCommonCutCloseShapeLeadPoint;
                    return true;
                }
                return false;
            }
            return false;
        }

        private bool Method31(bool bool_4, LeadPoint leadPoint, double double_0)
        {
            IDrawObject drawObject = bool_4 ? leadPoint.RequireLeadOutObject() : leadPoint.RequireLeadInObject();
            if (drawObject is ArcTool)
            {
                if (drawObject is not ArcTool arcTool)
                {
                    return false;
                }
                ArcParameter arcParameter = (ArcParameter)arcTool.ArcParam.CloneParameter();
                if (double_0.EqualsInPrecision4(0.0))
                {
                    if (!bool_4)
                    {
                        ArcParameter arcParameter2 = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndPoint, arcParameter.EndPoint, arcParameter.Direction)
                        {
                            Bevel = BevelShapeHelper.CloneBevelParameters(arcTool.ArcParam.Bevel)
                        };
                        arcParameter = arcParameter2;
                    }
                }
                else
                {
                    double arcSweepAngle = ArcHelper.GetArcSweepAngle(arcParameter.Radius, double_0);
                    if (!bool_4)
                    {
                        double double_1 = arcParameter.EndAngle - arcSweepAngle;
                        UnitPoint a = CircleHelper.PointOnCircle(arcParameter.CenterPoint, arcParameter.Radius, ConversionHelper.DegressToRadians(double_1));
                        ArcParameter arcParameter3 = new(arcParameter.CenterPoint, arcParameter.Radius, a, arcParameter.EndPoint, arcParameter.Direction)
                        {
                            Bevel = BevelShapeHelper.CloneBevelParameters(arcTool.ArcParam.Bevel)
                        };
                        arcParameter = arcParameter3;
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
                if (double_0.EqualsInPrecision4(0.0))
                {
                    if (!bool_4)
                    {
                        lineParameter.StartPoint = lineParameter.EndPoint;
                    }
                }
                else if (!bool_4)
                {
                    UnitPoint startPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(num + 180.0), double_0, roundToWhole: false);
                    lineParameter.StartPoint = startPoint;
                }
                drawObject.ShapeParam = lineParameter;
            }
            if (bool_4)
            {
                leadPoint.LeadOutObject = drawObject;
                leadPoint.LeadOutLength = double_0;
            }
            else
            {
                leadPoint.LeadInObject = drawObject;
                leadPoint.LeadInLength = double_0;
                Method33(leadPoint, CurrentCanvas.ConfigurationSettings);
            }
            return true;
        }

        private void Method32(CamCanvas camCanvas, ToolPath toolPath, List<CloseShapeTool>? closeShapes, SelectedLeadPoint selectedLeadPoint_1, double double_0)
        {
            if (closeShapes == null || closeShapes.Count == 0)
            {
                return;
            }
            foreach (CloseShapeTool item in closeShapes)
            {
                LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(item.Id, selectedLeadPoint_1.Type);
                if (leadPoint != null)
                {
                    SelectedLeadPoint? selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_1, leadPoint, toolPath, camCanvas);
                    if (selectedLeadPoint != null && Method27(selectedLeadPoint, double_0))
                    {
                        _ = Method20(camCanvas, selectedLeadPoint);
                    }
                }
            }
        }

        private static bool Smethod0(SelectedLeadPoint selectedLeadPoint, LeadPoint? leadPoint, bool bool_4)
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
            if (bool_4)
            {
                double double_ = leadPoint.RequireCamShape().RotationAngle + leadPoint.RequireCamShape().RotationAngleAdjusted;
                double double_2 = camShape.RotationAngle + camShape.RotationAngleAdjusted;
                bool flag = double_.EqualsInPrecision4Rounded(double_2);
                _ = leadPoint.RequireCamShape().RotationAngle % 360.0;
                _ = camShape.RotationAngle % 360.0;
                if (!flag)
                {
                    return false;
                }
            }
            return candidate.FamilyId == contour.FamilyId;
        }

        private static void Method33(LeadPoint leadPoint, Configuration configuration)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                configuration ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.Smethod1(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }

    }
}
