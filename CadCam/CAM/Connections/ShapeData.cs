using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Interfaces;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData
{
    [Serializable]
    [ProtoContract]
    public class ShapeData : IShapeMovement
    {
        [ProtoMember(1, AsReference = true)]
        public List<IDrawObject> ListOfRemovedObjects { get; set; }

        [ProtoMember(2, AsReference = true)]
        public IDrawObject EffectiveObject1 { get; set; }

        [ProtoMember(3, AsReference = true)]
        public IDrawObject EffectiveObject2 { get; set; }

        [ProtoMember(4)]
        public string CamShapeId { get; set; }

        [ProtoMember(5, AsReference = true)]
        public IRevertConnectionType RevertConnectionType { get; set; }

        public IDrawObject PeformRevertFor(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_0, LineTool lineTool_0, LineTool lineTool_1)
        {
            return RevertConnectionType.PerformRevert(camshapeTool_0, this, list_0, lineTool_0, lineTool_1);
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            if (!ListOfRemovedObjects.IsNullOrEmpty())
            {
                ListOfRemovedObjects.ForEach((IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.RotateShape(degree, referencePoint);
                });
            }
            if (EffectiveObject1 != null)
            {
                EffectiveObject1.RotateShape(degree, referencePoint);
            }
            if (EffectiveObject2 != null)
            {
                EffectiveObject2.RotateShape(degree, referencePoint);
            }
            if (RevertConnectionType != null)
            {
                RevertConnectionType.Rotate(degree, referencePoint);
            }
        }

        public void AddOffset(UnitPoint referencePoint)
        {
            if (!ListOfRemovedObjects.IsNullOrEmpty())
            {
                ListOfRemovedObjects.ForEach((IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.ShapeParam.AddOffset(referencePoint);
                });
            }
            if (EffectiveObject1 != null)
            {
                EffectiveObject1.ShapeParam.AddOffset(referencePoint);
            }
            if (EffectiveObject2 != null)
            {
                EffectiveObject2.ShapeParam.AddOffset(referencePoint);
            }
            if (RevertConnectionType != null)
            {
                RevertConnectionType.AddOffset(referencePoint);
            }
        }

        public void Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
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
            if (RevertConnectionType != null)
            {
                RevertConnectionType.Mirror(axisForFlip, flipType);
            }
        }

        internal ShapeData method_0()
        {
            ShapeData shapeData = new();
            shapeData.ListOfRemovedObjects = ListOfRemovedObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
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
