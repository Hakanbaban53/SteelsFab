using System;

namespace SteelsCAM.CadCam.Converters
{
    internal static class PartSizeToString
    {
        internal static string Format(object value, bool brackets)
        {
            if (value is CAMShapeTool cAMShapeTool && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                return brackets
                    ? $"[{Math.Round(cAMShapeTool.BoundingBox.Width, 2)} X {Math.Round(cAMShapeTool.BoundingBox.Height, 2)}]"
                    : $"{Math.Round(cAMShapeTool.BoundingBox.Width, 2)} X {Math.Round(cAMShapeTool.BoundingBox.Height, 2)}";
            }
            return string.Empty;
        }

    }
}
