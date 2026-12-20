using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class PartPanelHelper
    {
        [CompilerGenerated]
        private sealed class Class2253
        {
            private sealed class Class2254
            {

                public string string_0;

                public bool method_0(string string_1)
                {
                    return string_1.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                }
            }

            public List<string> list_0;

            public int method_0(string string_0)
            {
                return Enumerable.Count(list_0, (string text) => text.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
            }
        }

        public static SinglePartInfo CreateSinglePart(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, int int_0, string string_0, string string_1, string string_2, ExtraInfo extraInfo_0, bool bool_0 = true)
        {
            SinglePartInfo singlePartInfo = new();
            if (camshapeTool_0 == null)
            {
                camshapeTool_0 = StaticCanvas.GetCamShapeFromFile(string_1);
            }
            camshapeTool_0.DrawingFillColor = string_2;
            IDrawObject realPart = camshapeTool_0.Clone();
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                camshapeTool_0.Move(new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
                camshapeTool_0.UpdateMeasurements();
                Configuration configuration = Configuration.GetConfiguration();
                CAMShapeTool cAMShapeTool = camshapeTool_0;
                if (bool_0)
                {
                    cAMShapeTool = (camshapeTool_1 != null) ? (camshapeTool_1.Clone() as CAMShapeTool) : (camshapeTool_0.Offset(configuration.CuttingOffset / 2.0, isInsideOffset: false, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer) as CAMShapeTool);
                }
                if (cAMShapeTool == null)
                {
                    return null;
                }
                cAMShapeTool.UpdateMeasurements();
                cAMShapeTool.MoveShape(new PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), cAMShapeTool.BoundingBox);
                cAMShapeTool.UpdateMeasurementsAndLocation();
                cAMShapeTool.Data = string_1;
                cAMShapeTool.DrawingFillColor = string_2;
                singlePartInfo.Part = cAMShapeTool;
                singlePartInfo.RealPart = realPart;
                singlePartInfo.Title = string_0;
                singlePartInfo.Data = string_1;
                singlePartInfo.TotalParts = int_0;
                singlePartInfo.NestedParts = 0;
                singlePartInfo.ExtraInfo = extraInfo_0;
            }
            singlePartInfo.DrawingFillColor = string_2;
            return singlePartInfo;
        }

        public static SinglePartInfo CreateSinglePart(int int_0, string string_0, string string_1, CAMShapeTool camshapeTool_0, string string_2, bool bool_0 = true)
        {
            SinglePartInfo singlePartInfo = new();
            if (camshapeTool_0 == null)
            {
                camshapeTool_0 = StaticCanvas.GetCamShapeFromFile(string_1);
            }
            camshapeTool_0.DrawingFillColor = string_2;
            IDrawObject realPart = camshapeTool_0.Clone();
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                camshapeTool_0.Move(new UnitPoint(0.0 - camshapeTool_0.CurrentLocation.Left, 0.0 - camshapeTool_0.CurrentLocation.Top));
                camshapeTool_0.UpdateMeasurements();
                Configuration configuration = Configuration.GetConfiguration();
                CAMShapeTool cAMShapeTool = camshapeTool_0;
                if (bool_0)
                {
                    cAMShapeTool = (CAMShapeTool)camshapeTool_0.Offset(configuration.CuttingOffset / 2.0, isInsideOffset: false, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                }
                if (cAMShapeTool == null)
                {
                    return null;
                }
                cAMShapeTool.UpdateMeasurements();
                cAMShapeTool.MoveShape(new PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), cAMShapeTool.BoundingBox);
                cAMShapeTool.UpdateMeasurementsAndLocation();
                cAMShapeTool.Data = string_1;
                singlePartInfo.Part = cAMShapeTool;
                singlePartInfo.RealPart = realPart;
                singlePartInfo.Title = string_0;
                singlePartInfo.Data = string_1;
                singlePartInfo.TotalParts = int_0;
                singlePartInfo.NestedParts = 0;
            }
            singlePartInfo.DrawingFillColor = string_2;
            return singlePartInfo;
        }

        public static bool IsValidConnectedPartForNesting(ConnectedPartInfo connectedPartInfo_0, ref bool bool_0)
        {
            bool flag = true;
            foreach (KeyValuePair<IPartInfo, int> parentPart in connectedPartInfo_0.ParentParts)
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
                    bool_0 = key.Exclude;
                    break;
                }
                flag = false;
                break;
            }
            if (!flag)
            {
                return false;
            }
            return true;
        }

        public static bool IsValidCommonCutPartForNesting(CommonCutPartInfo commonCutPartInfo_0, ref bool bool_0)
        {
            bool flag = true;
            foreach (KeyValuePair<IPartInfo, int> parentPart in commonCutPartInfo_0.ParentParts)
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
                    bool_0 = key.Exclude;
                    break;
                }
                flag = false;
                break;
            }
            if (!flag)
            {
                return false;
            }
            return true;
        }

        public static bool IsValidGroupPartForNesting(GroupedPartInfo groupedPartInfo_0, ref bool bool_0)
        {
            bool flag = true;
            foreach (KeyValuePair<IPartInfo, int> parentPart in groupedPartInfo_0.ParentParts)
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
                    bool_0 = key.Exclude;
                    break;
                }
                flag = false;
                break;
            }
            if (!flag)
            {
                return false;
            }
            return true;
        }

        public static bool IsValidShapesGrouping(IEnumerable<CAMShapeTool> ienumerable_0, CamCanvas wpfcamCanvas_0)
        {
            IEnumerable<CAMShapeTool> enumerable = ienumerable_0.Distinct(new CAMShapeToolDataComparer());
            foreach (CAMShapeTool item in enumerable)
            {
                string string_0 = Convert.ToString(item.Data);
                IPartInfo partInfoFromData = GetPartInfoFromData(string_0, wpfcamCanvas_0);
                if (partInfoFromData != null)
                {
                    if (partInfoFromData.RemainingParts < ienumerable_0.Count((CAMShapeTool camshapeTool_0) => Convert.ToString(camshapeTool_0.Data) == string_0))
                    {
                        return false;
                    }
                    continue;
                }
                return false;
            }
            return true;
        }

        public static GroupedPartInfo CreateGroupPart(List<CAMShapeTool> list_0, CamCanvas wpfcamCanvas_0)
        {
            string uniqueGroupPartFileName = ApplicationExtensions.GetUniqueGroupPartFileName();
            List<IDrawObject> list = new();
            foreach (CAMShapeTool item in list_0)
            {
                list.AddRange(item.GetDrawingObjects());
            }
            new CCAImportExport().SaveCamShapes(list_0, uniqueGroupPartFileName);
            Dictionary<IPartInfo, int> dictionary = new();
            IEnumerable<CAMShapeTool> enumerable = list_0.Distinct(new CAMShapeToolDataComparer());
            foreach (CAMShapeTool camshapeTool_0 in enumerable)
            {
                IPartInfo partInfoFromData = GetPartInfoFromData(camshapeTool_0.Data as string, wpfcamCanvas_0);
                if (partInfoFromData != null)
                {
                    dictionary.Add(partInfoFromData, Enumerable.Count(list_0, (CAMShapeTool cAMShapeTool) => Equals(cAMShapeTool.Data, camshapeTool_0.Data)));
                }
            }
            return new GroupedPartInfo(uniqueGroupPartFileName, dictionary);
        }

        public static ConnectedPartInfo CreateConnectedPart(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, List<LineTool> list_1, CamCanvas wpfcamCanvas_0)
        {
            Dictionary<IPartInfo, int> dictionary = new();
            IEnumerable<object> enumerable = list_0.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.Data);
            foreach (string item in enumerable)
            {
                IPartInfo partInfoFromData = GetPartInfoFromData(item, wpfcamCanvas_0);
                if (partInfoFromData != null)
                {
                    if (!dictionary.ContainsKey(partInfoFromData))
                    {
                        dictionary.Add(partInfoFromData, 1);
                    }
                    else
                    {
                        dictionary[partInfoFromData]++;
                    }
                }
            }
            ConnectedPartInfo connectedPartInfo = new(camshapeTool_0, dictionary, list_0, list_1);
            connectedPartInfo.Title = camshapeTool_0.ShapeName;
            connectedPartInfo.Data = camshapeTool_0.Data.ToString();
            connectedPartInfo.DrawingFillColor = camshapeTool_0.DrawingFillColor;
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

        public static CommonCutPartInfo CreateCommonCutPart(CAMShapeTool camshapeTool_0, List<object> list_0, List<CommonCutType> list_1, CamCanvas wpfcamCanvas_0)
        {
            Dictionary<IPartInfo, int> dictionary = new();
            foreach (string item in list_0)
            {
                IPartInfo partInfoFromData = GetPartInfoFromData(item, wpfcamCanvas_0);
                if (partInfoFromData != null)
                {
                    if (!dictionary.ContainsKey(partInfoFromData))
                    {
                        dictionary.Add(partInfoFromData, 1);
                    }
                    else
                    {
                        dictionary[partInfoFromData]++;
                    }
                }
            }
            CommonCutPartInfo commonCutPartInfo = new(camshapeTool_0, dictionary);
            commonCutPartInfo.Title = camshapeTool_0.ShapeName;
            commonCutPartInfo.Data = camshapeTool_0.Data.ToString();
            commonCutPartInfo.CommonCutTypes = list_1;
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

        public static int GetRemainingShapeCount(IPartInfo ipartInfo_0, int int_0)
        {
            if (ipartInfo_0 is SinglePartInfo)
            {
                return ipartInfo_0.RemainingParts;
            }
            int num = -1;
            foreach (KeyValuePair<IPartInfo, int> parentPart in ipartInfo_0.ParentParts)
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
            return num / int_0;
        }

        public static bool LoadPartObjectsToCanvasForManualNesting(IPartInfo ipartInfo_0, CamCanvas wpfcamCanvas_0)
        {
            wpfcamCanvas_0.DataModel.DeleteObject(ManualNesting.CurrentShape);
            wpfcamCanvas_0.DataModel.DeleteObject(ManualNesting.CurrentShapeShadow);
            wpfcamCanvas_0.DataModel.ClearTemporaryLayer();
            IDrawObject part = ipartInfo_0.Part;
            CAMShapeTool currentShape = ManualNesting.CurrentShape;
            if (currentShape != null && currentShape.Id == ipartInfo_0.Part.Id)
            {
                if (ManualNesting.CurrentShape != null)
                {
                    CanvasCommandHelper.MoveExceptOuter(ManualNesting.CurrentShape, wpfcamCanvas_0.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
                    ManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
                }
                Configuration configuration = Configuration.GetConfiguration();
                ManualNesting.CurrentShape.MoveShape(new PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), ManualNesting.CurrentShape.BoundingBox);
                ManualNesting.CurrentShape.DistanceOffset = new UnitPoint(0.0, 0.0);
                ManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
                ManualNesting.CurrentShapeShadow.MoveShape(new PointF(configuration.SheetLeftMargin, configuration.SheetBottomMargin), ManualNesting.CurrentShapeShadow.BoundingBox);
                ManualNesting.CurrentShapeShadow.DistanceOffset = new UnitPoint(0.0, 0.0);
                ManualNesting.CurrentShapeShadow.UpdateMeasurementsAndLocation();
                UnitPoint offSet = ManualNesting.CurrentShape.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(ManualNesting.CurrentShapeOffsetted.CurrentLocation);
                ManualNesting.CurrentShapeOffsetted.Move(offSet);
                ManualNesting.CurrentShapeOffsetted.DistanceOffset = new UnitPoint(0.0, 0.0);
                ManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
                wpfcamCanvas_0.DataModel.AddObject(wpfcamCanvas_0.DataModel.TemporaryLayer, ManualNesting.CurrentShape);
                wpfcamCanvas_0.DataModel.AddObject(wpfcamCanvas_0.DataModel.TemporaryLayer, ManualNesting.CurrentShapeShadow);
                ManualNesting.ShapeLastPosition = new UnitPoint(ManualNesting.CurrentShape.CurrentLocation.Left, ManualNesting.CurrentShape.CurrentLocation.Top);
                ManualNesting.SheetShapes = wpfcamCanvas_0.DataModel.DrawingObjects.OfType<CAMShapeTool>().ToList();
                return true;
            }
            CAMShapeTool cAMShapeTool = (CAMShapeTool)part.Clone();
            if (cAMShapeTool == null)
            {
                return false;
            }
            wpfcamCanvas_0.DataModel.DeselectedAllShapes();
            ManualNesting.SheetShapes = wpfcamCanvas_0.DataModel.DrawingObjects.OfType<CAMShapeTool>().ToList();
            Configuration configuration2 = Configuration.GetConfiguration();
            cAMShapeTool.IsSelected = true;
            cAMShapeTool.MoveShape(new PointF(configuration2.SheetLeftMargin, configuration2.SheetBottomMargin), cAMShapeTool.BoundingBox);
            cAMShapeTool.DistanceOffset = new UnitPoint(0.0, 0.0);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            cAMShapeTool.Data = ipartInfo_0.Data;
            cAMShapeTool.ShapeName = ipartInfo_0.Title;
            cAMShapeTool.DrawingFillColor = ipartInfo_0.DrawingFillColor;
            wpfcamCanvas_0.DataModel.AddObject(wpfcamCanvas_0.DataModel.TemporaryLayer, cAMShapeTool);
            ManualNesting.CurrentShape = cAMShapeTool;
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)ManualNesting.CurrentShape.Clone();
            double distanceBetweenShapes = configuration2.DistanceBetweenShapes;
            CloseShapeTool closeShapeTool = (CloseShapeTool)cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Offset(distanceBetweenShapes, isInsideOffset: false, cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer, canResolveLoops: false);
            if (closeShapeTool == null)
            {
                closeShapeTool = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer;
            }
            closeShapeTool.UpdateMeasurementsAndLocation();
            ManualNesting.CurrentShapeOffsetted = closeShapeTool;
            ManualNesting.DistanceBetweenShapes = configuration2.DistanceBetweenShapes;
            ManualNesting.CurrentShape.OffsettedPart = closeShapeTool;
            ManualNesting.CurrentShapeShadow = (CAMShapeTool)ManualNesting.CurrentShape.Clone();
            ManualNesting.CurrentShapeShadow.IsShadowShape = true;
            wpfcamCanvas_0.DataModel.AddObject(wpfcamCanvas_0.DataModel.TemporaryLayer, ManualNesting.CurrentShapeShadow);
            RectangleF currentLocation = ManualNesting.CurrentShape.CurrentLocation;
            ManualNesting.ShapeLastPosition = new UnitPoint(currentLocation.Left, currentLocation.Top);
            return true;
        }

        public static void LoadPartsToCamCanvas(List<CAMShapeTool> list_0, CamCanvas wpfcamCanvas_0, bool bool_0 = true)
        {
            Dictionary<string, int> dictionary = new();
            foreach (CAMShapeTool item in list_0)
            {
                if (dictionary.ContainsKey(item.Id))
                {
                    dictionary[item.Id]++;
                }
                else
                {
                    dictionary.Add(item.Id, 1);
                }
            }
            List<CAMShapeTool> list = list_0.Distinct(new CAMShapeIDComparer()).ToList();
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list[i];
                string shapeName = cAMShapeTool.ShapeName;
                string text = cAMShapeTool.Data as string;
                if (!File.Exists(text))
                {
                    continue;
                }
                bool flag = false;
                foreach (IPartInfo item2 in wpfcamCanvas_0.PartsCollection)
                {
                    if (item2 is SinglePartInfo)
                    {
                        SinglePartInfo singlePartInfo = item2 as SinglePartInfo;
                        if (singlePartInfo.Data.Equals(text, StringComparison.InvariantCultureIgnoreCase))
                        {
                            singlePartInfo.TotalParts += dictionary[cAMShapeTool.Id];
                            flag = true;
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    SinglePartInfo singlePartInfo2 = CreateSinglePart(dictionary[cAMShapeTool.Id], shapeName, text, null, cAMShapeTool.DrawingFillColor, bool_0);
                    if (singlePartInfo2 != null)
                    {
                        singlePartInfo2.NestedParts = singlePartInfo2.TotalParts;
                        wpfcamCanvas_0.PartsCollection.Add(singlePartInfo2);
                    }
                }
            }
        }

        public static IPartInfo GetPartInfoFromData(string string_0, CamCanvas wpfcamCanvas_0)
        {
            return wpfcamCanvas_0.PartsCollection.SingleOrDefault((IPartInfo ipartInfo_0) => ipartInfo_0.Data.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
        }

        public static void UpdateDependentPartsQuantities(IPartInfo ipartInfo_0)
        {
            if (ipartInfo_0.DependentParts == null)
            {
                return;
            }
            foreach (IPartInfo dependentPart in ipartInfo_0.DependentParts)
            {
                if (dependentPart is SinglePartInfo)
                {
                    (dependentPart as SinglePartInfo).UpdateTotalPartsQuantity();
                }
                else if (dependentPart is ConnectedPartInfo)
                {
                    (dependentPart as ConnectedPartInfo).UpdateTotalPartsQuantity();
                }
                else if (dependentPart is GroupedPartInfo)
                {
                    (dependentPart as GroupedPartInfo).UpdateTotalPartsQuantity();
                }
            }
        }

        public static Dictionary<SinglePartInfo, int> GetSingleParts(IPartInfo ipartInfo_0, int int_0)
        {
            Dictionary<SinglePartInfo, int> dictionary = new();
            if (ipartInfo_0 is SinglePartInfo)
            {
                dictionary.AddToDictionaryToIncrease(ipartInfo_0 as SinglePartInfo, int_0);
            }
            else
            {
                foreach (KeyValuePair<IPartInfo, int> parentPart in ipartInfo_0.ParentParts)
                {
                    foreach (KeyValuePair<SinglePartInfo, int> singlePart in GetSingleParts(parentPart.Key, parentPart.Value))
                    {
                        dictionary.AddToDictionaryToIncrease(singlePart.Key, singlePart.Value * int_0);
                    }
                }
            }
            return dictionary;
        }

        public static Dictionary<IPartInfo, int> GetPartInfosFromCamShapes(List<CAMShapeTool> list_0, CamCanvas wpfcamCanvas_0)
        {
            List<string> list_1 = (from camshapeTool_0 in list_0
                                   where !string.IsNullOrEmpty(camshapeTool_0.Data as string)
                                   select camshapeTool_0.Data as string).ToList();
            Dictionary<string, int> dictionary = new();
            dictionary = list_1.Distinct().ToDictionary((string string_0) => string_0, (string string_0) => Enumerable.Count(list_1, (string text) => text.Equals(string_0, StringComparison.InvariantCultureIgnoreCase)));
            Dictionary<IPartInfo, int> dictionary2 = new();
            foreach (KeyValuePair<string, int> item in dictionary)
            {
                IPartInfo partInfoFromData = GetPartInfoFromData(item.Key, wpfcamCanvas_0);
                if (partInfoFromData != null)
                {
                    dictionary2.Add(partInfoFromData, item.Value);
                }
            }
            return dictionary2;
        }

        public static Dictionary<SinglePartInfo, int> GetSinglePartInfosFromCamShapes(List<CAMShapeTool> list_0, CamCanvas wpfcamCanvas_0)
        {
            Dictionary<IPartInfo, int> partInfosFromCamShapes = GetPartInfosFromCamShapes(list_0, wpfcamCanvas_0);
            Dictionary<SinglePartInfo, int> dictionary = new();
            foreach (KeyValuePair<IPartInfo, int> item in partInfosFromCamShapes)
            {
                if (item.Key is SinglePartInfo)
                {
                    dictionary.AddToDictionaryToIncrease(item.Key as SinglePartInfo, item.Value);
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

        public static void MergePartsCollection(List<IPartInfo> list_0, CamCanvas wpfcamCanvas_0, double double_0)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                IPartInfo partInfo = list_0[i];
                string string_0 = partInfo.Data;
                string empty = string.Empty;
                if (partInfo is GroupedPartInfo)
                {
                    empty = ApplicationExtensions.GetUniqueTmpGroupPartFileName(Path.GetExtension(string_0));
                    if (partInfo.Part is CAMShapeTool)
                    {
                        (partInfo.Part as CAMShapeTool).Data = empty;
                    }
                    List<CAMShapeTool> list = new();
                    List<IDrawObject> parts = (partInfo as GroupedPartInfo).Parts;
                    foreach (IDrawObject item in parts)
                    {
                        list.Add(item as CAMShapeTool);
                    }
                    new CCAImportExport().SaveCamShapes(list, empty);
                }
                else if (partInfo is ConnectedPartInfo)
                {
                    List<IDrawObject> list2 = new();
                    empty = ApplicationExtensions.GetUniqueTmpGroupPartFileName(Path.GetExtension(string_0));
                    if (partInfo.Part is CAMShapeTool)
                    {
                        (partInfo.Part as CAMShapeTool).Data = empty;
                    }
                    list2.Add(partInfo.Part);
                    Class2453.smethod_0(string_0).Save(list2, empty);
                }
                else
                {
                    List<IDrawObject> list3 = new();
                    CAMShapeTool cAMShapeTool = partInfo.Part as CAMShapeTool;
                    empty = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueTmpStandardPartFileName(Path.GetExtension(string_0)));
                    if (partInfo is SinglePartInfo { RealPart: CAMShapeTool original })
                    {
                        CAMShapeTool copy = (CAMShapeTool)original.Clone();
                        copy.Data = empty;
                        list3.AddRange(copy.GetDrawingObjects());
                    }
                    else if (partInfo.ParentParts == null)
                    {
                        IDrawObject drawObject = cAMShapeTool.Offset(double_0 / 2.0, isInsideOffset: true, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool);
                        if (drawObject != null)
                        {
                            list3.AddRange((drawObject as CAMShapeTool).GetDrawingObjects());
                        }
                        else
                        {
                            list3.AddRange(cAMShapeTool.GetDrawingObjects());
                        }
                    }
                    else
                    {
                        list3.AddRange(cAMShapeTool.GetDrawingObjects());
                    }
                    Class2453.smethod_0(string_0).Save(list3, empty);
                }
                partInfo.Data = empty;
                wpfcamCanvas_0.PartsCollection.Add(partInfo);
                foreach (CAMShapeTool item2 in from camshapeTool_0 in wpfcamCanvas_0.GetCamShapes()
                                               where camshapeTool_0.Data != null && camshapeTool_0.Data.Equals(string_0)
                                               select camshapeTool_0)
                {
                    item2.Data = empty;
                }
            }
            RestoreNestedQuantities(wpfcamCanvas_0);
        }

        internal static void RestoreNestedQuantities(CamCanvas canvas)
        {
            // Stock files can store counts per sheet. The parts panel counts every physical copy.
            foreach ((SinglePartInfo part, int count) in GetSinglePartInfosFromCamShapes(canvas.GetCurrentCamShapes(), canvas))
            {
                part.NestedParts = count * canvas.CurrentSheetReplicateCount;
            }
        }

        public static List<ConnectedPartInfo> GetConnectedPartInfoFromSinglePart(CamCanvas wpfcamCanvas_0, SinglePartInfo singlePartInfo_0)
        {
            List<ConnectedPartInfo> list_0 = new();
            List<ConnectedPartInfo> list_1 = wpfcamCanvas_0.PartsCollection.Where((IPartInfo ipartInfo_0) => ipartInfo_0 is ConnectedPartInfo).Cast<ConnectedPartInfo>().ToList();
            list_0 = list_1.Where((ConnectedPartInfo connectedPartInfo_0) => connectedPartInfo_0.ParentParts.Any((KeyValuePair<IPartInfo, int> keyValuePair_0) => keyValuePair_0.Key is SinglePartInfo && keyValuePair_0.Key.Part.Id == singlePartInfo_0.Part.Id)).ToList();
            list_0.ForEach((ConnectedPartInfo connectedPartInfo_0) =>
            {
                list_1.Remove(connectedPartInfo_0);
            });
            int int_0;
            for (int_0 = 0; int_0 < list_0.Count; int_0++)
            {
                List<ConnectedPartInfo> list = list_1.Where((ConnectedPartInfo connectedPartInfo_0) => connectedPartInfo_0.ParentParts.Any((KeyValuePair<IPartInfo, int> keyValuePair_0) => keyValuePair_0.Key.Part.Id == list_0[int_0].Part.Id)).ToList();
                if (list != null && list.Count != 0)
                {
                    list_0.AddRange(list);
                }
            }
            return list_0;
        }

    }
}
