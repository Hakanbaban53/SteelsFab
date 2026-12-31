using SteelsFab.CadCam.CAM.Remnants;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class TextMarkParameters(List<CloseShapeTool> markingCloseShapes, RemnantTextInputParam? textInputParameter, UnitPoint locationPoint) : IShapeParameter
    {
        private UnitPoint _location = locationPoint;

        public List<CloseShapeTool> TextMarkCloseShapes { get; set; } = markingCloseShapes;

        public UnitPoint Location
        {
            get => _location; set => _location = value;
        }

        public RemnantTextInputParam? TextInputParameter { get; set; } = textInputParameter;

        public override UnitPoint[] Points
        {
            get => TextMarkCloseShapes.IsNullOrEmpty()
                    ? []
                    : [.. TextMarkCloseShapes
                        .Where(shape => shape != null)
                        .SelectMany(shape => shape.ShapeParam?.Points ?? [])];
            set
            {
            }
        }

        public override void ChangeParameterOrder()
        {
            if (TextMarkCloseShapes.IsNullOrEmpty())
            {
                return;
            }

            TextMarkCloseShapes.Reverse();
            foreach (CloseShapeTool shape in TextMarkCloseShapes)
            {
                shape?.ShapeParam?.ChangeParameterOrder();
            }
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            if (offset.IsEmpty || TextMarkCloseShapes.IsNullOrEmpty())
            {
                return;
            }

            Location += offset;
            foreach (CloseShapeTool closeShapeTool in TextMarkCloseShapes)
            {
                closeShapeTool?.CloseShapeParam?.AddOffset(offset);
            }

            SetDirty(isDirty: true);
        }

        public override IShapeParameter CloneParameter()
        {
            List<CloseShapeTool> cloneShapes = [];
            TextMarkCloseShapes?.ForEach(closeShape =>
            {
                if (closeShape != null)
                {
                    cloneShapes.Add(closeShape.CloneWithSameId());
                }
            });
            RemnantTextInputParam? textInputParameter = TextInputParameter == null
                ? null
                : new RemnantTextInputParam
                {
                    Text = TextInputParameter.Text,
                    FontHeight = TextInputParameter.FontHeight,
                    TextWidth = TextInputParameter.TextWidth,
                    SkewAngle = TextInputParameter.SkewAngle,
                    FontAngle = TextInputParameter.FontAngle,
                    VectorTextType = TextInputParameter.VectorTextType,
                    Units = TextInputParameter.Units
                };
            TextMarkParameters clone = new(cloneShapes, textInputParameter, Location);
            CloneExtraPropertiesTo(clone);
            return clone;
        }

    }
}
