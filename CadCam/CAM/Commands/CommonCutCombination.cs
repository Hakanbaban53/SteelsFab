using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class CommonCutCombination
    {
        public CAMShapeTool? SelectedCamShape { get; set; }

        public LineTool? SelectedLine { get; set; }

        public CAMShapeTool? DestinationCamShape { get; set; }

        public LineTool? DestinationLine { get; set; }
    }
}
