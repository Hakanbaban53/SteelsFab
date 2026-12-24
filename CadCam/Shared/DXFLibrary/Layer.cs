using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ImportExport;
using System;
using System.Globalization;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class Layer : TableEntry
    {
        private static readonly int[] SupportedGroupCodes = [2, 70, 62, 6, 290, 370, 390];

        public const string DefaultLayer = "0";

        internal bool IsOff => FindGroup(62).Value is short color && color < 0;
        internal bool IsFrozen => FindGroup(70).Value is short flags && (flags & 1) != 0;

        internal string? Linetype => FindGroup(6).Value as string;

        internal DxfColor Color { get; private set; } = new(DxfColor.DefaultIndex);

        internal bool IsLocked => FindGroup(70).Value is short flags && (flags & 4) != 0;

        public Layer(string string2, short short0, string string3)
            : base(CommonEnums.EDXFSections.LAYER.ToString())
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddReplace(70, (short)0);
            AddReplace(2, string2);
            AddReplace(62, short0);
            AddReplace(6, string3);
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
                string value = reader.ReadNextLine();
                switch (reader.ReadCurrentLine())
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
                    default:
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
