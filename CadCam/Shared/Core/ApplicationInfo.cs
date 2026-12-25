namespace SteelsFab.CadCam.Shared.Core
{
    internal static class ApplicationInfo
    {
        public static CommonEnums.EApplicationMode ApplicationMode { get; set; }

        static ApplicationInfo()
        {
            ApplicationMode = CommonEnums.EApplicationMode.CAD;
        }

        public static bool IsCam()
        {
            return ApplicationMode == CommonEnums.EApplicationMode.CAM;
        }

        public static bool IsCad()
        {
            return ApplicationMode == CommonEnums.EApplicationMode.CAD;
        }

        public static bool IsPipeCAM()
        {
            return ApplicationMode == CommonEnums.EApplicationMode.PipeCam;
        }
    }
}
