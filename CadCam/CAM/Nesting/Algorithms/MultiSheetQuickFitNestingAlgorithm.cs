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
        private void Method_1(int percent, string? empty = null, string? uIMessageByCurrentSettingLanguage = null)
        {
            if (bool_0)
            {
                TaskContext.ReportProgress(percent, empty, uIMessageByCurrentSettingLanguage);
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
            List<CAMShapeTool> camShapes = [.. ienumerable_0];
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
                        NestingHelper.FilterRotations(ref list7, this.rectangleF_0);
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
            Smethod1(ienumerable_0, nestingShapeGroup);
            return nestingShapeGroup;
        }

        private protected override void Method11(double double_10, double double_11, IEnumerable<CAMShapeTool> ienumerable_0, CamCanvas wpfcamCanvas_1, ref int int_4)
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
                        if (!rectangleF_0.Height.LessThanInPrecision(cAMShapeTool2.CurrentLocation.Bottom, 3) && !rectangleF_0.Right.LessThanInPrecision(cAMShapeTool2.CurrentLocation.Right, 3))
                        {
                            Method5(wpfcamCanvas_1, cAMShapeTool2);
                            Method25(cAMShapeTool2);
                            int_4 -= currentSheetReplicateCount;
                            rectangleF2 = (!(rectangleF2 == rectangleF)) ? RectangleF.Union(rectangleF2, cAMShapeTool2.CurrentLocation) : cAMShapeTool2.CurrentLocation;
                            camShapes.Add(cAMShapeTool2);
                            class2.Add(cAMShapeTool2);
                            if (int_4 < currentSheetReplicateCount)
                            {
                                Method26(camShapes, list.Count);
                                @class.Add(class2);
                                list_8.Add(@class);
                                return;
                            }
                        }
                    }
                    Method26(camShapes, list.Count);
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
                            shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionInHolesQuicklyExtended(closeShape, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
                        }
                        ArgumentNullException.ThrowIfNull(camShapes);
                        for (int i = 0; i < camShapes.Count; i++)
                        {
                            Method3();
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

        private static void Method22(string fileName, CamCanvas camCanvas)
        {
            _ = SheetHelper.SaveSheet(camCanvas, fileName);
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

        private void Method30(List<NestingShapeGroup> nestingShapeGroups, double distanceBetweenShapes, RectangleF rectangleF, CancellationToken cancellationToken)
        {
            int num = 0;
            int int_ = 0 / nestingShapeGroups.Count;
            string? uIMessageByCurrentSettingLanguage = CommonFunction.GetUIMessageByCurrentSettingLanguage("Creating_PAIRS");
            Method_1(int_, string.Empty, uIMessageByCurrentSettingLanguage);
            foreach (NestingShapeGroup item in nestingShapeGroups)
            {
                item.CreatePair(distanceBetweenShapes, rectangleF, cancellationToken);
                Method3();
                num++;
                int_ = num * 100 / nestingShapeGroups.Count;
                Method_1(int_, string.Empty, uIMessageByCurrentSettingLanguage);
            }
            Method2();
            Method0(0, string.Empty, CommonFunction.GetUIMessageByCurrentSettingLanguage("NESTING_PROGRESS_PLEASE_WAIT"));
        }

        private List<CAMShapeTool> Method31(ICanvas canvas, List<NestingShapeGroup> lstNestingShapeGroup, List<CAMShapeTool> lstCloseShapes, NestingTaskContext nestingTaskContext)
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
            list_0.Clear();
            camCanvas.ClearAll();
            camCanvas.PartsCollection.Clear();
            lstNestingShapeGroup = NestingShapesOrderManager.GetOrderedShapesGroup(lstNestingShapeGroup);
            list_0.AddRange(lstNestingShapeGroup);
            canvas.DataModel.Clear();
            nestingTaskContext_0 = nestingTaskContext;
            int_0 = lstCloseShapes.Count;
            double num = double_6 * 2.0;
            SizeF sizeF_ = default;
            camCanvas.CurrentSheetReplicateCount = 1;
            List<CAMShapeTool> camShapes = Method23(lstCloseShapes);
            Method36(camShapes);
            bool flag = true;
            while (true)
            {
                if (lstCloseShapes.Count > 0)
                {
                    if (camShapes.Count == 0)
                    {
                        camShapes = Method23(lstCloseShapes);
                        Method36(camShapes);
                    }
                    if (flag && camCanvas.DataModel.ActiveDrawingObjects.Count == 0)
                    {
                        camCanvas.InitNewSheet();
                        camCanvas.CreateRemnantMarkingTexts();
                    }
                    list_4.AddRange(camCanvas.DataModel.InformerDrawingObjects.Cast<CAMShapeTool>());
                    Dictionary<int, RectangleF> dictionary_ = [];
                    while (camShapes.Count > 0)
                    {
                        for (int i = 0; i < lstNestingShapeGroup.Count; i++)
                        {
                            PlaceGroup(i, lstNestingShapeGroup, ref camCanvas, ref lstCloseShapes, ref camShapes, ref sizeF_, num, ref dictionary_);
                        }
                    }
                    List<CAMShapeTool> otherCamShapes = Method24(list_4);
                    List<NestingShapeGroup> nestingShapeGroups = [.. lstNestingShapeGroup.Where(nestingShapeGroup => otherCamShapes.Any(camShape => camShape.Id == nestingShapeGroup.Shapes[0].Id))];
                    for (int index = 0; index < nestingShapeGroups.Count; index++)
                    {
                        if (dictionary_.TryGetValue(index, out RectangleF value))
                        {
                            bool flag3 = true;
                            NestingShapeGroup otherNestingShapeGroup = nestingShapeGroups[index];
                            list_1.Add(otherNestingShapeGroup);
                            Smethod1(lstCloseShapes, otherNestingShapeGroup);
                            if (otherNestingShapeGroup.PossibleQuantity != 0 && otherNestingShapeGroup.PossibleQuantity > 0 && flag3)
                            {
                                int possibleQuantity = otherNestingShapeGroup.PossibleQuantity;
                                PlaceRepeatedGroupInArea(ref otherNestingShapeGroup, camCanvas, ref possibleQuantity, value);
                                camCanvas.DoInvalidate();
                                Method14(possibleQuantity, otherNestingShapeGroup, ref lstCloseShapes);
                                otherNestingShapeGroup.PossibleQuantity -= otherNestingShapeGroup.PossibleQuantity - possibleQuantity;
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
                    camCanvas.CurrentSheetReplicateCount = Method17(camCanvas, ref lstCloseShapes);
                    Method0(camCanvas.DataModel.ActiveDrawingObjects.Count * (camCanvas.CurrentSheetReplicateCount - 1));
                    camCanvas.DataModel.DeselectedAllShapes();
                    List<CAMShapeTool> thirdCamShapes = Method39(ref camCanvas, lstNestingShapeGroup, ref lstCloseShapes, out List<NestingStrip> nestingStrips, out List<CAMShapeTool> fourthCamShapes);
                    NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool0: false);
                    camCanvas.CurrentSheetName = Method21(camCanvas);
                    int_3++;
                    if (list_0.Count > 0)
                    {
                        list_4.Clear();
                        list_7.Clear();
                        list_9.Clear();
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
                        Method6(camCanvas, thirdCamShapes);
                        thirdCamShapes.ForEach(Method25);
                        list_7.AddRange(nestingStrips);
                        list_9.AddRange(fourthCamShapes);
                        camShapes = Method23(lstCloseShapes);
                        if (lstCloseShapes.Count > 0)
                        {
                            continue;
                        }
                        camCanvas.DataModel.DeselectedAllShapes();
                        NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool0: false);
                        camCanvas.CurrentSheetName = Method21(camCanvas);
                        int_3++;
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

        private List<CAMShapeTool> Method35(ICanvas canvas, List<NestingShapeGroup> nestingShapeGroups, List<CAMShapeTool> lstCloseShapes, NestingTaskContext nestingTaskContext, List<string> multiSheetFileNames)
        {
            if (canvas is not CamCanvas camCanvas)
            {
                return [];
            }
            list_0.Clear();
            camCanvas.ClearAll();
            nestingShapeGroups = NestingShapesOrderManager.GetOrderedShapesGroup(nestingShapeGroups);
            list_0.AddRange(nestingShapeGroups);
            canvas.DataModel.Clear();
            nestingTaskContext_0 = nestingTaskContext;
            int_0 = lstCloseShapes.Count;
            double num = double_6 * 2.0;
            SizeF sizeF_ = default;
            camCanvas.CurrentSheetReplicateCount = 1;
            List<CAMShapeTool> camShapes = Method23(lstCloseShapes);
            Method36(camShapes);
            bool flag = true;
            while (lstCloseShapes.Count > 0)
            {
                if (camShapes.Count == 0)
                {
                    camShapes = Method23(lstCloseShapes);
                    Method36(camShapes);
                }
                if (int_3 <= multiSheetFileNames.Count)
                {
                    camCanvas.DataModel.DeleteAllObject();
                    camCanvas.ClearAll();
                    if (flag)
                    {
                        camCanvas.InitNewSheet();
                    }
                    list_4.Clear();
                    camCanvas.DataModel.DeleteAllObject();
                    string text = multiSheetFileNames[int_3 - 1];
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
                    list_4.AddRange(sheetInfo_.GetAllCamShapes() ?? throw new UnreachableException("The sheet has no active layer."));
                    currentSheetReplicateCount = sheetInfo_.ReplicationCount;
                    camCanvas.CurrentSheetName = text;
                    camCanvas.CurrentSheetReplicateCount = currentSheetReplicateCount;
                    SheetHelper.LoadSheetMarginsToCanvas(camCanvas, sheetInfo_);
                    Method37(camCanvas);
                    SheetHelper.LoadPartSpacingToCanvas(camCanvas, sheetInfo_);
                    if (camCanvas.StockSheetId == -1)
                    {
                        camCanvas.StockSheetId = sheetInfo_.StockSheetId;
                        System.Drawing.SizeF sizeF = sheetInfo_.SheetSize;
                        double num3 = (double)sizeF.Width - double_2 - double_5;
                        double num4 = (double)sizeF.Height - double_3 - double_4;
                        Dispatcher.UIThread.EnsureUIThreadSync(() =>
                        {
                            camCanvas.SetSizeOfCanvas(new SizeF(sizeF.Width, sizeF.Height));
                        });
                        rectangleF_0 = new RectangleF(0.0, 0.0, num3, num4);
                    }
                    camCanvas.RemanantMarkingTexts = sheetInfo_.RemnantTextMarkTools;
                    UnitPoint offSet = new(0.0 - double_2, 0.0 - double_3);
                    foreach (CAMShapeTool camShape in list_4)
                    {
                        camShape.Move(offSet);
                        camShape.UpdateMeasurementsAndLocation();
                        if (camShape is IStaticObject)
                        {
                            camCanvas.DataModel.InformerLayer.AddObject(camShape);
                            continue;
                        }
                        camCanvas.DataModel.AddObject(camShape);
                        list_9.Add(camShape);
                    }
                    camCanvas.DoInvalidate();
                }
                else
                {
                    camCanvas.StockSheetId = -1;
                    camCanvas.CurrentSheetReplicateCount = 1;
                }
                Dictionary<int, RectangleF> dictionary_ = [];
                while (camShapes.Count > 0)
                {
                    for (int num5 = 0; num5 < nestingShapeGroups.Count; num5++)
                    {
                        Method4(camCanvas);
                        list_5.Clear();
                        list_6.Clear();
                        list_8.Clear();
                        bool flag2 = true;
                        NestingShapeGroup nestingShapeGroup_ = nestingShapeGroups[num5];
                        list_1.Add(nestingShapeGroup_);
                        Smethod1(lstCloseShapes, nestingShapeGroup_);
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
                                camShapes = Method23(lstCloseShapes);
                                list_1.ForEach(nestingShapeGroup =>
                                {
                                    _ = camShapes.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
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
                            Method14(int_5, nestingShapeGroup_, ref lstCloseShapes);
                            camCanvas.DoInvalidate();
                            nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_5;
                            if (nestingShapeGroup_.PossibleQuantity <= 0)
                            {
                                camShapes = Method23(lstCloseShapes);
                                list_1.ForEach(nestingShapeGroup =>
                                {
                                    _ = camShapes.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                });
                            }
                            dictionary_[num5] = RectangleF.Null;
                        }
                        if (nestingShapeGroup_.PossibleQuantity > 0 && flag2)
                        {
                            int int_5 = nestingShapeGroup_.PossibleQuantity;
                            PlaceRepeatedGroup(ref nestingShapeGroup_, camCanvas, ref int_5);
                            camCanvas.DoInvalidate();
                            Method14(int_5, nestingShapeGroup_, ref lstCloseShapes);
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
                                camShapes = Method23(lstCloseShapes);
                                list_1.ForEach(nestingShapeGroup =>
                                {
                                    _ = camShapes.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                                });
                            }
                            Method14(int_5, nestingShapeGroup_, ref lstCloseShapes);
                            nestingShapeGroup_.PossibleQuantity -= nestingShapeGroup_.PossibleQuantity - int_5;
                            camCanvas.DoInvalidate();
                        }
                        FillLastPartGaps(camCanvas, ref lstCloseShapes);
                        camCanvas.DoInvalidate();
                        camShapes = Method23(lstCloseShapes);
                        list_1.ForEach(nestingShapeGroup =>
                        {
                            _ = camShapes.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                        });
                        List<CAMShapeTool> list = [.. lstCloseShapes];
                        FillStripGaps(camCanvas, list, sizeF_.Height, sizeF_.Width);
                        lstCloseShapes = list;
                        camShapes = Method23(lstCloseShapes);
                        list_1.ForEach(nestingShapeGroup =>
                        {
                            _ = camShapes.RemoveAll(camshapeTool_0 => camshapeTool_0.Id == nestingShapeGroup.Shapes[0].Id);
                        });
                        if (list_8.Count > 0)
                        {
                            list_7.AddRange(list_8);
                        }
                    }
                }
                for (int num7 = 0; num7 < nestingShapeGroups.Count; num7++)
                {
                    if (dictionary_.TryGetValue(num7, out RectangleF value))
                    {
                        bool flag3 = true;
                        NestingShapeGroup otherNestingShapeGroup = nestingShapeGroups[num7];
                        list_1.Add(otherNestingShapeGroup);
                        Smethod1(lstCloseShapes, otherNestingShapeGroup);
                        if (otherNestingShapeGroup.PossibleQuantity != 0 && otherNestingShapeGroup.PossibleQuantity > 0 && flag3)
                        {
                            int int_6 = otherNestingShapeGroup.PossibleQuantity;
                            PlaceRepeatedGroupInArea(ref otherNestingShapeGroup, camCanvas, ref int_6, value);
                            camCanvas.DoInvalidate();
                            Method14(int_6, otherNestingShapeGroup, ref lstCloseShapes);
                            otherNestingShapeGroup.PossibleQuantity -= otherNestingShapeGroup.PossibleQuantity - int_6;
                        }
                    }
                }
                if (camCanvas.DataModel.ActiveDrawingObjects.Count > 0)
                {
                    NestingHelper.MoveShapesBySheetLeftBottomMargins(camCanvas, unitPoint_0, bool0: true);
                    camCanvas.CurrentSheetReplicateCount = Method17(camCanvas, ref lstCloseShapes);
                    Method0(camCanvas.DataModel.ActiveDrawingObjects.Count * (camCanvas.CurrentSheetReplicateCount - 1));
                    camCanvas.DataModel.DeselectedAllShapes();
                    bool flag4 = true;
                    if (multiSheetFileNames.Count > int_3 - 1)
                    {
                        Method22(multiSheetFileNames[int_3 - 1], camCanvas);
                        camCanvas.CurrentSheetName = multiSheetFileNames[int_3 - 1];
                        flag4 = false;
                    }
                    else
                    {
                        camCanvas.CurrentSheetName = Method21(camCanvas);
                    }
                    int_3++;
                    if (list_0.Count <= 0 || lstCloseShapes.Count == 0)
                    {
                        break;
                    }
                    if (int_3 > multiSheetFileNames.Count)
                    {
                        List<CAMShapeTool> otherCamShapes = [];
                        List<NestingStrip> nestingStrips = [];
                        List<CAMShapeTool> thirdCamShapes = [];
                        if (flag4)
                        {
                            NestingHelper.MoveShapesToZeroLocation(camCanvas.ActiveWithInformerDrawingObjects.Cast<CAMShapeTool>());
                            otherCamShapes = Method39(ref camCanvas, nestingShapeGroups, ref lstCloseShapes, out nestingStrips, out thirdCamShapes);
                            NestingHelper.MoveShapesToZeroLocation(otherCamShapes);
                        }
                        list_4.Clear();
                        list_7.Clear();
                        list_9.Clear();
                        camCanvas.DataModel.DeleteAllObject();
                        camCanvas.CurrentSheetReplicateCount = 1;
                        camCanvas.SetDefaultOriginPoint();
                        Method6(camCanvas, otherCamShapes);
                        otherCamShapes.ForEach(Method25);
                        list_7.AddRange(nestingStrips);
                        list_9.AddRange(thirdCamShapes);
                    }
                    else
                    {
                        list_4.Clear();
                        list_7.Clear();
                        list_9.Clear();
                    }
                    camShapes = Method23(lstCloseShapes);
                    list_1.Clear();
                    if (lstCloseShapes.Count == 0)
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
            return [.. lstCloseShapes];
        }

        private List<CAMShapeTool> Method39(ref CamCanvas camCanvas, List<NestingShapeGroup> nestingShapeGroups, ref List<CAMShapeTool> lstCloseShapes, out List<NestingStrip> nestingStrips, out List<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> list = [.. lstCloseShapes];
            List<CAMShapeTool> otherCamShapes = [];
            nestingStrips = [];
            camShapes = [];
            list_1.Clear();
            List<CAMShapeTool> source = Method24([.. camCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>()]);
            source = [.. source.Select(cAMShapeTool => (CAMShapeTool)cAMShapeTool.Clone())];
            source.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.RotateShape(cAMShapeTool.RotationAngle, cAMShapeTool.BoundingBoxCenter);
            });
            source = Method24(source);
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
                int int_0 = Enumerable.Count(list_9, cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id);
                if (int_0 > num3)
                {
                    int_0 = num3;
                    flag = true;
                }
                if (int_0 > 0 && num2 > 0)
                {
                    flag2 = true;
                    List<CAMShapeTool> collection = [.. from cAMShapeTool in list_9.Where(cAMShapeTool => cAMShapeTool.Id == otherCamShape.Id).Take(int_0)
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
                List<NestingStrip> otherNestingStrips = Smethod10(list_7, otherCamShape);
                otherNestingStrips.ForEach(class383_0 =>
                {
                    class383_0.List_0.ForEach(class384_0 =>
                    {
                        class384_0.List_0.ForEach(cAMShapeTool =>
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
                    foreach (NestingCell nestingCell in nestingStrip.List_0)
                    {
                        NestingCell class2 = new();
                        for (int num4 = 0; num4 < nestingCell.List_0.Count; num4++)
                        {
                            CAMShapeTool thirdCamShape = nestingCell.List_0[num4];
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
                            if (num3 == 0 && num4 < nestingCell.List_0.Count - 1 && nestingCell.List_0[num4 + 1].Id == otherCamShape.Id)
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
                list_1.Add(list_0.First(nestingShapeGroup => nestingShapeGroup.Shapes[0].Id == otherCamShape.Id));
                if (flag)
                {
                    break;
                }
            }
            lstCloseShapes = list;
            return otherCamShapes;
        }

        private static List<NestingStrip> Smethod10(List<NestingStrip> nestingStrips, CAMShapeTool camShape)
        {
            List<NestingStrip> list = [];
            return [.. nestingStrips.Where(class383_0 => class383_0.List_0[0].List_0[0].Id == camShape.Id)];
        }
    }
}
