using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class MappedData
    {
        [field: CompilerGenerated]
        public string ParentCloseShapeId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CloseShapeTool MarkedCloseShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<CloseShapeTool> CrossMarkedCloseShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public MappedData()
        {
            CrossMarkedCloseShape = [];
        }
    }
}
