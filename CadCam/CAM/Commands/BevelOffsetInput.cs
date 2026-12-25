namespace SteelsFab.CadCam.CAM.Commands
{
    internal class BevelOffsetInput
    {
        public double TopAngle { get; set; }

        public double TopHeight { get; set; }

        public double BottomAngle { get; set; }

        public double BottomHeight { get; set; }

        public double SideHeight { get; set; }

        public int Mode { get; set; }

        public int Type { get; set; }
    }
}
