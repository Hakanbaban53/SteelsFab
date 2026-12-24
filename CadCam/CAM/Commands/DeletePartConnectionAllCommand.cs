using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Connections;
using SteelsCAM.CadCam.CAM.Toolpaths;
using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class DeletePartConnectionAllCommand : BaseCommand
    {
        public override void Execute()
        {
            if (CurrentCanvas is not CamCanvas canvas)
            {
                return;
            }

            canvas.SetCommand(CommonEnums.eCommandType.None);
            List<CAMShapeTool> selectedParts = canvas.GetSelectedCAMShapes();
            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (CAMShapeTool part in selectedParts)
            {
                if (part.Data?.ToString() is not { } partData)
                {
                    continue;
                }
                IPartInfo? partInfo = canvas.PartsCollection.FirstOrDefault(info =>
                    string.Equals(info.Data, partData, StringComparison.OrdinalIgnoreCase));
                if (partInfo is not ConnectedPartInfo connectedPart)
                {
                    continue;
                }

                List<CAMShapeTool> pieces = GetDisconnectedParts(part, connectedPart);
                if (pieces.Count == 0)
                {
                    continue;
                }
                foreach (CAMShapeTool piece in pieces)
                {
                    CutEdgeNotCutEdgeHelper.Smethod17(piece);
                    piece.IsSelected = false;
                }

                int leadIndex = canvas.ToolPath.FindLeadPointIndex(part.CAMShapeParam.RequireClosedShapeOuterLayer());
                if (leadIndex >= 0 && leadIndex < canvas.ToolPath.Count)
                {
                    canvas.ToolPath.RemoveAt(leadIndex);
                }
                canvas.DataModel.DeleteObject(part);
                canvas.DataModel.AddObjects(canvas.DataModel.ActiveLayer, [.. pieces]);
            }
            canvas.DataModel.RemoveSelectedObjects();
            canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            canvas.DoInvalidate();
        }

        private static List<CAMShapeTool> GetDisconnectedParts(CAMShapeTool part, ConnectedPartInfo partInfo)
        {
            ConnectionDataContainer? connections = part.CAMShapeParam.ConnectionDataContainer;
            if (connections.IsNullOrEmpty())
            {
                return ConnectPartCommandHelper.DeletePartConnection(part, partInfo);
            }
            if (connections.ParticipantCamShapes.IsNullOrEmpty())
            {
                return [];
            }

            CAMShapeTool copy = (CAMShapeTool)part.Clone();
            return (copy.CAMShapeParam.ConnectionDataContainer ?? throw new UnreachableException("ConnectionDataContainer has no value.")).ParticipantCamShapes ?? [];
        }
    }
}
