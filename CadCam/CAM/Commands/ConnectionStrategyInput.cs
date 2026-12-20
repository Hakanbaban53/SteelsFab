using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class ConnectionStrategyInput
    {
        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_1;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        [CompilerGenerated]
        private ConnectingResult connectingResult_0;

        [CompilerGenerated]
        private ConnectingResult connectingResult_1;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private CamCanvas wpfcamCanvas_0;

        [CompilerGenerated]
        private List<CAMShapeTool> list_0;

        public int ConnectionIndex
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

        public CAMShapeTool CamShape1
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

        public CAMShapeTool CamShape2
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_1;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_1 = value;
            }
        }

        public UnitPoint Point1
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }

        public UnitPoint Point2
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_1;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_1 = value;
            }
        }

        public ConnectingResult ConnectingResult1
        {
            [CompilerGenerated]
            get
            {
                return connectingResult_0;
            }
            [CompilerGenerated]
            set
            {
                connectingResult_0 = value;
            }
        }

        public ConnectingResult ConnectingResult2
        {
            [CompilerGenerated]
            get
            {
                return connectingResult_1;
            }
            [CompilerGenerated]
            set
            {
                connectingResult_1 = value;
            }
        }

        public double LineOffset
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        public CamCanvas CamCanvas
        {
            [CompilerGenerated]
            get
            {
                return wpfcamCanvas_0;
            }
            [CompilerGenerated]
            set
            {
                wpfcamCanvas_0 = value;
            }
        }

        public List<CAMShapeTool> AddedCamShapes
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
    }
}
