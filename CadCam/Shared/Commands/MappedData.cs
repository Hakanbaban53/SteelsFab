using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal class MappedData
    {
        [field: CompilerGenerated]
        public string? ParentCloseShapeId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        private CloseShapeTool? markedCloseShape;

        private List<CloseShapeTool>? crossMarkedCloseShape = [];

        // Only drilling and pierce marks have a single marked shape.
        public CloseShapeTool MarkedCloseShape
        {
            get => markedCloseShape ?? throw new UnreachableException("MarkedCloseShape has no value.");
            set => markedCloseShape = value;
        }

        [AllowNull]
        public List<CloseShapeTool> CrossMarkedCloseShape
        {
            get => crossMarkedCloseShape ?? throw new UnreachableException("CrossMarkedCloseShape has no value.");
            set => crossMarkedCloseShape = value;
        }
    }
}
