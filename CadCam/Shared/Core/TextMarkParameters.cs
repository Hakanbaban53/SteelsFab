using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class TextMarkParameters : IShapeParameter
    {
        [ProtoMember(1, AsReference = true)]
        private List<CloseShapeTool> mCloseShapes = new();

        [ProtoMember(2)]
        private UnitPoint _location = new(0.0, 0.0);

        [ProtoMember(3, AsReference = true)]
        private RemnantTextInputParam _textInputparam = new();

        public List<CloseShapeTool> TextMarkCloseShapes
        {
            get
            {
                return mCloseShapes;
            }
            set
            {
                mCloseShapes = value;
            }
        }

        public UnitPoint Location
        {
            get
            {
                return _location;
            }
            set
            {
                _location = value;
            }
        }

        public RemnantTextInputParam TextInputParameter
        {
            get
            {
                return _textInputparam;
            }
            set
            {
                _textInputparam = value;
            }
        }

        public override UnitPoint[] Points
        {
            get
            {
                return TextMarkCloseShapes.IsNullOrEmpty()
                    ? []
                    : TextMarkCloseShapes
                        .Where(shape => shape != null)
                        .SelectMany(shape => shape.ShapeParam?.Points ?? [])
                        .ToArray();
            }
            set
            {
            }
        }

        public TextMarkParameters(List<CloseShapeTool> markingCloseShapes, RemnantTextInputParam textInputParameter, UnitPoint locationPoint)
        {
            mCloseShapes = markingCloseShapes;
            _textInputparam = textInputParameter;
            _location = locationPoint;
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
            List<CloseShapeTool> cloneShapes = new();
            mCloseShapes?.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                if (closeShapeTool_0 != null)
                {
                    cloneShapes.Add(closeShapeTool_0.CloneWithSameId());
                }
            });
            RemnantTextInputParam textInputParameter = TextInputParameter == null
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
