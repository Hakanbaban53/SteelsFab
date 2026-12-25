using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class DrawingItem
    {
        public string? GroupId { get; set; }

        public required string ShapeType { get; set; }

        public string? ShapeTypeAsPerCulture { get; set; }

        public required List<IDrawObject> ObjectList { get; set; }

        public ShapeEditInputParameters? MatchedObjectParameter { get; set; }

        public int Count { get; set; }
    }
}
