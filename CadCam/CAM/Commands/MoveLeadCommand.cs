using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class MoveLeadCommand : BaseCommand
    {
        private CommonEnums.ApplyOperationMode operationMode = CommonEnums.ApplyOperationMode.OnlyCurrentPart;

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseDown && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                await MoveAt(mousePoint).ConfigureAwait(true);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_APPLICATION_ON_THE_WINDOW"));
        }

        public MoveLeadCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public MoveLeadCommand(CommonEnums.ApplyOperationMode initialMode)
        {
            operationMode = initialMode;
        }

        internal async Task MoveAt(UnitPoint point)
        {
            bool checkIntersections = true;
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            if (camCanvas.CurrentShape != CommonEnums.EShape.LeadInLeadOut)
            {
                return;
            }
            ShapeFinder.ShapeHit? hit = ShapeFinder.FindBorderHit(camCanvas, point);
            if (hit == null)
            {
                return;
            }
            IDrawObject contour = hit.IDrawObject_0;
            CAMShapeTool part = hit.CAMShapeTool_0;
            bool isInner = hit.Boolean_0;
            LeadPoint? leadPoint = camCanvas.ToolPath.FindLeadPoint(contour);
            leadPoint ??= camCanvas.ToolPath.FindSlicingLeadPoint(part);
            if (leadPoint == null && hit.BevelCuttingType_0 != BevelCuttingType.Side && hit.IDrawObject_1 != null)
            {
                leadPoint = camCanvas.ToolPath.FindLeadPoint(hit.IDrawObject_1);
                if (leadPoint != null)
                {
                    contour = hit.IDrawObject_1;
                }
            }
            if (!CanMoveLead(leadPoint))
            {
                return;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            CommonEnums.ApplyOperationMode mode = await camCanvas.SelectPartScope(operationMode).ConfigureAwait(true);
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            if (mode == CommonEnums.ApplyOperationMode.Cancel)
            {
                return;
            }

            operationMode = mode;
            if (CurrentCanvas.CurrentCommand is ModifyLeadParentCommand parent)
            {
                parent.OperationMode = mode;
            }

            LeadHelper.SetLeadValidationParameters();
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (operationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    _ = MoveLead(camCanvas, part, contour, point, isInner, ref checkIntersections);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    MoveLeadInParts(camCanvas, part, contour, point, hit.Boolean_0, samePositionOnly: true);
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    MoveLeadInParts(camCanvas, part, contour, point, hit.Boolean_0, samePositionOnly: false);
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CAxisHelper.ShowInvalidCAxisWarningMessage(camCanvas);
        }

        private static bool MoveLead(CamCanvas camCanvas, CAMShapeTool camShape, IDrawObject? drawObject, UnitPoint point, bool isInner, ref bool isCheckIntersectionWithOtherShapes)
        {
            return LeadHelper.MoveLeadPointManually(drawObject, camShape, point, camCanvas, isInner, ref isCheckIntersectionWithOtherShapes);
        }

        private static void MoveLeadInParts(CamCanvas camCanvas, CAMShapeTool camShape, IDrawObject drawObject, UnitPoint point, bool isInner, bool samePositionOnly)
        {
            Configuration configuration = Configuration.GetConfiguration();
            ToolPath toolPath = camCanvas.ToolPath;
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            bool isCommonCut = camShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
            camShape.UpdateMeasurementsAndLocation();
            UnitPoint center = camShape.CenterOfGravityPoint;
            UnitPoint firstPoint = UnitPoint.Empty;
            UnitPoint secondPoint = UnitPoint.Empty;
            UnitPoint thirdPoint = UnitPoint.Empty;
            UnitPoint fourthPoint = UnitPoint.Empty;
            double baseRotation = 0.0;
            if (camShape.RotationAngle != 0.0)
            {
                baseRotation = camShape.RotationAngle;
                firstPoint = PointHelper.GetRotatedPoint(point, center, (double)configuration.FirstRotation - baseRotation);
                secondPoint = PointHelper.GetRotatedPoint(point, center, (double)configuration.SecondRotation - baseRotation);
                thirdPoint = PointHelper.GetRotatedPoint(point, center, (double)configuration.ThirdRotation - baseRotation);
                fourthPoint = PointHelper.GetRotatedPoint(point, center, (double)configuration.FourthRotation - baseRotation);
            }
            else
            {
                switch (camShape.Rotation)
                {
                    case 0:
                    case 1:
                        baseRotation = configuration.FirstRotation;
                        firstPoint = point;
                        secondPoint = PointHelper.GetRotatedPoint(point, center, configuration.SecondRotation - configuration.FirstRotation);
                        thirdPoint = PointHelper.GetRotatedPoint(point, center, configuration.ThirdRotation - configuration.FirstRotation);
                        fourthPoint = PointHelper.GetRotatedPoint(point, center, configuration.FourthRotation - configuration.FirstRotation);
                        break;
                    case 2:
                        baseRotation = configuration.SecondRotation;
                        firstPoint = PointHelper.GetRotatedPoint(point, center, configuration.FirstRotation - configuration.SecondRotation);
                        secondPoint = point;
                        thirdPoint = PointHelper.GetRotatedPoint(point, center, configuration.ThirdRotation - configuration.SecondRotation);
                        fourthPoint = PointHelper.GetRotatedPoint(point, center, configuration.FourthRotation - configuration.SecondRotation);
                        break;
                    case 3:
                        baseRotation = configuration.ThirdRotation;
                        firstPoint = PointHelper.GetRotatedPoint(point, center, configuration.FirstRotation - configuration.ThirdRotation);
                        secondPoint = PointHelper.GetRotatedPoint(point, center, configuration.SecondRotation - configuration.ThirdRotation);
                        thirdPoint = point;
                        fourthPoint = PointHelper.GetRotatedPoint(point, center, configuration.FourthRotation - configuration.ThirdRotation);
                        break;
                    case 4:
                        baseRotation = configuration.FourthRotation;
                        firstPoint = PointHelper.GetRotatedPoint(point, center, configuration.FirstRotation - configuration.FourthRotation);
                        secondPoint = PointHelper.GetRotatedPoint(point, center, configuration.SecondRotation - configuration.FourthRotation);
                        thirdPoint = PointHelper.GetRotatedPoint(point, center, configuration.ThirdRotation - configuration.FourthRotation);
                        fourthPoint = point;
                        break;
                    default:
                        break;
                }
            }
            if (!isCommonCut)
            {
                List<CloseShapeTool>? innerContours = null;
                if (drawObject is CloseShapeTool outline)
                {
                    innerContours = ShapeHelper.GetOtherInnerContours(camShape, outline, BevelCuttingType.Side);
                    MoveContourGroupLeads(camCanvas, toolPath, innerContours, outline, point, leadPointValidityInput.IsCheckIntersectionWithOtherShapes, isInner);
                }
                if (BevelShapeHelper.HasAnyBevelCloseShape(camShape))
                {
                    bool isCheckIntersectionWithOtherShapes = false;
                    _ = MoveLead(camCanvas, camShape, drawObject as CloseShapeTool, point, isInner, ref isCheckIntersectionWithOtherShapes);
                }
                List<LeadPoint> leadPoints = [.. toolPath.Where(lead => lead is not AutoOrderedCommonCutCloseShapeLeadPoint)];
                for (int i = 1; i < leadPoints.Count; i++)
                {
                    LeadPoint leadPoint = leadPoints[i];
                    if (ReferenceEquals(camShape, leadPoint.CamShape))
                    {
                        continue;
                    }
                    if (!leadPointValidityInput.IsAllowedToContinue)
                    {
                        break;
                    }
                    if (!CanMoveLead(leadPoint))
                    {
                        continue;
                    }
                    if (samePositionOnly)
                    {
                        double otherRotation = leadPoint.RequireCamShape().RotationAngle + leadPoint.RequireCamShape().RotationAngleAdjusted;
                        double rotation = camShape.RotationAngle + camShape.RotationAngleAdjusted;
                        if (!otherRotation.EqualsInPrecision4Rounded(rotation))
                        {
                            continue;
                        }
                    }
                    if (leadPoint.RequireOriginalDrawObject().FamilyId != drawObject.FamilyId)
                    {
                        continue;
                    }
                    int leadIndex = toolPath.FindLeadPointIndex(leadPoint.OriginalDrawObject);
                    if (leadIndex != -1)
                    {
                        leadPoint.RequireCamShape().UpdateMeasurementsAndLocation();
                        UnitPoint mappedPoint = LeadHelper.MapPointBetweenParts(camShape, leadPoint.RequireCamShape(), center, point, firstPoint, secondPoint, thirdPoint, fourthPoint, baseRotation);
                        if (drawObject is CloseShapeTool)
                        {
                            _ = MoveLead(camCanvas, leadPoint.RequireCamShape(), leadPoint.OriginalDrawObject, mappedPoint, isInner, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                        }
                        if (innerContours != null)
                        {
                            List<CloseShapeTool>? rotatedContours = ShapeHelper.ApplyRotationToInnerContours(leadPoint.RequireCamShape(), innerContours, BevelCuttingType.Side);
                            CloseShapeTool? otherContour = leadPoint.OriginalDrawObject as CloseShapeTool;
                            MoveContourGroupLeads(camCanvas, toolPath, rotatedContours, otherContour, mappedPoint, leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                            ShapeHelper.ResetRotationAngles(rotatedContours);
                        }
                    }
                }
                ShapeHelper.ResetRotationAngles(innerContours);
            }
            if (!isCommonCut)
            {
                return;
            }
            List<AutoOrderedCommonCutCloseShapeLeadPoint> commonCutLeads = [.. toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()];
            List<AutoOrderedCommonCutCloseShapeLeadPoint> sliceCutLeads = [.. commonCutLeads.Where(lead => lead.IsSliceCut)];
            if (sliceCutLeads != null && sliceCutLeads.Count > 0)
            {
                if (isInner)
                {
                    MoveCommonCutInnerLeads(camCanvas, camShape, drawObject, center, point, firstPoint, secondPoint, thirdPoint, fourthPoint, baseRotation, leadPointValidityInput, samePositionOnly);
                }
                if (!isInner)
                {
                    MoveCommonCutOuterLeads(camCanvas, sliceCutLeads, camShape, drawObject, point, leadPointValidityInput, samePositionOnly);
                }
            }
            List<AutoOrderedCommonCutCloseShapeLeadPoint> sharedLeads = [.. commonCutLeads.Where(lead => !lead.IsSliceCut)];
            if (sharedLeads == null || sharedLeads.Count <= 0)
            {
                return;
            }
            if (isInner)
            {
                MoveCommonCutInnerLeads(camCanvas, camShape, drawObject, center, point, firstPoint, secondPoint, thirdPoint, fourthPoint, baseRotation, leadPointValidityInput, samePositionOnly);
            }
            if (isInner)
            {
                return;
            }
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> leadGroups = [.. from lead in sharedLeads
                                                                         group lead by lead.RequireCamShape().CommoncutGroupId into grouping
                                                                         select grouping.ToList()];
            List<AutoOrderedCommonCutCloseShapeLeadPoint>? ownGroup = leadGroups.FirstOrDefault(group => group?.Exists(lead => lead.CamShape == camShape) ?? false);
            if (ownGroup != null && ownGroup.Count > 0)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint? ownLead = ownGroup.FirstOrDefault(lead => lead.CamShape == camShape);
                if (ownLead != null && !isInner)
                {
                    _ = MoveLead(camCanvas, ownLead.RequireCamShape(), ownLead.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer(), point, isInner: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                    _ = leadGroups.Remove(ownGroup);
                }
            }
            for (int i = 0; i < leadGroups.Count; i++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> group = leadGroups[i];
                if (group == null || group.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? groupLead = group.FirstOrDefault();
                if (groupLead == null)
                {
                    continue;
                }
                if (!leadPointValidityInput.IsAllowedToContinue)
                {
                    break;
                }
                if ((!(groupLead.RequireCamShape().UniqueID != camShape.UniqueID) || !(groupLead.RequireCamShape().Id != camShape.Id) || !(Convert.ToString(groupLead.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture))) && (!samePositionOnly || ShapeHelper.HasSameRotation(camShape, groupLead.CamShape)) && !(groupLead.RequireOriginalDrawObject().FamilyId != drawObject.FamilyId))
                {
                    int leadIndex = toolPath.FindLeadPointIndex(groupLead.OriginalDrawObject);
                    if (leadIndex != -1)
                    {
                        groupLead.RequireCamShape().UpdateMeasurementsAndLocation();
                        UnitPoint mappedPoint = LeadHelper.MapPointBetweenParts(camShape, groupLead.RequireCamShape(), center, point, firstPoint, secondPoint, thirdPoint, fourthPoint, baseRotation);
                        _ = MoveLead(camCanvas, groupLead.RequireCamShape(), groupLead.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer(), mappedPoint, isInner: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                    }
                }
            }
        }

        private static void MoveCommonCutOuterLeads(CamCanvas camCanvas, List<AutoOrderedCommonCutCloseShapeLeadPoint> leads, CAMShapeTool camShape, IDrawObject contour, UnitPoint point, LeadPointValidityInput leadPointValidityInput, bool samePositionOnly)
        {
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            camShape.UpdateMeasurementsAndLocation();
            ToolPath toolPath = camCanvas.ToolPath;
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> leadGroups = [.. from lead in leads
                                                                        group lead by lead.RequireCamShape().CommoncutGroupId into grouping
                                                                        select grouping.ToList()];
            if (leadGroups == null || leadGroups.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> camShapes = [.. camCanvas.GetCamShapes()];
            int pickedIndex = -1;
            CloseShapeTool? pickedContour = null;
            AutoOrderedCommonCutLeadPoint? pickedEdge = null;
            Tuple<UnitPoint, UnitPoint, UnitPoint, UnitPoint>? rotationPoints = null;
            List<AutoOrderedCommonCutCloseShapeLeadPoint>? ownGroup = leadGroups.FirstOrDefault(group => group?.Exists(lead => lead.RequireCamShape().CommoncutGroupId == camShape.CommoncutGroupId) ?? false);
            if (ownGroup != null && ownGroup.Count > 0)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint? ownLead = ownGroup.FirstOrDefault(lead => lead.RequireCamShape().CommoncutGroupId == camShape.CommoncutGroupId);
                if (ownLead != null)
                {
                    AutoOrderedCommonCutCloseShapeLeadPoint pickedLead = ownLead;
                    for (int i = 0; i < pickedLead.AutoOrderedCommonCutLeadPoints.Count; i++)
                    {
                        AutoOrderedCommonCutLeadPoint edge = pickedLead.AutoOrderedCommonCutLeadPoints[i];
                        if (edge == null)
                        {
                            continue;
                        }
                        CloseShapeTool? edgeContour = edge.OriginalSideCloseShape;
                        edgeContour ??= edge.OriginalDrawObject as CloseShapeTool;
                        if (edgeContour == null || !edgeContour.PointInObject(camCanvas, point) || MicroJointHelper.HasMicroJoint(edgeContour))
                        {
                            continue;
                        }
                        for (int j = 0; j < edge.DrawObjects.Count; j++)
                        {
                            IDrawObject piece = edge.DrawObjects[j];
                            if (piece != null && piece.PointInObject(camCanvas, point) && piece.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && piece.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                            {
                                pickedEdge = edge;
                                break;
                            }
                        }
                        if (pickedEdge != null)
                        {
                            pickedIndex = i;
                            break;
                        }
                    }
                    if (pickedEdge == null || pickedIndex < 0)
                    {
                        return;
                    }
                    pickedContour = pickedEdge.OriginalSideCloseShape;
                    if (pickedContour == null)
                    {
                        return;
                    }
                    rotationPoints = GetPointPerRotation(configurationSettings, pickedContour, point, camShape.RotationAngle, camShape.Rotation);
                    List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> firstEdit = [Tuple.Create(pickedEdge, point, pickedIndex)];
                    List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> edits = firstEdit;
                    if (!pickedEdge.IsOuterLead)
                    {
                        for (int i = 0; i < pickedLead.AutoOrderedCommonCutLeadPoints.Count; i++)
                        {
                            AutoOrderedCommonCutLeadPoint edge = pickedLead.AutoOrderedCommonCutLeadPoints[i];
                            if (edge == null || edge == pickedEdge || pickedEdge.IsOuterLead != edge.IsOuterLead)
                            {
                                continue;
                            }
                            CloseShapeTool? edgeContour = edge.OriginalSideCloseShape;
                            edgeContour ??= edge.OriginalDrawObject as CloseShapeTool;
                            if (edgeContour == null || !ShapeHelper.SharesAnyFamily(pickedEdge.OriginalDrawObject as CloseShapeTool, edge.OriginalDrawObject as CloseShapeTool) || MicroJointHelper.HasMicroJoint(edgeContour))
                            {
                                continue;
                            }
                            UnitPoint mappedPoint = LeadHelper.MapPointBetweenContours(pickedContour, edge.OriginalSideCloseShape, pickedContour.CenterOfGravityPoint, point, rotationPoints.Item1, rotationPoints.Item2, rotationPoints.Item3, rotationPoints.Item4, camShape.RotationAngle, camShape.RotationAngle, camShape.Rotation);
                            if (mappedPoint.IsEmpty)
                            {
                                continue;
                            }
                            for (int j = 0; j < edge.DrawObjects.Count; j++)
                            {
                                IDrawObject piece = edge.DrawObjects[j];
                                if (piece != null && piece.PointInObject(camCanvas, mappedPoint) && piece.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && piece.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                                {
                                    edits.Add(Tuple.Create(edge, mappedPoint, i));
                                    break;
                                }
                            }
                        }
                    }
                    if (!LeadHelper.TryApplyCommonCutLeadEdits(camCanvas, pickedLead, edits, toolPath, camShapes, leadPointValidityInput))
                    {
                        return;
                    }
                    _ = leadGroups.Remove(ownGroup);
                }
            }
            for (int groupIndex = 0; groupIndex < leadGroups.Count; groupIndex++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> group = leadGroups[groupIndex];
                if (group == null || group.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? groupLead = group.FirstOrDefault();
                if (groupLead == null)
                {
                    continue;
                }
                if (!leadPointValidityInput.IsAllowedToContinue)
                {
                    break;
                }
                if ((groupLead.RequireCamShape().UniqueID != camShape.UniqueID && groupLead.RequireCamShape().Id != camShape.Id && Convert.ToString(groupLead.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)) || (samePositionOnly && !ShapeHelper.HasSameRotation(camShape, groupLead.CamShape)) || groupLead.RequireOriginalDrawObject().FamilyId != contour.FamilyId)
                {
                    continue;
                }
                groupLead.RequireCamShape().UpdateMeasurementsAndLocation();
                List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> groupEdits = [];
                for (int i = 0; i < groupLead.AutoOrderedCommonCutLeadPoints.Count; i++)
                {
                    AutoOrderedCommonCutLeadPoint edge = groupLead.AutoOrderedCommonCutLeadPoints[i];
                    if (edge == null || (pickedEdge ?? throw new UnreachableException("autoOrderedCommonCutLeadPoint has no value.")).IsOuterLead != edge.IsOuterLead)
                    {
                        continue;
                    }
                    CloseShapeTool? edgeContour = edge.OriginalSideCloseShape;
                    edgeContour ??= edge.OriginalDrawObject as CloseShapeTool;
                    if (edgeContour == null || !ShapeHelper.SharesAnyFamily(pickedEdge.OriginalDrawObject as CloseShapeTool, edge.OriginalDrawObject as CloseShapeTool) || MicroJointHelper.HasMicroJoint(edgeContour))
                    {
                        continue;
                    }
                    UnitPoint mappedPoint = LeadHelper.MapPointBetweenContours(pickedContour, edge.OriginalSideCloseShape, (pickedContour ?? throw new UnreachableException("closeShapeTool has no value.")).CenterOfGravityPoint, point, (rotationPoints ?? throw new UnreachableException("tuple has no value.")).Item1, rotationPoints.Item2, rotationPoints.Item3, rotationPoints.Item4, camShape.RotationAngle, groupLead.RequireCamShape().RotationAngle, groupLead.RequireCamShape().Rotation);
                    if (mappedPoint.IsEmpty)
                    {
                        continue;
                    }
                    for (int j = 0; j < edge.DrawObjects.Count; j++)
                    {
                        IDrawObject piece = edge.DrawObjects[j];
                        if (piece != null && piece.PointInObject(camCanvas, mappedPoint) && piece.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && piece.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                        {
                            groupEdits.Add(Tuple.Create(edge, mappedPoint, i));
                            break;
                        }
                    }
                }
                if (groupEdits != null && groupEdits.Count != 0 && !LeadHelper.TryApplyCommonCutLeadEdits(camCanvas, groupLead, groupEdits, toolPath, camShapes, leadPointValidityInput))
                {
                    break;
                }
            }
        }

        private static void MoveCommonCutInnerLeads(CamCanvas camCanvas, CAMShapeTool camShape, IDrawObject drawObject, UnitPoint center, UnitPoint point, UnitPoint firstPoint, UnitPoint secondPoint, UnitPoint thirdPoint, UnitPoint fourthPoint, double baseRotation, LeadPointValidityInput leadPointValidityInput, bool samePositionOnly)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            List<CloseShapeTool>? innerContours = null;
            if (drawObject is not CloseShapeTool outline)
            {
                return;
            }
            innerContours = ShapeHelper.GetOtherInnerContours(camShape, outline, BevelCuttingType.Side);
            if (innerContours != null && innerContours.Count > 0)
            {
                innerContours.Add(outline);
            }
            MoveContourGroupLeads(camCanvas, toolPath, innerContours, outline, point, leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
            List<LeadPoint> leadPoints = [.. toolPath.Where(lead => lead is not OriginLeadPoint && lead.RequireCamShape().CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !lead.IsOuterLead)];
            for (int i = 0; i < leadPoints.Count; i++)
            {
                if (!leadPointValidityInput.IsAllowedToContinue)
                {
                    break;
                }
                LeadPoint leadPoint = leadPoints[i];
                if (CanMoveLead(leadPoint) && (!(leadPoint.RequireCamShape().UniqueID != camShape.UniqueID) || !(leadPoint.RequireCamShape().Id != camShape.Id) || !(Convert.ToString(leadPoint.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture))) && (!samePositionOnly || ShapeHelper.HasSameRotation(camShape, leadPoint.CamShape)) && !(leadPoint.RequireOriginalDrawObject().FamilyId != drawObject.FamilyId))
                {
                    leadPoint.RequireCamShape().UpdateMeasurementsAndLocation();
                    UnitPoint mappedPoint = LeadHelper.MapPointBetweenParts(camShape, leadPoint.RequireCamShape(), center, point, firstPoint, secondPoint, thirdPoint, fourthPoint, baseRotation);
                    if (drawObject is CloseShapeTool)
                    {
                        _ = MoveLead(camCanvas, leadPoint.RequireCamShape(), leadPoint.RequireOriginalDrawObject(), mappedPoint, isInner: true, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                    }
                    if (innerContours != null)
                    {
                        List<CloseShapeTool>? rotatedContours = ShapeHelper.ApplyRotationToInnerContours(leadPoint.RequireCamShape(), innerContours, BevelCuttingType.Side);
                        CloseShapeTool? otherContour = leadPoint.OriginalDrawObject as CloseShapeTool;
                        MoveContourGroupLeads(camCanvas, toolPath, rotatedContours, otherContour, mappedPoint, leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                        ShapeHelper.ResetRotationAngles(rotatedContours);
                    }
                }
            }
            ShapeHelper.ResetRotationAngles(innerContours);
        }

        private static void MoveContourGroupLeads(CamCanvas camCanvas, ToolPath toolPath, List<CloseShapeTool>? contours, CloseShapeTool? outline, UnitPoint point, bool isCheckIntersectionWithOtherShapes, bool isInner = true)
        {
            if (outline == null)
            {
                return;
            }
            CloseShapeTool contour = outline;
            LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(contour.Id, BevelCuttingType.Side);
            if (leadPoint == null)
            {
                return;
            }
            UnitPoint shift = contour.CenterOfGravityPoint - outline.CenterOfGravityPoint;
            UnitPoint shiftedPoint = point + shift;
            if (!MoveLead(camCanvas, leadPoint.RequireCamShape(), leadPoint.RequireOriginalDrawObject(), shiftedPoint, isInner, ref isCheckIntersectionWithOtherShapes) || contours == null || contours.Count == 0)
            {
                return;
            }
            for (int i = 0; i < contours.Count; i++)
            {
                contour = contours[i];
                if (contour == null || ReferenceEquals(contour, outline))
                {
                    continue;
                }
                leadPoint = toolPath.FindLeadPointByCloseShapeID(contour.Id, BevelCuttingType.Side);
                if (leadPoint != null)
                {
                    UnitPoint rotatedPoint = point;
                    if (!contour.RotationAngle.EqualsInPrecision4(0.0))
                    {
                        rotatedPoint = PointHelper.GetRotatedPoint(rotatedPoint, outline.CenterOfGravityPoint, 0.0 - contour.RotationAngle);
                    }
                    shift = contour.CenterOfGravityPoint - outline.CenterOfGravityPoint;
                    shiftedPoint = rotatedPoint + shift;
                    _ = MoveLead(camCanvas, leadPoint.RequireCamShape(), leadPoint.RequireOriginalDrawObject(), shiftedPoint, isInner: true, ref isCheckIntersectionWithOtherShapes);
                }
            }
        }

        private static bool CanMoveLead(LeadPoint? leadPoint)
        {
            if (leadPoint == null)
            {
                return false;
            }
            if (leadPoint is not RemnantLeadPoint and not MicroJointCloseShapeLeadPoint and not OpenShapeLeadPoint and not MarkingShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    return CanMoveBevelLead(bevelCloseShapeLeadPoint);
                }
                if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                {
                    if (autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.Any(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint))
                    {
                        return false;
                    }
                }
                return leadPoint.Type == BevelCuttingType.Side;
            }
            return false;
        }

        private static bool CanMoveBevelLead(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
        {
            return bevelCloseShapeLeadPoint != null && !BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape);
        }

        private static Tuple<UnitPoint, UnitPoint, UnitPoint, UnitPoint> GetPointPerRotation(Configuration configuration, CloseShapeTool contour, UnitPoint point, double rotationAngle, int rotation)
        {
            contour.UpdateMeasurementsAndLocation();
            UnitPoint center = contour.CenterOfGravityPoint;
            UnitPoint firstPoint = UnitPoint.Empty;
            UnitPoint secondPoint = UnitPoint.Empty;
            UnitPoint thirdPoint = UnitPoint.Empty;
            UnitPoint fourthPoint = UnitPoint.Empty;
            double baseRotation;
            if (rotationAngle != 0.0)
            {
                baseRotation = rotationAngle;
                firstPoint = PointHelper.GetRotatedPoint(point, center, (double)configuration.FirstRotation - baseRotation);
                secondPoint = PointHelper.GetRotatedPoint(point, center, (double)configuration.SecondRotation - baseRotation);
                thirdPoint = PointHelper.GetRotatedPoint(point, center, (double)configuration.ThirdRotation - baseRotation);
                fourthPoint = PointHelper.GetRotatedPoint(point, center, (double)configuration.FourthRotation - baseRotation);
            }
            else
            {
                switch (rotation)
                {
                    case 0:
                    case 1:
                        _ = configuration.FirstRotation;
                        firstPoint = point;
                        secondPoint = PointHelper.GetRotatedPoint(point, center, configuration.SecondRotation - configuration.FirstRotation);
                        thirdPoint = PointHelper.GetRotatedPoint(point, center, configuration.ThirdRotation - configuration.FirstRotation);
                        fourthPoint = PointHelper.GetRotatedPoint(point, center, configuration.FourthRotation - configuration.FirstRotation);
                        break;
                    case 2:
                        _ = configuration.SecondRotation;
                        firstPoint = PointHelper.GetRotatedPoint(point, center, configuration.FirstRotation - configuration.SecondRotation);
                        secondPoint = point;
                        thirdPoint = PointHelper.GetRotatedPoint(point, center, configuration.ThirdRotation - configuration.SecondRotation);
                        fourthPoint = PointHelper.GetRotatedPoint(point, center, configuration.FourthRotation - configuration.SecondRotation);
                        break;
                    case 3:
                        _ = configuration.ThirdRotation;
                        firstPoint = PointHelper.GetRotatedPoint(point, center, configuration.FirstRotation - configuration.ThirdRotation);
                        secondPoint = PointHelper.GetRotatedPoint(point, center, configuration.SecondRotation - configuration.ThirdRotation);
                        thirdPoint = point;
                        fourthPoint = PointHelper.GetRotatedPoint(point, center, configuration.FourthRotation - configuration.ThirdRotation);
                        break;
                    case 4:
                        _ = configuration.FourthRotation;
                        firstPoint = PointHelper.GetRotatedPoint(point, center, configuration.FirstRotation - configuration.FourthRotation);
                        secondPoint = PointHelper.GetRotatedPoint(point, center, configuration.SecondRotation - configuration.FourthRotation);
                        thirdPoint = PointHelper.GetRotatedPoint(point, center, configuration.ThirdRotation - configuration.FourthRotation);
                        fourthPoint = point;
                        break;
                    default:
                        break;
                }
            }
            return Tuple.Create(firstPoint, secondPoint, thirdPoint, fourthPoint);
        }

    }
}
