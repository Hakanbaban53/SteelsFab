using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class OffsetParameter : ICommandParameter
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
            public LineTool? Line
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
            public IDrawObject? DrawingObject { get; set; }

            public double OffsetBy { get; set; }

            public UnitPoint OffsetSide { get; set; }
        }

        public OffsetOperationData Data { get; set; }

        public bool IsDefaultOffsetBy { get; set; }

        public double OffsetByValue { get; set; }

        public OffsetParameter()
        {
            Data = new OffsetOperationData();
        }
    }
}
