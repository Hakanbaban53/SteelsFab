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

        public ConnectionDataContainer(List<ConnectionData> list0)
        {
            ConnectionsList = list0;
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            if (!ParticipantCamShapes.IsNullOrEmpty())
            {
                ParticipantCamShapes.ForEach(camshapeTool_0 =>
                {
                    camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().RotateShape(degree, referencePoint);
                });
                ParticipantCamShapes.ForEach(camshapeTool_0 =>
                {
                    camshapeTool_0.RotationAngle += degree;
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
                List<List<int>> list = [];
                for (int i = 0; i < ConnectionsList.Count; i++)
                {
                    List<int> list2 = [];
                    ConnectionData otherConnectionData = ConnectionsList[i];
                    List<CAMShapeTool> camShapes = [.. ParticipantCamShapes.Where(otherConnectionData.ParticipantCamShapes.Contains)];
                    foreach (CAMShapeTool camShape in camShapes)
                    {
                        int item = ParticipantCamShapes.IndexOf(camShape);
                        list2.Add(item);
                    }
                    list.Add(list2);
                }
                List<CAMShapeTool> otherCamShapes = [.. ParticipantCamShapes.Select(camshapeTool_0 => (CAMShapeTool)camshapeTool_0.Clone())];
                connectionDataContainer.ConnectionsList = [.. ConnectionsList.Select(connectionData => connectionData.Clone())];
                int int_0;
                for (int_0 = 0; int_0 < connectionDataContainer.ConnectionsList.Count; int_0++)
                {
                    List<int> list4 = list[int_0];
                    if (connectionDataContainer.ConnectionsList[int_0].ParticipantCamShapes.IsNullOrEmpty())
                    {
                        connectionDataContainer.ConnectionsList[int_0].ParticipantCamShapes = [];
                    }
                    list4.ForEach(index =>
                    {
                        connectionDataContainer.ConnectionsList[int_0].ParticipantCamShapes.Add(otherCamShapes[index]);
                    });
                }
            }
            return connectionDataContainer;
        }

    }
}
