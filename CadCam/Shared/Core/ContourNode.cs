using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

internal class ContourNode(CloseShapeTool shape)
{
    public CloseShapeTool Shape { get; set; } = shape;

    public List<ContourNode> Children { get; set; } = [];
}
