using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    public class OffsetCadParameter : ICommandParameter
    {
        public class OffsetOperationData
        {
            public List<OffsetData> OffsetDrawObjs { get; set; }

            public OffsetOperationData()
            {
                OffsetDrawObjs = [];
            }
        }

        public class OffsetLineData
        {
            [field: CompilerGenerated]
            public LineTool Line
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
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
