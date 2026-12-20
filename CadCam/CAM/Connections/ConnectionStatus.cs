using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class ConnectionStatus
    {
        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private bool bool_1;

        public bool IsConnected
        {
            get
            {
                if (IsFirstPointConnected)
                {
                    return IsLastPointConnected;
                }
                return false;
            }
        }

        public bool IsFirstPointConnected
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

        public bool IsLastPointConnected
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
