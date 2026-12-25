using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class ContourNode(CloseShapeTool closeShapeTool_1)
{
    [field: CompilerGenerated]
    public CloseShapeTool CloseShapeTool_0
    {
        [CompilerGenerated]
        get; [CompilerGenerated]
        set;
    } = closeShapeTool_1;

    [field: CompilerGenerated]
    public List<ContourNode> List_0
    {
        [CompilerGenerated]
        get; [CompilerGenerated]
        set;
    } = [];
}
