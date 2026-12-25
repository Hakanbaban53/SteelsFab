using System;
using Avalonia.Threading;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class AsyncHelper
    {
        internal static void EnsureUIThread(this Dispatcher dispatcher, Action action,
            DispatcherPriority? priority = null)
        {
            if (!dispatcher.CheckAccess())
            {
                dispatcher.Post(action, priority ?? DispatcherPriority.Normal);
            }
            else if (priority is { } requestedPriority)
            {
                dispatcher.Invoke(action, requestedPriority);
            }
            else
            {
                action();
            }
        }

        internal static void EnsureUIThreadSync(this Dispatcher dispatcher, Action action)
        {
            EnsureUIThreadSync(dispatcher, action, DispatcherPriority.Background);
        }

        private static void EnsureUIThreadSync(Dispatcher dispatcher, Action action, DispatcherPriority priority)
        {
            if (dispatcher.CheckAccess())
            {
                action();
            }
            else
            {
                dispatcher.Invoke(action, priority);
            }
        }
    }
}
