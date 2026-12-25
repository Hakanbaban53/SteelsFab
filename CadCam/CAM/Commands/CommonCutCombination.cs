using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CommonCutCombination
    {
        public CAMShapeTool? SelectedCamShape { get; set; }

        public LineTool? SelectedLine { get; set; }

        public CAMShapeTool? DestinationCamShape { get; set; }

        public LineTool? DestinationLine { get; set; }
    }
}
