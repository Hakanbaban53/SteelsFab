using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class MeetLinesOperationData
    {
        private UnitPoint unitPoint;

        private UnitPoint point;

        public LineTool? FirstLine { get; set; }

        public LineTool? SecondLine { get; set; }

        public UnitPoint FirstLinePoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public UnitPoint SecondLinePoint
        {
            get => point;
            set => point = value;
        }
    }
}
