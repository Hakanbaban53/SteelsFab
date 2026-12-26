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
            List<LeadPoint> leadPoints = [];
            List<EssiCloseShape> list = ReadShapes(FileName, ref leadPoints, out _);
            List<IDrawObject> drawObjects = [];
            list.ForEach(essiCloseShape =>
            {
                drawObjects.AddRange(essiCloseShape.GetAllDrawingObjects());
            });
            return drawObjects;
        }

        public static bool Open(string fileName, ref CamCanvas camCanvas, ref bool isAllowAddPartsToPanel)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            try
            {
                List<LeadPoint> leadPoints = [];
                List<LeadPoint> list = [];
                List<LeadPoint> secondLeadPoints = [];
                List<LeadPoint> thirdLeadPoints = [];
                List<LeadPoint> fourthLeadPoints = [];
                ToolPath toolPath = new(camCanvas);
                List<EssiCloseShape> contours = ReadShapes(fileName, ref leadPoints, out EssiHeaderDetail? essiHeaderDetail);
                List<CAMShapeTool> camShapes = [];
                bool allowAddParts = false;
                bool grouped = contours.Count > 0 && contours[0].CamShapeId.Contains('|', StringComparison.Ordinal);
                foreach (IGrouping<string, EssiCloseShape> group in contours.GroupBy(contour => contour.CamShapeId))
                {
                    camShapes.AddRange(ProcessEssiCloseShapeToCreateCamShapes([.. group], grouped, out allowAddParts));
                }
                if (camShapes.Count == 0)
                {
                    return false;
                }

                camCanvas.DataModel.DeleteAllObject();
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
                    camCanvas.DataModel.AddObject(item);
                }
                isAllowAddPartsToPanel = allowAddParts;
                toolPath.AddRange(leadPoints);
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
                AssignImportedLeadPoints(camShapes, camCanvas, list, secondLeadPoints, thirdLeadPoints, fourthLeadPoints);
                if (essiHeaderDetail != null)
                {
                    Configuration configuration = Configuration.GetConfiguration();
                    if (essiHeaderDetail.SheetWidth.HasValue && essiHeaderDetail.SheetHeight.HasValue)
                    {
                        SheetHelper.SetCanvasSize(camCanvas, essiHeaderDetail.SheetWidth.Value, essiHeaderDetail.SheetHeight.Value);
                        camCanvas.SetSizeOfCanvas(new SizeF(essiHeaderDetail.SheetWidth.Value, essiHeaderDetail.SheetHeight.Value));
                    }
                    else
                    {
                        RectangleF fullBoundingRectangle = RectangleHelper.GetFullBoundingRectangle([.. (IEnumerable<IDrawObject>)camShapes]);
                        SheetHelper.SetCanvasSize(camCanvas, fullBoundingRectangle.Width, fullBoundingRectangle.Height);
                        camCanvas.SetSizeOfCanvas(new SizeF(fullBoundingRectangle.Width, fullBoundingRectangle.Height));
                    }
                    if (!string.IsNullOrEmpty(essiHeaderDetail.MaterialName))
                    {
                        MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.Instance;
                        Dictionary<int, string> materialMastersMaterialNames = materialMasterDataProvider.GetMaterialMastersMaterialNames();
                        if (Enumerable.Any(materialMastersMaterialNames, entry => entry.Value.Equals(essiHeaderDetail.MaterialName, StringComparison.OrdinalIgnoreCase)))
                        {
                            configuration.MaterialId = materialMastersMaterialNames.First(otherEntry => otherEntry.Value.Equals(essiHeaderDetail.MaterialName, StringComparison.OrdinalIgnoreCase)).Key;
                            if (!string.IsNullOrEmpty(essiHeaderDetail.MaterialType))
                            {
                                MaterialTypeDataProvider materialTypeDataProvider = MaterialTypeDataProvider.Instance;
                                Dictionary<int, string> materialTypeNames = materialTypeDataProvider.GetMaterialTypeNames(configuration.MaterialId);
                                if (Enumerable.Any(materialTypeNames, secondEntry => secondEntry.Value.Equals(essiHeaderDetail.MaterialType, StringComparison.OrdinalIgnoreCase)))
                                {
                                    configuration.MaterialTypeId = materialTypeNames.First(thirdEntry => thirdEntry.Value.Equals(essiHeaderDetail.MaterialType, StringComparison.OrdinalIgnoreCase)).Key;
                                    if (essiHeaderDetail.MaterialThickness.HasValue)
                                    {
                                        MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.Instance;
                                        Dictionary<int, double> materialThicknessValues = materialThicknessDataProvider.GetMaterialThicknessValues(configuration.MaterialId, configuration.MaterialTypeId);
                                        if (materialThicknessValues.ContainsValue(essiHeaderDetail.MaterialThickness.Value))
                                        {
                                            configuration.MaterialThicknessId = materialThicknessValues.First(fourthEntry => fourthEntry.Value == essiHeaderDetail.MaterialThickness.Value).Key;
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
                    camCanvas.UpdateOriginPoint(essiHeaderDetail.OriginPoint);
                }
                else
                {
                    RectangleF otherFullBoundingRectangle = RectangleHelper.GetFullBoundingRectangle([.. (IEnumerable<IDrawObject>)camShapes]);
                    SheetHelper.SetCanvasSize(camCanvas, otherFullBoundingRectangle.Width, otherFullBoundingRectangle.Height);
                    camCanvas.SetSizeOfCanvas(new SizeF(otherFullBoundingRectangle.Width, otherFullBoundingRectangle.Height));
                }
                camCanvas.ToolPath.Clear();
                camCanvas.DeselectShapes();
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException
                or InvalidOperationException or System.Data.DataException or FormatException)
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
            camCanvas.DoInvalidate();
            return true;
        }

        internal static IReadOnlyList<CAMShapeTool> ProcessEssiCloseShapeToCreateCamShapes(IReadOnlyList<EssiCloseShape> essiCloseShapes, bool grouped, out bool isGrouped)
        {
            ArgumentNullException.ThrowIfNull(essiCloseShapes);
            List<CAMShapeTool> list = [];
            isGrouped = false;
            List<CloseShapeTool> closeShapes = [];
            List<CloseShapeTool> otherCloseShapes = [];
            List<CloseShapeTool> thirdCloseShapes = [];
            List<EssiCloseShape> otherEssiCloseShapes = [];
            string empty = string.Empty;
            foreach (EssiCloseShape item in essiCloseShapes)
            {
                empty = item.CamShapeId;
                if (grouped)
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
                        camShape.Id = grouped ? empty : item.CamShapeId;
                        isGrouped = true;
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
            List<LeadPoint> leadPoints = [];
            return ReadShapes(path, ref leadPoints, out _);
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
                        string[] angleParts = next.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                        double num = 999.0;
                        double previousDAngle = 999.0;
                        double cAngle = 999.0;
                        if (array.Length > 1)
                        {
                            num = ExtractDAngleFromEssiCode(array[1]);
                            cAngle = ExtractCAngleFromEssiCode(array[1]);
                        }
                        if (angleParts.Length > 1)
                        {
                            previousDAngle = ExtractDAngleFromEssiCode(angleParts[1]);
                        }
                        List<double> intermediateAngles = [];
                        double currentAngle = num;
                        while (RoundedDifference(currentAngle, previousDAngle) > dAngleIncreaseByValue)
                        {
                            if (currentAngle > previousDAngle)
                            {
                                currentAngle = (currentAngle - dAngleIncreaseByValue).RoundToThreePrecision();
                            }
                            else if (currentAngle < previousDAngle)
                            {
                                currentAngle = (currentAngle + dAngleIncreaseByValue).RoundToThreePrecision();
                            }
                            if (currentAngle == previousDAngle)
                            {
                                break;
                            }
                            intermediateAngles.Add(currentAngle);
                        }
                        if (intermediateAngles.Count == 0)
                        {
                            flag = false;
                            continue;
                        }
                        intermediateAngles.Add(previousDAngle);
                        List<string> offsets = array.Length == 0 ? [] : ReadLine(array[0]);
                        List<string> moveValues = angleParts.Length == 0 ? [] : ReadLine(angleParts[0]);
                        if (offsets.Count < 2 || moveValues.Count < 2)
                        {
                            return [];
                        }
                        bool hasArcCenter = moveValues.Count > 2;
                        _ = double.TryParse(moveValues[0], out double totalX);
                        _ = double.TryParse(moveValues[1], out double totalY);
                        string empty = string.Empty;
                        if (hasArcCenter)
                        {
                            empty = string.Concat(moveValues.Skip(2));
                        }
                        double stepX = (totalX / intermediateAngles.Count).Round(5);
                        double stepY = (totalY / intermediateAngles.Count).Round(5);
                        List<string> splitMoves = [];
                        for (int j = 0; j < intermediateAngles.Count; j++)
                        {
                            double stepAngle = intermediateAngles[j];
                            if (j == intermediateAngles.Count - 1)
                            {
                                int lastStepIndex = intermediateAngles.Count - 1;
                                stepX = (totalX - (stepX * lastStepIndex)).Round(5);
                                stepY = (totalY - (stepY * lastStepIndex)).Round(5);
                            }
                            string xText = (stepX >= 0.0) ? ("+" + stepX) : stepX.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string yText = (stepY >= 0.0) ? ("+" + stepY) : stepY.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string cAngleText = (cAngle >= 0.0) ? ("+" + cAngle) : cAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string dAngleText = (stepAngle >= 0.0) ? ("+" + stepAngle) : stepAngle.ToString(System.Globalization.CultureInfo.CurrentCulture);
                            string move = (!hasArcCenter) ? $"{xText}{yText}#{cAngleText}{dAngleText}" : $"{xText}{yText}{empty}#{cAngleText}{dAngleText}";
                            splitMoves.Add(move);
                        }
                        list.RemoveAt(index);
                        if (flag)
                        {
                            list.InsertRange(i, splitMoves);
                            i--;
                        }
                        else
                        {
                            list.InsertRange(i + 1, splitMoves);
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
                Dictionary<int, string> zeroedLines = [];
                if (text.Trim() == "7")
                {
                    list.Add(text);
                    zeroedLines[i] = text;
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
                        zeroedLines[i] = text;
                        if (!flag)
                        {
                            flag = HasDAngle(text);
                        }
                    }
                    if (flag)
                    {
                        continue;
                    }
                    foreach (KeyValuePair<int, string> item in zeroedLines)
                    {
                        list[item.Key] = ZeroCAngle(item.Value);
                    }
                    foreach (KeyValuePair<int, string> entry in dictionary)
                    {
                        list[entry.Key] = ZeroCAngle(entry.Value);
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

        public static string GenerateFileNameWithoutDebug(string path)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
            fileNameWithoutExtension = fileNameWithoutExtension.Replace("-debug", string.Empty, StringComparison.OrdinalIgnoreCase) + Path.GetExtension(path);
            return Path.Combine(Path.GetDirectoryName(path) ?? string.Empty, fileNameWithoutExtension);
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

        public static string GetFormattedStringV1(double result, double tilt, string empty)
        {
            string arg = (result >= 0.0) ? ("+" + result) : result.ToString(System.Globalization.CultureInfo.CurrentCulture);
            string arg2 = (tilt >= 0.0) ? ("+" + tilt) : tilt.ToString(System.Globalization.CultureInfo.CurrentCulture);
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

        public static double ExtractDAngleFromEssiCode(string essiLine)
        {
            double result = 999.0;
            ArgumentNullException.ThrowIfNull(essiLine);
            int num = essiLine.LastIndexOfAny(['+', '-']);
            if (num > -1)
            {
                _ = double.TryParse(essiLine[num..], out result);
            }
            return result;
        }

        public static double ExtractCAngleFromEssiCode(string essiLine)
        {
            double result = 999.0;
            ArgumentNullException.ThrowIfNull(essiLine);
            int num = essiLine.IndexOfAny(['+', '-']);
            int lastSignIndex = essiLine.LastIndexOfAny(['+', '-']);
            if (num > -1 && lastSignIndex > -1)
            {
                int length = lastSignIndex - num;
                _ = double.TryParse(essiLine.AsSpan(num, length), out result);
            }
            return result;
        }

        private static void AssignImportedLeadPoints(List<CAMShapeTool> camShapes, CamCanvas camCanvas, List<LeadPoint> markingLeads, List<LeadPoint> openLeads, List<LeadPoint> innerLeads, List<LeadPoint> outerLeads)
        {
            camCanvas.ToolPath.Clear();
            foreach (CAMShapeTool camShape in camShapes)
            {
                if (camShape.CAMShapeParam.ClosedShapeOuterLayer is not CloseShapeTool outer)
                {
                    continue;
                }
                foreach (CloseShapeTool markingShape in camShape.CAMShapeParam.MarkingShapes)
                {
                    if (markingLeads.Count == 0)
                    {
                        break;
                    }
                    if (AddImportedLead<MarkingShapeLeadPoint>(camCanvas, camShape, markingShape, markingLeads, CommonEnums.ERotationDirection.CCW, CommonEnums.EOperationMode.Marking) is LeadPoint used)
                    {
                        _ = markingLeads.Remove(used);
                    }
                }
                foreach (CloseShapeTool openShape in camShape.CAMShapeParam.OpenShapes)
                {
                    if (openLeads.Count == 0)
                    {
                        break;
                    }
                    if (AddImportedLead<OpenShapeLeadPoint>(camCanvas, camShape, openShape, openLeads, CommonEnums.ERotationDirection.CCW, CommonEnums.EOperationMode.OpenShape) is LeadPoint used)
                    {
                        _ = openLeads.Remove(used);
                    }
                }
                foreach (CloseShapeTool innerShape in camShape.CAMShapeParam.ClosedShapeInnerObjects)
                {
                    if (innerLeads.Count == 0)
                    {
                        break;
                    }
                    if (AddImportedLead<InnerCloseShapeLeadPoint>(camCanvas, camShape, innerShape, innerLeads, CommonEnums.ERotationDirection.CCW, CommonEnums.EOperationMode.Cutting) is LeadPoint used)
                    {
                        _ = innerLeads.Remove(used);
                    }
                }
                if (outerLeads.Count == 0)
                {
                    break;
                }
                if (AddImportedLead<OuterCloseShapeLeadPoint>(camCanvas, camShape, outer, outerLeads, CommonEnums.ERotationDirection.CW, CommonEnums.EOperationMode.Cutting) is LeadPoint usedOuter)
                {
                    _ = outerLeads.Remove(usedOuter);
                }
            }
        }

        // Adds a lead point to the tool path with the geometry of the first imported lead that lies on the contour.
        private static LeadPoint? AddImportedLead<T>(CamCanvas camCanvas, CAMShapeTool camShape, CloseShapeTool original, List<LeadPoint> imported, CommonEnums.ERotationDirection direction, CommonEnums.EOperationMode mode)
            where T : LeadPoint, new()
        {
            CloseShapeTool contour = (CloseShapeTool)original.Clone();
            contour.Id = original.Id;
            contour.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(contour.CloseShapeParam.DrawingObjects);
            if (imported.FirstOrDefault(lead => contour.PointInObject(camCanvas, lead.LiloPointOnShape)) is not LeadPoint source)
            {
                return null;
            }
            camCanvas.ToolPath.Add(new T
            {
                CuttingDirection = direction,
                CamShape = camShape,
                DrawObjects = contour.CloseShapeParam.DrawingObjects,
                OriginalDrawObject = original,
                OperationMode = mode,
                LeadInArcCenterPoint = source.LeadInArcCenterPoint,
                LeadInPoint = source.LeadInPoint,
                LeadOutArcCenterPoint = source.LeadOutArcCenterPoint,
                LeadOutPoint = source.LeadOutPoint,
                LiloPointOnShape = source.LiloPointOnShape,
                LineEndPoint = source.LineEndPoint,
                LineStartPoint = source.LineStartPoint
            });
            return source;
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
                UnitPoint firstUnitPoint = new(0.0, 0.0);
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
                            List<UnitPoint> unitPoints = ReadMove(text, ref firstUnitPoint, out thirdUnitPoint);
                            if (unitPoints.Count > 0)
                            {
                                unitPoint = unitPoints.LastOrDefault();
                                leadPoint.LeadInPoint = firstUnitPoint;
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
                            List<UnitPoint> otherUnitPoints = ReadMove(text, ref firstUnitPoint, out thirdUnitPoint);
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
                                UnitPoint firstPoint = otherUnitPoints[0];
                                UnitPoint centerPoint = otherUnitPoints[1];
                                UnitPoint startPoint = otherUnitPoints[0];
                                UnitPoint endPoint = unitPoint;
                                double num = PointHelper.Distance(otherUnitPoints[0], otherUnitPoints[1], isRounded: true);
                                centerPoint = otherUnitPoints[1];
                                startPoint = unitPoint;
                                endPoint = otherUnitPoints[0];
                                firstUnitPoint = endPoint;
                                int index = text.Length - 1;
                                string[] array = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                                if (array.Length == 2)
                                {
                                    string firstPart = array[0];
                                    index = firstPart.Length - 1;
                                }
                                CommonEnums.EArc3PDirection eArc3PDirection2 = (text[index] == '+') ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                if (eArc3PDirection2 == CommonEnums.EArc3PDirection.kCCW)
                                {
                                    centerPoint = otherUnitPoints[1];
                                    startPoint = unitPoint;
                                    endPoint = otherUnitPoints[0];
                                }
                                if (unitPoint.IsEqual(firstPoint))
                                {
                                    CircleParameter shapeParam = new(centerPoint, num);
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Circle, shapeParam));
                                    eArc3PDirection = eArc3PDirection2;
                                }
                                else
                                {
                                    CurveParameter otherShapeParam = new(centerPoint, num, startPoint, endPoint, eArc3PDirection2);
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam));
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
                            List<UnitPoint> thirdUnitPoints = ReadMove(text, ref firstUnitPoint, out thirdUnitPoint);
                            if (thirdUnitPoints.Count == 2)
                            {
                                leadPoint.LeadOutPoint = thirdUnitPoints[0];
                                leadPoint.LeadOutArcCenterPoint = thirdUnitPoints[1];
                                UnitPoint nextFirstPoint = thirdUnitPoints[0];
                                UnitPoint nextCenterPoint = thirdUnitPoints[1];
                                UnitPoint otherStartPoint = thirdUnitPoints[0];
                                UnitPoint nextStartPoint = unitPoint;
                                double radius = PointHelper.Distance(thirdUnitPoints[0], thirdUnitPoints[1], isRounded: true);
                                nextCenterPoint = thirdUnitPoints[1];
                                otherStartPoint = unitPoint;
                                nextStartPoint = thirdUnitPoints[0];
                                firstUnitPoint = nextStartPoint;
                                int otherIndex = text.Length - 1;
                                string[] moveParts = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                                if (moveParts.Length == 2)
                                {
                                    string xyPart = moveParts[0];
                                    otherIndex = xyPart.Length - 1;
                                }
                                CommonEnums.EArc3PDirection eArc3PDirection3 = (text[otherIndex] == '+') ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                if (eArc3PDirection3 == CommonEnums.EArc3PDirection.kCCW)
                                {
                                    nextCenterPoint = thirdUnitPoints[1];
                                    otherStartPoint = unitPoint;
                                    nextStartPoint = thirdUnitPoints[0];
                                }
                                if (otherStartPoint.IsEqual(nextStartPoint))
                                {
                                    CircleParameter secondShapeParam = new(nextCenterPoint, radius);
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Circle, secondShapeParam));
                                    eArc3PDirection = eArc3PDirection3;
                                }
                                else
                                {
                                    CurveParameter thirdShapeParam = new(nextCenterPoint, radius, otherStartPoint, nextStartPoint, eArc3PDirection3);
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdShapeParam));
                                }
                                otherSecondUnitPoint = nextFirstPoint;
                                thirdSecondUnitPoint = unitPoint;
                                unitPoint = nextFirstPoint;
                            }
                            else if (thirdUnitPoints.Count > 0)
                            {
                                leadPoint.LeadOutPoint = thirdUnitPoints[0];
                                leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
                                UnitPoint nextEndPoint = thirdUnitPoints[0];
                                drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, nextEndPoint)));
                                otherSecondUnitPoint = nextEndPoint;
                                thirdSecondUnitPoint = unitPoint;
                                unitPoint = nextEndPoint;
                            }
                            text = streamReader.ReadLine();
                        }
                        if (text == null)
                        {
                            break;
                        }

                        bool flag = false;
                        bool isLeadOutPresent = false;
                        if (drawObjects.Count > 1)
                        {
                            flag = true;
                        }
                        if (drawObjects.Count > 2)
                        {
                            isLeadOutPresent = true;
                        }
                        IDrawObject drawObject = drawObjects.First();
                        IDrawObject otherDrawObject = drawObjects.Last();
                        if (otherUnitPoint.EqualsInPrecision4(otherSecondUnitPoint))
                        {
                            flag = false;
                            isLeadOutPresent = false;
                        }
                        if (otherUnitPoint.EqualsInPrecision4(thirdSecondUnitPoint) || otherUnitPoint.EqualsInPrecision4(secondUnitPoint))
                        {
                            flag = false;
                        }
                        if (secondUnitPoint.EqualsInPrecision4(otherSecondUnitPoint) || otherSecondUnitPoint.EqualsInPrecision4(thirdSecondUnitPoint))
                        {
                            isLeadOutPresent = false;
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
                        if (isLeadOutPresent)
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
                                    ArcParameter otherArcParameter = CurveParameter.GetArcParameter(otherCurveParameter.CenterPoint, otherCurveParameter.Radius, otherCurveParameter.StartAngle, otherCurveParameter.EndAngle, otherCurveParameter.Direction);
                                    otherDrawObjects[j] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, otherArcParameter);
                                }
                            }
                            if (flag)
                            {
                                leadPoint.LeadInObject = otherDrawObjects.First();
                            }
                            if (isLeadOutPresent)
                            {
                                leadPoint.LeadOutObject = otherDrawObjects.Last();
                            }
                        }
                        essiCloseShape.IsLeadInPresent = flag;
                        essiCloseShape.IsLeadOutPresent = isLeadOutPresent;
                        essiCloseShape.CheckForCloseShape();
                        if (drawObjects.FindIndex(secondDrawObject => secondDrawObject is CircleTool) > -1)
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
                        for (int moveIndex = 0; moveIndex < 2; moveIndex++)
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
                            List<UnitPoint> fourthUnitPoints = ReadMove(text, ref firstUnitPoint, out thirdUnitPoint);
                            if (fourthUnitPoints.Count == 0)
                            {
                                continue;
                            }
                            if (fourthUnitPoints.Count == 1)
                            {
                                leadPoint.LiloPointOnShape = fourthUnitPoints[0];
                                UnitPoint moveEnd = fourthUnitPoints[0];
                                if (!unitPoint.EqualsInPrecision(moveEnd, 0.001))
                                {
                                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, moveEnd));
                                    shape.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                    drawObjects.Add(shape);
                                }
                                unitPoint = leadPoint.LiloPointOnShape;
                                continue;
                            }
                            leadPoint.LiloPointOnShape = fourthUnitPoints[0];
                            leadPoint.LeadInArcCenterPoint = fourthUnitPoints[1];
                            UnitPoint thirdFirstPoint = fourthUnitPoints[0];
                            UnitPoint thirdCenterPoint = fourthUnitPoints[1];
                            UnitPoint thirdStartPoint = fourthUnitPoints[0];
                            UnitPoint otherEndPoint = unitPoint;
                            double circleRadius = PointHelper.Distance(fourthUnitPoints[0], fourthUnitPoints[1], isRounded: true);
                            thirdCenterPoint = fourthUnitPoints[1];
                            thirdStartPoint = unitPoint;
                            otherEndPoint = fourthUnitPoints[0];
                            firstUnitPoint = otherEndPoint;
                            int secondIndex = text.Length - 1;
                            string[] arcMoveParts = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                            if (arcMoveParts.Length == 2)
                            {
                                string arcXyPart = arcMoveParts[0];
                                secondIndex = arcXyPart.Length - 1;
                            }
                            CommonEnums.EArc3PDirection eArc3PDirection4 = (text[secondIndex] == '+') ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                            if (eArc3PDirection4 == CommonEnums.EArc3PDirection.kCCW)
                            {
                                thirdCenterPoint = fourthUnitPoints[1];
                                thirdStartPoint = unitPoint;
                                otherEndPoint = fourthUnitPoints[0];
                            }
                            if (unitPoint.IsEqual(thirdFirstPoint))
                            {
                                CircleParameter fourthShapeParam = new(thirdCenterPoint, circleRadius);
                                IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, fourthShapeParam);
                                otherShape.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                drawObjects.Add(otherShape);
                                eArc3PDirection = eArc3PDirection4;
                            }
                            else
                            {
                                CurveParameter thirdCurveParameter = new(thirdCenterPoint, circleRadius, thirdStartPoint, otherEndPoint, eArc3PDirection4);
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
                            List<UnitPoint> move = ReadMove(text, ref firstUnitPoint, out thirdUnitPoint);
                            if (move.Count == 2)
                            {
                                leadPoint.LeadOutPoint = move[0];
                                leadPoint.LeadOutArcCenterPoint = move[1];
                                UnitPoint arcEndPoint = move[0];
                                UnitPoint arcCenter = move[1];
                                UnitPoint fourthStartPoint = move[0];
                                UnitPoint arcNextStartPoint = unitPoint;
                                double arcRadius = PointHelper.Distance(move[0], move[1], isRounded: true);
                                arcCenter = move[1];
                                fourthStartPoint = unitPoint;
                                arcNextStartPoint = move[0];
                                firstUnitPoint = arcNextStartPoint;
                                int thirdIndex = text.Length - 1;
                                string[] circleMoveParts = text.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
                                if (circleMoveParts.Length == 2)
                                {
                                    string circleXyPart = circleMoveParts[0];
                                    thirdIndex = circleXyPart.Length - 1;
                                }
                                CommonEnums.EArc3PDirection eArc3PDirection5 = (text[thirdIndex] == '+') ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                if (eArc3PDirection5 == CommonEnums.EArc3PDirection.kCCW)
                                {
                                    arcCenter = move[1];
                                    fourthStartPoint = unitPoint;
                                    arcNextStartPoint = move[0];
                                }
                                if (fourthStartPoint.IsEqual(arcNextStartPoint))
                                {
                                    CircleParameter fifthShapeParam = new(arcCenter, arcRadius);
                                    IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Circle, fifthShapeParam);
                                    fourthShape.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                    drawObjects.Add(fourthShape);
                                }
                                else
                                {
                                    CurveParameter fourthCurveParameter = new(arcCenter, arcRadius, fourthStartPoint, arcNextStartPoint, eArc3PDirection5);
                                    IDrawObject thirdDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, CurveParameter.GetArcParameter(fourthCurveParameter.CenterPoint, fourthCurveParameter.Radius, fourthCurveParameter.StartAngle, fourthCurveParameter.EndAngle, fourthCurveParameter.Direction));
                                    thirdDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                    drawObjects.Add(thirdDrawObject);
                                }
                                unitPoint = arcEndPoint;
                            }
                            else if (move.Count > 0)
                            {
                                leadPoint.LeadOutPoint = move[0];
                                leadPoint.LeadOutArcCenterPoint = new UnitPoint(0.0, 0.0);
                                UnitPoint circleEndPoint = move[0];
                                IDrawObject fourthDrawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, circleEndPoint));
                                fourthDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                                drawObjects.Add(fourthDrawObject);
                                unitPoint = circleEndPoint;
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
                        EssiCloseShape otherEssiCloseShape = new()
                        {
                            CamShapeId = camShapeId,
                            LeadInOutPoint = leadPoint,
                            OperationMode = CommonEnums.EOperationMode.Marking
                        };
                        otherEssiCloseShape.DrawingShapes.AddRange(drawObjects);
                        leadPoints.Add(leadPoint);
                        list.Add(otherEssiCloseShape);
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
                        firstUnitPoint = header.OriginPoint;
                        unitPoint = header.OriginPoint;
                    }
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException
                or InvalidOperationException or FormatException)
            {
                ExceptionHelper.LogError(exception);
            }
            return list;
        }

    }
}
