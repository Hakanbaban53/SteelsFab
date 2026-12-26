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

        private CAMShapeTool? otherCamShape;

        private CAMShapeTool? thirdCamShape;

        private LineTool? otherLineTool;

        private LineTool? secondLineTool;

        private CommonCutCombination? commonCutCombination;

        private readonly List<IDrawObject> secondDrawObjects = [];

        private readonly List<IDrawObject> fifthDrawObjects = [];

        private CAMShapeTool? fourthCamShape;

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
                fourthCamShape = FindPartAt(mousePoint);
                if (fourthCamShape != null)
                {
                    List<CAMShapeTool> list = FindCommonCutShapes([.. CurrentCanvas.DataModel.ActiveLayer.Objects.OfType<CAMShapeTool>()], fourthCamShape.CommoncutGroupId);
                    if (list.Count == 0)
                    {
                        list.Add(fourthCamShape);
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
            thirdCamShape = commonCutCombination.SelectedCamShape;
            secondLineTool = commonCutCombination.SelectedLine;
            otherCamShape = commonCutCombination.DestinationCamShape;
            otherLineTool = commonCutCombination.DestinationLine;
            if (thirdCamShape == null || secondLineTool == null || otherCamShape == null || otherLineTool == null)
            {
                return;
            }
            _ = ((CamCanvas)CurrentCanvas).ToolPath;
            if (!IsOnGuide(mousePoint) || !RemoveCommonCutLeads(otherCamShape, thirdCamShape))
            {
                return;
            }
            if (!AreMicroJointsCompatible(otherCamShape, thirdCamShape, otherLineTool, secondLineTool))
            {
                ShowCommonCutFailure("COMMONCUT_FAIL_HAS_MICROJOINT");
                return;
            }
            bool flag = IsLineStart(otherLineTool, LineHelper.LineMidpoint(secondLineTool.LineParam.StartPoint, secondLineTool.LineParam.EndPoint));
            bool applied;
            if (!(applied = ApplyCommonCut(CurrentCanvas, otherCamShape, otherLineTool, thirdCamShape, secondLineTool, flag, flipSecond: false)))
            {
                applied = ApplyCommonCut(CurrentCanvas, otherCamShape, otherLineTool, thirdCamShape, secondLineTool, !flag, flipSecond: true);
            }
            if (!applied)
            {
                double cuttingOffset = CurrentCanvas.ConfigurationSettings.CuttingOffset;
                if (otherCamShape.CommoncutGroupId <= 0)
                {
                    GeneratedCurveAddRemoveHelper.AddGeneratedCurves(otherCamShape, cuttingOffset);
                }
                if (thirdCamShape.CommoncutGroupId <= 0)
                {
                    GeneratedCurveAddRemoveHelper.AddGeneratedCurves(thirdCamShape, cuttingOffset);
                }
            }
            else
            {
                otherCamShape.SetDirtyFlagOn();
                thirdCamShape.SetDirtyFlagOn();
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
            return fourthCamShape != null && fourthCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(unitPoint);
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
            fourthCamShape = null;
            otherCamShape = null;
            thirdCamShape = null;
            otherLineTool = null;
            secondLineTool = null;
            commonCutCombination = null;
            GuideTool.RemoveGuideFromCanvas(CurrentCanvas, CommonEnums.EShape.CommonCutGuide);
            CommonCutGuideHelper.SetArrowCursor(CurrentCanvas);
            secondDrawObjects.Clear();
            fifthDrawObjects.Clear();
        }

        private bool IsOnGuide(UnitPoint unitPoint)
        {
            if (!CurrentCanvas.DataModel.TemporaryLayer.GuideObjects.Exists(drawObject => drawObject.ObjectType == CommonEnums.EShape.CommonCutGuide))
            {
                return false;
            }
            GuideTool? guideTool = CurrentCanvas.DataModel.TemporaryLayer.GuideObjects.FirstOrDefault(otherDrawObject => otherDrawObject.ObjectType == CommonEnums.EShape.CommonCutGuide) as GuideTool;
            return CommonCutGuideHelper.IsMousePointInArrowRange(guideTool, unitPoint);
        }

        private bool ApplyCommonCut(CommonCanvas commonCanvas, CAMShapeTool firstCamShape, LineTool firstLine, CAMShapeTool secondCamShape, LineTool secondLine, bool flipFirst, bool flipSecond)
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
            CommonEnums.EOperationMode otherMode = firstLine.OperationMode.Mode;
            UnitPoint otherUnitPoint = unitPoint;
            _ = secondLine.LineParam.StartPoint;
            _ = secondLine.LineParam.EndPoint;
            _ = firstLine.LineParam.StartPoint;
            _ = firstLine.LineParam.EndPoint;
            _ = commonCanvas.MCoOrdinateSystem.GetHitWidth();
            _ = secondCamShape.Clone();
            _ = firstLine.LineParam.Length;
            _ = secondLine.LineParam.Length;
            UnitPoint offSet = ComputeAlignmentOffset(firstCamShape, firstLine, secondCamShape, secondLine, flipFirst);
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
            _ = firstCamShapes.RemoveAll(cAMShapeTool => camShapes.Any(camShapeTool => camShapeTool == cAMShapeTool));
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
            _ = firstCamShapes.RemoveAll(cAMShapeTool => otherCamShapes.Any(camShapeTool => camShapeTool == cAMShapeTool));
            _ = camShapes.RemoveAll(cAMShapeTool => otherCamShapes.Any(camShapeTool => camShapeTool == cAMShapeTool));
            commonCanvas.DoInvalidate();
            UnitPoint firstUnitPoint = UnitPoint.Empty;
            if (!AlignPartGroups(camShapes, firstLine, otherCamShapes, secondLine, ref firstUnitPoint))
            {
                AlignToLine(otherCamShapes, firstLine, secondLine, mode, otherMode, firstUnitPoint, otherUnitPoint);
                if (flipSecond)
                {
                    ShowCommonCutFailure("COMMONCUT_FAIL_ON_SELECTED_EDGES");
                }
                return false;
            }
            if (AnyPartsShared(firstCamShapes, otherCamShapes))
            {
                AlignToLine(otherCamShapes, firstLine, secondLine, mode, otherMode, firstUnitPoint, otherUnitPoint);
                if (flipSecond)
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
                AlignToLine(otherCamShapes, firstLine, secondLine, mode, otherMode, firstUnitPoint, otherUnitPoint);
                if (flipSecond)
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
            CurrentCanvas.DataModel.CommonCutObjects(otherUnitPoint, otherCamShapes, this.secondDrawObjects, this.fifthDrawObjects, commoncutGroupId, secondCamShape.CommoncutGroupId);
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
                camShapes.ForEach(camShape =>
                {
                    camShape.Move(offSet);
                    camShape.UpdateMeasurementsAndLocation();
                });
            }
            UnitPoint unitPoint = default;
            ref UnitPoint otherReference = ref unitPoint;
            otherReference = new UnitPoint(0.0 - secondUnitPoint.XWhole, 0.0 - secondUnitPoint.YWhole);
            camShapes.ForEach(otherCamShape =>
            {
                otherCamShape.Move(unitPoint);
                otherCamShape.UpdateMeasurementsAndLocation();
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
                    CAMShapeTool camShapeTool = secondCamShapes[j];
                    CloseShapeTool closedShapeOuterLayer = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                    ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), closedShapeOuterLayer);
                    if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.Intersection)
                    {
                        for (int k = 0; k < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; k++)
                        {
                            CloseShapeTool contour = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[k];
                            manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(contour, closedShapeOuterLayer);
                            if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
                            {
                                return true;
                            }
                        }
                        for (int l = 0; l < camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; l++)
                        {
                            CloseShapeTool closeShape = camShapeTool.CAMShapeParam.ClosedShapeInnerObjects[l];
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
            double microJointTolerance = 0.5;
            IDrawObject? drawObject = ShapeHelper.GetPreviousNonLoopShape(firstLine, firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(firstLine, firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(secondLine, secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            IDrawObject? otherNextNonLoopShape = ShapeHelper.GetNextNonLoopShape(secondLine, secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            return (drawObject is not LineTool || drawObject.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)drawObject).LineParam.Angle.EqualsInPrecision(firstLine.LineParam.Angle, microJointTolerance)) && (nextNonLoopShape is not LineTool || nextNonLoopShape.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)nextNonLoopShape).LineParam.Angle.EqualsInPrecision(firstLine.LineParam.Angle, microJointTolerance)) && (previousNonLoopShape is not LineTool || previousNonLoopShape.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)previousNonLoopShape).LineParam.Angle.EqualsInPrecision(secondLine.LineParam.Angle, microJointTolerance)) && (otherNextNonLoopShape is not LineTool || otherNextNonLoopShape.OperationMode.Mode != CommonEnums.EOperationMode.MicroJoint || !((LineTool)otherNextNonLoopShape).LineParam.Angle.EqualsInPrecision(secondLine.LineParam.Angle, microJointTolerance));
        }

        private bool AlignPartGroups(List<CAMShapeTool> firstCamShapes, LineTool firstLine, List<CAMShapeTool> secondCamShapes, LineTool secondLine, ref UnitPoint firstUnitPoint)
        {
            List<CAMShapeTool> camShapes = [.. firstCamShapes.Where(camShape => camShape != otherCamShape)];
            if (!AlignWithoutCollision(camShapes, firstLine, secondCamShapes, secondLine, ref firstUnitPoint))
            {
                return false;
            }
            List<IDrawObject> drawingObjects = [];
            List<IDrawObject> otherDrawingObjects = [];
            firstCamShapes.ForEach(otherCamShape =>
            {
                drawingObjects.AddRange(otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            secondCamShapes.ForEach(secondCamShape =>
            {
                otherDrawingObjects.AddRange(secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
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
                for (int lineIndex = 0; lineIndex < otherDrawingObjects.Count; lineIndex++)
                {
                    if (otherDrawingObjects[lineIndex] is not LineTool line || !IsCommonCutMode(line) || !CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(line, lineTool))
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
            for (int topIndex = 0; topIndex < list.Count; topIndex++)
            {
                int topContourIndex = fourthDrawObjects.IndexOf(list[topIndex]);
                if (topContourIndex != -1)
                {
                    int index = (topContourIndex == 0) ? (fourthDrawObjects.Count - 1) : (topContourIndex - 1);
                    int otherIndex = (topContourIndex != fourthDrawObjects.Count - 1) ? (topContourIndex + 1) : 0;
                    IDrawObject drawObject = fourthDrawObjects[index];
                    IDrawObject otherDrawObject = fourthDrawObjects[otherIndex];
                    fourthDrawObjects.RemoveAt(topContourIndex);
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
            for (int bottomIndex = 0; bottomIndex < drawObjects.Count; bottomIndex++)
            {
                int bottomContourIndex = fourthDrawObjects.IndexOf(drawObjects[bottomIndex]);
                if (bottomContourIndex != -1)
                {
                    int secondIndex = (bottomContourIndex == 0) ? (fourthDrawObjects.Count - 1) : (bottomContourIndex - 1);
                    int thirdIndex = (bottomContourIndex != fourthDrawObjects.Count - 1) ? (bottomContourIndex + 1) : 0;
                    IDrawObject thirdDrawObject = fourthDrawObjects[secondIndex];
                    IDrawObject fourthDrawObject = fourthDrawObjects[thirdIndex];
                    fourthDrawObjects.RemoveAt(bottomContourIndex);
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
            for (int leftIndex = 0; leftIndex < otherDrawObjects.Count; leftIndex++)
            {
                int leftContourIndex = thirdDrawingObjects.IndexOf(otherDrawObjects[leftIndex]);
                if (leftContourIndex != -1)
                {
                    int fourthIndex = (leftContourIndex == 0) ? (thirdDrawingObjects.Count - 1) : (leftContourIndex - 1);
                    int fifthIndex = (leftContourIndex != thirdDrawingObjects.Count - 1) ? (leftContourIndex + 1) : 0;
                    IDrawObject secondDrawObject = thirdDrawingObjects[fourthIndex];
                    IDrawObject fifthDrawObject = thirdDrawingObjects[fifthIndex];
                    thirdDrawingObjects.RemoveAt(leftContourIndex);
                    if (secondDrawObject.ShapeParam.IsGenerated)
                    {
                        _ = thirdDrawingObjects.Remove(secondDrawObject);
                    }
                    if (fifthDrawObject.ShapeParam.IsGenerated)
                    {
                        _ = thirdDrawingObjects.Remove(fifthDrawObject);
                    }
                }
            }
            for (int rightIndex = 0; rightIndex < thirdDrawObjects.Count; rightIndex++)
            {
                int rightContourIndex = thirdDrawingObjects.IndexOf(thirdDrawObjects[rightIndex]);
                if (rightContourIndex != -1)
                {
                    int sixthIndex = (rightContourIndex == 0) ? (thirdDrawingObjects.Count - 1) : (rightContourIndex - 1);
                    int seventhIndex = (rightContourIndex != thirdDrawingObjects.Count - 1) ? (rightContourIndex + 1) : 0;
                    IDrawObject sixthDrawObject = thirdDrawingObjects[sixthIndex];
                    IDrawObject seventhDrawObject = thirdDrawingObjects[seventhIndex];
                    thirdDrawingObjects.RemoveAt(rightContourIndex);
                    if (sixthDrawObject.ShapeParam.IsGenerated)
                    {
                        _ = thirdDrawingObjects.Remove(sixthDrawObject);
                    }
                    if (seventhDrawObject.ShapeParam.IsGenerated)
                    {
                        _ = thirdDrawingObjects.Remove(seventhDrawObject);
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
                for (int pointIndex = 0; pointIndex < array.Length; pointIndex++)
                {
                    Func<CAMShapeTool, bool>? func = null;
                    UnitPoint unitPoint = array[pointIndex];
                    func = thirdCamShape => thirdCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint) && !thirdCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(unitPoint, isAllPoints: true);
                    if (secondCamShapes.Any(func))
                    {
                        return false;
                    }
                }
            }
            foreach (IDrawObject thirdDrawingObject in thirdDrawingObjects)
            {
                if (thirdDrawingObject.ShapeParam.IsGenerated)
                {
                    continue;
                }
                UnitPoint[] otherPolylinePoints = thirdDrawingObject.GetPolylinePoints(isAllPoints: false);
                UnitPoint[] unitPoints = otherPolylinePoints;
                for (int cornerIndex = 0; cornerIndex < unitPoints.Length; cornerIndex++)
                {
                    Func<CAMShapeTool, bool>? otherFunc = null;
                    UnitPoint otherUnitPoint = unitPoints[cornerIndex];
                    otherFunc = fourthCamShape => fourthCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(otherUnitPoint) && !fourthCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(otherUnitPoint, isAllPoints: true);
                    if (firstCamShapes.Any(otherFunc))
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
            firstCamShapes.ForEach(fifthCamShape =>
            {
                firstCloseShapes.AddRange(fifthCamShape.CAMShapeParam.ClosedShapeInnerObjects);
            });
            List<CloseShapeTool> secondCloseShapes = [];
            secondCamShapes.ForEach(sixthCamShape =>
            {
                secondCloseShapes.AddRange(sixthCamShape.CAMShapeParam.ClosedShapeInnerObjects);
            });
            List<List<IDrawObject>> source = [.. firstCloseShapes.Select(contour => contour.CloseShapeParam.DrawingObjects)];
            if (source.Any(group => IntersectionHelper.CheckIntersection(group, otherDrawingObjects).Intersection == CollisionStatus.IntersectionStatus.Intersection))
            {
                return false;
            }
            List<List<IDrawObject>> otherSource = [.. secondCloseShapes.Select(otherContour => otherContour.CloseShapeParam.DrawingObjects)];
            if (otherSource.Any(group => IntersectionHelper.CheckIntersection(group, drawingObjects).Intersection == CollisionStatus.IntersectionStatus.Intersection))
            {
                return false;
            }
            if (ShapeIntersectionRemovalHelper.IsShapeIntersection(firstCloseShapes, secondCloseShapes))
            {
                return false;
            }
            list.ForEach(eighthDrawObject =>
            {
                eighthDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
            });
            drawObjects.ForEach(ninthDrawObject =>
            {
                ninthDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
            });
            otherDrawObjects.ForEach(tenthDrawObject =>
            {
                tenthDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
            });
            thirdDrawObjects.ForEach(eleventhDrawObject =>
            {
                eleventhDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
            });
            return true;
        }

        private static bool CanAlignByRotation(List<CAMShapeTool> firstCamShapes, LineTool firstLine, List<CAMShapeTool> secondCamShapes, LineTool secondLine)
        {
            UnitPoint unitPoint = LineHelper.LineMidpointWhole(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
            double angle = ConversionHelper.DegressToRadians((firstLine.LineParam.Angle % 180.0) + 90.0);
            UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(unitPoint, angle, CommonConstants.MMScan, roundToWhole: false);
            UnitPoint start = LineHelper.LineMidpointWhole(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            angle = ConversionHelper.DegressToRadians((secondLine.LineParam.Angle % 180.0) + 90.0);
            UnitPoint thirdUnitPoint = HitUtil.LineEndpointFloating(start, angle, CommonConstants.MMScan, roundToWhole: false);
            CAMShapeTool? cAMShapeTool = firstCamShapes.FirstOrDefault(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Contains(firstLine));
            if (cAMShapeTool == null)
            {
                return false;
            }
            CAMShapeTool? camShapeTool = secondCamShapes.FirstOrDefault(otherCamShape => otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Contains(secondLine));
            return camShapeTool != null && cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(otherUnitPoint) != camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(thirdUnitPoint);
        }

        private static bool IsCommonCutMode(IDrawObject drawObject)
        {
            CommonEnums.EOperationMode mode = drawObject.OperationMode.Mode;
            return mode is CommonEnums.EOperationMode.CommonCutConsider or CommonEnums.EOperationMode.CommoncutIgnore or CommonEnums.EOperationMode.Cutting;
        }

        private UnitPoint ComputeAlignmentOffset(CAMShapeTool firstCamShape, LineTool firstLine, CAMShapeTool secondCamShape, LineTool secondLine, bool isHorizontal)
        {
            double toleranceValue = CurrentCanvas.ConfigurationSettings.ToleranceValue;
            if (isHorizontal)
            {
                UnitPoint otherUnitPoint = (from point in firstLine.LineParam.Points
                                            orderby point.XWhole.RoundToThreePrecision(), point.YWhole.RoundToThreePrecision()
                                            select point).First();
                UnitPoint thirdUnitPoint = (from point in secondLine.LineParam.Points
                                            orderby point.XWhole.RoundToThreePrecision(), point.YWhole.RoundToThreePrecision()
                                            select point).First();
                List<IDrawObject> list = [.. firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                _ = list.Remove(firstLine);
                IDrawObject? drawObject = list.FirstOrDefault(secondDrawObject => secondDrawObject.ShapeParam.Points.First().IsConnected(otherUnitPoint, toleranceValue) || secondDrawObject.ShapeParam.Points.Last().IsConnected(otherUnitPoint, toleranceValue));
                List<IDrawObject> drawObjects = [.. secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                _ = drawObjects.Remove(secondLine);
                IDrawObject? otherDrawObject = drawObjects.FirstOrDefault(fifthDrawObject => fifthDrawObject.ShapeParam.Points.First().IsConnected(thirdUnitPoint, toleranceValue) || fifthDrawObject.ShapeParam.Points.Last().IsConnected(thirdUnitPoint, toleranceValue));
                if (!(drawObject ?? throw new UnreachableException("drawObject has no value.")).ShapeParam.IsGenerated && (otherDrawObject ?? throw new UnreachableException("drawObject2 has no value.")).ShapeParam.IsGenerated && (otherDrawObject is ArcTool || otherDrawObject is CurveTool))
                {
                    ArcParameter? arcParameter = (otherDrawObject is CurveTool curveTool) ? ArcHelper.ConvertCurveToArc(curveTool).ArcParam : (otherDrawObject.ShapeParam as ArcParameter);
                    UnitPoint unitPoint = secondLine.LineParam.Points.First(point => !point.IsEqual(thirdUnitPoint));
                    double secondAngle = LineHelper.LineAngle(unitPoint, thirdUnitPoint);
                    double angle = ConversionHelper.DegressToRadians(secondAngle);
                    UnitPoint endPoint = HitUtil.LineEndpointFloating(thirdUnitPoint, angle, (arcParameter ?? throw new UnreachableException("arcParameter has no value.")).Radius, roundToWhole: false);
                    UnitPoint fourthUnitPoint = LineHelper.LinesIntersectPoint(thirdUnitPoint, endPoint, arcParameter.CenterPoint, arcParameter.ArcCenter, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
                    if (((ArcTool)otherDrawObject).GetBoundingRect().ContainsIn4Precision(fourthUnitPoint.XWhole, fourthUnitPoint.YWhole))
                    {
                        endPoint = fourthUnitPoint;
                    }
                    return otherUnitPoint - endPoint;
                }
                if (drawObject.ShapeParam.IsGenerated && !(otherDrawObject ?? throw new UnreachableException("drawObject2 has no value.")).ShapeParam.IsGenerated && (drawObject is ArcTool || drawObject is CurveTool))
                {
                    ArcParameter? otherArcParameter = (drawObject is CurveTool curve) ? ArcHelper.ConvertCurveToArc(curve).ArcParam : (drawObject.ShapeParam as ArcParameter);
                    UnitPoint firstUnitPoint = firstLine.LineParam.Points.First(point => !point.IsEqual(otherUnitPoint));
                    double firstAngle = LineHelper.LineAngle(firstUnitPoint, otherUnitPoint);
                    double otherAngle = ConversionHelper.DegressToRadians(firstAngle);
                    UnitPoint otherEndPoint = HitUtil.LineEndpointFloating(otherUnitPoint, otherAngle, (otherArcParameter ?? throw new UnreachableException("arcParameter2 has no value.")).Radius, roundToWhole: false);
                    UnitPoint intersection = LineHelper.LinesIntersectPoint(otherUnitPoint, otherEndPoint, otherArcParameter.CenterPoint, otherArcParameter.ArcCenter, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
                    if (((ArcTool)drawObject).GetBoundingRect().ContainsIn4Precision(intersection.XWhole, intersection.YWhole))
                    {
                        otherEndPoint = intersection;
                    }
                    return otherEndPoint - thirdUnitPoint;
                }
                return otherUnitPoint - thirdUnitPoint;
            }
            UnitPoint firstHighPoint = (from point in firstLine.LineParam.Points
                                        orderby point.XWhole.RoundToThreePrecision() descending, point.YWhole.RoundToThreePrecision() descending
                                        select point).First();
            UnitPoint secondHighPoint = (from point in secondLine.LineParam.Points
                                         orderby point.XWhole.RoundToThreePrecision() descending, point.YWhole.RoundToThreePrecision() descending
                                         select point).First();
            List<IDrawObject> otherDrawObjects = [.. firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            _ = otherDrawObjects.Remove(firstLine);
            IDrawObject? thirdDrawObject = otherDrawObjects.FirstOrDefault(sixthDrawObject => sixthDrawObject.ShapeParam.Points.First().IsConnected(firstHighPoint, toleranceValue) || sixthDrawObject.ShapeParam.Points.Last().IsConnected(firstHighPoint, toleranceValue));
            List<IDrawObject> thirdDrawObjects = [.. secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            _ = thirdDrawObjects.Remove(secondLine);
            IDrawObject? fourthDrawObject = thirdDrawObjects.FirstOrDefault(seventhDrawObject => seventhDrawObject.ShapeParam.Points.First().IsConnected(secondHighPoint, toleranceValue) || seventhDrawObject.ShapeParam.Points.Last().IsConnected(secondHighPoint, toleranceValue));
            if (!(thirdDrawObject ?? throw new UnreachableException("drawObject3 has no value.")).ShapeParam.IsGenerated && (fourthDrawObject ?? throw new UnreachableException("drawObject4 has no value.")).ShapeParam.IsGenerated && (fourthDrawObject is ArcTool || fourthDrawObject is CurveTool))
            {
                ArcParameter? secondArcParameter = (fourthDrawObject is CurveTool otherCurve) ? ArcHelper.ConvertCurveToArc(otherCurve).ArcParam : (fourthDrawObject.ShapeParam as ArcParameter);
                UnitPoint otherFirstUnitPoint = secondLine.LineParam.Points.First(point => !point.IsEqual(secondHighPoint));
                double secondHighAngle = LineHelper.LineAngle(otherFirstUnitPoint, secondHighPoint);
                double thirdAngle = ConversionHelper.DegressToRadians(secondHighAngle);
                UnitPoint thirdEndPoint = HitUtil.LineEndpointFloating(secondHighPoint, thirdAngle, (secondArcParameter ?? throw new UnreachableException("arcParameter3 has no value.")).Radius, roundToWhole: false);
                UnitPoint secondIntersection = LineHelper.LinesIntersectPoint(secondHighPoint, thirdEndPoint, secondArcParameter.CenterPoint, secondArcParameter.ArcCenter, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
                if (((fourthDrawObject is CurveTool thirdCurve) ? thirdCurve.GetBoundingRect() : ((ArcTool)fourthDrawObject).GetBoundingRect()).ContainsIn4Precision(secondIntersection.XWhole, secondIntersection.YWhole))
                {
                    thirdEndPoint = secondIntersection;
                }
                return firstHighPoint - thirdEndPoint;
            }
            if (thirdDrawObject.ShapeParam.IsGenerated && !(fourthDrawObject ?? throw new UnreachableException("drawObject4 has no value.")).ShapeParam.IsGenerated && (thirdDrawObject is ArcTool || thirdDrawObject is CurveTool))
            {
                ArcParameter? thirdArcParameter = (thirdDrawObject is CurveTool fourthCurve) ? ArcHelper.ConvertCurveToArc(fourthCurve).ArcParam : (thirdDrawObject.ShapeParam as ArcParameter);
                UnitPoint thirdFirstUnitPoint = firstLine.LineParam.Points.First(point => !point.IsEqual(firstHighPoint));
                double firstHighAngle = LineHelper.LineAngle(thirdFirstUnitPoint, firstHighPoint);
                double fourthAngle = ConversionHelper.DegressToRadians(firstHighAngle);
                UnitPoint fourthEndPoint = HitUtil.LineEndpointFloating(firstHighPoint, fourthAngle, (thirdArcParameter ?? throw new UnreachableException("arcParameter4 has no value.")).Radius, roundToWhole: false);
                UnitPoint firstIntersection = LineHelper.LinesIntersectPoint(firstHighPoint, fourthEndPoint, thirdArcParameter.CenterPoint, thirdArcParameter.ArcCenter, isFirstSegmentOnly: true, isSecondSegmentOnly: true);
                if (((thirdDrawObject is CurveTool otherCurveTool) ? otherCurveTool.GetBoundingRect() : ((ArcTool)thirdDrawObject).GetBoundingRect()).ContainsIn4Precision(firstIntersection.XWhole, firstIntersection.YWhole))
                {
                    fourthEndPoint = firstIntersection;
                }
                return fourthEndPoint - secondHighPoint;
            }
            return firstHighPoint - secondHighPoint;
        }

        private static bool IsLineStart(LineTool line, UnitPoint secondUnitPoint)
        {
            UnitPoint unitPoint = (from candidatePoint in line.LineParam.Points
                                   orderby candidatePoint.XWhole.RoundToThreePrecision(), candidatePoint.YWhole.RoundToThreePrecision()
                                   select candidatePoint).First();
            UnitPoint firstUnitPoint = (from candidatePoint in line.LineParam.Points
                                        orderby candidatePoint.XWhole.RoundToThreePrecision() descending, candidatePoint.YWhole.RoundToThreePrecision() descending
                                        select candidatePoint).First();
            return PointHelper.Distance(unitPoint, secondUnitPoint).LessThanInPrecision(PointHelper.Distance(firstUnitPoint, secondUnitPoint), 2);
        }

        private static bool AlignWithoutCollision(List<CAMShapeTool> firstCamShapes, LineTool firstLine, List<CAMShapeTool> secondCamShapes, LineTool secondLine, ref UnitPoint firstUnitPoint)
        {
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> otherDrawObjects = [];
            firstCamShapes.ForEach(camShape =>
            {
                drawObjects.AddRange(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            secondCamShapes.ForEach(otherCamShape =>
            {
                otherDrawObjects.AddRange(otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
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
                IDrawObject otherDrawObject = list[num];
                for (int index = 0; index < thirdDrawObjects.Count; index++)
                {
                    IDrawObject drawObject = thirdDrawObjects[index];
                    CollisionStatus? edgeCollision = IntersectionHelper.CheckIntersection(otherDrawObject, drawObject);
                    if (edgeCollision?.Intersection != CollisionStatus.IntersectionStatus.Intersection)
                    {
                        continue;
                    }
                    result = false;
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(thirdDrawObjects);
                    UnitPoint start = new(boundingRectangle.Left, boundingRectangle.Top);
                    double angle = ConversionHelper.DegressToRadians(firstLine.LineParam.Angle);
                    UnitPoint thirdUnitPoint = HitUtil.LineEndpointFloating(start, angle, CommonConstants.MMScan, roundToWhole: false);
                    UnitPoint fourthUnitPoint = thirdUnitPoint - start;
                    unitPoint += fourthUnitPoint;
                    secondCamShapes.ForEach(secondCamShape =>
                    {
                        secondCamShape.MoveShape(fourthUnitPoint);
                        secondCamShape.UpdateMeasurementsAndLocation();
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
                    secondCamShapes.ForEach(thirdCamShape =>
                    {
                        thirdCamShape.MoveShape(otherUnitPoint);
                        thirdCamShape.UpdateMeasurementsAndLocation();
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
            firstCamShapes.ForEach(camShape =>
            {
                drawObjects.AddRange(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            secondCamShapes.ForEach(otherCamShape =>
            {
                otherDrawObjects.AddRange(otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            });
            for (int num = 0; num < firstCamShapes.Count; num++)
            {
                CAMShapeTool cAMShapeTool = firstCamShapes[num];
                for (int index = 0; index < secondCamShapes.Count; index++)
                {
                    CAMShapeTool camShapeTool = secondCamShapes[index];
                    UnitPoint centerOfGravityPoint = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint;
                    if (!cAMShapeTool.IsIntersectWith(camShapeTool))
                    {
                        continue;
                    }
                    if (!camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(centerOfGravityPoint) || !cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(centerOfGravityPoint))
                    {
                        List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        List<IDrawObject> otherDrawingObjects = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        for (int objectIndex = 0; objectIndex < otherDrawingObjects.Count; objectIndex++)
                        {
                            IDrawObject drawObject = otherDrawingObjects[objectIndex];
                            if (!drawObject.ShapeParam.IsGenerated)
                            {
                                UnitPoint[] points = drawObject.ShapeParam.Points;
                                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(points.First()) && !drawingObjects.Any(otherDrawObject => IsPointOnEdge(otherDrawObject, points.First())))
                                {
                                    return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
                                }
                                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(points.Last()) && !drawingObjects.Any(secondDrawObject => IsPointOnEdge(secondDrawObject, points.Last())))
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
            camShapes.ForEach(camShape =>
            {
                List<LineTool> collection = [.. camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(secondDrawObject => secondDrawObject.ObjectType == CommonEnums.EShape.Line && IsCommonCutMode(secondDrawObject)).Cast<LineTool>()];
                lines.AddRange(collection);
            });
            lines = [.. lines.OrderByDescending(otherLineTool => otherLineTool.LineParam.Length)];
            lines.ForEach(secondLineTool =>
            {
                secondLineTool.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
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
                    thirdLines.ForEach(thirdLineTool =>
                    {
                        _ = otherLines.Remove(thirdLineTool);
                    });
                    List<LineTool> fourthLines = [.. thirdLines];
                    List<LineTool> lineTools = [lineTool];
                    List<LineTool> combinedLines = lineTools;
                    while (true)
                    {
                        bool flag = false;
                        bool hasOverlap = false;
                        List<LineTool> remainingSecondLines = [];
                        List<LineTool> remainingFirstLines = [];
                        for (int secondIndex = 0; secondIndex < thirdLines.Count; secondIndex++)
                        {
                            LineTool line = thirdLines[secondIndex];
                            _ = otherLines.Remove(line);
                            List<LineTool> overlappingLines = FindOverlappingLines(line, otherLines);
                            if (!hasOverlap)
                            {
                                hasOverlap = overlappingLines.Count > 0;
                            }
                            if (!hasOverlap)
                            {
                                continue;
                            }
                            overlappingLines.ForEach(fourthLineTool =>
                            {
                                _ = otherLines.Remove(fourthLineTool);
                            });
                            combinedLines.AddRange(overlappingLines);
                            remainingFirstLines.AddRange(overlappingLines);
                            for (int firstIndex = 0; firstIndex < overlappingLines.Count; firstIndex++)
                            {
                                LineTool otherLine = overlappingLines[firstIndex];
                                _ = otherLines.Remove(otherLine);
                                List<LineTool> otherOverlappingLines = FindOverlappingLines(otherLine, otherLines);
                                if (!flag)
                                {
                                    flag = otherOverlappingLines.Count > 0;
                                }
                                fourthLines.AddRange(otherOverlappingLines);
                                remainingSecondLines.AddRange(otherOverlappingLines);
                            }
                        }
                        if (!flag)
                        {
                            break;
                        }
                        thirdLines = remainingSecondLines;
                    }
                    double firstTotalLength = combinedLines.Sum(fifthLineTool => fifthLineTool.LineParam.Length);
                    double secondTotalLength = fourthLines.Sum(sixthLineTool => sixthLineTool.LineParam.Length);
                    List<LineTool> longerLines;
                    List<LineTool> shorterLines;
                    if (secondTotalLength > firstTotalLength)
                    {
                        longerLines = fourthLines;
                        shorterLines = combinedLines;
                    }
                    else
                    {
                        longerLines = combinedLines;
                        shorterLines = fourthLines;
                    }
                    longerLines.ForEach(seventhLineTool =>
                    {
                        _ = lines.Remove(seventhLineTool);
                        seventhLineTool.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                        CAMShapeTool cAMShapeTool = camShapes.First(otherCamShape => otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(fourthDrawObject => fourthDrawObject == seventhLineTool));
                        List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        int objectIndex = drawingObjects.IndexOf(seventhLineTool);
                        int index = (objectIndex == 0) ? (drawingObjects.Count - 1) : (objectIndex - 1);
                        int otherIndex = (objectIndex != drawingObjects.Count - 1) ? (objectIndex + 1) : 0;
                        IDrawObject drawObject = drawingObjects[index];
                        if (drawObject.ShapeParam.IsGenerated && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            drawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                        }
                        IDrawObject otherDrawObject = drawingObjects[otherIndex];
                        if (otherDrawObject.ShapeParam.IsGenerated && otherDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            otherDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                        }
                    });
                    shorterLines.ForEach(eighthLineTool =>
                    {
                        _ = lines.Remove(eighthLineTool);
                        eighthLineTool.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
                        CAMShapeTool cAMShapeTool = camShapes.First(secondCamShape => secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(fifthDrawObject => fifthDrawObject == eighthLineTool));
                        List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        int objectIndex = drawingObjects.IndexOf(eighthLineTool);
                        int index = (objectIndex == 0) ? (drawingObjects.Count - 1) : (objectIndex - 1);
                        int otherIndex = (objectIndex != drawingObjects.Count - 1) ? (objectIndex + 1) : 0;
                        IDrawObject drawObject = drawingObjects[index];
                        if (drawObject.ShapeParam.IsGenerated && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            drawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
                        }
                        IDrawObject thirdDrawObject = drawingObjects[otherIndex];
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
            List<int> list = [.. from number in camShapes.Select(camShape => camShape.CommoncutGroupId).Distinct()
                              where number != CommonConstants.DefaultCommonCutGroupId
                              select number];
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
