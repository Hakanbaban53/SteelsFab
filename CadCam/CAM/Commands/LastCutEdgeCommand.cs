using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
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
    internal class LastCutEdgeCommand : BaseCommand
    {
        private class LastCutEdgeSelection
        {
            public required string CamShapeId { get; set; }

            public int EdgeIndex { get; set; }

            public required CloseShapeTool Contour { get; set; }
        }

        private CommonEnums.ApplyOperationMode ApplyOperationMode { get; set; }

        public LastCutEdgeCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            ShowCommandStatus(CurrentCommandStatusExtended);
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
                if (!CanSelectEdge(camCanvas, mousePoint))
                {
                    return;
                }
                ApplyOperationMode = await camCanvas.SelectPartScope(CommonEnums.ApplyOperationMode.Cancel, BevelScopePreview.Operation.LastCutEdge).ConfigureAwait(true);
                if (ApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
                {
                    return;
                }

                LastCutEdgeSelection? selection = null;
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                switch (ApplyOperationMode)
                {
                    case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                        _ = ApplyLastCut(camCanvas, checkSelection: true, mousePoint, out selection);
                        break;
                    case CommonEnums.ApplyOperationMode.SamePositionParts:
                        if (ApplyLastCut(camCanvas, checkSelection: true, mousePoint, out selection) && selection != null)
                        {
                            CAMShapeTool? pickedShape = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(cAMShapeTool => cAMShapeTool.UniqueID == selection.CamShapeId);
                            ApplyToInnerContours(camCanvas, pickedShape, selection.Contour, selection.EdgeIndex);
                            List<CAMShapeTool> otherShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                         where cAMShapeTool.UniqueID != selection.CamShapeId
                                                         select cAMShapeTool];
                            ApplyToOtherParts(otherShapes, pickedShape, selection, samePositionOnly: true);
                        }
                        break;
                    case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                        if (ApplyLastCut(camCanvas, checkSelection: true, mousePoint, out selection) && selection != null)
                        {
                            CAMShapeTool? pickedShape = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(cAMShapeTool => cAMShapeTool.UniqueID == selection.CamShapeId);
                            ApplyToInnerContours(camCanvas, pickedShape, selection.Contour, selection.EdgeIndex);
                            List<CAMShapeTool> otherShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                        where cAMShapeTool.UniqueID != selection.CamShapeId
                                                        select cAMShapeTool];
                            ApplyToOtherParts(otherShapes, pickedShape, selection, samePositionOnly: false);
                        }
                        break;
                    case CommonEnums.ApplyOperationMode.Cancel:
                    default:
                        break;
                }
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
                camCanvas.DoInvalidate();
                selection = null;
            }
            ShowCommandStatus(CurrentCommandStatusExtended);
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_AN_EDGE_FOR_LAST_CUT"));
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private static bool HasOnlyBevelMicroJoints(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return false;
            }
            bool result = true;
            List<IDrawObject> microJoints = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)];
            foreach (IDrawObject item in microJoints)
            {
                if (!(result = MicroJointHelper.IsMicroJointUsedForBevel(item)))
                {
                    break;
                }
            }
            return result;
        }

        private void ShowLeadCreationFailure()
        {
            if (!CAxisHelper.GetCAxisStatus())
            {
                CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
            }
            else
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LEAD_CAN_NOT_BE_GENERATE_DUE_TO_INTERSECTION"), CurrentCanvas.GetUIMessage("Warning"), MessageBoxIcon.Warning);
            }
        }

        private bool HasLead(CAMShapeTool camShape, ToolPath toolPath)
        {
            List<CAMShapeTool> shapes = [camShape];
            if (!LoopHelper.IsToolPathExist(shapes, toolPath))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LEAD_IS_REQUIRED_ON_A_SHAPE_TO_PERFORM_THIS_OPERATION"), CurrentCanvas.GetUIMessage("Warning"), MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool IsBlockedByMicroJoint(ShapeFinder.ShapeHit hit)
        {
            if (MicroJointHelper.HasMicroJoint(hit.IDrawObject_0 as CloseShapeTool ?? throw new UnreachableException("IDrawObject_0 has no value.")))
            {
                CloseShapeTool? contour = hit.IDrawObject_0 as CloseShapeTool;
                if (!HasOnlyBevelMicroJoints(contour))
                {
                    _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                    return true;
                }
            }
            else if (hit.BevelCuttingType_0 != BevelCuttingType.Side && hit.IDrawObject_1 is CloseShapeTool outerContour && MicroJointHelper.HasMicroJoint(outerContour) && !HasOnlyBevelMicroJoints(outerContour))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                return true;
            }
            return false;
        }

        private bool CanSelectEdge(CamCanvas camCanvas, UnitPoint mousePoint)
        {
            ShapeFinder.ShapeHit? @hit = ShapeFinder.FindBorderHit(camCanvas, mousePoint);
            if (@hit == null)
            {
                return false;
            }
            if (!HasLead(@hit.CAMShapeTool_0, camCanvas.ToolPath))
            {
                camCanvas.DoInvalidate();
                return false;
            }
            if (IsBlockedByMicroJoint(@hit))
            {
                camCanvas.DoInvalidate();
                return false;
            }
            double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            ShapeFinder.CloseShapeHit? segmentHit = ShapeFinder.GetSegmentHit(@hit, mousePoint, camCanvas, null, hitWidth);
            if (segmentHit == null)
            {
                return false;
            }
            if (segmentHit.Int32_0 < 0)
            {
                return false;
            }
            if (@hit.BevelCuttingType_0 != BevelCuttingType.Side)
            {
                if (@hit.IDrawObject_1 is not CloseShapeTool sideContour)
                {
                    return false;
                }
                IDrawObject pickedEdge = segmentHit.CloseShapeTool_0.CloseShapeParam.DrawingObjects[segmentHit.Int32_0];
                if (pickedEdge == null)
                {
                    return false;
                }
                IDrawObject? sideEdge = sideContour.CloseShapeParam.DrawingObjects.FirstOrDefault(edge => edge.Id == pickedEdge.Id || edge.FamilyId == pickedEdge.FamilyId);
                if (sideEdge == null)
                {
                    return false;
                }
                if (!LeadPoint.IsSideAndBevelTransitionApplicable(sideEdge))
                {
                    return false;
                }
                segmentHit.Int32_0 = sideContour.CloseShapeParam.DrawingObjects.IndexOf(sideEdge);
                if (segmentHit.Int32_0 < 0)
                {
                    return false;
                }
                @hit.IDrawObject_0 = sideContour;
                segmentHit.CloseShapeTool_0 = sideContour;
                @hit.BevelCuttingType_0 = BevelCuttingType.Side;
            }
            CloseShapeTool contour = segmentHit.CloseShapeTool_0;
            if (contour == null)
            {
                return false;
            }
            if (CutEdgeNotCutEdgeHelper.HasModes(contour))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_CUT_EDGE_NOT_CUT_EDGE_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                camCanvas.DoInvalidate();
                return false;
            }
            if (!BevelShapeHelper.HasAnyBevelCloseShape(contour))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_LAST_CUT_EDGE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                camCanvas.DoInvalidate();
                return false;
            }
            return true;
        }

        private bool ApplyLastCut(CamCanvas camCanvas, bool checkSelection, UnitPoint point, out LastCutEdgeSelection? selection)
        {
            selection = null;
            bool hasLastCutLead = false;
            if (checkSelection && !CanSelectEdge(camCanvas, point))
            {
                return false;
            }
            ShapeFinder.ShapeHit? @hit = ShapeFinder.FindBorderHit(camCanvas, point);
            if (@hit == null)
            {
                return false;
            }
            double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            ShapeFinder.CloseShapeHit? segmentHit = ShapeFinder.GetSegmentHit(@hit, point, camCanvas, null, hitWidth);
            if (segmentHit == null)
            {
                return false;
            }
            if (segmentHit.Int32_0 < 0)
            {
                return false;
            }
            if (@hit.BevelCuttingType_0 != BevelCuttingType.Side)
            {
                if (@hit.IDrawObject_1 is not CloseShapeTool sideContour)
                {
                    return false;
                }
                IDrawObject pickedEdge = segmentHit.CloseShapeTool_0.CloseShapeParam.DrawingObjects[segmentHit.Int32_0];
                if (pickedEdge == null)
                {
                    return false;
                }
                IDrawObject? sideEdge = sideContour.CloseShapeParam.DrawingObjects.FirstOrDefault(edge => edge.Id == pickedEdge.Id || edge.FamilyId == pickedEdge.FamilyId);
                if (sideEdge == null)
                {
                    return false;
                }
                if (!LeadPoint.IsSideAndBevelTransitionApplicable(sideEdge))
                {
                    return false;
                }
                segmentHit.Int32_0 = sideContour.CloseShapeParam.DrawingObjects.IndexOf(sideEdge);
                if (segmentHit.Int32_0 < 0)
                {
                    return false;
                }
                @hit.IDrawObject_0 = sideContour;
                segmentHit.CloseShapeTool_0 = sideContour;
                @hit.BevelCuttingType_0 = BevelCuttingType.Side;
            }
            CloseShapeTool contour = segmentHit.CloseShapeTool_0;
            bool cutSide;
            if (!(cutSide = LastCutEdgeHelper.IsCloseShapeEligible(contour, BevelCuttingType.Side)))
            {
                return false;
            }
            bool cutTop = LastCutEdgeHelper.IsCloseShapeEligible(contour, BevelCuttingType.Top);
            bool cutBottom = LastCutEdgeHelper.IsCloseShapeEligible(contour, BevelCuttingType.Bottom);
            bool hasSideAndBevelTransition = false;
            bool useBevelContours = false;
            if (!cutTop && !cutBottom)
            {
                if (contour.IsOuterShape)
                {
                    hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(contour);
                }
                if (!hasSideAndBevelTransition && BevelShapeHelper.IsBevelAppliedOnEdges(contour))
                {
                    if (contour.TopBevelCloseShape == null && contour.BottomBevelCloseShape == null)
                    {
                        return false;
                    }
                    if (contour.TopBevelCloseShape != null)
                    {
                        cutTop = true;
                    }
                    if (contour.BottomBevelCloseShape != null)
                    {
                        cutBottom = true;
                    }
                    useBevelContours = true;
                }
            }
            IDrawObject lastCutEdge = contour.CloseShapeParam.DrawingObjects[segmentHit.Int32_0];
            if (!LastCutEdgeHelper.IsDrawingObjectEligible(lastCutEdge))
            {
                return false;
            }
            int edgeIndex = segmentHit.Int32_0;
            selection = new LastCutEdgeSelection
            {
                CamShapeId = segmentHit.CAMShapeTool_0.UniqueID,
                EdgeIndex = edgeIndex,
                Contour = contour
            };
            ToolPath toolPath = camCanvas.ToolPath;
            LeadPoint? sideLead = null;
            LeadPoint? topLead = null;
            LeadPoint? bottomLead = null;
            sideLead = toolPath.FindLeadPointByCloseShapeID(contour, BevelCuttingType.Side);
            if (sideLead is not null and LastCutCloseShapeLeadPoint)
            {
                hasLastCutLead = true;
            }
            if (!hasLastCutLead)
            {
                topLead = toolPath.FindLeadPointByCloseShapeID(contour.TopBevelCloseShape, BevelCuttingType.Top);
                bottomLead = toolPath.FindLeadPointByCloseShapeID(contour.BottomBevelCloseShape, BevelCuttingType.Bottom);
            }
            if (topLead == null && sideLead == null && bottomLead == null)
            {
                return false;
            }
            Dictionary<int, LeadPoint> leadsByIndex = [];
            if (sideLead != null)
            {
                int sideIndex = toolPath.IndexOf(sideLead);
                if (sideIndex != -1)
                {
                    leadsByIndex.Add(sideIndex, sideLead);
                }
            }
            if (topLead != null)
            {
                int topIndex = toolPath.IndexOf(topLead);
                if (topIndex != -1)
                {
                    leadsByIndex.Add(topIndex, topLead);
                }
            }
            if (bottomLead != null)
            {
                int bottomIndex = toolPath.IndexOf(bottomLead);
                if (bottomIndex != -1)
                {
                    leadsByIndex.Add(bottomIndex, bottomLead);
                }
            }
            Dictionary<int, LeadPoint> orderedLeads = leadsByIndex.OrderBy(entry => entry.Key).ToDictionary(entry => entry.Key, entry => entry.Value);
            int insertIndex = orderedLeads.First().Key;
            if (insertIndex < 0)
            {
                return false;
            }
            if (hasSideAndBevelTransition)
            {
                bool hasSideFace = false;
                for (int i = 0; i < contour.CloseShapeParam.DrawingObjects.Count; i++)
                {
                    IDrawObject edge = contour.CloseShapeParam.DrawingObjects[i];
                    if (edge != null && edge.OperationMode.Mode == CommonEnums.EOperationMode.Cutting)
                    {
                        if (edge.ShapeParam.Bevel == null)
                        {
                            hasSideFace = true;
                            break;
                        }
                        if (!(edge.ShapeParam.Bevel.SideHeight <= 0.0))
                        {
                            hasSideFace = true;
                            break;
                        }
                    }
                }
                if (!hasSideFace)
                {
                    if (contour.TopBevelCloseShape == null && contour.BottomBevelCloseShape == null)
                    {
                        return false;
                    }
                    if (contour.TopBevelCloseShape != null)
                    {
                        cutTop = true;
                    }
                    if (contour.BottomBevelCloseShape != null)
                    {
                        cutBottom = true;
                    }
                    hasSideAndBevelTransition = false;
                    useBevelContours = true;
                }
            }
            CloseShapeTool originalContour = ShapeHelper.CloneCloseShapeWithSameId(contour, bool0: true);
            List<IDrawObject> drawingObjects = originalContour.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = originalContour.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = originalContour.BottomBevelCloseShape;
            CAMShapeTool camShape = segmentHit.CAMShapeTool_0;
            CloseShapeTool editedContour = ShapeHelper.CloneCloseShapeWithSameId(contour, bool0: true);
            bool topApplied = false;
            bool bottomApplied = false;
            bool useLastCutLead = true;
            MultipleLastCutEdgeClickOrder clickOrder = LastCutEdgeHelper.GetExistingMultipleLastCutEdgeClickOrder(sideLead);
            if (hasLastCutLead)
            {
                bool needsSeparateLeads = false;
                if (!LastCutEdgeHelper.ApplyMultipleLastCut(sideLead as LastCutCloseShapeLeadPoint, lastCutEdge, editedContour, cutSide, cutTop, cutBottom, ref needsSeparateLeads, ref clickOrder))
                {
                    return false;
                }
                useLastCutLead = !needsSeparateLeads;
            }
            else
            {
                if (cutSide && sideLead != null)
                {
                    _ = LastCutEdgeHelper.ApplyMultipleLastCut(sideLead, lastCutEdge, editedContour, ref clickOrder);
                }
                if (topLead != null && (cutTop || useBevelContours))
                {
                    topApplied = LastCutEdgeHelper.ApplyMultipleLastCut(topLead, lastCutEdge, editedContour.TopBevelCloseShape, ref clickOrder);
                }
                if (bottomLead != null && (cutBottom || useBevelContours))
                {
                    bottomApplied = LastCutEdgeHelper.ApplyMultipleLastCut(bottomLead, lastCutEdge, editedContour.BottomBevelCloseShape, ref clickOrder);
                }
                if (!topApplied && !bottomApplied && !hasSideAndBevelTransition && !useBevelContours)
                {
                    return false;
                }
            }
            NewLeadPointInput newLeadPointInput = new(null, camShape, null, LeadPointValidityInput.EnableValidationConditions(), LeadHelper.WarnLeadIntersectsWithNestedShapes, camCanvas.ConfigurationSettings);
            List<CAMShapeTool> camShapes = camCanvas.GetCurrentCamShapes();
            newLeadPointInput.NestedShapes = [.. camShapes.Where(cAMShapeTool => cAMShapeTool.UniqueID != camShape.UniqueID)];
            LeadPoint? sideBevelLead = null;
            LeadPoint? topBevelLead = null;
            LeadPoint? bottomBevelLead = null;
            LeadPoint? lastCutLeadPoint = null;
            if (useLastCutLead)
            {
                lastCutLeadPoint = LeadHelper.CreateLastCutLeadPoint(newLeadPointInput, editedContour, clickOrder, cutSide, cutTop, cutBottom);
                if (lastCutLeadPoint == null)
                {
                    ShowLeadCreationFailure();
                    return false;
                }
                lastCutLeadPoint.OriginalDrawObject = contour;
                if (!LeadHelper.AreLeadPointsInsideSheet(lastCutLeadPoint))
                {
                    return false;
                }
            }
            else
            {
                if (cutSide && LeadHelper.HasVaryingBevelSideHeight(editedContour))
                {
                    sideBevelLead = LeadHelper.CreateBevelLeadPoint(newLeadPointInput, editedContour, BevelCuttingType.Side, segmentHit.Boolean_0);
                    if (sideBevelLead == null)
                    {
                        ShowLeadCreationFailure();
                        return false;
                    }
                    sideBevelLead.OriginalDrawObject = contour;
                    if (!LeadHelper.AreLeadPointsInsideSheet(sideBevelLead))
                    {
                        return false;
                    }
                }
                if (cutTop)
                {
                    topBevelLead = LeadHelper.CreateBevelLeadPoint(newLeadPointInput, editedContour, BevelCuttingType.Top, segmentHit.Boolean_0);
                    if (topBevelLead == null)
                    {
                        ShowLeadCreationFailure();
                        return false;
                    }
                    if (!LeadHelper.AreLeadPointsInsideSheet(topBevelLead))
                    {
                        return false;
                    }
                }
                if (cutBottom)
                {
                    bottomBevelLead = LeadHelper.CreateBevelLeadPoint(newLeadPointInput, editedContour, BevelCuttingType.Bottom, segmentHit.Boolean_0);
                    if (bottomBevelLead == null)
                    {
                        ShowLeadCreationFailure();
                        return false;
                    }
                    if (!LeadHelper.AreLeadPointsInsideSheet(topBevelLead))
                    {
                        return false;
                    }
                }
            }
            ShapeHelper.ConvertCurveToArc(editedContour.CloseShapeParam.DrawingObjects, bool0: true);
            if (cutTop)
            {
                ShapeHelper.ConvertCurveToArc((editedContour.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (cutBottom)
            {
                ShapeHelper.ConvertCurveToArc((editedContour.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects, bool0: true);
            }
            foreach (KeyValuePair<int, LeadPoint> item in orderedLeads)
            {
                if (item.Value != null)
                {
                    _ = toolPath.Remove(item.Value);
                }
            }
            if (useLastCutLead)
            {
                if (insertIndex >= toolPath.Count)
                {
                    toolPath.Add(lastCutLeadPoint ?? throw new UnreachableException("leadPoint7 has no value."));
                }
                else
                {
                    toolPath.Insert(insertIndex, lastCutLeadPoint ?? throw new UnreachableException("leadPoint7 has no value."));
                }
            }
            else
            {
                List<LeadPoint> bevelLeads = [];
                List<BevelCuttingType> bevelCuttingSequence = newLeadPointInput.Configuration.BevelSetting.BevelCuttingSequence;
                foreach (BevelCuttingType bevelCuttingType in bevelCuttingSequence)
                {
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Side:
                            if (sideBevelLead != null)
                            {
                                bevelLeads.Add(sideBevelLead);
                            }
                            break;
                        case BevelCuttingType.Top:
                            if (topBevelLead != null)
                            {
                                bevelLeads.Add(topBevelLead);
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (bottomBevelLead != null)
                            {
                                bevelLeads.Add(bottomBevelLead);
                            }
                            break;
                        default:
                            break;
                    }
                }
                for (int i = 0; i < bevelLeads.Count; i++)
                {
                    if (insertIndex >= toolPath.Count)
                    {
                        toolPath.Add(bevelLeads[i]);
                    }
                    else
                    {
                        toolPath.Insert(insertIndex, bevelLeads[i]);
                    }
                    insertIndex++;
                }
            }
            camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, contour.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            camShape.InvalidateOverlayGeometry();
            return true;
        }

        private void ApplyToOtherParts(List<CAMShapeTool> otherShapes, CAMShapeTool? pickedShape, LastCutEdgeSelection selection, bool samePositionOnly)
        {
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            for (int i = 0; i < otherShapes.Count; i++)
            {
                CAMShapeTool otherShape = otherShapes[i];
                try
                {
                    if (BevelShapeHelper.IsValidPart(otherShape, pickedShape, samePositionOnly) && ReportHelper.CompareShapesForBevel(pickedShape, otherShape))
                    {
                        CloseShapeTool contour = selection.Contour;
                        int edgeIndex = selection.EdgeIndex;
                        if (contour.IsOuterShape)
                        {
                            List<CloseShapeTool> outerContours = [otherShape.CAMShapeParam.RequireClosedShapeOuterLayer()];
                            List<CloseShapeTool> contours = outerContours;
                            ApplyToContours(camCanvas, contours, edgeIndex);
                        }
                        else
                        {
                            ApplyToInnerContours(camCanvas, otherShape, contour, edgeIndex);
                        }
                    }
                }
                catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
                {
                    ExceptionHelper.LogError(ex);
                }
            }
        }

        private void ApplyToInnerContours(CamCanvas camCanvas, CAMShapeTool? camShape, CloseShapeTool closeShape, int edgeIndex)
        {
            if (!closeShape.IsOuterShape)
            {
                List<CloseShapeTool>? innerContours = ShapeHelper.GetOtherInnerContours(camShape, closeShape, BevelCuttingType.Side);
                List<CloseShapeTool>? rotatedContours = ShapeHelper.ApplyRotationToInnerContours(camShape, innerContours, BevelCuttingType.Side);
                if (!rotatedContours.IsNullOrEmpty())
                {
                    ApplyToContours(camCanvas, rotatedContours, edgeIndex);
                }
                ShapeHelper.ResetRotationAngles(innerContours);
            }
        }

        private void ApplyToContours(CamCanvas camCanvas, List<CloseShapeTool> contours, int edgeIndex)
        {
            for (int i = 0; i < contours.Count; i++)
            {
                CloseShapeTool contour = contours[i];
                IDrawObject edge = contour.CloseShapeParam.DrawingObjects[edgeIndex];
                UnitPoint midPoint = ShapeHelper.GetMidPoint(edge);
                _ = ApplyLastCut(camCanvas, checkSelection: false, midPoint, out _);
            }
        }

    }
}
