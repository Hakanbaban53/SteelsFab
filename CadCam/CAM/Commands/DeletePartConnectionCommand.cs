using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class DeletePartConnectionCommand : BaseCommand
    {
        public DeletePartConnectionCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus();
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                method_0(mousePoint);
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_CONNECTION_TO_DELETE");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private void method_0(UnitPoint unitPoint_1)
        {
            CAMShapeTool cAMShapeTool = method_1(CurrentCanvas, unitPoint_1, out ConnectionData connectionData_);
            if (connectionData_ == null)
            {
                DeletePartConnectionCommand_old deletePartConnectionCommand_old = new();
                deletePartConnectionCommand_old.CurrentCanvas = CurrentCanvas;
                DeletePartConnectionCommand_old deletePartConnectionCommand_old2 = deletePartConnectionCommand_old;
                deletePartConnectionCommand_old2.Execute(unitPoint_1, CommandEnums.CommandSenderType.MouseDown);
                return;
            }
            CAMShapeTool cAMShapeTool2 = cAMShapeTool.Clone() as CAMShapeTool;
            int index = cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.IndexOf(connectionData_);
            ConnectionData connectionData_2 = cAMShapeTool2.CAMShapeParam.ConnectionDataContainer.ConnectionsList[index];
            List<CAMShapeTool> list = ConnectPartCommandHelper.DeletePartConnectionV2(cAMShapeTool2, connectionData_2);
            if (!list.IsNullOrEmpty())
            {
                list.ForEach(method_6);
                ToolPath toolPath = (CurrentCanvas as CamCanvas).ToolPath;
                int num = toolPath.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
                CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (num != -1)
                {
                    toolPath.RemoveAt(num);
                }
                CurrentCanvas.DataModel.DeleteObject(cAMShapeTool);
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, ((IEnumerable<IDrawObject>)list).ToList());
                list.ForEach((CAMShapeTool camshapeTool_0) =>
                {
                    camshapeTool_0.IsSelected = false;
                });
                CurrentCanvas.DataModel.RemoveSelectedObjects();
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                CurrentCanvas.DoInvalidate();
            }
        }

        private CAMShapeTool method_1(CommonCanvas wpfcommonCanvas_1, UnitPoint unitPoint_1, out ConnectionData connectionData_0)
        {
            connectionData_0 = null;
            if (!(wpfcommonCanvas_1 is CamCanvas wPFCamCanvas))
            {
                return null;
            }
            for (int i = 0; i < wPFCamCanvas.DataModel.DrawingObjects.Count; i++)
            {
                if (!(wPFCamCanvas.DataModel.DrawingObjects[i] is CAMShapeTool cAMShapeTool))
                {
                    continue;
                }
                ConnectionDataContainer connectionDataContainer = cAMShapeTool.CAMShapeParam.ConnectionDataContainer;
                if (connectionDataContainer.IsNullOrEmpty())
                {
                    continue;
                }
                foreach (ConnectionData connections in connectionDataContainer.ConnectionsList)
                {
                    if (connections.ConnectionLine1.PointInObject(wPFCamCanvas, unitPoint_1) || connections.ConnectionLine2.PointInObject(wPFCamCanvas, unitPoint_1))
                    {
                        connectionData_0 = connections;
                        return cAMShapeTool;
                    }
                }
            }
            return null;
        }

        private void method_6(CAMShapeTool camshapeTool_0)
        {
            CamCanvas camCanvas = CurrentCanvas as CamCanvas;
            if (!camCanvas.PartsCollection.Any((IPartInfo ipartInfo_0) => Equals(ipartInfo_0.Data, camshapeTool_0.Data)))
            {
                CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
                List<CAMShapeTool> participantCamShapes = cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes;
                List<LineTool> list_ = cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.SelectMany((ConnectionData connectionData_0) => method_7(connectionData_0)).ToList();
                ConnectedPartInfo connectedPartInfo_0 = PartPanelHelper.CreateConnectedPart(cAMShapeTool, participantCamShapes, list_, camCanvas);
                connectedPartInfo_0.NestedParts = 1;
                camCanvas.Dispatcher.EnsureUIThread(() =>
                {
                    camCanvas.PartsCollection.Add(connectedPartInfo_0);
                });
            }
        }

        private List<LineTool> method_7(ConnectionData connectionData_0)
        {
            List<LineTool> list = new();
            list.Add(connectionData_0.ConnectionLine1);
            list.Add(connectionData_0.ConnectionLine2);
            return list;
        }
    }
}
