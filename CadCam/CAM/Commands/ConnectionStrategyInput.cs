using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class ConnectionStrategyInput
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        private CAMShapeTool? camShape1;

        private CAMShapeTool? camShape2;

        private ConnectingResult? connectingResult1;

        private ConnectingResult? connectingResult2;

        private CamCanvas? camCanvas;

        [field: CompilerGenerated]
        public int ConnectionIndex
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CAMShapeTool CamShape1
        {
            get => camShape1 ?? throw new UnreachableException("CamShape1 has no value."); set => camShape1 = value;
        }

        public CAMShapeTool CamShape2
        {
            get => camShape2 ?? throw new UnreachableException("CamShape2 has no value."); set => camShape2 = value;
        }

        public UnitPoint Point1
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        public UnitPoint Point2
        {
            [CompilerGenerated]
            get => unitPoint_1; [CompilerGenerated]
            set => unitPoint_1 = value;
        }

        public ConnectingResult ConnectingResult1
        {
            get => connectingResult1 ?? throw new UnreachableException("ConnectingResult1 has no value."); set => connectingResult1 = value;
        }

        public ConnectingResult ConnectingResult2
        {
            get => connectingResult2 ?? throw new UnreachableException("ConnectingResult2 has no value."); set => connectingResult2 = value;
        }

        [field: CompilerGenerated]
        public double LineOffset
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CamCanvas CamCanvas
        {
            get => camCanvas ?? throw new UnreachableException("CamCanvas has no value."); set => camCanvas = value;
        }

        [field: CompilerGenerated]
        public IReadOnlyList<CAMShapeTool>? AddedCamShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
