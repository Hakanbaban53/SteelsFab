using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.Data.Providers;
using SteelsCAM.DrawingGeometry;


namespace SteelsCAM.CadCam
{
    public partial class ESSIImportExport : Interface0
    {

        [CompilerGenerated]
        private CancellationToken cancellationToken_0;

        public CancellationToken CancellationToken_0
        {
            [CompilerGenerated]
            get
            {
                return cancellationToken_0;
            }
            [CompilerGenerated]
            set
            {
                cancellationToken_0 = value;
            }
        }

        public List<IDrawObject> Open(string FileName)
        {
            List<LeadPoint> list_ = new();
            List<EssiCloseShape> list = method_3(FileName, ref list_, out EssiHeaderDetail _);
            List<IDrawObject> list_2 = new();
            list.ForEach((EssiCloseShape essiCloseShape_0) =>
            {
                list_2.AddRange(essiCloseShape_0.GetAllDrawingObjects());
            });
            return list_2;
        }

        public bool Open(string string_3, ref CamCanvas wpfcamCanvas_0, ref bool bool_0)
        {
            try
            {
                List<LeadPoint> list_ = new();
                List<LeadPoint> list = new();
                List<LeadPoint> list2 = new();
                List<LeadPoint> list3 = new();
                List<LeadPoint> list4 = new();
                bool flag = false;
                ToolPath toolPath = new(wpfcamCanvas_0);
                List<EssiCloseShape> list_2 = method_3(string_3, ref list_, out EssiHeaderDetail essiHeaderDetail_0);
                List<CAMShapeTool> list_3 = new();
                bool bool_1 = false;
                if (!list_2.IsNullOrEmpty() && list_2.FirstOrDefault().CamShapeId.Contains("|"))
                {
                    flag = true;
                }
                if (flag)
                {
                    List<IGrouping<string, EssiCloseShape>> list5 = (from essiCloseShape_0 in list_2
                                                                     group essiCloseShape_0 by essiCloseShape_0.CamShapeId).ToList();
                    if (list5 != null)
                    {
                        for (int num = 0; num < list5.Count; num++)
                        {
                            IGrouping<string, EssiCloseShape> source = list5[num];
                            List<EssiCloseShape> list6 = source.ToList();
                            if (!list6.IsNullOrEmpty())
                            {
                                List<CAMShapeTool> list7 = ProcessEssiCloseShapeToCreateCamShapes(list6, flag, out bool_1);
                                if (!list7.IsNullOrEmpty())
                                {
                                    list_3.AddRange(list7);
                                }
                            }
                        }
                    }
                }
                else
                {
                    int num2 = 0;
                    while (num2 < list_2.Count)
                    {
                        string string_4 = list_2[0].CamShapeId;
                        List<EssiCloseShape> list8 = list_2.Where((EssiCloseShape essiCloseShape_0) => essiCloseShape_0.CamShapeId == string_4).ToList();
                        list8.ForEach((EssiCloseShape essiCloseShape_0) =>
                        {
                            list_2.Remove(essiCloseShape_0);
                        });
                        List<CAMShapeTool> list9 = ProcessEssiCloseShapeToCreateCamShapes(list8, bool_0: false, out bool_1);
                        if (!list9.IsNullOrEmpty())
                        {
                            list_3.AddRange(list9);
                        }
                    }
                }
                if (list_3.Count == 0)
                {
                    return false;
                }

                wpfcamCanvas_0.DataModel.DeleteAllObject();
                Dictionary<string, CAMShapeTool> dictionary = new();
                foreach (CAMShapeTool item in list_3)
                {
                    if (item.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        item.UpdateMeasurementsAndLocation();
                    }
                    item.UniqueID = IDrawObject.GenerateNewID("UID");
                    string empty = string.Empty;
                    string text;
                    if (dictionary.ContainsKey(item.Id))
                    {
                        text = dictionary[item.Id].Data as string;
                        empty = dictionary[item.Id].DrawingFillColor;
                        item.Data = text;
                        item.DrawingFillColor = empty;
                    }
                    else
                    {
                        text = ApplicationExtensions.GetUniqueTmpStandardPartFileName();
                        empty = ShapeHelper.CreateRandomColor();
                        item.Data = text;
                        item.DrawingFillColor = empty;
                        dictionary.Add(item.Id, item);
                    }
                    new CCAImportExport().Save(new List<IDrawObject> { item }, text);
                    wpfcamCanvas_0.DataModel.AddObject(item);
                }
                bool_0 = bool_1;
                toolPath.AddRange(list_);
                foreach (LeadPoint item2 in toolPath)
                {
                    if (item2 is MarkingShapeLeadPoint)
                    {
                        list.Add(item2);
                    }
                    else if (item2 is OpenShapeLeadPoint)
                    {
                        list2.Add(item2);
                    }
                    else if (item2 is InnerCloseShapeLeadPoint)
                    {
                        list3.Add(item2);
                    }
                    else if (item2 is OuterCloseShapeLeadPoint)
                    {
                        list4.Add(item2);
                    }
                }
                smethod_22(ref list_3, ref wpfcamCanvas_0, list, list2, list3, list4);
                if (essiHeaderDetail_0 != null)
                {
                    Configuration configuration = Configuration.GetConfiguration();
                    if (essiHeaderDetail_0.SheetWidth.HasValue && essiHeaderDetail_0.SheetHeight.HasValue)
                    {
                        SheetHelper.SetCanvasSize(wpfcamCanvas_0, essiHeaderDetail_0.SheetWidth.Value, essiHeaderDetail_0.SheetHeight.Value);
                        wpfcamCanvas_0.SetSizeOfCanvas(new SizeF(essiHeaderDetail_0.SheetWidth.Value, essiHeaderDetail_0.SheetHeight.Value));
                    }
                    else
                    {
                        RectangleF fullBoundingRectangle = RectangleHelper.GetFullBoundingRectangle(((IEnumerable<IDrawObject>)list_3).ToList());
                        SheetHelper.SetCanvasSize(wpfcamCanvas_0, fullBoundingRectangle.Width, fullBoundingRectangle.Height);
                        wpfcamCanvas_0.SetSizeOfCanvas(new SizeF(fullBoundingRectangle.Width, fullBoundingRectangle.Height));
                    }
                    if (!string.IsNullOrEmpty(essiHeaderDetail_0.MaterialName))
                    {
                        MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
                        Dictionary<int, string> materialMastersMaterialNames = materialMasterDataProvider.GetMaterialMastersMaterialNames();
                        if (Enumerable.Count(materialMastersMaterialNames, (KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialName, StringComparison.InvariantCultureIgnoreCase)) > 0)
                        {
                            configuration.MaterialId = materialMastersMaterialNames.First((KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialName, StringComparison.InvariantCultureIgnoreCase)).Key;
                            if (!string.IsNullOrEmpty(essiHeaderDetail_0.MaterialType))
                            {
                                MaterialTypeDataProvider materialTypeDataProvider = MaterialTypeDataProvider.GetMaterialTypeDataProvider();
                                Dictionary<int, string> materialTypeNames = materialTypeDataProvider.GetMaterialTypeNames(configuration.MaterialId);
                                if (Enumerable.Count(materialTypeNames, (KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialType, StringComparison.InvariantCultureIgnoreCase)) > 0)
                                {
                                    configuration.MaterialTypeId = materialTypeNames.First((KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Value.Equals(essiHeaderDetail_0.MaterialType, StringComparison.InvariantCultureIgnoreCase)).Key;
                                    if (essiHeaderDetail_0.MaterialThickness.HasValue)
                                    {
                                        MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
                                        Dictionary<int, double> materialThicknessValues = materialThicknessDataProvider.GetMaterialThicknessValues(configuration.MaterialId, configuration.MaterialTypeId);
                                        if (materialThicknessValues.ContainsValue(essiHeaderDetail_0.MaterialThickness.Value))
                                        {
                                            configuration.MaterialThicknessId = materialThicknessValues.First((KeyValuePair<int, double> keyValuePair_0) => keyValuePair_0.Value == essiHeaderDetail_0.MaterialThickness.Value).Key;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (essiHeaderDetail_0.CuttingOffset.HasValue)
                    {
                        configuration.CuttingOffset = essiHeaderDetail_0.CuttingOffset.Value;
                    }
                    wpfcamCanvas_0.UpdateOriginPoint(essiHeaderDetail_0.OriginPoint);
                }
                else
                {
                    RectangleF fullBoundingRectangle2 = RectangleHelper.GetFullBoundingRectangle(((IEnumerable<IDrawObject>)list_3).ToList());
                    SheetHelper.SetCanvasSize(wpfcamCanvas_0, fullBoundingRectangle2.Width, fullBoundingRectangle2.Height);
                    wpfcamCanvas_0.SetSizeOfCanvas(new SizeF(fullBoundingRectangle2.Width, fullBoundingRectangle2.Height));
                }
                wpfcamCanvas_0.ToolPath.Clear();
                wpfcamCanvas_0.DeselectShapes();
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            wpfcamCanvas_0.DoInvalidate();
            return true;
        }

        public List<CAMShapeTool> ProcessEssiCloseShapeToCreateCamShapes(List<EssiCloseShape> list_0, bool bool_0, out bool bool_1)
        {
            List<CAMShapeTool> list = new();
            bool_1 = false;
            List<CloseShapeTool> list2 = new();
            List<CloseShapeTool> list3 = new();
            List<CloseShapeTool> list4 = new();
            List<EssiCloseShape> list5 = new();
            string empty = string.Empty;
            foreach (EssiCloseShape item in list_0)
            {
                empty = item.CamShapeId;
                if (bool_0)
                {
                    empty = item.CamShapeId.Split('|', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;
                }
                if (item.OperationMode == CommonEnums.eOperationMode.Marking)
                {
                    list3.AddRange(item.GetMarkingShapes());
                    list5.Add(item);
                    continue;
                }
                if (item.OperationMode == CommonEnums.eOperationMode.OpenShape)
                {
                    list4.AddRange(item.GetOpenShapes());
                    list5.Add(item);
                    continue;
                }
                if (item.IsInnerShape())
                {
                    CloseShapeTool closeShape = item.GetCloseShape();
                    list2.Add(closeShape);
                    list5.Add(item);
                    continue;
                }
                CloseShapeTool closeShape2 = item.GetCloseShape();
                list2.Add(closeShape2);
                list5.Add(item);
                CAMShapeTool camshapeTool_0 = CAMShapeTool.CreateCAMShape(list2, list3, list4);
                if (camshapeTool_0 != null)
                {
                    if (!string.IsNullOrEmpty(item.CamShapeId))
                    {
                        camshapeTool_0.Id = bool_0 ? empty : item.CamShapeId;
                        bool_1 = true;
                    }
                    list5.ForEach((EssiCloseShape essiCloseShape_0) =>
                    {
                        essiCloseShape_0.LeadInOutPoint.CamShape = camshapeTool_0;
                    });
                    list2.Clear();
                    list3.Clear();
                    list4.Clear();
                    list5.Clear();
                    list.Add(camshapeTool_0);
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

        public List<EssiCloseShape> OpenAllEssiShapes(string string_3)
        {
            List<LeadPoint> list_ = new();
            return method_3(string_3, ref list_, out _);
        }

        public static List<string> ResolvedESSIFileDAngleData(StringBuilder stringBuilder_0)
        {
            double dAngleIncreaseByValue = Configuration.GetConfiguration().DAngleIncreaseByValue;
            try
            {
                List<string> list = stringBuilder_0.ToList();
                if (!list.IsNullOrEmpty())
                {
                    string empty = string.Empty;
                    string empty2 = string.Empty;
                    string empty3 = string.Empty;
                    string text = string.Empty;
                    bool flag = false;
                    for (int i = 0; i < list.Count; i++)
                    {
                        empty = list[i];
                        int index = (list.Count - 1 > i) ? (i + 1) : i;
                        empty3 = (list.Count - 1 > i) ? list[i + 1] : list[i];
                        empty2 = (i == 0) ? list[i] : list[i - 1];
                        string empty4 = string.Empty;
                        if (empty.Contains("#") && empty3.Contains("#"))
                        {
                            if (flag && !string.IsNullOrEmpty(text))
                            {
                                empty3 = empty;
                                empty = text;
                                text = string.Empty;
                                index = i;
                            }
                            string[] array = empty.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                            string[] array2 = empty3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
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
                            List<double> list2 = new();
                            double num4 = num;
                            while (smethod_15(num4, num2) > dAngleIncreaseByValue)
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
                            List<string> list3 = ReadLine(array[0]);
                            List<string> list4 = ReadLine(array2[0]);
                            bool flag2 = list4.Count > 2;
                            double result = 0.0;
                            double.TryParse(list3[0], out result);
                            double.TryParse(list3[1], out double _);
                            double.TryParse(list4[0], out double result3);
                            double.TryParse(list4[1], out double result4);
                            string text2 = string.Empty;
                            if (flag2)
                            {
                                text2 = string.Concat(list4.Skip(2));
                            }
                            double num5 = (result3 / list2.Count).Round(5);
                            double num6 = (result4 / list2.Count).Round(5);
                            List<string> list5 = new();
                            for (int j = 0; j < list2.Count; j++)
                            {
                                double num7 = list2[j];
                                if (j == list2.Count - 1)
                                {
                                    int num8 = list2.Count - 1;
                                    num5 = (result3 - num5 * num8).Round(5);
                                    num6 = (result4 - num6 * num8).Round(5);
                                }
                                string text3 = (num5 >= 0.0) ? ("+" + num5) : num5.ToString();
                                string text4 = (num6 >= 0.0) ? ("+" + num6) : num6.ToString();
                                string text5 = (num3 >= 0.0) ? ("+" + num3) : num3.ToString();
                                string text6 = (num7 >= 0.0) ? ("+" + num7) : num7.ToString();
                                empty4 = (!flag2) ? $"{text3}{text4}#{text5}{text6}" : $"{text3}{text4}{text2}#{text5}{text6}";
                                list5.Add(empty4);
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
                        else if (empty.StartsWith("39") && empty2.Contains("#"))
                        {
                            text = empty2;
                            flag = true;
                        }
                    }
                }
                return list;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return null;
        }

        public static List<string> SetCAngleForSideVerticalLines(List<string> list_0)
        {
            List<string> list = new();
            Dictionary<int, string> dictionary = null;
            for (int i = 0; i < list_0.Count; i++)
            {
                string text = list_0[i];
                if (text.Trim() == "3")
                {
                    list.Add(text);
                    while (text.Trim() != "4")
                    {
                        i++;
                        if (i >= list_0.Count)
                        {
                            break;
                        }
                        text = list_0[i];
                        list.Add(text);
                    }
                    continue;
                }
                if (text.Trim() == "5")
                {
                    list.Add(text);
                    dictionary = new Dictionary<int, string>();
                    while (text.Trim() != "6")
                    {
                        i++;
                        if (i >= list_0.Count)
                        {
                            break;
                        }
                        text = list_0[i];
                        list.Add(smethod_5(text));
                        dictionary[i] = text;
                    }
                    continue;
                }
                Dictionary<int, string> dictionary2 = new();
                if (text.Trim() == "7")
                {
                    list.Add(text);
                    dictionary2[i] = text;
                    bool flag = false;
                    while (text.Trim() != "8")
                    {
                        i++;
                        if (i >= list_0.Count)
                        {
                            break;
                        }
                        text = list_0[i];
                        list.Add(text);
                        dictionary2[i] = text;
                        if (!flag)
                        {
                            flag = smethod_4(text);
                        }
                    }
                    if (flag)
                    {
                        continue;
                    }
                    foreach (KeyValuePair<int, string> item in dictionary2)
                    {
                        list[item.Key] = smethod_3(item.Value);
                    }
                    foreach (KeyValuePair<int, string> item2 in dictionary)
                    {
                        list[item2.Key] = smethod_3(item2.Value);
                    }
                }
                else
                {
                    list.Add(text);
                }
            }
            return list;
        }

        private static string smethod_3(string string_3)
        {
            string[] array = string_3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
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

        private static bool smethod_4(string string_3)
        {
            string[] array = string_3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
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
            double.TryParse(list.Last(), out double result);
            return result != 0.0;
        }

        public static bool IsDebugFile(string string_3)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_3);
            return fileNameWithoutExtension.EndsWith("-Debug", StringComparison.OrdinalIgnoreCase);
        }

        public static string GenerateFileNameWithoutDebug(string string_3)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_3);
            fileNameWithoutExtension = fileNameWithoutExtension.ToLowerInvariant().Replace("-debug", string.Empty) + Path.GetExtension(string_3);
            string directoryName = Path.GetDirectoryName(string_3);
            return Path.Combine(directoryName, fileNameWithoutExtension);
        }

        public static List<string> ProcessXAndYInterpolation(List<string> list_0)
        {
            List<string> list = new();
            Configuration configuration = Configuration.GetConfiguration();
            double num2 = configuration.PipeSegmentLength * 10.0;
            int selectedEssiFileMethodType = configuration.SelectedEssiFileMethodType;
            double num3 = double.NaN;
            for (int i = 0; i < list_0.Count; i++)
            {
                string text2 = list_0[i];
                if (text2.Trim() == "3")
                {
                    num3 = double.NaN;
                    list.Add(text2);
                    while (text2.Trim() != "4")
                    {
                        i++;
                        if (i >= list_0.Count)
                        {
                            break;
                        }
                        text2 = list_0[i];
                        list.Add(text2);
                    }
                    continue;
                }
                if (text2.Trim() == "5")
                {
                    num3 = double.NaN;
                    list.Add(text2);
                    while (text2.Trim() != "6")
                    {
                        i++;
                        if (i >= list_0.Count)
                        {
                            break;
                        }
                        text2 = list_0[i];
                        list.Add(smethod_5(text2));
                    }
                    continue;
                }
                string[] array = text2.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                List<string> list2 = ReadLine(array[0]);
                bool flag = list2.Count != 2;
                string text = (array.Length > 1) ? array[1] : string.Empty;
                if (!flag && !string.IsNullOrEmpty(text))
                {
                    List<string> list3 = ReadLine(text);
                    double result;
                    double.TryParse(list3[1], out result);
                    bool flag2 = false;
                    if (configuration.MergeLinesHavingSameDAngle)
                    {
                        flag2 = double.IsNaN(num3) || num3 == result;
                    }
                    double.TryParse(list2[0], out double result2);
                    double.TryParse(list2[1], out double result3);
                    double num = PointHelper.Distance(0.0, 0.0, result2, result3);
                    if (!flag2 && num > num2)
                    {
                        List<string> collection = smethod_8(result2, result3, num, num2, text, selectedEssiFileMethodType);
                        list.AddRange(collection);
                    }
                    else
                    {
                        list.Add(sReadMove(result2, result3, text));
                    }
                    num3 = result;
                }
                else
                {
                    list.Add(text2);
                }
            }
            return list;
        }

        private static string smethod_5(string string_3)
        {
            string[] array = string_3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
            List<string> list = ReadLine(array[0]);
            bool flag = list.Count != 2;
            string string_4 = (array.Length > 1) ? array[1] : string.Empty;
            if (flag)
            {
                return string_3;
            }
            double.TryParse(list[0], out double result);
            double.TryParse(list[1], out double result2);
            return sReadMove(result, result2, string_4);
        }

        private static string smethod_6(double double_0)
        {
            return $"{double_0:0.###}";
        }

        private static string sReadMove(double double_0, double double_1, string string_3)
        {
            string arg = (double_0 >= 0.0) ? ("+" + smethod_6(double_0)) : smethod_6(double_0);
            string arg2 = (double_1 >= 0.0) ? ("+" + smethod_6(double_1)) : smethod_6(double_1);
            if (string.IsNullOrEmpty(string_3.Trim()))
            {
                return $"{arg}{arg2}";
            }
            return $"{arg}{arg2}#{string_3}";
        }

        public static string GetFormattedStringV1(double double_0, double double_1, string string_3)
        {
            string arg = (double_0 >= 0.0) ? ("+" + double_0) : double_0.ToString();
            string arg2 = (double_1 >= 0.0) ? ("+" + double_1) : double_1.ToString();
            if (string.IsNullOrEmpty(string_3.Trim()))
            {
                return $"{arg}{arg2}";
            }
            return $"{arg}{arg2}#{string_3}";
        }

        private static List<string> smethod_8(double double_0, double double_1, double double_2, double double_3, string string_3, int int_0)
        {
            List<string> list = new();
            if (int_0 == 1)
            {
                int num = (int)(double_2 / double_3);
                int num2 = (double_2 % double_3 == 0.0) ? num : (num + 1);
                double double_4 = double_0 / num2;
                double double_5 = double_1 / num2;
                string item = sReadMove(double_4, double_5, string_3);
                for (int i = 0; i < num2; i++)
                {
                    list.Add(item);
                }
            }
            else
            {
                List<UnitPoint> list2 = smethod_9(double_0, double_1, double_2, double_3);
                foreach (UnitPoint item3 in list2)
                {
                    double double_6 = item3.XWhole.RoundToSystemPrecision();
                    double double_7 = item3.YWhole.RoundToSystemPrecision();
                    string item2 = sReadMove(double_6, double_7, string_3);
                    list.Add(item2);
                }
            }
            return list;
        }

        private static List<UnitPoint> smethod_9(double double_0, double double_1, double double_2, double double_3)
        {
            UnitPoint unitPoint = new(0.0, 0.0);
            UnitPoint unitPoint2 = new(double_0, double_1);
            double double_4 = LineHelper.LineAngleR(unitPoint, unitPoint2, 0.0);
            List<UnitPoint> list = new();
            double num = double_2;
            if (double_3 >= double_2)
            {
                List<UnitPoint> list2 = new();
                list2.Add(unitPoint2);
                return list2;
            }
            while (num > double_3)
            {
                UnitPoint unitPoint3 = HitUtil.LineEndpointFloatingNoRoundOff(unitPoint.XWhole, unitPoint.YWhole, double_4, double_3);
                UnitPoint item = unitPoint3 - unitPoint;
                list.Add(item);
                unitPoint = unitPoint3;
                num = PointHelper.Distance(unitPoint, unitPoint2);
                if (!(num - double_3 >= double_3))
                {
                    UnitPoint item2 = unitPoint2 - unitPoint;
                    list.Add(item2);
                    break;
                }
            }
            return list;
        }

        private static List<UnitPoint> smethod_10(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            Configuration configuration = Configuration.GetConfiguration();
            double pipeSegmentLength = configuration.PipeSegmentLength;
            double double_ = LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0);
            List<UnitPoint> list = new();
            double num = PointHelper.Distance(unitPoint_0, unitPoint_1);
            UnitPoint unitPoint_2 = unitPoint_0;
            while (num > pipeSegmentLength)
            {
                UnitPoint unitPoint = HitUtil.LineEndpointFloatingNoRoundOff(unitPoint_2.XWhole, unitPoint_2.YWhole, double_, pipeSegmentLength);
                list.Add(unitPoint);
                unitPoint_2 = unitPoint;
                num = PointHelper.Distance(unitPoint_2, unitPoint_1);
                if (num - pipeSegmentLength < pipeSegmentLength)
                {
                    break;
                }
            }
            if (num != 0.0)
            {
                list.Add(unitPoint_1);
            }
            return list;
        }

        private static string smethod_11(double double_0, double double_1, double double_2, double double_3, bool bool_0, string string_3)
        {
            string text = (double_0 >= 0.0) ? ("+" + double_0) : double_0.ToString();
            string text2 = (double_1 >= 0.0) ? ("+" + double_1) : double_1.ToString();
            string text3 = (double_3 >= 0.0) ? ("+" + double_3) : double_3.ToString();
            string text4 = (double_2 >= 0.0) ? ("+" + double_2) : double_2.ToString();
            if (bool_0)
            {
                return $"{text}{text2}{string_3}#{text3}{text4}";
            }
            return $"{text}{text2}#{text3}{text4}";
        }

        private static List<UnitPoint> smethod_12(UnitPoint unitPoint_0, double double_0, double double_1)
        {
            List<UnitPoint> list = new();
            int num = (int)(double_0 / double_1);
            int num2 = (double_0 % double_1 == 0.0) ? num : (num + 1);
            double double_2 = unitPoint_0.XWhole / num2;
            double double_3 = unitPoint_0.YWhole / num2;
            for (int i = 0; i < num2; i++)
            {
                list.Add(new UnitPoint(double_2, double_3));
            }
            return list;
        }

        private static List<UnitPoint> smethod_14(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            Configuration configuration = Configuration.GetConfiguration();
            _ = configuration.PipeSegmentLength;
            return smethod_10(unitPoint_0, unitPoint_1);
        }

        private static double smethod_15(double double_0, double double_1)
        {
            return Math.Abs(double_0 - double_1).RoundToThreePrecision();
        }

        public static double ExtractDAngleFromEssiCode(string string_3)
        {
            double result = 999.0;
            int num = string_3.LastIndexOfAny(new char[2] { '+', '-' });
            if (num > -1)
            {
                double.TryParse(string_3.Substring(num, string_3.Length - num), out result);
            }
            return result;
        }

        public static double ExtractCAngleFromEssiCode(string string_3)
        {
            double result = 999.0;
            int num = string_3.IndexOfAny(new char[2] { '+', '-' });
            int num2 = string_3.LastIndexOfAny(new char[2] { '+', '-' });
            if (num > -1 && num2 > -1)
            {
                int length = num2 - num;
                double.TryParse(string_3.Substring(num, length), out result);
            }
            return result;
        }

        private static LeadPoint smethod_21(CamCanvas wpfcamCanvas_0, CloseShapeTool closeShapeTool_0, List<LeadPoint> list_0)
        {
            LeadPoint result = null;
            foreach (LeadPoint item in list_0)
            {
                if (closeShapeTool_0.PointInObject(wpfcamCanvas_0, item.LiloPointOnShape))
                {
                    result = item;
                    break;
                }
            }
            return result;
        }

        private static void smethod_22(ref List<CAMShapeTool> list_0, ref CamCanvas wpfcamCanvas_0, List<LeadPoint> list_1, List<LeadPoint> list_2, List<LeadPoint> list_3, List<LeadPoint> list_4)
        {
            wpfcamCanvas_0.ToolPath.Clear();
            for (int i = 0; i < Enumerable.Count(list_0); i++)
            {
                CAMShapeTool cAMShapeTool = list_0[i];
                if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
                {
                    continue;
                }
                foreach (CloseShapeTool markingShape in cAMShapeTool.CAMShapeParam.MarkingShapes)
                {
                    if (list_1 == null || list_1.Count == 0)
                    {
                        break;
                    }
                    CloseShapeTool closeShapeTool = markingShape.Clone() as CloseShapeTool;
                    closeShapeTool.Id = markingShape.Id;
                    closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
                    if (list_1.FirstOrDefault() != null)
                    {
                        LeadPoint leadPoint = null;
                        leadPoint = (!closeShapeTool.PointInObject(wpfcamCanvas_0, list_1.FirstOrDefault().LiloPointOnShape)) ? smethod_21(wpfcamCanvas_0, closeShapeTool, list_1) : list_1.FirstOrDefault();
                        if (leadPoint != null)
                        {
                            MarkingShapeLeadPoint markingShapeLeadPoint = new();
                            markingShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CCW;
                            markingShapeLeadPoint.CamShape = cAMShapeTool;
                            markingShapeLeadPoint.DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                            markingShapeLeadPoint.OriginalDrawObject = markingShape;
                            markingShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.Marking;
                            MarkingShapeLeadPoint markingShapeLeadPoint2 = markingShapeLeadPoint;
                            markingShapeLeadPoint2.LeadInArcCenterPoint = leadPoint.LeadInArcCenterPoint;
                            markingShapeLeadPoint2.LeadInPoint = leadPoint.LeadInPoint;
                            markingShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint.LeadOutArcCenterPoint;
                            markingShapeLeadPoint2.LeadOutPoint = leadPoint.LeadOutPoint;
                            markingShapeLeadPoint2.LiloPointOnShape = leadPoint.LiloPointOnShape;
                            markingShapeLeadPoint2.LineEndPoint = leadPoint.LineEndPoint;
                            markingShapeLeadPoint2.LineStartPoint = leadPoint.LineStartPoint;
                            wpfcamCanvas_0.ToolPath.Add(markingShapeLeadPoint2);
                            list_1.Remove(leadPoint);
                        }
                    }
                }
                foreach (CloseShapeTool openShape in cAMShapeTool.CAMShapeParam.OpenShapes)
                {
                    if (list_2 == null || list_2.Count == 0)
                    {
                        break;
                    }
                    CloseShapeTool closeShapeTool2 = openShape.Clone() as CloseShapeTool;
                    closeShapeTool2.Id = openShape.Id;
                    closeShapeTool2.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool2.CloseShapeParam.DrawingObjects);
                    if (list_2.FirstOrDefault() != null)
                    {
                        LeadPoint leadPoint2 = null;
                        leadPoint2 = (!closeShapeTool2.PointInObject(wpfcamCanvas_0, list_2.FirstOrDefault().LiloPointOnShape)) ? smethod_21(wpfcamCanvas_0, closeShapeTool2, list_2) : list_2.FirstOrDefault();
                        if (leadPoint2 != null)
                        {
                            OpenShapeLeadPoint openShapeLeadPoint = new();
                            openShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CCW;
                            openShapeLeadPoint.CamShape = cAMShapeTool;
                            openShapeLeadPoint.DrawObjects = closeShapeTool2.CloseShapeParam.DrawingObjects;
                            openShapeLeadPoint.OriginalDrawObject = openShape;
                            openShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.OpenShape;
                            OpenShapeLeadPoint openShapeLeadPoint2 = openShapeLeadPoint;
                            openShapeLeadPoint2.LeadInArcCenterPoint = leadPoint2.LeadInArcCenterPoint;
                            openShapeLeadPoint2.LeadInPoint = leadPoint2.LeadInPoint;
                            openShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint2.LeadOutArcCenterPoint;
                            openShapeLeadPoint2.LeadOutPoint = leadPoint2.LeadOutPoint;
                            openShapeLeadPoint2.LiloPointOnShape = leadPoint2.LiloPointOnShape;
                            openShapeLeadPoint2.LineEndPoint = leadPoint2.LineEndPoint;
                            openShapeLeadPoint2.LineStartPoint = leadPoint2.LineStartPoint;
                            wpfcamCanvas_0.ToolPath.Add(openShapeLeadPoint2);
                            list_2.Remove(leadPoint2);
                        }
                    }
                }
                foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    if (list_3 == null || list_3.Count == 0)
                    {
                        break;
                    }
                    CloseShapeTool closeShapeTool3 = closedShapeInnerObject.Clone() as CloseShapeTool;
                    closeShapeTool3.Id = closedShapeInnerObject.Id;
                    closeShapeTool3.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool3.CloseShapeParam.DrawingObjects);
                    if (list_3.FirstOrDefault() != null)
                    {
                        LeadPoint leadPoint3 = null;
                        leadPoint3 = (!closeShapeTool3.PointInObject(wpfcamCanvas_0, list_3.FirstOrDefault().LiloPointOnShape)) ? smethod_21(wpfcamCanvas_0, closeShapeTool3, list_3) : list_3.FirstOrDefault();
                        if (leadPoint3 != null)
                        {
                            InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new();
                            innerCloseShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CCW;
                            innerCloseShapeLeadPoint.CamShape = cAMShapeTool;
                            innerCloseShapeLeadPoint.DrawObjects = closeShapeTool3.CloseShapeParam.DrawingObjects;
                            innerCloseShapeLeadPoint.OriginalDrawObject = closedShapeInnerObject;
                            innerCloseShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.Cutting;
                            InnerCloseShapeLeadPoint innerCloseShapeLeadPoint2 = innerCloseShapeLeadPoint;
                            innerCloseShapeLeadPoint2.LeadInArcCenterPoint = leadPoint3.LeadInArcCenterPoint;
                            innerCloseShapeLeadPoint2.LeadInPoint = leadPoint3.LeadInPoint;
                            innerCloseShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint3.LeadOutArcCenterPoint;
                            innerCloseShapeLeadPoint2.LeadOutPoint = leadPoint3.LeadOutPoint;
                            innerCloseShapeLeadPoint2.LiloPointOnShape = leadPoint3.LiloPointOnShape;
                            innerCloseShapeLeadPoint2.LineEndPoint = leadPoint3.LineEndPoint;
                            innerCloseShapeLeadPoint2.LineStartPoint = leadPoint3.LineStartPoint;
                            wpfcamCanvas_0.ToolPath.Add(innerCloseShapeLeadPoint2);
                            list_3.Remove(innerCloseShapeLeadPoint2);
                        }
                    }
                }
                if (list_4 == null || list_4.Count == 0)
                {
                    break;
                }
                CloseShapeTool closeShapeTool4 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool;
                closeShapeTool4.Id = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Id;
                closeShapeTool4.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool4.CloseShapeParam.DrawingObjects);
                if (list_4.FirstOrDefault() != null)
                {
                    LeadPoint leadPoint4 = (!closeShapeTool4.PointInObject(wpfcamCanvas_0, list_4.FirstOrDefault().LiloPointOnShape)) ? smethod_21(wpfcamCanvas_0, closeShapeTool4, list_4) : list_4.FirstOrDefault();
                    if (leadPoint4 != null)
                    {
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new();
                        outerCloseShapeLeadPoint.CuttingDirection = CommonEnums.eRotationDirection.CW;
                        outerCloseShapeLeadPoint.CamShape = cAMShapeTool;
                        outerCloseShapeLeadPoint.DrawObjects = closeShapeTool4.CloseShapeParam.DrawingObjects;
                        outerCloseShapeLeadPoint.OriginalDrawObject = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                        outerCloseShapeLeadPoint.OperationMode = CommonEnums.eOperationMode.Cutting;
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint2 = outerCloseShapeLeadPoint;
                        outerCloseShapeLeadPoint2.LeadInArcCenterPoint = leadPoint4.LeadInArcCenterPoint;
                        outerCloseShapeLeadPoint2.LeadInPoint = leadPoint4.LeadInPoint;
                        outerCloseShapeLeadPoint2.LeadOutArcCenterPoint = leadPoint4.LeadOutArcCenterPoint;
                        outerCloseShapeLeadPoint2.LeadOutPoint = leadPoint4.LeadOutPoint;
                        outerCloseShapeLeadPoint2.LiloPointOnShape = leadPoint4.LiloPointOnShape;
                        outerCloseShapeLeadPoint2.LineEndPoint = leadPoint4.LineEndPoint;
                        outerCloseShapeLeadPoint2.LineStartPoint = leadPoint4.LineStartPoint;
                        wpfcamCanvas_0.ToolPath.Add(outerCloseShapeLeadPoint2);
                        list_4.Remove(leadPoint4);
                    }
                }
            }
        }

        private List<EssiCloseShape> method_3(string string_3, ref List<LeadPoint> list_0, out EssiHeaderDetail essiHeaderDetail_0)
        {
            essiHeaderDetail_0 = null;
            List<EssiCloseShape> list = new();
            List<IDrawObject> list2 = new();
            List<IDrawObject> list3 = new();
            List<int> list4 = new();
            list_0.Clear();
            try
            {
                using StreamReader streamReader = new(string_3);
                string text = string.Empty;
                int int_ = -1;
                UnitPoint unitPoint_ = new(0.0, 0.0);
                UnitPoint unitPoint = new(0.0, 0.0);
                LeadPoint leadPoint = new OuterCloseShapeLeadPoint();
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                UnitPoint unitPoint2 = UnitPoint.Empty;
                UnitPoint unitPoint3 = UnitPoint.Empty;
                UnitPoint unitPoint_3 = UnitPoint.Empty;
                UnitPoint unitPoint_4 = UnitPoint.Empty;
                CommonEnums.eArc3PDirection? eArc3PDirection = null;
                string camShapeId = string.Empty;
                while (text != null)
                {
                    text = streamReader.ReadLine();
                    int_++;
                    if (text == null)
                    {
                        break;
                    }
                    if (text.Trim().Equals("5"))
                    {
                        text = streamReader.ReadLine();
                        int_++;
                        while (!text.Trim().Equals("6"))
                        {
                            List<UnitPoint> list5 = ReadMove(text, ref unitPoint_, out unitPoint_4);
                            if (list5.Count == 0)
                            {
                                method_4();
                            }
                            else
                            {
                                unitPoint = list5.LastOrDefault();
                                leadPoint.LeadInPoint = unitPoint_;
                            }
                            text = streamReader.ReadLine();
                            int_++;
                        }
                    }
                    else if (text.Trim().Equals("7"))
                    {
                        for (int i = 0; i < 2 && list2.Count == 0; i++)
                        {
                            text = streamReader.ReadLine();
                            int_++;
                            if (text.Trim().Equals("8".ToString()))
                            {
                                break;
                            }
                            List<UnitPoint> list6 = ReadMove(text, ref unitPoint_, out unitPoint_4);
                            if (list6.Count == 0)
                            {
                                method_4();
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
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint4)));
                                    list4.Add(int_);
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
                                double num = PointHelper.Distance(list6[0], list6[1], bool_0: true);
                                unitPoint5 = list6[1];
                                unitPoint6 = unitPoint;
                                unitPoint7 = list6[0];
                                unitPoint_ = unitPoint7;
                                int index = text.Length - 1;
                                string[] array = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                                if (array.Length == 2)
                                {
                                    string text2 = array[0];
                                    index = text2.Length - 1;
                                }
                                CommonEnums.eArc3PDirection eArc3PDirection2 = (text[index] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                if (eArc3PDirection2 == CommonEnums.eArc3PDirection.kCCW)
                                {
                                    unitPoint5 = list6[1];
                                    unitPoint6 = unitPoint;
                                    unitPoint7 = list6[0];
                                }
                                if (unitPoint.IsEqual(unitPoint_5))
                                {
                                    CircleParameter shapeParam = new(unitPoint5, num);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam));
                                    eArc3PDirection = eArc3PDirection2;
                                    list4.Add(int_);
                                }
                                else
                                {
                                    CurveParameter shapeParam2 = new(unitPoint5, num, unitPoint6, unitPoint7, eArc3PDirection2);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                                    list4.Add(int_);
                                }
                                unitPoint_2 = unitPoint;
                                unitPoint2 = list6[0];
                            }
                            unitPoint = leadPoint.LiloPointOnShape;
                        }
                        if (text.Trim().Equals("8".ToString()))
                        {
                            continue;
                        }
                        text = streamReader.ReadLine();
                        int_++;
                        while (!text.Trim().Equals("8"))
                        {
                            List<UnitPoint> list7 = ReadMove(text, ref unitPoint_, out unitPoint_4);
                            if (list7.Count == 0)
                            {
                                method_4();
                            }
                            else if (list7.Count == 2)
                            {
                                leadPoint.LeadOutPoint = list7[0];
                                leadPoint.LeadOutArcCenterPoint = list7[1];
                                UnitPoint unitPoint8 = list7[0];
                                UnitPoint unitPoint9 = list7[1];
                                UnitPoint unitPoint10 = list7[0];
                                UnitPoint unitPoint11 = unitPoint;
                                double num2 = PointHelper.Distance(list7[0], list7[1], bool_0: true);
                                unitPoint9 = list7[1];
                                unitPoint10 = unitPoint;
                                unitPoint11 = list7[0];
                                unitPoint_ = unitPoint11;
                                int index2 = text.Length - 1;
                                string[] array2 = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                                if (array2.Length == 2)
                                {
                                    string text3 = array2[0];
                                    index2 = text3.Length - 1;
                                }
                                CommonEnums.eArc3PDirection eArc3PDirection3 = (text[index2] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                if (eArc3PDirection3 == CommonEnums.eArc3PDirection.kCCW)
                                {
                                    unitPoint9 = list7[1];
                                    unitPoint10 = unitPoint;
                                    unitPoint11 = list7[0];
                                }
                                if (unitPoint10.IsEqual(unitPoint11))
                                {
                                    CircleParameter shapeParam3 = new(unitPoint9, num2);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam3));
                                    eArc3PDirection = eArc3PDirection3;
                                }
                                else
                                {
                                    CurveParameter shapeParam4 = new(unitPoint9, num2, unitPoint10, unitPoint11, eArc3PDirection3);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam4));
                                }
                                list4.Add(int_);
                                unitPoint3 = unitPoint8;
                                unitPoint_3 = unitPoint;
                                unitPoint = unitPoint8;
                            }
                            else
                            {
                                leadPoint.LeadOutPoint = list7[0];
                                leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
                                UnitPoint unitPoint12 = list7[0];
                                list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint12)));
                                unitPoint3 = unitPoint12;
                                unitPoint_3 = unitPoint;
                                unitPoint = unitPoint12;
                                list4.Add(int_);
                            }
                            text = streamReader.ReadLine();
                            int_++;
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
                            list2.Remove(drawObject);
                        }
                        else
                        {
                            leadPoint.LiloPointOnShape = leadPoint.LeadInPoint;
                        }
                        if (flag2)
                        {
                            list3.Add(drawObject2.Clone());
                            list2.Remove(drawObject2);
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        }
                        EssiCloseShape essiCloseShape = new();
                        essiCloseShape.CamShapeId = camShapeId;
                        leadPoint.DrawObjects = new List<IDrawObject>();
                        leadPoint.DrawObjects.AddRange(ShapeHelper.ConvertShapesToLinesAndCurves(list2));
                        List<IDrawObject> list8 = new();
                        foreach (IDrawObject item in list2)
                        {
                            if (item is CurveTool)
                            {
                                CurveParameter curveParameter = item.ShapeParam as CurveParameter;
                                ArcParameter arcParameter = CurveParameter.GetArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
                                list8.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter));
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
                                if (list3[j] is CurveTool)
                                {
                                    CurveParameter curveParameter2 = list3[j].ShapeParam as CurveParameter;
                                    ArcParameter arcParameter2 = CurveParameter.GetArcParameter(curveParameter2.CenterPoint, curveParameter2.Radius, curveParameter2.StartAngle, curveParameter2.EndAngle, curveParameter2.Direction);
                                    list3[j] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, arcParameter2);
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
                        essiCloseShape.EssiCommandLineNos.AddRange(list4);
                        essiCloseShape.IsLeadInPresent = flag;
                        essiCloseShape.IsLeadOutPresent = flag2;
                        essiCloseShape.CheckForCloseShape();
                        if (list2.FindIndex((IDrawObject idrawObject_0) => idrawObject_0 is CircleTool) > -1)
                        {
                            if (eArc3PDirection.HasValue)
                            {
                                leadPoint.CuttingDirection = (eArc3PDirection != CommonEnums.eArc3PDirection.kCCW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW;
                            }
                        }
                        else
                        {
                            leadPoint.CuttingDirection = (ShapeHelper.GetDirection(leadPoint.DrawObjects) != CommonEnums.eArc3PDirection.kCCW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW;
                        }
                        if (essiCloseShape.OperationMode == CommonEnums.eOperationMode.OpenShape)
                        {
                            leadPoint = new OpenShapeLeadPoint(leadPoint);
                        }
                        else if (essiCloseShape.OperationMode == CommonEnums.eOperationMode.Cutting && leadPoint.CuttingDirection == CommonEnums.eRotationDirection.CCW)
                        {
                            leadPoint = new InnerCloseShapeLeadPoint(leadPoint);
                        }
                        essiCloseShape.LeadInOutPoint = leadPoint;
                        list_0.Add(leadPoint);
                        list.Add(essiCloseShape);
                        list4.Clear();
                        list2.Clear();
                        list3.Clear();
                        camShapeId = string.Empty;
                        eArc3PDirection = null;
                        leadPoint = new OuterCloseShapeLeadPoint();
                    }
                    else if (text.Trim().Equals(9.ToString()))
                    {
                        leadPoint.OperationMode = CommonEnums.eOperationMode.Marking;
                        for (int num3 = 0; num3 < 2; num3++)
                        {
                            if (list2.Count != 0)
                            {
                                break;
                            }
                            text = streamReader.ReadLine();
                            int_++;
                            if (text.Trim().Equals(10.ToString()))
                            {
                                break;
                            }
                            List<UnitPoint> list9 = ReadMove(text, ref unitPoint_, out unitPoint_4);
                            if (list9.Count == 0)
                            {
                                method_4();
                                continue;
                            }
                            if (list9.Count == 1)
                            {
                                leadPoint.LiloPointOnShape = list9[0];
                                UnitPoint unitPoint13 = list9[0];
                                if (!unitPoint.EqualsInPrecision(unitPoint13, 0.001))
                                {
                                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint13));
                                    drawObject3.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                                    list2.Add(drawObject3);
                                    list4.Add(int_);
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
                            double num4 = PointHelper.Distance(list9[0], list9[1], bool_0: true);
                            unitPoint14 = list9[1];
                            unitPoint15 = unitPoint;
                            unitPoint16 = list9[0];
                            unitPoint_ = unitPoint16;
                            int index3 = text.Length - 1;
                            string[] array3 = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                            if (array3.Length == 2)
                            {
                                string text4 = array3[0];
                                index3 = text4.Length - 1;
                            }
                            CommonEnums.eArc3PDirection eArc3PDirection4 = (text[index3] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                            if (eArc3PDirection4 == CommonEnums.eArc3PDirection.kCCW)
                            {
                                unitPoint14 = list9[1];
                                unitPoint15 = unitPoint;
                                unitPoint16 = list9[0];
                            }
                            if (unitPoint.IsEqual(unitPoint_6))
                            {
                                CircleParameter shapeParam5 = new(unitPoint14, num4);
                                IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam5);
                                drawObject4.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                                list2.Add(drawObject4);
                                eArc3PDirection = eArc3PDirection4;
                                list4.Add(int_);
                            }
                            else
                            {
                                CurveParameter curveParameter3 = new(unitPoint14, num4, unitPoint15, unitPoint16, eArc3PDirection4);
                                IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, CurveParameter.GetArcParameter(curveParameter3.CenterPoint, curveParameter3.Radius, curveParameter3.StartAngle, curveParameter3.EndAngle, curveParameter3.Direction));
                                drawObject5.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                                list2.Add(drawObject5);
                                list4.Add(int_);
                            }
                            unitPoint = leadPoint.LiloPointOnShape;
                        }
                        if (text.Trim().Equals(10.ToString()))
                        {
                            continue;
                        }
                        text = streamReader.ReadLine();
                        int_++;
                        while (!text.Trim().Equals(10.ToString()))
                        {
                            List<UnitPoint> list10 = ReadMove(text, ref unitPoint_, out unitPoint_4);
                            if (list10.Count == 0)
                            {
                                method_4();
                            }
                            else if (list10.Count == 2)
                            {
                                leadPoint.LeadOutPoint = list10[0];
                                leadPoint.LeadOutArcCenterPoint = list10[1];
                                UnitPoint unitPoint17 = list10[0];
                                UnitPoint unitPoint18 = list10[1];
                                UnitPoint unitPoint19 = list10[0];
                                UnitPoint unitPoint20 = unitPoint;
                                double num5 = PointHelper.Distance(list10[0], list10[1], bool_0: true);
                                unitPoint18 = list10[1];
                                unitPoint19 = unitPoint;
                                unitPoint20 = list10[0];
                                unitPoint_ = unitPoint20;
                                int index4 = text.Length - 1;
                                string[] array4 = text.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                                if (array4.Length == 2)
                                {
                                    string text5 = array4[0];
                                    index4 = text5.Length - 1;
                                }
                                CommonEnums.eArc3PDirection eArc3PDirection5 = (text[index4] == '+') ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                if (eArc3PDirection5 == CommonEnums.eArc3PDirection.kCCW)
                                {
                                    unitPoint18 = list10[1];
                                    unitPoint19 = unitPoint;
                                    unitPoint20 = list10[0];
                                }
                                if (unitPoint19.IsEqual(unitPoint20))
                                {
                                    CircleParameter shapeParam6 = new(unitPoint18, num5);
                                    IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, shapeParam6);
                                    drawObject6.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                                    list2.Add(drawObject6);
                                }
                                else
                                {
                                    CurveParameter curveParameter4 = new(unitPoint18, num5, unitPoint19, unitPoint20, eArc3PDirection5);
                                    IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, CurveParameter.GetArcParameter(curveParameter4.CenterPoint, curveParameter4.Radius, curveParameter4.StartAngle, curveParameter4.EndAngle, curveParameter4.Direction));
                                    drawObject7.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                                    list2.Add(drawObject7);
                                }
                                list4.Add(int_);
                                unitPoint = unitPoint17;
                            }
                            else
                            {
                                leadPoint.LeadOutPoint = list10[0];
                                leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
                                UnitPoint unitPoint21 = list10[0];
                                IDrawObject drawObject8 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint21));
                                drawObject8.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                                list2.Add(drawObject8);
                                unitPoint = unitPoint21;
                                list4.Add(int_);
                            }
                            text = streamReader.ReadLine();
                            int_++;
                        }
                        EssiCloseShape essiCloseShape2 = new();
                        essiCloseShape2.CamShapeId = camShapeId;
                        essiCloseShape2.DrawingShapes.AddRange(list2);
                        leadPoint.DrawObjects = new List<IDrawObject>();
                        leadPoint.DrawObjects.AddRange(list2);
                        leadPoint.LiloPointOnShape = leadPoint.LeadInPoint;
                        leadPoint = essiCloseShape2.LeadInOutPoint = new MarkingShapeLeadPoint(leadPoint);
                        essiCloseShape2.OperationMode = CommonEnums.eOperationMode.Marking;
                        essiCloseShape2.EssiCommandLineNos.AddRange(list4);
                        essiCloseShape2.IsLeadInPresent = false;
                        essiCloseShape2.IsLeadOutPresent = false;
                        list_0.Add(leadPoint);
                        list.Add(essiCloseShape2);
                        list2.Clear();
                        list4.Clear();
                        camShapeId = string.Empty;
                        leadPoint = new OuterCloseShapeLeadPoint();
                    }
                    if (!text.Trim().Equals("3"))
                    {
                        continue;
                    }
                    if (ReadEssiComment(streamReader, ref text, ref int_, ref camShapeId) is { } header)
                    {
                        essiHeaderDetail_0 = header;
                        unitPoint_ = header.OriginPoint;
                        unitPoint = header.OriginPoint;
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return list;
        }

        private void method_4()
        {
        }

    }
}
