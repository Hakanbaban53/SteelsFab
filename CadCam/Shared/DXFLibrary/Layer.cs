using System;
using System.Globalization;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Layer : TableEntry
    {
        public const string DefaultLayer = "0";

        internal bool IsOff => method_10(62).data is short color && color < 0;
        internal bool IsFrozen => method_10(70).data is short flags && (flags & 1) != 0;

        internal string Linetype => method_10(6).data as string;

        internal DxfColor Color { get; private set; } = new(DxfColor.DefaultIndex);

        internal bool IsLocked => method_10(70).data is short flags && (flags & 4) != 0;

        public Layer(string string_2, short short_0, string string_3)
            : base(CommonEnums.eDXFSections.LAYER.ToString())
        {
            dataAcceptanceList.AddRange(new int[7] { 2, 70, 62, 6, 290, 370, 390 });
            AddReplace(70, (short)0);
            AddReplace(2, string_2);
            AddReplace(62, short_0);
            AddReplace(6, string_3);
        }

        internal static Layer ReadLayer(Reader reader)
        {
            string name = DefaultLayer;
            string lineType = string.Empty;
            short color = DxfColor.DefaultIndex, flags = 0;
            int? trueColor = null;
            while (!reader.IsStartElement())
            {
                reader.ThrowExceptionIfEOFBeforeExpected();
                string value = reader.NextLineString;
                switch (reader.CurrentLineString)
                {
                    case "2": name = value.Trim(); break;
                    case "6": lineType = value.Trim(); break;
                    case "62": color = short.Parse(value, CultureInfo.InvariantCulture); break;
                    case "70": flags = short.Parse(value, CultureInfo.InvariantCulture); break;
                    case "420":
                        if (Reader.TryReadTrueColor(value, out int rgb))
                        {
                            trueColor = rgb;
                        }

                        break;
                }
                reader.IncreaseCurrentLineNumberBy2();
            }
            int index = Math.Abs((int)color);
            Layer layer = new(name, color, lineType)
            {
                Color = new DxfColor(index is > 0 and < DxfColor.ByLayer ? (short)index : DxfColor.DefaultIndex, trueColor)
            };
            layer.AddReplace(70, flags);
            return layer;
        }
    }
}
