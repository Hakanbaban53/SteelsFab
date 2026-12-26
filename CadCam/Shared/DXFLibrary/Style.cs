using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Style : TableEntry
    {
        private static readonly int[] SupportedGroupCodes = [2, 3, 4, 40, 41, 42, 50, 70, 71];

        public Style(string styleName, bool isShapeFile, double textHeight, double widthFactor, double obliqueAngle, bool isBackward, bool isUpsideDown, string fontFile)
            : base(CommonEnums.EDXFSections.STYLE.ToString())
        {
            AcceptedGroupCodes.UnionWith(SupportedGroupCodes);
            AddData(2, styleName);
            AddData(3, fontFile);
            AddData(40, textHeight);
            AddData(41, widthFactor);
            AddData(42, textHeight);
            AddData(50, obliqueAngle);
            short num = 0;
            if (isShapeFile)
            {
                num++;
            }
            AddData(70, num);
            short generationFlags = 0;
            if (isBackward)
            {
                generationFlags += 2;
            }
            if (isUpsideDown)
            {
                generationFlags += 4;
            }
            AddData(71, generationFlags);
        }
    }
}
