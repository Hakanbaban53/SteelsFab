using SteelsCAM.CadCam.Shared.ImportExport;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal sealed class LineType(string name, DxfLinePattern? pattern) : TableEntry("LTYPE")
    {
        internal string PatternName { get; } = name;
        internal DxfLinePattern? Pattern { get; } = pattern;

        internal static LineType ReadLineType(Reader reader)
        {
            string name = string.Empty;
            List<double> segments = [];
            int? count = null;
            bool supported = true;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
                {
                    case "2":
                        name = value.Trim();
                        break;
                    case "73":
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int declared))
                        {
                            count = declared;
                        }
                        else
                        {
                            supported = false;
                        }

                        break;
                    case "49":
                        if (Reader.TryReadDouble(value, out double length) && double.IsFinite(length))
                        {
                            segments.Add(length);
                        }
                        else
                        {
                            supported = false;
                        }

                        break;
                    case "74":
                        supported &= int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int flags) && flags == 0;
                        break;
                    default:
                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            supported &= count == segments.Count && (segments.Count == 0 ||
                (segments.Exists(length => length >= 0) && segments.Sum(double.Abs) is > 0 and < double.PositiveInfinity));
            return new LineType(name, supported ? new DxfLinePattern(name, [.. segments]) : null);
        }
    }
}
