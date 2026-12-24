using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Connections
{
    internal class PartConnectionEventArgs : EventArgs
    {
        public List<object> PartData { get; set; } = [];

        [field: CompilerGenerated]
        public CAMShapeTool? ConnectedShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public List<CAMShapeTool> RealShapesToConnect { get; set; } = [];

        public List<LineTool> ConnectingLines { get; set; } = [];

        [field: CompilerGenerated]
        public bool IsNewPart
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
