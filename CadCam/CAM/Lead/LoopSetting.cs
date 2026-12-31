namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LoopSetting
    {
        private double _radius = 5.0;

        public double Radius
        {
            get => _radius; set => _radius = (value == 0.0) ? 5.0 : value;
        }

        public bool IsArc { get; set; }

        public static LoopSetting DefaultSetting()
        {
            LoopSetting loopSetting = new()
            {
                IsArc = false
            };
            return loopSetting;
        }
    }
}
