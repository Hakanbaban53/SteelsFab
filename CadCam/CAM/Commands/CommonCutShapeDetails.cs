using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class CommonCutShapeDetails
    {
        [field: CompilerGenerated]
        public List<string> PositiveEdges
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<string> CollidableEdges
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CommonCutShapeDetails()
        {
            PositiveEdges = [];
            CollidableEdges = [];
        }
    }
}
