using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CommonCutBySelectionCommand : BaseCommand
    {

        private CAMShapeTool? camshapeTool_0;

        private CAMShapeTool? camshapeTool_1;

        private LineTool? lineTool_1;

        private LineTool? lineTool_2;

        private CommonCutCombination? commonCutCombination_0;

        private readonly List<IDrawObject> list_0 = [];

        private readonly List<IDrawObject> list_1 = [];

        private CAMShapeTool? camshapeTool_2;

        public CommonCutBySelectionCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType != CommandEnums.CommandSenderType.MouseMove)
            {
                return;
            }
            if (!Method0(mousePoint) && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                camshapeTool_2 = Method_1(mousePoint);
                if (camshapeTool_2 != null)
                {
                    List<CAMShapeTool> list = FindCommonCutShapes([.. CurrentCanvas.DataModel.ActiveLayer.Objects.OfType<CAMShapeTool>()], camshapeTool_2.CommoncutGroupId);
                    if (list.Count == 0)
                    {
                        list.Add(camshapeTool_2);
                    }
                    CommonCutGuideHelper.Initialize(CurrentCanvas, list, mousePoint);
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                }
            }
            else if (!Method3(mousePoint))
            {
                Method2();
            }
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                commonCutCombination_0 = CommonCutGuideHelper.GetCommonCutGuide(CurrentCanvas, mousePoint);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType != CommandEnums.CommandSenderType.MouseUp || commonCutCombination_0 == null)
            {
                return;
            }
            camshapeTool_1 = commonCutCombination_0.SelectedCamShape;
            lineTool_2 = commonCutCombination_0.SelectedLine;
            camshapeTool_0 = commonCutCombination_0.DestinationCamShape;
            lineTool_1 = commonCutCombination_0.DestinationLine;
            if (camshapeTool_1 == null || lineTool_2 == null || camshapeTool_0 == null || lineTool_1 == null)
            {
                return;
            }
            _ = ((CamCanvas)CurrentCanvas).ToolPath;
            if (!Method3(mousePoint) || !Method7(camshapeTool_0, camshapeTool_1))
            {
                return;
            }
            if (!Method8(camshapeTool_0, camshapeTool_1, lineTool_1, lineTool_2))
            {
                ShowCommonCutFailure("COMMONCUT_FAIL_HAS_MICROJOINT");
                return;
            }
            bool flag = Method14(lineTool_1, LineHelper.LineMidpoint(lineTool_2.LineParam.StartPoint, lineTool_2.LineParam.EndPoint));
            bool flag2;
            if (!(flag2 = Method4(CurrentCanvas, camshapeTool_0, lineTool_1, camshapeTool_1, lineTool_2, flag, bool_4: false)))
            {
                flag2 = Method4(CurrentCanvas, camshapeTool_0, lineTool_1, camshapeTool_1, lineTool_2, !flag, bool_4: true);
            }
            if (!flag2)
            {
                double cuttingOffset = CurrentCanvas.ConfigurationSettings.CuttingOffset;
                if (camshapeTool_0.CommoncutGroupId <= 0)
                {
                    GeneratedCurveAddRemoveHelper.AddGeneratedCurves(camshapeTool_0, cuttingOffset);
                }
                if (camshapeTool_1.CommoncutGroupId <= 0)
                {
                    GeneratedCurveAddRemoveHelper.AddGeneratedCurves(camshapeTool_1, cuttingOffset);
                }
            }
            else
            {
                camshapeTool_0.SetDirtyFlagOn();
                camshapeTool_1.SetDirtyFlagOn();
            }
            CurrentCanvas.DoInvalidate();
            Method2();
        }

        public override void Cancel()
        {
            CommonCutGuideHelper.SetArrowCursor(CurrentCanvas);
            GuideTool.RemoveGuideFromCanvas(CurrentCanvas, CommonEnums.EShape.CommonCutGuide);
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("COMMONCUTSELECTION",
                (CommandEnums.CommandStatusExtended.Step1, "CLICK_ON_ARROW_TO_PERFORM_COMMON_CUT"),
                (CommandEnums.CommandStatusExtended.Step2, "CLICK_ON_ARROW_TO_PERFORM_COMMON_CUT"));
        }

        private bool Method0(UnitPoint unitPoint)
        {
            return camshapeTool_2 != null && camshapeTool_2.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(unitPoint);
        }

        private CAMShapeTool? Method_1(UnitPoint unitPoint)
        {
            foreach (CAMShapeTool item in CurrentCanvas.DataModel.ActiveLayer.Objects.OfType<CAMShapeTool>().ToList())
            {
                if (item.PointInObject(CurrentCanvas, unitPoint))
                {
                    return item;
                }
            }
            return null;
        }

        private void Method2()
        {
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            camshapeTool_2 = null;
            camshapeTool_0 = null;
            camshapeTool_1 = null;
            lineTool_1 = null;
            lineTool_2 = null;
            commonCutCombination_0 = null;
            GuideTool.RemoveGuideFromCanvas(CurrentCanvas, CommonEnums.EShape.CommonCutGuide);
            CommonCutGuideHelper.SetArrowCursor(CurrentCanvas);
            list_0.Clear();
            list_1.Clear();
        }

        private bool Method3(UnitPoint unitPoint)
        {
            if (!CurrentCanvas.DataModel.TemporaryLayer.GuideObjects.Exists(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.CommonCutGuide))
            {
                return false;
            }
            GuideTool? guideTool_ = CurrentCanvas.DataModel.TemporaryLayer.GuideObjects.FirstOrDefault(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.CommonCutGuide) as GuideTool;
            return CommonCutGuideHelper.IsMousePointInArrowRange(guideTool_, unitPoint);
        }

        private bool Method4(CommonCanvas commonCanvas, CAMShapeTool firstCamShape, LineTool firstLine, CAMShapeTool secondCamShape, LineTool secondLine, bool bool_3, bool bool_4)
        {
            if (!CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(secondLine, firstLine))
            {
                return false;
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            List<IDrawObject> list = firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
            GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(firstCamShape);
            commonCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(firstCamShape.UniqueID, firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, list));
            List<IDrawObject> drawObjects = secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
            GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(secondCamShape);
            commonCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(secondCamShape.UniqueID, secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id, drawObjects));
            UnitPoint unitPoint = new(0.0, 0.0);
            CommonEnums.EOperationMode mode = secondLine.OperationMode.Mode;
            CommonEnums.EOperationMode mode2 = firstLine.OperationMode.Mode;
            UnitPoint unitPoint_0 = unitPoint;
            _ = secondLine.LineParam.StartPoint;
            _ = secondLine.LineParam.EndPoint;
            _ = firstLine.LineParam.StartPoint;
            _ = firstLine.LineParam.EndPoint;
            _ = commonCanvas.MCoOrdinateSystem.GetHitWidth();
            _ = secondCamShape.Clone();
            _ = firstLine.LineParam.Length;
            _ = secondLine.LineParam.Length;
            UnitPoint offSet = Method13(firstCamShape, firstLine, secondCamShape, secondLine, bool_3);
            secondCamShape.Move(offSet);
            unitPoint_0 += offSet;
            secondLine.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
            firstLine.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
            secondCamShape.UpdateMeasurementsAndLocation();
            List<CAMShapeTool> list3 = [.. commonCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()];
            List<CAMShapeTool> list_0 = [firstCamShape];
            if (firstCamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                list_0.AddRange([.. list3.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == firstCamShape.CommoncutGroupId && cAMShapeTool != firstCamShape)]);
            }
            _ = list3.RemoveAll(cAMShapeTool => list_0.Any(cAMShapeTool2 => cAMShapeTool2 == cAMShapeTool));
            List<CAMShapeTool> list_1 = [secondCamShape];
            if (secondCamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                list_1.AddRange([.. list3.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == secondCamShape.CommoncutGroupId && cAMShapeTool != secondCamShape)]);
                list_1.Skip(1).ToList().ForEach(cAMShapeTool =>
                {
                    cAMShapeTool.Move(unitPoint_0);
                    cAMShapeTool.UpdateMeasurementsAndLocation();
                });
            }
            _ = list3.RemoveAll(cAMShapeTool => list_1.Any(cAMShapeTool2 => cAMShapeTool2 == cAMShapeTool));
            _ = list_0.RemoveAll(cAMShapeTool => list_1.Any(cAMShapeTool2 => cAMShapeTool2 == cAMShapeTool));
            commonCanvas.DoInvalidate();
            UnitPoint firstUnitPoint = UnitPoint.Empty;
            if (!Method9(list_0, firstLine, list_1, secondLine, ref firstUnitPoint))
            {
                Method5(list_1, firstLine, secondLine, mode, mode2, firstUnitPoint, unitPoint_0);
                if (bool_4)
                {
                    ShowCommonCutFailure("COMMONCUT_FAIL_ON_SELECTED_EDGES");
                }
                return false;
            }
            if (Method6(list3, list_1))
            {
                Method5(list_1, firstLine, secondLine, mode, mode2, firstUnitPoint, unitPoint_0);
                if (bool_4)
                {
                    ShowCommonCutFailure("COMMONCUT_FAIL_INTERSECTION_WITH_OTHERS");
                }
                return false;
            }
            List<CAMShapeTool> list4 = [];
            foreach (IDrawObject informerDrawingObject in commonCanvas.DataModel.InformerDrawingObjects)
            {
                if (informerDrawingObject is UsedPortionTool)
                {
                    list4.Add((CAMShapeTool)informerDrawingObject.Clone());
                }
            }
            if (Method6(list4, list_1))
            {
                Method5(list_1, firstLine, secondLine, mode, mode2, firstUnitPoint, unitPoint_0);
                if (bool_4)
                {
                    ShowCommonCutFailure("SHAPE_OUT_OF_SHEET_OR_INTERSECT_WITH");
                }
                return false;
            }
            if (firstUnitPoint != UnitPoint.Empty)
            {
                unitPoint_0 += firstUnitPoint;
            }
            if (firstCamShape.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)
            {
                firstCamShape.CommoncutGroupId = ApplicationExtensions.GetNextBaseIndex();
            }
            int commoncutGroupId = secondCamShape.CommoncutGroupId;
            secondCamShape.CommoncutGroupId = firstCamShape.CommoncutGroupId;
            list_1.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.CommoncutGroupId = secondCamShape.CommoncutGroupId;
            });
            List<CAMShapeTool> list5 = [.. list_0, .. list_1];
            Method19(list5);
            CurrentCanvas.DataModel.CommonCutObjects(unitPoint_0, list_1, this.list_0, this.list_1, commoncutGroupId, secondCamShape.CommoncutGroupId);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            return true;
        }

        private static void Method5(List<CAMShapeTool> camShapes, LineTool firstLine, LineTool secondLine, CommonEnums.EOperationMode firstMode, CommonEnums.EOperationMode secondMode, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            if (firstUnitPoint != UnitPoint.Empty)
            {
                UnitPoint unitPoint_3 = default;
                ref UnitPoint reference = ref unitPoint_3;
                reference = new UnitPoint(0.0 - firstUnitPoint.XWhole, 0.0 - firstUnitPoint.YWhole);
                camShapes.ForEach(camshapeTool_0 =>
                {
                    camshapeTool_0.Move(unitPoint_3);
                    camshapeTool_0.UpdateMeasurementsAndLocation();
                });
            }
            UnitPoint unitPoint_4 = default;
            ref UnitPoint reference2 = ref unitPoint_4;
            reference2 = new UnitPoint(0.0 - secondUnitPoint.XWhole, 0.0 - secondUnitPoint.YWhole);
            camShapes.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.Move(unitPoint_4);
                camshapeTool_0.UpdateMeasurementsAndLocation();
            });
            secondLine.OperationMode.Mode = firstMode;
            firstLine.OperationMode.Mode = secondMode;
        }

        private static bool Method6(List<CAMShapeTool> firstCamShapes, List<CAMShapeTool> secondCamShapes)
        {
            for (int i = 0; i < firstCamShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = firstCamShapes[i];
                for (int j = 0; j < secondCamShapes.Count; j++)
                {
                    CAMShapeTool cAMShapeTool2 = secondCamShapes[j];
                    CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer();
                    ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), closedShapeOuterLayer);
                    if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.Intersection)
                    {
                        for (int k = 0; k < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; k++)
                        {
                            CloseShapeTool closeShapeTool_ = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[k];
                            manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
                            if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
                            {
                                return true;
                            }
                        }
                        for (int l = 0; l < cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Count; l++)
                        {
                            CloseShapeTool closeShape = cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects[l];
                            manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShape, cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                            if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
                            {
                                return true;
                            }
                        }
                        continue;
                    }
                    return true;
                }
            }
            return false;
        }

        private bool Method7(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape)
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            ToolPath toolPath = wPFCamCanvas.ToolPath;
            List<CAMShapeTool> source = [.. wPFCamCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()];
            List<CAMShapeTool> list = [firstCamShape];
            List<CAMShapeTool> list2 = list;
            if (firstCamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                list2.AddRange([.. source.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == firstCamShape.CommoncutGroupId)]);
            }
            List<CAMShapeTool> list3 = [secondCamShape];
            List<CAMShapeTool> list4 = list3;
            if (secondCamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                list4.AddRange([.. source.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == secondCamShape.CommoncutGroupId)]);
            }
            if (!list2.Any(cAMShapeTool => toolPath.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()) != -1) && !list4.Any(cAMShapeTool => toolPath.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()) != -1))
            {
                if (CommonCutLeadPatternSelectionHelper.IsPatternExist(list4))
                {
                    ShowCommonCutFailure("COMMONCUT_FAIL_HAS_PATTERN");
                    return false;
                }
                if (CommonCutLeadPatternSelectionHelper.IsPatternExist(list2))
                {
                    ShowCommonCutFailure("COMMONCUT_FAIL_HAS_PATTERN");
                    return false;
                }
                if (!list2.Any(BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut) && !list4.Any(BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut))
                {
                    return true;
                }
                ShowCommonCutFailure("COMMONCUT_FAIL_HAS_BEVEL");
                return false;
            }
            ShowCommonCutFailure("COMMONCUT_FAIL_LEAD_ALREADY_EXISTS");
            return false;
        }

        private static bool Method8(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, LineTool firstLine, LineTool secondLine)
        {
            if (!LeadHelper.HasMicroJoint(firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()) && !LeadHelper.HasMicroJoint(secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                return true;
            }
            double double_ = 0.5;
            IDrawObject? drawObject = ShapeHelper.GetPreviousNonLoopShape(firstLine, firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            IDrawObject? drawObject2 = ShapeHelper.GetNextNonLoopShape(firstLine, firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(secondLine, secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            IDrawObject? drawObject4 = ShapeHelper.GetNextNonLoopShape(secondLine, secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            return (drawObject is not LineTool || drawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)drawObject).LineParam.Angle.EqualsInPrecision(firstLine.LineParam.Angle, double_)) && (drawObject2 is not LineTool || drawObject2.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)drawObject2).LineParam.Angle.EqualsInPrecision(firstLine.LineParam.Angle, double_)) && (previousNonLoopShape is not LineTool || previousNonLoopShape.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)previousNonLoopShape).LineParam.Angle.EqualsInPrecision(secondLine.LineParam.Angle, double_)) && (drawObject4 is not LineTool || drawObject4.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)drawObject4).LineParam.Angle.EqualsInPrecision(secondLine.LineParam.Angle, double_));
        }

        private bool Method9(List<CAMShapeTool> list_2, LineTool firstLine, List<CAMShapeTool> secondCamShapes, LineTool secondLine, ref UnitPoint firstUnitPoint)
        {
            List<CAMShapeTool> list_4 = [.. list_2.Where(camshapeTool_3 => camshapeTool_3 != camshapeTool_0)];
            if (!Method16(list_4, firstLine, secondCamShapes, secondLine, ref firstUnitPoint))
            {
                return false;
            }
            List<IDrawObject> list_5 = [];
            List<IDrawObject> list_6 = [];
            list_2.ForEach(camshapeTool_0 =>
            {
                list_5.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            secondCamShapes.ForEach(camshapeTool_0 =>
            {
                list_6.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            List<IDrawObject> list = [];
            List<IDrawObject> list2 = [];
            List<IDrawObject> list3 = [];
            List<IDrawObject> list4 = [];
            list2.Add(firstLine);
            list4.Add(secondLine);
            for (int num = 0; num < list_5.Count; num++)
            {
                if (list_5[num] is not LineTool lineTool || !Method11(lineTool))
                {
                    continue;
                }
                for (int num2 = 0; num2 < list_6.Count; num2++)
                {
                    if (list_6[num2] is not LineTool line || !Method11(line) || !CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(line, lineTool))
                    {
                        continue;
                    }
                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool.LineParam, line.LineParam);
                    if (lineOverLapType == CommonEnums.LineOverLapType.NoOverlap || !Method10(list_2, lineTool, secondCamShapes, line))
                    {
                        continue;
                    }
                    if (lineOverLapType == CommonEnums.LineOverLapType.PartialOverlap)
                    {
                    }
                    if (line.LineParam.Length > lineTool.LineParam.Length)
                    {
                        list3.Add(line);
                        list2.Add(lineTool);
                        continue;
                    }
                    list4.Add(line);
                    if (lineTool.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                    {
                        list.Add(lineTool);
                    }
                }
            }
            List<IDrawObject> list5 = [.. list_5];
            for (int num3 = 0; num3 < list.Count; num3++)
            {
                int num4 = list5.IndexOf(list[num3]);
                if (num4 != -1)
                {
                    int index = (num4 == 0) ? (list5.Count - 1) : (num4 - 1);
                    int index2 = (num4 != list5.Count - 1) ? (num4 + 1) : 0;
                    IDrawObject drawObject = list5[index];
                    IDrawObject drawObject2 = list5[index2];
                    list5.RemoveAt(num4);
                    if (drawObject.ShapeParam.IsGenerated)
                    {
                        _ = list5.Remove(drawObject);
                    }
                    if (drawObject2.ShapeParam.IsGenerated)
                    {
                        _ = list5.Remove(drawObject2);
                    }
                }
            }
            for (int num5 = 0; num5 < list2.Count; num5++)
            {
                int num6 = list5.IndexOf(list2[num5]);
                if (num6 != -1)
                {
                    int index3 = (num6 == 0) ? (list5.Count - 1) : (num6 - 1);
                    int index4 = (num6 != list5.Count - 1) ? (num6 + 1) : 0;
                    IDrawObject drawObject3 = list5[index3];
                    IDrawObject drawObject4 = list5[index4];
                    list5.RemoveAt(num6);
                    if (drawObject3.ShapeParam.IsGenerated)
                    {
                        _ = list5.Remove(drawObject3);
                    }
                    if (drawObject4.ShapeParam.IsGenerated)
                    {
                        _ = list5.Remove(drawObject4);
                    }
                }
            }
            List<IDrawObject> list6 = [.. list_6];
            for (int num7 = 0; num7 < list3.Count; num7++)
            {
                int num8 = list6.IndexOf(list3[num7]);
                if (num8 != -1)
                {
                    int index5 = (num8 == 0) ? (list6.Count - 1) : (num8 - 1);
                    int index6 = (num8 != list6.Count - 1) ? (num8 + 1) : 0;
                    IDrawObject drawObject5 = list6[index5];
                    IDrawObject drawObject6 = list6[index6];
                    list6.RemoveAt(num8);
                    if (drawObject5.ShapeParam.IsGenerated)
                    {
                        _ = list6.Remove(drawObject5);
                    }
                    if (drawObject6.ShapeParam.IsGenerated)
                    {
                        _ = list6.Remove(drawObject6);
                    }
                }
            }
            for (int num9 = 0; num9 < list4.Count; num9++)
            {
                int num10 = list6.IndexOf(list4[num9]);
                if (num10 != -1)
                {
                    int index7 = (num10 == 0) ? (list6.Count - 1) : (num10 - 1);
                    int index8 = (num10 != list6.Count - 1) ? (num10 + 1) : 0;
                    IDrawObject drawObject7 = list6[index7];
                    IDrawObject drawObject8 = list6[index8];
                    list6.RemoveAt(num10);
                    if (drawObject7.ShapeParam.IsGenerated)
                    {
                        _ = list6.Remove(drawObject7);
                    }
                    if (drawObject8.ShapeParam.IsGenerated)
                    {
                        _ = list6.Remove(drawObject8);
                    }
                }
            }
            foreach (IDrawObject item in list5)
            {
                if (item.ShapeParam.IsGenerated)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = item.GetPolylinePoints(isAllPoints: false);
                UnitPoint[] array = polylinePoints;
                for (int num11 = 0; num11 < array.Length; num11++)
                {
                    Func<CAMShapeTool, bool>? func = null;
                    UnitPoint unitPoint_2 = array[num11];
                    func = camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint_2) && !camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(unitPoint_2, isAllPoints: true);
                    if (secondCamShapes.Any(func))
                    {
                        return false;
                    }
                }
            }
            foreach (IDrawObject item2 in list6)
            {
                if (item2.ShapeParam.IsGenerated)
                {
                    continue;
                }
                UnitPoint[] polylinePoints2 = item2.GetPolylinePoints(isAllPoints: false);
                UnitPoint[] unitPoints = polylinePoints2;
                for (int num12 = 0; num12 < unitPoints.Length; num12++)
                {
                    Func<CAMShapeTool, bool>? func2 = null;
                    UnitPoint unitPoint_3 = unitPoints[num12];
                    func2 = camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint_3) && !camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(unitPoint_3, isAllPoints: true);
                    if (list_2.Any(func2))
                    {
                        return false;
                    }
                }
            }
            CollisionStatus collisionStatus = IntersectionHelper.CheckIntersection(list5, list6);
            if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
            {
                return false;
            }
            List<CloseShapeTool> firstCloseShapes = [];
            list_2.ForEach(camshapeTool_0 =>
            {
                firstCloseShapes.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects);
            });
            List<CloseShapeTool> secondCloseShapes = [];
            secondCamShapes.ForEach(camshapeTool_0 =>
            {
                secondCloseShapes.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects);
            });
            List<List<IDrawObject>> source = [.. firstCloseShapes.Select(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)];
            if (source.Any(list7 => IntersectionHelper.CheckIntersection(list7, list_6).Intersection == CollisionStatus.IntersectionStatus.Intersection))
            {
                return false;
            }
            List<List<IDrawObject>> source2 = [.. secondCloseShapes.Select(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)];
            if (source2.Any(list7 => IntersectionHelper.CheckIntersection(list7, list_5).Intersection == CollisionStatus.IntersectionStatus.Intersection))
            {
                return false;
            }
            if (ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, secondCloseShapes))
            {
                return false;
            }
            list.ForEach(idrawObject_0 =>
            {
                idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
            });
            list2.ForEach(idrawObject_0 =>
            {
                idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
            });
            list3.ForEach(idrawObject_0 =>
            {
                idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
            });
            list4.ForEach(idrawObject_0 =>
            {
                idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
            });
            return true;
        }

        private static bool Method10(List<CAMShapeTool> firstCamShapes, LineTool firstLine, List<CAMShapeTool> secondCamShapes, LineTool secondLine)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
            double double_ = ConversionHelper.DegressToRadians((firstLine.LineParam.Angle % 180.0) + 90.0);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint, double_, CommonConstants.MMScan, roundToWhole: false);
            UnitPoint start = LineHelper.LineMidpointWhole(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            double_ = ConversionHelper.DegressToRadians((secondLine.LineParam.Angle % 180.0) + 90.0);
            UnitPoint unitPoint4 = HitUtil.LineEndpointFloating(start, double_, CommonConstants.MMScan, roundToWhole: false);
            CAMShapeTool? cAMShapeTool = firstCamShapes.FirstOrDefault(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Contains(firstLine));
            if (cAMShapeTool == null)
            {
                return false;
            }
            CAMShapeTool? cAMShapeTool2 = secondCamShapes.FirstOrDefault(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Contains(secondLine));
            return cAMShapeTool2 != null && cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint2) != cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint4);
        }

        private static bool Method11(IDrawObject drawObject)
        {
            CommonEnums.EOperationMode mode = drawObject.OperationMode.Mode;
            return mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore or CommonEnums.EOperationMode.Cutting;
        }

        private UnitPoint Method13(CAMShapeTool firstCamShape, LineTool firstLine, CAMShapeTool secondCamShape, LineTool secondLine, bool bool_3)
        {
            double toleranceValue = CurrentCanvas.ConfigurationSettings.ToleranceValue;
            if (bool_3)
            {
                UnitPoint unitPoint_0 = (from unitPoint13 in firstLine.LineParam.Points
                                         orderby unitPoint13.XWhole.RoundToThreePrecision(), unitPoint13.YWhole.RoundToThreePrecision()
                                         select unitPoint13).First();
                UnitPoint unitPoint_1 = (from unitPoint13 in secondLine.LineParam.Points
                                         orderby unitPoint13.XWhole.RoundToThreePrecision(), unitPoint13.YWhole.RoundToThreePrecision()
                                         select unitPoint13).First();
                List<IDrawObject> list = [.. firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                _ = list.Remove(firstLine);
                IDrawObject? drawObject = list.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_0, toleranceValue) || idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_0, toleranceValue));
                List<IDrawObject> list2 = [.. secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                _ = list2.Remove(secondLine);
                IDrawObject? drawObject2 = list2.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_1, toleranceValue) || idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_1, toleranceValue));
                if (!(drawObject ?? throw new UnreachableException("drawObject has no value.")).ShapeParam.IsGenerated && (drawObject2 ?? throw new UnreachableException("drawObject2 has no value.")).ShapeParam.IsGenerated && (drawObject2 is ArcTool || drawObject2 is CurveTool))
                {
                    ArcParameter? arcParameter = (drawObject2 is CurveTool curveTool) ? ArcHelper.ConvertCurveToArc(curveTool).ArcParam : (drawObject2.ShapeParam as ArcParameter);
                    UnitPoint unitPoint = secondLine.LineParam.Points.First(unitPoint13 => !unitPoint13.IsEqual(unitPoint_1));
                    double double_1 = LineHelper.LineAngle(unitPoint, unitPoint_1);
                    double double_2 = ConversionHelper.DegressToRadians(double_1);
                    UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_1, double_2, (arcParameter ?? throw new UnreachableException("arcParameter has no value.")).Radius, roundToWhole: false);
                    UnitPoint unitPoint3 = LineHelper.LinesIntersectPoint(unitPoint_1, unitPoint2, arcParameter.CenterPoint, arcParameter.ArcCenter, bool0: true, bool1: true);
                    if (((ArcTool)drawObject2).GetBoundingRect().ContainsIn4Precision(unitPoint3.XWhole, unitPoint3.YWhole))
                    {
                        unitPoint2 = unitPoint3;
                    }
                    return unitPoint_0 - unitPoint2;
                }
                if (drawObject.ShapeParam.IsGenerated && !(drawObject2 ?? throw new UnreachableException("drawObject2 has no value.")).ShapeParam.IsGenerated && (drawObject is ArcTool || drawObject is CurveTool))
                {
                    ArcParameter? arcParameter2 = (drawObject is CurveTool curveTool2) ? ArcHelper.ConvertCurveToArc(curveTool2).ArcParam : (drawObject.ShapeParam as ArcParameter);
                    UnitPoint unitPoint4 = firstLine.LineParam.Points.First(unitPoint13 => !unitPoint13.IsEqual(unitPoint_0));
                    double double_3 = LineHelper.LineAngle(unitPoint4, unitPoint_0);
                    double double_4 = ConversionHelper.DegressToRadians(double_3);
                    UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(unitPoint_0, double_4, (arcParameter2 ?? throw new UnreachableException("arcParameter2 has no value.")).Radius, roundToWhole: false);
                    UnitPoint unitPoint6 = LineHelper.LinesIntersectPoint(unitPoint_0, unitPoint5, arcParameter2.CenterPoint, arcParameter2.ArcCenter, bool0: true, bool1: true);
                    if (((ArcTool)drawObject).GetBoundingRect().ContainsIn4Precision(unitPoint6.XWhole, unitPoint6.YWhole))
                    {
                        unitPoint5 = unitPoint6;
                    }
                    return unitPoint5 - unitPoint_1;
                }
                return unitPoint_0 - unitPoint_1;
            }
            UnitPoint unitPoint_2 = (from unitPoint13 in firstLine.LineParam.Points
                                     orderby unitPoint13.XWhole.RoundToThreePrecision() descending, unitPoint13.YWhole.RoundToThreePrecision() descending
                                     select unitPoint13).First();
            UnitPoint unitPoint_3 = (from unitPoint13 in secondLine.LineParam.Points
                                     orderby unitPoint13.XWhole.RoundToThreePrecision() descending, unitPoint13.YWhole.RoundToThreePrecision() descending
                                     select unitPoint13).First();
            List<IDrawObject> list3 = [.. firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            _ = list3.Remove(firstLine);
            IDrawObject? drawObject3 = list3.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_2, toleranceValue) || idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_2, toleranceValue));
            List<IDrawObject> list4 = [.. secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            _ = list4.Remove(secondLine);
            IDrawObject? drawObject4 = list4.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_3, toleranceValue) || idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_3, toleranceValue));
            if (!(drawObject3 ?? throw new UnreachableException("drawObject3 has no value.")).ShapeParam.IsGenerated && (drawObject4 ?? throw new UnreachableException("drawObject4 has no value.")).ShapeParam.IsGenerated && (drawObject4 is ArcTool || drawObject4 is CurveTool))
            {
                ArcParameter? arcParameter3 = (drawObject4 is CurveTool curveTool3) ? ArcHelper.ConvertCurveToArc(curveTool3).ArcParam : (drawObject4.ShapeParam as ArcParameter);
                UnitPoint unitPoint7 = secondLine.LineParam.Points.First(unitPoint13 => !unitPoint13.IsEqual(unitPoint_3));
                double double_5 = LineHelper.LineAngle(unitPoint7, unitPoint_3);
                double double_6 = ConversionHelper.DegressToRadians(double_5);
                UnitPoint unitPoint8 = HitUtil.LineEndpointFloating(unitPoint_3, double_6, (arcParameter3 ?? throw new UnreachableException("arcParameter3 has no value.")).Radius, roundToWhole: false);
                UnitPoint unitPoint9 = LineHelper.LinesIntersectPoint(unitPoint_3, unitPoint8, arcParameter3.CenterPoint, arcParameter3.ArcCenter, bool0: true, bool1: true);
                if (((drawObject4 is CurveTool curveTool4) ? curveTool4.GetBoundingRect() : ((ArcTool)drawObject4).GetBoundingRect()).ContainsIn4Precision(unitPoint9.XWhole, unitPoint9.YWhole))
                {
                    unitPoint8 = unitPoint9;
                }
                return unitPoint_2 - unitPoint8;
            }
            if (drawObject3.ShapeParam.IsGenerated && !(drawObject4 ?? throw new UnreachableException("drawObject4 has no value.")).ShapeParam.IsGenerated && (drawObject3 is ArcTool || drawObject3 is CurveTool))
            {
                ArcParameter? arcParameter4 = (drawObject3 is CurveTool curveTool5) ? ArcHelper.ConvertCurveToArc(curveTool5).ArcParam : (drawObject3.ShapeParam as ArcParameter);
                UnitPoint unitPoint10 = firstLine.LineParam.Points.First(unitPoint13 => !unitPoint13.IsEqual(unitPoint_2));
                double double_7 = LineHelper.LineAngle(unitPoint10, unitPoint_2);
                double double_8 = ConversionHelper.DegressToRadians(double_7);
                UnitPoint unitPoint11 = HitUtil.LineEndpointFloating(unitPoint_2, double_8, (arcParameter4 ?? throw new UnreachableException("arcParameter4 has no value.")).Radius, roundToWhole: false);
                UnitPoint unitPoint12 = LineHelper.LinesIntersectPoint(unitPoint_2, unitPoint11, arcParameter4.CenterPoint, arcParameter4.ArcCenter, bool0: true, bool1: true);
                if (((drawObject3 is CurveTool curveTool6) ? curveTool6.GetBoundingRect() : ((ArcTool)drawObject3).GetBoundingRect()).ContainsIn4Precision(unitPoint12.XWhole, unitPoint12.YWhole))
                {
                    unitPoint11 = unitPoint12;
                }
                return unitPoint11 - unitPoint_3;
            }
            return unitPoint_2 - unitPoint_3;
        }

        private static bool Method14(LineTool line, UnitPoint secondUnitPoint)
        {
            UnitPoint unitPoint = (from unitPoint3 in line.LineParam.Points
                                   orderby unitPoint3.XWhole.RoundToThreePrecision(), unitPoint3.YWhole.RoundToThreePrecision()
                                   select unitPoint3).First();
            UnitPoint firstUnitPoint = (from unitPoint3 in line.LineParam.Points
                                        orderby unitPoint3.XWhole.RoundToThreePrecision() descending, unitPoint3.YWhole.RoundToThreePrecision() descending
                                        select unitPoint3).First();
            return PointHelper.Distance(unitPoint, secondUnitPoint).LessThanInPrecision(PointHelper.Distance(firstUnitPoint, secondUnitPoint), 2);
        }

        private static bool Method16(List<CAMShapeTool> firstCamShapes, LineTool firstLine, List<CAMShapeTool> secondCamShapes, LineTool secondLine, ref UnitPoint firstUnitPoint)
        {
            List<IDrawObject> list_4 = [];
            List<IDrawObject> list_5 = [];
            firstCamShapes.ForEach(camshapeTool_0 =>
            {
                list_4.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            secondCamShapes.ForEach(camshapeTool_0 =>
            {
                list_5.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            List<IDrawObject> list = [.. list_4];
            _ = list.Remove(firstLine);
            List<IDrawObject> list2 = [.. list_5];
            _ = list2.Remove(secondLine);
            CollisionStatus collisionStatus = Method17(firstCamShapes, secondCamShapes);
            if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.Intersection)
            {
                return true;
            }
            UnitPoint unitPoint = new(0.0, 0.0);
            bool result = true;
            UnitPoint unitPoint_3 = default;
            for (int num = 0; num < list.Count; num++)
            {
                IDrawObject idrawObject_ = list[num];
                for (int index = 0; index < list2.Count; index++)
                {
                    IDrawObject drawObject = list2[index];
                    CollisionStatus? edgeCollision = IntersectionHelper.CheckIntersection(idrawObject_, drawObject);
                    if (edgeCollision?.Intersection != CollisionStatus.IntersectionStatus.Intersection)
                    {
                        continue;
                    }
                    result = false;
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
                    UnitPoint start = new(boundingRectangle.Left, boundingRectangle.Top);
                    double double_ = ConversionHelper.DegressToRadians(firstLine.LineParam.Angle);
                    UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(start, double_, CommonConstants.MMScan, roundToWhole: false);
                    UnitPoint unitPoint_2 = unitPoint3 - start;
                    unitPoint += unitPoint_2;
                    secondCamShapes.ForEach(camshapeTool_0 =>
                    {
                        camshapeTool_0.MoveShape(unitPoint_2);
                        camshapeTool_0.UpdateMeasurementsAndLocation();
                    });
                    if (LineHelper.IsLinesOverlapping(firstLine.LineParam, secondLine.LineParam) != CommonEnums.LineOverLapType.NoOverlap)
                    {
                        num = -1;
                        index = -1;
                        result = true;
                        continue;
                    }
                    ref UnitPoint reference = ref unitPoint_3;
                    reference = new UnitPoint(0.0 - unitPoint.XWhole, 0.0 - unitPoint.YWhole);
                    secondCamShapes.ForEach(camshapeTool_0 =>
                    {
                        camshapeTool_0.MoveShape(unitPoint_3);
                        camshapeTool_0.UpdateMeasurementsAndLocation();
                    });
                    return false;
                }
            }
            firstUnitPoint = unitPoint;
            return result;
        }

        private static CollisionStatus Method17(List<CAMShapeTool> firstCamShapes, List<CAMShapeTool> secondCamShapes)
        {
            List<IDrawObject> list_4 = [];
            List<IDrawObject> list_5 = [];
            firstCamShapes.ForEach(camshapeTool_0 =>
            {
                list_4.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            secondCamShapes.ForEach(camshapeTool_0 =>
            {
                list_5.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            for (int num = 0; num < firstCamShapes.Count; num++)
            {
                CAMShapeTool cAMShapeTool = firstCamShapes[num];
                for (int num2 = 0; num2 < secondCamShapes.Count; num2++)
                {
                    CAMShapeTool cAMShapeTool2 = secondCamShapes[num2];
                    UnitPoint centerOfGravityPoint = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint;
                    if (!cAMShapeTool.IsIntersectWith(cAMShapeTool2))
                    {
                        continue;
                    }
                    if (!cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(centerOfGravityPoint) || !cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(centerOfGravityPoint))
                    {
                        List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        List<IDrawObject> drawingObjects2 = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        for (int num3 = 0; num3 < drawingObjects2.Count; num3++)
                        {
                            IDrawObject drawObject = drawingObjects2[num3];
                            if (!drawObject.ShapeParam.IsGenerated)
                            {
                                UnitPoint[] points = drawObject.ShapeParam.Points;
                                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(points.First()) && !drawingObjects.Any(idrawObject_0 => Method18(idrawObject_0, points.First())))
                                {
                                    return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                                }
                                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(points.Last()) && !drawingObjects.Any(idrawObject_0 => Method18(idrawObject_0, points.Last())))
                                {
                                    return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                                }
                            }
                        }
                        continue;
                    }
                    return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                }
            }
            return new CollisionStatus(CollisionStatus.IntersectionStatus.NoIntersection);
        }

        private static bool Method18(IDrawObject drawObject, UnitPoint unitPoint)
        {
            double num = 0.001;
            return drawObject.ObjectType switch
            {
                CommonEnums.EShape.Curve => ArcHelper.IsPointOnCurve(drawObject.ShapeParam as CurveParameter, unitPoint, num),
                CommonEnums.EShape.Line => LineHelper.IsFloatingPointInLine(drawObject.ShapeParam as LineParameter, unitPoint, num),
                CommonEnums.EShape.Arc => ArcHelper.IsPointOnArc(drawObject.ShapeParam as ArcParameter, unitPoint, num),
                CommonEnums.EShape.Circle
                    or CommonEnums.EShape.Rectangle
                    or CommonEnums.EShape.Ellipse
                    or CommonEnums.EShape.PolyLine
                    or CommonEnums.EShape.Polygon
                    or CommonEnums.EShape.Text
                    or CommonEnums.EShape.ClosedShape
                    or CommonEnums.EShape.LeadInLeadOut
                    or CommonEnums.EShape.CAMShape
                    or CommonEnums.EShape.CuttingTool
                    or CommonEnums.EShape.Arc2
                    or CommonEnums.EShape.Arc3
                    or CommonEnums.EShape.BezierCurve
                    or CommonEnums.EShape.PolyBezierCurve
                    or CommonEnums.EShape.Remnant
                    or CommonEnums.EShape.Dimension
                    or CommonEnums.EShape.Insert
                    or CommonEnums.EShape.Spline
                    or CommonEnums.EShape.MText
                    or CommonEnums.EShape.RectangleUsingHeightWidth
                    or CommonEnums.EShape.RectangleUsingStartPointEndPoint
                    or CommonEnums.EShape.LineUsingInputDialog
                    or CommonEnums.EShape.CircleUsingInputDialog
                    or CommonEnums.EShape.PolygonUsingInputDialog
                    or CommonEnums.EShape.EllipseUsingInputDialog
                    or CommonEnums.EShape.ErrorTool
                    or CommonEnums.EShape.Point
                    or CommonEnums.EShape.Oval
                    or CommonEnums.EShape.RadiusSlot
                    or CommonEnums.EShape.CommonCutGuide
                    or CommonEnums.EShape.CommonCutLeadGuide
                    or CommonEnums.EShape.CommonCutLeadDirectionGuide
                    or CommonEnums.EShape.JoinTool
                    or CommonEnums.EShape.Square
                    or CommonEnums.EShape.EquilateralTriangle
                    or CommonEnums.EShape.Triangle
                    or CommonEnums.EShape.IrregularShape
                    or CommonEnums.EShape.Image
                    or CommonEnums.EShape.TextMark => false,
                _ => false,
            };
        }

        private static void Method19(List<CAMShapeTool> camShapes)
        {
            List<LineTool> list_3 = [];
            camShapes.ForEach(camshapeTool_0 =>
            {
                List<LineTool> collection = [.. camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line && Method11(idrawObject_0)).Cast<LineTool>()];
                list_3.AddRange(collection);
            });
            list_3 = [.. list_3.OrderByDescending(lineTool_3 => lineTool_3.LineParam.Length)];
            list_3.ForEach(lineTool_3 =>
            {
                lineTool_3.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
            });
            List<IDrawObject> list = [];
            int num;
            for (num = 0; num < list_3.Count; num++)
            {
                LineTool lineTool = list_3[num];
                List<LineTool> list_4 = [.. list_3.Skip(num + 1)];
                List<LineTool> list2 = Method20(lineTool, list_4);
                if (list2.Count == 0)
                {
                    list.Add(lineTool);
                    list_3.RemoveAt(num);
                    num--;
                }
                else
                {
                    list2.ForEach(lineTool_0 =>
                    {
                        _ = list_4.Remove(lineTool_0);
                    });
                    List<LineTool> list3 = [.. list2];
                    List<LineTool> list4 = [lineTool];
                    List<LineTool> list5 = list4;
                    while (true)
                    {
                        bool flag = false;
                        bool flag2 = false;
                        List<LineTool> list6 = [];
                        List<LineTool> list7 = [];
                        for (int num2 = 0; num2 < list2.Count; num2++)
                        {
                            LineTool lineTool2 = list2[num2];
                            _ = list_4.Remove(lineTool2);
                            List<LineTool> list8 = Method20(lineTool2, list_4);
                            if (!flag2)
                            {
                                flag2 = list8.Count > 0;
                            }
                            if (!flag2)
                            {
                                continue;
                            }
                            list8.ForEach(lineTool_0 =>
                            {
                                _ = list_4.Remove(lineTool_0);
                            });
                            list5.AddRange(list8);
                            list7.AddRange(list8);
                            for (int num3 = 0; num3 < list8.Count; num3++)
                            {
                                LineTool lineTool3 = list8[num3];
                                _ = list_4.Remove(lineTool3);
                                List<LineTool> list9 = Method20(lineTool3, list_4);
                                if (!flag)
                                {
                                    flag = list9.Count > 0;
                                }
                                list3.AddRange(list9);
                                list6.AddRange(list9);
                            }
                        }
                        if (!flag)
                        {
                            break;
                        }
                        list2 = list6;
                    }
                    double num4 = list5.Sum(lineTool_3 => lineTool_3.LineParam.Length);
                    double num5 = list3.Sum(lineTool_3 => lineTool_3.LineParam.Length);
                    List<LineTool> list10;
                    List<LineTool> list11;
                    if (num5 > num4)
                    {
                        list10 = list3;
                        list11 = list5;
                    }
                    else
                    {
                        list10 = list5;
                        list11 = list3;
                    }
                    list10.ForEach(lineTool_0 =>
                    {
                        _ = list_3.Remove(lineTool_0);
                        lineTool_0.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                        CAMShapeTool cAMShapeTool = camShapes.First(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0 == lineTool_0));
                        List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        int num6 = drawingObjects.IndexOf(lineTool_0);
                        int index = (num6 == 0) ? (drawingObjects.Count - 1) : (num6 - 1);
                        int index2 = (num6 != drawingObjects.Count - 1) ? (num6 + 1) : 0;
                        IDrawObject drawObject = drawingObjects[index];
                        if (drawObject.ShapeParam.IsGenerated && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            drawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                        }
                        IDrawObject drawObject2 = drawingObjects[index2];
                        if (drawObject2.ShapeParam.IsGenerated && drawObject2.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            drawObject2.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                        }
                    });
                    list11.ForEach(lineTool_0 =>
                    {
                        _ = list_3.Remove(lineTool_0);
                        lineTool_0.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
                        CAMShapeTool cAMShapeTool = camShapes.First(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(idrawObject_0 => idrawObject_0 == lineTool_0));
                        List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        int num6 = drawingObjects.IndexOf(lineTool_0);
                        int index = (num6 == 0) ? (drawingObjects.Count - 1) : (num6 - 1);
                        int index2 = (num6 != drawingObjects.Count - 1) ? (num6 + 1) : 0;
                        IDrawObject drawObject = drawingObjects[index];
                        if (drawObject.ShapeParam.IsGenerated && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            drawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
                        }
                        IDrawObject drawObject2 = drawingObjects[index2];
                        if (drawObject2.ShapeParam.IsGenerated && drawObject2.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            drawObject2.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
                        }
                    });
                    num--;
                }
            }
        }

        public static void ProcessCommoncutLinesByLengthForMoveLead(List<CAMShapeTool> camShapes)
        {
            ArgumentNullException.ThrowIfNull(camShapes);
            Method19(camShapes);
        }

        private static List<LineTool> Method20(LineTool line, List<LineTool> lines)
        {
            List<LineTool> list = [];
            for (int i = 0; i < lines.Count; i++)
            {
                LineTool lineTool = lines[i];
                CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(line.LineParam, lineTool.LineParam);
                if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
                {
                    list.Add(lineTool);
                }
            }
            return list;
        }

        public static void PrepeareShapeForToolPathGeneration(IReadOnlyList<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> list = [.. camShapes];
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list[i];
                if (cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                {
                    int commoncutGroupId = cAMShapeTool.CommoncutGroupId;
                    List<CAMShapeTool> commonCutGroup = [.. list.Where(camShape => camShape.CommoncutGroupId == commoncutGroupId)];
                    list = [.. list.Except(commonCutGroup)];
                    Method19(commonCutGroup);
                }
            }
        }

        private void ShowCommonCutFailure(string messageKey)
        {
            _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage(messageKey),
                CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxIcon.Information);
        }

        internal async Task ExplodeSelectedCommoncutShapesAsync()
        {
            CamCanvas canvas = (CamCanvas)CurrentCanvas;
            List<CAMShapeTool> selectedParts = [.. canvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().Where(shape => shape.IsSelected)];
            if (selectedParts.Count == 0)
            {
                await canvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"),
                    CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error).ConfigureAwait(true);
                return;
            }
            List<CAMShapeTool> groupedParts = [.. selectedParts.Where(shape => shape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)];
            if (groupedParts.Count == 0)
            {
                await canvas.ShowCommandMessage(CommonFunction.GetUIMessage("SHAPES_ARE_ALREADY_EXPLODED"),
                    CommonFunction.GetUIMessage("Explode"), MessageBoxIcon.Error).ConfigureAwait(true);
                if (canvas.CurrentCommand == this)
                {
                    canvas.DataModel.RemoveSelectedObjects();
                }

                return;
            }

            MessageBoxResult answer = await canvas.ShowCommandDialog(CommonFunction.GetUIMessage("COMMONCUT_EXPLODE_CONFIRMATION_MESSAGE"),
                CommonFunction.GetUIMessage("COMMONCUT_EXPLODE"), MessageBoxButtons.YesNo, MessageBoxIcon.Question).ConfigureAwait(true);
            if (answer != MessageBoxResult.Yes || canvas.CurrentCommand != this)
            {
                return;
            }

            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (IGrouping<int, CAMShapeTool> group in groupedParts.GroupBy(part => part.CommoncutGroupId))
            {
                foreach (CAMShapeTool part in group)
                {
                    CloseShapeTool contour = part.CAMShapeParam.RequireClosedShapeOuterLayer();
                    List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
                    List<IDrawObject> shared = [.. edges.Where(edge => edge.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider)];
                    List<IDrawObject> skipped = [.. edges.Where(edge => edge.OperationMode.Mode == CommonEnums.EOperationMode.CommoncutIgnore)];
                    canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoCommonCut(new UnitPoint(0, 0), [part], shared, skipped,
                        group.Key, CommonConstants.DefaultCommonCutGroupId));
                    canvas.ToolPath.DeleteAllLeadsOfCamShape(part);
                    part.CommoncutGroupId = CommonConstants.DefaultCommonCutGroupId;
                    foreach (IDrawObject edge in shared.Concat(skipped))
                    {
                        edge.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    }

                    List<IDrawObject> previousEdges = edges.CloneWithSameId();
                    GeneratedCurveAddRemoveHelper.AddGeneratedCurves(part, canvas.ConfigurationSettings.CuttingOffset);
                    canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(part.UniqueID, contour.Id, previousEdges));
                }
            }
            canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            canvas.DataModel.RemoveSelectedObjects();
        }

        public static void UpdateCommonCutGroupID(IReadOnlyList<CAMShapeTool> camShapes)
        {
            List<int> list = [.. from int_0 in camShapes.Select(camShape => camShape.CommoncutGroupId).Distinct()
                              where int_0 != CommonConstants.DefaultCommonCutGroupId
                              select int_0];
            Dictionary<int, int> dictionary = [];
            for (int num = 0; num < list.Count; num++)
            {
                dictionary.Add(list[num], ApplicationExtensions.GetNextBaseIndex());
            }
            ArgumentNullException.ThrowIfNull(camShapes);
            for (int index = 0; index < camShapes.Count; index++)
            {
                if (camShapes[index].CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                {
                    camShapes[index].CommoncutGroupId = dictionary[camShapes[index].CommoncutGroupId];
                }
            }
        }

        public static List<CAMShapeTool> FindCommonCutShapes(IReadOnlyList<CAMShapeTool> camShapes, int commoncutGroupId)
        {
            return commoncutGroupId <= CommonConstants.DefaultCommonCutGroupId
                ? []
                : [.. camShapes.Where((CAMShapeTool camShape) => camShape.CommoncutGroupId == commoncutGroupId)];
        }
    }
}
