using System;

namespace SteelsCAM.Desktop
{
    internal static class MemoryManager
    {
        public static void Clean()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }
    }
}
