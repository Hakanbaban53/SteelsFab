using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.Interfaces;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData
{
    [Serializable]
    [ProtoContract]
    public class ConnectionData : IShapeMovement
    {
        [ProtoMember(1)]
        public int ConnectionIndex { get; set; }

        [ProtoMember(2, AsReference = true)]
        public LineTool ConnectionLine1 { get; set; }

        [ProtoMember(3, AsReference = true)]
        public LineTool ConnectionLine2 { get; set; }

        [ProtoMember(4, AsReference = true)]
        public ShapeData ShapeData1 { get; set; }

        [ProtoMember(5, AsReference = true)]
        public ShapeData ShapeData2 { get; set; }

        [ProtoMember(6, AsReference = true)]
        public List<CAMShapeTool> ParticipantCamShapes { get; set; }

        public ConnectionData()
        {
            ShapeData1 = new ShapeData
            {
                ListOfRemovedObjects = []
            };
            ShapeData2 = new ShapeData
            {
                ListOfRemovedObjects = []
            };
            ParticipantCamShapes = [];
        }

        public List<CloseShapeTool> RemoveConnection(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            List<CAMShapeTool> participantCamShapes = camshapeTool0.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes;
            if (ShapeData1.PeformRevertFor(camshapeTool0, participantCamShapes, ConnectionLine1, ConnectionLine2) is not CloseShapeTool item)
            {
                return null;
            }
            if (ShapeData2.PeformRevertFor(camshapeTool0, participantCamShapes, ConnectionLine1, ConnectionLine2) is not CloseShapeTool item2)
            {
                return null;
            }
            List<CloseShapeTool> list = [item, item2];
            return list;
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            ConnectionLine1.RotateShape(degree, referencePoint);
            ConnectionLine2.RotateShape(degree, referencePoint);
            ShapeData1.Rotate(degree, referencePoint);
            ShapeData2.Rotate(degree, referencePoint);
        }

        public void AddOffset(UnitPoint referencePoint)
        {
            if (!(referencePoint == new UnitPoint(0.0, 0.0)))
            {
                ConnectionLine1.ShapeParam.AddOffset(referencePoint);
                ConnectionLine2.ShapeParam.AddOffset(referencePoint);
                ShapeData1.AddOffset(referencePoint);
                ShapeData2.AddOffset(referencePoint);
            }
        }

        public void Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
        {
            MirrorHelper.MirrorDrawingObject(axisForFlip, flipType, ConnectionLine1);
            MirrorHelper.MirrorDrawingObject(axisForFlip, flipType, ConnectionLine2);
            ShapeData1.Mirror(axisForFlip, flipType);
            ShapeData2.Mirror(axisForFlip, flipType);
        }

        public ConnectionData Clone()
        {
            ConnectionData connectionData = new()
            {
                ConnectionLine1 = (LineTool)ConnectionLine1.Clone(),
                ConnectionLine2 = (LineTool)ConnectionLine2.Clone(),
                ShapeData1 = ShapeData1.method_0(),
                ShapeData2 = ShapeData2.method_0()
            };
            return connectionData;
        }
    }
}
