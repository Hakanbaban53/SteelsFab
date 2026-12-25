using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using SteelsFab.Data;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class ExceptionHelper
    {
        public static void LogError(string message, Exception exception, bool appendToDailyLog = false)
        {
            InvalidOperationException wrapped = new(message, exception);
            LogError(wrapped, appendToDailyLog);
        }

        public static void LogError(Exception exception, bool appendToDailyLog)
        {
            if (appendToDailyLog)
            {
                AppendToDailyLog(exception);
            }
            else
            {
                LogError(exception);
            }
        }

        public static void LogError(Exception exception)
        {
            ArgumentNullException.ThrowIfNull(exception);
            try
            {
                string directory = ApplicationPaths.CreateLogsDirectory();
                string fileName = DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-tt-fffff", System.Globalization.CultureInfo.CurrentCulture);
                string filePath = Path.Combine(directory, fileName);
                if (File.Exists(filePath))
                {
                    filePath += DateTime.Now.ToString("fffff", System.Globalization.CultureInfo.CurrentCulture);
                }
                using FileStream stream = new(filePath, FileMode.Create, FileAccess.Write, FileShare.Read);
                using StreamWriter streamWriter = new(stream);
                string report = FormatException(exception);
                streamWriter.Write(report);
                streamWriter.Flush();
                streamWriter.Close();
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
            }
        }

        private static string FormatException(Exception exception)
        {
            Assembly assembly = Assembly.GetExecutingAssembly() ?? Assembly.GetEntryAssembly() ?? Assembly.GetCallingAssembly();
            string header = $"Version : {assembly.GetName().Version} {Environment.NewLine}";
            StringBuilder stringBuilder = new(header);
            _ = stringBuilder.AppendLine(exception.ToString());
            _ = stringBuilder.AppendLine("------------StackTrace-----------");
            _ = stringBuilder.AppendLine(exception.StackTrace);
            while (exception.InnerException != null)
            {
                exception = exception.InnerException;
                _ = stringBuilder.AppendLine();
                _ = stringBuilder.AppendLine();
                _ = stringBuilder.AppendLine(exception.ToString());
                _ = stringBuilder.AppendLine("------------Inner Exception StackTrace-----------");
                _ = stringBuilder.AppendLine(exception.StackTrace);
            }
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine(System.Globalization.CultureInfo.CurrentCulture, $"{RuntimeInformation.OSDescription} - {RuntimeInformation.OSArchitecture}");
            _ = stringBuilder.AppendLine("---------------------------------------------------------------------------------");
            _ = stringBuilder.AppendLine(RuntimeInformation.FrameworkDescription);
            _ = stringBuilder.AppendLine("---------------------------------------------------------------------------------");
            return stringBuilder.ToString();
        }

        private static void AppendToDailyLog(Exception exception)
        {
            string report = FormatException(exception);
            LogErrorWithCreateFileByDate(report, breakIfDebugging: true);
        }

        public static void LogErrorWithCreateFileByDate(string message, bool breakIfDebugging = false)
        {
            string directory = ApplicationPaths.CreateLogsDirectory();
            try
            {
                if (!Directory.Exists(directory))
                {
                    _ = Directory.CreateDirectory(directory);
                }
                string fileName = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CurrentCulture);
                string filePath = Path.Combine(directory, fileName);
                using FileStream stream = new(filePath, FileMode.Append, FileAccess.Write, FileShare.Read);
                using StreamWriter streamWriter = new(stream);
                streamWriter.WriteLine(message);
                streamWriter.Flush();
                streamWriter.Close();
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                if (Debugger.IsAttached)
                {
                    Debugger.Break();
                }
            }
            finally
            {
                if (breakIfDebugging && Debugger.IsAttached)
                {
                    Debugger.Break();
                }
            }
        }
    }
}
