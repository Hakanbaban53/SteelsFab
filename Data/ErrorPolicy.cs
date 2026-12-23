using System;

namespace SteelsCAM.Data
{
    /// <summary>Decides which errors an operation boundary may handle.</summary>
    public static class ErrorPolicy
    {
        /// <summary>Returns whether the application can report the error and keep running.</summary>
        /// <param name="error">The error that reached the boundary.</param>
        /// <returns><see langword="false"/> for errors that leave the process unreliable.</returns>
        public static bool IsRecoverable(Exception error)
        {
            return error is not (OutOfMemoryException or InsufficientExecutionStackException or AccessViolationException);
        }
    }
}
