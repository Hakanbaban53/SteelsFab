using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.Data.Providers;


namespace SteelsFab.CadCam.CAM.ImportExport
{
    internal partial class ESSIImportExport : IDrawingFileFormat
    {
        public CancellationToken CancellationToken { get; set; }

        public List<IDrawObject> Open(string FileName)
        {
            List<LeadPoint> list_ = [];
            List<EssiCloseShape> list = Method3(FileName, ref list_, out _);
            List<IDrawObject> drawObjects = [];
            list.ForEach(essiCloseShape =>
            {
                drawObjects.AddRange(essiCloseShape.GetAllDrawingObjects());
            });
            return drawObjects;
        }

        public static bool Open(string fileName, ref CamCanvas wpfcamCanvas0, ref bool bool0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            try
            {
                List<LeadPoint> list_ = [];
                List<LeadPoint> list = [];
                List<LeadPoint> secondLeadPoints = [];
                List<LeadPoint> thirdLeadPoints = [];
                List<LeadPoint> fourthLeadPoints = [];
                ToolPath toolPath = new(wpfcamCanvas0);
                List<EssiCloseShape> contours = Method3(fileName, ref list_, out EssiHeaderDetail? essiHeaderDetail);
                List<CAMShapeTool> camShapes = [];
                bool bool_1 = false;
                bool grouped = contours.Count > 0 && contours[0].CamShapeId.Contains('|', StringComparison.Ordinal);
                foreach (IGrouping<string, EssiCloseShape> group in contours.GroupBy(contour => contour.CamShapeId))
                {
                    camShapes.AddRange(ProcessEssiCloseShapeToCreateCamShapes([.. group], grouped, out bool_1));
                }
                if (camShapes.Count == 0)
                {
                    return false;
                }

                wpfcamCanvas0.DataModel.DeleteAllObject();
                Dictionary<string, (string Path, string Color)> partFiles = [];
                foreach (CAMShapeTool item in camShapes)
                {
                    if (item.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        item.UpdateMeasurementsAndLocation();
                    }
                    item.UniqueID = IDrawObject.GenerateNewID("UID");
                    if (!partFiles.TryGetValue(item.Id, out (string Path, string Color) partFile))
                    {
                        partFile = (ApplicationExtensions.GetUniqueTmpStandardPartFileName(), ShapeHelper.CreateRandomColor());
                        partFiles.Add(item.Id, partFile);
                    }

                    item.Data = partFile.Path;
                    item.DrawingFillColor = partFile.Color;
                    _ = new CCAImportExport().Save([item], partFile.Path);
                    wpfcamCanvas0.DataModel.AddObject(item);
                }
                bool0 = bool_1;
                toolPath.AddRange(list_);
                foreach (LeadPoint leadPoint in toolPath)
                {
                    if (leadPoint is MarkingShapeLeadPoint)
                    {
                        list.Add(leadPoint);
                    }
                    else if (leadPoint is OpenShapeLeadPoint)
                    {
                        secondLeadPoints.Add(leadPoint);
                    }
                    else if (leadPoint is InnerCloseShapeLeadPoint)
                    {
                        thirdLeadPoints.Add(leadPoint);
                    }
                    else if (leadPoint is OuterCloseShapeLeadPoint)
                    {
                        fourthLeadPoints.Add(leadPoint);
                    }
                }
                Smethod22(ref camShapes, ref wpfcamCanvas0, list, secondLeadPoints, thirdLeadPoints, fourthLeadPoints);
                if (essiHeaderDetail != null)
                {
                    Configuration configuration = Configuration.GetConfiguration();
                    if (essiHeaderDetail.SheetWidth.HasValue && essiHeaderDetail.SheetHeight.HasValue)
                    {
                        SheetHelper.SetCanvasSize(wpfcamCanvas0, essiHeaderDetail.SheetWidth.Value, essiHeaderDetail.SheetHeight.Value);
                        wpfcamCanvas0.SetSizeOfCanvas(new SizeF(essiHeaderDetail.SheetWidth.Value, essiHeaderDetail.SheetHeight.Value));
                    }
                    else
                    {
                        RectangleF fullBoundingRectangle = RectangleHelper.GetFullBoundingRectangle([.. (IEnumerable<IDrawObject>)camShapes]);
                        SheetHelper.SetCanvasSize(wpfcamCanvas0, fullBoundingRectangle.Width, fullBoundingRectangle.Height);
                        wpfcamCanvas0.SetSizeOfCanvas(new SizeF(fullBoundingRectangle.Width, fullBoundingRectangle.Height));
                    }
                    if (!string.IsNullOrEmpty(essiHeaderDetail.MaterialName))
                    {
                        MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.Instance;
                        Dictionary<int, string> materialMastersMaterialNames = materialMasterDataProvider.GetMaterialMastersMaterialNames();
                        if (Enumerable.Any(materialMastersMaterialNames, keyValuePair_0 => keyValuePair_0.Value.Equals(essiHeaderDetail.MaterialName, StringComparison.OrdinalIgnoreCase)))
                        {
                            configuration.MaterialId = materialMastersMaterialNames.First(keyValuePair_0 => keyValuePair_0.Value.Equals(essiHeaderDetail.MaterialName, StringComparison.OrdinalIgnoreCase)).Key;
                            if (!string.IsNullOrEmpty(essiHeaderDetail.MaterialType))
                            {
                                MaterialTypeDataProvider materialTypeDataProvider = MaterialTypeDataProvider.Instance;
                                Dictionary<int, string> materialTypeNames = materialTypeDataProvider.GetMaterialTypeNames(configuration.MaterialId);
                                if (Enumerable.Any(materialTypeNames, keyValuePair_0 => keyValuePair_0.Value.Equals(essiHeaderDetail.MaterialType, StringComparison.OrdinalIgnoreCase)))
                                {
                                    configuration.MaterialTypeId = materialTypeNames.First(keyValuePair_0 => keyValuePair_0.Value.Equals(essiHeaderDetail.MaterialType, StringComparison.OrdinalIgnoreCase)).Key;
                                    if (essiHeaderDetail.MaterialThickness.HasValue)
                                    {
                                        MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.Instance;
                                        Dictionary<int, double> materialThicknessValues = materialThicknessDataProvider.GetMaterialThicknessValues(configuration.MaterialId, configuration.MaterialTypeId);
                                        if (materialThicknessValues.ContainsValue(essiHeaderDetail.MaterialThickness.Value))
                                        {
                                            configuration.MaterialThicknessId = materialThicknessValues.First(keyValuePair_0 => keyValuePair_0.Value == essiHeaderDetail.MaterialThickness.Value).Key;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (essiHeaderDetail.CuttingOffset.HasValue)
                    {
                        configuration.CuttingOffset = essiHeaderDetail.CuttingOffset.Value;
                    }
                    wpfcamCanvas0.UpdateOriginPoint(essiHeaderDetail.OriginPoint);
                }
                else
                {
                    RectangleF fullBoundingRectangle2 = RectangleHelper.GetFullBoundingRectangle([.. (IEnumerable<IDrawObject>)camShapes]);
                    SheetHelper.SetCanvasSize(wpfcamCanvas0, fullBoundingRectangle2.Width, fullBoundingRectangle2.Height);
                    wpfcamCanvas0.SetSizeOfCanvas(new SizeF(fullBoundingRectangle2.Width, fullBoundingRectangle2.Height));
                }
                wpfcamCanvas0.ToolPath.Clear();
                wpfcamCanvas0.DeselectShapes();
            }
            catch (Exception exception_) when (exception_ is IOException or UnauthorizedAccessException or ArgumentException
                or InvalidOperationException or System.Data.DataException or FormatException)
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            wpfcamCanvas0.DoInvalidate();
            return true;
        }

        internal static IReadOnlyList<CAMShapeTool> ProcessEssiCloseShapeToCreateCamShapes(IReadOnlyList<EssiCloseShape> essiCloseShapes, bool bool0, out bool bool1)
        {
            ArgumentNullException.ThrowIfNull(essiCloseShapes);
            List<CAMShapeTool> list = [];
            bool1 = false;
            List<CloseShapeTool> closeShapes = [];
            List<CloseShapeTool> otherCloseShapes = [];
            List<CloseShapeTool> thirdCloseShapes = [];
            List<EssiCloseShape> otherEssiCloseShapes = [];
            string empty = string.Empty;
            foreach (EssiCloseShape item in essiCloseShapes)
            {
                empty = item.CamShapeId;
                if (bool0)
                {
                    empty = item.CamShapeId.Split('|', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;
                }
                if (item.OperationMode == CommonEnums.EOperationMode.Marking)
                {
                    otherCloseShapes.AddRange(item.GetMarkingShapes());
                    otherEssiCloseShapes.Add(item);
                    continue;
                }
                if (item.OperationMode == CommonEnums.EOperationMode.OpenShape)
                {
                    thirdCloseShapes.AddRange(item.GetOpenShapes());
                    otherEssiCloseShapes.Add(item);
                    continue;
                }
                if (item.IsInnerShape())
                {
                    CloseShapeTool? closeShape = item.GetCloseShape();
                    if (closeShape is null)
                    {
                        continue;
                    }
                    closeShapes.Add(closeShape);
                    otherEssiCloseShapes.Add(item);
                    continue;
                }
                CloseShapeTool? otherCloseShape = item.GetCloseShape();
                if (otherCloseShape is null)
                {
                    continue;
                }
                closeShapes.Add(otherCloseShape);
                otherEssiCloseShapes.Add(item);
                CAMShapeTool? camShape = CAMShapeTool.CreateCAMShape(closeShapes, otherCloseShapes, thirdCloseShapes);
                if (camShape != null)
                {
                    if (!string.IsNullOrEmpty(item.CamShapeId))
                    {
                        camShape.Id = bool0 ? empty : item.CamShapeId;
                        bool1 = true;
                    }
                    otherEssiCloseShapes.ForEach(essiCloseShape =>
                    {
                        essiCloseShape.LeadInOutPoint.CamShape = camShape;
                    });
                    closeShapes.Clear();
                    otherCloseShapes.Clear();
                    thirdCloseShapes.Clear();
                    otherEssiCloseShapes.Clear();
                    list.Add(camShape);
                }
                else
                {
                    closeShapes.Clear();
                    otherCloseShapes.Clear();
                    thirdCloseShapes.Clear();
                    otherEssiCloseShapes.Clear();
                }
            }
            return list;
        }

        public List<IDrawObject> Open(string[] FileName)
        {
            throw new NotImplementedException();
        }

        public bool Save(List<IDrawObject> lstObjects, string FileName)
        {
            throw new NotImplementedException();
        }

        internal static List<EssiCloseShape> OpenAllEssiShapes(string path)
        {
            List<LeadPoint> list_ = [];
            return Method3(path, ref list_, out _);
        }

        internal static IReadOnlyList<string> ResolvedESSIFileDAngleData(StringBuilder stringBuilder)
        {
            double dAngleIncreaseByValue = Configuration.GetConfiguration().DAngleIncreaseByValue;
            List<string> list = stringBuilder.ToList();
            if (!list.IsNullOrEmpty())
            {
                string text = string.Empty;
                bool flag = false;
                for (int i = 0; i < list.Count; i++)
                {
                    string current = list[i];
                    int index = Math.Min(i + 1, list.Count - 1);
                    string next = list[index];
                    string previous = i == 0 ? current : list[i - 1];
                    if (current.Contains('#', StringComparison.Ordinal) && next.Contains('#', StringComparison.Ordinal))
                    {
                        if (flag && !string.IsNullOrEmpty(text))
                        {
                            next = current;
                            current = text;
                            text = string.Empty;
                            index = i;
                        }
                        string[] array = current.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                        string[] array2 = next.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                        double num = 999.0;
                        double num2 = 999.0;
                        double num3 = 999.0;
                        if (array.Length > 1)
                        {
                            num = ExtractDAngleFromEssiCode(array[1]);
                            num3 = ExtractCAngleFromEssiCode(array[1]);
                        }
                        if (array2.Length > 1)
                        {
                            num2 = ExtractDAngleFromEssiCode(array2[1]);
                        }
                        List<double> list2 = [];
                        double num4 = num;
                        while (Smethod15(num4, num2) > dAngleIncreaseByValue)
                        {
                            if (num4 > num2)
                            {
                                num4 = (num4 - dAngleIncreaseByValue).RoundToThreePrecision();
                            }
                            else if (num4 < num2)
                            {
                                num4 = (num4 + dAngleIncreaseByValue).RoundToThreePrecision();
                            }
                            if (num4 == num2)
                            {
                                break;
                            }
                            list2.Add(num4);
                        }
                        if (list2.Count == 0)
                        {
                            flag = false;
                            continue;
                        }
                        list2.Add(num2);
                        List<string> offsets = array.Length == 0 ? [] : ReadLine(array[0]);
                        List<string> list4 = array2.Length == 0 ? [] : ReadLine(array2[0]);
                        if (offsets.Count < 2 || list4.Count < 2)
                        {
                            return [];
                        }
                        bool flag2 = list4.Count > 2;
                        _ = double.TryParse(list4[0], out double result3);
                        _ = double.TryParse(list4[1], out double result4);
                        string empty = string.Empty;
                        if (flag2)
                        {
                            empty = string.Concat(list4.Skip(2));
                        }
                        double num5 = (result3 / list2.Count).Round(5);
                        double num6 = (result4 / list2.Count).Round(5);
                        List<string> list5 = [];
                        for (int j = 0; j < list2.Count; j++)
                        {
                            double num7 = list2[j];
                            if (j == list2.Count - 1)
                            {
                                int num8 = list2.Count - 1;
                                num5 = (result3 - (num5 * num8)).Round(5);
                                num6 = (result4 - (num6 * num8)).Round(5);
                            }
                            string text3 = (num5 >= 0.0) ? ("+" + num5) : num5.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string text4 = (num6 >= 0.0) ? ("+" + num6) : num6.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string text5 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string text6 = (num7 >= 0.0) ? ("+" + num7) : num7.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string move = (!flag2) ? $"{text3}{text4}#{text5}{text6}" : $"{text3}{text4}{empty}#{text5}{text6}";
                            list5.Add(move);
                        }
                        list.RemoveAt(index);
                        if (flag)
                        {
                            list.InsertRange(i, list5);
                            i--;
                        }
                        else
                        {
                            list.InsertRange(i + 1, list5);
                        }
                        flag = false;
                    }
                    else if (current.StartsWith("39", StringComparison.Ordinal) && previous.Contains('#', StringComparison.Ordinal))
                    {
                        text = previous;
                        flag = true;
                    }
                }
            }
            return list;
        }

        internal static List<string> SetCAngleForSideVerticalLines(IReadOnlyList<string> cAngleForSideVerticalLines)
        {
            List<string> list = [];
            Dictionary<int, string> dictionary = [];
            ArgumentNullException.ThrowIfNull(cAngleForSideVerticalLines);
            for (int i = 0; i < cAngleForSideVerticalLines.Count; i++)
            {
                string text = cAngleForSideVerticalLines[i];
                if (text.Trim() == "3")
                {
                    list.Add(text);
                    while (text.Trim() != "4")
                    {
                        i++;
                        if (i >= cAngleForSideVerticalLines.Count)
                        {
                            break;
                        }
                        text = cAngleForSideVerticalLines[i];
                        list.Add(text);
                    }
                    continue;
                }
                if (text.Trim() == "5")
                {
                    list.Add(text);
                    dictionary = [];
                    while (text.Trim() != "6")
                    {
                        i++;
                        if (i >= cAngleForSideVerticalLines.Count)
                        {
                            break;
                        }
                        text = cAngleForSideVerticalLines[i];
                        list.Add(Smethod5(text));
                        dictionary[i] = text;
                    }
                    continue;
                }
                Dictionary<int, string> dictionary2 = [];
                if (text.Trim() == "7")
                {
                    list.Add(text);
                    dictionary2[i] = text;
                    bool flag = false;
                    while (text.Trim() != "8")
                    {
                        i++;
                        if (i >= cAngleForSideVerticalLines.Count)
                        {
                            break;
                        }
                        text = cAngleForSideVerticalLines[i];
                        list.Add(text);
                        dictionary2[i] = text;
                        if (!flag)
                        {
                            flag = Smethod4(text);
                        }
                    }
                    if (flag)
                    {
                        continue;
                    }
                    foreach (KeyValuePair<int, string> item in dictionary2)
                    {
                        list[item.Key] = Smethod3(item.Value);
                    }
                    foreach (KeyValuePair<int, string> item2 in dictionary)
                    {
                        list[item2.Key] = Smethod3(item2.Value);
                    }
                }
                else
                {
                    list.Add(text);
                }
            }
            return list;
        }

        private static string Smethod3(string string_3)
        {
            string[] array = string_3.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
            if (array.Length != 2)
            {
                return string_3;
            }
            string arg = array[0];
            string string_4 = array[1];
            List<string> list = ReadLine(string_4);
            if (list.Count != 2)
            {
                return string_3;
            }
            list[0] = "+0";
            return $"{arg}#{list[0]}{list[1]}";
        }

        private static bool Smethod4(string string_3)
        {
            string[] array = string_3.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
            if (array.Length != 2)
            {
                return false;
            }
            string string_4 = (array.Length > 1) ? array[1] : string.Empty;
            List<string> list = ReadLine(string_4);
            if (list.Count != 2)
            {
                return false;
            }
            _ = double.TryParse(list.Last(), out double result);
            return result != 0.0;
        }

        public static bool IsDebugFile(string path)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
            return fileNameWithoutExtension.EndsWith("-Debug", StringComparison.OrdinalIgnoreCase);
        }

        public static string GenerateFileNameWithoutDebug(string string3)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string3);
            fileNameWithoutExtension = fileNameWithoutExtension.Replace("-debug", string.Empty, StringComparison.OrdinalIgnoreCase) + Path.GetExtension(string3);
            return Path.Combine(Path.GetDirectoryName(string3) ?? string.Empty, fileNameWithoutExtension);
        }

        internal static List<string> ProcessXAndYInterpolation(IReadOnlyList<string> resolvedLines)
        {
            List<string> list = [];
            Configuration configuration = Configuration.GetConfiguration();
            double num2 = configuration.PipeSegmentLength * 10.0;
            int selectedEssiFileMethodType = configuration.SelectedEssiFileMethodType;
            double naN = double.NaN;
            ArgumentNullException.ThrowIfNull(resolvedLines);
            for (int i = 0; i < resolvedLines.Count; i++)
            {
                string text2 = resolvedLines[i];
                if (text2.Trim() == "3")
                {
                    naN = double.NaN;
                    list.Add(text2);
                    while (text2.Trim() != "4")
                    {
                        i++;
                        if (i >= resolvedLines.Count)
                        {
                            break;
                        }
                        text2 = resolvedLines[i];
                        list.Add(text2);
                    }
                    continue;
                }
                if (text2.Trim() == "5")
                {
                    naN = double.NaN;
                    list.Add(text2);
                    while (text2.Trim() != "6")
                    {
                        i++;
                        if (i >= resolvedLines.Count)
                        {
                            break;
                        }
                        text2 = resolvedLines[i];
                        list.Add(Smethod5(text2));
                    }
                    continue;
                }
                string[] array = text2.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                List<string> list2 = ReadLine(array[0]);
                bool flag = list2.Count != 2;
                string text = (array.Length > 1) ? array[1] : string.Empty;
                if (!flag && !string.IsNullOrEmpty(text))
                {
                    List<string> list3 = ReadLine(text);
                    _ = double.TryParse(list3[1], out double result);
                    bool flag2 = false;
                    if (configuration.MergeLinesHavingSameDAngle)
                    {
                        flag2 = double.IsNaN(naN) || naN == result;
                    }
                    _ = double.TryParse(list2[0], out double result2);
                    _ = double.TryParse(list2[1], out double result3);
                    double num = PointHelper.Distance(0.0, 0.0, result2, result3);
                    if (!flag2 && num > num2)
                    {
                        List<string> collection = Smethod8(result2, result3, num, num2, text, selectedEssiFileMethodType);
                        list.AddRange(collection);
                    }
                    else
                    {
                        list.Add(SReadMove(result2, result3, text));
                    }
                    naN = result;
                }
                else
                {
                    list.Add(text2);
                }
            }
            return list;
        }

        private static string Smethod5(string string_3)
        {
            string[] array = string_3.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
            List<string> list = ReadLine(array[0]);
            bool flag = list.Count != 2;
            string string_4 = (array.Length > 1) ? array[1] : string.Empty;
            if (flag)
            {
                return string_3;
            }
            _ = double.TryParse(list[0], out double result);
            _ = double.TryParse(list[1], out double result2);
            return SReadMove(result, result2, string_4);
        }

        private static string Smethod6(double double_0)
        {
            return $"{double_0:0.###}";
        }

        private static string SReadMove(double double_0, double double_1, string string_3)
        {
            string arg = (double_0 >= 0.0) ? ("+" + Smethod6(double_0)) : Smethod6(double_0);
            string arg2 = (double_1 >= 0.0) ? ("+" + Smethod6(double_1)) : Smethod6(double_1);
            return string.IsNullOrEmpty(string_3.Trim()) ? $"{arg}{arg2}" : $"{arg}{arg2}#{string_3}";
        }

        public static string GetFormattedStringV1(double result, double double1, string empty)
        {
            string arg = (result >= 0.0) ? ("+" + result) : result.ToString(System.Globalization.CultureInfo.CurrentCulture);
            string arg2 = (double1 >= 0.0) ? ("+" + double1) : double1.ToString(System.Globalization.CultureInfo.CurrentCulture);
            ArgumentNullException.ThrowIfNull(empty);
            return string.IsNullOrEmpty(empty.Trim()) ? $"{arg}{arg2}" : $"{arg}{arg2}#{empty}";
        }

        private static List<string> Smethod8(double double_0, double double_1, double double_2, double double_3, string string_3, int selectedEssiFileMethodType)
        {
            List<string> list = [];
            if (selectedEssiFileMethodType == 1)
            {
                int num = (int)(double_2 / double_3);
                int num2 = (double_2 % double_3 == 0.0) ? num : (num + 1);
                double double_4 = double_0 / num2;
                double double_5 = double_1 / num2;
                string item = SReadMove(double_4, double_5, string_3);
                for (int i = 0; i < num2; i++)
                {
                    list.Add(item);
                }
            }
            else
            {
                List<UnitPoint> unitPoints = Smethod9(double_0, double_1, double_2, double_3);
                foreach (UnitPoint unitPoint in unitPoints)
                {
                    double double_6 = unitPoint.XWhole.RoundToSystemPrecision();
                    double double_7 = unitPoint.YWhole.RoundToSystemPrecision();
                    string item2 = SReadMove(double_6, double_7, string_3);
                    list.Add(item2);
                }
            }
            return list;
        }

        private static List<UnitPoint> Smethod9(double double_0, double double_1, double double_2, double double_3)
        {
            UnitPoint unitPoint = new(0.0, 0.0);
            UnitPoint secondUnitPoint = new(double_0, double_1);
            double double_4 = LineHelper.LineAngleR(unitPoint, secondUnitPoint, 0.0);
            List<UnitPoint> list = [];
            double num = double_2;
            if (double_3 >= double_2)
            {
                List<UnitPoint> unitPoints = [secondUnitPoint];
                return unitPoints;
            }
            while (num > double_3)
            {
                UnitPoint otherUnitPoint = HitUtil.LineEndpointFloatingNoRoundOff(unitPoint.XWhole, unitPoint.YWhole, double_4, double_3);
                UnitPoint item = otherUnitPoint - unitPoint;
                list.Add(item);
                unitPoint = otherUnitPoint;
                num = PointHelper.Distance(unitPoint, secondUnitPoint);
                if (!(num - double_3 >= double_3))
                {
                    UnitPoint thirdUnitPoint = secondUnitPoint - unitPoint;
                    list.Add(thirdUnitPoint);
                    break;
                }
            }
            return list;
        }

        private static double Smethod15(double double_0, double double_1)
        {
            return Math.Abs(double_0 - double_1).RoundToThreePrecision();
        }

        public static double ExtractDAngleFromEssiCode(string string3)
        {
            double result = 999.0;
            ArgumentNullException.ThrowIfNull(string3);
            int num = string3.LastIndexOfAny(['+', '-']);
            if (num > -1)
            {
                _ = double.TryParse(string3[num..], out result);
            }
            return result;
        }

        public static double ExtractCAngleFromEssiCode(string string3)
        {
            double result = 999.0;
            ArgumentNullException.ThrowIfNull(string3);
            int num = string3.IndexOfAny(['+', '-']);
            int num2 = string3.LastIndexOfAny(['+', '-']);
            if (num > -1 && num2 > -1)
            {
                int length = num2 - num;
                _ = double.TryParse(string3.AsSpan(num, length), out result);
            }
            return result;
        }

        private static LeadPoint? Smethod21(CamCanvas camCanvas, CloseShapeTool closeShape, List<LeadPoint> leadPoints)
        {
            LeadPoint? result = null;
            foreach (LeadPoint item in leadPoints)
            {
                if (closeShape.PointInObject(camCanvas, item.LiloPointOnShape))
                {
                    result = item;
                    break;
                }
            }
            return result;
        }

        private static void Smethod22(ref List<CAMShapeTool> camShapes, ref CamCanvas camCanvas, List<LeadPoint> firstLeadPoints, List<LeadPoint> secondLeadPoints, List<LeadPoint> thirdLeadPoints, List<LeadPoint> fourthLeadPoints)
        {
            camCanvas.ToolPath.Clear();
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
                {
                    continue;
                }
                foreach (CloseShapeTool markingShape in cAMShapeTool.CAMShapeParam.MarkingShapes)
                {
                    if (firstLeadPoints == null || firstLeadPoints.Count == 0)
                    {
                        break;
                    }
                    CloseShapeTool closeShapeTool = (CloseShapeTool)markingShape.Clone();
                    closeShapeTool.Id = markingShape.Id;
                    closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
                    if (firstLeadPoints.FirstOrDefault() is { } firstLead)
                    {
                        LeadPoint? leadPoint = null;
                        leadPoint = (!closeShapeTool.PointInObject(camCanvas, firstLead.LiloPointOnShape)) ? Smethod21(camCanvas, closeShapeTool, firstLeadPoints) : firstLead;
                        if (leadPoint != null)
                        {
                            MarkingShapeLeadPoint markingShapeLeadPoint = new()
                            {
                                CuttingDirection = CommonEnums.ERotationDirection.CCW,
                                CamShape = cAMShapeTool,
                                DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects,
                                OriginalDrawObject = markingShape,
                                OperationMode = CommonEnums.EOperationMode.Marking
                            };
                            MarkingShapeLeadPoint markingShapeLeadPoint2 = markingShapeLeadPoint;
                            markingShapeLeadPoint2.LeadInArcCenterPoint = leadPoint.LeadInArcCenterPoint;
                            markingShapeLeadPoint2.LeadInPoint = leadPoint.LeadInPoint;
                            markingShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint.LeadOutArcCenterPoint;
                            markingShapeLeadPoint2.LeadOutPoint = leadPoint.LeadOutPoint;
                            markingShapeLeadPoint2.LiloPointOnShape = leadPoint.LiloPointOnShape;
                            markingShapeLeadPoint2.LineEndPoint = leadPoint.LineEndPoint;
                            markingShapeLeadPoint2.LineStartPoint = leadPoint.LineStartPoint;
                            camCanvas.ToolPath.Add(markingShapeLeadPoint2);
                            _ = firstLeadPoints.Remove(leadPoint);
                        }
                    }
                }
                foreach (CloseShapeTool openShape in cAMShapeTool.CAMShapeParam.OpenShapes)
                {
                    if (secondLeadPoints == null || secondLeadPoints.Count == 0)
                    {
                        break;
                    }
                    CloseShapeTool closeShape = (CloseShapeTool)openShape.Clone();
                    closeShape.Id = openShape.Id;
                    closeShape.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShape.CloseShapeParam.DrawingObjects);
                    if (secondLeadPoints.FirstOrDefault() is { } firstLead)
                    {
                        LeadPoint? otherLeadPoint = null;
                        otherLeadPoint = (!closeShape.PointInObject(camCanvas, firstLead.LiloPointOnShape)) ? Smethod21(camCanvas, closeShape, secondLeadPoints) : firstLead;
                        if (otherLeadPoint != null)
                        {
                            OpenShapeLeadPoint openShapeLeadPoint = new()
                            {
                                CuttingDirection = CommonEnums.ERotationDirection.CCW,
                                CamShape = cAMShapeTool,
                                DrawObjects = closeShape.CloseShapeParam.DrawingObjects,
                                OriginalDrawObject = openShape,
                                OperationMode = CommonEnums.EOperationMode.OpenShape
                            };
                            OpenShapeLeadPoint openShapeLeadPoint2 = openShapeLeadPoint;
                            openShapeLeadPoint2.LeadInArcCenterPoint = otherLeadPoint.LeadInArcCenterPoint;
                            openShapeLeadPoint2.LeadInPoint = otherLeadPoint.LeadInPoint;
                            openShapeLeadPoint2.LeadOutArcCenterPoint = otherLeadPoint.LeadOutArcCenterPoint;
                            openShapeLeadPoint2.LeadOutPoint = otherLeadPoint.LeadOutPoint;
                            openShapeLeadPoint2.LiloPointOnShape = otherLeadPoint.LiloPointOnShape;
                            openShapeLeadPoint2.LineEndPoint = otherLeadPoint.LineEndPoint;
                            openShapeLeadPoint2.LineStartPoint = otherLeadPoint.LineStartPoint;
                            camCanvas.ToolPath.Add(openShapeLeadPoint2);
                            _ = secondLeadPoints.Remove(otherLeadPoint);
                        }
                    }
                }
                foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    if (thirdLeadPoints == null || thirdLeadPoints.Count == 0)
                    {
                        break;
                    }
                    CloseShapeTool otherCloseShape = (CloseShapeTool)closedShapeInnerObject.Clone();
                    otherCloseShape.Id = closedShapeInnerObject.Id;
                    otherCloseShape.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(otherCloseShape.CloseShapeParam.DrawingObjects);
                    if (thirdLeadPoints.FirstOrDefault() is { } firstLead)
                    {
                        LeadPoint? thirdLeadPoint = null;
                        thirdLeadPoint = (!otherCloseShape.PointInObject(camCanvas, firstLead.LiloPointOnShape)) ? Smethod21(camCanvas, otherCloseShape, thirdLeadPoints) : firstLead;
                        if (thirdLeadPoint != null)
                        {
                            InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new()
                            {
                                CuttingDirection = CommonEnums.ERotationDirection.CCW,
                                CamShape = cAMShapeTool,
                                DrawObjects = otherCloseShape.CloseShapeParam.DrawingObjects,
                                OriginalDrawObject = closedShapeInnerObject,
                                OperationMode = CommonEnums.EOperationMode.Cutting
                            };
                            InnerCloseShapeLeadPoint innerCloseShapeLeadPoint2 = innerCloseShapeLeadPoint;
                            innerCloseShapeLeadPoint2.LeadInArcCenterPoint = thirdLeadPoint.LeadInArcCenterPoint;
                            innerCloseShapeLeadPoint2.LeadInPoint = thirdLeadPoint.LeadInPoint;
                            innerCloseShapeLeadPoint2.LeadOutArcCenterPoint = thirdLeadPoint.LeadOutArcCenterPoint;
                            innerCloseShapeLeadPoint2.LeadOutPoint = thirdLeadPoint.LeadOutPoint;
                            innerCloseShapeLeadPoint2.LiloPointOnShape = thirdLeadPoint.LiloPointOnShape;
                            innerCloseShapeLeadPoint2.LineEndPoint = thirdLeadPoint.LineEndPoint;
                            innerCloseShapeLeadPoint2.LineStartPoint = thirdLeadPoint.LineStartPoint;
                            camCanvas.ToolPath.Add(innerCloseShapeLeadPoint2);
                            _ = thirdLeadPoints.Remove(innerCloseShapeLeadPoint2);
                        }
                    }
                }
                if (fourthLeadPoints == null || fourthLeadPoints.Count == 0)
                {
                    break;
                }
                CloseShapeTool thirdCloseShape = (CloseShapeTool)cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
                thirdCloseShape.Id = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id;
                thirdCloseShape.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(thirdCloseShape.CloseShapeParam.DrawingObjects);
                if (fourthLeadPoints.FirstOrDefault() is { } firstOuterLead)
                {
                    LeadPoint? fourthLeadPoint = (!thirdCloseShape.PointInObject(camCanvas, firstOuterLead.LiloPointOnShape)) ? Smethod21(camCanvas, thirdCloseShape, fourthLeadPoints) : firstOuterLead;
                    if (fourthLeadPoint != null)
                    {
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new()
                        {
                            CuttingDirection = CommonEnums.ERotationDirection.CW,
                            CamShape = cAMShapeTool,
                            DrawObjects = thirdCloseShape.CloseShapeParam.DrawingObjects,
                            OriginalDrawObject = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer,
                            OperationMode = CommonEnums.EOperationMode.Cutting
                        };
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint2 = outerCloseShapeLeadPoint;
                        outerCloseShapeLeadPoint2.LeadInArcCenterPoint = fourthLeadPoint.LeadInArcCenterPoint;
                        outerCloseShapeLeadPoint2.LeadInPoint = fourthLeadPoint.LeadInPoint;
                        outerCloseShapeLeadPoint2.LeadOutArcCenterPoint = fourthLeadPoint.LeadOutArcCenterPoint;
                        outerCloseShapeLeadPoint2.LeadOutPoint = fourthLeadPoint.LeadOutPoint;
                        outerCloseShapeLeadPoint2.LiloPointOnShape = fourthLeadPoint.LiloPointOnShape;
                        outerCloseShapeLeadPoint2.LineEndPoint = fourthLeadPoint.LineEndPoint;
                        outerCloseShapeLeadPoint2.LineStartPoint = fourthLeadPoint.LineStartPoint;
                        camCanvas.ToolPath.Add(outerCloseShapeLeadPoint2);
                        _ = fourthLeadPoints.Remove(fourthLeadPoint);
                    }
                }
            }
        }

        private static List<EssiCloseShape> Method3(string fileName, ref List<LeadPoint> leadPoints, out EssiHeaderDetail? essiHeaderDetail)
        {
            essiHeaderDetail = null;
            List<EssiCloseShape> list = [];
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> otherDrawObjects = [];
            leadPoints.Clear();
            try
            {
                using StreamReader streamReader = new(fileName);
                string? text = string.Empty;
                UnitPoint unitPoint_ = new(0.0, 0.0);
                UnitPoint unitPoint = new(0.0, 0.0);
                LeadPoint leadPoint = new OuterCloseShapeLeadPoint();
                UnitPoint otherUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                UnitPoint otherSecondUnitPoint = UnitPoint.Empty;
                UnitPoint thirdSecondUnitPoint = UnitPoint.Empty;
                UnitPoint thirdUnitPoint = UnitPoint.Empty;
                CommonEnums.EArc3PDirection? eArc3PDirection = null;
                string camShapeId = string.Empty;
                while (text != null)
                {
                    text = streamReader.ReadLine();
                    if (text == null)
                    {
                        break;
                    }
                    if (text.Trim().Equals("5", StringComparison.Ordinal))
                    {
                        text = streamReader.ReadLine();
                        while (text != null && text.Trim() != "6")
                        {
                            List<UnitPoint> unitPoints = ReadMove(text, ref unitPoint_, out thirdUnitPoint);
                            if (unitPoints.Count > 0)
                            {
                                unitPoint = unitPoints.LastOrDefault();
                                leadPoint.LeadInPoint = unitPoint_;
                            }
                            text = streamReader.ReadLine();
                        }
                        if (text == null)
                        {
                            break;
                        }
                    }
                    else if (text.Trim().Equals("7", StringComparison.Ordinal))
                    {
                        for (int i = 0; i < 2 && drawObjects.Count == 0; i++)
                        {
                            text = streamReader.ReadLine();
                            if (text == null || text.Trim() == "8")
                            {
                                break;
                            }
                            List<UnitPoint> otherUnitPoints = ReadMove(text, ref unitPoint_, out thirdUnitPoint);
                            if (otherUnitPoints.Count == 0)
                            {
                                continue;
                            }
                            if (otherUnitPoints.Count == 1)
                            {
                                if (unitPoint.EqualsInPrecision4(otherUnitPoints[0]))
                                {
                                    i--;
                                    continue;
                                }
                                leadPoint.LiloPointOnShape = otherUnitPoints[0];
                                UnitPoint fourthUnitPoint = otherUnitPoints[0];
                                if (!unitPoint.IsEqual(fourthUnitPoint))
                                {
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, fourthUnitPoint)));
                                    otherUnitPoint = unitPoint;
                                    secondUnitPoint = fourthUnitPoint;
                                }
                                else
                                {
                                    otherUnitPoint = unitPoint;
                                    secondUnitPoint = unitPoint;
                                }
                            }
                            else
                            {
                                leadPoint.LiloPointOnShape = otherUnitPoints[0];
                                leadPoint.LeadInArcCenterPoint = otherUnitPoints[1];
                                UnitPoint unitPoint_5 = otherUnitPoints[0];
                                UnitPoint unitPoint5 = otherUnitPoints[1];
                                UnitPoint startPoint = otherUnitPoints[0];
                                UnitPoint endPoint = unitPoint;
                                double num = PointHelper.Distance(otherUnitPoints[0], otherUnitPoints[1], bool0: true);
                                unitPoint5 = otherUnitPoints[1];
                                startPoint = unitPoint;
                                endPoint = otherUnitPoints[0];
                                unitPoint_ = endPoint;
                                int index = text.Length - 1;
                                string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                                if (array.Length == 2)
                                {
                                    string text2 = array[0];
                                    index = text2.Length - 1;
                                }
                                CommonEnums.EArc3PDirection eArc3PDirection2 = (text[index] == '+') ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                if (eArc3PDirection2 == CommonEnums.EArc3PDirection.kCCW)
                                {
                                    unitPoint5 = otherUnitPoints[1];
                                    startPoint = unitPoint;
                                    endPoint = otherUnitPoints[0];
                                }
                                if (unitPoint.IsEqual(unitPoint_5))
                                {
                                    CircleParameter shapeParam = new(unitPoint5, num);
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Circle, shapeParam));
                                    eArc3PDirection = eArc3PDirection2;
                                }
                                else
                                {
                                    CurveParameter shapeParam2 = new(unitPoint5, num, startPoint, endPoint, eArc3PDirection2);
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                                }
                                otherUnitPoint = unitPoint;
                                secondUnitPoint = otherUnitPoints[0];
                            }
                            unitPoint = leadPoint.LiloPointOnShape;
                        }
                        if (text == null)
                        {
                            break;
                        }
                        if (text.Trim() == "8")
                        {
                            continue;
                        }
                        text = streamReader.ReadLine();
                        while (text != null && text.Trim() != "8")
                        {
                            List<UnitPoint> thirdUnitPoints = ReadMove(text, ref unitPoint_, out thirdUnitPoint);
                            if (thirdUnitPoints.Count == 2)
                            {
                                leadPoint.LeadOutPoint = thirdUnitPoints[0];
                                leadPoint.LeadOutArcCenterPoint = thirdUnitPoints[1];
                                UnitPoint unitPoint8 = thirdUnitPoints[0];
                                UnitPoint unitPoint9 = thirdUnitPoints[1];
                                UnitPoint otherStartPoint = thirdUnitPoints[0];
                                UnitPoint unitPoint11 = unitPoint;
                                double num2 = PointHelper.Distance(thirdUnitPoints[0], thirdUnitPoints[1], bool0: true);
                                unitPoint9 = thirdUnitPoints[1];
                                otherStartPoint = unitPoint;
                                unitPoint11 = thirdUnitPoints[0];
                                unitPoint_ = unitPoint11;
                                int index2 = text.Length - 1;
                                string[] array2 = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                                if (array2.Length == 2)
                                {
                                    string text3 = array2[0];
                                    index2 = text3.Length - 1;
                                }
                                CommonEnums.EArc3PDirection eArc3PDirection3 = (text[index2] == '+') ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                if (eArc3PDirection3 == CommonEnums.EArc3PDirection.kCCW)
                                {
                                    unitPoint9 = thirdUnitPoints[1];
                                    otherStartPoint = unitPoint;
                                    unitPoint11 = thirdUnitPoints[0];
                                }
                                if (otherStartPoint.IsEqual(unitPoint11))
                                {
                                    CircleParameter shapeParam3 = new(unitPoint9, num2);
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Circle, shapeParam3));
                                    eArc3PDirection = eArc3PDirection3;
                                }
                                else
                                {
                                    CurveParameter shapeParam4 = new(unitPoint9, num2, otherStartPoint, unitPoint11, eArc3PDirection3);
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam4));
                                }
                                otherSecondUnitPoint = unitPoint8;
                                thirdSecondUnitPoint = unitPoint;
                                unitPoint = unitPoint8;
                            }
                            else if (thirdUnitPoints.Count > 0)
                            {
                                leadPoint.LeadOutPoint = thirdUnitPoints[0];
                                leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
                                UnitPoint unitPoint12 = thirdUnitPoints[0];
                                drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, unitPoint12)));
                                otherSecondUnitPoint = unitPoint12;
                                thirdSecondUnitPoint = unitPoint;
                                unitPoint = unitPoint12;
                            }
                            text = streamReader.ReadLine();
                        }
                        if (text == null)
                        {
                            break;
                        }

                        bool flag = false;
                        bool flag2 = false;
                        if (drawObjects.Count > 1)
                        {
                            flag = true;
                        }
                        if (drawObjects.Count > 2)
                        {
                            flag2 = true;
                        }
                        IDrawObject drawObject = drawObjects.First();
                        IDrawObject otherDrawObject = drawObjects.Last();
                        if (otherUnitPoint.EqualsInPrecision4(otherSecondUnitPoint))
                        {
                            flag = false;
                            flag2 = false;
                        }
                        if (otherUnitPoint.EqualsInPrecision4(thirdSecondUnitPoint) || otherUnitPoint.EqualsInPrecision4(secondUnitPoint))
                        {
                            flag = false;
                        }
                        if (secondUnitPoint.EqualsInPrecision4(otherSecondUnitPoint) || otherSecondUnitPoint.EqualsInPrecision4(thirdSecondUnitPoint))
                        {
                            flag2 = false;
                        }
                        if (flag)
                        {
                            otherDrawObjects.Add(drawObject.Clone());
                            _ = drawObjects.Remove(drawObject);
                        }
                        else
                        {
                            leadPoint.LiloPointOnShape = leadPoint.LeadInPoint;
                        }
                        if (flag2)
                        {
                            otherDrawObjects.Add(otherDrawObject.Clone());
                            _ = drawObjects.Remove(otherDrawObject);
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        }
                        EssiCloseShape essiCloseShape = new()
                        {
                            CamShapeId = camShapeId,
                            LeadInOutPoint = leadPoint
                        };
                        leadPoint.DrawObjects = [.. ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects)];
                        List<IDrawObject> thirdDrawObjects = [];
                        foreach (IDrawObject item in drawObjects)
                        {
                            if (item is CurveTool { ShapeParam: CurveParameter curveParameter })
                            {
                                ArcParameter arcParameter = CurveParameter.GetArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
                                thirdDrawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter));
                            }
                            else
                            {
                                thirdDrawObjects.Add(item);
                            }
                        }
                        essiCloseShape.DrawingShapes.AddRange(thirdDrawObjects);
                        essiCloseShape.LeadDrawingShapes.AddRange(otherDrawObjects);
                        if (leadPoint is CloseShapeLeadPoint)
                        {
                            for (int j = 0; j < otherDrawObjects.Count; j++)
                            {
                                if (otherDrawObjects[j] is CurveTool { ShapeParam: CurveParameter otherCurveParameter })
                                {
                                    ArcParameter arcParameter2 = CurveParameter.GetArcParameter(otherCurveParameter.CenterPoint, otherCurveParameter.Radius, otherCurveParameter.StartAngle, otherCurveParameter.EndAngle, otherCurveParameter.Direction);
                                    otherDrawObjects[j] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter2);
                                }
                            }
                            if (flag)
                            {
                                leadPoint.LeadInObject = otherDrawObjects.First();
                            }
                            if (flag2)
                            {
                                leadPoint.LeadOutObject = otherDrawObjects.Last();
                            }
                        }
                        essiCloseShape.IsLeadInPresent = flag;
                        essiCloseShape.IsLeadOutPresent = flag2;
                        essiCloseShape.CheckForCloseShape();
                        if (drawObjects.FindIndex(idrawObject_0 => idrawObject_0 is CircleTool) > -1)
                        {
                            if (eArc3PDirection.HasValue)
                            {
                                leadPoint.CuttingDirection = (eArc3PDirection != CommonEnums.EArc3PDirection.kCCW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
                            }
                        }
                        else
                        {
                            leadPoint.CuttingDirection = (ShapeHelper.GetDirection(leadPoint.DrawObjects) != CommonEnums.EArc3PDirection.kCCW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
                        }
                        if (essiCloseShape.OperationMode == CommonEnums.EOperationMode.OpenShape)
                        {
                            leadPoint = new OpenShapeLeadPoint(leadPoint);
                        }
                        else if (essiCloseShape.OperationMode == CommonEnums.EOperationMode.Cutting && leadPoint.CuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            leadPoint = new InnerCloseShapeLeadPoint(leadPoint);
                        }
                        essiCloseShape.LeadInOutPoint = leadPoint;
                        leadPoints.Add(leadPoint);
                        list.Add(essiCloseShape);
                        drawObjects.Clear();
                        otherDrawObjects.Clear();
                        camShapeId = string.Empty;
                        eArc3PDirection = null;
                        leadPoint = new OuterCloseShapeLeadPoint();
                    }
                    else if (text.Trim().Equals(9.ToString(System.Globalization.CultureInfo.CurrentCulture), StringComparison.Ordinal))
                    {
                        leadPoint.OperationMode = CommonEnums.EOperationMode.Marking;
                        for (int num3 = 0; num3 < 2; num3++)
                        {
                            if (drawObjects.Count != 0)
                            {
                                break;
                            }
                            text = streamReader.ReadLine();
                            if (text == null || text.Trim() == "10")
                            {
                                break;
                            }
                            List<UnitPoint> fourthUnitPoints = ReadMove(text, ref unitPoint_, out thirdUnitPoint);
                            if (fourthUnitPoints.Count == 0)
                            {
                                continue;
                            }
                            if (fourthUnitPoints.Count == 1)
                            {
                                leadPoint.LiloPointOnShape = fourthUnitPoints[0];
                                UnitPoint unitPoint13 = fourthUnitPoints[0];
                                if (!unitPoint.EqualsInPrecision(unitPoint13, 0.001))
                                {
                                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, unitPoint13));
                                    shape.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                    drawObjects.Add(shape);
                                }
                                unitPoint = leadPoint.LiloPointOnShape;
                                continue;
                            }
                            leadPoint.LiloPointOnShape = fourthUnitPoints[0];
                            leadPoint.LeadInArcCenterPoint = fourthUnitPoints[1];
                            UnitPoint unitPoint_6 = fourthUnitPoints[0];
                            UnitPoint unitPoint14 = fourthUnitPoints[1];
                            UnitPoint thirdStartPoint = fourthUnitPoints[0];
                            UnitPoint otherEndPoint = unitPoint;
                            double num4 = PointHelper.Distance(fourthUnitPoints[0], fourthUnitPoints[1], bool0: true);
                            unitPoint14 = fourthUnitPoints[1];
                            thirdStartPoint = unitPoint;
                            otherEndPoint = fourthUnitPoints[0];
                            unitPoint_ = otherEndPoint;
                            int index3 = text.Length - 1;
                            string[] array3 = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                            if (array3.Length == 2)
                            {
                                string text4 = array3[0];
                                index3 = text4.Length - 1;
                            }
                            CommonEnums.EArc3PDirection eArc3PDirection4 = (text[index3] == '+') ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                            if (eArc3PDirection4 == CommonEnums.EArc3PDirection.kCCW)
                            {
                                unitPoint14 = fourthUnitPoints[1];
                                thirdStartPoint = unitPoint;
                                otherEndPoint = fourthUnitPoints[0];
                            }
                            if (unitPoint.IsEqual(unitPoint_6))
                            {
                                CircleParameter shapeParam5 = new(unitPoint14, num4);
                                IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, shapeParam5);
                                otherShape.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                drawObjects.Add(otherShape);
                                eArc3PDirection = eArc3PDirection4;
                            }
                            else
                            {
                                CurveParameter thirdCurveParameter = new(unitPoint14, num4, thirdStartPoint, otherEndPoint, eArc3PDirection4);
                                IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, CurveParameter.GetArcParameter(thirdCurveParameter.CenterPoint, thirdCurveParameter.Radius, thirdCurveParameter.StartAngle, thirdCurveParameter.EndAngle, thirdCurveParameter.Direction));
                                thirdShape.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                drawObjects.Add(thirdShape);
                            }
                            unitPoint = leadPoint.LiloPointOnShape;
                        }
                        if (text == null)
                        {
                            break;
                        }
                        if (text.Trim() == "10")
                        {
                            continue;
                        }
                        text = streamReader.ReadLine();
                        while (text != null && text.Trim() != "10")
                        {
                            List<UnitPoint> list10 = ReadMove(text, ref unitPoint_, out thirdUnitPoint);
                            if (list10.Count == 2)
                            {
                                leadPoint.LeadOutPoint = list10[0];
                                leadPoint.LeadOutArcCenterPoint = list10[1];
                                UnitPoint unitPoint17 = list10[0];
                                UnitPoint unitPoint18 = list10[1];
                                UnitPoint fourthStartPoint = list10[0];
                                UnitPoint unitPoint20 = unitPoint;
                                double num5 = PointHelper.Distance(list10[0], list10[1], bool0: true);
                                unitPoint18 = list10[1];
                                fourthStartPoint = unitPoint;
                                unitPoint20 = list10[0];
                                unitPoint_ = unitPoint20;
                                int index4 = text.Length - 1;
                                string[] array4 = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                                if (array4.Length == 2)
                                {
                                    string text5 = array4[0];
                                    index4 = text5.Length - 1;
                                }
                                CommonEnums.EArc3PDirection eArc3PDirection5 = (text[index4] == '+') ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                if (eArc3PDirection5 == CommonEnums.EArc3PDirection.kCCW)
                                {
                                    unitPoint18 = list10[1];
                                    fourthStartPoint = unitPoint;
                                    unitPoint20 = list10[0];
                                }
                                if (fourthStartPoint.IsEqual(unitPoint20))
                                {
                                    CircleParameter shapeParam6 = new(unitPoint18, num5);
                                    IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, shapeParam6);
                                    fourthShape.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                    drawObjects.Add(fourthShape);
                                }
                                else
                                {
                                    CurveParameter fourthCurveParameter = new(unitPoint18, num5, fourthStartPoint, unitPoint20, eArc3PDirection5);
                                    IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, CurveParameter.GetArcParameter(fourthCurveParameter.CenterPoint, fourthCurveParameter.Radius, fourthCurveParameter.StartAngle, fourthCurveParameter.EndAngle, fourthCurveParameter.Direction));
                                    drawObject7.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                    drawObjects.Add(drawObject7);
                                }
                                unitPoint = unitPoint17;
                            }
                            else if (list10.Count > 0)
                            {
                                leadPoint.LeadOutPoint = list10[0];
                                leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
                                UnitPoint unitPoint21 = list10[0];
                                IDrawObject drawObject8 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, unitPoint21));
                                drawObject8.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                drawObjects.Add(drawObject8);
                                unitPoint = unitPoint21;
                            }
                            text = streamReader.ReadLine();
                        }
                        if (text == null)
                        {
                            break;
                        }

                        leadPoint.DrawObjects = [.. drawObjects];
                        leadPoint.LiloPointOnShape = leadPoint.LeadInPoint;
                        leadPoint = new MarkingShapeLeadPoint(leadPoint);
                        EssiCloseShape essiCloseShape2 = new()
                        {
                            CamShapeId = camShapeId,
                            LeadInOutPoint = leadPoint,
                            OperationMode = CommonEnums.EOperationMode.Marking
                        };
                        essiCloseShape2.DrawingShapes.AddRange(drawObjects);
                        leadPoints.Add(leadPoint);
                        list.Add(essiCloseShape2);
                        drawObjects.Clear();
                        camShapeId = string.Empty;
                        leadPoint = new OuterCloseShapeLeadPoint();
                    }
                    if (!text.Trim().Equals("3", StringComparison.Ordinal))
                    {
                        continue;
                    }
                    int commentLines = 0;
                    if (ReadEssiComment(streamReader, ref text, ref commentLines, ref camShapeId) is { } header)
                    {
                        essiHeaderDetail = header;
                        unitPoint_ = header.OriginPoint;
                        unitPoint = header.OriginPoint;
                    }
                }
            }
            catch (Exception exception_) when (exception_ is IOException or UnauthorizedAccessException or ArgumentException
                or InvalidOperationException or FormatException)
            {
                ExceptionHelper.LogError(exception_);
            }
            return list;
        }

    }
}
