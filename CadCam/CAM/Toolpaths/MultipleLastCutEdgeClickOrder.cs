using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class MultipleLastCutEdgeClickOrder
    {
        [CompilerGenerated]
        private List<IDrawObject> list_0;

        [CompilerGenerated]
        private List<IDrawObject> list_1;

        [CompilerGenerated]
        private List<IDrawObject> list_2;

        public List<IDrawObject> SideLastCutEdges
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public List<IDrawObject> TopLastCutEdges
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }

        public List<IDrawObject> BottomLastCutEdges
        {
            [CompilerGenerated]
            get
            {
                return list_2;
            }
            [CompilerGenerated]
            set
            {
                list_2 = value;
            }
        }

        public MultipleLastCutEdgeClickOrder()
        {
            SideLastCutEdges = new List<IDrawObject>();
            TopLastCutEdges = new List<IDrawObject>();
            BottomLastCutEdges = new List<IDrawObject>();
        }
    }
}
