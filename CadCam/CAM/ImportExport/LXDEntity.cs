using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.ImportExport
{
    internal class LXDEntity(CommonEnums.EShape eShape1)
    {
        public CommonEnums.EShape ShapeType { get; } = eShape1;

        public List<LXDCoordinates> CordinateList { get; set; } = [];

        public void AddCordinate(UnitPoint unitPoint0)
        {
            CordinateList.Add(new LXDCoordinates(unitPoint0));
        }

        public void AddCordinate(UnitPoint unitPoint0, double double0)
        {
            CordinateList.Add(new LXDCoordinates(unitPoint0, double0));
        }
    }
}
