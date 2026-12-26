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
            List<EssiCloseShape> list = ReadShapes(FileName, ref list_, out _);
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
                List<EssiCloseShape> contours = ReadShapes(fileName, ref list_, out EssiHeaderDetail? essiHeaderDetail);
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
                AssignImportedLeadPoints(ref camShapes, ref wpfcamCanvas0, list, secondLeadPoints, thirdLeadPoints, fourthLeadPoints);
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
            return ReadShapes(path, ref list_, out _);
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
                        while (RoundedDifference(num4, num2) > dAngleIncreaseByValue)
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
                        list.Add(ReformatMove(text));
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
                            flag = HasDAngle(text);
                        }
                    }
                    if (flag)
                    {
                        continue;
                    }
                    foreach (KeyValuePair<int, string> item in dictionary2)
                    {
                        list[item.Key] = ZeroCAngle(item.Value);
                    }
                    foreach (KeyValuePair<int, string> item2 in dictionary)
                    {
                        list[item2.Key] = ZeroCAngle(item2.Value);
                    }
                }
                else
                {
                    list.Add(text);
                }
            }
            return list;
        }

        private static string ZeroCAngle(string line)
        {
            string[] parts = line.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
            {
                return line;
            }
            string move = parts[0];
            string angles = parts[1];
            List<string> values = ReadLine(angles);
            if (values.Count != 2)
            {
                return line;
            }
            values[0] = "+0";
            return $"{move}#{values[0]}{values[1]}";
        }

        private static bool HasDAngle(string line)
        {
            string[] parts = line.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2)
            {
                return false;
            }
            string angles = (parts.Length > 1) ? parts[1] : string.Empty;
            List<string> values = ReadLine(angles);
            if (values.Count != 2)
            {
                return false;
            }
            _ = double.TryParse(values.Last(), out double angle);
            return angle != 0.0;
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
            List<string> result = [];
            Configuration configuration = Configuration.GetConfiguration();
            double segmentLength = configuration.PipeSegmentLength * 10.0;
            int selectedEssiFileMethodType = configuration.SelectedEssiFileMethodType;
            double previousDAngle = double.NaN;
            ArgumentNullException.ThrowIfNull(resolvedLines);
            for (int i = 0; i < resolvedLines.Count; i++)
            {
                string line = resolvedLines[i];
                if (line.Trim() == "3")
                {
                    previousDAngle = double.NaN;
                    result.Add(line);
                    while (line.Trim() != "4")
                    {
                        i++;
                        if (i >= resolvedLines.Count)
                        {
                            break;
                        }
                        line = resolvedLines[i];
                        result.Add(line);
                    }
                    continue;
                }
                if (line.Trim() == "5")
                {
                    previousDAngle = double.NaN;
                    result.Add(line);
                    while (line.Trim() != "6")
                    {
                        i++;
                        if (i >= resolvedLines.Count)
                        {
                            break;
                        }
                        line = resolvedLines[i];
                        result.Add(ReformatMove(line));
                    }
                    continue;
                }
                string[] parts = line.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                List<string> move = ReadLine(parts[0]);
                bool isNotMove = move.Count != 2;
                string angles = (parts.Length > 1) ? parts[1] : string.Empty;
                if (!isNotMove && !string.IsNullOrEmpty(angles))
                {
                    List<string> angleValues = ReadLine(angles);
                    _ = double.TryParse(angleValues[1], out double dAngle);
                    bool sameAngle = false;
                    if (configuration.MergeLinesHavingSameDAngle)
                    {
                        sameAngle = double.IsNaN(previousDAngle) || previousDAngle == dAngle;
                    }
                    _ = double.TryParse(move[0], out double x);
                    _ = double.TryParse(move[1], out double y);
                    double length = PointHelper.Distance(0.0, 0.0, x, y);
                    if (!sameAngle && length > segmentLength)
                    {
                        List<string> segments = SplitLongLine(x, y, length, segmentLength, angles, selectedEssiFileMethodType);
                        result.AddRange(segments);
                    }
                    else
                    {
                        result.Add(SReadMove(x, y, angles));
                    }
                    previousDAngle = dAngle;
                }
                else
                {
                    result.Add(line);
                }
            }
            return result;
        }

        private static string ReformatMove(string line)
        {
            string[] parts = line.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
            List<string> move = ReadLine(parts[0]);
            bool isNotMove = move.Count != 2;
            string angles = (parts.Length > 1) ? parts[1] : string.Empty;
            if (isNotMove)
            {
                return line;
            }
            _ = double.TryParse(move[0], out double x);
            _ = double.TryParse(move[1], out double y);
            return SReadMove(x, y, angles);
        }

        private static string FormatNumber(double value)
        {
            return $"{value:0.###}";
        }

        private static string SReadMove(double x, double y, string angles)
        {
            string xText = (x >= 0.0) ? ("+" + FormatNumber(x)) : FormatNumber(x);
            string yText = (y >= 0.0) ? ("+" + FormatNumber(y)) : FormatNumber(y);
            return string.IsNullOrEmpty(angles.Trim()) ? $"{xText}{yText}" : $"{xText}{yText}#{angles}";
        }

        public static string GetFormattedStringV1(double result, double double1, string empty)
        {
            string arg = (result >= 0.0) ? ("+" + result) : result.ToString(System.Globalization.CultureInfo.CurrentCulture);
            string arg2 = (double1 >= 0.0) ? ("+" + double1) : double1.ToString(System.Globalization.CultureInfo.CurrentCulture);
            ArgumentNullException.ThrowIfNull(empty);
            return string.IsNullOrEmpty(empty.Trim()) ? $"{arg}{arg2}" : $"{arg}{arg2}#{empty}";
        }

        private static List<string> SplitLongLine(double x, double y, double length, double segmentLength, string angles, int selectedEssiFileMethodType)
        {
            List<string> result = [];
            if (selectedEssiFileMethodType == 1)
            {
                int wholeCount = (int)(length / segmentLength);
                int count = (length % segmentLength == 0.0) ? wholeCount : (wholeCount + 1);
                double stepX = x / count;
                double stepY = y / count;
                string move = SReadMove(stepX, stepY, angles);
                for (int i = 0; i < count; i++)
                {
                    result.Add(move);
                }
            }
            else
            {
                List<UnitPoint> steps = GetSegmentMoves(x, y, length, segmentLength);
                foreach (UnitPoint step in steps)
                {
                    double stepX = step.XWhole.RoundToSystemPrecision();
                    double stepY = step.YWhole.RoundToSystemPrecision();
                    string move = SReadMove(stepX, stepY, angles);
                    result.Add(move);
                }
            }
            return result;
        }

        private static List<UnitPoint> GetSegmentMoves(double x, double y, double length, double segmentLength)
        {
            UnitPoint current = new(0.0, 0.0);
            UnitPoint target = new(x, y);
            double angle = LineHelper.LineAngleR(current, target, 0.0);
            List<UnitPoint> steps = [];
            double remaining = length;
            if (segmentLength >= length)
            {
                List<UnitPoint> single = [target];
                return single;
            }
            while (remaining > segmentLength)
            {
                UnitPoint next = HitUtil.LineEndpointFloatingNoRoundOff(current.XWhole, current.YWhole, angle, segmentLength);
                UnitPoint step = next - current;
                steps.Add(step);
                current = next;
                remaining = PointHelper.Distance(current, target);
                if (!(remaining - segmentLength >= segmentLength))
                {
                    UnitPoint rest = target - current;
                    steps.Add(rest);
                    break;
                }
            }
            return steps;
        }

        private static double RoundedDifference(double first, double second)
        {
            return Math.Abs(first - second).RoundToThreePrecision();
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

        private static LeadPoint? FindLeadPointOn(CamCanvas camCanvas, CloseShapeTool closeShape, List<LeadPoint> leadPoints)
        {
            LeadPoint? result = null;
            foreach (LeadPoint leadPoint in leadPoints)
            {
                if (closeShape.PointInObject(camCanvas, leadPoint.LiloPointOnShape))
                {
                    result = leadPoint;
                    break;
                }
            }
            return result;
        }

        private static void AssignImportedLeadPoints(ref List<CAMShapeTool> camShapes, ref CamCanvas camCanvas, List<LeadPoint> markingLeads, List<LeadPoint> openLeads, List<LeadPoint> innerLeads, List<LeadPoint> outerLeads)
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
                    if (markingLeads == null || markingLeads.Count == 0)
                    {
                        break;
                    }
                    CloseShapeTool closeShapeTool = (CloseShapeTool)markingShape.Clone();
                    closeShapeTool.Id = markingShape.Id;
                    closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
                    if (markingLeads.FirstOrDefault() is { } firstLead)
                    {
                        LeadPoint? leadPoint = null;
                        leadPoint = (!closeShapeTool.PointInObject(camCanvas, firstLead.LiloPointOnShape)) ? FindLeadPointOn(camCanvas, closeShapeTool, markingLeads) : firstLead;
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
                            _ = markingLeads.Remove(leadPoint);
                        }
                    }
                }
                foreach (CloseShapeTool openShape in cAMShapeTool.CAMShapeParam.OpenShapes)
                {
                    if (openLeads == null || openLeads.Count == 0)
                    {
                        break;
                    }
                    CloseShapeTool closeShape = (CloseShapeTool)openShape.Clone();
                    closeShape.Id = openShape.Id;
                    closeShape.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShape.CloseShapeParam.DrawingObjects);
                    if (openLeads.FirstOrDefault() is { } firstLead)
                    {
                        LeadPoint? otherLeadPoint = null;
                        otherLeadPoint = (!closeShape.PointInObject(camCanvas, firstLead.LiloPointOnShape)) ? FindLeadPointOn(camCanvas, closeShape, openLeads) : firstLead;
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
                            _ = openLeads.Remove(otherLeadPoint);
                        }
                    }
                }
                foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    if (innerLeads == null || innerLeads.Count == 0)
                    {
                        break;
                    }
                    CloseShapeTool otherCloseShape = (CloseShapeTool)closedShapeInnerObject.Clone();
                    otherCloseShape.Id = closedShapeInnerObject.Id;
                    otherCloseShape.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(otherCloseShape.CloseShapeParam.DrawingObjects);
                    if (innerLeads.FirstOrDefault() is { } firstLead)
                    {
                        LeadPoint? thirdLeadPoint = null;
                        thirdLeadPoint = (!otherCloseShape.PointInObject(camCanvas, firstLead.LiloPointOnShape)) ? FindLeadPointOn(camCanvas, otherCloseShape, innerLeads) : firstLead;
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
                            _ = innerLeads.Remove(innerCloseShapeLeadPoint2);
                        }
                    }
                }
                if (outerLeads == null || outerLeads.Count == 0)
                {
                    break;
                }
                CloseShapeTool thirdCloseShape = (CloseShapeTool)cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
                thirdCloseShape.Id = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id;
                thirdCloseShape.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(thirdCloseShape.CloseShapeParam.DrawingObjects);
                if (outerLeads.FirstOrDefault() is { } firstOuterLead)
                {
                    LeadPoint? fourthLeadPoint = (!thirdCloseShape.PointInObject(camCanvas, firstOuterLead.LiloPointOnShape)) ? FindLeadPointOn(camCanvas, thirdCloseShape, outerLeads) : firstOuterLead;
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
                        _ = outerLeads.Remove(fourthLeadPoint);
                    }
                }
            }
        }

        private static List<EssiCloseShape> ReadShapes(string fileName, ref List<LeadPoint> leadPoints, out EssiHeaderDetail? essiHeaderDetail)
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
