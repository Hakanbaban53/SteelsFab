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
        public class EssiHeaderDetail
        {
            [CompilerGenerated]
            private double? nullable_0;

            [CompilerGenerated]
            private double? nullable_1;

            [CompilerGenerated]
            private string string_0;

            [CompilerGenerated]
            private string string_1;

            [CompilerGenerated]
            private double? nullable_2;

            [CompilerGenerated]
            private double? nullable_3;

            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            public double? SheetWidth
            {
                [CompilerGenerated]
                get
                {
                    return nullable_0;
                }
                [CompilerGenerated]
                set
                {
                    nullable_0 = value;
                }
            }

            public double? SheetHeight
            {
                [CompilerGenerated]
                get
                {
                    return nullable_1;
                }
                [CompilerGenerated]
                set
                {
                    nullable_1 = value;
                }
            }

            public string MaterialName
            {
                [CompilerGenerated]
                get
                {
                    return string_0;
                }
                [CompilerGenerated]
                set
                {
                    string_0 = value;
                }
            }

            public string MaterialType
            {
                [CompilerGenerated]
                get
                {
                    return string_1;
                }
                [CompilerGenerated]
                set
                {
                    string_1 = value;
                }
            }

            public double? MaterialThickness
            {
                [CompilerGenerated]
                get
                {
                    return nullable_2;
                }
                [CompilerGenerated]
                set
                {
                    nullable_2 = value;
                }
            }

            public double? CuttingOffset
            {
                [CompilerGenerated]
                get
                {
                    return nullable_3;
                }
                [CompilerGenerated]
                set
                {
                    nullable_3 = value;
                }
            }

            public UnitPoint OriginPoint
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_0;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_0 = value;
                }
            }

            public static bool TryParse(List<string> list_0, out EssiHeaderDetail essiHeaderDetail_0)
            {
                try
                {
                    essiHeaderDetail_0 = new EssiHeaderDetail();
                    if (list_0.Count > 1)
                    {
                        string string_ = list_0[1];
                        List<string> source = smethod_2("Sheet {0}X{1}", string_);
                        essiHeaderDetail_0.SheetWidth = smethod_0(source.First());
                        essiHeaderDetail_0.SheetHeight = smethod_0(source.Last());
                    }
                    if (list_0.Count > 2)
                    {
                        essiHeaderDetail_0.MaterialName = list_0[2];
                    }
                    if (list_0.Count > 3)
                    {
                        essiHeaderDetail_0.MaterialType = list_0[3];
                    }
                    if (list_0.Count > 4)
                    {
                        essiHeaderDetail_0.MaterialThickness = smethod_0(list_0[4]);
                    }
                    if (list_0.Count > 5)
                    {
                        essiHeaderDetail_0.CuttingOffset = smethod_0(list_0[5]);
                    }
                    string string_2 = list_0.FirstOrDefault((string text) => text.Contains("Origin"));
                    essiHeaderDetail_0.OriginPoint = smethod_1(string_2);
                    return true;
                }
                catch
                {
                    essiHeaderDetail_0 = null;
                }
                return false;
            }

            private static double? smethod_0(string string_2)
            {
                if (!TryReadNumber(string_2, out double result))
                {
                    return null;
                }
                return result;
            }

            private static UnitPoint smethod_1(string string_2)
            {
                if (string_2 != null && !string.IsNullOrEmpty(string_2))
                {
                    string_2 = string_2.Replace("Origin", "").Trim();
                    string[] coordinates = string_2.Split('|');
                    if (coordinates.Length == 2)
                    {
                        TryReadNumber(coordinates[0], out double x);
                        TryReadNumber(coordinates[1], out double y);
                        return new UnitPoint(x, y);
                    }
                }
                return new UnitPoint(0.0, 0.0);
            }

            private static List<string> smethod_2(string string_2, string string_3)
            {
                string pattern = "^" + Regex.Replace(string_2, "\\{[0-9]+\\}", "(.*?)") + "$";
                Regex regex = new(pattern);
                Match match = regex.Match(string_3);
                List<string> list = new();
                for (int i = 1; i < match.Groups.Count; i++)
                {
                    list.Add(match.Groups[i].Value);
                }
                return list;
            }

        }

        internal static EssiHeaderDetail ReadEssiComment(TextReader reader, ref string line, ref int lineNumber, ref string shapeId)
        {
            List<string> lines = new();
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
                EssiHeaderDetail.TryParse(lines, out EssiHeaderDetail header);
                return header;
            }

            shapeId = lines[lines.Count - 1];
            return null;
        }

        internal static bool TryReadNumber(string text, out double value)
        {
            // ESSI files can use a dot or comma for decimals, independent of the machine's locale.
            if (text != null && text.IndexOf(',') >= 0 && text.IndexOf('.') < 0)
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

        public static List<string> ReadLine(string string_3)
        {
            List<string> list = new();
            if (string_3.Length == 0)
            {
                return list;
            }
            int length = string_3.Length;
            string text = string.Empty;
            for (int i = 0; i < length; i++)
            {
                char c = string_3[i];
                if (i < length - 1)
                {
                    char c2 = string_3[i + 1];
                    if (c2 == '+' || c2 == '-')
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
            string[] array = string_3.Split(new char[1] { '#' }, StringSplitOptions.RemoveEmptyEntries);
            unitPoint_1 = UnitPoint.Empty;
            if (array.Length == 0)
            {
                return new List<UnitPoint>();
            }

            if (array.Length == 2)
            {
                List<string> list = ReadLine(array[1]);
                if (list.Count == 2)
                {
                    TryReadNumber(list[0], out double result);
                    TryReadNumber(list[1], out double result2);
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
            List<UnitPoint> list2 = new();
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
                unitPoint_0.XWhole = unitPoint_1.XWhole + result / 10.0;
                if (i != list.Count - 1)
                {
                    i++;
                    if (TryReadNumber(list[i], out result))
                    {
                        unitPoint_0.YWhole = unitPoint_1.YWhole + result / 10.0;
                        list2.Add(new UnitPoint(unitPoint_0.XWhole, unitPoint_0.YWhole));
                    }
                }
            }
            return list2;
        }
    }
}
