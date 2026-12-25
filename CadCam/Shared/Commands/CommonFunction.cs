using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Threading;
using Avalonia.Input;
using SteelsFab.CommonResources;
using SteelsFab.Data;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal static class CommonFunction
    {
        public static readonly string DefaultDXFOutputDirectory = ApplicationPaths.DefaultOutputDirectory("DXF");

        public static readonly string DefaultGCodeOutputDirectory = ApplicationPaths.DefaultOutputDirectory("GCode");

        public static readonly string DefaultESSIOutputDirectory = ApplicationPaths.DefaultOutputDirectory("ESSI");

        private static readonly ResourceManager resourceManager = CustomResourceManager.CResourceManager();

        public static string GetUIMessage(string string0)
        {
            return resourceManager.GetString(string0, Thread.CurrentThread.CurrentUICulture) ?? throw new MissingManifestResourceException(string0);
        }

        public static string? GetUIMessageByCurrentSettingLanguage(string string0)
        {
            return resourceManager.GetString(string0, GetInterfaceCulture(Configuration.GetConfiguration().CurrentLanguage));
        }

        internal static CultureInfo GetInterfaceCulture(CommonEnums.ELanguare language)
        {
            return CultureInfo.GetCultureInfo(language switch
            {
                CommonEnums.ELanguare.Turkey => "tr-TR",
                CommonEnums.ELanguare.Russian => "ru-RU",
                CommonEnums.ELanguare.Hungarian => "hu-HU",
                CommonEnums.ELanguare.Polish => "pl-PL",
                CommonEnums.ELanguare.Arabic => "ar-AE",
                CommonEnums.ELanguare.Portugese => "pt-PT",
                CommonEnums.ELanguare.Spanish => "es-ES",
                CommonEnums.ELanguare.German => "de-DE",
                CommonEnums.ELanguare.English => "en-US",
                _ => "en-US"
            });
        }

        public static void HandleSelection(ICollection<IDrawObject> icollection0, CommonCanvas wpfcommonCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            bool flag = wpfcommonCanvas0.InputModifiers == KeyModifiers.Shift;
            bool flag2 = wpfcommonCanvas0.InputModifiers == KeyModifiers.Control;
            bool flag3 = false;
            int num = 0;
            if (icollection0 != null)
            {
                num = icollection0.Count;
            }
            bool flag4 = wpfcommonCanvas0.DataModel.SelectedObjects.Any();
            if (flag2 && num > 0)
            {
                flag3 = true;
                ArgumentNullException.ThrowIfNull(icollection0);
                foreach (IDrawObject item in icollection0)
                {
                    if (((DataModel)wpfcommonCanvas0.DataModel).IsObjectSelected(item))
                    {
                        wpfcommonCanvas0.DataModel.RemoveFromSelectedObjectList(item);
                    }
                    else
                    {
                        wpfcommonCanvas0.DataModel.AddObjectToSelectedList(item);
                    }
                }
            }
            if (flag && num > 0)
            {
                flag3 = true;
                ArgumentNullException.ThrowIfNull(icollection0);
                foreach (IDrawObject drawobject in icollection0)
                {
                    wpfcommonCanvas0.DataModel.AddObjectToSelectedList(drawobject);
                }
            }
            if (!flag && !flag2 && num > 0)
            {
                flag3 = true;
                ArgumentNullException.ThrowIfNull(icollection0);
                wpfcommonCanvas0.DataModel.RemoveSelectedObjects();
                foreach (IDrawObject drawObject in icollection0)
                {
                    wpfcommonCanvas0.DataModel.AddObjectToSelectedList(drawObject);
                }
            }
            if (!flag && !flag2 && num == 0 && flag4)
            {
                flag3 = true;
                wpfcommonCanvas0.DataModel.RemoveSelectedObjects();
            }
            if (flag3)
            {
                wpfcommonCanvas0.DoInvalidate();
            }
        }

        public static bool GetOutputDirectory(CommandEnums.OutputFileType outputFileType0, string exportDirectoryPath, ref string outputDirectory, ref string? outputFilePrefix)
        {
            CommonEnums.FileExtension extension = outputFileType0 switch
            {
                CommandEnums.OutputFileType.DXF => CommonEnums.FileExtension.DXF,
                CommandEnums.OutputFileType.ESSI => CommonEnums.FileExtension.ESSI,
                CommandEnums.OutputFileType.GCode => CommonEnums.FileExtension.GCODE,
                _ => throw new ArgumentOutOfRangeException(nameof(outputFileType0))
            };
            string? fileName = FileManager.SelectSaveFile(exportDirectoryPath, string.Empty, extension);
            if (fileName == null)
            {
                return false;
            }

            outputDirectory = Path.GetDirectoryName(fileName) ?? throw new UnreachableException("A saved file has no directory.");
            outputFilePrefix += Path.GetFileNameWithoutExtension(fileName);
            return true;
        }

        public static string GetOutputDirectory(CommandEnums.OutputFileType outputFileType0, string empty)
        {
            string text = string.Empty;
            try
            {
                text = outputFileType0 switch
                {
                    CommandEnums.OutputFileType.DXF => string.IsNullOrEmpty(empty) ? DefaultDXFOutputDirectory : empty,
                    CommandEnums.OutputFileType.ESSI => string.IsNullOrEmpty(empty) ? DefaultESSIOutputDirectory : empty,
                    CommandEnums.OutputFileType.GCode => string.IsNullOrEmpty(empty) ? DefaultGCodeOutputDirectory : empty,
                    _ => string.Empty,
                };
                if (!Directory.Exists(text))
                {
                    _ = Directory.CreateDirectory(text);
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return text;
        }
    }
}
