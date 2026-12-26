using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Connections
{
    [ProtoContract]
    internal class ConnectionDataContainer : IShapeMovement
    {
        [ProtoMember(1)]
        public List<ConnectionData> ConnectionsList { get; set; }

        public List<CAMShapeTool>? ParticipantCamShapes => !ConnectionsList.IsNullOrEmpty() ? ConnectionsList.Last().ParticipantCamShapes : null;

        internal List<CAMShapeTool> RequireParticipantCamShapes()
        {
            return ParticipantCamShapes ?? throw new InvalidOperationException("The connection has no participating parts.");
        }

        public ConnectionDataContainer()
        {
            ConnectionsList = [];
        }

        public ConnectionDataContainer(List<ConnectionData> connections)
        {
            ConnectionsList = connections;
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            if (!ParticipantCamShapes.IsNullOrEmpty())
            {
                ParticipantCamShapes.ForEach(camShape =>
                {
                    camShape.CAMShapeParam.RequireClosedShapeOuterLayer().RotateShape(degree, referencePoint);
                });
                ParticipantCamShapes.ForEach(camShape =>
                {
                    camShape.RotationAngle += degree;
                });
                ConnectionsList.ForEach(connectionData =>
                {
                    connectionData.Rotate(degree, referencePoint);
                });
            }
        }

        public void AddOffset(UnitPoint referencePoint)
        {
            if (!(referencePoint == new UnitPoint(0.0, 0.0)) && !ParticipantCamShapes.IsNullOrEmpty())
            {
                ParticipantCamShapes.ForEach(camShape =>
                {
                    camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.AddOffset(referencePoint);
                    camShape.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
                });
                ConnectionsList.ForEach(connectionData =>
                {
                    connectionData.AddOffset(referencePoint);
                });
            }
        }

        public void Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            if (!ParticipantCamShapes.IsNullOrEmpty())
            {
                ParticipantCamShapes.ForEach(camShape =>
                {
                    MirrorHelper.MirrorCloseShape(axisForFlip, camShape.CAMShapeParam.RequireClosedShapeOuterLayer(), flipType);
                });
                ConnectionsList.ForEach(connectionData =>
                {
                    connectionData.Mirror(axisForFlip, flipType);
                });
            }
        }

        public ConnectionDataContainer Clone()
        {
            ConnectionDataContainer connectionDataContainer = new();
            if (ParticipantCamShapes != null)
            {
                List<List<int>> participantIndices = [];
                for (int i = 0; i < ConnectionsList.Count; i++)
                {
                    List<int> positions = [];
                    ConnectionData connection = ConnectionsList[i];
                    List<CAMShapeTool> camShapes = [.. ParticipantCamShapes.Where(connection.ParticipantCamShapes.Contains)];
                    foreach (CAMShapeTool camShape in camShapes)
                    {
                        int position = ParticipantCamShapes.IndexOf(camShape);
                        positions.Add(position);
                    }
                    participantIndices.Add(positions);
                }
                List<CAMShapeTool> clonedShapes = [.. ParticipantCamShapes.Select(camShape => (CAMShapeTool)camShape.Clone())];
                connectionDataContainer.ConnectionsList = [.. ConnectionsList.Select(connectionData => connectionData.Clone())];
                int connectionIndex;
                for (connectionIndex = 0; connectionIndex < connectionDataContainer.ConnectionsList.Count; connectionIndex++)
                {
                    List<int> indices = participantIndices[connectionIndex];
                    if (connectionDataContainer.ConnectionsList[connectionIndex].ParticipantCamShapes.IsNullOrEmpty())
                    {
                        connectionDataContainer.ConnectionsList[connectionIndex].ParticipantCamShapes = [];
                    }
                    indices.ForEach(index =>
                    {
                        connectionDataContainer.ConnectionsList[connectionIndex].ParticipantCamShapes.Add(clonedShapes[index]);
                    });
                }
            }
            return connectionDataContainer;
        }

    }
}
