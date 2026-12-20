using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class MappedData
    {
        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private CloseShapeTool closeShapeTool_0;

        [CompilerGenerated]
        private List<CloseShapeTool> list_0;

        public string ParentCloseShapeId
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public CloseShapeTool MarkedCloseShape
        {
            [CompilerGenerated]
            get
            {
                return closeShapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                closeShapeTool_0 = value;
            }
        }

        public List<CloseShapeTool> CrossMarkedCloseShape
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

        public MappedData()
        {
            CrossMarkedCloseShape = new List<CloseShapeTool>();
        }
    }
}
