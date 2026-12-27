using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal static class PartPanelHelper
    {

        public static SinglePartInfo? CreateSinglePart(CAMShapeTool camShapeTool, CAMShapeTool otherCamShapeTool, int totalParts, string title, string data, string drawingFillColor, ExtraInfo extraInfo, bool isMirrored = true)
        {
            SinglePartInfo singlePartInfo = new();
            camShapeTool ??= StaticCanvas.GetCamShapeFromFile(data);
            camShapeTool.DrawingFillColor = drawingFillColor;
            IDrawObject realPart = camShapeTool.Clone();
            if (camShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                camShapeTool.Move(new UnitPoint(0.0 - camShapeTool.CurrentLocation.Left, 0.0 - camShapeTool.CurrentLocation.Top));
                camShapeTool.UpdateMeasurements();
                Configuration configuration = Configuration.GetConfiguration();
                CAMShapeTool? cAMShapeTool = camShapeTool;
                if (isMirrored)
                {
                    cAMShapeTool = (otherCamShapeTool != null) ? ((CAMShapeTool)otherCamShapeTool.Clone()) : (camShapeTool.Offset(configuration.CuttingOffset / 2.0, isInsideOffset: false, camShapeTool.CAMShapeParam.ClosedShapeOuterLayer) as CAMShapeTool);
                }
                if (cAMShapeTool == null)
                {
                    return null;
                }
                cAMShapeTool.UpdateMeasurements();
                cAMShapeTool.MoveShape(new PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), cAMShapeTool.BoundingBox);
                cAMShapeTool.UpdateMeasurementsAndLocation();
                cAMShapeTool.Data = data;
                cAMShapeTool.DrawingFillColor = drawingFillColor;
                singlePartInfo.Part = cAMShapeTool;
                singlePartInfo.RealPart = realPart;
                singlePartInfo.Title = title;
                singlePartInfo.Data = data;
                singlePartInfo.TotalParts = totalParts;
                singlePartInfo.NestedParts = 0;
                singlePartInfo.ExtraInfo = extraInfo;
            }
            singlePartInfo.DrawingFillColor = drawingFillColor;
            return singlePartInfo;
        }

        public static SinglePartInfo? CreateSinglePart(int totalParts, string title, string data, CAMShapeTool? camShapeTool, string? drawingFillColor, bool isMirrored = true)
        {
            SinglePartInfo singlePartInfo = new();
            camShapeTool ??= StaticCanvas.GetCamShapeFromFile(data);
            camShapeTool.DrawingFillColor = drawingFillColor;
            IDrawObject realPart = camShapeTool.Clone();
            if (camShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                camShapeTool.Move(new UnitPoint(0.0 - camShapeTool.CurrentLocation.Left, 0.0 - camShapeTool.CurrentLocation.Top));
                camShapeTool.UpdateMeasurements();
                Configuration configuration = Configuration.GetConfiguration();
                CAMShapeTool? cAMShapeTool = camShapeTool;
                if (isMirrored)
                {
                    cAMShapeTool = (CAMShapeTool?)camShapeTool.Offset(configuration.CuttingOffset / 2.0, isInsideOffset: false, camShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
                }
                if (cAMShapeTool == null)
                {
                    return null;
                }
                cAMShapeTool.UpdateMeasurements();
                cAMShapeTool.MoveShape(new PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), cAMShapeTool.BoundingBox);
                cAMShapeTool.UpdateMeasurementsAndLocation();
                cAMShapeTool.Data = data;
                singlePartInfo.Part = cAMShapeTool;
                singlePartInfo.RealPart = realPart;
                singlePartInfo.Title = title;
                singlePartInfo.Data = data;
                singlePartInfo.TotalParts = totalParts;
                singlePartInfo.NestedParts = 0;
            }
            singlePartInfo.DrawingFillColor = drawingFillColor;
            return singlePartInfo;
        }

        internal static IDrawObject RequirePart(this IPartInfo part)
        {
            return part.Part ?? throw new InvalidOperationException("The part has no drawing.");
        }

        internal static string RequireData(this IPartInfo part)
        {
            return part.Data ?? throw new InvalidOperationException("The part has no file.");
        }

        internal static Dictionary<IPartInfo, int> RequireParentParts(this IPartInfo part)
        {
            return part.ParentParts ?? throw new InvalidOperationException("The part is not made of other parts.");
        }

        public static bool IsValidConnectedPartForNesting(ConnectedPartInfo connectedPartInfo, ref bool exclude)
        {
            bool flag = true;
            ArgumentNullException.ThrowIfNull(connectedPartInfo);
            foreach (KeyValuePair<IPartInfo, int> parentPart in connectedPartInfo.RequireParentParts())
            {
                IPartInfo key = parentPart.Key;
                if (key != null)
                {
                    if (!key.Exclude)
                    {
                        if (key.RemainingParts < parentPart.Value)
                        {
                            flag = false;
                            break;
                        }
                        continue;
                    }
                    flag = false;
                    exclude = key.Exclude;
                    break;
                }
                flag = false;
                break;
            }
            return flag;
        }

        public static bool IsValidCommonCutPartForNesting(CommonCutPartInfo commonCutPartInfo, ref bool exclude)
        {
            bool flag = true;
            ArgumentNullException.ThrowIfNull(commonCutPartInfo);
            foreach (KeyValuePair<IPartInfo, int> parentPart in commonCutPartInfo.RequireParentParts())
            {
                IPartInfo key = parentPart.Key;
                if (key != null)
                {
                    if (!key.Exclude)
                    {
                        if (key.RemainingParts < parentPart.Value)
                        {
                            flag = false;
                            break;
                        }
                        continue;
                    }
                    flag = false;
                    exclude = key.Exclude;
                    break;
                }
                flag = false;
                break;
            }
            return flag;
        }

        public static bool IsValidGroupPartForNesting(GroupedPartInfo groupedPartInfo, ref bool exclude)
        {
            bool flag = true;
            ArgumentNullException.ThrowIfNull(groupedPartInfo);
            foreach (KeyValuePair<IPartInfo, int> parentPart in groupedPartInfo.RequireParentParts())
            {
                IPartInfo key = parentPart.Key;
                if (key != null)
                {
                    if (!key.Exclude)
                    {
                        if (key.RemainingParts < parentPart.Value)
                        {
                            flag = false;
                            break;
                        }
                        continue;
                    }
                    flag = false;
                    exclude = key.Exclude;
                    break;
                }
                flag = false;
                break;
            }
            return flag;
        }

        public static bool IsValidShapesGrouping(IEnumerable<CAMShapeTool> items, CamCanvas camCanvas)
        {
            List<CAMShapeTool> shapes = [.. items];
            IEnumerable<CAMShapeTool> enumerable = shapes.Distinct(new CAMShapeToolDataComparer());
            foreach (CAMShapeTool item in enumerable)
            {
                string? data = Convert.ToString(item.Data, System.Globalization.CultureInfo.CurrentCulture);
                IPartInfo? partInfoFromData = GetPartInfoFromData(data, camCanvas);
                if (partInfoFromData != null)
                {
                    if (partInfoFromData.RemainingParts < shapes.Count(camShape =>
                        Convert.ToString(camShape.Data, System.Globalization.CultureInfo.CurrentCulture) == data))
                    {
                        return false;
                    }
                    continue;
                }
                return false;
            }
            return true;
        }

        public static GroupedPartInfo CreateGroupPart(List<CAMShapeTool> camShapes, CamCanvas camCanvas)
        {
            string uniqueGroupPartFileName = ApplicationExtensions.GetUniqueGroupPartFileName();
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(camShapes);
            foreach (CAMShapeTool item in camShapes)
            {
                list.AddRange(item.GetDrawingObjects());
            }
            _ = CCAImportExport.SaveCamShapes(camShapes, uniqueGroupPartFileName);
            Dictionary<IPartInfo, int> dictionary = [];
            IEnumerable<CAMShapeTool> enumerable = camShapes.Distinct(new CAMShapeToolDataComparer());
            foreach (CAMShapeTool camShape in enumerable)
            {
                IPartInfo? partInfoFromData = GetPartInfoFromData(camShape.Data as string, camCanvas);
                if (partInfoFromData != null)
                {
                    dictionary.Add(partInfoFromData, Enumerable.Count(camShapes, cAMShapeTool => Equals(cAMShapeTool.Data, camShape.Data)));
                }
            }
            return new GroupedPartInfo(uniqueGroupPartFileName, dictionary);
        }

        public static ConnectedPartInfo CreateConnectedPart(CAMShapeTool camShapeTool, List<CAMShapeTool> camShapes, List<LineTool> lines, CamCanvas camCanvas)
        {
            Dictionary<IPartInfo, int> dictionary = [];
            IEnumerable<object?> enumerable = camShapes.Select(cAMShapeTool => cAMShapeTool.Data);
            foreach (string? item in enumerable.Cast<string?>())
            {
                IPartInfo? partInfoFromData = GetPartInfoFromData(item, camCanvas);
                if (partInfoFromData != null)
                {
                    if (!dictionary.TryGetValue(partInfoFromData, out int value))
                    {
                        dictionary.Add(partInfoFromData, 1);
                    }
                    else
                    {
                        dictionary[partInfoFromData] = ++value;
                    }
                }
            }
            ArgumentNullException.ThrowIfNull(camShapeTool);
            ConnectedPartInfo connectedPartInfo = new(camShapeTool, dictionary, camShapes, lines)
            {
                Title = camShapeTool.ShapeName,
                Data = (camShapeTool.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? string.Empty,
                DrawingFillColor = camShapeTool.DrawingFillColor
            };
            int num = -1;
            foreach (KeyValuePair<IPartInfo, int> partEntry in dictionary)
            {
                if (partEntry.Key != null)
                {
                    IPartInfo key = partEntry.Key;
                    int possibleCount = (key.RemainingParts + partEntry.Value) / partEntry.Value;
                    if (num > possibleCount || num == -1)
                    {
                        num = possibleCount;
                    }
                }
            }
            connectedPartInfo.TotalParts = num;
            return connectedPartInfo;
        }

        public static CommonCutPartInfo CreateCommonCutPart(CAMShapeTool camShapeTool, IReadOnlyList<object?> dataValues, List<CommonCutType> commonCutTypes, CamCanvas camCanvas)
        {
            Dictionary<IPartInfo, int> dictionary = [];
            foreach (string? item in dataValues.Cast<string?>())
            {
                IPartInfo? partInfoFromData = GetPartInfoFromData(item, camCanvas);
                if (partInfoFromData != null)
                {
                    if (!dictionary.TryGetValue(partInfoFromData, out int value))
                    {
                        dictionary.Add(partInfoFromData, 1);
                    }
                    else
                    {
                        dictionary[partInfoFromData] = ++value;
                    }
                }
            }
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CommonCutPartInfo commonCutPartInfo = new(camShapeTool, dictionary)
            {
                Title = camShapeTool.ShapeName,
                Data = (camShapeTool.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? string.Empty,
                CommonCutTypes = commonCutTypes
            };
            int num = -1;
            foreach (KeyValuePair<IPartInfo, int> partEntry in dictionary)
            {
                if (partEntry.Key != null)
                {
                    IPartInfo key = partEntry.Key;
                    int possibleCount = key.RemainingParts / partEntry.Value;
                    if (num > possibleCount || num == -1)
                    {
                        num = possibleCount;
                    }
                }
            }
            commonCutPartInfo.TotalParts = num;
            return commonCutPartInfo;
        }

        public static int GetRemainingShapeCount(IPartInfo partInfo, int currentSheetReplicateCount)
        {
            if (partInfo is SinglePartInfo)
            {
                return partInfo.RemainingParts;
            }
            int num = -1;
            ArgumentNullException.ThrowIfNull(partInfo);
            foreach (KeyValuePair<IPartInfo, int> parentPart in partInfo.RequireParentParts())
            {
                if (parentPart.Key != null)
                {
                    IPartInfo key = parentPart.Key;
                    int possibleCount = key.RemainingParts / parentPart.Value;
                    if (num > possibleCount || num == -1)
                    {
                        num = possibleCount;
                    }
                }
            }
            return num / currentSheetReplicateCount;
        }

        public static bool LoadPartObjectsToCanvasForManualNesting(IPartInfo partInfo, CamCanvas camCanvas)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            if (ManualNesting.CurrentShape is { } previousShape)
            {
                camCanvas.DataModel.DeleteObject(previousShape);
            }
            if (ManualNesting.CurrentShapeShadow is { } previousShadow)
            {
                camCanvas.DataModel.DeleteObject(previousShadow);
            }
            camCanvas.DataModel.ClearTemporaryLayer();
            ArgumentNullException.ThrowIfNull(partInfo);
            IDrawObject part = partInfo.RequirePart();
            CAMShapeTool? currentShape = ManualNesting.CurrentShape;
            if (currentShape is not null && currentShape.Id == part.Id
                && ManualNesting.CurrentShapeShadow is { } currentShapeShadow
                && ManualNesting.CurrentShapeOffsetted is { } currentShapeOffsetted)
            {
                CanvasCommandHelper.MoveExceptOuter(currentShape, camCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
                currentShape.UpdateMeasurementsAndLocation();
                Configuration configuration = Configuration.GetConfiguration();
                currentShape.MoveShape(new PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), currentShape.BoundingBox);
                currentShape.DistanceOffset = new UnitPoint(0.0, 0.0);
                currentShape.UpdateMeasurementsAndLocation();
                currentShapeShadow.MoveShape(new PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), currentShapeShadow.BoundingBox);
                currentShapeShadow.DistanceOffset = new UnitPoint(0.0, 0.0);
                currentShapeShadow.UpdateMeasurementsAndLocation();
                UnitPoint offSet = currentShape.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(currentShapeOffsetted.CurrentLocation);
                currentShapeOffsetted.Move(offSet);
                currentShapeOffsetted.DistanceOffset = new UnitPoint(0.0, 0.0);
                currentShapeOffsetted.UpdateMeasurementsAndLocation();
                camCanvas.DataModel.AddObject(camCanvas.DataModel.TemporaryLayer, currentShape);
                camCanvas.DataModel.AddObject(camCanvas.DataModel.TemporaryLayer, currentShapeShadow);
                ManualNesting.ShapeLastPosition = new UnitPoint(currentShape.CurrentLocation.Left, currentShape.CurrentLocation.Top);
                ManualNesting.SheetShapes = [.. camCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()];
                return true;
            }
            CAMShapeTool cAMShapeTool = (CAMShapeTool)part.Clone();
            if (cAMShapeTool == null)
            {
                return false;
            }
            camCanvas.DataModel.DeselectedAllShapes();
            ManualNesting.SheetShapes = [.. camCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()];
            Configuration otherConfiguration = Configuration.GetConfiguration();
            cAMShapeTool.IsSelected = true;
            cAMShapeTool.MoveShape(new PointF(otherConfiguration.SheetLeftMargin, otherConfiguration.SheetBottomMargin), cAMShapeTool.BoundingBox);
            cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            cAMShapeTool.Data = partInfo.Data;
            cAMShapeTool.ShapeName = partInfo.Title;
            cAMShapeTool.DrawingFillColor = partInfo.DrawingFillColor;
            camCanvas.DataModel.AddObject(camCanvas.DataModel.TemporaryLayer, cAMShapeTool);
            ManualNesting.CurrentShape = cAMShapeTool;
            CAMShapeTool camShapeTool = (CAMShapeTool)cAMShapeTool.Clone();
            double distanceBetweenShapes = otherConfiguration.DistanceBetweenShapes;
            CloseShapeTool? closeShapeTool = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Offset(distanceBetweenShapes, isInsideOffset: false, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), canResolveLoops: false) as CloseShapeTool;
            closeShapeTool ??= camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
            closeShapeTool.UpdateMeasurementsAndLocation();
            ManualNesting.CurrentShapeOffsetted = closeShapeTool;
            ManualNesting.DistanceBetweenShapes = otherConfiguration.DistanceBetweenShapes;
            cAMShapeTool.OffsettedPart = closeShapeTool;
            CAMShapeTool newShapeShadow = (CAMShapeTool)cAMShapeTool.Clone();
            ManualNesting.CurrentShapeShadow = newShapeShadow;
            newShapeShadow.IsShadowShape = true;
            camCanvas.DataModel.AddObject(camCanvas.DataModel.TemporaryLayer, newShapeShadow);
            RectangleF currentLocation = cAMShapeTool.CurrentLocation;
            ManualNesting.ShapeLastPosition = new UnitPoint(currentLocation.Left, currentLocation.Top);
            return true;
        }

        public static void LoadPartsToCamCanvas(IReadOnlyList<CAMShapeTool> camShapes, CamCanvas camCanvas, bool isReplacing = true)
        {
            Dictionary<string, int> dictionary = [];
            ArgumentNullException.ThrowIfNull(camShapes);
            foreach (CAMShapeTool item in camShapes)
            {
                if (dictionary.TryGetValue(item.Id, out int value))
                {
                    dictionary[item.Id] = ++value;
                }
                else
                {
                    dictionary.Add(item.Id, 1);
                }
            }
            List<CAMShapeTool> list = [.. camShapes.Distinct(new CAMShapeIDComparer())];
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list[i];
                string shapeName = cAMShapeTool.ShapeName;
                string? text = cAMShapeTool.Data as string;
                if (!File.Exists(text))
                {
                    continue;
                }
                bool flag = false;
                ArgumentNullException.ThrowIfNull(camCanvas);
                ObservableCollection<IPartInfo> canvasParts = camCanvas.PartsCollection;
                foreach (IPartInfo partInfo in canvasParts)
                {
                    if (partInfo is SinglePartInfo singlePartInfo)
                    {
                        if (singlePartInfo.RequireData().Equals(text, StringComparison.OrdinalIgnoreCase))
                        {
                            singlePartInfo.TotalParts += dictionary[cAMShapeTool.Id];
                            flag = true;
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    SinglePartInfo? otherSinglePartInfo = CreateSinglePart(dictionary[cAMShapeTool.Id], shapeName, text, null, cAMShapeTool.DrawingFillColor, isReplacing);
                    if (otherSinglePartInfo != null)
                    {
                        otherSinglePartInfo.NestedParts = otherSinglePartInfo.TotalParts;
                        canvasParts.Add(otherSinglePartInfo);
                    }
                }
            }
        }

        public static IPartInfo? GetPartInfoFromData(string? data, CamCanvas camCanvas)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            return data == null ? null : camCanvas.PartsCollection.SingleOrDefault(part => string.Equals(part.Data, data, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Whether the part list still has enough of each part to place one more copy of the shapes.</summary>
        internal static bool CanPlaceCopies(IEnumerable<CAMShapeTool> shapes, CamCanvas camCanvas)
        {
            return shapes.GroupBy(shape => Convert.ToString(shape.Data, CultureInfo.CurrentCulture))
                .All(group => GetPartInfoFromData(group.Key, camCanvas) is not { } part ||
                    part.RemainingParts >= group.Count() * camCanvas.CurrentSheetReplicateCount);
        }

        public static void UpdateDependentPartsQuantities(IPartInfo partInfo)
        {
            ArgumentNullException.ThrowIfNull(partInfo);
            if (partInfo.DependentParts == null)
            {
                return;
            }
            foreach (IPartInfo dependentPart in partInfo.DependentParts)
            {
                if (dependentPart is SinglePartInfo singlePartInfo)
                {
                    singlePartInfo.UpdateTotalPartsQuantity();
                }
                else if (dependentPart is ConnectedPartInfo connectedPartInfo)
                {
                    connectedPartInfo.UpdateTotalPartsQuantity();
                }
                else if (dependentPart is GroupedPartInfo groupedPartInfo)
                {
                    groupedPartInfo.UpdateTotalPartsQuantity();
                }
            }
        }

        public static Dictionary<SinglePartInfo, int> GetSingleParts(IPartInfo partInfo, int multiplier)
        {
            Dictionary<SinglePartInfo, int> dictionary = [];
            if (partInfo is SinglePartInfo part)
            {
                dictionary.AddToDictionaryToIncrease(part, multiplier);
            }
            else
            {
                ArgumentNullException.ThrowIfNull(partInfo);
                foreach (KeyValuePair<IPartInfo, int> parentPart in partInfo.RequireParentParts())
                {
                    foreach (KeyValuePair<SinglePartInfo, int> singlePart in GetSingleParts(parentPart.Key, parentPart.Value))
                    {
                        dictionary.AddToDictionaryToIncrease(singlePart.Key, singlePart.Value * multiplier);
                    }
                }
            }
            return dictionary;
        }

        public static Dictionary<IPartInfo, int> GetPartInfosFromCamShapes(IReadOnlyList<CAMShapeTool> camShapes, CamCanvas camCanvas)
        {
            List<string> texts = [.. from camShape in camShapes
                                   where !string.IsNullOrEmpty(camShape.Data as string)
                                   select camShape.Data as string];
            Dictionary<string, int> dictionary = [];
            dictionary = texts.Distinct().ToDictionary(data => data, groupKey => Enumerable.Count(texts, text => text.Equals(groupKey, StringComparison.OrdinalIgnoreCase)));
            Dictionary<IPartInfo, int> partCounts = [];
            foreach (KeyValuePair<string, int> item in dictionary)
            {
                IPartInfo? partInfoFromData = GetPartInfoFromData(item.Key, camCanvas);
                if (partInfoFromData != null)
                {
                    partCounts.Add(partInfoFromData, item.Value);
                }
            }
            return partCounts;
        }

        public static Dictionary<SinglePartInfo, int> GetSinglePartInfosFromCamShapes(IReadOnlyList<CAMShapeTool> camShapes, CamCanvas camCanvas)
        {
            Dictionary<IPartInfo, int> partInfosFromCamShapes = GetPartInfosFromCamShapes(camShapes, camCanvas);
            Dictionary<SinglePartInfo, int> dictionary = [];
            foreach (KeyValuePair<IPartInfo, int> item in partInfosFromCamShapes)
            {
                if (item.Key is SinglePartInfo part)
                {
                    dictionary.AddToDictionaryToIncrease(part, item.Value);
                    continue;
                }
                Dictionary<SinglePartInfo, int> singleParts = GetSingleParts(item.Key, item.Value);
                foreach (KeyValuePair<SinglePartInfo, int> singlePart in singleParts)
                {
                    dictionary.AddToDictionaryToIncrease(singlePart.Key, singlePart.Value);
                }
            }
            return dictionary;
        }

        public static void MergePartsCollection(IReadOnlyList<IPartInfo> partInfos, CamCanvas camCanvas, double spacingValue)
        {
            ArgumentNullException.ThrowIfNull(partInfos);
            ArgumentNullException.ThrowIfNull(camCanvas);
            for (int i = 0; i < partInfos.Count; i++)
            {
                IPartInfo partInfo = partInfos[i];
                string path = partInfo.RequireData();
                string empty = string.Empty;
                if (partInfo is GroupedPartInfo groupedPartInfo)
                {
                    empty = ApplicationExtensions.GetUniqueTmpGroupPartFileName(Path.GetExtension(path));
                    if (partInfo.Part is CAMShapeTool)
                    {
                        ((CAMShapeTool)partInfo.Part).Data = empty;
                    }
                    List<CAMShapeTool> list = [];
                    List<IDrawObject> parts = groupedPartInfo.RequireParts();
                    foreach (IDrawObject item in parts)
                    {
                        list.Add((CAMShapeTool)item);
                    }
                    _ = CCAImportExport.SaveCamShapes(list, empty);
                }
                else if (partInfo is ConnectedPartInfo)
                {
                    List<IDrawObject> lstObjects = [];
                    empty = ApplicationExtensions.GetUniqueTmpGroupPartFileName(Path.GetExtension(path));
                    if (partInfo.Part is CAMShapeTool)
                    {
                        ((CAMShapeTool)partInfo.Part).Data = empty;
                    }
                    lstObjects.Add(partInfo.RequirePart());
                    _ = DrawingFileFormats.ForPath(path).Save(lstObjects, empty);
                }
                else
                {
                    List<IDrawObject> drawObjects = [];
                    CAMShapeTool cAMShapeTool = (CAMShapeTool)partInfo.RequirePart();
                    empty = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueTmpStandardPartFileName(Path.GetExtension(path)));
                    if (partInfo is SinglePartInfo { RealPart: CAMShapeTool original })
                    {
                        CAMShapeTool copy = (CAMShapeTool)original.Clone();
                        copy.Data = empty;
                        drawObjects.AddRange(copy.GetDrawingObjects());
                    }
                    else if (partInfo.ParentParts == null)
                    {
                        IDrawObject? drawObject = cAMShapeTool.Offset(spacingValue / 2.0, isInsideOffset: true, (CloseShapeTool)cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone());
                        if (drawObject != null)
                        {
                            drawObjects.AddRange(((CAMShapeTool)drawObject).GetDrawingObjects());
                        }
                        else
                        {
                            drawObjects.AddRange(cAMShapeTool.GetDrawingObjects());
                        }
                    }
                    else
                    {
                        drawObjects.AddRange(cAMShapeTool.GetDrawingObjects());
                    }
                    _ = DrawingFileFormats.ForPath(path).Save(drawObjects, empty);
                }
                partInfo.Data = empty;
                ArgumentNullException.ThrowIfNull(camCanvas);
                camCanvas.PartsCollection.Add(partInfo);
                foreach (CAMShapeTool camShape in from otherCamShape in camCanvas.GetCamShapes()
                                                  where otherCamShape.Data != null && otherCamShape.Data.Equals(path)
                                                  select otherCamShape)
                {
                    camShape.Data = empty;
                }
            }
            RestoreNestedQuantities(camCanvas);
        }

        internal static void RestoreNestedQuantities(CamCanvas canvas)
        {
            // Stock files can store counts per sheet. The parts panel counts every physical copy.
            foreach ((SinglePartInfo part, int count) in GetSinglePartInfosFromCamShapes(canvas.GetCurrentCamShapes(), canvas))
            {
                part.NestedParts = count * canvas.CurrentSheetReplicateCount;
            }
        }

        public static List<ConnectedPartInfo> GetConnectedPartInfoFromSinglePart(CamCanvas camCanvas, SinglePartInfo singlePartInfo)
        {
            List<ConnectedPartInfo> connectedPartInfos = [];
            ArgumentNullException.ThrowIfNull(camCanvas);
            List<ConnectedPartInfo> otherConnectedPartInfos = [.. camCanvas.PartsCollection.OfType<ConnectedPartInfo>()];
            connectedPartInfos = [.. otherConnectedPartInfos.Where(connectedPartInfo => connectedPartInfo.RequireParentParts().Any(entry => entry.Key is SinglePartInfo && entry.Key.RequirePart().Id == singlePartInfo.RequirePart().Id))];
            connectedPartInfos.ForEach(otherConnectedPartInfo =>
            {
                _ = otherConnectedPartInfos.Remove(otherConnectedPartInfo);
            });
            int index;
            for (index = 0; index < connectedPartInfos.Count; index++)
            {
                List<ConnectedPartInfo> list = [.. otherConnectedPartInfos.Where(secondConnectedPartInfo => secondConnectedPartInfo.RequireParentParts().Any(otherEntry => otherEntry.Key.RequirePart().Id == connectedPartInfos[index].RequirePart().Id))];
                if (list != null && list.Count != 0)
                {
                    connectedPartInfos.AddRange(list);
                }
            }
            return connectedPartInfos;
        }

    }
}
