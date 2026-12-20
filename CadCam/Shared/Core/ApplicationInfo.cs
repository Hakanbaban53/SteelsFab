namespace SteelsCAM.CadCam
{
    public class ApplicationInfo
    {
        public static CommonEnums.eApplicationMode applicationMode;

        public static CommonEnums.eApplicationMode ApplicationMode
        {
            get => applicationMode;
            set
            {
                applicationMode = value;
            }
        }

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
