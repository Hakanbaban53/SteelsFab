using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Connections
{
    internal class PartConnectionEventArgs : EventArgs
    {
        public List<object> PartData { get; set; } = [];

        public CAMShapeTool? ConnectedShape { get; set; }

        public List<CAMShapeTool> RealShapesToConnect { get; set; } = [];

        public List<LineTool> ConnectingLines { get; set; } = [];

        public bool IsNewPart { get; set; }
    }
}
