using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CommonCutShapeDetails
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
