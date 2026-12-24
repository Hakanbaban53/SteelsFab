using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Interfaces;
using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Connections
{
    [Serializable]
    [ProtoContract]
    internal class ConnectionData : IShapeMovement
    {
        [ProtoMember(1)]
        public int ConnectionIndex { get; set; }

        [ProtoMember(2, AsReference = true)]
        public LineTool? ConnectionLine1 { get; set; }

        [ProtoMember(3, AsReference = true)]
        public LineTool? ConnectionLine2 { get; set; }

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

        internal LineTool RequireConnectionLine1()
        {
            return ConnectionLine1 ?? throw new InvalidOperationException("The connection has no first line.");
        }

        internal LineTool RequireConnectionLine2()
        {
            return ConnectionLine2 ?? throw new InvalidOperationException("The connection has no second line.");
        }

        internal IReadOnlyList<CloseShapeTool>? RemoveConnection(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            if (camshapeTool0.CAMShapeParam.ConnectionDataContainer?.ParticipantCamShapes is not { } participantCamShapes ||
                ConnectionLine1 == null || ConnectionLine2 == null ||
                ShapeData1?.RevertConnectionType == null || ShapeData2?.RevertConnectionType == null)
            {
                return null;
            }
            IDrawObject? firstOutline = ShapeData1.PeformRevertFor(camshapeTool0, participantCamShapes, ConnectionLine1, ConnectionLine2);
            return firstOutline is CloseShapeTool first &&
                ShapeData2.PeformRevertFor(camshapeTool0, participantCamShapes, ConnectionLine1, ConnectionLine2) is CloseShapeTool second
                ? [first, second] : null;
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            RequireConnectionLine1().RotateShape(degree, referencePoint);
            RequireConnectionLine2().RotateShape(degree, referencePoint);
            ShapeData1.Rotate(degree, referencePoint);
            ShapeData2.Rotate(degree, referencePoint);
        }

        public void AddOffset(UnitPoint referencePoint)
        {
            if (!(referencePoint == new UnitPoint(0.0, 0.0)))
            {
                RequireConnectionLine1().ShapeParam.AddOffset(referencePoint);
                RequireConnectionLine2().ShapeParam.AddOffset(referencePoint);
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
                ConnectionLine1 = (LineTool)RequireConnectionLine1().Clone(),
                ConnectionLine2 = (LineTool)RequireConnectionLine2().Clone(),
                ShapeData1 = ShapeData1.Method_0(),
                ShapeData2 = ShapeData2.Method_0()
            };
            return connectionData;
        }
    }
}
