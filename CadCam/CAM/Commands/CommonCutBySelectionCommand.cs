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

        private CommonCutCombination? commonCutCombination;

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
            if (!IsOnSelectedPart(mousePoint) && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                camshapeTool_2 = FindPartAt(mousePoint);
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
            else if (!IsOnGuide(mousePoint))
            {
                RestartSelection();
            }
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                commonCutCombination = CommonCutGuideHelper.GetCommonCutGuide(CurrentCanvas, mousePoint);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType != CommandEnums.CommandSenderType.MouseUp || commonCutCombination == null)
            {
                return;
            }
            camshapeTool_1 = commonCutCombination.SelectedCamShape;
            lineTool_2 = commonCutCombination.SelectedLine;
            camshapeTool_0 = commonCutCombination.DestinationCamShape;
            lineTool_1 = commonCutCombination.DestinationLine;
            if (camshapeTool_1 == null || lineTool_2 == null || camshapeTool_0 == null || lineTool_1 == null)
            {
                return;
            }
            _ = ((CamCanvas)CurrentCanvas).ToolPath;
            if (!IsOnGuide(mousePoint) || !RemoveCommonCutLeads(camshapeTool_0, camshapeTool_1))
            {
                return;
            }
            if (!AreMicroJointsCompatible(camshapeTool_0, camshapeTool_1, lineTool_1, lineTool_2))
            {
                ShowCommonCutFailure("COMMONCUT_FAIL_HAS_MICROJOINT");
                return;
            }
            bool flag = IsLineStart(lineTool_1, LineHelper.LineMidpoint(lineTool_2.LineParam.StartPoint, lineTool_2.LineParam.EndPoint));
            bool flag2;
            if (!(flag2 = ApplyCommonCut(CurrentCanvas, camshapeTool_0, lineTool_1, camshapeTool_1, lineTool_2, flag, bool_4: false)))
            {
                flag2 = ApplyCommonCut(CurrentCanvas, camshapeTool_0, lineTool_1, camshapeTool_1, lineTool_2, !flag, bool_4: true);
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
            RestartSelection();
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

        private bool IsOnSelectedPart(UnitPoint unitPoint)
        {
            return camshapeTool_2 != null && camshapeTool_2.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(unitPoint);
        }

        private CAMShapeTool? FindPartAt(UnitPoint unitPoint)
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

        private void RestartSelection()
        {
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            camshapeTool_2 = null;
            camshapeTool_0 = null;
            camshapeTool_1 = null;
            lineTool_1 = null;
            lineTool_2 = null;
            commonCutCombination = null;
            GuideTool.RemoveGuideFromCanvas(CurrentCanvas, CommonEnums.EShape.CommonCutGuide);
            CommonCutGuideHelper.SetArrowCursor(CurrentCanvas);
            list_0.Clear();
            list_1.Clear();
        }

        private bool IsOnGuide(UnitPoint unitPoint)
        {
            if (!CurrentCanvas.DataModel.TemporaryLayer.GuideObjects.Exists(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.CommonCutGuide))
            {
                return false;
            }
            GuideTool? guideTool_ = CurrentCanvas.DataModel.TemporaryLayer.GuideObjects.FirstOrDefault(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.CommonCutGuide) as GuideTool;
            return CommonCutGuideHelper.IsMousePointInArrowRange(guideTool_, unitPoint);
        }

        private bool ApplyCommonCut(CommonCanvas commonCanvas, CAMShapeTool firstCamShape, LineTool firstLine, CAMShapeTool secondCamShape, LineTool secondLine, bool bool_3, bool bool_4)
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
            UnitPoint otherUnitPoint = unitPoint;
            _ = secondLine.LineParam.StartPoint;
            _ = secondLine.LineParam.EndPoint;
            _ = firstLine.LineParam.StartPoint;
            _ = firstLine.LineParam.EndPoint;
            _ = commonCanvas.MCoOrdinateSystem.GetHitWidth();
            _ = secondCamShape.Clone();
            _ = firstLine.LineParam.Length;
            _ = secondLine.LineParam.Length;
            UnitPoint offSet = ComputeAlignmentOffset(firstCamShape, firstLine, secondCamShape, secondLine, bool_3);
            secondCamShape.Move(offSet);
            otherUnitPoint += offSet;
            secondLine.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
            firstLine.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
            secondCamShape.UpdateMeasurementsAndLocation();
            List<CAMShapeTool> firstCamShapes = [.. commonCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()];
            List<CAMShapeTool> camShapes = [firstCamShape];
            if (firstCamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                camShapes.AddRange([.. firstCamShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == firstCamShape.CommoncutGroupId && cAMShapeTool != firstCamShape)]);
            }
            _ = firstCamShapes.RemoveAll(cAMShapeTool => camShapes.Any(cAMShapeTool2 => cAMShapeTool2 == cAMShapeTool));
            List<CAMShapeTool> otherCamShapes = [secondCamShape];
            if (secondCamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                otherCamShapes.AddRange([.. firstCamShapes.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == secondCamShape.CommoncutGroupId && cAMShapeTool != secondCamShape)]);
                otherCamShapes.Skip(1).ToList().ForEach(cAMShapeTool =>
                {
                    cAMShapeTool.Move(otherUnitPoint);
                    cAMShapeTool.UpdateMeasurementsAndLocation();
                });
            }
            _ = firstCamShapes.RemoveAll(cAMShapeTool => otherCamShapes.Any(cAMShapeTool2 => cAMShapeTool2 == cAMShapeTool));
            _ = camShapes.RemoveAll(cAMShapeTool => otherCamShapes.Any(cAMShapeTool2 => cAMShapeTool2 == cAMShapeTool));
            commonCanvas.DoInvalidate();
            UnitPoint firstUnitPoint = UnitPoint.Empty;
            if (!AlignPartGroups(camShapes, firstLine, otherCamShapes, secondLine, ref firstUnitPoint))
            {
                AlignToLine(otherCamShapes, firstLine, secondLine, mode, mode2, firstUnitPoint, otherUnitPoint);
                if (bool_4)
                {
                    ShowCommonCutFailure("COMMONCUT_FAIL_ON_SELECTED_EDGES");
                }
                return false;
            }
            if (AnyPartsShared(firstCamShapes, otherCamShapes))
            {
                AlignToLine(otherCamShapes, firstLine, secondLine, mode, mode2, firstUnitPoint, otherUnitPoint);
                if (bool_4)
                {
                    ShowCommonCutFailure("COMMONCUT_FAIL_INTERSECTION_WITH_OTHERS");
                }
                return false;
            }
            List<CAMShapeTool> otherFirstCamShapes = [];
            foreach (IDrawObject informerDrawingObject in commonCanvas.DataModel.InformerDrawingObjects)
            {
                if (informerDrawingObject is UsedPortionTool)
                {
                    otherFirstCamShapes.Add((CAMShapeTool)informerDrawingObject.Clone());
                }
            }
            if (AnyPartsShared(otherFirstCamShapes, otherCamShapes))
            {
                AlignToLine(otherCamShapes, firstLine, secondLine, mode, mode2, firstUnitPoint, otherUnitPoint);
                if (bool_4)
                {
                    ShowCommonCutFailure("SHAPE_OUT_OF_SHEET_OR_INTERSECT_WITH");
                }
                return false;
            }
            if (firstUnitPoint != UnitPoint.Empty)
            {
                otherUnitPoint += firstUnitPoint;
            }
            if (firstCamShape.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)
            {
                firstCamShape.CommoncutGroupId = ApplicationExtensions.GetNextBaseIndex();
            }
            int commoncutGroupId = secondCamShape.CommoncutGroupId;
            secondCamShape.CommoncutGroupId = firstCamShape.CommoncutGroupId;
            otherCamShapes.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.CommoncutGroupId = secondCamShape.CommoncutGroupId;
            });
            List<CAMShapeTool> thirdCamShapes = [.. camShapes, .. otherCamShapes];
            MarkOverlappingLines(thirdCamShapes);
            CurrentCanvas.DataModel.CommonCutObjects(otherUnitPoint, otherCamShapes, this.list_0, this.list_1, commoncutGroupId, secondCamShape.CommoncutGroupId);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            return true;
        }

        private static void AlignToLine(List<CAMShapeTool> camShapes, LineTool firstLine, LineTool secondLine, CommonEnums.EOperationMode firstMode, CommonEnums.EOperationMode secondMode, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            if (firstUnitPoint != UnitPoint.Empty)
            {
                UnitPoint offSet = default;
                ref UnitPoint reference = ref offSet;
                reference = new UnitPoint(0.0 - firstUnitPoint.XWhole, 0.0 - firstUnitPoint.YWhole);
                camShapes.ForEach(camshapeTool_0 =>
                {
                    camshapeTool_0.Move(offSet);
                    camshapeTool_0.UpdateMeasurementsAndLocation();
                });
            }
            UnitPoint unitPoint = default;
            ref UnitPoint reference2 = ref unitPoint;
            reference2 = new UnitPoint(0.0 - secondUnitPoint.XWhole, 0.0 - secondUnitPoint.YWhole);
            camShapes.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.Move(unitPoint);
                camshapeTool_0.UpdateMeasurementsAndLocation();
            });
            secondLine.OperationMode.Mode = firstMode;
            firstLine.OperationMode.Mode = secondMode;
        }

        private static bool AnyPartsShared(List<CAMShapeTool> firstCamShapes, List<CAMShapeTool> secondCamShapes)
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

        private bool RemoveCommonCutLeads(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape)
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            ToolPath toolPath = wPFCamCanvas.ToolPath;
            List<CAMShapeTool> source = [.. wPFCamCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()];
            List<CAMShapeTool> list = [firstCamShape];
            List<CAMShapeTool> camShapes = list;
            if (firstCamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                camShapes.AddRange([.. source.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == firstCamShape.CommoncutGroupId)]);
            }
            List<CAMShapeTool> otherCamShapes = [secondCamShape];
            List<CAMShapeTool> thirdCamShapes = otherCamShapes;
            if (secondCamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
            {
                thirdCamShapes.AddRange([.. source.Where(cAMShapeTool => cAMShapeTool.CommoncutGroupId == secondCamShape.CommoncutGroupId)]);
            }
            if (!camShapes.Any(cAMShapeTool => toolPath.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()) != -1) && !thirdCamShapes.Any(cAMShapeTool => toolPath.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()) != -1))
            {
                if (CommonCutLeadPatternSelectionHelper.IsPatternExist(thirdCamShapes))
                {
                    ShowCommonCutFailure("COMMONCUT_FAIL_HAS_PATTERN");
                    return false;
                }
                if (CommonCutLeadPatternSelectionHelper.IsPatternExist(camShapes))
                {
                    ShowCommonCutFailure("COMMONCUT_FAIL_HAS_PATTERN");
                    return false;
                }
                if (!camShapes.Any(BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut) && !thirdCamShapes.Any(BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut))
                {
                    return true;
                }
                ShowCommonCutFailure("COMMONCUT_FAIL_HAS_BEVEL");
                return false;
            }
            ShowCommonCutFailure("COMMONCUT_FAIL_LEAD_ALREADY_EXISTS");
            return false;
        }

        private static bool AreMicroJointsCompatible(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, LineTool firstLine, LineTool secondLine)
        {
            if (!LeadHelper.HasMicroJoint(firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()) && !LeadHelper.HasMicroJoint(secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()))
            {
                return true;
            }
            double double_ = 0.5;
            IDrawObject? drawObject = ShapeHelper.GetPreviousNonLoopShape(firstLine, firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(firstLine, firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(secondLine, secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            IDrawObject? otherNextNonLoopShape = ShapeHelper.GetNextNonLoopShape(secondLine, secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            return (drawObject is not LineTool || drawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)drawObject).LineParam.Angle.EqualsInPrecision(firstLine.LineParam.Angle, double_)) && (nextNonLoopShape is not LineTool || nextNonLoopShape.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)nextNonLoopShape).LineParam.Angle.EqualsInPrecision(firstLine.LineParam.Angle, double_)) && (previousNonLoopShape is not LineTool || previousNonLoopShape.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)previousNonLoopShape).LineParam.Angle.EqualsInPrecision(secondLine.LineParam.Angle, double_)) && (otherNextNonLoopShape is not LineTool || otherNextNonLoopShape.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)otherNextNonLoopShape).LineParam.Angle.EqualsInPrecision(secondLine.LineParam.Angle, double_));
        }

        private bool AlignPartGroups(List<CAMShapeTool> firstCamShapes, LineTool firstLine, List<CAMShapeTool> secondCamShapes, LineTool secondLine, ref UnitPoint firstUnitPoint)
        {
            List<CAMShapeTool> camShapes = [.. firstCamShapes.Where(camshapeTool_3 => camshapeTool_3 != camshapeTool_0)];
            if (!AlignWithoutCollision(camShapes, firstLine, secondCamShapes, secondLine, ref firstUnitPoint))
            {
                return false;
            }
            List<IDrawObject> drawingObjects = [];
            List<IDrawObject> otherDrawingObjects = [];
            firstCamShapes.ForEach(camshapeTool_0 =>
            {
                drawingObjects.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            secondCamShapes.ForEach(camshapeTool_0 =>
            {
                otherDrawingObjects.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            List<IDrawObject> list = [];
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> otherDrawObjects = [];
            List<IDrawObject> thirdDrawObjects = [];
            drawObjects.Add(firstLine);
            thirdDrawObjects.Add(secondLine);
            for (int num = 0; num < drawingObjects.Count; num++)
            {
                if (drawingObjects[num] is not LineTool lineTool || !IsCommonCutMode(lineTool))
                {
                    continue;
                }
                for (int num2 = 0; num2 < otherDrawingObjects.Count; num2++)
                {
                    if (otherDrawingObjects[num2] is not LineTool line || !IsCommonCutMode(line) || !CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(line, lineTool))
                    {
                        continue;
                    }
                    CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool.LineParam, line.LineParam);
                    if (lineOverLapType == CommonEnums.LineOverLapType.NoOverlap || !CanAlignByRotation(firstCamShapes, lineTool, secondCamShapes, line))
                    {
                        continue;
                    }
                    if (lineOverLapType == CommonEnums.LineOverLapType.PartialOverlap)
                    {
                    }
                    if (line.LineParam.Length > lineTool.LineParam.Length)
                    {
                        otherDrawObjects.Add(line);
                        drawObjects.Add(lineTool);
                        continue;
                    }
                    thirdDrawObjects.Add(line);
                    if (lineTool.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                    {
                        list.Add(lineTool);
                    }
                }
            }
            List<IDrawObject> fourthDrawObjects = [.. drawingObjects];
            for (int num3 = 0; num3 < list.Count; num3++)
            {
                int num4 = fourthDrawObjects.IndexOf(list[num3]);
                if (num4 != -1)
                {
                    int index = (num4 == 0) ? (fourthDrawObjects.Count - 1) : (num4 - 1);
                    int index2 = (num4 != fourthDrawObjects.Count - 1) ? (num4 + 1) : 0;
                    IDrawObject drawObject = fourthDrawObjects[index];
                    IDrawObject otherDrawObject = fourthDrawObjects[index2];
                    fourthDrawObjects.RemoveAt(num4);
                    if (drawObject.ShapeParam.IsGenerated)
                    {
                        _ = fourthDrawObjects.Remove(drawObject);
                    }
                    if (otherDrawObject.ShapeParam.IsGenerated)
                    {
                        _ = fourthDrawObjects.Remove(otherDrawObject);
                    }
                }
            }
            for (int num5 = 0; num5 < drawObjects.Count; num5++)
            {
                int num6 = fourthDrawObjects.IndexOf(drawObjects[num5]);
                if (num6 != -1)
                {
                    int index3 = (num6 == 0) ? (fourthDrawObjects.Count - 1) : (num6 - 1);
                    int index4 = (num6 != fourthDrawObjects.Count - 1) ? (num6 + 1) : 0;
                    IDrawObject thirdDrawObject = fourthDrawObjects[index3];
                    IDrawObject fourthDrawObject = fourthDrawObjects[index4];
                    fourthDrawObjects.RemoveAt(num6);
                    if (thirdDrawObject.ShapeParam.IsGenerated)
                    {
                        _ = fourthDrawObjects.Remove(thirdDrawObject);
                    }
                    if (fourthDrawObject.ShapeParam.IsGenerated)
                    {
                        _ = fourthDrawObjects.Remove(fourthDrawObject);
                    }
                }
            }
            List<IDrawObject> thirdDrawingObjects = [.. otherDrawingObjects];
            for (int num7 = 0; num7 < otherDrawObjects.Count; num7++)
            {
                int num8 = thirdDrawingObjects.IndexOf(otherDrawObjects[num7]);
                if (num8 != -1)
                {
                    int index5 = (num8 == 0) ? (thirdDrawingObjects.Count - 1) : (num8 - 1);
                    int index6 = (num8 != thirdDrawingObjects.Count - 1) ? (num8 + 1) : 0;
                    IDrawObject drawObject5 = thirdDrawingObjects[index5];
                    IDrawObject drawObject6 = thirdDrawingObjects[index6];
                    thirdDrawingObjects.RemoveAt(num8);
                    if (drawObject5.ShapeParam.IsGenerated)
                    {
                        _ = thirdDrawingObjects.Remove(drawObject5);
                    }
                    if (drawObject6.ShapeParam.IsGenerated)
                    {
                        _ = thirdDrawingObjects.Remove(drawObject6);
                    }
                }
            }
            for (int num9 = 0; num9 < thirdDrawObjects.Count; num9++)
            {
                int num10 = thirdDrawingObjects.IndexOf(thirdDrawObjects[num9]);
                if (num10 != -1)
                {
                    int index7 = (num10 == 0) ? (thirdDrawingObjects.Count - 1) : (num10 - 1);
                    int index8 = (num10 != thirdDrawingObjects.Count - 1) ? (num10 + 1) : 0;
                    IDrawObject drawObject7 = thirdDrawingObjects[index7];
                    IDrawObject drawObject8 = thirdDrawingObjects[index8];
                    thirdDrawingObjects.RemoveAt(num10);
                    if (drawObject7.ShapeParam.IsGenerated)
                    {
                        _ = thirdDrawingObjects.Remove(drawObject7);
                    }
                    if (drawObject8.ShapeParam.IsGenerated)
                    {
                        _ = thirdDrawingObjects.Remove(drawObject8);
                    }
                }
            }
            foreach (IDrawObject item in fourthDrawObjects)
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
                    UnitPoint unitPoint = array[num11];
                    func = camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint) && !camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(unitPoint, isAllPoints: true);
                    if (secondCamShapes.Any(func))
                    {
                        return false;
                    }
                }
            }
            foreach (IDrawObject item2 in thirdDrawingObjects)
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
                    UnitPoint otherUnitPoint = unitPoints[num12];
                    func2 = camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(otherUnitPoint) && !camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(otherUnitPoint, isAllPoints: true);
                    if (firstCamShapes.Any(func2))
                    {
                        return false;
                    }
                }
            }
            CollisionStatus collisionStatus = IntersectionHelper.CheckIntersection(fourthDrawObjects, thirdDrawingObjects);
            if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
            {
                return false;
            }
            List<CloseShapeTool> firstCloseShapes = [];
            firstCamShapes.ForEach(camshapeTool_0 =>
            {
                firstCloseShapes.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects);
            });
            List<CloseShapeTool> secondCloseShapes = [];
            secondCamShapes.ForEach(camshapeTool_0 =>
            {
                secondCloseShapes.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects);
            });
            List<List<IDrawObject>> source = [.. firstCloseShapes.Select(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)];
            if (source.Any(list7 => IntersectionHelper.CheckIntersection(list7, otherDrawingObjects).Intersection == CollisionStatus.IntersectionStatus.Intersection))
            {
                return false;
            }
            List<List<IDrawObject>> source2 = [.. secondCloseShapes.Select(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)];
            if (source2.Any(list7 => IntersectionHelper.CheckIntersection(list7, drawingObjects).Intersection == CollisionStatus.IntersectionStatus.Intersection))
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
            drawObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
            });
            otherDrawObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
            });
            thirdDrawObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
            });
            return true;
        }

        private static bool CanAlignByRotation(List<CAMShapeTool> firstCamShapes, LineTool firstLine, List<CAMShapeTool> secondCamShapes, LineTool secondLine)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
            double double_ = ConversionHelper.DegressToRadians((firstLine.LineParam.Angle % 180.0) + 90.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(unitPoint, double_, CommonConstants.MMScan, roundToWhole: false);
            UnitPoint start = LineHelper.LineMidpointWhole(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            double_ = ConversionHelper.DegressToRadians((secondLine.LineParam.Angle % 180.0) + 90.0);
            UnitPoint thirdUnitPoint = HitUtil.LineEndpointFloating(start, double_, CommonConstants.MMScan, roundToWhole: false);
            CAMShapeTool? cAMShapeTool = firstCamShapes.FirstOrDefault(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Contains(firstLine));
            if (cAMShapeTool == null)
            {
                return false;
            }
            CAMShapeTool? cAMShapeTool2 = secondCamShapes.FirstOrDefault(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Contains(secondLine));
            return cAMShapeTool2 != null && cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(otherUnitPoint) != cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(thirdUnitPoint);
        }

        private static bool IsCommonCutMode(IDrawObject drawObject)
        {
            CommonEnums.EOperationMode mode = drawObject.OperationMode.Mode;
            return mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore or CommonEnums.EOperationMode.Cutting;
        }

        private UnitPoint ComputeAlignmentOffset(CAMShapeTool firstCamShape, LineTool firstLine, CAMShapeTool secondCamShape, LineTool secondLine, bool bool_3)
        {
            double toleranceValue = CurrentCanvas.ConfigurationSettings.ToleranceValue;
            if (bool_3)
            {
                UnitPoint otherUnitPoint = (from unitPoint13 in firstLine.LineParam.Points
                                            orderby unitPoint13.XWhole.RoundToThreePrecision(), unitPoint13.YWhole.RoundToThreePrecision()
                                            select unitPoint13).First();
                UnitPoint thirdUnitPoint = (from unitPoint13 in secondLine.LineParam.Points
                                            orderby unitPoint13.XWhole.RoundToThreePrecision(), unitPoint13.YWhole.RoundToThreePrecision()
                                            select unitPoint13).First();
                List<IDrawObject> list = [.. firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                _ = list.Remove(firstLine);
                IDrawObject? drawObject = list.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Points.First().IsConnected(otherUnitPoint, toleranceValue) || idrawObject_0.ShapeParam.Points.Last().IsConnected(otherUnitPoint, toleranceValue));
                List<IDrawObject> drawObjects = [.. secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                _ = drawObjects.Remove(secondLine);
                IDrawObject? otherDrawObject = drawObjects.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Points.First().IsConnected(thirdUnitPoint, toleranceValue) || idrawObject_0.ShapeParam.Points.Last().IsConnected(thirdUnitPoint, toleranceValue));
                if (!(drawObject ?? throw new UnreachableException("drawObject has no value.")).ShapeParam.IsGenerated && (otherDrawObject ?? throw new UnreachableException("drawObject2 has no value.")).ShapeParam.IsGenerated && (otherDrawObject is ArcTool || otherDrawObject is CurveTool))
                {
                    ArcParameter? arcParameter = (otherDrawObject is CurveTool curveTool) ? ArcHelper.ConvertCurveToArc(curveTool).ArcParam : (otherDrawObject.ShapeParam as ArcParameter);
                    UnitPoint unitPoint = secondLine.LineParam.Points.First(unitPoint13 => !unitPoint13.IsEqual(thirdUnitPoint));
                    double double_1 = LineHelper.LineAngle(unitPoint, thirdUnitPoint);
                    double double_2 = ConversionHelper.DegressToRadians(double_1);
                    UnitPoint endPoint = HitUtil.LineEndpointFloating(thirdUnitPoint, double_2, (arcParameter ?? throw new UnreachableException("arcParameter has no value.")).Radius, roundToWhole: false);
                    UnitPoint fourthUnitPoint = LineHelper.LinesIntersectPoint(thirdUnitPoint, endPoint, arcParameter.CenterPoint, arcParameter.ArcCenter, bool0: true, bool1: true);
                    if (((ArcTool)otherDrawObject).GetBoundingRect().ContainsIn4Precision(fourthUnitPoint.XWhole, fourthUnitPoint.YWhole))
                    {
                        endPoint = fourthUnitPoint;
                    }
                    return otherUnitPoint - endPoint;
                }
                if (drawObject.ShapeParam.IsGenerated && !(otherDrawObject ?? throw new UnreachableException("drawObject2 has no value.")).ShapeParam.IsGenerated && (drawObject is ArcTool || drawObject is CurveTool))
                {
                    ArcParameter? arcParameter2 = (drawObject is CurveTool curve) ? ArcHelper.ConvertCurveToArc(curve).ArcParam : (drawObject.ShapeParam as ArcParameter);
                    UnitPoint firstUnitPoint = firstLine.LineParam.Points.First(unitPoint13 => !unitPoint13.IsEqual(otherUnitPoint));
                    double double_3 = LineHelper.LineAngle(firstUnitPoint, otherUnitPoint);
                    double double_4 = ConversionHelper.DegressToRadians(double_3);
                    UnitPoint otherEndPoint = HitUtil.LineEndpointFloating(otherUnitPoint, double_4, (arcParameter2 ?? throw new UnreachableException("arcParameter2 has no value.")).Radius, roundToWhole: false);
                    UnitPoint unitPoint6 = LineHelper.LinesIntersectPoint(otherUnitPoint, otherEndPoint, arcParameter2.CenterPoint, arcParameter2.ArcCenter, bool0: true, bool1: true);
                    if (((ArcTool)drawObject).GetBoundingRect().ContainsIn4Precision(unitPoint6.XWhole, unitPoint6.YWhole))
                    {
                        otherEndPoint = unitPoint6;
                    }
                    return otherEndPoint - thirdUnitPoint;
                }
                return otherUnitPoint - thirdUnitPoint;
            }
            UnitPoint unitPoint_2 = (from unitPoint13 in firstLine.LineParam.Points
                                     orderby unitPoint13.XWhole.RoundToThreePrecision() descending, unitPoint13.YWhole.RoundToThreePrecision() descending
                                     select unitPoint13).First();
            UnitPoint unitPoint_3 = (from unitPoint13 in secondLine.LineParam.Points
                                     orderby unitPoint13.XWhole.RoundToThreePrecision() descending, unitPoint13.YWhole.RoundToThreePrecision() descending
                                     select unitPoint13).First();
            List<IDrawObject> otherDrawObjects = [.. firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            _ = otherDrawObjects.Remove(firstLine);
            IDrawObject? thirdDrawObject = otherDrawObjects.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_2, toleranceValue) || idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_2, toleranceValue));
            List<IDrawObject> thirdDrawObjects = [.. secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            _ = thirdDrawObjects.Remove(secondLine);
            IDrawObject? fourthDrawObject = thirdDrawObjects.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_3, toleranceValue) || idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_3, toleranceValue));
            if (!(thirdDrawObject ?? throw new UnreachableException("drawObject3 has no value.")).ShapeParam.IsGenerated && (fourthDrawObject ?? throw new UnreachableException("drawObject4 has no value.")).ShapeParam.IsGenerated && (fourthDrawObject is ArcTool || fourthDrawObject is CurveTool))
            {
                ArcParameter? arcParameter3 = (fourthDrawObject is CurveTool otherCurve) ? ArcHelper.ConvertCurveToArc(otherCurve).ArcParam : (fourthDrawObject.ShapeParam as ArcParameter);
                UnitPoint otherFirstUnitPoint = secondLine.LineParam.Points.First(unitPoint13 => !unitPoint13.IsEqual(unitPoint_3));
                double double_5 = LineHelper.LineAngle(otherFirstUnitPoint, unitPoint_3);
                double double_6 = ConversionHelper.DegressToRadians(double_5);
                UnitPoint thirdEndPoint = HitUtil.LineEndpointFloating(unitPoint_3, double_6, (arcParameter3 ?? throw new UnreachableException("arcParameter3 has no value.")).Radius, roundToWhole: false);
                UnitPoint unitPoint9 = LineHelper.LinesIntersectPoint(unitPoint_3, thirdEndPoint, arcParameter3.CenterPoint, arcParameter3.ArcCenter, bool0: true, bool1: true);
                if (((fourthDrawObject is CurveTool thirdCurve) ? thirdCurve.GetBoundingRect() : ((ArcTool)fourthDrawObject).GetBoundingRect()).ContainsIn4Precision(unitPoint9.XWhole, unitPoint9.YWhole))
                {
                    thirdEndPoint = unitPoint9;
                }
                return unitPoint_2 - thirdEndPoint;
            }
            if (thirdDrawObject.ShapeParam.IsGenerated && !(fourthDrawObject ?? throw new UnreachableException("drawObject4 has no value.")).ShapeParam.IsGenerated && (thirdDrawObject is ArcTool || thirdDrawObject is CurveTool))
            {
                ArcParameter? arcParameter4 = (thirdDrawObject is CurveTool fourthCurve) ? ArcHelper.ConvertCurveToArc(fourthCurve).ArcParam : (thirdDrawObject.ShapeParam as ArcParameter);
                UnitPoint thirdFirstUnitPoint = firstLine.LineParam.Points.First(unitPoint13 => !unitPoint13.IsEqual(unitPoint_2));
                double double_7 = LineHelper.LineAngle(thirdFirstUnitPoint, unitPoint_2);
                double double_8 = ConversionHelper.DegressToRadians(double_7);
                UnitPoint fourthEndPoint = HitUtil.LineEndpointFloating(unitPoint_2, double_8, (arcParameter4 ?? throw new UnreachableException("arcParameter4 has no value.")).Radius, roundToWhole: false);
                UnitPoint unitPoint12 = LineHelper.LinesIntersectPoint(unitPoint_2, fourthEndPoint, arcParameter4.CenterPoint, arcParameter4.ArcCenter, bool0: true, bool1: true);
                if (((thirdDrawObject is CurveTool curveTool6) ? curveTool6.GetBoundingRect() : ((ArcTool)thirdDrawObject).GetBoundingRect()).ContainsIn4Precision(unitPoint12.XWhole, unitPoint12.YWhole))
                {
                    fourthEndPoint = unitPoint12;
                }
                return fourthEndPoint - unitPoint_3;
            }
            return unitPoint_2 - unitPoint_3;
        }

        private static bool IsLineStart(LineTool line, UnitPoint secondUnitPoint)
        {
            UnitPoint unitPoint = (from unitPoint3 in line.LineParam.Points
                                   orderby unitPoint3.XWhole.RoundToThreePrecision(), unitPoint3.YWhole.RoundToThreePrecision()
                                   select unitPoint3).First();
            UnitPoint firstUnitPoint = (from unitPoint3 in line.LineParam.Points
                                        orderby unitPoint3.XWhole.RoundToThreePrecision() descending, unitPoint3.YWhole.RoundToThreePrecision() descending
                                        select unitPoint3).First();
            return PointHelper.Distance(unitPoint, secondUnitPoint).LessThanInPrecision(PointHelper.Distance(firstUnitPoint, secondUnitPoint), 2);
        }

        private static bool AlignWithoutCollision(List<CAMShapeTool> firstCamShapes, LineTool firstLine, List<CAMShapeTool> secondCamShapes, LineTool secondLine, ref UnitPoint firstUnitPoint)
        {
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> otherDrawObjects = [];
            firstCamShapes.ForEach(camshapeTool_0 =>
            {
                drawObjects.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            secondCamShapes.ForEach(camshapeTool_0 =>
            {
                otherDrawObjects.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            List<IDrawObject> list = [.. drawObjects];
            _ = list.Remove(firstLine);
            List<IDrawObject> thirdDrawObjects = [.. otherDrawObjects];
            _ = thirdDrawObjects.Remove(secondLine);
            CollisionStatus collisionStatus = FindCollision(firstCamShapes, secondCamShapes);
            if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.Intersection)
            {
                return true;
            }
            UnitPoint unitPoint = new(0.0, 0.0);
            bool result = true;
            UnitPoint otherUnitPoint = default;
            for (int num = 0; num < list.Count; num++)
            {
                IDrawObject idrawObject_ = list[num];
                for (int index = 0; index < thirdDrawObjects.Count; index++)
                {
                    IDrawObject drawObject = thirdDrawObjects[index];
                    CollisionStatus? edgeCollision = IntersectionHelper.CheckIntersection(idrawObject_, drawObject);
                    if (edgeCollision?.Intersection != CollisionStatus.IntersectionStatus.Intersection)
                    {
                        continue;
                    }
                    result = false;
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(thirdDrawObjects);
                    UnitPoint start = new(boundingRectangle.Left, boundingRectangle.Top);
                    double double_ = ConversionHelper.DegressToRadians(firstLine.LineParam.Angle);
                    UnitPoint thirdUnitPoint = HitUtil.LineEndpointFloating(start, double_, CommonConstants.MMScan, roundToWhole: false);
                    UnitPoint fourthUnitPoint = thirdUnitPoint - start;
                    unitPoint += fourthUnitPoint;
                    secondCamShapes.ForEach(camshapeTool_0 =>
                    {
                        camshapeTool_0.MoveShape(fourthUnitPoint);
                        camshapeTool_0.UpdateMeasurementsAndLocation();
                    });
                    if (LineHelper.IsLinesOverlapping(firstLine.LineParam, secondLine.LineParam) != CommonEnums.LineOverLapType.NoOverlap)
                    {
                        num = -1;
                        index = -1;
                        result = true;
                        continue;
                    }
                    ref UnitPoint reference = ref otherUnitPoint;
                    reference = new UnitPoint(0.0 - unitPoint.XWhole, 0.0 - unitPoint.YWhole);
                    secondCamShapes.ForEach(camshapeTool_0 =>
                    {
                        camshapeTool_0.MoveShape(otherUnitPoint);
                        camshapeTool_0.UpdateMeasurementsAndLocation();
                    });
                    return false;
                }
            }
            firstUnitPoint = unitPoint;
            return result;
        }

        private static CollisionStatus FindCollision(List<CAMShapeTool> firstCamShapes, List<CAMShapeTool> secondCamShapes)
        {
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> otherDrawObjects = [];
            firstCamShapes.ForEach(camshapeTool_0 =>
            {
                drawObjects.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            secondCamShapes.ForEach(camshapeTool_0 =>
            {
                otherDrawObjects.AddRange(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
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
                                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(points.First()) && !drawingObjects.Any(idrawObject_0 => IsPointOnEdge(idrawObject_0, points.First())))
                                {
                                    return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                                }
                                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(points.Last()) && !drawingObjects.Any(idrawObject_0 => IsPointOnEdge(idrawObject_0, points.Last())))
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

        private static bool IsPointOnEdge(IDrawObject drawObject, UnitPoint unitPoint)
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

        private static void MarkOverlappingLines(List<CAMShapeTool> camShapes)
        {
            List<LineTool> lines = [];
            camShapes.ForEach(camshapeTool_0 =>
            {
                List<LineTool> collection = [.. camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Line && IsCommonCutMode(idrawObject_0)).Cast<LineTool>()];
                lines.AddRange(collection);
            });
            lines = [.. lines.OrderByDescending(lineTool_3 => lineTool_3.LineParam.Length)];
            lines.ForEach(lineTool_3 =>
            {
                lineTool_3.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
            });
            List<IDrawObject> list = [];
            int num;
            for (num = 0; num < lines.Count; num++)
            {
                LineTool lineTool = lines[num];
                List<LineTool> otherLines = [.. lines.Skip(num + 1)];
                List<LineTool> thirdLines = FindOverlappingLines(lineTool, otherLines);
                if (thirdLines.Count == 0)
                {
                    list.Add(lineTool);
                    lines.RemoveAt(num);
                    num--;
                }
                else
                {
                    thirdLines.ForEach(lineTool_0 =>
                    {
                        _ = otherLines.Remove(lineTool_0);
                    });
                    List<LineTool> fourthLines = [.. thirdLines];
                    List<LineTool> list4 = [lineTool];
                    List<LineTool> list5 = list4;
                    while (true)
                    {
                        bool flag = false;
                        bool flag2 = false;
                        List<LineTool> list6 = [];
                        List<LineTool> list7 = [];
                        for (int num2 = 0; num2 < thirdLines.Count; num2++)
                        {
                            LineTool line = thirdLines[num2];
                            _ = otherLines.Remove(line);
                            List<LineTool> overlappingLines = FindOverlappingLines(line, otherLines);
                            if (!flag2)
                            {
                                flag2 = overlappingLines.Count > 0;
                            }
                            if (!flag2)
                            {
                                continue;
                            }
                            overlappingLines.ForEach(lineTool_0 =>
                            {
                                _ = otherLines.Remove(lineTool_0);
                            });
                            list5.AddRange(overlappingLines);
                            list7.AddRange(overlappingLines);
                            for (int num3 = 0; num3 < overlappingLines.Count; num3++)
                            {
                                LineTool otherLine = overlappingLines[num3];
                                _ = otherLines.Remove(otherLine);
                                List<LineTool> otherOverlappingLines = FindOverlappingLines(otherLine, otherLines);
                                if (!flag)
                                {
                                    flag = otherOverlappingLines.Count > 0;
                                }
                                fourthLines.AddRange(otherOverlappingLines);
                                list6.AddRange(otherOverlappingLines);
                            }
                        }
                        if (!flag)
                        {
                            break;
                        }
                        thirdLines = list6;
                    }
                    double num4 = list5.Sum(lineTool_3 => lineTool_3.LineParam.Length);
                    double num5 = fourthLines.Sum(lineTool_3 => lineTool_3.LineParam.Length);
                    List<LineTool> list10;
                    List<LineTool> list11;
                    if (num5 > num4)
                    {
                        list10 = fourthLines;
                        list11 = list5;
                    }
                    else
                    {
                        list10 = list5;
                        list11 = fourthLines;
                    }
                    list10.ForEach(lineTool_0 =>
                    {
                        _ = lines.Remove(lineTool_0);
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
                        IDrawObject otherDrawObject = drawingObjects[index2];
                        if (otherDrawObject.ShapeParam.IsGenerated && otherDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            otherDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                        }
                    });
                    list11.ForEach(lineTool_0 =>
                    {
                        _ = lines.Remove(lineTool_0);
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
                        IDrawObject thirdDrawObject = drawingObjects[index2];
                        if (thirdDrawObject.ShapeParam.IsGenerated && thirdDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            thirdDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
                        }
                    });
                    num--;
                }
            }
        }

        public static void ProcessCommoncutLinesByLengthForMoveLead(List<CAMShapeTool> camShapes)
        {
            ArgumentNullException.ThrowIfNull(camShapes);
            MarkOverlappingLines(camShapes);
        }

        private static List<LineTool> FindOverlappingLines(LineTool line, List<LineTool> lines)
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
                    MarkOverlappingLines(commonCutGroup);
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
