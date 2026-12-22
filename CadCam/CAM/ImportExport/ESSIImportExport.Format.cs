using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam
{
    public partial class ESSIImportExport
    {
        [GeneratedRegex(@"\{[0-9]+\}")]
        private static partial Regex LineNumberPlaceholder();

        public class EssiHeaderDetail
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [field: CompilerGenerated]
            public double? SheetWidth
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double? SheetHeight
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public string MaterialName
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public string MaterialType
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double? MaterialThickness
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double? CuttingOffset
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public UnitPoint OriginPoint
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
            }

            public static bool TryParse(IReadOnlyList<string> list0, out EssiHeaderDetail essiHeaderDetail0)
            {
                try
                {
                    essiHeaderDetail0 = new EssiHeaderDetail();
                    ArgumentNullException.ThrowIfNull(list0);
                    if (list0.Count > 1)
                    {
                        string string_ = list0[1];
                        List<string> source = Smethod2("Sheet {0}X{1}", string_);
                        essiHeaderDetail0.SheetWidth = Smethod0(source.First());
                        essiHeaderDetail0.SheetHeight = Smethod0(source.Last());
                    }
                    if (list0.Count > 2)
                    {
                        essiHeaderDetail0.MaterialName = list0[2];
                    }
                    if (list0.Count > 3)
                    {
                        essiHeaderDetail0.MaterialType = list0[3];
                    }
                    if (list0.Count > 4)
                    {
                        essiHeaderDetail0.MaterialThickness = Smethod0(list0[4]);
                    }
                    if (list0.Count > 5)
                    {
                        essiHeaderDetail0.CuttingOffset = Smethod0(list0[5]);
                    }
                    string? string_2 = list0.FirstOrDefault(text => text.Contains("Origin", StringComparison.Ordinal));
                    essiHeaderDetail0.OriginPoint = Smethod1(string_2);
                    return true;
                }
                catch
                {
                    essiHeaderDetail0 = null;
                }
                return false;
            }

            private static double? Smethod0(string string_2)
            {
                return !TryReadNumber(string_2, out double result) ? null : result;
            }

            private static UnitPoint Smethod1(string string_2)
            {
                if (string_2 != null && !string.IsNullOrEmpty(string_2))
                {
                    string_2 = string_2.Replace("Origin", "", StringComparison.Ordinal).Trim();
                    string[] coordinates = string_2.Split('|');
                    if (coordinates.Length == 2)
                    {
                        _ = TryReadNumber(coordinates[0], out double x);
                        _ = TryReadNumber(coordinates[1], out double y);
                        return new UnitPoint(x, y);
                    }
                }
                return new UnitPoint(0.0, 0.0);
            }

            private static List<string> Smethod2(string string_2, string string_3)
            {
                string pattern = "^" + LineNumberPlaceholder().Replace(string_2, "(.*?)") + "$";
                Regex regex = new(pattern);
                Match match = regex.Match(string_3);
                List<string> list = [];
                for (int i = 1; i < match.Groups.Count; i++)
                {
                    list.Add(match.Groups[i].Value);
                }
                return list;
            }

        }

        internal static EssiHeaderDetail? ReadEssiComment(TextReader reader, ref string line, ref int lineNumber, ref string shapeId)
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

            if (lines.Count == 0)
            {
                return null;
            }

            // The sheet-dimensions line identifies a job header from earlier releases.
            bool isJobHeader = lines[0].StartsWith(ProductIdentity.Name + " V", StringComparison.Ordinal)
                || (lines.Count > 1 && lines[1].StartsWith("Sheet ", StringComparison.Ordinal));
            if (isJobHeader)
            {
                _ = EssiHeaderDetail.TryParse(lines, out EssiHeaderDetail header);
                return header;
            }

            shapeId = lines[^1];
            return null;
        }

        internal static bool TryReadNumber(string text, out double value)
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

        public static List<string> ReadLine(string string3)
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

        internal static List<UnitPoint> ReadMove(string string_3, ref UnitPoint unitPoint_0, out UnitPoint unitPoint_1)
        {
            UnitPoint unitPoint_2 = new(unitPoint_0.XWhole, unitPoint_0.YWhole);
            string[] array = string_3.Split(['#'], StringSplitOptions.RemoveEmptyEntries);
            unitPoint_1 = UnitPoint.Empty;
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
                    unitPoint_1 = new UnitPoint(result, result2);
                }
            }
            List<UnitPoint> list2 = ReadOffsets(ref unitPoint_0, unitPoint_2, array[0]);
            if (list2.Count > 0)
            {
                unitPoint_0 = list2[0];
            }
            return list2;
        }

        private static List<UnitPoint> ReadOffsets(ref UnitPoint unitPoint_0, UnitPoint unitPoint_1, string string_3)
        {
            List<string> list = ReadLine(string_3);
            List<UnitPoint> list2 = [];
            if (list.Count < 2)
            {
                return list2;
            }
            for (int i = 0; i < list.Count; i++)
            {
                if (!TryReadNumber(list[i], out double result))
                {
                    continue;
                }
                unitPoint_0.XWhole = unitPoint_1.XWhole + (result / 10.0);
                if (i != list.Count - 1)
                {
                    i++;
                    if (TryReadNumber(list[i], out result))
                    {
                        unitPoint_0.YWhole = unitPoint_1.YWhole + (result / 10.0);
                        list2.Add(new UnitPoint(unitPoint_0.XWhole, unitPoint_0.YWhole));
                    }
                }
            }
            return list2;
        }
    }
}
