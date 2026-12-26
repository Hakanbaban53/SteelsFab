using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ConnectionStrategyInput
    {
        private UnitPoint unitPoint;

        private UnitPoint point;

        private CAMShapeTool? camShape;

        private CAMShapeTool? otherCamShape;

        private ConnectingResult? connectingResult;

        private ConnectingResult? otherConnectingResult;

        private CamCanvas? camCanvas;

        public int ConnectionIndex { get; set; }

        public CAMShapeTool CamShape1
        {
            get => camShape ?? throw new UnreachableException("CamShape1 has no value."); set => camShape = value;
        }

        public CAMShapeTool CamShape2
        {
            get => otherCamShape ?? throw new UnreachableException("CamShape2 has no value."); set => otherCamShape = value;
        }

        public UnitPoint Point1
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public UnitPoint Point2
        {
            get => point;
            set => point = value;
        }

        public ConnectingResult ConnectingResult1
        {
            get => connectingResult ?? throw new UnreachableException("ConnectingResult1 has no value."); set => connectingResult = value;
        }

        public ConnectingResult ConnectingResult2
        {
            get => otherConnectingResult ?? throw new UnreachableException("ConnectingResult2 has no value."); set => otherConnectingResult = value;
        }

        public double LineOffset { get; set; }

        public CamCanvas CamCanvas
        {
            get => camCanvas ?? throw new UnreachableException("CamCanvas has no value."); set => camCanvas = value;
        }

        public IReadOnlyList<CAMShapeTool>? AddedCamShapes { get; set; }
    }
}
