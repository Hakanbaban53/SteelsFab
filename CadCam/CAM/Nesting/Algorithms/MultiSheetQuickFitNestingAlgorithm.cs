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

        private protected override bool FitInsideShapeHoleQuicklyExtendedForExcluded(CAMShapeTool camshapeTool0, CloseShapeTool closeShape, IReadOnlyList<CAMShapeTool> camShapes)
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
                                NestingHelper.MoveShapeToAbsoluteLocation(camshapeTool0, camshapeTool0.CurrentLocation.Left + horizontalScanDistance, currentLocation.Location.Y);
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
                                    NestingHelper.MoveShapeToAbsoluteLocation(camshapeTool0, camshapeTool0.CurrentLocation.Left + horizontalScanDistance, currentLocation.Location.Y);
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
                    NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, sheetOrigin, applyInformers: true);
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
