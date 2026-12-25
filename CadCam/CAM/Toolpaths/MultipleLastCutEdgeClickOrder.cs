using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Toolpaths
{
    internal class MultipleLastCutEdgeClickOrder
    {
        public List<IDrawObject> SideLastCutEdges { get; set; }

        public List<IDrawObject> TopLastCutEdges { get; set; }

        public List<IDrawObject> BottomLastCutEdges { get; set; }

        public MultipleLastCutEdgeClickOrder()
        {
            SideLastCutEdges = [];
            TopLastCutEdges = [];
            BottomLastCutEdges = [];
        }
    }
}
