using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using Vector2 = System.Numerics.Vector2;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CopyAsArrayCommand : BaseCommand
    {

        private UnitPoint arrayOrigin;

        private double cellHeight;

        private double cellWidth;

        private double singleRowCellWidth;

        private bool isPreviewing;

        private List<double> cellWidths = [];

        private List<CAMShapeTool> originals = [];

        private ICanvasLayer? canvasLayer;

        private ICanvasLayer TemporaryLayer => canvasLayer ?? throw new UnreachableException("The command has no canvas.");

        public override CommonCanvas CurrentCanvas
        {
            get => base.CurrentCanvas;
            set
            {
                base.CurrentCanvas = value;
                canvasLayer = base.CurrentCanvas.DataModel.TemporaryLayer;
            }
        }

        public event EventHandler? OnManualNestingPartCopyAsArray;

        public override void Execute()
        {
            if (CanExecute())
            {
                if (originals.IsNullOrEmpty())
                {
                    originals = [.. CurrentCanvas.DataModel.GetSelectedObjects(ExcludedShapeTypes()).Cast<CAMShapeTool>()];
                }
                if (!ValidateSelectedParts())
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("INSUFFICIENT_COPYASARRAY_PARTS"), CommonFunction.GetUIMessage("INVALID_COPYASARRAY_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return;
                }
                StartPreview();
                CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayMove;
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            if (originals.IsNullOrEmpty())
            {
                originals = [.. CurrentCanvas.DataModel.GetSelectedObjects(ExcludedShapeTypes()).Cast<CAMShapeTool>()];
            }
            if (!ValidateSelectedParts())
            {
                return;
            }
            MousePoint = mousePoint;
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayMove;
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    if (!isPreviewing)
                    {
                        StartPreview();
                    }
                    else
                    {
                        UpdatePreview();
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    PlaceCopies();
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
            CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            if (originals.IsNullOrEmpty())
            {
                originals = [.. CurrentCanvas.DataModel.GetSelectedObjects(ExcludedShapeTypes()).Cast<CAMShapeTool>()];
            }
            if (!ValidateSelectedParts())
            {
                return;
            }
            MousePoint = mousePoint;
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayMove;
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    if (!isPreviewing)
                    {
                        StartPreview();
                    }
                    else
                    {
                        UpdatePreview();
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    PlaceCopies();
                    CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayEnd;
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
            CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
        }

        public override void Cancel()
        {
            TemporaryLayer.DeleteAll();
            CurrentCanvas.DataModel.DrawingObjects.Where(drawObject => drawObject.IsCopyAsArrayObject).ToList().ForEach(CurrentCanvas.DataModel.DeleteObject);
            originals.ForEach(original =>
            {
                original.IsCopyAsArrayOriginal = false;
            });
            originals.ForEach(original =>
            {
                original.ShapeParam.Layer = CurrentCanvas.DataModel.ActiveLayer;
            });
            originals.Clear();
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return false;
            }
            return true;
        }

        public CopyAsArrayCommand()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayStart;
        }

        private void StartPreview()
        {
            List<CAMShapeTool> list = [.. originals];
            if (list.Count == 0)
            {
                return;
            }
            CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData = new CopyArrayCommandData();
            CurrentCanvas.DataModel.TemporaryLayer.DeleteAll();
            foreach (CAMShapeTool item in originals)
            {
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.TemporaryLayer, item.Clone());
            }
            MeasureCells(list);
            isPreviewing = true;
        }

        private bool ValidateSelectedParts()
        {
            if (CurrentCanvas is CamCanvas canvas && HasAvailableParts(canvas, originals))
            {
                return true;
            }

            if (isPreviewing)
            {
                ClearPreview();
            }
            return false;
        }

        private void MeasureCells(IEnumerable<CAMShapeTool> camShapes)
        {
            cellWidths = [];
            Stopwatch stopwatch = new();
            stopwatch.Start();
            SizeF sizeForCopyAsArrayCommand = CopyAsArrayHelper.GetSizeForCopyAsArrayCommand(camShapes);
            SizeF sizeForCopyAsArraySingleRow = CopyAsArrayHelper.GetSizeForCopyAsArraySingleRow(camShapes);
            stopwatch.Stop();
            string value = $"Time elapsed: {stopwatch.Elapsed:hh\\:mm\\:ss\\:fffff}";
            Console.WriteLine(value);
            cellHeight = sizeForCopyAsArrayCommand.Height;
            cellWidth = sizeForCopyAsArrayCommand.Width;
            singleRowCellWidth = sizeForCopyAsArraySingleRow.Width;
            cellWidths.Clear();
            cellWidths.Add(singleRowCellWidth);
            cellWidths.Add(cellWidth);
            foreach (CAMShapeTool item in camShapes)
            {
                item.IsCopyAsArrayOriginal = true;
            }
        }

        private void UpdatePreview()
        {
            if (originals.IsNullOrEmpty())
            {
                return;
            }
            List<CAMShapeTool> list = [.. originals];
            RectangleLight boundingRectangleLightIncludingBevel = RectangleHelper.GetBoundingRectangleLightIncludingBevel(list);
            Dictionary<string, int>? limits = GetArrayPartLimits(list, out Dictionary<IPartInfo, int> partCounts);
            if (limits is not { Count: > 0 })
            {
                ClearPreview();
                return;
            }
            Dictionary<string, int> countByPart = partCounts.ToDictionary(offset => offset.Key.RequireData(), offset => offset.Value, StringComparer.OrdinalIgnoreCase);
            int copies = limits.Min(limit => limit.Value);
            for (int i = 0; i < limits.Count; i++)
            {
                string key = limits.Keys.ElementAt(i);
                limits[key] = copies * countByPart[key];
            }
            double left = boundingRectangleLightIncludingBevel.Left;
            double top = boundingRectangleLightIncludingBevel.Top;
            double right = boundingRectangleLightIncludingBevel.Right;
            double bottom = boundingRectangleLightIncludingBevel.Bottom;
            arrayOrigin = new UnitPoint(left, top);
            double stepY = cellHeight;
            double stepX = cellWidth;
            UnitPoint sheetOrigin = new(0.0, 0.0);
            if (MousePoint.XWhole < sheetOrigin.X)
            {
                MousePoint = new UnitPoint(sheetOrigin.X, MousePoint.YWhole);
            }
            if (MousePoint.YWhole < sheetOrigin.Y)
            {
                MousePoint = new UnitPoint(MousePoint.XWhole, sheetOrigin.Y);
            }
            int directionY = (!(MousePoint.YWhole < arrayOrigin.YWhole)) ? 1 : (-1);
            int directionX = (!(MousePoint.XWhole < arrayOrigin.XWhole)) ? 1 : (-1);
            double distanceY = Math.Abs(MousePoint.YWhole - arrayOrigin.YWhole);
            double distanceX = Math.Abs(MousePoint.XWhole - arrayOrigin.XWhole);
            int rows = Convert.ToInt32(Math.Ceiling(distanceY / stepY));
            if (rows == 0)
            {
                return;
            }
            if (CurrentCanvas is CamCanvas wPFCamCanvas)
            {
                double usableHeight = wPFCamCanvas.ConfigurationSettings.SheetHeight - wPFCamCanvas.ConfigurationSettings.SheetTopMargin - wPFCamCanvas.ConfigurationSettings.SheetBottomMargin;
                if (rows * stepY > usableHeight)
                {
                    rows--;
                }
                if (rows == 0)
                {
                    return;
                }
            }
            stepX = cellWidths[Math.Min(rows, cellWidths.Count) - 1];
            int columns = Convert.ToInt32(Math.Ceiling(distanceX / stepX));
            if (columns == 0)
            {
                return;
            }
            UnitPoint step = new(directionX * stepX, directionY * stepY);
            Dictionary<Vector2, int> bitmapOffsets = [];
            List<List<Tuple<string, UnitPoint>>> shapeOffsetsByGroup = [];
            for (int column = 0; column < columns; column++)
            {
                double x = arrayOrigin.XWhole + (step.XWhole * column);
                if ((x + (right - left)).GreaterThanInP4(CurrentCanvas.ObjConfiguration.SheetWidth - CurrentCanvas.ObjConfiguration.SheetRightMargin) || x.LessThanInP4(CurrentCanvas.ObjConfiguration.SheetLeftMargin / 2.0))
                {
                    break;
                }
                for (int row = 0; row < rows; row++)
                {
                    if (row == 0 && column == 0)
                    {
                        continue;
                    }
                    double y = arrayOrigin.YWhole + (step.YWhole * row);
                    if ((y + (bottom - top)).GreaterThanInP4(CurrentCanvas.ObjConfiguration.SheetHeight - CurrentCanvas.ObjConfiguration.SheetTopMargin) || y.LessThanInP4(CurrentCanvas.ObjConfiguration.SheetBottomMargin / 2.0))
                    {
                        break;
                    }
                    List<Tuple<string, UnitPoint>> groupOffsets = [];
                    UnitPoint offset = new(x - left, y - top);
                    for (int i = 0; i < list.Count; i++)
                    {
                        CAMShapeTool original = list[i];
                        if (original.Data is not string partKey || !limits.TryGetValue(partKey, out int remaining) || remaining <= 0)
                        {
                            break;
                        }
                        Vector2 bitmapKey = new((float)offset.XWhole, 0f - (float)offset.YWhole);
                        _ = bitmapOffsets.TryAdd(bitmapKey, row);
                        groupOffsets.Add(new Tuple<string, UnitPoint>(original.UniqueID, offset));
                        limits[partKey] = remaining - 1;
                    }
                    shapeOffsetsByGroup.Add(groupOffsets);
                }
            }
            if (CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData == null)
            {
                CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData = new CopyArrayCommandData();
            }
            CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData.BitmapOffsets = bitmapOffsets;
            CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData.ShapeOffsetsByGroup = shapeOffsetsByGroup;
            CurrentCanvas.DoInvalidate();
        }

        private void PlaceCopies()
        {
            List<List<Tuple<string, UnitPoint>>>? shapeOffsetsByGroup = CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData?.ShapeOffsetsByGroup;
            if (shapeOffsetsByGroup == null || shapeOffsetsByGroup.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> copies = [];
            foreach (List<Tuple<string, UnitPoint>> groupOffsets in shapeOffsetsByGroup)
            {
                List<CAMShapeTool> camShapes = [];
                using (List<Tuple<string, UnitPoint>>.Enumerator enumerator = groupOffsets.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<CAMShapeTool, bool>? func = null;
                        Tuple<string, UnitPoint> current = enumerator.Current;
                        List<CAMShapeTool> source = originals;
                        func = original => original.UniqueID == current.Item1;
                        CAMShapeTool? original = source.SingleOrDefault(func);
                        if (original != null)
                        {
                            CAMShapeTool copy = (CAMShapeTool)original.Clone();
                            UnitPoint item = current.Item2;
                            copy.Move(item);
                            copy.OffsettedPart = original.OffsettedPart?.CloneWithSameId(bool0: true);
                            if (copy.OffsettedPart != null)
                            {
                                copy.OffsettedPart.Move(item);
                                copy.OffsettedPart.MoveBevelCloseShape(item);
                            }
                            copy.IsCopyAsArrayObject = true;
                            copy.UpdateMeasurementsAndLocation();
                            CurrentCanvas.DataModel.AddObject(TemporaryLayer, copy);
                            camShapes.Add(copy);
                        }
                    }
                }
                CommonCutBySelectionCommand.UpdateCommonCutGroupID(camShapes);
                copies.AddRange(camShapes);
            }
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            _ = TemporaryLayer.Objects.ToList();
            List<CAMShapeTool> candidates = copies;
            camCanvas.DataModel.RemoveSelectedObjects();
            double halfSpacing = camCanvas.ObjConfiguration.DistanceBetweenShapes / 2.0;
            double offsetBy = halfSpacing;
            if (offsetBy > CommonConstants.LineIntersectionTestTolerance)
            {
                offsetBy = halfSpacing - CommonConstants.LineIntersectionTestTolerance;
            }
            List<IDrawObject> existingShapes = [.. camCanvas.DataModel.ActiveDrawingObjects.Where(drawObject => !drawObject.IsCopyAsArrayObject && !drawObject.IsCopyAsArrayOriginal)];
            List<UsedPortionTool> usedPortions = [.. camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
            List<IDrawObject> accepted = [];
            foreach (CAMShapeTool candidate in candidates)
            {
                CAMShapeTool placed = candidate;
                if (placed.OffsettedPart == null)
                {
                    placed.OffsettedPart = placed.OffsetPart(halfSpacing, bool0: true);
                    BevelOffset.OffsetBevelCloseShape(placed.OffsettedPart, BevelCuttingType.Bottom, halfSpacing, isInsideOffset: false);
                }
                (placed.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).UpdateMeasurementsAndLocation();
                bool isRejected = false;
                for (int i = 0; i < existingShapes.Count; i++)
                {
                    CAMShapeTool existing = (CAMShapeTool)existingShapes[i];
                    if (existing.OffsettedPart == null)
                    {
                        existing.OffsettedPart = existing.OffsetPart(offsetBy, bool0: true);
                        BevelOffset.OffsetBevelCloseShape(existing.OffsettedPart, BevelCuttingType.Bottom, halfSpacing, isInsideOffset: false);
                    }
                    (existing.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).UpdateMeasurementsAndLocation();
                    CAMShapeTool smaller = placed;
                    CAMShapeTool larger = existing;
                    if (existing.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingArea < placed.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingArea)
                    {
                        smaller = existing;
                        larger = placed;
                    }
                    ManualNestingCollisionResult collision = CheckCopyCollision(smaller.CAMShapeParam.RequireClosedShapeOuterLayer(), smaller.OffsettedPart, larger.CAMShapeParam.RequireClosedShapeOuterLayer(), larger.OffsettedPart);
                    if (collision.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        continue;
                    }
                    if (collision.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.Intersection)
                    {
                        int count = larger.CAMShapeParam.ClosedShapeInnerObjects.Count;
                        int holeIndex;
                        for (holeIndex = 0; holeIndex < count; holeIndex++)
                        {
                            CloseShapeTool closeShapeTool = larger.CAMShapeParam.ClosedShapeInnerObjects[holeIndex];
                            if (closeShapeTool.OffsettedInner == null)
                            {
                                closeShapeTool.OffsettedInner = closeShapeTool.OffsetPartInside(halfSpacing, bool0: true);
                                BevelOffset.OffsetBevelCloseShape(closeShapeTool.OffsettedInner, BevelCuttingType.Bottom, halfSpacing, isInsideOffset: true);
                            }
                            (closeShapeTool.OffsettedInner ?? throw new UnreachableException("OffsettedInner has no value.")).UpdateMeasurementsAndLocation();
                            CloseShapeTool offsettedPart = smaller.OffsettedPart;
                            CloseShapeTool offsettedInner = closeShapeTool.OffsettedInner;
                            ManualNestingCollisionResult holeCollision = CheckCopyCollision(smaller.CAMShapeParam.RequireClosedShapeOuterLayer(), offsettedPart, closeShapeTool, offsettedInner);
                            if (holeCollision.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.Intersection)
                            {
                                if (holeCollision.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside)
                                {
                                    if (offsettedInner.BoundingArea < offsettedPart.BoundingArea)
                                    {
                                        isRejected = true;
                                        camCanvas.DataModel.DeleteObject(candidate);
                                    }
                                    break;
                                }
                                continue;
                            }
                            isRejected = true;
                            camCanvas.DataModel.DeleteObject(candidate);
                            break;
                        }
                        if (isRejected)
                        {
                            break;
                        }
                        if (holeIndex == count)
                        {
                            isRejected = true;
                            camCanvas.DataModel.DeleteObject(candidate);
                            break;
                        }
                        continue;
                    }
                    isRejected = true;
                    camCanvas.DataModel.DeleteObject(candidate);
                    break;
                }
                if (!isRejected && !usedPortions.IsNullOrEmpty())
                {
                    for (int i = 0; i < usedPortions.Count; i++)
                    {
                        UsedPortionTool usedPortionTool = usedPortions[i];
                        placed.UpdateMeasurementsAndLocation();
                        ContourRelation intersectionDetail = placed.CAMShapeParam.RequireClosedShapeOuterLayer()
                            .CompareContour(usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (intersectionDetail is ContourRelation.Within or ContourRelation.Contains or ContourRelation.Overlaps)
                        {
                            isRejected = true;
                            camCanvas.DataModel.DeleteObject(candidate);
                            break;
                        }
                    }
                }
                if (!isRejected)
                {
                    camCanvas.DataModel.DeleteObject(candidate);
                    candidate.UpdateMeasurementsAndLocation();
                    candidate.OffsettedPart = null;
                    accepted.Add(candidate);
                    camCanvas.DataModel.AddObjectToSelectedList(candidate);
                }
            }
            camCanvas.DataModel.AddObjects(camCanvas.DataModel.ActiveLayer, accepted);
            TemporaryLayer.DeleteAll();
            originals.ForEach(original =>
            {
                original.ShapeParam.Layer = camCanvas.DataModel.ActiveLayer;
            });
            camCanvas.SetShapeAndHoleIndex();
            foreach (IDrawObject shape in CurrentCanvas.DataModel.ActiveDrawingObjects.ToList())
            {
                shape.IsCopyAsArrayObject = false;
                shape.IsCopyAsArrayOriginal = false;
                if (shape is CAMShapeTool camShape)
                {
                    camShape.OffsettedPart = null;
                }
                shape.UpdateInRTree();
                shape.UpdateInRTreeDirect();
            }
            camCanvas.SaveShapesToMultiSheetDirectory();
            (OnManualNestingPartCopyAsArray ?? throw new UnreachableException("OnManualNestingPartCopyAsArray has no value."))(null, EventArgs.Empty);
            camCanvas.DataModel.RemoveSelectedObjects();
            camCanvas.SetCommand(new NoneCommand());
            camCanvas.DataModel.UpdateRTree();
            camCanvas.DoInvalidate();
            originals.Clear();
        }

        private static ManualNestingCollisionResult CheckCopyCollision(CloseShapeTool fixedOutline, CloseShapeTool fixedOffset, CloseShapeTool movingOutline, CloseShapeTool movingOffset)
        {
            CloseShapeTool? fixedBevel = null;
            bool checkFixedBevel = false;
            bool fixedHasBevel;
            if (fixedHasBevel = BevelShapeHelper.HasBevelCloseShape(fixedOffset, BevelCuttingType.Bottom))
            {
                fixedBevel = fixedOffset.BottomBevelCloseShape;
                checkFixedBevel = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(fixedOutline);
            }
            CloseShapeTool? movingBevel = null;
            bool checkMovingBevel = false;
            bool movingHasBevel;
            if (movingHasBevel = BevelShapeHelper.HasBevelCloseShape(movingOffset, BevelCuttingType.Bottom))
            {
                movingBevel = movingOffset.BottomBevelCloseShape;
                checkMovingBevel = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(movingOutline);
            }

            ManualNestingCollisionResult result;
            bool fixedCheck;
            bool movingCheck;
            if (checkFixedBevel)
            {
                if (checkMovingBevel)
                {
                    fixedCheck = true;
                    result = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedBevel, movingBevel, checkFixedOuter: true, checkMovingOuter: true);
                    if (result.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        result = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedBevel, movingOffset, fixedCheck, checkMovingOuter: false);
                    }
                    if (result.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        result = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedOffset, movingBevel, checkFixedOuter: false, checkMovingOuter: true);
                        if (result.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            result = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedOffset, movingOffset, checkFixedOuter: false, checkMovingOuter: false);
                        }
                    }
                }
                else
                {
                    movingCheck = false;
                    if (movingHasBevel)
                    {
                        result = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedBevel, movingBevel, checkFixedOuter: true, movingCheck);
                        if (result.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            result = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedOffset, movingBevel, checkFixedOuter: false, movingCheck);
                        }
                    }
                    else
                    {
                        IntersectionDetectionHelper.IntersectionResult bevelResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedBevel, movingOffset, checkFixedOuter: true, movingCheck).IntersectionResult;
                        IntersectionDetectionHelper.IntersectionResult offsetResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedOffset, movingOffset, checkFixedOuter: false, movingCheck).IntersectionResult;
                        result = bevelResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection && offsetResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection
                            ? new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                            : (bevelResult != IntersectionDetectionHelper.IntersectionResult.IsInside || offsetResult != IntersectionDetectionHelper.IntersectionResult.IsInside) ? new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection) : new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                    }
                }
            }
            else
            {
                fixedCheck = false;
                if (fixedHasBevel)
                {
                    if (checkMovingBevel)
                    {
                        result = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedBevel, movingBevel, fixedCheck, checkMovingOuter: true);
                        if (result.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            result = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedBevel, movingBevel, fixedCheck, checkMovingOuter: false);
                        }
                    }
                    else
                    {
                        movingCheck = false;
                        result = (!movingHasBevel) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedBevel, movingOffset, fixedCheck, movingCheck) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedBevel, movingBevel, fixedCheck, movingCheck);
                    }
                }
                else if (checkMovingBevel)
                {
                    result = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedOffset, movingBevel, fixedCheck, checkMovingOuter: true);
                    if (result.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        result = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedOffset, movingOffset, fixedCheck, checkMovingOuter: false);
                    }
                }
                else
                {
                    movingCheck = false;
                    result = (!movingHasBevel) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedOffset, movingOffset, fixedCheck, movingCheck) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(fixedOffset, movingBevel, fixedCheck, movingCheck);
                }
            }
            return result;
        }

        private Dictionary<string, int>? GetArrayPartLimits(List<CAMShapeTool> shapes, out Dictionary<IPartInfo, int> partCounts)
        {
            partCounts = [];
            if (CurrentCanvas is not CamCanvas { CurrentSheetReplicateCount: > 0 } camCanvas)
            {
                return null;
            }

            foreach (IGrouping<string?, CAMShapeTool> group in shapes.GroupBy(shape => shape.Data as string, StringComparer.OrdinalIgnoreCase))
            {
                if (group.Key is not { Length: > 0 } key || PartPanelHelper.GetPartInfoFromData(key, camCanvas) is not { } part)
                {
                    return null;
                }
                partCounts.Add(part, group.Count());
            }

            int currentSheetReplicateCount = camCanvas.CurrentSheetReplicateCount;
            Dictionary<string, int> limits = new(StringComparer.OrdinalIgnoreCase);
            Dictionary<IPartInfo, int> required = [];
            foreach (KeyValuePair<IPartInfo, int> item in partCounts)
            {
                if (item.Key is SinglePartInfo)
                {
                    if (required.ContainsKey(item.Key))
                    {
                        required[item.Key] += item.Value * currentSheetReplicateCount;
                    }
                    else
                    {
                        required.Add(item.Key, item.Value * currentSheetReplicateCount);
                    }
                    continue;
                }
                Dictionary<SinglePartInfo, int> singleParts = PartPanelHelper.GetSingleParts(item.Key, 1);
                foreach (KeyValuePair<SinglePartInfo, int> single in singleParts)
                {
                    SinglePartInfo key = single.Key;
                    if (key != null)
                    {
                        if (required.ContainsKey(single.Key))
                        {
                            required[key] += single.Value * item.Value * currentSheetReplicateCount;
                        }
                        else
                        {
                            required.Add(key, single.Value * item.Value * currentSheetReplicateCount);
                        }
                    }
                }
                required.Add(item.Key, item.Value);
            }
            foreach (KeyValuePair<IPartInfo, int> entry in required.Where(pair => pair.Key is SinglePartInfo))
            {
                if (limits.ContainsKey(entry.Key.RequireData()))
                {
                    limits[entry.Key.RequireData()] /= entry.Value;
                }
                else
                {
                    limits.Add(entry.Key.RequireData(), entry.Key.RemainingParts / entry.Value);
                }
            }
            foreach (KeyValuePair<IPartInfo, int> entry in required.Where(pair => pair.Key is not SinglePartInfo))
            {
                Dictionary<SinglePartInfo, int> singles = PartPanelHelper.GetSingleParts(entry.Key, 1);
                int num = singles.Where(pair => limits.ContainsKey(pair.Key.RequireData())).Aggregate(int.MaxValue, (lowest, pair) => Math.Min(lowest, limits[pair.Key.RequireData()]));
                limits.Add(entry.Key.RequireData(), (num != int.MaxValue) ? num : 0);
            }
            Dictionary<IPartInfo, int> requestedParts = partCounts;
            List<string> extra = [.. from pair in limits
                                 select pair.Key into data
                                 where !requestedParts.Any(pair => string.Equals(pair.Key.Data, data, StringComparison.OrdinalIgnoreCase))
                                 select data];
            extra.ForEach(data =>
            {
                _ = limits.Remove(data);
            });
            return limits;
        }

        private void ClearPreview()
        {
            CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData = new CopyArrayCommandData
            {
                BitmapOffsets = [],
                ShapeOffsetsByGroup = []
            };
            CurrentCanvas.DoInvalidate();
        }

        private static bool HasAvailableParts(CamCanvas canvas, List<CAMShapeTool> shapes)
        {
            Dictionary<string, int> required = new(StringComparer.OrdinalIgnoreCase);
            foreach (IGrouping<string?, CAMShapeTool> group in shapes.GroupBy(shape => shape.Data as string, StringComparer.OrdinalIgnoreCase))
            {
                if (group.Key is not { Length: > 0 } key || PartPanelHelper.GetPartInfoFromData(key, canvas) is not { } part)
                {
                    return false;
                }

                int selectedCount = group.Count();
                foreach (SinglePartInfo singlePart in PartPanelHelper.GetSingleParts(part, 1).Keys)
                {
                    required[singlePart.RequireData()] = required.GetValueOrDefault(singlePart.RequireData()) + selectedCount;
                }
            }

            return required.All(entry => PartPanelHelper.GetPartInfoFromData(entry.Key, canvas) is { } part && part.RemainingParts >= entry.Value);
        }

        private static CommonEnums.EShape[] ExcludedShapeTypes()
        {
            List<CommonEnums.EShape> list = [CommonEnums.EShape.Dimension, CommonEnums.EShape.Image];
            return [.. list];
        }

    }
}
