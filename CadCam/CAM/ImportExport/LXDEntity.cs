using System.Collections.Generic;

namespace SteelsCAM.CadCam
{
    public class LXDEntity(CommonEnums.eShape eShape_1)
    {
        public CommonEnums.eShape ShapeType { get; } = eShape_1;

        public List<LXDCordinates> CordinateList { get; set; }

        public void AddCordinate(UnitPoint unitPoint_0)
        {
            CordinateList ??= [];
            CordinateList.Add(new LXDCordinates(unitPoint_0));
        }

        public void AddCordinate(UnitPoint unitPoint_0, double double_0)
        {
            CordinateList ??= [];
            CordinateList.Add(new LXDCordinates(unitPoint_0, double_0));
        }
    }
}
