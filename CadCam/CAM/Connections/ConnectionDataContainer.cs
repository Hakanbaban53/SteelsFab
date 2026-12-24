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
                ConnectionsList.ForEach(connectionData_0 =>
                {
                    connectionData_0.Rotate(degree, referencePoint);
                });
            }
        }

        public void AddOffset(UnitPoint referencePoint)
        {
            if (!(referencePoint == new UnitPoint(0.0, 0.0)) && !ParticipantCamShapes.IsNullOrEmpty())
            {
                ParticipantCamShapes.ForEach(camshapeTool_0 =>
                {
                    camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.AddOffset(referencePoint);
                    camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().ForceUpdate();
                });
                ConnectionsList.ForEach(connectionData_0 =>
                {
                    connectionData_0.AddOffset(referencePoint);
                });
            }
        }

        public void Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
        {
            if (!ParticipantCamShapes.IsNullOrEmpty())
            {
                ParticipantCamShapes.ForEach(camshapeTool_0 =>
                {
                    MirrorHelper.MirrorCloseShape(axisForFlip, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), flipType);
                });
                ConnectionsList.ForEach(connectionData_0 =>
                {
                    connectionData_0.Mirror(axisForFlip, flipType);
                });
            }
        }

        public ConnectionDataContainer Clone()
        {
            ConnectionDataContainer connectionDataContainer_0 = new();
            if (ParticipantCamShapes != null)
            {
                List<List<int>> list = [];
                for (int i = 0; i < ConnectionsList.Count; i++)
                {
                    List<int> list2 = [];
                    ConnectionData connectionData_0 = ConnectionsList[i];
                    List<CAMShapeTool> list3 = [.. ParticipantCamShapes.Where(connectionData_0.ParticipantCamShapes.Contains)];
                    foreach (CAMShapeTool item2 in list3)
                    {
                        int item = ParticipantCamShapes.IndexOf(item2);
                        list2.Add(item);
                    }
                    list.Add(list2);
                }
                List<CAMShapeTool> list_0 = [.. ParticipantCamShapes.Select(camshapeTool_0 => (CAMShapeTool)camshapeTool_0.Clone())];
                connectionDataContainer_0.ConnectionsList = [.. ConnectionsList.Select(connectionData => connectionData.Clone())];
                int int_0;
                for (int_0 = 0; int_0 < connectionDataContainer_0.ConnectionsList.Count; int_0++)
                {
                    List<int> list4 = list[int_0];
                    if (connectionDataContainer_0.ConnectionsList[int_0].ParticipantCamShapes.IsNullOrEmpty())
                    {
                        connectionDataContainer_0.ConnectionsList[int_0].ParticipantCamShapes = [];
                    }
                    list4.ForEach(index =>
                    {
                        connectionDataContainer_0.ConnectionsList[int_0].ParticipantCamShapes.Add(list_0[index]);
                    });
                }
            }
            return connectionDataContainer_0;
        }

    }
}
