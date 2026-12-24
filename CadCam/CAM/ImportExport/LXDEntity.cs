using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.ImportExport
{
    internal class LXDEntity(CommonEnums.eShape eShape1)
    {
        public CommonEnums.eShape ShapeType { get; } = eShape1;

        public List<LXDCordinates> CordinateList { get; set; } = [];

        public void AddCordinate(UnitPoint unitPoint0)
        {
            CordinateList.Add(new LXDCordinates(unitPoint0));
        }

        public void AddCordinate(UnitPoint unitPoint0, double double0)
        {
            CordinateList.Add(new LXDCordinates(unitPoint0, double0));
        }
    }
}
