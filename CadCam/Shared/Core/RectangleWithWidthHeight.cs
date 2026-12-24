using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class RectangleWithWidthHeight
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        [LocCategory("Size")]
        [LocalizedDisplayName("Height")]
        public double Height
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("Width")]
        [LocCategory("Size")]
        public double Width
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("Angle")]
        public double Angle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [Browsable(false)]
        [LocalizedDisplayName("StartPoint")]
        public UnitPoint StartPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        public RectangleWithWidthHeight()
        {
            Height = 100.0;
            Width = 100.0;
            Angle = 0.0;
            StartPoint = new UnitPoint(0.0, 0.0);
        }

        public RectangleWithWidthHeight(UnitPoint unitPoint1)
        {
            Height = 100.0;
            Width = 100.0;
            Angle = 0.0;
            StartPoint = unitPoint1;
        }
    }
}
