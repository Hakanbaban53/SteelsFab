using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

namespace SteelsCAM.Data.CommonHelpers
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
                string text2 = Path.Combine(text, path);
                if (File.Exists(text2))
                {
                    text2 += DateTime.Now.ToString("fffff", CultureInfo.InvariantCulture);
                }
                using FileStream stream = new(text2, FileMode.Create, FileAccess.Write, FileShare.Read);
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

        private static string FormatException(Exception exception_0)
        {
            Assembly assembly = Assembly.GetExecutingAssembly() ?? Assembly.GetEntryAssembly() ?? Assembly.GetCallingAssembly();
            string value = $"Version : {assembly.GetName().Version} {Environment.NewLine}";
            StringBuilder stringBuilder = new(value);
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine(exception_0.ToString());
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine(exception_0.StackTrace);
            while (exception_0.InnerException != null)
            {
                exception_0 = exception_0.InnerException;
                _ = stringBuilder.AppendLine();
                _ = stringBuilder.AppendLine();
                _ = stringBuilder.AppendLine(exception_0.ToString());
            }
            return stringBuilder.ToString();
        }
    }
}
