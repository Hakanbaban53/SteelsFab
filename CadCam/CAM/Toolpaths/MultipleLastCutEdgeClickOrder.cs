using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    internal class MultipleLastCutEdgeClickOrder
    {
        [field: CompilerGenerated]
        public List<IDrawObject> SideLastCutEdges
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<IDrawObject> TopLastCutEdges
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<IDrawObject> BottomLastCutEdges
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public MultipleLastCutEdgeClickOrder()
        {
            SideLastCutEdges = [];
            TopLastCutEdges = [];
            BottomLastCutEdges = [];
        }
    }
}
