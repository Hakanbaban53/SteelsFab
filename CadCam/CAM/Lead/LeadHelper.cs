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
using System.Runtime.CompilerServices;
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

        [field: CompilerGenerated]
        private static bool MLeadWillDistortShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static double MaterialThickness
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static CamCanvas? MCamCanvas
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
                int int_0 = camCanvas.StockSheetId;
                if (int_0 < 0)
                {
                    result = Convert.ToDouble(MaterialThicknessRecord.FetchThicknessByMaterialThicknessID(camCanvas.ConfigurationSettings.MaterialThicknessId), CultureInfo.CurrentCulture);
                }
                else
                {
                    StockSheetInfo? stockSheetInfo = StockManager.Current.StockSheetInfos.FirstOrDefault(stockSheetInfo_0 => stockSheetInfo_0.StockSheetInfoId == int_0);
                    if (stockSheetInfo == null)
                    {
                        return result;
                    }
                    result = stockSheetInfo.MaterialThickness;
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError("Error in Fatching Material Thickness", exception_);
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
            LeadSheetCheckState.bool_0 = true;
            LeadSheetCheckState.bool_1 = false;
            LeadSheetCheckState.bool_2 = false;
        }

        private static void InitializeLeadOnPartIntersectionValidationParameters(CamCanvas camCanvas)
        {
            MCamCanvas = camCanvas;
            LeadSheetCheckState.bool_0 = true;
            LeadSheetCheckState.bool_1 = false;
            LeadSheetCheckState.bool_2 = false;
            LeadPartCheckState.bool_3 = false;
        }

        public static void SetLeadValidationParameters(bool continueToolPathGeneration = true, bool decisionTaken = false)
        {
            MaterialThickness = GetMaterialThickness();
            SetLeadOutOfSheetValidationParameters(continueToolPathGeneration, decisionTaken);
            SetLeadOnPartIntersectionValidationParameters(continueToolPathGeneration, decisionTaken);
        }

        private static void SetLeadOutOfSheetValidationParameters(bool continueToolPathGeneration = true, bool decisionTaken = false)
        {
            if (!LeadSheetCheckState.bool_2)
            {
                LeadSheetCheckState.bool_0 = continueToolPathGeneration;
                LeadSheetCheckState.bool_1 = decisionTaken;
            }
        }

        public static void SetLeadOnPartIntersectionValidationParameters(bool continueToolPathGeneration = true, bool decisionTaken = false)
        {
            if (!LeadSheetCheckState.bool_2)
            {
                LeadSheetCheckState.bool_0 = continueToolPathGeneration;
                LeadSheetCheckState.bool_1 = decisionTaken;
            }
        }

        public static bool CheckLeadPointInsideCanvasForModifyLead(LeadPoint leadPoint0, CommonEnums.CheckLeadPointValidation checkLeadPointValidation0 = CommonEnums.CheckLeadPointValidation.Both)
        {
            return AreLeadPointsInsideSheet(leadPoint0, checkLeadPointValidation0);
        }

        internal static bool AreLeadPointsInsideSheet(LeadPoint? leadPoint_0, CommonEnums.CheckLeadPointValidation checkLeadPointValidation_0 = CommonEnums.CheckLeadPointValidation.Both)
        {
            if (leadPoint_0 == null)
            {
                return false;
            }
            List<LeadPoint> list_ = leadPoint_0.Export();
            return AreAllLeadPointsInsideSheet(list_, checkLeadPointValidation_0);
        }

        private static bool AreAllLeadPointsInsideSheet(List<LeadPoint>? list_0, CommonEnums.CheckLeadPointValidation checkLeadPointValidation_0)
        {
            CamCanvas? camCanvas = MCamCanvas;
            if (list_0 is null || camCanvas is null)
            {
                return false;
            }
            if (camCanvas.ConfigurationSettings.AllowLeadOutsideSheet)
            {
                return true;
            }
            foreach (LeadPoint item in list_0)
            {
                if (!LeadValidationHelper.CheckLeadPointInsideCanvas(item, camCanvas, checkLeadPointValidation_0))
                {
                    return LeadSheetCheckState.bool_1 ? LeadSheetCheckState.bool_0 : ConfirmLeadOutsideSheet(camCanvas);
                }
            }
            return true;
        }

        private static bool ConfirmLeadOutsideSheet(CamCanvas camCanvas)
        {
            bool confirmed = Common.ShowMessage(camCanvas.GetUIMessage("LEAD_IN_POINT_OR_LEAD_OUT_POINT_OUTSIDE_OF_CANVAS"),
                camCanvas.GetUIMessage("Warning"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == MessageBoxResult.Yes;
            LeadSheetCheckState.bool_0 = LeadSheetCheckState.bool_2 = confirmed;
            LeadSheetCheckState.bool_1 = true;
            return confirmed;
        }

        internal static void SetLeadDistortionWarning(bool bool_2, bool bool_3 = false)
        {
            if (!MLeadWillDistortShapes || bool_3)
            {
                MLeadWillDistortShapes = bool_2;
            }
        }

        internal static void ShowLeadDistortionWarning(CommonCanvas? wpfcommonCanvas_0 = null)
        {
            if (MLeadWillDistortShapes)
            {
                MLeadWillDistortShapes = false;
                Avalonia.Controls.Window? window = null;
                if (wpfcommonCanvas_0 != null)
                {
                    window = wpfcommonCanvas_0.GetOwnerWindow();
                }
                string? uIMessage = CustomResourceManager.GetUIMessage("Warning");
                string string_ = string.Format(CultureInfo.CurrentCulture, "{0}{1}{2}", CustomResourceManager.GetUIMessage("LEAD_IN_LEAD_OUT_WILL_DISTORT_SHAPES"), Environment.NewLine, CustomResourceManager.GetUIMessage("EDIT_LEAD_IN_LEAD_OUT_MANUALLY"));
                _ = window == null
                    ? Common.ShowMessage(string_, uIMessage, MessageBoxButtons.Ok, MessageBoxIcon.Warning)
                    : DialogHelper.ShowMessage(window, string_, uIMessage, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
            }
        }

        public static bool SetLeadPointManuallyAsPerSequence(IDrawObject idrawObject0, CAMShapeTool camshapeTool0, UnitPoint unitPoint0, CamCanvas wpfcamCanvas1, bool bool2, bool bool3 = true)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            ArgumentNullException.ThrowIfNull(wpfcamCanvas1);
            double num = wpfcamCanvas1.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            List<BevelCuttingType> bevelCuttingSequence = configuration.BevelSetting.BevelCuttingSequence;
            ToolPath toolPath = wpfcamCanvas1.ToolPath;
            LeadPointValidityInput leadPointValidityInput = new(bool3);
            _ = new List<LeadPoint>();
            int num2 = toolPath.FindLeadPointIndex(idrawObject0, unitPoint0);
            int num3 = -1;
            int num4 = -1;
            LeadPoint? leadPoint = null;
            LeadPoint? leadPoint2 = null;
            LeadPoint? leadPoint3 = null;
            LeadPoint? leadPoint4 = null;
            LeadPoint? leadPoint5 = null;
            LeadPoint? leadPoint6 = null;
            LeadPoint? leadPoint7 = null;
            CloseShapeTool? closeShapeTool = null;
            bool flag = true;
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5 = idrawObject0 is CloseShapeTool && idrawObject0.OperationMode.Mode != CommonEnums.EOperationMode.Marking && idrawObject0.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape;
            if (flag5 && idrawObject0 is CloseShapeTool validCloseShape)
            {
                closeShapeTool = validCloseShape;
                flag3 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Top);
                flag4 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom);
                if (flag3 && closeShapeTool.TopBevelCloseShape is { } topBevelCloseShape)
                {
                    num3 = toolPath.FindLeadPointIndexByCloseShapeID(topBevelCloseShape.Id, BevelCuttingType.Top);
                }
                if (flag4 && closeShapeTool.BottomBevelCloseShape is { } bottomBevelCloseShape)
                {
                    num4 = toolPath.FindLeadPointIndexByCloseShapeID(bottomBevelCloseShape.Id, BevelCuttingType.Bottom);
                }
                if (flag3 || flag4)
                {
                    flag = HasVaryingBevelSideHeight(closeShapeTool);
                }
                if (flag && closeShapeTool.IsOuterShape)
                {
                    flag2 = LeadPoint.HasSideAndBevelTransition(closeShapeTool);
                }
            }
            if (num3 != -1)
            {
                leadPoint4 = toolPath[num3];
            }
            if (num2 != -1)
            {
                leadPoint = toolPath[num2];
            }
            if (num4 != -1)
            {
                leadPoint6 = toolPath[num4];
            }
            List<CAMShapeTool> list = [.. from cAMShapeTool in wpfcamCanvas1.GetCurrentCamShapes()
                                       where cAMShapeTool.UniqueID != camshapeTool0.UniqueID
                                       select cAMShapeTool];
            int int_ = toolPath.Count;
            if (flag)
            {
                if (leadPoint == null)
                {
                    leadPoint2 = CreateManualLeadPoint(idrawObject0, camshapeTool0, unitPoint0, toolPath, out int_, num, bool2, list, configuration, leadPointValidityInput);
                    if (leadPoint2 == null)
                    {
                        return false;
                    }
                    if (!AreLeadPointsInsideSheet(leadPoint2))
                    {
                        return false;
                    }
                }
                else
                {
                    leadPoint3 = CreateMovedLeadPoint(leadPoint, camshapeTool0, unitPoint0, toolPath, num, bool2, list, leadPointValidityInput);
                    if (leadPoint3 == null)
                    {
                        return false;
                    }
                    if (!AreLeadPointsInsideSheet(leadPoint3))
                    {
                        return false;
                    }
                }
            }
            if (!flag)
            {
                bool flag6 = false;
                bool flag7 = false;
                if (flag3 && leadPoint4 == null)
                {
                    flag6 = true;
                }
                if (flag4 && leadPoint6 == null)
                {
                    flag7 = true;
                }
                if (!flag6 && !flag7)
                {
                    return false;
                }
            }
            if (flag5 && (flag3 || flag4) && closeShapeTool is { } activeCloseShape)
            {
                bevelCuttingSequence = CloseShapeCuttingSequence.GetBevelCuttingSequence(activeCloseShape.CloseShapeCuttingSequence);
                NewLeadPointInput newLeadPointInput = new(activeCloseShape, camshapeTool0, list, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configuration)
                {
                    BevelCutProcess = BevelCutProcessType.OnePiercing
                };
                if (flag3 && leadPoint4 == null)
                {
                    leadPoint5 = CreateTopBevelLeadPoint(newLeadPointInput, activeCloseShape);
                    if (leadPoint5 == null && !flag2)
                    {
                        return false;
                    }
                    if (!AreLeadPointsInsideSheet(leadPoint5))
                    {
                        return false;
                    }
                }
                if (flag4 && leadPoint6 == null)
                {
                    leadPoint7 = CreateBottomBevelLeadPoint(newLeadPointInput, activeCloseShape);
                    if (leadPoint7 == null && !flag2)
                    {
                        return false;
                    }
                    if (!AreLeadPointsInsideSheet(leadPoint7))
                    {
                        return false;
                    }
                }
            }
            bool flag8 = false;
            if (ApplicationInfo.IsPipeCAM() && closeShapeTool is { } activePipeShape)
            {
                bool flag9 = false;
                if ((flag = HasVaryingBevelSideHeight(activePipeShape)) && BevelShapeHelper.IsBevelAppliedOnEdges(activePipeShape))
                {
                    flag9 = LeadPoint.HasSideAndBevelTransition(activePipeShape);
                }
                if (flag9)
                {
                    flag8 = true;
                    List<IDrawObject> drawingObjects = activePipeShape.CloseShapeParam.DrawingObjects;
                    for (int num5 = 0; num5 < drawingObjects.Count; num5++)
                    {
                        IDrawObject drawObject = drawingObjects[num5];
                        if (drawObject != null && drawObject.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                        {
                            flag8 = false;
                            break;
                        }
                    }
                }
            }
            List<LeadPoint> list2 = [];
            foreach (BevelCuttingType item in bevelCuttingSequence)
            {
                switch (item)
                {
                    case BevelCuttingType.Side:
                        if (leadPoint2 != null)
                        {
                            list2.Add(leadPoint2);
                        }
                        break;
                    case BevelCuttingType.Top:
                        if (leadPoint5 != null && !flag8)
                        {
                            list2.Add(leadPoint5);
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if (leadPoint7 != null)
                        {
                            list2.Add(leadPoint7);
                        }
                        break;
                    default:
                        break;
                }
            }
            if (int_ >= toolPath.Count)
            {
                toolPath.AddRange(list2);
            }
            else
            {
                list2.Reverse();
                foreach (LeadPoint item2 in list2)
                {
                    toolPath.Insert(int_, item2);
                }
            }
            if (leadPoint3 != null)
            {
                toolPath[num2] = leadPoint3;
            }
            return true;
        }

        internal static LeadPoint? CreateMovedLeadPoint(LeadPoint leadPoint_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0, double double_1, bool bool_2, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject originalDrawObject = leadPoint_0.RequireOriginalDrawObject();
            _ = toolPath_0.IndexOf(leadPoint_0);
            UpdateLeadPointInput updateLeadPointInput = new(originalDrawObject, camshapeTool_0, list_0, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, leadPoint_0, unitPoint_0, configuration)
            {
                BevelType = leadPoint_0.Type
            };
            if (leadPoint_0 is CommonCutLeadPoint)
            {
                if (leadPoint_0 is ManualCommonCutLeadPoint)
                {
                    if (originalDrawObject is not PolyLineTool polyLineTool_0)
                    {
                        return null;
                    }
                    UnitPoint unitPoint_1 = polyLineTool_0.PolyLineParam.Points.First();
                    UnitPoint unitPoint_2 = polyLineTool_0.PolyLineParam.Points.Last();
                    bool flag = PointHelper.Distance(unitPoint_1, unitPoint_0) > PointHelper.Distance(unitPoint_2, unitPoint_0);
                    int num = camshapeTool_0.CAMShapeParam.CommonCutObjects.FindLastIndex(idrawObject_0 => idrawObject_0.Id.Equals(polyLineTool_0.Id, StringComparison.Ordinal));
                    if (num < 0)
                    {
                        if (MCamCanvas is not { } camCanvas)
                        {
                            return null;
                        }
                        num = camshapeTool_0.CAMShapeParam.CommonCutObjects.FindLastIndex(idrawObject_0 => idrawObject_0.PointInObject(camCanvas, unitPoint_0));
                    }
                    if (num < 0)
                    {
                        return null;
                    }
                    _ = leadPoint_0.RequireCamShape().CAMShapeParam.CommonCutObjects[num];
                    LeadPoint? leadPoint = LeadPointFactory.RecreateManualCommonCutLead(updateLeadPointInput, flag);
                    if (leadPoint != null)
                    {
                        return leadPoint;
                    }
                }
                else if (leadPoint_0 is AutoCommonCutLeadPoint)
                {
                    return null;
                }
                return null;
            }
            if (leadPoint_0 is AutoOrderedCommonCutLeadPoint)
            {
                return null;
            }
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                return null;
            }
            if (leadPoint_0 is OpenShapeLeadPoint)
            {
                LeadPoint? leadPoint2 = LeadPointFactory.RecreateOpenShapeLead(updateLeadPointInput);
                return leadPoint2 is null || leadPoint_0.LiloPointOnShape.IsEqual(leadPoint2.LiloPointOnShape) ? null : leadPoint2;
            }
            if (leadPoint_0 is MarkingShapeLeadPoint)
            {
                LeadPoint? leadPoint3 = LeadPointFactory.RecreateMarkingShapeLead(updateLeadPointInput);
                return leadPoint3 is null || leadPoint_0.LiloPointOnShape.IsEqual(leadPoint3.LiloPointOnShape) ? null : leadPoint3;
            }
            return leadPoint_0 is MicroJointCloseShapeLeadPoint
                ? null
                : leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint
                ? null
                : LeadPointFactory.RecreateCloseShapeLeadAtAngle(updateLeadPointInput, double_1, bool_2);
        }

        internal static bool TryMoveLeadPoint(CamCanvas wpfcamCanvas_1, LeadPoint leadPoint_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0, double double_1, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (IsSliceCutLeadPoint(leadPoint_0))
            {
                return TryMoveSliceCutLeadPoint(wpfcamCanvas_1, leadPoint_0, unitPoint_0, toolPath_0, double_1, list_0, leadPointValidityInput_0);
            }
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> ienumerable_ = [.. list_0.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && !CutEdgeNotCutEdgeHelper.HasModes(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))];
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(ienumerable_);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camshapeTool_0);
                CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                _ = LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput = new(null, shapesInCuttingOrder.First(), null, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configuration);
                List<List<LeadPoint>> list = [];
                Dictionary<int, int> dictionary = [];
                for (int num = 0; num < shapesInCuttingOrder.Count; num++)
                {
                    CAMShapeTool camshapeTool_1 = shapesInCuttingOrder[num];
                    newLeadPointInput.TargetCamShape = camshapeTool_1;
                    newLeadPointInput.NestedShapes = list_0;
                    CloseShapeTool idrawObject_ = (CloseShapeTool)(newLeadPointInput.TargetShape = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer());
                    LeadPoint? leadPoint = null;
                    if (num == 0)
                    {
                        leadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLeadAt(newLeadPointInput, unitPoint_0);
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
                    List<LeadPoint> list2 = [];
                    List<LeadPoint> list3 = [.. toolPath_0.Where(leadPoint2 => leadPoint2.CamShape == camshapeTool_1 && leadPoint2 is not AutoOrderedCommonCutCloseShapeLeadPoint)];
                    int int_0 = -1;
                    if (list3 != null && list3.Count > 0)
                    {
                        list2.AddRange(list3);
                        int_0 = toolPath_0.IndexOf(list3.First());
                        if (int_0 == -1)
                        {
                            continue;
                        }
                    }
                    else
                    {
                        LeadPoint? item = toolPath_0.FindLeadPoint(idrawObject_);
                        if (item is null)
                        {
                            continue;
                        }
                        int_0 = toolPath_0.IndexOf(item);
                        if (int_0 == -1)
                        {
                            continue;
                        }
                    }
                    list2.Add(leadPoint);
                    list.Add(list2);
                    if (!dictionary.Any(keyValuePair_0 => keyValuePair_0.Key == int_0))
                    {
                        dictionary.Add(int_0, list2.Count);
                    }
                }
                List<KeyValuePair<int, int>> list4 = [.. dictionary.OrderBy(keyValuePair_0 => keyValuePair_0.Key)];
                bool isCommandBunchStarted;
                if (!(isCommandBunchStarted = wpfcamCanvas_1.DataModel.UndoRedoBuffer.IsCommandBunchStarted))
                {
                    wpfcamCanvas_1.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                }
                for (int num2 = list4.Count - 1; num2 > -1; num2--)
                {
                    int num3 = list4[num2].Key;
                    if (list4[num2].Value > 1)
                    {
                        num3 = num3 + list4[num2].Value - 1;
                    }
                    for (int num4 = 0; num4 < list4[num2].Value; num4++)
                    {
                        if (CheckIndexAccessible(num3, toolPath_0.Count))
                        {
                            toolPath_0.RemoveAt(num3);
                        }
                        num3--;
                    }
                }
                int num5 = -1;
                for (int num6 = 0; num6 < list4.Count; num6++)
                {
                    if (num6 == 0)
                    {
                        num5 = list4[num6].Key;
                    }
                    if (num5 >= toolPath_0.Count - 1)
                    {
                        toolPath_0.AddRange(list[num6]);
                    }
                    else
                    {
                        int num7 = num5;
                        for (int num8 = 0; num8 < list[num6].Count; num8++)
                        {
                            toolPath_0.Insert(num7, list[num6][num8]);
                            num7++;
                        }
                    }
                    num5 += list[num6].Count;
                }
                if (!isCommandBunchStarted)
                {
                    wpfcamCanvas_1.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                return true;
            }
            return true;
        }

        private static bool TryMoveMirroredLeadPoint(CamCanvas wpfcamCanvas_1, LeadPoint leadPoint_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0, double double_1, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (IsSliceCutLeadPoint(leadPoint_0))
            {
                return TryMoveMirroredSliceCutLeadPoint(wpfcamCanvas_1, leadPoint_0, camshapeTool_0, unitPoint_0, toolPath_0, double_1, list_0, leadPointValidityInput_0);
            }
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> ienumerable_ = [.. list_0.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && !CutEdgeNotCutEdgeHelper.HasModes(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))];
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(ienumerable_);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camshapeTool_0);
                CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                _ = LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput = new(null, shapesInCuttingOrder.First(), null, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configuration);
                List<List<LeadPoint>> list = [];
                Dictionary<int, int> dictionary = [];
                for (int num = 0; num < shapesInCuttingOrder.Count; num++)
                {
                    CAMShapeTool camshapeTool_1 = shapesInCuttingOrder[num];
                    newLeadPointInput.TargetCamShape = camshapeTool_1;
                    newLeadPointInput.NestedShapes = list_0;
                    CloseShapeTool idrawObject_ = (CloseShapeTool)(newLeadPointInput.TargetShape = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer());
                    LeadPoint? leadPoint = null;
                    if (num == 0)
                    {
                        leadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLeadAt(newLeadPointInput, unitPoint_0);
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
                    List<LeadPoint> list2 = [];
                    List<LeadPoint> list3 = [.. toolPath_0.Where(leadPoint2 => leadPoint2.CamShape == camshapeTool_1 && leadPoint2 is not AutoOrderedCommonCutCloseShapeLeadPoint)];
                    int num2 = -1;
                    if (list3 != null && list3.Count > 0)
                    {
                        list2.AddRange(list3);
                        num2 = toolPath_0.IndexOf(list3.First());
                        if (num2 == -1)
                        {
                            continue;
                        }
                    }
                    else
                    {
                        LeadPoint? item = toolPath_0.FindLeadPoint(idrawObject_);
                        if (item is null)
                        {
                            continue;
                        }
                        num2 = toolPath_0.IndexOf(item);
                        if (num2 == -1)
                        {
                            continue;
                        }
                    }
                    list2.Add(leadPoint);
                    list.Add(list2);
                    dictionary.Add(num2, list2.Count);
                }
                List<KeyValuePair<int, int>> list4 = [.. dictionary.OrderBy(keyValuePair_0 => keyValuePair_0.Key)];
                bool isCommandBunchStarted;
                if (!(isCommandBunchStarted = wpfcamCanvas_1.DataModel.UndoRedoBuffer.IsCommandBunchStarted))
                {
                    wpfcamCanvas_1.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                }
                for (int num3 = list4.Count - 1; num3 > -1; num3--)
                {
                    int num4 = list4[num3].Key;
                    if (list4[num3].Value > 1)
                    {
                        num4 = num4 + list4[num3].Value - 1;
                    }
                    for (int num5 = 0; num5 < list4[num3].Value; num5++)
                    {
                        if (CheckIndexAccessible(num4, toolPath_0.Count))
                        {
                            toolPath_0.RemoveAt(num4);
                        }
                        num4--;
                    }
                }
                int num6 = -1;
                for (int num7 = 0; num7 < list4.Count; num7++)
                {
                    if (num7 == 0)
                    {
                        num6 = list4[num7].Key;
                    }
                    if (num6 >= toolPath_0.Count - 1)
                    {
                        toolPath_0.AddRange(list[num7]);
                    }
                    else
                    {
                        int num8 = num6;
                        for (int num9 = 0; num9 < list[num7].Count; num9++)
                        {
                            toolPath_0.Insert(num8, list[num7][num9]);
                            num8++;
                        }
                    }
                    num6 += list[num7].Count;
                }
                if (!isCommandBunchStarted)
                {
                    wpfcamCanvas_1.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                return true;
            }
            return true;
        }

        public static bool CheckIndexAccessible(int int0, int int1)
        {
            return int0 >= 0 && int0 < int1;
        }

        private static bool TryUpdateBevelLeadPoint(CamCanvas wpfcamCanvas_1, BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, double double_1, int int_0, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            IDrawObject originalDrawObject = bevelCloseShapeLeadPoint_0.RequireOriginalDrawObject();
            UpdateLeadPointInput updateLeadPointInput = new(originalDrawObject, camshapeTool_0, list_0, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, bevelCloseShapeLeadPoint_0, unitPoint_0, wpfcamCanvas_1.ConfigurationSettings)
            {
                BevelType = bevelCloseShapeLeadPoint_0.Type
            };
            UpdateLeadPointInput updateLeadPointInput_ = updateLeadPointInput;
            LeadPoint? leadPoint = LeadPointFactory.RecreateBevelCloseShapeLead(updateLeadPointInput_, double_1);
            if (leadPoint == null)
            {
                return false;
            }
            wpfcamCanvas_1.ToolPath[int_0] = leadPoint;
            return true;
        }

        internal static LeadPoint? CreateManualLeadPoint(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0, out int int_0, double double_1, bool bool_2, List<CAMShapeTool> list_0, Configuration configuration_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            int_0 = toolPath_0.Count;
            NewLeadPointManuallyInput newLeadPointManuallyInput = new(idrawObject_0, camshapeTool_0, list_0, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configuration_0, unitPoint_0);
            if (idrawObject_0 is not CloseShapeTool)
            {
                int num = camshapeTool_0.CAMShapeParam.CommonCutObjects.IndexOf(idrawObject_0);
                if (num == -1)
                {
                    return null;
                }
                if (CutEdgeNotCutEdgeHelper.HasModes(idrawObject_0 as CloseShapeTool))
                {
                    newLeadPointManuallyInput.OriginalSideCloseShape = idrawObject_0 as CloseShapeTool;
                    return LeadPointFactory.CreateCutEdgeNotCutEdgeCloseShapeLead(newLeadPointManuallyInput);
                }
                LeadPoint? leadPoint = LeadPointFactory.CreateManualCommonCutLead(newLeadPointManuallyInput);
                if (leadPoint != null)
                {
                    return leadPoint;
                }
            }
            else if (idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Marking && idrawObject_0 is CloseShapeTool)
            {
                LeadPoint? leadPoint2 = LeadPointFactory.CreateMarkingShapeLead(newLeadPointManuallyInput);
                if (leadPoint2 != null)
                {
                    return leadPoint2;
                }
            }
            else if (idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape && idrawObject_0 is CloseShapeTool)
            {
                LeadPoint? leadPoint3 = LeadPointFactory.CreateOpenShapeLead(newLeadPointManuallyInput);
                if (leadPoint3 != null)
                {
                    return leadPoint3;
                }
            }
            else if (idrawObject_0 is CloseShapeTool closeShapeTool)
            {
                if (CutEdgeNotCutEdgeHelper.HasModes(closeShapeTool) && !CutEdgeNotCutEdgeHelper.IsEntirelyCutEdge(closeShapeTool))
                {
                    newLeadPointManuallyInput.OriginalSideCloseShape = closeShapeTool;
                    return LeadPointFactory.CreateCutEdgeNotCutEdgeCloseShapeLead(newLeadPointManuallyInput);
                }
                if (HasMicroJoint(closeShapeTool))
                {
                    return LeadPointFactory.CreateManualMicroJointCloseShapeLead(newLeadPointManuallyInput, double_1, bool_2);
                }
                bool isOuterShape = closeShapeTool.IsOuterShape;
                int num2 = toolPath_0.FindIndex(leadPoint_0 => leadPoint_0.CamShape == camshapeTool_0 && leadPoint_0 is AutoCommonCutLeadPoint);
                if (isOuterShape && num2 > -1)
                {
                    IDrawObject targetShape = camshapeTool_0.CAMShapeParam.CommonCutObjects[0];
                    newLeadPointManuallyInput.TargetShape = targetShape;
                    LeadPoint? leadPoint4 = LeadPointFactory.CreateManualCommonCutLead(newLeadPointManuallyInput);
                    if (leadPoint4 != null)
                    {
                        toolPath_0[num2] = leadPoint4;
                        if (toolPath_0.Count > num2 + 1)
                        {
                            int_0 = num2 + 1;
                        }
                    }
                }
                if (isOuterShape && camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && IsSlicingCommoncut(configuration_0))
                {
                    int num3 = toolPath_0.FindIndex(leadPoint_0 => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint && leadPoint_0.RequireCamShape().CommoncutGroupId == camshapeTool_0.CommoncutGroupId);
                    if (num3 == -1)
                    {
                        newLeadPointManuallyInput.TargetShape = camshapeTool_0;
                        List<CAMShapeTool> source = [.. list_0.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId)];
                        List<CloseShapeTool> list = [.. source.Select(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer())];
                        list.Add(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                        return MCamCanvas is not { } camCanvas ? null : CreateCommonCutLeadPointForContours(newLeadPointManuallyInput, list, unitPoint_0, camCanvas);
                    }
                }
                LeadPoint? leadPoint5 = LeadPointFactory.CreateManualCloseShapeLead(newLeadPointManuallyInput, double_1, bool_2);
                if (leadPoint5 != null)
                {
                    return leadPoint5;
                }
            }
            return null;
        }

        private static T? CreateLeadPoint<T>(NewLeadPointInput newLeadPointInput_0) where T : LeadPoint
        {
            Type typeFromHandle = typeof(T);
            if (typeFromHandle == typeof(ManualCommonCutLeadPoint))
            {
                LeadPoint? leadPoint = LeadPointFactory.CreateManualCommonCutLead(newLeadPointInput_0);
                return leadPoint as T;
            }
            if (typeFromHandle == typeof(AutoOrderedCommonCutCloseShapeLeadPoint))
            {
                LeadPoint? leadPoint2 = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLead(newLeadPointInput_0);
                return leadPoint2 as T;
            }
            if (typeFromHandle == typeof(AutoCommonCutLeadPoint))
            {
                LeadPoint? leadPoint3 = LeadPointFactory.CreateAutoCommonCutLead(newLeadPointInput_0);
                return leadPoint3 as T;
            }
            if (typeFromHandle == typeof(GroupedCommonCutLeadPoint))
            {
                throw new NotImplementedException("Not Possible");
            }
            if (typeFromHandle == typeof(BevelCloseShapeLeadPoint))
            {
                LeadPoint? leadPoint4 = LeadPointFactory.CreateBevelCloseShapeLead(newLeadPointInput_0);
                return leadPoint4 as T;
            }
            if (typeFromHandle == typeof(LastCutCloseShapeLeadPoint))
            {
                LeadPoint? leadPoint5 = LeadPointFactory.CreateLastCutCloseShapeLead(newLeadPointInput_0);
                return leadPoint5 as T;
            }
            if (typeFromHandle == typeof(CutEdgeNotCutEdgeCloseShapeLeadPoint))
            {
                LeadPoint? leadPoint6 = LeadPointFactory.CreateCutEdgeNotCutEdgeCloseShapeLead(newLeadPointInput_0);
                return leadPoint6 as T;
            }
            if (typeFromHandle == typeof(InnerCloseShapeLeadPoint))
            {
                LeadPoint? leadPoint7 = LeadPointFactory.CreateInnerCloseShapeLead(newLeadPointInput_0);
                return leadPoint7 as T;
            }
            if (typeFromHandle == typeof(OuterCloseShapeLeadPoint))
            {
                LeadPoint? leadPoint8 = LeadPointFactory.CreateOuterCloseShapeLead(newLeadPointInput_0);
                return leadPoint8 as T;
            }
            if (typeFromHandle == typeof(MarkingShapeLeadPoint))
            {
                LeadPoint? leadPoint9 = LeadPointFactory.CreateMarkingShapeLead(newLeadPointInput_0);
                return leadPoint9 as T;
            }
            if (typeFromHandle == typeof(OpenShapeLeadPoint))
            {
                LeadPoint? leadPoint10 = LeadPointFactory.CreateOpenShapeLead(newLeadPointInput_0);
                return leadPoint10 as T;
            }
            if (typeFromHandle == typeof(RemnantLeadPoint))
            {
                LeadPoint? leadPoint11 = LeadPointFactory.CreateRemnantLead(newLeadPointInput_0);
                return leadPoint11 as T;
            }
            if (typeFromHandle == typeof(MicroJointCloseShapeLeadPoint))
            {
                LeadPoint? leadPoint12 = LeadPointFactory.CreateMicroJointCloseShapeLead(newLeadPointInput_0);
                return leadPoint12 as T;
            }
            return default;
        }

        public static bool SetLeadPointsForPartManually(CAMShapeTool camshapeTool0, UnitPoint unitPoint0, CamCanvas wpfcamCanvas1)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(camshapeTool0);
                camshapeTool0.UpdateMeasurements();
                ArgumentNullException.ThrowIfNull(wpfcamCanvas1);
                double hitWidth = wpfcamCanvas1.CoOrdinateSys.GetHitWidth();
                if (hitWidth > 3.0)
                {
                    hitWidth = 3.0;
                }
                ToolPath toolPath = wpfcamCanvas1.ToolPath;
                CloseShapeTool closedShapeOuterLayer = camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer();
                int num = toolPath.FindLeadPointIndex(closedShapeOuterLayer);
                if (num >= 0)
                {
                    _ = SetLeadPointManuallyAsPerSequence(closedShapeOuterLayer, camshapeTool0, unitPoint0, wpfcamCanvas1, !closedShapeOuterLayer.IsOuterShape);
                    return true;
                }
                List<CAMShapeTool> currentCamShapes = wpfcamCanvas1.GetCurrentCamShapes();
                List<CAMShapeTool> list = [camshapeTool0];
                List<CAMShapeTool> list2 = list;
                if (camshapeTool0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                {
                    List<CAMShapeTool> list3 = [.. currentCamShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camshapeTool0.CommoncutGroupId)];
                    if (list3 != null && list3.Count > 0)
                    {
                        list2.Clear();
                        list2.AddRange(list3);
                    }
                }
                List<LeadPoint>? list4 = GenerateToolPath(wpfcamCanvas1, list2, currentCamShapes);
                if (list4 == null)
                {
                    return false;
                }
                if (ApplicationInfo.IsPipeCAM())
                {
                    List<LeadPoint>? list5 = null;
                    if (wpfcamCanvas1.ConfigurationSettings.XAxisDirection == CommonEnums.AxisDirection.Positive && wpfcamCanvas1.ConfigurationSettings.YAxisDirection == CommonEnums.AxisDirection.Positive)
                    {
                        list5 = OrderPipeLeadPoints(list4);
                    }
                    else if (wpfcamCanvas1.ConfigurationSettings.XAxisDirection == CommonEnums.AxisDirection.Negetive && wpfcamCanvas1.ConfigurationSettings.YAxisDirection == CommonEnums.AxisDirection.Positive)
                    {
                        list5 = OrderPipeLeadPoints(list4);
                    }
                    if (!list5.IsNullOrEmpty())
                    {
                        SetBevelCAxisAngles(list5, wpfcamCanvas1.ConfigurationSettings.PipeCAxis);
                        list4 = list5;
                    }
                }
                toolPath.AddRange(list4);
                return true;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                _ = Common.ShowMessage(Localization.LocalizedText.GetRequired("Cam.ToolpathGenerationFailed"));
                ExceptionHelper.LogError(exception_);
                return false;
            }
        }

        public static void SetManualCuttingOrderWithIdenticalParts(IDrawObject idrawObject0, CAMShapeTool camshapeTool0, UnitPoint unitPoint0, CommonCanvas wpfcommonCanvas0, bool bool2)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            _ = wpfcommonCanvas0.CoOrdinateSys.GetHitWidth();
            Configuration configuration = Configuration.GetConfiguration();
            CamCanvas camCanvas = wpfcommonCanvas0 as CamCanvas
                ?? throw new ArgumentException("Cutting order requires a CAM canvas.", nameof(wpfcommonCanvas0));
            ToolPath toolPath = camCanvas.ToolPath;
            bool flag = idrawObject0 is not CloseShapeTool;
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            camshapeTool0.UpdateMeasurementsAndLocation();
            UnitPoint centerOfGravityPoint = camshapeTool0.CenterOfGravityPoint;
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint unitPoint2 = UnitPoint.Empty;
            UnitPoint unitPoint3 = UnitPoint.Empty;
            UnitPoint unitPoint4 = UnitPoint.Empty;
            double num = 0.0;
            if (camshapeTool0.RotationAngle != 0.0)
            {
                num = camshapeTool0.RotationAngle;
                unitPoint = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, (double)configuration.FirstRotation - num);
                unitPoint2 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, (double)configuration.SecondRotation - num);
                unitPoint3 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
                unitPoint4 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, (double)configuration.FourthRotation - num);
            }
            else
            {
                switch (camshapeTool0.Rotation)
                {
                    case 0:
                    case 1:
                        num = configuration.FirstRotation;
                        unitPoint = unitPoint0;
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                        unitPoint3 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                        unitPoint4 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                        break;
                    case 2:
                        num = configuration.SecondRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                        unitPoint2 = unitPoint0;
                        unitPoint3 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                        unitPoint4 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                        break;
                    case 3:
                        num = configuration.ThirdRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                        unitPoint3 = unitPoint0;
                        unitPoint4 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                        break;
                    case 4:
                        num = configuration.FourthRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                        unitPoint3 = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                        unitPoint4 = unitPoint0;
                        break;
                    default:
                        break;
                }
            }
            for (int i = 1; i < toolPath.Count && leadPointValidityInput.IsAllowedToContinue; i++)
            {
                LeadPoint leadPoint = toolPath[i];
                if (leadPoint is RemnantLeadPoint || leadPoint is BevelCloseShapeLeadPoint || leadPoint is BevelLeadPoint || leadPoint is LastCutCloseShapeLeadPoint || leadPoint is LastCutEdgeLeadPoint || (leadPoint.RequireCamShape().UniqueID != camshapeTool0.UniqueID && leadPoint.RequireCamShape().Id != camshapeTool0.Id && Convert.ToString(leadPoint.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camshapeTool0.Data, CultureInfo.CurrentCulture)))
                {
                    continue;
                }
                if (bool2)
                {
                    double double_ = leadPoint.RequireCamShape().RotationAngle % 360.0;
                    double double_2 = camshapeTool0.RotationAngle % 360.0;
                    if (!double_.EqualsInPrecision(double_2, 1.0))
                    {
                        continue;
                    }
                }
                LeadPoint leadPoint2 = leadPoint;
                ArgumentNullException.ThrowIfNull(idrawObject0);
                if (!(leadPoint2.RequireOriginalDrawObject().FamilyId == idrawObject0.FamilyId))
                {
                    continue;
                }
                int num2 = toolPath.FindLeadPointIndex(leadPoint2.RequireOriginalDrawObject());
                if (num2 == -1)
                {
                    continue;
                }
                leadPoint2.RequireCamShape().UpdateMeasurementsAndLocation();
                UnitPoint centerOfGravityPoint2 = leadPoint2.RequireCamShape().CenterOfGravityPoint;
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                if (camshapeTool0 == leadPoint2.CamShape)
                {
                    unitPoint_1 = unitPoint0;
                }
                else if (leadPoint2.RequireCamShape().RotationAngle != 0.0)
                {
                    UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint0, centerOfGravityPoint, leadPoint2.RequireCamShape().RotationAngle - num);
                    unitPoint_1 = centerOfGravityPoint2 + (rotatedPoint - centerOfGravityPoint);
                }
                else
                {
                    switch (leadPoint2.RequireCamShape().Rotation)
                    {
                        case 0:
                        case 1:
                            unitPoint_1 = centerOfGravityPoint2 + (unitPoint - centerOfGravityPoint);
                            break;
                        case 2:
                            unitPoint_1 = centerOfGravityPoint2 + (unitPoint2 - centerOfGravityPoint);
                            break;
                        case 3:
                            unitPoint_1 = centerOfGravityPoint2 + (unitPoint3 - centerOfGravityPoint);
                            break;
                        case 4:
                            unitPoint_1 = centerOfGravityPoint2 + (unitPoint4 - centerOfGravityPoint);
                            break;
                        default:
                            break;
                    }
                }
                if (flag && leadPoint2 is CommonCutLeadPoint)
                {
                    IDrawObject originalDrawObject = leadPoint2.RequireOriginalDrawObject();
                    _ = ApplyManualLeadMove(originalDrawObject, leadPoint2.RequireCamShape(), unitPoint_1, camCanvas, bool_2: false, leadPointValidityInput);
                }
                else if (leadPoint2 is CommonCutLeadPoint)
                {
                    _ = ApplyManualLeadMove(leadPoint2.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer(), leadPoint2.RequireCamShape(), unitPoint_1, camCanvas, bool_2: false, leadPointValidityInput);
                }
                else if (idrawObject0 is CloseShapeTool closeShape)
                {
                    bool bool_3 = idrawObject0 is not CloseShapeTool || !closeShape.IsOuterShape;
                    _ = ApplyManualLeadMove(leadPoint2.RequireOriginalDrawObject(), leadPoint2.RequireCamShape(), unitPoint_1, camCanvas, bool_3, leadPointValidityInput);
                }
            }
        }

        public static void SetAutoCommonCutCuttingOrder(ref CAMShapeTool camshapeTool0, CamCanvas wpfcamCanvas1)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            ArgumentNullException.ThrowIfNull(wpfcamCanvas1);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            Configuration configurationSettings = wpfcamCanvas1.ConfigurationSettings;
            NewLeadPointInput newLeadPointInput_ = new(null, camshapeTool0, [], leadPointValidityInput_, WarnLeadIntersectsWithNestedShapes, configurationSettings);
            if (Enumerable.Any(camshapeTool0.CAMShapeParam.CommonCutObjects, idrawObject_0 => idrawObject_0 is PolyLineTool))
            {
                for (int num = 0; num < camshapeTool0.CAMShapeParam.CommonCutObjects.Count; num++)
                {
                    if (camshapeTool0.CAMShapeParam.CommonCutObjects[num] is not PolyLineTool)
                    {
                        continue;
                    }
                    if (camshapeTool0.CAMShapeParam.CommonCutObjects[num] is not PolyLineTool polyLineTool)
                    {
                        continue;
                    }
                    List<LineTool> list = PolylineHelper.DividePolyLineToLines(polyLineTool);
                    camshapeTool0.CAMShapeParam.CommonCutObjects.RemoveAt(num);
                    list.Reverse();
                    foreach (LineTool item in list)
                    {
                        camshapeTool0.CAMShapeParam.CommonCutObjects.Insert(num, item);
                    }
                    num += list.Count - 1;
                }
            }
            CAMShapeTool shape = camshapeTool0;
            string? shapeData = shape.Data?.ToString();
            if (shapeData is not null && wpfcamCanvas1.PartsCollection.FirstOrDefault(ipartInfo_0 => ipartInfo_0 is CommonCutPartInfo && ipartInfo_0 is not ConnectedPartInfo && ipartInfo_0.Data?.ToString() == shapeData) is CommonCutPartInfo commonCutPartInfo)
            {
                if (commonCutPartInfo.Clone() is not CommonCutPartInfo commonCutPartInfoClone)
                {
                    return;
                }
                List<LeadPoint>? list2 = CommonCutLeadHelper.CreateLeads(camshapeTool0, commonCutPartInfoClone, newLeadPointInput_);
                if (list2 != null)
                {
                    wpfcamCanvas1.ToolPath.AddRange(list2);
                }
            }
        }

        public static void SetManualCommonCutCuttingOrder(CAMShapeTool camshapeTool0, UnitPoint unitPoint0, CamCanvas wpfcamCanvas1)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas1);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            string? shapeData = camshapeTool0.Data?.ToString();
            if (shapeData is null || wpfcamCanvas1.PartsCollection.FirstOrDefault(ipartInfo_0 => ipartInfo_0 is CommonCutPartInfo && ipartInfo_0.Data?.ToString() == shapeData) is not CommonCutPartInfo commonCutPartInfo)
            {
                return;
            }
            UnitPoint unitPoint_1 = unitPoint0;
            if (Enumerable.Any(camshapeTool0.CAMShapeParam.CommonCutObjects, drawObject => drawObject is PolyLineTool))
            {
                for (int num = 0; num < camshapeTool0.CAMShapeParam.CommonCutObjects.Count; num++)
                {
                    if (camshapeTool0.CAMShapeParam.CommonCutObjects[num] is not PolyLineTool)
                    {
                        continue;
                    }
                    if (camshapeTool0.CAMShapeParam.CommonCutObjects[num] is not PolyLineTool polyLineTool)
                    {
                        continue;
                    }
                    List<LineTool> list = PolylineHelper.DividePolyLineToLines(polyLineTool);
                    camshapeTool0.CAMShapeParam.CommonCutObjects.RemoveAt(num);
                    list.Reverse();
                    foreach (LineTool item in list)
                    {
                        camshapeTool0.CAMShapeParam.CommonCutObjects.Insert(num, item);
                    }
                    num += list.Count - 1;
                }
            }
            UnitPoint unitPoint = new(camshapeTool0.CurrentLocation.Location);
            if (camshapeTool0.RotationAngle != 0.0)
            {
                unitPoint0 = PointHelper.GetRotatedPoint(unitPoint0, camshapeTool0.CenterOfGravityPoint, 0.0 - camshapeTool0.RotationAngle);
                CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool0.Clone();
                cAMShapeTool.RotateShape(0.0 - camshapeTool0.RotationAngle, cAMShapeTool.CenterOfGravityPoint);
                unitPoint = new UnitPoint(cAMShapeTool.CurrentLocation.Location);
            }
            unitPoint0 -= unitPoint;
            List<CommonCutType> list2 = CommonCutLeadHelper.CloneWithParents(commonCutPartInfo.RequireCommonCutTypes());
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2.Select(commonCutType_0 => commonCutType_0.RequireModifiedShape()).ToList());
            UnitPoint unitPoint_2 = new UnitPoint(0.0, 0.0) - new UnitPoint(boundingRectangle.Location);
            if (!unitPoint_2.IsZero)
            {
                list2.ForEach(commonCutType_0 =>
                {
                    commonCutType_0.Move(unitPoint_2);
                });
            }
            List<UnitPoint>? list3 = CommonCutLeadHelper.FindMatchingPoints(list2, unitPoint0, wpfcamCanvas1.CoOrdinateSys.GetHitWidth());
            if (list3 == null)
            {
                return;
            }
            for (int num2 = 0; num2 < list3.Count; num2++)
            {
                list3[num2] += unitPoint;
            }
            for (int num3 = 0; num3 < list3.Count; num3++)
            {
                if (camshapeTool0.RotationAngle != 0.0)
                {
                    list3[num3] = PointHelper.GetRotatedPoint(list3[num3], camshapeTool0.CenterOfGravityPoint, camshapeTool0.RotationAngle);
                }
            }
            List<LeadPoint>? list4 = CreateLeadPointsAtPoints(list3, camshapeTool0, unitPoint_1, wpfcamCanvas1);
            if (list4 != null)
            {
                CommonCutLeadHelper.ReplaceLeads(wpfcamCanvas1.ToolPath, list4, camshapeTool0);
            }
        }

        private static List<LeadPoint>? CreateLeadPointsAtPoints(List<UnitPoint> list_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1)
        {
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            double hitWidth = wpfcamCanvas_1.CoOrdinateSys.GetHitWidth();
            ToolPath toolPath = wpfcamCanvas_1.ToolPath;
            _ = new List<CAMShapeTool>();
            List<LeadPoint> list = [];
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            List<CAMShapeTool> list2 = [.. from cAMShapeTool in wpfcamCanvas_1.GetCurrentCamShapes()
                                        where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                        select cAMShapeTool];
            int num = 0;
            while (true)
            {
                if (num < list_0.Count)
                {
                    UnitPoint unitPoint_1 = list_0[num];
                    ShapeFinder.ShapeHit? @class = ShapeFinder.FindOutlineHit(unitPoint_1, wpfcamCanvas_1);
                    if (@class != null)
                    {
                        IDrawObject iDrawObject_ = @class.IDrawObject_0;
                        LeadPoint? leadPoint = null;
                        if (iDrawObject_ is CloseShapeTool closeShapeTool)
                        {
                            bool flag = !closeShapeTool.IsOuterShape;
                            if (closeShapeTool.OperationMode.Mode == CommonEnums.EOperationMode.Cutting && !flag)
                            {
                                if (!closeShapeTool.IsPointOn(unitPoint_0, bool0: false, hitWidth))
                                {
                                    goto IL_01b6;
                                }
                                NewLeadPointManuallyInput newLeadPointManuallyInput_ = new(closeShapeTool, camshapeTool_0, list2, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configurationSettings, unitPoint_0);
                                LeadPoint? leadPoint2 = LeadPointFactory.CreateManualCloseShapeLead(newLeadPointManuallyInput_, hitWidth, bool_0: false);
                                if (leadPoint2 != null)
                                {
                                    list.Clear();
                                    leadPoint2.CommonCutGroupIndex = int.MaxValue;
                                    list.Add(leadPoint2);
                                    goto IL_01e5;
                                }
                            }
                            else
                            {
                                int int_ = -1;
                                leadPoint = CreateManualLeadPoint(closeShapeTool, camshapeTool_0, unitPoint_1, toolPath, out int_, hitWidth, flag, list2, configurationSettings, leadPointValidityInput);
                            }
                        }
                        else
                        {
                            if (iDrawObject_ is not LineTool lineTool_0)
                            {
                                throw new InvalidOperationException("Error in Lead");
                            }
                            if (list.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject == lineTool_0) > -1)
                            {
                                goto IL_01b6;
                            }
                            CloseShapeTool idrawObject_ = CloseShapeTool.CreateCloseShapeFromDrawObject(lineTool_0);
                            NewLeadPointInput newLeadPointInput_ = new(idrawObject_, camshapeTool_0, null, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configurationSettings);
                            leadPoint = LeadPointFactory.CreateGroupedCommonCutLead(newLeadPointInput_, iDrawObject_);
                        }
                        if (leadPoint == null)
                        {
                            break;
                        }
                        leadPoint.CommonCutGroupIndex = num;
                        list.Add(leadPoint);
                    }
                    goto IL_01b6;
                }
                goto IL_01e5;
            IL_01b6:
                num++;
                continue;
            IL_01e5:
                return list;
            }
            return null;
        }

        public static bool MoveLeadPointManually(IDrawObject? idrawObject0, CAMShapeTool camshapeTool0, UnitPoint unitPoint0, CamCanvas wpfcamCanvas1, bool bool2, ref bool bool3, ToolPath? toolPath0 = null)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            ArgumentNullException.ThrowIfNull(wpfcamCanvas1);
            LeadPointValidityInput leadPointValidityInput = new(bool3);
            bool result = ApplyManualLeadMove(idrawObject0, camshapeTool0, unitPoint0, wpfcamCanvas1, bool2, leadPointValidityInput, toolPath0);
            bool3 = leadPointValidityInput.IsCheckIntersectionWithOtherShapes;
            return result;
        }

        private static bool ApplyManualLeadMove(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1, bool bool_2, LeadPointValidityInput leadPointValidityInput_0, ToolPath? toolPath_0 = null)
        {
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            ToolPath toolPath = toolPath_0 ?? wpfcamCanvas_1.ToolPath;
            double num = wpfcamCanvas_1.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            int num2 = -1;
            LeadPoint? leadPoint = toolPath.FindLeadPoint(idrawObject_0);
            leadPoint ??= toolPath.FindSlicingLeadPoint(camshapeTool_0);
            if (leadPoint == null && idrawObject_0 is CloseShapeTool closeShapeTool3)
            {
                CloseShapeTool? closeShapeTool = closeShapeTool3;
                bool isOuterShape = closeShapeTool.IsOuterShape;
                int num3 = toolPath.FindIndex(leadPoint_0 => leadPoint_0.CamShape == camshapeTool_0 && leadPoint_0 is AutoCommonCutLeadPoint);
                if (!isOuterShape || num3 <= -1)
                {
                    return false;
                }
                leadPoint = toolPath[num3];
            }
            else if (leadPoint == null)
            {
                return false;
            }
            num2 = toolPath.IndexOf(leadPoint);
            List<CAMShapeTool> list = [.. from cAMShapeTool in wpfcamCanvas_1.GetCurrentCamShapes()
                                       where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                       select cAMShapeTool];
            if (num2 < 0)
            {
                LeadPoint? leadPoint2 = CreateManualLeadPoint(idrawObject_0, camshapeTool_0, unitPoint_0, toolPath, out int int_, num, bool_2, list, configurationSettings, leadPointValidityInput_0);
                if (leadPoint2 != null)
                {
                    if (!AreLeadPointsInsideSheet(leadPoint2))
                    {
                        return false;
                    }
                    toolPath.Insert(int_, leadPoint2);
                    return true;
                }
            }
            else
            {
                if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    try
                    {
                        AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = wpfcamCanvas_1;
                        return TryMoveLeadPoint(wpfcamCanvas_1, leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, list, leadPointValidityInput_0);
                    }
                    finally
                    {
                        AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = null;
                    }
                }
                if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint)
                {
                    LeadPoint? leadPoint3 = null;
                    LeadPoint? leadPoint4 = null;
                    LeadPoint? leadPoint5 = null;
                    List<LeadPoint> list2 = [];
                    NewLeadPointInput newLeadPointInput_ = new(null, camshapeTool_0, list, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configurationSettings);
                    List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
                    if (idrawObject_0 is CloseShapeTool closeShapeTool2)
                    {
                        bevelCuttingSequence = CloseShapeCuttingSequence.GetBevelCuttingSequence(closeShapeTool2.CloseShapeCuttingSequence);
                    }
                    foreach (BevelCuttingType item in bevelCuttingSequence)
                    {
                        switch (item)
                        {
                            case BevelCuttingType.Side:
                                if (HasVaryingBevelSideHeight(lastCutCloseShapeLeadPoint.OriginalSideCloseShape))
                                {
                                    leadPoint4 = CreateMovedLeadPoint(leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, bool_2, list, leadPointValidityInput_0);
                                    if (!AreLeadPointsInsideSheet(leadPoint4))
                                    {
                                        return false;
                                    }
                                    if (leadPoint4 != null)
                                    {
                                        list2.Add(leadPoint4);
                                    }
                                }
                                break;
                            case BevelCuttingType.Top:
                                if (leadPoint.OriginalDrawObject is not CloseShapeTool topCloseShape)
                                {
                                    break;
                                }
                                leadPoint3 = CreateTopBevelLeadPoint(newLeadPointInput_, topCloseShape);
                                if (leadPoint3 != null)
                                {
                                    if (!AreLeadPointsInsideSheet(leadPoint3))
                                    {
                                        return false;
                                    }
                                    list2.Add(leadPoint3);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (leadPoint.OriginalDrawObject is not CloseShapeTool bottomCloseShape)
                                {
                                    break;
                                }
                                leadPoint5 = CreateBottomBevelLeadPoint(newLeadPointInput_, bottomCloseShape);
                                if (leadPoint5 != null)
                                {
                                    if (!AreLeadPointsInsideSheet(leadPoint5))
                                    {
                                        return false;
                                    }
                                    list2.Add(leadPoint5);
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    if (list2 != null && list2.Count != 0)
                    {
                        if (CheckIndexAccessible(num2, toolPath.Count))
                        {
                            toolPath.RemoveAt(num2);
                        }
                        for (int num4 = 0; num4 < list2.Count; num4++)
                        {
                            if (num2 >= toolPath.Count)
                            {
                                toolPath.Add(list2[num4]);
                            }
                            else
                            {
                                toolPath.Insert(num2, list2[num4]);
                            }
                            num2++;
                        }
                        return true;
                    }
                    return false;
                }
                if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    return TryUpdateBevelLeadPoint(wpfcamCanvas_1, bevelCloseShapeLeadPoint, camshapeTool_0, unitPoint_0, num, num2, list, leadPointValidityInput_0);
                }
                LeadPoint? leadPoint6 = CreateMovedLeadPoint(leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, bool_2, list, leadPointValidityInput_0);
                if (leadPoint6 != null)
                {
                    if (!AreLeadPointsInsideSheet(leadPoint6))
                    {
                        return false;
                    }
                    toolPath[num2] = leadPoint6;
                    if (camshapeTool_0.CAMShapeParam.CommonCutObjects.Count > 0 && wpfcamCanvas_1.CurrentCommand is RepeatLeadOnIdenticalPartsCommand)
                    {
                        toolPath = CommonCutLeadHelper.PlaceMatchingLeads(camshapeTool_0, wpfcamCanvas_1, idrawObject_0 as CloseShapeTool, unitPoint_0, toolPath);
                    }
                    return true;
                }
            }
            return false;
        }

        public static void MoveLeadPoint(LeadPoint? leadPoint0, UnitPoint unitPoint0)
        {
            _ = (leadPoint0?.Move(unitPoint0));
        }

        public static bool RotateLeadPoint(LeadPoint? leadPoint0, double double1, UnitPoint unitPoint0)
        {
            return leadPoint0?.Rotate(double1, unitPoint0) ?? false;
        }

        public static IReadOnlyList<LeadPoint> GetLeadPointsForExport(ToolPath toolPath0)
        {
            List<LeadPoint> list = [];
            ArgumentNullException.ThrowIfNull(toolPath0);
            foreach (LeadPoint item in toolPath0)
            {
                list.AddRange(item.Export());
            }
            return list;
        }

        public static bool WarnLeadIntersectsWithNestedShapes()
        {
            if (LeadSheetCheckState.bool_1 && LeadPartCheckState.bool_3)
            {
                return LeadSheetCheckState.bool_0;
            }
            string message = CustomResourceManager.GetUIMessage("PIERCING_WILL_OVERLAP_THE_PART") + Environment.NewLine +
                CustomResourceManager.GetUIMessage("DO_YOU_WANT_TO_CONTINUE");
            MessageBoxResult result = Common.ShowMessage(message, CustomResourceManager.GetUIMessage("Warning"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            LeadSheetCheckState.bool_2 = true;
            LeadSheetCheckState.bool_1 = true;
            LeadSheetCheckState.bool_0 = true;
            LeadPartCheckState.bool_3 = result == MessageBoxResult.Yes;
            return true;
        }

        public static bool CanGenerateLeadPointUsingExtensionMethod(IDrawObject? idrawObject0, UnitPoint unitPoint0, double double1, ref UnitPoint unitPoint1)
        {
            if (idrawObject0 == null)
            {
                return false;
            }
            switch (idrawObject0.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    {
                        if (idrawObject0.ShapeParam is not CurveParameter curveParameter)
                        {
                            break;
                        }
                        if (curveParameter.IsGenerated)
                        {
                            if (ArcHelper.IsPointOnCurve(curveParameter, unitPoint0, double1))
                            {
                                unitPoint1 = curveParameter.StartPoint;
                                return true;
                            }
                            break;
                        }
                        if (unitPoint0.IsConnected(curveParameter.StartPoint, double1))
                        {
                            unitPoint1 = curveParameter.StartPoint;
                            return true;
                        }
                        if (unitPoint0.IsConnected(curveParameter.EndPoint, double1))
                        {
                            unitPoint1 = curveParameter.EndPoint;
                            return true;
                        }
                        break;
                    }
                case CommonEnums.EShape.Line:
                    {
                        if (idrawObject0.ShapeParam is not LineParameter lineParameter)
                        {
                            break;
                        }
                        if (unitPoint0.IsConnected(lineParameter.StartPoint, double1))
                        {
                            unitPoint1 = lineParameter.StartPoint;
                            return true;
                        }
                        if (unitPoint0.IsConnected(lineParameter.EndPoint, double1))
                        {
                            unitPoint1 = lineParameter.EndPoint;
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

        private static List<List<IDrawObject>> GroupShapesAtMicroJoints(CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list = [];
            List<List<IDrawObject>> list2 = [];
            List<IDrawObject> list3 = [];
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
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
                    list3.Add(item);
                }
                else if (list3.Count > 0)
                {
                    list2.Add([.. list3]);
                    list3.Clear();
                }
            }
            if (list3.Count > 0)
            {
                list2.Add([.. list3]);
                list3.Clear();
            }
            return list2;
        }

        private static List<IDrawObject> RemoveFirstAndLast(List<IDrawObject> list_0)
        {
            if (list_0.Count == 3)
            {
                return list_0;
            }
            _ = list_0.Remove(list_0.First());
            _ = list_0.Remove(list_0.Last());
            return list_0;
        }

        public static List<LoopDetails> GetLoopDetails(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null)
            {
                return [];
            }
            double camCorrectCountourTolerance = CommonConstants.CamCorrectCountourTolerance;
            List<LoopDetails> list = [];
            List<List<IDrawObject>> list2 = GroupShapesAtMicroJoints(closeShapeTool0);
            List<IDrawObject> drawingObjects = closeShapeTool0.CloseShapeParam.DrawingObjects;
            for (int i = 0; i < list2.Count; i++)
            {
                List<IDrawObject> list3 = list2[i];
                if (list3 == null)
                {
                    continue;
                }
                int num = drawingObjects.IndexOf(list3.First());
                if (num == -1 || list3.Count < 3)
                {
                    continue;
                }
                num = (list3.Count > 3) ? (num + 1) : num;
                IDrawObject? firstLoopObject = (list3.Count > 3) ? list3.First() : null;
                IDrawObject? lastLoopObject = (list3.Count > 3) ? list3.Last() : null;
                IDrawObject? cuttingObject = ShapeHelper.GetPreviousNonLoopShape(list3.First(), drawingObjects);
                List<IDrawObject> list4 = RemoveFirstAndLast(list3);
                UnitPoint meetPoint = UnitPoint.Empty;
                if (list4.First().ObjectType == CommonEnums.EShape.Line && list4.Last().ObjectType == CommonEnums.EShape.Line)
                {
                    if (list4.First() is not LineTool lineTool || list4.Last() is not LineTool lineTool2)
                    {
                        continue;
                    }
                    if (!lineTool.LineParam.StartPoint.IsConnected(lineTool2.LineParam.StartPoint, camCorrectCountourTolerance) && !lineTool.LineParam.StartPoint.IsConnected(lineTool2.LineParam.EndPoint, camCorrectCountourTolerance))
                    {
                        if (lineTool.LineParam.EndPoint.IsConnected(lineTool2.LineParam.StartPoint, camCorrectCountourTolerance) || lineTool.LineParam.EndPoint.IsConnected(lineTool2.LineParam.EndPoint, camCorrectCountourTolerance))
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
                    CuttingObject = cuttingObject ?? list3.First(),
                    Loop = list4,
                    Index = num,
                    MeetPoint = meetPoint
                };
                LoopDetails item = loopDetails;
                list.Add(item);
            }
            return [.. list.OrderBy(loopDetails_0 => loopDetails_0.Index)];
        }

        public static LoopDetails? FindLoopBasedOnLoopObjectMeetPoint(UnitPoint unitPoint0, IReadOnlyList<LoopDetails> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            foreach (LoopDetails item in list0)
            {
                if (unitPoint0.EqualsInPrecision4(item.MeetPoint))
                {
                    return item;
                }
            }
            return null;
        }

        public static LoopDetails? FindLoopBasedOnLoopObject(IDrawObject idrawObject0, IReadOnlyList<LoopDetails> list0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            if (idrawObject0.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
            {
                return null;
            }
            ArgumentNullException.ThrowIfNull(list0);
            foreach (LoopDetails item in list0)
            {
                if (item.FirstLoopObject == null || item.FirstLoopObject != idrawObject0)
                {
                    if (item.LastLoopObject == null || item.LastLoopObject != idrawObject0)
                    {
                        if (item.Loop.Contains(idrawObject0))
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

        public static LoopDetails? FindLoopBasedOnPoint(UnitPoint unitPoint0, IReadOnlyList<LoopDetails> list0, double double1)
        {
            ArgumentNullException.ThrowIfNull(list0);
            foreach (LoopDetails item in list0)
            {
                if (item.FirstLoopObject != null)
                {
                    UnitPoint[] polylinePoints = item.FirstLoopObject.GetPolylinePoints(isAllPoints: true);
                    if (IsPointOnPolyline(polylinePoints, unitPoint0, double1))
                    {
                        return item;
                    }
                }
                if (item.LastLoopObject != null)
                {
                    UnitPoint[] polylinePoints2 = item.LastLoopObject.GetPolylinePoints(isAllPoints: true);
                    if (IsPointOnPolyline(polylinePoints2, unitPoint0, double1))
                    {
                        return item;
                    }
                }
                foreach (IDrawObject item2 in item.Loop)
                {
                    UnitPoint[] polylinePoints3 = item2.GetPolylinePoints(isAllPoints: true);
                    if (IsPointOnPolyline(polylinePoints3, unitPoint0, double1))
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        private static bool IsPointOnPolyline(UnitPoint[] unitPoint_0, UnitPoint unitPoint_1, double double_1)
        {
            int num = 0;
            while (true)
            {
                if (num < unitPoint_0.Length - 1)
                {
                    if (LineHelper.IsFloatingPointInLine(unitPoint_0[num], unitPoint_0[num + 1], unitPoint_1, double_1))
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

        public static void AddLoops(IReadOnlyList<LoopDetails>? list0, LoopDetails? loopDetails0, List<IDrawObject> list1)
        {
            if (list0 == null)
            {
                return;
            }
            foreach (LoopDetails item in list0)
            {
                IDrawObject? idrawObject_0 = item.CuttingObject;
                if (idrawObject_0 == null)
                {
                    continue;
                }
                List<IDrawObject> list = [.. list1.Where(drawObject2 => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId)];
                if (list == null || list.Count == 0)
                {
                    continue;
                }
                IDrawObject? drawObject = list.FirstOrDefault(drawObject2 => drawObject2.Id == idrawObject_0.Id);
                if (drawObject == null)
                {
                    _ = list.FirstOrDefault();
                }
                if (drawObject == null)
                {
                    continue;
                }
                ArgumentNullException.ThrowIfNull(list1);
                int num = list1.IndexOf(drawObject);
                if (num >= 0)
                {
                    if (item.FirstLoopObject != null)
                    {
                        num = ShapeHelper.GetNextIndex(num, list1.Count);
                    }
                    num++;
                    if (num <= list1.Count)
                    {
                        list1.InsertRange(num, item.Loop);
                    }
                    else
                    {
                        list1.AddRange(item.Loop);
                    }
                }
            }
            if (loopDetails0 != null)
            {
                ArgumentNullException.ThrowIfNull(list1);
                _ = list1.RemoveAll(loopDetails0.Loop.Contains);
            }
        }

        public static void AddLoop(LoopDetails? loopDetails0, List<IDrawObject> list0)
        {
            if (loopDetails0 == null)
            {
                return;
            }
            IDrawObject? idrawObject_0 = loopDetails0.CuttingObject;
            if (idrawObject_0 == null)
            {
                return;
            }
            List<IDrawObject> list = [.. list0.Where(drawObject2 => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId)];
            if (list == null || list.Count == 0)
            {
                return;
            }
            IDrawObject? drawObject = list.FirstOrDefault(drawObject2 => drawObject2.Id == idrawObject_0.Id);
            if (drawObject == null)
            {
                _ = list.FirstOrDefault();
            }
            if (drawObject == null)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(list0);
            int num = list0.IndexOf(drawObject);
            if (num >= 0)
            {
                num++;
                if (loopDetails0.FirstLoopObject != null)
                {
                    num++;
                }
                if (num <= list0.Count)
                {
                    list0.InsertRange(num, loopDetails0.Loop);
                }
                else
                {
                    list0.AddRange(loopDetails0.Loop);
                }
            }
        }

        public static void RemoveLoops(List<LoopDetails>? list0, List<IDrawObject> list1)
        {
            if (list0 == null)
            {
                return;
            }
            using List<LoopDetails>.Enumerator enumerator = list0.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject>? predicate = null;
                LoopDetails loopDetails_0 = enumerator.Current;
                predicate = loopDetails_0.Loop.Contains;
                ArgumentNullException.ThrowIfNull(list1);
                _ = list1.RemoveAll(predicate);
            }
        }

        public static void RemoveLoop(LoopDetails? loopDetails0, List<IDrawObject> list0)
        {
            if (loopDetails0 != null)
            {
                ArgumentNullException.ThrowIfNull(list0);
                _ = list0.RemoveAll(loopDetails0.Loop.Contains);
            }
        }

        private static List<CAMShapeTool> OrderCommonCutShapes(CommonEnums.CommonCutType commonCutType_0, List<CAMShapeTool> list_0, List<CAMShapeTool> list_1)
        {
            int num = list_1.IndexOf(list_0.First());
            if (num < 0)
            {
                return list_1;
            }
            list_0.ForEach(camshapeTool_0 =>
            {
                _ = list_1.Remove(camshapeTool_0);
            });
            list_1.InsertRange(num, list_0);
            switch (commonCutType_0)
            {
                case CommonEnums.CommonCutType.PartByPartCut:
                    list_1 = OrderCommonCutShapesByOuterContour(commonCutType_0, list_0, list_1);
                    break;
                case CommonEnums.CommonCutType.SliceCut:
                    list_1 = OrderCommonCutShapesByInnerContours(commonCutType_0, list_0, list_1);
                    break;
                case CommonEnums.CommonCutType.None:
                case CommonEnums.CommonCutType.Type1:
                case CommonEnums.CommonCutType.Type2:
                default:
                    break;
            }
            return list_1;
        }

        private static List<CAMShapeTool> OrderCommonCutShapesByOuterContour(CommonEnums.CommonCutType commonCutType_0, List<CAMShapeTool> list_0, List<CAMShapeTool> list_1)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_0[i];
                List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                if (closedShapeInnerObjects.Count == 0)
                {
                    continue;
                }
                List<CAMShapeTool> list_2 = [];
                for (int j = 0; j < closedShapeInnerObjects.Count; j++)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[j];
                    if (closeShapeTool.Children != null && closeShapeTool.Children.Count != 0)
                    {
                        list_2.AddRange([.. closeShapeTool.Children]);
                    }
                }
                if (list_2 == null || list_2.Count == 0)
                {
                    continue;
                }
                list_2.ForEach(item =>
                {
                    _ = list_1.Remove(item);
                });
                int index = list_1.IndexOf(cAMShapeTool);
                list_1.InsertRange(index, list_2);
                for (int num = 0; num < list_2.Count; num++)
                {
                    CAMShapeTool camshapeTool_0 = list_2[num];
                    if (camshapeTool_0.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)
                    {
                        continue;
                    }
                    List<CAMShapeTool> list = [.. list_1.Where(cAMShapeTool2 => cAMShapeTool2.CommoncutGroupId == camshapeTool_0.CommoncutGroupId)];
                    if (list != null && list.Count != 0)
                    {
                        list.ForEach(item =>
                        {
                            _ = list_2.Remove(item);
                        });
                        list_1 = OrderCommonCutShapes(commonCutType_0, list, list_1);
                        num = -1;
                    }
                }
                list_1 = OrderCommonCutShapesByOuterContour(commonCutType_0, list_2, list_1);
            }
            return list_1;
        }

        private static List<CAMShapeTool> OrderCommonCutShapesByInnerContours(CommonEnums.CommonCutType commonCutType_0, List<CAMShapeTool> list_0, List<CAMShapeTool> list_1)
        {
            List<CAMShapeTool> list_2 = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_0[i];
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
                        list_2.AddRange([.. closeShapeTool.Children]);
                    }
                }
            }
            if (list_2 != null && list_2.Count != 0)
            {
                list_2.ForEach(item =>
                {
                    _ = list_1.Remove(item);
                });
                int index = list_1.IndexOf(list_0.First());
                list_1.InsertRange(index, list_2);
                for (int num = 0; num < list_2.Count; num++)
                {
                    CAMShapeTool camshapeTool_0 = list_2[num];
                    if (camshapeTool_0.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)
                    {
                        continue;
                    }
                    List<CAMShapeTool> list = [.. list_1.Where(cAMShapeTool2 => cAMShapeTool2.CommoncutGroupId == camshapeTool_0.CommoncutGroupId)];
                    if (list != null && list.Count != 0)
                    {
                        list.ForEach(item =>
                        {
                            _ = list_2.Remove(item);
                        });
                        list_1 = OrderCommonCutShapes(commonCutType_0, list, list_1);
                        num = -1;
                    }
                }
                list_1 = OrderCommonCutShapesByOuterContour(commonCutType_0, list_2, list_1);
                return list_1;
            }
            return list_1;
        }

        private static bool HasCommonCutLeadPointFor(CAMShapeTool camshapeTool_0, params List<LeadPoint>[] list_0)
        {
            if (camshapeTool_0 != null && list_0 != null && list_0.Length != 0)
            {
                List<LeadPoint> list = [];
                foreach (List<LeadPoint> list2 in list_0)
                {
                    if (list2 != null && list2.Count != 0)
                    {
                        list.AddRange(list2);
                    }
                }
                if (list != null && list.Count != 0)
                {
                    List<AutoOrderedCommonCutCloseShapeLeadPoint> list3 = [.. list.Where(leadPoint_0 => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>()];
                    if (list3 != null && list3.Count != 0)
                    {
                        foreach (AutoOrderedCommonCutCloseShapeLeadPoint item in list3)
                        {
                            if (item.ParticipatedCamShapesUniqueIds != null && item.ParticipatedCamShapesUniqueIds.Count != 0 && item.ParticipatedCamShapesUniqueIds.Contains(camshapeTool_0.UniqueID))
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

        private static void CreateLeadPointsByContourOrder(bool bool_2, NewLeadPointInput newLeadPointInput_0, List<ContourNode>? list_0, Func<NewLeadPointInput, CloseShapeTool, LeadPoint?> func_38, ref List<LeadPoint> list_1)
        {
            if (list_0 == null || list_0.Count == 0)
            {
                return;
            }
            List<LeadPoint> list = [];
            List<CloseShapeTool>? list2 = ContourHierarchy.Smethod1(list_0);
            if (list2 == null || list2.Count == 0)
            {
                return;
            }
            if (bool_2)
            {
                list2 = CuttingOrderHelper.OrderShapesAccordingToNearestNeighborAlgorithm(newLeadPointInput_0.Configuration.InnerXAxisDirection, newLeadPointInput_0.Configuration.InnerYAxisDirection, list2);
            }
            for (int i = 0; i < list2.Count; i++)
            {
                CloseShapeTool closeShapeTool = list2[i];
                if (closeShapeTool != null)
                {
                    LeadPoint? leadPoint = func_38(newLeadPointInput_0, closeShapeTool);
                    if (leadPoint != null)
                    {
                        list.Add(leadPoint);
                    }
                }
            }
            for (int j = 0; j < list.Count; j++)
            {
                LeadPoint leadPoint2 = list[j];
                CloseShapeTool? closeShapeTool_ = leadPoint2.OriginalDrawObject as CloseShapeTool;
                List<ContourNode>? list3 = ContourHierarchy.Smethod2(closeShapeTool_, list_0);
                if (list3 != null && list3.Count != 0)
                {
                    CreateLeadPointsByContourOrder(bool_2, newLeadPointInput_0, list3, func_38, ref list_1);
                    list_1.Add(leadPoint2);
                    list.RemoveAt(j);
                    j--;
                }
            }
            if (list != null && list.Count > 0)
            {
                list_1.AddRange(list);
            }
        }

        private static LeadPoint? CreateMarkingLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            return CreateLeadPoint<MarkingShapeLeadPoint>(newLeadPointInput_0);
        }

        private static LeadPoint? CreateOpenShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            return CreateLeadPoint<OpenShapeLeadPoint>(newLeadPointInput_0);
        }

        private static LeadPoint? CreateCutEdgeNotCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            try
            {
                LeadPoint? leadPoint = CutEdgeNotCutEdgeHelper.HasModes(closeShapeTool_0) && !CutEdgeNotCutEdgeHelper.IsEntirelyCutEdge(closeShapeTool_0)
                    ? GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput_0, closeShapeTool_0)
                    : HasMicroJoint(closeShapeTool_0) ? CreateLeadPoint<MicroJointCloseShapeLeadPoint>(newLeadPointInput_0) : CreateLeadPoint<InnerCloseShapeLeadPoint>(newLeadPointInput_0);
                leadPoint?.SetLeadObject();
                return leadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static MicroJointCloseShapeLeadPoint? CreateMicroJointLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            try
            {
                MicroJointCloseShapeLeadPoint? microJointCloseShapeLeadPoint = CreateLeadPoint<MicroJointCloseShapeLeadPoint>(newLeadPointInput_0);
                microJointCloseShapeLeadPoint?.SetLeadObject();
                return microJointCloseShapeLeadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static AutoOrderedCommonCutCloseShapeLeadPoint? CreateAutoOrderedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            return CreateLeadPoint<AutoOrderedCommonCutCloseShapeLeadPoint>(newLeadPointInput_0);
        }

        internal static bool TryMoveSliceCutLeadPoint(CamCanvas wpfcamCanvas_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, ToolPath toolPath_0, double double_1, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint3)
            {
                int num = toolPath_0.IndexOf(leadPoint_0);
                if (num < 0)
                {
                    return false;
                }
                bool bool_3 = false;
                int num2 = -1;
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint = autoOrderedCommonCutCloseShapeLeadPoint3;
                AutoOrderedCommonCutLeadPoint? autoOrderedCommonCutLeadPoint = null;
                for (int i = 0; i < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; i++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[i];
                    if (autoOrderedCommonCutLeadPoint2 == null)
                    {
                        continue;
                    }
                    CloseShapeTool? closeShapeTool = autoOrderedCommonCutLeadPoint2.OriginalSideCloseShape;
                    closeShapeTool ??= autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool;
                    if (closeShapeTool is null || !closeShapeTool.PointInObject(wpfcamCanvas_1, unitPoint_0) || MicroJointHelper.HasMicroJoint(closeShapeTool))
                    {
                        continue;
                    }
                    for (int j = 0; j < autoOrderedCommonCutLeadPoint2.DrawObjects.Count; j++)
                    {
                        IDrawObject drawObject = autoOrderedCommonCutLeadPoint2.DrawObjects[j];
                        if (drawObject != null && drawObject.PointInObject(wpfcamCanvas_1, unitPoint_0) && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                        {
                            autoOrderedCommonCutLeadPoint = autoOrderedCommonCutLeadPoint2;
                            break;
                        }
                    }
                    if (autoOrderedCommonCutLeadPoint != null)
                    {
                        num2 = i;
                        break;
                    }
                }
                if (autoOrderedCommonCutLeadPoint != null && num2 >= 0)
                {
                    if (autoOrderedCommonCutCloseShapeLeadPoint.Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint2)
                    {
                        return false;
                    }
                    CloseShapeTool? originalSideCloseShape = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                    NewLeadPointInput newLeadPointInput = new(originalSideCloseShape, autoOrderedCommonCutCloseShapeLeadPoint2.CamShape, [], leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configuration)
                    {
                        OriginalSideCloseShape = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape
                    };
                    NewLeadPointInput newLeadPointInput_ = newLeadPointInput;
                    if (LeadPointFactory.CreateAutoOrderedCommonCutLeadOnCanvas(wpfcamCanvas_1, newLeadPointInput_, autoOrderedCommonCutCloseShapeLeadPoint2, originalSideCloseShape, unitPoint_0, []) is not AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint3)
                    {
                        return false;
                    }
                    autoOrderedCommonCutLeadPoint3.SetLeadObject();
                    autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints.RemoveAt(num2);
                    autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints.Insert(num2, autoOrderedCommonCutLeadPoint3);
                    Tuple<bool, bool> tuple = ValidateEditedCommonCutLead(autoOrderedCommonCutLeadPoint.IsOuterLead, autoOrderedCommonCutCloseShapeLeadPoint2, autoOrderedCommonCutLeadPoint3, list_0, ref bool_3);
                    if (tuple.Item1 && tuple.Item2)
                    {
                        toolPath_0[num] = autoOrderedCommonCutCloseShapeLeadPoint2;
                        return true;
                    }
                    return false;
                }
                return false;
            }
            return true;
        }

        internal static bool TryMoveMirroredSliceCutLeadPoint(CamCanvas wpfcamCanvas_1, LeadPoint leadPoint_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0, double double_1, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> ienumerable_ = [.. list_0.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && !CutEdgeNotCutEdgeHelper.HasModes(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))];
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(ienumerable_);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camshapeTool_0);
                CommonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                _ = LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput_ = new(null, shapesInCuttingOrder.First(), list_0, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configuration);
                LeadPoint? leadPoint = LeadPointFactory.CreateAutoOrderedCommonCutCloseShapeLeadAt(newLeadPointInput_, unitPoint_0);
                leadPoint ??= CreateCommonCutLeadPointForContours(newLeadPointInput_, [.. shapesInCuttingOrder.Select(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer())], unitPoint_0, wpfcamCanvas_1);
                if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint orderedLeadPoint && AreLeadPointsInsideSheet(orderedLeadPoint))
                {
                    orderedLeadPoint.IsSliceCut = autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut;
                    orderedLeadPoint.SetLeadObject();
                    List<List<LeadPoint>> list = [];
                    Dictionary<int, int> dictionary = [];
                    List<LeadPoint> list2 = [];
                    List<LeadPoint> list3 = [.. from leadPoint2 in toolPath_0.Skip(1)
                                             where leadPoint2.RequireCamShape().CommoncutGroupId == camshapeTool_0.CommoncutGroupId && leadPoint2 is not AutoOrderedCommonCutCloseShapeLeadPoint
                                                select leadPoint2];
                    int num = -1;
                    if (list3 != null && list3.Count > 0)
                    {
                        list2.AddRange(list3);
                        num = toolPath_0.IndexOf(list3.First());
                    }
                    else
                    {
                        num = toolPath_0.IndexOf(leadPoint_0);
                    }
                    list2.Add(leadPoint);
                    list.Add(list2);
                    dictionary.Add(num, list2.Count);
                    List<KeyValuePair<int, int>> list4 = [.. dictionary];
                    bool isCommandBunchStarted;
                    if (!(isCommandBunchStarted = wpfcamCanvas_1.DataModel.UndoRedoBuffer.IsCommandBunchStarted))
                    {
                        wpfcamCanvas_1.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    }
                    for (int num2 = list4.Count - 1; num2 > -1; num2--)
                    {
                        int num3 = list4[num2].Key;
                        if (list4[num2].Value > 1)
                        {
                            num3 = num3 + list4[num2].Value - 1;
                        }
                        for (int num4 = 0; num4 < list4[num2].Value; num4++)
                        {
                            if (CheckIndexAccessible(num3, toolPath_0.Count))
                            {
                                toolPath_0.RemoveAt(num3);
                            }
                            num3--;
                        }
                    }
                    int num5 = -1;
                    for (int num6 = 0; num6 < list4.Count; num6++)
                    {
                        if (num6 == 0)
                        {
                            num5 = list4[num6].Key;
                        }
                        if (num5 >= toolPath_0.Count - 1)
                        {
                            toolPath_0.AddRange(list[num6]);
                        }
                        else
                        {
                            int num7 = num5;
                            for (int num8 = 0; num8 < list[num6].Count; num8++)
                            {
                                toolPath_0.Insert(num7, list[num6][num8]);
                                num7++;
                            }
                        }
                        num5 += list[num6].Count;
                    }
                    if (!isCommandBunchStarted)
                    {
                        wpfcamCanvas_1.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                    }
                    return true;
                }
                return false;
            }
            return true;
        }

        internal static bool TryApplyCommonCutLeadEdits(CamCanvas wpfcamCanvas_1, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> list_0, ToolPath toolPath_0, List<CAMShapeTool> list_1, LeadPointValidityInput leadPointValidityInput_0)
        {
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            int num = toolPath_0.IndexOf(autoOrderedCommonCutCloseShapeLeadPoint_0);
            if (num < 0)
            {
                return false;
            }
            if (autoOrderedCommonCutCloseShapeLeadPoint_0.Clone() is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
            {
                return false;
            }
            bool bool_ = false;
            int num2 = 0;
            while (true)
            {
                if (num2 < list_0.Count)
                {
                    Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int> tuple = list_0[num2];
                    if (tuple != null)
                    {
                        AutoOrderedCommonCutLeadPoint item = tuple.Item1;
                        CloseShapeTool? originalSideCloseShape = item.OriginalSideCloseShape;
                        NewLeadPointInput newLeadPointInput = new(originalSideCloseShape, autoOrderedCommonCutCloseShapeLeadPoint.CamShape, [], leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configurationSettings)
                        {
                            OriginalSideCloseShape = item.OriginalSideCloseShape
                        };
                        NewLeadPointInput newLeadPointInput_ = newLeadPointInput;
                        if (LeadPointFactory.CreateAutoOrderedCommonCutLeadOnCanvas(wpfcamCanvas_1, newLeadPointInput_, autoOrderedCommonCutCloseShapeLeadPoint, originalSideCloseShape, tuple.Item2, []) is not AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
                        {
                            return false;
                        }
                        autoOrderedCommonCutLeadPoint.SetLeadObject();
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.RemoveAt(tuple.Item3);
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Insert(tuple.Item3, autoOrderedCommonCutLeadPoint);
                        Tuple<bool, bool> tuple2 = ValidateEditedCommonCutLead(item.IsOuterLead, autoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutLeadPoint, list_1, ref bool_);
                        if (!tuple2.Item1 || !tuple2.Item2)
                        {
                            break;
                        }
                    }
                    num2++;
                    continue;
                }
                toolPath_0[num] = autoOrderedCommonCutCloseShapeLeadPoint;
                return true;
            }
            return false;
        }

        public static bool IsSlicingCommoncut(Configuration configuration0)
        {
            ArgumentNullException.ThrowIfNull(configuration0);
            return configuration0.CommonCutStrategy == CommonEnums.CommonCutType.SliceCut;
        }

        public static bool IsSliceCutLeadPoint(LeadPoint leadPoint0)
        {
            return leadPoint0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut;
        }

        internal static LeadPoint? CreateCommonCutLeadPointForContours(NewLeadPointInput newLeadPointInput_0, List<CloseShapeTool> list_0, UnitPoint unitPoint_0, CamCanvas? wpfcamCanvas_1 = null)
        {
            CamCanvas? camCanvas = wpfcamCanvas_1 ?? MCamCanvas;
            if (list_0.Count == 0 || camCanvas is null)
            {
                return null;
            }
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = list_0[0];
            AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint = CreateLeadPoint<AutoOrderedCommonCutCloseShapeLeadPoint>(newLeadPointInput_0);
            if (autoOrderedCommonCutCloseShapeLeadPoint is null)
            {
                return null;
            }
            autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Clear();
            if (!AutoOrderedCommonCutCloseShapeLeadPoint.TryCreateLeadOnCanvas(camCanvas, autoOrderedCommonCutCloseShapeLeadPoint, newLeadPointInput_0, list_0, unitPoint_0))
            {
                autoOrderedCommonCutCloseShapeLeadPoint = null;
            }
            return autoOrderedCommonCutCloseShapeLeadPoint;
        }

        private static OuterCloseShapeLeadPoint? CreateOuterContourLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            try
            {
                return CreateLeadPoint<OuterCloseShapeLeadPoint>(newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        public static LeadPoint? GetCutEdgeNotCutEdgeCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput0, CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 == null)
            {
                return null;
            }
            ArgumentNullException.ThrowIfNull(newLeadPointInput0);
            newLeadPointInput0.BevelType = BevelCuttingType.Side;
            newLeadPointInput0.TargetShape = closeShapeTool0;
            newLeadPointInput0.OriginalSideCloseShape = closeShapeTool0;
            try
            {
                return CreateLeadPoint<CutEdgeNotCutEdgeCloseShapeLeadPoint>(newLeadPointInput0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static LeadPoint? CreateTopBevelLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0.TopBevelCloseShape == null)
            {
                return null;
            }
            newLeadPointInput_0.BevelType = BevelCuttingType.Top;
            newLeadPointInput_0.TargetShape = closeShapeTool_0.TopBevelCloseShape;
            newLeadPointInput_0.OriginalSideCloseShape = closeShapeTool_0;
            try
            {
                LeadPoint? leadPoint = CreateLeadPoint<BevelCloseShapeLeadPoint>(newLeadPointInput_0);
                leadPoint?.SetLeadObject();
                return leadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static LeadPoint? CreateBottomBevelLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0.BottomBevelCloseShape == null)
            {
                return null;
            }
            newLeadPointInput_0.BevelType = BevelCuttingType.Bottom;
            newLeadPointInput_0.TargetShape = closeShapeTool_0.BottomBevelCloseShape;
            newLeadPointInput_0.OriginalSideCloseShape = closeShapeTool_0;
            try
            {
                LeadPoint? leadPoint = CreateLeadPoint<BevelCloseShapeLeadPoint>(newLeadPointInput_0);
                leadPoint?.SetLeadObject();
                return leadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateBevelLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool? closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            LeadPoint? leadPoint = null;
            newLeadPointInput_0.BevelType = bevelCuttingType_0;
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Side:
                    newLeadPointInput_0.TargetShape = closeShapeTool_0;
                    leadPoint = bool_2 ? CreateLeadPoint<InnerCloseShapeLeadPoint>(newLeadPointInput_0) : CreateLeadPoint<OuterCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case BevelCuttingType.Top:
                    if (closeShapeTool_0.TopBevelCloseShape == null)
                    {
                        return null;
                    }
                    newLeadPointInput_0.TargetShape = closeShapeTool_0.TopBevelCloseShape;
                    newLeadPointInput_0.OriginalSideCloseShape = closeShapeTool_0;
                    leadPoint = CreateLeadPoint<BevelCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case BevelCuttingType.Bottom:
                    if (closeShapeTool_0.BottomBevelCloseShape == null)
                    {
                        return null;
                    }
                    newLeadPointInput_0.TargetShape = closeShapeTool_0.BottomBevelCloseShape;
                    newLeadPointInput_0.OriginalSideCloseShape = closeShapeTool_0;
                    leadPoint = CreateLeadPoint<BevelCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                default:
                    break;
            }
            leadPoint?.SetLeadObject();
            return leadPoint;
        }

        internal static LeadPoint? CreateLastCutLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool? closeShapeTool_0, MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_0, bool bool_3, bool bool_4, bool bool_5)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            newLeadPointInput_0.OriginalSideCloseShape = closeShapeTool_0;
            LastCutCloseShapeLeadPoint.SetCloseShapeEligibility(bool_3, bool_4, bool_5);
            LastCutCloseShapeLeadPoint.SetMultipleLastCutEdgeClickOrder(multipleLastCutEdgeClickOrder_0);
            LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint = CreateLeadPoint<LastCutCloseShapeLeadPoint>(newLeadPointInput_0);
            lastCutCloseShapeLeadPoint?.SetLeadObject();
            return lastCutCloseShapeLeadPoint;
        }

        internal static void MergeIntoToolPath(ToolPath toolPath_0, List<LeadPoint> list_0, Configuration configuration_0)
        {
            List<LeadPoint> list = [.. toolPath_0.FindAll(leadPoint5 => leadPoint5 is OuterCloseShapeLeadPoint)];
            foreach (LeadPoint leadPoint_0 in list)
            {
                LeadPoint? leadPoint = null;
                LeadPoint? leadPoint2 = null;
                if (leadPoint_0.OriginalDrawObject is not CloseShapeTool closeShapeTool)
                {
                    continue;
                }
                if (closeShapeTool.TopBevelCloseShape != null)
                {
                    leadPoint = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool.TopBevelCloseShape.Id, BevelCuttingType.Top);
                }
                if (closeShapeTool.BottomBevelCloseShape != null)
                {
                    leadPoint2 = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool.BottomBevelCloseShape.Id, BevelCuttingType.Bottom);
                }
                int int_0 = -1;
                bool flag = false;
                List<BevelCuttingType> bevelCuttingSequence = configuration_0.BevelSetting.BevelCuttingSequence;
                foreach (BevelCuttingType item in bevelCuttingSequence)
                {
                    switch (item)
                    {
                        case BevelCuttingType.Side:
                            if (leadPoint_0 == null)
                            {
                                continue;
                            }
                            int_0 = toolPath_0.IndexOf(leadPoint_0);
                            flag = true;
                            break;
                        case BevelCuttingType.Top:
                            if (leadPoint == null)
                            {
                                continue;
                            }
                            int_0 = toolPath_0.IndexOf(leadPoint);
                            flag = true;
                            break;
                        case BevelCuttingType.Bottom:
                            if (leadPoint2 == null)
                            {
                                continue;
                            }
                            int_0 = toolPath_0.IndexOf(leadPoint2);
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
                CAMShapeTool sourceShape = (leadPoint_0 ?? throw new UnreachableException("leadPoint_0 has no value.")).RequireCamShape();
                List<LeadPoint> list2 = [.. list_0.FindAll(leadPoint5 =>
                    leadPoint5 is InnerCloseShapeLeadPoint inner
                    && inner.CamShape == sourceShape)];
                if (list2.Count <= 0)
                {
                    continue;
                }
                foreach (LeadPoint item2 in list2)
                {
                    List<LeadPoint> list3 = [];
                    LeadPoint? leadPoint3 = null;
                    LeadPoint? leadPoint4 = null;
                    if (item2.OriginalDrawObject is not CloseShapeTool closeShapeTool_0)
                    {
                        continue;
                    }
                    if (closeShapeTool_0.TopBevelCloseShape != null)
                    {
                        leadPoint3 = list_0.FirstOrDefault(leadPoint5 => leadPoint5.OriginalDrawObject is CloseShapeTool topShape && topShape.Id == closeShapeTool_0.TopBevelCloseShape.Id && leadPoint5.Type == BevelCuttingType.Top);
                    }
                    if (closeShapeTool_0.BottomBevelCloseShape != null)
                    {
                        leadPoint4 = list_0.FirstOrDefault(leadPoint5 => leadPoint5.OriginalDrawObject is CloseShapeTool bottomShape && bottomShape.Id == closeShapeTool_0.BottomBevelCloseShape.Id && leadPoint5.Type == BevelCuttingType.Bottom);
                    }
                    foreach (BevelCuttingType item3 in bevelCuttingSequence)
                    {
                        switch (item3)
                        {
                            case BevelCuttingType.Side:
                                if (item2 != null)
                                {
                                    list3.Add(item2);
                                }
                                break;
                            case BevelCuttingType.Top:
                                if (leadPoint3 != null)
                                {
                                    list3.Add(leadPoint3);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (leadPoint4 != null)
                                {
                                    list3.Add(leadPoint4);
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    list3.Reverse();
                    list3.ForEach(item =>
                    {
                        toolPath_0.Insert(int_0, item);
                    });
                }
            }
            UpdateOriginLeadPoint(toolPath_0);
            toolPath_0.AddRange(list_0);
        }

        public static void UpdateOriginLeadPoint(ToolPath toolPath0)
        {
            if (ApplicationInfo.IsPipeCAM() && !toolPath0.IsNullOrEmpty() && MCamCanvas is { } camCanvas)
            {
                if (toolPath0[0] is OriginLeadPoint originLeadPoint && !originLeadPoint.LeadInPoint.IsEqual(camCanvas.OriginPoint))
                {
                    originLeadPoint.ChangeOrigin(camCanvas.OriginPoint);
                    toolPath0.UpdateToolPathDrawing();
                }
            }
        }

        internal static bool HasVaryingBevelSideHeight(CloseShapeTool? closeShapeTool_0, bool bool_2 = false)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (drawingObjects != null && drawingObjects.Count != 0)
            {
                if (closeShapeTool_0.IsOuterShape)
                {
                    bool flag = false;
                    bool flag2 = false;
                    bool flag3 = false;
                    bool flag4 = BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0);
                    bool flag5;
                    if (flag5 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Top))
                    {
                        bool flag6 = flag4;
                        if (!flag4)
                        {
                            flag6 = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, BevelCuttingType.Top);
                        }
                        if (!(flag2 = !flag6))
                        {
                            flag2 = BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(closeShapeTool_0, BevelCuttingType.Top);
                        }
                    }
                    bool flag7;
                    if (flag7 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, BevelCuttingType.Bottom))
                    {
                        bool flag8 = flag4;
                        if (!flag4)
                        {
                            flag8 = BevelShapeHelper.IsBevelExistOnEdgesOnly(closeShapeTool_0, BevelCuttingType.Bottom);
                        }
                        if (!(flag3 = !flag8))
                        {
                            flag3 = BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(closeShapeTool_0, BevelCuttingType.Bottom);
                        }
                    }
                    if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => !idrawObject_0.ShapeParam.HasBevel() || idrawObject_0.ShapeParam.Bevel.SideHeight > 0.0))
                    {
                        if (flag5 && flag7)
                        {
                            if (flag2 && !flag3)
                            {
                                flag = true;
                            }
                            else if (!flag2 && flag3)
                            {
                                flag = true;
                            }
                        }
                        else if (flag5 && !flag7)
                        {
                            if (!flag2)
                            {
                                flag = true;
                            }
                        }
                        else if (!flag5 && flag7 && !flag3)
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
                            if (bool_2 && drawObject.ShapeParam.Bevel == null)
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
                if (!closeShapeTool_0.IsOuterShape)
                {
                    for (int num2 = 0; num2 < drawingObjects.Count; num2++)
                    {
                        IDrawObject drawObject2 = drawingObjects[num2];
                        if (drawObject2 == null)
                        {
                            continue;
                        }
                        if (drawObject2.ShapeParam.IsGenerated)
                        {
                            if (bool_2 && drawObject2.ShapeParam.Bevel == null)
                            {
                                return true;
                            }
                            if (drawObject2.ShapeParam.Bevel == null)
                            {
                                continue;
                            }
                        }
                        else if (drawObject2.ShapeParam.Bevel == null)
                        {
                            return true;
                        }
                        if (!(drawObject2.ShapeParam.Bevel.SideHeight <= 0.0))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            return false;
        }

        internal static List<LeadPoint>? GenerateToolPathForPart(CamCanvas wpfcamCanvas_1, CAMShapeTool camshapeTool_0)
        {
            MCamCanvas ??= wpfcamCanvas_1;
            return GenerateToolPath(wpfcamCanvas_1, [camshapeTool_0], wpfcamCanvas_1.GetCurrentCamShapes());
        }

        internal static List<LeadPoint>? GenerateToolPathForParts(CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_0)
        {
            MCamCanvas ??= wpfcamCanvas_1;
            return GenerateToolPath(wpfcamCanvas_1, [.. list_0], wpfcamCanvas_1.GetCurrentCamShapes());
        }

        public static List<LeadPoint>? GenerateToolPathInParentToChildOrder(IEnumerable<CAMShapeTool> ienumerable0, CamCanvas wpfcamCanvas1)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(wpfcamCanvas1);
                Configuration configurationSettings = wpfcamCanvas1.ConfigurationSettings;
                ArgumentNullException.ThrowIfNull(ienumerable0);
                foreach (CAMShapeTool item in ienumerable0)
                {
                    item.UpdateMeasurements();
                }
                List<CAMShapeTool>? list = CuttingOrderHelper.BuildPartNesting([.. ienumerable0]);
                if (list != null && list.Count != 0)
                {
                    List<LeadPoint>? list2 = GenerateToolPath(wpfcamCanvas1, list, wpfcamCanvas1.GetCurrentCamShapes());
                    if (list2 == null)
                    {
                        return null;
                    }
                    if (!wpfcamCanvas1.RemnantShapes.IsNullOrEmpty())
                    {
                        NewLeadPointInput newLeadPointInput_ = new(null, null, null, LeadPointValidityInput.DisableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
                        List<LeadPoint>? list3 = CreateTextMarkLeadPoints(wpfcamCanvas1.RemanantMarkingTexts, newLeadPointInput_);
                        if (!list3.IsNullOrEmpty())
                        {
                            list2.AddRange(list3);
                        }
                        List<RemnantTool> list_ = FilterRemnantsByValidity(wpfcamCanvas1.RemnantShapes, bool_2: false);
                        if (list2.Count > 0)
                        {
                            list_ = NormalizeRemnants(list_);
                            List<LeadPoint> list4 = CreateRemnantLeadPoints(list_, newLeadPointInput_);
                            if (!list4.IsNullOrEmpty())
                            {
                                list2.AddRange(list4);
                            }
                        }
                        List<RemnantTool> list_2 = FilterRemnantsByValidity(wpfcamCanvas1.RemnantShapes, bool_2: true);
                        List<LeadPoint> list5 = CreateRemnantLeadPoints(list_2, newLeadPointInput_);
                        if (!list5.IsNullOrEmpty())
                        {
                            list2.AddRange(list5);
                        }
                    }
                    return list2;
                }
                return null;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                ArgumentNullException.ThrowIfNull(wpfcamCanvas1);
                _ = wpfcamCanvas1.ShowCommandMessage(Localization.LocalizedText.GetRequired("Cam.ToolpathGenerationFailed"),
                    ProductIdentity.Name, MessageBoxIcon.None);
                return null;
            }
        }

        private static List<LeadPoint>? CreateTextMarkLeadPoints(List<TextMarkTool>? list_0, NewLeadPointInput newLeadPointInput_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<LeadPoint> list = [];
            foreach (TextMarkTool item in list_0)
            {
                if (newLeadPointInput_0 != null && item != null)
                {
                    List<LeadPoint> list_1 = [];
                    List<ContourNode>? list_2 = ContourHierarchy.Smethod_0([.. item.TextMarkToolParam.TextMarkCloseShapes]);
                    CreateLeadPointsByContourOrder(bool_2: true, newLeadPointInput_0, list_2, CreateMarkingLeadPoint, ref list_1);
                    if (!list_1.IsNullOrEmpty())
                    {
                        list.AddRange(list_1);
                    }
                }
            }
            return list;
        }

        public static List<LeadPoint>? GenerateToolPathAsPerCuttingPathStrategy(IEnumerable<CAMShapeTool> ienumerable0, CamCanvas wpfcamCanvas1, CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode0)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(wpfcamCanvas1);
                Configuration configurationSettings = wpfcamCanvas1.ConfigurationSettings;
                ArgumentNullException.ThrowIfNull(ienumerable0);
                foreach (CAMShapeTool item in ienumerable0)
                {
                    item.UpdateMeasurements();
                }
                List<CAMShapeTool>? list = CuttingOrderHelper.BuildPartNesting([.. ienumerable0]);
                if (list != null && list.Count != 0)
                {
                    List<LeadPoint>? list2;
                    if (configurationSettings.CuttingStrategy != configurationSettings.InnerCuttingStrategy)
                    {
                        List<LeadPoint>? list_ = GenerateToolPathAsPerCuttingPathStrategy(wpfcamCanvas1, list, wpfcamCanvas1.GetCurrentCamShapes(), cuttingPathStragtegyMode0, bool_2: true);
                        List<LeadPoint>? list_2 = GenerateToolPathAsPerCuttingPathStrategy(wpfcamCanvas1, list, wpfcamCanvas1.GetCurrentCamShapes(), cuttingPathStragtegyMode0, bool_2: false);
                        list2 = ChooseStrategyToolpath(list_, list_2);
                    }
                    else
                    {
                        list2 = GenerateToolPathAsPerCuttingPathStrategy(wpfcamCanvas1, list, wpfcamCanvas1.GetCurrentCamShapes(), cuttingPathStragtegyMode0, bool_2: true);
                    }
                    if (list2 == null)
                    {
                        return null;
                    }
                    if (wpfcamCanvas1.RemnantShapes != null)
                    {
                        NewLeadPointInput newLeadPointInput_ = new(null, null, null, LeadPointValidityInput.DisableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
                        List<RemnantTool> list_3 = FilterRemnantsByValidity(wpfcamCanvas1.RemnantShapes, bool_2: false);
                        if (list2.Count > 0)
                        {
                            list_3 = NormalizeRemnants(list_3);
                            List<LeadPoint> list3 = CreateRemnantLeadPoints(list_3, newLeadPointInput_);
                            if (!list3.IsNullOrEmpty())
                            {
                                list2.AddRange(list3);
                            }
                        }
                        List<RemnantTool> list_4 = FilterRemnantsByValidity(wpfcamCanvas1.RemnantShapes, bool_2: true);
                        List<LeadPoint> list4 = CreateRemnantLeadPoints(list_4, newLeadPointInput_);
                        if (!list4.IsNullOrEmpty())
                        {
                            list2.AddRange(list4);
                        }
                    }
                    return list2;
                }
                return null;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                ArgumentNullException.ThrowIfNull(wpfcamCanvas1);
                _ = wpfcamCanvas1.ShowCommandMessage(Localization.LocalizedText.GetRequired("Cam.ToolpathGenerationFailed"),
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

        private static List<LeadPoint>? GenerateToolPathAsPerCuttingPathStrategy(CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_0, List<CAMShapeTool> list_1, CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode_0, bool bool_2)
        {
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            List<LeadPoint> list = [];
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
            NewLeadPointInput newLeadPointInput_0 = new(null, null, null, LeadPointValidityInput.EnableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
            try
            {
                if (list_0 != null && list_0.Count != 0)
                {
                    List<CAMShapeTool> list2 = [.. list_0.Where(cAMShapeTool => cAMShapeTool.CAMShapeParam.MarkingShapes.Count != 0)];
                    if (!list2.IsNullOrEmpty())
                    {
                        list2 = (!bool_2) ? CuttingOrderHelper.OrderInnerCamShapesByStrategy(configurationSettings.InnerCuttingStrategy, configurationSettings.InnerXAxisDirection, configurationSettings.InnerYAxisDirection, [.. list2]) : CuttingOrderHelper.OrderInnerCamShapesByStrategy(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, [.. list2]);
                        if (cuttingPathStragtegyMode_0 == CommonEnums.CuttingPathStragtegyMode.AllSheetsmarkThenCut)
                        {
                            _ = GetLeadStrategyInput(newLeadPointInput_0, bool_2);
                            List<LeadPoint>? list3 = CreateLeadPointsForParts(list2, newLeadPointInput_0, list_0, wpfcamCanvas_1, list_1);
                            List<CAMShapeTool> list_2 = MoveInnerMarkingsToMarkingList(list2);
                            StartMarkingsAtLeadPoints(list_2, list3 ?? []);
                            List<LeadPoint>? list_3 = CreateInnerLeadPointsForParts(newLeadPointInput_0, list_2, bool_2);
                            if (list_3 != null && list_3.Count > 0)
                            {
                                CopyCircleLeadPositions(list3 ?? [], ref list_3);
                                list.AddRange(list_3);
                            }
                            list2.Reverse();
                        }
                        else
                        {
                            _ = GetLeadStrategyInput(newLeadPointInput_0, bool_2);
                            List<LeadPoint>? list4 = CreateMarkingLeadPointsForParts(newLeadPointInput_0, list2);
                            if (list4 != null && list4.Count > 0)
                            {
                                list.AddRange(list4);
                            }
                            list2.Reverse();
                        }
                    }
                    List<CAMShapeTool> list_4 = [.. list_0.Except(list2)];
                    list_4 = CuttingOrderHelper.OrderCamShapesByStrategy(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, list_4);
                    List<CAMShapeTool> list5 = [.. list2];
                    if (!list_4.IsNullOrEmpty())
                    {
                        list5.AddRange(list_4);
                    }
                    if (ReorderCommonCutGroups(list5) is not { } orderedShapes)
                    {
                        return null;
                    }
                    list5 = orderedShapes;
                    List<int> list6 = [.. list5.Select(cAMShapeTool => cAMShapeTool.CommoncutGroupId).Distinct()];
                    if (list6.Count > 0)
                    {
                        foreach (int int_0 in list6)
                        {
                            if (int_0 != CommonConstants.DefaultCommonCutGroupId)
                            {
                                List<CAMShapeTool> list_5 = [.. list_1.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == int_0)];
                                CommonCutBySelectionCommand.PrepeareShapeForToolPathGeneration(list_5);
                            }
                        }
                    }
                    if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.CAM))
                    {
                        if (list5.Any(BevelShapeHelper.HasAnyBevelCloseShape))
                        {
                            newLeadPointInput_0.BevelCutProcess = SelectBevelCutProcess();
                        }
                    }
                    else if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
                    {
                        newLeadPointInput_0.BevelCutProcess = BevelCutProcessType.OnePiercing;
                    }
                    bool flag = !newLeadPointInput_0.BevelCutProcess.IsOnePiercing();
                    for (int num = 0; num < list5.Count; num++)
                    {
                        if (!newLeadPointInput_0.Validity.IsAllowedToContinue)
                        {
                            break;
                        }
                        SetLeadOnPartIntersectionValidationParameters();
                        CAMShapeTool camshapeTool_0 = list5[num];
                        newLeadPointInput_0.TargetCamShape = camshapeTool_0;
                        if (flag)
                        {
                            DisableSideCuttingForPart(camshapeTool_0);
                        }
                        else
                        {
                            EnableSideCuttingForPart(camshapeTool_0);
                        }
                        newLeadPointInput_0.NestedShapes = list5.Count == list_1.Count
                            ? [.. list5.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID)]
                            : [.. list_1.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID)];
                        List<LeadPoint>? list7 = CreateOpenShapeLeadPoints(newLeadPointInput_0, OpenShapeHelper.GetOpenShapesForPointTool(camshapeTool_0.CAMShapeParam.OpenShapes));
                        if (list7 != null && list7.Count > 0)
                        {
                            list.AddRange(list7);
                        }
                        List<LeadPoint>? list8 = CreateInnerContourLeadPoints(newLeadPointInput_0, camshapeTool_0, wpfcamCanvas_1, list_1);
                        if (list8 != null && list8.Count > 0)
                        {
                            list.AddRange(list8);
                        }
                        List<LeadPoint>? list9 = CreateOpenShapeLeadPoints(newLeadPointInput_0, OpenShapeHelper.GetOpenShapesWithoutPointTool(camshapeTool_0.CAMShapeParam.OpenShapes));
                        if (list9 != null && list9.Count > 0)
                        {
                            list.AddRange(list9);
                        }
                        CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
                        if (newLeadPointInput_0.CanGenerateLeadOppositeToCuttingStrategy)
                        {
                            unitPoint = CuttingOrderHelper.GetTopLeftCorner(closedShapeOuterLayer);
                        }
                        newLeadPointInput_0.LeadLocationStrategy = CuttingOrderHelper.GetLeadLocationStrategy(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, unitPoint, unitPoint_, newLeadPointInput_0.CanGenerateLeadOppositeToCuttingStrategy);
                        newLeadPointInput_0.TargetShape = closedShapeOuterLayer;
                        if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            if (CutEdgeNotCutEdgeHelper.HasModes(closedShapeOuterLayer))
                            {
                                LeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint = GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput_0, closedShapeOuterLayer);
                                if (cutEdgeNotCutEdgeCloseShapeLeadPoint == null)
                                {
                                    continue;
                                }
                                list.Add(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                            }
                            else if (IsSlicingCommoncut(configurationSettings))
                            {
                                List<CAMShapeTool> list10 = [.. list_1.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId)];
                                List<CloseShapeTool> list_6 = [.. list10.Select(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer())];
                                LeadPoint? leadPoint = CreateCommonCutLeadPointForContours(newLeadPointInput_0, list_6, UnitPoint.Empty);
                                if (leadPoint != null)
                                {
                                    if (leadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
                                    {
                                        continue;
                                    }
                                    Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list10, wpfcamCanvas_1);
                                    foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
                                    {
                                        if (item.Key != null)
                                        {
                                            autoOrderedCommonCutCloseShapeLeadPoint_0.PartQtyDetails.Add(item.Key.RequirePart().Id, item.Value);
                                        }
                                    }
                                    list10.ForEach(cAMShapeTool =>
                                    {
                                        autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Add(cAMShapeTool.UniqueID);
                                    });
                                    _ = list10.Remove(camshapeTool_0);
                                    foreach (CAMShapeTool item2 in list10.ToList())
                                    {
                                        newLeadPointInput_0.TargetCamShape = item2;
                                        List<LeadPoint>? list11 = CreateInnerContourLeadPoints(newLeadPointInput_0, item2, wpfcamCanvas_1, list_1);
                                        if (list11 != null && list11.Count > 0)
                                        {
                                            list.AddRange(list11);
                                        }
                                        list9 = CreateOpenShapeLeadPointsForPart(newLeadPointInput_0, item2);
                                        if (list9 != null && list9.Count > 0)
                                        {
                                            list.AddRange(list9);
                                        }
                                        _ = list5.Remove(item2);
                                    }
                                    list.Add(leadPoint);
                                }
                            }
                            else
                            {
                                if (HasCommonCutLeadPointFor(camshapeTool_0, list, [.. wpfcamCanvas_1.ToolPath]))
                                {
                                    continue;
                                }
                                LeadPoint? leadPoint2 = CreateAutoOrderedCommonCutLeadPoint(newLeadPointInput_0, closedShapeOuterLayer);
                                if (leadPoint2 == null)
                                {
                                    continue;
                                }
                                list.Add(leadPoint2);
                            }
                        }
                        else
                        {
                            List<LeadPoint> list12 = CreateBevelLeadPointsForContour(newLeadPointInput_0, closedShapeOuterLayer);
                            if (list12.Count > 0)
                            {
                                list.AddRange(list12);
                            }
                        }
                        if (newLeadPointInput_0.CanGenerateLeadOppositeToCuttingStrategy)
                        {
                            unitPoint_ = unitPoint;
                        }
                        if (flag)
                        {
                            EnableSideCuttingForPart(camshapeTool_0);
                        }
                    }
                    return list;
                }
                return null;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                _ = Common.ShowMessage(Localization.LocalizedText.GetRequired("Cam.ToolpathGenerationFailed"));
                ExceptionHelper.LogError(exception_);
                return null;
            }
        }

        private static void CopyCircleLeadPositions(List<LeadPoint> list_0, ref List<LeadPoint> list_1)
        {
            if (list_1 == null || list_1.Count <= 0)
            {
                return;
            }
            foreach (LeadPoint leadPoint_0 in list_1)
            {
                if (leadPoint_0.OriginalDrawObject is CloseShapeTool closeShapeTool && closeShapeTool.IsCircle)
                {
                    LeadPoint? leadPoint = list_0.FirstOrDefault(leadPoint2 => leadPoint2.RequireOriginalDrawObject().Id == leadPoint_0.RequireOriginalDrawObject().Id);
                    if (leadPoint != null)
                    {
                        leadPoint_0.LiloPointOnShape = leadPoint.LiloPointOnShape;
                        leadPoint_0.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint_0.LeadOutPoint = leadPoint.LiloPointOnShape;
                    }
                }
            }
        }

        private static void StartMarkingsAtLeadPoints(List<CAMShapeTool> list_0, List<LeadPoint> list_1)
        {
            foreach (CAMShapeTool item in list_0)
            {
                CloseShapeTool closeShapeTool_ = item.CAMShapeParam.RequireClosedShapeOuterLayer();
                _ = closeShapeTool_.CloseShapeParam.DrawingObjects.Count;
                CloseShapeTool closeShapeTool_2 = closeShapeTool_.CloneWithSameId();
                StartContoursAtLeadPoint(list_1, ref closeShapeTool_, ref closeShapeTool_2);
                foreach (CloseShapeTool markingShape in item.CAMShapeParam.MarkingShapes)
                {
                    closeShapeTool_ = markingShape;
                    closeShapeTool_2 = closeShapeTool_.CloneWithSameId();
                    StartContoursAtLeadPoint(list_1, ref closeShapeTool_, ref closeShapeTool_2);
                }
            }
        }

        private static void StartContoursAtLeadPoint(List<LeadPoint> list_0, ref CloseShapeTool closeShapeTool_0, ref CloseShapeTool closeShapeTool_1)
        {
            int count = closeShapeTool_0.CloseShapeParam.DrawingObjects.Count;
            CloseShapeTool closeShapeTool_2 = closeShapeTool_0;
            try
            {
                LeadPoint? leadPoint = list_0.FirstOrDefault(leadPoint_0 => leadPoint_0.RequireOriginalDrawObject().Id == closeShapeTool_2.Id);
                if (leadPoint == null)
                {
                    return;
                }
                IDrawObject? idrawObject_ = leadPoint.DrawObjects.FirstOrDefault();
                if (closeShapeTool_2.IsCircle)
                {
                    return;
                }
                if (leadPoint.DrawObjects.Count != count)
                {
                    closeShapeTool_2.CloseShapeParam.DrawingObjects.Clear();
                    List<IDrawObject> list = leadPoint.DrawObjects.CloneWithSameId();
                    list.ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                    });
                    closeShapeTool_2.CloseShapeParam.DrawingObjects.AddRange(list);
                }
                else
                {
                    if (idrawObject_ is null)
                    {
                        return;
                    }
                    RotateContourToStartAt(idrawObject_, closeShapeTool_2, ref closeShapeTool_1);
                    if (!closeShapeTool_1.CloseShapeParam.DrawingObjects.IsNullOrEmpty())
                    {
                        closeShapeTool_2.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool_2.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void RotateContourToStartAt(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, ref CloseShapeTool closeShapeTool_1)
        {
            int count = closeShapeTool_0.CloseShapeParam.DrawingObjects.Count;
            IDrawObject? item = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject => drawObject.Id == idrawObject_0.Id);
            if (item is null)
            {
                return;
            }
            int num = closeShapeTool_0.CloseShapeParam.DrawingObjects.IndexOf(item);
            int num2 = (num - 1) % count;
            if (num2 < 0)
            {
                num2 += count;
            }
            if (num != 0)
            {
                List<IDrawObject> collection = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num2 + 1).Select(drawObject2 =>
                {
                    IDrawObject drawObject = drawObject2.Clone();
                    drawObject.Id = drawObject2.Id;
                    return drawObject;
                })];
                closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveRange(0, num2 + 1);
                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
        }

        private static List<LeadPoint>? CreateLeadPointsForParts(List<CAMShapeTool> list_0, NewLeadPointInput newLeadPointInput_0, List<CAMShapeTool> list_1, CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_2)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<LeadPoint> list = [];
            using List<CAMShapeTool>.Enumerator enumerator = list_0.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool>? func = null;
                CAMShapeTool camshapeTool_0 = enumerator.Current;
                func = cAMShapeTool => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID;
                newLeadPointInput_0.NestedShapes = [.. list_1.Where(func)];
                newLeadPointInput_0.TargetCamShape = camshapeTool_0;
                CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
                if ((!CutEdgeNotCutEdgeHelper.HasModes(closedShapeOuterLayer) || CutEdgeNotCutEdgeHelper.IsEntirelyCutEdge(closedShapeOuterLayer)) && !HasMicroJoint(closedShapeOuterLayer))
                {
                    LeadPoint? leadPoint = CreateOuterContourLeadPoint(newLeadPointInput_0, closedShapeOuterLayer);
                    if (leadPoint != null)
                    {
                        list.Add(leadPoint);
                    }
                }
                List<LeadPoint>? list2 = CreateInnerContourLeadPoints(newLeadPointInput_0, camshapeTool_0, wpfcamCanvas_1, list_2);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
            }
            return list;
        }

        private static LeadStrategyInput GetLeadStrategyInput(NewLeadPointInput newLeadPointInput_0, bool bool_2)
        {
            CommonEnums.CuttingStrategy cuttingStrategy_;
            CommonEnums.AxisDirection axisDirection_;
            CommonEnums.AxisDirection axisDirection_2;
            if (bool_2)
            {
                cuttingStrategy_ = newLeadPointInput_0.Configuration.CuttingStrategy;
                axisDirection_ = newLeadPointInput_0.Configuration.XAxisDirection;
                axisDirection_2 = newLeadPointInput_0.Configuration.YAxisDirection;
            }
            else
            {
                cuttingStrategy_ = newLeadPointInput_0.Configuration.InnerCuttingStrategy;
                axisDirection_ = newLeadPointInput_0.Configuration.InnerXAxisDirection;
                axisDirection_2 = newLeadPointInput_0.Configuration.InnerYAxisDirection;
            }
            return BuildLeadStrategyInput(cuttingStrategy_, axisDirection_, axisDirection_2);
        }

        private static LeadStrategyInput BuildLeadStrategyInput(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1)
        {
            CommonEnums.AxisDirection axisDirection_2 = (axisDirection_0 == CommonEnums.AxisDirection.Positive) ? CommonEnums.AxisDirection.Negetive : CommonEnums.AxisDirection.Positive;
            CommonEnums.AxisDirection axisDirection_3 = (axisDirection_1 == CommonEnums.AxisDirection.Positive) ? CommonEnums.AxisDirection.Negetive : CommonEnums.AxisDirection.Positive;
            return new LeadStrategyInput(cuttingStrategy_0, axisDirection_2, axisDirection_3);
        }

        private static List<CAMShapeTool> MoveInnerMarkingsToMarkingList(List<CAMShapeTool> list_0)
        {
            List<CAMShapeTool> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                if (MoveInnerMarkingsOfPart(list_0[i]) is { } item)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private static CAMShapeTool? MoveInnerMarkingsOfPart(CAMShapeTool camshapeTool_0)
        {
            CAMShapeTool? cAMShapeTool = camshapeTool_0.CloneWithSameId();
            List<CloseShapeTool> markingShapes = camshapeTool_0.CAMShapeParam.MarkingShapes;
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

        private static void SetContourAsMarking(CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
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
            closeShapeTool_0.SetOperationMode(CommonEnums.EOperationMode.Marking);
        }

        private static List<LeadPoint>? CreateMarkingLeadPointsForParts(NewLeadPointInput newLeadPointInput_0, List<CAMShapeTool> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<LeadPoint> list = [];
            foreach (CAMShapeTool item in list_0)
            {
                CAMShapeTool camshapeTool_ = newLeadPointInput_0.TargetCamShape = item;
                List<LeadPoint>? list2 = CreateMarkingLeadPointsForMarkingShapes(newLeadPointInput_0, camshapeTool_);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
            }
            return list;
        }

        private static List<LeadPoint>? CreateInnerLeadPointsForParts(NewLeadPointInput newLeadPointInput_0, List<CAMShapeTool> list_0, bool bool_2)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            Configuration configuration = newLeadPointInput_0.Configuration;
            list_0 = (!bool_2) ? CuttingOrderHelper.OrderInnerCamShapesByStrategy(configuration.InnerCuttingStrategy, configuration.InnerXAxisDirection, configuration.InnerYAxisDirection, [.. list_0]) : CuttingOrderHelper.OrderInnerCamShapesByStrategy(configuration.CuttingStrategy, configuration.XAxisDirection, configuration.YAxisDirection, [.. list_0]);
            List<LeadPoint> list = [];
            foreach (CAMShapeTool item in list_0)
            {
                List<LeadPoint>? list2 = CreateMarkingLeadPointsForPart(newLeadPointInput_0, item);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
            }
            return list;
        }

        private static List<RemnantTool> NormalizeRemnants(List<RemnantTool> list_0)
        {
            if (!list_0.IsNullOrEmpty() && list_0.Count > 1)
            {
                Dictionary<CloseShapeTool, string> dictionary = [];
                List<RemnantTool> list = [];
                foreach (RemnantTool item in list_0)
                {
                    CloseShapeTool? closeShapeTool = CreateContourFromRemnant(item);
                    if (closeShapeTool != null)
                    {
                        dictionary.Add(closeShapeTool, item.Id);
                    }
                }
                if (dictionary.Count is > 0 and < 2 and > 0)
                {
                    return list_0;
                }
                List<CloseShapeTool> list_1 = [.. dictionary.Select(keyValuePair_0 => keyValuePair_0.Key)];
                Configuration configuration = Configuration.GetConfiguration();
                List<CloseShapeTool> list2 = CuttingOrderHelper.OrderCloseShapesByStrategy(CommonEnums.CuttingStrategy.Strategy5, configuration.InnerXAxisDirection, configuration.InnerYAxisDirection, list_1);
                {
                    foreach (CloseShapeTool item2 in list2)
                    {
                        string string_0 = dictionary[item2];
                        if (list_0.FirstOrDefault(remnantTool_0 => remnantTool_0.Id == string_0) is { } remnantTool)
                        {
                            list.Add(remnantTool);
                        }
                    }
                    return list;
                }
            }
            return list_0;
        }

        private static CloseShapeTool? CreateContourFromRemnant(RemnantTool remnantTool_0)
        {
            int num = remnantTool_0.RemnantParam.Points.Length;
            RemnantParameter remnantParam = remnantTool_0.RemnantParam;
            if (remnantParam.Points.Length < 2)
            {
                return null;
            }
            if (ShapeHelper.GetDirection(remnantParam.Points) == CommonEnums.EArc3PDirection.kCW)
            {
                remnantParam.Points = [.. remnantTool_0.RemnantParam.Points.Reverse()];
            }
            List<IDrawObject> list = [];
            for (int i = 0; i < num && i != num - 1; i++)
            {
                UnitPoint p = remnantTool_0.RemnantParam.Points[i];
                UnitPoint p2 = remnantTool_0.RemnantParam.Points[i + 1];
                LineTool item = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p, p2));
                list.Add(item);
            }
            return list.IsNullOrEmpty() ? null : CloseShapeTool.CreateCloseShapeFromShapes(list);
        }

        private static List<RemnantTool> FilterRemnantsByValidity(List<RemnantTool> list_0, bool bool_2)
        {
            return !bool_2
                ? [.. list_0.Where((RemnantTool remnantTool_0) => !remnantTool_0.IsValidRemnant)]
                : [.. list_0.Where((RemnantTool remnantTool_0) => remnantTool_0.IsValidRemnant)];
        }

        private static List<LeadPoint> CreateRemnantLeadPoints(List<RemnantTool> list_0, NewLeadPointInput newLeadPointInput_0)
        {
            List<LeadPoint> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                RemnantTool remnantTool = list_0[i];
                if (remnantTool != null)
                {
                    newLeadPointInput_0.TargetShape = remnantTool;
                    RemnantLeadPoint? remnantLeadPoint = CreateLeadPoint<RemnantLeadPoint>(newLeadPointInput_0);
                    if (remnantLeadPoint != null)
                    {
                        list.Add(remnantLeadPoint);
                    }
                }
            }
            return list;
        }

        private static void SetBevelCAxisAngles(List<LeadPoint> list_0, double double_1)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            try
            {
                foreach (LeadPoint item in list_0)
                {
                    if (item is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                    {
                        foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                        {
                            if (!bevelLeadPoint.DrawObjects.IsNullOrEmpty())
                            {
                                SetTopBevelCAxisAngles(bevelLeadPoint.DrawObjects, double_1);
                                SetCAxisAngle(bevelLeadPoint.RequireLeadInObject(), double_1);
                                SetCAxisAngle(bevelLeadPoint.RequireLeadOutObject(), double_1);
                            }
                        }
                        IDrawObject? leadInObject = bevelCloseShapeLeadPoint.LeadInObject;
                        IDrawObject? leadOutObject = bevelCloseShapeLeadPoint.LeadOutObject;
                        if (leadInObject is not null && bevelCloseShapeLeadPoint.RequireLeadInObject().ShapeParam.Bevel == null)
                        {
                            SetTempBevel(leadInObject);
                        }
                        SetCAxisAngle(bevelCloseShapeLeadPoint.RequireLeadInObject(), double_1);
                        if (leadOutObject is not null && bevelCloseShapeLeadPoint.RequireLeadOutObject().ShapeParam.Bevel == null)
                        {
                            SetTempBevel(leadOutObject);
                        }
                        SetCAxisAngle(bevelCloseShapeLeadPoint.RequireLeadOutObject(), double_1);
                    }
                    else if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                        {
                            if (!cutEdgeNotCutEdgeLeadPoint.DrawObjects.IsNullOrEmpty())
                            {
                                SetTopBevelCAxisAngles(cutEdgeNotCutEdgeLeadPoint.DrawObjects, double_1);
                                SetCAxisAngle(cutEdgeNotCutEdgeLeadPoint.RequireLeadInObject(), double_1);
                                SetCAxisAngle(cutEdgeNotCutEdgeLeadPoint.RequireLeadOutObject(), double_1);
                            }
                        }
                        SetCAxisAngle(cutEdgeNotCutEdgeCloseShapeLeadPoint.RequireLeadInObject(), double_1);
                        SetCAxisAngle(cutEdgeNotCutEdgeCloseShapeLeadPoint.RequireLeadOutObject(), double_1);
                    }
                    else if (item is InnerCloseShapeLeadPoint)
                    {
                        SetTopBevelCAxisAngles(item.DrawObjects, double_1);
                        SetCAxisAngle(item.RequireLeadInObject(), double_1);
                        SetCAxisAngle(item.RequireLeadInObject(), double_1);
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static void SetTempBevel(IDrawObject idrawObject0)
        {
            CamCanvas camCanvas = MCamCanvas
                ?? throw new InvalidOperationException("A CAM canvas must be active to set a temporary bevel.");
            string string_ = MaterialThicknessRecord.FetchThicknessByMaterialThicknessID(camCanvas.ConfigurationSettings.MaterialThicknessId);
            double topHeight = string_.ConvertToDoubleSafe();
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
            ArgumentNullException.ThrowIfNull(idrawObject0);
            idrawObject0.ShapeParam.Bevel = bevel;
        }

        private static void SetTopBevelCAxisAngles(List<IDrawObject> list_0, double double_1)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject.ShapeParam.HasBevel() && drawObject.ShapeParam.HasBevel(BevelCuttingType.Top))
                {
                    SetCAxisAngle(drawObject, double_1);
                }
                else if (drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.IsTemp)
                {
                    SetCAxisAngle(drawObject, double_1);
                    drawObject.ShapeParam.DAngle = 0.0;
                }
                else
                {
                    drawObject.ShapeParam.DAngle = 0.0;
                }
            }
        }

        private static void SetCAxisAngle(IDrawObject idrawObject_0, double double_1)
        {
            if (idrawObject_0.ShapeParam.Bevel != null)
            {
                idrawObject_0.ShapeParam.Bevel.CAxisStartAngle = double_1;
                idrawObject_0.ShapeParam.Bevel.CAxisEndAngle = double_1;
                _ = idrawObject_0.ShapeParam.Bevel.IsTemp;
            }
        }

        public static UnitPoint GetRightBottomPartFindVectorPoint(List<CAMShapeTool> list0, UnitPoint unitPoint0)
        {
            if (list0.IsNullOrEmpty())
            {
                return unitPoint0;
            }
            CommonEnums.LeadLocationStrategy leadLocationStrategy_ = CommonEnums.LeadLocationStrategy.BottomRight;
            List<CAMShapeTool> list = CuttingOrderHelper.OrderCamShapesByStrategy(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Negetive, CommonEnums.AxisDirection.Positive, list0);
            if (!list.IsNullOrEmpty())
            {
                if (list.FirstOrDefault() is not { } cAMShapeTool)
                {
                    return unitPoint0;
                }
                CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloneWithSameId();
                List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
                ShapeHelper.ConnectShapes(ref list_1);
                List<IDrawObject> source = CuttingOrderHelper.ArrangeObjectsByLeadLocation(leadLocationStrategy_, list_1);
                return CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy_, source.FirstOrDefault(), CommonEnums.TryLeadAt.PointAt315Angle);
            }
            return unitPoint0;
        }

        private static List<LeadPoint>? GenerateToolPath(CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_0, List<CAMShapeTool> list_1)
        {
            try
            {
                if (list_0 != null && list_0.Count != 0)
                {
                    Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
                    list_0 = CuttingOrderHelper.OrderCamShapesByStrategy(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, [.. list_0]);
                    if (list_0 == null)
                    {
                        return null;
                    }
                    List<CAMShapeTool>? orderedShapes = ReorderCommonCutGroups(list_0);
                    if (orderedShapes is null)
                    {
                        return null;
                    }
                    list_0 = orderedShapes;
                    List<int> list = [.. list_0.Select(cAMShapeTool => cAMShapeTool.CommoncutGroupId).Distinct()];
                    if (list.Count > 0)
                    {
                        foreach (int int_0 in list)
                        {
                            if (int_0 != CommonConstants.DefaultCommonCutGroupId)
                            {
                                List<CAMShapeTool> list_2 = [.. list_1.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == int_0)];
                                CommonCutBySelectionCommand.PrepeareShapeForToolPathGeneration(list_2);
                            }
                        }
                    }
                    List<LeadPoint> list2 = [];
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint = UnitPoint.Empty;
                    List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
                    NewLeadPointInput newLeadPointInput_0 = new(null, null, null, LeadPointValidityInput.EnableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
                    if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.CAM))
                    {
                        if (list_0.Any(BevelShapeHelper.HasAnyBevelCloseShape))
                        {
                            newLeadPointInput_0.BevelCutProcess = SelectBevelCutProcess();
                        }
                    }
                    else if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
                    {
                        newLeadPointInput_0.BevelCutProcess = BevelCutProcessType.OnePiercing;
                    }
                    bool flag = !newLeadPointInput_0.BevelCutProcess.IsOnePiercing();
                    for (int num = 0; num < list_0.Count; num++)
                    {
                        if (!newLeadPointInput_0.Validity.IsAllowedToContinue)
                        {
                            break;
                        }
                        SetLeadOnPartIntersectionValidationParameters();
                        CAMShapeTool camshapeTool_0 = list_0[num];
                        newLeadPointInput_0.TargetCamShape = camshapeTool_0;
                        if (flag)
                        {
                            DisableSideCuttingForPart(camshapeTool_0);
                        }
                        else
                        {
                            EnableSideCuttingForPart(camshapeTool_0);
                        }
                        newLeadPointInput_0.NestedShapes = list_0.Count == list_1.Count
                            ? [.. list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID)]
                            : [.. list_1.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID)];
                        List<LeadPoint>? list3 = CreateMarkingLeadPointsForMarkingShapes(newLeadPointInput_0, camshapeTool_0);
                        if (list3 != null && list3.Count > 0)
                        {
                            list2.AddRange(list3);
                        }
                        List<LeadPoint>? list4 = CreateOpenShapeLeadPoints(newLeadPointInput_0, OpenShapeHelper.GetOpenShapesForPointTool(camshapeTool_0.CAMShapeParam.OpenShapes));
                        if (list4 != null && list4.Count > 0)
                        {
                            list2.AddRange(list4);
                        }
                        List<LeadPoint>? list5 = CreateInnerContourLeadPoints(newLeadPointInput_0, camshapeTool_0, wpfcamCanvas_1, list_1);
                        if (list5 != null && list5.Count > 0)
                        {
                            list2.AddRange(list5);
                        }
                        List<LeadPoint>? list6 = CreateOpenShapeLeadPoints(newLeadPointInput_0, OpenShapeHelper.GetOpenShapesWithoutPointTool(camshapeTool_0.CAMShapeParam.OpenShapes));
                        if (list6 != null && list6.Count > 0)
                        {
                            list2.AddRange(list6);
                        }
                        CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
                        if (newLeadPointInput_0.CanGenerateLeadOppositeToCuttingStrategy)
                        {
                            unitPoint = CuttingOrderHelper.GetTopLeftCorner(closedShapeOuterLayer);
                        }
                        newLeadPointInput_0.LeadLocationStrategy = CuttingOrderHelper.GetLeadLocationStrategy(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, unitPoint, unitPoint_, newLeadPointInput_0.CanGenerateLeadOppositeToCuttingStrategy);
                        newLeadPointInput_0.TargetShape = closedShapeOuterLayer;
                        if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            if (CutEdgeNotCutEdgeHelper.HasModes(closedShapeOuterLayer))
                            {
                                LeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint = GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput_0, closedShapeOuterLayer);
                                if (cutEdgeNotCutEdgeCloseShapeLeadPoint == null)
                                {
                                    continue;
                                }
                                list2.Add(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                            }
                            else if (IsSlicingCommoncut(configurationSettings))
                            {
                                List<CAMShapeTool> list7 = [.. list_1.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId)];
                                List<CloseShapeTool> list_3 = [.. list7.Select(cAMShapeTool => cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer())];
                                LeadPoint? leadPoint = CreateCommonCutLeadPointForContours(newLeadPointInput_0, list_3, UnitPoint.Empty);
                                if (leadPoint != null)
                                {
                                    if (leadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
                                    {
                                        continue;
                                    }
                                    Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list7, wpfcamCanvas_1);
                                    foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
                                    {
                                        if (item.Key != null)
                                        {
                                            autoOrderedCommonCutCloseShapeLeadPoint_0.PartQtyDetails.Add(item.Key.RequirePart().Id, item.Value);
                                        }
                                    }
                                    list7.ForEach(cAMShapeTool =>
                                    {
                                        autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Add(cAMShapeTool.UniqueID);
                                    });
                                    _ = list7.Remove(camshapeTool_0);
                                    foreach (CAMShapeTool item2 in list7.ToList())
                                    {
                                        newLeadPointInput_0.TargetCamShape = item2;
                                        list3 = CreateMarkingLeadPointsForMarkingShapes(newLeadPointInput_0, item2);
                                        if (list3 != null && list3.Count > 0)
                                        {
                                            list2.AddRange(list3);
                                        }
                                        List<LeadPoint>? list8 = CreateInnerContourLeadPoints(newLeadPointInput_0, item2, wpfcamCanvas_1, list_1);
                                        if (list8 != null && list8.Count > 0)
                                        {
                                            list2.AddRange(list8);
                                        }
                                        list6 = CreateOpenShapeLeadPointsForPart(newLeadPointInput_0, item2);
                                        if (list6 != null && list6.Count > 0)
                                        {
                                            list2.AddRange(list6);
                                        }
                                        _ = list_0.Remove(item2);
                                    }
                                    list2.Add(leadPoint);
                                }
                            }
                            else
                            {
                                if (HasCommonCutLeadPointFor(camshapeTool_0, list2, [.. wpfcamCanvas_1.ToolPath]))
                                {
                                    continue;
                                }
                                LeadPoint? leadPoint2 = CreateAutoOrderedCommonCutLeadPoint(newLeadPointInput_0, closedShapeOuterLayer);
                                if (leadPoint2 == null)
                                {
                                    continue;
                                }
                                list2.Add(leadPoint2);
                            }
                        }
                        else
                        {
                            List<LeadPoint> list9 = CreateBevelLeadPointsForContour(newLeadPointInput_0, closedShapeOuterLayer);
                            if (list9.Count > 0)
                            {
                                list2.AddRange(list9);
                            }
                        }
                        if (newLeadPointInput_0.CanGenerateLeadOppositeToCuttingStrategy)
                        {
                            unitPoint_ = unitPoint;
                        }
                        if (flag)
                        {
                            EnableSideCuttingForPart(camshapeTool_0);
                        }
                    }
                    return list2;
                }
                return null;
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                _ = Common.ShowMessage(Localization.LocalizedText.GetRequired("Cam.ToolpathGenerationFailed"));
                ExceptionHelper.LogError(exception_);
                return null;
            }
        }

        private static void DisableSideCuttingForPart(CAMShapeTool camshapeTool_0)
        {
            foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                BevelShapeHelper.DisableSideCutting(drawingObject, bool1: true);
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    BevelShapeHelper.DisableSideCutting(drawingObject2, bool1: false);
                }
            }
        }

        private static void EnableSideCuttingForPart(CAMShapeTool camshapeTool_0)
        {
            foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects)
            {
                BevelShapeHelper.EnableSideCutting(drawingObject, bool1: true);
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    BevelShapeHelper.EnableSideCutting(drawingObject2, bool1: false);
                }
            }
        }

        private static List<CAMShapeTool>? ReorderCommonCutGroups(List<CAMShapeTool> list_0)
        {
            if (list_0 != null && list_0.Count >= 2)
            {
                List<int> list = [];
                foreach (CAMShapeTool camshapeTool_0 in list_0.ToList())
                {
                    if (camshapeTool_0.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId || list.Exists(int_0 => int_0 == camshapeTool_0.CommoncutGroupId))
                    {
                        continue;
                    }
                    List<CAMShapeTool> list2 = [.. list_0.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId)];
                    if (list2 == null || list2.Count == 0)
                    {
                        continue;
                    }
                    int num = list_0.IndexOf(list2.First());
                    if (num >= 0)
                    {
                        list2.ForEach(item =>
                        {
                            _ = list_0.Remove(item);
                        });
                        list_0.InsertRange(num, list2);
                        list.Add(camshapeTool_0.CommoncutGroupId);
                    }
                }
                return list_0;
            }
            return list_0;
        }

        private static List<LeadPoint>? CreateMarkingLeadPointsForMarkingShapes(NewLeadPointInput newLeadPointInput_0, CAMShapeTool camshapeTool_0)
        {
            if (newLeadPointInput_0 != null && camshapeTool_0 != null)
            {
                List<LeadPoint> list_ = [];
                List<ContourNode>? list_2 = ContourHierarchy.Smethod_0([.. camshapeTool_0.CAMShapeParam.MarkingShapes]);
                CreateLeadPointsByContourOrder(bool_2: true, newLeadPointInput_0, list_2, CreateMarkingLeadPoint, ref list_);
                return list_;
            }
            return null;
        }

        private static List<LeadPoint>? CreateMarkingLeadPointsForPart(NewLeadPointInput newLeadPointInput_0, CAMShapeTool camshapeTool_0)
        {
            if (newLeadPointInput_0 != null && camshapeTool_0 != null)
            {
                List<LeadPoint> list_ = [];
                newLeadPointInput_0.TargetCamShape = camshapeTool_0;
                LeadPoint? leadPoint = CreateMarkingLeadPoint(newLeadPointInput_0, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                if (leadPoint != null)
                {
                    list_.Add(leadPoint);
                }
                List<CloseShapeTool> list = [.. camshapeTool_0.CAMShapeParam.MarkingShapes.ToList()];
                List<ContourNode>? list_2 = ContourHierarchy.Smethod_0(list);
                CreateLeadPointsByContourOrder(bool_2: true, newLeadPointInput_0, list_2, CreateMarkingLeadPoint, ref list_);
                return list_;
            }
            return null;
        }

        private static List<LeadPoint>? CreateOpenShapeLeadPointsForPart(NewLeadPointInput newLeadPointInput_0, CAMShapeTool camshapeTool_0)
        {
            if (newLeadPointInput_0 != null && camshapeTool_0 != null)
            {
                List<LeadPoint> list_ = [];
                List<ContourNode>? list_2 = ContourHierarchy.Smethod_0([.. camshapeTool_0.CAMShapeParam.OpenShapes]);
                CreateLeadPointsByContourOrder(bool_2: true, newLeadPointInput_0, list_2, CreateOpenShapeLeadPoint, ref list_);
                return list_;
            }
            return null;
        }

        private static List<LeadPoint>? CreateOpenShapeLeadPoints(NewLeadPointInput newLeadPointInput_0, List<CloseShapeTool>? list_0)
        {
            if (newLeadPointInput_0 != null && !list_0.IsNullOrEmpty())
            {
                List<LeadPoint> list_1 = [];
                List<ContourNode>? list_2 = ContourHierarchy.Smethod_0([.. list_0]);
                CreateLeadPointsByContourOrder(bool_2: true, newLeadPointInput_0, list_2, CreateOpenShapeLeadPoint, ref list_1);
                return list_1;
            }
            return null;
        }

        private static List<LeadPoint>? CreateInnerContourLeadPoints(NewLeadPointInput newLeadPointInput_0, CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_0)
        {
            List<CloseShapeTool> list = CuttingOrderHelper.OrderCloseShapesByStrategy(newLeadPointInput_0.Configuration.InnerCuttingStrategy, newLeadPointInput_0.Configuration.InnerXAxisDirection, newLeadPointInput_0.Configuration.InnerYAxisDirection, [.. camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects]);
            if (list != null && list.Count != 0)
            {
                List<LeadPoint> list2 = [];
                for (int i = 0; i < list.Count; i++)
                {
                    CloseShapeTool closeShapeTool = list[i];
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    if (closeShapeTool.Children.Count > 0)
                    {
                        List<LeadPoint>? list3 = GenerateToolPath(wpfcamCanvas_1, closeShapeTool.Children, list_0);
                        if (list3 != null && list3.Count > 0)
                        {
                            list2.AddRange(list3);
                        }
                    }
                    List<LeadPoint> list4 = CreateBevelLeadPointsInSequence(newLeadPointInput_0, closeShapeTool);
                    if (list4.Count > 0)
                    {
                        list2.AddRange(list4);
                    }
                }
                return list2;
            }
            return null;
        }

        private static List<LeadPoint> CreateBevelLeadPointsInSequence(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            List<LeadPoint> list = [];
            List<BevelCuttingType> list_0 = CloseShapeCuttingSequence.GetBevelCuttingSequence(closeShapeTool_0.CloseShapeCuttingSequence);
            bool flag = false;
            bool flag2 = false;
            if (HasVaryingBevelSideHeight(closeShapeTool_0) && BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0))
            {
                flag = LeadPoint.HasSideAndBevelTransition(closeShapeTool_0);
            }
            if (flag)
            {
                flag2 = true;
                List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (drawObject != null && drawObject.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                    {
                        flag2 = false;
                        break;
                    }
                }
            }
            foreach (BevelCuttingType item in list_0)
            {
                LeadPoint? leadPoint = null;
                switch (item)
                {
                    case BevelCuttingType.Side:
                        if (!HasVaryingBevelSideHeight(closeShapeTool_0))
                        {
                            continue;
                        }
                        leadPoint = CreateCutEdgeNotCutEdgeLeadPoint(newLeadPointInput_0, closeShapeTool_0);
                        break;
                    case BevelCuttingType.Top:
                        if (!flag2)
                        {
                            leadPoint = CreateTopBevelLeadPoint(newLeadPointInput_0, closeShapeTool_0);
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if (!flag2)
                        {
                            leadPoint = CreateBottomBevelLeadPoint(newLeadPointInput_0, closeShapeTool_0);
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

        private static List<LeadPoint> CreateBevelLeadPointsForContour(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            List<LeadPoint> list = [];
            LeadPoint? leadPoint = null;
            bool flag = false;
            bool flag2 = false;
            bool flag3;
            if ((flag3 = HasVaryingBevelSideHeight(closeShapeTool_0)) && BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0))
            {
                flag = LeadPoint.HasSideAndBevelTransition(closeShapeTool_0);
            }
            if (flag)
            {
                flag2 = true;
                List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (drawObject != null && drawObject.ShapeParam.Bevel != null && !LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                    {
                        flag2 = false;
                        break;
                    }
                }
            }
            List<BevelCuttingType> list_0 = CloseShapeCuttingSequence.GetBevelCuttingSequence(closeShapeTool_0.CloseShapeCuttingSequence);
            foreach (BevelCuttingType item in list_0)
            {
                switch (item)
                {
                    case BevelCuttingType.Side:
                        if (!flag3)
                        {
                            continue;
                        }
                        leadPoint = CutEdgeNotCutEdgeHelper.HasModes(closeShapeTool_0) && !CutEdgeNotCutEdgeHelper.IsEntirelyCutEdge(closeShapeTool_0)
                            ? GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput_0, closeShapeTool_0)
                            : (!HasMicroJoint(closeShapeTool_0)) ? CreateOuterContourLeadPoint(newLeadPointInput_0, closeShapeTool_0) : CreateMicroJointLeadPoint(newLeadPointInput_0, closeShapeTool_0);
                        break;
                    case BevelCuttingType.Top:
                        if (!flag2)
                        {
                            leadPoint = CreateTopBevelLeadPoint(newLeadPointInput_0, closeShapeTool_0);
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if (!flag2)
                        {
                            leadPoint = CreateBottomBevelLeadPoint(newLeadPointInput_0, closeShapeTool_0);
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

        internal static bool TryFindMatchingLeadOnMirroredPart(LeadPoint leadPoint_0, LeadPoint leadPoint_1, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1)
        {
            CAMShapeTool camShape = leadPoint_0.RequireCamShape();
            UnitPoint centerOfGravityPoint = camShape.CenterOfGravityPoint;
            Configuration configuration = Configuration.GetConfiguration();
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            UnitPoint unitPoint_3 = UnitPoint.Empty;
            UnitPoint unitPoint_4 = UnitPoint.Empty;
            double num = 0.0;
            if (camShape.RotationAngle != 0.0)
            {
                num = camShape.RotationAngle;
                unitPoint_1 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, (double)configuration.FirstRotation - num);
                unitPoint_2 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, (double)configuration.SecondRotation - num);
                unitPoint_3 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
                unitPoint_4 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, (double)configuration.FourthRotation - num);
            }
            else
            {
                switch (camShape.Rotation)
                {
                    case 0:
                    case 1:
                        num = configuration.FirstRotation;
                        unitPoint_1 = unitPoint_0;
                        unitPoint_2 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                        unitPoint_3 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                        unitPoint_4 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                        break;
                    case 2:
                        num = configuration.SecondRotation;
                        unitPoint_1 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                        unitPoint_2 = unitPoint_0;
                        unitPoint_3 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                        unitPoint_4 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                        break;
                    case 3:
                        num = configuration.ThirdRotation;
                        unitPoint_1 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                        unitPoint_2 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                        unitPoint_3 = unitPoint_0;
                        unitPoint_4 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                        break;
                    case 4:
                        num = configuration.FourthRotation;
                        unitPoint_1 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                        unitPoint_2 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                        unitPoint_3 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                        unitPoint_4 = unitPoint_0;
                        break;
                    default:
                        break;
                }
            }
            UnitPoint unitPoint_5 = MapPointBetweenParts(camShape, leadPoint_1.RequireCamShape(), centerOfGravityPoint, unitPoint_0, unitPoint_1, unitPoint_2, unitPoint_3, unitPoint_4, num);
            if (unitPoint_5.IsNullOrEmpty())
            {
                return false;
            }
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(wpfcamCanvas_1, unitPoint_5);
            return leadPoint != null && IsLeadEditable(leadPoint.OriginalLeadPoint) && (leadPoint.OriginalLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint || !leadPoint.IsLeadOutSelected || !ShapeHelper.GetShapeLength(leadPoint.RequireOriginalChildLeadPoint().LeadOutObject).EqualsInPrecision4(0.0)) && HasSameChildLeadIn(leadPoint, leadPoint_1);
        }

        internal static bool TryFindMatchingLeadOnContour(LeadPoint leadPoint_1, CloseShapeTool? closeShapeTool_0, CloseShapeTool? closeShapeTool_1, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1)
        {
            if (closeShapeTool_1 != null && closeShapeTool_0 != null)
            {
                UnitPoint unitPoint = unitPoint_0;
                if (!closeShapeTool_1.RotationAngle.EqualsInPrecision4(0.0))
                {
                    unitPoint = PointHelper.GetRotatedPoint(unitPoint, closeShapeTool_0.CenterOfGravityPoint, 0.0 - closeShapeTool_1.RotationAngle);
                }
                UnitPoint unitPoint2 = closeShapeTool_1.CenterOfGravityPoint - closeShapeTool_0.CenterOfGravityPoint;
                UnitPoint unitPoint_1 = unitPoint + unitPoint2;
                if (unitPoint_1.IsNullOrEmpty())
                {
                    return false;
                }
                SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(wpfcamCanvas_1, unitPoint_1);
                return leadPoint != null && IsLeadEditable(leadPoint.OriginalLeadPoint) && (leadPoint.OriginalLeadPoint is not AutoOrderedCommonCutCloseShapeLeadPoint || !leadPoint.IsLeadOutSelected || !ShapeHelper.GetShapeLength(leadPoint.RequireOriginalChildLeadPoint().LeadOutObject).EqualsInPrecision4(0.0)) && HasSameChildLeadIn(leadPoint, leadPoint_1);
            }
            return false;
        }

        private static bool HasSameChildLeadIn(SelectedLeadPoint selectedLeadPoint_0, LeadPoint leadPoint_0)
        {
            return selectedLeadPoint_0.OriginalChildLeadPoint is { } child && child.LeadInPoint.EqualsInPrecision4(leadPoint_0.LeadInPoint);
        }

        private static bool IsLeadEditable(LeadPoint leadPoint_0)
        {
            return leadPoint_0 is not MarkingShapeLeadPoint or OpenShapeLeadPoint
                && (leadPoint_0 is not CutEdgeNotCutEdgeCloseShapeLeadPoint { OriginalDrawObject: CloseShapeTool contour }
                    || !CommonCutHelper.HasCommonCut(contour));
        }

        internal static CommonEnums.LeadPointType GetLeadPointType(LeadPoint leadPoint_0)
        {
            return leadPoint_0 is OriginLeadPoint
                ? CommonEnums.LeadPointType.OriginLeadPoint
                : leadPoint_0 is OuterCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.OuterCloseShapeLeadPoint
                : leadPoint_0 is InnerCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.InnerCloseShapeLeadPoint
                : leadPoint_0 is MarkingShapeLeadPoint
                ? CommonEnums.LeadPointType.MarkingShapeLeadPoint
                : leadPoint_0 is OpenShapeLeadPoint
                ? CommonEnums.LeadPointType.OpenShapeLeadPoint
                : leadPoint_0 is MicroJointCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.MicroJointCloseShapeLeadPoint
                : leadPoint_0 is MicroJointLeadPoint
                ? CommonEnums.LeadPointType.MicroJointLeadPoint
                : leadPoint_0 is AutoCommonCutLeadPoint
                ? CommonEnums.LeadPointType.AutoCommonCutLeadPoint
                : leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.AutoOrderedCommonCutCloseShapeLeadPoint
                : leadPoint_0 is AutoOrderedCommonCutLeadPoint
                ? CommonEnums.LeadPointType.AutoOrderedCommonCutLeadPoint
                : leadPoint_0 is CommonCutLeadPoint
                ? CommonEnums.LeadPointType.CommonCutLeadPoint
                : leadPoint_0 is GroupedCommonCutLeadPoint
                ? CommonEnums.LeadPointType.GroupedCommonCutLeadPoint
                : leadPoint_0 is ManualCommonCutLeadPoint
                ? CommonEnums.LeadPointType.ManualCommonCutLeadPoint
                : leadPoint_0 is BevelCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.BevelCloseShapeLeadPoint
                : leadPoint_0 is BevelLeadPoint
                ? CommonEnums.LeadPointType.BevelLeadPoint
                : leadPoint_0 is LastCutCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.LastCutCloseShapeLeadPoint
                : leadPoint_0 is LastCutEdgeLeadPoint
                ? CommonEnums.LeadPointType.LastCutEdgeLeadPoint
                : leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint
                ? CommonEnums.LeadPointType.CutEdgeNotCutEdgeCloseShapeLeadPoint
                : leadPoint_0 is CutEdgeNotCutEdgeLeadPoint
                ? CommonEnums.LeadPointType.CutEdgeNotCutEdgeLeadPoint
                : leadPoint_0 is RemnantLeadPoint ? CommonEnums.LeadPointType.RemnantLeadPoint : CommonEnums.LeadPointType.OriginLeadPoint;
        }

        internal static void ReplaceSelectedLeadPoint(CamCanvas wpfcamCanvas_1, ToolPath toolPath_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            ReplaceLeadPointWithUndo(wpfcamCanvas_1, toolPath_0, selectedLeadPoint_0.OriginalLeadPoint, selectedLeadPoint_0.LeadPoint, selectedLeadPoint_0.LeadPointIndex);
        }

        internal static void ReplaceLeadPointWithUndo(CamCanvas wpfcamCanvas_1, ToolPath toolPath_0, LeadPoint leadPoint_0, LeadPoint? leadPoint_1, int int_0)
        {
            if (leadPoint_0 != null && leadPoint_1 != null)
            {
                leadPoint_1.SetLeadObject();
                wpfcamCanvas_1.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    toolPath_0[int_0] = leadPoint_0;
                });
                toolPath_0[int_0] = leadPoint_1;
            }
        }

        internal static void ReplaceLeadPointsWithUndo(CamCanvas wpfcamCanvas_1, ToolPath toolPath_0, Dictionary<int, LeadPoint> dictionary_0, bool bool_2)
        {
            if (dictionary_0.IsNullOrEmpty())
            {
                return;
            }
            if (bool_2)
            {
                foreach (KeyValuePair<int, LeadPoint> item in dictionary_0)
                {
                    toolPath_0[item.Key] = item.Value;
                }
                return;
            }
            wpfcamCanvas_1.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                foreach (KeyValuePair<int, LeadPoint> item2 in dictionary_0)
                {
                    toolPath_0[item2.Key] = item2.Value;
                }
            });
        }

        internal static CloseShapeTool? GetBevelContour(LeadPoint? leadPoint_0, BevelCuttingType bevelCuttingType_0)
        {
            if (leadPoint_0 == null)
            {
                return null;
            }
            List<IDrawObject>? list = leadPoint_0 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_
                ? BevelShapeHelper.Smethod7(bevelCloseShapeLeadPoint_)
                : leadPoint_0 is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_
                    ? LastCutEdgeHelper.Smethod1(lastCutCloseShapeLeadPoint_, bevelCuttingType_0)
                    : leadPoint_0 is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_
                    ? MicroJointHelper.Smethod_6(microJointCloseShapeLeadPoint_)
                    : leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_
                    ? ShapeHelper.GetChildLeadObjects(autoOrderedCommonCutCloseShapeLeadPoint_)
                    : leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint
                    ? cutEdgeNotCutEdgeCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side)
                    : leadPoint_0.DrawObjects;
            if (list != null && list.Count != 0)
            {
                CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(leadPoint_0.OriginalDrawObject as CloseShapeTool);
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

        internal static LeadPoint? CloneLeadPoint(LeadPoint? leadPoint_0)
        {
            return leadPoint_0?.Clone() as LeadPoint;
        }

        public static bool MirrorLeadPoint(IDrawObject idrawObject0, CAMShapeTool camshapeTool0, UnitPoint unitPoint0, CamCanvas wpfcamCanvas1, bool bool2, ref bool bool3, ToolPath? toolPath0 = null)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            ArgumentNullException.ThrowIfNull(wpfcamCanvas1);
            LeadPointValidityInput leadPointValidityInput = new(bool3);
            bool result = ApplyMirroredLeadMove(idrawObject0, camshapeTool0, unitPoint0, wpfcamCanvas1, bool2, leadPointValidityInput, toolPath0);
            bool3 = leadPointValidityInput.IsCheckIntersectionWithOtherShapes;
            return result;
        }

        private static bool ApplyMirroredLeadMove(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1, bool bool_2, LeadPointValidityInput leadPointValidityInput_0, ToolPath? toolPath_0 = null)
        {
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            ToolPath toolPath = toolPath_0 ?? wpfcamCanvas_1.ToolPath;
            double num = wpfcamCanvas_1.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            int num2 = -1;
            LeadPoint? leadPoint = toolPath.FindLeadPoint(idrawObject_0);
            if (leadPoint == null && idrawObject_0 is CloseShapeTool closeShapeTool2)
            {
                CloseShapeTool? closeShapeTool = closeShapeTool2;
                bool isOuterShape = closeShapeTool.IsOuterShape;
                int num3 = toolPath.FindIndex(leadPoint_0 => leadPoint_0.CamShape == camshapeTool_0 && leadPoint_0 is AutoCommonCutLeadPoint);
                if (!isOuterShape || num3 <= -1)
                {
                    return false;
                }
                leadPoint = toolPath[num3];
            }
            else if (leadPoint == null)
            {
                return false;
            }
            num2 = toolPath.IndexOf(leadPoint);
            List<CAMShapeTool> list = [.. from cAMShapeTool in wpfcamCanvas_1.GetCurrentCamShapes()
                                       where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                       select cAMShapeTool];
            if (num2 < 0)
            {
                LeadPoint? leadPoint2 = CreateManualLeadPoint(idrawObject_0, camshapeTool_0, unitPoint_0, toolPath, out int int_, num, bool_2, list, configurationSettings, leadPointValidityInput_0);
                if (leadPoint2 != null)
                {
                    if (!AreLeadPointsInsideSheet(leadPoint2))
                    {
                        return false;
                    }
                    toolPath.Insert(int_, leadPoint2);
                    return true;
                }
            }
            else
            {
                if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = wpfcamCanvas_1;
                    bool result = TryMoveMirroredLeadPoint(wpfcamCanvas_1, leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, list, leadPointValidityInput_0);
                    AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = null;
                    return result;
                }
                if (leadPoint is LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint2)
                {
                    LeadPoint? leadPoint3 = null;
                    LeadPoint? leadPoint4 = null;
                    LeadPoint? leadPoint5 = null;
                    List<LeadPoint> list2 = [];
                    NewLeadPointInput newLeadPointInput_ = new(null, camshapeTool_0, list, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configurationSettings);
                    List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
                    foreach (BevelCuttingType item in bevelCuttingSequence)
                    {
                        switch (item)
                        {
                            case BevelCuttingType.Side:
                                if (HasVaryingBevelSideHeight(lastCutCloseShapeLeadPoint2.OriginalSideCloseShape))
                                {
                                    leadPoint4 = CreateMovedLeadPoint(leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, bool_2, list, leadPointValidityInput_0);
                                    if (!AreLeadPointsInsideSheet(leadPoint4))
                                    {
                                        return false;
                                    }
                                    if (leadPoint4 != null)
                                    {
                                        list2.Add(leadPoint4);
                                    }
                                }
                                break;
                            case BevelCuttingType.Top:
                                if (leadPoint.OriginalDrawObject is not CloseShapeTool topCloseShape)
                                {
                                    break;
                                }
                                leadPoint3 = CreateTopBevelLeadPoint(newLeadPointInput_, topCloseShape);
                                if (leadPoint3 != null)
                                {
                                    if (!AreLeadPointsInsideSheet(leadPoint3))
                                    {
                                        return false;
                                    }
                                    list2.Add(leadPoint3);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                if (leadPoint.OriginalDrawObject is not CloseShapeTool bottomCloseShape)
                                {
                                    break;
                                }
                                leadPoint5 = CreateBottomBevelLeadPoint(newLeadPointInput_, bottomCloseShape);
                                if (leadPoint5 != null)
                                {
                                    if (!AreLeadPointsInsideSheet(leadPoint5))
                                    {
                                        return false;
                                    }
                                    list2.Add(leadPoint5);
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    if (list2 != null && list2.Count != 0)
                    {
                        if (CheckIndexAccessible(num2, toolPath.Count))
                        {
                            toolPath.RemoveAt(num2);
                        }
                        for (int num4 = 0; num4 < list2.Count; num4++)
                        {
                            if (num2 >= toolPath.Count)
                            {
                                toolPath.Add(list2[num4]);
                            }
                            else
                            {
                                toolPath.Insert(num2, list2[num4]);
                            }
                            num2++;
                        }
                        return true;
                    }
                    return false;
                }
                LeadPoint? leadPoint6 = CreateMovedLeadPoint(leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, bool_2, list, leadPointValidityInput_0);
                if (leadPoint6 != null)
                {
                    if (!AreLeadPointsInsideSheet(leadPoint6))
                    {
                        return false;
                    }
                    toolPath[num2] = leadPoint6;
                    if (camshapeTool_0.CAMShapeParam.CommonCutObjects.Count > 0 && wpfcamCanvas_1.CurrentCommand is RepeatLeadOnIdenticalPartsCommand)
                    {
                        toolPath = CommonCutLeadHelper.PlaceMatchingLeads(camshapeTool_0, wpfcamCanvas_1, idrawObject_0 as CloseShapeTool, unitPoint_0, toolPath);
                    }
                    return true;
                }
                NewLeadPointInput newLeadPointInput_2 = new(idrawObject_0, camshapeTool_0, list, leadPointValidityInput_0, null, configurationSettings);
                CommonEnums.LeadPointType leadPointType_ = GetLeadPointType(leadPoint);
                LeadPoint? leadPoint7 = CreateLeadPointOfType(newLeadPointInput_2, leadPointType_);
                if (leadPoint7 != null)
                {
                    toolPath[num2] = leadPoint7;
                    return true;
                }
            }
            return false;
        }

        private static LeadPoint? CreateLeadPointOfType(NewLeadPointInput newLeadPointInput_0, CommonEnums.LeadPointType leadPointType_0)
        {
            LeadPoint? result = null;
            switch (leadPointType_0)
            {
                case CommonEnums.LeadPointType.OuterCloseShapeLeadPoint:
                    result = CreateLeadPoint<OuterCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.InnerCloseShapeLeadPoint:
                    result = CreateLeadPoint<InnerCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.MarkingShapeLeadPoint:
                    result = CreateLeadPoint<MarkingShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.OpenShapeLeadPoint:
                    result = CreateLeadPoint<OpenShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.MicroJointCloseShapeLeadPoint:
                    result = CreateLeadPoint<MicroJointCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.MicroJointLeadPoint:
                    result = CreateLeadPoint<MicroJointLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.AutoCommonCutLeadPoint:
                    result = CreateLeadPoint<AutoCommonCutLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.AutoOrderedCommonCutCloseShapeLeadPoint:
                    result = CreateLeadPoint<AutoOrderedCommonCutCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.AutoOrderedCommonCutLeadPoint:
                    result = CreateLeadPoint<AutoOrderedCommonCutLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.CommonCutLeadPoint:
                    result = CreateLeadPoint<CommonCutLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.GroupedCommonCutLeadPoint:
                    result = CreateLeadPoint<GroupedCommonCutLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.ManualCommonCutLeadPoint:
                    result = CreateLeadPoint<ManualCommonCutLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.BevelCloseShapeLeadPoint:
                    result = CreateLeadPoint<BevelCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.BevelLeadPoint:
                    result = CreateLeadPoint<BevelLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.LastCutCloseShapeLeadPoint:
                    result = CreateLeadPoint<LastCutCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.LastCutEdgeLeadPoint:
                    result = CreateLeadPoint<LastCutEdgeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.RemnantLeadPoint:
                    result = CreateLeadPoint<RemnantLeadPoint>(newLeadPointInput_0);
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

        internal static IDrawObject? CreateLeadOutShape(LeadPoint leadPoint_0, bool bool_2)
        {
            IDrawObject? result = null;
            if (leadPoint_0.DrawObjects == null)
            {
                return result;
            }
            CommonEnums.ERotationDirection manualCuttingDirection = leadPoint_0.LeadCuttingDirection.ManualCuttingDirection;
            if (bool_2)
            {
                UnitPoint unitPoint = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                if (leadPoint_0.CuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    if (leadPoint_0.IsLeadInAsArcSelected)
                    {
                        double r = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, unitPoint);
                        ArcParameter shapeParam = new(leadPoint_0.LeadInArcCenterPoint, r, leadPoint_0.LeadInPoint, unitPoint, (manualCuttingDirection == CommonEnums.ERotationDirection.CW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW);
                        return ShapeFactory.CreateShape(CommonEnums.EShape.Arc, shapeParam);
                    }
                    LineParameter shapeParam2 = new(leadPoint_0.LeadInPoint, unitPoint);
                    return ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam2);
                }
                if (leadPoint_0.IsLeadInAsArcSelected)
                {
                    double r2 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, unitPoint);
                    ArcParameter shapeParam3 = new(leadPoint_0.LeadInArcCenterPoint, r2, leadPoint_0.LeadInPoint, unitPoint, (manualCuttingDirection == CommonEnums.ERotationDirection.CW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW);
                    return ShapeFactory.CreateShape(CommonEnums.EShape.Arc, shapeParam3);
                }
                LineParameter shapeParam4 = new(leadPoint_0.LeadInPoint, unitPoint);
                return ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam4);
            }
            UnitPoint unitPoint2 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
            if (leadPoint_0.CuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                if (leadPoint_0.IsLeadOutAsArcSelected)
                {
                    double r3 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, unitPoint2);
                    ArcParameter shapeParam5 = new(leadPoint_0.LeadOutArcCenterPoint, r3, unitPoint2, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.ERotationDirection.CW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW);
                    return ShapeFactory.CreateShape(CommonEnums.EShape.Arc, shapeParam5);
                }
                LineParameter shapeParam6 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                return ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam6);
            }
            if (leadPoint_0.IsLeadOutAsArcSelected)
            {
                double r4 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, unitPoint2);
                ArcParameter shapeParam7 = new(leadPoint_0.LeadOutArcCenterPoint, r4, unitPoint2, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.ERotationDirection.CW) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW);
                return ShapeFactory.CreateShape(CommonEnums.EShape.Arc, shapeParam7);
            }
            LineParameter shapeParam8 = new(unitPoint2, leadPoint_0.LeadOutPoint);
            return ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam8);
        }

        public static bool HasMicroJoint(CloseShapeTool closeShapeTool0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            return HasMicroJointOnContour(closeShapeTool0);
        }

        public static bool HasMicroJoint(IDrawObject idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            return IsMicroJoint(idrawObject0);
        }

        public static bool IsBevelMicroJoint(IDrawObject idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            return idrawObject0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint && idrawObject0.ShapeParam.Bevel != null;
        }

        internal static void SetBevelShapesOperationMode(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, CloseShapeTool? closeShapeTool_0, CommonEnums.EOperationMode eOperationMode_0)
        {
            if (closeShapeTool_0 == null || (!BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint_0.OriginalSideCloseShape) && !BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint_0.OriginalSideCloseShape, bevelCloseShapeLeadPoint_0.Type)))
            {
                return;
            }
            foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint_0.BevelLeadPoints)
            {
                using List<IDrawObject>.Enumerator enumerator2 = bevelLeadPoint.DrawObjects.GetEnumerator();
                while (enumerator2.MoveNext())
                {
                    Func<IDrawObject, bool>? func = null;
                    IDrawObject idrawObject_0 = enumerator2.Current;
                    List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                    func = drawObject => drawObject.FamilyId == idrawObject_0.FamilyId && drawObject.OperationMode.Mode != eOperationMode_0;
                    List<IDrawObject> list = [.. drawingObjects.Where(func)];
                    foreach (IDrawObject item in list)
                    {
                        if (item != null && item.ShapeParam.Bevel != null && item.ShapeParam.Bevel.SideHeight == 0.0 && (item.ShapeParam.Bevel.TopHeight == 0.0 || item.ShapeParam.Bevel.BottomHeight == 0.0))
                        {
                            item.OperationMode.Mode = eOperationMode_0;
                        }
                    }
                }
            }
        }

        internal static void SetOuterShapesOperationMode(OuterCloseShapeLeadPoint outerCloseShapeLeadPoint_0, CloseShapeTool closeShapeTool_0, CommonEnums.EOperationMode eOperationMode_0)
        {
            if (!LeadPoint.IsOuterLeadWithSideBevelTransition(outerCloseShapeLeadPoint_0) || (!BevelShapeHelper.IsBevelAppliedOnEdges(outerCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool) && !BevelShapeHelper.IsBevelExistOnEdgesOnly(outerCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool, outerCloseShapeLeadPoint_0.Type)))
            {
                return;
            }
            using List<IDrawObject>.Enumerator enumerator = outerCloseShapeLeadPoint_0.DrawObjects.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<IDrawObject, bool>? func = null;
                IDrawObject idrawObject_0 = enumerator.Current;
                List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                func = drawObject => drawObject.FamilyId == idrawObject_0.FamilyId && drawObject.OperationMode.Mode != eOperationMode_0;
                List<IDrawObject> list = [.. drawingObjects.Where(func)];
                bool flag = outerCloseShapeLeadPoint_0.DrawObjects.Any(drawObject => drawObject.ShapeParam.Bevel != null && LeadPoint.GetTransitType(drawObject) == BevelCuttingType.Top);
                bool flag2 = outerCloseShapeLeadPoint_0.DrawObjects.Any(drawObject => drawObject.ShapeParam.Bevel != null && LeadPoint.GetTransitType(drawObject) == BevelCuttingType.Bottom);
                if (!flag && !flag2)
                {
                    continue;
                }
                foreach (IDrawObject item in list)
                {
                    if (item != null && item.ShapeParam.Bevel != null && !HasMicroJoint(item))
                    {
                        item.OperationMode.Mode = eOperationMode_0;
                    }
                }
            }
        }

        private static bool IsMicroJoint(IDrawObject idrawObject_0)
        {
            return idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint;
        }

        private static bool HasMicroJointOnContour(CloseShapeTool closeShapeTool_0)
        {
            return closeShapeTool_0.CloseShapeParam.DrawingObjects.Any(IsMicroJoint);
        }

        internal static LeadPoint? FindLeadPointOfShape(IDrawObject? idrawObject_0, List<LeadPoint> list_0)
        {
            if (idrawObject_0 == null)
            {
                return null;
            }
            foreach (LeadPoint item in list_0)
            {
                if (item.DrawObjects.Any(drawObject => drawObject.Id == idrawObject_0.Id || drawObject.FamilyId == idrawObject_0.FamilyId))
                {
                    return item;
                }
            }
            return null;
        }

        internal static List<List<IDrawObject>>? SimplifyShapeGroups(List<List<IDrawObject>> list_0, List<List<IDrawObject>> list_1)
        {
            if (list_0 != null && list_0.Count != 0 && list_1 != null && list_1.Count != 0)
            {
                List<List<IDrawObject>>? simplified = MergeShapeGroups(list_0);
                return simplified is { Count: > 0 } ? simplified.Count != list_1.Count ? list_1 : simplified : list_1;
            }
            return list_1;
        }

        internal static void ApplyLeadSettings(ref LeadPoint leadPoint_0, LeadSettings leadSettings_0)
        {
            if (leadPoint_0.IsOuterLead)
            {
                leadPoint_0.IsLeadInAsArcSelected = leadSettings_0.IsOuterLeadInAsArcSelected;
                leadPoint_0.IsLeadOutAsArcSelected = leadSettings_0.IsOuterLeadOutAsArcSelected;
                leadPoint_0.LeadInAngle = leadSettings_0.OuterLeadInAngle;
                leadPoint_0.LeadOutAngle = leadSettings_0.OuterLeadOutAngle;
                leadPoint_0.LeadInRadius = leadSettings_0.OuterLeadInArcRadius;
                leadPoint_0.LeadOutRadius = leadSettings_0.OuterLeadOutArcRadius;
                leadPoint_0.LeadInLength = leadSettings_0.OuterLeadInLength;
                if (leadPoint_0.IsLeadInAsArcSelected)
                {
                    leadPoint_0.LeadInLength = leadSettings_0.OuterLeadInArcLength;
                }
                leadPoint_0.LeadOutLength = leadSettings_0.OuterLeadOutLength;
                if (leadPoint_0.IsLeadOutAsArcSelected)
                {
                    leadPoint_0.LeadOutLength = leadSettings_0.OuterLeadOutArcLength;
                }
            }
            else
            {
                leadPoint_0.IsLeadInAsArcSelected = leadSettings_0.IsInnerLeadInAsArcSelected;
                leadPoint_0.IsLeadOutAsArcSelected = leadSettings_0.IsInnerLeadOutAsArcSelected;
                leadPoint_0.LeadInAngle = leadSettings_0.InnerLeadInAngle;
                leadPoint_0.LeadOutAngle = leadSettings_0.InnerLeadOutAngle;
                leadPoint_0.LeadInRadius = leadSettings_0.InnerLeadInArcRadius;
                leadPoint_0.LeadOutRadius = leadSettings_0.InnerLeadOutArcRadius;
                leadPoint_0.LeadInLength = leadSettings_0.InnerLeadInLength;
                if (leadPoint_0.IsLeadInAsArcSelected)
                {
                    leadPoint_0.LeadInLength = leadSettings_0.InnerLeadInArcLength;
                }
                leadPoint_0.LeadOutLength = leadSettings_0.InnerLeadOutLength;
                if (leadPoint_0.IsLeadOutAsArcSelected)
                {
                    leadPoint_0.LeadOutLength = leadSettings_0.InnerLeadOutArcLength;
                }
            }
        }

        internal static void CopyLeadValues(ref LeadPoint leadPoint_0, LeadPoint leadPoint_1)
        {
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(leadPoint_1.DrawObjects);
            leadPoint_0.IsOuterLead = leadPoint_1.IsOuterLead;
            leadPoint_0.IsModified = leadPoint_1.IsModified;
            leadPoint_0.IsLeadInAsArcSelected = leadPoint_1.IsLeadInAsArcSelected;
            leadPoint_0.IsLeadOutAsArcSelected = leadPoint_1.IsLeadOutAsArcSelected;
            leadPoint_0.IsLiloPointOnShapeDifferent = leadPoint_1.IsLiloPointOnShapeDifferent;
            leadPoint_0.IsGeneratedBasedOnNewStrategy = leadPoint_1.IsGeneratedBasedOnNewStrategy;
            leadPoint_0.LeadInAngle = leadPoint_1.LeadInAngle;
            leadPoint_0.LeadInArcCenterPoint = leadPoint_1.LeadInArcCenterPoint;
            leadPoint_0.LeadInLength = leadPoint_1.LeadInLength;
            leadPoint_0.LeadInObject = leadPoint_1.LeadInObject;
            leadPoint_0.LeadInPoint = leadPoint_1.LeadInPoint;
            leadPoint_0.LeadInRadius = leadPoint_1.LeadInRadius;
            leadPoint_0.LeadOutAngle = leadPoint_1.LeadOutAngle;
            leadPoint_0.LeadOutArcCenterPoint = leadPoint_1.LeadOutArcCenterPoint;
            leadPoint_0.LeadOutLength = leadPoint_1.LeadOutLength;
            leadPoint_0.LeadOutObject = leadPoint_1.LeadOutObject;
            leadPoint_0.LeadOutPoint = leadPoint_1.LeadOutPoint;
            leadPoint_0.LeadOutRadius = leadPoint_1.LeadOutRadius;
            leadPoint_0.LineEndPoint = leadPoint_1.LineEndPoint;
            leadPoint_0.LineStartPoint = leadPoint_1.LineStartPoint;
            leadPoint_0.LiloPointOnShape = leadPoint_1.LiloPointOnShape;
            leadPoint_0.LiPointOnShape = leadPoint_1.LiPointOnShape;
            leadPoint_0.LoPointOnShape = leadPoint_1.LoPointOnShape;
            leadPoint_0.PiercingHoleCenterPoint = leadPoint_1.PiercingHoleCenterPoint;
            leadPoint_0.PiercingHoleRadius = leadPoint_1.PiercingHoleRadius;
            leadPoint_0.OperationMode = leadPoint_1.OperationMode;
            leadPoint_0.LeadInCAxisStartAngle = leadPoint_1.LeadInCAxisStartAngle;
            leadPoint_0.LeadInCAxisEndAngle = leadPoint_1.LeadInCAxisEndAngle;
            leadPoint_0.LeadOutCAxisStartAngle = leadPoint_1.LeadOutCAxisStartAngle;
            leadPoint_0.LeadOutCAxisEndAngle = leadPoint_1.LeadOutCAxisEndAngle;
            leadPoint_0.SetLastCutEdge(leadPoint_1.LastCutEdge);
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

        internal static List<List<IDrawObject>> MergeShapeGroups(List<List<IDrawObject>> list_0)
        {
            if (list_0.Count != 0)
            {
                List<List<IDrawObject>> list_1 = [];
                List<List<IDrawObject>> list_2 = [];
                list_0.ForEach(list_3 =>
                {
                    list_2.Add(list_3.CloneWithSameId());
                });
                list_1 = ShapeHelper.ChainSegmentGroups(list_0, list_1, bool_0: false, bool_1: true, CommonConstants.MeetTolerance);
                if (list_1 != null && list_1.Count != 0)
                {
                    if (list_1.Count == list_2.Count)
                    {
                        list_0 = list_1;
                        return list_0;
                    }
                    if (list_1.Count < list_2.Count && list_0.Count > 0)
                    {
                        list_0.ForEach(item =>
                        {
                            list_1.Add(item);
                        });
                        list_0 = list_1;
                        return list_0;
                    }
                    return list_0;
                }
                list_0 = list_2;
                return list_0;
            }
            return list_0;
        }

        internal static bool HasLeadInPoint(LeadPoint leadPoint_0)
        {
            return leadPoint_0 != null && !leadPoint_0.LeadInPoint.IsEmpty && !(leadPoint_0.LeadInPoint == UnitPoint.Empty);
        }

        internal static void SetPiercingHole(LeadPoint? leadPoint_0, double double_1)
        {
            if (leadPoint_0 != null)
            {
                leadPoint_0.PiercingHoleCenterPoint = leadPoint_0.LeadInPoint;
                leadPoint_0.PiercingHoleRadius = GetPiercingHoleRadius(double_1);
            }
        }

        internal static void SetPiercingHoleForLead(LeadPoint? leadPoint_0, double double_1, bool bool_2)
        {
            if (leadPoint_0 != null)
            {
                SetPiercingHole(leadPoint_0, double_1);
                if (!leadPoint_0.IsOuterLead && bool_2)
                {
                    leadPoint_0.PiercingHoleRadius = double_1 / 2.0;
                }
            }
        }

        public static double GetPiercingHoleRadius(double double1)
        {
            return 1.5 * double1 / 2.0;
        }

        internal static bool IsChildLeadContainer(LeadPoint leadPoint_0)
        {
            return leadPoint_0 is BevelCloseShapeLeadPoint or LastCutCloseShapeLeadPoint or MicroJointCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint or AutoOrderedCommonCutCloseShapeLeadPoint;
        }

        internal static Tuple<bool, bool> ValidateNewCommonCutLead(AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint_0, AutoOrderedCommonCutLeadPoint? autoOrderedCommonCutLeadPoint_0, List<CAMShapeTool> list_0, ref bool bool_2)
        {
            Tuple<bool, bool> result = Tuple.Create(item1: false, item2: true);
            if (autoOrderedCommonCutCloseShapeLeadPoint_0 != null && autoOrderedCommonCutLeadPoint_0 != null)
            {
                list_0 = [.. list_0.Where(camshapeTool_0 => camshapeTool_0.CommoncutGroupId != autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId)];
                if (autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut)
                {
                    if (autoOrderedCommonCutLeadPoint_0.IsOuterLead)
                    {
                        CloseShapeTool? originalSideCloseShape = autoOrderedCommonCutLeadPoint_0.OriginalSideCloseShape;
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        originalSideCloseShape = RemoveLoopsFromContour(autoOrderedCommonCutLeadPoint_0, originalSideCloseShape);
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        List<AutoOrderedCommonCutLeadPoint> list_1 = [.. autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Where(autoOrderedCommonCutLeadPoint => !autoOrderedCommonCutLeadPoint.IsOuterLead)];
                        List<Tuple<LeadPoint, CloseShapeTool>>? list_2 = PairCommonCutLeadsWithContours(list_1);
                        bool flag;
                        if (!(flag = IsCommonCutLeadClear(originalSideCloseShape, autoOrderedCommonCutLeadPoint_0, bool_2: true, !originalSideCloseShape.IsOuterShape, bool_4: false)))
                        {
                            flag = IsLeadIntersectingAnyContour(list_2, autoOrderedCommonCutLeadPoint_0, bool_2: false, bool_3: false);
                        }
                        if (flag && !(flag = IsCommonCutLeadClear(originalSideCloseShape, autoOrderedCommonCutLeadPoint_0, bool_2: true, !originalSideCloseShape.IsOuterShape, bool_4: true)))
                        {
                            flag = IsLeadIntersectingAnyContour(list_2, autoOrderedCommonCutLeadPoint_0, bool_2: false, bool_3: true);
                        }
                        if (!flag)
                        {
                            bool_2 = true;
                            return Tuple.Create(item1: false, item2: true);
                        }
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(autoOrderedCommonCutLeadPoint_0, list_0))
                        {
                            bool_2 = true;
                            return Tuple.Create(item1: true, item2: false);
                        }
                        return Tuple.Create(item1: true, item2: true);
                    }
                    CloseShapeTool? originalSideCloseShape2 = autoOrderedCommonCutLeadPoint_0.OriginalSideCloseShape;
                    if (originalSideCloseShape2 == null)
                    {
                        return result;
                    }
                    bool flag2;
                    if (flag2 = IsCommonCutLeadClear(originalSideCloseShape2, autoOrderedCommonCutLeadPoint_0, bool_2: false, !originalSideCloseShape2.IsOuterShape, bool_4: false))
                    {
                        flag2 = IsCommonCutLeadClear(originalSideCloseShape2, autoOrderedCommonCutLeadPoint_0, bool_2: false, !originalSideCloseShape2.IsOuterShape, bool_4: true);
                    }
                    if (!flag2)
                    {
                        bool_2 = true;
                        return Tuple.Create(item1: false, item2: true);
                    }
                    if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(autoOrderedCommonCutLeadPoint_0, list_0))
                    {
                        bool_2 = true;
                        return Tuple.Create(item1: true, item2: false);
                    }
                    return Tuple.Create(item1: true, item2: true);
                }
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(autoOrderedCommonCutLeadPoint_0, list_0))
                {
                    bool_2 = true;
                    return Tuple.Create(item1: true, item2: false);
                }
                return Tuple.Create(item1: true, item2: true);
            }
            return result;
        }

        internal static Tuple<bool, bool> ValidateEditedCommonCutLead(bool bool_2, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0, List<CAMShapeTool> list_0, ref bool bool_3)
        {
            Tuple<bool, bool> result = Tuple.Create(item1: false, item2: true);
            if (autoOrderedCommonCutCloseShapeLeadPoint_0 != null && autoOrderedCommonCutLeadPoint_0 != null)
            {
                list_0 = [.. list_0.Where(camshapeTool_0 => camshapeTool_0.CommoncutGroupId != autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId)];
                if (autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut)
                {
                    if (autoOrderedCommonCutLeadPoint_0.IsOuterLead)
                    {
                        CloseShapeTool? originalSideCloseShape = autoOrderedCommonCutLeadPoint_0.OriginalSideCloseShape;
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        originalSideCloseShape = RemoveLoopsFromContour(autoOrderedCommonCutLeadPoint_0, originalSideCloseShape);
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        List<AutoOrderedCommonCutLeadPoint> list_1 = [.. autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Where(autoOrderedCommonCutLeadPoint => !autoOrderedCommonCutLeadPoint.IsOuterLead)];
                        List<Tuple<LeadPoint, CloseShapeTool>>? list_2 = PairCommonCutLeadsWithContours(list_1);
                        bool flag;
                        if (!(flag = IsCommonCutLeadClear(originalSideCloseShape, autoOrderedCommonCutLeadPoint_0, bool_2: true, bool_3: false, bool_2)))
                        {
                            flag = IsLeadIntersectingAnyContour(list_2, autoOrderedCommonCutLeadPoint_0, bool_2: false, bool_2);
                        }
                        if (!flag)
                        {
                            bool_3 = true;
                            return Tuple.Create(item1: false, item2: true);
                        }
                        if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(autoOrderedCommonCutLeadPoint_0, list_0))
                        {
                            bool_3 = true;
                            return Tuple.Create(item1: true, item2: false);
                        }
                        return Tuple.Create(item1: true, item2: true);
                    }
                    CloseShapeTool? originalSideCloseShape2 = autoOrderedCommonCutLeadPoint_0.OriginalSideCloseShape;
                    if (originalSideCloseShape2 == null)
                    {
                        return result;
                    }
                    bool flag2 = false;
                    bool item;
                    if (item = IsCommonCutLeadClear(originalSideCloseShape2, autoOrderedCommonCutLeadPoint_0, bool_2: false, bool_3: true, bool_2))
                    {
                        if (flag2 = LeadValidationHelper.CheckLeadPointCamShapeIntersection(autoOrderedCommonCutLeadPoint_0, list_0))
                        {
                            bool_3 = true;
                        }
                    }
                    else
                    {
                        bool_3 = true;
                    }
                    return Tuple.Create(item, !flag2);
                }
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(autoOrderedCommonCutLeadPoint_0, list_0))
                {
                    bool_3 = true;
                    return Tuple.Create(item1: true, item2: false);
                }
                return Tuple.Create(item1: true, item2: true);
            }
            return result;
        }

        private static bool IsCommonCutLeadClear(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, bool bool_2, bool bool_3, bool bool_4)
        {
            double double_ = ShapeHelper.GetShapeLength(leadPoint_0.LeadInObject);
            double double_2 = ShapeHelper.GetShapeLength(leadPoint_0.LeadOutObject);
            bool flag = true;
            if (double_.EqualsInPrecision4(-1.0) || double_.EqualsInPrecision4(0.0))
            {
                flag = false;
            }
            bool flag2 = true;
            if (double_2.EqualsInPrecision4(-1.0) || double_2.EqualsInPrecision4(0.0))
            {
                flag2 = false;
            }
            if (!bool_4 && !flag)
            {
                return true;
            }
            if (bool_4 && !flag2)
            {
                return true;
            }
            bool flag3;
            if (bool_3)
            {
                if (flag && !bool_4)
                {
                    if (!(flag3 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, bool_2)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag3 = true;
                }
                if (flag2 && bool_4 && !(flag3 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, bool_2)))
                {
                    return false;
                }
            }
            else
            {
                bool flag4 = leadPoint_0 is not BevelCloseShapeLeadPoint && leadPoint_0 is not BevelLeadPoint && leadPoint_0.DrawObjects.First().BevelOperationMode == CommonEnums.BevelOperationMode.Bevel;
                if (flag && !flag4 && !bool_4)
                {
                    if (!(_ = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, bool_2)))
                    {
                        return false;
                    }
                }
                else
                {
                }
                if (flag2 && bool_4 && !(_ = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, bool_2)))
                {
                    return false;
                }
                flag3 = AreLeadPointsInsideSheet(leadPoint_0, (!bool_4) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly);
            }
            if (!flag3)
            {
                return false;
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
            closeShapeTool.IsOuterShape = closeShapeTool_0.IsOuterShape;
            return !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint_0, closeShapeTool, !bool_4, bool_4);
        }

        private static bool IsLeadIntersectingAnyContour(List<Tuple<LeadPoint, CloseShapeTool>>? list_0, LeadPoint leadPoint_0, bool bool_2, bool bool_3)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                bool result = false;
                for (int i = 0; i < list_0.Count; i++)
                {
                    CloseShapeTool item = list_0[i].Item2;
                    if (item != null && (result = IsCommonCutLeadClear(item, leadPoint_0, bool_2, !item.IsOuterShape, bool_3)))
                    {
                        break;
                    }
                }
                return result;
            }
            return false;
        }

        private static List<Tuple<LeadPoint, CloseShapeTool>>? PairCommonCutLeadsWithContours(List<AutoOrderedCommonCutLeadPoint> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                _ = new List<CloseShapeTool>();
                List<Tuple<LeadPoint, CloseShapeTool>> list = [];
                for (int i = 0; i < list_0.Count; i++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = list_0[i];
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

        private static CloseShapeTool? RemoveLoopsFromContour(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            if (leadPoint_0 != null && closeShapeTool_0 != null)
            {
                if (!LoopHelper.HasLoops(closeShapeTool_0))
                {
                    return closeShapeTool_0;
                }
                if (closeShapeTool_0.Clone() is not CloseShapeTool closeShapeTool)
                {
                    return closeShapeTool_0;
                }
                closeShapeTool.IsOuterShape = closeShapeTool_0.IsOuterShape;
                List<LoopDetails> loopDetails = GetLoopDetails(closeShapeTool);
                if (loopDetails != null && loopDetails.Count != 0)
                {
                    UnitPoint unitPoint_ = leadPoint_0.LiloPointOnShape;
                    UnitPoint unitPoint_2 = leadPoint_0.LiloPointOnShape;
                    if (leadPoint_0.IsLiloPointOnShapeDifferent)
                    {
                        unitPoint_ = leadPoint_0.LiPointOnShape;
                        unitPoint_2 = leadPoint_0.LoPointOnShape;
                    }
                    for (int i = 0; i < loopDetails.Count; i++)
                    {
                        LoopDetails loopDetails2 = loopDetails[i];
                        if (loopDetails2 != null && (loopDetails2.MeetPoint.EqualsInPrecision4(unitPoint_) || loopDetails2.MeetPoint.EqualsInPrecision4(unitPoint_2)))
                        {
                            _ = LoopHelper.DeleteLoopsManually(BevelCuttingType.Side, closeShapeTool, loopDetails2.Loop);
                        }
                    }
                    return closeShapeTool;
                }
                return closeShapeTool_0;
            }
            return closeShapeTool_0;
        }

        internal static UnitPoint MapPointBetweenParts(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, double double_1)
        {
            if (camshapeTool_0 != null && camshapeTool_1 != null)
            {
                UnitPoint result = UnitPoint.Empty;
                UnitPoint centerOfGravityPoint = camshapeTool_1.CenterOfGravityPoint;
                if (camshapeTool_0 == camshapeTool_1)
                {
                    result = unitPoint_1;
                }
                else if (camshapeTool_1.RotationAngle != 0.0)
                {
                    UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_0, camshapeTool_1.RotationAngle - double_1);
                    result = centerOfGravityPoint + (rotatedPoint - unitPoint_0);
                }
                else
                {
                    switch (camshapeTool_1.Rotation)
                    {
                        case 0:
                        case 1:
                            result = centerOfGravityPoint + (unitPoint_2 - unitPoint_0);
                            break;
                        case 2:
                            result = centerOfGravityPoint + (unitPoint_3 - unitPoint_0);
                            break;
                        case 3:
                            result = centerOfGravityPoint + (unitPoint_4 - unitPoint_0);
                            break;
                        case 4:
                            result = centerOfGravityPoint + (unitPoint_5 - unitPoint_0);
                            break;
                        default:
                            break;
                    }
                }
                return result;
            }
            return UnitPoint.Empty;
        }

        internal static UnitPoint MapPointBetweenContours(CloseShapeTool? closeShapeTool_0, CloseShapeTool? closeShapeTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, double double_1, double double_2, int int_0)
        {
            if (closeShapeTool_0 != null && closeShapeTool_1 != null)
            {
                UnitPoint result = UnitPoint.Empty;
                UnitPoint centerOfGravityPoint = closeShapeTool_1.CenterOfGravityPoint;
                if (closeShapeTool_0 == closeShapeTool_1)
                {
                    result = unitPoint_1;
                }
                else if (double_2 != 0.0)
                {
                    UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, unitPoint_0, double_2 - double_1);
                    result = centerOfGravityPoint + (rotatedPoint - unitPoint_0);
                }
                else
                {
                    switch (int_0)
                    {
                        case 0:
                        case 1:
                            result = centerOfGravityPoint + (unitPoint_2 - unitPoint_0);
                            break;
                        case 2:
                            result = centerOfGravityPoint + (unitPoint_3 - unitPoint_0);
                            break;
                        case 3:
                            result = centerOfGravityPoint + (unitPoint_4 - unitPoint_0);
                            break;
                        case 4:
                            result = centerOfGravityPoint + (unitPoint_5 - unitPoint_0);
                            break;
                        default:
                            break;
                    }
                }
                return result;
            }
            return UnitPoint.Empty;
        }

        internal static void KeepEditedMicroJointsOnly(LeadPoint leadPoint_0, LeadPoint leadPoint_1)
        {
            if (leadPoint_0 is not MicroJointCloseShapeLeadPoint original || leadPoint_1 is not MicroJointCloseShapeLeadPoint edited)
            {
                return;
            }

            HashSet<string> familyIds = [.. original.MicroJointLeadPoints.SelectMany(lead => lead.DrawObjects).Select(edge => edge.FamilyId)];
            _ = edited.MicroJointLeadPoints.RemoveAll(lead => lead.DrawObjects.Count == 0 || !familyIds.Contains(lead.DrawObjects[0].FamilyId));
        }

        private static List<LeadPoint> OrderPipeLeadPoints(List<LeadPoint> list_0)
        {
            if (!ApplicationInfo.IsPipeCAM())
            {
                return list_0;
            }
            if (list_0.IsNullOrEmpty())
            {
                return list_0;
            }
            List<LeadPoint> list = [];
            try
            {
                List<LeadPoint>? list2 = SortLeadPointsByPosition(list_0);
                if (!list2.IsNullOrEmpty())
                {
                    LeadPoint? obj = null;
                    LeadPoint? leadPoint = null;
                    for (int i = 0; i < list2.Count; i++)
                    {
                        LeadPoint leadPoint2 = list2[i];
                        if (leadPoint2 is OriginLeadPoint)
                        {
                            continue;
                        }
                        if (leadPoint2 is CutEdgeNotCutEdgeLeadPoint)
                        {
                            if (FindOverlappingLeadPoint(list_0, leadPoint2) is { } leadPoint3)
                            {
                                if (leadPoint3.Equals(obj))
                                {
                                    if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint parent
                                        && leadPoint2.Clone() is CutEdgeNotCutEdgeLeadPoint child)
                                    {
                                        parent.CutEdgeNotCutEdgeLeadPoints.Add(child);
                                    }
                                    continue;
                                }
                                obj = leadPoint3;
                                if (leadPoint3.Clone() is not CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                                {
                                    continue;
                                }
                                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Clear();
                                if (leadPoint2.Clone() is CutEdgeNotCutEdgeLeadPoint clonedLeadEdge)
                                {
                                    cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Add(clonedLeadEdge);
                                }
                                list.Add(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                                leadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint;
                            }
                        }
                        else if (leadPoint2 is BevelLeadPoint)
                        {
                            if (FindOverlappingLeadPoint(list_0, leadPoint2) is { } leadPoint4)
                            {
                                if (leadPoint4.Equals(obj))
                                {
                                    if (leadPoint is BevelCloseShapeLeadPoint parent
                                            && leadPoint2.Clone() is BevelLeadPoint child)
                                    {
                                        parent.BevelLeadPoints.Add(child);
                                    }
                                    continue;
                                }
                                obj = leadPoint4;
                                if (leadPoint4.Clone() is not BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                                {
                                    continue;
                                }
                                bevelCloseShapeLeadPoint.BevelLeadPoints.Clear();
                                if (leadPoint2.Clone() is BevelLeadPoint clonedBevelLeadPoint)
                                {
                                    bevelCloseShapeLeadPoint.BevelLeadPoints.Add(clonedBevelLeadPoint);
                                }
                                list.Add(bevelCloseShapeLeadPoint);
                                leadPoint = bevelCloseShapeLeadPoint;
                            }
                        }
                        else if (leadPoint2 is MarkingShapeLeadPoint)
                        {
                            LeadPoint? leadPoint5 = FindOverlappingLeadPoint(list_0, leadPoint2);
                            leadPoint5 ??= leadPoint2;
                            obj = leadPoint5;
                            if (leadPoint5.Clone() is MarkingShapeLeadPoint markingShapeLeadPoint)
                            {
                                list.Add(markingShapeLeadPoint);
                                leadPoint = markingShapeLeadPoint;
                            }
                        }
                        else
                        {
                            LeadPoint? leadPoint6 = FindOverlappingLeadPoint(list_0, leadPoint2);
                            leadPoint6 ??= leadPoint2;
                            obj = leadPoint6;
                            if (leadPoint6.Clone() is LeadPoint leadPoint7)
                            {
                                list.Add(leadPoint7);
                                leadPoint = leadPoint7;
                            }
                        }
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
                return list_0;
            }
            return list;
        }

        private static List<LeadPoint> SortLeadPointsByPosition(List<LeadPoint> list_0)
        {
            Dictionary<LeadPoint, RectangleLight> dictionary = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                LeadPoint leadPoint = list_0[i];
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
                    foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint2 in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                    {
                        CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeLeadPoint2;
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
                    foreach (BevelLeadPoint bevelLeadPoint2 in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        BevelLeadPoint bevelLeadPoint = bevelLeadPoint2;
                        if (bevelLeadPoint != null)
                        {
                            RectangleLight boundingRectangleLight2 = RectangleHelper.GetBoundingRectangleLight(bevelLeadPoint.DrawObjects);
                            if (!dictionary.ContainsKey(bevelLeadPoint))
                            {
                                dictionary.Add(bevelLeadPoint, boundingRectangleLight2);
                            }
                        }
                    }
                }
                else if (leadPoint is MarkingShapeLeadPoint)
                {
                    if (leadPoint is MarkingShapeLeadPoint markingShapeLeadPoint)
                    {
                        RectangleLight boundingRectangleLight3 = RectangleHelper.GetBoundingRectangleLight(markingShapeLeadPoint.DrawObjects);
                        if (!dictionary.ContainsKey(markingShapeLeadPoint))
                        {
                            dictionary.Add(markingShapeLeadPoint, boundingRectangleLight3);
                        }
                    }
                }
                else
                {
                    RectangleLight boundingRectangleLight4 = RectangleHelper.GetBoundingRectangleLight(leadPoint.DrawObjects);
                    dictionary.Add(leadPoint, boundingRectangleLight4);
                }
            }
            dictionary = (from keyValuePair_0 in dictionary
                          orderby keyValuePair_0.Value.Right descending, keyValuePair_0.Value.Top descending
                          select keyValuePair_0).ToDictionary(keyValuePair_0 => keyValuePair_0.Key, keyValuePair_0 => keyValuePair_0.Value);
            return [.. dictionary.Select(keyValuePair_0 => keyValuePair_0.Key)];
        }

        private static LeadPoint? FindOverlappingLeadPoint(List<LeadPoint> list_0, LeadPoint leadPoint_0)
        {
            int num = 0;
            LeadPoint leadPoint;
            while (true)
            {
                if (num < list_0.Count)
                {
                    leadPoint = list_0[num];
                    if (leadPoint is not OriginLeadPoint)
                    {
                        if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint && !cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.IsNullOrEmpty() && cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Contains(leadPoint_0))
                            {
                                return leadPoint;
                            }
                        }
                        else if (leadPoint is BevelCloseShapeLeadPoint)
                        {
                            if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint && !bevelCloseShapeLeadPoint.BevelLeadPoints.IsNullOrEmpty() && bevelCloseShapeLeadPoint.BevelLeadPoints.Contains(leadPoint_0))
                            {
                                return leadPoint;
                            }
                        }
                        else if (leadPoint is MarkingShapeLeadPoint)
                        {
                            if (leadPoint is MarkingShapeLeadPoint markingShapeLeadPoint && markingShapeLeadPoint.Equals(leadPoint_0))
                            {
                                return leadPoint;
                            }
                        }
                        else if (leadPoint_0 == leadPoint)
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

        internal static bool TryAddLeadPointAt(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1, bool bool_2)
        {
            double num = wpfcamCanvas_1.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            _ = configuration.BevelSetting.BevelCuttingSequence;
            ToolPath toolPath = wpfcamCanvas_1.ToolPath;
            LeadPointValidityInput leadPointValidityInput_ = new(bool0: true);
            int int_ = toolPath.Count;
            List<CAMShapeTool> list_ = [.. from cAMShapeTool in wpfcamCanvas_1.GetCurrentCamShapes()
                                        where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                        select cAMShapeTool];
            LeadPoint? leadPoint = CreateManualLeadPoint(idrawObject_0, camshapeTool_0, unitPoint_0, toolPath, out int_, num, bool_2, list_, configuration, leadPointValidityInput_);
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
            for (int num2 = 0; num2 < cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count; num2++)
            {
                CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints[num2];
                cutEdgeNotCutEdgeLeadPoint.FlyCutData = new FlyCutData
                {
                    HasLeadGeneratedByFlyCut = true
                };
            }
            if (int_ >= toolPath.Count)
            {
                toolPath.Add(leadPoint);
            }
            return true;
        }

    }
}
