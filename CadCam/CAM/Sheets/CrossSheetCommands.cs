using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class CrossSheetCommands
    {
        internal static readonly Avalonia.Input.DataFormat<byte[]> DragFormat =
            Avalonia.Input.DataFormat.CreateBytesApplicationFormat("steelscam-cam-parts");

        public enum Status : byte
        {
            NotStarted,
            InProgress,
            Completed
        }

        [CompilerGenerated]
        private Status status_0;

        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private List<CAMShapeTool> list_0;

        public Status OperationStatus
        {
            [CompilerGenerated]
            get
            {
                return status_0;
            }
            [CompilerGenerated]
            set
            {
                status_0 = value;
            }
        }

        public string OriginSheetName
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public int ReplicationCount
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public List<CAMShapeTool> Shapes
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }
    }
}
