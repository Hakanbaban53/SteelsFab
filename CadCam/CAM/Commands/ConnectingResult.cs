using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class ConnectingResult
    {
        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private List<IDrawObject> list_0;

        public bool IsClickedOnSPorEP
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

        public int ObjectIndex
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public List<IDrawObject> OuterCloseShapeDrawObjects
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

        public bool IsGeneratedObject
        {
            get
            {
                if (!ObjectIndex.Equals(-1))
                {
                    return OuterCloseShapeDrawObjects[ObjectIndex].ShapeParam.IsGenerated;
                }
                return false;
            }
        }

        public ConnectingResult()
        {
            OuterCloseShapeDrawObjects = new List<IDrawObject>();
        }
    }
}
