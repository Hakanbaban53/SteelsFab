using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Connections
{
    [Serializable]
    [ProtoContract]
    internal class ShapeData : IShapeMovement
    {
        [ProtoMember(1, AsReference = true)]
        public List<IDrawObject>? ListOfRemovedObjects { get; set; }

        [ProtoMember(2, AsReference = true)]
        public IDrawObject? EffectiveObject1 { get; set; }

        [ProtoMember(3, AsReference = true)]
        public IDrawObject? EffectiveObject2 { get; set; }

        [ProtoMember(4)]
        public string? CamShapeId { get; set; }

        [ProtoMember(5, AsReference = true)]
        public IRevertConnectionType? RevertConnectionType { get; set; }

        internal List<IDrawObject> RequireRemovedObjects()
        {
            return ListOfRemovedObjects ?? throw new InvalidOperationException("The connection side has no list of removed objects.");
        }

        internal IDrawObject RequireEffectiveObject1()
        {
            return EffectiveObject1 ?? throw new InvalidOperationException("The connection side has no connected object.");
        }

        internal IDrawObject RequireEffectiveObject2()
        {
            return EffectiveObject2 ?? throw new InvalidOperationException("The connection side has no second connected object.");
        }

        public IDrawObject? PeformRevertFor(CAMShapeTool camshapeTool0, List<CAMShapeTool> list0, LineTool lineTool0, LineTool lineTool1)
        {
            return (RevertConnectionType ?? throw new InvalidOperationException("The connection side cannot be reverted.")).PerformRevert(camshapeTool0, this, list0, lineTool0, lineTool1);
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            if (!ListOfRemovedObjects.IsNullOrEmpty())
            {
                ListOfRemovedObjects.ForEach(idrawObject_0 =>
                {
                    idrawObject_0.RotateShape(degree, referencePoint);
                });
            }
            EffectiveObject1?.RotateShape(degree, referencePoint);
            EffectiveObject2?.RotateShape(degree, referencePoint);
            RevertConnectionType?.Rotate(degree, referencePoint);
        }

        public void AddOffset(UnitPoint referencePoint)
        {
            if (!ListOfRemovedObjects.IsNullOrEmpty())
            {
                ListOfRemovedObjects.ForEach(idrawObject_0 =>
                {
                    idrawObject_0.ShapeParam.AddOffset(referencePoint);
                });
            }
            EffectiveObject1?.ShapeParam.AddOffset(referencePoint);
            EffectiveObject2?.ShapeParam.AddOffset(referencePoint);
            RevertConnectionType?.AddOffset(referencePoint);
        }

        public void Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            if (!ListOfRemovedObjects.IsNullOrEmpty())
            {
                MirrorHelper.MirrorDrawingObjects(axisForFlip, ListOfRemovedObjects, flipType);
            }
            if (EffectiveObject1 != null)
            {
                MirrorHelper.MirrorDrawingObject(axisForFlip, flipType, EffectiveObject1);
            }
            if (EffectiveObject2 != null)
            {
                MirrorHelper.MirrorDrawingObject(axisForFlip, flipType, EffectiveObject2);
            }
            RevertConnectionType?.Mirror(axisForFlip, flipType);
        }

        internal ShapeData Method_0()
        {
            ShapeData shapeData = new()
            {
                ListOfRemovedObjects = [.. RequireRemovedObjects().Select(idrawObject_0 => idrawObject_0.Clone())]
            };
            if (EffectiveObject1 != null)
            {
                shapeData.EffectiveObject1 = EffectiveObject1.Clone();
            }
            if (EffectiveObject2 != null)
            {
                shapeData.EffectiveObject2 = EffectiveObject2.Clone();
            }
            if (RevertConnectionType != null)
            {
                shapeData.RevertConnectionType = RevertConnectionType.Clone();
            }
            return shapeData;
        }

    }
}
