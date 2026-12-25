using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeletePartConnectionCommand : BaseCommand
    {
        public DeletePartConnectionCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus();
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown && CurrentCanvas is CamCanvas canvas)
            {
                DeleteConnectionAt(canvas, mousePoint);
                canvas.DoInvalidate();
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

        private static void DeleteConnectionAt(CamCanvas canvas, UnitPoint position)
        {
            if (FindConnectionAt(canvas, position) is not { } hit)
            {
                DeleteLegacyPartConnectionCommand legacyCommand = new() { CurrentCanvas = canvas };
                legacyCommand.Execute(position, CommandEnums.CommandSenderType.MouseDown);
                return;
            }

            (CAMShapeTool part, int connectionIndex) = hit;
            CAMShapeTool copy = (CAMShapeTool)part.Clone();
            List<ConnectionData> connections = (copy.CAMShapeParam.ConnectionDataContainer ?? throw new UnreachableException("ConnectionDataContainer has no value.")).ConnectionsList;
            if (connectionIndex >= connections.Count ||
                ConnectPartCommandHelper.DeletePartConnectionV2(copy, connections[connectionIndex]) is not { Count: > 0 } pieces)
            {
                return;
            }

            foreach (CAMShapeTool piece in pieces)
            {
                RegisterSplitPart(canvas, piece);
            }
            ToolPath toolPath = canvas.ToolPath;
            int leadIndex = toolPath.FindLeadPointIndex(part.CAMShapeParam.RequireClosedShapeOuterLayer());
            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (leadIndex != -1)
            {
                toolPath.RemoveAt(leadIndex);
            }
            canvas.DataModel.DeleteObject(part);
            canvas.DataModel.AddObjects(canvas.DataModel.ActiveLayer, [.. pieces]);
            foreach (CAMShapeTool piece in pieces)
            {
                piece.IsSelected = false;
            }
            canvas.DataModel.RemoveSelectedObjects();
            canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            canvas.DoInvalidate();
        }

        private static (CAMShapeTool Part, int ConnectionIndex)? FindConnectionAt(CamCanvas canvas, UnitPoint position)
        {
            foreach (CAMShapeTool part in canvas.DataModel.DrawingObjects.OfType<CAMShapeTool>())
            {
                ConnectionDataContainer? container = part.CAMShapeParam.ConnectionDataContainer;
                if (container.IsNullOrEmpty())
                {
                    continue;
                }
                List<ConnectionData> connections = container.ConnectionsList;
                for (int index = 0; index < connections.Count; index++)
                {
                    ConnectionData connection = connections[index];
                    if (connection.ConnectionLine1 is { } first && connection.ConnectionLine2 is { } second &&
                        (first.PointInObject(canvas, position) || second.PointInObject(canvas, position)))
                    {
                        return (part, index);
                    }
                }
            }
            return null;
        }

        private static void RegisterSplitPart(CamCanvas canvas, CAMShapeTool part)
        {
            if (canvas.PartsCollection.Any(info => Equals(info.Data, part.Data)))
            {
                return;
            }

            CAMShapeTool copy = (CAMShapeTool)part.Clone();
            ConnectionDataContainer? connections = copy.CAMShapeParam.ConnectionDataContainer;
            if (connections.IsNullOrEmpty() || connections.ParticipantCamShapes is not { Count: > 0 } participants)
            {
                return;
            }
            List<LineTool> lines = [.. connections.ConnectionsList.SelectMany(connection => new[] { connection.RequireConnectionLine1(), connection.RequireConnectionLine2() })];
            ConnectedPartInfo partInfo = PartPanelHelper.CreateConnectedPart(copy, participants, lines, canvas);
            partInfo.NestedParts = 1;
            CommonCanvas.Dispatcher.EnsureUIThread(() => canvas.PartsCollection.Add(partInfo));
        }
    }
}
