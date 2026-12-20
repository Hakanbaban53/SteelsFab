using System;
using System.IO;
using System.Reflection;
using System.Text;

using SteelsCAM.Data;

namespace CommonHelpers
{
    public static class ExceptionHelper
    {
        public static void LogError(Exception exception0)
        {
            try
            {
                string text = ApplicationPaths.CreateLogsDirectory();
                string path = DateTime.Now.ToString("yyyy-MM-dd-hh-mm-ss-tt-fffff");
                string text2 = Path.Combine(text, path);
                if (File.Exists(text2))
                {
                    text2 += DateTime.Now.ToString("fffff");
                }
                using FileStream stream = new(text2, FileMode.Create, FileAccess.Write, FileShare.Read);
                using StreamWriter streamWriter = new(stream);
                string value = smethod_0(exception0);
                streamWriter.Write(value);
                streamWriter.Flush();
                streamWriter.Close();
            }
            catch
            {
            }
        }

        private static string smethod_0(Exception exception_0)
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
