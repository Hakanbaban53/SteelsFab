using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.CommonCut;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CommonResources;
using SteelsFab.Data;
using MaterialThicknessRecord = SteelsFab.Data.MaterialThickness;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LeadHelper
    {
        private static BevelCutProcessType SelectBevelCutProcess()
        {
            return Avalonia.Threading.Dispatcher.UIThread.Invoke(() =>
        {
            BevelCutProcessType initialStrategy = ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam
                ? BevelCutProcessType.OnePiercing : BevelCutProcessType.FewPiercing;
            UcBevelCutProcessDialog dialog = new(initialStrategy);
            DialogHelper.ShowAvaloniaDialog(null, dialog);
            return dialog.SelectedBevelCutProcess;
        });
        }

        private static bool MLeadWillDistortShapes { get; set; }

        public static double MaterialThickness { get; set; }

        private static CamCanvas? MCamCanvas { get; set; }

        private static double GetMaterialThickness()
        {
            double result = 0.0;
            try
            {
                CamCanvas? camCanvas = MCamCanvas;
                if (camCanvas == null)
                {
                    return result;
                }
                int stockSheetId = camCanvas.StockSheetId;
                if (stockSheetId < 0)
                {
                    result = Convert.ToDouble(MaterialThicknessRecord.FetchThicknessByMaterialThicknessID(camCanvas.ConfigurationSettings.MaterialThicknessId), CultureInfo.CurrentCulture);
                }
                else
                {
                    StockSheetInfo? stockSheetInfo = StockManager.Current.StockSheetInfos.FirstOrDefault(otherStockSheetInfo => otherStockSheetInfo.StockSheetInfoId == stockSheetId);
                    if (stockSheetInfo == null)
                    {
                        return result;
                    }
                    result = stockSheetInfo.MaterialThickness;
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError("Error in Fatching Material Thickness", exception);
            }
            return result;
        }

        public static void InitializeLeadValidationParameters(CamCanvas camCanvas)
        {
            InitializeLeadOutOfSheetValidationParameters(camCanvas);
            InitializeLeadOnPartIntersectionValidationParameters(camCanvas);
        }

        private static void InitializeLeadOutOfSheetValidationParameters(CamCanvas camCanvas)
        {
            MCamCanvas = camCanvas;
            LeadSheetCheckState.ContinueGeneration = true;
            LeadSheetCheckState.IsDecisionTaken = false;
            LeadSheetCheckState.IsDecisionLocked = false;
        }

        private static void InitializeLeadOnPartIntersectionValidationParameters(CamCanvas camCanvas)
        {
            MCamCanvas = camCanvas;
            LeadSheetCheckState.ContinueGeneration = true;
            LeadSheetCheckState.IsDecisionTaken = false;
            LeadSheetCheckState.IsDecisionLocked = false;
            LeadPartCheckState.AllowPiercingOverlap = false;
        }

        public static void SetLeadValidationParameters(bool continueToolPathGeneration = true, bool decisionTaken = false)
        {
            MaterialThickness = GetMaterialThickness();
            SetLeadOutOfSheetValidationParameters(continueToolPathGeneration, decisionTaken);
            SetLeadOnPartIntersectionValidationParameters(continueToolPathGeneration, decisionTaken);
        }

        private static void SetLeadOutOfSheetValidationParameters(bool continueToolPathGeneration = true, bool decisionTaken = false)
        {
            if (!LeadSheetCheckState.IsDecisionLocked)
            {
                LeadSheetCheckState.ContinueGeneration = continueToolPathGeneration;
                LeadSheetCheckState.IsDecisionTaken = decisionTaken;
            }
        }

        public static void SetLeadOnPartIntersectionValidationParameters(bool continueToolPathGeneration = true, bool decisionTaken = false)
        {
            if (!LeadSheetCheckState.IsDecisionLocked)
            {
                LeadSheetCheckState.ContinueGeneration = continueToolPathGeneration;
                LeadSheetCheckState.IsDecisionTaken = decisionTaken;
            }
        }

        public static bool CheckLeadPointInsideCanvasForModifyLead(LeadPoint leadPoint, CommonEnums.CheckLeadPointValidation checkLeadPointValidation = CommonEnums.CheckLeadPointValidation.Both)
        {
            return AreLeadPointsInsideSheet(leadPoint, checkLeadPointValidation);
        }

        internal static bool AreLeadPointsInsideSheet(LeadPoint? leadPoint, CommonEnums.CheckLeadPointValidation checkLeadPointValidation = CommonEnums.CheckLeadPointValidation.Both)
        {
            if (leadPoint == null)
            {
                return false;
            }
            List<LeadPoint> leadPoints = leadPoint.Export();
            return AreAllLeadPointsInsideSheet(leadPoints, checkLeadPointValidation);
        }

        private static bool AreAllLeadPointsInsideSheet(List<LeadPoint>? leadPoints, CommonEnums.CheckLeadPointValidation checkLeadPointValidation)
        {
            CamCanvas? camCanvas = MCamCanvas;
            if (leadPoints is null || camCanvas is null)
            {
                return false;
            }
            if (camCanvas.ConfigurationSettings.AllowLeadOutsideSheet)
            {
                return true;
            }
            foreach (LeadPoint item in leadPoints)
            {
                if (!LeadValidationHelper.CheckLeadPointInsideCanvas(item, camCanvas, checkLeadPointValidation))
                {
                    return LeadSheetCheckState.IsDecisionTaken ? LeadSheetCheckState.ContinueGeneration : ConfirmLeadOutsideSheet(camCanvas);
                }
            }
            return true;
        }

        private static bool ConfirmLeadOutsideSheet(CamCanvas camCanvas)
        {
            bool confirmed = Common.ShowMessage(camCanvas.GetUIMessage("LEAD_IN_POINT_OR_LEAD_OUT_POINT_OUTSIDE_OF_CANVAS"),
                camCanvas.GetUIMessage("Warning"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == MessageBoxResult.Yes;
            LeadSheetCheckState.ContinueGeneration = LeadSheetCheckState.IsDecisionLocked = confirmed;
            LeadSheetCheckState.IsDecisionTaken = true;
            return confirmed;
        }

        internal static void SetLeadDistortionWarning(bool mLeadWillDistortShapes, bool forceShow = false)
        {
            if (!MLeadWillDistortShapes || forceShow)
            {
                MLeadWillDistortShapes = mLeadWillDistortShapes;
            }
        }

        internal static void ShowLeadDistortionWarning(CommonCanvas? commonCanvas = null)
        {
            if (MLeadWillDistortShapes)
            {
                MLeadWillDistortShapes = false;
                Avalonia.Controls.Window? window = null;
                if (commonCanvas != null)
                {
                    window = commonCanvas.GetOwnerWindow();
                }
                string? uIMessage = CustomResourceManager.GetUIMessage("Warning");
                string warningText = string.Format(CultureInfo.CurrentCulture, "{0}{1}{2}", CustomResourceManager.GetUIMessage("LEAD_IN_LEAD_OUT_WILL_DISTORT_SHAPES"), Environment.NewLine, CustomResourceManager.GetUIMessage("EDIT_LEAD_IN_LEAD_OUT_MANUALLY"));
                _ = window == null
                    ? Common.ShowMessage(warningText, uIMessage, MessageBoxButtons.Ok, MessageBoxIcon.Warning)
                    : DialogHelper.ShowMessage(window, warningText, uIMessage, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
            }
        }

        public static bool SetLeadPointManuallyAsPerSequence(IDrawObject otherDrawObject, CAMShapeTool camShapeTool, UnitPoint unitPoint, CamCanvas camCanvas, bool isInnerContour, bool validateInput = true)
        {
            ArgumentNullException.ThrowIfNull(otherDrawObject);
            ArgumentNullException.ThrowIfNull(camShapeTool);
            ArgumentNullException.ThrowIfNull(camCanvas);
            double num = camCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            List<BevelCuttingType> bevelCuttingSequence = configuration.BevelSetting.BevelCuttingSequence;
            ToolPath toolPath = camCanvas.ToolPath;
            LeadPointValidityInput leadPointValidityInput = new(validateInput);
            _ = new List<LeadPoint>();
            int leadPointIndex = toolPath.FindLeadPointIndex(otherDrawObject, unitPoint);
            int topLeadIndex = -1;
            int bottomLeadIndex = -1;
            LeadPoint? leadPoint = null;
            LeadPoint? manualLeadPoint = null;
            LeadPoint? movedLeadPoint = null;
            LeadPoint? otherLeadPoint = null;
            LeadPoint? topBevelLeadPoint = null;
            LeadPoint? thirdLeadPoint = null;
            LeadPoint? bottomBevelLeadPoint = null;
            CloseShapeTool? closeShapeTool = null;
            bool flag = true;
            bool hasTransition = false;
            bool hasTopBevel = false;
            bool hasBottomBevel = false;
            bool isValidContour = otherDrawObject is CloseShapeTool && otherDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Marking && otherDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape;
            if (isValidContour && otherDrawObject is CloseShapeTool validCloseShape)
            {
                closeShapeTool = validCloseShape;
                hasTopBevel = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Top);
                hasBottomBevel = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom);
                if (hasTopBevel && closeShapeTool.TopBevelCloseShape is { } topBevelCloseShape)
                {
                    topLeadIndex = toolPath.FindLeadPointIndexByCloseShapeID(topBevelCloseShape.Id, BevelCuttingType.Top);
                }
                if (hasBottomBevel && closeShapeTool.BottomBevelCloseShape is { } bottomBevelCloseShape)
                {
                    bottomLeadIndex = toolPath.FindLeadPointIndexByCloseShapeID(bottomBevelCloseShape.Id, BevelCuttingType.Bottom);
                }
                if (hasTopBevel || hasBottomBevel)
                {
                    flag = HasVaryingBevelSideHeight(closeShapeTool);
                }
                if (flag && closeShapeTool.IsOuterShape)
                {
                    hasTransition = LeadPoint.HasSideAndBevelTransition(closeShapeTool);
                }
            }
            if (topLeadIndex != -1)
            {
                otherLeadPoint = toolPath[topLeadIndex];
            }
            if (leadPointIndex != -1)
            {
                leadPoint = toolPath[leadPointIndex];
            }
            if (bottomLeadIndex != -1)
            {
                thirdLeadPoint = toolPath[bottomLeadIndex];
            }
            List<CAMShapeTool> list = [.. from cAMShapeTool in camCanvas.GetCurrentCamShapes()
                                       where cAMShapeTool.UniqueID != camShapeTool.UniqueID
                                       select cAMShapeTool];
            int toolPathCount = toolPath.Count;
            if (flag)
            {
                if (leadPoint == null)
                {
                    manualLeadPoint = CreateManualLeadPoint(otherDrawObject, camShapeTool, unitPoint, toolPath, out toolPathCount, num, isInnerContour, list, configuration, leadPointValidityInput);
                    if (manualLeadPoint == null)
                    {
                        return false;
                    }
                    if (!AreLeadPointsInsideSheet(manualLeadPoint))
                    {
                        return false;
                    }
                }
                else
                {
                    movedLeadPoint = CreateMovedLeadPoint(leadPoint, camShapeTool, unitPoint, toolPath, num, isInnerContour, list, leadPointValidityInput);
                    if (movedLeadPoint == null)
                    {
                        return false;
                    }
                    if (!AreLeadPointsInsideSheet(movedLeadPoint))
                    {
                        return false;
                    }
                }
            }
            if (!flag)
            {
                bool topHandled = false;
                bool bottomHandled = false;
                if (hasTopBevel && otherLeadPoint == null)
                {
                    topHandled = true;
                }
                if (hasBottomBevel && thirdLeadPoint == null)
                {
                    bottomHandled = true;
                }
                if (!topHandled && !bottomHandled)
                {
                    return false;
                }
            }
            if (isValidContour && (hasTopBevel || hasBottomBevel) && closeShapeTool is { } activeCloseShape)
            {
                bevelCuttingSequence = CloseShapeCuttingSequence.GetBevelCuttingSequence(activeCloseShape.CloseShapeCuttingSequence);
                NewLeadPointInput newLeadPointInput = new(activeCloseShape, camShapeTool, list, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configuration)
                {
                    BevelCutProcess = BevelCutProcessType.OnePiercing
                };
                if (hasTopBevel && otherLeadPoint == null)
                {
                    topBevelLeadPoint = CreateTopBevelLeadPoint(newLeadPointInput, activeCloseShape);
                    if (topBevelLeadPoint == null && !hasTransition)
                    {
                        return false;
                    }
                    if (!AreLeadPointsInsideSheet(topBevelLeadPoint))
                    {
                        return false;
                    }
                }
                if (hasBottomBevel && thirdLeadPoint == null)
                {
                    bottomBevelLeadPoint = CreateBottomBevelLeadPoint(newLeadPointInput, activeCloseShape);
                    if (bottomBevelLeadPoint == null && !hasTransition)
                    {
                        return false;
                    }
                    if (!AreLeadPointsInsideSheet(bottomBevelLeadPoint))
                    {
                        return false;
                    }
                }
            }
            bool needsRegeneration = false;
            if (ApplicationInfo.IsPipeCAM() && closeShapeTool is { } activePipeShape)
            {
                bool hasPipeTransition = false;
                if ((flag = HasVaryingBevelSideHeight(activePipeShape)) && BevelShapeHelper.IsBevelAppliedOnEdges(activePipeShape))
                {
                    hasPipeTransition = LeadPoint.HasSideAndBevelTransition(activePipeShape);
                }
                if (hasPipeTransition)
                {
                    needsRegeneration = true;
                    List<IDrawObject> drawingObjects = activePipeShape.CloseShapeParam.DrawingObjects;
                    for (int index = 0; index < drawingObjects.Count; index++)
                    {
                        IDrawObject drawObject = drawingObjects[index];
                        if (drawObject != null && drawObject.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                        {
                            needsRegeneration = false;
                            break;
                        }
                    }
                }
            }
            List<LeadPoint> leadPoints = [];
            foreach (BevelCuttingType item in bevelCuttingSequence)
            {
                switch (item)
                {
                    case BevelCuttingType.Side:
                        if (manualLeadPoint != null)
                        {
                            leadPoints.Add(manualLeadPoint);
                        }
                        break;
                    case BevelCuttingType.Top:
                        if (topBevelLeadPoint != null && !needsRegeneration)
                        {
                            leadPoints.Add(topBevelLeadPoint);
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if (bottomBevelLeadPoint != null)
                        {
                            leadPoints.Add(bottomBevelLeadPoint);
                        }
                        break;
                    default:
                        break;
                }
            }
            if (toolPathCount >= toolPath.Count)
            {
                toolPath.AddRange(leadPoints);
            }
            else
            {
                leadPoints.Reverse();
                foreach (LeadPoint fourthLeadPoint in leadPoints)
                {
                    toolPath.Insert(toolPathCount, fourthLeadPoint);
                }
            }
            if (movedLeadPoint != null)
            {
                toolPath[leadPointIndex] = movedLeadPoint;
            }
            return true;
        }

        internal static LeadPoint? CreateMovedLeadPoint(LeadPoint secondLeadPoint, CAMShapeTool camShape, UnitPoint secondUnitPoint, ToolPath toolPath, double hitWidth, bool isInnerContour, List<CAMShapeTool> camShapes, LeadPointValidityInput leadPointValidityInput)
        {
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject originalDrawObject = secondLeadPoint.RequireOriginalDrawObject();
            _ = toolPath.IndexOf(secondLeadPoint);
            UpdateLeadPointInput updateLeadPointInput = new(originalDrawObject, camShape, camShapes, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, secondLeadPoint, secondUnitPoint, configuration)
            {
                BevelType = secondLeadPoint.Type
            };
            if (secondLeadPoint is CommonCutLeadPoint)
            {
                if (secondLeadPoint is ManualCommonCutLeadPoint)
                {
                    if (originalDrawObject is not PolyLineTool polyLine)
                    {
                        return null;
                    }
                    UnitPoint firstUnitPoint = polyLine.PolyLineParam.Points.First();
                    UnitPoint unitPoint = polyLine.PolyLineParam.Points.Last();
                    bool flag = PointHelper.Distance(firstUnitPoint, secondUnitPoint) > PointHelper.Distance(unitPoint, secondUnitPoint);
                    int num = camShape.CAMShapeParam.CommonCutObjects.FindLastIndex(drawObject => drawObject.Id.Equals(polyLine.Id, StringComparison.Ordinal));
                    if (num < 0)
                    {
                        if (MCamCanvas is not { } camCanvas)
                        {
                            return null;
                        }
                        num = camShape.CAMShapeParam.CommonCutObjects.FindLastIndex(otherDrawObject => otherDrawObject.PointInObject(camCanvas, secondUnitPoint));
                    }
                    if (num < 0)
                    {
                        return null;
                    }
                    _ = secondLeadPoint.RequireCamShape().CAMShapeParam.CommonCutObjects[num];
                    LeadPoint? leadPoint = LeadPointFactory.RecreateManualCommonCutLead(updateLeadPointInput, flag);
                    if (leadPoint != null)
                    {
                        return leadPoint;
                    }
                }
                else if (secondLeadPoint is AutoCommonCutLeadPoint)
                {
                    return null;
                }
                return null;
            }
            if (secondLeadPoint is AutoOrderedCommonCutLeadPoint)
            {
                return null;
            }
            if (secondLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                return null;
            }
            if (secondLeadPoint is OpenShapeLeadPoint)
            {
                LeadPoint? otherLeadPoint = LeadPointFactory.RecreateOpenShapeLead(updateLeadPointInput);
                return otherLeadPoint is null || secondLeadPoint.LiloPointOnShape.IsEqual(otherLeadPoint.LiloPointOnShape) ? null : otherLeadPoint;
            }
            if (secondLeadPoint is MarkingShapeLeadPoint)
            {
                LeadPoint? thirdLeadPoint = LeadPointFactory.RecreateMarkingShapeLead(updateLeadPointInput);
                return thirdLeadPoint is null || secondLeadPoint.LiloPointOnShape.IsEqual(thirdLeadPoint.LiloPointOnShape) ? null : thirdLeadPoint;
            }
            return secondLeadPoint is MicroJointCloseShapeLeadPoint
                ? null
                : secondLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint
                ? null
                : LeadPointFactory.RecreateCloseShapeLeadAtAngle(updateLeadPointInput, hitWidth, isInnerContour);
        }

        internal static bool TryMoveLeadPoint(CamCanvas camCanvas, LeadPoint otherLeadPoint, CAMShapeTool camShape, UnitPoint unitPoint, ToolPath toolPath, double dragDistance, List<CAMShapeTool> nestedShapes, LeadPointValidityInput leadPointValidityInput)
        {
            if (IsSliceCutLeadPoint(otherLeadPoint))
            {
                return TryMoveSliceCutLeadPoint(camCanvas, otherLeadPoint, unitPoint, toolPath, dragDistance, nestedShapes, leadPointValidityInput);
            }
            if (dragDistance > 3.0)
            {
                dragDistance = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (otherLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> camShapes = [.. nestedShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camShape.CommoncutGroupId && !CutEdgeNotCutEdgeHelper.HasModes(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))];
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(camShapes);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camShape);
                CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                _ = LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput = new(null, shapesInCuttingOrder.First(), null, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configuration);
                List<List<LeadPoint>> list = [];
                Dictionary<int, int> dictionary = [];
                for (int num = 0; num < shapesInCuttingOrder.Count; num++)
                {
                    CAMShapeTool targetCamShape = shapesInCuttingOrder[num];
                    newLeadPointInput.TargetCamShape = targetCamShape;
                    newLeadPointInput.NestedShapes = nestedShapes;
                    CloseShapeTool contour = (CloseShapeTool)(newLeadPointInput.TargetShape = targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                    LeadPoint? leadPoint = null;
                    if (num == 0)
                    {
                        leadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLeadAt(newLeadPointInput, unitPoint);
                        leadPoint ??= LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLead(newLeadPointInput);
                    }
                    else
                    {
                        leadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLead(newLeadPointInput);
                    }
                    if (leadPoint == null)
                    {
                        continue;
                    }
                    leadPoint.SetLeadObject();
                    List<LeadPoint> leadPoints = [];
                    List<LeadPoint> otherLeadPoints = [.. toolPath.Where(secondLeadPoint => secondLeadPoint.CamShape == targetCamShape && secondLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint)];
                    int firstLeadIndex = -1;
                    if (otherLeadPoints != null && otherLeadPoints.Count > 0)
                    {
                        leadPoints.AddRange(otherLeadPoints);
                        firstLeadIndex = toolPath.IndexOf(otherLeadPoints.First());
                        if (firstLeadIndex == -1)
                        {
                            continue;
                        }
                    }
                    else
                    {
                        LeadPoint? item = toolPath.FindLeadPoint(contour);
                        if (item is null)
                        {
                            continue;
                        }
                        firstLeadIndex = toolPath.IndexOf(item);
                        if (firstLeadIndex == -1)
                        {
                            continue;
                        }
                    }
                    leadPoints.Add(leadPoint);
                    list.Add(leadPoints);
                    if (!dictionary.Any(entry => entry.Key == firstLeadIndex))
                    {
                        dictionary.Add(firstLeadIndex, leadPoints.Count);
                    }
                }
                List<KeyValuePair<int, int>> keyValuePairs = [.. dictionary.OrderBy(otherEntry => otherEntry.Key)];
                bool isCommandBunchStarted;
                if (!(isCommandBunchStarted = camCanvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted))
                {
                    camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                }
                for (int index = keyValuePairs.Count - 1; index > -1; index--)
                {
                    int key = keyValuePairs[index].Key;
                    if (keyValuePairs[index].Value > 1)
                    {
                        key = key + keyValuePairs[index].Value - 1;
                    }
                    for (int removeIndex = 0; removeIndex < keyValuePairs[index].Value; removeIndex++)
                    {
                        if (CheckIndexAccessible(key, toolPath.Count))
                        {
                            toolPath.RemoveAt(key);
                        }
                        key--;
                    }
                }
                int insertIndex = -1;
                for (int pairIndex = 0; pairIndex < keyValuePairs.Count; pairIndex++)
                {
                    if (pairIndex == 0)
                    {
                        insertIndex = keyValuePairs[pairIndex].Key;
                    }
                    if (insertIndex >= toolPath.Count - 1)
                    {
                        toolPath.AddRange(list[pairIndex]);
                    }
                    else
                    {
                        int position = insertIndex;
                        for (int leadOffset = 0; leadOffset < list[pairIndex].Count; leadOffset++)
                        {
                            toolPath.Insert(position, list[pairIndex][leadOffset]);
                            position++;
                        }
                    }
                    insertIndex += list[pairIndex].Count;
                }
                if (!isCommandBunchStarted)
                {
                    camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                return true;
            }
            return true;
        }

        private static bool TryMoveMirroredLeadPoint(CamCanvas camCanvas, LeadPoint otherLeadPoint, CAMShapeTool camShape, UnitPoint unitPoint, ToolPath toolPath, double dragDistance, List<CAMShapeTool> nestedShapes, LeadPointValidityInput leadPointValidityInput)
        {
            if (IsSliceCutLeadPoint(otherLeadPoint))
            {
                return TryMoveMirroredSliceCutLeadPoint(camCanvas, otherLeadPoint, camShape, unitPoint, toolPath, dragDistance, nestedShapes, leadPointValidityInput);
            }
            if (dragDistance > 3.0)
            {
                dragDistance = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (otherLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> camShapes = [.. nestedShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camShape.CommoncutGroupId && !CutEdgeNotCutEdgeHelper.HasModes(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))];
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(camShapes);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camShape);
                CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                _ = LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput = new(null, shapesInCuttingOrder.First(), null, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configuration);
                List<List<LeadPoint>> list = [];
                Dictionary<int, int> dictionary = [];
                for (int num = 0; num < shapesInCuttingOrder.Count; num++)
                {
                    CAMShapeTool targetCamShape = shapesInCuttingOrder[num];
                    newLeadPointInput.TargetCamShape = targetCamShape;
                    newLeadPointInput.NestedShapes = nestedShapes;
                    CloseShapeTool contour = (CloseShapeTool)(newLeadPointInput.TargetShape = targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                    LeadPoint? leadPoint = null;
                    if (num == 0)
                    {
                        leadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLeadAt(newLeadPointInput, unitPoint);
                        leadPoint ??= LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLead(newLeadPointInput);
                    }
                    else
                    {
                        leadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLead(newLeadPointInput);
                    }
                    if (leadPoint == null)
                    {
                        continue;
                    }
                    leadPoint.SetLeadObject();
                    List<LeadPoint> leadPoints = [];
                    List<LeadPoint> otherLeadPoints = [.. toolPath.Where(secondLeadPoint => secondLeadPoint.CamShape == targetCamShape && secondLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint)];
                    int firstLeadIndex = -1;
                    if (otherLeadPoints != null && otherLeadPoints.Count > 0)
                    {
                        leadPoints.AddRange(otherLeadPoints);
                        firstLeadIndex = toolPath.IndexOf(otherLeadPoints.First());
                        if (firstLeadIndex == -1)
                        {
                            continue;
                        }
                    }
                    else
                    {
                        LeadPoint? item = toolPath.FindLeadPoint(contour);
                        if (item is null)
                        {
                            continue;
                        }
                        firstLeadIndex = toolPath.IndexOf(item);
                        if (firstLeadIndex == -1)
                        {
                            continue;
                        }
                    }
                    leadPoints.Add(leadPoint);
                    list.Add(leadPoints);
                    dictionary.Add(firstLeadIndex, leadPoints.Count);
                }
                List<KeyValuePair<int, int>> keyValuePairs = [.. dictionary.OrderBy(entry => entry.Key)];
                bool isCommandBunchStarted;
                if (!(isCommandBunchStarted = camCanvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted))
                {
                    camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                }
                for (int index = keyValuePairs.Count - 1; index > -1; index--)
                {
                    int key = keyValuePairs[index].Key;
                    if (keyValuePairs[index].Value > 1)
                    {
                        key = key + keyValuePairs[index].Value - 1;
                    }
                    for (int removeIndex = 0; removeIndex < keyValuePairs[index].Value; removeIndex++)
                    {
                        if (CheckIndexAccessible(key, toolPath.Count))
                        {
                            toolPath.RemoveAt(key);
                        }
                        key--;
                    }
                }
                int insertIndex = -1;
                for (int pairIndex = 0; pairIndex < keyValuePairs.Count; pairIndex++)
                {
                    if (pairIndex == 0)
                    {
                        insertIndex = keyValuePairs[pairIndex].Key;
                    }
                    if (insertIndex >= toolPath.Count - 1)
                    {
                        toolPath.AddRange(list[pairIndex]);
                    }
                    else
                    {
                        int position = insertIndex;
                        for (int leadOffset = 0; leadOffset < list[pairIndex].Count; leadOffset++)
                        {
                            toolPath.Insert(position, list[pairIndex][leadOffset]);
                            position++;
                        }
                    }
                    insertIndex += list[pairIndex].Count;
                }
                if (!isCommandBunchStarted)
                {
                    camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                return true;
            }
            return true;
        }

        public static bool CheckIndexAccessible(int index, int toolPathCount)
        {
            return index >= 0 && index < toolPathCount;
        }

        private static bool TryUpdateBevelLeadPoint(CamCanvas camCanvas, BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint, CAMShapeTool camShape, UnitPoint unitPoint, double num, int index, List<CAMShapeTool> camShapes, LeadPointValidityInput leadPointValidityInput)
        {
            IDrawObject originalDrawObject = bevelCloseShapeLeadPoint.RequireOriginalDrawObject();
            UpdateLeadPointInput updateLeadPointInput = new(originalDrawObject, camShape, camShapes, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, bevelCloseShapeLeadPoint, unitPoint, camCanvas.ConfigurationSettings)
            {
                BevelType = bevelCloseShapeLeadPoint.Type
            };
            UpdateLeadPointInput otherUpdateLeadPointInput = updateLeadPointInput;
            LeadPoint? leadPoint = LeadPointFactory.RecreateBevelCloseShapeLead(otherUpdateLeadPointInput, num);
            if (leadPoint == null)
            {
                return false;
            }
            camCanvas.ToolPath[index] = leadPoint;
            return true;
        }

        internal static LeadPoint? CreateManualLeadPoint(IDrawObject drawObject, CAMShapeTool camShape, UnitPoint unitPoint, ToolPath toolPath, out int toolPathCount, double hitWidth, bool isMicroJoint, List<CAMShapeTool> camShapes, Configuration configuration, LeadPointValidityInput leadPointValidityInput)
        {
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            toolPathCount = toolPath.Count;
            NewLeadPointManuallyInput newLeadPointManuallyInput = new(drawObject, camShape, camShapes, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configuration, unitPoint);
            if (drawObject is not CloseShapeTool)
            {
                int num = camShape.CAMShapeParam.CommonCutObjects.IndexOf(drawObject);
                if (num == -1)
                {
                    return null;
                }
                if (CutEdgeNotCutEdgeHelper.HasModes(drawObject as CloseShapeTool))
                {
                    newLeadPointManuallyInput.OriginalSideCloseShape = drawObject as CloseShapeTool;
                    return LeadPointFactory.CreateCutEdgeNotCutEdgeCloseShapeLead(newLeadPointManuallyInput);
                }
                LeadPoint? leadPoint = LeadPointFactory.CreateManualCommonCutLead(newLeadPointManuallyInput);
                if (leadPoint != null)
                {
                    return leadPoint;
                }
            }
            else if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Marking && drawObject is CloseShapeTool)
            {
                LeadPoint? markingShapeLead = LeadPointFactory.CreateMarkingShapeLead(newLeadPointManuallyInput);
                if (markingShapeLead != null)
                {
                    return markingShapeLead;
                }
            }
            else if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape && drawObject is CloseShapeTool)
            {
                LeadPoint? openShapeLead = LeadPointFactory.CreateOpenShapeLead(newLeadPointManuallyInput);
                if (openShapeLead != null)
                {
                    return openShapeLead;
                }
            }
            else if (drawObject is CloseShapeTool closeShapeTool)
            {
                if (CutEdgeNotCutEdgeHelper.HasModes(closeShapeTool) && !CutEdgeNotCutEdgeHelper.IsEntirelyCutEdge(closeShapeTool))
                {
                    newLeadPointManuallyInput.OriginalSideCloseShape = closeShapeTool;
                    return LeadPointFactory.CreateCutEdgeNotCutEdgeCloseShapeLead(newLeadPointManuallyInput);
                }
                if (HasMicroJoint(closeShapeTool))
                {
                    return LeadPointFactory.CreateManualMicroJointCloseShapeLead(newLeadPointManuallyInput, hitWidth, isMicroJoint);
                }
                bool isOuterShape = closeShapeTool.IsOuterShape;
                int index = toolPath.FindIndex(otherLeadPoint => otherLeadPoint.CamShape == camShape && otherLeadPoint is AutoCommonCutLeadPoint);
                if (isOuterShape && index > -1)
                {
                    IDrawObject targetShape = camShape.CAMShapeParam.CommonCutObjects[0];
                    newLeadPointManuallyInput.TargetShape = targetShape;
                    LeadPoint? manualCommonCutLead = LeadPointFactory.CreateManualCommonCutLead(newLeadPointManuallyInput);
                    if (manualCommonCutLead != null)
                    {
                        toolPath[index] = manualCommonCutLead;
                        if (toolPath.Count > index + 1)
                        {
                            toolPathCount = index + 1;
                        }
                    }
                }
                if (isOuterShape && camShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && IsSlicingCommoncut(configuration))
                {
                    int existingIndex = toolPath.FindIndex(secondLeadPoint => secondLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint && secondLeadPoint.RequireCamShape().CommoncutGroupId == camShape.CommoncutGroupId);
                    if (existingIndex == -1)
                    {
                        newLeadPointManuallyInput.TargetShape = camShape;
                        List<CAMShapeTool> source = [.. camShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camShape.CommoncutGroupId)];
                        List<CloseShapeTool> list = [.. source.Select(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer())];
                        list.Add(camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                        return MCamCanvas is not { } camCanvas ? null : CreateCommonCutLeadPointForContours(newLeadPointManuallyInput, list, unitPoint, camCanvas);
                    }
                }
                LeadPoint? manualCloseShapeLead = LeadPointFactory.CreateManualCloseShapeLead(newLeadPointManuallyInput, hitWidth, isMicroJoint);
                if (manualCloseShapeLead != null)
                {
                    return manualCloseShapeLead;
                }
            }
            return null;
        }

        private static T? CreateLeadPoint<T>(NewLeadPointInput newLeadPointInput) where T : LeadPoint
        {
            Type typeFromHandle = typeof(T);
            if (typeFromHandle == typeof(ManualCommonCutLeadPoint))
            {
                LeadPoint? leadPoint = LeadPointFactory.CreateManualCommonCutLead(newLeadPointInput);
                return leadPoint as T;
            }
            if (typeFromHandle == typeof(AutoOrderedCommonCutCloseShapeLeadPoint))
            {
                LeadPoint? otherLeadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLead(newLeadPointInput);
                return otherLeadPoint as T;
            }
            if (typeFromHandle == typeof(AutoCommonCutLeadPoint))
            {
                LeadPoint? autoCommonCutLead = LeadPointFactory.CreateAutoCommonCutLead(newLeadPointInput);
                return autoCommonCutLead as T;
            }
            if (typeFromHandle == typeof(GroupedCommonCutLeadPoint))
            {
                throw new NotImplementedException("Not Possible");
            }
            if (typeFromHandle == typeof(BevelCloseShapeLeadPoint))
            {
                LeadPoint? bevelCloseShapeLead = LeadPointFactory.CreateBevelCloseShapeLead(newLeadPointInput);
                return bevelCloseShapeLead as T;
            }
            if (typeFromHandle == typeof(LastCutCloseShapeLeadPoint))
            {
                LeadPoint? lastCutCloseShapeLead = LeadPointFactory.CreateLastCutCloseShapeLead(newLeadPointInput);
                return lastCutCloseShapeLead as T;
            }
            if (typeFromHandle == typeof(CutEdgeNotCutEdgeCloseShapeLeadPoint))
            {
                LeadPoint? thirdLeadPoint = LeadPointFactory.CreateCutEdgeNotCutEdgeCloseShapeLead(newLeadPointInput);
                return thirdLeadPoint as T;
            }
            if (typeFromHandle == typeof(InnerCloseShapeLeadPoint))
            {
                LeadPoint? innerCloseShapeLead = LeadPointFactory.CreateInnerCloseShapeLead(newLeadPointInput);
                return innerCloseShapeLead as T;
            }
            if (typeFromHandle == typeof(OuterCloseShapeLeadPoint))
            {
                LeadPoint? outerCloseShapeLead = LeadPointFactory.CreateOuterCloseShapeLead(newLeadPointInput);
                return outerCloseShapeLead as T;
            }
            if (typeFromHandle == typeof(MarkingShapeLeadPoint))
            {
                LeadPoint? markingShapeLead = LeadPointFactory.CreateMarkingShapeLead(newLeadPointInput);
                return markingShapeLead as T;
            }
            if (typeFromHandle == typeof(OpenShapeLeadPoint))
            {
                LeadPoint? openShapeLead = LeadPointFactory.CreateOpenShapeLead(newLeadPointInput);
                return openShapeLead as T;
            }
            if (typeFromHandle == typeof(RemnantLeadPoint))
            {
                LeadPoint? remnantLead = LeadPointFactory.CreateRemnantLead(newLeadPointInput);
                return remnantLead as T;
            }
            if (typeFromHandle == typeof(MicroJointCloseShapeLeadPoint))
            {
                LeadPoint? microJointCloseShapeLead = LeadPointFactory.CreateMicroJointCloseShapeLead(newLeadPointInput);
                return microJointCloseShapeLead as T;
            }
            return default;
        }

        public static bool SetLeadPointsForPartManually(CAMShapeTool camShapeTool, UnitPoint unitPoint, CamCanvas camCanvas)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(camShapeTool);
                camShapeTool.UpdateMeasurements();
                ArgumentNullException.ThrowIfNull(camCanvas);
                double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
                if (hitWidth > 3.0)
                {
                    hitWidth = 3.0;
                }
                ToolPath toolPath = camCanvas.ToolPath;
                CloseShapeTool closedShapeOuterLayer = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                int num = toolPath.FindLeadPointIndex(closedShapeOuterLayer);
                if (num >= 0)
                {
                    _ = SetLeadPointManuallyAsPerSequence(closedShapeOuterLayer, camShapeTool, unitPoint, camCanvas, !closedShapeOuterLayer.IsOuterShape);
                    return true;
                }
                List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
                List<CAMShapeTool> list = [camShapeTool];
                List<CAMShapeTool> camShapes = list;
                if (camShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                {
                    List<CAMShapeTool> otherCamShapes = [.. currentCamShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camShapeTool.CommoncutGroupId)];
                    if (otherCamShapes != null && otherCamShapes.Count > 0)
                    {
                        camShapes.Clear();
                        camShapes.AddRange(otherCamShapes);
                    }
                }
                List<LeadPoint>? leadPoints = GenerateToolPath(camCanvas, camShapes, currentCamShapes);
                if (leadPoints == null)
                {
                    return false;
                }
                if (ApplicationInfo.IsPipeCAM())
                {
                    List<LeadPoint>? otherLeadPoints = null;
                    if (camCanvas.ConfigurationSettings.XAxisDirection == CommonEnums.AxisDirection.Positive && camCanvas.ConfigurationSettings.YAxisDirection == CommonEnums.AxisDirection.Positive)
                    {
                        otherLeadPoints = OrderPipeLeadPoints(leadPoints);
                    }
                    else if (camCanvas.ConfigurationSettings.XAxisDirection == CommonEnums.AxisDirection.Negetive && camCanvas.ConfigurationSettings.YAxisDirection == CommonEnums.AxisDirection.Positive)
                    {
                        otherLeadPoints = OrderPipeLeadPoints(leadPoints);
                    }
                    if (!otherLeadPoints.IsNullOrEmpty())
                    {
                        SetBevelCAxisAngles(otherLeadPoints, camCanvas.ConfigurationSettings.PipeCAxis);
                        leadPoints = otherLeadPoints;
                    }
                }
                toolPath.AddRange(leadPoints);
                return true;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                _ = Common.ShowMessage(Localization.LocalizedText.GetRequired("Cam.ToolpathGenerationFailed"));
                ExceptionHelper.LogError(exception);
                return false;
            }
        }

        public static void SetManualCuttingOrderWithIdenticalParts(IDrawObject drawObject, CAMShapeTool camShapeTool, UnitPoint firstUnitPoint, CommonCanvas commonCanvas, bool applyRotation)
        {
            ArgumentNullException.ThrowIfNull(commonCanvas);
            _ = commonCanvas.CoOrdinateSys.GetHitWidth();
            Configuration configuration = Configuration.GetConfiguration();
            CamCanvas camCanvas = commonCanvas as CamCanvas
                ?? throw new ArgumentException("Cutting order requires a CAM canvas.", nameof(commonCanvas));
            ToolPath toolPath = camCanvas.ToolPath;
            bool flag = drawObject is not CloseShapeTool;
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            ArgumentNullException.ThrowIfNull(camShapeTool);
            camShapeTool.UpdateMeasurementsAndLocation();
            UnitPoint centerOfGravityPoint = camShapeTool.CenterOfGravityPoint;
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            UnitPoint thirdUnitPoint = UnitPoint.Empty;
            UnitPoint fourthUnitPoint = UnitPoint.Empty;
            double num = 0.0;
            if (camShapeTool.RotationAngle != 0.0)
            {
                num = camShapeTool.RotationAngle;
                unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.FirstRotation - num);
                otherUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.SecondRotation - num);
                thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
                fourthUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.FourthRotation - num);
            }
            else
            {
                switch (camShapeTool.Rotation)
                {
                    case 0:
                    case 1:
                        num = configuration.FirstRotation;
                        unitPoint = firstUnitPoint;
                        otherUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                        thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                        fourthUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                        break;
                    case 2:
                        num = configuration.SecondRotation;
                        unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                        otherUnitPoint = firstUnitPoint;
                        thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                        fourthUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                        break;
                    case 3:
                        num = configuration.ThirdRotation;
                        unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                        otherUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                        thirdUnitPoint = firstUnitPoint;
                        fourthUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                        break;
                    case 4:
                        num = configuration.FourthRotation;
                        unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                        otherUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                        thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                        fourthUnitPoint = firstUnitPoint;
                        break;
                    default:
                        break;
                }
            }
            for (int i = 1; i < toolPath.Count && leadPointValidityInput.IsAllowedToContinue; i++)
            {
                LeadPoint leadPoint = toolPath[i];
                if (leadPoint is RemnantLeadPoint || leadPoint is BevelCloseShapeLeadPoint || leadPoint is BevelLeadPoint || leadPoint is LastCutCloseShapeLeadPoint || leadPoint is LastCutEdgeLeadPoint || (leadPoint.RequireCamShape().UniqueID != camShapeTool.UniqueID && leadPoint.RequireCamShape().Id != camShapeTool.Id && Convert.ToString(leadPoint.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShapeTool.Data, CultureInfo.CurrentCulture)))
                {
                    continue;
                }
                if (applyRotation)
                {
                    double leadRotation = leadPoint.RequireCamShape().RotationAngle % 360.0;
                    double targetRotation = camShapeTool.RotationAngle % 360.0;
                    if (!leadRotation.EqualsInPrecision(targetRotation, 1.0))
                    {
                        continue;
                    }
                }
                LeadPoint otherLeadPoint = leadPoint;
                ArgumentNullException.ThrowIfNull(drawObject);
                if (!(otherLeadPoint.RequireOriginalDrawObject().FamilyId == drawObject.FamilyId))
                {
                    continue;
                }
                int leadPointIndex = toolPath.FindLeadPointIndex(otherLeadPoint.RequireOriginalDrawObject());
                if (leadPointIndex == -1)
                {
                    continue;
                }
                otherLeadPoint.RequireCamShape().UpdateMeasurementsAndLocation();
                UnitPoint otherCenterOfGravityPoint = otherLeadPoint.RequireCamShape().CenterOfGravityPoint;
                UnitPoint targetPoint = UnitPoint.Empty;
                if (camShapeTool == otherLeadPoint.CamShape)
                {
                    targetPoint = firstUnitPoint;
                }
                else if (otherLeadPoint.RequireCamShape().RotationAngle != 0.0)
                {
                    UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, otherLeadPoint.RequireCamShape().RotationAngle - num);
                    targetPoint = otherCenterOfGravityPoint + (rotatedPoint - centerOfGravityPoint);
                }
                else
                {
                    switch (otherLeadPoint.RequireCamShape().Rotation)
                    {
                        case 0:
                        case 1:
                            targetPoint = otherCenterOfGravityPoint + (unitPoint - centerOfGravityPoint);
                            break;
                        case 2:
                            targetPoint = otherCenterOfGravityPoint + (otherUnitPoint - centerOfGravityPoint);
                            break;
                        case 3:
                            targetPoint = otherCenterOfGravityPoint + (thirdUnitPoint - centerOfGravityPoint);
                            break;
                        case 4:
                            targetPoint = otherCenterOfGravityPoint + (fourthUnitPoint - centerOfGravityPoint);
                            break;
                        default:
                            break;
                    }
                }
                if (flag && otherLeadPoint is CommonCutLeadPoint)
                {
                    IDrawObject originalDrawObject = otherLeadPoint.RequireOriginalDrawObject();
                    _ = ApplyManualLeadMove(originalDrawObject, otherLeadPoint.RequireCamShape(), targetPoint, camCanvas, isInner: false, leadPointValidityInput);
                }
                else if (otherLeadPoint is CommonCutLeadPoint)
                {
                    _ = ApplyManualLeadMove(otherLeadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer(), otherLeadPoint.RequireCamShape(), targetPoint, camCanvas, isInner: false, leadPointValidityInput);
                }
                else if (drawObject is CloseShapeTool closeShape)
                {
                    bool isInnerContour = drawObject is not CloseShapeTool || !closeShape.IsOuterShape;
                    _ = ApplyManualLeadMove(otherLeadPoint.RequireOriginalDrawObject(), otherLeadPoint.RequireCamShape(), targetPoint, camCanvas, isInnerContour, leadPointValidityInput);
                }
            }
        }

        public static void SetAutoCommonCutCuttingOrder(ref CAMShapeTool camShapeTool, CamCanvas camCanvas)
        {
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            ArgumentNullException.ThrowIfNull(camCanvas);
            ArgumentNullException.ThrowIfNull(camShapeTool);
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            NewLeadPointInput newLeadPointInput = new(null, camShapeTool, [], leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configurationSettings);
            if (Enumerable.Any(camShapeTool.CAMShapeParam.CommonCutObjects, drawObject => drawObject is PolyLineTool))
            {
                for (int num = 0; num < camShapeTool.CAMShapeParam.CommonCutObjects.Count; num++)
                {
                    if (camShapeTool.CAMShapeParam.CommonCutObjects[num] is not PolyLineTool)
                    {
                        continue;
                    }
                    if (camShapeTool.CAMShapeParam.CommonCutObjects[num] is not PolyLineTool polyLineTool)
                    {
                        continue;
                    }
                    List<LineTool> list = PolylineHelper.DividePolyLineToLines(polyLineTool);
                    camShapeTool.CAMShapeParam.CommonCutObjects.RemoveAt(num);
                    list.Reverse();
                    foreach (LineTool item in list)
                    {
                        camShapeTool.CAMShapeParam.CommonCutObjects.Insert(num, item);
                    }
                    num += list.Count - 1;
                }
            }
            CAMShapeTool shape = camShapeTool;
            string? shapeData = shape.Data?.ToString();
            if (shapeData is not null && camCanvas.PartsCollection.FirstOrDefault(partInfo => partInfo is CommonCutPartInfo && partInfo is not ConnectedPartInfo && partInfo.Data?.ToString() == shapeData) is CommonCutPartInfo commonCutPartInfo)
            {
                if (commonCutPartInfo.Clone() is not CommonCutPartInfo commonCutPartInfoClone)
                {
                    return;
                }
                List<LeadPoint>? leads = CommonCutLeadHelper.CreateLeads(camShapeTool, commonCutPartInfoClone, newLeadPointInput);
                if (leads != null)
                {
                    camCanvas.ToolPath.AddRange(leads);
                }
            }
        }

        public static void SetManualCommonCutCuttingOrder(CAMShapeTool camShapeTool, UnitPoint rotatedPoint, CamCanvas camCanvas)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            ArgumentNullException.ThrowIfNull(camShapeTool);
            string? shapeData = camShapeTool.Data?.ToString();
            if (shapeData is null || camCanvas.PartsCollection.FirstOrDefault(partInfo => partInfo is CommonCutPartInfo && partInfo.Data?.ToString() == shapeData) is not CommonCutPartInfo commonCutPartInfo)
            {
                return;
            }
            UnitPoint otherUnitPoint = rotatedPoint;
            if (Enumerable.Any(camShapeTool.CAMShapeParam.CommonCutObjects, drawObject => drawObject is PolyLineTool))
            {
                for (int num = 0; num < camShapeTool.CAMShapeParam.CommonCutObjects.Count; num++)
                {
                    if (camShapeTool.CAMShapeParam.CommonCutObjects[num] is not PolyLineTool)
                    {
                        continue;
                    }
                    if (camShapeTool.CAMShapeParam.CommonCutObjects[num] is not PolyLineTool polyLineTool)
                    {
                        continue;
                    }
                    List<LineTool> list = PolylineHelper.DividePolyLineToLines(polyLineTool);
                    camShapeTool.CAMShapeParam.CommonCutObjects.RemoveAt(num);
                    list.Reverse();
                    foreach (LineTool item in list)
                    {
                        camShapeTool.CAMShapeParam.CommonCutObjects.Insert(num, item);
                    }
                    num += list.Count - 1;
                }
            }
            UnitPoint unitPoint = new(camShapeTool.CurrentLocation.Location);
            if (camShapeTool.RotationAngle != 0.0)
            {
                rotatedPoint = PointHelper.GetRotatedPoint(rotatedPoint, camShapeTool.CenterOfGravityPoint, 0.0 - camShapeTool.RotationAngle);
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camShapeTool.Clone();
                cAMShapeTool.RotateShape(0.0 - camShapeTool.RotationAngle, cAMShapeTool.CenterOfGravityPoint);
                unitPoint = new UnitPoint(cAMShapeTool.CurrentLocation.Location);
            }
            rotatedPoint -= unitPoint;
            List<CommonCutType> commonCutTypes = CommonCutLeadHelper.CloneWithParents(commonCutPartInfo.RequireCommonCutTypes());
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(commonCutTypes.Select(commonCutType => commonCutType.RequireModifiedShape()).ToList());
            UnitPoint movementOffset = new UnitPoint(0.0, 0.0) - new UnitPoint(boundingRectangle.Location);
            if (!movementOffset.IsZero)
            {
                commonCutTypes.ForEach(otherCommonCutType =>
                {
                    otherCommonCutType.Move(movementOffset);
                });
            }
            List<UnitPoint>? matchingPoints = CommonCutLeadHelper.FindMatchingPoints(commonCutTypes, rotatedPoint, camCanvas.CoOrdinateSys.GetHitWidth());
            if (matchingPoints == null)
            {
                return;
            }
            for (int index = 0; index < matchingPoints.Count; index++)
            {
                matchingPoints[index] += unitPoint;
            }
            for (int pointIndex = 0; pointIndex < matchingPoints.Count; pointIndex++)
            {
                if (camShapeTool.RotationAngle != 0.0)
                {
                    matchingPoints[pointIndex] = PointHelper.GetRotatedPoint(matchingPoints[pointIndex], camShapeTool.CenterOfGravityPoint, camShapeTool.RotationAngle);
                }
            }
            List<LeadPoint>? leadPointsAtPoints = CreateLeadPointsAtPoints(matchingPoints, camShapeTool, otherUnitPoint, camCanvas);
            if (leadPointsAtPoints != null)
            {
                CommonCutLeadHelper.ReplaceLeads(camCanvas.ToolPath, leadPointsAtPoints, camShapeTool);
            }
        }

        private static List<LeadPoint>? CreateLeadPointsAtPoints(List<UnitPoint> unitPoints, CAMShapeTool camShape, UnitPoint unitPoint, CamCanvas camCanvas)
        {
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
            ToolPath toolPath = camCanvas.ToolPath;
            _ = new List<CAMShapeTool>();
            List<LeadPoint> list = [];
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            List<CAMShapeTool> camShapes = [.. from cAMShapeTool in camCanvas.GetCurrentCamShapes()
                                        where cAMShapeTool.UniqueID != camShape.UniqueID
                                        select cAMShapeTool];
            for (int num = 0; num < unitPoints.Count; num++)
            {
                UnitPoint otherUnitPoint = unitPoints[num];
                ShapeFinder.ShapeHit? @class = ShapeFinder.FindOutlineHit(otherUnitPoint, camCanvas);
                if (@class != null)
                {
                    IDrawObject hitObject = @class.HitObject;
                    LeadPoint? leadPoint = null;
                    if (hitObject is CloseShapeTool closeShapeTool)
                    {
                        bool flag = !closeShapeTool.IsOuterShape;
                        if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.Cutting && !flag)
                        {
                            if (!closeShapeTool.IsPointOn(unitPoint, isAllPoints: false, hitWidth))
                            {
                                continue;
                            }
                            NewLeadPointManuallyInput newLeadPointManuallyInput = new(closeShapeTool, camShape, camShapes, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configurationSettings, unitPoint);
                            LeadPoint? manualCloseShapeLead = LeadPointFactory.CreateManualCloseShapeLead(newLeadPointManuallyInput, hitWidth, isInner: false);
                            if (manualCloseShapeLead != null)
                            {
                                list.Clear();
                                manualCloseShapeLead.CommonCutGroupIndex = int.MaxValue;
                                list.Add(manualCloseShapeLead);
                                return list;
                            }
                        }
                        else
                        {
                            int toolPathCount = -1;
                            leadPoint = CreateManualLeadPoint(closeShapeTool, camShape, otherUnitPoint, toolPath, out toolPathCount, hitWidth, flag, camShapes, configurationSettings, leadPointValidityInput);
                        }
                    }
                    else
                    {
                        if (hitObject is not LineTool line)
                        {
                            throw new InvalidOperationException("Error in Lead");
                        }
                        if (list.FindIndex(otherLeadPoint => otherLeadPoint.OriginalDrawObject == line) > -1)
                        {
                            continue;
                        }
                        CloseShapeTool closeShapeFromDrawObject = CloseShapeTool.CreateCloseShapeFromDrawObject(line);
                        NewLeadPointInput newLeadPointInput = new(closeShapeFromDrawObject, camShape, null, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configurationSettings);
                        leadPoint = LeadPointFactory.CreateGroupedCommonCutLead(newLeadPointInput, hitObject);
                    }
                    if (leadPoint == null)
                    {
                        return null;
                    }
                    leadPoint.CommonCutGroupIndex = num;
                    list.Add(leadPoint);
                }
            }
            return list;
        }

        public static bool MoveLeadPointManually(IDrawObject? drawObject, CAMShapeTool camShapeTool, UnitPoint unitPoint, CamCanvas camCanvas, bool isInner, ref bool isCheckIntersectionWithOtherShapes, ToolPath? toolPath = null)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            ArgumentNullException.ThrowIfNull(camShapeTool);
            ArgumentNullException.ThrowIfNull(camCanvas);
            LeadPointValidityInput leadPointValidityInput = new(isCheckIntersectionWithOtherShapes);
            bool result = ApplyManualLeadMove(drawObject, camShapeTool, unitPoint, camCanvas, isInner, leadPointValidityInput, toolPath);
            isCheckIntersectionWithOtherShapes = leadPointValidityInput.IsCheckIntersectionWithOtherShapes;
            return result;
        }

        private static bool ApplyManualLeadMove(IDrawObject drawObject, CAMShapeTool camShape, UnitPoint unitPoint, CamCanvas currentCanvas, bool isInner, LeadPointValidityInput leadPointValidityInput, ToolPath? otherToolPath = null)
        {
            Configuration configurationSettings = currentCanvas.ConfigurationSettings;
            ToolPath toolPath = otherToolPath ?? currentCanvas.ToolPath;
            double num = currentCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            int existingIndex = -1;
            LeadPoint? leadPoint = toolPath.FindLeadPoint(drawObject);
            leadPoint ??= toolPath.FindSlicingLeadPoint(camShape);
            if (leadPoint == null && drawObject is CloseShapeTool closeShape)
            {
                CloseShapeTool? closeShapeTool = closeShape;
                bool isOuterShape = closeShapeTool.IsOuterShape;
                int index = toolPath.FindIndex(otherLeadPoint => otherLeadPoint.CamShape == camShape && otherLeadPoint is AutoCommonCutLeadPoint);
                if (!isOuterShape || index <= -1)
                {
                    return false;
                }
                leadPoint = toolPath[index];
            }
            else if (leadPoint == null)
            {
                return false;
            }
            existingIndex = toolPath.IndexOf(leadPoint);
            List<CAMShapeTool> list = [.. from cAMShapeTool in currentCanvas.GetCurrentCamShapes()
                                       where cAMShapeTool.UniqueID != camShape.UniqueID
                                       select cAMShapeTool];
            if (existingIndex < 0)
            {
                LeadPoint? manualLeadPoint = CreateManualLeadPoint(drawObject, camShape, unitPoint, toolPath, out int insertPosition, num, isInner, list, configurationSettings, leadPointValidityInput);
                if (manualLeadPoint != null)
                {
                    if (!AreLeadPointsInsideSheet(manualLeadPoint))
                    {
                        return false;
                    }
                    toolPath.Insert(insertPosition, manualLeadPoint);
                    return true;
                }
            }
            else
            {
                if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    try
                    {
                        AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = currentCanvas;
                        return TryMoveLeadPoint(currentCanvas, leadPoint, camShape, unitPoint, toolPath, num, list, leadPointValidityInput);
                    }
                    finally
                    {
                        AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = null;
                    }
                }
                if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                {
                    LeadPoint? topBevelLeadPoint = null;
                    LeadPoint? otherMovedLeadPoint = null;
                    LeadPoint? bottomBevelLeadPoint = null;
                    List<LeadPoint> leadPoints = [];
                    NewLeadPointInput newLeadPointInput = new(null, camShape, list, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configurationSettings);
                    List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
                    if (drawObject is CloseShapeTool otherCloseShape)
                    {
                        bevelCuttingSequence = CloseShapeCuttingSequence.GetBevelCuttingSequence(otherCloseShape.CloseShapeCuttingSequence);
                    }
                    foreach (BevelCuttingType item in bevelCuttingSequence)
                    {
                        switch (item)
                        {
                            case BevelCuttingType.Side:
                                if (HasVaryingBevelSideHeight(lastCutCloseShapeLeadPoint.OriginalSideCloseShape))
                                {
                                    otherMovedLeadPoint = CreateMovedLeadPoint(leadPoint, camShape, unitPoint, toolPath, num, isInner, list, leadPointValidityInput);
                                    if (!AreLeadPointsInsideSheet(otherMovedLeadPoint))
                                    {
                                        return false;
                                    }
                                    if (otherMovedLeadPoint != null)
                                    {
                                        leadPoints.Add(otherMovedLeadPoint);
                                    }
                                }
                                break;
                            case BevelCuttingType.Top:
                                if (leadPoint.OriginalDrawObject is not CloseShapeTool topCloseShape)
                                {
                                    break;
                                }
                                topBevelLeadPoint = CreateTopBevelLeadPoint(newLeadPointInput, topCloseShape);
                                if (topBevelLeadPoint != null)
                                {
                                    if (!AreLeadPointsInsideSheet(topBevelLeadPoint))
                                    {
                                        return false;
                                    }
                                    leadPoints.Add(topBevelLeadPoint);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (leadPoint.OriginalDrawObject is not CloseShapeTool bottomCloseShape)
                                {
                                    break;
                                }
                                bottomBevelLeadPoint = CreateBottomBevelLeadPoint(newLeadPointInput, bottomCloseShape);
                                if (bottomBevelLeadPoint != null)
                                {
                                    if (!AreLeadPointsInsideSheet(bottomBevelLeadPoint))
                                    {
                                        return false;
                                    }
                                    leadPoints.Add(bottomBevelLeadPoint);
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    if (leadPoints != null && leadPoints.Count != 0)
                    {
                        if (CheckIndexAccessible(existingIndex, toolPath.Count))
                        {
                            toolPath.RemoveAt(existingIndex);
                        }
                        for (int leadOffset = 0; leadOffset < leadPoints.Count; leadOffset++)
                        {
                            if (existingIndex >= toolPath.Count)
                            {
                                toolPath.Add(leadPoints[leadOffset]);
                            }
                            else
                            {
                                toolPath.Insert(existingIndex, leadPoints[leadOffset]);
                            }
                            existingIndex++;
                        }
                        return true;
                    }
                    return false;
                }
                if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    return TryUpdateBevelLeadPoint(currentCanvas, bevelCloseShapeLeadPoint, camShape, unitPoint, num, existingIndex, list, leadPointValidityInput);
                }
                LeadPoint? movedLeadPoint = CreateMovedLeadPoint(leadPoint, camShape, unitPoint, toolPath, num, isInner, list, leadPointValidityInput);
                if (movedLeadPoint != null)
                {
                    if (!AreLeadPointsInsideSheet(movedLeadPoint))
                    {
                        return false;
                    }
                    toolPath[existingIndex] = movedLeadPoint;
                    if (camShape.CAMShapeParam.CommonCutObjects.Count > 0 && currentCanvas.CurrentCommand is RepeatLeadOnIdenticalPartsCommand)
                    {
                        toolPath = CommonCutLeadHelper.PlaceMatchingLeads(camShape, currentCanvas, drawObject as CloseShapeTool, unitPoint, toolPath);
                    }
                    return true;
                }
            }
            return false;
        }

        public static void MoveLeadPoint(LeadPoint? leadPoint, UnitPoint unitPoint)
        {
            _ = (leadPoint?.Move(unitPoint));
        }

        public static bool RotateLeadPoint(LeadPoint? leadPoint, double degree, UnitPoint unitPoint)
        {
            return leadPoint?.Rotate(degree, unitPoint) ?? false;
        }

        public static IReadOnlyList<LeadPoint> GetLeadPointsForExport(ToolPath toolPath)
        {
            List<LeadPoint> list = [];
            ArgumentNullException.ThrowIfNull(toolPath);
            foreach (LeadPoint item in toolPath)
            {
                list.AddRange(item.Export());
            }
            return list;
        }

        public static bool WarnLeadIntersectsWithNestedShapes()
        {
            if (LeadSheetCheckState.IsDecisionTaken && LeadPartCheckState.AllowPiercingOverlap)
            {
                return LeadSheetCheckState.ContinueGeneration;
            }
            string message = CustomResourceManager.GetUIMessage("PIERCING_WILL_OVERLAP_THE_PART") + Environment.NewLine +
                CustomResourceManager.GetUIMessage("DO_YOU_WANT_TO_CONTINUE");
            MessageBoxResult result = Common.ShowMessage(message, CustomResourceManager.GetUIMessage("Warning"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            LeadSheetCheckState.IsDecisionLocked = true;
            LeadSheetCheckState.IsDecisionTaken = true;
            LeadSheetCheckState.ContinueGeneration = true;
            LeadPartCheckState.AllowPiercingOverlap = result == MessageBoxResult.Yes;
            return true;
        }

        public static bool CanGenerateLeadPointUsingExtensionMethod(IDrawObject? drawObject, UnitPoint firstUnitPoint, double hitWidth, ref UnitPoint secondUnitPoint)
        {
            if (drawObject == null)
            {
                return false;
            }
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        if (drawObject.ShapeParam is not CurveParameter curveParameter)
                        {
                            break;
                        }
                        if (curveParameter.IsGenerated)
                        {
                            if (ArcHelper.IsPointOnCurve(curveParameter, firstUnitPoint, hitWidth))
                            {
                                secondUnitPoint = curveParameter.StartPoint;
                                return true;
                            }
                            break;
                        }
                        if (firstUnitPoint.IsConnected(curveParameter.StartPoint, hitWidth))
                        {
                            secondUnitPoint = curveParameter.StartPoint;
                            return true;
                        }
                        if (firstUnitPoint.IsConnected(curveParameter.EndPoint, hitWidth))
                        {
                            secondUnitPoint = curveParameter.EndPoint;
                            return true;
                        }
                        break;
                    }
                case CommonEnums.EShape.Line:
                    {
                        if (drawObject.ShapeParam is not LineParameter lineParameter)
                        {
                            break;
                        }
                        if (firstUnitPoint.IsConnected(lineParameter.StartPoint, hitWidth))
                        {
                            secondUnitPoint = lineParameter.StartPoint;
                            return true;
                        }
                        if (firstUnitPoint.IsConnected(lineParameter.EndPoint, hitWidth))
                        {
                            secondUnitPoint = lineParameter.EndPoint;
                            return true;
                        }
                        break;
                    }
                case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                    CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            return false;
        }

        private static List<List<IDrawObject>> GroupShapesAtMicroJoints(CloseShapeTool closeShape)
        {
            List<IDrawObject> list = [];
            List<List<IDrawObject>> drawObjects = [];
            List<IDrawObject> otherDrawObjects = [];
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            int num = -1;
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                if (drawingObjects[i].OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                {
                    num = i;
                    break;
                }
            }
            if (num is not 0 and not -1)
            {
                list.Add(drawingObjects[num]);
                if (num != drawingObjects.Count - 1)
                {
                    list.AddRange(drawingObjects.Skip(num + 1));
                }
                if (num > 0)
                {
                    list.AddRange(drawingObjects.Take(num));
                }
            }
            else
            {
                list = drawingObjects;
            }
            foreach (IDrawObject item in list)
            {
                if (item.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                {
                    otherDrawObjects.Add(item);
                }
                else if (otherDrawObjects.Count > 0)
                {
                    drawObjects.Add([.. otherDrawObjects]);
                    otherDrawObjects.Clear();
                }
            }
            if (otherDrawObjects.Count > 0)
            {
                drawObjects.Add([.. otherDrawObjects]);
                otherDrawObjects.Clear();
            }
            return drawObjects;
        }

        private static List<IDrawObject> RemoveFirstAndLast(List<IDrawObject> drawObjects)
        {
            if (drawObjects.Count == 3)
            {
                return drawObjects;
            }
            _ = drawObjects.Remove(drawObjects.First());
            _ = drawObjects.Remove(drawObjects.Last());
            return drawObjects;
        }

        public static List<LoopDetails> GetLoopDetails(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return [];
            }
            double camCorrectCountourTolerance = CommonConstants.CamCorrectCountourTolerance;
            List<LoopDetails> list = [];
            List<List<IDrawObject>> drawObjects = GroupShapesAtMicroJoints(closeShape);
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            for (int i = 0; i < drawObjects.Count; i++)
            {
                List<IDrawObject> otherDrawObjects = drawObjects[i];
                if (otherDrawObjects == null)
                {
                    continue;
                }
                int num = drawingObjects.IndexOf(otherDrawObjects.First());
                if (num == -1 || otherDrawObjects.Count < 3)
                {
                    continue;
                }
                num = (otherDrawObjects.Count > 3) ? (num + 1) : num;
                IDrawObject? firstLoopObject = (otherDrawObjects.Count > 3) ? otherDrawObjects.First() : null;
                IDrawObject? lastLoopObject = (otherDrawObjects.Count > 3) ? otherDrawObjects.Last() : null;
                IDrawObject? cuttingObject = ShapeHelper.GetPreviousNonLoopShape(otherDrawObjects.First(), drawingObjects);
                List<IDrawObject> loop = RemoveFirstAndLast(otherDrawObjects);
                UnitPoint meetPoint = UnitPoint.Empty;
                if (loop.First().ObjectType == CommonEnums.EShape.Line && loop.Last().ObjectType == CommonEnums.EShape.Line)
                {
                    if (loop.First() is not LineTool lineTool || loop.Last() is not LineTool line)
                    {
                        continue;
                    }
                    if (!lineTool.LineParam.StartPoint.IsConnected(line.LineParam.StartPoint, camCorrectCountourTolerance) && !lineTool.LineParam.StartPoint.IsConnected(line.LineParam.EndPoint, camCorrectCountourTolerance))
                    {
                        if (lineTool.LineParam.EndPoint.IsConnected(line.LineParam.StartPoint, camCorrectCountourTolerance) || lineTool.LineParam.EndPoint.IsConnected(line.LineParam.EndPoint, camCorrectCountourTolerance))
                        {
                            meetPoint = lineTool.LineParam.EndPoint;
                        }
                    }
                    else
                    {
                        meetPoint = lineTool.LineParam.StartPoint;
                    }
                }
                LoopDetails loopDetails = new()
                {
                    FirstLoopObject = firstLoopObject,
                    LastLoopObject = lastLoopObject,
                    CuttingObject = cuttingObject ?? otherDrawObjects.First(),
                    Loop = loop,
                    Index = num,
                    MeetPoint = meetPoint
                };
                LoopDetails item = loopDetails;
                list.Add(item);
            }
            return [.. list.OrderBy(otherLoopDetails => otherLoopDetails.Index)];
        }

        public static LoopDetails? FindLoopBasedOnLoopObjectMeetPoint(UnitPoint unitPoint, IReadOnlyList<LoopDetails> loopDetails)
        {
            ArgumentNullException.ThrowIfNull(loopDetails);
            foreach (LoopDetails item in loopDetails)
            {
                if (unitPoint.EqualsInPrecision4(item.MeetPoint))
                {
                    return item;
                }
            }
            return null;
        }

        public static LoopDetails? FindLoopBasedOnLoopObject(IDrawObject drawObject, IReadOnlyList<LoopDetails> loopDetails)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            if (drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
            {
                return null;
            }
            ArgumentNullException.ThrowIfNull(loopDetails);
            foreach (LoopDetails item in loopDetails)
            {
                if (item.FirstLoopObject == null || item.FirstLoopObject != drawObject)
                {
                    if (item.LastLoopObject == null || item.LastLoopObject != drawObject)
                    {
                        if (item.Loop.Contains(drawObject))
                        {
                            return item;
                        }
                        continue;
                    }
                    return item;
                }
                return item;
            }
            return null;
        }

        public static LoopDetails? FindLoopBasedOnPoint(UnitPoint unitPoint, IReadOnlyList<LoopDetails> loopDetails, double hitWidth)
        {
            ArgumentNullException.ThrowIfNull(loopDetails);
            foreach (LoopDetails item in loopDetails)
            {
                if (item.FirstLoopObject != null)
                {
                    UnitPoint[] polylinePoints = item.FirstLoopObject.GetPolylinePoints(isAllPoints: true);
                    if (IsPointOnPolyline(polylinePoints, unitPoint, hitWidth))
                    {
                        return item;
                    }
                }
                if (item.LastLoopObject != null)
                {
                    UnitPoint[] otherPolylinePoints = item.LastLoopObject.GetPolylinePoints(isAllPoints: true);
                    if (IsPointOnPolyline(otherPolylinePoints, unitPoint, hitWidth))
                    {
                        return item;
                    }
                }
                foreach (IDrawObject drawObject in item.Loop)
                {
                    UnitPoint[] secondPolylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                    if (IsPointOnPolyline(secondPolylinePoints, unitPoint, hitWidth))
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        private static bool IsPointOnPolyline(UnitPoint[] unitPoints, UnitPoint unitPoint, double hitWidth)
        {
            int num = 0;
            while (true)
            {
                if (num < unitPoints.Length - 1)
                {
                    if (LineHelper.IsFloatingPointInLine(unitPoints[num], unitPoints[num + 1], unitPoint, hitWidth))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return false;
            }
            return true;
        }

        public static void AddLoops(IReadOnlyList<LoopDetails>? loopDetails, LoopDetails? otherLoopDetails, List<IDrawObject> drawObjects)
        {
            if (loopDetails == null)
            {
                return;
            }
            foreach (LoopDetails item in loopDetails)
            {
                IDrawObject? otherDrawObject = item.CuttingObject;
                if (otherDrawObject == null)
                {
                    continue;
                }
                List<IDrawObject> list = [.. drawObjects.Where(secondDrawObject => secondDrawObject.Id == otherDrawObject.Id || secondDrawObject.FamilyId == otherDrawObject.FamilyId)];
                if (list == null || list.Count == 0)
                {
                    continue;
                }
                IDrawObject? drawObject = list.FirstOrDefault(secondDrawObject => secondDrawObject.Id == otherDrawObject.Id);
                if (drawObject == null)
                {
                    _ = list.FirstOrDefault();
                }
                if (drawObject == null)
                {
                    continue;
                }
                ArgumentNullException.ThrowIfNull(drawObjects);
                int num = drawObjects.IndexOf(drawObject);
                if (num >= 0)
                {
                    if (item.FirstLoopObject != null)
                    {
                        num = ShapeHelper.GetNextIndex(num, drawObjects.Count);
                    }
                    num++;
                    if (num <= drawObjects.Count)
                    {
                        drawObjects.InsertRange(num, item.Loop);
                    }
                    else
                    {
                        drawObjects.AddRange(item.Loop);
                    }
                }
            }
            if (otherLoopDetails != null)
            {
                ArgumentNullException.ThrowIfNull(drawObjects);
                _ = drawObjects.RemoveAll(otherLoopDetails.Loop.Contains);
            }
        }

        public static void AddLoop(LoopDetails? loopDetails, List<IDrawObject> drawObjects)
        {
            if (loopDetails == null)
            {
                return;
            }
            IDrawObject? otherDrawObject = loopDetails.CuttingObject;
            if (otherDrawObject == null)
            {
                return;
            }
            List<IDrawObject> list = [.. drawObjects.Where(secondDrawObject => secondDrawObject.Id == otherDrawObject.Id || secondDrawObject.FamilyId == otherDrawObject.FamilyId)];
            if (list == null || list.Count == 0)
            {
                return;
            }
            IDrawObject? drawObject = list.FirstOrDefault(secondDrawObject => secondDrawObject.Id == otherDrawObject.Id);
            if (drawObject == null)
            {
                _ = list.FirstOrDefault();
            }
            if (drawObject == null)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(drawObjects);
            int num = drawObjects.IndexOf(drawObject);
            if (num >= 0)
            {
                num++;
                if (loopDetails.FirstLoopObject != null)
                {
                    num++;
                }
                if (num <= drawObjects.Count)
                {
                    drawObjects.InsertRange(num, loopDetails.Loop);
                }
                else
                {
                    drawObjects.AddRange(loopDetails.Loop);
                }
            }
        }

        public static void RemoveLoops(List<LoopDetails>? loopDetails, List<IDrawObject> drawObjects)
        {
            if (loopDetails == null)
            {
                return;
            }
            using List<LoopDetails>.Enumerator enumerator = loopDetails.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject>? predicate = null;
                LoopDetails otherLoopDetails = enumerator.Current;
                predicate = otherLoopDetails.Loop.Contains;
                ArgumentNullException.ThrowIfNull(drawObjects);
                _ = drawObjects.RemoveAll(predicate);
            }
        }

        public static void RemoveLoop(LoopDetails? loopDetails, List<IDrawObject> drawObjects)
        {
            if (loopDetails != null)
            {
                ArgumentNullException.ThrowIfNull(drawObjects);
                _ = drawObjects.RemoveAll(loopDetails.Loop.Contains);
            }
        }

        private static List<CAMShapeTool> OrderCommonCutShapes(CommonEnums.CommonCutType commonCutType, List<CAMShapeTool> firstCamShapes, List<CAMShapeTool> secondCamShapes)
        {
            int num = secondCamShapes.IndexOf(firstCamShapes.First());
            if (num < 0)
            {
                return secondCamShapes;
            }
            firstCamShapes.ForEach(camShape =>
            {
                _ = secondCamShapes.Remove(camShape);
            });
            secondCamShapes.InsertRange(num, firstCamShapes);
            switch (commonCutType)
            {
                case CommonEnums.CommonCutType.PartByPartCut:
                    secondCamShapes = OrderCommonCutShapesByOuterContour(commonCutType, firstCamShapes, secondCamShapes);
                    break;
                case CommonEnums.CommonCutType.SliceCut:
                    secondCamShapes = OrderCommonCutShapesByInnerContours(commonCutType, firstCamShapes, secondCamShapes);
                    break;
                case CommonEnums.CommonCutType.None:
                case CommonEnums.CommonCutType.Type1:
                case CommonEnums.CommonCutType.Type2:
                default:
                    break;
            }
            return secondCamShapes;
        }

        private static List<CAMShapeTool> OrderCommonCutShapesByOuterContour(CommonEnums.CommonCutType commonCutType, List<CAMShapeTool> firstCamShapes, List<CAMShapeTool> secondCamShapes)
        {
            for (int i = 0; i < firstCamShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = firstCamShapes[i];
                List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                if (closedShapeInnerObjects.Count == 0)
                {
                    continue;
                }
                List<CAMShapeTool> camShapes = [];
                for (int j = 0; j < closedShapeInnerObjects.Count; j++)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[j];
                    if (closeShapeTool.Children != null && closeShapeTool.Children.Count != 0)
                    {
                        camShapes.AddRange([.. closeShapeTool.Children]);
                    }
                }
                if (camShapes == null || camShapes.Count == 0)
                {
                    continue;
                }
                camShapes.ForEach(item =>
                {
                    _ = secondCamShapes.Remove(item);
                });
                int index = secondCamShapes.IndexOf(cAMShapeTool);
                secondCamShapes.InsertRange(index, camShapes);
                for (int num = 0; num < camShapes.Count; num++)
                {
                    CAMShapeTool camShape = camShapes[num];
                    if (camShape.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)
                    {
                        continue;
                    }
                    List<CAMShapeTool> list = [.. secondCamShapes.Where(camShapeTool => camShapeTool.CommoncutGroupId == camShape.CommoncutGroupId)];
                    if (list != null && list.Count != 0)
                    {
                        list.ForEach(item =>
                        {
                            _ = camShapes.Remove(item);
                        });
                        secondCamShapes = OrderCommonCutShapes(commonCutType, list, secondCamShapes);
                        num = -1;
                    }
                }
                secondCamShapes = OrderCommonCutShapesByOuterContour(commonCutType, camShapes, secondCamShapes);
            }
            return secondCamShapes;
        }

        private static List<CAMShapeTool> OrderCommonCutShapesByInnerContours(CommonEnums.CommonCutType commonCutType, List<CAMShapeTool> firstCamShapes, List<CAMShapeTool> secondCamShapes)
        {
            List<CAMShapeTool> camShapes = [];
            for (int i = 0; i < firstCamShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = firstCamShapes[i];
                List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                if (closedShapeInnerObjects.Count == 0)
                {
                    continue;
                }
                for (int j = 0; j < closedShapeInnerObjects.Count; j++)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[j];
                    if (closeShapeTool.Children != null && closeShapeTool.Children.Count != 0)
                    {
                        camShapes.AddRange([.. closeShapeTool.Children]);
                    }
                }
            }
            if (camShapes != null && camShapes.Count != 0)
            {
                camShapes.ForEach(item =>
                {
                    _ = secondCamShapes.Remove(item);
                });
                int index = secondCamShapes.IndexOf(firstCamShapes.First());
                secondCamShapes.InsertRange(index, camShapes);
                for (int num = 0; num < camShapes.Count; num++)
                {
                    CAMShapeTool camShape = camShapes[num];
                    if (camShape.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)
                    {
                        continue;
                    }
                    List<CAMShapeTool> list = [.. secondCamShapes.Where(camShapeTool => camShapeTool.CommoncutGroupId == camShape.CommoncutGroupId)];
                    if (list != null && list.Count != 0)
                    {
                        list.ForEach(item =>
                        {
                            _ = camShapes.Remove(item);
                        });
                        secondCamShapes = OrderCommonCutShapes(commonCutType, list, secondCamShapes);
                        num = -1;
                    }
                }
                secondCamShapes = OrderCommonCutShapesByOuterContour(commonCutType, camShapes, secondCamShapes);
                return secondCamShapes;
            }
            return secondCamShapes;
        }

        private static bool HasCommonCutLeadPointFor(CAMShapeTool camShape, params List<LeadPoint>[] leadPoints)
        {
            if (camShape != null && leadPoints != null && leadPoints.Length != 0)
            {
                List<LeadPoint> list = [];
                foreach (List<LeadPoint> otherLeadPoints in leadPoints)
                {
                    if (otherLeadPoints != null && otherLeadPoints.Count != 0)
                    {
                        list.AddRange(otherLeadPoints);
                    }
                }
                if (list != null && list.Count != 0)
                {
                    List<AutoOrderedCommonCutCloseShapeLeadPoint> autoOrderedCommonCutCloseShapeLeadPoints = [.. list.Where(leadPoint => leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>()];
                    if (autoOrderedCommonCutCloseShapeLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoints.Count != 0)
                    {
                        foreach (AutoOrderedCommonCutCloseShapeLeadPoint item in autoOrderedCommonCutCloseShapeLeadPoints)
                        {
                            if (item.ParticipatedCamShapesUniqueIds != null && item.ParticipatedCamShapesUniqueIds.Count != 0 && item.ParticipatedCamShapesUniqueIds.Contains(camShape.UniqueID))
                            {
                                return true;
                            }
                        }
                        return false;
                    }
                    return false;
                }
                return false;
            }
            return false;
        }

        private static void CreateLeadPointsByContourOrder(bool recurse, NewLeadPointInput newLeadPointInput, List<ContourNode>? contourNodes, Func<NewLeadPointInput, CloseShapeTool, LeadPoint?> callback, ref List<LeadPoint> leadPoints)
        {
            if (contourNodes == null || contourNodes.Count == 0)
            {
                return;
            }
            List<LeadPoint> list = [];
            List<CloseShapeTool>? shapes = ContourHierarchy.GetShapes(contourNodes);
            if (shapes == null || shapes.Count == 0)
            {
                return;
            }
            if (recurse)
            {
                shapes = CuttingOrderHelper.OrderShapesAccordingToNearestNeighborAlgorithm(newLeadPointInput.Configuration.InnerXAxisDirection, newLeadPointInput.Configuration.InnerYAxisDirection, shapes);
            }
            for (int i = 0; i < shapes.Count; i++)
            {
                CloseShapeTool closeShapeTool = shapes[i];
                if (closeShapeTool != null)
                {
                    LeadPoint? leadPoint = callback(newLeadPointInput, closeShapeTool);
                    if (leadPoint != null)
                    {
                        list.Add(leadPoint);
                    }
                }
            }
            for (int j = 0; j < list.Count; j++)
            {
                LeadPoint otherLeadPoint = list[j];
                CloseShapeTool? contour = otherLeadPoint.OriginalDrawObject as CloseShapeTool;
                List<ContourNode>? children = ContourHierarchy.GetChildren(contour, contourNodes);
                if (children != null && children.Count != 0)
                {
                    CreateLeadPointsByContourOrder(recurse, newLeadPointInput, children, callback, ref leadPoints);
                    leadPoints.Add(otherLeadPoint);
                    list.RemoveAt(j);
                    j--;
                }
            }
            if (list != null && list.Count > 0)
            {
                leadPoints.AddRange(list);
            }
        }

        private static LeadPoint? CreateMarkingLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool targetShape)
        {
            newLeadPointInput.BevelType = BevelCuttingType.Side;
            newLeadPointInput.TargetShape = targetShape;
            return CreateLeadPoint<MarkingShapeLeadPoint>(newLeadPointInput);
        }

        private static LeadPoint? CreateOpenShapeLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool targetShape)
        {
            newLeadPointInput.BevelType = BevelCuttingType.Side;
            newLeadPointInput.TargetShape = targetShape;
            return CreateLeadPoint<OpenShapeLeadPoint>(newLeadPointInput);
        }

        private static LeadPoint? CreateCutEdgeNotCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool targetShape)
        {
            newLeadPointInput.BevelType = BevelCuttingType.Side;
            newLeadPointInput.TargetShape = targetShape;
            try
            {
                LeadPoint? leadPoint = CutEdgeNotCutEdgeHelper.HasModes(targetShape) && !CutEdgeNotCutEdgeHelper.IsEntirelyCutEdge(targetShape)
                    ? GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput, targetShape)
                    : HasMicroJoint(targetShape) ? CreateLeadPoint<MicroJointCloseShapeLeadPoint>(newLeadPointInput) : CreateLeadPoint<InnerCloseShapeLeadPoint>(newLeadPointInput);
                leadPoint?.SetLeadObject();
                return leadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static MicroJointCloseShapeLeadPoint? CreateMicroJointLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool targetShape)
        {
            newLeadPointInput.BevelType = BevelCuttingType.Side;
            newLeadPointInput.TargetShape = targetShape;
            try
            {
                MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint = CreateLeadPoint<MicroJointCloseShapeLeadPoint>(newLeadPointInput);
                microJointCloseShapeLeadPoint?.SetLeadObject();
                return microJointCloseShapeLeadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static AutoOrderedCommonCutCloseShapeLeadPoint? CreateAutoOrderedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool targetShape)
        {
            newLeadPointInput.BevelType = BevelCuttingType.Side;
            newLeadPointInput.TargetShape = targetShape;
            return CreateLeadPoint<AutoOrderedCommonCutCloseShapeLeadPoint>(newLeadPointInput);
        }

        internal static bool TryMoveSliceCutLeadPoint(CamCanvas camCanvas, LeadPoint leadPoint, UnitPoint unitPoint, ToolPath toolPath, double dragDistance, List<CAMShapeTool> camShapes, LeadPointValidityInput leadPointValidityInput)
        {
            if (dragDistance > 3.0)
            {
                dragDistance = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint otherAutoOrderedCommonCutCloseShapeLeadPoint)
            {
                int num = toolPath.IndexOf(leadPoint);
                if (num < 0)
                {
                    return false;
                }
                bool hasIntersection = false;
                int foundIndex = -1;
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint = otherAutoOrderedCommonCutCloseShapeLeadPoint;
                AutoOrderedCommonCutLeadPoint? autoOrderedCommonCutLeadPoint = null;
                for (int i = 0; i < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; i++)
                {
                    AutoOrderedCommonCutLeadPoint otherAutoOrderedCommonCutLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[i];
                    if (otherAutoOrderedCommonCutLeadPoint == null)
                    {
                        continue;
                    }
                    CloseShapeTool? closeShapeTool = otherAutoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                    closeShapeTool ??= otherAutoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool;
                    if (closeShapeTool is null || !closeShapeTool.PointInObject(camCanvas, unitPoint) || MicroJointHelper.HasMicroJoint(closeShapeTool))
                    {
                        continue;
                    }
                    for (int j = 0; j < otherAutoOrderedCommonCutLeadPoint.DrawObjects.Count; j++)
                    {
                        IDrawObject drawObject = otherAutoOrderedCommonCutLeadPoint.DrawObjects[j];
                        if (drawObject != null && drawObject.PointInObject(camCanvas, unitPoint) && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                        {
                            autoOrderedCommonCutLeadPoint = otherAutoOrderedCommonCutLeadPoint;
                            break;
                        }
                    }
                    if (autoOrderedCommonCutLeadPoint != null)
                    {
                        foundIndex = i;
                        break;
                    }
                }
                if (autoOrderedCommonCutLeadPoint != null && foundIndex >= 0)
                {
                    if (autoOrderedCommonCutCloseShapeLeadPoint.Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint secondAutoOrderedCommonCutCloseShapeLeadPoint)
                    {
                        return false;
                    }
                    CloseShapeTool? originalSideCloseShape = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                    NewLeadPointInput newLeadPointInput = new(originalSideCloseShape, secondAutoOrderedCommonCutCloseShapeLeadPoint.CamShape, [], leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configuration)
                    {
                        OriginalSideCloseShape = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape
                    };
                    NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                    if (LeadPointFactory.CreateAutoOrderedCommonCutLeadOnCanvas(camCanvas, otherNewLeadPointInput, secondAutoOrderedCommonCutCloseShapeLeadPoint, originalSideCloseShape, unitPoint, []) is not AutoOrderedCommonCutLeadPoint secondAutoOrderedCommonCutLeadPoint)
                    {
                        return false;
                    }
                    secondAutoOrderedCommonCutLeadPoint.SetLeadObject();
                    secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.RemoveAt(foundIndex);
                    secondAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Insert(foundIndex, secondAutoOrderedCommonCutLeadPoint);
                    Tuple<bool, bool> tuple = ValidateEditedCommonCutLead(autoOrderedCommonCutLeadPoint.IsOuterLead, secondAutoOrderedCommonCutCloseShapeLeadPoint, secondAutoOrderedCommonCutLeadPoint, camShapes, ref hasIntersection);
                    if (tuple.Item1 && tuple.Item2)
                    {
                        toolPath[num] = secondAutoOrderedCommonCutCloseShapeLeadPoint;
                        return true;
                    }
                    return false;
                }
                return false;
            }
            return true;
        }

        internal static bool TryMoveMirroredSliceCutLeadPoint(CamCanvas camCanvas, LeadPoint otherLeadPoint, CAMShapeTool camShape, UnitPoint unitPoint, ToolPath toolPath, double dragDistance, List<CAMShapeTool> camShapes, LeadPointValidityInput leadPointValidityInput)
        {
            if (dragDistance > 3.0)
            {
                dragDistance = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (otherLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camShape.CommoncutGroupId && !CutEdgeNotCutEdgeHelper.HasModes(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))];
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(otherCamShapes);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camShape);
                CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                _ = LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput = new(null, shapesInCuttingOrder.First(), camShapes, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configuration);
                LeadPoint? leadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLeadAt(newLeadPointInput, unitPoint);
                leadPoint ??= CreateCommonCutLeadPointForContours(newLeadPointInput, [.. shapesInCuttingOrder.Select(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer())], unitPoint, camCanvas);
                if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint orderedLeadPoint && AreLeadPointsInsideSheet(orderedLeadPoint))
                {
                    orderedLeadPoint.IsSliceCut = autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut;
                    orderedLeadPoint.SetLeadObject();
                    List<List<LeadPoint>> list = [];
                    Dictionary<int, int> dictionary = [];
                    List<LeadPoint> leadPoints = [];
                    List<LeadPoint> otherLeadPoints = [.. from secondLeadPoint in toolPath.Skip(1)
                                             where secondLeadPoint.RequireCamShape().CommoncutGroupId == camShape.CommoncutGroupId && secondLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint
                                                select secondLeadPoint];
                    int num = -1;
                    if (otherLeadPoints != null && otherLeadPoints.Count > 0)
                    {
                        leadPoints.AddRange(otherLeadPoints);
                        num = toolPath.IndexOf(otherLeadPoints.First());
                    }
                    else
                    {
                        num = toolPath.IndexOf(otherLeadPoint);
                    }
                    leadPoints.Add(leadPoint);
                    list.Add(leadPoints);
                    dictionary.Add(num, leadPoints.Count);
                    List<KeyValuePair<int, int>> keyValuePairs = [.. dictionary];
                    bool isCommandBunchStarted;
                    if (!(isCommandBunchStarted = camCanvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted))
                    {
                        camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    }
                    for (int index = keyValuePairs.Count - 1; index > -1; index--)
                    {
                        int key = keyValuePairs[index].Key;
                        if (keyValuePairs[index].Value > 1)
                        {
                            key = key + keyValuePairs[index].Value - 1;
                        }
                        for (int removeIndex = 0; removeIndex < keyValuePairs[index].Value; removeIndex++)
                        {
                            if (CheckIndexAccessible(key, toolPath.Count))
                            {
                                toolPath.RemoveAt(key);
                            }
                            key--;
                        }
                    }
                    int insertIndex = -1;
                    for (int pairIndex = 0; pairIndex < keyValuePairs.Count; pairIndex++)
                    {
                        if (pairIndex == 0)
                        {
                            insertIndex = keyValuePairs[pairIndex].Key;
                        }
                        if (insertIndex >= toolPath.Count - 1)
                        {
                            toolPath.AddRange(list[pairIndex]);
                        }
                        else
                        {
                            int position = insertIndex;
                            for (int leadOffset = 0; leadOffset < list[pairIndex].Count; leadOffset++)
                            {
                                toolPath.Insert(position, list[pairIndex][leadOffset]);
                                position++;
                            }
                        }
                        insertIndex += list[pairIndex].Count;
                    }
                    if (!isCommandBunchStarted)
                    {
                        camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                    }
                    return true;
                }
                return false;
            }
            return true;
        }

        internal static bool TryApplyCommonCutLeadEdits(CamCanvas camCanvas, AutoOrderedCommonCutCloseShapeLeadPoint otherAutoOrderedCommonCutCloseShapeLeadPoint, List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> pairs, ToolPath toolPath, List<CAMShapeTool> camShapes, LeadPointValidityInput leadPointValidityInput)
        {
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            int num = toolPath.IndexOf(otherAutoOrderedCommonCutCloseShapeLeadPoint);
            if (num < 0)
            {
                return false;
            }
            if (otherAutoOrderedCommonCutCloseShapeLeadPoint.Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                return false;
            }
            bool hasIntersection = false;
            int pairOffset = 0;
            while (true)
            {
                if (pairOffset < pairs.Count)
                {
                    Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int> tuple = pairs[pairOffset];
                    if (tuple != null)
                    {
                        AutoOrderedCommonCutLeadPoint item = tuple.Item1;
                        CloseShapeTool? originalSideCloseShape = item.OriginalSideCloseShape;
                        NewLeadPointInput newLeadPointInput = new(originalSideCloseShape, autoOrderedCommonCutCloseShapeLeadPoint.CamShape, [], leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configurationSettings)
                        {
                            OriginalSideCloseShape = item.OriginalSideCloseShape
                        };
                        NewLeadPointInput otherNewLeadPointInput = newLeadPointInput;
                        if (LeadPointFactory.CreateAutoOrderedCommonCutLeadOnCanvas(camCanvas, otherNewLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, originalSideCloseShape, tuple.Item2, []) is not AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
                        {
                            return false;
                        }
                        autoOrderedCommonCutLeadPoint.SetLeadObject();
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.RemoveAt(tuple.Item3);
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Insert(tuple.Item3, autoOrderedCommonCutLeadPoint);
                        Tuple<bool, bool> otherTuple = ValidateEditedCommonCutLead(item.IsOuterLead, autoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutLeadPoint, camShapes, ref hasIntersection);
                        if (!otherTuple.Item1 || !otherTuple.Item2)
                        {
                            break;
                        }
                    }
                    pairOffset++;
                    continue;
                }
                toolPath[num] = autoOrderedCommonCutCloseShapeLeadPoint;
                return true;
            }
            return false;
        }

        public static bool IsSlicingCommoncut(Configuration configuration)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            return configuration.CommonCutStrategy == CommonEnums.CommonCutType.SliceCut;
        }

        public static bool IsSliceCutLeadPoint(LeadPoint leadPoint)
        {
            return leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut;
        }

        internal static LeadPoint? CreateCommonCutLeadPointForContours(NewLeadPointInput newLeadPointInput, List<CloseShapeTool> closeShapes, UnitPoint unitPoint, CamCanvas? otherCamCanvas = null)
        {
            CamCanvas? camCanvas = otherCamCanvas ?? MCamCanvas;
            if (closeShapes.Count == 0 || camCanvas is null)
            {
                return null;
            }
            newLeadPointInput.BevelType = BevelCuttingType.Side;
            newLeadPointInput.TargetShape = closeShapes[0];
            AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint = CreateLeadPoint<AutoOrderedCommonCutCloseShapeLeadPoint>(newLeadPointInput);
            if (autoOrderedCommonCutCloseShapeLeadPoint is null)
            {
                return null;
            }
            autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Clear();
            if (!AutoOrderedCommonCutCloseShapeLeadPoint.TryCreateLeadOnCanvas(camCanvas, autoOrderedCommonCutCloseShapeLeadPoint, newLeadPointInput, closeShapes, unitPoint))
            {
                autoOrderedCommonCutCloseShapeLeadPoint = null;
            }
            return autoOrderedCommonCutCloseShapeLeadPoint;
        }

        private static OuterCloseShapeLeadPoint? CreateOuterContourLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool targetShape)
        {
            newLeadPointInput.TargetShape = targetShape;
            try
            {
                return CreateLeadPoint<OuterCloseShapeLeadPoint>(newLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        public static LeadPoint? GetCutEdgeNotCutEdgeCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            ArgumentNullException.ThrowIfNull(newLeadPointInput);
            newLeadPointInput.BevelType = BevelCuttingType.Side;
            newLeadPointInput.TargetShape = closeShape;
            newLeadPointInput.OriginalSideCloseShape = closeShape;
            try
            {
                return CreateLeadPoint<CutEdgeNotCutEdgeCloseShapeLeadPoint>(newLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static LeadPoint? CreateTopBevelLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool originalSideCloseShape)
        {
            if (originalSideCloseShape.TopBevelCloseShape == null)
            {
                return null;
            }
            newLeadPointInput.BevelType = BevelCuttingType.Top;
            newLeadPointInput.TargetShape = originalSideCloseShape.TopBevelCloseShape;
            newLeadPointInput.OriginalSideCloseShape = originalSideCloseShape;
            try
            {
                LeadPoint? leadPoint = CreateLeadPoint<BevelCloseShapeLeadPoint>(newLeadPointInput);
                leadPoint?.SetLeadObject();
                return leadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static LeadPoint? CreateBottomBevelLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool originalSideCloseShape)
        {
            if (originalSideCloseShape.BottomBevelCloseShape == null)
            {
                return null;
            }
            newLeadPointInput.BevelType = BevelCuttingType.Bottom;
            newLeadPointInput.TargetShape = originalSideCloseShape.BottomBevelCloseShape;
            newLeadPointInput.OriginalSideCloseShape = originalSideCloseShape;
            try
            {
                LeadPoint? leadPoint = CreateLeadPoint<BevelCloseShapeLeadPoint>(newLeadPointInput);
                leadPoint?.SetLeadObject();
                return leadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateBevelLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool? closeShape, BevelCuttingType bevelType, bool isInnerContour)
        {
            if (closeShape == null)
            {
                return null;
            }
            LeadPoint? leadPoint = null;
            newLeadPointInput.BevelType = bevelType;
            switch (bevelType)
            {
                case BevelCuttingType.Side:
                    newLeadPointInput.TargetShape = closeShape;
                    leadPoint = isInnerContour ? CreateLeadPoint<InnerCloseShapeLeadPoint>(newLeadPointInput) : CreateLeadPoint<OuterCloseShapeLeadPoint>(newLeadPointInput);
                    break;
                case BevelCuttingType.Top:
                    if (closeShape.TopBevelCloseShape == null)
                    {
                        return null;
                    }
                    newLeadPointInput.TargetShape = closeShape.TopBevelCloseShape;
                    newLeadPointInput.OriginalSideCloseShape = closeShape;
                    leadPoint = CreateLeadPoint<BevelCloseShapeLeadPoint>(newLeadPointInput);
                    break;
                case BevelCuttingType.Bottom:
                    if (closeShape.BottomBevelCloseShape == null)
                    {
                        return null;
                    }
                    newLeadPointInput.TargetShape = closeShape.BottomBevelCloseShape;
                    newLeadPointInput.OriginalSideCloseShape = closeShape;
                    leadPoint = CreateLeadPoint<BevelCloseShapeLeadPoint>(newLeadPointInput);
                    break;
                default:
                    break;
            }
            leadPoint?.SetLeadObject();
            return leadPoint;
        }

        internal static LeadPoint? CreateLastCutLeadPoint(NewLeadPointInput newLeadPointInput, CloseShapeTool? closeShape, MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder, bool mIsSideCloseShapeEligible, bool mIsTopCloseShapeEligible, bool mIsBottomCloseShapeEligible)
        {
            if (closeShape == null)
            {
                return null;
            }
            newLeadPointInput.BevelType = BevelCuttingType.Side;
            newLeadPointInput.TargetShape = closeShape;
            newLeadPointInput.OriginalSideCloseShape = closeShape;
            LastCutCloseShapeLeadPoint.SetCloseShapeEligibility(mIsSideCloseShapeEligible, mIsTopCloseShapeEligible, mIsBottomCloseShapeEligible);
            LastCutCloseShapeLeadPoint.SetMultipleLastCutEdgeClickOrder(multipleLastCutEdgeClickOrder);
            LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint = CreateLeadPoint<LastCutCloseShapeLeadPoint>(newLeadPointInput);
            lastCutCloseShapeLeadPoint?.SetLeadObject();
            return lastCutCloseShapeLeadPoint;
        }

        internal static void MergeIntoToolPath(ToolPath toolPath, List<LeadPoint> leadPoints, Configuration configuration)
        {
            List<LeadPoint> list = [.. toolPath.FindAll(secondLeadPoint => secondLeadPoint is OuterCloseShapeLeadPoint)];
            foreach (LeadPoint otherLeadPoint in list)
            {
                LeadPoint? leadPoint = null;
                LeadPoint? leadPointByCloseShapeID = null;
                if (otherLeadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool)
                {
                    continue;
                }
                if (closeShapeTool.TopBevelCloseShape != null)
                {
                    leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool.TopBevelCloseShape.Id, BevelCuttingType.Top);
                }
                if (closeShapeTool.BottomBevelCloseShape != null)
                {
                    leadPointByCloseShapeID = toolPath.FindLeadPointByCloseShapeID(closeShapeTool.BottomBevelCloseShape.Id, BevelCuttingType.Bottom);
                }
                int existingIndex = -1;
                bool flag = false;
                List<BevelCuttingType> bevelCuttingSequence = configuration.BevelSetting.BevelCuttingSequence;
                foreach (BevelCuttingType item in bevelCuttingSequence)
                {
                    switch (item)
                    {
                        case BevelCuttingType.Side:
                            if (otherLeadPoint == null)
                            {
                                continue;
                            }
                            existingIndex = toolPath.IndexOf(otherLeadPoint);
                            flag = true;
                            break;
                        case BevelCuttingType.Top:
                            if (leadPoint == null)
                            {
                                continue;
                            }
                            existingIndex = toolPath.IndexOf(leadPoint);
                            flag = true;
                            break;
                        case BevelCuttingType.Bottom:
                            if (leadPointByCloseShapeID == null)
                            {
                                continue;
                            }
                            existingIndex = toolPath.IndexOf(leadPointByCloseShapeID);
                            flag = true;
                            break;
                        default:
                            break;
                    }
                    if (flag)
                    {
                        break;
                    }
                }
                CAMShapeTool sourceShape = (otherLeadPoint ?? throw new UnreachableException("otherLeadPoint has no value.")).RequireCamShape();
                List<LeadPoint> otherLeadPoints = [.. leadPoints.FindAll(secondLeadPoint =>
                    secondLeadPoint is InnerCloseShapeLeadPoint inner
                    && inner.CamShape == sourceShape)];
                if (otherLeadPoints.Count <= 0)
                {
                    continue;
                }
                foreach (LeadPoint thirdLeadPoint in otherLeadPoints)
                {
                    List<LeadPoint> thirdLeadPoints = [];
                    LeadPoint? fourthLeadPoint = null;
                    LeadPoint? fifthLeadPoint = null;
                    if (thirdLeadPoint.OriginalDrawObject is not CloseShapeTool closeShape)
                    {
                        continue;
                    }
                    if (closeShape.TopBevelCloseShape != null)
                    {
                        fourthLeadPoint = leadPoints.FirstOrDefault(secondLeadPoint => secondLeadPoint.OriginalDrawObject is CloseShapeTool topShape && topShape.Id == closeShape.TopBevelCloseShape.Id && secondLeadPoint.Type == BevelCuttingType.Top);
                    }
                    if (closeShape.BottomBevelCloseShape != null)
                    {
                        fifthLeadPoint = leadPoints.FirstOrDefault(secondLeadPoint => secondLeadPoint.OriginalDrawObject is CloseShapeTool bottomShape && bottomShape.Id == closeShape.BottomBevelCloseShape.Id && secondLeadPoint.Type == BevelCuttingType.Bottom);
                    }
                    foreach (BevelCuttingType bevelCuttingType in bevelCuttingSequence)
                    {
                        switch (bevelCuttingType)
                        {
                            case BevelCuttingType.Side:
                                if (thirdLeadPoint != null)
                                {
                                    thirdLeadPoints.Add(thirdLeadPoint);
                                }
                                break;
                            case BevelCuttingType.Top:
                                if (fourthLeadPoint != null)
                                {
                                    thirdLeadPoints.Add(fourthLeadPoint);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (fifthLeadPoint != null)
                                {
                                    thirdLeadPoints.Add(fifthLeadPoint);
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    thirdLeadPoints.Reverse();
                    thirdLeadPoints.ForEach(item =>
                    {
                        toolPath.Insert(existingIndex, item);
                    });
                }
            }
            UpdateOriginLeadPoint(toolPath);
            toolPath.AddRange(leadPoints);
        }

        public static void UpdateOriginLeadPoint(ToolPath toolPath)
        {
            if (ApplicationInfo.IsPipeCAM() && !toolPath.IsNullOrEmpty() && MCamCanvas is { } camCanvas)
            {
                if (toolPath[0] is OriginLeadPoint originLeadPoint && !originLeadPoint.LeadInPoint.IsEqual(camCanvas.OriginPoint))
                {
                    originLeadPoint.ChangeOrigin(camCanvas.OriginPoint);
                    toolPath.UpdateToolPathDrawing();
                }
            }
        }

        internal static bool HasVaryingBevelSideHeight(CloseShapeTool? closeShape, bool requireBevel = false)
        {
            if (closeShape == null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            if (drawingObjects != null && drawingObjects.Count != 0)
            {
                if (closeShape.IsOuterShape)
                {
                    bool flag = false;
                    bool topCannotClose = false;
                    bool bottomCannotClose = false;
                    bool isBevelAppliedOnEdges = BevelShapeHelper.IsBevelAppliedOnEdges(closeShape);
                    bool hasTopShape;
                    if (hasTopShape = BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Top))
                    {
                        bool topOnEdgesOnly = isBevelAppliedOnEdges;
                        if (!isBevelAppliedOnEdges)
                        {
                            topOnEdgesOnly = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, BevelCuttingType.Top);
                        }
                        if (!(topCannotClose = !topOnEdgesOnly))
                        {
                            topCannotClose = BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(closeShape, BevelCuttingType.Top);
                        }
                    }
                    bool hasBottomShape;
                    if (hasBottomShape = BevelShapeHelper.HasBevelCloseShape(closeShape, BevelCuttingType.Bottom))
                    {
                        bool bottomOnEdgesOnly = isBevelAppliedOnEdges;
                        if (!isBevelAppliedOnEdges)
                        {
                            bottomOnEdgesOnly = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShape, BevelCuttingType.Bottom);
                        }
                        if (!(bottomCannotClose = !bottomOnEdgesOnly))
                        {
                            bottomCannotClose = BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(closeShape, BevelCuttingType.Bottom);
                        }
                    }
                    if (closeShape.CloseShapeParam.DrawingObjects.Any(secondDrawObject => !secondDrawObject.ShapeParam.HasBevel() || secondDrawObject.ShapeParam.Bevel.SideHeight > 0.0))
                    {
                        if (hasTopShape && hasBottomShape)
                        {
                            if (topCannotClose && !bottomCannotClose)
                            {
                                flag = true;
                            }
                            else if (!topCannotClose && bottomCannotClose)
                            {
                                flag = true;
                            }
                        }
                        else if (hasTopShape && !hasBottomShape)
                        {
                            if (!topCannotClose)
                            {
                                flag = true;
                            }
                        }
                        else if (!hasTopShape && hasBottomShape && !bottomCannotClose)
                        {
                            flag = true;
                        }
                    }
                    for (int num = 0; num < drawingObjects.Count; num++)
                    {
                        IDrawObject drawObject = drawingObjects[num];
                        if (drawObject == null)
                        {
                            continue;
                        }
                        if (drawObject.ShapeParam.IsGenerated)
                        {
                            if (requireBevel && drawObject.ShapeParam.Bevel == null)
                            {
                                return true;
                            }
                            if (drawObject.ShapeParam.Bevel == null)
                            {
                                continue;
                            }
                        }
                        else if (drawObject.ShapeParam.Bevel == null)
                        {
                            return true;
                        }
                        if (flag)
                        {
                            if (drawObject.ShapeParam.Bevel.SideHeight > 0.0 || LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                            {
                                return true;
                            }
                        }
                        else if (!(drawObject.ShapeParam.Bevel.SideHeight <= 0.0))
                        {
                            return true;
                        }
                    }
                }
                if (!closeShape.IsOuterShape)
                {
                    for (int index = 0; index < drawingObjects.Count; index++)
                    {
                        IDrawObject otherDrawObject = drawingObjects[index];
                        if (otherDrawObject == null)
                        {
                            continue;
                        }
                        if (otherDrawObject.ShapeParam.IsGenerated)
                        {
                            if (requireBevel && otherDrawObject.ShapeParam.Bevel == null)
                            {
                                return true;
                            }
                            if (otherDrawObject.ShapeParam.Bevel == null)
                            {
                                continue;
                            }
                        }
                        else if (otherDrawObject.ShapeParam.Bevel == null)
                        {
                            return true;
                        }
                        if (!(otherDrawObject.ShapeParam.Bevel.SideHeight <= 0.0))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            return false;
        }

        internal static List<LeadPoint>? GenerateToolPathForPart(CamCanvas camCanvas, CAMShapeTool camShape)
        {
            MCamCanvas ??= camCanvas;
            return GenerateToolPath(camCanvas, [camShape], camCanvas.GetCurrentCamShapes());
        }

        internal static List<LeadPoint>? GenerateToolPathForParts(CamCanvas camCanvas, List<CAMShapeTool> camShapes)
        {
            MCamCanvas ??= camCanvas;
            return GenerateToolPath(camCanvas, [.. camShapes], camCanvas.GetCurrentCamShapes());
        }

        public static List<LeadPoint>? GenerateToolPathInParentToChildOrder(IEnumerable<CAMShapeTool> items, CamCanvas camCanvas)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(camCanvas);
                Configuration configurationSettings = camCanvas.ConfigurationSettings;
                ArgumentNullException.ThrowIfNull(items);
                foreach (CAMShapeTool item in items)
                {
                    item.UpdateMeasurements();
                }
                List<CAMShapeTool>? list = CuttingOrderHelper.BuildPartNesting([.. items]);
                if (list != null && list.Count != 0)
                {
                    List<LeadPoint>? leadPoints = GenerateToolPath(camCanvas, list, camCanvas.GetCurrentCamShapes());
                    if (leadPoints == null)
                    {
                        return null;
                    }
                    if (!camCanvas.RemnantShapes.IsNullOrEmpty())
                    {
                        NewLeadPointInput newLeadPointInput = new(null, null, null, LeadPointValidityInput.DisableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
                        List<LeadPoint>? textMarkLeadPoints = CreateTextMarkLeadPoints(camCanvas.RemanantMarkingTexts, newLeadPointInput);
                        if (!textMarkLeadPoints.IsNullOrEmpty())
                        {
                            leadPoints.AddRange(textMarkLeadPoints);
                        }
                        List<RemnantTool> otherRemnants = FilterRemnantsByValidity(camCanvas.RemnantShapes, isInnerLead: false);
                        if (leadPoints.Count > 0)
                        {
                            otherRemnants = NormalizeRemnants(otherRemnants);
                            List<LeadPoint> remnantLeadPoints = CreateRemnantLeadPoints(otherRemnants, newLeadPointInput);
                            if (!remnantLeadPoints.IsNullOrEmpty())
                            {
                                leadPoints.AddRange(remnantLeadPoints);
                            }
                        }
                        List<RemnantTool> remnants = FilterRemnantsByValidity(camCanvas.RemnantShapes, isInnerLead: true);
                        List<LeadPoint> otherRemnantLeadPoints = CreateRemnantLeadPoints(remnants, newLeadPointInput);
                        if (!otherRemnantLeadPoints.IsNullOrEmpty())
                        {
                            leadPoints.AddRange(otherRemnantLeadPoints);
                        }
                    }
                    return leadPoints;
                }
                return null;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                ArgumentNullException.ThrowIfNull(camCanvas);
                _ = camCanvas.ShowCommandMessage(Localization.LocalizedText.GetRequired("Cam.ToolpathGenerationFailed"),
                    ProductIdentity.Name, MessageBoxIcon.None);
                return null;
            }
        }

        private static List<LeadPoint>? CreateTextMarkLeadPoints(List<TextMarkTool>? textMarks, NewLeadPointInput newLeadPointInput)
        {
            if (textMarks.IsNullOrEmpty())
            {
                return null;
            }
            List<LeadPoint> list = [];
            foreach (TextMarkTool item in textMarks)
            {
                if (newLeadPointInput != null && item != null)
                {
                    List<LeadPoint> leadPoints = [];
                    List<ContourNode>? tree = ContourHierarchy.BuildTree([.. item.TextMarkToolParam.TextMarkCloseShapes]);
                    CreateLeadPointsByContourOrder(recurse: true, newLeadPointInput, tree, CreateMarkingLeadPoint, ref leadPoints);
                    if (!leadPoints.IsNullOrEmpty())
                    {
                        list.AddRange(leadPoints);
                    }
                }
            }
            return list;
        }

        public static List<LeadPoint>? GenerateToolPathAsPerCuttingPathStrategy(IEnumerable<CAMShapeTool> items, CamCanvas camCanvas, CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(camCanvas);
                Configuration configurationSettings = camCanvas.ConfigurationSettings;
                ArgumentNullException.ThrowIfNull(items);
                foreach (CAMShapeTool item in items)
                {
                    item.UpdateMeasurements();
                }
                List<CAMShapeTool>? list = CuttingOrderHelper.BuildPartNesting([.. items]);
                if (list != null && list.Count != 0)
                {
                    List<LeadPoint>? leadPoints;
                    if (configurationSettings.CuttingStrategy != configurationSettings.InnerCuttingStrategy)
                    {
                        List<LeadPoint>? outer = GenerateToolPathAsPerCuttingPathStrategy(camCanvas, list, camCanvas.GetCurrentCamShapes(), cuttingPathStragtegyMode, reverseOrder: true);
                        List<LeadPoint>? inner = GenerateToolPathAsPerCuttingPathStrategy(camCanvas, list, camCanvas.GetCurrentCamShapes(), cuttingPathStragtegyMode, reverseOrder: false);
                        leadPoints = ChooseStrategyToolpath(outer, inner);
                    }
                    else
                    {
                        leadPoints = GenerateToolPathAsPerCuttingPathStrategy(camCanvas, list, camCanvas.GetCurrentCamShapes(), cuttingPathStragtegyMode, reverseOrder: true);
                    }
                    if (leadPoints == null)
                    {
                        return null;
                    }
                    if (camCanvas.RemnantShapes != null)
                    {
                        NewLeadPointInput newLeadPointInput = new(null, null, null, LeadPointValidityInput.DisableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
                        List<RemnantTool> remnants = FilterRemnantsByValidity(camCanvas.RemnantShapes, isInnerLead: false);
                        if (leadPoints.Count > 0)
                        {
                            remnants = NormalizeRemnants(remnants);
                            List<LeadPoint> remnantLeadPoints = CreateRemnantLeadPoints(remnants, newLeadPointInput);
                            if (!remnantLeadPoints.IsNullOrEmpty())
                            {
                                leadPoints.AddRange(remnantLeadPoints);
                            }
                        }
                        List<RemnantTool> otherRemnants = FilterRemnantsByValidity(camCanvas.RemnantShapes, isInnerLead: true);
                        List<LeadPoint> otherRemnantLeadPoints = CreateRemnantLeadPoints(otherRemnants, newLeadPointInput);
                        if (!otherRemnantLeadPoints.IsNullOrEmpty())
                        {
                            leadPoints.AddRange(otherRemnantLeadPoints);
                        }
                    }
                    return leadPoints;
                }
                return null;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                ArgumentNullException.ThrowIfNull(camCanvas);
                _ = camCanvas.ShowCommandMessage(Localization.LocalizedText.GetRequired("Cam.ToolpathGenerationFailed"),
                    ProductIdentity.Name, MessageBoxIcon.None);
                return null;
            }
        }

        private static List<LeadPoint>? ChooseStrategyToolpath(List<LeadPoint>? outer, List<LeadPoint>? inner)
        {
            return outer == null
                ? inner
                : inner == null ? outer : GetStrategyTravelDistance(outer) > GetStrategyTravelDistance(inner) ? inner : outer;
        }

        private static double GetStrategyTravelDistance(List<LeadPoint> toolpath)
        {
            double distance = 0.0;
            UnitPoint previousExit = new(0.0, 0.0);
            foreach (LeadPoint lead in toolpath)
            {
                ShapeHelper.GetLeadInOutPointPair(lead, out UnitPoint entry, out UnitPoint exit);
                if (!entry.IsNullOrEmpty() && !exit.IsNullOrEmpty())
                {
                    distance += PointHelper.Distance(previousExit, entry);
                    previousExit = exit;
                }
            }
            return distance;
        }

        private static List<LeadPoint>? GenerateToolPathAsPerCuttingPathStrategy(CamCanvas camCanvas, List<CAMShapeTool> secondCamShapes, List<CAMShapeTool> camShapes, CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode, bool reverseOrder)
        {
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            List<LeadPoint> list = [];
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
            NewLeadPointInput newLeadPointInput = new(null, null, null, LeadPointValidityInput.EnableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
            try
            {
                if (secondCamShapes != null && secondCamShapes.Count != 0)
                {
                    List<CAMShapeTool> otherCamShapes = [.. secondCamShapes.Where(cAMShapeTool => cAMShapeTool.CAMShapeParam.MarkingShapes.Count != 0)];
                    if (!otherCamShapes.IsNullOrEmpty())
                    {
                        otherCamShapes = (!reverseOrder) ? CuttingOrderHelper.OrderInnerCamShapesByStrategy(configurationSettings.InnerCuttingStrategy, configurationSettings.InnerXAxisDirection, configurationSettings.InnerYAxisDirection, [.. otherCamShapes]) : CuttingOrderHelper.OrderInnerCamShapesByStrategy(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, [.. otherCamShapes]);
                        if (cuttingPathStragtegyMode == CommonEnums.CuttingPathStragtegyMode.AllSheetsmarkThenCut)
                        {
                            _ = GetLeadStrategyInput(newLeadPointInput, reverseOrder);
                            List<LeadPoint>? leadPointsForParts = CreateLeadPointsForParts(otherCamShapes, newLeadPointInput, secondCamShapes, camCanvas, camShapes);
                            List<CAMShapeTool> thirdCamShapes = MoveInnerMarkingsToMarkingList(otherCamShapes);
                            StartMarkingsAtLeadPoints(thirdCamShapes, leadPointsForParts ?? []);
                            List<LeadPoint>? innerLeadPointsForParts = CreateInnerLeadPointsForParts(newLeadPointInput, thirdCamShapes, reverseOrder);
                            if (innerLeadPointsForParts != null && innerLeadPointsForParts.Count > 0)
                            {
                                CopyCircleLeadPositions(leadPointsForParts ?? [], ref innerLeadPointsForParts);
                                list.AddRange(innerLeadPointsForParts);
                            }
                            otherCamShapes.Reverse();
                        }
                        else
                        {
                            _ = GetLeadStrategyInput(newLeadPointInput, reverseOrder);
                            List<LeadPoint>? markingLeadPointsForParts = CreateMarkingLeadPointsForParts(newLeadPointInput, otherCamShapes);
                            if (markingLeadPointsForParts != null && markingLeadPointsForParts.Count > 0)
                            {
                                list.AddRange(markingLeadPointsForParts);
                            }
                            otherCamShapes.Reverse();
                        }
                    }
                    List<CAMShapeTool> fourthCamShapes = [.. secondCamShapes.Except(otherCamShapes)];
                    fourthCamShapes = CuttingOrderHelper.OrderCamShapesByStrategy(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, fourthCamShapes);
                    List<CAMShapeTool> combinedShapes = [.. otherCamShapes];
                    if (!fourthCamShapes.IsNullOrEmpty())
                    {
                        combinedShapes.AddRange(fourthCamShapes);
                    }
                    if (ReorderCommonCutGroups(combinedShapes) is not { } orderedShapes)
                    {
                        return null;
                    }
                    combinedShapes = orderedShapes;
                    List<int> groupIds = [.. combinedShapes.Select(cAMShapeTool => cAMShapeTool.CommoncutGroupId).Distinct()];
                    if (groupIds.Count > 0)
                    {
                        foreach (int groupId in groupIds)
                        {
                            if (groupId != CommonConstants.DefaultCommonCutGroupId)
                            {
                                List<CAMShapeTool> fifthCamShapes = [.. camShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == groupId)];
                                CommonCutBySelectionCommand.PrepeareShapeForToolPathGeneration(fifthCamShapes);
                            }
                        }
                    }
                    if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.CAM))
                    {
                        if (combinedShapes.Any(BevelShapeHelper.HasAnyBevelCloseShape))
                        {
                            newLeadPointInput.BevelCutProcess = SelectBevelCutProcess();
                        }
                    }
                    else if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
                    {
                        newLeadPointInput.BevelCutProcess = BevelCutProcessType.OnePiercing;
                    }
                    bool flag = !newLeadPointInput.BevelCutProcess.IsOnePiercing();
                    for (int num = 0; num < combinedShapes.Count; num++)
                    {
                        if (!newLeadPointInput.Validity.IsAllowedToContinue)
                        {
                            break;
                        }
                        SetLeadOnPartIntersectionValidationParameters();
                        CAMShapeTool targetCamShape = combinedShapes[num];
                        newLeadPointInput.TargetCamShape = targetCamShape;
                        if (flag)
                        {
                            DisableSideCuttingForPart(targetCamShape);
                        }
                        else
                        {
                            EnableSideCuttingForPart(targetCamShape);
                        }
                        newLeadPointInput.NestedShapes = combinedShapes.Count == camShapes.Count
                            ? [.. combinedShapes.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != targetCamShape.UniqueID)]
                            : [.. camShapes.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != targetCamShape.UniqueID)];
                        List<LeadPoint>? openShapeLeadPoints = CreateOpenShapeLeadPoints(newLeadPointInput, OpenShapeHelper.GetOpenShapesForPointTool(targetCamShape.CAMShapeParam.OpenShapes));
                        if (openShapeLeadPoints != null && openShapeLeadPoints.Count > 0)
                        {
                            list.AddRange(openShapeLeadPoints);
                        }
                        List<LeadPoint>? innerContourLeadPoints = CreateInnerContourLeadPoints(newLeadPointInput, targetCamShape, camCanvas, camShapes);
                        if (innerContourLeadPoints != null && innerContourLeadPoints.Count > 0)
                        {
                            list.AddRange(innerContourLeadPoints);
                        }
                        List<LeadPoint>? leadPoints = CreateOpenShapeLeadPoints(newLeadPointInput, OpenShapeHelper.GetOpenShapesWithoutPointTool(targetCamShape.CAMShapeParam.OpenShapes));
                        if (leadPoints != null && leadPoints.Count > 0)
                        {
                            list.AddRange(leadPoints);
                        }
                        CloseShapeTool closedShapeOuterLayer = targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                        if (newLeadPointInput.CanGenerateLeadOppositeToCuttingStrategy)
                        {
                            unitPoint = CuttingOrderHelper.GetTopLeftCorner(closedShapeOuterLayer);
                        }
                        newLeadPointInput.LeadLocationStrategy = CuttingOrderHelper.GetLeadLocationStrategy(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, unitPoint, secondUnitPoint, newLeadPointInput.CanGenerateLeadOppositeToCuttingStrategy);
                        newLeadPointInput.TargetShape = closedShapeOuterLayer;
                        if (targetCamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            if (CutEdgeNotCutEdgeHelper.HasModes(closedShapeOuterLayer))
                            {
                                LeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint = GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput, closedShapeOuterLayer);
                                if (cutEdgeNotCutEdgeCloseShapeLeadPoint == null)
                                {
                                    continue;
                                }
                                list.Add(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                            }
                            else if (IsSlicingCommoncut(configurationSettings))
                            {
                                List<CAMShapeTool> camShapeTools = [.. camShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == targetCamShape.CommoncutGroupId)];
                                List<CloseShapeTool> closeShapes = [.. camShapeTools.Select(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer())];
                                LeadPoint? leadPoint = CreateCommonCutLeadPointForContours(newLeadPointInput, closeShapes, UnitPoint.Empty);
                                if (leadPoint != null)
                                {
                                    if (leadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                                    {
                                        continue;
                                    }
                                    Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(camShapeTools, camCanvas);
                                    foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
                                    {
                                        if (item.Key != null)
                                        {
                                            autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails.Add(item.Key.RequirePart().Id, item.Value);
                                        }
                                    }
                                    camShapeTools.ForEach(cAMShapeTool =>
                                    {
                                        autoOrderedCommonCutCloseShapeLeadPoint.ParticipatedCamShapesUniqueIds.Add(cAMShapeTool.UniqueID);
                                    });
                                    _ = camShapeTools.Remove(targetCamShape);
                                    foreach (CAMShapeTool camShape in camShapeTools.ToList())
                                    {
                                        newLeadPointInput.TargetCamShape = camShape;
                                        List<LeadPoint>? otherInnerContourLeadPoints = CreateInnerContourLeadPoints(newLeadPointInput, camShape, camCanvas, camShapes);
                                        if (otherInnerContourLeadPoints != null && otherInnerContourLeadPoints.Count > 0)
                                        {
                                            list.AddRange(otherInnerContourLeadPoints);
                                        }
                                        leadPoints = CreateOpenShapeLeadPointsForPart(newLeadPointInput, camShape);
                                        if (leadPoints != null && leadPoints.Count > 0)
                                        {
                                            list.AddRange(leadPoints);
                                        }
                                        _ = combinedShapes.Remove(camShape);
                                    }
                                    list.Add(leadPoint);
                                }
                            }
                            else
                            {
                                if (HasCommonCutLeadPointFor(targetCamShape, list, [.. camCanvas.ToolPath]))
                                {
                                    continue;
                                }
                                LeadPoint? autoOrderedCommonCutLeadPoint = CreateAutoOrderedCommonCutLeadPoint(newLeadPointInput, closedShapeOuterLayer);
                                if (autoOrderedCommonCutLeadPoint == null)
                                {
                                    continue;
                                }
                                list.Add(autoOrderedCommonCutLeadPoint);
                            }
                        }
                        else
                        {
                            List<LeadPoint> bevelLeadPointsForContour = CreateBevelLeadPointsForContour(newLeadPointInput, closedShapeOuterLayer);
                            if (bevelLeadPointsForContour.Count > 0)
                            {
                                list.AddRange(bevelLeadPointsForContour);
                            }
                        }
                        if (newLeadPointInput.CanGenerateLeadOppositeToCuttingStrategy)
                        {
                            secondUnitPoint = unitPoint;
                        }
                        if (flag)
                        {
                            EnableSideCuttingForPart(targetCamShape);
                        }
                    }
                    return list;
                }
                return null;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                _ = Common.ShowMessage(Localization.LocalizedText.GetRequired("Cam.ToolpathGenerationFailed"));
                ExceptionHelper.LogError(exception);
                return null;
            }
        }

        private static void CopyCircleLeadPositions(List<LeadPoint> firstLeadPoints, ref List<LeadPoint> secondLeadPoints)
        {
            if (secondLeadPoints == null || secondLeadPoints.Count <= 0)
            {
                return;
            }
            foreach (LeadPoint otherLeadPoint in secondLeadPoints)
            {
                if (otherLeadPoint.OriginalDrawObject is CloseShapeTool closeShapeTool && closeShapeTool.IsCircle)
                {
                    LeadPoint? leadPoint = firstLeadPoints.FirstOrDefault(secondLeadPoint => secondLeadPoint.RequireOriginalDrawObject().Id == otherLeadPoint.RequireOriginalDrawObject().Id);
                    if (leadPoint != null)
                    {
                        otherLeadPoint.LiloPointOnShape = leadPoint.LiloPointOnShape;
                        otherLeadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        otherLeadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    }
                }
            }
        }

        private static void StartMarkingsAtLeadPoints(List<CAMShapeTool> camShapes, List<LeadPoint> leadPoints)
        {
            foreach (CAMShapeTool item in camShapes)
            {
                CloseShapeTool contour = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                _ = contour.CloseShapeParam.DrawingObjects.Count;
                CloseShapeTool closeShape = contour.CloneWithSameId();
                StartContoursAtLeadPoint(leadPoints, ref contour, ref closeShape);
                foreach (CloseShapeTool markingShape in item.CAMShapeParam.MarkingShapes)
                {
                    contour = markingShape;
                    closeShape = contour.CloneWithSameId();
                    StartContoursAtLeadPoint(leadPoints, ref contour, ref closeShape);
                }
            }
        }

        private static void StartContoursAtLeadPoint(List<LeadPoint> leadPoints, ref CloseShapeTool firstCloseShape, ref CloseShapeTool secondCloseShape)
        {
            int count = firstCloseShape.CloseShapeParam.DrawingObjects.Count;
            CloseShapeTool closeShape = firstCloseShape;
            try
            {
                LeadPoint? leadPoint = leadPoints.FirstOrDefault(otherLeadPoint => otherLeadPoint.RequireOriginalDrawObject().Id == closeShape.Id);
                if (leadPoint == null)
                {
                    return;
                }
                IDrawObject? otherDrawObject = leadPoint.DrawObjects.FirstOrDefault();
                if (closeShape.IsCircle)
                {
                    return;
                }
                if (leadPoint.DrawObjects.Count != count)
                {
                    closeShape.CloseShapeParam.DrawingObjects.Clear();
                    List<IDrawObject> list = leadPoint.DrawObjects.CloneWithSameId();
                    list.ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                    });
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(list);
                }
                else
                {
                    if (otherDrawObject is null)
                    {
                        return;
                    }
                    RotateContourToStartAt(otherDrawObject, closeShape, ref secondCloseShape);
                    if (!secondCloseShape.CloseShapeParam.DrawingObjects.IsNullOrEmpty())
                    {
                        closeShape.CloseShapeParam.DrawingObjects.Clear();
                        closeShape.CloseShapeParam.DrawingObjects.AddRange(secondCloseShape.CloseShapeParam.DrawingObjects);
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private static void RotateContourToStartAt(IDrawObject otherDrawObject, CloseShapeTool firstCloseShape, ref CloseShapeTool secondCloseShape)
        {
            int count = firstCloseShape.CloseShapeParam.DrawingObjects.Count;
            IDrawObject? item = firstCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject => drawObject.Id == otherDrawObject.Id);
            if (item is null)
            {
                return;
            }
            int num = firstCloseShape.CloseShapeParam.DrawingObjects.IndexOf(item);
            int wrappedIndex = (num - 1) % count;
            if (wrappedIndex < 0)
            {
                wrappedIndex += count;
            }
            if (num != 0)
            {
                List<IDrawObject> collection = [.. secondCloseShape.CloseShapeParam.DrawingObjects.Take(wrappedIndex + 1).Select(secondDrawObject =>
                {
                    IDrawObject drawObject = secondDrawObject.Clone();
                    drawObject.Id = secondDrawObject.Id;
                    return drawObject;
                })];
                secondCloseShape.CloseShapeParam.DrawingObjects.RemoveRange(0, wrappedIndex + 1);
                secondCloseShape.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
        }

        private static List<LeadPoint>? CreateLeadPointsForParts(List<CAMShapeTool> firstCamShapes, NewLeadPointInput newLeadPointInput, List<CAMShapeTool> secondCamShapes, CamCanvas camCanvas, List<CAMShapeTool> thirdCamShapes)
        {
            if (firstCamShapes.IsNullOrEmpty())
            {
                return null;
            }
            List<LeadPoint> list = [];
            using List<CAMShapeTool>.Enumerator enumerator = firstCamShapes.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool>? func = null;
                CAMShapeTool targetCamShape = enumerator.Current;
                func = cAMShapeTool => cAMShapeTool.UniqueID != targetCamShape.UniqueID;
                newLeadPointInput.NestedShapes = [.. secondCamShapes.Where(func)];
                newLeadPointInput.TargetCamShape = targetCamShape;
                CloseShapeTool closedShapeOuterLayer = targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                if ((!CutEdgeNotCutEdgeHelper.HasModes(closedShapeOuterLayer) || CutEdgeNotCutEdgeHelper.IsEntirelyCutEdge(closedShapeOuterLayer)) && !HasMicroJoint(closedShapeOuterLayer))
                {
                    LeadPoint? leadPoint = CreateOuterContourLeadPoint(newLeadPointInput, closedShapeOuterLayer);
                    if (leadPoint != null)
                    {
                        list.Add(leadPoint);
                    }
                }
                List<LeadPoint>? innerContourLeadPoints = CreateInnerContourLeadPoints(newLeadPointInput, targetCamShape, camCanvas, thirdCamShapes);
                if (!innerContourLeadPoints.IsNullOrEmpty())
                {
                    list.AddRange(innerContourLeadPoints);
                }
            }
            return list;
        }

        private static LeadStrategyInput GetLeadStrategyInput(NewLeadPointInput newLeadPointInput, bool isInner)
        {
            CommonEnums.CuttingStrategy cuttingStrategy;
            CommonEnums.AxisDirection otherAxisDirection;
            CommonEnums.AxisDirection axisDirection;
            if (isInner)
            {
                cuttingStrategy = newLeadPointInput.Configuration.CuttingStrategy;
                otherAxisDirection = newLeadPointInput.Configuration.XAxisDirection;
                axisDirection = newLeadPointInput.Configuration.YAxisDirection;
            }
            else
            {
                cuttingStrategy = newLeadPointInput.Configuration.InnerCuttingStrategy;
                otherAxisDirection = newLeadPointInput.Configuration.InnerXAxisDirection;
                axisDirection = newLeadPointInput.Configuration.InnerYAxisDirection;
            }
            return BuildLeadStrategyInput(cuttingStrategy, otherAxisDirection, axisDirection);
        }

        private static LeadStrategyInput BuildLeadStrategyInput(CommonEnums.CuttingStrategy cuttingStrategy, CommonEnums.AxisDirection firstAxisDirection, CommonEnums.AxisDirection secondAxisDirection)
        {
            CommonEnums.AxisDirection axisDirection = (firstAxisDirection == CommonEnums.AxisDirection.Positive) ? CommonEnums.AxisDirection.Negetive : CommonEnums.AxisDirection.Positive;
            CommonEnums.AxisDirection otherAxisDirection = (secondAxisDirection == CommonEnums.AxisDirection.Positive) ? CommonEnums.AxisDirection.Negetive : CommonEnums.AxisDirection.Positive;
            return new LeadStrategyInput(cuttingStrategy, axisDirection, otherAxisDirection);
        }

        private static List<CAMShapeTool> MoveInnerMarkingsToMarkingList(List<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                if (MoveInnerMarkingsOfPart(camShapes[i]) is { } item)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private static CAMShapeTool? MoveInnerMarkingsOfPart(CAMShapeTool camShape)
        {
            CAMShapeTool? cAMShapeTool = camShape.CloneWithSameId();
            List<CloseShapeTool> markingShapes = camShape.CAMShapeParam.MarkingShapes;
            if (cAMShapeTool == null)
            {
                return cAMShapeTool;
            }
            cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
            cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange(markingShapes);
            SetContourAsMarking(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
            List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
            foreach (CloseShapeTool item in closedShapeInnerObjects.ToList())
            {
                SetContourAsMarking(item);
                cAMShapeTool.CAMShapeParam.MarkingShapes.Add(item);
                _ = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Remove(item);
            }
            return cAMShapeTool;
        }

        private static void SetContourAsMarking(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return;
            }
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            if (drawingObjects == null)
            {
                return;
            }
            foreach (IDrawObject item in drawingObjects)
            {
                if (item.OperationMode.Mode != CommonEnums.EOperationMode.Marking)
                {
                    item.SetOperationMode(CommonEnums.EOperationMode.Marking);
                }
            }
            closeShape.SetOperationMode(CommonEnums.EOperationMode.Marking);
        }

        private static List<LeadPoint>? CreateMarkingLeadPointsForParts(NewLeadPointInput newLeadPointInput, List<CAMShapeTool> camShapes)
        {
            if (camShapes.IsNullOrEmpty())
            {
                return null;
            }
            List<LeadPoint> list = [];
            foreach (CAMShapeTool item in camShapes)
            {
                CAMShapeTool camShape = newLeadPointInput.TargetCamShape = item;
                List<LeadPoint>? leadPoints = CreateMarkingLeadPointsForMarkingShapes(newLeadPointInput, camShape);
                if (!leadPoints.IsNullOrEmpty())
                {
                    list.AddRange(leadPoints);
                }
            }
            return list;
        }

        private static List<LeadPoint>? CreateInnerLeadPointsForParts(NewLeadPointInput newLeadPointInput, List<CAMShapeTool> camShapes, bool reverseOrder)
        {
            if (camShapes.IsNullOrEmpty())
            {
                return null;
            }
            Configuration configuration = newLeadPointInput.Configuration;
            camShapes = (!reverseOrder) ? CuttingOrderHelper.OrderInnerCamShapesByStrategy(configuration.InnerCuttingStrategy, configuration.InnerXAxisDirection, configuration.InnerYAxisDirection, [.. camShapes]) : CuttingOrderHelper.OrderInnerCamShapesByStrategy(configuration.CuttingStrategy, configuration.XAxisDirection, configuration.YAxisDirection, [.. camShapes]);
            List<LeadPoint> list = [];
            foreach (CAMShapeTool item in camShapes)
            {
                List<LeadPoint>? markingLeadPointsForPart = CreateMarkingLeadPointsForPart(newLeadPointInput, item);
                if (!markingLeadPointsForPart.IsNullOrEmpty())
                {
                    list.AddRange(markingLeadPointsForPart);
                }
            }
            return list;
        }

        private static List<RemnantTool> NormalizeRemnants(List<RemnantTool> remnants)
        {
            if (!remnants.IsNullOrEmpty() && remnants.Count > 1)
            {
                Dictionary<CloseShapeTool, string> dictionary = [];
                List<RemnantTool> list = [];
                foreach (RemnantTool item in remnants)
                {
                    CloseShapeTool? closeShapeTool = CreateContourFromRemnant(item);
                    if (closeShapeTool != null)
                    {
                        dictionary.Add(closeShapeTool, item.Id);
                    }
                }
                if (dictionary.Count is > 0 and < 2 and > 0)
                {
                    return remnants;
                }
                List<CloseShapeTool> closeShapes = [.. dictionary.Select(entry => entry.Key)];
                Configuration configuration = Configuration.GetConfiguration();
                List<CloseShapeTool> otherCloseShapes = CuttingOrderHelper.OrderCloseShapesByStrategy(CommonEnums.CuttingStrategy.Strategy5, configuration.InnerXAxisDirection, configuration.InnerYAxisDirection, closeShapes);
                {
                    foreach (CloseShapeTool closeShape in otherCloseShapes)
                    {
                        string remnantId = dictionary[closeShape];
                        if (remnants.FirstOrDefault(remnant => remnant.Id == remnantId) is { } remnantTool)
                        {
                            list.Add(remnantTool);
                        }
                    }
                    return list;
                }
            }
            return remnants;
        }

        private static CloseShapeTool? CreateContourFromRemnant(RemnantTool remnant)
        {
            int num = remnant.RemnantParam.Points.Length;
            RemnantParameter remnantParam = remnant.RemnantParam;
            if (remnantParam.Points.Length < 2)
            {
                return null;
            }
            if (ShapeHelper.GetDirection(remnantParam.Points) == CommonEnums.EArc3PDirection.kCW)
            {
                remnantParam.Points = [.. remnant.RemnantParam.Points.Reverse()];
            }
            List<IDrawObject> list = [];
            for (int i = 0; i < num && i != num - 1; i++)
            {
                UnitPoint p = remnant.RemnantParam.Points[i];
                UnitPoint p2 = remnant.RemnantParam.Points[i + 1];
                LineTool item = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p, p2));
                list.Add(item);
            }
            return list.IsNullOrEmpty() ? null : CloseShapeTool.CreateCloseShapeFromShapes(list);
        }

        private static List<RemnantTool> FilterRemnantsByValidity(List<RemnantTool> remnants, bool isInnerLead)
        {
            return !isInnerLead
                ? [.. remnants.Where((RemnantTool remnantTool) => !remnantTool.IsValidRemnant)]
                : [.. remnants.Where((RemnantTool otherRemnantTool) => otherRemnantTool.IsValidRemnant)];
        }

        private static List<LeadPoint> CreateRemnantLeadPoints(List<RemnantTool> remnants, NewLeadPointInput newLeadPointInput)
        {
            List<LeadPoint> list = [];
            for (int i = 0; i < remnants.Count; i++)
            {
                RemnantTool remnantTool = remnants[i];
                if (remnantTool != null)
                {
                    newLeadPointInput.TargetShape = remnantTool;
                    RemnantLeadPoint? remnantLeadPoint = CreateLeadPoint<RemnantLeadPoint>(newLeadPointInput);
                    if (remnantLeadPoint != null)
                    {
                        list.Add(remnantLeadPoint);
                    }
                }
            }
            return list;
        }

        private static void SetBevelCAxisAngles(List<LeadPoint> leadPoints, double pipeCAxis)
        {
            if (leadPoints.IsNullOrEmpty())
            {
                return;
            }
            try
            {
                foreach (LeadPoint item in leadPoints)
                {
                    if (item is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                    {
                        foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                        {
                            if (!bevelLeadPoint.DrawObjects.IsNullOrEmpty())
                            {
                                SetTopBevelCAxisAngles(bevelLeadPoint.DrawObjects, pipeCAxis);
                                SetCAxisAngle(bevelLeadPoint.RequireLeadInObject(), pipeCAxis);
                                SetCAxisAngle(bevelLeadPoint.RequireLeadOutObject(), pipeCAxis);
                            }
                        }
                        IDrawObject? leadInObject = bevelCloseShapeLeadPoint.LeadInObject;
                        IDrawObject? leadOutObject = bevelCloseShapeLeadPoint.LeadOutObject;
                        if (leadInObject is not null && bevelCloseShapeLeadPoint.RequireLeadInObject().ShapeParam.Bevel == null)
                        {
                            SetTempBevel(leadInObject);
                        }
                        SetCAxisAngle(bevelCloseShapeLeadPoint.RequireLeadInObject(), pipeCAxis);
                        if (leadOutObject is not null && bevelCloseShapeLeadPoint.RequireLeadOutObject().ShapeParam.Bevel == null)
                        {
                            SetTempBevel(leadOutObject);
                        }
                        SetCAxisAngle(bevelCloseShapeLeadPoint.RequireLeadOutObject(), pipeCAxis);
                    }
                    else if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                        {
                            if (!cutEdgeNotCutEdgeLeadPoint.DrawObjects.IsNullOrEmpty())
                            {
                                SetTopBevelCAxisAngles(cutEdgeNotCutEdgeLeadPoint.DrawObjects, pipeCAxis);
                                SetCAxisAngle(cutEdgeNotCutEdgeLeadPoint.RequireLeadInObject(), pipeCAxis);
                                SetCAxisAngle(cutEdgeNotCutEdgeLeadPoint.RequireLeadOutObject(), pipeCAxis);
                            }
                        }
                        SetCAxisAngle(cutEdgeNotCutEdgeCloseShapeLeadPoint.RequireLeadInObject(), pipeCAxis);
                        SetCAxisAngle(cutEdgeNotCutEdgeCloseShapeLeadPoint.RequireLeadOutObject(), pipeCAxis);
                    }
                    else if (item is InnerCloseShapeLeadPoint)
                    {
                        SetTopBevelCAxisAngles(item.DrawObjects, pipeCAxis);
                        SetCAxisAngle(item.RequireLeadInObject(), pipeCAxis);
                        SetCAxisAngle(item.RequireLeadInObject(), pipeCAxis);
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        public static void SetTempBevel(IDrawObject drawObject)
        {
            CamCanvas camCanvas = MCamCanvas
                ?? throw new InvalidOperationException("A CAM canvas must be active to set a temporary bevel.");
            string thicknessText = MaterialThicknessRecord.FetchThicknessByMaterialThicknessID(camCanvas.ConfigurationSettings.MaterialThicknessId);
            double topHeight = thicknessText.ConvertToDoubleSafe();
            BevelVGroove bevelVGroove = new()
            {
                TopAngle = 0.0,
                TopHeight = topHeight,
                SideHeight = 0.0,
                BottomAngle = 0.0,
                BottomHeight = 0.0,
                OffsetBottomBevel = false,
                OffsetTopBevel = true,
                AppliedOn = 0,
                IsTemp = true
            };
            BevelVGroove bevel = bevelVGroove;
            ArgumentNullException.ThrowIfNull(drawObject);
            drawObject.ShapeParam.Bevel = bevel;
        }

        private static void SetTopBevelCAxisAngles(List<IDrawObject> drawObjects, double pipeCAxis)
        {
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject.ShapeParam.HasBevel() && drawObject.ShapeParam.HasBevel(BevelCuttingType.Top))
                {
                    SetCAxisAngle(drawObject, pipeCAxis);
                }
                else if (drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.IsTemp)
                {
                    SetCAxisAngle(drawObject, pipeCAxis);
                    drawObject.ShapeParam.DAngle = 0.0;
                }
                else
                {
                    drawObject.ShapeParam.DAngle = 0.0;
                }
            }
        }

        private static void SetCAxisAngle(IDrawObject drawObject, double pipeCAxis)
        {
            if (drawObject.ShapeParam.Bevel != null)
            {
                drawObject.ShapeParam.Bevel.CAxisStartAngle = pipeCAxis;
                drawObject.ShapeParam.Bevel.CAxisEndAngle = pipeCAxis;
                _ = drawObject.ShapeParam.Bevel.IsTemp;
            }
        }

        public static UnitPoint GetRightBottomPartFindVectorPoint(List<CAMShapeTool> camShapes, UnitPoint unitPoint)
        {
            if (camShapes.IsNullOrEmpty())
            {
                return unitPoint;
            }
            CommonEnums.LeadLocationStrategy bottomRight = CommonEnums.LeadLocationStrategy.BottomRight;
            List<CAMShapeTool> list = CuttingOrderHelper.OrderCamShapesByStrategy(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Negetive, CommonEnums.AxisDirection.Positive, camShapes);
            if (!list.IsNullOrEmpty())
            {
                if (list.FirstOrDefault() is not { } cAMShapeTool)
                {
                    return unitPoint;
                }
                CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloneWithSameId();
                List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
                ShapeHelper.ConnectShapes(ref drawObjects);
                List<IDrawObject> source = CuttingOrderHelper.ArrangeObjectsByLeadLocation(bottomRight, drawObjects);
                return CuttingOrderHelper.GetPreferredLeadPoint(bottomRight, source.FirstOrDefault(), CommonEnums.TryLeadAt.PointAt315Angle);
            }
            return unitPoint;
        }

        private static List<LeadPoint>? GenerateToolPath(CamCanvas camCanvas, List<CAMShapeTool> firstCamShapes, List<CAMShapeTool> secondCamShapes)
        {
            try
            {
                if (firstCamShapes != null && firstCamShapes.Count != 0)
                {
                    Configuration configurationSettings = camCanvas.ConfigurationSettings;
                    firstCamShapes = CuttingOrderHelper.OrderCamShapesByStrategy(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, [.. firstCamShapes]);
                    if (firstCamShapes == null)
                    {
                        return null;
                    }
                    List<CAMShapeTool>? orderedShapes = ReorderCommonCutGroups(firstCamShapes);
                    if (orderedShapes is null)
                    {
                        return null;
                    }
                    firstCamShapes = orderedShapes;
                    List<int> list = [.. firstCamShapes.Select(cAMShapeTool => cAMShapeTool.CommoncutGroupId).Distinct()];
                    if (list.Count > 0)
                    {
                        foreach (int groupId in list)
                        {
                            if (groupId != CommonConstants.DefaultCommonCutGroupId)
                            {
                                List<CAMShapeTool> camShapes = [.. secondCamShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == groupId)];
                                CommonCutBySelectionCommand.PrepeareShapeForToolPathGeneration(camShapes);
                            }
                        }
                    }
                    List<LeadPoint> leadPoints = [];
                    UnitPoint secondUnitPoint = UnitPoint.Empty;
                    UnitPoint unitPoint = UnitPoint.Empty;
                    List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
                    NewLeadPointInput newLeadPointInput = new(null, null, null, LeadPointValidityInput.EnableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
                    if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.CAM))
                    {
                        if (firstCamShapes.Any(BevelShapeHelper.HasAnyBevelCloseShape))
                        {
                            newLeadPointInput.BevelCutProcess = SelectBevelCutProcess();
                        }
                    }
                    else if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
                    {
                        newLeadPointInput.BevelCutProcess = BevelCutProcessType.OnePiercing;
                    }
                    bool flag = !newLeadPointInput.BevelCutProcess.IsOnePiercing();
                    for (int num = 0; num < firstCamShapes.Count; num++)
                    {
                        if (!newLeadPointInput.Validity.IsAllowedToContinue)
                        {
                            break;
                        }
                        SetLeadOnPartIntersectionValidationParameters();
                        CAMShapeTool targetCamShape = firstCamShapes[num];
                        newLeadPointInput.TargetCamShape = targetCamShape;
                        if (flag)
                        {
                            DisableSideCuttingForPart(targetCamShape);
                        }
                        else
                        {
                            EnableSideCuttingForPart(targetCamShape);
                        }
                        newLeadPointInput.NestedShapes = firstCamShapes.Count == secondCamShapes.Count
                            ? [.. firstCamShapes.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != targetCamShape.UniqueID)]
                            : [.. secondCamShapes.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != targetCamShape.UniqueID)];
                        List<LeadPoint>? otherLeadPoints = CreateMarkingLeadPointsForMarkingShapes(newLeadPointInput, targetCamShape);
                        if (otherLeadPoints != null && otherLeadPoints.Count > 0)
                        {
                            leadPoints.AddRange(otherLeadPoints);
                        }
                        List<LeadPoint>? openShapeLeadPoints = CreateOpenShapeLeadPoints(newLeadPointInput, OpenShapeHelper.GetOpenShapesForPointTool(targetCamShape.CAMShapeParam.OpenShapes));
                        if (openShapeLeadPoints != null && openShapeLeadPoints.Count > 0)
                        {
                            leadPoints.AddRange(openShapeLeadPoints);
                        }
                        List<LeadPoint>? innerContourLeadPoints = CreateInnerContourLeadPoints(newLeadPointInput, targetCamShape, camCanvas, secondCamShapes);
                        if (innerContourLeadPoints != null && innerContourLeadPoints.Count > 0)
                        {
                            leadPoints.AddRange(innerContourLeadPoints);
                        }
                        List<LeadPoint>? otherOpenShapeLeadPoints = CreateOpenShapeLeadPoints(newLeadPointInput, OpenShapeHelper.GetOpenShapesWithoutPointTool(targetCamShape.CAMShapeParam.OpenShapes));
                        if (otherOpenShapeLeadPoints != null && otherOpenShapeLeadPoints.Count > 0)
                        {
                            leadPoints.AddRange(otherOpenShapeLeadPoints);
                        }
                        CloseShapeTool closedShapeOuterLayer = targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                        if (newLeadPointInput.CanGenerateLeadOppositeToCuttingStrategy)
                        {
                            unitPoint = CuttingOrderHelper.GetTopLeftCorner(closedShapeOuterLayer);
                        }
                        newLeadPointInput.LeadLocationStrategy = CuttingOrderHelper.GetLeadLocationStrategy(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, unitPoint, secondUnitPoint, newLeadPointInput.CanGenerateLeadOppositeToCuttingStrategy);
                        newLeadPointInput.TargetShape = closedShapeOuterLayer;
                        if (targetCamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            if (CutEdgeNotCutEdgeHelper.HasModes(closedShapeOuterLayer))
                            {
                                LeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint = GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput, closedShapeOuterLayer);
                                if (cutEdgeNotCutEdgeCloseShapeLeadPoint == null)
                                {
                                    continue;
                                }
                                leadPoints.Add(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                            }
                            else if (IsSlicingCommoncut(configurationSettings))
                            {
                                List<CAMShapeTool> otherCamShapes = [.. secondCamShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == targetCamShape.CommoncutGroupId)];
                                List<CloseShapeTool> closeShapes = [.. otherCamShapes.Select(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer())];
                                LeadPoint? leadPoint = CreateCommonCutLeadPointForContours(newLeadPointInput, closeShapes, UnitPoint.Empty);
                                if (leadPoint != null)
                                {
                                    if (leadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                                    {
                                        continue;
                                    }
                                    Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(otherCamShapes, camCanvas);
                                    foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
                                    {
                                        if (item.Key != null)
                                        {
                                            autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails.Add(item.Key.RequirePart().Id, item.Value);
                                        }
                                    }
                                    otherCamShapes.ForEach(cAMShapeTool =>
                                    {
                                        autoOrderedCommonCutCloseShapeLeadPoint.ParticipatedCamShapesUniqueIds.Add(cAMShapeTool.UniqueID);
                                    });
                                    _ = otherCamShapes.Remove(targetCamShape);
                                    foreach (CAMShapeTool camShape in otherCamShapes.ToList())
                                    {
                                        newLeadPointInput.TargetCamShape = camShape;
                                        otherLeadPoints = CreateMarkingLeadPointsForMarkingShapes(newLeadPointInput, camShape);
                                        if (otherLeadPoints != null && otherLeadPoints.Count > 0)
                                        {
                                            leadPoints.AddRange(otherLeadPoints);
                                        }
                                        List<LeadPoint>? otherInnerContourLeadPoints = CreateInnerContourLeadPoints(newLeadPointInput, camShape, camCanvas, secondCamShapes);
                                        if (otherInnerContourLeadPoints != null && otherInnerContourLeadPoints.Count > 0)
                                        {
                                            leadPoints.AddRange(otherInnerContourLeadPoints);
                                        }
                                        otherOpenShapeLeadPoints = CreateOpenShapeLeadPointsForPart(newLeadPointInput, camShape);
                                        if (otherOpenShapeLeadPoints != null && otherOpenShapeLeadPoints.Count > 0)
                                        {
                                            leadPoints.AddRange(otherOpenShapeLeadPoints);
                                        }
                                        _ = firstCamShapes.Remove(camShape);
                                    }
                                    leadPoints.Add(leadPoint);
                                }
                            }
                            else
                            {
                                if (HasCommonCutLeadPointFor(targetCamShape, leadPoints, [.. camCanvas.ToolPath]))
                                {
                                    continue;
                                }
                                LeadPoint? autoOrderedCommonCutLeadPoint = CreateAutoOrderedCommonCutLeadPoint(newLeadPointInput, closedShapeOuterLayer);
                                if (autoOrderedCommonCutLeadPoint == null)
                                {
                                    continue;
                                }
                                leadPoints.Add(autoOrderedCommonCutLeadPoint);
                            }
                        }
                        else
                        {
                            List<LeadPoint> bevelLeadPointsForContour = CreateBevelLeadPointsForContour(newLeadPointInput, closedShapeOuterLayer);
                            if (bevelLeadPointsForContour.Count > 0)
                            {
                                leadPoints.AddRange(bevelLeadPointsForContour);
                            }
                        }
                        if (newLeadPointInput.CanGenerateLeadOppositeToCuttingStrategy)
                        {
                            secondUnitPoint = unitPoint;
                        }
                        if (flag)
                        {
                            EnableSideCuttingForPart(targetCamShape);
                        }
                    }
                    return leadPoints;
                }
                return null;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                _ = Common.ShowMessage(Localization.LocalizedText.GetRequired("Cam.ToolpathGenerationFailed"));
                ExceptionHelper.LogError(exception);
                return null;
            }
        }

        private static void DisableSideCuttingForPart(CAMShapeTool camShape)
        {
            foreach (IDrawObject drawingObject in camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                BevelShapeHelper.DisableSideCutting(drawingObject, isOuterShape: true);
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject otherDrawingObject in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    BevelShapeHelper.DisableSideCutting(otherDrawingObject, isOuterShape: false);
                }
            }
        }

        private static void EnableSideCuttingForPart(CAMShapeTool camShape)
        {
            foreach (IDrawObject drawingObject in camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                BevelShapeHelper.EnableSideCutting(drawingObject, isOuterShape: true);
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject otherDrawingObject in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    BevelShapeHelper.EnableSideCutting(otherDrawingObject, isOuterShape: false);
                }
            }
        }

        private static List<CAMShapeTool>? ReorderCommonCutGroups(List<CAMShapeTool> camShapes)
        {
            if (camShapes != null && camShapes.Count >= 2)
            {
                List<int> list = [];
                foreach (CAMShapeTool camShape in camShapes.ToList())
                {
                    if (camShape.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId || list.Exists(existingId => existingId == camShape.CommoncutGroupId))
                    {
                        continue;
                    }
                    List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camShape.CommoncutGroupId)];
                    if (otherCamShapes == null || otherCamShapes.Count == 0)
                    {
                        continue;
                    }
                    int num = camShapes.IndexOf(otherCamShapes.First());
                    if (num >= 0)
                    {
                        otherCamShapes.ForEach(item =>
                        {
                            _ = camShapes.Remove(item);
                        });
                        camShapes.InsertRange(num, otherCamShapes);
                        list.Add(camShape.CommoncutGroupId);
                    }
                }
                return camShapes;
            }
            return camShapes;
        }

        private static List<LeadPoint>? CreateMarkingLeadPointsForMarkingShapes(NewLeadPointInput newLeadPointInput, CAMShapeTool camShape)
        {
            if (newLeadPointInput != null && camShape != null)
            {
                List<LeadPoint> leadPoints = [];
                List<ContourNode>? tree = ContourHierarchy.BuildTree([.. camShape.CAMShapeParam.MarkingShapes]);
                CreateLeadPointsByContourOrder(recurse: true, newLeadPointInput, tree, CreateMarkingLeadPoint, ref leadPoints);
                return leadPoints;
            }
            return null;
        }

        private static List<LeadPoint>? CreateMarkingLeadPointsForPart(NewLeadPointInput newLeadPointInput, CAMShapeTool targetCamShape)
        {
            if (newLeadPointInput != null && targetCamShape != null)
            {
                List<LeadPoint> leadPoints = [];
                newLeadPointInput.TargetCamShape = targetCamShape;
                LeadPoint? leadPoint = CreateMarkingLeadPoint(newLeadPointInput, targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                if (leadPoint != null)
                {
                    leadPoints.Add(leadPoint);
                }
                List<CloseShapeTool> list = [.. targetCamShape.CAMShapeParam.MarkingShapes.ToList()];
                List<ContourNode>? tree = ContourHierarchy.BuildTree(list);
                CreateLeadPointsByContourOrder(recurse: true, newLeadPointInput, tree, CreateMarkingLeadPoint, ref leadPoints);
                return leadPoints;
            }
            return null;
        }

        private static List<LeadPoint>? CreateOpenShapeLeadPointsForPart(NewLeadPointInput newLeadPointInput, CAMShapeTool camShape)
        {
            if (newLeadPointInput != null && camShape != null)
            {
                List<LeadPoint> leadPoints = [];
                List<ContourNode>? tree = ContourHierarchy.BuildTree([.. camShape.CAMShapeParam.OpenShapes]);
                CreateLeadPointsByContourOrder(recurse: true, newLeadPointInput, tree, CreateOpenShapeLeadPoint, ref leadPoints);
                return leadPoints;
            }
            return null;
        }

        private static List<LeadPoint>? CreateOpenShapeLeadPoints(NewLeadPointInput newLeadPointInput, List<CloseShapeTool>? closeShapes)
        {
            if (newLeadPointInput != null && !closeShapes.IsNullOrEmpty())
            {
                List<LeadPoint> leadPoints = [];
                List<ContourNode>? tree = ContourHierarchy.BuildTree([.. closeShapes]);
                CreateLeadPointsByContourOrder(recurse: true, newLeadPointInput, tree, CreateOpenShapeLeadPoint, ref leadPoints);
                return leadPoints;
            }
            return null;
        }

        private static List<LeadPoint>? CreateInnerContourLeadPoints(NewLeadPointInput newLeadPointInput, CAMShapeTool camShape, CamCanvas camCanvas, List<CAMShapeTool> camShapes)
        {
            List<CloseShapeTool> list = CuttingOrderHelper.OrderCloseShapesByStrategy(newLeadPointInput.Configuration.InnerCuttingStrategy, newLeadPointInput.Configuration.InnerXAxisDirection, newLeadPointInput.Configuration.InnerYAxisDirection, [.. camShape.CAMShapeParam.ClosedShapeInnerObjects]);
            if (list != null && list.Count != 0)
            {
                List<LeadPoint> leadPoints = [];
                for (int i = 0; i < list.Count; i++)
                {
                    CloseShapeTool closeShapeTool = list[i];
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    if (closeShapeTool.Children.Count > 0)
                    {
                        List<LeadPoint>? otherLeadPoints = GenerateToolPath(camCanvas, closeShapeTool.Children, camShapes);
                        if (otherLeadPoints != null && otherLeadPoints.Count > 0)
                        {
                            leadPoints.AddRange(otherLeadPoints);
                        }
                    }
                    List<LeadPoint> bevelLeadPointsInSequence = CreateBevelLeadPointsInSequence(newLeadPointInput, closeShapeTool);
                    if (bevelLeadPointsInSequence.Count > 0)
                    {
                        leadPoints.AddRange(bevelLeadPointsInSequence);
                    }
                }
                return leadPoints;
            }
            return null;
        }

        private static List<LeadPoint> CreateBevelLeadPointsInSequence(NewLeadPointInput newLeadPointInput, CloseShapeTool closeShape)
        {
            List<LeadPoint> list = [];
            List<BevelCuttingType> bevelCuttingSequence = CloseShapeCuttingSequence.GetBevelCuttingSequence(closeShape.CloseShapeCuttingSequence);
            bool flag = false;
            bool isReversed = false;
            if (HasVaryingBevelSideHeight(closeShape) && BevelShapeHelper.IsBevelAppliedOnEdges(closeShape))
            {
                flag = LeadPoint.HasSideAndBevelTransition(closeShape);
            }
            if (flag)
            {
                isReversed = true;
                List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (drawObject != null && drawObject.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                    {
                        isReversed = false;
                        break;
                    }
                }
            }
            foreach (BevelCuttingType item in bevelCuttingSequence)
            {
                LeadPoint? leadPoint = null;
                switch (item)
                {
                    case BevelCuttingType.Side:
                        if (!HasVaryingBevelSideHeight(closeShape))
                        {
                            continue;
                        }
                        leadPoint = CreateCutEdgeNotCutEdgeLeadPoint(newLeadPointInput, closeShape);
                        break;
                    case BevelCuttingType.Top:
                        if (!isReversed)
                        {
                            leadPoint = CreateTopBevelLeadPoint(newLeadPointInput, closeShape);
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if (!isReversed)
                        {
                            leadPoint = CreateBottomBevelLeadPoint(newLeadPointInput, closeShape);
                        }
                        break;
                    default:
                        break;
                }
                if (leadPoint != null)
                {
                    list.Add(leadPoint);
                }
            }
            return list;
        }

        private static List<LeadPoint> CreateBevelLeadPointsForContour(NewLeadPointInput newLeadPointInput, CloseShapeTool closeShape)
        {
            List<LeadPoint> list = [];
            LeadPoint? leadPoint = null;
            bool flag = false;
            bool isReversed = false;
            bool hasVaryingBevelSideHeight;
            if ((hasVaryingBevelSideHeight = HasVaryingBevelSideHeight(closeShape)) && BevelShapeHelper.IsBevelAppliedOnEdges(closeShape))
            {
                flag = LeadPoint.HasSideAndBevelTransition(closeShape);
            }
            if (flag)
            {
                isReversed = true;
                List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (drawObject != null && drawObject.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                    {
                        isReversed = false;
                        break;
                    }
                }
            }
            List<BevelCuttingType> bevelCuttingSequence = CloseShapeCuttingSequence.GetBevelCuttingSequence(closeShape.CloseShapeCuttingSequence);
            foreach (BevelCuttingType item in bevelCuttingSequence)
            {
                switch (item)
                {
                    case BevelCuttingType.Side:
                        if (!hasVaryingBevelSideHeight)
                        {
                            continue;
                        }
                        leadPoint = CutEdgeNotCutEdgeHelper.HasModes(closeShape) && !CutEdgeNotCutEdgeHelper.IsEntirelyCutEdge(closeShape)
                            ? GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput, closeShape)
                            : (!HasMicroJoint(closeShape)) ? CreateOuterContourLeadPoint(newLeadPointInput, closeShape) : CreateMicroJointLeadPoint(newLeadPointInput, closeShape);
                        break;
                    case BevelCuttingType.Top:
                        if (!isReversed)
                        {
                            leadPoint = CreateTopBevelLeadPoint(newLeadPointInput, closeShape);
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if (!isReversed)
                        {
                            leadPoint = CreateBottomBevelLeadPoint(newLeadPointInput, closeShape);
                        }
                        break;
                    default:
                        break;
                }
                if (leadPoint != null)
                {
                    if (!AreLeadPointsInsideSheet(leadPoint))
                    {
                        list.Clear();
                        continue;
                    }
                    list.Add(leadPoint);
                    leadPoint = null;
                }
            }
            return list;
        }

        internal static bool AreOnSameEdges(LeadPoint? first, LeadPoint? second)
        {
            return first != null && second != null && first.Type == second.Type
                && first.DrawObjects is { Count: > 0 } firstEdges && second.DrawObjects is { Count: > 0 } secondEdges
                && firstEdges[0] is { } firstStart && firstEdges[^1] is { } firstEnd
                && secondEdges[0] is { } secondStart && secondEdges[^1] is { } secondEnd
                && firstStart.FamilyId == secondStart.FamilyId && firstEnd.FamilyId == secondEnd.FamilyId;
        }

        internal static bool TryFindMatchingLeadOnMirroredPart(LeadPoint firstLeadPoint, LeadPoint secondLeadPoint, UnitPoint firstUnitPoint, CamCanvas camCanvas)
        {
            CAMShapeTool camShape = firstLeadPoint.RequireCamShape();
            UnitPoint centerOfGravityPoint = camShape.CenterOfGravityPoint;
            Configuration configuration = Configuration.GetConfiguration();
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            UnitPoint thirdUnitPoint = UnitPoint.Empty;
            UnitPoint fourthUnitPoint = UnitPoint.Empty;
            double num = 0.0;
            if (camShape.RotationAngle != 0.0)
            {
                num = camShape.RotationAngle;
                unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.FirstRotation - num);
                secondUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.SecondRotation - num);
                thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
                fourthUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.FourthRotation - num);
            }
            else
            {
                switch (camShape.Rotation)
                {
                    case 0:
                    case 1:
                        num = configuration.FirstRotation;
                        unitPoint = firstUnitPoint;
                        secondUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                        thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                        fourthUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                        break;
                    case 2:
                        num = configuration.SecondRotation;
                        unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                        secondUnitPoint = firstUnitPoint;
                        thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                        fourthUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                        break;
                    case 3:
                        num = configuration.ThirdRotation;
                        unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                        secondUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                        thirdUnitPoint = firstUnitPoint;
                        fourthUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                        break;
                    case 4:
                        num = configuration.FourthRotation;
                        unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                        secondUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                        thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                        fourthUnitPoint = firstUnitPoint;
                        break;
                    default:
                        break;
                }
            }
            UnitPoint otherUnitPoint = MapPointBetweenParts(camShape, secondLeadPoint.RequireCamShape(), centerOfGravityPoint, firstUnitPoint, unitPoint, secondUnitPoint, thirdUnitPoint, fourthUnitPoint, num);
            if (otherUnitPoint.IsNullOrEmpty())
            {
                return false;
            }
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(camCanvas, otherUnitPoint);
            return leadPoint != null && IsLeadEditable(leadPoint.OriginalLeadPoint) && (leadPoint.OriginalLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint || !leadPoint.IsLeadOutSelected || !ShapeHelper.GetShapeLength(leadPoint.RequireOriginalChildLeadPoint().LeadOutObject).EqualsInPrecision4(0.0)) && HasSameChildLeadIn(leadPoint, secondLeadPoint);
        }

        internal static bool TryFindMatchingLeadOnContour(LeadPoint otherLeadPoint, CloseShapeTool? firstCloseShape, CloseShapeTool? secondCloseShape, UnitPoint targetPoint, CamCanvas camCanvas)
        {
            if (secondCloseShape != null && firstCloseShape != null)
            {
                UnitPoint unitPoint = targetPoint;
                if (!secondCloseShape.RotationAngle.EqualsInPrecision4(0.0))
                {
                    unitPoint = PointHelper.GetRotatedPoint(unitPoint, firstCloseShape.CenterOfGravityPoint, 0.0 - secondCloseShape.RotationAngle);
                }
                UnitPoint otherUnitPoint = secondCloseShape.CenterOfGravityPoint - firstCloseShape.CenterOfGravityPoint;
                UnitPoint thirdUnitPoint = unitPoint + otherUnitPoint;
                if (thirdUnitPoint.IsNullOrEmpty())
                {
                    return false;
                }
                SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(camCanvas, thirdUnitPoint);
                return leadPoint != null && IsLeadEditable(leadPoint.OriginalLeadPoint) && (leadPoint.OriginalLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint || !leadPoint.IsLeadOutSelected || !ShapeHelper.GetShapeLength(leadPoint.RequireOriginalChildLeadPoint().LeadOutObject).EqualsInPrecision4(0.0)) && HasSameChildLeadIn(leadPoint, otherLeadPoint);
            }
            return false;
        }

        private static bool HasSameChildLeadIn(SelectedLeadPoint selectedLeadPoint, LeadPoint leadPoint)
        {
            return selectedLeadPoint.OriginalChildLeadPoint is { } child && child.LeadInPoint.EqualsInPrecision4(leadPoint.LeadInPoint);
        }

        private static bool IsLeadEditable(LeadPoint leadPoint)
        {
            return leadPoint is not MarkingShapeLeadPoint or OpenShapeLeadPoint
                && (leadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint { OriginalDrawObject: CloseShapeTool contour }
                    || !CommonCutHelper.HasCommonCut(contour));
        }

        internal static CommonEnums.LeadPointType GetLeadPointType(LeadPoint leadPoint)
        {
            return leadPoint is OriginLeadPoint
                ? CommonEnums.LeadPointType.OriginLeadPoint
                : leadPoint is OuterCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.OuterCloseShapeLeadPoint
                : leadPoint is InnerCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.InnerCloseShapeLeadPoint
                : leadPoint is MarkingShapeLeadPoint
                ? CommonEnums.LeadPointType.MarkingShapeLeadPoint
                : leadPoint is OpenShapeLeadPoint
                ? CommonEnums.LeadPointType.OpenShapeLeadPoint
                : leadPoint is MicroJointCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.MicroJointCloseShapeLeadPoint
                : leadPoint is MicroJointLeadPoint
                ? CommonEnums.LeadPointType.MicroJointLeadPoint
                : leadPoint is AutoCommonCutLeadPoint
                ? CommonEnums.LeadPointType.AutoCommonCutLeadPoint
                : leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.AutoOrderedCommonCutCloseShapeLeadPoint
                : leadPoint is AutoOrderedCommonCutLeadPoint
                ? CommonEnums.LeadPointType.AutoOrderedCommonCutLeadPoint
                : leadPoint is CommonCutLeadPoint
                ? CommonEnums.LeadPointType.CommonCutLeadPoint
                : leadPoint is GroupedCommonCutLeadPoint
                ? CommonEnums.LeadPointType.GroupedCommonCutLeadPoint
                : leadPoint is ManualCommonCutLeadPoint
                ? CommonEnums.LeadPointType.ManualCommonCutLeadPoint
                : leadPoint is BevelCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.BevelCloseShapeLeadPoint
                : leadPoint is BevelLeadPoint
                ? CommonEnums.LeadPointType.BevelLeadPoint
                : leadPoint is LastCutCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.LastCutCloseShapeLeadPoint
                : leadPoint is LastCutEdgeLeadPoint
                ? CommonEnums.LeadPointType.LastCutEdgeLeadPoint
                : leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.CutEdgeNotCutEdgeCloseShapeLeadPoint
                : leadPoint is CutEdgeNotCutEdgeLeadPoint
                ? CommonEnums.LeadPointType.CutEdgeNotCutEdgeLeadPoint
                : leadPoint is RemnantLeadPoint ? CommonEnums.LeadPointType.RemnantLeadPoint : CommonEnums.LeadPointType.OriginLeadPoint;
        }

        internal static void ReplaceSelectedLeadPoint(CamCanvas camCanvas, ToolPath toolPath, SelectedLeadPoint selectedLeadPoint)
        {
            ReplaceLeadPointWithUndo(camCanvas, toolPath, selectedLeadPoint.OriginalLeadPoint, selectedLeadPoint.LeadPoint, selectedLeadPoint.LeadPointIndex);
        }

        internal static void ReplaceLeadPointWithUndo(CamCanvas camCanvas, ToolPath toolPath, LeadPoint firstLeadPoint, LeadPoint? secondLeadPoint, int index)
        {
            if (firstLeadPoint != null && secondLeadPoint != null)
            {
                secondLeadPoint.SetLeadObject();
                camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    toolPath[index] = firstLeadPoint;
                });
                toolPath[index] = secondLeadPoint;
            }
        }

        internal static void ReplaceLeadPointsWithUndo(CamCanvas camCanvas, ToolPath toolPath, Dictionary<int, LeadPoint> dictionary, bool recordUndo)
        {
            if (dictionary.IsNullOrEmpty())
            {
                return;
            }
            if (recordUndo)
            {
                foreach (KeyValuePair<int, LeadPoint> item in dictionary)
                {
                    toolPath[item.Key] = item.Value;
                }
                return;
            }
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                foreach (KeyValuePair<int, LeadPoint> entry in dictionary)
                {
                    toolPath[entry.Key] = entry.Value;
                }
            });
        }

        internal static CloseShapeTool? GetBevelContour(LeadPoint? leadPoint, BevelCuttingType bevelCuttingType)
        {
            if (leadPoint == null)
            {
                return null;
            }
            List<IDrawObject>? list = leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint
                ? BevelShapeHelper.GetLeadPointDrawObjects(bevelCloseShapeLeadPoint)
                : leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint
                    ? LastCutEdgeHelper.CollectDrawObjects(lastCutCloseShapeLeadPoint, bevelCuttingType)
                    : leadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint
                    ? MicroJointHelper.GetLeadPointDrawObjects(microJointCloseShapeLeadPoint)
                    : leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint
                    ? ShapeHelper.GetChildLeadObjects(autoOrderedCommonCutCloseShapeLeadPoint)
                    : leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint
                    ? cutEdgeNotCutEdgeCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side)
                    : leadPoint.DrawObjects;
            if (list != null && list.Count != 0)
            {
                CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(leadPoint.OriginalDrawObject as CloseShapeTool);
                if (closeShapeTool == null)
                {
                    return null;
                }
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                return closeShapeTool;
            }
            return null;
        }

        internal static LeadPoint? CloneLeadPoint(LeadPoint? leadPoint)
        {
            return leadPoint?.Clone() as LeadPoint;
        }

        public static bool MirrorLeadPoint(IDrawObject drawObject, CAMShapeTool camShapeTool, UnitPoint unitPoint, CamCanvas camCanvas, bool isInnerContour, ref bool allowValidation, ToolPath? toolPath = null)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            ArgumentNullException.ThrowIfNull(camShapeTool);
            ArgumentNullException.ThrowIfNull(camCanvas);
            LeadPointValidityInput leadPointValidityInput = new(allowValidation);
            bool result = ApplyMirroredLeadMove(drawObject, camShapeTool, unitPoint, camCanvas, isInnerContour, leadPointValidityInput, toolPath);
            allowValidation = leadPointValidityInput.IsCheckIntersectionWithOtherShapes;
            return result;
        }

        private static bool ApplyMirroredLeadMove(IDrawObject drawObject, CAMShapeTool camShape, UnitPoint unitPoint, CamCanvas currentCanvas, bool isInnerContour, LeadPointValidityInput leadPointValidityInput, ToolPath? otherToolPath = null)
        {
            Configuration configurationSettings = currentCanvas.ConfigurationSettings;
            ToolPath toolPath = otherToolPath ?? currentCanvas.ToolPath;
            double num = currentCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            int existingIndex = -1;
            LeadPoint? leadPoint = toolPath.FindLeadPoint(drawObject);
            if (leadPoint == null && drawObject is CloseShapeTool closeShape)
            {
                CloseShapeTool? closeShapeTool = closeShape;
                bool isOuterShape = closeShapeTool.IsOuterShape;
                int index = toolPath.FindIndex(otherLeadPoint => otherLeadPoint.CamShape == camShape && otherLeadPoint is AutoCommonCutLeadPoint);
                if (!isOuterShape || index <= -1)
                {
                    return false;
                }
                leadPoint = toolPath[index];
            }
            else if (leadPoint == null)
            {
                return false;
            }
            existingIndex = toolPath.IndexOf(leadPoint);
            List<CAMShapeTool> list = [.. from cAMShapeTool in currentCanvas.GetCurrentCamShapes()
                                       where cAMShapeTool.UniqueID != camShape.UniqueID
                                       select cAMShapeTool];
            if (existingIndex < 0)
            {
                LeadPoint? manualLeadPoint = CreateManualLeadPoint(drawObject, camShape, unitPoint, toolPath, out int insertPosition, num, isInnerContour, list, configurationSettings, leadPointValidityInput);
                if (manualLeadPoint != null)
                {
                    if (!AreLeadPointsInsideSheet(manualLeadPoint))
                    {
                        return false;
                    }
                    toolPath.Insert(insertPosition, manualLeadPoint);
                    return true;
                }
            }
            else
            {
                if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = currentCanvas;
                    bool result = TryMoveMirroredLeadPoint(currentCanvas, leadPoint, camShape, unitPoint, toolPath, num, list, leadPointValidityInput);
                    AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = null;
                    return result;
                }
                if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                {
                    LeadPoint? topBevelLeadPoint = null;
                    LeadPoint? otherMovedLeadPoint = null;
                    LeadPoint? bottomBevelLeadPoint = null;
                    List<LeadPoint> leadPoints = [];
                    NewLeadPointInput otherNewLeadPointInput = new(null, camShape, list, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configurationSettings);
                    List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
                    foreach (BevelCuttingType item in bevelCuttingSequence)
                    {
                        switch (item)
                        {
                            case BevelCuttingType.Side:
                                if (HasVaryingBevelSideHeight(lastCutCloseShapeLeadPoint.OriginalSideCloseShape))
                                {
                                    otherMovedLeadPoint = CreateMovedLeadPoint(leadPoint, camShape, unitPoint, toolPath, num, isInnerContour, list, leadPointValidityInput);
                                    if (!AreLeadPointsInsideSheet(otherMovedLeadPoint))
                                    {
                                        return false;
                                    }
                                    if (otherMovedLeadPoint != null)
                                    {
                                        leadPoints.Add(otherMovedLeadPoint);
                                    }
                                }
                                break;
                            case BevelCuttingType.Top:
                                if (leadPoint.OriginalDrawObject is not CloseShapeTool topCloseShape)
                                {
                                    break;
                                }
                                topBevelLeadPoint = CreateTopBevelLeadPoint(otherNewLeadPointInput, topCloseShape);
                                if (topBevelLeadPoint != null)
                                {
                                    if (!AreLeadPointsInsideSheet(topBevelLeadPoint))
                                    {
                                        return false;
                                    }
                                    leadPoints.Add(topBevelLeadPoint);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (leadPoint.OriginalDrawObject is not CloseShapeTool bottomCloseShape)
                                {
                                    break;
                                }
                                bottomBevelLeadPoint = CreateBottomBevelLeadPoint(otherNewLeadPointInput, bottomCloseShape);
                                if (bottomBevelLeadPoint != null)
                                {
                                    if (!AreLeadPointsInsideSheet(bottomBevelLeadPoint))
                                    {
                                        return false;
                                    }
                                    leadPoints.Add(bottomBevelLeadPoint);
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    if (leadPoints != null && leadPoints.Count != 0)
                    {
                        if (CheckIndexAccessible(existingIndex, toolPath.Count))
                        {
                            toolPath.RemoveAt(existingIndex);
                        }
                        for (int leadOffset = 0; leadOffset < leadPoints.Count; leadOffset++)
                        {
                            if (existingIndex >= toolPath.Count)
                            {
                                toolPath.Add(leadPoints[leadOffset]);
                            }
                            else
                            {
                                toolPath.Insert(existingIndex, leadPoints[leadOffset]);
                            }
                            existingIndex++;
                        }
                        return true;
                    }
                    return false;
                }
                LeadPoint? movedLeadPoint = CreateMovedLeadPoint(leadPoint, camShape, unitPoint, toolPath, num, isInnerContour, list, leadPointValidityInput);
                if (movedLeadPoint != null)
                {
                    if (!AreLeadPointsInsideSheet(movedLeadPoint))
                    {
                        return false;
                    }
                    toolPath[existingIndex] = movedLeadPoint;
                    if (camShape.CAMShapeParam.CommonCutObjects.Count > 0 && currentCanvas.CurrentCommand is RepeatLeadOnIdenticalPartsCommand)
                    {
                        toolPath = CommonCutLeadHelper.PlaceMatchingLeads(camShape, currentCanvas, drawObject as CloseShapeTool, unitPoint, toolPath);
                    }
                    return true;
                }
                NewLeadPointInput newLeadPointInput = new(drawObject, camShape, list, leadPointValidityInput, null, configurationSettings);
                CommonEnums.LeadPointType leadPointType = GetLeadPointType(leadPoint);
                LeadPoint? leadPointOfType = CreateLeadPointOfType(newLeadPointInput, leadPointType);
                if (leadPointOfType != null)
                {
                    toolPath[existingIndex] = leadPointOfType;
                    return true;
                }
            }
            return false;
        }

        private static LeadPoint? CreateLeadPointOfType(NewLeadPointInput newLeadPointInput, CommonEnums.LeadPointType leadPointType)
        {
            LeadPoint? result = null;
            switch (leadPointType)
            {
                case CommonEnums.LeadPointType.OuterCloseShapeLeadPoint:
                    result = CreateLeadPoint<OuterCloseShapeLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.InnerCloseShapeLeadPoint:
                    result = CreateLeadPoint<InnerCloseShapeLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.MarkingShapeLeadPoint:
                    result = CreateLeadPoint<MarkingShapeLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.OpenShapeLeadPoint:
                    result = CreateLeadPoint<OpenShapeLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.MicroJointCloseShapeLeadPoint:
                    result = CreateLeadPoint<MicroJointCloseShapeLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.MicroJointLeadPoint:
                    result = CreateLeadPoint<MicroJointLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.AutoCommonCutLeadPoint:
                    result = CreateLeadPoint<AutoCommonCutLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.AutoOrderedCommonCutCloseShapeLeadPoint:
                    result = CreateLeadPoint<AutoOrderedCommonCutCloseShapeLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.AutoOrderedCommonCutLeadPoint:
                    result = CreateLeadPoint<AutoOrderedCommonCutLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.CommonCutLeadPoint:
                    result = CreateLeadPoint<CommonCutLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.GroupedCommonCutLeadPoint:
                    result = CreateLeadPoint<GroupedCommonCutLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.ManualCommonCutLeadPoint:
                    result = CreateLeadPoint<ManualCommonCutLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.BevelCloseShapeLeadPoint:
                    result = CreateLeadPoint<BevelCloseShapeLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.BevelLeadPoint:
                    result = CreateLeadPoint<BevelLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.LastCutCloseShapeLeadPoint:
                    result = CreateLeadPoint<LastCutCloseShapeLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.LastCutEdgeLeadPoint:
                    result = CreateLeadPoint<LastCutEdgeLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.RemnantLeadPoint:
                    result = CreateLeadPoint<RemnantLeadPoint>(newLeadPointInput);
                    break;
                case CommonEnums.LeadPointType.OriginLeadPoint:
                case CommonEnums.LeadPointType.CutEdgeNotCutEdgeCloseShapeLeadPoint:
                case CommonEnums.LeadPointType.CutEdgeNotCutEdgeLeadPoint:
                case CommonEnums.LeadPointType.TransitBevelLeadpoint:
                default:
                    break;
            }
            return result;
        }

        internal static IDrawObject? CreateLeadOutShape(LeadPoint leadPoint, bool isLeadOut)
        {
            IDrawObject? result = null;
            if (leadPoint.DrawObjects == null)
            {
                return result;
            }
            CommonEnums.ERotationDirection manualCuttingDirection = leadPoint.LeadCuttingDirection.ManualCuttingDirection;
            if (isLeadOut)
            {
                UnitPoint unitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LiPointOnShape : leadPoint.LiloPointOnShape;
                if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    if (leadPoint.IsLeadInAsArcSelected)
                    {
                        double r = PointHelper.Distance(leadPoint.LeadInArcCenterPoint, unitPoint);
                        ArcParameter shapeParam = new(leadPoint.LeadInArcCenterPoint, r, leadPoint.LeadInPoint, unitPoint, (manualCuttingDirection == CommonEnums.ERotationDirection.CW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW);
                        return ShapeFactory.CreateShape(CommonEnums.EShape.Arc, shapeParam);
                    }
                    LineParameter otherShapeParam = new(leadPoint.LeadInPoint, unitPoint);
                    return ShapeFactory.CreateShape(CommonEnums.EShape.Line, otherShapeParam);
                }
                if (leadPoint.IsLeadInAsArcSelected)
                {
                    double r2 = PointHelper.Distance(leadPoint.LeadInArcCenterPoint, unitPoint);
                    ArcParameter secondShapeParam = new(leadPoint.LeadInArcCenterPoint, r2, leadPoint.LeadInPoint, unitPoint, (manualCuttingDirection == CommonEnums.ERotationDirection.CW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW);
                    return ShapeFactory.CreateShape(CommonEnums.EShape.Arc, secondShapeParam);
                }
                LineParameter thirdShapeParam = new(leadPoint.LeadInPoint, unitPoint);
                return ShapeFactory.CreateShape(CommonEnums.EShape.Line, thirdShapeParam);
            }
            UnitPoint otherUnitPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
            if (leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                if (leadPoint.IsLeadOutAsArcSelected)
                {
                    double r3 = PointHelper.Distance(leadPoint.LeadOutArcCenterPoint, otherUnitPoint);
                    ArcParameter fourthShapeParam = new(leadPoint.LeadOutArcCenterPoint, r3, otherUnitPoint, leadPoint.LeadOutPoint, (manualCuttingDirection == CommonEnums.ERotationDirection.CW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW);
                    return ShapeFactory.CreateShape(CommonEnums.EShape.Arc, fourthShapeParam);
                }
                LineParameter fifthShapeParam = new(otherUnitPoint, leadPoint.LeadOutPoint);
                return ShapeFactory.CreateShape(CommonEnums.EShape.Line, fifthShapeParam);
            }
            if (leadPoint.IsLeadOutAsArcSelected)
            {
                double r4 = PointHelper.Distance(leadPoint.LeadOutArcCenterPoint, otherUnitPoint);
                ArcParameter sixthShapeParam = new(leadPoint.LeadOutArcCenterPoint, r4, otherUnitPoint, leadPoint.LeadOutPoint, (manualCuttingDirection == CommonEnums.ERotationDirection.CW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW);
                return ShapeFactory.CreateShape(CommonEnums.EShape.Arc, sixthShapeParam);
            }
            LineParameter seventhShapeParam = new(otherUnitPoint, leadPoint.LeadOutPoint);
            return ShapeFactory.CreateShape(CommonEnums.EShape.Line, seventhShapeParam);
        }

        public static bool HasMicroJoint(CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            return HasMicroJointOnContour(closeShape);
        }

        public static bool HasMicroJoint(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            return IsMicroJoint(drawObject);
        }

        public static bool IsBevelMicroJoint(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            return drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint && drawObject.ShapeParam.Bevel != null;
        }

        internal static void SetBevelShapesOperationMode(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint, CloseShapeTool? closeShape, CommonEnums.EOperationMode mode)
        {
            if (closeShape == null || (!BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape) && !BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, bevelCloseShapeLeadPoint.Type)))
            {
                return;
            }
            foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
            {
                using List<IDrawObject>.Enumerator enumerator = bevelLeadPoint.DrawObjects.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    Func<IDrawObject, bool>? func = null;
                    IDrawObject otherDrawObject = enumerator.Current;
                    List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
                    func = drawObject => drawObject.FamilyId == otherDrawObject.FamilyId && drawObject.OperationMode.Mode != mode;
                    List<IDrawObject> list = [.. drawingObjects.Where(func)];
                    foreach (IDrawObject item in list)
                    {
                        if (item != null && item.ShapeParam.Bevel != null && item.ShapeParam.Bevel.SideHeight == 0.0 && (item.ShapeParam.Bevel.TopHeight == 0.0 || item.ShapeParam.Bevel.BottomHeight == 0.0))
                        {
                            item.OperationMode.Mode = mode;
                        }
                    }
                }
            }
        }

        internal static void SetOuterShapesOperationMode(OuterCloseShapeLeadPoint outerCloseShapeLeadPoint, CloseShapeTool closeShape, CommonEnums.EOperationMode mode)
        {
            if (!LeadPoint.IsOuterLeadWithSideBevelTransition(outerCloseShapeLeadPoint) || (!BevelShapeHelper.IsBevelAppliedOnEdges(outerCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool) && !BevelShapeHelper.IsBevelExistOnEdgesOnly(outerCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool, outerCloseShapeLeadPoint.Type)))
            {
                return;
            }
            using List<IDrawObject>.Enumerator enumerator = outerCloseShapeLeadPoint.DrawObjects.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<IDrawObject, bool>? func = null;
                IDrawObject otherDrawObject = enumerator.Current;
                List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
                func = drawObject => drawObject.FamilyId == otherDrawObject.FamilyId && drawObject.OperationMode.Mode != mode;
                List<IDrawObject> list = [.. drawingObjects.Where(func)];
                bool flag = outerCloseShapeLeadPoint.DrawObjects.Any(drawObject => drawObject.ShapeParam.Bevel != null && LeadPoint.GetTransitType(drawObject) == BevelCuttingType.Top);
                bool hasGeneratedShape = outerCloseShapeLeadPoint.DrawObjects.Any(drawObject => drawObject.ShapeParam.Bevel != null && LeadPoint.GetTransitType(drawObject) == BevelCuttingType.Bottom);
                if (!flag && !hasGeneratedShape)
                {
                    continue;
                }
                foreach (IDrawObject item in list)
                {
                    if (item != null && item.ShapeParam.Bevel != null && !HasMicroJoint(item))
                    {
                        item.OperationMode.Mode = mode;
                    }
                }
            }
        }

        private static bool IsMicroJoint(IDrawObject drawObject)
        {
            return drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint;
        }

        private static bool HasMicroJointOnContour(CloseShapeTool closeShape)
        {
            return closeShape.CloseShapeParam.DrawingObjects.Any(IsMicroJoint);
        }

        internal static LeadPoint? FindLeadPointOfShape(IDrawObject? otherDrawObject, List<LeadPoint> leadPoints)
        {
            if (otherDrawObject == null)
            {
                return null;
            }
            foreach (LeadPoint item in leadPoints)
            {
                if (item.DrawObjects.Any(drawObject => drawObject.Id == otherDrawObject.Id || drawObject.FamilyId == otherDrawObject.FamilyId))
                {
                    return item;
                }
            }
            return null;
        }

        internal static List<List<IDrawObject>>? SimplifyShapeGroups(List<List<IDrawObject>> firstDrawObjects, List<List<IDrawObject>> secondDrawObjects)
        {
            if (firstDrawObjects != null && firstDrawObjects.Count != 0 && secondDrawObjects != null && secondDrawObjects.Count != 0)
            {
                List<List<IDrawObject>>? simplified = MergeShapeGroups(firstDrawObjects);
                return simplified is { Count: > 0 } ? simplified.Count != secondDrawObjects.Count ? secondDrawObjects : simplified : secondDrawObjects;
            }
            return secondDrawObjects;
        }

        internal static void ApplyLeadSettings(ref LeadPoint leadPoint, LeadSettings leadSettings)
        {
            if (leadPoint.IsOuterLead)
            {
                leadPoint.IsLeadInAsArcSelected = leadSettings.IsOuterLeadInAsArcSelected;
                leadPoint.IsLeadOutAsArcSelected = leadSettings.IsOuterLeadOutAsArcSelected;
                leadPoint.LeadInAngle = leadSettings.OuterLeadInAngle;
                leadPoint.LeadOutAngle = leadSettings.OuterLeadOutAngle;
                leadPoint.LeadInRadius = leadSettings.OuterLeadInArcRadius;
                leadPoint.LeadOutRadius = leadSettings.OuterLeadOutArcRadius;
                leadPoint.LeadInLength = leadSettings.OuterLeadInLength;
                if (leadPoint.IsLeadInAsArcSelected)
                {
                    leadPoint.LeadInLength = leadSettings.OuterLeadInArcLength;
                }
                leadPoint.LeadOutLength = leadSettings.OuterLeadOutLength;
                if (leadPoint.IsLeadOutAsArcSelected)
                {
                    leadPoint.LeadOutLength = leadSettings.OuterLeadOutArcLength;
                }
            }
            else
            {
                leadPoint.IsLeadInAsArcSelected = leadSettings.IsInnerLeadInAsArcSelected;
                leadPoint.IsLeadOutAsArcSelected = leadSettings.IsInnerLeadOutAsArcSelected;
                leadPoint.LeadInAngle = leadSettings.InnerLeadInAngle;
                leadPoint.LeadOutAngle = leadSettings.InnerLeadOutAngle;
                leadPoint.LeadInRadius = leadSettings.InnerLeadInArcRadius;
                leadPoint.LeadOutRadius = leadSettings.InnerLeadOutArcRadius;
                leadPoint.LeadInLength = leadSettings.InnerLeadInLength;
                if (leadPoint.IsLeadInAsArcSelected)
                {
                    leadPoint.LeadInLength = leadSettings.InnerLeadInArcLength;
                }
                leadPoint.LeadOutLength = leadSettings.InnerLeadOutLength;
                if (leadPoint.IsLeadOutAsArcSelected)
                {
                    leadPoint.LeadOutLength = leadSettings.InnerLeadOutArcLength;
                }
            }
        }

        internal static void CopyLeadValues(ref LeadPoint firstLeadPoint, LeadPoint secondLeadPoint)
        {
            firstLeadPoint.DrawObjects.Clear();
            firstLeadPoint.DrawObjects.AddRange(secondLeadPoint.DrawObjects);
            firstLeadPoint.IsOuterLead = secondLeadPoint.IsOuterLead;
            firstLeadPoint.IsModified = secondLeadPoint.IsModified;
            firstLeadPoint.IsLeadInAsArcSelected = secondLeadPoint.IsLeadInAsArcSelected;
            firstLeadPoint.IsLeadOutAsArcSelected = secondLeadPoint.IsLeadOutAsArcSelected;
            firstLeadPoint.IsLiloPointOnShapeDifferent = secondLeadPoint.IsLiloPointOnShapeDifferent;
            firstLeadPoint.IsGeneratedBasedOnNewStrategy = secondLeadPoint.IsGeneratedBasedOnNewStrategy;
            firstLeadPoint.LeadInAngle = secondLeadPoint.LeadInAngle;
            firstLeadPoint.LeadInArcCenterPoint = secondLeadPoint.LeadInArcCenterPoint;
            firstLeadPoint.LeadInLength = secondLeadPoint.LeadInLength;
            firstLeadPoint.LeadInObject = secondLeadPoint.LeadInObject;
            firstLeadPoint.LeadInPoint = secondLeadPoint.LeadInPoint;
            firstLeadPoint.LeadInRadius = secondLeadPoint.LeadInRadius;
            firstLeadPoint.LeadOutAngle = secondLeadPoint.LeadOutAngle;
            firstLeadPoint.LeadOutArcCenterPoint = secondLeadPoint.LeadOutArcCenterPoint;
            firstLeadPoint.LeadOutLength = secondLeadPoint.LeadOutLength;
            firstLeadPoint.LeadOutObject = secondLeadPoint.LeadOutObject;
            firstLeadPoint.LeadOutPoint = secondLeadPoint.LeadOutPoint;
            firstLeadPoint.LeadOutRadius = secondLeadPoint.LeadOutRadius;
            firstLeadPoint.LineEndPoint = secondLeadPoint.LineEndPoint;
            firstLeadPoint.LineStartPoint = secondLeadPoint.LineStartPoint;
            firstLeadPoint.LiloPointOnShape = secondLeadPoint.LiloPointOnShape;
            firstLeadPoint.LiPointOnShape = secondLeadPoint.LiPointOnShape;
            firstLeadPoint.LoPointOnShape = secondLeadPoint.LoPointOnShape;
            firstLeadPoint.PiercingHoleCenterPoint = secondLeadPoint.PiercingHoleCenterPoint;
            firstLeadPoint.PiercingHoleRadius = secondLeadPoint.PiercingHoleRadius;
            firstLeadPoint.OperationMode = secondLeadPoint.OperationMode;
            firstLeadPoint.LeadInCAxisStartAngle = secondLeadPoint.LeadInCAxisStartAngle;
            firstLeadPoint.LeadInCAxisEndAngle = secondLeadPoint.LeadInCAxisEndAngle;
            firstLeadPoint.LeadOutCAxisStartAngle = secondLeadPoint.LeadOutCAxisStartAngle;
            firstLeadPoint.LeadOutCAxisEndAngle = secondLeadPoint.LeadOutCAxisEndAngle;
            firstLeadPoint.SetLastCutEdge(secondLeadPoint.LastCutEdge);
        }

        internal static void CopyModifiedLeadDimensions(LeadPoint target, LeadPoint? source, IReadOnlyList<IDrawObject> contour, double tolerance)
        {
            if (target == null || source is not { IsModified: true })
            {
                return;
            }

            target.IsLeadInAsArcSelected = source.IsLeadInAsArcSelected;
            target.IsLeadOutAsArcSelected = source.IsLeadOutAsArcSelected;
            LineParameter? tangent = null;
            if (source.LeadInObject?.ShapeParam is LineParameter || source.LeadOutObject?.ShapeParam is LineParameter)
            {
                tangent = FindLeadTangent(contour, source.LiloPointOnShape, tolerance);
            }

            switch (source.LeadInObject?.ShapeParam)
            {
                case LineParameter line:
                    target.LeadInLength = line.Length;
                    if (tangent != null)
                    {
                        target.LeadInAngle = tangent.Angle - line.Angle;
                    }
                    break;
                case ArcParameter arc:
                    target.LeadInRadius = arc.Radius;
                    target.LeadInLength = ArcHelper.GetArcLenght(arc);
                    break;
                default:
                    break;
            }

            switch (source.LeadOutObject?.ShapeParam)
            {
                case LineParameter line:
                    target.LeadOutLength = line.Length;
                    if (tangent != null)
                    {
                        target.LeadOutAngle = -tangent.Angle + line.Angle;
                    }
                    break;
                case ArcParameter arc:
                    target.LeadOutRadius = arc.Radius;
                    target.LeadOutLength = ArcHelper.GetArcLenght(arc);
                    break;
                default:
                    break;
            }
        }

        private static LineParameter? FindLeadTangent(IReadOnlyList<IDrawObject> contour, UnitPoint attachment, double tolerance)
        {
            foreach (IDrawObject edge in contour)
            {
                UnitPoint[] points = edge.GetPolylinePoints(isAllPoints: true);
                for (int index = 1; index < points.Length; index++)
                {
                    if (LineHelper.IsFloatingPointInLine(points[index - 1], points[index], attachment, tolerance))
                    {
                        return edge.ShapeParam as LineParameter;
                    }
                }
            }

            return null;
        }

        internal static List<List<IDrawObject>> MergeShapeGroups(List<List<IDrawObject>> firstDrawObjects)
        {
            if (firstDrawObjects.Count != 0)
            {
                List<List<IDrawObject>> secondDrawObjects = [];
                List<List<IDrawObject>> drawObjects = [];
                firstDrawObjects.ForEach(otherDrawObjects =>
                {
                    drawObjects.Add(otherDrawObjects.CloneWithSameId());
                });
                secondDrawObjects = ShapeHelper.ChainSegmentGroups(firstDrawObjects, secondDrawObjects, useFirstStart: false, useSecondStart: true, CommonConstants.MeetTolerance);
                if (secondDrawObjects != null && secondDrawObjects.Count != 0)
                {
                    if (secondDrawObjects.Count == drawObjects.Count)
                    {
                        firstDrawObjects = secondDrawObjects;
                        return firstDrawObjects;
                    }
                    if (secondDrawObjects.Count < drawObjects.Count && firstDrawObjects.Count > 0)
                    {
                        firstDrawObjects.ForEach(item =>
                        {
                            secondDrawObjects.Add(item);
                        });
                        firstDrawObjects = secondDrawObjects;
                        return firstDrawObjects;
                    }
                    return firstDrawObjects;
                }
                firstDrawObjects = drawObjects;
                return firstDrawObjects;
            }
            return firstDrawObjects;
        }

        internal static bool HasLeadInPoint(LeadPoint leadPoint)
        {
            return leadPoint != null && !leadPoint.LeadInPoint.IsEmpty && !(leadPoint.LeadInPoint == UnitPoint.Empty);
        }

        internal static void SetPiercingHole(LeadPoint? leadPoint, double cuttingOffset)
        {
            if (leadPoint != null)
            {
                leadPoint.PiercingHoleCenterPoint = leadPoint.LeadInPoint;
                leadPoint.PiercingHoleRadius = GetPiercingHoleRadius(cuttingOffset);
            }
        }

        internal static void SetPiercingHoleForLead(LeadPoint? leadPoint, double cuttingOffset, bool isLaserMachine)
        {
            if (leadPoint != null)
            {
                SetPiercingHole(leadPoint, cuttingOffset);
                if (!leadPoint.IsOuterLead && isLaserMachine)
                {
                    leadPoint.PiercingHoleRadius = cuttingOffset / 2.0;
                }
            }
        }

        public static double GetPiercingHoleRadius(double num)
        {
            return 1.5 * num / 2.0;
        }

        internal static bool IsChildLeadContainer(LeadPoint leadPoint)
        {
            return leadPoint is BevelCloseShapeLeadPoint or LastCutCloseShapeLeadPoint or MicroJointCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint or AutoOrderedCommonCutCloseShapeLeadPoint;
        }

        internal static Tuple<bool, bool> ValidateNewCommonCutLead(AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint, AutoOrderedCommonCutLeadPoint? leadPoint, List<CAMShapeTool> camShapes, ref bool hasIntersection)
        {
            Tuple<bool, bool> result = Tuple.Create(item1: false, item2: true);
            if (autoOrderedCommonCutCloseShapeLeadPoint != null && leadPoint != null)
            {
                camShapes = [.. camShapes.Where(camShape => camShape.CommoncutGroupId != autoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CommoncutGroupId)];
                if (autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
                {
                    if (leadPoint.IsOuterLead)
                    {
                        CloseShapeTool? originalSideCloseShape = leadPoint.OriginalSideCloseShape;
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        originalSideCloseShape = RemoveLoopsFromContour(leadPoint, originalSideCloseShape);
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        List<AutoOrderedCommonCutLeadPoint> autoOrderedCommonCutLeadPoints = [.. autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Where(autoOrderedCommonCutLeadPoint => !autoOrderedCommonCutLeadPoint.IsOuterLead)];
                        List<Tuple<LeadPoint, CloseShapeTool>>? pairs = PairCommonCutLeadsWithContours(autoOrderedCommonCutLeadPoints);
                        bool flag;
                        if (!(flag = IsCommonCutLeadClear(originalSideCloseShape, leadPoint, isOuterLead: true, !originalSideCloseShape.IsOuterShape, isLeadOutSelected: false)))
                        {
                            flag = IsLeadIntersectingAnyContour(pairs, leadPoint, isOuterLead: false, isLeadOutSelected: false);
                        }
                        if (flag && !(flag = IsCommonCutLeadClear(originalSideCloseShape, leadPoint, isOuterLead: true, !originalSideCloseShape.IsOuterShape, isLeadOutSelected: true)))
                        {
                            flag = IsLeadIntersectingAnyContour(pairs, leadPoint, isOuterLead: false, isLeadOutSelected: true);
                        }
                        if (!flag)
                        {
                            hasIntersection = true;
                            return Tuple.Create(item1: false, item2: true);
                        }
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                        {
                            hasIntersection = true;
                            return Tuple.Create(item1: true, item2: false);
                        }
                        return Tuple.Create(item1: true, item2: true);
                    }
                    CloseShapeTool? otherOriginalSideCloseShape = leadPoint.OriginalSideCloseShape;
                    if (otherOriginalSideCloseShape == null)
                    {
                        return result;
                    }
                    bool isCommonCutLeadClear;
                    if (isCommonCutLeadClear = IsCommonCutLeadClear(otherOriginalSideCloseShape, leadPoint, isOuterLead: false, !otherOriginalSideCloseShape.IsOuterShape, isLeadOutSelected: false))
                    {
                        isCommonCutLeadClear = IsCommonCutLeadClear(otherOriginalSideCloseShape, leadPoint, isOuterLead: false, !otherOriginalSideCloseShape.IsOuterShape, isLeadOutSelected: true);
                    }
                    if (!isCommonCutLeadClear)
                    {
                        hasIntersection = true;
                        return Tuple.Create(item1: false, item2: true);
                    }
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                    {
                        hasIntersection = true;
                        return Tuple.Create(item1: true, item2: false);
                    }
                    return Tuple.Create(item1: true, item2: true);
                }
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                {
                    hasIntersection = true;
                    return Tuple.Create(item1: true, item2: false);
                }
                return Tuple.Create(item1: true, item2: true);
            }
            return result;
        }

        internal static Tuple<bool, bool> ValidateEditedCommonCutLead(bool isLeadOutSelected, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, AutoOrderedCommonCutLeadPoint leadPoint, List<CAMShapeTool> camShapes, ref bool hasIntersection)
        {
            Tuple<bool, bool> result = Tuple.Create(item1: false, item2: true);
            if (autoOrderedCommonCutCloseShapeLeadPoint != null && leadPoint != null)
            {
                camShapes = [.. camShapes.Where(camShape => camShape.CommoncutGroupId != autoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CommoncutGroupId)];
                if (autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
                {
                    if (leadPoint.IsOuterLead)
                    {
                        CloseShapeTool? originalSideCloseShape = leadPoint.OriginalSideCloseShape;
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        originalSideCloseShape = RemoveLoopsFromContour(leadPoint, originalSideCloseShape);
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        List<AutoOrderedCommonCutLeadPoint> autoOrderedCommonCutLeadPoints = [.. autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Where(autoOrderedCommonCutLeadPoint => !autoOrderedCommonCutLeadPoint.IsOuterLead)];
                        List<Tuple<LeadPoint, CloseShapeTool>>? pairs = PairCommonCutLeadsWithContours(autoOrderedCommonCutLeadPoints);
                        bool flag;
                        if (!(flag = IsCommonCutLeadClear(originalSideCloseShape, leadPoint, isOuterLead: true, outerLead: false, isLeadOutSelected)))
                        {
                            flag = IsLeadIntersectingAnyContour(pairs, leadPoint, isOuterLead: false, isLeadOutSelected);
                        }
                        if (!flag)
                        {
                            hasIntersection = true;
                            return Tuple.Create(item1: false, item2: true);
                        }
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                        {
                            hasIntersection = true;
                            return Tuple.Create(item1: true, item2: false);
                        }
                        return Tuple.Create(item1: true, item2: true);
                    }
                    CloseShapeTool? otherOriginalSideCloseShape = leadPoint.OriginalSideCloseShape;
                    if (otherOriginalSideCloseShape == null)
                    {
                        return result;
                    }
                    bool intersectsShape = false;
                    bool item;
                    if (item = IsCommonCutLeadClear(otherOriginalSideCloseShape, leadPoint, isOuterLead: false, outerLead: true, isLeadOutSelected))
                    {
                        if (intersectsShape = LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                        {
                            hasIntersection = true;
                        }
                    }
                    else
                    {
                        hasIntersection = true;
                    }
                    return Tuple.Create(item, !intersectsShape);
                }
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                {
                    hasIntersection = true;
                    return Tuple.Create(item1: true, item2: false);
                }
                return Tuple.Create(item1: true, item2: true);
            }
            return result;
        }

        private static bool IsCommonCutLeadClear(CloseShapeTool closeShape, LeadPoint leadPoint, bool isOuterLead, bool outerLead, bool isLeadOutSelected)
        {
            double otherShapeLength = ShapeHelper.GetShapeLength(leadPoint.LeadInObject);
            double shapeLength = ShapeHelper.GetShapeLength(leadPoint.LeadOutObject);
            bool flag = true;
            if (otherShapeLength.EqualsInPrecision4(-1.0) || otherShapeLength.EqualsInPrecision4(0.0))
            {
                flag = false;
            }
            bool isClear = true;
            if (shapeLength.EqualsInPrecision4(-1.0) || shapeLength.EqualsInPrecision4(0.0))
            {
                isClear = false;
            }
            if (!isLeadOutSelected && !flag)
            {
                return true;
            }
            if (isLeadOutSelected && !isClear)
            {
                return true;
            }
            bool isLeadPointValid;
            if (outerLead)
            {
                if (flag && !isLeadOutSelected)
                {
                    if (!(isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadInPoint, isOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                    isLeadPointValid = true;
                }
                if (isClear && isLeadOutSelected && !(isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, isOuterLead)))
                {
                    return false;
                }
            }
            else
            {
                bool isPlainLead = leadPoint is not BevelCloseShapeLeadPoint && leadPoint is not BevelLeadPoint && leadPoint.DrawObjects.First().BevelOperationMode == CommonEnums.BevelOperationMode.Bevel;
                if (flag && !isPlainLead && !isLeadOutSelected)
                {
                    if (!(_ = closeShape.IsLeadPointValid(leadPoint.LeadInPoint, isOuterLead)))
                    {
                        return false;
                    }
                }
                else
                {
                }
                if (isClear && isLeadOutSelected && !(_ = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, isOuterLead)))
                {
                    return false;
                }
                isLeadPointValid = AreLeadPointsInsideSheet(leadPoint, (!isLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly);
            }
            if (!isLeadPointValid)
            {
                return false;
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShape.Clone();
            closeShapeTool.IsOuterShape = closeShape.IsOuterShape;
            return !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint, closeShapeTool, !isLeadOutSelected, isLeadOutSelected);
        }

        private static bool IsLeadIntersectingAnyContour(List<Tuple<LeadPoint, CloseShapeTool>>? pairs, LeadPoint leadPoint, bool isOuterLead, bool isLeadOutSelected)
        {
            if (pairs != null && pairs.Count != 0)
            {
                bool result = false;
                for (int i = 0; i < pairs.Count; i++)
                {
                    CloseShapeTool item = pairs[i].Item2;
                    if (item != null && (result = IsCommonCutLeadClear(item, leadPoint, isOuterLead, !item.IsOuterShape, isLeadOutSelected)))
                    {
                        break;
                    }
                }
                return result;
            }
            return false;
        }

        private static List<Tuple<LeadPoint, CloseShapeTool>>? PairCommonCutLeadsWithContours(List<AutoOrderedCommonCutLeadPoint> autoOrderedCommonCutLeadPoints)
        {
            if (autoOrderedCommonCutLeadPoints != null && autoOrderedCommonCutLeadPoints.Count != 0)
            {
                _ = new List<CloseShapeTool>();
                List<Tuple<LeadPoint, CloseShapeTool>> list = [];
                for (int i = 0; i < autoOrderedCommonCutLeadPoints.Count; i++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = autoOrderedCommonCutLeadPoints[i];
                    if (autoOrderedCommonCutLeadPoint != null && !autoOrderedCommonCutLeadPoint.IsOuterLead)
                    {
                        CloseShapeTool? closeShapeTool = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                        closeShapeTool ??= autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool;
                        if (closeShapeTool != null && !closeShapeTool.IsOuterShape)
                        {
                            list.Add(Tuple.Create((LeadPoint)autoOrderedCommonCutLeadPoint, closeShapeTool));
                        }
                    }
                }
                return list;
            }
            return null;
        }

        private static CloseShapeTool? RemoveLoopsFromContour(LeadPoint leadPoint, CloseShapeTool closeShape)
        {
            if (leadPoint != null && closeShape != null)
            {
                if (!LoopHelper.HasLoops(closeShape))
                {
                    return closeShape;
                }
                if (closeShape.Clone() is not CloseShapeTool closeShapeTool)
                {
                    return closeShape;
                }
                closeShapeTool.IsOuterShape = closeShape.IsOuterShape;
                List<LoopDetails> loopDetails = GetLoopDetails(closeShapeTool);
                if (loopDetails != null && loopDetails.Count != 0)
                {
                    UnitPoint liloPointOnShape = leadPoint.LiloPointOnShape;
                    UnitPoint unitPoint = leadPoint.LiloPointOnShape;
                    if (leadPoint.IsLiloPointOnShapeDifferent)
                    {
                        liloPointOnShape = leadPoint.LiPointOnShape;
                        unitPoint = leadPoint.LoPointOnShape;
                    }
                    for (int i = 0; i < loopDetails.Count; i++)
                    {
                        LoopDetails otherLoopDetails = loopDetails[i];
                        if (otherLoopDetails != null && (otherLoopDetails.MeetPoint.EqualsInPrecision4(liloPointOnShape) || otherLoopDetails.MeetPoint.EqualsInPrecision4(unitPoint)))
                        {
                            _ = LoopHelper.DeleteLoopsManually(BevelCuttingType.Side, closeShapeTool, otherLoopDetails.Loop);
                        }
                    }
                    return closeShapeTool;
                }
                return closeShape;
            }
            return closeShape;
        }

        internal static UnitPoint MapPointBetweenParts(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, UnitPoint otherSecondUnitPoint, UnitPoint firstUnitPoint, UnitPoint unitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, UnitPoint fourthUnitPoint, double num)
        {
            if (firstCamShape != null && secondCamShape != null)
            {
                UnitPoint result = UnitPoint.Empty;
                UnitPoint centerOfGravityPoint = secondCamShape.CenterOfGravityPoint;
                if (firstCamShape == secondCamShape)
                {
                    result = firstUnitPoint;
                }
                else if (secondCamShape.RotationAngle != 0.0)
                {
                    UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(firstUnitPoint, otherSecondUnitPoint, secondCamShape.RotationAngle - num);
                    result = centerOfGravityPoint + (rotatedPoint - otherSecondUnitPoint);
                }
                else
                {
                    switch (secondCamShape.Rotation)
                    {
                        case 0:
                        case 1:
                            result = centerOfGravityPoint + (unitPoint - otherSecondUnitPoint);
                            break;
                        case 2:
                            result = centerOfGravityPoint + (secondUnitPoint - otherSecondUnitPoint);
                            break;
                        case 3:
                            result = centerOfGravityPoint + (thirdUnitPoint - otherSecondUnitPoint);
                            break;
                        case 4:
                            result = centerOfGravityPoint + (fourthUnitPoint - otherSecondUnitPoint);
                            break;
                        default:
                            break;
                    }
                }
                return result;
            }
            return UnitPoint.Empty;
        }

        internal static UnitPoint MapPointBetweenContours(CloseShapeTool? firstCloseShape, CloseShapeTool? secondCloseShape, UnitPoint otherSecondUnitPoint, UnitPoint firstUnitPoint, UnitPoint unitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, UnitPoint fourthUnitPoint, double firstRotationAngle, double secondRotationAngle, int rotation)
        {
            if (firstCloseShape != null && secondCloseShape != null)
            {
                UnitPoint result = UnitPoint.Empty;
                UnitPoint centerOfGravityPoint = secondCloseShape.CenterOfGravityPoint;
                if (firstCloseShape == secondCloseShape)
                {
                    result = firstUnitPoint;
                }
                else if (secondRotationAngle != 0.0)
                {
                    UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(firstUnitPoint, otherSecondUnitPoint, secondRotationAngle - firstRotationAngle);
                    result = centerOfGravityPoint + (rotatedPoint - otherSecondUnitPoint);
                }
                else
                {
                    switch (rotation)
                    {
                        case 0:
                        case 1:
                            result = centerOfGravityPoint + (unitPoint - otherSecondUnitPoint);
                            break;
                        case 2:
                            result = centerOfGravityPoint + (secondUnitPoint - otherSecondUnitPoint);
                            break;
                        case 3:
                            result = centerOfGravityPoint + (thirdUnitPoint - otherSecondUnitPoint);
                            break;
                        case 4:
                            result = centerOfGravityPoint + (fourthUnitPoint - otherSecondUnitPoint);
                            break;
                        default:
                            break;
                    }
                }
                return result;
            }
            return UnitPoint.Empty;
        }

        internal static void KeepEditedMicroJointsOnly(LeadPoint firstLeadPoint, LeadPoint secondLeadPoint)
        {
            if (firstLeadPoint is not MicroJointCloseShapeLeadPoint original || secondLeadPoint is not MicroJointCloseShapeLeadPoint edited)
            {
                return;
            }

            HashSet<string> familyIds = [.. original.MicroJointLeadPoints.SelectMany(lead => lead.DrawObjects).Select(edge => edge.FamilyId)];
            _ = edited.MicroJointLeadPoints.RemoveAll(lead => lead.DrawObjects.Count == 0 || !familyIds.Contains(lead.DrawObjects[0].FamilyId));
        }

        private static List<LeadPoint> OrderPipeLeadPoints(List<LeadPoint> leadPoints)
        {
            if (!ApplicationInfo.IsPipeCAM())
            {
                return leadPoints;
            }
            if (leadPoints.IsNullOrEmpty())
            {
                return leadPoints;
            }
            List<LeadPoint> list = [];
            try
            {
                List<LeadPoint>? otherLeadPoints = SortLeadPointsByPosition(leadPoints);
                if (!otherLeadPoints.IsNullOrEmpty())
                {
                    LeadPoint? obj = null;
                    LeadPoint? leadPoint = null;
                    for (int i = 0; i < otherLeadPoints.Count; i++)
                    {
                        LeadPoint otherLeadPoint = otherLeadPoints[i];
                        if (otherLeadPoint is OriginLeadPoint)
                        {
                            continue;
                        }
                        if (otherLeadPoint is CutEdgeNotCutEdgeLeadPoint)
                        {
                            if (FindOverlappingLeadPoint(leadPoints, otherLeadPoint) is { } thirdLeadPoint)
                            {
                                if (thirdLeadPoint.Equals(obj))
                                {
                                    if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint parent
                                        && otherLeadPoint.Clone() is CutEdgeNotCutEdgeLeadPoint child)
                                    {
                                        parent.CutEdgeNotCutEdgeLeadPoints.Add(child);
                                    }
                                    continue;
                                }
                                obj = thirdLeadPoint;
                                if (thirdLeadPoint.Clone() is not CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                                {
                                    continue;
                                }
                                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Clear();
                                if (otherLeadPoint.Clone() is CutEdgeNotCutEdgeLeadPoint clonedLeadEdge)
                                {
                                    cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Add(clonedLeadEdge);
                                }
                                list.Add(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                                leadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint;
                            }
                        }
                        else if (otherLeadPoint is BevelLeadPoint)
                        {
                            if (FindOverlappingLeadPoint(leadPoints, otherLeadPoint) is { } fourthLeadPoint)
                            {
                                if (fourthLeadPoint.Equals(obj))
                                {
                                    if (leadPoint is BevelCloseShapeLeadPoint parent
                                            && otherLeadPoint.Clone() is BevelLeadPoint child)
                                    {
                                        parent.BevelLeadPoints.Add(child);
                                    }
                                    continue;
                                }
                                obj = fourthLeadPoint;
                                if (fourthLeadPoint.Clone() is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                                {
                                    continue;
                                }
                                bevelCloseShapeLeadPoint.BevelLeadPoints.Clear();
                                if (otherLeadPoint.Clone() is BevelLeadPoint clonedBevelLeadPoint)
                                {
                                    bevelCloseShapeLeadPoint.BevelLeadPoints.Add(clonedBevelLeadPoint);
                                }
                                list.Add(bevelCloseShapeLeadPoint);
                                leadPoint = bevelCloseShapeLeadPoint;
                            }
                        }
                        else if (otherLeadPoint is MarkingShapeLeadPoint)
                        {
                            LeadPoint? overlappingLeadPoint = FindOverlappingLeadPoint(leadPoints, otherLeadPoint);
                            overlappingLeadPoint ??= otherLeadPoint;
                            obj = overlappingLeadPoint;
                            if (overlappingLeadPoint.Clone() is MarkingShapeLeadPoint markingShapeLeadPoint)
                            {
                                list.Add(markingShapeLeadPoint);
                                leadPoint = markingShapeLeadPoint;
                            }
                        }
                        else
                        {
                            LeadPoint? otherOverlappingLeadPoint = FindOverlappingLeadPoint(leadPoints, otherLeadPoint);
                            otherOverlappingLeadPoint ??= otherLeadPoint;
                            obj = otherOverlappingLeadPoint;
                            if (otherOverlappingLeadPoint.Clone() is LeadPoint secondLeadPoint)
                            {
                                list.Add(secondLeadPoint);
                                leadPoint = secondLeadPoint;
                            }
                        }
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return leadPoints;
            }
            return list;
        }

        private static List<LeadPoint> SortLeadPointsByPosition(List<LeadPoint> leadPoints)
        {
            Dictionary<LeadPoint, RectangleLight> dictionary = [];
            for (int i = 0; i < leadPoints.Count; i++)
            {
                LeadPoint leadPoint = leadPoints[i];
                if (leadPoint is null or OriginLeadPoint)
                {
                    continue;
                }
                if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    if (leadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint || cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (CutEdgeNotCutEdgeLeadPoint otherCutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                    {
                        CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = otherCutEdgeNotCutEdgeLeadPoint;
                        if (cutEdgeNotCutEdgeLeadPoint != null)
                        {
                            RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(cutEdgeNotCutEdgeLeadPoint.DrawObjects);
                            if (!dictionary.ContainsKey(cutEdgeNotCutEdgeLeadPoint))
                            {
                                dictionary.Add(cutEdgeNotCutEdgeLeadPoint, boundingRectangleLight);
                            }
                        }
                    }
                }
                else if (leadPoint is BevelCloseShapeLeadPoint)
                {
                    if (leadPoint is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint || bevelCloseShapeLeadPoint.BevelLeadPoints.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (BevelLeadPoint otherBevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        BevelLeadPoint bevelLeadPoint = otherBevelLeadPoint;
                        if (bevelLeadPoint != null)
                        {
                            RectangleLight otherBoundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(bevelLeadPoint.DrawObjects);
                            if (!dictionary.ContainsKey(bevelLeadPoint))
                            {
                                dictionary.Add(bevelLeadPoint, otherBoundingRectangleLight);
                            }
                        }
                    }
                }
                else if (leadPoint is MarkingShapeLeadPoint)
                {
                    if (leadPoint is MarkingShapeLeadPoint markingShapeLeadPoint)
                    {
                        RectangleLight secondBoundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(markingShapeLeadPoint.DrawObjects);
                        if (!dictionary.ContainsKey(markingShapeLeadPoint))
                        {
                            dictionary.Add(markingShapeLeadPoint, secondBoundingRectangleLight);
                        }
                    }
                }
                else
                {
                    RectangleLight thirdBoundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(leadPoint.DrawObjects);
                    dictionary.Add(leadPoint, thirdBoundingRectangleLight);
                }
            }
            dictionary = (from otherEntry in dictionary
                          orderby otherEntry.Value.Right descending, otherEntry.Value.Top descending
                          select otherEntry).ToDictionary(entry => entry.Key, secondEntry => secondEntry.Value);
            return [.. dictionary.Select(thirdEntry => thirdEntry.Key)];
        }

        private static LeadPoint? FindOverlappingLeadPoint(List<LeadPoint> leadPoints, LeadPoint otherLeadPoint)
        {
            int num = 0;
            LeadPoint leadPoint;
            while (true)
            {
                if (num < leadPoints.Count)
                {
                    leadPoint = leadPoints[num];
                    if (leadPoint is not OriginLeadPoint)
                    {
                        if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint && !cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.IsNullOrEmpty() && cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Contains(otherLeadPoint))
                            {
                                return leadPoint;
                            }
                        }
                        else if (leadPoint is BevelCloseShapeLeadPoint)
                        {
                            if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint && !bevelCloseShapeLeadPoint.BevelLeadPoints.IsNullOrEmpty() && bevelCloseShapeLeadPoint.BevelLeadPoints.Contains(otherLeadPoint))
                            {
                                return leadPoint;
                            }
                        }
                        else if (leadPoint is MarkingShapeLeadPoint)
                        {
                            if (leadPoint is MarkingShapeLeadPoint markingShapeLeadPoint && markingShapeLeadPoint.Equals(otherLeadPoint))
                            {
                                return leadPoint;
                            }
                        }
                        else if (otherLeadPoint == leadPoint)
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return leadPoint;
        }

        internal static bool TryAddLeadPointAt(IDrawObject drawObject, CAMShapeTool camShape, UnitPoint unitPoint, CamCanvas camCanvas, bool isInside)
        {
            double num = camCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            _ = configuration.BevelSetting.BevelCuttingSequence;
            ToolPath toolPath = camCanvas.ToolPath;
            LeadPointValidityInput leadPointValidityInput = new(checkIntersection: true);
            int toolPathCount = toolPath.Count;
            List<CAMShapeTool> camShapes = [.. from cAMShapeTool in camCanvas.GetCurrentCamShapes()
                                        where cAMShapeTool.UniqueID != camShape.UniqueID
                                        select cAMShapeTool];
            LeadPoint? leadPoint = CreateManualLeadPoint(drawObject, camShape, unitPoint, toolPath, out toolPathCount, num, isInside, camShapes, configuration, leadPointValidityInput);
            if (leadPoint == null)
            {
                return false;
            }
            if (!AreLeadPointsInsideSheet(leadPoint))
            {
                return false;
            }
            leadPoint.FlyCutData = new FlyCutData
            {
                HasLeadGeneratedByFlyCut = true
            };
            if (leadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                return false;
            }
            for (int index = 0; index < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; index++)
            {
                CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[index];
                cutEdgeNotCutEdgeLeadPoint.FlyCutData = new FlyCutData
                {
                    HasLeadGeneratedByFlyCut = true
                };
            }
            if (toolPathCount >= toolPath.Count)
            {
                toolPath.Add(leadPoint);
            }
            return true;
        }

    }
}
