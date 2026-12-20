using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CommonResources;
using SteelsCAM.Data;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadHelper
    {
        private static BevelCutProcessType SelectBevelCutProcess() => Avalonia.Threading.Dispatcher.UIThread.Invoke(() =>
        {
            BevelCutProcessType initialStrategy = ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam
                ? BevelCutProcessType.OnePiercing : BevelCutProcessType.FewPiercing;
            UcBevelCutProcessDialog dialog = new(initialStrategy);
            DialogHelper.ShowAvaloniaDialog(null, dialog);
            return dialog.SelectedBevelCutProcess;
        });

        private static bool bool_0;

        public static double InnerLeadPointCost;

        public static double OuterLeadPointCost;

        [CompilerGenerated]
        private static bool bool_1;

        [CompilerGenerated]
        private static double double_0;

        [CompilerGenerated]
        private static CamCanvas wpfcamCanvas_0;

        private static bool mLeadWillDistortShapes
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public static double MaterialThickness
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        private static CamCanvas mCamCanvas
        {
            [CompilerGenerated]
            get
            {
                return wpfcamCanvas_0;
            }
            [CompilerGenerated]
            set
            {
                wpfcamCanvas_0 = value;
            }
        }

        private static double smethod_0()
        {
            double result = 0.0;
            try
            {
                if (mCamCanvas == null)
                {
                    return result;
                }
                int int_0 = mCamCanvas.StockSheetId;
                if (int_0 < 0)
                {
                    result = Convert.ToDouble(new MaterialThickness().FetchThicknessByMaterialThicknessID(mCamCanvas.ConfigurationSettings.MaterialThicknessId));
                }
                else
                {
                    StockSheetInfo stockSheetInfo = StockManager.Current.StockSheetInfos.Where((StockSheetInfo stockSheetInfo_0) => stockSheetInfo_0.StockSheetInfoId == int_0).FirstOrDefault();
                    if (stockSheetInfo == null)
                    {
                        return result;
                    }
                    result = stockSheetInfo.MaterialThickness;
                }
            }
            catch (Exception exception_)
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
            mCamCanvas = camCanvas;
            Class205.bool_0 = true;
            Class205.bool_1 = false;
            Class205.bool_2 = false;
        }

        private static void InitializeLeadOnPartIntersectionValidationParameters(CamCanvas camCanvas)
        {
            mCamCanvas = camCanvas;
            Class205.bool_0 = true;
            Class205.bool_1 = false;
            Class205.bool_2 = false;
            Class206.bool_3 = false;
        }

        public static void SetLeadValidationParameters(bool continueToolPathGeneration = true, bool decisionTaken = false)
        {
            MaterialThickness = smethod_0();
            SetLeadOutOfSheetValidationParameters(continueToolPathGeneration, decisionTaken);
            SetLeadOnPartIntersectionValidationParameters(continueToolPathGeneration, decisionTaken);
        }

        private static void SetLeadOutOfSheetValidationParameters(bool continueToolPathGeneration = true, bool decisionTaken = false)
        {
            if (!Class205.bool_2)
            {
                Class205.bool_0 = continueToolPathGeneration;
                Class205.bool_1 = decisionTaken;
            }
        }

        public static void SetLeadOnPartIntersectionValidationParameters(bool continueToolPathGeneration = true, bool decisionTaken = false)
        {
            if (!Class205.bool_2)
            {
                Class205.bool_0 = continueToolPathGeneration;
                Class205.bool_1 = decisionTaken;
            }
        }

        public static bool CheckLeadPointInsideCanvasForModifyLead(LeadPoint leadPoint_0, CommonEnums.CheckLeadPointValidation checkLeadPointValidation_0 = CommonEnums.CheckLeadPointValidation.Both)
        {
            return smethod_1(leadPoint_0, checkLeadPointValidation_0);
        }

        internal static bool smethod_1(LeadPoint leadPoint_0, CommonEnums.CheckLeadPointValidation checkLeadPointValidation_0 = CommonEnums.CheckLeadPointValidation.Both)
        {
            if (leadPoint_0 == null)
            {
                return false;
            }
            List<LeadPoint> list_ = leadPoint_0.Export();
            return smethod_2(list_, checkLeadPointValidation_0);
        }

        private static bool smethod_2(List<LeadPoint> list_0, CommonEnums.CheckLeadPointValidation checkLeadPointValidation_0)
        {
            if (list_0 == null)
            {
                return false;
            }
            if (mCamCanvas != null && mCamCanvas.ConfigurationSettings.AllowLeadOutsideSheet)
            {
                return true;
            }
            foreach (LeadPoint item in list_0)
            {
                if (!LeadValidationHelper.CheckLeadPointInsideCanvas(item, mCamCanvas, checkLeadPointValidation_0))
                {
                    if (Class205.bool_1)
                    {
                        return Class205.bool_0;
                    }
                    return smethod_3();
                }
            }
            return true;
        }

        private static bool smethod_3()
        {
            bool confirmed = Common.ShowMessage(mCamCanvas.GetUIMessage("LEAD_IN_POINT_OR_LEAD_OUT_POINT_OUTSIDE_OF_CANVAS"),
                mCamCanvas.GetUIMessage("Warning"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == MessageBoxResult.Yes;
            Class205.bool_0 = Class205.bool_2 = confirmed;
            Class205.bool_1 = true;
            return confirmed;
        }

        internal static void smethod_4(bool bool_2, bool bool_3 = false)
        {
            if (!mLeadWillDistortShapes || bool_3)
            {
                mLeadWillDistortShapes = bool_2;
            }
        }

        internal static void smethod_5(CommonCanvas wpfcommonCanvas_0 = null)
        {
            if (mLeadWillDistortShapes)
            {
                mLeadWillDistortShapes = false;
                Avalonia.Controls.Window window = null;
                if (wpfcommonCanvas_0 != null)
                {
                    window = wpfcommonCanvas_0.GetOwnerWindow();
                }
                string uIMessage = CustomResourceManager.GetUIMessage("Warning");
                string string_ = string.Format("{0}{1}{2}", CustomResourceManager.GetUIMessage("LEAD_IN_LEAD_OUT_WILL_DISTORT_SHAPES"), Environment.NewLine, CustomResourceManager.GetUIMessage("EDIT_LEAD_IN_LEAD_OUT_MANUALLY"));
                if (window == null)
                {
                    Common.ShowMessage(string_, uIMessage, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                }
                else
                {
                    DialogHelper.ShowMessage(window, string_, uIMessage, MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                }
            }
        }

        public static bool SetLeadPointManuallyAsPerSequence(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1, bool bool_2, bool bool_3 = true)
        {
            double num = wpfcamCanvas_1.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            List<BevelCuttingType> bevelCuttingSequence = configuration.BevelSetting.BevelCuttingSequence;
            ToolPath toolPath = wpfcamCanvas_1.ToolPath;
            LeadPointValidityInput leadPointValidityInput = new(bool_3);
            new List<LeadPoint>();
            int num2 = toolPath.FindLeadPointIndex(idrawObject_0, unitPoint_0);
            int num3 = -1;
            int num4 = -1;
            LeadPoint leadPoint = null;
            LeadPoint leadPoint2 = null;
            LeadPoint leadPoint3 = null;
            LeadPoint leadPoint4 = null;
            LeadPoint leadPoint5 = null;
            LeadPoint leadPoint6 = null;
            LeadPoint leadPoint7 = null;
            CloseShapeTool closeShapeTool = null;
            bool flag = true;
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5;
            if (flag5 = idrawObject_0 is CloseShapeTool && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape)
            {
                closeShapeTool = idrawObject_0 as CloseShapeTool;
                flag3 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Top);
                flag4 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom);
                if (flag3)
                {
                    num3 = toolPath.FindLeadPointIndexByCloseShapeID(closeShapeTool.TopBevelCloseShape.Id, BevelCuttingType.Top);
                }
                if (flag4)
                {
                    num4 = toolPath.FindLeadPointIndexByCloseShapeID(closeShapeTool.BottomBevelCloseShape.Id, BevelCuttingType.Bottom);
                }
                if (flag3 || flag4)
                {
                    flag = smethod_43(closeShapeTool);
                }
                if (flag && closeShapeTool.IsOuterShape)
                {
                    flag2 = LeadPoint.smethod_3(closeShapeTool);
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
            List<CAMShapeTool> list = (from cAMShapeTool in wpfcamCanvas_1.GetCurrentCamShapes()
                                       where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                       select cAMShapeTool).ToList();
            int int_ = toolPath.Count;
            if (flag)
            {
                if (leadPoint == null)
                {
                    leadPoint2 = smethod_10(idrawObject_0, camshapeTool_0, unitPoint_0, toolPath, out int_, num, bool_2, list, configuration, leadPointValidityInput);
                    if (leadPoint2 == null)
                    {
                        return false;
                    }
                    if (!smethod_1(leadPoint2))
                    {
                        return false;
                    }
                }
                else
                {
                    leadPoint3 = smethod_6(leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, bool_2, list, leadPointValidityInput);
                    if (leadPoint3 == null)
                    {
                        return false;
                    }
                    if (!smethod_1(leadPoint3))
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
            if (flag5 && (flag3 || flag4))
            {
                bevelCuttingSequence = CloseShapeCuttingSequence.GetBevelCuttingSequence(closeShapeTool.CloseShapeCuttingSequence);
                NewLeadPointInput newLeadPointInput = new(closeShapeTool, camshapeTool_0, list, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configuration);
                newLeadPointInput.BevelCutProcess = BevelCutProcessType.OnePiercing;
                if (flag3 && leadPoint4 == null)
                {
                    leadPoint5 = smethod_37(newLeadPointInput, closeShapeTool);
                    if (leadPoint5 == null && !flag2)
                    {
                        return false;
                    }
                    if (!smethod_1(leadPoint5))
                    {
                        return false;
                    }
                }
                if (flag4 && leadPoint6 == null)
                {
                    leadPoint7 = smethod_38(newLeadPointInput, closeShapeTool);
                    if (leadPoint7 == null && !flag2)
                    {
                        return false;
                    }
                    if (!smethod_1(leadPoint7))
                    {
                        return false;
                    }
                }
            }
            bool flag8 = false;
            if (ApplicationInfo.IsPipeCAM())
            {
                bool flag9 = false;
                if ((flag = smethod_43(closeShapeTool)) && BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool))
                {
                    flag9 = LeadPoint.smethod_3(closeShapeTool);
                }
                if (flag9)
                {
                    flag8 = true;
                    List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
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
            List<LeadPoint> list2 = new();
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

        internal static LeadPoint smethod_6(LeadPoint leadPoint_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0, double double_1, bool bool_2, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject originalDrawObject = leadPoint_0.OriginalDrawObject;
            toolPath_0.IndexOf(leadPoint_0);
            UpdateLeadPointInput updateLeadPointInput = new(originalDrawObject, camshapeTool_0, list_0, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, leadPoint_0, unitPoint_0, configuration);
            updateLeadPointInput.BevelType = leadPoint_0.Type;
            if (leadPoint_0 is CommonCutLeadPoint)
            {
                if (leadPoint_0 is ManualCommonCutLeadPoint)
                {
                    PolyLineTool polyLineTool_0 = originalDrawObject as PolyLineTool;
                    UnitPoint unitPoint_1 = polyLineTool_0.PolyLineParam.Points.First();
                    UnitPoint unitPoint_2 = polyLineTool_0.PolyLineParam.Points.Last();
                    bool flag = PointHelper.Distance(unitPoint_1, unitPoint_0) > PointHelper.Distance(unitPoint_2, unitPoint_0);
                    int num = camshapeTool_0.CAMShapeParam.CommonCutObjects.FindLastIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(polyLineTool_0.Id));
                    if (num < 0)
                    {
                        num = camshapeTool_0.CAMShapeParam.CommonCutObjects.FindLastIndex((IDrawObject idrawObject_0) => idrawObject_0.PointInObject(null, unitPoint_0));
                    }
                    _ = leadPoint_0.CamShape.CAMShapeParam.CommonCutObjects[num];
                    LeadPoint leadPoint = LeadPointFactory.smethod_18(updateLeadPointInput, flag);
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
                LeadPoint leadPoint2 = LeadPointFactory.smethod_4(updateLeadPointInput);
                if (leadPoint_0.LiloPointOnShape.IsEqual(leadPoint2.LiloPointOnShape))
                {
                    return null;
                }
                return leadPoint2;
            }
            if (leadPoint_0 is MarkingShapeLeadPoint)
            {
                LeadPoint leadPoint3 = LeadPointFactory.smethod_1(updateLeadPointInput);
                if (leadPoint_0.LiloPointOnShape.IsEqual(leadPoint3.LiloPointOnShape))
                {
                    return null;
                }
                return leadPoint3;
            }
            if (leadPoint_0 is MicroJointCloseShapeLeadPoint)
            {
                return null;
            }
            if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                return null;
            }
            return LeadPointFactory.smethod_14(updateLeadPointInput, double_1, bool_2);
        }

        internal static bool smethod_7(CamCanvas wpfcamCanvas_1, LeadPoint leadPoint_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0, double double_1, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (IsSliceCutLeadPoint(leadPoint_0))
            {
                return smethod_32(wpfcamCanvas_1, leadPoint_0, unitPoint_0, toolPath_0, double_1, list_0, leadPointValidityInput_0);
            }
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> ienumerable_ = list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && !CutEdgeNotCutEdgeHelper.smethod_2(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer)).ToList();
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(ienumerable_);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camshapeTool_0);
                commonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput = new(null, shapesInCuttingOrder.First(), null, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configuration);
                List<List<LeadPoint>> list = new();
                Dictionary<int, int> dictionary = new();
                for (int num = 0; num < shapesInCuttingOrder.Count; num++)
                {
                    CAMShapeTool camshapeTool_1 = shapesInCuttingOrder[num];
                    newLeadPointInput.TargetCamShape = camshapeTool_1;
                    newLeadPointInput.NestedShapes = list_0;
                    CloseShapeTool idrawObject_ = (CloseShapeTool)(newLeadPointInput.TargetShape = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer);
                    LeadPoint leadPoint = null;
                    if (num == 0)
                    {
                        leadPoint = LeadPointFactory.smethod_27(newLeadPointInput, unitPoint_0);
                        if (leadPoint == null)
                        {
                            leadPoint = LeadPointFactory.smethod_25(newLeadPointInput);
                        }
                    }
                    else
                    {
                        leadPoint = LeadPointFactory.smethod_25(newLeadPointInput);
                    }
                    if (leadPoint == null)
                    {
                        continue;
                    }
                    leadPoint.SetLeadObject();
                    List<LeadPoint> list2 = new();
                    List<LeadPoint> list3 = toolPath_0.Where((LeadPoint leadPoint2) => leadPoint2.CamShape == camshapeTool_1 && !(leadPoint2 is AutoOrderedCommonCutCloseShapeLeadPoint)).ToList();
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
                        LeadPoint item = toolPath_0.FindLeadPoint(idrawObject_);
                        int_0 = toolPath_0.IndexOf(item);
                        if (int_0 == -1)
                        {
                            continue;
                        }
                    }
                    list2.Add(leadPoint);
                    list.Add(list2);
                    if (!dictionary.Any((KeyValuePair<int, int> keyValuePair_0) => keyValuePair_0.Key == int_0))
                    {
                        dictionary.Add(int_0, list2.Count);
                    }
                }
                List<KeyValuePair<int, int>> list4 = dictionary.OrderBy((KeyValuePair<int, int> keyValuePair_0) => keyValuePair_0.Key).ToList();
                bool isCommandBunchStarted;
                if (!(isCommandBunchStarted = AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted))
                {
                    AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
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
                    AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                return true;
            }
            return true;
        }

        private static bool smethod_8(CamCanvas wpfcamCanvas_1, LeadPoint leadPoint_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0, double double_1, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (IsSliceCutLeadPoint(leadPoint_0))
            {
                return smethod_33(wpfcamCanvas_1, leadPoint_0, camshapeTool_0, unitPoint_0, toolPath_0, double_1, list_0, leadPointValidityInput_0);
            }
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> ienumerable_ = list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && !CutEdgeNotCutEdgeHelper.smethod_2(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer)).ToList();
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(ienumerable_);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camshapeTool_0);
                commonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput = new(null, shapesInCuttingOrder.First(), null, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configuration);
                List<List<LeadPoint>> list = new();
                Dictionary<int, int> dictionary = new();
                for (int num = 0; num < shapesInCuttingOrder.Count; num++)
                {
                    CAMShapeTool camshapeTool_1 = shapesInCuttingOrder[num];
                    newLeadPointInput.TargetCamShape = camshapeTool_1;
                    newLeadPointInput.NestedShapes = list_0;
                    CloseShapeTool idrawObject_ = (CloseShapeTool)(newLeadPointInput.TargetShape = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer);
                    LeadPoint leadPoint = null;
                    if (num == 0)
                    {
                        leadPoint = LeadPointFactory.smethod_27(newLeadPointInput, unitPoint_0);
                        if (leadPoint == null)
                        {
                            leadPoint = LeadPointFactory.smethod_25(newLeadPointInput);
                        }
                    }
                    else
                    {
                        leadPoint = LeadPointFactory.smethod_25(newLeadPointInput);
                    }
                    if (leadPoint == null)
                    {
                        continue;
                    }
                    leadPoint.SetLeadObject();
                    List<LeadPoint> list2 = new();
                    List<LeadPoint> list3 = toolPath_0.Where((LeadPoint leadPoint2) => leadPoint2.CamShape == camshapeTool_1 && !(leadPoint2 is AutoOrderedCommonCutCloseShapeLeadPoint)).ToList();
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
                        LeadPoint item = toolPath_0.FindLeadPoint(idrawObject_);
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
                List<KeyValuePair<int, int>> list4 = dictionary.OrderBy((KeyValuePair<int, int> keyValuePair_0) => keyValuePair_0.Key).ToList();
                bool isCommandBunchStarted;
                if (!(isCommandBunchStarted = AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted))
                {
                    AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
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
                    AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                return true;
            }
            return true;
        }

        public static bool CheckIndexAccessible(int int_0, int int_1)
        {
            if (int_0 >= 0 && int_0 < int_1)
            {
                return true;
            }
            return false;
        }

        private static bool smethod_9(CamCanvas wpfcamCanvas_1, BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, double double_1, int int_0, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            IDrawObject originalDrawObject = bevelCloseShapeLeadPoint_0.OriginalDrawObject;
            UpdateLeadPointInput updateLeadPointInput = new(originalDrawObject, camshapeTool_0, list_0, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, bevelCloseShapeLeadPoint_0, unitPoint_0, wpfcamCanvas_1.ConfigurationSettings);
            updateLeadPointInput.BevelType = bevelCloseShapeLeadPoint_0.Type;
            UpdateLeadPointInput updateLeadPointInput_ = updateLeadPointInput;
            LeadPoint leadPoint = LeadPointFactory.smethod_29(updateLeadPointInput_, double_1);
            if (leadPoint == null)
            {
                return false;
            }
            wpfcamCanvas_1.ToolPath[int_0] = leadPoint;
            return true;
        }

        internal static LeadPoint smethod_10(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0, out int int_0, double double_1, bool bool_2, List<CAMShapeTool> list_0, Configuration configuration_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            int_0 = toolPath_0.Count;
            NewLeadPointManuallyInput newLeadPointManuallyInput = new(idrawObject_0, camshapeTool_0, list_0, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configuration_0, unitPoint_0);
            if (!(idrawObject_0 is CloseShapeTool))
            {
                int num = camshapeTool_0.CAMShapeParam.CommonCutObjects.IndexOf(idrawObject_0);
                if (num == -1)
                {
                    return null;
                }
                if (CutEdgeNotCutEdgeHelper.smethod_2(idrawObject_0 as CloseShapeTool))
                {
                    newLeadPointManuallyInput.OriginalSideCloseShape = idrawObject_0 as CloseShapeTool;
                    return LeadPointFactory.smethod_37(newLeadPointManuallyInput);
                }
                LeadPoint leadPoint = LeadPointFactory.smethod_17(newLeadPointManuallyInput);
                if (leadPoint != null)
                {
                    return leadPoint;
                }
            }
            else if (idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking && idrawObject_0 is CloseShapeTool)
            {
                LeadPoint leadPoint2 = LeadPointFactory.smethod_0(newLeadPointManuallyInput);
                if (leadPoint2 != null)
                {
                    return leadPoint2;
                }
            }
            else if (idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape && idrawObject_0 is CloseShapeTool)
            {
                LeadPoint leadPoint3 = LeadPointFactory.smethod_3(newLeadPointManuallyInput);
                if (leadPoint3 != null)
                {
                    return leadPoint3;
                }
            }
            else if (idrawObject_0 is CloseShapeTool)
            {
                CloseShapeTool closeShapeTool = idrawObject_0 as CloseShapeTool;
                if (CutEdgeNotCutEdgeHelper.smethod_2(closeShapeTool) && !CutEdgeNotCutEdgeHelper.smethod_1(closeShapeTool))
                {
                    newLeadPointManuallyInput.OriginalSideCloseShape = closeShapeTool;
                    return LeadPointFactory.smethod_37(newLeadPointManuallyInput);
                }
                if (HasMicroJoint(closeShapeTool))
                {
                    return LeadPointFactory.smethod_44(newLeadPointManuallyInput, double_1, bool_2);
                }
                bool isOuterShape = closeShapeTool.IsOuterShape;
                int num2 = toolPath_0.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.CamShape == camshapeTool_0 && leadPoint_0 is AutoCommonCutLeadPoint);
                if (isOuterShape && num2 > -1)
                {
                    IDrawObject targetShape = camshapeTool_0.CAMShapeParam.CommonCutObjects[0];
                    newLeadPointManuallyInput.TargetShape = targetShape;
                    LeadPoint leadPoint4 = LeadPointFactory.smethod_17(newLeadPointManuallyInput);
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
                    int num3 = toolPath_0.FindIndex((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint && leadPoint_0.CamShape.CommoncutGroupId == camshapeTool_0.CommoncutGroupId);
                    if (num3 == -1)
                    {
                        newLeadPointManuallyInput.TargetShape = camshapeTool_0;
                        List<CAMShapeTool> source = list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId).ToList();
                        List<CloseShapeTool> list = source.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer).ToList();
                        list.Add(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                        return smethod_35(newLeadPointManuallyInput, list, unitPoint_0, mCamCanvas);
                    }
                }
                LeadPoint leadPoint5 = LeadPointFactory.smethod_13(newLeadPointManuallyInput, double_1, bool_2);
                if (leadPoint5 != null)
                {
                    return leadPoint5;
                }
            }
            return null;
        }

        private static T smethod_11<T>(NewLeadPointInput newLeadPointInput_0)
        {
            Type typeFromHandle = typeof(T);
            if (typeFromHandle == typeof(ManualCommonCutLeadPoint))
            {
                LeadPoint leadPoint = LeadPointFactory.smethod_17(newLeadPointInput_0);
                return (T)(object)((leadPoint is T) ? leadPoint : null);
            }
            if (typeFromHandle == typeof(AutoOrderedCommonCutCloseShapeLeadPoint))
            {
                LeadPoint leadPoint2 = LeadPointFactory.smethod_25(newLeadPointInput_0);
                return (T)(object)((leadPoint2 is T) ? leadPoint2 : null);
            }
            if (typeFromHandle == typeof(AutoCommonCutLeadPoint))
            {
                LeadPoint leadPoint3 = LeadPointFactory.smethod_16(newLeadPointInput_0);
                return (T)(object)((leadPoint3 is T) ? leadPoint3 : null);
            }
            if (typeFromHandle == typeof(GroupedCommonCutLeadPoint))
            {
                throw new NotImplementedException("Not Possible");
            }
            if (typeFromHandle == typeof(BevelCloseShapeLeadPoint))
            {
                LeadPoint leadPoint4 = LeadPointFactory.smethod_28(newLeadPointInput_0);
                return (T)(object)((leadPoint4 is T) ? leadPoint4 : null);
            }
            if (typeFromHandle == typeof(LastCutCloseShapeLeadPoint))
            {
                LeadPoint leadPoint5 = LeadPointFactory.smethod_34(newLeadPointInput_0);
                return (T)(object)((leadPoint5 is T) ? leadPoint5 : null);
            }
            if (typeFromHandle == typeof(CutEdgeNotCutEdgeCloseShapeLeadPoint))
            {
                LeadPoint leadPoint6 = LeadPointFactory.smethod_37(newLeadPointInput_0);
                return (T)(object)((leadPoint6 is T) ? leadPoint6 : null);
            }
            if (typeFromHandle == typeof(InnerCloseShapeLeadPoint))
            {
                LeadPoint leadPoint7 = LeadPointFactory.smethod_6(newLeadPointInput_0);
                return (T)(object)((leadPoint7 is T) ? leadPoint7 : null);
            }
            if (typeFromHandle == typeof(OuterCloseShapeLeadPoint))
            {
                LeadPoint leadPoint8 = LeadPointFactory.smethod_10(newLeadPointInput_0);
                return (T)(object)((leadPoint8 is T) ? leadPoint8 : null);
            }
            if (typeFromHandle == typeof(MarkingShapeLeadPoint))
            {
                LeadPoint leadPoint9 = LeadPointFactory.smethod_0(newLeadPointInput_0);
                return (T)(object)((leadPoint9 is T) ? leadPoint9 : null);
            }
            if (typeFromHandle == typeof(OpenShapeLeadPoint))
            {
                LeadPoint leadPoint10 = LeadPointFactory.smethod_3(newLeadPointInput_0);
                return (T)(object)((leadPoint10 is T) ? leadPoint10 : null);
            }
            if (typeFromHandle == typeof(RemnantLeadPoint))
            {
                LeadPoint leadPoint11 = LeadPointFactory.smethod_40(newLeadPointInput_0);
                return (T)(object)((leadPoint11 is T) ? leadPoint11 : null);
            }
            if (typeFromHandle == typeof(MicroJointCloseShapeLeadPoint))
            {
                LeadPoint leadPoint12 = LeadPointFactory.smethod_42(newLeadPointInput_0);
                return (T)(object)((leadPoint12 is T) ? leadPoint12 : null);
            }
            return default;
        }

        public static bool SetLeadPointsForPartManually(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1)
        {
            try
            {
                camshapeTool_0.UpdateMeasurements();
                double hitWidth = wpfcamCanvas_1.CoOrdinateSys.GetHitWidth();
                if (hitWidth > 3.0)
                {
                    hitWidth = 3.0;
                }
                ToolPath toolPath = wpfcamCanvas_1.ToolPath;
                CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                int num = toolPath.FindLeadPointIndex(closedShapeOuterLayer);
                if (num >= 0)
                {
                    SetLeadPointManuallyAsPerSequence(closedShapeOuterLayer, camshapeTool_0, unitPoint_0, wpfcamCanvas_1, !closedShapeOuterLayer.IsOuterShape);
                    return true;
                }
                List<CAMShapeTool> currentCamShapes = wpfcamCanvas_1.GetCurrentCamShapes();
                List<CAMShapeTool> list = new();
                list.Add(camshapeTool_0);
                List<CAMShapeTool> list2 = list;
                if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                {
                    List<CAMShapeTool> list3 = currentCamShapes.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId).ToList();
                    if (list3 != null && list3.Count > 0)
                    {
                        list2.Clear();
                        list2.AddRange(list3);
                    }
                }
                List<LeadPoint> list4 = smethod_73(wpfcamCanvas_1, list2, currentCamShapes);
                if (list4 == null)
                {
                    return false;
                }
                if (ApplicationInfo.IsPipeCAM())
                {
                    List<LeadPoint> list5 = null;
                    if (wpfcamCanvas_1.ConfigurationSettings.XAxisDirection == CommonEnums.AxisDirection.Positive && wpfcamCanvas_1.ConfigurationSettings.YAxisDirection == CommonEnums.AxisDirection.Positive)
                    {
                        list5 = smethod_127(list4);
                    }
                    else if (wpfcamCanvas_1.ConfigurationSettings.XAxisDirection == CommonEnums.AxisDirection.Negetive && wpfcamCanvas_1.ConfigurationSettings.YAxisDirection == CommonEnums.AxisDirection.Positive)
                    {
                        list5 = smethod_127(list4);
                    }
                    if (!list5.IsNullOrEmpty())
                    {
                        smethod_70(list5, wpfcamCanvas_1.ConfigurationSettings.PipeCAxis);
                        list4 = list5;
                    }
                }
                toolPath.AddRange(list4);
                return true;
            }
            catch (Exception exception_)
            {
                Common.ShowMessage(Localization.LocalizedText.Get("Cam.ToolpathGenerationFailed"));
                ExceptionHelper.LogError(exception_);
                return false;
            }
        }

        public static void SetManualCuttingOrderWithIdenticalParts(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CommonCanvas wpfcommonCanvas_0, bool bool_2)
        {
            wpfcommonCanvas_0.CoOrdinateSys.GetHitWidth();
            Configuration configuration = Configuration.GetConfiguration();
            ToolPath toolPath = (wpfcommonCanvas_0 as CamCanvas).ToolPath;
            bool flag = !(idrawObject_0 is CloseShapeTool);
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            camshapeTool_0.UpdateMeasurementsAndLocation();
            UnitPoint centerOfGravityPoint = camshapeTool_0.CenterOfGravityPoint;
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint unitPoint2 = UnitPoint.Empty;
            UnitPoint unitPoint3 = UnitPoint.Empty;
            UnitPoint unitPoint4 = UnitPoint.Empty;
            double num = 0.0;
            if (camshapeTool_0.RotationAngle != 0.0)
            {
                num = camshapeTool_0.RotationAngle;
                unitPoint = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, (double)configuration.FirstRotation - num);
                unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, (double)configuration.SecondRotation - num);
                unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
                unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, (double)configuration.FourthRotation - num);
            }
            else
            {
                switch (camshapeTool_0.Rotation)
                {
                    case 0:
                    case 1:
                        num = configuration.FirstRotation;
                        unitPoint = unitPoint_0;
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                        unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                        unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                        break;
                    case 2:
                        num = configuration.SecondRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                        unitPoint2 = unitPoint_0;
                        unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                        unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                        break;
                    case 3:
                        num = configuration.ThirdRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                        unitPoint3 = unitPoint_0;
                        unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                        break;
                    case 4:
                        num = configuration.FourthRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                        unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                        unitPoint4 = unitPoint_0;
                        break;
                }
            }
            for (int i = 1; i < toolPath.Count && leadPointValidityInput.IsAllowedToContinue; i++)
            {
                LeadPoint leadPoint = toolPath[i];
                if (leadPoint is RemnantLeadPoint || leadPoint is BevelCloseShapeLeadPoint || leadPoint is BevelLeadPoint || leadPoint is LastCutCloseShapeLeadPoint || leadPoint is LastCutEdgeLeadPoint || (leadPoint.CamShape.UniqueID != camshapeTool_0.UniqueID && leadPoint.CamShape.Id != camshapeTool_0.Id && Convert.ToString(leadPoint.CamShape.Data) != Convert.ToString(camshapeTool_0.Data)))
                {
                    continue;
                }
                if (bool_2)
                {
                    double double_ = leadPoint.CamShape.RotationAngle % 360.0;
                    double double_2 = camshapeTool_0.RotationAngle % 360.0;
                    if (!double_.EqualsInPrecision(double_2, 1.0))
                    {
                        continue;
                    }
                }
                LeadPoint leadPoint2 = leadPoint;
                if (!(leadPoint2.OriginalDrawObject.FamilyId == idrawObject_0.FamilyId))
                {
                    continue;
                }
                int num2 = toolPath.FindLeadPointIndex(leadPoint2.OriginalDrawObject);
                if (num2 == -1)
                {
                    continue;
                }
                leadPoint2.CamShape.UpdateMeasurementsAndLocation();
                UnitPoint centerOfGravityPoint2 = leadPoint2.CamShape.CenterOfGravityPoint;
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                if (camshapeTool_0 == leadPoint2.CamShape)
                {
                    unitPoint_1 = unitPoint_0;
                }
                else if (leadPoint2.CamShape.RotationAngle != 0.0)
                {
                    UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_0, centerOfGravityPoint, leadPoint2.CamShape.RotationAngle - num);
                    unitPoint_1 = centerOfGravityPoint2 + (rotatedPoint - centerOfGravityPoint);
                }
                else
                {
                    switch (leadPoint2.CamShape.Rotation)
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
                    }
                }
                if (flag && leadPoint2 is CommonCutLeadPoint)
                {
                    IDrawObject originalDrawObject = leadPoint2.OriginalDrawObject;
                    smethod_13(originalDrawObject, leadPoint2.CamShape, unitPoint_1, wpfcommonCanvas_0 as CamCanvas, bool_2: false, leadPointValidityInput);
                }
                else if (leadPoint2 is CommonCutLeadPoint)
                {
                    smethod_13(leadPoint2.CamShape.CAMShapeParam.ClosedShapeOuterLayer, leadPoint2.CamShape, unitPoint_1, wpfcommonCanvas_0 as CamCanvas, bool_2: false, leadPointValidityInput);
                }
                else if (idrawObject_0 is CloseShapeTool)
                {
                    bool bool_3 = !(idrawObject_0 is CloseShapeTool) || !(idrawObject_0 as CloseShapeTool).IsOuterShape;
                    smethod_13(leadPoint2.OriginalDrawObject, leadPoint2.CamShape, unitPoint_1, wpfcommonCanvas_0 as CamCanvas, bool_3, leadPointValidityInput);
                }
            }
        }

        public static void SetAutoCommonCutCuttingOrder(ref CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_1)
        {
            LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            NewLeadPointInput newLeadPointInput_ = new(null, camshapeTool_0, new List<CAMShapeTool>(), leadPointValidityInput_, WarnLeadIntersectsWithNestedShapes, configurationSettings);
            if (Enumerable.Count(camshapeTool_0.CAMShapeParam.CommonCutObjects, (IDrawObject idrawObject_0) => idrawObject_0 is PolyLineTool) > 0)
            {
                for (int num = 0; num < camshapeTool_0.CAMShapeParam.CommonCutObjects.Count; num++)
                {
                    if (!(camshapeTool_0.CAMShapeParam.CommonCutObjects[num] is PolyLineTool))
                    {
                        continue;
                    }
                    PolyLineTool polyLineTool_ = camshapeTool_0.CAMShapeParam.CommonCutObjects[num] as PolyLineTool;
                    List<LineTool> list = PolylineHelper.DividePolyLineToLines(polyLineTool_);
                    camshapeTool_0.CAMShapeParam.CommonCutObjects.RemoveAt(num);
                    list.Reverse();
                    foreach (LineTool item in list)
                    {
                        camshapeTool_0.CAMShapeParam.CommonCutObjects.Insert(num, item);
                    }
                    num += list.Count - 1;
                }
            }
            CAMShapeTool shape = camshapeTool_0;
            if (wpfcamCanvas_1.PartsCollection.FirstOrDefault((IPartInfo ipartInfo_0) => ipartInfo_0 is CommonCutPartInfo && !(ipartInfo_0 is ConnectedPartInfo) && ipartInfo_0.Data.ToString() == shape.Data.ToString()) is CommonCutPartInfo commonCutPartInfo)
            {
                List<LeadPoint> list2 = Class1542.smethod_10(camshapeTool_0, commonCutPartInfo.Clone() as CommonCutPartInfo, newLeadPointInput_);
                if (list2 != null)
                {
                    wpfcamCanvas_1.ToolPath.AddRange(list2);
                }
            }
        }

        public static void SetManualCommonCutCuttingOrder(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1)
        {
            if (!(wpfcamCanvas_1.PartsCollection.FirstOrDefault((IPartInfo ipartInfo_0) => ipartInfo_0 is CommonCutPartInfo && ipartInfo_0.Data.ToString() == camshapeTool_0.Data.ToString()) is CommonCutPartInfo commonCutPartInfo))
            {
                return;
            }
            UnitPoint unitPoint_1 = unitPoint_0;
            if (Enumerable.Count(camshapeTool_0.CAMShapeParam.CommonCutObjects, (IDrawObject drawObject) => drawObject is PolyLineTool) > 0)
            {
                for (int num = 0; num < camshapeTool_0.CAMShapeParam.CommonCutObjects.Count; num++)
                {
                    if (!(camshapeTool_0.CAMShapeParam.CommonCutObjects[num] is PolyLineTool))
                    {
                        continue;
                    }
                    PolyLineTool polyLineTool_ = camshapeTool_0.CAMShapeParam.CommonCutObjects[num] as PolyLineTool;
                    List<LineTool> list = PolylineHelper.DividePolyLineToLines(polyLineTool_);
                    camshapeTool_0.CAMShapeParam.CommonCutObjects.RemoveAt(num);
                    list.Reverse();
                    foreach (LineTool item in list)
                    {
                        camshapeTool_0.CAMShapeParam.CommonCutObjects.Insert(num, item);
                    }
                    num += list.Count - 1;
                }
            }
            UnitPoint unitPoint = new(camshapeTool_0.CurrentLocation.Location);
            if (camshapeTool_0.RotationAngle != 0.0)
            {
                unitPoint_0 = PointHelper.GetRotatedPoint(unitPoint_0, camshapeTool_0.CenterOfGravityPoint, 0.0 - camshapeTool_0.RotationAngle);
                CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
                cAMShapeTool.RotateShape(0.0 - camshapeTool_0.RotationAngle, cAMShapeTool.CenterOfGravityPoint);
                unitPoint = new UnitPoint(cAMShapeTool.CurrentLocation.Location);
            }
            unitPoint_0 -= unitPoint;
            List<CommonCutType> list2 = Class1542.smethod_9(commonCutPartInfo.CommonCutTypes);
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2.Select((CommonCutType commonCutType_0) => commonCutType_0.ModifiedShape).ToList());
            UnitPoint unitPoint_2 = new UnitPoint(0.0, 0.0) - new UnitPoint(boundingRectangle.Location);
            if (!unitPoint_2.IsZero)
            {
                list2.ForEach((CommonCutType commonCutType_0) =>
                {
                    commonCutType_0.Move(unitPoint_2);
                });
            }
            List<UnitPoint> list3 = Class1542.smethod_0(list2, unitPoint_0, wpfcamCanvas_1.CoOrdinateSys.GetHitWidth());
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
                if (camshapeTool_0.RotationAngle != 0.0)
                {
                    list3[num3] = PointHelper.GetRotatedPoint(list3[num3], camshapeTool_0.CenterOfGravityPoint, camshapeTool_0.RotationAngle);
                }
            }
            List<LeadPoint> list4 = smethod_12(list3, camshapeTool_0, unitPoint_1, wpfcamCanvas_1);
            if (list4 != null)
            {
                Class1542.smethod_8(wpfcamCanvas_1.ToolPath, list4, camshapeTool_0);
            }
        }

        private static List<LeadPoint> smethod_12(List<UnitPoint> list_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1)
        {
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            double hitWidth = wpfcamCanvas_1.CoOrdinateSys.GetHitWidth();
            ToolPath toolPath = wpfcamCanvas_1.ToolPath;
            new List<CAMShapeTool>();
            List<LeadPoint> list = new();
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            List<CAMShapeTool> list2 = (from cAMShapeTool in wpfcamCanvas_1.GetCurrentCamShapes()
                                        where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                        select cAMShapeTool).ToList();
            int num = 0;
            while (true)
            {
                if (num < list_0.Count)
                {
                    UnitPoint unitPoint_1 = list_0[num];
                    ShapeFinder.Class2133 @class = ShapeFinder.smethod_1(unitPoint_1, wpfcamCanvas_1);
                    if (@class != null)
                    {
                        IDrawObject iDrawObject_ = @class.IDrawObject_0;
                        LeadPoint leadPoint = null;
                        if (iDrawObject_ is CloseShapeTool)
                        {
                            CloseShapeTool closeShapeTool = iDrawObject_ as CloseShapeTool;
                            bool flag = !closeShapeTool.IsOuterShape;
                            if (closeShapeTool.OperationMode.Mode == CommonEnums.eOperationMode.Cutting && !flag)
                            {
                                if (!closeShapeTool.IsPointOn(unitPoint_0, bool_0: false, hitWidth))
                                {
                                    goto IL_01b6;
                                }
                                NewLeadPointManuallyInput newLeadPointManuallyInput_ = new(closeShapeTool, camshapeTool_0, list2, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configurationSettings, unitPoint_0);
                                LeadPoint leadPoint2 = LeadPointFactory.smethod_13(newLeadPointManuallyInput_, hitWidth, bool_0: false);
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
                                leadPoint = smethod_10(closeShapeTool, camshapeTool_0, unitPoint_1, toolPath, out int_, hitWidth, flag, list2, configurationSettings, leadPointValidityInput);
                            }
                        }
                        else
                        {
                            if (!(iDrawObject_ is LineTool))
                            {
                                throw new ApplicationException("Error in Lead");
                            }
                            LineTool lineTool_0 = iDrawObject_ as LineTool;
                            if (list.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject == lineTool_0) > -1)
                            {
                                goto IL_01b6;
                            }
                            CloseShapeTool idrawObject_ = CloseShapeTool.CreateCloseShapeFromDrawObject(lineTool_0);
                            NewLeadPointInput newLeadPointInput_ = new(idrawObject_, camshapeTool_0, null, leadPointValidityInput, WarnLeadIntersectsWithNestedShapes, configurationSettings);
                            leadPoint = LeadPointFactory.smethod_19(newLeadPointInput_, iDrawObject_);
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

        public static bool MoveLeadPointManually(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1, bool bool_2, ref bool bool_3, ToolPath toolPath_0 = null)
        {
            LeadPointValidityInput leadPointValidityInput = new(bool_3);
            bool result = smethod_13(idrawObject_0, camshapeTool_0, unitPoint_0, wpfcamCanvas_1, bool_2, leadPointValidityInput, toolPath_0);
            bool_3 = leadPointValidityInput.IsCheckIntersectionWithOtherShapes;
            return result;
        }

        private static bool smethod_13(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1, bool bool_2, LeadPointValidityInput leadPointValidityInput_0, ToolPath toolPath_0 = null)
        {
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            ToolPath toolPath = (toolPath_0 == null) ? wpfcamCanvas_1.ToolPath : toolPath_0;
            double num = wpfcamCanvas_1.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            int num2 = -1;
            LeadPoint leadPoint = toolPath.FindLeadPoint(idrawObject_0);
            if (leadPoint == null)
            {
                leadPoint = toolPath.FindSlicingLeadPoint(camshapeTool_0);
            }
            if (leadPoint == null && idrawObject_0 is CloseShapeTool)
            {
                CloseShapeTool closeShapeTool = idrawObject_0 as CloseShapeTool;
                bool isOuterShape = closeShapeTool.IsOuterShape;
                int num3 = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.CamShape == camshapeTool_0 && leadPoint_0 is AutoCommonCutLeadPoint);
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
            List<CAMShapeTool> list = (from cAMShapeTool in wpfcamCanvas_1.GetCurrentCamShapes()
                                       where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                       select cAMShapeTool).ToList();
            if (num2 < 0)
            {
                LeadPoint leadPoint2 = smethod_10(idrawObject_0, camshapeTool_0, unitPoint_0, toolPath, out int int_, num, bool_2, list, configurationSettings, leadPointValidityInput_0);
                if (leadPoint2 != null)
                {
                    if (!smethod_1(leadPoint2))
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
                    bool result = smethod_7(wpfcamCanvas_1, leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, list, leadPointValidityInput_0);
                    AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = null;
                    return result;
                }
                if (leadPoint is LastCutCloseShapeLeadPoint)
                {
                    LeadPoint leadPoint3 = null;
                    LeadPoint leadPoint4 = null;
                    LeadPoint leadPoint5 = null;
                    List<LeadPoint> list2 = new();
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
                                if (smethod_43((leadPoint as LastCutCloseShapeLeadPoint).OriginalSideCloseShape))
                                {
                                    leadPoint4 = smethod_6(leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, bool_2, list, leadPointValidityInput_0);
                                    if (!smethod_1(leadPoint4))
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
                                leadPoint3 = smethod_37(newLeadPointInput_, leadPoint.OriginalDrawObject as CloseShapeTool);
                                if (leadPoint3 != null)
                                {
                                    if (!smethod_1(leadPoint3))
                                    {
                                        return false;
                                    }
                                    list2.Add(leadPoint3);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                leadPoint5 = smethod_38(newLeadPointInput_, leadPoint.OriginalDrawObject as CloseShapeTool);
                                if (leadPoint5 != null)
                                {
                                    if (!smethod_1(leadPoint5))
                                    {
                                        return false;
                                    }
                                    list2.Add(leadPoint5);
                                }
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
                if (leadPoint is BevelCloseShapeLeadPoint)
                {
                    return smethod_9(wpfcamCanvas_1, leadPoint as BevelCloseShapeLeadPoint, camshapeTool_0, unitPoint_0, num, num2, list, leadPointValidityInput_0);
                }
                LeadPoint leadPoint6 = smethod_6(leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, bool_2, list, leadPointValidityInput_0);
                if (leadPoint6 != null)
                {
                    if (!smethod_1(leadPoint6))
                    {
                        return false;
                    }
                    toolPath[num2] = leadPoint6;
                    if (camshapeTool_0.CAMShapeParam.CommonCutObjects.Count > 0 && wpfcamCanvas_1.CurrentCommand is RepeatLeadOnIdenticalPartsCommand)
                    {
                        toolPath = Class1542.smethod_15(camshapeTool_0, wpfcamCanvas_1, idrawObject_0 as CloseShapeTool, unitPoint_0, toolPath);
                    }
                    return true;
                }
            }
            return false;
        }

        public static void MoveLeadPoint(LeadPoint leadPoint_0, UnitPoint unitPoint_0)
        {
            leadPoint_0?.Move(unitPoint_0);
        }

        public static bool RotateLeadPoint(LeadPoint leadPoint_0, double double_1, UnitPoint unitPoint_0)
        {
            return leadPoint_0?.Rotate(double_1, unitPoint_0) ?? false;
        }

        public static List<LeadPoint> GetLeadPointsForExport(ToolPath toolPath_0)
        {
            List<LeadPoint> list = new();
            foreach (LeadPoint item in toolPath_0)
            {
                list.AddRange(item.Export());
            }
            return list;
        }

        public static bool WarnLeadIntersectsWithNestedShapes()
        {
            if (Class205.bool_1 && Class206.bool_3)
            {
                return Class205.bool_0;
            }
            string message = CustomResourceManager.GetUIMessage("PIERCING_WILL_OVERLAP_THE_PART") + Environment.NewLine +
                CustomResourceManager.GetUIMessage("DO_YOU_WANT_TO_CONTINUE");
            MessageBoxResult result = Common.ShowMessage(message, CustomResourceManager.GetUIMessage("Warning"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            Class205.bool_2 = true;
            Class205.bool_1 = true;
            Class205.bool_0 = true;
            Class206.bool_3 = result == MessageBoxResult.Yes;
            return true;
        }

        public static bool CanGenerateLeadPointUsingExtensionMethod(IDrawObject idrawObject_0, UnitPoint unitPoint_0, double double_1, ref UnitPoint unitPoint_1)
        {
            if (idrawObject_0 == null)
            {
                return false;
            }
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
                        if (curveParameter.IsGenerated)
                        {
                            if (ArcHelper.IsPointOnCurve(curveParameter, unitPoint_0, double_1))
                            {
                                unitPoint_1 = curveParameter.StartPoint;
                                return true;
                            }
                            break;
                        }
                        if (unitPoint_0.IsConnected(curveParameter.StartPoint, double_1))
                        {
                            unitPoint_1 = curveParameter.StartPoint;
                            return true;
                        }
                        if (unitPoint_0.IsConnected(curveParameter.EndPoint, double_1))
                        {
                            unitPoint_1 = curveParameter.EndPoint;
                            return true;
                        }
                        break;
                    }
                case CommonEnums.eShape.Line:
                    {
                        LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
                        if (unitPoint_0.IsConnected(lineParameter.StartPoint, double_1))
                        {
                            unitPoint_1 = lineParameter.StartPoint;
                            return true;
                        }
                        if (unitPoint_0.IsConnected(lineParameter.EndPoint, double_1))
                        {
                            unitPoint_1 = lineParameter.EndPoint;
                            return true;
                        }
                        break;
                    }
            }
            return false;
        }

        private static List<List<IDrawObject>> smethod_14(CloseShapeTool closeShapeTool_0)
        {
            List<IDrawObject> list = new();
            List<List<IDrawObject>> list2 = new();
            List<IDrawObject> list3 = new();
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            int num = -1;
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                if (drawingObjects[i].OperationMode.Mode != CommonEnums.eOperationMode.Loop)
                {
                    num = i;
                    break;
                }
            }
            if (num != 0 && num != -1)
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
                if (item.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                {
                    list3.Add(item);
                }
                else if (list3.Count > 0)
                {
                    list2.Add(list3.ToList());
                    list3.Clear();
                }
            }
            if (list3.Count > 0)
            {
                list2.Add(list3.ToList());
                list3.Clear();
            }
            return list2;
        }

        private static List<IDrawObject> smethod_15(List<IDrawObject> list_0)
        {
            if (list_0.Count == 3)
            {
                return list_0;
            }
            list_0.Remove(list_0.First());
            list_0.Remove(list_0.Last());
            return list_0;
        }

        public static List<LoopDetails> GetLoopDetails(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return new List<LoopDetails>();
            }
            double camCorrectCountourTolerance = CommonConstants.CamCorrectCountourTolerance;
            List<LoopDetails> list = new();
            List<List<IDrawObject>> list2 = smethod_14(closeShapeTool_0);
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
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
                IDrawObject firstLoopObject = (list3.Count > 3) ? list3.First() : null;
                IDrawObject lastLoopObject = (list3.Count > 3) ? list3.Last() : null;
                IDrawObject cuttingObject = ShapeHelper.smethod_64(list3.First(), drawingObjects);
                List<IDrawObject> list4 = smethod_15(list3);
                UnitPoint meetPoint = UnitPoint.Empty;
                if (list4.First().ObjectType == CommonEnums.eShape.Line && list4.Last().ObjectType == CommonEnums.eShape.Line)
                {
                    LineTool lineTool = list4.First() as LineTool;
                    LineTool lineTool2 = list4.Last() as LineTool;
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
                LoopDetails loopDetails = new();
                loopDetails.FirstLoopObject = firstLoopObject;
                loopDetails.LastLoopObject = lastLoopObject;
                loopDetails.CuttingObject = cuttingObject;
                loopDetails.Loop = list4;
                loopDetails.Index = num;
                loopDetails.MeetPoint = meetPoint;
                LoopDetails item = loopDetails;
                list.Add(item);
            }
            return list.OrderBy((LoopDetails loopDetails_0) => loopDetails_0.Index).ToList();
        }

        public static LoopDetails FindLoopBasedOnLoopObjectMeetPoint(UnitPoint unitPoint_0, List<LoopDetails> list_0)
        {
            foreach (LoopDetails item in list_0)
            {
                if (unitPoint_0.EqualsInPrecision4(item.MeetPoint))
                {
                    return item;
                }
            }
            return null;
        }

        public static LoopDetails FindLoopBasedOnLoopObject(IDrawObject idrawObject_0, List<LoopDetails> list_0)
        {
            if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
            {
                return null;
            }
            foreach (LoopDetails item in list_0)
            {
                if (item.FirstLoopObject == null || item.FirstLoopObject != idrawObject_0)
                {
                    if (item.LastLoopObject == null || item.LastLoopObject != idrawObject_0)
                    {
                        if (item.Loop.Contains(idrawObject_0))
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

        public static LoopDetails FindLoopBasedOnPoint(UnitPoint unitPoint_0, List<LoopDetails> list_0, double double_1)
        {
            foreach (LoopDetails item in list_0)
            {
                if (item.FirstLoopObject != null)
                {
                    UnitPoint[] polylinePoints = item.FirstLoopObject.GetPolylinePoints(isAllPoints: true);
                    if (smethod_16(polylinePoints, unitPoint_0, double_1))
                    {
                        return item;
                    }
                }
                if (item.LastLoopObject != null)
                {
                    UnitPoint[] polylinePoints2 = item.LastLoopObject.GetPolylinePoints(isAllPoints: true);
                    if (smethod_16(polylinePoints2, unitPoint_0, double_1))
                    {
                        return item;
                    }
                }
                foreach (IDrawObject item2 in item.Loop)
                {
                    UnitPoint[] polylinePoints3 = item2.GetPolylinePoints(isAllPoints: true);
                    if (smethod_16(polylinePoints3, unitPoint_0, double_1))
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        private static bool smethod_16(UnitPoint[] unitPoint_0, UnitPoint unitPoint_1, double double_1)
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

        public static void AddLoops(List<LoopDetails> list_0, LoopDetails loopDetails_0, List<IDrawObject> list_1)
        {
            if (list_0 == null)
            {
                return;
            }
            foreach (LoopDetails item in list_0)
            {
                IDrawObject idrawObject_0 = item.CuttingObject;
                if (idrawObject_0 == null)
                {
                    continue;
                }
                List<IDrawObject> list = list_1.Where((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId).ToList();
                if (list == null || list.Count == 0)
                {
                    continue;
                }
                IDrawObject drawObject = list.FirstOrDefault((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id);
                if (drawObject == null)
                {
                    list.FirstOrDefault();
                }
                if (drawObject == null)
                {
                    continue;
                }
                int num = list_1.IndexOf(drawObject);
                if (num >= 0)
                {
                    if (item.FirstLoopObject != null)
                    {
                        num = ShapeHelper.GetNextIndex(num, list_1.Count);
                    }
                    num++;
                    if (num <= list_1.Count)
                    {
                        list_1.InsertRange(num, item.Loop);
                    }
                    else
                    {
                        list_1.AddRange(item.Loop);
                    }
                }
            }
            if (loopDetails_0 != null)
            {
                list_1.RemoveAll((IDrawObject item) => loopDetails_0.Loop.Contains(item));
            }
        }

        public static void AddLoop(LoopDetails loopDetails_0, List<IDrawObject> list_0)
        {
            if (loopDetails_0 == null)
            {
                return;
            }
            IDrawObject idrawObject_0 = loopDetails_0.CuttingObject;
            if (idrawObject_0 == null)
            {
                return;
            }
            List<IDrawObject> list = list_0.Where((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId).ToList();
            if (list == null || list.Count == 0)
            {
                return;
            }
            IDrawObject drawObject = list.FirstOrDefault((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id);
            if (drawObject == null)
            {
                list.FirstOrDefault();
            }
            if (drawObject == null)
            {
                return;
            }
            int num = list_0.IndexOf(drawObject);
            if (num >= 0)
            {
                num++;
                if (loopDetails_0.FirstLoopObject != null)
                {
                    num++;
                }
                if (num <= list_0.Count)
                {
                    list_0.InsertRange(num, loopDetails_0.Loop);
                }
                else
                {
                    list_0.AddRange(loopDetails_0.Loop);
                }
            }
        }

        public static void RemoveLoops(List<LoopDetails> list_0, List<IDrawObject> list_1)
        {
            if (list_0 == null)
            {
                return;
            }
            using List<LoopDetails>.Enumerator enumerator = list_0.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Predicate<IDrawObject> predicate = null;
                LoopDetails loopDetails_0 = enumerator.Current;
                predicate = (IDrawObject idrawObject_0) => loopDetails_0.Loop.Contains(idrawObject_0);
                list_1.RemoveAll(predicate);
            }
        }

        public static void RemoveLoop(LoopDetails loopDetails_0, List<IDrawObject> list_0)
        {
            if (loopDetails_0 != null)
            {
                list_0.RemoveAll((IDrawObject idrawObject_0) => loopDetails_0.Loop.Contains(idrawObject_0));
            }
        }

        private static List<CAMShapeTool> smethod_18(CommonEnums.CommonCutType commonCutType_0, List<CAMShapeTool> list_0, List<CAMShapeTool> list_1)
        {
            int num = list_1.IndexOf(list_0.First());
            if (num < 0)
            {
                return list_1;
            }
            list_0.ForEach((CAMShapeTool camshapeTool_0) =>
            {
                list_1.Remove(camshapeTool_0);
            });
            list_1.InsertRange(num, list_0);
            switch (commonCutType_0)
            {
                case CommonEnums.CommonCutType.PartByPartCut:
                    list_1 = smethod_19(commonCutType_0, list_0, list_1);
                    break;
                case CommonEnums.CommonCutType.SliceCut:
                    list_1 = smethod_20(commonCutType_0, list_0, list_1);
                    break;
            }
            return list_1;
        }

        private static List<CAMShapeTool> smethod_19(CommonEnums.CommonCutType commonCutType_0, List<CAMShapeTool> list_0, List<CAMShapeTool> list_1)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_0[i];
                List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                if (closedShapeInnerObjects.Count == 0)
                {
                    continue;
                }
                List<CAMShapeTool> list_2 = new();
                for (int j = 0; j < closedShapeInnerObjects.Count; j++)
                {
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[j];
                    if (closeShapeTool.Children != null && closeShapeTool.Children.Count != 0)
                    {
                        list_2.AddRange(closeShapeTool.Children.ToList());
                    }
                }
                if (list_2 == null || list_2.Count == 0)
                {
                    continue;
                }
                list_2.ForEach((CAMShapeTool item) =>
                {
                    list_1.Remove(item);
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
                    List<CAMShapeTool> list = list_1.Where((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.CommoncutGroupId == camshapeTool_0.CommoncutGroupId).ToList();
                    if (list != null && list.Count != 0)
                    {
                        list.ForEach((CAMShapeTool item) =>
                        {
                            list_2.Remove(item);
                        });
                        list_1 = smethod_18(commonCutType_0, list, list_1);
                        num = -1;
                    }
                }
                list_1 = smethod_19(commonCutType_0, list_2, list_1);
            }
            return list_1;
        }

        private static List<CAMShapeTool> smethod_20(CommonEnums.CommonCutType commonCutType_0, List<CAMShapeTool> list_0, List<CAMShapeTool> list_1)
        {
            List<CAMShapeTool> list_2 = new();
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
                        list_2.AddRange(closeShapeTool.Children.ToList());
                    }
                }
            }
            if (list_2 != null && list_2.Count != 0)
            {
                list_2.ForEach((CAMShapeTool item) =>
                {
                    list_1.Remove(item);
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
                    List<CAMShapeTool> list = list_1.Where((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.CommoncutGroupId == camshapeTool_0.CommoncutGroupId).ToList();
                    if (list != null && list.Count != 0)
                    {
                        list.ForEach((CAMShapeTool item) =>
                        {
                            list_2.Remove(item);
                        });
                        list_1 = smethod_18(commonCutType_0, list, list_1);
                        num = -1;
                    }
                }
                list_1 = smethod_19(commonCutType_0, list_2, list_1);
                return list_1;
            }
            return list_1;
        }

        private static bool smethod_22(CAMShapeTool camshapeTool_0, params List<LeadPoint>[] list_0)
        {
            if (camshapeTool_0 != null && list_0 != null && list_0.Count() != 0)
            {
                List<LeadPoint> list = new();
                foreach (List<LeadPoint> list2 in list_0)
                {
                    if (list2 != null && list2.Count != 0)
                    {
                        list.AddRange(list2);
                    }
                }
                if (list != null && list.Count != 0)
                {
                    List<AutoOrderedCommonCutCloseShapeLeadPoint> list3 = list.Where((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint && (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>().ToList();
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

        private static void smethod_26(bool bool_2, NewLeadPointInput newLeadPointInput_0, List<Class1335> list_0, Func<NewLeadPointInput, CloseShapeTool, LeadPoint> func_38, ref List<LeadPoint> list_1)
        {
            if (list_0 == null || list_0.Count == 0)
            {
                return;
            }
            List<LeadPoint> list = new();
            List<CloseShapeTool> list2 = Class1329.smethod_1(list_0);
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
                    LeadPoint leadPoint = func_38(newLeadPointInput_0, closeShapeTool);
                    if (leadPoint != null)
                    {
                        list.Add(leadPoint);
                    }
                }
            }
            for (int j = 0; j < list.Count; j++)
            {
                LeadPoint leadPoint2 = list[j];
                CloseShapeTool closeShapeTool_ = leadPoint2.OriginalDrawObject as CloseShapeTool;
                List<Class1335> list3 = Class1329.smethod_2(closeShapeTool_, list_0);
                if (list3 != null && list3.Count != 0)
                {
                    smethod_26(bool_2, newLeadPointInput_0, list3, func_38, ref list_1);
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

        private static LeadPoint smethod_27(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            return smethod_11<MarkingShapeLeadPoint>(newLeadPointInput_0);
        }

        private static LeadPoint smethod_28(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            return smethod_11<OpenShapeLeadPoint>(newLeadPointInput_0);
        }

        private static LeadPoint smethod_29(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            try
            {
                LeadPoint leadPoint = null;
                if (CutEdgeNotCutEdgeHelper.smethod_2(closeShapeTool_0) && !CutEdgeNotCutEdgeHelper.smethod_1(closeShapeTool_0))
                {
                    leadPoint = GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput_0, closeShapeTool_0);
                }
                else
                {
                    leadPoint = HasMicroJoint(closeShapeTool_0) ? smethod_11<MicroJointCloseShapeLeadPoint>(newLeadPointInput_0) : smethod_11<InnerCloseShapeLeadPoint>(newLeadPointInput_0);
                }
                leadPoint?.SetLeadObject();
                return leadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static LeadPoint smethod_30(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            try
            {
                MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = smethod_11<MicroJointCloseShapeLeadPoint>(newLeadPointInput_0);
                microJointCloseShapeLeadPoint?.SetLeadObject();
                return microJointCloseShapeLeadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static LeadPoint smethod_31(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            return smethod_11<AutoOrderedCommonCutCloseShapeLeadPoint>(newLeadPointInput_0);
        }

        internal static bool smethod_32(CamCanvas wpfcamCanvas_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, ToolPath toolPath_0, double double_1, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                int num = toolPath_0.IndexOf(leadPoint_0);
                if (num < 0)
                {
                    return false;
                }
                bool bool_3 = false;
                int num2 = -1;
                AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint;
                AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = null;
                for (int i = 0; i < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; i++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[i];
                    if (autoOrderedCommonCutLeadPoint2 == null)
                    {
                        continue;
                    }
                    CloseShapeTool closeShapeTool = autoOrderedCommonCutLeadPoint2.OriginalSideCloseShape;
                    if (closeShapeTool == null)
                    {
                        closeShapeTool = autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool;
                    }
                    if (!closeShapeTool.PointInObject(wpfcamCanvas_1, unitPoint_0) || MicroJointHelper.HasMicroJoint(closeShapeTool))
                    {
                        continue;
                    }
                    for (int j = 0; j < autoOrderedCommonCutLeadPoint2.DrawObjects.Count; j++)
                    {
                        IDrawObject drawObject = autoOrderedCommonCutLeadPoint2.DrawObjects[j];
                        if (drawObject != null && drawObject.PointInObject(wpfcamCanvas_1, unitPoint_0) && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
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
                    if (!(autoOrderedCommonCutCloseShapeLeadPoint.Clone() is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint2))
                    {
                        return false;
                    }
                    CloseShapeTool originalSideCloseShape = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                    NewLeadPointInput newLeadPointInput = new(originalSideCloseShape, autoOrderedCommonCutCloseShapeLeadPoint2.CamShape, new List<CAMShapeTool>(), leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configuration);
                    newLeadPointInput.OriginalSideCloseShape = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                    NewLeadPointInput newLeadPointInput_ = newLeadPointInput;
                    if (!(LeadPointFactory.smethod_23(wpfcamCanvas_1, newLeadPointInput_, autoOrderedCommonCutCloseShapeLeadPoint2, originalSideCloseShape, unitPoint_0, new List<IDrawObject>()) is AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint3))
                    {
                        return false;
                    }
                    autoOrderedCommonCutLeadPoint3.SetLeadObject();
                    autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints.RemoveAt(num2);
                    autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints.Insert(num2, autoOrderedCommonCutLeadPoint3);
                    Tuple<bool, bool> tuple = smethod_119(autoOrderedCommonCutLeadPoint.IsOuterLead, autoOrderedCommonCutCloseShapeLeadPoint2, autoOrderedCommonCutLeadPoint3, list_0, ref bool_3);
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

        internal static bool smethod_33(CamCanvas wpfcamCanvas_1, LeadPoint leadPoint_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, ToolPath toolPath_0, double double_1, List<CAMShapeTool> list_0, LeadPointValidityInput leadPointValidityInput_0)
        {
            if (double_1 > 3.0)
            {
                double_1 = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                List<CAMShapeTool> ienumerable_ = list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && !CutEdgeNotCutEdgeHelper.smethod_2(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer)).ToList();
                List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(ienumerable_);
                CommonCutBySelectionCommand commonCutBySelectionCommand = new();
                shapesInCuttingOrder.Insert(0, camshapeTool_0);
                commonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
                LeadPointValidityInput.EnableValidationConditions();
                NewLeadPointInput newLeadPointInput_ = new(null, shapesInCuttingOrder.First(), list_0, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configuration);
                LeadPoint leadPoint = LeadPointFactory.smethod_27(newLeadPointInput_, unitPoint_0);
                if (leadPoint == null)
                {
                    leadPoint = smethod_35(newLeadPointInput_, shapesInCuttingOrder.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer).ToList(), unitPoint_0, wpfcamCanvas_1);
                }
                if (leadPoint != null && smethod_1(leadPoint))
                {
                    (leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut = (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
                    leadPoint.SetLeadObject();
                    List<List<LeadPoint>> list = new();
                    Dictionary<int, int> dictionary = new();
                    List<LeadPoint> list2 = new();
                    List<LeadPoint> list3 = (from leadPoint2 in toolPath_0.Skip(1)
                                             where leadPoint2.CamShape.CommoncutGroupId == camshapeTool_0.CommoncutGroupId && !(leadPoint2 is AutoOrderedCommonCutCloseShapeLeadPoint)
                                             select leadPoint2).ToList();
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
                    List<KeyValuePair<int, int>> list4 = dictionary.ToList();
                    bool isCommandBunchStarted;
                    if (!(isCommandBunchStarted = AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas.DataModel.UndoRedoBuffer.IsCommandBunchStarted))
                    {
                        AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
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
                        AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                    }
                    return true;
                }
                return false;
            }
            return true;
        }

        internal static bool smethod_34(CamCanvas wpfcamCanvas_1, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> list_0, ToolPath toolPath_0, List<CAMShapeTool> list_1, LeadPointValidityInput leadPointValidityInput_0)
        {
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            int num = toolPath_0.IndexOf(autoOrderedCommonCutCloseShapeLeadPoint_0);
            if (num < 0)
            {
                return false;
            }
            if (!(autoOrderedCommonCutCloseShapeLeadPoint_0.Clone() is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint))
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
                        CloseShapeTool originalSideCloseShape = item.OriginalSideCloseShape;
                        NewLeadPointInput newLeadPointInput = new(originalSideCloseShape, autoOrderedCommonCutCloseShapeLeadPoint.CamShape, new List<CAMShapeTool>(), leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configurationSettings);
                        newLeadPointInput.OriginalSideCloseShape = item.OriginalSideCloseShape;
                        NewLeadPointInput newLeadPointInput_ = newLeadPointInput;
                        if (!(LeadPointFactory.smethod_23(wpfcamCanvas_1, newLeadPointInput_, autoOrderedCommonCutCloseShapeLeadPoint, originalSideCloseShape, tuple.Item2, new List<IDrawObject>()) is AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint))
                        {
                            return false;
                        }
                        autoOrderedCommonCutLeadPoint.SetLeadObject();
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.RemoveAt(tuple.Item3);
                        autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Insert(tuple.Item3, autoOrderedCommonCutLeadPoint);
                        Tuple<bool, bool> tuple2 = smethod_119(item.IsOuterLead, autoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutLeadPoint, list_1, ref bool_);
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

        public static bool IsSlicingCommoncut(Configuration configuration_0)
        {
            return configuration_0.CommonCutStrategy == CommonEnums.CommonCutType.SliceCut;
        }

        public static bool IsSliceCutLeadPoint(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                return (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
            }
            return false;
        }

        internal static LeadPoint smethod_35(NewLeadPointInput newLeadPointInput_0, List<CloseShapeTool> list_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1 = null)
        {
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = list_0[0];
            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = smethod_11<AutoOrderedCommonCutCloseShapeLeadPoint>(newLeadPointInput_0);
            autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Clear();
            if (!AutoOrderedCommonCutCloseShapeLeadPoint.smethod_25(wpfcamCanvas_1, autoOrderedCommonCutCloseShapeLeadPoint, newLeadPointInput_0, list_0, unitPoint_0))
            {
                autoOrderedCommonCutCloseShapeLeadPoint = null;
            }
            return autoOrderedCommonCutCloseShapeLeadPoint;
        }

        private static LeadPoint smethod_36(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            try
            {
                return smethod_11<OuterCloseShapeLeadPoint>(newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        public static LeadPoint GetCutEdgeNotCutEdgeCloseShapeLeadPoint(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            newLeadPointInput_0.BevelType = BevelCuttingType.Side;
            newLeadPointInput_0.TargetShape = closeShapeTool_0;
            newLeadPointInput_0.OriginalSideCloseShape = closeShapeTool_0;
            try
            {
                return smethod_11<CutEdgeNotCutEdgeCloseShapeLeadPoint>(newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static LeadPoint smethod_37(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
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
                LeadPoint leadPoint = smethod_11<BevelCloseShapeLeadPoint>(newLeadPointInput_0);
                leadPoint?.SetLeadObject();
                return leadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static LeadPoint smethod_38(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0)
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
                LeadPoint leadPoint = smethod_11<BevelCloseShapeLeadPoint>(newLeadPointInput_0);
                leadPoint?.SetLeadObject();
                return leadPoint;
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_39(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, bool bool_2)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            LeadPoint leadPoint = null;
            newLeadPointInput_0.BevelType = bevelCuttingType_0;
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Side:
                    newLeadPointInput_0.TargetShape = closeShapeTool_0;
                    leadPoint = (!bool_2) ? smethod_11<OuterCloseShapeLeadPoint>(newLeadPointInput_0) : ((CloseShapeLeadPoint)smethod_11<InnerCloseShapeLeadPoint>(newLeadPointInput_0));
                    break;
                case BevelCuttingType.Top:
                    if (closeShapeTool_0.TopBevelCloseShape == null)
                    {
                        return null;
                    }
                    newLeadPointInput_0.TargetShape = closeShapeTool_0.TopBevelCloseShape;
                    newLeadPointInput_0.OriginalSideCloseShape = closeShapeTool_0;
                    leadPoint = smethod_11<BevelCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case BevelCuttingType.Bottom:
                    if (closeShapeTool_0.BottomBevelCloseShape == null)
                    {
                        return null;
                    }
                    newLeadPointInput_0.TargetShape = closeShapeTool_0.BottomBevelCloseShape;
                    newLeadPointInput_0.OriginalSideCloseShape = closeShapeTool_0;
                    leadPoint = smethod_11<BevelCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
            }
            leadPoint?.SetLeadObject();
            return leadPoint;
        }

        internal static LeadPoint smethod_41(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_0, bool bool_3, bool bool_4, bool bool_5)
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
            LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = smethod_11<LastCutCloseShapeLeadPoint>(newLeadPointInput_0);
            lastCutCloseShapeLeadPoint?.SetLeadObject();
            return lastCutCloseShapeLeadPoint;
        }

        internal static void smethod_42(ToolPath toolPath_0, List<LeadPoint> list_0, Configuration configuration_0)
        {
            List<LeadPoint> list = toolPath_0.FindAll((LeadPoint leadPoint5) => leadPoint5 is OuterCloseShapeLeadPoint).ToList();
            foreach (LeadPoint leadPoint_0 in list)
            {
                LeadPoint leadPoint = null;
                LeadPoint leadPoint2 = null;
                CloseShapeTool closeShapeTool = leadPoint_0.OriginalDrawObject as CloseShapeTool;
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
                    }
                    if (flag)
                    {
                        break;
                    }
                }
                List<LeadPoint> list2 = list_0.FindAll((LeadPoint leadPoint5) => leadPoint5 is InnerCloseShapeLeadPoint && leadPoint5.CamShape == leadPoint_0.CamShape).ToList();
                if (list2.Count <= 0)
                {
                    continue;
                }
                foreach (LeadPoint item2 in list2)
                {
                    List<LeadPoint> list3 = new();
                    LeadPoint leadPoint3 = null;
                    LeadPoint leadPoint4 = null;
                    CloseShapeTool closeShapeTool_0 = item2.OriginalDrawObject as CloseShapeTool;
                    if (closeShapeTool_0.TopBevelCloseShape != null)
                    {
                        leadPoint3 = list_0.FirstOrDefault((LeadPoint leadPoint5) => leadPoint5.OriginalDrawObject != null && (leadPoint5.OriginalDrawObject as CloseShapeTool).Id == closeShapeTool_0.TopBevelCloseShape.Id && leadPoint5.Type == BevelCuttingType.Top);
                    }
                    if (closeShapeTool_0.BottomBevelCloseShape != null)
                    {
                        leadPoint4 = list_0.FirstOrDefault((LeadPoint leadPoint5) => leadPoint5.OriginalDrawObject != null && (leadPoint5.OriginalDrawObject as CloseShapeTool).Id == closeShapeTool_0.BottomBevelCloseShape.Id && leadPoint5.Type == BevelCuttingType.Bottom);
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
                        }
                    }
                    list3.Reverse();
                    list3.ForEach((LeadPoint item) =>
                    {
                        toolPath_0.Insert(int_0, item);
                    });
                }
            }
            UpdateOriginLeadPoint(toolPath_0);
            toolPath_0.AddRange(list_0);
        }

        public static void UpdateOriginLeadPoint(ToolPath toolPath_0)
        {
            if (ApplicationInfo.IsPipeCAM() && !toolPath_0.IsNullOrEmpty() && mCamCanvas != null)
            {
                OriginLeadPoint originLeadPoint = toolPath_0[0] as OriginLeadPoint;
                if (!originLeadPoint.LeadInPoint.IsEqual(mCamCanvas.OriginPoint))
                {
                    originLeadPoint.ChangeOrigin(mCamCanvas.OriginPoint);
                    toolPath_0.UpdateToolPathDrawing();
                }
            }
        }

        internal static bool smethod_43(CloseShapeTool closeShapeTool_0, bool bool_2 = false)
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
                    if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => !idrawObject_0.ShapeParam.HasBevel() || idrawObject_0.ShapeParam.Bevel.SideHeight > 0.0))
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

        internal static List<LeadPoint> smethod_44(CamCanvas wpfcamCanvas_1, CAMShapeTool camshapeTool_0)
        {
            if (mCamCanvas == null)
            {
                mCamCanvas = wpfcamCanvas_1;
            }
            return smethod_73(wpfcamCanvas_1, new List<CAMShapeTool> { camshapeTool_0 }, wpfcamCanvas_1.GetCurrentCamShapes());
        }

        internal static List<LeadPoint> smethod_45(CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_0)
        {
            if (mCamCanvas == null)
            {
                mCamCanvas = wpfcamCanvas_1;
            }
            return smethod_73(wpfcamCanvas_1, new List<CAMShapeTool>(list_0), wpfcamCanvas_1.GetCurrentCamShapes());
        }

        public static List<LeadPoint> GenerateToolPathInParentToChildOrder(IEnumerable<CAMShapeTool> ienumerable_0, CamCanvas wpfcamCanvas_1)
        {
            try
            {
                Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
                foreach (CAMShapeTool item in ienumerable_0)
                {
                    item.UpdateMeasurements();
                }
                List<CAMShapeTool> list = CuttingOrderHelper.smethod_1(ienumerable_0.ToList());
                if (list != null && list.Count != 0)
                {
                    List<LeadPoint> list2 = smethod_73(wpfcamCanvas_1, list, wpfcamCanvas_1.GetCurrentCamShapes());
                    if (list2 == null)
                    {
                        return null;
                    }
                    if (!wpfcamCanvas_1.RemnantShapes.IsNullOrEmpty())
                    {
                        NewLeadPointInput newLeadPointInput_ = new(null, null, null, LeadPointValidityInput.DisableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
                        List<LeadPoint> list3 = smethod_46(wpfcamCanvas_1.RemanantMarkingTexts, newLeadPointInput_);
                        if (!list3.IsNullOrEmpty())
                        {
                            list2.AddRange(list3);
                        }
                        List<RemnantTool> list_ = smethod_68(wpfcamCanvas_1.RemnantShapes, bool_2: false);
                        if (list2.Count > 0)
                        {
                            list_ = smethod_65(list_);
                            List<LeadPoint> list4 = smethod_69(list_, newLeadPointInput_);
                            if (!list4.IsNullOrEmpty())
                            {
                                list2.AddRange(list4);
                            }
                        }
                        List<RemnantTool> list_2 = smethod_68(wpfcamCanvas_1.RemnantShapes, bool_2: true);
                        List<LeadPoint> list5 = smethod_69(list_2, newLeadPointInput_);
                        if (!list5.IsNullOrEmpty())
                        {
                            list2.AddRange(list5);
                        }
                    }
                    return list2;
                }
                return null;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                _ = wpfcamCanvas_1.ShowCommandMessage(Localization.LocalizedText.Get("Cam.ToolpathGenerationFailed"),
                    ProductIdentity.Name, MessageBoxIcon.None);
                return null;
            }
        }

        private static List<LeadPoint> smethod_46(List<TextMarkTool> list_0, NewLeadPointInput newLeadPointInput_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<LeadPoint> list = new();
            foreach (TextMarkTool item in list_0)
            {
                if (newLeadPointInput_0 != null && item != null)
                {
                    List<LeadPoint> list_1 = new();
                    List<Class1335> list_2 = Class1329.smethod_0(item.TextMarkToolParam.TextMarkCloseShapes.ToList());
                    smethod_26(bool_2: true, newLeadPointInput_0, list_2, smethod_27, ref list_1);
                    if (!list_1.IsNullOrEmpty())
                    {
                        list.AddRange(list_1);
                    }
                }
            }
            return list;
        }

        public static List<LeadPoint> GenerateToolPathAsPerCuttingPathStrategy(IEnumerable<CAMShapeTool> ienumerable_0, CamCanvas wpfcamCanvas_1, CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode_0)
        {
            try
            {
                Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
                foreach (CAMShapeTool item in ienumerable_0)
                {
                    item.UpdateMeasurements();
                }
                List<CAMShapeTool> list = CuttingOrderHelper.smethod_1(ienumerable_0.ToList());
                if (list != null && list.Count != 0)
                {
                    List<LeadPoint> list2;
                    if (configurationSettings.CuttingStrategy != configurationSettings.InnerCuttingStrategy)
                    {
                        List<LeadPoint> list_ = smethod_51(wpfcamCanvas_1, list, wpfcamCanvas_1.GetCurrentCamShapes(), cuttingPathStragtegyMode_0, bool_2: true);
                        List<LeadPoint> list_2 = smethod_51(wpfcamCanvas_1, list, wpfcamCanvas_1.GetCurrentCamShapes(), cuttingPathStragtegyMode_0, bool_2: false);
                        list2 = smethod_48(list_, list_2);
                    }
                    else
                    {
                        list2 = smethod_51(wpfcamCanvas_1, list, wpfcamCanvas_1.GetCurrentCamShapes(), cuttingPathStragtegyMode_0, bool_2: true);
                    }
                    if (list2 == null)
                    {
                        return null;
                    }
                    if (wpfcamCanvas_1.RemnantShapes != null)
                    {
                        NewLeadPointInput newLeadPointInput_ = new(null, null, null, LeadPointValidityInput.DisableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
                        List<RemnantTool> list_3 = smethod_68(wpfcamCanvas_1.RemnantShapes, bool_2: false);
                        if (list2.Count > 0)
                        {
                            list_3 = smethod_65(list_3);
                            List<LeadPoint> list3 = smethod_69(list_3, newLeadPointInput_);
                            if (!list3.IsNullOrEmpty())
                            {
                                list2.AddRange(list3);
                            }
                        }
                        List<RemnantTool> list_4 = smethod_68(wpfcamCanvas_1.RemnantShapes, bool_2: true);
                        List<LeadPoint> list4 = smethod_69(list_4, newLeadPointInput_);
                        if (!list4.IsNullOrEmpty())
                        {
                            list2.AddRange(list4);
                        }
                    }
                    return list2;
                }
                return null;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                _ = wpfcamCanvas_1.ShowCommandMessage(Localization.LocalizedText.Get("Cam.ToolpathGenerationFailed"),
                    ProductIdentity.Name, MessageBoxIcon.None);
                return null;
            }
        }

        private static List<LeadPoint> smethod_47(List<LeadPoint> list_0, List<LeadPoint> list_1, UnitPoint unitPoint_0)
        {
            OuterLeadPointCost = 0.0;
            InnerLeadPointCost = 0.0;
            if (list_0 == null)
            {
                return list_1;
            }
            if (list_1 == null)
            {
                return list_0;
            }
            double outerLeadPointCost = smethod_49(list_0, unitPoint_0);
            double innerLeadPointCost = smethod_49(list_1, unitPoint_0);
            InnerLeadPointCost = innerLeadPointCost;
            OuterLeadPointCost = outerLeadPointCost;
            if (!(smethod_49(list_0, unitPoint_0) > smethod_49(list_1, unitPoint_0)))
            {
                return list_0;
            }
            return list_1;
        }

        private static List<LeadPoint> smethod_48(List<LeadPoint> list_0, List<LeadPoint> list_1)
        {
            return smethod_47(list_0, list_1, new UnitPoint(0.0, 0.0));
        }

        private static double smethod_49(List<LeadPoint> list_0, UnitPoint unitPoint_0)
        {
            double num = 0.0;
            if (list_0 != null)
            {
                UnitPoint unitPoint_1 = unitPoint_0;
                foreach (LeadPoint item in list_0)
                {
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    UnitPoint unitPoint_3 = UnitPoint.Empty;
                    ShapeHelper.GetLeadInOutPointPair(item, out unitPoint_2, out unitPoint_3);
                    if (!unitPoint_2.IsNullOrEmpty() && !unitPoint_3.IsNullOrEmpty())
                    {
                        num += PointHelper.Distance(unitPoint_1, unitPoint_2);
                        unitPoint_1 = unitPoint_3;
                    }
                }
            }
            return num;
        }

        private static List<LeadPoint> smethod_51(CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_0, List<CAMShapeTool> list_1, CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode_0, bool bool_2)
        {
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            List<LeadPoint> list = new();
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
            NewLeadPointInput newLeadPointInput_0 = new(null, null, null, LeadPointValidityInput.EnableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
            try
            {
                if (list_0 != null && list_0.Count != 0)
                {
                    List<CAMShapeTool> list2 = list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CAMShapeParam.MarkingShapes.Any()).ToList();
                    if (!list2.IsNullOrEmpty())
                    {
                        list2 = (!bool_2) ? CuttingOrderHelper.smethod_3(configurationSettings.InnerCuttingStrategy, configurationSettings.InnerXAxisDirection, configurationSettings.InnerYAxisDirection, list2.ToList()) : CuttingOrderHelper.smethod_3(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, list2.ToList());
                        if (cuttingPathStragtegyMode_0 == CommonEnums.CuttingPathStragtegyMode.AllSheetsmarkThenCut)
                        {
                            smethod_58(newLeadPointInput_0, bool_2);
                            List<LeadPoint> list3 = smethod_57(list2, newLeadPointInput_0, list_0, wpfcamCanvas_1, list_1);
                            List<CAMShapeTool> list_2 = smethod_60(list2);
                            smethod_53(list_2, list3);
                            List<LeadPoint> list_3 = smethod_64(newLeadPointInput_0, list_2, bool_2);
                            if (list_3 != null && list_3.Count > 0)
                            {
                                smethod_52(list3, ref list_3);
                                list.AddRange(list_3);
                            }
                            list2.Reverse();
                        }
                        else
                        {
                            smethod_58(newLeadPointInput_0, bool_2);
                            List<LeadPoint> list4 = smethod_63(newLeadPointInput_0, list2);
                            if (list4 != null && list4.Count > 0)
                            {
                                list.AddRange(list4);
                            }
                            list2.Reverse();
                        }
                    }
                    List<CAMShapeTool> list_4 = list_0.Except(list2).ToList();
                    list_4 = CuttingOrderHelper.smethod_2(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, list_4);
                    List<CAMShapeTool> list5 = new();
                    list5.AddRange(list2);
                    if (!list_4.IsNullOrEmpty())
                    {
                        list5.AddRange(list_4);
                    }
                    list5 = smethod_76(list5);
                    if (list5 == null)
                    {
                        return null;
                    }
                    List<int> list6 = list5.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId).Distinct().ToList();
                    if (list6.Count > 0)
                    {
                        foreach (int int_0 in list6)
                        {
                            if (int_0 != CommonConstants.DefaultCommonCutGroupId)
                            {
                                List<CAMShapeTool> list_5 = list_1.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == int_0).ToList();
                                new CommonCutBySelectionCommand().PrepeareShapeForToolPathGeneration(list_5);
                            }
                        }
                    }
                    if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.CAM))
                    {
                        if (list5.Any((CAMShapeTool camshapeTool_1) => BevelShapeHelper.HasAnyBevelCloseShape(camshapeTool_1)))
                        {
                            newLeadPointInput_0.BevelCutProcess = SelectBevelCutProcess();
                        }
                    }
                    else if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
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
                            smethod_74(camshapeTool_0);
                        }
                        else
                        {
                            smethod_75(camshapeTool_0);
                        }
                        if (list5.Count == list_1.Count)
                        {
                            newLeadPointInput_0.NestedShapes = list5.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
                        }
                        else
                        {
                            newLeadPointInput_0.NestedShapes = list_1.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
                        }
                        List<LeadPoint> list7 = smethod_80(newLeadPointInput_0, OpenShapeHelper.GetOpenShapesForPointTool(camshapeTool_0.CAMShapeParam.OpenShapes));
                        if (list7 != null && list7.Count > 0)
                        {
                            list.AddRange(list7);
                        }
                        List<LeadPoint> list8 = smethod_81(newLeadPointInput_0, camshapeTool_0, wpfcamCanvas_1, list_1);
                        if (list8 != null && list8.Count > 0)
                        {
                            list.AddRange(list8);
                        }
                        List<LeadPoint> list9 = smethod_80(newLeadPointInput_0, OpenShapeHelper.GetOpenShapesWithoutPointTool(camshapeTool_0.CAMShapeParam.OpenShapes));
                        if (list9 != null && list9.Count > 0)
                        {
                            list.AddRange(list9);
                        }
                        CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                        if (newLeadPointInput_0.CanGenerateLeadOppositeToCuttingStrategy)
                        {
                            unitPoint = CuttingOrderHelper.smethod_36(closedShapeOuterLayer);
                        }
                        newLeadPointInput_0.LeadLocationStrategy = CuttingOrderHelper.smethod_35(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, unitPoint, unitPoint_, newLeadPointInput_0.CanGenerateLeadOppositeToCuttingStrategy);
                        newLeadPointInput_0.TargetShape = closedShapeOuterLayer;
                        if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            if (CutEdgeNotCutEdgeHelper.smethod_2(closedShapeOuterLayer))
                            {
                                LeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput_0, closedShapeOuterLayer);
                                if (cutEdgeNotCutEdgeCloseShapeLeadPoint == null)
                                {
                                    continue;
                                }
                                list.Add(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                            }
                            else if (IsSlicingCommoncut(configurationSettings))
                            {
                                List<CAMShapeTool> list10 = list_1.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId).ToList();
                                List<CloseShapeTool> list_6 = list10.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer).ToList();
                                LeadPoint leadPoint = smethod_35(newLeadPointInput_0, list_6, UnitPoint.Empty);
                                if (leadPoint != null)
                                {
                                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0 = leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
                                    Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list10, wpfcamCanvas_1);
                                    foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
                                    {
                                        if (item.Key != null)
                                        {
                                            autoOrderedCommonCutCloseShapeLeadPoint_0.PartQtyDetails.Add(item.Key.Part.Id, item.Value);
                                        }
                                    }
                                    list10.ForEach((CAMShapeTool cAMShapeTool) =>
                                    {
                                        autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Add(cAMShapeTool.UniqueID);
                                    });
                                    list10.Remove(camshapeTool_0);
                                    foreach (CAMShapeTool item2 in list10.ToList())
                                    {
                                        newLeadPointInput_0.TargetCamShape = item2;
                                        List<LeadPoint> list11 = smethod_81(newLeadPointInput_0, item2, wpfcamCanvas_1, list_1);
                                        if (list11 != null && list11.Count > 0)
                                        {
                                            list.AddRange(list11);
                                        }
                                        list9 = smethod_79(newLeadPointInput_0, item2);
                                        if (list9 != null && list9.Count > 0)
                                        {
                                            list.AddRange(list9);
                                        }
                                        list5.Remove(item2);
                                    }
                                    list.Add(leadPoint);
                                }
                            }
                            else
                            {
                                if (smethod_22(camshapeTool_0, list, wpfcamCanvas_1.ToolPath.ToList()))
                                {
                                    continue;
                                }
                                LeadPoint leadPoint2 = smethod_31(newLeadPointInput_0, closedShapeOuterLayer);
                                if (leadPoint2 == null)
                                {
                                    continue;
                                }
                                list.Add(leadPoint2);
                            }
                        }
                        else
                        {
                            List<LeadPoint> list12 = smethod_83(newLeadPointInput_0, closedShapeOuterLayer, bevelCuttingSequence);
                            if (list12 != null && list12.Count > 0)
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
                            smethod_75(camshapeTool_0);
                        }
                    }
                    return list;
                }
                return null;
            }
            catch (Exception exception_)
            {
                Common.ShowMessage(Localization.LocalizedText.Get("Cam.ToolpathGenerationFailed"));
                ExceptionHelper.LogError(exception_);
                return null;
            }
        }

        private static void smethod_52(List<LeadPoint> list_0, ref List<LeadPoint> list_1)
        {
            if (list_1 == null || list_1.Count <= 0)
            {
                return;
            }
            foreach (LeadPoint leadPoint_0 in list_1)
            {
                if ((leadPoint_0.OriginalDrawObject as CloseShapeTool).IsCircle)
                {
                    LeadPoint leadPoint = list_0.FirstOrDefault((LeadPoint leadPoint2) => leadPoint2.OriginalDrawObject.Id == leadPoint_0.OriginalDrawObject.Id);
                    if (leadPoint != null)
                    {
                        leadPoint_0.LiloPointOnShape = leadPoint.LiloPointOnShape;
                        leadPoint_0.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint_0.LeadOutPoint = leadPoint.LiloPointOnShape;
                    }
                }
            }
        }

        private static void smethod_53(List<CAMShapeTool> list_0, List<LeadPoint> list_1)
        {
            foreach (CAMShapeTool item in list_0)
            {
                CloseShapeTool closeShapeTool_ = item.CAMShapeParam.ClosedShapeOuterLayer;
                _ = closeShapeTool_.CloseShapeParam.DrawingObjects.Count;
                CloseShapeTool closeShapeTool_2 = closeShapeTool_.CloneWithSameId();
                smethod_54(list_1, ref closeShapeTool_, ref closeShapeTool_2);
                foreach (CloseShapeTool markingShape in item.CAMShapeParam.MarkingShapes)
                {
                    closeShapeTool_ = markingShape;
                    closeShapeTool_2 = closeShapeTool_.CloneWithSameId();
                    smethod_54(list_1, ref closeShapeTool_, ref closeShapeTool_2);
                }
            }
        }

        private static void smethod_54(List<LeadPoint> list_0, ref CloseShapeTool closeShapeTool_0, ref CloseShapeTool closeShapeTool_1)
        {
            int count = closeShapeTool_0.CloseShapeParam.DrawingObjects.Count;
            CloseShapeTool closeShapeTool_2 = closeShapeTool_0;
            try
            {
                LeadPoint leadPoint = list_0.FirstOrDefault((LeadPoint leadPoint_0) => leadPoint_0.OriginalDrawObject.Id == closeShapeTool_2.Id);
                if (leadPoint == null)
                {
                    return;
                }
                IDrawObject idrawObject_ = leadPoint.DrawObjects.FirstOrDefault();
                if (closeShapeTool_2.IsCircle)
                {
                    return;
                }
                if (leadPoint.DrawObjects.Count != count)
                {
                    closeShapeTool_2.CloseShapeParam.DrawingObjects.Clear();
                    List<IDrawObject> list = leadPoint.DrawObjects.CloneWithSameId();
                    list.ForEach((IDrawObject drawObject) =>
                    {
                        drawObject.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                    });
                    closeShapeTool_2.CloseShapeParam.DrawingObjects.AddRange(list);
                }
                else
                {
                    smethod_56(idrawObject_, closeShapeTool_2, ref closeShapeTool_1);
                    if (!closeShapeTool_1.CloseShapeParam.DrawingObjects.IsNullOrEmpty())
                    {
                        closeShapeTool_2.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool_2.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void smethod_56(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, ref CloseShapeTool closeShapeTool_1)
        {
            int count = closeShapeTool_0.CloseShapeParam.DrawingObjects.Count;
            IDrawObject item = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id);
            int num = closeShapeTool_0.CloseShapeParam.DrawingObjects.IndexOf(item);
            int num2 = (num - 1) % count;
            if (num2 < 0)
            {
                num2 += count;
            }
            if (num != 0)
            {
                List<IDrawObject> collection = closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num2 + 1).Select((IDrawObject drawObject2) =>
                {
                    IDrawObject drawObject = drawObject2.Clone();
                    drawObject.Id = drawObject2.Id;
                    return drawObject;
                }).ToList();
                closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveRange(0, num2 + 1);
                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(collection);
            }
        }

        private static List<LeadPoint> smethod_57(List<CAMShapeTool> list_0, NewLeadPointInput newLeadPointInput_0, List<CAMShapeTool> list_1, CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_2)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<LeadPoint> list = new();
            using List<CAMShapeTool>.Enumerator enumerator = list_0.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<CAMShapeTool, bool> func = null;
                CAMShapeTool camshapeTool_0 = enumerator.Current;
                func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID;
                newLeadPointInput_0.NestedShapes = list_1.Where(func).ToList();
                newLeadPointInput_0.TargetCamShape = camshapeTool_0;
                CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                if ((!CutEdgeNotCutEdgeHelper.smethod_2(closedShapeOuterLayer) || CutEdgeNotCutEdgeHelper.smethod_1(closedShapeOuterLayer)) && !HasMicroJoint(closedShapeOuterLayer))
                {
                    LeadPoint leadPoint = smethod_36(newLeadPointInput_0, closedShapeOuterLayer);
                    if (leadPoint != null)
                    {
                        list.Add(leadPoint);
                    }
                }
                List<LeadPoint> list2 = smethod_81(newLeadPointInput_0, camshapeTool_0, wpfcamCanvas_1, list_2);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
            }
            return list;
        }

        private static LeadStrategyInput smethod_58(NewLeadPointInput newLeadPointInput_0, bool bool_2)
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
            return smethod_59(cuttingStrategy_, axisDirection_, axisDirection_2);
        }

        private static LeadStrategyInput smethod_59(CommonEnums.CuttingStrategy cuttingStrategy_0, CommonEnums.AxisDirection axisDirection_0, CommonEnums.AxisDirection axisDirection_1)
        {
            CommonEnums.AxisDirection axisDirection_2 = (axisDirection_0 == CommonEnums.AxisDirection.Positive) ? CommonEnums.AxisDirection.Negetive : CommonEnums.AxisDirection.Positive;
            CommonEnums.AxisDirection axisDirection_3 = (axisDirection_1 == CommonEnums.AxisDirection.Positive) ? CommonEnums.AxisDirection.Negetive : CommonEnums.AxisDirection.Positive;
            return new LeadStrategyInput(cuttingStrategy_0, axisDirection_2, axisDirection_3);
        }

        private static List<CAMShapeTool> smethod_60(List<CAMShapeTool> list_0)
        {
            List<CAMShapeTool> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool item = smethod_61(list_0[i]);
                list.Add(item);
            }
            return list;
        }

        private static CAMShapeTool smethod_61(CAMShapeTool camshapeTool_0)
        {
            CAMShapeTool cAMShapeTool = camshapeTool_0.CloneWithSameId();
            List<CloseShapeTool> markingShapes = camshapeTool_0.CAMShapeParam.MarkingShapes;
            if (cAMShapeTool == null)
            {
                return cAMShapeTool;
            }
            cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
            cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange(markingShapes);
            smethod_62(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
            List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
            foreach (CloseShapeTool item in closedShapeInnerObjects.ToList())
            {
                smethod_62(item);
                cAMShapeTool.CAMShapeParam.MarkingShapes.Add(item);
                cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Remove(item);
            }
            return cAMShapeTool;
        }

        private static void smethod_62(CloseShapeTool closeShapeTool_0)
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
                if (item.OperationMode.Mode != CommonEnums.eOperationMode.Marking)
                {
                    item.SetOperationMode(CommonEnums.eOperationMode.Marking);
                }
            }
            closeShapeTool_0.SetOperationMode(CommonEnums.eOperationMode.Marking);
        }

        private static List<LeadPoint> smethod_63(NewLeadPointInput newLeadPointInput_0, List<CAMShapeTool> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<LeadPoint> list = new();
            foreach (CAMShapeTool item in list_0)
            {
                CAMShapeTool camshapeTool_ = newLeadPointInput_0.TargetCamShape = item;
                List<LeadPoint> list2 = smethod_77(newLeadPointInput_0, camshapeTool_);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
            }
            return list;
        }

        private static List<LeadPoint> smethod_64(NewLeadPointInput newLeadPointInput_0, List<CAMShapeTool> list_0, bool bool_2)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            Configuration configuration = newLeadPointInput_0.Configuration;
            list_0 = (!bool_2) ? CuttingOrderHelper.smethod_3(configuration.InnerCuttingStrategy, configuration.InnerXAxisDirection, configuration.InnerYAxisDirection, list_0.ToList()) : CuttingOrderHelper.smethod_3(configuration.CuttingStrategy, configuration.XAxisDirection, configuration.YAxisDirection, list_0.ToList());
            List<LeadPoint> list = new();
            foreach (CAMShapeTool item in list_0)
            {
                List<LeadPoint> list2 = smethod_78(newLeadPointInput_0, item);
                if (!list2.IsNullOrEmpty())
                {
                    list.AddRange(list2);
                }
            }
            return list;
        }

        private static List<RemnantTool> smethod_65(List<RemnantTool> list_0)
        {
            if (!list_0.IsNullOrEmpty() && list_0.Count > 1)
            {
                Dictionary<CloseShapeTool, string> dictionary = new();
                List<RemnantTool> list = new();
                foreach (RemnantTool item in list_0)
                {
                    CloseShapeTool closeShapeTool = smethod_67(item);
                    if (closeShapeTool != null)
                    {
                        dictionary.Add(closeShapeTool, item.Id);
                    }
                }
                if (dictionary.Count > 0 && dictionary.Count < 2 && dictionary.Count > 0)
                {
                    return list_0;
                }
                List<CloseShapeTool> list_1 = dictionary.Select((KeyValuePair<CloseShapeTool, string> keyValuePair_0) => keyValuePair_0.Key).ToList();
                Configuration configuration = Configuration.GetConfiguration();
                List<CloseShapeTool> list2 = CuttingOrderHelper.smethod_4(CommonEnums.CuttingStrategy.Strategy5, configuration.InnerXAxisDirection, configuration.InnerYAxisDirection, list_1);
                {
                    foreach (CloseShapeTool item2 in list2)
                    {
                        string string_0 = dictionary[item2];
                        list.Add(list_0.FirstOrDefault((RemnantTool remnantTool_0) => remnantTool_0.Id == string_0));
                    }
                    return list;
                }
            }
            return list_0;
        }

        private static CloseShapeTool smethod_67(RemnantTool remnantTool_0)
        {
            int num = remnantTool_0.RemnantParam.Points.Length;
            RemnantParameter remnantParam = remnantTool_0.RemnantParam;
            if (remnantParam.Points.Count() < 2)
            {
                return null;
            }
            if (ShapeHelper.GetDirection(remnantParam.Points) == CommonEnums.eArc3PDirection.kCW)
            {
                remnantParam.Points = remnantTool_0.RemnantParam.Points.Reverse().ToArray();
            }
            List<IDrawObject> list = new();
            for (int i = 0; i < num && i != num - 1; i++)
            {
                UnitPoint p = remnantTool_0.RemnantParam.Points[i];
                UnitPoint p2 = remnantTool_0.RemnantParam.Points[i + 1];
                LineTool item = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2));
                list.Add(item);
            }
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            return CloseShapeTool.CreateCloseShapeFromShapes(list);
        }

        private static List<RemnantTool> smethod_68(List<RemnantTool> list_0, bool bool_2)
        {
            if (!bool_2)
            {
                return list_0.Where((RemnantTool remnantTool_0) => !remnantTool_0.IsValidRemnant).ToList();
            }
            return list_0.Where((RemnantTool remnantTool_0) => remnantTool_0.IsValidRemnant).ToList();
        }

        private static List<LeadPoint> smethod_69(List<RemnantTool> list_0, NewLeadPointInput newLeadPointInput_0)
        {
            List<LeadPoint> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                RemnantTool remnantTool = list_0[i];
                if (remnantTool != null)
                {
                    newLeadPointInput_0.TargetShape = remnantTool;
                    RemnantLeadPoint remnantLeadPoint = smethod_11<RemnantLeadPoint>(newLeadPointInput_0);
                    if (remnantLeadPoint != null)
                    {
                        list.Add(remnantLeadPoint);
                    }
                }
            }
            return list;
        }

        private static void smethod_70(List<LeadPoint> list_0, double double_1)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            try
            {
                foreach (LeadPoint item in list_0)
                {
                    if (item is BevelCloseShapeLeadPoint)
                    {
                        BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = item as BevelCloseShapeLeadPoint;
                        foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                        {
                            if (!bevelLeadPoint.DrawObjects.IsNullOrEmpty())
                            {
                                smethod_71(bevelLeadPoint.DrawObjects, double_1);
                                smethod_72(bevelLeadPoint.LeadInObject, double_1);
                                smethod_72(bevelLeadPoint.LeadOutObject, double_1);
                            }
                        }
                        if (bevelCloseShapeLeadPoint.LeadInObject.ShapeParam.Bevel == null)
                        {
                            SetTempBevel(bevelCloseShapeLeadPoint.LeadInObject);
                        }
                        smethod_72(bevelCloseShapeLeadPoint.LeadInObject, double_1);
                        if (bevelCloseShapeLeadPoint.LeadOutObject.ShapeParam.Bevel == null)
                        {
                            SetTempBevel(bevelCloseShapeLeadPoint.LeadOutObject);
                        }
                        smethod_72(bevelCloseShapeLeadPoint.LeadOutObject, double_1);
                    }
                    else if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = item as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                        {
                            if (!cutEdgeNotCutEdgeLeadPoint.DrawObjects.IsNullOrEmpty())
                            {
                                smethod_71(cutEdgeNotCutEdgeLeadPoint.DrawObjects, double_1);
                                smethod_72(cutEdgeNotCutEdgeLeadPoint.LeadInObject, double_1);
                                smethod_72(cutEdgeNotCutEdgeLeadPoint.LeadOutObject, double_1);
                            }
                        }
                        smethod_72(cutEdgeNotCutEdgeCloseShapeLeadPoint.LeadInObject, double_1);
                        smethod_72(cutEdgeNotCutEdgeCloseShapeLeadPoint.LeadOutObject, double_1);
                    }
                    else if (item is InnerCloseShapeLeadPoint)
                    {
                        smethod_71(item.DrawObjects, double_1);
                        smethod_72(item.LeadInObject, double_1);
                        smethod_72(item.LeadInObject, double_1);
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static void SetTempBevel(IDrawObject idrawObject_0)
        {
            string string_ = new MaterialThickness().FetchThicknessByMaterialThicknessID(mCamCanvas.ConfigurationSettings.MaterialThicknessId);
            double topHeight = string_.ConvertToDoubleSafe();
            BevelVGroove bevelVGroove = new();
            bevelVGroove.TopAngle = 0.0;
            bevelVGroove.TopHeight = topHeight;
            bevelVGroove.SideHeight = 0.0;
            bevelVGroove.BottomAngle = 0.0;
            bevelVGroove.BottomHeight = 0.0;
            bevelVGroove.OffsetBottomBevel = false;
            bevelVGroove.OffsetTopBevel = true;
            bevelVGroove.AppliedOn = 0;
            bevelVGroove.IsTemp = true;
            BevelVGroove bevel = bevelVGroove;
            idrawObject_0.ShapeParam.Bevel = bevel;
        }

        private static void smethod_71(List<IDrawObject> list_0, double double_1)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject.ShapeParam.HasBevel() && drawObject.ShapeParam.HasBevel(BevelCuttingType.Top))
                {
                    smethod_72(drawObject, double_1);
                }
                else if (drawObject.ShapeParam.Bevel != null && drawObject.ShapeParam.Bevel.IsTemp)
                {
                    smethod_72(drawObject, double_1);
                    drawObject.ShapeParam.DAngle = 0.0;
                }
                else
                {
                    drawObject.ShapeParam.DAngle = 0.0;
                }
            }
        }

        private static void smethod_72(IDrawObject idrawObject_0, double double_1)
        {
            if (idrawObject_0.ShapeParam.Bevel != null)
            {
                idrawObject_0.ShapeParam.Bevel.CAxisStartAngle = double_1;
                idrawObject_0.ShapeParam.Bevel.CAxisEndAngle = double_1;
                _ = idrawObject_0.ShapeParam.Bevel.IsTemp;
            }
        }

        public static UnitPoint GetRightBottomPartFindVectorPoint(List<CAMShapeTool> list_0, UnitPoint unitPoint_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return unitPoint_0;
            }
            CommonEnums.LeadLocationStrategy leadLocationStrategy_ = CommonEnums.LeadLocationStrategy.BottomRight;
            List<CAMShapeTool> list = CuttingOrderHelper.smethod_2(CommonEnums.CuttingStrategy.Strategy2, CommonEnums.AxisDirection.Negetive, CommonEnums.AxisDirection.Positive, list_0);
            if (!list.IsNullOrEmpty())
            {
                CAMShapeTool cAMShapeTool = list.FirstOrDefault();
                CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloneWithSameId();
                List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
                ShapeHelper.ConnectShapes(ref list_1);
                List<IDrawObject> source = CuttingOrderHelper.smethod_39(leadLocationStrategy_, list_1);
                return CuttingOrderHelper.smethod_37(leadLocationStrategy_, source.FirstOrDefault(), CommonEnums.TryLeadAt.PointAt315Angle);
            }
            return unitPoint_0;
        }

        private static List<LeadPoint> smethod_73(CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_0, List<CAMShapeTool> list_1)
        {
            try
            {
                if (list_0 != null && list_0.Count != 0)
                {
                    Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
                    list_0 = CuttingOrderHelper.smethod_2(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, list_0.ToList());
                    if (list_0 == null)
                    {
                        return null;
                    }
                    list_0 = smethod_76(list_0);
                    if (list_0 == null)
                    {
                        return null;
                    }
                    List<int> list = list_0.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId).Distinct().ToList();
                    if (list.Count > 0)
                    {
                        foreach (int int_0 in list)
                        {
                            if (int_0 != CommonConstants.DefaultCommonCutGroupId)
                            {
                                List<CAMShapeTool> list_2 = list_1.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == int_0).ToList();
                                new CommonCutBySelectionCommand().PrepeareShapeForToolPathGeneration(list_2);
                            }
                        }
                    }
                    List<LeadPoint> list2 = new();
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint = UnitPoint.Empty;
                    List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
                    NewLeadPointInput newLeadPointInput_0 = new(null, null, null, LeadPointValidityInput.EnableValidationConditions(), WarnLeadIntersectsWithNestedShapes, configurationSettings);
                    if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.CAM))
                    {
                        if (list_0.Any((CAMShapeTool camshapeTool_1) => BevelShapeHelper.HasAnyBevelCloseShape(camshapeTool_1)))
                        {
                            newLeadPointInput_0.BevelCutProcess = SelectBevelCutProcess();
                        }
                    }
                    else if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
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
                            smethod_74(camshapeTool_0);
                        }
                        else
                        {
                            smethod_75(camshapeTool_0);
                        }
                        if (list_0.Count == list_1.Count)
                        {
                            newLeadPointInput_0.NestedShapes = list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
                        }
                        else
                        {
                            newLeadPointInput_0.NestedShapes = list_1.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
                        }
                        List<LeadPoint> list3 = smethod_77(newLeadPointInput_0, camshapeTool_0);
                        if (list3 != null && list3.Count > 0)
                        {
                            list2.AddRange(list3);
                        }
                        List<LeadPoint> list4 = smethod_80(newLeadPointInput_0, OpenShapeHelper.GetOpenShapesForPointTool(camshapeTool_0.CAMShapeParam.OpenShapes));
                        if (list4 != null && list4.Count > 0)
                        {
                            list2.AddRange(list4);
                        }
                        List<LeadPoint> list5 = smethod_81(newLeadPointInput_0, camshapeTool_0, wpfcamCanvas_1, list_1);
                        if (list5 != null && list5.Count > 0)
                        {
                            list2.AddRange(list5);
                        }
                        List<LeadPoint> list6 = smethod_80(newLeadPointInput_0, OpenShapeHelper.GetOpenShapesWithoutPointTool(camshapeTool_0.CAMShapeParam.OpenShapes));
                        if (list6 != null && list6.Count > 0)
                        {
                            list2.AddRange(list6);
                        }
                        CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                        if (newLeadPointInput_0.CanGenerateLeadOppositeToCuttingStrategy)
                        {
                            unitPoint = CuttingOrderHelper.smethod_36(closedShapeOuterLayer);
                        }
                        newLeadPointInput_0.LeadLocationStrategy = CuttingOrderHelper.smethod_35(configurationSettings.CuttingStrategy, configurationSettings.XAxisDirection, configurationSettings.YAxisDirection, unitPoint, unitPoint_, newLeadPointInput_0.CanGenerateLeadOppositeToCuttingStrategy);
                        newLeadPointInput_0.TargetShape = closedShapeOuterLayer;
                        if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            if (CutEdgeNotCutEdgeHelper.smethod_2(closedShapeOuterLayer))
                            {
                                LeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput_0, closedShapeOuterLayer);
                                if (cutEdgeNotCutEdgeCloseShapeLeadPoint == null)
                                {
                                    continue;
                                }
                                list2.Add(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                            }
                            else if (IsSlicingCommoncut(configurationSettings))
                            {
                                List<CAMShapeTool> list7 = list_1.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId).ToList();
                                List<CloseShapeTool> list_3 = list7.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer).ToList();
                                LeadPoint leadPoint = smethod_35(newLeadPointInput_0, list_3, UnitPoint.Empty);
                                if (leadPoint != null)
                                {
                                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0 = leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
                                    Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list7, wpfcamCanvas_1);
                                    foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
                                    {
                                        if (item.Key != null)
                                        {
                                            autoOrderedCommonCutCloseShapeLeadPoint_0.PartQtyDetails.Add(item.Key.Part.Id, item.Value);
                                        }
                                    }
                                    list7.ForEach((CAMShapeTool cAMShapeTool) =>
                                    {
                                        autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Add(cAMShapeTool.UniqueID);
                                    });
                                    list7.Remove(camshapeTool_0);
                                    foreach (CAMShapeTool item2 in list7.ToList())
                                    {
                                        newLeadPointInput_0.TargetCamShape = item2;
                                        list3 = smethod_77(newLeadPointInput_0, item2);
                                        if (list3 != null && list3.Count > 0)
                                        {
                                            list2.AddRange(list3);
                                        }
                                        List<LeadPoint> list8 = smethod_81(newLeadPointInput_0, item2, wpfcamCanvas_1, list_1);
                                        if (list8 != null && list8.Count > 0)
                                        {
                                            list2.AddRange(list8);
                                        }
                                        list6 = smethod_79(newLeadPointInput_0, item2);
                                        if (list6 != null && list6.Count > 0)
                                        {
                                            list2.AddRange(list6);
                                        }
                                        list_0.Remove(item2);
                                    }
                                    list2.Add(leadPoint);
                                }
                            }
                            else
                            {
                                if (smethod_22(camshapeTool_0, list2, wpfcamCanvas_1.ToolPath.ToList()))
                                {
                                    continue;
                                }
                                LeadPoint leadPoint2 = smethod_31(newLeadPointInput_0, closedShapeOuterLayer);
                                if (leadPoint2 == null)
                                {
                                    continue;
                                }
                                list2.Add(leadPoint2);
                            }
                        }
                        else
                        {
                            List<LeadPoint> list9 = smethod_83(newLeadPointInput_0, closedShapeOuterLayer, bevelCuttingSequence);
                            if (list9 != null && list9.Count > 0)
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
                            smethod_75(camshapeTool_0);
                        }
                    }
                    return list2;
                }
                return null;
            }
            catch (Exception exception_)
            {
                Common.ShowMessage(Localization.LocalizedText.Get("Cam.ToolpathGenerationFailed"));
                ExceptionHelper.LogError(exception_);
                return null;
            }
        }

        private static void smethod_74(CAMShapeTool camshapeTool_0)
        {
            foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
            {
                BevelShapeHelper.DisableSideCutting(drawingObject, bool_1: true);
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    BevelShapeHelper.DisableSideCutting(drawingObject2, bool_1: false);
                }
            }
        }

        private static void smethod_75(CAMShapeTool camshapeTool_0)
        {
            foreach (IDrawObject drawingObject in camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
            {
                BevelShapeHelper.EnableSideCutting(drawingObject, bool_1: true);
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                foreach (IDrawObject drawingObject2 in closedShapeInnerObject.CloseShapeParam.DrawingObjects)
                {
                    BevelShapeHelper.EnableSideCutting(drawingObject2, bool_1: false);
                }
            }
        }

        private static List<CAMShapeTool> smethod_76(List<CAMShapeTool> list_0)
        {
            if (list_0 != null && list_0.Count >= 2)
            {
                List<int> list = new();
                foreach (CAMShapeTool camshapeTool_0 in list_0.ToList())
                {
                    if (camshapeTool_0.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId || list.Exists((int int_0) => int_0 == camshapeTool_0.CommoncutGroupId))
                    {
                        continue;
                    }
                    List<CAMShapeTool> list2 = list_0.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId).ToList();
                    if (list2 == null || list2.Count == 0)
                    {
                        continue;
                    }
                    int num = list_0.IndexOf(list2.First());
                    if (num >= 0)
                    {
                        list2.ForEach((CAMShapeTool item) =>
                        {
                            list_0.Remove(item);
                        });
                        list_0.InsertRange(num, list2);
                        list.Add(camshapeTool_0.CommoncutGroupId);
                    }
                }
                return list_0;
            }
            return list_0;
        }

        private static List<LeadPoint> smethod_77(NewLeadPointInput newLeadPointInput_0, CAMShapeTool camshapeTool_0)
        {
            if (newLeadPointInput_0 != null && camshapeTool_0 != null)
            {
                List<LeadPoint> list_ = new();
                List<Class1335> list_2 = Class1329.smethod_0(camshapeTool_0.CAMShapeParam.MarkingShapes.ToList());
                smethod_26(bool_2: true, newLeadPointInput_0, list_2, smethod_27, ref list_);
                return list_;
            }
            return null;
        }

        private static List<LeadPoint> smethod_78(NewLeadPointInput newLeadPointInput_0, CAMShapeTool camshapeTool_0)
        {
            if (newLeadPointInput_0 != null && camshapeTool_0 != null)
            {
                List<LeadPoint> list_ = new();
                newLeadPointInput_0.TargetCamShape = camshapeTool_0;
                LeadPoint leadPoint = smethod_27(newLeadPointInput_0, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                if (leadPoint != null)
                {
                    list_.Add(leadPoint);
                }
                List<CloseShapeTool> list = new();
                list.AddRange(camshapeTool_0.CAMShapeParam.MarkingShapes.ToList());
                List<Class1335> list_2 = Class1329.smethod_0(list);
                smethod_26(bool_2: true, newLeadPointInput_0, list_2, smethod_27, ref list_);
                return list_;
            }
            return null;
        }

        private static List<LeadPoint> smethod_79(NewLeadPointInput newLeadPointInput_0, CAMShapeTool camshapeTool_0)
        {
            if (newLeadPointInput_0 != null && camshapeTool_0 != null)
            {
                List<LeadPoint> list_ = new();
                List<Class1335> list_2 = Class1329.smethod_0(camshapeTool_0.CAMShapeParam.OpenShapes.ToList());
                smethod_26(bool_2: true, newLeadPointInput_0, list_2, smethod_28, ref list_);
                return list_;
            }
            return null;
        }

        private static List<LeadPoint> smethod_80(NewLeadPointInput newLeadPointInput_0, List<CloseShapeTool> list_0)
        {
            if (newLeadPointInput_0 != null && !list_0.IsNullOrEmpty())
            {
                List<LeadPoint> list_1 = new();
                List<Class1335> list_2 = Class1329.smethod_0(list_0.ToList());
                smethod_26(bool_2: true, newLeadPointInput_0, list_2, smethod_28, ref list_1);
                return list_1;
            }
            return null;
        }

        private static List<LeadPoint> smethod_81(NewLeadPointInput newLeadPointInput_0, CAMShapeTool camshapeTool_0, CamCanvas wpfcamCanvas_1, List<CAMShapeTool> list_0)
        {
            List<CloseShapeTool> list = CuttingOrderHelper.smethod_4(newLeadPointInput_0.Configuration.InnerCuttingStrategy, newLeadPointInput_0.Configuration.InnerXAxisDirection, newLeadPointInput_0.Configuration.InnerYAxisDirection, camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ToList());
            if (list != null && list.Count != 0)
            {
                List<LeadPoint> list2 = new();
                for (int i = 0; i < list.Count; i++)
                {
                    CloseShapeTool closeShapeTool = list[i];
                    if (closeShapeTool == null)
                    {
                        continue;
                    }
                    if (closeShapeTool.Children.Count > 0)
                    {
                        List<LeadPoint> list3 = smethod_73(wpfcamCanvas_1, closeShapeTool.Children, list_0);
                        if (list3 != null && list3.Count > 0)
                        {
                            list2.AddRange(list3);
                        }
                    }
                    List<LeadPoint> list4 = smethod_82(newLeadPointInput_0, closeShapeTool, newLeadPointInput_0.Configuration.BevelSetting.BevelCuttingSequence);
                    if (list4 != null && list4.Count > 0)
                    {
                        list2.AddRange(list4);
                    }
                }
                return list2;
            }
            return null;
        }

        private static List<LeadPoint> smethod_82(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, List<BevelCuttingType> list_0)
        {
            List<LeadPoint> list = new();
            list_0 = CloseShapeCuttingSequence.GetBevelCuttingSequence(closeShapeTool_0.CloseShapeCuttingSequence);
            bool flag = false;
            bool flag2 = false;
            if (smethod_43(closeShapeTool_0) && BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0))
            {
                flag = LeadPoint.smethod_3(closeShapeTool_0);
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
                LeadPoint leadPoint = null;
                switch (item)
                {
                    case BevelCuttingType.Side:
                        if (!smethod_43(closeShapeTool_0))
                        {
                            continue;
                        }
                        leadPoint = smethod_29(newLeadPointInput_0, closeShapeTool_0);
                        break;
                    case BevelCuttingType.Top:
                        if (!flag2)
                        {
                            leadPoint = smethod_37(newLeadPointInput_0, closeShapeTool_0);
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if (!flag2)
                        {
                            leadPoint = smethod_38(newLeadPointInput_0, closeShapeTool_0);
                        }
                        break;
                }
                if (leadPoint != null)
                {
                    list.Add(leadPoint);
                }
            }
            return list;
        }

        private static List<LeadPoint> smethod_83(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, List<BevelCuttingType> list_0)
        {
            List<LeadPoint> list = new();
            LeadPoint leadPoint = null;
            bool flag = false;
            bool flag2 = false;
            bool flag3;
            if ((flag3 = smethod_43(closeShapeTool_0)) && BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_0))
            {
                flag = LeadPoint.smethod_3(closeShapeTool_0);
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
            list_0 = CloseShapeCuttingSequence.GetBevelCuttingSequence(closeShapeTool_0.CloseShapeCuttingSequence);
            foreach (BevelCuttingType item in list_0)
            {
                switch (item)
                {
                    case BevelCuttingType.Side:
                        if (!flag3)
                        {
                            continue;
                        }
                        if (CutEdgeNotCutEdgeHelper.smethod_2(closeShapeTool_0) && !CutEdgeNotCutEdgeHelper.smethod_1(closeShapeTool_0))
                        {
                            leadPoint = GetCutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput_0, closeShapeTool_0);
                        }
                        else
                        {
                            leadPoint = (!HasMicroJoint(closeShapeTool_0)) ? smethod_36(newLeadPointInput_0, closeShapeTool_0) : smethod_30(newLeadPointInput_0, closeShapeTool_0);
                        }
                        break;
                    case BevelCuttingType.Top:
                        if (!flag2)
                        {
                            leadPoint = smethod_37(newLeadPointInput_0, closeShapeTool_0);
                        }
                        break;
                    case BevelCuttingType.Bottom:
                        if (!flag2)
                        {
                            leadPoint = smethod_38(newLeadPointInput_0, closeShapeTool_0);
                        }
                        break;
                }
                if (leadPoint != null)
                {
                    if (!smethod_1(leadPoint))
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

        internal static bool smethod_84(LeadPoint leadPoint_0, LeadPoint leadPoint_1)
        {
            if (leadPoint_0.Type != leadPoint_1.Type)
            {
                return false;
            }
            IDrawObject drawObject = leadPoint_0.DrawObjects.FirstOrDefault();
            if (drawObject == null)
            {
                return false;
            }
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.LastOrDefault();
            if (drawObject2 == null)
            {
                return false;
            }
            IDrawObject drawObject3 = leadPoint_1.DrawObjects.FirstOrDefault();
            if (drawObject3 == null)
            {
                return false;
            }
            IDrawObject drawObject4 = leadPoint_1.DrawObjects.LastOrDefault();
            if (drawObject4 == null)
            {
                return false;
            }
            bool flag = drawObject.FamilyId == drawObject3.FamilyId;
            bool flag2 = drawObject2.FamilyId == drawObject4.FamilyId;
            if (flag && flag2)
            {
                return true;
            }
            return false;
        }

        internal static bool smethod_85(LeadPoint leadPoint_0, LeadPoint leadPoint_1, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1)
        {
            CAMShapeTool camShape = leadPoint_0.CamShape;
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
                }
            }
            UnitPoint unitPoint_5 = smethod_124(camShape, leadPoint_1.CamShape, centerOfGravityPoint, unitPoint_0, unitPoint_1, unitPoint_2, unitPoint_3, unitPoint_4, num);
            if (unitPoint_5.IsNullOrEmpty())
            {
                return false;
            }
            SelectedLeadPoint leadPoint = LeadSelectionHelper.GetLeadPoint(wpfcamCanvas_1, unitPoint_5);
            if (leadPoint == null)
            {
                return false;
            }
            if (!smethod_88(leadPoint.OriginalLeadPoint))
            {
                return false;
            }
            if (leadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint && leadPoint.IsLeadOutSelected && ShapeHelper.smethod_86(leadPoint.OriginalChildLeadPoint.LeadOutObject).EqualsInPrecision4(0.0))
            {
                return false;
            }
            return smethod_87(leadPoint, leadPoint_1);
        }

        internal static bool smethod_86(LeadPoint leadPoint_1, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1)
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
                SelectedLeadPoint leadPoint = LeadSelectionHelper.GetLeadPoint(wpfcamCanvas_1, unitPoint_1);
                if (leadPoint == null)
                {
                    return false;
                }
                if (!smethod_88(leadPoint.OriginalLeadPoint))
                {
                    return false;
                }
                if (leadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint && leadPoint.IsLeadOutSelected && ShapeHelper.smethod_86(leadPoint.OriginalChildLeadPoint.LeadOutObject).EqualsInPrecision4(0.0))
                {
                    return false;
                }
                return smethod_87(leadPoint, leadPoint_1);
            }
            return false;
        }

        private static bool smethod_87(SelectedLeadPoint selectedLeadPoint_0, LeadPoint leadPoint_0)
        {
            return selectedLeadPoint_0.OriginalChildLeadPoint.LeadInPoint.EqualsInPrecision4(leadPoint_0.LeadInPoint);
        }

        private static bool smethod_88(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 is MarkingShapeLeadPoint && !(leadPoint_0 is OpenShapeLeadPoint))
            {
                return false;
            }
            if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint && CommonCutHelper.HasCommonCut(leadPoint_0.OriginalDrawObject as CloseShapeTool))
            {
                return false;
            }
            return true;
        }

        internal static CommonEnums.LeadPointType smethod_89(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 is OriginLeadPoint)
            {
                return CommonEnums.LeadPointType.OriginLeadPoint;
            }
            if (leadPoint_0 is OuterCloseShapeLeadPoint)
            {
                return CommonEnums.LeadPointType.OuterCloseShapeLeadPoint;
            }
            if (leadPoint_0 is InnerCloseShapeLeadPoint)
            {
                return CommonEnums.LeadPointType.InnerCloseShapeLeadPoint;
            }
            if (leadPoint_0 is MarkingShapeLeadPoint)
            {
                return CommonEnums.LeadPointType.MarkingShapeLeadPoint;
            }
            if (leadPoint_0 is OpenShapeLeadPoint)
            {
                return CommonEnums.LeadPointType.OpenShapeLeadPoint;
            }
            if (leadPoint_0 is MicroJointCloseShapeLeadPoint)
            {
                return CommonEnums.LeadPointType.MicroJointCloseShapeLeadPoint;
            }
            if (leadPoint_0 is MicroJointLeadPoint)
            {
                return CommonEnums.LeadPointType.MicroJointLeadPoint;
            }
            if (leadPoint_0 is AutoCommonCutLeadPoint)
            {
                return CommonEnums.LeadPointType.AutoCommonCutLeadPoint;
            }
            if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                return CommonEnums.LeadPointType.AutoOrderedCommonCutCloseShapeLeadPoint;
            }
            if (leadPoint_0 is AutoOrderedCommonCutLeadPoint)
            {
                return CommonEnums.LeadPointType.AutoOrderedCommonCutLeadPoint;
            }
            if (leadPoint_0 is CommonCutLeadPoint)
            {
                return CommonEnums.LeadPointType.CommonCutLeadPoint;
            }
            if (leadPoint_0 is GroupedCommonCutLeadPoint)
            {
                return CommonEnums.LeadPointType.GroupedCommonCutLeadPoint;
            }
            if (leadPoint_0 is ManualCommonCutLeadPoint)
            {
                return CommonEnums.LeadPointType.ManualCommonCutLeadPoint;
            }
            if (leadPoint_0 is BevelCloseShapeLeadPoint)
            {
                return CommonEnums.LeadPointType.BevelCloseShapeLeadPoint;
            }
            if (leadPoint_0 is BevelLeadPoint)
            {
                return CommonEnums.LeadPointType.BevelLeadPoint;
            }
            if (leadPoint_0 is LastCutCloseShapeLeadPoint)
            {
                return CommonEnums.LeadPointType.LastCutCloseShapeLeadPoint;
            }
            if (leadPoint_0 is LastCutEdgeLeadPoint)
            {
                return CommonEnums.LeadPointType.LastCutEdgeLeadPoint;
            }
            if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                return CommonEnums.LeadPointType.CutEdgeNotCutEdgeCloseShapeLeadPoint;
            }
            if (leadPoint_0 is CutEdgeNotCutEdgeLeadPoint)
            {
                return CommonEnums.LeadPointType.CutEdgeNotCutEdgeLeadPoint;
            }
            if (leadPoint_0 is RemnantLeadPoint)
            {
                return CommonEnums.LeadPointType.RemnantLeadPoint;
            }
            return CommonEnums.LeadPointType.OriginLeadPoint;
        }

        internal static void smethod_90(CamCanvas wpfcamCanvas_1, ToolPath toolPath_0, SelectedLeadPoint selectedLeadPoint_0)
        {
            smethod_91(wpfcamCanvas_1, toolPath_0, selectedLeadPoint_0.OriginalLeadPoint, selectedLeadPoint_0.LeadPoint, selectedLeadPoint_0.LeadPointIndex);
        }

        internal static void smethod_91(CamCanvas wpfcamCanvas_1, ToolPath toolPath_0, LeadPoint leadPoint_0, LeadPoint leadPoint_1, int int_0)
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

        internal static void smethod_92(CamCanvas wpfcamCanvas_1, ToolPath toolPath_0, Dictionary<int, LeadPoint> dictionary_0, bool bool_2)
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

        internal static CloseShapeTool smethod_93(LeadPoint leadPoint_0, BevelCuttingType bevelCuttingType_0)
        {
            if (leadPoint_0 == null)
            {
                return null;
            }
            List<IDrawObject> list;
            if (leadPoint_0 is BevelCloseShapeLeadPoint)
            {
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_ = leadPoint_0 as BevelCloseShapeLeadPoint;
                list = BevelShapeHelper.smethod_7(bevelCloseShapeLeadPoint_);
            }
            else if (leadPoint_0 is LastCutCloseShapeLeadPoint)
            {
                LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_ = leadPoint_0 as LastCutCloseShapeLeadPoint;
                list = LastCutEdgeHelper.smethod_1(lastCutCloseShapeLeadPoint_, bevelCuttingType_0);
            }
            else if (leadPoint_0 is MicroJointCloseShapeLeadPoint)
            {
                MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_ = leadPoint_0 as MicroJointCloseShapeLeadPoint;
                list = MicroJointHelper.smethod_6(microJointCloseShapeLeadPoint_);
            }
            else if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_ = leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint;
                list = ShapeHelper.smethod_62(autoOrderedCommonCutCloseShapeLeadPoint_);
            }
            else if (leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint_0 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                list = cutEdgeNotCutEdgeCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
            }
            else
            {
                list = leadPoint_0.DrawObjects;
            }
            if (list != null && list.Count != 0)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(leadPoint_0.OriginalDrawObject as CloseShapeTool);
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

        internal static LeadPoint smethod_94(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return null;
            }
            return leadPoint_0.Clone() as LeadPoint;
        }

        public static bool MirrorLeadPoint(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1, bool bool_2, ref bool bool_3, ToolPath toolPath_0 = null)
        {
            LeadPointValidityInput leadPointValidityInput = new(bool_3);
            bool result = smethod_95(idrawObject_0, camshapeTool_0, unitPoint_0, wpfcamCanvas_1, bool_2, leadPointValidityInput, toolPath_0);
            bool_3 = leadPointValidityInput.IsCheckIntersectionWithOtherShapes;
            return result;
        }

        private static bool smethod_95(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1, bool bool_2, LeadPointValidityInput leadPointValidityInput_0, ToolPath toolPath_0 = null)
        {
            Configuration configurationSettings = wpfcamCanvas_1.ConfigurationSettings;
            ToolPath toolPath = (toolPath_0 == null) ? wpfcamCanvas_1.ToolPath : toolPath_0;
            double num = wpfcamCanvas_1.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            int num2 = -1;
            LeadPoint leadPoint = toolPath.FindLeadPoint(idrawObject_0);
            if (leadPoint == null && idrawObject_0 is CloseShapeTool)
            {
                CloseShapeTool closeShapeTool = idrawObject_0 as CloseShapeTool;
                bool isOuterShape = closeShapeTool.IsOuterShape;
                int num3 = toolPath.FindIndex((LeadPoint leadPoint_0) => leadPoint_0.CamShape == camshapeTool_0 && leadPoint_0 is AutoCommonCutLeadPoint);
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
            List<CAMShapeTool> list = (from cAMShapeTool in wpfcamCanvas_1.GetCurrentCamShapes()
                                       where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                       select cAMShapeTool).ToList();
            if (num2 < 0)
            {
                LeadPoint leadPoint2 = smethod_10(idrawObject_0, camshapeTool_0, unitPoint_0, toolPath, out int int_, num, bool_2, list, configurationSettings, leadPointValidityInput_0);
                if (leadPoint2 != null)
                {
                    if (!smethod_1(leadPoint2))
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
                    bool result = smethod_8(wpfcamCanvas_1, leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, list, leadPointValidityInput_0);
                    AutoOrderedCommonCutCloseShapeLeadPoint.CurrentCanvas = null;
                    return result;
                }
                if (leadPoint is LastCutCloseShapeLeadPoint)
                {
                    LeadPoint leadPoint3 = null;
                    LeadPoint leadPoint4 = null;
                    LeadPoint leadPoint5 = null;
                    List<LeadPoint> list2 = new();
                    NewLeadPointInput newLeadPointInput_ = new(null, camshapeTool_0, list, leadPointValidityInput_0, WarnLeadIntersectsWithNestedShapes, configurationSettings);
                    List<BevelCuttingType> bevelCuttingSequence = configurationSettings.BevelSetting.BevelCuttingSequence;
                    foreach (BevelCuttingType item in bevelCuttingSequence)
                    {
                        switch (item)
                        {
                            case BevelCuttingType.Side:
                                if (smethod_43((leadPoint as LastCutCloseShapeLeadPoint).OriginalSideCloseShape))
                                {
                                    leadPoint4 = smethod_6(leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, bool_2, list, leadPointValidityInput_0);
                                    if (!smethod_1(leadPoint4))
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
                                leadPoint3 = smethod_37(newLeadPointInput_, leadPoint.OriginalDrawObject as CloseShapeTool);
                                if (leadPoint3 != null)
                                {
                                    if (!smethod_1(leadPoint3))
                                    {
                                        return false;
                                    }
                                    list2.Add(leadPoint3);
                                }
                                break;
                            case BevelCuttingType.Bottom:
                                leadPoint5 = smethod_38(newLeadPointInput_, leadPoint.OriginalDrawObject as CloseShapeTool);
                                if (leadPoint5 != null)
                                {
                                    if (!smethod_1(leadPoint5))
                                    {
                                        return false;
                                    }
                                    list2.Add(leadPoint5);
                                }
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
                LeadPoint leadPoint6 = smethod_6(leadPoint, camshapeTool_0, unitPoint_0, toolPath, num, bool_2, list, leadPointValidityInput_0);
                if (leadPoint6 != null)
                {
                    if (!smethod_1(leadPoint6))
                    {
                        return false;
                    }
                    toolPath[num2] = leadPoint6;
                    if (camshapeTool_0.CAMShapeParam.CommonCutObjects.Count > 0 && wpfcamCanvas_1.CurrentCommand is RepeatLeadOnIdenticalPartsCommand)
                    {
                        toolPath = Class1542.smethod_15(camshapeTool_0, wpfcamCanvas_1, idrawObject_0 as CloseShapeTool, unitPoint_0, toolPath);
                    }
                    return true;
                }
                NewLeadPointInput newLeadPointInput_2 = new(idrawObject_0, camshapeTool_0, list, leadPointValidityInput_0, null, configurationSettings);
                CommonEnums.LeadPointType leadPointType_ = smethod_89(leadPoint);
                LeadPoint leadPoint7 = smethod_96(newLeadPointInput_2, leadPointType_);
                if (leadPoint7 != null)
                {
                    toolPath[num2] = leadPoint7;
                    return true;
                }
            }
            return false;
        }

        private static LeadPoint smethod_96(NewLeadPointInput newLeadPointInput_0, CommonEnums.LeadPointType leadPointType_0)
        {
            LeadPoint result = null;
            switch (leadPointType_0)
            {
                case CommonEnums.LeadPointType.OuterCloseShapeLeadPoint:
                    result = smethod_11<OuterCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.InnerCloseShapeLeadPoint:
                    result = smethod_11<InnerCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.MarkingShapeLeadPoint:
                    result = smethod_11<MarkingShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.OpenShapeLeadPoint:
                    result = smethod_11<OpenShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.MicroJointCloseShapeLeadPoint:
                    result = smethod_11<MicroJointCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.MicroJointLeadPoint:
                    result = smethod_11<MicroJointLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.AutoCommonCutLeadPoint:
                    result = smethod_11<AutoCommonCutLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.AutoOrderedCommonCutCloseShapeLeadPoint:
                    result = smethod_11<AutoOrderedCommonCutCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.AutoOrderedCommonCutLeadPoint:
                    result = smethod_11<AutoOrderedCommonCutLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.CommonCutLeadPoint:
                    result = smethod_11<CommonCutLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.GroupedCommonCutLeadPoint:
                    result = smethod_11<GroupedCommonCutLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.ManualCommonCutLeadPoint:
                    result = smethod_11<ManualCommonCutLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.BevelCloseShapeLeadPoint:
                    result = smethod_11<BevelCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.BevelLeadPoint:
                    result = smethod_11<BevelLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.LastCutCloseShapeLeadPoint:
                    result = smethod_11<LastCutCloseShapeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.LastCutEdgeLeadPoint:
                    result = smethod_11<LastCutEdgeLeadPoint>(newLeadPointInput_0);
                    break;
                case CommonEnums.LeadPointType.RemnantLeadPoint:
                    result = smethod_11<RemnantLeadPoint>(newLeadPointInput_0);
                    break;
            }
            return result;
        }

        internal static IDrawObject smethod_97(LeadPoint leadPoint_0, bool bool_2)
        {
            IDrawObject result = null;
            if (leadPoint_0.DrawObjects == null)
            {
                return result;
            }
            CommonEnums.eRotationDirection manualCuttingDirection = leadPoint_0.LeadCuttingDirection.ManualCuttingDirection;
            if (bool_2)
            {
                UnitPoint unitPoint = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape;
                if (leadPoint_0.CuttingDirection == CommonEnums.eRotationDirection.CW)
                {
                    if (leadPoint_0.IsLeadInAsArcSelected)
                    {
                        double r = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, unitPoint);
                        ArcParameter shapeParam = new(leadPoint_0.LeadInArcCenterPoint, r, leadPoint_0.LeadInPoint, unitPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                        return ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam);
                    }
                    LineParameter shapeParam2 = new(leadPoint_0.LeadInPoint, unitPoint);
                    return ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam2);
                }
                if (leadPoint_0.IsLeadInAsArcSelected)
                {
                    double r2 = PointHelper.Distance(leadPoint_0.LeadInArcCenterPoint, unitPoint);
                    ArcParameter shapeParam3 = new(leadPoint_0.LeadInArcCenterPoint, r2, leadPoint_0.LeadInPoint, unitPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    return ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam3);
                }
                LineParameter shapeParam4 = new(leadPoint_0.LeadInPoint, unitPoint);
                return ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam4);
            }
            UnitPoint unitPoint2 = leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape;
            if (leadPoint_0.CuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                if (leadPoint_0.IsLeadOutAsArcSelected)
                {
                    double r3 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, unitPoint2);
                    ArcParameter shapeParam5 = new(leadPoint_0.LeadOutArcCenterPoint, r3, unitPoint2, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                    return ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam5);
                }
                LineParameter shapeParam6 = new(unitPoint2, leadPoint_0.LeadOutPoint);
                return ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam6);
            }
            if (leadPoint_0.IsLeadOutAsArcSelected)
            {
                double r4 = PointHelper.Distance(leadPoint_0.LeadOutArcCenterPoint, unitPoint2);
                ArcParameter shapeParam7 = new(leadPoint_0.LeadOutArcCenterPoint, r4, unitPoint2, leadPoint_0.LeadOutPoint, (manualCuttingDirection == CommonEnums.eRotationDirection.CW) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW);
                return ShapeFactory.CreateShape(CommonEnums.eShape.Arc, shapeParam7);
            }
            LineParameter shapeParam8 = new(unitPoint2, leadPoint_0.LeadOutPoint);
            return ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam8);
        }

        public static bool HasMicroJoint(CloseShapeTool closeShapeTool_0)
        {
            return smethod_101(closeShapeTool_0);
        }

        public static bool HasMicroJoint(IDrawObject idrawObject_0)
        {
            return smethod_100(idrawObject_0);
        }

        public static bool IsBevelMicroJoint(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint)
            {
                return idrawObject_0.ShapeParam.Bevel != null;
            }
            return false;
        }

        internal static void smethod_98(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0, CloseShapeTool closeShapeTool_0, CommonEnums.eOperationMode eOperationMode_0)
        {
            if (!BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint_0.OriginalSideCloseShape) && !BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint_0.OriginalSideCloseShape, bevelCloseShapeLeadPoint_0.Type))
            {
                return;
            }
            foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint_0.BevelLeadPoints)
            {
                using List<IDrawObject>.Enumerator enumerator2 = bevelLeadPoint.DrawObjects.GetEnumerator();
                while (enumerator2.MoveNext())
                {
                    Func<IDrawObject, bool> func = null;
                    IDrawObject idrawObject_0 = enumerator2.Current;
                    List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                    func = (IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId && drawObject.OperationMode.Mode != eOperationMode_0;
                    List<IDrawObject> list = drawingObjects.Where(func).ToList();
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

        internal static void smethod_99(OuterCloseShapeLeadPoint outerCloseShapeLeadPoint_0, CloseShapeTool closeShapeTool_0, CommonEnums.eOperationMode eOperationMode_0)
        {
            if (!LeadPoint.smethod_4(outerCloseShapeLeadPoint_0) || (!BevelShapeHelper.IsBevelAppliedOnEdges(outerCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool) && !BevelShapeHelper.IsBevelExistOnEdgesOnly(outerCloseShapeLeadPoint_0.OriginalDrawObject as CloseShapeTool, outerCloseShapeLeadPoint_0.Type)))
            {
                return;
            }
            using List<IDrawObject>.Enumerator enumerator = outerCloseShapeLeadPoint_0.DrawObjects.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<IDrawObject, bool> func = null;
                IDrawObject idrawObject_0 = enumerator.Current;
                List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                func = (IDrawObject drawObject) => drawObject.FamilyId == idrawObject_0.FamilyId && drawObject.OperationMode.Mode != eOperationMode_0;
                List<IDrawObject> list = drawingObjects.Where(func).ToList();
                bool flag = outerCloseShapeLeadPoint_0.DrawObjects.Any((IDrawObject drawObject) => drawObject.ShapeParam.Bevel != null && LeadPoint.GetTransitType(drawObject) == BevelCuttingType.Top);
                bool flag2 = outerCloseShapeLeadPoint_0.DrawObjects.Any((IDrawObject drawObject) => drawObject.ShapeParam.Bevel != null && LeadPoint.GetTransitType(drawObject) == BevelCuttingType.Bottom);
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

        private static bool smethod_100(IDrawObject idrawObject_0)
        {
            return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint;
        }

        private static bool smethod_101(CloseShapeTool closeShapeTool_0)
        {
            return closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => smethod_100(idrawObject_0));
        }

        internal static LeadPoint smethod_102(IDrawObject idrawObject_0, List<LeadPoint> list_0)
        {
            if (idrawObject_0 == null)
            {
                return null;
            }
            foreach (LeadPoint item in list_0)
            {
                if (item.DrawObjects.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id || drawObject.FamilyId == idrawObject_0.FamilyId))
                {
                    return item;
                }
            }
            return null;
        }

        internal static List<List<IDrawObject>> smethod_103(List<List<IDrawObject>> list_0, List<List<IDrawObject>> list_1)
        {
            if (list_0 != null && list_0.Count != 0 && list_1 != null && list_1.Count != 0)
            {
                list_0 = smethod_107(list_0);
                if (list_0 != null && list_0.Count != 0)
                {
                    if (list_0.Count != list_1.Count)
                    {
                        return list_1;
                    }
                    return list_0;
                }
                return list_1;
            }
            return list_1;
        }

        internal static void smethod_104(ref LeadPoint leadPoint_0, LeadSettings leadSettings_0)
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

        internal static void smethod_105(ref LeadPoint leadPoint_0, LeadPoint leadPoint_1)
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

        internal static void smethod_106(ref LeadPoint leadPoint_0, LeadPoint leadPoint_1, List<IDrawObject> list_0, double double_1)
        {
            if (leadPoint_0 == null || leadPoint_1 == null || !leadPoint_1.IsModified)
            {
                return;
            }
            leadPoint_0.IsLeadInAsArcSelected = leadPoint_1.IsLeadInAsArcSelected;
            leadPoint_0.IsLeadOutAsArcSelected = leadPoint_1.IsLeadOutAsArcSelected;
            if (leadPoint_1.LeadInObject != null)
            {
                switch (leadPoint_1.LeadInObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter = leadPoint_1.LeadInObject.ShapeParam as LineParameter;
                            leadPoint_0.LeadInLength = lineParameter.Length;
                            IDrawObject drawObject = null;
                            for (int i = 0; i < list_0.Count; i++)
                            {
                                bool flag = false;
                                IDrawObject drawObject2 = list_0[i];
                                UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                                for (int j = 0; j < polylinePoints.Length - 1; j++)
                                {
                                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], leadPoint_1.LiloPointOnShape, double_1))
                                    {
                                        drawObject = drawObject2;
                                        flag = true;
                                        break;
                                    }
                                }
                                if (flag)
                                {
                                    break;
                                }
                            }
                            if (drawObject != null && drawObject.ObjectType == CommonEnums.eShape.Line)
                            {
                                double angle = (drawObject.ShapeParam as LineParameter).Angle;
                                double leadInAngle = angle - lineParameter.Angle;
                                leadPoint_0.LeadInAngle = leadInAngle;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter arcParameter = leadPoint_1.LeadInObject.ShapeParam as ArcParameter;
                            double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                            leadPoint_0.LeadInRadius = arcParameter.Radius;
                            leadPoint_0.LeadInLength = arcLenght;
                            break;
                        }
                }
            }
            if (leadPoint_1.LeadOutObject == null)
            {
                return;
            }
            switch (leadPoint_1.LeadOutObject.ObjectType)
            {
                case CommonEnums.eShape.Line:
                    {
                        LineParameter lineParameter2 = leadPoint_1.LeadOutObject.ShapeParam as LineParameter;
                        leadPoint_0.LeadOutLength = lineParameter2.Length;
                        IDrawObject drawObject3 = null;
                        for (int k = 0; k < list_0.Count; k++)
                        {
                            bool flag2 = false;
                            IDrawObject drawObject4 = list_0[k];
                            UnitPoint[] polylinePoints2 = drawObject4.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < polylinePoints2.Length - 1; l++)
                            {
                                if (LineHelper.IsFloatingPointInLine(polylinePoints2[l], polylinePoints2[l + 1], leadPoint_1.LiloPointOnShape, double_1))
                                {
                                    drawObject3 = drawObject4;
                                    flag2 = true;
                                    break;
                                }
                            }
                            if (flag2)
                            {
                                break;
                            }
                        }
                        if (drawObject3 != null && drawObject3.ObjectType == CommonEnums.eShape.Line)
                        {
                            double angle2 = (drawObject3.ShapeParam as LineParameter).Angle;
                            double leadOutAngle = 0.0 - angle2 + lineParameter2.Angle;
                            leadPoint_0.LeadOutAngle = leadOutAngle;
                        }
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    {
                        ArcParameter arcParameter2 = leadPoint_1.LeadOutObject.ShapeParam as ArcParameter;
                        double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                        leadPoint_0.LeadOutRadius = arcParameter2.Radius;
                        leadPoint_0.LeadOutLength = arcLenght2;
                        break;
                    }
                case CommonEnums.eShape.Circle:
                    break;
            }
        }

        internal static List<List<IDrawObject>> smethod_107(List<List<IDrawObject>> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                List<List<IDrawObject>> list_1 = new();
                List<List<IDrawObject>> list_2 = new();
                list_0.ForEach((List<IDrawObject> list_3) =>
                {
                    list_2.Add(list_3.CloneWithSameId());
                });
                list_1 = ShapeHelper.smethod_55(list_0, list_1, bool_0: false, bool_1: true, CommonConstants.MeetTolerance);
                if (list_1 != null && list_1.Count != 0)
                {
                    if (list_1.Count == list_2.Count)
                    {
                        list_0 = list_1;
                        return list_0;
                    }
                    if (list_1.Count < list_2.Count && list_0 != null && list_0.Count > 0)
                    {
                        list_0.ForEach((List<IDrawObject> item) =>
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

        internal static bool smethod_108(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 != null && !leadPoint_0.LeadInPoint.IsEmpty && !(leadPoint_0.LeadInPoint == UnitPoint.Empty))
            {
                return true;
            }
            return false;
        }

        internal static void smethod_109(LeadPoint leadPoint_0, double double_1)
        {
            if (leadPoint_0 != null)
            {
                leadPoint_0.PiercingHoleCenterPoint = leadPoint_0.LeadInPoint;
                leadPoint_0.PiercingHoleRadius = GetPiercingHoleRadius(double_1);
            }
        }

        internal static void smethod_110(LeadPoint leadPoint_0, double double_1, bool bool_2)
        {
            if (leadPoint_0 != null)
            {
                smethod_109(leadPoint_0, double_1);
                if (!leadPoint_0.IsOuterLead && bool_2)
                {
                    leadPoint_0.PiercingHoleRadius = double_1 / 2.0;
                }
            }
        }

        public static double GetPiercingHoleRadius(double double_1)
        {
            return 1.5 * double_1 / 2.0;
        }

        internal static bool smethod_111(LeadPoint leadPoint_0)
        {
            if (!(leadPoint_0 is BevelCloseShapeLeadPoint) && !(leadPoint_0 is LastCutCloseShapeLeadPoint) && !(leadPoint_0 is MicroJointCloseShapeLeadPoint) && !(leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint) && !(leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint))
            {
                return false;
            }
            return true;
        }

        internal static void smethod_112(bool bool_2)
        {
            bool_0 = bool_2;
        }

        internal static Tuple<bool, bool> smethod_118(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0, List<CAMShapeTool> list_0, ref bool bool_2)
        {
            Tuple<bool, bool> result = Tuple.Create(item1: false, item2: true);
            if (autoOrderedCommonCutCloseShapeLeadPoint_0 != null && autoOrderedCommonCutLeadPoint_0 != null)
            {
                list_0 = list_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CommoncutGroupId != autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId).ToList();
                if (autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut)
                {
                    if (autoOrderedCommonCutLeadPoint_0.IsOuterLead)
                    {
                        CloseShapeTool originalSideCloseShape = autoOrderedCommonCutLeadPoint_0.OriginalSideCloseShape;
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        originalSideCloseShape = smethod_123(autoOrderedCommonCutLeadPoint_0, originalSideCloseShape);
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        List<AutoOrderedCommonCutLeadPoint> list_1 = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Where((AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint) => !autoOrderedCommonCutLeadPoint.IsOuterLead).ToList();
                        List<Tuple<LeadPoint, CloseShapeTool>> list_2 = smethod_122(list_1);
                        bool flag;
                        if (!(flag = smethod_120(originalSideCloseShape, autoOrderedCommonCutLeadPoint_0, bool_2: true, !originalSideCloseShape.IsOuterShape, bool_4: false)))
                        {
                            flag = smethod_121(list_2, autoOrderedCommonCutLeadPoint_0, bool_2: false, bool_3: false);
                        }
                        if (flag && !(flag = smethod_120(originalSideCloseShape, autoOrderedCommonCutLeadPoint_0, bool_2: true, !originalSideCloseShape.IsOuterShape, bool_4: true)))
                        {
                            flag = smethod_121(list_2, autoOrderedCommonCutLeadPoint_0, bool_2: false, bool_3: true);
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
                    CloseShapeTool originalSideCloseShape2 = autoOrderedCommonCutLeadPoint_0.OriginalSideCloseShape;
                    if (originalSideCloseShape2 == null)
                    {
                        return result;
                    }
                    bool flag2;
                    if (flag2 = smethod_120(originalSideCloseShape2, autoOrderedCommonCutLeadPoint_0, bool_2: false, !originalSideCloseShape2.IsOuterShape, bool_4: false))
                    {
                        flag2 = smethod_120(originalSideCloseShape2, autoOrderedCommonCutLeadPoint_0, bool_2: false, !originalSideCloseShape2.IsOuterShape, bool_4: true);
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

        internal static Tuple<bool, bool> smethod_119(bool bool_2, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0, List<CAMShapeTool> list_0, ref bool bool_3)
        {
            Tuple<bool, bool> result = Tuple.Create(item1: false, item2: true);
            if (autoOrderedCommonCutCloseShapeLeadPoint_0 != null && autoOrderedCommonCutLeadPoint_0 != null)
            {
                list_0 = list_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CommoncutGroupId != autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId).ToList();
                if (autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut)
                {
                    if (autoOrderedCommonCutLeadPoint_0.IsOuterLead)
                    {
                        CloseShapeTool originalSideCloseShape = autoOrderedCommonCutLeadPoint_0.OriginalSideCloseShape;
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        originalSideCloseShape = smethod_123(autoOrderedCommonCutLeadPoint_0, originalSideCloseShape);
                        if (originalSideCloseShape == null)
                        {
                            return result;
                        }
                        List<AutoOrderedCommonCutLeadPoint> list_1 = autoOrderedCommonCutCloseShapeLeadPoint_0.AutoOrderedCommonCutLeadPoints.Where((AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint) => !autoOrderedCommonCutLeadPoint.IsOuterLead).ToList();
                        List<Tuple<LeadPoint, CloseShapeTool>> list_2 = smethod_122(list_1);
                        bool flag;
                        if (!(flag = smethod_120(originalSideCloseShape, autoOrderedCommonCutLeadPoint_0, bool_2: true, bool_3: false, bool_2)))
                        {
                            flag = smethod_121(list_2, autoOrderedCommonCutLeadPoint_0, bool_2: false, bool_2);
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
                    CloseShapeTool originalSideCloseShape2 = autoOrderedCommonCutLeadPoint_0.OriginalSideCloseShape;
                    if (originalSideCloseShape2 == null)
                    {
                        return result;
                    }
                    bool flag2 = false;
                    bool item;
                    if (item = smethod_120(originalSideCloseShape2, autoOrderedCommonCutLeadPoint_0, bool_2: false, bool_3: true, bool_2))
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

        private static bool smethod_120(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_0, bool bool_2, bool bool_3, bool bool_4)
        {
            double double_ = ShapeHelper.smethod_86(leadPoint_0.LeadInObject);
            double double_2 = ShapeHelper.smethod_86(leadPoint_0.LeadOutObject);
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
                    if (!(flag3 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, bool_2, bool_1: true)))
                    {
                        return false;
                    }
                }
                else
                {
                    flag3 = true;
                }
                if (flag2 && bool_4 && !(flag3 = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, bool_2, bool_1: true)))
                {
                    return false;
                }
            }
            else
            {
                bool flag4 = !(leadPoint_0 is BevelCloseShapeLeadPoint) && !(leadPoint_0 is BevelLeadPoint) && leadPoint_0.DrawObjects.First().BevelOperationMode == CommonEnums.BevelOperationMode.Bevel;
                if (flag && !flag4 && !bool_4)
                {
                    if (!(_ = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, bool_2, bool_1: true)))
                    {
                        return false;
                    }
                }
                else
                {
                }
                if (flag2 && bool_4 && !(_ = closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, bool_2, bool_1: true)))
                {
                    return false;
                }
                flag3 = smethod_1(leadPoint_0, (!bool_4) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly);
            }
            if (!flag3)
            {
                return false;
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
            closeShapeTool.IsOuterShape = closeShapeTool_0.IsOuterShape;
            return !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint_0, closeShapeTool, !bool_4, bool_4);
        }

        private static bool smethod_121(List<Tuple<LeadPoint, CloseShapeTool>> list_0, LeadPoint leadPoint_0, bool bool_2, bool bool_3)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                bool result = false;
                for (int i = 0; i < list_0.Count; i++)
                {
                    CloseShapeTool item = list_0[i].Item2;
                    if (item != null && (result = smethod_120(item, leadPoint_0, bool_2, !item.IsOuterShape, bool_3)))
                    {
                        break;
                    }
                }
                return result;
            }
            return false;
        }

        private static List<Tuple<LeadPoint, CloseShapeTool>> smethod_122(List<AutoOrderedCommonCutLeadPoint> list_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                new List<CloseShapeTool>();
                List<Tuple<LeadPoint, CloseShapeTool>> list = new();
                for (int i = 0; i < list_0.Count; i++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = list_0[i];
                    if (autoOrderedCommonCutLeadPoint != null && !autoOrderedCommonCutLeadPoint.IsOuterLead)
                    {
                        CloseShapeTool closeShapeTool = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                        if (closeShapeTool == null)
                        {
                            closeShapeTool = autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool;
                        }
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

        private static CloseShapeTool smethod_123(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            if (leadPoint_0 != null && closeShapeTool_0 != null)
            {
                if (!LoopHelper.HasLoops(closeShapeTool_0))
                {
                    return closeShapeTool_0;
                }
                if (!(closeShapeTool_0.Clone() is CloseShapeTool closeShapeTool))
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
                            LoopHelper.DeleteLoopsManually(BevelCuttingType.Side, closeShapeTool, loopDetails2.Loop);
                        }
                    }
                    return closeShapeTool;
                }
                return closeShapeTool_0;
            }
            return closeShapeTool_0;
        }

        internal static UnitPoint smethod_124(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, double double_1)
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
                    }
                }
                return result;
            }
            return UnitPoint.Empty;
        }

        internal static UnitPoint smethod_125(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, double double_1, double double_2, int int_0)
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
                    }
                }
                return result;
            }
            return UnitPoint.Empty;
        }

        internal static void smethod_126(LeadPoint leadPoint_0, LeadPoint leadPoint_1)
        {
            if (!(leadPoint_0 is MicroJointCloseShapeLeadPoint) || !(leadPoint_1 is MicroJointCloseShapeLeadPoint))
            {
                return;
            }
            MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = leadPoint_0 as MicroJointCloseShapeLeadPoint;
            MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_0 = leadPoint_1 as MicroJointCloseShapeLeadPoint;
            List<MicroJointLeadPoint> list = new();
            using (List<MicroJointLeadPoint>.Enumerator enumerator = microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Predicate<MicroJointLeadPoint> predicate = null;
                    MicroJointLeadPoint microJointLeadPoint_0 = enumerator.Current;
                    List<MicroJointLeadPoint> microJointLeadPoints = microJointCloseShapeLeadPoint.MicroJointLeadPoints;
                    predicate = (MicroJointLeadPoint microJointLeadPoint) => microJointLeadPoint.DrawObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.FamilyId == microJointLeadPoint_0.DrawObjects[0].FamilyId);
                    int num = microJointLeadPoints.FindIndex(predicate);
                    if (num == -1)
                    {
                        list.Add(microJointLeadPoint_0);
                    }
                }
            }
            list.ForEach((MicroJointLeadPoint item) =>
            {
                microJointCloseShapeLeadPoint_0.MicroJointLeadPoints.Remove(item);
            });
        }

        private static List<LeadPoint> smethod_127(List<LeadPoint> list_0)
        {
            if (!ApplicationInfo.IsPipeCAM())
            {
                return list_0;
            }
            if (list_0.IsNullOrEmpty())
            {
                return list_0;
            }
            List<LeadPoint> list = new();
            try
            {
                List<LeadPoint> list2 = smethod_128(list_0);
                if (!list2.IsNullOrEmpty())
                {
                    LeadPoint obj = null;
                    LeadPoint leadPoint = null;
                    for (int i = 0; i < list2.Count; i++)
                    {
                        LeadPoint leadPoint2 = list2[i];
                        if (leadPoint2 is OriginLeadPoint)
                        {
                            continue;
                        }
                        if (leadPoint2 is CutEdgeNotCutEdgeLeadPoint)
                        {
                            LeadPoint leadPoint3 = smethod_129(list_0, leadPoint2);
                            if (leadPoint3 != null)
                            {
                                if (leadPoint3.Equals(obj))
                                {
                                    (leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint).CutEdgeNotCutEdgeLeadPoints.Add(leadPoint2.Clone() as CutEdgeNotCutEdgeLeadPoint);
                                    continue;
                                }
                                obj = leadPoint3;
                                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint3.Clone() as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Clear();
                                cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Add(leadPoint2.Clone() as CutEdgeNotCutEdgeLeadPoint);
                                list.Add(cutEdgeNotCutEdgeCloseShapeLeadPoint);
                                leadPoint = cutEdgeNotCutEdgeCloseShapeLeadPoint;
                            }
                        }
                        else if (leadPoint2 is BevelLeadPoint)
                        {
                            LeadPoint leadPoint4 = smethod_129(list_0, leadPoint2);
                            if (leadPoint4 != null)
                            {
                                if (leadPoint4.Equals(obj))
                                {
                                    (leadPoint as BevelCloseShapeLeadPoint).BevelLeadPoints.Add(leadPoint2.Clone() as BevelLeadPoint);
                                    continue;
                                }
                                obj = leadPoint4;
                                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint4.Clone() as BevelCloseShapeLeadPoint;
                                bevelCloseShapeLeadPoint.BevelLeadPoints.Clear();
                                bevelCloseShapeLeadPoint.BevelLeadPoints.Add(leadPoint2.Clone() as BevelLeadPoint);
                                list.Add(bevelCloseShapeLeadPoint);
                                leadPoint = bevelCloseShapeLeadPoint;
                            }
                        }
                        else if (leadPoint2 is MarkingShapeLeadPoint)
                        {
                            LeadPoint leadPoint5 = smethod_129(list_0, leadPoint2);
                            if (leadPoint5 == null)
                            {
                                leadPoint5 = leadPoint2;
                            }
                            obj = leadPoint5;
                            MarkingShapeLeadPoint markingShapeLeadPoint = leadPoint5.Clone() as MarkingShapeLeadPoint;
                            list.Add(markingShapeLeadPoint);
                            leadPoint = markingShapeLeadPoint;
                        }
                        else
                        {
                            LeadPoint leadPoint6 = smethod_129(list_0, leadPoint2);
                            if (leadPoint6 == null)
                            {
                                leadPoint6 = leadPoint2;
                            }
                            obj = leadPoint6;
                            LeadPoint leadPoint7 = leadPoint6.Clone() as LeadPoint;
                            list.Add(leadPoint7);
                            leadPoint = leadPoint7;
                        }
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return list_0;
            }
            return list;
        }

        private static List<LeadPoint> smethod_128(List<LeadPoint> list_0)
        {
            Dictionary<LeadPoint, RectangleLight> dictionary = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                LeadPoint leadPoint = list_0[i];
                if (leadPoint == null || leadPoint is OriginLeadPoint)
                {
                    continue;
                }
                if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    if (!(leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint) || cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.IsNullOrEmpty())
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
                    if (!(leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint) || bevelCloseShapeLeadPoint.BevelLeadPoints.IsNullOrEmpty())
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
                          select keyValuePair_0).ToDictionary((KeyValuePair<LeadPoint, RectangleLight> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<LeadPoint, RectangleLight> keyValuePair_0) => keyValuePair_0.Value);
            return dictionary.Select((KeyValuePair<LeadPoint, RectangleLight> keyValuePair_0) => keyValuePair_0.Key).ToList();
        }

        private static LeadPoint smethod_129(List<LeadPoint> list_0, LeadPoint leadPoint_0)
        {
            int num = 0;
            LeadPoint leadPoint;
            while (true)
            {
                if (num < list_0.Count)
                {
                    leadPoint = list_0[num];
                    if (!(leadPoint is OriginLeadPoint))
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

        internal static bool smethod_130(IDrawObject idrawObject_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0, CamCanvas wpfcamCanvas_1, bool bool_2)
        {
            double num = wpfcamCanvas_1.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            Configuration configuration = Configuration.GetConfiguration();
            _ = configuration.BevelSetting.BevelCuttingSequence;
            ToolPath toolPath = wpfcamCanvas_1.ToolPath;
            LeadPointValidityInput leadPointValidityInput_ = new(bool_0: true);
            int int_ = toolPath.Count;
            List<CAMShapeTool> list_ = (from cAMShapeTool in wpfcamCanvas_1.GetCurrentCamShapes()
                                        where cAMShapeTool.UniqueID != camshapeTool_0.UniqueID
                                        select cAMShapeTool).ToList();
            LeadPoint leadPoint = smethod_10(idrawObject_0, camshapeTool_0, unitPoint_0, toolPath, out int_, num, bool_2, list_, configuration, leadPointValidityInput_);
            if (leadPoint == null)
            {
                return false;
            }
            if (!smethod_1(leadPoint))
            {
                return false;
            }
            leadPoint.FlyCutData = new FlyCutData
            {
                HasLeadGeneratedByFlyCut = true
            };
            CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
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
