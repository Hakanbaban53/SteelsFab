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

namespace SteelsFab.CadCam.CAM.Nesting.Algorithms
{
    internal class PipeQuickFitNestingAlgorithm : QuickFitNestingAlgorithm, IGroupedNestingAlgorithm
    {
        private protected override bool StopsAtSheetEdge => true;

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
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShape, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
                            double verticalDistance = shapeIntersectionResult.VerticalDistance;
                            NestingHelper.MoveShapeToResolveIntersection(camshapeTool0, verticalDistance, verticalScanDistance);
                            if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool0))
                            {
                                NestingHelper.MoveShapeToAbsoluteLocation(camshapeTool0, camshapeTool0.CurrentLocation.Left + horizontalScanDistance, currentLocation.Location.Y);
                            }
                            if (camshapeTool0.CurrentLocation.Right > currentLocation.Right)
                            {
                                double overhangWidth = camshapeTool0.CurrentLocation.Right - currentLocation.Right;
                                double overhangHeight = 0.0 - camshapeTool0.CurrentLocation.Bottom + currentLocation.Bottom;
                                double rightStripArea = overhangWidth * currentLocation.Height;
                                double topStripArea = (camshapeTool0.CurrentLocation.Width - overhangWidth) * overhangHeight;
                                if (!(rightStripArea <= topStripArea))
                                {
                                    return false;
                                }
                            }
                            camshapeTool0.UpdateMeasurementsAndLocation();
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShape, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
                        }
                        camshapeTool0.Move(camshapeTool0.DistanceOffset);
                        camshapeTool0.DistanceOffset = new UnitPoint(0.0, 0.0);
                        camshapeTool0.UpdateMeasurements();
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
                                    camshapeTool0.UpdateMeasurementsAndLocation();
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

        public List<CAMShapeTool> StartNestingMain(List<NestingShapeGroup> lstNestingShapeGroup, List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext)
        {
            ArgumentNullException.ThrowIfNull(lstNestingShapeGroup);
            ArgumentNullException.ThrowIfNull(lstCloseShapes);
            ArgumentNullException.ThrowIfNull(canvas);
            ArgumentNullException.ThrowIfNull(nestingTaskContext);
            CamCanvas wPFCamCanvas = nestingCanvasOrNull = canvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.");
            bool isAddPart = wPFCamCanvas.IsAddPart;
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
            ThrowIfCancelled();
            List<CAMShapeTool> list;
            list = NestOnPipe(canvas, lstNestingShapeGroup, lstCloseShapes, nestingTaskContext);
            NestingHelper.ClearRotationCache();
            return list;
        }

        private void TurnPipeSheet(bool rotateParts)
        {
            if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
            {
                SwapSideMargins();
                if (rotateParts)
                {
                    RotatePartsHalfTurn();
                }
            }
        }

        private void SwapSideMargins()
        {
            (rightMargin, leftMargin) = (leftMargin, rightMargin);
            sheetOrigin = new UnitPoint(leftMargin, bottomMargin);
        }

        private void RotatePartsHalfTurn()
        {
            double sheetWidth = NestingCanvas.ConfigurationSettings.SheetWidth;
            double sheetHeight = NestingCanvas.ConfigurationSettings.SheetHeight;
            UnitPoint unitPoint = new(sheetWidth / 2.0, sheetHeight / 2.0);
            List<CAMShapeTool> list = [.. NestingCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()];
            RotationHelper.RotateParts(NestingCanvas, list, 180.0, unitPoint, isUndoable: false, includeLeads: false, keepSelection: false);
        }

        private List<CAMShapeTool> NestOnPipe(ICanvas canvas, List<NestingShapeGroup> lstNestingShapeGroup, List<CAMShapeTool> lstCloseShapes, NestingTaskContext nestingTaskContext)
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
            SizeF sizeF = default;
            camCanvas.CurrentSheetReplicateCount = 1;
            List<CAMShapeTool> camShapes = UniqueShapesAtOrigin(lstCloseShapes);
            PrepareRotations(camShapes);
            bool flag = true;
            while (true)
            {
                if (lstCloseShapes.Count > 0)
                {
                    TurnPipeSheet(rotateParts: false);
                    if (camShapes.Count == 0)
                    {
                        camShapes = UniqueShapesAtOrigin(lstCloseShapes);
                        PrepareRotations(camShapes);
                    }
                    if (flag && camCanvas.DataModel.ActiveDrawingObjects.Count == 0)
                    {
                        camCanvas.InitNewSheet();
                    }
                    placedShapes.AddRange(camCanvas.DataModel.InformerDrawingObjects.Cast<CAMShapeTool>());
                    Dictionary<int, RectangleF> lookup3 = [];
                    while (camShapes.Count > 0)
                    {
                        for (int i = 0; i < lstNestingShapeGroup.Count; i++)
                        {
                            PlaceGroup(i, lstNestingShapeGroup, ref camCanvas, ref lstCloseShapes, ref camShapes, ref sizeF, num, ref lookup3);
                        }
                    }
                    List<CAMShapeTool> otherCamShapes = UniqueShapes(placedShapes);
                    List<NestingShapeGroup> nestingShapeGroups = [.. lstNestingShapeGroup.Where(nestingShapeGroup => otherCamShapes.Any(camShape => camShape.Id == nestingShapeGroup.Shapes[0].Id))];
                    for (int index = 0; index < nestingShapeGroups.Count; index++)
                    {
                        if (lookup3.TryGetValue(index, out RectangleF value))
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
                    TurnPipeSheet(rotateParts: true);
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
                        TurnPipeSheet(rotateParts: false);
                        NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, sheetOrigin, applyInformers: false);
                        TurnPipeSheet(rotateParts: true);
                        camCanvas.CurrentSheetName = SaveSheetToTemporaryFile(camCanvas);
                        sheetNumber++;
                    }
                    else
                    {
                        camCanvas.DoInvalidate();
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
    }
}
