namespace SteelsFab.CadCam.Shared.Core
{
    internal class SnapPointData
    {
        public CommonEnums.SnapPointMode Mode { get; set; }

        public ISnapPoint? SnapPoint { get; set; }
    }
}
