using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class CloseShapeTestResult
    {
        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private List<CloseShapeTool> list_0;

        [CompilerGenerated]
        private List<IShapeParameter> list_1;

        [CompilerGenerated]
        private List<List<IShapeParameter>> list_2;

        public bool IsPassed
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public List<CloseShapeTool> CloseShapes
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

        public List<List<IShapeParameter>> SelftIntersectingObjects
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
    }
}
