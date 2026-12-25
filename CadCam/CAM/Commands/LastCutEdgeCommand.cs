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
            public required string String_0 { get; set; }

            public int Int32_0 { get; set; }

            public required CloseShapeTool CloseShapeTool_0 { get; set; }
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
                CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
                if (!Method7(wPFCamCanvas, mousePoint))
                {
                    return;
                }
                ApplyOperationMode = await wPFCamCanvas.SelectPartScope(CommonEnums.ApplyOperationMode.Cancel, BevelScopePreview.Operation.LastCutEdge).ConfigureAwait(true);
                if (ApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
                {
                    return;
                }

                LastCutEdgeSelection? class1029_0 = null;
                wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                switch (ApplyOperationMode)
                {
                    case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                        _ = Method8(wPFCamCanvas, bool_3: true, mousePoint, out class1029_0);
                        break;
                    case CommonEnums.ApplyOperationMode.SamePositionParts:
                        if (Method8(wPFCamCanvas, bool_3: true, mousePoint, out class1029_0) && class1029_0 != null)
                        {
                            CAMShapeTool? camShape = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(cAMShapeTool => cAMShapeTool.UniqueID == class1029_0.String_0);
                            Method10(wPFCamCanvas, camShape, class1029_0.CloseShapeTool_0, class1029_0.Int32_0);
                            List<CAMShapeTool> camShapes = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                         where cAMShapeTool.UniqueID != class1029_0.String_0
                                                         select cAMShapeTool];
                            Method9(camShapes, camShape, class1029_0, bool_3: true);
                        }
                        break;
                    case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                        if (Method8(wPFCamCanvas, bool_3: true, mousePoint, out class1029_0) && class1029_0 != null)
                        {
                            CAMShapeTool? camshapeTool_ = CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(cAMShapeTool => cAMShapeTool.UniqueID == class1029_0.String_0);
                            Method10(wPFCamCanvas, camshapeTool_, class1029_0.CloseShapeTool_0, class1029_0.Int32_0);
                            List<CAMShapeTool> list_ = [.. from cAMShapeTool in CurrentCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                        where cAMShapeTool.UniqueID != class1029_0.String_0
                                                        select cAMShapeTool];
                            Method9(list_, camshapeTool_, class1029_0, bool_3: false);
                        }
                        break;
                    case CommonEnums.ApplyOperationMode.Cancel:
                    default:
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
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_AN_EDGE_FOR_LAST_CUT"));
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private static bool Method3(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return false;
            }
            bool result = true;
            List<IDrawObject> list = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)];
            foreach (IDrawObject item in list)
            {
                if (!(result = MicroJointHelper.IsMicroJointUsedForBevel(item)))
                {
                    break;
                }
            }
            return result;
        }

        private void Method4()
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

        private bool Method5(CAMShapeTool camShape, ToolPath toolPath)
        {
            List<CAMShapeTool> list = [camShape];
            if (!LoopHelper.IsToolPathExist(list, toolPath))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LEAD_IS_REQUIRED_ON_A_SHAPE_TO_PERFORM_THIS_OPERATION"), CurrentCanvas.GetUIMessage("Warning"), MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool Method6(ShapeFinder.ShapeHit class2133_0)
        {
            if (MicroJointHelper.HasMicroJoint(class2133_0.IDrawObject_0 as CloseShapeTool ?? throw new UnreachableException("IDrawObject_0 has no value.")))
            {
                CloseShapeTool? closeShapeTool_ = class2133_0.IDrawObject_0 as CloseShapeTool;
                if (!Method3(closeShapeTool_))
                {
                    _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                    return true;
                }
            }
            else if (class2133_0.BevelCuttingType_0 != BevelCuttingType.Side && class2133_0.IDrawObject_1 is CloseShapeTool closeShape && MicroJointHelper.HasMicroJoint(closeShape) && !Method3(closeShape))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_MICROJOIN_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                return true;
            }
            return false;
        }

        private bool Method7(CamCanvas camCanvas, UnitPoint mousePoint)
        {
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(camCanvas, mousePoint);
            if (@class == null)
            {
                return false;
            }
            if (!Method5(@class.CAMShapeTool_0, camCanvas.ToolPath))
            {
                camCanvas.DoInvalidate();
                return false;
            }
            if (Method6(@class))
            {
                camCanvas.DoInvalidate();
                return false;
            }
            double num = camCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, mousePoint, camCanvas, null, num);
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
                if (@class.IDrawObject_1 is not CloseShapeTool closeShapeTool)
                {
                    return false;
                }
                IDrawObject otherDrawObject = class2.CloseShapeTool_0.CloseShapeParam.DrawingObjects[class2.Int32_0];
                if (otherDrawObject == null)
                {
                    return false;
                }
                IDrawObject? drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject2 => drawObject2.Id == otherDrawObject.Id || drawObject2.FamilyId == otherDrawObject.FamilyId);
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
            if (CutEdgeNotCutEdgeHelper.HasModes(closeShapeTool_))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("LAST_CUT_EDGE_CAN_NOT_PERFORM_ON_CUT_EDGE_NOT_CUT_EDGE_SHAPE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                camCanvas.DoInvalidate();
                return false;
            }
            if (!BevelShapeHelper.HasAnyBevelCloseShape(closeShapeTool_))
            {
                _ = CurrentCanvas.ShowCommandMessage(CurrentCanvas.GetUIMessage("BEVEL_IS_REQUIRE_TO_PERFORM_LAST_CUT_EDGE"), CurrentCanvas.GetUIMessage("LAST_CUT_EDGE"), MessageBoxIcon.Information);
                camCanvas.DoInvalidate();
                return false;
            }
            return true;
        }

        private bool Method8(CamCanvas camCanvas, bool bool_3, UnitPoint unitPoint, out LastCutEdgeSelection? class1029_0)
        {
            class1029_0 = null;
            bool flag = false;
            if (bool_3 && !Method7(camCanvas, unitPoint))
            {
                return false;
            }
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(camCanvas, unitPoint);
            if (@class == null)
            {
                return false;
            }
            double num = camCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, unitPoint, camCanvas, null, num);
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
                if (@class.IDrawObject_1 is not CloseShapeTool closeShapeTool)
                {
                    return false;
                }
                IDrawObject otherDrawObject = class2.CloseShapeTool_0.CloseShapeParam.DrawingObjects[class2.Int32_0];
                if (otherDrawObject == null)
                {
                    return false;
                }
                IDrawObject? drawObject = closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject3 => drawObject3.Id == otherDrawObject.Id || drawObject3.FamilyId == otherDrawObject.FamilyId);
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
            bool hasSideAndBevelTransition = false;
            bool flag6 = false;
            if (!flag3 && !flag4)
            {
                if (closeShapeTool_.IsOuterShape)
                {
                    hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(closeShapeTool_);
                }
                if (!hasSideAndBevelTransition && BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool_))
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
            IDrawObject thirdDrawObject = closeShapeTool_.CloseShapeParam.DrawingObjects[class2.Int32_0];
            if (!LastCutEdgeHelper.IsDrawingObjectEligible(thirdDrawObject))
            {
                return false;
            }
            int int32_ = class2.Int32_0;
            class1029_0 = new LastCutEdgeSelection
            {
                String_0 = class2.CAMShapeTool_0.UniqueID,
                Int32_0 = int32_,
                CloseShapeTool_0 = closeShapeTool_
            };
            ToolPath toolPath = camCanvas.ToolPath;
            LeadPoint? leadPoint = null;
            LeadPoint? leadPointByCloseShapeID = null;
            LeadPoint? otherLeadPointByCloseShapeID = null;
            leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_, BevelCuttingType.Side);
            if (leadPoint is not null and LastCutCloseShapeLeadPoint)
            {
                flag = true;
            }
            if (!flag)
            {
                leadPointByCloseShapeID = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_.TopBevelCloseShape, BevelCuttingType.Top);
                otherLeadPointByCloseShapeID = toolPath.FindLeadPointByCloseShapeID(closeShapeTool_.BottomBevelCloseShape, BevelCuttingType.Bottom);
            }
            if (leadPointByCloseShapeID == null && leadPoint == null && otherLeadPointByCloseShapeID == null)
            {
                return false;
            }
            Dictionary<int, LeadPoint> dictionary = [];
            if (leadPoint != null)
            {
                int leadPointIndex = toolPath.IndexOf(leadPoint);
                if (leadPointIndex != -1)
                {
                    dictionary.Add(leadPointIndex, leadPoint);
                }
            }
            if (leadPointByCloseShapeID != null)
            {
                int leadPointByCloseShapeIDIndex = toolPath.IndexOf(leadPointByCloseShapeID);
                if (leadPointByCloseShapeIDIndex != -1)
                {
                    dictionary.Add(leadPointByCloseShapeIDIndex, leadPointByCloseShapeID);
                }
            }
            if (otherLeadPointByCloseShapeID != null)
            {
                int otherLeadPointByCloseShapeIDIndex = toolPath.IndexOf(otherLeadPointByCloseShapeID);
                if (otherLeadPointByCloseShapeIDIndex != -1)
                {
                    dictionary.Add(otherLeadPointByCloseShapeIDIndex, otherLeadPointByCloseShapeID);
                }
            }
            Dictionary<int, LeadPoint> dictionary2 = dictionary.OrderBy(keyValuePair_0 => keyValuePair_0.Key).ToDictionary(keyValuePair_0 => keyValuePair_0.Key, keyValuePair_0 => keyValuePair_0.Value);
            int key = dictionary2.First().Key;
            if (key < 0)
            {
                return false;
            }
            if (hasSideAndBevelTransition)
            {
                bool flag7 = false;
                for (int num6 = 0; num6 < closeShapeTool_.CloseShapeParam.DrawingObjects.Count; num6++)
                {
                    IDrawObject fourthDrawObject = closeShapeTool_.CloseShapeParam.DrawingObjects[num6];
                    if (fourthDrawObject != null && fourthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Cutting)
                    {
                        if (fourthDrawObject.ShapeParam.Bevel == null)
                        {
                            flag7 = true;
                            break;
                        }
                        if (!(fourthDrawObject.ShapeParam.Bevel.SideHeight <= 0.0))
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
                    hasSideAndBevelTransition = false;
                    flag6 = true;
                }
            }
            CloseShapeTool closeShape = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool0: true);
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            CloseShapeTool? topBevelCloseShape = closeShape.TopBevelCloseShape;
            CloseShapeTool? bottomBevelCloseShape = closeShape.BottomBevelCloseShape;
            CAMShapeTool camShape = class2.CAMShapeTool_0;
            CloseShapeTool otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_, bool0: true);
            bool flag8 = false;
            bool flag9 = false;
            bool flag10 = true;
            MultipleLastCutEdgeClickOrder multipleLastCutEdgeClickOrder_ = LastCutEdgeHelper.GetExistingMultipleLastCutEdgeClickOrder(leadPoint);
            if (flag)
            {
                bool bool_4 = false;
                if (!LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint as LastCutCloseShapeLeadPoint, thirdDrawObject, otherCloseShape, flag2, flag3, flag4, ref bool_4, ref multipleLastCutEdgeClickOrder_))
                {
                    return false;
                }
                flag10 = !bool_4;
            }
            else
            {
                if (flag2 && leadPoint != null)
                {
                    _ = LastCutEdgeHelper.ApplyMultipleLastCut(leadPoint, thirdDrawObject, otherCloseShape, ref multipleLastCutEdgeClickOrder_);
                }
                if (leadPointByCloseShapeID != null && (flag3 || flag6))
                {
                    flag8 = LastCutEdgeHelper.ApplyMultipleLastCut(leadPointByCloseShapeID, thirdDrawObject, otherCloseShape.TopBevelCloseShape, ref multipleLastCutEdgeClickOrder_);
                }
                if (otherLeadPointByCloseShapeID != null && (flag4 || flag6))
                {
                    flag9 = LastCutEdgeHelper.ApplyMultipleLastCut(otherLeadPointByCloseShapeID, thirdDrawObject, otherCloseShape.BottomBevelCloseShape, ref multipleLastCutEdgeClickOrder_);
                }
                if (!flag8 && !flag9 && !hasSideAndBevelTransition && !flag6)
                {
                    return false;
                }
            }
            NewLeadPointInput newLeadPointInput = new(null, camShape, null, LeadPointValidityInput.EnableValidationConditions(), LeadHelper.WarnLeadIntersectsWithNestedShapes, camCanvas.ConfigurationSettings);
            List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
            newLeadPointInput.NestedShapes = [.. currentCamShapes.Where(cAMShapeTool => cAMShapeTool.UniqueID != camShape.UniqueID)];
            LeadPoint? bevelLeadPoint = null;
            LeadPoint? otherBevelLeadPoint = null;
            LeadPoint? thirdBevelLeadPoint = null;
            LeadPoint? lastCutLeadPoint = null;
            if (flag10)
            {
                lastCutLeadPoint = LeadHelper.CreateLastCutLeadPoint(newLeadPointInput, otherCloseShape, multipleLastCutEdgeClickOrder_, flag2, flag3, flag4);
                if (lastCutLeadPoint == null)
                {
                    Method4();
                    return false;
                }
                lastCutLeadPoint.OriginalDrawObject = closeShapeTool_;
                if (!LeadHelper.AreLeadPointsInsideSheet(lastCutLeadPoint))
                {
                    return false;
                }
            }
            else
            {
                if (flag2 && LeadHelper.HasVaryingBevelSideHeight(otherCloseShape))
                {
                    bevelLeadPoint = LeadHelper.CreateBevelLeadPoint(newLeadPointInput, otherCloseShape, BevelCuttingType.Side, class2.Boolean_0);
                    if (bevelLeadPoint == null)
                    {
                        Method4();
                        return false;
                    }
                    bevelLeadPoint.OriginalDrawObject = closeShapeTool_;
                    if (!LeadHelper.AreLeadPointsInsideSheet(bevelLeadPoint))
                    {
                        return false;
                    }
                }
                if (flag3)
                {
                    otherBevelLeadPoint = LeadHelper.CreateBevelLeadPoint(newLeadPointInput, otherCloseShape, BevelCuttingType.Top, class2.Boolean_0);
                    if (otherBevelLeadPoint == null)
                    {
                        Method4();
                        return false;
                    }
                    if (!LeadHelper.AreLeadPointsInsideSheet(otherBevelLeadPoint))
                    {
                        return false;
                    }
                }
                if (flag4)
                {
                    thirdBevelLeadPoint = LeadHelper.CreateBevelLeadPoint(newLeadPointInput, otherCloseShape, BevelCuttingType.Bottom, class2.Boolean_0);
                    if (thirdBevelLeadPoint == null)
                    {
                        Method4();
                        return false;
                    }
                    if (!LeadHelper.AreLeadPointsInsideSheet(otherBevelLeadPoint))
                    {
                        return false;
                    }
                }
            }
            ShapeHelper.ConvertCurveToArc(otherCloseShape.CloseShapeParam.DrawingObjects, bool0: true);
            if (flag3)
            {
                ShapeHelper.ConvertCurveToArc((otherCloseShape.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects, bool0: true);
            }
            if (flag4)
            {
                ShapeHelper.ConvertCurveToArc((otherCloseShape.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).CloseShapeParam.DrawingObjects, bool0: true);
            }
            foreach (KeyValuePair<int, LeadPoint> item in dictionary2)
            {
                if (item.Value != null)
                {
                    _ = toolPath.Remove(item.Value);
                }
            }
            if (flag10)
            {
                if (key >= toolPath.Count)
                {
                    toolPath.Add(lastCutLeadPoint ?? throw new UnreachableException("leadPoint7 has no value."));
                }
                else
                {
                    toolPath.Insert(key, lastCutLeadPoint ?? throw new UnreachableException("leadPoint7 has no value."));
                }
            }
            else
            {
                List<LeadPoint> list = [];
                List<BevelCuttingType> bevelCuttingSequence = newLeadPointInput.Configuration.BevelSetting.BevelCuttingSequence;
                foreach (BevelCuttingType bevelCuttingType in bevelCuttingSequence)
                {
                    switch (bevelCuttingType)
                    {
                        case BevelCuttingType.Side:
                            if (bevelLeadPoint != null)
                            {
                                list.Add(bevelLeadPoint);
                            }
                            break;
                        case BevelCuttingType.Top:
                            if (otherBevelLeadPoint != null)
                            {
                                list.Add(otherBevelLeadPoint);
                            }
                            break;
                        case BevelCuttingType.Bottom:
                            if (thirdBevelLeadPoint != null)
                            {
                                list.Add(thirdBevelLeadPoint);
                            }
                            break;
                        default:
                            break;
                    }
                }
                for (int num7 = 0; num7 < list.Count; num7++)
                {
                    if (key >= toolPath.Count)
                    {
                        toolPath.Add(list[num7]);
                    }
                    else
                    {
                        toolPath.Insert(key, list[num7]);
                    }
                    key++;
                }
            }
            camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoBevelContourOffset(camShape.UniqueID, closeShapeTool_.Id, topBevelCloseShape, bottomBevelCloseShape, drawingObjects));
            camShape.InvalidateOverlayGeometry();
            return true;
        }

        private void Method9(List<CAMShapeTool> camShapes, CAMShapeTool? camShape, LastCutEdgeSelection class1029_0, bool bool_3)
        {
            CamCanvas wpfcamCanvas_ = (CamCanvas)CurrentCanvas;
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                try
                {
                    if (BevelShapeHelper.IsValidPart(cAMShapeTool, camShape, bool_3) && ReportHelper.CompareShapesForBevel(camShape, cAMShapeTool))
                    {
                        CloseShapeTool closeShapeTool_ = class1029_0.CloseShapeTool_0;
                        int int32_ = class1029_0.Int32_0;
                        if (closeShapeTool_.IsOuterShape)
                        {
                            List<CloseShapeTool> list = [cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()];
                            List<CloseShapeTool> closeShapes = list;
                            Method11(wpfcamCanvas_, closeShapes, int32_);
                        }
                        else
                        {
                            Method10(wpfcamCanvas_, cAMShapeTool, closeShapeTool_, int32_);
                        }
                    }
                }
                catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
        }

        private void Method10(CamCanvas camCanvas, CAMShapeTool? camShape, CloseShapeTool closeShape, int int_0)
        {
            if (!closeShape.IsOuterShape)
            {
                List<CloseShapeTool>? list = ShapeHelper.GetOtherInnerContours(camShape, closeShape, BevelCuttingType.Side);
                List<CloseShapeTool>? closeShapes = ShapeHelper.ApplyRotationToInnerContours(camShape, list, BevelCuttingType.Side);
                if (!closeShapes.IsNullOrEmpty())
                {
                    Method11(camCanvas, closeShapes, int_0);
                }
                ShapeHelper.ResetRotationAngles(list);
            }
        }

        private void Method11(CamCanvas camCanvas, List<CloseShapeTool> closeShapes, int int_0)
        {
            for (int i = 0; i < closeShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool = closeShapes[i];
                IDrawObject idrawObject_ = closeShapeTool.CloseShapeParam.DrawingObjects[int_0];
                UnitPoint midPoint = ShapeHelper.GetMidPoint(idrawObject_);
                _ = Method8(camCanvas, bool_3: false, midPoint, out _);
            }
        }

    }
}
