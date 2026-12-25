using SteelsFab.CadCam.CAM.Parts;
using System;

namespace SteelsFab.CadCam.Shared.Converters
{
    internal static class PartSizeToString
    {
        internal static string Format(object? value, bool brackets)
        {
            return value is CAMShapeTool cAMShapeTool && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null
                ? brackets
                    ? $"[{Math.Round(cAMShapeTool.BoundingBox.Width, 2)} X {Math.Round(cAMShapeTool.BoundingBox.Height, 2)}]"
                    : $"{Math.Round(cAMShapeTool.BoundingBox.Width, 2)} X {Math.Round(cAMShapeTool.BoundingBox.Height, 2)}"
                : string.Empty;
        }

    }
}
