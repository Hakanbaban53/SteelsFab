using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.ImportExport
{
    internal class LXDEntity(CommonEnums.EShape eShape1)
    {
        public CommonEnums.EShape ShapeType { get; } = eShape1;

        public List<LXDCoordinates> CordinateList { get; set; } = [];

        public void AddCordinate(UnitPoint unitPoint)
        {
            CordinateList.Add(new LXDCoordinates(unitPoint));
        }

        public void AddCordinate(UnitPoint unitPoint, double double0)
        {
            CordinateList.Add(new LXDCoordinates(unitPoint, double0));
        }
    }
}
