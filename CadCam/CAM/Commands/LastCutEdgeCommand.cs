using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CommonResources;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class LastCutEdgeCommand : BaseCommand
    {
        private class Class1029
        {
            [CompilerGenerated]
            private string string_0;

            [CompilerGenerated]
            private int int_0;

            [CompilerGenerated]
            private CloseShapeTool closeShapeTool_0;

            public string String_0
            {
                [CompilerGenerated]
                get
                {
                    return string_0;
                }
                [CompilerGenerated]
                set
                {
                    string_0 = value;
                }
            }

            public int Int32_0
            {
                [CompilerGenerated]
                get
                {
                    return int_0;
                }
                [CompilerGenerated]
                set
                {
                    int_0 = value;
                }
            }

            public CloseShapeTool CloseShapeTool_0
            {
                [CompilerGenerated]
                get
                {
                    return closeShapeTool_0;
                }
                [CompilerGenerated]
                set
                {
                    closeShapeTool_0 = value;
                }
            }
        }


        [CompilerGenerated]
        private CommonEnums.ApplyOperationMode applyOperationMode_0;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        [CompilerGenerated]
        private List<IDrawObject> list_1;

        [CompilerGenerated]
        private List<IDrawObject> list_2;

        private CommonEnums.ApplyOperationMode ApplyOperationMode
        {
            [CompilerGenerated]
            get
            {
                return applyOperationMode_0;
            }
            [CompilerGenerated]
            set
            {
                applyOperationMode_0 = value;
            }
        }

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
                CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
                if (!method_7(wPFCamCanvas, mousePoint))
                {
                    return;
                }
                ApplyOperationMode = await wPFCamCanvas.SelectPartScope(CommonEnums.ApplyOperationMode.Cancel, BevelScopePreview.Operation.LastCutEdge);
                if (ApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
                {
                    return;
                }

                Class1029 class1029_0 = null;
                wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                switch (ApplyOperationMode)
                {
                    case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                        method_8(wPFCamCanvas, bool_3: true, mousePoint, out class1029_0);
                        break;
                    case CommonEnums.ApplyOperationMode.SamePositionParts:
                        if (method_8(wPFCamCanvas, bool_3: true, mousePoint, out class1029_0) && class1029_0 != null)
                        {
                            CAMShapeTool camshapeTool_2 = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID == class1029_0.String_0);
                            method_10(wPFCamCanvas, camshapeTool_2, class1029_0.CloseShapeTool_0, class1029_0.Int32_0);
                            List<CAMShapeTool> list_2 = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                         where cAMShapeTool.UniqueID != class1029_0.String_0
                                                         select cAMShapeTool).ToList();
                            method_9(list_2, camshapeTool_2, class1029_0, bool_3: true);
                        }
                        break;
                    case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                        if (method_8(wPFCamCanvas, bool_3: true, mousePoint, out class1029_0) && class1029_0 != null)
                        {
                            CAMShapeTool camshapeTool_ = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID == class1029_0.String_0);
                            method_10(wPFCamCanvas, camshapeTool_, class1029_0.CloseShapeTool_0, class1029_0.Int32_0);
                            List<CAMShapeTool> list_ = (from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                        where cAMShapeTool.UniqueID != class1029_0.String_0
                                                        select cAMShapeTool).ToList();
                            method_9(list_, camshapeTool_, class1029_0, bool_3: false);
                        }
                        break;
                }
                wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
                wPFCamCanvas.DoInvalidate();
                class1029_0 = null;
            }
            ShowCommandStatus(CurrentCommandStatusExtended);
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("SELECT_AN_EDGE_FOR_LAST_CUT");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private bool method_3(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return false;
            }
            bool result = true;
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint).ToList();
            foreach (IDrawObject item in list)
            {
                if (!(result = MicroJointHelper.IsMicroJointUsedForBevel(item)))
                {
                    break;
                }
            }
            return result;
        }

        private void method_4()
        {
            if (!CAxisHelper.GetCAxisStatus())
            {
                CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
            }
            else
            {
                _ = CurrentCanvas.ShowCommandMessage(CustomResourceManager.GetUIMessage("LEAD_CAN_NOT_BE_GENERATE_DUE_TO_INTERSECTION"), CustomResourceManager.GetUIMessage("Warning"), MessageBoxIcon.Warning);
            }
        }

        private bool method_5(CAMShapeTool camshapeTool_0, ToolPath toolPath_0)
        {
            List<CAMShapeTool> list = new();
            list.Add(camshapeTool_0);
            if (!LoopHelper.IsToolPathExist(list, toolPath_0))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LEAD_IS_REQUIRED_ON_A_SHAPE_TO_PERFORM_THIS_OPERATION"), CurrentCanvas.GetUIMessage("Warning"), MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool method_6(ShapeFinder.Class2133 class2133_0)
        {
            if (MicroJointHelper.HasMicroJoint(class2133_0.IDrawObject_0 as CloseShapeTool))
            {
                CloseShapeTool closeShapeTool_ = class2133_0.IDrawObject_0 as CloseShapeTool;
                if (!method_3(closeShapeTool_))
                {
                    _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                    return true;
                }
            }
            else if (class2133_0.BevelCuttingType_0 != BevelCuttingType.Side && class2133_0.IDrawObject_1 is CloseShapeTool closeShapeTool_2 && MicroJointHelper.HasMicroJoint(closeShapeTool_2) && !method_3(closeShapeTool_2))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                return true;
            }
            return false;
        }

        private bool method_7(CamCanvas wpfcamCanvas_0, UnitPoint mousePoint)
        {
            ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wpfcamCanvas_0, mousePoint);
            if (@class == null)
            {
                return false;
            }
            if (!method_5(@class.CAMShapeTool_0, wpfcamCanvas_0.ToolPath))
            {
                wpfcamCanvas_0.DoInvalidate();
                return false;
            }
            if (method_6(@class))
            {
                wpfcamCanvas_0.DoInvalidate();
                return false;
            }
            double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, mousePoint, wpfcamCanvas_0, null, num);
            if (class2 == null)
            {
                return false;
            }
            if (class2.Int32_0 < 0)
            {
                return false;
            }
            if (@class.BevelCuttingType_0 != BevelCuttingType.Side)
            {
                if (!(@class.IDrawObject_1 is CloseShapeTool closeShapeTool))
                {
                    return false;
                }
                IDrawObject idrawObject_0 = class2.CloseShapeTool_0.CloseShapeParam.DrawingObjects[class2.Int32_0];
                if (idrawObject_0 == null)
                {
                    return false;
                }
                IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id || drawObject2.FamilyId == idrawObject_0.FamilyId);
                if (drawObject == null)
                {
                    return false;
                }
                if (!LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                {
                    return false;
                }
                class2.Int32_0 = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                if (class2.Int32_0 < 0)
                {
                    return false;
                }
                @class.IDrawObject_0 = closeShapeTool;
                class2.CloseShapeTool_0 = closeShapeTool;
                @class.BevelCuttingType_0 = BevelCuttingType.Side;
            }
            CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
            if (closeShapeTool_ == null)
            {
                return false;
            }
            if (CutEdgeNotCutEdgeHelper.smethod_2(closeShapeTool_))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_CUT_EDGE_NOT_CUT_EDGE_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                wpfcamCanvas_0.DoInvalidate();
                return false;
            }
            if (!BevelShapeHelper.HasAnyBevelCloseShape(closeShapeTool_))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_LAST_CUT_EDGE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                wpfcamCanvas_0.DoInvalidate();
                return false;
            }
            return true;
        }

        private bool method_8(CamCanvas wpfcamCanvas_0, bool bool_3, UnitPoint unitPoint_1, out Class1029 class1029_0)
        {
            class1029_0 = null;
            bool flag = false;
            if (bool_3 && !method_7(wpfcamCanvas_0, unitPoint_1))
            {
                return false;
            }
            ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wpfcamCanvas_0, unitPoint_1);
            if (@class == null)
            {
                return false;
            }
            double num = wpfcamCanvas_0.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, unitPoint_1, wpfcamCanvas_0, null, num);
            if (class2 == null)
            {
                return false;
            }
            if (class2.Int32_0 < 0)
            {
                return false;
            }
            if (@class.BevelCuttingType_0 != BevelCuttingType.Side)
            {
                if (!(@class.IDrawObject_1 is CloseShapeTool closeShapeTool))
                {
                    return false;
                }
                IDrawObject idrawObject_0 = class2.CloseShapeTool_0.CloseShapeParam.DrawingObjects[class2.Int32_0];
                if (idrawObject_0 == null)
                {
                    return false;
                }
                IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject3) => drawObject3.Id == idrawObject_0.Id || drawObject3.FamilyId == idrawObject_0.FamilyId);
                if (drawObject == null)
                {
                    return false;
                }
                if (!LeadPoint.IsSideAndBevelTransitionApplicable(drawObject))
                {
                    return false;
                }
                class2.Int32_0 = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                if (class2.Int32_0 < 0)
                {
                    return false;
                }
                @class.IDrawObject_0 = closeShapeTool;
                class2.CloseShapeTool_0 = closeShapeTool;
                @class.BevelCuttingType_0 = BevelCuttingType.Side;
            }
            CloseShapeTool closeShapeTool_ = class2.CloseShapeTool_0;
            bool flag2;
            if (!(flag2 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Side)))
            {
                return false;
            }
            bool flag3 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Top);
            bool flag4 = LastCutEdgeHelper.IsCloseShapeEligible(closeShapeTool_, BevelCuttingType.Bottom);
            bool flag5 = false;
            bool flag6 = false;
            if (!flag3 && !flag4)
            {
                if (closeShapeTool_.IsOuterShape)
                {
                    flag5 = LeadPoint.smethod_3(closeShapeTool_);
                }
                if (!flag5 && BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_))
                {
                    if (closeShapeTool_.TopBevelCloseShape == null && closeShapeTool_.BottomBevelCloseShape == null)
                    {
                        return false;
                    }
                    if (closeShapeTool_.TopBevelCloseShape != null)
                    {
                        flag3 = true;
                    }
                    if (closeShapeTool_.BottomBevelCloseShape != null)
                    {
                        flag4 = true;
                    }
                    flag6 = true;
                }
            }
            IDrawObject idrawObject_1 = closeShapeTool_.CloseShapeParam.DrawingObjects[class2.Int32_0];
            if (!LastCutEdgeHelper.IsDrawingObjectEligible(idrawObject_1))
            {
                return false;
            }
            int int32_ = class2.Int32_0;
            class1029_0 = new Class1029
            {
                String_0 = class2.CAMShapeTool_0.UniqueID,
                Int32_0 = int32_,
                CloseShapeTool_0 = closeShapeTool_
            };
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            LeadPoint leadPoint = null;
            LeadPoint leadPoint2 = null;
            LeadPoint leadPoint3 = null;
            leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_, BevelCuttingType.Side);
            if (leadPoint != null && leadPoint is LastCutCloseShapeLeadPoint)
            {
                flag = true;
            }
            if (!flag)
            {
                leadPoint2 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_.TopBevelCloseShape, BevelCuttingType.Top);
                leadPoint3 = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_.BottomBevelCloseShape, BevelCuttingType.Bottom);
            }
            if (leadPoint2 == null && leadPoint == null && leadPoint3 == null)
            {
                return false;
            }
            Dictionary<int, LeadPoint> dictionary = new();
            if (leadPoint != null)
            {
                int num2 = toolPath.IndexOf(leadPoint);
                if (num2 != -1)
                {
                    dictionary.Add(num2, leadPoint);
                }
            }
            if (leadPoint2 != null)
            {
                int num3 = toolPath.IndexOf(leadPoint2);
                if (num3 != -1)
                {
                    dictionary.Add(num3, leadPoint2);
                }
            }
            if (leadPoint3 != null)
            {
                int num4 = toolPath.IndexOf(leadPoint3);
                if (num4 != -1)
                {
                    dictionary.Add(num4, leadPoint3);
                }
            }
            Dictionary<int, LeadPoint> dictionary2 = dictionary.OrderBy((KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Key).ToDictionary((KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<int, LeadPoint> keyValuePair_0) => keyValuePair_0.Value);
            int num5 = dictionary2.First().Key;
            if (num5 < 0)
            {
                return false;
            }
            if (flag5)
            {
                bool flag7 = false;
                for (int num6 = 0; num6 < closeShapeTool_.CloseShapeParam.DrawingObjects.Count; num6++)
                {
                    IDrawObject drawObject2 = closeShapeTool_.CloseShapeParam.DrawingObjects[num6];
                    if (drawObject2 != null && drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
                    {
                        if (drawObject2.ShapeParam.Bevel == null)
                        {
                            flag7 = true;
                            break;
                        }
                        if (!(drawObject2.ShapeParam.Bevel.SideHeight <= 0.0))
                        {
                            flag7 = true;
                            break;
                        }
                    }
                }
                if (!flag7)
                {
                    if (closeShapeTool_.TopBevelCloseShape == null && closeShapeTool_.BottomBevelCloseShape == null)
                    {
                        return false;
                    }
                    if (closeShapeTool_.TopBevelCloseShape != null)
                    {
                        flag3 = true;
                    }
                    if (closeShapeTool_.BottomBevelCloseShape != null)
                    {
                        flag4 = true;
                    }
                    flag5 = false;
                    flag6 = true;
                }
            }
            CloseShapeTool closeShapeTool2 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool_0: true);
            List<IDrawObject> drawingObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
            CloseShapeTool topBevelCloseShape = closeShapeTool2.TopBevelCloseShape;
            CloseShapeTool bottomBevelCloseShape = closeShapeTool2.BottomBevelCloseShape;
            CAMShapeTool camshapeTool_0 = class2.CAMShapeTool_0;
            CloseShapeTool closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool_0: true);
            bool flag8 = false;
            bool flag9 = false;
            bool flag10 = true;
            MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_ = LastCutEdgeHelper.GetExistingMultipleLastCutEdgeClickOrder(leadPoint);
            if (flag)
            {
                bool bool_4 = false;
                if (!LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint as LastCutCloseShapeLeadPoint, idrawObject_1, closeShapeTool3, flag2, flag3, flag4, ref bool_4, ref multipleLastCutEdgeClickOrder_))
                {
                    return false;
                }
                flag10 = !bool_4;
            }
            else
            {
                if (flag2 && leadPoint != null)
                {
                    LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint, idrawObject_1, closeShapeTool3, ref multipleLastCutEdgeClickOrder_);
                }
                if (leadPoint2 != null && (flag3 || flag6))
                {
                    flag8 = LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint2, idrawObject_1, closeShapeTool3.TopBevelCloseShape, ref multipleLastCutEdgeClickOrder_);
                }
                if (leadPoint3 != null && (flag4 || flag6))
                {
                    flag9 = LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint3, idrawObject_1, closeShapeTool3.BottomBevelCloseShape, ref multipleLastCutEdgeClickOrder_);
                }
                if (!flag8 && !flag9 && !flag5 && !flag6)
                {
                    return false;
                }
            }
            NewLeadPointInput newLeadPointInput = new(null, camshapeTool_0, null, LeadPointValidityInput.EnableValidationConditions(), LeadHelper.WarnLeadIntersectsWithNestedShapes, wpfcamCanvas_0.ConfigurationSettings);
            List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
            newLeadPointInput.NestedShapes = currentCamShapes.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID != camshapeTool_0.UniqueID).ToList();
            LeadPoint leadPoint4 = null;
            LeadPoint leadPoint5 = null;
            LeadPoint leadPoint6 = null;
            LeadPoint leadPoint7 = null;
            if (flag10)
            {
                leadPoint7 = LeadHelper.smethod_41(newLeadPointInput, closeShapeTool3, multipleLastCutEdgeClickOrder_, flag2, flag3, flag4);
                if (leadPoint7 == null)
                {
                    method_4();
                    return false;
                }
                leadPoint7.OriginalDrawObject = closeShapeTool_;
                if (!LeadHelper.smethod_1(leadPoint7))
                {
                    return false;
                }
            }
            else
            {
                if (flag2 && LeadHelper.smethod_43(closeShapeTool3))
                {
                    leadPoint4 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Side, class2.Boolean_0);
                    if (leadPoint4 == null)
                    {
                        method_4();
                        return false;
                    }
                    leadPoint4.OriginalDrawObject = closeShapeTool_;
                    if (!LeadHelper.smethod_1(leadPoint4))
                    {
                        return false;
                    }
                }
                if (flag3)
                {
                    leadPoint5 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Top, class2.Boolean_0);
                    if (leadPoint5 == null)
                    {
                        method_4();
                        return false;
                    }
                    if (!LeadHelper.smethod_1(leadPoint5))
                    {
                        return false;
                    }
                }
                if (flag4)
                {
                    leadPoint6 = LeadHelper.smethod_39(newLeadPointInput, closeShapeTool3, BevelCuttingType.Bottom, class2.Boolean_0);
                    if (leadPoint6 == null)
                    {
                        method_4();
                        return false;
                    }
                    if (!LeadHelper.smethod_1(leadPoint5))
                    {
                        return false;
                    }
                }
            }
            ShapeHelper.ConvertCurveToArc(closeShapeTool3.CloseShapeParam.DrawingObjects, bool_0: true);
            if (flag3)
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool3.TopBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
            }
            if (flag4)
            {
                ShapeHelper.ConvertCurveToArc(closeShapeTool3.BottomBevelCloseShape.CloseShapeParam.DrawingObjects, bool_0: true);
            }
            foreach (KeyValuePair<int, LeadPoint> item in dictionary2)
            {
                if (item.Value != null)
                {
                    toolPath.Remove(item.Value);
                }
            }
            if (flag10)
            {
                if (num5 >= toolPath.Count)
                {
                    toolPath.Add(leadPoint7);
                }
                else
                {
                    toolPath.Insert(num5, leadPoint7);
                }
            }
            else
            {
                List<LeadPoint> list = new();
                List<BevelCuttingType> bevelCuttingSequence = newLeadPointInput.Configuration.BevelSetting.BevelCuttingSequence;
                foreach (BevelCuttingType item2 in bevelCuttingSequence)
                {
                    switch (item2)
                    {
                        case BevelCuttingType.Side:
                            if (leadPoint4 != null)
                            {
                                list.Add(leadPoint4);
                            }
                            break;
                        case BevelCuttingType.Top:
                            if (leadPoint5 != null)
                            {
                                list.Add(leadPoint5);
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (leadPoint6 != null)
                            {
                                list.Add(leadPoint6);
                            }
                            break;
                    }
                }
                for (int num7 = 0; num7 < list.Count; num7++)
                {
                    if (num5 >= toolPath.Count)
                    {
                        toolPath.Add(list[num7]);
                    }
                    else
                    {
                        toolPath.Insert(num5, list[num7]);
                    }
                    num5++;
                }
            }
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelOffsetExtended(camshapeTool_0.UniqueID, closeShapeTool_.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            camshapeTool_0.InvalidateOverlayGeometry();
            return true;
        }

        private void method_9(List<CAMShapeTool> list_3, CAMShapeTool camshapeTool_0, Class1029 class1029_0, bool bool_3)
        {
            CamCanvas wpfcamCanvas_ = CurrentCanvas as CamCanvas;
            for (int i = 0; i < list_3.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_3[i];
                try
                {
                    if (BevelShapeHelper.IsValidPart(cAMShapeTool, camshapeTool_0, bool_3) && ReportHelper.CompareShapesForBevel(camshapeTool_0, cAMShapeTool))
                    {
                        CloseShapeTool closeShapeTool_ = class1029_0.CloseShapeTool_0;
                        int int32_ = class1029_0.Int32_0;
                        if (closeShapeTool_.IsOuterShape)
                        {
                            List<CloseShapeTool> list = new();
                            list.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
                            List<CloseShapeTool> list_4 = list;
                            method_11(wpfcamCanvas_, list_4, int32_);
                        }
                        else
                        {
                            method_10(wpfcamCanvas_, cAMShapeTool, closeShapeTool_, int32_);
                        }
                    }
                }
                catch (Exception exception_)
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
        }

        private void method_10(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, int int_0)
        {
            if (!closeShapeTool_0.IsOuterShape)
            {
                List<CloseShapeTool> list = ShapeHelper.smethod_72(camshapeTool_0, closeShapeTool_0, BevelCuttingType.Side);
                List<CloseShapeTool> list2 = ShapeHelper.smethod_75(camshapeTool_0, list, BevelCuttingType.Side);
                if (!list2.IsNullOrEmpty())
                {
                    method_11(wpfcamCanvas_0, list2, int_0);
                }
                ShapeHelper.smethod_79(list);
            }
        }

        private void method_11(CamCanvas wpfcamCanvas_0, List<CloseShapeTool> list_3, int int_0)
        {
            for (int i = 0; i < list_3.Count; i++)
            {
                CloseShapeTool closeShapeTool = list_3[i];
                IDrawObject idrawObject_ = closeShapeTool.CloseShapeParam.DrawingObjects[int_0];
                UnitPoint midPoint = ShapeHelper.GetMidPoint(idrawObject_);
                method_8(wpfcamCanvas_0, bool_3: false, midPoint, out _);
            }
        }

    }
}
