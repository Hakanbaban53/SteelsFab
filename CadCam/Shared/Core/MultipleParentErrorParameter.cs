using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class MultipleParentErrorParameter(List<IDrawObject> invalidDrawingObjects) : ContourErrorParameter(invalidDrawingObjects)
    {
        public List<IDrawObject> DrawingObjects { get; set; } = invalidDrawingObjects;

        public override IShapeParameter CloneParameter()
        {
            MultipleParentErrorParameter multipleParentErrorParameter = new(DrawingObjects.IsNullOrEmpty() ? throw new UnreachableException("DrawingObjects has no value.") : [.. DrawingObjects.Select((IDrawObject x) => x.Clone())]);
            CloneExtraPropertiesTo(multipleParentErrorParameter);
            return multipleParentErrorParameter;
        }
    }
}
