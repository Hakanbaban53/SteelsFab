using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.Shared.Commands
{
    public class MarkingCommandArgs
    {
        [field: CompilerGenerated]
        public bool IsCAD
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public OperationType CurrentOperationType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double SelectedMarkingValue
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public MarkingOptions SelectedMarkingOption
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsOverWrite
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public required List<IDrawObject> ShapesToPerformMarking
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
