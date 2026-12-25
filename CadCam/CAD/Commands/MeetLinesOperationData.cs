using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class MeetLinesOperationData
    {
        private UnitPoint unitPoint_0;

        private UnitPoint unitPoint_1;

        public LineTool? FirstLine { get; set; }

        public LineTool? SecondLine { get; set; }

        public UnitPoint FirstLinePoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        public UnitPoint SecondLinePoint
        {
            get => unitPoint_1;
            set => unitPoint_1 = value;
        }
    }
}
