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

        private protected override void OnHoleCandidateRejected(CAMShapeTool candidate)
        {
            candidate.UpdateMeasurementsAndLocation();
        }

        private protected override void NestRemainderArea(double sizeHeight, double sizeWidth, IEnumerable<CAMShapeTool> available, CamCanvas camCanvas, ref int placedCount)
        {
            if (sizeWidth == 0.0)
            {
                return;
            }
            base.NestRemainderArea(sizeHeight, sizeWidth, available, camCanvas, ref placedCount);
        }

        private protected override bool FitInsideShapeHoleQuicklyExtendedForExcluded(CAMShapeTool camShapeTool, CloseShapeTool closeShape, IReadOnlyList<CAMShapeTool> camShapes)
        {
            bool flag = false;
            ArgumentNullException.ThrowIfNull(closeShape);
            RectangleF currentLocation = closeShape.CurrentLocation;
            _ = (int)currentLocation.Bottom;
            while (true)
            {
                ArgumentNullException.ThrowIfNull(camShapeTool);
                if (closeShape.CurrentLocation.ContainsIn4Precision(camShapeTool.CurrentLocation))
                {
                    if (closeShape.Area() >= camShapeTool.Area())
                    {
                        ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShape, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide && flag)
                        {
                            break;
                        }
                        while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.IsInSide)
                        {
                            ThrowIfCancelled();
                            double verticalDistance = shapeIntersectionResult.VerticalDistance;
                            NestingHelper.MoveShapeToResolveIntersection(camShapeTool, verticalDistance, verticalScanDistance);
                            if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camShapeTool))
                            {
                                NestingHelper.MoveShapeToAbsoluteLocation(camShapeTool, camShapeTool.CurrentLocation.Left + horizontalScanDistance, currentLocation.Location.Y);
                            }
                            if (camShapeTool.CurrentLocation.Right > currentLocation.Right)
                            {
                                double overhangWidth = camShapeTool.CurrentLocation.Right - currentLocation.Right;
                                double overhangHeight = 0.0 - camShapeTool.CurrentLocation.Bottom + currentLocation.Bottom;
                                double rightStripArea = overhangWidth * currentLocation.Height;
                                double topStripArea = (camShapeTool.CurrentLocation.Width - overhangWidth) * overhangHeight;
                                if (!(rightStripArea <= topStripArea))
                                {
                                    return false;
                                }
                            }
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShape, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                        }
                        ArgumentNullException.ThrowIfNull(camShapes);
                        for (int i = 0; i < camShapes.Count; i++)
                        {
                            ThrowIfCancelled();
                            CAMShapeTool cAMShapeTool = camShapes[i];
                            if (!cAMShapeTool.CurrentLocation.IntersectsWith(camShapeTool.CurrentLocation))
                            {
                                continue;
                            }
                            ShapeIntersectionResult otherShapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                            if (otherShapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.NotIntersect)
                            {
                                continue;
                            }
                            while (otherShapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.NotIntersect)
                            {
                                ThrowIfCancelled();
                                NestingHelper.MoveShapeToResolveIntersection(camShapeTool, otherShapeIntersectionResult.VerticalDistance, verticalScanDistance);
                                if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camShapeTool))
                                {
                                    NestingHelper.MoveShapeToAbsoluteLocation(camShapeTool, camShapeTool.CurrentLocation.Left + horizontalScanDistance, currentLocation.Location.Y);
                                }
                                if (camShapeTool.CurrentLocation.Right <= currentLocation.Right)
                                {
                                    otherShapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuicklyExtended(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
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
            NestingHelper.ClearRotationCache();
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
                            bool canPlaceGroup = true;
                            NestingShapeGroup otherNestingShapeGroup = nestingShapeGroups[index];
                            placedGroups.Add(otherNestingShapeGroup);
                            UpdatePossibleQuantity(lstCloseShapes, otherNestingShapeGroup);
                            if (otherNestingShapeGroup.PossibleQuantity != 0 && otherNestingShapeGroup.PossibleQuantity > 0 && canPlaceGroup)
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
                    List<CAMShapeTool> thirdCamShapes = SeedNextSheet(camCanvas, lstNestingShapeGroup, ref lstCloseShapes, out List<NestingStrip> nestingStrips, out List<CAMShapeTool> fourthCamShapes);
                    NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, sheetOrigin, applyInformers: false);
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
                        NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, sheetOrigin, applyInformers: false);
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
                    _ = SheetHelper.LoadSheet(text, out SheetInfo? sheetInfo);
                    foreach (LeadPoint item in (sheetInfo ?? throw new UnreachableException("sheetInfo_ has no value.")).ToolPath.Skip(0))
                    {
                        if (item.OriginalDrawObject is CloseShapeTool)
                        {
                            LeadPoint? leadPoint = ((CloseShapeTool)item.OriginalDrawObject).LeadPoint;
                            FlyCutCommand.CleaupAndReset(leadPoint);
                            ((CloseShapeTool)item.OriginalDrawObject).LeadPoint = null;
                        }
                    }
                    placedShapes.AddRange(sheetInfo.GetAllCamShapes() ?? throw new UnreachableException("The sheet has no active layer."));
                    currentSheetReplicateCount = sheetInfo.ReplicationCount;
                    camCanvas.CurrentSheetName = text;
                    camCanvas.CurrentSheetReplicateCount = currentSheetReplicateCount;
                    SheetHelper.LoadSheetMarginsToCanvas(camCanvas, sheetInfo);
                    ReadSheetMargins(camCanvas);
                    SheetHelper.LoadPartSpacingToCanvas(camCanvas, sheetInfo);
                    if (camCanvas.StockSheetId == -1)
                    {
                        camCanvas.StockSheetId = sheetInfo.StockSheetId;
                        System.Drawing.SizeF sizeF = sheetInfo.SheetSize;
                        double innerWidth = (double)sizeF.Width - leftMargin - rightMargin;
                        double innerHeight = (double)sizeF.Height - topMargin - bottomMargin;
                        Dispatcher.UIThread.EnsureUIThreadSync(() =>
                        {
                            camCanvas.SetSizeOfCanvas(new SizeF(sizeF.Width, sizeF.Height));
                        });
                        sheetArea = new RectangleF(0.0, 0.0, innerWidth, innerHeight);
                    }
                    camCanvas.RemanantMarkingTexts = sheetInfo.RemnantTextMarkTools;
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
                    for (int groupIndex = 0; groupIndex < nestingShapeGroups.Count; groupIndex++)
                    {
                        ThrowIfCancelledOn(camCanvas);
                        completeSets.Clear();
                        incompleteSets.Clear();
                        currentStrips.Clear();
                        bool hasNoEarlierGroup = true;
                        NestingShapeGroup nextGroup = nestingShapeGroups[groupIndex];
                        placedGroups.Add(nextGroup);
                        UpdatePossibleQuantity(lstCloseShapes, nextGroup);
                        if (nextGroup.PossibleQuantity == 0 || !FitsSheet(nextGroup.Shapes[0]))
                        {
                            continue;
                        }
                        List<CAMShapeTool> shapes = [];
                        nextGroup.Shapes.ForEach(otherCamShape =>
                        {
                            shapes.Add((CAMShapeTool)otherCamShape.Clone());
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
                                    _ = camShapes.RemoveAll(secondCamShape => secondCamShape.Id == nestingShapeGroup.Shapes[0].Id);
                                });
                                continue;
                            }
                            if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                            {
                                shapes = FillAreaWithCopies(camCanvas, shapes[0], sheetArea, placedCount);
                            }
                            shapes = ArrangeSetWithFallback(shapes, nextGroup.PossibleQuantity, sheetArea, camCanvas, out arraySize);
                            NestRemainderArea(arraySize.Height, arraySize.Width, shapes, camCanvas, ref placedCount);
                            hasNoEarlierGroup = false;
                            ConsumeGroupByShapeId(placedCount, nextGroup, ref lstCloseShapes);
                            camCanvas.DoInvalidate();
                            nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - placedCount;
                            if (nextGroup.PossibleQuantity <= 0)
                            {
                                camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                                placedGroups.ForEach(nestingShapeGroup =>
                                {
                                    _ = camShapes.RemoveAll(thirdCamShape => thirdCamShape.Id == nestingShapeGroup.Shapes[0].Id);
                                });
                            }
                            usedAreas[groupIndex] = RectangleF.Null;
                        }
                        if (nextGroup.PossibleQuantity > 0 && hasNoEarlierGroup)
                        {
                            int placedCount = nextGroup.PossibleQuantity;
                            PlaceRepeatedGroup(ref nextGroup, camCanvas, ref placedCount);
                            camCanvas.DoInvalidate();
                            ConsumeGroupByShapeId(placedCount, nextGroup, ref lstCloseShapes);
                            nextGroup.PossibleQuantity -= nextGroup.PossibleQuantity - placedCount;
                        }
                        if (nextGroup.PossibleQuantity > 0 && hasNoEarlierGroup)
                        {
                            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(placedShapes);
                            RecordUsedArea(ref usedAreas, groupIndex, boundingRectangleCached);
                            double remainingLeft = boundingRectangleCached.Right + num;
                            RectangleF rectangleF = new(remainingLeft, sheetArea.Top, sheetArea.Right - remainingLeft, sheetArea.Height);
                            int placedCount = nextGroup.PossibleQuantity;
                            if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                            {
                                shapes = FillAreaWithCopies(camCanvas, shapes[0], rectangleF, placedCount);
                            }
                            shapes = ArrangeSetWithFallback(shapes, placedCount, rectangleF, camCanvas, out arraySize);
                            if (!TryAddStrip(ref camCanvas, ref shapes, ref placedCount, rectangleF, arraySize))
                            {
                                camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                                placedGroups.ForEach(nestingShapeGroup =>
                                {
                                    _ = camShapes.RemoveAll(fourthCamShape => fourthCamShape.Id == nestingShapeGroup.Shapes[0].Id);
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
                            _ = camShapes.RemoveAll(fifthCamShape => fifthCamShape.Id == nestingShapeGroup.Shapes[0].Id);
                        });
                        List<CAMShapeTool> list = [.. lstCloseShapes];
                        FillStripGaps(camCanvas, list, arraySize.Height, arraySize.Width);
                        lstCloseShapes = list;
                        camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                        placedGroups.ForEach(nestingShapeGroup =>
                        {
                            _ = camShapes.RemoveAll(sixthCamShape => sixthCamShape.Id == nestingShapeGroup.Shapes[0].Id);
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
                        bool canPlaceGroup = true;
                        NestingShapeGroup otherNestingShapeGroup = nestingShapeGroups[index];
                        placedGroups.Add(otherNestingShapeGroup);
                        UpdatePossibleQuantity(lstCloseShapes, otherNestingShapeGroup);
                        if (otherNestingShapeGroup.PossibleQuantity != 0 && otherNestingShapeGroup.PossibleQuantity > 0 && canPlaceGroup)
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
                    NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, sheetOrigin, applyInformers: true);
                    camCanvas.CurrentSheetReplicateCount = FillRemainingSpace(camCanvas, ref lstCloseShapes);
                    ReportPlaced(camCanvas.DataModel.ActiveDrawingObjects.Count * (camCanvas.CurrentSheetReplicateCount - 1));
                    camCanvas.DataModel.DeselectedAllShapes();
                    bool isFirstPending = true;
                    if (multiSheetFileNames.Count > sheetNumber - 1)
                    {
                        OverwriteSheet(multiSheetFileNames[sheetNumber - 1], camCanvas);
                        camCanvas.CurrentSheetName = multiSheetFileNames[sheetNumber - 1];
                        isFirstPending = false;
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
                        if (isFirstPending)
                        {
                            NestingHelper.MoveShapesToZeroLocation(camCanvas.ActiveWithInformerDrawingObjects.Cast<CAMShapeTool>());
                            otherCamShapes = SeedNextSheet(camCanvas, nestingShapeGroups, ref lstCloseShapes, out nestingStrips, out thirdCamShapes);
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
                        NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, sheetOrigin, applyInformers: true);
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
    }
}
