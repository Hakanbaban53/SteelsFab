using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class OverlapErrorToolData : ErrorToolData
    {
        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        public bool IsFullOverlap
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public UnitPoint TargetPoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }

        public OverlapErrorToolData(bool bool_1, UnitPoint unitPoint_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
            : base(ErrorToolType.Overlapping)
        {
            IsFullOverlap = bool_1;
            TargetPoint = unitPoint_1;
            ShapesToCheck.Add(idrawObject_0);
            ShapesToCheck.Add(idrawObject_1);
        }
    }
}
