using System;

namespace SteelsCAM.Desktop.Windows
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
