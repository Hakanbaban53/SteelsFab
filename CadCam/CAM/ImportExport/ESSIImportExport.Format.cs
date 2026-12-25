using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SteelsFab.Data;

namespace SteelsFab.CadCam.CAM.ImportExport
{
    internal partial class ESSIImportExport
    {
        internal static EssiHeaderDetail? ReadEssiComment(TextReader reader, ref string? line, ref int lineNumber, ref string shapeId)
        {
            List<string> lines = [];
            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;
                if (line.Trim() == "4")
                {
                    break;
                }
                lines.Add(line);
            }

            if (line == null || lines.Count == 0)
            {
                return null;
            }

            // The sheet-dimensions line identifies a job header from earlier releases.
            bool isJobHeader = lines[0].StartsWith(ProductIdentity.Name + " V", StringComparison.Ordinal)
                // Programs written while the product was called SteelsCAM name it this way.
                || lines[0].StartsWith("Steel's CAM V", StringComparison.Ordinal)
                || (lines.Count > 1 && lines[1].StartsWith("Sheet ", StringComparison.Ordinal));
            if (isJobHeader)
            {
                return EssiHeaderDetail.Parse(lines);
            }

            shapeId = lines[^1];
            return null;
        }

        internal static bool TryReadNumber(string? text, out double value)
        {
            // ESSI files can use a dot or comma for decimals, independent of the machine's locale.
            if (text != null && text.Contains(',', StringComparison.Ordinal) && text.IndexOf('.', StringComparison.Ordinal) < 0)
            {
                text = text.Replace(',', '.');
            }

            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && !double.IsNaN(value) && !double.IsInfinity(value))
            {
                return true;
            }

            value = 0;
            return false;
        }

        internal static List<string> ReadLine(string string3)
        {
            List<string> list = [];
            ArgumentNullException.ThrowIfNull(string3);
            if (string3.Length == 0)
            {
                return list;
            }
            int length = string3.Length;
            string text = string.Empty;
            for (int i = 0; i < length; i++)
            {
                char c = string3[i];
                if (i < length - 1)
                {
                    char c2 = string3[i + 1];
                    if (c2 is '+' or '-')
                    {
                        if (!string.IsNullOrEmpty(text))
                        {
                            text += c;
                            list.Add(text);
                            text = string.Empty;
                        }
                        continue;
                    }
                }
                text += c;
            }
            if (!string.IsNullOrEmpty(text))
            {
                list.Add(text);
            }
            return list;
        }

        internal static List<UnitPoint> ReadMove(string string_3, ref UnitPoint firstUnitPoint, out UnitPoint unitPoint)
        {
            UnitPoint secondUnitPoint = new(firstUnitPoint.XWhole, firstUnitPoint.YWhole);
            string[] array = string_3.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
            unitPoint = UnitPoint.Empty;
            if (array.Length == 0)
            {
                return [];
            }

            if (array.Length == 2)
            {
                List<string> list = ReadLine(array[1]);
                if (list.Count == 2)
                {
                    _ = TryReadNumber(list[0], out double result);
                    _ = TryReadNumber(list[1], out double result2);
                    unitPoint = new UnitPoint(result, result2);
                }
            }
            List<UnitPoint> unitPoints = ReadOffsets(ref firstUnitPoint, secondUnitPoint, array[0]);
            if (unitPoints.Count > 0)
            {
                firstUnitPoint = unitPoints[0];
            }
            return unitPoints;
        }

        private static List<UnitPoint> ReadOffsets(ref UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, string string_3)
        {
            List<string> list = ReadLine(string_3);
            List<UnitPoint> unitPoints = [];
            if (list.Count < 2)
            {
                return unitPoints;
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (!TryReadNumber(list[i], out double result))
                {
                    continue;
                }
                firstUnitPoint.XWhole = secondUnitPoint.XWhole + (result / 10.0);
                if (i != list.Count - 1)
                {
                    i++;
                    if (TryReadNumber(list[i], out result))
                    {
                        firstUnitPoint.YWhole = secondUnitPoint.YWhole + (result / 10.0);
                        unitPoints.Add(new UnitPoint(firstUnitPoint.XWhole, firstUnitPoint.YWhole));
                    }
                }
            }
            return unitPoints;
        }
    }
}
