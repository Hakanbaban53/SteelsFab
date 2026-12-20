using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class ContourErrorParameter : IShapeParameter
    {
        private Avalonia.Media.Geometry overlayGeometry;

        public IDrawObject OuterDrawingObject { get; protected set; }

        public List<IDrawObject> InnerDrawingObjects { get; protected set; }

        public List<IDrawObject> ErrorDrawingObjects { get; protected set; }

        internal Avalonia.Media.Geometry OverlayGeometry =>
            OuterDrawingObject == null ? null : overlayGeometry ??= CanvasContour.CreateGeometry(OuterDrawingObject);

        public override UnitPoint[] Points
        {
            get
            {
                return ErrorDrawingObjects.SelectMany((IDrawObject x) => x.ShapeParam.Points).ToArray();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        protected ContourErrorParameter()
        {
        }

        protected double GetToolLength()
        {
            return 5.0 * CommonConstants.MMScan;
        }

        public override void ChangeParameterOrder()
        {
            throw new NotImplementedException();
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
            throw new NotImplementedException();
        }

        public override void AddOffset(UnitPoint offset)
        {
            throw new NotImplementedException();
        }

        public override IShapeParameter CloneParameter()
        {
            return null;
        }

    }
}
