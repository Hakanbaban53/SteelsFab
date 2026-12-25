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
using System.Threading;
using SteelsFab.CadCam.CAM.Parts;
using Vector2 = System.Numerics.Vector2;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CopyAsArrayCommand : BaseCommand
    {

        private EventHandler? eventHandler_0;

        private UnitPoint unitPoint_1;

        private double double_0;

        private double double_1;

        private double double_2;

        private bool bool_3;

        private List<double> list_0 = [];

        private List<CAMShapeTool> list_1 = [];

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

        public event EventHandler OnManualNestingPartCopyAsArray
        {
            add
            {
                EventHandler? eventHandler = eventHandler_0;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = eventHandler_0;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                if (list_1.IsNullOrEmpty())
                {
                    list_1 = [.. CurrentCanvas.DataModel.GetSelectedObjects(Method_12()).Cast<CAMShapeTool>()];
                }
                if (!ValidateSelectedParts())
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("INSUFFICIENT_COPYASARRAY_PARTS"), CommonFunction.GetUIMessage("INVALID_COPYASARRAY_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    return;
                }
                Method0();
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
            if (list_1.IsNullOrEmpty())
            {
                list_1 = [.. CurrentCanvas.DataModel.GetSelectedObjects(Method_12()).Cast<CAMShapeTool>()];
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
                    if (!bool_3)
                    {
                        Method0();
                    }
                    else
                    {
                        Method3();
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    Method4();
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
            if (list_1.IsNullOrEmpty())
            {
                list_1 = [.. CurrentCanvas.DataModel.GetSelectedObjects(Method_12()).Cast<CAMShapeTool>()];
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
                    if (!bool_3)
                    {
                        Method0();
                    }
                    else
                    {
                        Method3();
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                    Method4();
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
            list_1.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.IsCopyAsArrayOriginal = false;
            });
            list_1.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.ShapeParam.Layer = CurrentCanvas.DataModel.ActiveLayer;
            });
            list_1.Clear();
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

        private void Method0()
        {
            List<CAMShapeTool> list = [.. list_1];
            if (list.Count == 0)
            {
                return;
            }
            CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData = new CopyArrayCommandData();
            CurrentCanvas.DataModel.TemporaryLayer.DeleteAll();
            foreach (CAMShapeTool item in list_1)
            {
                CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.TemporaryLayer, item.Clone());
            }
            Method2(list);
            bool_3 = true;
        }

        private bool ValidateSelectedParts()
        {
            if (CurrentCanvas is CamCanvas canvas && HasAvailableParts(canvas, list_1))
            {
                return true;
            }

            if (bool_3)
            {
                ClearPreview();
            }
            return false;
        }

        private void Method2(IEnumerable<CAMShapeTool> camShapes)
        {
            list_0 = [];
            Stopwatch stopwatch = new();
            stopwatch.Start();
            SizeF sizeForCopyAsArrayCommand = CopyAsArrayHelper.GetSizeForCopyAsArrayCommand(camShapes);
            SizeF sizeForCopyAsArraySingleRow = CopyAsArrayHelper.GetSizeForCopyAsArraySingleRow(camShapes);
            stopwatch.Stop();
            string value = $"Time elapsed: {stopwatch.Elapsed:hh\\:mm\\:ss\\:fffff}";
            Console.WriteLine(value);
            double_0 = sizeForCopyAsArrayCommand.Height;
            double_1 = sizeForCopyAsArrayCommand.Width;
            double_2 = sizeForCopyAsArraySingleRow.Width;
            list_0.Clear();
            list_0.Add(double_2);
            list_0.Add(double_1);
            foreach (CAMShapeTool item in camShapes)
            {
                item.IsCopyAsArrayOriginal = true;
            }
        }

        private void Method3()
        {
            if (list_1.IsNullOrEmpty())
            {
                return;
            }
            List<CAMShapeTool> list = [.. list_1];
            RectangleLight boundingRectangleLightIncludingBevel = RectangleHelper.GetBoundingRectangleLightIncludingBevel(list);
            Dictionary<string, int>? dictionary = GetArrayPartLimits(list, out Dictionary<IPartInfo, int> dictionary_);
            if (dictionary is not { Count: > 0 })
            {
                ClearPreview();
                return;
            }
            Dictionary<string, int> dictionary2 = dictionary_.ToDictionary(item => item.Key.RequireData(), item => item.Value, StringComparer.OrdinalIgnoreCase);
            int num = dictionary.Min(keyValuePair_0 => keyValuePair_0.Value);
            for (int num2 = 0; num2 < dictionary.Count; num2++)
            {
                string key = dictionary.Keys.ElementAt(num2);
                dictionary[key] = num * dictionary2[key];
            }
            double left = boundingRectangleLightIncludingBevel.Left;
            double top = boundingRectangleLightIncludingBevel.Top;
            double right = boundingRectangleLightIncludingBevel.Right;
            double bottom = boundingRectangleLightIncludingBevel.Bottom;
            unitPoint_1 = new UnitPoint(left, top);
            double num3 = double_0;
            double num4 = double_1;
            UnitPoint unitPoint = new(0.0, 0.0);
            if (MousePoint.XWhole < unitPoint.X)
            {
                MousePoint = new UnitPoint(unitPoint.X, MousePoint.YWhole);
            }
            if (MousePoint.YWhole < unitPoint.Y)
            {
                MousePoint = new UnitPoint(MousePoint.XWhole, unitPoint.Y);
            }
            int num5 = (!(MousePoint.YWhole < unitPoint_1.YWhole)) ? 1 : (-1);
            int num6 = (!(MousePoint.XWhole < unitPoint_1.XWhole)) ? 1 : (-1);
            double num7 = Math.Abs(MousePoint.YWhole - unitPoint_1.YWhole);
            double num8 = Math.Abs(MousePoint.XWhole - unitPoint_1.XWhole);
            int num9 = Convert.ToInt32(Math.Ceiling(num7 / num3));
            if (num9 == 0)
            {
                return;
            }
            if (CurrentCanvas is CamCanvas wPFCamCanvas)
            {
                double num10 = wPFCamCanvas.ConfigurationSettings.SheetHeight - wPFCamCanvas.ConfigurationSettings.SheetTopMargin - wPFCamCanvas.ConfigurationSettings.SheetBottomMargin;
                if (num9 * num3 > num10)
                {
                    num9--;
                }
                if (num9 == 0)
                {
                    return;
                }
            }
            num4 = list_0[Math.Min(num9, list_0.Count) - 1];
            int num11 = Convert.ToInt32(Math.Ceiling(num8 / num4));
            if (num11 == 0)
            {
                return;
            }
            UnitPoint otherUnitPoint = new(num6 * num4, num5 * num3);
            Dictionary<Vector2, int> bitmapOffsets = [];
            List<List<Tuple<string, UnitPoint>>> shapeOffsetsByGroup = [];
            for (int num12 = 0; num12 < num11; num12++)
            {
                double num13 = unitPoint_1.XWhole + (otherUnitPoint.XWhole * num12);
                if ((num13 + (right - left)).GreaterThanInP4(CurrentCanvas.ObjConfiguration.SheetWidth - CurrentCanvas.ObjConfiguration.SheetRightMargin) || num13.LessThanInP4(CurrentCanvas.ObjConfiguration.SheetLeftMargin / 2.0))
                {
                    break;
                }
                for (int num14 = 0; num14 < num9; num14++)
                {
                    if (num14 == 0 && num12 == 0)
                    {
                        continue;
                    }
                    double num15 = unitPoint_1.YWhole + (otherUnitPoint.YWhole * num14);
                    if ((num15 + (bottom - top)).GreaterThanInP4(CurrentCanvas.ObjConfiguration.SheetHeight - CurrentCanvas.ObjConfiguration.SheetTopMargin) || num15.LessThanInP4(CurrentCanvas.ObjConfiguration.SheetBottomMargin / 2.0))
                    {
                        break;
                    }
                    List<Tuple<string, UnitPoint>> list3 = [];
                    UnitPoint item = new(num13 - left, num15 - top);
                    for (int num16 = 0; num16 < list.Count; num16++)
                    {
                        CAMShapeTool cAMShapeTool = list[num16];
                        if (cAMShapeTool.Data is not string partKey || !dictionary.TryGetValue(partKey, out int remaining) || remaining <= 0)
                        {
                            break;
                        }
                        Vector2 key2 = new((float)item.XWhole, 0f - (float)item.YWhole);
                        _ = bitmapOffsets.TryAdd(key2, num14);
                        list3.Add(new Tuple<string, UnitPoint>(cAMShapeTool.UniqueID, item));
                        dictionary[partKey] = remaining - 1;
                    }
                    shapeOffsetsByGroup.Add(list3);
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

        private void Method4()
        {
            List<List<Tuple<string, UnitPoint>>>? shapeOffsetsByGroup = CurrentCanvas.MCommandHelper.CopyArrayMouseMoveCommandData?.ShapeOffsetsByGroup;
            if (shapeOffsetsByGroup == null || shapeOffsetsByGroup.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> list = [];
            foreach (List<Tuple<string, UnitPoint>> item2 in shapeOffsetsByGroup)
            {
                List<CAMShapeTool> camShapes = [];
                using (List<Tuple<string, UnitPoint>>.Enumerator enumerator = item2.GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Func<CAMShapeTool, bool>? func = null;
                        Tuple<string, UnitPoint> current = enumerator.Current;
                        List<CAMShapeTool> source = list_1;
                        func = camshapeTool_0 => camshapeTool_0.UniqueID == current.Item1;
                        CAMShapeTool? cAMShapeTool = source.SingleOrDefault(func);
                        if (cAMShapeTool != null)
                        {
                            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)cAMShapeTool.Clone();
                            UnitPoint item = current.Item2;
                            cAMShapeTool2.Move(item);
                            cAMShapeTool2.OffsettedPart = cAMShapeTool.OffsettedPart?.CloneWithSameId(bool0: true);
                            if (cAMShapeTool2.OffsettedPart != null)
                            {
                                cAMShapeTool2.OffsettedPart.Move(item);
                                cAMShapeTool2.OffsettedPart.MoveBevelCloseShape(item);
                            }
                            cAMShapeTool2.IsCopyAsArrayObject = true;
                            cAMShapeTool2.UpdateMeasurementsAndLocation();
                            CurrentCanvas.DataModel.AddObject(TemporaryLayer, cAMShapeTool2);
                            camShapes.Add(cAMShapeTool2);
                        }
                    }
                }
                CommonCutBySelectionCommand.UpdateCommonCutGroupID(camShapes);
                list.AddRange(camShapes);
            }
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            _ = TemporaryLayer.Objects.ToList();
            List<CAMShapeTool> otherCamShapes = list;
            camCanvas.DataModel.RemoveSelectedObjects();
            double num = camCanvas.ObjConfiguration.DistanceBetweenShapes / 2.0;
            double offsetBy = num;
            if (offsetBy > CommonConstants.LineIntersectionTestTolerance)
            {
                offsetBy = num - CommonConstants.LineIntersectionTestTolerance;
            }
            List<IDrawObject> drawObjects = [.. camCanvas.DataModel.ActiveDrawingObjects.Where(drawObject => !drawObject.IsCopyAsArrayObject && !drawObject.IsCopyAsArrayOriginal)];
            List<UsedPortionTool> usedPortions = [.. camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
            List<IDrawObject> drawobjects = [];
            foreach (CAMShapeTool objShape in otherCamShapes)
            {
                CAMShapeTool cAMShapeTool3 = objShape;
                if (cAMShapeTool3.OffsettedPart == null)
                {
                    cAMShapeTool3.OffsettedPart = cAMShapeTool3.OffsetPart(num, bool0: true);
                    BevelOffset.OffsetBevelCloseShape(cAMShapeTool3.OffsettedPart, BevelCuttingType.Bottom, num, isInsideOffset: false);
                }
                (cAMShapeTool3.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).UpdateMeasurementsAndLocation();
                bool flag = false;
                for (int num3 = 0; num3 < drawObjects.Count; num3++)
                {
                    CAMShapeTool cAMShapeTool4 = (CAMShapeTool)drawObjects[num3];
                    if (cAMShapeTool4.OffsettedPart == null)
                    {
                        cAMShapeTool4.OffsettedPart = cAMShapeTool4.OffsetPart(offsetBy, bool0: true);
                        BevelOffset.OffsetBevelCloseShape(cAMShapeTool4.OffsettedPart, BevelCuttingType.Bottom, num, isInsideOffset: false);
                    }
                    (cAMShapeTool4.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).UpdateMeasurementsAndLocation();
                    CAMShapeTool cAMShapeTool5 = cAMShapeTool3;
                    CAMShapeTool cAMShapeTool6 = cAMShapeTool4;
                    if (cAMShapeTool4.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingArea < cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingArea)
                    {
                        cAMShapeTool5 = cAMShapeTool4;
                        cAMShapeTool6 = cAMShapeTool3;
                    }
                    ManualNestingCollisionResult manualNestingCollisionResult = Method6(cAMShapeTool5.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool5.OffsettedPart, cAMShapeTool6.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool6.OffsettedPart);
                    if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        continue;
                    }
                    if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.Intersection)
                    {
                        int count = cAMShapeTool6.CAMShapeParam.ClosedShapeInnerObjects.Count;
                        int num4;
                        for (num4 = 0; num4 < count; num4++)
                        {
                            CloseShapeTool closeShapeTool = cAMShapeTool6.CAMShapeParam.ClosedShapeInnerObjects[num4];
                            if (closeShapeTool.OffsettedInner == null)
                            {
                                closeShapeTool.OffsettedInner = closeShapeTool.OffsetPartInside(num, bool0: true);
                                BevelOffset.OffsetBevelCloseShape(closeShapeTool.OffsettedInner, BevelCuttingType.Bottom, num, isInsideOffset: true);
                            }
                            (closeShapeTool.OffsettedInner ?? throw new UnreachableException("OffsettedInner has no value.")).UpdateMeasurementsAndLocation();
                            CloseShapeTool offsettedPart = cAMShapeTool5.OffsettedPart;
                            CloseShapeTool offsettedInner = closeShapeTool.OffsettedInner;
                            ManualNestingCollisionResult manualNestingCollisionResult2 = Method6(cAMShapeTool5.CAMShapeParam.RequireClosedShapeOuterLayer(), offsettedPart, closeShapeTool, offsettedInner);
                            if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.Intersection)
                            {
                                if (manualNestingCollisionResult2.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside)
                                {
                                    if (offsettedInner.BoundingArea < offsettedPart.BoundingArea)
                                    {
                                        flag = true;
                                        camCanvas.DataModel.DeleteObject(objShape);
                                    }
                                    break;
                                }
                                continue;
                            }
                            flag = true;
                            camCanvas.DataModel.DeleteObject(objShape);
                            break;
                        }
                        if (flag)
                        {
                            break;
                        }
                        if (num4 == count)
                        {
                            flag = true;
                            camCanvas.DataModel.DeleteObject(objShape);
                            break;
                        }
                        continue;
                    }
                    flag = true;
                    camCanvas.DataModel.DeleteObject(objShape);
                    break;
                }
                if (!flag && !usedPortions.IsNullOrEmpty())
                {
                    for (int num5 = 0; num5 < usedPortions.Count; num5++)
                    {
                        UsedPortionTool usedPortionTool = usedPortions[num5];
                        cAMShapeTool3.UpdateMeasurementsAndLocation();
                        ContourRelation intersectionDetail = cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer()
                            .CompareContour(usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (intersectionDetail is ContourRelation.Within or ContourRelation.Contains or ContourRelation.Overlaps)
                        {
                            flag = true;
                            camCanvas.DataModel.DeleteObject(objShape);
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    camCanvas.DataModel.DeleteObject(objShape);
                    objShape.UpdateMeasurementsAndLocation();
                    objShape.OffsettedPart = null;
                    drawobjects.Add(objShape);
                    camCanvas.DataModel.AddObjectToSelectedList(objShape);
                }
            }
            camCanvas.DataModel.AddObjects(camCanvas.DataModel.ActiveLayer, drawobjects);
            TemporaryLayer.DeleteAll();
            list_1.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.ShapeParam.Layer = camCanvas.DataModel.ActiveLayer;
            });
            camCanvas.SetShapeAndHoleIndex();
            foreach (IDrawObject otherDrawObject in CurrentCanvas.DataModel.ActiveDrawingObjects.ToList())
            {
                otherDrawObject.IsCopyAsArrayObject = false;
                otherDrawObject.IsCopyAsArrayOriginal = false;
                if (otherDrawObject is CAMShapeTool cAMShape)
                {
                    cAMShape.OffsettedPart = null;
                }
                otherDrawObject.UpdateInRTree();
                otherDrawObject.UpdateInRTreeDirect();
            }
            camCanvas.SaveShapesToMultiSheetDirectory();
            (eventHandler_0 ?? throw new UnreachableException("eventHandler_0 has no value."))(null, EventArgs.Empty);
            camCanvas.DataModel.RemoveSelectedObjects();
            camCanvas.SetCommand(new NoneCommand());
            camCanvas.DataModel.UpdateRTree();
            camCanvas.DoInvalidate();
            list_1.Clear();
        }

        private static ManualNestingCollisionResult Method6(CloseShapeTool firstCloseShape, CloseShapeTool offsettedPart, CloseShapeTool closeShapeTool, CloseShapeTool secondCloseShape)
        {
            CloseShapeTool? otherOffsettedPart = null;
            bool flag = false;
            bool flag2;
            if (flag2 = BevelShapeHelper.HasBevelCloseShape(offsettedPart, BevelCuttingType.Bottom))
            {
                otherOffsettedPart = offsettedPart.BottomBevelCloseShape;
                flag = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(firstCloseShape);
            }
            CloseShapeTool? closeShape = null;
            bool flag3 = false;
            bool flag4;
            if (flag4 = BevelShapeHelper.HasBevelCloseShape(secondCloseShape, BevelCuttingType.Bottom))
            {
                closeShape = secondCloseShape.BottomBevelCloseShape;
                flag3 = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool);
            }

            ManualNestingCollisionResult manualNestingCollisionResult;
            bool flag5;
            bool flag6;
            if (flag)
            {
                if (flag3)
                {
                    flag5 = true;
                    manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(otherOffsettedPart, closeShape, checkFixedOuter: true, checkMovingOuter: true);
                    if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(otherOffsettedPart, secondCloseShape, flag5, checkMovingOuter: false);
                    }
                    if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(offsettedPart, closeShape, checkFixedOuter: false, checkMovingOuter: true);
                        if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(offsettedPart, secondCloseShape, checkFixedOuter: false, checkMovingOuter: false);
                        }
                    }
                }
                else
                {
                    flag6 = false;
                    if (flag4)
                    {
                        manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(otherOffsettedPart, closeShape, checkFixedOuter: true, flag6);
                        if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(offsettedPart, closeShape, checkFixedOuter: false, flag6);
                        }
                    }
                    else
                    {
                        IntersectionDetectionHelper.IntersectionResult intersectionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(otherOffsettedPart, secondCloseShape, checkFixedOuter: true, flag6).IntersectionResult;
                        IntersectionDetectionHelper.IntersectionResult intersectionResult2 = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(offsettedPart, secondCloseShape, checkFixedOuter: false, flag6).IntersectionResult;
                        manualNestingCollisionResult = intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection && intersectionResult2 == IntersectionDetectionHelper.IntersectionResult.NoIntersection
                            ? new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                            : (intersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside || intersectionResult2 != IntersectionDetectionHelper.IntersectionResult.IsInside) ? new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection) : new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                    }
                }
            }
            else
            {
                flag5 = false;
                if (flag2)
                {
                    if (flag3)
                    {
                        manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(otherOffsettedPart, closeShape, flag5, checkMovingOuter: true);
                        if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(otherOffsettedPart, closeShape, flag5, checkMovingOuter: false);
                        }
                    }
                    else
                    {
                        flag6 = false;
                        manualNestingCollisionResult = (!flag4) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(otherOffsettedPart, secondCloseShape, flag5, flag6) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(otherOffsettedPart, closeShape, flag5, flag6);
                    }
                }
                else if (flag3)
                {
                    manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(offsettedPart, closeShape, flag5, checkMovingOuter: true);
                    if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(offsettedPart, secondCloseShape, flag5, checkMovingOuter: false);
                    }
                }
                else
                {
                    flag6 = false;
                    manualNestingCollisionResult = (!flag4) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(offsettedPart, secondCloseShape, flag5, flag6) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(offsettedPart, closeShape, flag5, flag6);
                }
            }
            return manualNestingCollisionResult;
        }

        private Dictionary<string, int>? GetArrayPartLimits(List<CAMShapeTool> shapes, out Dictionary<IPartInfo, int> dictionary_0)
        {
            dictionary_0 = [];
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
                dictionary_0.Add(part, group.Count());
            }

            int currentSheetReplicateCount = camCanvas.CurrentSheetReplicateCount;
            Dictionary<string, int> dictionary_1 = new(StringComparer.OrdinalIgnoreCase);
            Dictionary<IPartInfo, int> dictionary = [];
            foreach (KeyValuePair<IPartInfo, int> item in dictionary_0)
            {
                if (item.Key is SinglePartInfo)
                {
                    if (dictionary.ContainsKey(item.Key))
                    {
                        dictionary[item.Key] += item.Value * currentSheetReplicateCount;
                    }
                    else
                    {
                        dictionary.Add(item.Key, item.Value * currentSheetReplicateCount);
                    }
                    continue;
                }
                Dictionary<SinglePartInfo, int> singleParts = PartPanelHelper.GetSingleParts(item.Key, 1);
                foreach (KeyValuePair<SinglePartInfo, int> item2 in singleParts)
                {
                    SinglePartInfo key = item2.Key;
                    if (key != null)
                    {
                        if (dictionary.ContainsKey(item2.Key))
                        {
                            dictionary[key] += item2.Value * item.Value * currentSheetReplicateCount;
                        }
                        else
                        {
                            dictionary.Add(key, item2.Value * item.Value * currentSheetReplicateCount);
                        }
                    }
                }
                dictionary.Add(item.Key, item.Value);
            }
            foreach (KeyValuePair<IPartInfo, int> item3 in dictionary.Where(keyValuePair_0 => keyValuePair_0.Key is SinglePartInfo))
            {
                if (dictionary_1.ContainsKey(item3.Key.RequireData()))
                {
                    dictionary_1[item3.Key.RequireData()] /= item3.Value;
                }
                else
                {
                    dictionary_1.Add(item3.Key.RequireData(), item3.Key.RemainingParts / item3.Value);
                }
            }
            foreach (KeyValuePair<IPartInfo, int> item4 in dictionary.Where(keyValuePair_0 => keyValuePair_0.Key is not SinglePartInfo))
            {
                Dictionary<SinglePartInfo, int> singleParts2 = PartPanelHelper.GetSingleParts(item4.Key, 1);
                int num = singleParts2.Where(keyValuePair_0 => dictionary_1.ContainsKey(keyValuePair_0.Key.RequireData())).Aggregate(int.MaxValue, (int_0, keyValuePair_0) => Math.Min(int_0, dictionary_1[keyValuePair_0.Key.RequireData()]));
                dictionary_1.Add(item4.Key.RequireData(), (num != int.MaxValue) ? num : 0);
            }
            Dictionary<IPartInfo, int> dictionary_2 = dictionary_0;
            List<string> list = [.. from keyValuePair_0 in dictionary_1
                                 select keyValuePair_0.Key into string_0
                                 where !dictionary_2.Any(pair => string.Equals(pair.Key.Data, string_0, StringComparison.OrdinalIgnoreCase))
                                 select string_0];
            list.ForEach(string_0 =>
            {
                _ = dictionary_1.Remove(string_0);
            });
            return dictionary_1;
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

        private static CommonEnums.EShape[] Method_12()
        {
            List<CommonEnums.EShape> list = [CommonEnums.EShape.Dimension, CommonEnums.EShape.Image];
            return [.. list];
        }

    }
}
