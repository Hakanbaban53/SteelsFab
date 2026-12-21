namespace SteelsCAM.CadCam.CAM.Commands
{
    public class CommonCutCombination
    {
        public CAMShapeTool? SelectedCamShape { get; set; }

        public LineTool? SelectedLine { get; set; }

        public CAMShapeTool? DestinationCamShape { get; set; }

        public LineTool? DestinationLine { get; set; }
    }
}
