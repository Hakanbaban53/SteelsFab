using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Interfaces;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData
{
    [Serializable]
    [ProtoContract]
    public class ConnectionDataContainer : IShapeMovement
    {
        [ProtoMember(1)]
        public List<ConnectionData> ConnectionsList { get; set; }

        public List<CAMShapeTool> ParticipantCamShapes
        {
            get
            {
                if (!ConnectionsList.IsNullOrEmpty())
                {
                    return ConnectionsList.Last().ParticipantCamShapes;
                }
                return null;
            }
        }

        public ConnectionDataContainer()
        {
            ConnectionsList = new List<ConnectionData>();
        }

        public ConnectionDataContainer(List<ConnectionData> list_0)
        {
            ConnectionsList = list_0;
        }

        public void Rotate(double degree, UnitPoint referencePoint)
        {
            if (!ParticipantCamShapes.IsNullOrEmpty())
            {
                ParticipantCamShapes.ForEach((CAMShapeTool camshapeTool_0) =>
                {
                    camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.RotateShape(degree, referencePoint);
                });
                ParticipantCamShapes.ForEach((CAMShapeTool camshapeTool_0) =>
                {
                    camshapeTool_0.RotationAngle += degree;
                });
                ConnectionsList.ForEach((ConnectionData connectionData_0) =>
                {
                    connectionData_0.Rotate(degree, referencePoint);
                });
            }
        }

        public void AddOffset(UnitPoint referencePoint)
        {
            if (!(referencePoint == new UnitPoint(0.0, 0.0)) && !ParticipantCamShapes.IsNullOrEmpty())
            {
                ParticipantCamShapes.ForEach((CAMShapeTool camshapeTool_0) =>
                {
                    camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.AddOffset(referencePoint);
                    camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
                });
                ConnectionsList.ForEach((ConnectionData connectionData_0) =>
                {
                    connectionData_0.AddOffset(referencePoint);
                });
            }
        }

        public void Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
        {
            if (!ParticipantCamShapes.IsNullOrEmpty())
            {
                ParticipantCamShapes.ForEach((CAMShapeTool camshapeTool_0) =>
                {
                    MirrorHelper.MirrorCloseShape(axisForFlip, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, flipType);
                });
                ConnectionsList.ForEach((ConnectionData connectionData_0) =>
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
                List<List<int>> list = new();
                for (int i = 0; i < ConnectionsList.Count; i++)
                {
                    List<int> list2 = new();
                    ConnectionData connectionData_0 = ConnectionsList[i];
                    List<CAMShapeTool> list3 = ParticipantCamShapes.Where((CAMShapeTool camshapeTool_0) => connectionData_0.ParticipantCamShapes.Contains(camshapeTool_0)).ToList();
                    foreach (CAMShapeTool item2 in list3)
                    {
                        int item = ParticipantCamShapes.IndexOf(item2);
                        list2.Add(item);
                    }
                    list.Add(list2);
                }
                List<CAMShapeTool> list_0 = ParticipantCamShapes.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.Clone() as CAMShapeTool).ToList();
                connectionDataContainer_0.ConnectionsList = ConnectionsList.Select((ConnectionData connectionData) => connectionData.Clone()).ToList();
                int int_0;
                for (int_0 = 0; int_0 < connectionDataContainer_0.ConnectionsList.Count; int_0++)
                {
                    List<int> list4 = list[int_0];
                    if (connectionDataContainer_0.ConnectionsList[int_0].ParticipantCamShapes.IsNullOrEmpty())
                    {
                        connectionDataContainer_0.ConnectionsList[int_0].ParticipantCamShapes = new List<CAMShapeTool>();
                    }
                    list4.ForEach((int index) =>
                    {
                        connectionDataContainer_0.ConnectionsList[int_0].ParticipantCamShapes.Add(list_0[index]);
                    });
                }
            }
            return connectionDataContainer_0;
        }

    }
}
