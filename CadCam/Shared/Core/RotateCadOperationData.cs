namespace SteelsFab.CadCam.Shared.Core
{
    internal class RotateCadOperationData
    {
        private UnitPoint unitPoint;

        [LocalizedDisplayName("RotationAngle")]
        public double RotationAngle { get; set; }

        [LocalizedDisplayName("ReferencePoint")]
        public UnitPoint ReferencePoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }
    }
}
