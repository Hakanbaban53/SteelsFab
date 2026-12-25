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

        internal static IReadOnlyList<CAMShapeTool> ProcessEssiCloseShapeToCreateCamShapes(IReadOnlyList<EssiCloseShape> list0, bool bool0, out bool bool1)
        {
            ArgumentNullException.ThrowIfNull(list0);
            List<CAMShapeTool> list = [];
            bool1 = false;
            List<CloseShapeTool> list2 = [];
            List<CloseShapeTool> list3 = [];
            List<CloseShapeTool> list4 = [];
            List<EssiCloseShape> list5 = [];
            string empty = string.Empty;
            foreach (EssiCloseShape item in list0)
            {
                empty = item.CamShapeId;
                if (bool0)
                {
                    empty = item.CamShapeId.Split('|', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;
                }
                if (item.OperationMode == CommonEnums.EOperationMode.Marking)
                {
                    list3.AddRange(item.GetMarkingShapes());
                    list5.Add(item);
                    continue;
                }
                if (item.OperationMode == CommonEnums.EOperationMode.OpenShape)
                {
                    list4.AddRange(item.GetOpenShapes());
                    list5.Add(item);
                    continue;
                }
                if (item.IsInnerShape())
                {
                    CloseShapeTool? closeShape = item.GetCloseShape();
                    if (closeShape is null)
                    {
                        continue;
                    }
                    list2.Add(closeShape);
                    list5.Add(item);
                    continue;
                }
                CloseShapeTool? closeShape2 = item.GetCloseShape();
                if (closeShape2 is null)
                {
                    continue;
                }
                list2.Add(closeShape2);
                list5.Add(item);
                CAMShapeTool? camShape = CAMShapeTool.CreateCAMShape(list2, list3, list4);
                if (camShape != null)
                {
                    if (!string.IsNullOrEmpty(item.CamShapeId))
                    {
                        camShape.Id = bool0 ? empty : item.CamShapeId;
                        bool1 = true;
                    }
                    list5.ForEach(essiCloseShape =>
                    {
                        essiCloseShape.LeadInOutPoint.CamShape = camShape;
                    });
                    list2.Clear();
                    list3.Clear();
                    list4.Clear();
                    list5.Clear();
                    list.Add(camShape);
                }
                else
                {
                    list2.Clear();
                    list3.Clear();
                    list4.Clear();
                    list5.Clear();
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
                UnitPoint unitPoint3 = HitUtil.LineEndpointFloatingNoRoundOff(unitPoint.XWhole, unitPoint.YWhole, double_4, double_3);
                UnitPoint item = unitPoint3 - unitPoint;
                list.Add(item);
                unitPoint = unitPoint3;
                num = PointHelper.Distance(unitPoint, secondUnitPoint);
                if (!(num - double_3 >= double_3))
                {
                    UnitPoint item2 = secondUnitPoint - unitPoint;
                    list.Add(item2);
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
                    CloseShapeTool closeShapeTool2 = (CloseShapeTool)openShape.Clone();
                    closeShapeTool2.Id = openShape.Id;
                    closeShapeTool2.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool2.CloseShapeParam.DrawingObjects);
                    if (secondLeadPoints.FirstOrDefault() is { } firstLead)
                    {
                        LeadPoint? leadPoint2 = null;
                        leadPoint2 = (!closeShapeTool2.PointInObject(camCanvas, firstLead.LiloPointOnShape)) ? Smethod21(camCanvas, closeShapeTool2, secondLeadPoints) : firstLead;
                        if (leadPoint2 != null)
                        {
                            OpenShapeLeadPoint openShapeLeadPoint = new()
                            {
                                CuttingDirection = CommonEnums.ERotationDirection.CCW,
                                CamShape = cAMShapeTool,
                                DrawObjects = closeShapeTool2.CloseShapeParam.DrawingObjects,
                                OriginalDrawObject = openShape,
                                OperationMode = CommonEnums.EOperationMode.OpenShape
                            };
                            OpenShapeLeadPoint openShapeLeadPoint2 = openShapeLeadPoint;
                            openShapeLeadPoint2.LeadInArcCenterPoint = leadPoint2.LeadInArcCenterPoint;
                            openShapeLeadPoint2.LeadInPoint = leadPoint2.LeadInPoint;
                            openShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint2.LeadOutArcCenterPoint;
                            openShapeLeadPoint2.LeadOutPoint = leadPoint2.LeadOutPoint;
                            openShapeLeadPoint2.LiloPointOnShape = leadPoint2.LiloPointOnShape;
                            openShapeLeadPoint2.LineEndPoint = leadPoint2.LineEndPoint;
                            openShapeLeadPoint2.LineStartPoint = leadPoint2.LineStartPoint;
                            camCanvas.ToolPath.Add(openShapeLeadPoint2);
                            _ = secondLeadPoints.Remove(leadPoint2);
                        }
                    }
                }
                foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    if (thirdLeadPoints == null || thirdLeadPoints.Count == 0)
                    {
                        break;
                    }
                    CloseShapeTool closeShapeTool3 = (CloseShapeTool)closedShapeInnerObject.Clone();
                    closeShapeTool3.Id = closedShapeInnerObject.Id;
                    closeShapeTool3.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool3.CloseShapeParam.DrawingObjects);
                    if (thirdLeadPoints.FirstOrDefault() is { } firstLead)
                    {
                        LeadPoint? leadPoint3 = null;
                        leadPoint3 = (!closeShapeTool3.PointInObject(camCanvas, firstLead.LiloPointOnShape)) ? Smethod21(camCanvas, closeShapeTool3, thirdLeadPoints) : firstLead;
                        if (leadPoint3 != null)
                        {
                            InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new()
                            {
                                CuttingDirection = CommonEnums.ERotationDirection.CCW,
                                CamShape = cAMShapeTool,
                                DrawObjects = closeShapeTool3.CloseShapeParam.DrawingObjects,
                                OriginalDrawObject = closedShapeInnerObject,
                                OperationMode = CommonEnums.EOperationMode.Cutting
                            };
                            InnerCloseShapeLeadPoint innerCloseShapeLeadPoint2 = innerCloseShapeLeadPoint;
                            innerCloseShapeLeadPoint2.LeadInArcCenterPoint = leadPoint3.LeadInArcCenterPoint;
                            innerCloseShapeLeadPoint2.LeadInPoint = leadPoint3.LeadInPoint;
                            innerCloseShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint3.LeadOutArcCenterPoint;
                            innerCloseShapeLeadPoint2.LeadOutPoint = leadPoint3.LeadOutPoint;
                            innerCloseShapeLeadPoint2.LiloPointOnShape = leadPoint3.LiloPointOnShape;
                            innerCloseShapeLeadPoint2.LineEndPoint = leadPoint3.LineEndPoint;
                            innerCloseShapeLeadPoint2.LineStartPoint = leadPoint3.LineStartPoint;
                            camCanvas.ToolPath.Add(innerCloseShapeLeadPoint2);
                            _ = thirdLeadPoints.Remove(innerCloseShapeLeadPoint2);
                        }
                    }
                }
                if (fourthLeadPoints == null || fourthLeadPoints.Count == 0)
                {
                    break;
                }
                CloseShapeTool closeShapeTool4 = (CloseShapeTool)cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
                closeShapeTool4.Id = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id;
                closeShapeTool4.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool4.CloseShapeParam.DrawingObjects);
                if (fourthLeadPoints.FirstOrDefault() is { } firstOuterLead)
                {
                    LeadPoint? leadPoint4 = (!closeShapeTool4.PointInObject(camCanvas, firstOuterLead.LiloPointOnShape)) ? Smethod21(camCanvas, closeShapeTool4, fourthLeadPoints) : firstOuterLead;
                    if (leadPoint4 != null)
                    {
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new()
                        {
                            CuttingDirection = CommonEnums.ERotationDirection.CW,
                            CamShape = cAMShapeTool,
                            DrawObjects = closeShapeTool4.CloseShapeParam.DrawingObjects,
                            OriginalDrawObject = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer,
                            OperationMode = CommonEnums.EOperationMode.Cutting
                        };
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint2 = outerCloseShapeLeadPoint;
                        outerCloseShapeLeadPoint2.LeadInArcCenterPoint = leadPoint4.LeadInArcCenterPoint;
                        outerCloseShapeLeadPoint2.LeadInPoint = leadPoint4.LeadInPoint;
                        outerCloseShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint4.LeadOutArcCenterPoint;
                        outerCloseShapeLeadPoint2.LeadOutPoint = leadPoint4.LeadOutPoint;
                        outerCloseShapeLeadPoint2.LiloPointOnShape = leadPoint4.LiloPointOnShape;
                        outerCloseShapeLeadPoint2.LineEndPoint = leadPoint4.LineEndPoint;
                        outerCloseShapeLeadPoint2.LineStartPoint = leadPoint4.LineStartPoint;
                        camCanvas.ToolPath.Add(outerCloseShapeLeadPoint2);
                        _ = fourthLeadPoints.Remove(leadPoint4);
                    }
                }
            }
        }

        private static List<EssiCloseShape> Method3(string fileName, ref List<LeadPoint> leadPoints, out EssiHeaderDetail? essiHeaderDetail)
        {
            essiHeaderDetail = null;
            List<EssiCloseShape> list = [];
            List<IDrawObject> list2 = [];
            List<IDrawObject> list3 = [];
            leadPoints.Clear();
            try
            {
                using StreamReader streamReader = new(fileName);
                string? text = string.Empty;
                UnitPoint unitPoint_ = new(0.0, 0.0);
                UnitPoint unitPoint = new(0.0, 0.0);
                LeadPoint leadPoint = new OuterCloseShapeLeadPoint();
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                UnitPoint unitPoint2 = UnitPoint.Empty;
                UnitPoint unitPoint3 = UnitPoint.Empty;
                UnitPoint unitPoint_3 = UnitPoint.Empty;
                UnitPoint unitPoint_4 = UnitPoint.Empty;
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
                            List<UnitPoint> list5 = ReadMove(text, ref unitPoint_, out unitPoint_4);
                            if (list5.Count > 0)
                            {
                                unitPoint = list5.LastOrDefault();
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
                        for (int i = 0; i < 2 && list2.Count == 0; i++)
                        {
                            text = streamReader.ReadLine();
                            if (text == null || text.Trim() == "8")
                            {
                                break;
                            }
                            List<UnitPoint> list6 = ReadMove(text, ref unitPoint_, out unitPoint_4);
                            if (list6.Count == 0)
                            {
                                continue;
                            }
                            if (list6.Count == 1)
                            {
                                if (unitPoint.EqualsInPrecision4(list6[0]))
                                {
                                    i--;
                                    continue;
                                }
                                leadPoint.LiloPointOnShape = list6[0];
                                UnitPoint unitPoint4 = list6[0];
                                if (!unitPoint.IsEqual(unitPoint4))
                                {
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, unitPoint4)));
                                    unitPoint_2 = unitPoint;
                                    unitPoint2 = unitPoint4;
                                }
                                else
                                {
                                    unitPoint_2 = unitPoint;
                                    unitPoint2 = unitPoint;
                                }
                            }
                            else
                            {
                                leadPoint.LiloPointOnShape = list6[0];
                                leadPoint.LeadInArcCenterPoint = list6[1];
                                UnitPoint unitPoint_5 = list6[0];
                                UnitPoint unitPoint5 = list6[1];
                                UnitPoint unitPoint6 = list6[0];
                                UnitPoint unitPoint7 = unitPoint;
                                double num = PointHelper.Distance(list6[0], list6[1], bool0: true);
                                unitPoint5 = list6[1];
                                unitPoint6 = unitPoint;
                                unitPoint7 = list6[0];
                                unitPoint_ = unitPoint7;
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
                                    unitPoint5 = list6[1];
                                    unitPoint6 = unitPoint;
                                    unitPoint7 = list6[0];
                                }
                                if (unitPoint.IsEqual(unitPoint_5))
                                {
                                    CircleParameter shapeParam = new(unitPoint5, num);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Circle, shapeParam));
                                    eArc3PDirection = eArc3PDirection2;
                                }
                                else
                                {
                                    CurveParameter shapeParam2 = new(unitPoint5, num, unitPoint6, unitPoint7, eArc3PDirection2);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                                }
                                unitPoint_2 = unitPoint;
                                unitPoint2 = list6[0];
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
                            List<UnitPoint> list7 = ReadMove(text, ref unitPoint_, out unitPoint_4);
                            if (list7.Count == 2)
                            {
                                leadPoint.LeadOutPoint = list7[0];
                                leadPoint.LeadOutArcCenterPoint = list7[1];
                                UnitPoint unitPoint8 = list7[0];
                                UnitPoint unitPoint9 = list7[1];
                                UnitPoint unitPoint10 = list7[0];
                                UnitPoint unitPoint11 = unitPoint;
                                double num2 = PointHelper.Distance(list7[0], list7[1], bool0: true);
                                unitPoint9 = list7[1];
                                unitPoint10 = unitPoint;
                                unitPoint11 = list7[0];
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
                                    unitPoint9 = list7[1];
                                    unitPoint10 = unitPoint;
                                    unitPoint11 = list7[0];
                                }
                                if (unitPoint10.IsEqual(unitPoint11))
                                {
                                    CircleParameter shapeParam3 = new(unitPoint9, num2);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Circle, shapeParam3));
                                    eArc3PDirection = eArc3PDirection3;
                                }
                                else
                                {
                                    CurveParameter shapeParam4 = new(unitPoint9, num2, unitPoint10, unitPoint11, eArc3PDirection3);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam4));
                                }
                                unitPoint3 = unitPoint8;
                                unitPoint_3 = unitPoint;
                                unitPoint = unitPoint8;
                            }
                            else if (list7.Count > 0)
                            {
                                leadPoint.LeadOutPoint = list7[0];
                                leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
                                UnitPoint unitPoint12 = list7[0];
                                list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, unitPoint12)));
                                unitPoint3 = unitPoint12;
                                unitPoint_3 = unitPoint;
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
                        if (list2.Count > 1)
                        {
                            flag = true;
                        }
                        if (list2.Count > 2)
                        {
                            flag2 = true;
                        }
                        IDrawObject drawObject = list2.First();
                        IDrawObject drawObject2 = list2.Last();
                        if (unitPoint_2.EqualsInPrecision4(unitPoint3))
                        {
                            flag = false;
                            flag2 = false;
                        }
                        if (unitPoint_2.EqualsInPrecision4(unitPoint_3) || unitPoint_2.EqualsInPrecision4(unitPoint2))
                        {
                            flag = false;
                        }
                        if (unitPoint2.EqualsInPrecision4(unitPoint3) || unitPoint3.EqualsInPrecision4(unitPoint_3))
                        {
                            flag2 = false;
                        }
                        if (flag)
                        {
                            list3.Add(drawObject.Clone());
                            _ = list2.Remove(drawObject);
                        }
                        else
                        {
                            leadPoint.LiloPointOnShape = leadPoint.LeadInPoint;
                        }
                        if (flag2)
                        {
                            list3.Add(drawObject2.Clone());
                            _ = list2.Remove(drawObject2);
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
                        leadPoint.DrawObjects = [.. ShapeHelper.ConvertShapesToLinesAndCurves(list2)];
                        List<IDrawObject> list8 = [];
                        foreach (IDrawObject item in list2)
                        {
                            if (item is CurveTool { ShapeParam: CurveParameter curveParameter })
                            {
                                ArcParameter arcParameter = CurveParameter.GetArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
                                list8.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter));
                            }
                            else
                            {
                                list8.Add(item);
                            }
                        }
                        essiCloseShape.DrawingShapes.AddRange(list8);
                        essiCloseShape.LeadDrawingShapes.AddRange(list3);
                        if (leadPoint is CloseShapeLeadPoint)
                        {
                            for (int j = 0; j < list3.Count; j++)
                            {
                                if (list3[j] is CurveTool { ShapeParam: CurveParameter curveParameter2 })
                                {
                                    ArcParameter arcParameter2 = CurveParameter.GetArcParameter(curveParameter2.CenterPoint, curveParameter2.Radius, curveParameter2.StartAngle, curveParameter2.EndAngle, curveParameter2.Direction);
                                    list3[j] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter2);
                                }
                            }
                            if (flag)
                            {
                                leadPoint.LeadInObject = list3.First();
                            }
                            if (flag2)
                            {
                                leadPoint.LeadOutObject = list3.Last();
                            }
                        }
                        essiCloseShape.IsLeadInPresent = flag;
                        essiCloseShape.IsLeadOutPresent = flag2;
                        essiCloseShape.CheckForCloseShape();
                        if (list2.FindIndex(idrawObject_0 => idrawObject_0 is CircleTool) > -1)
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
                        list2.Clear();
                        list3.Clear();
                        camShapeId = string.Empty;
                        eArc3PDirection = null;
                        leadPoint = new OuterCloseShapeLeadPoint();
                    }
                    else if (text.Trim().Equals(9.ToString(System.Globalization.CultureInfo.CurrentCulture), StringComparison.Ordinal))
                    {
                        leadPoint.OperationMode = CommonEnums.EOperationMode.Marking;
                        for (int num3 = 0; num3 < 2; num3++)
                        {
                            if (list2.Count != 0)
                            {
                                break;
                            }
                            text = streamReader.ReadLine();
                            if (text == null || text.Trim() == "10")
                            {
                                break;
                            }
                            List<UnitPoint> list9 = ReadMove(text, ref unitPoint_, out unitPoint_4);
                            if (list9.Count == 0)
                            {
                                continue;
                            }
                            if (list9.Count == 1)
                            {
                                leadPoint.LiloPointOnShape = list9[0];
                                UnitPoint unitPoint13 = list9[0];
                                if (!unitPoint.EqualsInPrecision(unitPoint13, 0.001))
                                {
                                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, unitPoint13));
                                    drawObject3.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                    list2.Add(drawObject3);
                                }
                                unitPoint = leadPoint.LiloPointOnShape;
                                continue;
                            }
                            leadPoint.LiloPointOnShape = list9[0];
                            leadPoint.LeadInArcCenterPoint = list9[1];
                            UnitPoint unitPoint_6 = list9[0];
                            UnitPoint unitPoint14 = list9[1];
                            UnitPoint unitPoint15 = list9[0];
                            UnitPoint unitPoint16 = unitPoint;
                            double num4 = PointHelper.Distance(list9[0], list9[1], bool0: true);
                            unitPoint14 = list9[1];
                            unitPoint15 = unitPoint;
                            unitPoint16 = list9[0];
                            unitPoint_ = unitPoint16;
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
                                unitPoint14 = list9[1];
                                unitPoint15 = unitPoint;
                                unitPoint16 = list9[0];
                            }
                            if (unitPoint.IsEqual(unitPoint_6))
                            {
                                CircleParameter shapeParam5 = new(unitPoint14, num4);
                                IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, shapeParam5);
                                drawObject4.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                list2.Add(drawObject4);
                                eArc3PDirection = eArc3PDirection4;
                            }
                            else
                            {
                                CurveParameter curveParameter3 = new(unitPoint14, num4, unitPoint15, unitPoint16, eArc3PDirection4);
                                IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, CurveParameter.GetArcParameter(curveParameter3.CenterPoint, curveParameter3.Radius, curveParameter3.StartAngle, curveParameter3.EndAngle, curveParameter3.Direction));
                                drawObject5.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                list2.Add(drawObject5);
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
                            List<UnitPoint> list10 = ReadMove(text, ref unitPoint_, out unitPoint_4);
                            if (list10.Count == 2)
                            {
                                leadPoint.LeadOutPoint = list10[0];
                                leadPoint.LeadOutArcCenterPoint = list10[1];
                                UnitPoint unitPoint17 = list10[0];
                                UnitPoint unitPoint18 = list10[1];
                                UnitPoint unitPoint19 = list10[0];
                                UnitPoint unitPoint20 = unitPoint;
                                double num5 = PointHelper.Distance(list10[0], list10[1], bool0: true);
                                unitPoint18 = list10[1];
                                unitPoint19 = unitPoint;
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
                                    unitPoint19 = unitPoint;
                                    unitPoint20 = list10[0];
                                }
                                if (unitPoint19.IsEqual(unitPoint20))
                                {
                                    CircleParameter shapeParam6 = new(unitPoint18, num5);
                                    IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, shapeParam6);
                                    drawObject6.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                    list2.Add(drawObject6);
                                }
                                else
                                {
                                    CurveParameter curveParameter4 = new(unitPoint18, num5, unitPoint19, unitPoint20, eArc3PDirection5);
                                    IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, CurveParameter.GetArcParameter(curveParameter4.CenterPoint, curveParameter4.Radius, curveParameter4.StartAngle, curveParameter4.EndAngle, curveParameter4.Direction));
                                    drawObject7.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                    list2.Add(drawObject7);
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
                                list2.Add(drawObject8);
                                unitPoint = unitPoint21;
                            }
                            text = streamReader.ReadLine();
                        }
                        if (text == null)
                        {
                            break;
                        }

                        leadPoint.DrawObjects = [.. list2];
                        leadPoint.LiloPointOnShape = leadPoint.LeadInPoint;
                        leadPoint = new MarkingShapeLeadPoint(leadPoint);
                        EssiCloseShape essiCloseShape2 = new()
                        {
                            CamShapeId = camShapeId,
                            LeadInOutPoint = leadPoint,
                            OperationMode = CommonEnums.EOperationMode.Marking
                        };
                        essiCloseShape2.DrawingShapes.AddRange(list2);
                        leadPoints.Add(leadPoint);
                        list.Add(essiCloseShape2);
                        list2.Clear();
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
