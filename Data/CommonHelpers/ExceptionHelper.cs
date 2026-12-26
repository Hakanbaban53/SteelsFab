using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

namespace SteelsFab.Data.CommonHelpers
{
    /// <summary>Writes application failures to the current profile's log directory.</summary>
    public static class ExceptionHelper
    {
        /// <summary>Records an exception and any nested causes.</summary>
        public static void LogError(Exception exception0)
        {
            ArgumentNullException.ThrowIfNull(exception0);

            try
            {
                string text = ApplicationPaths.CreateLogsDirectory();
                string path = DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-tt-fffff", CultureInfo.InvariantCulture);
                string logFilePath = Path.Combine(text, path);
                if (File.Exists(logFilePath))
                {
                    logFilePath += DateTime.Now.ToString("fffff", CultureInfo.InvariantCulture);
                }
                using FileStream stream = new(logFilePath, FileMode.Create, FileAccess.Write, FileShare.Read);
                using StreamWriter streamWriter = new(stream);
                string value = FormatException(exception0);
                streamWriter.Write(value);
                streamWriter.Flush();
                streamWriter.Close();
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
            }
        }

        private static string FormatException(Exception exception)
        {
            Assembly assembly = Assembly.GetExecutingAssembly() ?? Assembly.GetEntryAssembly() ?? Assembly.GetCallingAssembly();
            string value = $"Version : {assembly.GetName().Version} {Environment.NewLine}";
            StringBuilder stringBuilder = new(value);
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine(exception.ToString());
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine(exception.StackTrace);
            while (exception.InnerException != null)
            {
                exception = exception.InnerException;
                _ = stringBuilder.AppendLine();
                _ = stringBuilder.AppendLine();
                _ = stringBuilder.AppendLine(exception.ToString());
            }
            return stringBuilder.ToString();
        }
    }
}
