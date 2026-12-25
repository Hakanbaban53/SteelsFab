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
        private void Method_1(int int_4, string? string_0 = null, string? string_1 = null)
        {
            if (bool_0)
            {
                TaskContext.ReportProgress(int_4, string_0, string_1);
            }
        }

        private void Method2()
        {
            TaskContext.ResetProgress();
        }

        private protected override NestingShapeGroup BuildGroup(List<CAMShapeTool> list_10, IEnumerable<CAMShapeTool> ienumerable_0)
        {
            CAMShapeTool cAMShapeTool = new();
            List<CAMShapeTool> list = [];
            List<CAMShapeTool> list2 = [.. ienumerable_0];
            CAMShapeTool camshapeTool_ = (CAMShapeTool)list_10[0].Clone();
            NestingHelper.MoveAndUpdateShape(ref camshapeTool_, new UnitPoint(0.0 - camshapeTool_.CurrentLocation.Left, 0.0 - camshapeTool_.CurrentLocation.Top));
            List<CAMShapeTool> list_11 = [camshapeTool_];
            cAMShapeTool = camshapeTool_;
            List<CAMShapeTool> list3 = [];
            CAMShapeTool item = CloneAllRotations(camshapeTool_).First();
            list3.Add(item);
            int int_0;
            for (int_0 = 0; int_0 < list3.Count; int_0++)
            {
                _ = list_10.RemoveAll(cAMShapeTool6 => cAMShapeTool6.Id == list_11[int_0].Id);
                CAMShapeTool cAMShapeTool2 = list3[int_0];
                List<CAMShapeTool> list4 = [];
                List<CAMShapeTool> list5 = [];
                if (list_10.Count == 0)
                {
                    break;
                }
                RectangleF rectangleF_0 = list_10.OrderBy(cAMShapeTool6 => cAMShapeTool6.BoundingBox.Width * cAMShapeTool6.BoundingBox.Height).First().BoundingBox;
                List<CloseShapeTool> list6 = [.. cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.BoundingBox.Width * closeShapeTool.BoundingBox.Height >= rectangleF_0.Width * rectangleF_0.Height)];
                for (int num = 0; num < list6.Count; num++)
                {
                    CloseShapeTool closeShapeTool_ = list6[num];
                    for (int num2 = 0; num2 < list_10.Count; num2++)
                    {
                        CAMShapeTool camshapeTool_2 = (CAMShapeTool)list_10[num2].Clone();
                        if (!Enumerable.Any(list2, cAMShapeTool6 => cAMShapeTool6.Id == camshapeTool_2.Id))
                        {
                            continue;
                        }
                        CAMShapeTool cAMShapeTool3 = CloneNestingRotations(camshapeTool_2).First();
                        if (cAMShapeTool3.BoundingArea > closeShapeTool_.BoundingArea)
                        {
                            continue;
                        }
                        NestingHelper.MoveAndUpdateShape(ref camshapeTool_2, new UnitPoint(0.0 - camshapeTool_2.CurrentLocation.Left, 0.0 - camshapeTool_2.CurrentLocation.Top));
                        List<CAMShapeTool> list7 = CloneNestingRotations(cAMShapeTool3);
                        list7.ForEach(camshapeTool_6 =>
                        {
                            NestingHelper.MoveAndUpdateShape(ref camshapeTool_6, new UnitPoint(0.0 - camshapeTool_6.CurrentLocation.Left, 0.0 - camshapeTool_6.CurrentLocation.Top));
                        });
                        NestingHelper.FilterRotations(ref list7, this.rectangleF_0);
                        CAMShapeTool camshapeTool_3 = new();
                        CAMShapeTool[] array = new CAMShapeTool[list7.Count];
                        bool flag = true;
                        while (flag)
                        {
                            List<CAMShapeTool> list8 = [];
                            for (int num3 = 0; num3 < list7.Count; num3++)
                            {
                                CAMShapeTool camshapeTool_4 = (CAMShapeTool)list7[num3].Clone();
                                camshapeTool_4.UpdateMeasurementsAndLocation();
                                if (camshapeTool_3.Data == null)
                                {
                                    NestingHelper.MoveShapeTo(ref camshapeTool_4, ref closeShapeTool_);
                                }
                                else if (array[num3] != null)
                                {
                                    NestingHelper.MoveShapeTo(ref camshapeTool_4, ref array[num3]);
                                }
                                else
                                {
                                    NestingHelper.MoveShapeTo(ref camshapeTool_4, ref camshapeTool_3);
                                }
                                NestingHelper.MoveAndUpdateShape(ref camshapeTool_4, camshapeTool_4.DistanceOffset);
                                if (!FitInsideShapeHoleQuicklyExtendedForExcluded(camshapeTool_4, closeShapeTool_, list5))
                                {
                                    camshapeTool_4.UpdateMeasurementsAndLocation();
                                    array[num3] = camshapeTool_4;
                                    continue;
                                }
                                camshapeTool_4.ShapeIndex = int_0;
                                camshapeTool_4.HoleIndex = num;
                                NestingHelper.MoveAndUpdateShape(ref camshapeTool_4, camshapeTool_4.DistanceOffset);
                                list8.Add(camshapeTool_4);
                                array[num3] = camshapeTool_4;
                            }
                            if (list8.Count == 0)
                            {
                                flag = false;
                                continue;
                            }
                            CAMShapeTool cAMShapeTool4 = list8.OrderBy(cAMShapeTool6 => cAMShapeTool6.CenterOfGravityPoint.XWhole).First();
                            camshapeTool_3 = cAMShapeTool4;
                            list4.Add(cAMShapeTool4);
                            CAMShapeTool camshapeTool_5 = (CAMShapeTool)camshapeTool_2.Clone();
                            if (camshapeTool_5.Rotation != cAMShapeTool4.Rotation)
                            {
                                camshapeTool_5.RotateShape(cAMShapeTool4.RotationAngle, camshapeTool_5.CenterOfGravityPoint);
                                camshapeTool_5.Rotation = cAMShapeTool4.Rotation;
                                camshapeTool_5.UpdateMeasurements();
                            }
                            UnitPoint unitPoint = cAMShapeTool4.BoundingBoxCenter - camshapeTool_5.BoundingBoxCenter;
                            NestingHelper.MoveAndUpdateShape(ref camshapeTool_5, unitPoint);
                            list5.Add(camshapeTool_5);
                            list_11.Add(camshapeTool_5);
                            list3.Add(cAMShapeTool4);
                            list6.AddRange([.. camshapeTool_5.CAMShapeParam.ClosedShapeInnerObjects]);
                            list.Clear();
                            list.AddRange(list_11);
                            CAMShapeTool? cAMShapeTool5 = list2.FirstOrDefault(cAMShapeTool6 => cAMShapeTool6.Id == camshapeTool_5.Id);
                            if (cAMShapeTool5 == null)
                            {
                                break;
                            }
                            _ = list2.Remove(cAMShapeTool5);
                            if (!Enumerable.Any(list2, cAMShapeTool6 => cAMShapeTool6.Id == camshapeTool_5.Id))
                            {
                                break;
                            }
                        }
                    }
                }
            }
            if (list.Count == 0)
            {
                list.AddRange(list_11);
            }
            if (list.Count == 0)
            {
                list.Add(cAMShapeTool);
            }
            NestingShapeGroup nestingShapeGroup = new(list);
            Smethod1(ienumerable_0, nestingShapeGroup);
            return nestingShapeGroup;
        }

        private void Method11(double double_10, double double_11, IEnumerable<CAMShapeTool> ienumerable_0, CamCanvas wpfcamCanvas_1, ref int int_4)
        {
            if (double_11 == 0.0)
            {
                return;
            }
            int currentSheetReplicateCount = wpfcamCanvas_1.CurrentSheetReplicateCount;
            if (currentSheetReplicateCount > int_4)
            {
                return;
            }
            RectangleF rectangleF = default;
            NestingHelper.MoveShapesToZeroLocation(ienumerable_0);
            List<CAMShapeTool> list = [.. from camshapeTool_0 in ienumerable_0
                                       orderby camshapeTool_0.BoundingBox.Left.Round(), camshapeTool_0.BoundingBox.Top.Round(), camshapeTool_0.BoundingBox.Right.Round(), camshapeTool_0.BoundingBox.Bottom.Round()
                                       select camshapeTool_0];
            double num = Math.Ceiling(rectangleF_0.Width / double_11);
            for (int num2 = 0; num2 < num; num2++)
            {
                int num3 = 0;
                RectangleF rectangleF2 = default;
                NestingStrip @class = new();
                while (true)
                {
                    UnitPoint offSet = new(double_11 * num2, double_10 * num3);
                    int count = list_4.Count;
                    List<CAMShapeTool> list2 = [];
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
                        if (!rectangleF_0.Height.LessThanInPrecision(cAMShapeTool2.CurrentLocation.Bottom, 3) && !rectangleF_0.Right.LessThanInPrecision(cAMShapeTool2.CurrentLocation.Right, 3))
                        {
                            Method5(wpfcamCanvas_1, cAMShapeTool2);
                            Method25(cAMShapeTool2);
                            int_4 -= currentSheetReplicateCount;
                            rectangleF2 = (!(rectangleF2 == rectangleF)) ? RectangleF.Union(rectangleF2, cAMShapeTool2.CurrentLocation) : cAMShapeTool2.CurrentLocation;
                            list2.Add(cAMShapeTool2);
                            class2.Add(cAMShapeTool2);
                            if (int_4 < currentSheetReplicateCount)
                            {
                                Method26(list2, list.Count);
                                @class.Add(class2);
                                list_8.Add(@class);
                                return;
                            }
                        }
                    }
                    Method26(list2, list.Count);
                    if (class2.List_0.Count > 0)
                    {
                        @class.Add(class2);
                    }
                    if (count == list_4.Count)
                    {
                        break;
                    }
                    num3++;
                }
                if (@class.List_0.Count > 0)
                {
                    list_8.Add(@class);
                }
            }
        }

        public bool FitInsideShapeHoleQuicklyExtendedForExcluded(CAMShapeTool camshapeTool0, CloseShapeTool closeShapeTool0, IReadOnlyList<CAMShapeTool> list10)
        {
            bool flag = false;
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            RectangleF currentLocation = closeShapeTool0.CurrentLocation;
            _ = (int)currentLocation.Bottom;
            while (true)
            {
                ArgumentNullException.ThrowIfNull(camshapeTool0);
                if (closeShapeTool0.CurrentLocation.ContainsIn4Precision(camshapeTool0.CurrentLocation))
                {
                    if (closeShapeTool0.Area() >= camshapeTool0.Area())
                    {
                        ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
                        if (shapeIntersectionResult.IntersectionResult == CommonEnums.EIntersectionResult.IsInSide && flag)
                        {
                            break;
                        }
                        while (shapeIntersectionResult.IntersectionResult != CommonEnums.EIntersectionResult.IsInSide)
                        {
                            Method3();
                            double verticalDistance = shapeIntersectionResult.VerticalDistance;
                            NestingHelper.MoveShapeToResolveIntersection(camshapeTool0, verticalDistance, double_9);
                            if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool0))
                            {
                                NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool0, camshapeTool0.CurrentLocation.Left + double_8, currentLocation.Location.Y);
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
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
                        }
                        ArgumentNullException.ThrowIfNull(list10);
                        for (int i = 0; i < list10.Count; i++)
                        {
                            Method3();
                            CAMShapeTool cAMShapeTool = list10[i];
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
                                Method3();
                                NestingHelper.MoveShapeToResolveIntersection(camshapeTool0, shapeIntersectionResult2.VerticalDistance, double_9);
                                if (!NestingHelper.IsShapeInsideSheet(ref currentLocation, camshapeTool0))
                                {
                                    NestingHelper.MoveShapeToAbosoluteLocation(camshapeTool0, camshapeTool0.CurrentLocation.Left + double_8, currentLocation.Location.Y);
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

        private static void Method22(string string_0, CamCanvas wpfcamCanvas_1)
        {
            _ = SheetHelper.SaveSheet(wpfcamCanvas_1, string_0);
        }

        public List<CAMShapeTool> StartNestingMain(List<NestingShapeGroup> lstNestingShapeGroup, List<CAMShapeTool> lstCloseShapes, ICanvas canvas, NestingTaskContext nestingTaskContext)
        {
            ArgumentNullException.ThrowIfNull(lstNestingShapeGroup);
            ArgumentNullException.ThrowIfNull(lstCloseShapes);
            ArgumentNullException.ThrowIfNull(canvas);
            ArgumentNullException.ThrowIfNull(nestingTaskContext);
            CamCanvas wPFCamCanvas = wpfcamCanvas_0 = canvas as CamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.");
            bool isAddPart = wPFCamCanvas.IsAddPart;
            List<string> multiSheetFileNames = wPFCamCanvas.MultiSheetFileNames;
            int num = 0;
            nestingTaskContext_0 = nestingTaskContext;
            int_0 = lstCloseShapes.Count;
            Method38(canvas);
            if (!isAddPart)
            {
                wPFCamCanvas.MultiSheetFileNames.Clear();
            }
            if (!Method27(wPFCamCanvas, lstCloseShapes))
            {
                if (nestingTaskContext.NestingCompletedEventArg is { } completed)
                {
                    completed.IsOutOfSheet = true;
                }
                return lstCloseShapes;
            }
            Method30(lstNestingShapeGroup, double_6 * 2.0, rectangleF_0, TaskContext.CancellationToken);
            Method3();
            List<CAMShapeTool> list;
            if (isAddPart)
            {
                if (wPFCamCanvas.SelectedPanel is { } selectedPanel)
                {
                    num = multiSheetFileNames.IndexOf(selectedPanel.Name);
                }
                int_3 = num + 1;
                list = Method35(canvas, lstNestingShapeGroup, lstCloseShapes, nestingTaskContext, multiSheetFileNames);
            }
            else
            {
                list = Method31(canvas, lstNestingShapeGroup, lstCloseShapes, nestingTaskContext);
            }
            NestingHelper.ResetClass();
            return list;
        }

        private void Method30(List<NestingShapeGroup> list_10, double double_10, RectangleF rectangleF_2, CancellationToken cancellationToken_0)
        {
            int num = 0;
            int int_ = 0 / list_10.Count;
            string? uIMessageByCurrentSettingLanguage = CommonFunction.GetUIMessageByCurrentSettingLanguage("Creating_PAIRS");
            Method_1(int_, string.Empty, uIMessageByCurrentSettingLanguage);
            foreach (NestingShapeGroup item in list_10)
            {
                item.CreatePair(double_10, rectangleF_2, cancellationToken_0);
                Method3();
                num++;
                int_ = num * 100 / list_10.Count;
                Method_1(int_, string.Empty, uIMessageByCurrentSettingLanguage);
            }
            Method2();
            Method0(0, string.Empty, CommonFunction.GetUIMessageByCurrentSettingLanguage("NESTING_PROGRESS_PLEASE_WAIT"));
        }

        private List<CAMShapeTool> Method31(ICanvas icanvas_0, List<NestingShapeGroup> list_10, IEnumerable<CAMShapeTool> ienumerable_0, NestingTaskContext nestingTaskContext_1)
        {
            if (icanvas_0 is not CamCanvas camCanvas)
            {
                return [];
            }
            if (!camCanvas.IsAddPart && !camCanvas.isManualNesting)
            {
                camCanvas.MultiSheetFileNames.ForEach(File.Delete);
                camCanvas.MultiSheetFileNames.Clear();
            }
            list_0.Clear();
            camCanvas.ClearAll();
            camCanvas.PartsCollection.Clear();
            list_10 = NestingShapesOrderManager.GetOrderedShapesGroup(list_10);
            list_0.AddRange(list_10);
            icanvas_0.DataModel.Clear();
            nestingTaskContext_0 = nestingTaskContext_1;
            int_0 = ienumerable_0.Count();
            double num = double_6 * 2.0;
            SizeF sizeF_ = default;
            camCanvas.CurrentSheetReplicateCount = 1;
            List<CAMShapeTool> list_11 = Method23(ienumerable_0);
            Method36(list_11);
            bool flag = true;
            while (true)
            {
                if (ienumerable_0.Any())
                {
                    if (list_11.Count == 0)
                    {
                        list_11 = Method23(ienumerable_0);
                        Method36(list_11);
                    }
                    if (flag && camCanvas.DataModel.ActiveDrawingObjects.Count == 0)
                    {
                        camCanvas.InitNewSheet();
                        camCanvas.CreateRemnantMarkingTexts();
                    }
                    list_4.AddRange(camCanvas.DataModel.InformerDrawingObjects.Cast<CAMShapeTool>());
                    Dictionary<int, RectangleF> dictionary_ = [];
                    while (list_11.Count > 0)
                    {
                        for (int i = 0; i < list_10.Count; i++)
                        {
                            Method4(camCanvas);
                            list_5.Clear();
                            list_6.Clear();
                            list_8.Clear();
                            bool flag2 = true;
                            NestingShapeGroup nestingShapeGroup_ = list_10[i];
                            list_1.Add(nestingShapeGroup_);
                            Smethod1(ienumerable_0, nestingShapeGroup_);
                            if (nestingShapeGroup_.PossibleQuantity == 0)
                            {
                                continue;
                            }
                            List<CAMShapeTool> shapes = [];
                            nestingShapeGroup_.Shapes.ForEach(camshapeTool_0 =>
                            {
                                shapes.Add((CAMShapeTool)camshapeTool_0.Clone());
                            });
                            if (camCanvas.ActiveWithInformerDrawingObjectsCount == 0)
                            {
                                int int_ = nestingShapeGroup_.PossibleQuantity;
                                shapes = [.. nestingShapeGroup_.Shapes];
                                sizeF_ = nestingShapeGroup_.ArrayOffset;
                                if (shapes.Count == 0)
                                {
                                    list_11 = Method23(ienumerable_0);
                                    list_1.ForEach(nestingShapeGroup =>
                                    {
                                        _ = list_11.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                    });
                                    continue;
                                }
                                if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                                {
                                    shapes = Method55(camCanvas, shapes[0], rectangleF_0, int_);
                                }
                                shapes = Method8(shapes, nestingShapeGroup_.PossibleQuantity, rectangleF_0, camCanvas, out sizeF_);
                                Method11(sizeF_.Height, sizeF_.Width, shapes, camCanvas, ref int_);
                                flag2 = false;
                                Method14(int_, nestingShapeGroup_, ref ienumerable_0);
                                camCanvas.DoInvalidate();
                                nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
                                if (nestingShapeGroup_.PossibleQuantity <= 0)
                                {
                                    list_11 = Method23(ienumerable_0);
                                    list_1.ForEach(nestingShapeGroup =>
                                    {
                                        _ = list_11.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                    });
                                }
                                dictionary_[i] = RectangleF.Null;
                            }
                            if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
                            {
                                int int_ = nestingShapeGroup_.PossibleQuantity;
                                PlaceRepeatedGroup(ref nestingShapeGroup_, camCanvas, ref int_);
                                camCanvas.DoInvalidate();
                                Method14(int_, nestingShapeGroup_, ref ienumerable_0);
                                nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
                            }
                            if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
                            {
                                RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_4);
                                Method32(ref dictionary_, i, boundingRectangleCached);
                                double num2 = boundingRectangleCached.Right + num;
                                RectangleF rectangleF_ = new(num2, rectangleF_0.Top, rectangleF_0.Right - num2, rectangleF_0.Height);
                                int int_ = nestingShapeGroup_.PossibleQuantity;
                                if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                                {
                                    shapes = Method55(camCanvas, shapes[0], rectangleF_, int_);
                                }
                                shapes = Method8(shapes, int_, rectangleF_, camCanvas, out sizeF_);
                                _ = camCanvas.DataModel.ActiveDrawingObjects.Count;
                                if (!Method13(ref camCanvas, ref shapes, ref int_, rectangleF_, sizeF_))
                                {
                                    list_11 = Method23(ienumerable_0);
                                    list_1.ForEach(nestingShapeGroup =>
                                    {
                                        _ = list_11.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                    });
                                }
                                Method14(int_, nestingShapeGroup_, ref ienumerable_0);
                                nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_;
                                camCanvas.DoInvalidate();
                            }
                            FillLastPartGaps(camCanvas, ref ienumerable_0);
                            camCanvas.DoInvalidate();
                            list_11 = Method23(ienumerable_0);
                            list_1.ForEach(nestingShapeGroup =>
                            {
                                _ = list_11.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                            });
                            List<CAMShapeTool> list = [.. ienumerable_0];
                            FillStripGaps(camCanvas, list, sizeF_.Height, sizeF_.Width);
                            ienumerable_0 = list;
                            list_11 = Method23(ienumerable_0);
                            list_1.ForEach(nestingShapeGroup =>
                            {
                                _ = list_11.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                            });
                            if (list_8.Count > 0)
                            {
                                list_7.AddRange(list_8);
                            }
                        }
                    }
                    List<CAMShapeTool> list_12 = Method24(list_4);
                    List<NestingShapeGroup> list2 = [.. list_10.Where(nestingShapeGroup => list_12.Any(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id))];
                    for (int num3 = 0; num3 < list2.Count; num3++)
                    {
                        if (dictionary_.TryGetValue(num3, out RectangleF value))
                        {
                            bool flag3 = true;
                            NestingShapeGroup nestingShapeGroup_2 = list2[num3];
                            list_1.Add(nestingShapeGroup_2);
                            Smethod1(ienumerable_0, nestingShapeGroup_2);
                            if (nestingShapeGroup_2.PossibleQuantity != 0 && nestingShapeGroup_2.PossibleQuantity > 0 && flag3)
                            {
                                int int_2 = nestingShapeGroup_2.PossibleQuantity;
                                PlaceRepeatedGroupInArea(ref nestingShapeGroup_2, camCanvas, ref int_2, value);
                                camCanvas.DoInvalidate();
                                Method14(int_2, nestingShapeGroup_2, ref ienumerable_0);
                                nestingShapeGroup_2.PossibleQuantity -= nestingShapeGroup_2.PossibleQuantity - int_2;
                            }
                        }
                    }
                    if (camCanvas.DataModel.ActiveDrawingObjects.Count <= 0)
                    {
                        if (int_3 == 1)
                        {
                            break;
                        }
                        flag = false;
                        camCanvas.ClearAll();
                        camCanvas.StockSheetId = -1;
                        continue;
                    }
                    camCanvas.CurrentSheetReplicateCount = Method17(camCanvas, ref ienumerable_0);
                    Method0(camCanvas.DataModel.ActiveDrawingObjects.Count * (camCanvas.CurrentSheetReplicateCount - 1));
                    camCanvas.DataModel.DeselectedAllShapes();
                    List<CAMShapeTool> list3 = Method39(ref camCanvas, list_10, ref ienumerable_0, out List<NestingStrip> list_13, out List<CAMShapeTool> list_14);
                    NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool0: false);
                    camCanvas.CurrentSheetName = Method21(camCanvas);
                    int_3++;
                    if (list_0.Count > 0)
                    {
                        list_4.Clear();
                        list_7.Clear();
                        list_9.Clear();
                        camCanvas.ToolPath.Clear();
                        if (ienumerable_0.Any())
                        {
                            camCanvas.DataModel.DeleteAllObject(includeInformerlayer: false);
                            camCanvas.CurrentSheetReplicateCount = 1;
                        }
                        if (list3.Count == 0)
                        {
                            continue;
                        }
                        camCanvas.DataModel.DeleteAllObject(includeInformerlayer: false);
                        camCanvas.CurrentSheetReplicateCount = 1;
                        Method6(camCanvas, list3);
                        list3.ForEach(Method25);
                        list_7.AddRange(list_13);
                        list_9.AddRange(list_14);
                        list_11 = Method23(ienumerable_0);
                        if (ienumerable_0.Any())
                        {
                            continue;
                        }
                        camCanvas.DataModel.DeselectedAllShapes();
                        NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool0: false);
                        camCanvas.CurrentSheetName = Method21(camCanvas);
                        int_3++;
                    }
                }
                return [.. ienumerable_0];
            }
            if (nestingTaskContext_1.NestingCompletedEventArg is { } completed)
            {
                completed.IsOutOfSheet = true;
            }
            return [.. ienumerable_0];
        }

        private List<CAMShapeTool> Method35(ICanvas icanvas_0, List<NestingShapeGroup> list_10, IEnumerable<CAMShapeTool> ienumerable_0, NestingTaskContext nestingTaskContext_1, List<string> list_11)
        {
            if (icanvas_0 is not CamCanvas camCanvas)
            {
                return [];
            }
            list_0.Clear();
            camCanvas.ClearAll();
            list_10 = NestingShapesOrderManager.GetOrderedShapesGroup(list_10);
            list_0.AddRange(list_10);
            icanvas_0.DataModel.Clear();
            nestingTaskContext_0 = nestingTaskContext_1;
            int_0 = ienumerable_0.Count();
            double num = double_6 * 2.0;
            SizeF sizeF_ = default;
            camCanvas.CurrentSheetReplicateCount = 1;
            List<CAMShapeTool> list_12 = Method23(ienumerable_0);
            Method36(list_12);
            bool flag = true;
            while (ienumerable_0.Any())
            {
                if (list_12.Count == 0)
                {
                    list_12 = Method23(ienumerable_0);
                    Method36(list_12);
                }
                if (int_3 <= list_11.Count)
                {
                    camCanvas.DataModel.DeleteAllObject();
                    camCanvas.ClearAll();
                    if (flag)
                    {
                        camCanvas.InitNewSheet();
                    }
                    list_4.Clear();
                    camCanvas.DataModel.DeleteAllObject();
                    string text = list_11[int_3 - 1];
                    int num2 = 1;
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
                    list_4.AddRange(sheetInfo_.GetAllCamShapes() ?? throw new UnreachableException("The sheet has no active layer."));
                    num2 = sheetInfo_.ReplicationCount;
                    camCanvas.CurrentSheetName = text;
                    camCanvas.CurrentSheetReplicateCount = num2;
                    SheetHelper.LoadSheetMarginsToCanvas(camCanvas, sheetInfo_);
                    Method37(camCanvas);
                    SheetHelper.LoadPartSpacingToCanvas(camCanvas, sheetInfo_);
                    if (camCanvas.StockSheetId == -1)
                    {
                        camCanvas.StockSheetId = sheetInfo_.StockSheetId;
                        System.Drawing.SizeF sizeF_2 = sheetInfo_.SheetSize;
                        double num3 = (double)sizeF_2.Width - double_2 - double_5;
                        double num4 = (double)sizeF_2.Height - double_3 - double_4;
                        Dispatcher.UIThread.EnsureUIThreadSync(() =>
                        {
                            camCanvas.SetSizeOfCanvas(new SizeF(sizeF_2.Width, sizeF_2.Height));
                        });
                        rectangleF_0 = new RectangleF(0.0, 0.0, num3, num4);
                    }
                    camCanvas.RemanantMarkingTexts = sheetInfo_.RemnantTextMarkTools;
                    UnitPoint offSet = new(0.0 - double_2, 0.0 - double_3);
                    foreach (CAMShapeTool item2 in list_4)
                    {
                        item2.Move(offSet);
                        item2.UpdateMeasurementsAndLocation();
                        if (item2 is IStaticObject)
                        {
                            camCanvas.DataModel.InformerLayer.AddObject(item2);
                            continue;
                        }
                        camCanvas.DataModel.AddObject(item2);
                        list_9.Add(item2);
                    }
                    camCanvas.DoInvalidate();
                }
                else
                {
                    camCanvas.StockSheetId = -1;
                    camCanvas.CurrentSheetReplicateCount = 1;
                }
                Dictionary<int, RectangleF> dictionary_ = [];
                while (list_12.Count > 0)
                {
                    for (int num5 = 0; num5 < list_10.Count; num5++)
                    {
                        Method4(camCanvas);
                        list_5.Clear();
                        list_6.Clear();
                        list_8.Clear();
                        bool flag2 = true;
                        NestingShapeGroup nestingShapeGroup_ = list_10[num5];
                        list_1.Add(nestingShapeGroup_);
                        Smethod1(ienumerable_0, nestingShapeGroup_);
                        if (nestingShapeGroup_.PossibleQuantity == 0 || !Method28(nestingShapeGroup_.Shapes[0]))
                        {
                            continue;
                        }
                        List<CAMShapeTool> shapes = [];
                        nestingShapeGroup_.Shapes.ForEach(camshapeTool_0 =>
                        {
                            shapes.Add((CAMShapeTool)camshapeTool_0.Clone());
                        });
                        if (list_4.Count == 0)
                        {
                            camCanvas.ToolPath.Clear();
                            int int_5 = nestingShapeGroup_.PossibleQuantity;
                            shapes = [.. nestingShapeGroup_.Shapes];
                            sizeF_ = nestingShapeGroup_.ArrayOffset;
                            if (shapes.Count == 0)
                            {
                                list_12 = Method23(ienumerable_0);
                                list_1.ForEach(nestingShapeGroup =>
                                {
                                    _ = list_12.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                });
                                continue;
                            }
                            if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                            {
                                shapes = Method55(camCanvas, shapes[0], rectangleF_0, int_5);
                            }
                            shapes = Method8(shapes, nestingShapeGroup_.PossibleQuantity, rectangleF_0, camCanvas, out sizeF_);
                            Method11(sizeF_.Height, sizeF_.Width, shapes, camCanvas, ref int_5);
                            flag2 = false;
                            Method14(int_5, nestingShapeGroup_, ref ienumerable_0);
                            camCanvas.DoInvalidate();
                            nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_5;
                            if (nestingShapeGroup_.PossibleQuantity <= 0)
                            {
                                list_12 = Method23(ienumerable_0);
                                list_1.ForEach(nestingShapeGroup =>
                                {
                                    _ = list_12.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                });
                            }
                            dictionary_[num5] = RectangleF.Null;
                        }
                        if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
                        {
                            int int_5 = nestingShapeGroup_.PossibleQuantity;
                            PlaceRepeatedGroup(ref nestingShapeGroup_, camCanvas, ref int_5);
                            camCanvas.DoInvalidate();
                            Method14(int_5, nestingShapeGroup_, ref ienumerable_0);
                            nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_5;
                        }
                        if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
                        {
                            RectangleF boundingRectangleCached = RectangleHelper.GetBoundingRectangleCached(list_4);
                            Method32(ref dictionary_, num5, boundingRectangleCached);
                            double num6 = boundingRectangleCached.Right + num;
                            RectangleF rectangleF_ = new(num6, rectangleF_0.Top, rectangleF_0.Right - num6, rectangleF_0.Height);
                            int int_5 = nestingShapeGroup_.PossibleQuantity;
                            if (shapes.Count == 1 && shapes[0].CAMShapeParam.RequireClosedShapeOuterLayer().IsCircle)
                            {
                                shapes = Method55(camCanvas, shapes[0], rectangleF_, int_5);
                            }
                            shapes = Method8(shapes, int_5, rectangleF_, camCanvas, out sizeF_);
                            if (!Method13(ref camCanvas, ref shapes, ref int_5, rectangleF_, sizeF_))
                            {
                                list_12 = Method23(ienumerable_0);
                                list_1.ForEach(nestingShapeGroup =>
                                {
                                    _ = list_12.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                });
                            }
                            Method14(int_5, nestingShapeGroup_, ref ienumerable_0);
                            nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_5;
                            camCanvas.DoInvalidate();
                        }
                        FillLastPartGaps(camCanvas, ref ienumerable_0);
                        camCanvas.DoInvalidate();
                        list_12 = Method23(ienumerable_0);
                        list_1.ForEach(nestingShapeGroup =>
                        {
                            _ = list_12.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                        });
                        List<CAMShapeTool> list = [.. ienumerable_0];
                        FillStripGaps(camCanvas, list, sizeF_.Height, sizeF_.Width);
                        ienumerable_0 = list;
                        list_12 = Method23(ienumerable_0);
                        list_1.ForEach(nestingShapeGroup =>
                        {
                            _ = list_12.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                        });
                        if (list_8.Count > 0)
                        {
                            list_7.AddRange(list_8);
                        }
                    }
                }
                for (int num7 = 0; num7 < list_10.Count; num7++)
                {
                    if (dictionary_.TryGetValue(num7, out RectangleF value))
                    {
                        bool flag3 = true;
                        NestingShapeGroup nestingShapeGroup_2 = list_10[num7];
                        list_1.Add(nestingShapeGroup_2);
                        Smethod1(ienumerable_0, nestingShapeGroup_2);
                        if (nestingShapeGroup_2.PossibleQuantity != 0 && nestingShapeGroup_2.PossibleQuantity > 0 && flag3)
                        {
                            int int_6 = nestingShapeGroup_2.PossibleQuantity;
                            PlaceRepeatedGroupInArea(ref nestingShapeGroup_2, camCanvas, ref int_6, value);
                            camCanvas.DoInvalidate();
                            Method14(int_6, nestingShapeGroup_2, ref ienumerable_0);
                            nestingShapeGroup_2.PossibleQuantity -= nestingShapeGroup_2.PossibleQuantity - int_6;
                        }
                    }
                }
                if (camCanvas.DataModel.ActiveDrawingObjects.Count > 0)
                {
                    NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool0: true);
                    camCanvas.CurrentSheetReplicateCount = Method17(camCanvas, ref ienumerable_0);
                    Method0(camCanvas.DataModel.ActiveDrawingObjects.Count * (camCanvas.CurrentSheetReplicateCount - 1));
                    camCanvas.DataModel.DeselectedAllShapes();
                    bool flag4 = true;
                    if (list_11.Count > int_3 - 1)
                    {
                        Method22(list_11[int_3 - 1], camCanvas);
                        camCanvas.CurrentSheetName = list_11[int_3 - 1];
                        flag4 = false;
                    }
                    else
                    {
                        camCanvas.CurrentSheetName = Method21(camCanvas);
                    }
                    int_3++;
                    if (list_0.Count <= 0 || !ienumerable_0.Any())
                    {
                        break;
                    }
                    if (int_3 > list_11.Count)
                    {
                        List<CAMShapeTool> list2 = [];
                        List<NestingStrip> list_13 = [];
                        List<CAMShapeTool> list_14 = [];
                        if (flag4)
                        {
                            NestingHelper.MoveShapesToZeroLocation(camCanvas.ActiveWithInformerDrawingObjects.Cast<CAMShapeTool>());
                            list2 = Method39(ref camCanvas, list_10, ref ienumerable_0, out list_13, out list_14);
                            NestingHelper.MoveShapesToZeroLocation(list2);
                        }
                        list_4.Clear();
                        list_7.Clear();
                        list_9.Clear();
                        camCanvas.DataModel.DeleteAllObject();
                        camCanvas.CurrentSheetReplicateCount = 1;
                        camCanvas.SetDefaultOriginPoint();
                        Method6(camCanvas, list2);
                        list2.ForEach(Method25);
                        list_7.AddRange(list_13);
                        list_9.AddRange(list_14);
                    }
                    else
                    {
                        list_4.Clear();
                        list_7.Clear();
                        list_9.Clear();
                    }
                    list_12 = Method23(ienumerable_0);
                    list_1.Clear();
                    if (!ienumerable_0.Any())
                    {
                        NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool0: true);
                        camCanvas.DataModel.DeselectedAllShapes();
                        camCanvas.CurrentSheetName = Method21(camCanvas);
                        int_3++;
                        break;
                    }
                }
                else
                {
                    flag = false;
                    camCanvas.ClearAll();
                    camCanvas.StockSheetId = -1;
                    list_4.Clear();
                    list_7.Clear();
                    list_9.Clear();
                    camCanvas.DataModel.DeleteAllObject();
                    camCanvas.CurrentSheetReplicateCount = 1;
                    list_1.Clear();
                    int_3++;
                }
            }
            return [.. ienumerable_0];
        }

        private List<CAMShapeTool> Method39(ref CamCanvas wpfcamCanvas_1, List<NestingShapeGroup> list_10, ref IEnumerable<CAMShapeTool> ienumerable_0, out List<NestingStrip> list_11, out List<CAMShapeTool> list_12)
        {
            List<CAMShapeTool> list = [.. ienumerable_0];
            List<CAMShapeTool> list2 = [];
            list_11 = [];
            list_12 = [];
            list_1.Clear();
            List<CAMShapeTool> source = Method24([.. wpfcamCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()]);
            source = [.. source.Select(cAMShapeTool => (CAMShapeTool)cAMShapeTool.Clone())];
            source.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.RotateShape(cAMShapeTool.RotationAngle, cAMShapeTool.BoundingBoxCenter);
            });
            source = Method24(source);
            List<CAMShapeTool> list3 = [];
            foreach (NestingShapeGroup item in list_10)
            {
                CAMShapeTool camshapeTool_0 = item.Shapes[0];
                int num = source.FindIndex(cAMShapeTool => cAMShapeTool.Id == camshapeTool_0.Id);
                if (num != -1)
                {
                    list3.Add(source[num]);
                }
            }
            source = [.. list3];
            for (int num2 = 0; num2 < source.Count; num2++)
            {
                CAMShapeTool camshapeTool_1 = source[num2];
                int num3 = Enumerable.Count(list, cAMShapeTool => cAMShapeTool.Id == camshapeTool_1.Id);
                if (num3 == 0)
                {
                    break;
                }
                bool flag = false;
                bool flag2 = false;
                int int_0 = Enumerable.Count(list_9, cAMShapeTool => cAMShapeTool.Id == camshapeTool_1.Id);
                if (int_0 > num3)
                {
                    int_0 = num3;
                    flag = true;
                }
                if (int_0 > 0 && num2 > 0)
                {
                    flag2 = true;
                    List<CAMShapeTool> collection = [.. from cAMShapeTool in list_9.Where(cAMShapeTool => cAMShapeTool.Id == camshapeTool_1.Id).Take(int_0)
                                                     select (CAMShapeTool)cAMShapeTool.Clone()];
                    list_12.AddRange(collection);
                    list2.AddRange(collection);
                    List<CAMShapeTool> list4 = [.. list.Where(cAMShapeTool => cAMShapeTool.Id == camshapeTool_1.Id)];
                    _ = list.RemoveAll(cAMShapeTool => cAMShapeTool.Id == camshapeTool_1.Id);
                    list4.RemoveRange(0, int_0);
                    list.AddRange(list4);
                    if (flag)
                    {
                        break;
                    }
                    num3 -= int_0;
                }
                List<NestingStrip> list5 = Smethod10(list_7, camshapeTool_1);
                list5.ForEach(class383_0 =>
                {
                    class383_0.List_0.ForEach(class384_0 =>
                    {
                        class384_0.List_0.ForEach(cAMShapeTool =>
                        {
                            if (cAMShapeTool.Id == camshapeTool_1.Id)
                            {
                                int_0++;
                            }
                        });
                    });
                });
                foreach (NestingStrip item2 in list5)
                {
                    NestingStrip @class = new();
                    foreach (NestingCell item3 in item2.List_0)
                    {
                        NestingCell class2 = new();
                        for (int num4 = 0; num4 < item3.List_0.Count; num4++)
                        {
                            CAMShapeTool camshapeTool_2 = item3.List_0[num4];
                            if (!Enumerable.Any(list, cAMShapeTool => cAMShapeTool.Id == camshapeTool_2.Id))
                            {
                                break;
                            }
                            flag2 = true;
                            class2.Add((CAMShapeTool)camshapeTool_2.Clone());
                            _ = list.Remove(list.First(cAMShapeTool => cAMShapeTool.Id == camshapeTool_2.Id));
                            list2.Add((CAMShapeTool)camshapeTool_2.Clone());
                            if (camshapeTool_2.Id == camshapeTool_1.Id)
                            {
                                num3--;
                            }
                            if (num3 == 0 && num4 < item3.List_0.Count - 1 && item3.List_0[num4 + 1].Id == camshapeTool_1.Id)
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (class2.List_0.Count > 0)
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
                    if (@class.List_0.Count > 0)
                    {
                        list_11.Add(@class);
                    }
                    if (flag)
                    {
                        break;
                    }
                }
                if (flag2)
                {
                    FillRemainingPartGaps(wpfcamCanvas_1, list2, camshapeTool_1, list);
                }
                list_1.Add(list_0.First(nestingShapeGroup_0 => nestingShapeGroup_0.Shapes[0].Id == camshapeTool_1.Id));
                if (flag)
                {
                    break;
                }
            }
            ienumerable_0 = list;
            return list2;
        }

        private static List<NestingStrip> Smethod10(List<NestingStrip> list_10, CAMShapeTool camshapeTool_0)
        {
            List<NestingStrip> list = [];
            return [.. list_10.Where(class383_0 => class383_0.List_0[0].List_0[0].Id == camshapeTool_0.Id)];
        }
    }
}
