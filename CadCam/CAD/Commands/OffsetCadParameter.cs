using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class OffsetCadParameter : ICommandParameter
    {
        public class OffsetOperationData
        {
            public List<OffsetData> OffsetDrawObjs { get; }

            public OffsetOperationData()
            {
                OffsetDrawObjs = [];
            }
        }

        public class OffsetData
        {
            public required IDrawObject DrawingObject { get; set; }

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
