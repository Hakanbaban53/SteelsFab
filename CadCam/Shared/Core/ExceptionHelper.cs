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
        public static void LogError(string string0, Exception exception0, bool bool0 = false)
        {
            InvalidOperationException exception_1 = new(string0, exception0);
            LogError(exception_1, bool0);
        }

        public static void LogError(Exception exception0, bool bool0)
        {
            if (bool0)
            {
                Smethod1(exception0);
            }
            else
            {
                LogError(exception0);
            }
        }

        public static void LogError(Exception exception0)
        {
            ArgumentNullException.ThrowIfNull(exception0);
            try
            {
                string text = ApplicationPaths.CreateLogsDirectory();
                string path = DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-tt-fffff", System.Globalization.CultureInfo.CurrentCulture);
                string text2 = Path.Combine(text, path);
                if (File.Exists(text2))
                {
                    text2 += DateTime.Now.ToString("fffff", System.Globalization.CultureInfo.CurrentCulture);
                }
                using FileStream stream = new(text2, FileMode.Create, FileAccess.Write, FileShare.Read);
                using StreamWriter streamWriter = new(stream);
                string value = Smethod0(exception0);
                streamWriter.Write(value);
                streamWriter.Flush();
                streamWriter.Close();
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
            }
        }

        private static string Smethod0(Exception exception_0)
        {
            Assembly assembly = Assembly.GetExecutingAssembly() ?? Assembly.GetEntryAssembly() ?? Assembly.GetCallingAssembly();
            string value = $"Version : {assembly.GetName().Version} {Environment.NewLine}";
            StringBuilder stringBuilder = new(value);
            _ = stringBuilder.AppendLine(exception_0.ToString());
            _ = stringBuilder.AppendLine("------------StackTrace-----------");
            _ = stringBuilder.AppendLine(exception_0.StackTrace);
            while (exception_0.InnerException != null)
            {
                exception_0 = exception_0.InnerException;
                _ = stringBuilder.AppendLine();
                _ = stringBuilder.AppendLine();
                _ = stringBuilder.AppendLine(exception_0.ToString());
                _ = stringBuilder.AppendLine("------------Inner Exception StackTrace-----------");
                _ = stringBuilder.AppendLine(exception_0.StackTrace);
            }
            _ = stringBuilder.AppendLine();
            _ = stringBuilder.AppendLine(System.Globalization.CultureInfo.CurrentCulture, $"{RuntimeInformation.OSDescription} - {RuntimeInformation.OSArchitecture}");
            _ = stringBuilder.AppendLine("---------------------------------------------------------------------------------");
            _ = stringBuilder.AppendLine(RuntimeInformation.FrameworkDescription);
            _ = stringBuilder.AppendLine("---------------------------------------------------------------------------------");
            return stringBuilder.ToString();
        }

        private static void Smethod1(Exception exception_0)
        {
            string string_ = Smethod0(exception_0);
            LogErrorWithCreateFileByDate(string_, bool0: true);
        }

        public static void LogErrorWithCreateFileByDate(string string0, bool bool0 = false)
        {
            string text = ApplicationPaths.CreateLogsDirectory();
            try
            {
                if (!Directory.Exists(text))
                {
                    _ = Directory.CreateDirectory(text);
                }
                string path = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CurrentCulture);
                string path2 = Path.Combine(text, path);
                using FileStream stream = new(path2, FileMode.Append, FileAccess.Write, FileShare.Read);
                using StreamWriter streamWriter = new(stream);
                streamWriter.WriteLine(string0);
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
                if (bool0 && Debugger.IsAttached)
                {
                    Debugger.Break();
                }
            }
        }
    }
}
