using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Nesting.Algorithms
{
    internal class MultiSheetQuickFitNestingAlgorithm : QuickFitNestingAlgorithm, IGroupedNestingAlgorithm
    {
        private void ReportGroupProgress(int percent, string? detail = null, string? message = null)
        {
            if (reportsProgress)
            {
                TaskContext.ReportProgress(percent, detail, message);
            }
        }

        private void ResetProgress()
        {
            TaskContext.ResetProgress();
        }

        private protected override NestingShapeGroup BuildGroup(List<CAMShapeTool> list_10, IEnumerable<CAMShapeTool> available)
        {
            CAMShapeTool cAMShapeTool = new();
            List<CAMShapeTool> list = [];
            List<CAMShapeTool> camShapes = [.. available];
            CAMShapeTool camshapeTool_ = (CAMShapeTool)list_10[0].Clone();
            NestingHelper.MoveAndUpdateShape(ref camshapeTool_, new UnitPoint(0.0 - camshapeTool_.CurrentLocation.Left, 0.0 - camshapeTool_.CurrentLocation.Top));
            List<CAMShapeTool> otherCamShapes = [camshapeTool_];
            cAMShapeTool = camshapeTool_;
            List<CAMShapeTool> thirdCamShapes = [];
            CAMShapeTool item = CloneAllRotations(camshapeTool_).First();
            thirdCamShapes.Add(item);
            int shapeIndex;
            for (shapeIndex = 0; shapeIndex < thirdCamShapes.Count; shapeIndex++)
            {
                _ = list_10.RemoveAll(cAMShapeTool6 => cAMShapeTool6.Id == otherCamShapes[shapeIndex].Id);
                CAMShapeTool cAMShapeTool2 = thirdCamShapes[shapeIndex];
                List<CAMShapeTool> fourthCamShapes = [];
                List<CAMShapeTool> list5 = [];
                if (list_10.Count == 0)
                {
                    break;
                }
                RectangleF rectangleF = list_10.OrderBy(cAMShapeTool6 => cAMShapeTool6.BoundingBox.Width * cAMShapeTool6.BoundingBox.Height).First().BoundingBox;
                List<CloseShapeTool> closeShapes = [.. cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.BoundingBox.Width * closeShapeTool.BoundingBox.Height >= rectangleF.Width * rectangleF.Height)];
                for (int num = 0; num < closeShapes.Count; num++)
                {
                    CloseShapeTool closeShapeTool_ = closeShapes[num];
                    for (int num2 = 0; num2 < list_10.Count; num2++)
                    {
                        CAMShapeTool camShape = (CAMShapeTool)list_10[num2].Clone();
                        if (!Enumerable.Any(camShapes, cAMShapeTool6 => cAMShapeTool6.Id == camShape.Id))
                        {
                            continue;
                        }
                        CAMShapeTool cAMShapeTool3 = CloneNestingRotations(camShape).First();
                        if (cAMShapeTool3.BoundingArea > closeShapeTool_.BoundingArea)
                        {
                            continue;
                        }
                        NestingHelper.MoveAndUpdateShape(ref camShape, new UnitPoint(0.0 - camShape.CurrentLocation.Left, 0.0 - camShape.CurrentLocation.Top));
                        List<CAMShapeTool> list7 = CloneNestingRotations(cAMShapeTool3);
                        list7.ForEach(camshapeTool_6 =>
                        {
                            NestingHelper.MoveAndUpdateShape(ref camshapeTool_6, new UnitPoint(0.0 - camshapeTool_6.CurrentLocation.Left, 0.0 - camshapeTool_6.CurrentLocation.Top));
                        });
                        NestingHelper.FilterRotations(ref list7, this.sheetArea);
                        CAMShapeTool otherCamShape = new();
                        CAMShapeTool[] array = new CAMShapeTool[list7.Count];
                        bool flag = true;
                        while (flag)
                        {
                            List<CAMShapeTool> list8 = [];
                            for (int num3 = 0; num3 < list7.Count; num3++)
                            {
                                CAMShapeTool thirdCamShape = (CAMShapeTool)list7[num3].Clone();
                                thirdCamShape.UpdateMeasurementsAndLocation();
                                if (otherCamShape.Data == null)
                                {
                                    NestingHelper.MoveShapeTo(ref thirdCamShape, ref closeShapeTool_);
                                }
                                else if (array[num3] != null)
                                {
                                    NestingHelper.MoveShapeTo(ref thirdCamShape, ref array[num3]);
                                }
                                else
                                {
                                    NestingHelper.MoveShapeTo(ref thirdCamShape, ref otherCamShape);
                                }
                                NestingHelper.MoveAndUpdateShape(ref thirdCamShape, thirdCamShape.DistanceOffset);
                                if (!FitInsideShapeHoleQuicklyExtendedForExcluded(thirdCamShape, closeShapeTool_, list5))
                                {
                                    thirdCamShape.UpdateMeasurementsAndLocation();
                                    array[num3] = thirdCamShape;
                                    continue;
                                }
                                thirdCamShape.ShapeIndex = shapeIndex;
                                thirdCamShape.HoleIndex = num;
                                NestingHelper.MoveAndUpdateShape(ref thirdCamShape, thirdCamShape.DistanceOffset);
                                list8.Add(thirdCamShape);
                                array[num3] = thirdCamShape;
                            }
                            if (list8.Count == 0)
                            {
                                flag = false;
                                continue;
                            }
                            CAMShapeTool cAMShapeTool4 = list8.OrderBy(cAMShapeTool6 => cAMShapeTool6.CenterOfGravityPoint.XWhole).First();
                            otherCamShape = cAMShapeTool4;
                            fourthCamShapes.Add(cAMShapeTool4);
                            CAMShapeTool fourthCamShape = (CAMShapeTool)camShape.Clone();
                            if (fourthCamShape.Rotation != cAMShapeTool4.Rotation)
                            {
                                fourthCamShape.RotateShape(cAMShapeTool4.RotationAngle, fourthCamShape.CenterOfGravityPoint);
                                fourthCamShape.Rotation = cAMShapeTool4.Rotation;
                                fourthCamShape.UpdateMeasurements();
                            }
                            UnitPoint unitPoint = cAMShapeTool4.BoundingBoxCenter - fourthCamShape.BoundingBoxCenter;
                            NestingHelper.MoveAndUpdateShape(ref fourthCamShape, unitPoint);
                            list5.Add(fourthCamShape);
                            otherCamShapes.Add(fourthCamShape);
                            thirdCamShapes.Add(cAMShapeTool4);
                            closeShapes.AddRange([.. fourthCamShape.CAMShapeParam.ClosedShapeInnerObjects]);
                            list.Clear();
                            list.AddRange(otherCamShapes);
                            CAMShapeTool? cAMShapeTool5 = camShapes.FirstOrDefault(cAMShapeTool6 => cAMShapeTool6.Id == fourthCamShape.Id);
                            if (cAMShapeTool5 == null)
                            {
                                break;
                            }
                            _ = camShapes.Remove(cAMShapeTool5);
                            if (!Enumerable.Any(camShapes, cAMShapeTool6 => cAMShapeTool6.Id == fourthCamShape.Id))
                            {
                                break;
                            }
                        }
                    }
                }
            }
            if (list.Count == 0)
            {
                list.AddRange(otherCamShapes);
            }
            if (list.Count == 0)
            {
                list.Add(cAMShapeTool);
            }
            NestingShapeGroup nestingShapeGroup = new(list);
            UpdatePossibleQuantity(available, nestingShapeGroup);
            return nestingShapeGroup;
        }

        private protected override void NestRemainderArea(double sizeHeight, double sizeWidth, IEnumerable<CAMShapeTool> available, CamCanvas camCanvas, ref int placedCount)
        {
            if (sizeWidth == 0.0)
            {
                return;
            }
            int currentSheetReplicateCount = camCanvas.CurrentSheetReplicateCount;
            if (currentSheetReplicateCount > placedCount)
            {
                return;
            }
            RectangleF rectangleF = default;
            NestingHelper.MoveShapesToZeroLocation(available);
            List<CAMShapeTool> list = [.. from camshapeTool_0 in available
                                       orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
                                       select camshapeTool_0];
            double num = Math.Ceiling(sheetArea.Width / sizeWidth);
            for (int num2 = 0; num2 < num; num2++)
            {
                int num3 = 0;
                RectangleF rectangleF2 = default;
                NestingStrip @class = new();
                while (true)
                {
                    UnitPoint offSet = new(sizeWidth * num2, sizeHeight * num3);
                    int count = placedShapes.Count;
                    List<CAMShapeTool> camShapes = [];
                    NestingCell class2 = new();
                    for (int num4 = 0; num4 < list.Count; num4++)
                    {
                        CAMShapeTool cAMShapeTool = list[num4];
                        if (cAMShapeTool.Clone() is not CAMShapeTool cAMShapeTool2)
                        {
                            continue;
                        }
                        cAMShapeTool2.Move(offSet);
                        cAMShapeTool2.UpdateMeasurementsAndLocation();
                        if (!sheetArea.Height.LessThanInPrecision(cAMShapeTool2.CurrentLocation.Bottom, 3) && !sheetArea.Right.LessThanInPrecision(cAMShapeTool2.CurrentLocation.Right, 3))
                        {
                            AddToSheet(camCanvas, cAMShapeTool2);
                            RememberPlaced(cAMShapeTool2);
                            placedCount -= currentSheetReplicateCount;
                            rectangleF2 = (!(rectangleF2 == rectangleF)) ? RectangleF.Union(rectangleF2, cAMShapeTool2.CurrentLocation) : cAMShapeTool2.CurrentLocation;
                            camShapes.Add(cAMShapeTool2);
                            class2.Add(cAMShapeTool2);
                            if (placedCount < currentSheetReplicateCount)
                            {
                                SortSetByCompleteness(camShapes, list.Count);
                                @class.Add(class2);
                                currentStrips.Add(@class);
                                return;
                            }
                        }
                    }
                    SortSetByCompleteness(camShapes, list.Count);
                    if (class2.Shapes.Count > 0)
                    {
                        @class.Add(class2);
                    }
                    if (count == placedShapes.Count)
                    {
                        break;
                    }
                    num3++;
                }
                if (@class.Cells.Count > 0)
                {
                    currentStrips.Add(@class);
                }
            }
        }

        public bool FitInsideShapeHoleQuicklyExtendedForExcluded(CAMShapeTool camshapeTool0, CloseShapeTool closeShape, IReadOnlyList<CAMShapeTool> camShapes)
        {
            bool flag = false;
            ArgumentNullException.ThrowIfNull(closeShape);
            RectangleF currentLocation = closeShape.CurrentLocation;
            _ = (int)currentLocation.Bottom;
            while (true)
            {
                ArgumentNullException.ThrowIfNull(camshapeTool0);
                if (closeShape.CurrentLocation.ContainsIn4Precision(camshapeTool0.CurrentLocation))
                {
                    if (closeShape.Area() >= camshapeTool0.Area())
                    {
                        ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShape, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide && flag)
                        {
                            break;
                        }
                        while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.IsInSide)
                        {
                            ThrowIfCancelled();
                            double verticalDistance = shapeIntersectionResult.VerticalDistance;
                            NestingHelper.MoveShapeToResolveIntersection(camshapeTool0, verticalDistance, verticalScanDistance);
                            if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool0))
                            {
                                NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool0, camshapeTool0.CurrentLocation.Left + horizontalScanDistance, currentLocation.Location.Y);
                            }
                            if (camshapeTool0.CurrentLocation.Right > currentLocation.Right)
                            {
                                double num2 = camshapeTool0.CurrentLocation.Right - currentLocation.Right;
                                double num3 = 0.0 - camshapeTool0.CurrentLocation.Bottom + currentLocation.Bottom;
                                double num4 = num2 * currentLocation.Height;
                                double num5 = (camshapeTool0.CurrentLocation.Width - num2) * num3;
                                if (!(num4 <= num5))
                                {
                                    return false;
                                }
                            }
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShape, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
                        }
                        ArgumentNullException.ThrowIfNull(camShapes);
                        for (int i = 0; i < camShapes.Count; i++)
                        {
                            ThrowIfCancelled();
                            CAMShapeTool cAMShapeTool = camShapes[i];
                            if (!cAMShapeTool.CurrentLocation.IntersectsWith(camshapeTool0.CurrentLocation))
                            {
                                continue;
                            }
                            ShapeIntersectionResult shapeIntersectionResult2 = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
                            if (shapeIntersectionResult2.IntersectionResult == CommonEnums.EIntersectionResult.NotIntersect)
                            {
                                continue;
                            }
                            while (shapeIntersectionResult2.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                            {
                                ThrowIfCancelled();
                                NestingHelper.MoveShapeToResolveIntersection(camshapeTool0, shapeIntersectionResult2.VerticalDistance, verticalScanDistance);
                                if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool0))
                                {
                                    NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool0, camshapeTool0.CurrentLocation.Left + horizontalScanDistance, currentLocation.Location.Y);
                                }
                                if (camshapeTool0.CurrentLocation.Right <= currentLocation.Right)
                                {
                                    shapeIntersectionResult2 = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
                                    continue;
                                }
                                return false;
                            }
                            i = -1;
                        }
                        flag = true;
                        continue;
                    }
                    return false;
                }
                return false;
            }
            return true;
        }

        private static void OverwriteSheet(string fileName, CamCanvas camCanvas)
        {
            _ = SheetHelper.SaveSheet(camCanvas, fileName);
        }

        public List<CAMShapeTool> StartNestingMain(List<NestingShapeGroup> lstNestingShapeGroup, List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext)
        {
            ArgumentNullException.ThrowIfNull(lstNestingShapeGroup);
            ArgumentNullException.ThrowIfNull(lstCloseShapes);
            ArgumentNullException.ThrowIfNull(canvas);
            ArgumentNullException.ThrowIfNull(nestingTaskContext);
            CamCanvas wPFCamCanvas = nestingCanvasOrNull = canvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.");
            bool isAddPart = wPFCamCanvas.IsAddPart;
            List<string> multiSheetFileNames = wPFCamCanvas.MultiSheetFileNames;
            int num = 0;
            taskContextOrNull = nestingTaskContext;
            totalShapeCount = lstCloseShapes.Count;
            PrepareSheet(canvas);
            if (!isAddPart)
            {
                wPFCamCanvas.MultiSheetFileNames.Clear();
            }
            if (!AllShapesFitSheet(wPFCamCanvas, lstCloseShapes))
            {
                if (nestingTaskContext.NestingCompletedEventArg is { } completed)
                {
                    completed.IsOutOfSheet = true;
                }
                return lstCloseShapes;
            }
            CreatePairs(lstNestingShapeGroup, halfShapeSpacing * 2.0, sheetArea, TaskContext.CancellationToken);
            ThrowIfCancelled();
            List<CAMShapeTool> list;
            if (isAddPart)
            {
                if (wPFCamCanvas.SelectedPanel is { } selectedPanel)
                {
                    num = multiSheetFileNames.IndexOf(selectedPanel.Name);
                }
                sheetNumber = num + 1;
                list = NestAddedParts(canvas, lstNestingShapeGroup, lstCloseShapes, nestingTaskContext, multiSheetFileNames);
            }
            else
            {
                list = NestFromScratch(canvas, lstNestingShapeGroup, lstCloseShapes, nestingTaskContext);
            }
            NestingHelper.ResetClass();
            return list;
        }

        private void CreatePairs(List<NestingShapeGroup> nestingShapeGroups, double distanceBetweenShapes, RectangleF rectangleF, CancellationToken cancellationToken)
        {
            int num = 0;
            int percent = 0 / nestingShapeGroups.Count;
            string? message = CommonFunction.GetUIMessageByCurrentSettingLanguage("Creating_PAIRS");
            ReportGroupProgress(percent, string.Empty, message);
            foreach (NestingShapeGroup item in nestingShapeGroups)
            {
                item.CreatePair(distanceBetweenShapes, rectangleF, cancellationToken);
                ThrowIfCancelled();
                num++;
                percent = num * 100 / nestingShapeGroups.Count;
                ReportGroupProgress(percent, string.Empty, message);
            }
            ResetProgress();
            ReportPlaced(0, string.Empty, CommonFunction.GetUIMessageByCurrentSettingLanguage("NESTING_PROGRESS_PLEASE_WAIT"));
        }

        private List<CAMShapeTool> NestFromScratch(ICanvas canvas, List<NestingShapeGroup> lstNestingShapeGroup, List<CAMShapeTool> lstCloseShapes, NestingTaskContext nestingTaskContext)
        {
            if (canvas is not CamCanvas camCanvas)
            {
                return [];
            }
            if (!camCanvas.IsAddPart && !camCanvas.isManualNesting)
            {
                camCanvas.MultiSheetFileNames.ForEach(File.Delete);
                camCanvas.MultiSheetFileNames.Clear();
            }
            remainingGroups.Clear();
            camCanvas.ClearAll();
            camCanvas.PartsCollection.Clear();
            lstNestingShapeGroup = NestingShapesOrderManager.GetOrderedShapesGroup(lstNestingShapeGroup);
            remainingGroups.AddRange(lstNestingShapeGroup);
            canvas.DataModel.Clear();
            taskContextOrNull = nestingTaskContext;
            totalShapeCount = lstCloseShapes.Count;
            double num = halfShapeSpacing * 2.0;
            SizeF arraySize = default;
            camCanvas.CurrentSheetReplicateCount = 1;
            List<CAMShapeTool> camShapes = UniqueShapesAtOrigin(lstCloseShapes);
            PrepareRotations(camShapes);
            bool flag = true;
            while (true)
            {
                if (lstCloseShapes.Count > 0)
                {
                    if (camShapes.Count == 0)
                    {
                        camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                        PrepareRotations(camShapes);
                    }
                    if (flag && camCanvas.DataModel.ActiveDrawingObjects.Count == 0)
                    {
                        camCanvas.InitNewSheet();
                        camCanvas.CreateRemnantMarkingTexts();
                    }
                    placedShapes.AddRange(camCanvas.DataModel.InformerDrawingObjects.Cast<CAMShapeTool>());
                    Dictionary<int, RectangleF> usedAreas = [];
                    while (camShapes.Count > 0)
                    {
                        for (int i = 0; i < lstNestingShapeGroup.Count; i++)
                        {
                            PlaceGroup(i, lstNestingShapeGroup, ref camCanvas, ref lstCloseShapes, ref camShapes, ref arraySize, num, ref usedAreas);
                        }
                    }
                    List<CAMShapeTool> otherCamShapes = UniqueShapes(placedShapes);
                    List<NestingShapeGroup> nestingShapeGroups = [.. lstNestingShapeGroup.Where(nestingShapeGroup => otherCamShapes.Any(camShape => camShape.Id == nestingShapeGroup.Shapes[0].Id))];
                    for (int index = 0; index < nestingShapeGroups.Count; index++)
                    {
                        if (usedAreas.TryGetValue(index, out RectangleF value))
                        {
                            bool flag3 = true;
                            NestingShapeGroup otherNestingShapeGroup = nestingShapeGroups[index];
                            placedGroups.Add(otherNestingShapeGroup);
                            UpdatePossibleQuantity(lstCloseShapes, otherNestingShapeGroup);
                            if (otherNestingShapeGroup.PossibleQuantity != 0 && otherNestingShapeGroup.PossibleQuantity > 0 && flag3)
                            {
                                int possibleQuantity = otherNestingShapeGroup.PossibleQuantity;
                                PlaceRepeatedGroupInArea(ref otherNestingShapeGroup, camCanvas, ref possibleQuantity, value);
                                camCanvas.DoInvalidate();
                                ConsumeGroupByShapeId(possibleQuantity, otherNestingShapeGroup, ref lstCloseShapes);
                                otherNestingShapeGroup.PossibleQuantity -= otherNestingShapeGroup.PossibleQuantity - possibleQuantity;
                            }
                        }
                    }
                    if (camCanvas.DataModel.ActiveDrawingObjects.Count <= 0)
                    {
                        if (sheetNumber == 1)
                        {
                            break;
                        }
                        flag = false;
                        camCanvas.ClearAll();
                        camCanvas.StockSheetId = -1;
                        continue;
                    }
                    camCanvas.CurrentSheetReplicateCount = FillRemainingSpace(camCanvas, ref lstCloseShapes);
                    ReportPlaced(camCanvas.DataModel.ActiveDrawingObjects.Count * (camCanvas.CurrentSheetReplicateCount - 1));
                    camCanvas.DataModel.DeselectedAllShapes();
                    List<CAMShapeTool> thirdCamShapes = SeedNextSheet(ref camCanvas, lstNestingShapeGroup, ref lstCloseShapes, out List<NestingStrip> nestingStrips, out List<CAMShapeTool> fourthCamShapes);
                    NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, sheetOrigin, bool0: false);
                    camCanvas.CurrentSheetName = SaveSheetToTemporaryFile(camCanvas);
                    sheetNumber++;
                    if (remainingGroups.Count > 0)
                    {
                        placedShapes.Clear();
                        usedStrips.Clear();
                        gapFillShapes.Clear();
                        camCanvas.ToolPath.Clear();
                        if (lstCloseShapes.Count > 0)
                        {
                            camCanvas.DataModel.DeleteAllObject(includeInformerlayer: false);
                            camCanvas.CurrentSheetReplicateCount = 1;
                        }
                        if (thirdCamShapes.Count == 0)
                        {
                            continue;
                        }
                        camCanvas.DataModel.DeleteAllObject(includeInformerlayer: false);
                        camCanvas.CurrentSheetReplicateCount = 1;
                        AddAllToSheet(camCanvas, thirdCamShapes);
                        thirdCamShapes.ForEach(RememberPlaced);
                        usedStrips.AddRange(nestingStrips);
                        gapFillShapes.AddRange(fourthCamShapes);
                        camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                        if (lstCloseShapes.Count > 0)
                        {
                            continue;
                        }
                        camCanvas.DataModel.DeselectedAllShapes();
                        NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, sheetOrigin, bool0: false);
                        camCanvas.CurrentSheetName = SaveSheetToTemporaryFile(camCanvas);
                        sheetNumber++;
                    }
                }
                return [.. lstCloseShapes];
            }
            if (nestingTaskContext.NestingCompletedEventArg is { } completed)
            {
                completed.IsOutOfSheet = true;
            }
            return [.. lstCloseShapes];
        }

        private List<CAMShapeTool> NestAddedParts(ICanvas canvas, List<NestingShapeGroup> nestingShapeGroups, List<CAMShapeTool> lstCloseShapes, NestingTaskContext nestingTaskContext, List<string> multiSheetFileNames)
        {
            if (canvas is not CamCanvas camCanvas)
            {
                return [];
            }
            remainingGroups.Clear();
            camCanvas.ClearAll();
            nestingShapeGroups = NestingShapesOrderManager.GetOrderedShapesGroup(nestingShapeGroups);
            remainingGroups.AddRange(nestingShapeGroups);
            canvas.DataModel.Clear();
            taskContextOrNull = nestingTaskContext;
            totalShapeCount = lstCloseShapes.Count;
            double num = halfShapeSpacing * 2.0;
            SizeF arraySize = default;
            camCanvas.CurrentSheetReplicateCount = 1;
            List<CAMShapeTool> camShapes = UniqueShapesAtOrigin(lstCloseShapes);
            PrepareRotations(camShapes);
            bool flag = true;
            while (lstCloseShapes.Count > 0)
            {
                if (camShapes.Count == 0)
                {
                    camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                    PrepareRotations(camShapes);
                }
                if (sheetNumber <= multiSheetFileNames.Count)
                {
                    camCanvas.DataModel.DeleteAllObject();
                    camCanvas.ClearAll();
                    if (flag)
                    {
                        camCanvas.InitNewSheet();
                    }
                    placedShapes.Clear();
                    camCanvas.DataModel.DeleteAllObject();
                    string text = multiSheetFileNames[sheetNumber - 1];
                    int currentSheetReplicateCount = 1;
                    _ = SheetHelper.LoadSheet(text, out SheetInfo? sheetInfo_);
                    foreach (LeadPoint item in (sheetInfo_ ?? throw new UnreachableException("sheetInfo_ has no value.")).ToolPath.Skip(0))
                    {
                        if (item.OriginalDrawObject is CloseShapeTool)
                        {
                            LeadPoint? leadPoint = ((CloseShapeTool)item.OriginalDrawObject).LeadPoint;
                            FlyCutCommand.CleaupAndReset(leadPoint);
                            ((CloseShapeTool)item.OriginalDrawObject).LeadPoint = null;
                        }
                    }
                    placedShapes.AddRange(sheetInfo_.GetAllCamShapes() ?? throw new UnreachableException("The sheet has no active layer."));
                    currentSheetReplicateCount = sheetInfo_.ReplicationCount;
                    camCanvas.CurrentSheetName = text;
                    camCanvas.CurrentSheetReplicateCount = currentSheetReplicateCount;
                    SheetHelper.LoadSheetMarginsToCanvas(camCanvas, sheetInfo_);
                    ReadSheetMargins(camCanvas);
                    SheetHelper.LoadPartSpacingToCanvas(camCanvas, sheetInfo_);
                    if (camCanvas.StockSheetId == -1)
                    {
                        camCanvas.StockSheetId = sheetInfo_.StockSheetId;
                        System.Drawing.SizeF sizeF = sheetInfo_.SheetSize;
                        double num3 = (double)sizeF.Width - leftMargin - rightMargin;
                        double num4 = (double)sizeF.Height - topMargin - bottomMargin;
                        Dispatcher.UIThread.EnsureUIThreadSync(() =>
                        {
                            camCanvas.SetSizeOfCanvas(new SizeF(sizeF.Width, sizeF.Height));
                        });
                        sheetArea = new RectangleF(0.0, 0.0, num3, num4);
                    }
                    camCanvas.RemanantMarkingTexts = sheetInfo_.RemnantTextMarkTools;
                    UnitPoint offSet = new(0.0 - leftMargin, 0.0 - topMargin);
                    foreach (CAMShapeTool camShape in placedShapes)
                    {
                        camShape.Move(offSet);
                        camShape.UpdateMeasurementsAndLocation();
                        if (camShape is IStaticObject)
                        {
                            camCanvas.DataModel.InformerLayer.AddObject(camShape);
                            continue;
                        }
                        camCanvas.DataModel.AddObject(camShape);
                        gapFillShapes.Add(camShape);
                    }
                    camCanvas.DoInvalidate();
                }
                else
                {
                    camCanvas.StockSheetId = -1;
                    camCanvas.CurrentSheetReplicateCount = 1;
                }
                Dictionary<int, RectangleF> usedAreas = [];
                while (camShapes.Count > 0)
                {
                    for (int num5 = 0; num5 < nestingShapeGroups.Count; num5++)
                    {
                        ThrowIfCancelledOn(camCanvas);
                        completeSets.Clear();
                        incompleteSets.Clear();
                        currentStrips.Clear();
                        bool flag2 = true;
                        NestingShapeGroup nextGroup = nestingShapeGroups[num5];
                        placedGroups.Add(nextGroup);
                        UpdatePossibleQuantity(lstCloseShapes, nextGroup);
                        if (nextGroup.PossibleQuantity == 0 || !FitsSheet(nextGroup.Shapes[0]))
                        {
                            continue;
                        }
                        List<CAMShapeTool> shapes = [];
                        nextGroup.Shapes.ForEach(camshapeTool_0 =>
                        {
                            shapes.Add((CAMShapeTool)camshapeTool_0.Clone());
                        });
                        if (placedShapes.Count == 0)
                        {
                            camCanvas.ToolPath.Clear();
                            int placedCount = nextGroup.PossibleQuantity;
                            shapes = [.. nextGroup.Shapes];
                            arraySize = nextGroup.ArrayOffset;
                            if (shapes.Count == 0)
                            {
                                camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                                placedGroups.ForEach(nestingShapeGroup =>
                                {
                                    _ = camShapes.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                });
                                continue;
                            }
                            if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                            {
                                shapes = FillAreaWithCopies(camCanvas, shapes[0], sheetArea, placedCount);
                            }
                            shapes = ArrangeSetWithFallback(shapes, nextGroup.PossibleQuantity, sheetArea, camCanvas, out arraySize);
                            NestRemainderArea(arraySize.Height, arraySize.Width, shapes, camCanvas, ref placedCount);
                            flag2 = false;
                            ConsumeGroupByShapeId(placedCount, nextGroup, ref lstCloseShapes);
                            camCanvas.DoInvalidate();
                            nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - placedCount;
                            if (nextGroup.PossibleQuantity <= 0)
                            {
                                camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                                placedGroups.ForEach(nestingShapeGroup =>
                                {
                                    _ = camShapes.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                });
                            }
                            usedAreas[num5] = RectangleF.Null;
                        }
                        if (nextGroup.PossibleQuantity > 0 && flag2)
                        {
                            int placedCount = nextGroup.PossibleQuantity;
                            PlaceRepeatedGroup(ref nextGroup, camCanvas, ref placedCount);
                            camCanvas.DoInvalidate();
                            ConsumeGroupByShapeId(placedCount, nextGroup, ref lstCloseShapes);
                            nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - placedCount;
                        }
                        if (nextGroup.PossibleQuantity > 0 && flag2)
                        {
                            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(placedShapes);
                            RecordUsedArea(ref usedAreas, num5, boundingRectangleCached);
                            double num6 = boundingRectangleCached.Right + num;
                            RectangleF rectangleF_ = new(num6, sheetArea.Top, sheetArea.Right - num6, sheetArea.Height);
                            int placedCount = nextGroup.PossibleQuantity;
                            if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                            {
                                shapes = FillAreaWithCopies(camCanvas, shapes[0], rectangleF_, placedCount);
                            }
                            shapes = ArrangeSetWithFallback(shapes, placedCount, rectangleF_, camCanvas, out arraySize);
                            if (!TryAddStrip(ref camCanvas, ref shapes, ref placedCount, rectangleF_, arraySize))
                            {
                                camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                                placedGroups.ForEach(nestingShapeGroup =>
                                {
                                    _ = camShapes.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                });
                            }
                            ConsumeGroupByShapeId(placedCount, nextGroup, ref lstCloseShapes);
                            nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - placedCount;
                            camCanvas.DoInvalidate();
                        }
                        FillLastPartGaps(camCanvas, ref lstCloseShapes);
                        camCanvas.DoInvalidate();
                        camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                        placedGroups.ForEach(nestingShapeGroup =>
                        {
                            _ = camShapes.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                        });
                        List<CAMShapeTool> list = [.. lstCloseShapes];
                        FillStripGaps(camCanvas, list, arraySize.Height, arraySize.Width);
                        lstCloseShapes = list;
                        camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                        placedGroups.ForEach(nestingShapeGroup =>
                        {
                            _ = camShapes.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                        });
                        if (currentStrips.Count > 0)
                        {
                            usedStrips.AddRange(currentStrips);
                        }
                    }
                }
                for (int index = 0; index < nestingShapeGroups.Count; index++)
                {
                    if (usedAreas.TryGetValue(index, out RectangleF value))
                    {
                        bool flag3 = true;
                        NestingShapeGroup otherNestingShapeGroup = nestingShapeGroups[index];
                        placedGroups.Add(otherNestingShapeGroup);
                        UpdatePossibleQuantity(lstCloseShapes, otherNestingShapeGroup);
                        if (otherNestingShapeGroup.PossibleQuantity != 0 && otherNestingShapeGroup.PossibleQuantity > 0 && flag3)
                        {
                            int possibleQuantity = otherNestingShapeGroup.PossibleQuantity;
                            PlaceRepeatedGroupInArea(ref otherNestingShapeGroup, camCanvas, ref possibleQuantity, value);
                            camCanvas.DoInvalidate();
                            ConsumeGroupByShapeId(possibleQuantity, otherNestingShapeGroup, ref lstCloseShapes);
                            otherNestingShapeGroup.PossibleQuantity -= otherNestingShapeGroup.PossibleQuantity - possibleQuantity;
                        }
                    }
                }
                if (camCanvas.DataModel.ActiveDrawingObjects.Count > 0)
                {
                    NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, sheetOrigin, bool0: true);
                    camCanvas.CurrentSheetReplicateCount = FillRemainingSpace(camCanvas, ref lstCloseShapes);
                    ReportPlaced(camCanvas.DataModel.ActiveDrawingObjects.Count * (camCanvas.CurrentSheetReplicateCount - 1));
                    camCanvas.DataModel.DeselectedAllShapes();
                    bool flag4 = true;
                    if (multiSheetFileNames.Count > sheetNumber - 1)
                    {
                        OverwriteSheet(multiSheetFileNames[sheetNumber - 1], camCanvas);
                        camCanvas.CurrentSheetName = multiSheetFileNames[sheetNumber - 1];
                        flag4 = false;
                    }
                    else
                    {
                        camCanvas.CurrentSheetName = SaveSheetToTemporaryFile(camCanvas);
                    }
                    sheetNumber++;
                    if (remainingGroups.Count <= 0 || lstCloseShapes.Count == 0)
                    {
                        break;
                    }
                    if (sheetNumber > multiSheetFileNames.Count)
                    {
                        List<CAMShapeTool> otherCamShapes = [];
                        List<NestingStrip> nestingStrips = [];
                        List<CAMShapeTool> thirdCamShapes = [];
                        if (flag4)
                        {
                            NestingHelper.MoveShapesToZeroLocation(camCanvas.ActiveWithInformerDrawingObjects.Cast<CAMShapeTool>());
                            otherCamShapes = SeedNextSheet(ref camCanvas, nestingShapeGroups, ref lstCloseShapes, out nestingStrips, out thirdCamShapes);
                            NestingHelper.MoveShapesToZeroLocation(otherCamShapes);
                        }
                        placedShapes.Clear();
                        usedStrips.Clear();
                        gapFillShapes.Clear();
                        camCanvas.DataModel.DeleteAllObject();
                        camCanvas.CurrentSheetReplicateCount = 1;
                        camCanvas.SetDefaultOriginPoint();
                        AddAllToSheet(camCanvas, otherCamShapes);
                        otherCamShapes.ForEach(RememberPlaced);
                        usedStrips.AddRange(nestingStrips);
                        gapFillShapes.AddRange(thirdCamShapes);
                    }
                    else
                    {
                        placedShapes.Clear();
                        usedStrips.Clear();
                        gapFillShapes.Clear();
                    }
                    camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                    placedGroups.Clear();
                    if (lstCloseShapes.Count == 0)
                    {
                        NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, sheetOrigin, bool0: true);
                        camCanvas.DataModel.DeselectedAllShapes();
                        camCanvas.CurrentSheetName = SaveSheetToTemporaryFile(camCanvas);
                        sheetNumber++;
                        break;
                    }
                }
                else
                {
                    flag = false;
                    camCanvas.ClearAll();
                    camCanvas.StockSheetId = -1;
                    placedShapes.Clear();
                    usedStrips.Clear();
                    gapFillShapes.Clear();
                    camCanvas.DataModel.DeleteAllObject();
                    camCanvas.CurrentSheetReplicateCount = 1;
                    placedGroups.Clear();
                    sheetNumber++;
                }
            }
            return [.. lstCloseShapes];
        }

        private List<CAMShapeTool> SeedNextSheet(ref CamCanvas camCanvas, List<NestingShapeGroup> nestingShapeGroups, ref List<CAMShapeTool> lstCloseShapes, out List<NestingStrip> nestingStrips, out List<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> list = [.. lstCloseShapes];
            List<CAMShapeTool> otherCamShapes = [];
            nestingStrips = [];
            camShapes = [];
            placedGroups.Clear();
            List<CAMShapeTool> source = UniqueShapes([.. camCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()]);
            source = [.. source.Select(cAMShapeTool => (CAMShapeTool)cAMShapeTool.Clone())];
            source.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.RotateShape(cAMShapeTool.RotationAngle, cAMShapeTool.BoundingBoxCenter);
            });
            source = UniqueShapes(source);
            List<CAMShapeTool> thirdCamShapes = [];
            foreach (NestingShapeGroup item in nestingShapeGroups)
            {
                CAMShapeTool camShape = item.Shapes[0];
                int num = source.FindIndex(cAMShapeTool => cAMShapeTool.Id == camShape.Id);
                if (num != -1)
                {
                    thirdCamShapes.Add(source[num]);
                }
            }
            source = [.. thirdCamShapes];
            for (int num2 = 0; num2 < source.Count; num2++)
            {
                CAMShapeTool otherCamShape = source[num2];
                int num3 = Enumerable.Count(list, cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id);
                if (num3 == 0)
                {
                    break;
                }
                bool flag = false;
                bool flag2 = false;
                int int_0 = Enumerable.Count(gapFillShapes, cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id);
                if (int_0 > num3)
                {
                    int_0 = num3;
                    flag = true;
                }
                if (int_0 > 0 && num2 > 0)
                {
                    flag2 = true;
                    List<CAMShapeTool> collection = [.. from cAMShapeTool in gapFillShapes.Where(cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id).Take(int_0)
                                                     select (CAMShapeTool)cAMShapeTool.Clone()];
                    camShapes.AddRange(collection);
                    otherCamShapes.AddRange(collection);
                    List<CAMShapeTool> fourthCamShapes = [.. list.Where(cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id)];
                    _ = list.RemoveAll(cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id);
                    fourthCamShapes.RemoveRange(0, int_0);
                    list.AddRange(fourthCamShapes);
                    if (flag)
                    {
                        break;
                    }
                    num3 -= int_0;
                }
                List<NestingStrip> otherNestingStrips = StripsStartingWith(usedStrips, otherCamShape);
                otherNestingStrips.ForEach(class383_0 =>
                {
                    class383_0.Cells.ForEach(cell =>
                    {
                        cell.Shapes.ForEach(cAMShapeTool =>
                        {
                            if (cAMShapeTool.Id == otherCamShape.Id)
                            {
                                int_0++;
                            }
                        });
                    });
                });
                foreach (NestingStrip nestingStrip in otherNestingStrips)
                {
                    NestingStrip @class = new();
                    foreach (NestingCell nestingCell in nestingStrip.Cells)
                    {
                        NestingCell class2 = new();
                        for (int num4 = 0; num4 < nestingCell.Shapes.Count; num4++)
                        {
                            CAMShapeTool thirdCamShape = nestingCell.Shapes[num4];
                            if (!Enumerable.Any(list, cAMShapeTool => cAMShapeTool.Id == thirdCamShape.Id))
                            {
                                break;
                            }
                            flag2 = true;
                            class2.Add((CAMShapeTool)thirdCamShape.Clone());
                            _ = list.Remove(list.First(cAMShapeTool => cAMShapeTool.Id == thirdCamShape.Id));
                            otherCamShapes.Add((CAMShapeTool)thirdCamShape.Clone());
                            if (thirdCamShape.Id == otherCamShape.Id)
                            {
                                num3--;
                            }
                            if (num3 == 0 && num4 < nestingCell.Shapes.Count - 1 && nestingCell.Shapes[num4 + 1].Id == otherCamShape.Id)
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (class2.Shapes.Count > 0)
                        {
                            @class.Add(class2);
                        }
                        if (!flag)
                        {
                            flag = num3 == 0;
                        }
                        if (flag)
                        {
                            break;
                        }
                    }
                    if (@class.Cells.Count > 0)
                    {
                        nestingStrips.Add(@class);
                    }
                    if (flag)
                    {
                        break;
                    }
                }
                if (flag2)
                {
                    FillRemainingPartGaps(camCanvas, otherCamShapes, otherCamShape, list);
                }
                placedGroups.Add(remainingGroups.First(nestingShapeGroup => nestingShapeGroup.Shapes[0].Id == otherCamShape.Id));
                if (flag)
                {
                    break;
                }
            }
            lstCloseShapes = list;
            return otherCamShapes;
        }

        private static List<NestingStrip> StripsStartingWith(List<NestingStrip> nestingStrips, CAMShapeTool camShape)
        {
            List<NestingStrip> list = [];
            return [.. nestingStrips.Where(class383_0 => class383_0.Cells[0].Shapes[0].Id == camShape.Id)];
        }
    }
}
