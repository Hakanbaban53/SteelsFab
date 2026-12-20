using System.Collections.Generic;
using System.Linq;

namespace SteelsCAM.CadCam
{
    public class MultipleParentErrorParameter : ContourErrorParameter
    {
        public List<IDrawObject> DrawingObjects { get; set; }

        public MultipleParentErrorParameter(List<IDrawObject> invalidDrawingObjects)
        {
            DrawingObjects = invalidDrawingObjects;
            ErrorDrawingObjects = new List<IDrawObject>();
            ErrorDrawingObjects.AddRange(invalidDrawingObjects.ToList());
        }

        public override IShapeParameter CloneParameter()
        {
            MultipleParentErrorParameter multipleParentErrorParameter = new(DrawingObjects.IsNullOrEmpty() ? null : DrawingObjects.Select((IDrawObject x) => x.Clone()).ToList());
            CloneExtraPropertiesTo(multipleParentErrorParameter);
            return multipleParentErrorParameter;
        }
    }
}
