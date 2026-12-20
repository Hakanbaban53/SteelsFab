using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class CommonCutShapeDetails
    {
        [CompilerGenerated]
        private List<string> list_0;

        [CompilerGenerated]
        private List<string> list_1;

        public List<string> PositiveEdges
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

        public List<string> CollidableEdges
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

        public CommonCutShapeDetails()
        {
            PositiveEdges = new List<string>();
            CollidableEdges = new List<string>();
        }
    }
}
