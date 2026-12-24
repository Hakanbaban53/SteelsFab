using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class RotateCadOperationData
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        [LocalizedDisplayName("RotationAngle")]
        public double RotationAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [LocalizedDisplayName("ReferencePoint")]
        public UnitPoint ReferencePoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }
    }
}
