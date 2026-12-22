using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class DeletePartConnectionAllCommand : BaseCommand
    {
        public override void Execute()
        {
            Method0();
        }

        private void Method0()
        {
            CurrentCanvas.SetCommand(CommonEnums.eCommandType.None);
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            List<CAMShapeTool> selectedCAMShapes = wPFCamCanvas.GetSelectedCAMShapes();
            Dictionary<CAMShapeTool, ConnectedPartInfo> dictionary = [];
            Dictionary<CAMShapeTool, int> dictionary2 = [];
            for (int i = 0; i < selectedCAMShapes.Count; i++)
            {
                CAMShapeTool camshapeTool_0 = selectedCAMShapes[i];
                IPartInfo? partInfo = wPFCamCanvas.PartsCollection.FirstOrDefault(ipartInfo_0 => string.Equals(ipartInfo_0.Data.ToUpperInvariant(), camshapeTool_0.Data.ToString().ToUpperInvariant(), System.StringComparison.Ordinal));
                if (partInfo == null)
                {
                    continue;
                }
                if (partInfo is ConnectedPartInfo connectedPartInfo)
                {
                    int num = wPFCamCanvas.ToolPath.FindLeadPointIndex(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                    if (num != -1)
                    {
                        dictionary2.Add(camshapeTool_0, num);
                    }
                    dictionary.Add(camshapeTool_0, connectedPartInfo);
                }
                else
                {
                    selectedCAMShapes.RemoveAt(i);
                    i--;
                }
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            for (int num2 = 0; num2 < dictionary.Count; num2++)
            {
                KeyValuePair<CAMShapeTool, ConnectedPartInfo> keyValuePair_0 = dictionary.ElementAt(num2);
                ConnectedPartInfo value = keyValuePair_0.Value;
                CAMShapeTool key = keyValuePair_0.Key;
                KeyValuePair<CAMShapeTool, int> keyValuePair = dictionary2.FirstOrDefault(keyValuePair2 => keyValuePair2.Key == keyValuePair_0.Key);
                if (keyValuePair.Key != null)
                {
                    if (keyValuePair.Value < 0 || keyValuePair.Value >= wPFCamCanvas.ToolPath.Count)
                    {
                        continue;
                    }
                    wPFCamCanvas.ToolPath.RemoveAt(keyValuePair.Value);
                }
                if (key.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    Method2(key, value);
                }
                else
                {
                    method_1(key);
                }
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CurrentCanvas.DoInvalidate();
        }

        private void method_1(CAMShapeTool camshapeTool_0)
        {
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
            List<CAMShapeTool> participantCamShapes = cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes;
            if (participantCamShapes != null && participantCamShapes.Count > 0)
            {
                for (int i = 0; i < participantCamShapes.Count; i++)
                {
                    CutEdgeNotCutEdgeHelper.Smethod17(participantCamShapes[i]);
                }
            }
            CurrentCanvas.DataModel.DeleteObject(camshapeTool_0);
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, [.. (IEnumerable<IDrawObject>?)participantCamShapes]);
            participantCamShapes.ForEach(cAMShapeTool2 =>
            {
                cAMShapeTool2.IsSelected = false;
            });
        }

        private void Method2(CAMShapeTool camshapeTool_0, ConnectedPartInfo connectedPartInfo_0)
        {
            List<CAMShapeTool> list = ConnectPartCommandHelper.DeletePartConnection(camshapeTool_0, connectedPartInfo_0);
            if (list.Count == 0)
            {
                return;
            }
            if (list != null && list.Count > 0)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    CutEdgeNotCutEdgeHelper.Smethod17(list[i]);
                }
            }
            CurrentCanvas.DataModel.DeleteObject(camshapeTool_0);
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, [.. (IEnumerable<IDrawObject>?)list]);
            list.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.IsSelected = false;
            });
        }

    }
}
