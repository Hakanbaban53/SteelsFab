using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ConnectingResult
    {
        public bool IsClickedOnSPorEP { get; set; }

        public int ObjectIndex { get; set; }

        public List<IDrawObject> OuterCloseShapeDrawObjects { get; set; }

        public bool IsGeneratedObject => !ObjectIndex.Equals(-1) && OuterCloseShapeDrawObjects[ObjectIndex].ShapeParam.IsGenerated;

        public ConnectingResult()
        {
            OuterCloseShapeDrawObjects = [];
        }
    }
}
