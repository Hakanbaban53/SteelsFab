using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

internal class ContourNode(CloseShapeTool closeShapeTool_1)
{
    public CloseShapeTool CloseShapeTool_0 { get; set; } = closeShapeTool_1;

    public List<ContourNode> List_0 { get; set; } = [];
}
