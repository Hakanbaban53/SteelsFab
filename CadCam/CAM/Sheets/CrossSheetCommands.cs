using SteelsFab.CadCam.CAM.Parts;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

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

        [field: CompilerGenerated]
        public Status OperationStatus
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string? OriginSheetName
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int ReplicationCount
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required List<CAMShapeTool> Shapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
