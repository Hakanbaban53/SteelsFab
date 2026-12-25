using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ManualBevelEdgeCutCommand : BaseCommand
    {

        private bool warnOnExistingLead;

        private ShapeFinder.ShapeHit? referenceHit;

        private CommonEnums.ApplyOperationMode ApplyOperationMode { get; set; }

        private ShapeFinder.ShapeHit ReferenceCamShapeDetail
        {
            get => referenceHit ?? throw new UnreachableException("ReferenceCamShapeDetail has no value."); set => referenceHit = value;
        }

        public ManualBevelEdgeCutCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            ShowCommandStatus();
            if (commandSenderType != CommandEnums.CommandSenderType.MouseDown)
            {
                return;
            }
            CamCanvas? camCanvas = CurrentCanvas as CamCanvas;
            if (!IsBevelEdgeHit(mousePoint))
            {
                return;
            }
            ApplyOperationMode = await (camCanvas ?? throw new UnreachableException("camCanvas has no value.")).SelectPartScope(CommonEnums.ApplyOperationMode.Cancel, BevelScopePreview.Operation.SingleEdge).ConfigureAwait(true);
            if (ApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
            {
                return;
            }

            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            warnOnExistingLead = true;
            switch (ApplyOperationMode)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    _ = ApplyBevelAtPoint(mousePoint);
                    warnOnExistingLead = false;
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    if (ApplyBevelAtPoint(mousePoint))
                    {
                        warnOnExistingLead = false;
                        _ = ApplyToInnerContours(ReferenceCamShapeDetail.CAMShapeTool_0, ReferenceCamShapeDetail.IDrawObject_0 as CloseShapeTool ?? throw new UnreachableException("IDrawObject_0 has no value."), ReferenceCamShapeDetail.BevelCuttingType_0);
                        List<CAMShapeTool> otherShapes = [.. from shape in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                     where shape.UniqueID != ReferenceCamShapeDetail.CAMShapeTool_0.UniqueID
                                                     select shape];
                        ApplyToOtherParts(otherShapes, ReferenceCamShapeDetail.CAMShapeTool_0, samePositionOnly: true);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    if (ApplyBevelAtPoint(mousePoint))
                    {
                        warnOnExistingLead = false;
                        _ = ApplyToInnerContours(ReferenceCamShapeDetail.CAMShapeTool_0, ReferenceCamShapeDetail.IDrawObject_0 as CloseShapeTool ?? throw new UnreachableException("IDrawObject_0 has no value."), ReferenceCamShapeDetail.BevelCuttingType_0);
                        List<CAMShapeTool> otherShapes = [.. from shape in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                    where shape.UniqueID != ReferenceCamShapeDetail.CAMShapeTool_0.UniqueID
                                                    select shape];
                        ApplyToOtherParts(otherShapes, ReferenceCamShapeDetail.CAMShapeTool_0, samePositionOnly: false);
                    }
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                _ = ApplyBevelAtPoint(mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "CLICK_ON_EDGE_TO_GENERATE_LEAD_POINT"));
        }

        private bool ApplyBevelAtPoint(UnitPoint point)
        {
            if (CurrentCanvas is not CamCanvas camCanvas)
            {
                return false;
            }

            ShapeFinder.ShapeHit? hit = ShapeFinder.FindBorderHit(camCanvas, point);
            if (hit == null)
            {
                return false;
            }
            if (hit.BevelCuttingType_0 == BevelCuttingType.Side)
            {
                return false;
            }
            if (hit.IDrawObject_1 is not CloseShapeTool closeShapeTool)
            {
                return false;
            }
            double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            ShapeFinder.CloseShapeHit? segment = ShapeFinder.GetSegmentHit(hit, point, camCanvas, null, hitWidth);
            if (segment == null)
            {
                return false;
            }
            if (segment.Int32_0 < 0)
            {
                return false;
            }
            ReferenceCamShapeDetail = hit;
            bool onEdges;
            if (!(onEdges = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool)))
            {
                onEdges = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool, hit.BevelCuttingType_0);
            }
            if (onEdges)
            {
                AddBevelLeadToEdge(camCanvas, hit.CAMShapeTool_0, segment.CloseShapeTool_0, closeShapeTool, segment.Int32_0, hit.BevelCuttingType_0);
            }
            else
            {
                AddBevelLead(camCanvas, hit.CAMShapeTool_0, segment.CloseShapeTool_0, closeShapeTool, hit.BevelCuttingType_0);
            }
            CAxisHelper.ShowInvalidCAxisWarningMessage(camCanvas);
            camCanvas.DoInvalidate();
            return true;
        }

        private void AddBevelLead(CamCanvas camCanvas, CAMShapeTool camShape, CloseShapeTool? targetShape, CloseShapeTool originalSideCloseShape, BevelCuttingType bevelType)
        {
            if (targetShape == null)
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(targetShape, bevelType);
            if (leadPoint != null && warnOnExistingLead)
            {
                ShowLeadExistsMessage();
                camCanvas.DoInvalidate();
                return;
            }
            NewLeadPointInput newLeadPointInput = CreateLeadInput(camCanvas, camShape);
            if (newLeadPointInput == null)
            {
                return;
            }
            newLeadPointInput.BevelType = bevelType;
            newLeadPointInput.TargetShape = targetShape;
            newLeadPointInput.OriginalSideCloseShape = originalSideCloseShape;
            bool isInner = !originalSideCloseShape.IsOuterShape;
            try
            {
                BevelCloseShapeLeadPoint newLead = new(newLeadPointInput, isInner);
                if (isInner || LeadHelper.AreLeadPointsInsideSheet(newLead))
                {
                    newLead.SetLeadObject();
                    toolPath.Add(newLead);
                }
            }
            catch (LeadPointFailedException)
            {
            }
        }

        private void AddBevelLeadToEdge(CamCanvas camCanvas, CAMShapeTool camShape, CloseShapeTool targetShape, CloseShapeTool originalSideCloseShape, int edgeIndex, BevelCuttingType bevelType)
        {
            if (targetShape == null || edgeIndex < 0)
            {
                return;
            }
            IDrawObject edge = targetShape.CloseShapeParam.DrawingObjects[edgeIndex];
            if (edge == null || ReportExistingLead(camCanvas, originalSideCloseShape, targetShape, edge, bevelType))
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(targetShape, bevelType);
            NewLeadPointInput newLeadPointInput = CreateLeadInput(camCanvas, camShape);
            if (newLeadPointInput == null)
            {
                return;
            }
            newLeadPointInput.BevelType = bevelType;
            newLeadPointInput.TargetShape = targetShape;
            newLeadPointInput.OriginalSideCloseShape = originalSideCloseShape;
            bool isInner = !originalSideCloseShape.IsOuterShape;
            try
            {
                BevelCloseShapeLeadPoint newLead = new(newLeadPointInput, isInner);
                if (leadPoint is not null and BevelCloseShapeLeadPoint)
                {
                    _ = toolPath.Remove(leadPoint);
                }
                BevelLeadPoint? edgeLead = FindLeadForEdge(newLead, edge);
                if (edgeLead == null)
                {
                    return;
                }
                List<BevelLeadPoint>? connected = null;
                if (leadPoint is not null and BevelCloseShapeLeadPoint)
                {
                    if (leadPoint.Clone() is not BevelCloseShapeLeadPoint merged)
                    {
                        return;
                    }
                    connected = FindConnectedLeads(edgeLead, newLead.BevelLeadPoints);
                    foreach (BevelLeadPoint existing in merged.BevelLeadPoints)
                    {
                        IDrawObject existingEdge = existing.DrawObjects.First();
                        foreach (BevelLeadPoint added in connected.ToList())
                        {
                            IDrawObject addedEdge = added.DrawObjects.First();
                            if (existingEdge.Id == addedEdge.Id || existingEdge.FamilyId == addedEdge.FamilyId)
                            {
                                _ = connected.Remove(added);
                                break;
                            }
                        }
                    }
                    merged.BevelLeadPoints.AddRange(connected);
                    merged.SetLeadObject();
                    if (isInner || LeadHelper.AreLeadPointsInsideSheet(merged))
                    {
                        _ = toolPath.Remove(leadPoint);
                        toolPath.Add(merged);
                    }
                    return;
                }
                connected = FindConnectedLeads(edgeLead, newLead.BevelLeadPoints);
                _ = newLead.BevelLeadPoints.RemoveAll(candidate => !connected.Any(existing => existing == candidate));
                if (isInner || LeadHelper.AreLeadPointsInsideSheet(newLead))
                {
                    newLead.SetLeadObject();
                    toolPath.Add(newLead);
                }
            }
            catch (LeadPointFailedException)
            {
            }
        }

        private static BevelLeadPoint? FindLeadForEdge(BevelCloseShapeLeadPoint lead, IDrawObject edge)
        {
            if (lead != null && !lead.BevelLeadPoints.IsNullOrEmpty())
            {
                foreach (BevelLeadPoint bevelLead in lead.BevelLeadPoints.ToList())
                {
                    if (bevelLead.DrawObjects != null && bevelLead.DrawObjects.Any(drawObject => drawObject.Id == edge.Id || drawObject.FamilyId == edge.FamilyId))
                    {
                        return bevelLead;
                    }
                }
                return null;
            }
            return null;
        }

        private static NewLeadPointInput CreateLeadInput(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            LeadPointValidityInput validity = LeadPointValidityInput.EnableValidationConditions();
            List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
            NewLeadPointInput newLeadPointInput = new(null, camShape, null, validity, LeadHelper.WarnLeadIntersectsWithNestedShapes, camCanvas.ConfigurationSettings)
            {
                NestedShapes = [.. currentCamShapes.Where(shape => shape.UniqueID != camShape.UniqueID)]
            };
            return newLeadPointInput;
        }

        private bool ReportExistingLead(CamCanvas camCanvas, CloseShapeTool originalShape, CloseShapeTool targetShape, IDrawObject edge, BevelCuttingType bevelType)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(targetShape, bevelType);
            if (leadPoint != null)
            {
                bool found = false;
                if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        if (bevelLeadPoint.DrawObjects != null && (found = bevelLeadPoint.DrawObjects.Any(drawObject => drawObject.Id == edge.Id || drawObject.FamilyId == edge.FamilyId)))
                        {
                            break;
                        }
                    }
                }
                if (found && warnOnExistingLead)
                {
                    ShowLeadExistsMessage();
                    camCanvas.DoInvalidate();
                    return true;
                }
            }
            leadPoint = toolPath.FindLeadPointByCloseShapeID(originalShape, BevelCuttingType.Side);
            if (leadPoint != null)
            {
                bool foundOnSide = false;
                if (leadPoint is OuterCloseShapeLeadPoint)
                {
                    foundOnSide = leadPoint.DrawObjects.Any(drawObject => drawObject.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel && drawObject.FamilyId == edge.FamilyId);
                }
                else if (leadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                {
                    foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                    {
                        if (microJointLeadPoint.DrawObjects != null && (foundOnSide = microJointLeadPoint.DrawObjects.Any(drawObject => drawObject.BevelOperationMode == CommonEnums.BevelOperationMode.Bevel && drawObject.FamilyId == edge.FamilyId)))
                        {
                            break;
                        }
                    }
                }
                if (foundOnSide && warnOnExistingLead)
                {
                    ShowLeadExistsMessage();
                    camCanvas.DoInvalidate();
                    return true;
                }
            }
            return false;
        }

        private void ShowLeadExistsMessage()
        {
            _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LEAD_IS_ALREADY_EXIST_FOR_SELECTED_EDGE"), CurrentCanvas.GetUIMessage("ONLY_EDGE_BEVEL"), MessageBoxIcon.Information);
        }

        private static List<BevelLeadPoint> FindConnectedLeads(BevelLeadPoint picked, List<BevelLeadPoint>? bevelLeadPoints)
        {
            List<BevelLeadPoint> result = [];
            if (picked != null && bevelLeadPoints != null)
            {
                Dictionary<int, BevelLeadPoint> byIndex = new()
                {
                    { bevelLeadPoints.IndexOf(picked), picked }
                };
                IDrawObject pickedFirst = picked.DrawObjects.First();
                IDrawObject pickedLast = picked.DrawObjects.Last();
                for (int i = 0; i < bevelLeadPoints.Count; i++)
                {
                    BevelLeadPoint other = bevelLeadPoints[i];
                    if (picked != other)
                    {
                        IDrawObject otherFirst = other.DrawObjects.First();
                        IDrawObject otherLast = other.DrawObjects.Last();
                        bool connected;
                        if (!(connected = ShapeHelper.IsObjectsConnected(pickedFirst, otherFirst, CommonConstants.MeetTolerance)))
                        {
                            connected = ShapeHelper.IsObjectsConnected(pickedFirst, otherLast, CommonConstants.MeetTolerance);
                        }
                        if (!connected)
                        {
                            connected = ShapeHelper.IsObjectsConnected(pickedLast, otherFirst, CommonConstants.MeetTolerance);
                        }
                        if (!connected)
                        {
                            connected = ShapeHelper.IsObjectsConnected(pickedLast, otherLast, CommonConstants.MeetTolerance);
                        }
                        if (connected)
                        {
                            byIndex.Add(i, other);
                        }
                    }
                }
                byIndex = byIndex.OrderBy(pair => pair.Key).ToDictionary(pair => pair.Key, pair => pair.Value);
                {
                    foreach (KeyValuePair<int, BevelLeadPoint> item in byIndex)
                    {
                        result.Add(item.Value);
                    }
                    return result;
                }
            }
            return result;
        }

        private void ApplyToOtherParts(List<CAMShapeTool> camShapes, CAMShapeTool referenceShape, bool samePositionOnly)
        {
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool part = camShapes[i];
                try
                {
                    if (!BevelShapeHelper.IsValidPart(part, referenceShape, samePositionOnly) || !ReportHelper.CompareShapesForBevel(referenceShape, part) || referenceHit == null)
                    {
                        continue;
                    }
                    CloseShapeTool? referenceContour = ReferenceCamShapeDetail.IDrawObject_0 as CloseShapeTool;
                    if (!(referenceContour ?? throw new UnreachableException("referenceContour has no value.")).IsOuterShape)
                    {
                        _ = ApplyToInnerContours(part, referenceContour, ReferenceCamShapeDetail.BevelCuttingType_0);
                        continue;
                    }
                    CloseShapeTool? contour = null;
                    if (ReferenceCamShapeDetail.BevelCuttingType_0 == BevelCuttingType.Bottom)
                    {
                        contour = part.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape;
                    }
                    if (ReferenceCamShapeDetail.BevelCuttingType_0 == BevelCuttingType.Top)
                    {
                        contour = part.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape;
                    }
                    if (contour != null)
                    {
                        List<CloseShapeTool> list = [contour];
                        List<CloseShapeTool> closeShapes = list;
                        ApplyToContours(closeShapes);
                    }
                }
                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                {
                    ExceptionHelper.LogError(exception);
                }
            }
        }

        private void ApplyToContours(List<CloseShapeTool> closeShapes)
        {
            for (int i = 0; i < closeShapes.Count; i++)
            {
                CloseShapeTool contour = closeShapes[i];
                IDrawObject? edge = contour.CloseShapeParam.DrawingObjects.FirstOrDefault();
                UnitPoint midPoint = ShapeHelper.GetMidPoint(edge);
                _ = ApplyBevelAtPoint(midPoint);
            }
        }

        private bool ApplyToInnerContours(CAMShapeTool camShape, CloseShapeTool closeShape, BevelCuttingType bevelType)
        {
            if (!closeShape.IsOuterShape)
            {
                List<CloseShapeTool>? others = ShapeHelper.GetOtherInnerContours(camShape, closeShape, bevelType);
                List<CloseShapeTool>? rotated = ShapeHelper.ApplyRotationToInnerContours(camShape, others, bevelType);
                if (!rotated.IsNullOrEmpty())
                {
                    ApplyToContours(rotated);
                }
                ShapeHelper.ResetRotationAngles(others);
            }
            return true;
        }

        private bool IsBevelEdgeHit(UnitPoint point)
        {
            CamCanvas? camCanvas = CurrentCanvas as CamCanvas;
            ShapeFinder.ShapeHit? hit = ShapeFinder.FindBorderHit(camCanvas, point);
            return hit != null && hit.BevelCuttingType_0 != BevelCuttingType.Side && hit.IDrawObject_1 is CloseShapeTool;
        }
    }
}
