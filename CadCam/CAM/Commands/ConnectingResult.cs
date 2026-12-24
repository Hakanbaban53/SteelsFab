using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class ConnectingResult
    {
        [field: CompilerGenerated]
        public bool IsClickedOnSPorEP
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int ObjectIndex
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<IDrawObject> OuterCloseShapeDrawObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public bool IsGeneratedObject => !ObjectIndex.Equals(-1) && OuterCloseShapeDrawObjects[ObjectIndex].ShapeParam.IsGenerated;

        public ConnectingResult()
        {
            OuterCloseShapeDrawObjects = [];
        }
    }
}
