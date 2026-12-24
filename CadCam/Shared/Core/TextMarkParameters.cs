using SteelsCAM.CadCam.CAM.Remnants;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class TextMarkParameters(List<CloseShapeTool> markingCloseShapes, RemnantTextInputParam? textInputParameter, UnitPoint locationPoint) : IShapeParameter
    {
        [ProtoMember(1, AsReference = true)]
        private List<CloseShapeTool> mCloseShapes = markingCloseShapes;

        [ProtoMember(2)]
        private UnitPoint _location = locationPoint;

        [ProtoMember(3, AsReference = true)]
        private RemnantTextInputParam? _textInputparam = textInputParameter;

        public List<CloseShapeTool> TextMarkCloseShapes
        {
            get => mCloseShapes; set => mCloseShapes = value;
        }

        public UnitPoint Location
        {
            get => _location; set => _location = value;
        }

        public RemnantTextInputParam? TextInputParameter
        {
            get => _textInputparam; set => _textInputparam = value;
        }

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
            mCloseShapes?.ForEach(closeShapeTool_0 =>
            {
                if (closeShapeTool_0 != null)
                {
                    cloneShapes.Add(closeShapeTool_0.CloneWithSameId());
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
