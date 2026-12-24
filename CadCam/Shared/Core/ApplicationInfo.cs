namespace SteelsCAM.CadCam.Shared.Core
{
    internal static class ApplicationInfo
    {
        public static CommonEnums.eApplicationMode ApplicationMode { get; set; }

        static ApplicationInfo()
        {
            ApplicationMode = CommonEnums.eApplicationMode.CAD;
        }

        public static bool IsCam()
        {
            return ApplicationMode == CommonEnums.eApplicationMode.CAM;
        }

        public static bool IsCad()
        {
            return ApplicationMode == CommonEnums.eApplicationMode.CAD;
        }

        public static bool IsPipeCAM()
        {
            return ApplicationMode == CommonEnums.eApplicationMode.PipeCam;
        }
    }
}
