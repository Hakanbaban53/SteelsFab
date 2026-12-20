using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class PartConnectionEventArgs : EventArgs
    {
        private List<CAMShapeTool> list_0 = new();

        private List<LineTool> list_1 = new();

        private List<object> list_2 = new();

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;

        [CompilerGenerated]
        private bool bool_0;

        public List<object> PartData
        {
            get
            {
                return list_2;
            }
            set
            {
                list_2 = value;
            }
        }

        public CAMShapeTool ConnectedShape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_0 = value;
            }
        }

        public List<CAMShapeTool> RealShapesToConnect
        {
            get
            {
                return list_0;
            }
            set
            {
                list_0 = value;
            }
        }

        public List<LineTool> ConnectingLines
        {
            get
            {
                return list_1;
            }
            set
            {
                list_1 = value;
            }
        }

        public bool IsNewPart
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
    }
}
