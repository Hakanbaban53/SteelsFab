using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace SteelsCAM.CadCam.CAM.ImportExport
{
    internal sealed partial class EssiHeaderDetail
    {
        [GeneratedRegex(@"^Sheet (.*?)X(.*?)$")]
        private static partial Regex SheetDimensions();

        public double? SheetWidth { get; private init; }
        public double? SheetHeight { get; private init; }
        public string? MaterialName { get; private init; }
        public string? MaterialType { get; private init; }
        public double? MaterialThickness { get; private init; }
        public double? CuttingOffset { get; private init; }
        public UnitPoint OriginPoint { get; private init; }

        internal static EssiHeaderDetail? Parse(IReadOnlyList<string> lines)
        {
            double? width = null;
            double? height = null;
            if (lines.Count > 1)
            {
                Match dimensions = SheetDimensions().Match(lines[1]);
                if (!dimensions.Success)
                {
                    return null;
                }

                width = ReadNumber(dimensions.Groups[1].Value);
                height = ReadNumber(dimensions.Groups[2].Value);
            }

            return new EssiHeaderDetail
            {
                SheetWidth = width,
                SheetHeight = height,
                MaterialName = lines.Count > 2 ? lines[2] : null,
                MaterialType = lines.Count > 3 ? lines[3] : null,
                MaterialThickness = lines.Count > 4 ? ReadNumber(lines[4]) : null,
                CuttingOffset = lines.Count > 5 ? ReadNumber(lines[5]) : null,
                OriginPoint = ReadOrigin(lines.FirstOrDefault(line => line.Contains("Origin", StringComparison.Ordinal)))
            };
        }

        private static double? ReadNumber(string text)
        {
            return ESSIImportExport.TryReadNumber(text, out double value) ? value : null;
        }

        private static UnitPoint ReadOrigin(string? text)
        {
            string[]? coordinates = text?.Replace("Origin", "", StringComparison.Ordinal).Trim().Split('|');
            if (coordinates is [string xText, string yText])
            {
                _ = ESSIImportExport.TryReadNumber(xText, out double x);
                _ = ESSIImportExport.TryReadNumber(yText, out double y);
                return new UnitPoint(x, y);
            }

            return new UnitPoint(0, 0);
        }
    }
}
