using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class SelectedLeadPoint
    {
        [CompilerGenerated]
        private LeadPoint leadPoint_0;

        [CompilerGenerated]
        private LeadPoint leadPoint_1;

        [CompilerGenerated]
        private LeadPoint leadPoint_2;

        [CompilerGenerated]
        private LeadPoint leadPoint_3;

        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private int int_1;

        [CompilerGenerated]
        private BevelCuttingType bevelCuttingType_0;

        [CompilerGenerated]
        private bool bool_1;

        public LeadPoint OriginalLeadPoint
        {
            [CompilerGenerated]
            get
            {
                return leadPoint_0;
            }
            [CompilerGenerated]
            set
            {
                leadPoint_0 = value;
            }
        }

        public LeadPoint OriginalChildLeadPoint
        {
            [CompilerGenerated]
            get
            {
                return leadPoint_1;
            }
            [CompilerGenerated]
            set
            {
                leadPoint_1 = value;
            }
        }

        public LeadPoint LeadPoint
        {
            [CompilerGenerated]
            get
            {
                return leadPoint_2;
            }
            [CompilerGenerated]
            set
            {
                leadPoint_2 = value;
            }
        }

        public LeadPoint ChildLeadPoint
        {
            [CompilerGenerated]
            get
            {
                return leadPoint_3;
            }
            [CompilerGenerated]
            set
            {
                leadPoint_3 = value;
            }
        }

        public IDrawObject LeadObject
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_0;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_0 = value;
            }
        }

        public bool IsLeadOutSelected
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

        public int LeadPointIndex
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public int ChildLeadPointIndex
        {
            [CompilerGenerated]
            get
            {
                return int_1;
            }
            [CompilerGenerated]
            set
            {
                int_1 = value;
            }
        }

        public BevelCuttingType Type
        {
            [CompilerGenerated]
            get
            {
                return bevelCuttingType_0;
            }
            [CompilerGenerated]
            set
            {
                bevelCuttingType_0 = value;
            }
        }

        public bool IsOuterCloseShapeLead
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }
    }
}
