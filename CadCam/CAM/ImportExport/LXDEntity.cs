using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class LXDEntity
    {
        private CommonEnums.eShape eShape_0;

        private List<LXDCordinates> list_0;

        public CommonEnums.eShape ShapeType => eShape_0;

        public List<LXDCordinates> CordinateList
        {
            get
            {
                return list_0;
            }
            set
            {
                list_0 = value;
            }
        }

        public LXDEntity(CommonEnums.eShape eShape_1)
        {
            eShape_0 = eShape_1;
        }

        public void AddCordinate(UnitPoint unitPoint_0)
        {
            if (list_0 == null)
            {
                list_0 = new List<LXDCordinates>();
            }
            list_0.Add(new LXDCordinates(unitPoint_0));
        }

        public void AddCordinate(UnitPoint unitPoint_0, double double_0)
        {
            if (list_0 == null)
            {
                list_0 = new List<LXDCordinates>();
            }
            list_0.Add(new LXDCordinates(unitPoint_0, double_0));
        }
    }
}
