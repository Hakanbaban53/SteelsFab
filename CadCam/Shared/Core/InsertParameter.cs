using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class InsertParameter : IShapeParameter
    {
        [ProtoMember(1)]
        public double StartX { get; set; }

        [ProtoMember(2)]
        public double StartY { get; set; }

        [ProtoMember(3, AsReference = true)]
        public List<IDrawObject> InsertObjects { get; set; }

        public override UnitPoint[] Points
        {
            get
            {
                return new UnitPoint[0];
            }
            set
            {
            }
        }

        public override bool HasEmptyPoint => false;

        public InsertParameter(double x, double y, List<IDrawObject> insertObjects, bool moveObjects = true)
        {
            Action<IDrawObject> action = null;
            StartX = x;
            StartY = y;
            InsertObjects = new List<IDrawObject>();
            action = (IDrawObject s) =>
            {
                InsertObjects.Add(s.Clone());
            };
            insertObjects.ForEach(action);
            UnitPoint offset = default;
            ref UnitPoint reference = ref offset;
            reference = new UnitPoint(StartX, StartY);
            if (moveObjects)
            {
                InsertObjects.ForEach((IDrawObject p) =>
                {
                    p.Move(offset);
                });
            }
            StartX = 0.0;
            StartY = 0.0;
        }

        public InsertParameter(InsertParameter insertParameter)
            : this(insertParameter.StartX, insertParameter.StartY, insertParameter.InsertObjects)
        {
        }

        public override void ChangeParameterOrder()
        {
            if (InsertObjects.IsNullOrEmpty())
            {
                return;
            }

            InsertObjects.Reverse();
            foreach (IDrawObject insertObject in InsertObjects)
            {
                insertObject?.ShapeParam?.ChangeParameterOrder();
            }

            SetDirty(isDirty: true);
        }

        public override void SetPoint(int pointToChange, UnitPoint point)
        {
        }

        public override void AddOffset(UnitPoint offset)
        {
            InsertObjects.ForEach((IDrawObject drawing) =>
            {
                drawing.ShapeParam.AddOffset(offset);
            });
        }

        public override IShapeParameter CloneParameter()
        {
            InsertParameter insertParameter = new(StartX, StartY, InsertObjects);
            CloneExtraPropertiesTo(insertParameter);
            return insertParameter;
        }
    }
}
