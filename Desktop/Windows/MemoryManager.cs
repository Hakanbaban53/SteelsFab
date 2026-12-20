using System;

namespace SteelsCAM.Desktop
{
    public class MemoryManager
    {
        public static void Clean()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }
    }
}
