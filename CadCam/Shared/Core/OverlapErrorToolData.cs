using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class OverlapErrorToolData : ErrorToolData
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        public bool IsFullOverlap
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UnitPoint TargetPoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        public OverlapErrorToolData(bool bool1, UnitPoint unitPoint1, IDrawObject idrawObject0, IDrawObject idrawObject1)
            : base(ErrorToolType.Overlapping)
        {
            IsFullOverlap = bool1;
            TargetPoint = unitPoint1;
            ShapesToCheck.Add(idrawObject0);
            ShapesToCheck.Add(idrawObject1);
        }
    }
}
