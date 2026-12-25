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
using System.IO;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal static class PartPanelHelper
    {

        public static SinglePartInfo? CreateSinglePart(CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, int totalParts, string title, string data, string drawingFillColor, ExtraInfo extraInfo0, bool bool0 = true)
        {
            SinglePartInfo singlePartInfo = new();
            camshapeTool0 ??= StaticCanvas.GetCamShapeFromFile(data);
            camshapeTool0.DrawingFillColor = drawingFillColor;
            IDrawObject realPart = camshapeTool0.Clone();
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                camshapeTool0.Move(new UnitPoint(0.0 - camshapeTool0.CurrentLocation.Left, 0.0 - camshapeTool0.CurrentLocation.Top));
                camshapeTool0.UpdateMeasurements();
                Configuration configuration = Configuration.GetConfiguration();
                CAMShapeTool? cAMShapeTool = camshapeTool0;
                if (bool0)
                {
                    cAMShapeTool = (camshapeTool1 != null) ? ((CAMShapeTool)camshapeTool1.Clone()) : (camshapeTool0.Offset(configuration.CuttingOffset / 2.0, isInsideOffset: false, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer) as CAMShapeTool);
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
                singlePartInfo.ExtraInfo = extraInfo0;
            }
            singlePartInfo.DrawingFillColor = drawingFillColor;
            return singlePartInfo;
        }

        public static SinglePartInfo? CreateSinglePart(int totalParts, string title, string data, CAMShapeTool? camshapeTool0, string? drawingFillColor, bool bool0 = true)
        {
            SinglePartInfo singlePartInfo = new();
            camshapeTool0 ??= StaticCanvas.GetCamShapeFromFile(data);
            camshapeTool0.DrawingFillColor = drawingFillColor;
            IDrawObject realPart = camshapeTool0.Clone();
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                camshapeTool0.Move(new UnitPoint(0.0 - camshapeTool0.CurrentLocation.Left, 0.0 - camshapeTool0.CurrentLocation.Top));
                camshapeTool0.UpdateMeasurements();
                Configuration configuration = Configuration.GetConfiguration();
                CAMShapeTool? cAMShapeTool = camshapeTool0;
                if (bool0)
                {
                    cAMShapeTool = (CAMShapeTool?)camshapeTool0.Offset(configuration.CuttingOffset / 2.0, isInsideOffset: false, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer);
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

        public static bool IsValidConnectedPartForNesting(ConnectedPartInfo connectedPartInfo0, ref bool exclude)
        {
            bool flag = true;
            ArgumentNullException.ThrowIfNull(connectedPartInfo0);
            foreach (KeyValuePair<IPartInfo, int> parentPart in connectedPartInfo0.RequireParentParts())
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

        public static bool IsValidCommonCutPartForNesting(CommonCutPartInfo commonCutPartInfo0, ref bool exclude)
        {
            bool flag = true;
            ArgumentNullException.ThrowIfNull(commonCutPartInfo0);
            foreach (KeyValuePair<IPartInfo, int> parentPart in commonCutPartInfo0.RequireParentParts())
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

        public static bool IsValidGroupPartForNesting(GroupedPartInfo groupedPartInfo0, ref bool exclude)
        {
            bool flag = true;
            ArgumentNullException.ThrowIfNull(groupedPartInfo0);
            foreach (KeyValuePair<IPartInfo, int> parentPart in groupedPartInfo0.RequireParentParts())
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

        public static bool IsValidShapesGrouping(IEnumerable<CAMShapeTool> ienumerable0, CamCanvas wpfcamCanvas0)
        {
            List<CAMShapeTool> shapes = [.. ienumerable0];
            IEnumerable<CAMShapeTool> enumerable = shapes.Distinct(new CAMShapeToolDataComparer());
            foreach (CAMShapeTool item in enumerable)
            {
                string? string_0 = Convert.ToString(item.Data, System.Globalization.CultureInfo.CurrentCulture);
                IPartInfo? partInfoFromData = GetPartInfoFromData(string_0, wpfcamCanvas0);
                if (partInfoFromData != null)
                {
                    if (partInfoFromData.RemainingParts < shapes.Count(camShape =>
                        Convert.ToString(camShape.Data, System.Globalization.CultureInfo.CurrentCulture) == string_0))
                    {
                        return false;
                    }
                    continue;
                }
                return false;
            }
            return true;
        }

        public static GroupedPartInfo CreateGroupPart(List<CAMShapeTool> camShapes, CamCanvas wpfcamCanvas0)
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
                IPartInfo? partInfoFromData = GetPartInfoFromData(camShape.Data as string, wpfcamCanvas0);
                if (partInfoFromData != null)
                {
                    dictionary.Add(partInfoFromData, Enumerable.Count(camShapes, cAMShapeTool => Equals(cAMShapeTool.Data, camShape.Data)));
                }
            }
            return new GroupedPartInfo(uniqueGroupPartFileName, dictionary);
        }

        public static ConnectedPartInfo CreateConnectedPart(CAMShapeTool camshapeTool0, List<CAMShapeTool> camShapes, List<LineTool> lines, CamCanvas wpfcamCanvas0)
        {
            Dictionary<IPartInfo, int> dictionary = [];
            IEnumerable<object?> enumerable = camShapes.Select(cAMShapeTool => cAMShapeTool.Data);
            foreach (string? item in enumerable.Cast<string?>())
            {
                IPartInfo? partInfoFromData = GetPartInfoFromData(item, wpfcamCanvas0);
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
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            ConnectedPartInfo connectedPartInfo = new(camshapeTool0, dictionary, camShapes, lines)
            {
                Title = camshapeTool0.ShapeName,
                Data = (camshapeTool0.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? string.Empty,
                DrawingFillColor = camshapeTool0.DrawingFillColor
            };
            int num = -1;
            foreach (KeyValuePair<IPartInfo, int> item2 in dictionary)
            {
                if (item2.Key != null)
                {
                    IPartInfo key = item2.Key;
                    int num2 = (key.RemainingParts + item2.Value) / item2.Value;
                    if (num > num2 || num == -1)
                    {
                        num = num2;
                    }
                }
            }
            connectedPartInfo.TotalParts = num;
            return connectedPartInfo;
        }

        public static CommonCutPartInfo CreateCommonCutPart(CAMShapeTool camshapeTool0, IReadOnlyList<object?> list0, List<CommonCutType> commonCutTypes, CamCanvas wpfcamCanvas0)
        {
            Dictionary<IPartInfo, int> dictionary = [];
            foreach (string? item in list0.Cast<string?>())
            {
                IPartInfo? partInfoFromData = GetPartInfoFromData(item, wpfcamCanvas0);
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
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CommonCutPartInfo commonCutPartInfo = new(camshapeTool0, dictionary)
            {
                Title = camshapeTool0.ShapeName,
                Data = (camshapeTool0.Data ?? throw new UnreachableException("Data has no value.")).ToString() ?? string.Empty,
                CommonCutTypes = commonCutTypes
            };
            int num = -1;
            foreach (KeyValuePair<IPartInfo, int> item2 in dictionary)
            {
                if (item2.Key != null)
                {
                    IPartInfo key = item2.Key;
                    int num2 = key.RemainingParts / item2.Value;
                    if (num > num2 || num == -1)
                    {
                        num = num2;
                    }
                }
            }
            commonCutPartInfo.TotalParts = num;
            return commonCutPartInfo;
        }

        public static int GetRemainingShapeCount(IPartInfo ipartInfo0, int currentSheetReplicateCount)
        {
            if (ipartInfo0 is SinglePartInfo)
            {
                return ipartInfo0.RemainingParts;
            }
            int num = -1;
            ArgumentNullException.ThrowIfNull(ipartInfo0);
            foreach (KeyValuePair<IPartInfo, int> parentPart in ipartInfo0.RequireParentParts())
            {
                if (parentPart.Key != null)
                {
                    IPartInfo key = parentPart.Key;
                    int num2 = key.RemainingParts / parentPart.Value;
                    if (num > num2 || num == -1)
                    {
                        num = num2;
                    }
                }
            }
            return num / currentSheetReplicateCount;
        }

        public static bool LoadPartObjectsToCanvasForManualNesting(IPartInfo ipartInfo0, CamCanvas wpfcamCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            if (ManualNesting.CurrentShape is { } previousShape)
            {
                wpfcamCanvas0.DataModel.DeleteObject(previousShape);
            }
            if (ManualNesting.CurrentShapeShadow is { } previousShadow)
            {
                wpfcamCanvas0.DataModel.DeleteObject(previousShadow);
            }
            wpfcamCanvas0.DataModel.ClearTemporaryLayer();
            ArgumentNullException.ThrowIfNull(ipartInfo0);
            IDrawObject part = ipartInfo0.RequirePart();
            CAMShapeTool? currentShape = ManualNesting.CurrentShape;
            if (currentShape is not null && currentShape.Id == part.Id
                && ManualNesting.CurrentShapeShadow is { } currentShapeShadow
                && ManualNesting.CurrentShapeOffsetted is { } currentShapeOffsetted)
            {
                CanvasCommandHelper.MoveExceptOuter(currentShape, wpfcamCanvas0.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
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
                wpfcamCanvas0.DataModel.AddObject(wpfcamCanvas0.DataModel.TemporaryLayer, currentShape);
                wpfcamCanvas0.DataModel.AddObject(wpfcamCanvas0.DataModel.TemporaryLayer, currentShapeShadow);
                ManualNesting.ShapeLastPosition = new UnitPoint(currentShape.CurrentLocation.Left, currentShape.CurrentLocation.Top);
                ManualNesting.SheetShapes = [.. wpfcamCanvas0.DataModel.DrawingObjects.OfType<CAMShapeTool>()];
                return true;
            }
            CAMShapeTool cAMShapeTool = (CAMShapeTool)part.Clone();
            if (cAMShapeTool == null)
            {
                return false;
            }
            wpfcamCanvas0.DataModel.DeselectedAllShapes();
            ManualNesting.SheetShapes = [.. wpfcamCanvas0.DataModel.DrawingObjects.OfType<CAMShapeTool>()];
            Configuration configuration2 = Configuration.GetConfiguration();
            cAMShapeTool.IsSelected = true;
            cAMShapeTool.MoveShape(new PointF(configuration2.SheetLeftMargin, configuration2.SheetBottomMargin), cAMShapeTool.BoundingBox);
            cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            cAMShapeTool.Data = ipartInfo0.Data;
            cAMShapeTool.ShapeName = ipartInfo0.Title;
            cAMShapeTool.DrawingFillColor = ipartInfo0.DrawingFillColor;
            wpfcamCanvas0.DataModel.AddObject(wpfcamCanvas0.DataModel.TemporaryLayer, cAMShapeTool);
            ManualNesting.CurrentShape = cAMShapeTool;
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)cAMShapeTool.Clone();
            double distanceBetweenShapes = configuration2.DistanceBetweenShapes;
            CloseShapeTool? closeShapeTool = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().Offset(distanceBetweenShapes, isInsideOffset: false, cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer(), canResolveLoops: false) as CloseShapeTool;
            closeShapeTool ??= cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer();
            closeShapeTool.UpdateMeasurementsAndLocation();
            ManualNesting.CurrentShapeOffsetted = closeShapeTool;
            ManualNesting.DistanceBetweenShapes = configuration2.DistanceBetweenShapes;
            cAMShapeTool.OffsettedPart = closeShapeTool;
            CAMShapeTool newShapeShadow = (CAMShapeTool)cAMShapeTool.Clone();
            ManualNesting.CurrentShapeShadow = newShapeShadow;
            newShapeShadow.IsShadowShape = true;
            wpfcamCanvas0.DataModel.AddObject(wpfcamCanvas0.DataModel.TemporaryLayer, newShapeShadow);
            RectangleF currentLocation = cAMShapeTool.CurrentLocation;
            ManualNesting.ShapeLastPosition = new UnitPoint(currentLocation.Left, currentLocation.Top);
            return true;
        }

        public static void LoadPartsToCamCanvas(IReadOnlyList<CAMShapeTool> camShapes, CamCanvas wpfcamCanvas0, bool bool0 = true)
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
                ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
                ObservableCollection<IPartInfo> canvasParts = wpfcamCanvas0.PartsCollection;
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
                    SinglePartInfo? singlePartInfo2 = CreateSinglePart(dictionary[cAMShapeTool.Id], shapeName, text, null, cAMShapeTool.DrawingFillColor, bool0);
                    if (singlePartInfo2 != null)
                    {
                        singlePartInfo2.NestedParts = singlePartInfo2.TotalParts;
                        canvasParts.Add(singlePartInfo2);
                    }
                }
            }
        }

        public static IPartInfo? GetPartInfoFromData(string? string0, CamCanvas wpfcamCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            return string0 == null ? null : wpfcamCanvas0.PartsCollection.SingleOrDefault(part => string.Equals(part.Data, string0, StringComparison.OrdinalIgnoreCase));
        }

        public static void UpdateDependentPartsQuantities(IPartInfo ipartInfo0)
        {
            ArgumentNullException.ThrowIfNull(ipartInfo0);
            if (ipartInfo0.DependentParts == null)
            {
                return;
            }
            foreach (IPartInfo dependentPart in ipartInfo0.DependentParts)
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

        public static Dictionary<SinglePartInfo, int> GetSingleParts(IPartInfo ipartInfo0, int int0)
        {
            Dictionary<SinglePartInfo, int> dictionary = [];
            if (ipartInfo0 is SinglePartInfo part)
            {
                dictionary.AddToDictionaryToIncrease(part, int0);
            }
            else
            {
                ArgumentNullException.ThrowIfNull(ipartInfo0);
                foreach (KeyValuePair<IPartInfo, int> parentPart in ipartInfo0.RequireParentParts())
                {
                    foreach (KeyValuePair<SinglePartInfo, int> singlePart in GetSingleParts(parentPart.Key, parentPart.Value))
                    {
                        dictionary.AddToDictionaryToIncrease(singlePart.Key, singlePart.Value * int0);
                    }
                }
            }
            return dictionary;
        }

        public static Dictionary<IPartInfo, int> GetPartInfosFromCamShapes(IReadOnlyList<CAMShapeTool> camShapes, CamCanvas wpfcamCanvas0)
        {
            List<string> list_1 = [.. from camshapeTool_0 in camShapes
                                   where !string.IsNullOrEmpty(camshapeTool_0.Data as string)
                                   select camshapeTool_0.Data as string];
            Dictionary<string, int> dictionary = [];
            dictionary = list_1.Distinct().ToDictionary(string_0 => string_0, string_0 => Enumerable.Count(list_1, text => text.Equals(string_0, StringComparison.OrdinalIgnoreCase)));
            Dictionary<IPartInfo, int> dictionary2 = [];
            foreach (KeyValuePair<string, int> item in dictionary)
            {
                IPartInfo? partInfoFromData = GetPartInfoFromData(item.Key, wpfcamCanvas0);
                if (partInfoFromData != null)
                {
                    dictionary2.Add(partInfoFromData, item.Value);
                }
            }
            return dictionary2;
        }

        public static Dictionary<SinglePartInfo, int> GetSinglePartInfosFromCamShapes(IReadOnlyList<CAMShapeTool> camShapes, CamCanvas wpfcamCanvas0)
        {
            Dictionary<IPartInfo, int> partInfosFromCamShapes = GetPartInfosFromCamShapes(camShapes, wpfcamCanvas0);
            Dictionary<SinglePartInfo, int> dictionary = [];
            foreach (KeyValuePair<IPartInfo, int> item in partInfosFromCamShapes)
            {
                if (item.Key is SinglePartInfo part)
                {
                    dictionary.AddToDictionaryToIncrease(part, item.Value);
                    continue;
                }
                Dictionary<SinglePartInfo, int> singleParts = GetSingleParts(item.Key, item.Value);
                foreach (KeyValuePair<SinglePartInfo, int> item2 in singleParts)
                {
                    dictionary.AddToDictionaryToIncrease(item2.Key, item2.Value);
                }
            }
            return dictionary;
        }

        public static void MergePartsCollection(IReadOnlyList<IPartInfo> partInfos, CamCanvas wpfcamCanvas0, double double0)
        {
            ArgumentNullException.ThrowIfNull(partInfos);
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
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
                        IDrawObject? drawObject = cAMShapeTool.Offset(double0 / 2.0, isInsideOffset: true, (CloseShapeTool)cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone());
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
                ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
                wpfcamCanvas0.PartsCollection.Add(partInfo);
                foreach (CAMShapeTool camShape in from camshapeTool_0 in wpfcamCanvas0.GetCamShapes()
                                                  where camshapeTool_0.Data != null && camshapeTool_0.Data.Equals(path)
                                                  select camshapeTool_0)
                {
                    camShape.Data = empty;
                }
            }
            RestoreNestedQuantities(wpfcamCanvas0);
        }

        internal static void RestoreNestedQuantities(CamCanvas canvas)
        {
            // Stock files can store counts per sheet. The parts panel counts every physical copy.
            foreach ((SinglePartInfo part, int count) in GetSinglePartInfosFromCamShapes(canvas.GetCurrentCamShapes(), canvas))
            {
                part.NestedParts = count * canvas.CurrentSheetReplicateCount;
            }
        }

        public static List<ConnectedPartInfo> GetConnectedPartInfoFromSinglePart(CamCanvas wpfcamCanvas0, SinglePartInfo singlePartInfo0)
        {
            List<ConnectedPartInfo> connectedPartInfos = [];
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            List<ConnectedPartInfo> otherConnectedPartInfos = [.. wpfcamCanvas0.PartsCollection.OfType<ConnectedPartInfo>()];
            connectedPartInfos = [.. otherConnectedPartInfos.Where(connectedPartInfo_0 => connectedPartInfo_0.RequireParentParts().Any(keyValuePair_0 => keyValuePair_0.Key is SinglePartInfo && keyValuePair_0.Key.RequirePart().Id == singlePartInfo0.RequirePart().Id))];
            connectedPartInfos.ForEach(connectedPartInfo_0 =>
            {
                _ = otherConnectedPartInfos.Remove(connectedPartInfo_0);
            });
            int int_0;
            for (int_0 = 0; int_0 < connectedPartInfos.Count; int_0++)
            {
                List<ConnectedPartInfo> list = [.. otherConnectedPartInfos.Where(connectedPartInfo_0 => connectedPartInfo_0.RequireParentParts().Any(keyValuePair_0 => keyValuePair_0.Key.RequirePart().Id == connectedPartInfos[int_0].RequirePart().Id))];
                if (list != null && list.Count != 0)
                {
                    connectedPartInfos.AddRange(list);
                }
            }
            return connectedPartInfos;
        }

    }
}
