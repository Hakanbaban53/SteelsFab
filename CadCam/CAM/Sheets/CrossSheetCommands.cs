using SteelsFab.CadCam.CAM.Parts;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class CrossSheetCommands
    {
        internal static readonly Avalonia.Input.DataFormat<byte[]> DragFormat =
            Avalonia.Input.DataFormat.CreateBytesApplicationFormat("steelsfab-cam-parts");

        public enum Status
        {
            NotStarted,
            InProgress,
            Completed
        }

        public Status OperationStatus { get; set; }

        public string? OriginSheetName { get; set; }

        public int ReplicationCount { get; set; }

        public required List<CAMShapeTool> Shapes { get; set; }
    }
}
