using System;

namespace SteelsCAM.CadCam.Converters
{
    internal static class PartSizeToString
    {
        internal static string Format(object value, bool brackets)
        {
            if (value is CAMShapeTool cAMShapeTool && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                if (brackets)
                {
                    return $"[{Math.Round(cAMShapeTool.BoundingBox.Width, 2).ToString()} X {Math.Round(cAMShapeTool.BoundingBox.Height, 2).ToString()}]";
                }
                return $"{Math.Round(cAMShapeTool.BoundingBox.Width, 2).ToString()} X {Math.Round(cAMShapeTool.BoundingBox.Height, 2).ToString()}";
            }
            return string.Empty;
        }

    }
}
