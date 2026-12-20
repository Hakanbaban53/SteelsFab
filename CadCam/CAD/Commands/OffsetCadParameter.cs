using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command.CommandParameter
{
    public class OffsetCadParameter : ICommandParameter
    {
        public class OffsetOperationData
        {
            public List<OffsetData> OffsetDrawObjs { get; set; }

            public OffsetOperationData()
            {
                OffsetDrawObjs = new List<OffsetData>();
            }
        }

        public class OffsetLineData
        {
            [CompilerGenerated]
            private LineTool lineTool_0;

            public LineTool Line
            {
                [CompilerGenerated]
                get
                {
                    return lineTool_0;
                }
                [CompilerGenerated]
                set
                {
                    lineTool_0 = value;
                }
            }

            public double OffsetBy { get; set; }

            public UnitPoint OffsetSide { get; set; }
        }

        public class OffsetData
        {
            public IDrawObject DrawingObject { get; set; }

            public double OffsetBy { get; set; }

            public UnitPoint OffsetSide { get; set; }
        }

        public OffsetOperationData Data { get; set; }

        public double OffsetBy { get; set; }

        public bool KeepOrigianlShape { get; set; }

        public OffsetCadParameter()
        {
            Data = new OffsetOperationData();
        }
    }
}
