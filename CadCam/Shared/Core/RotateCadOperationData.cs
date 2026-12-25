namespace SteelsFab.CadCam.Shared.Core
{
    internal class RotateCadOperationData
    {
        private UnitPoint unitPoint_0;

        [LocalizedDisplayName("RotationAngle")]
        public double RotationAngle { get; set; }

        [LocalizedDisplayName("ReferencePoint")]
        public UnitPoint ReferencePoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }
    }
}
