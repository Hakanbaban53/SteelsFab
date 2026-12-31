using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class InsertParameter : IShapeParameter
    {
        public double StartX { get; set; }

        public double StartY { get; set; }

        public List<IDrawObject> InsertObjects { get; set; }

        public override UnitPoint[] Points
        {
            get => [];
            set
            {
            }
        }

        public override bool HasEmptyPoint => false;

        public InsertParameter(double x, double y, List<IDrawObject> insertObjects, bool moveObjects = true)
        {
            Action<IDrawObject>? action = null;
            StartX = x;
            StartY = y;
            InsertObjects = [];
            action = s =>
            {
                InsertObjects.Add(s.Clone());
            };
            ArgumentNullException.ThrowIfNull(insertObjects);
            insertObjects.ForEach(action);
            UnitPoint offset = default;
            ref UnitPoint reference = ref offset;
            reference = new UnitPoint(StartX, StartY);
            if (moveObjects)
            {
                InsertObjects.ForEach(p =>
                {
                    p.Move(offset);
                });
            }
            StartX = 0.0;
            StartY = 0.0;
        }

        public InsertParameter(InsertParameter insertParameter)
            : this((insertParameter ?? throw new ArgumentNullException(nameof(insertParameter))).StartX, insertParameter.StartY, insertParameter.InsertObjects)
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
            InsertObjects.ForEach(drawing =>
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
