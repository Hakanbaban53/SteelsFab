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

        public static string GetUIMessage(string key)
        {
            return resourceManager.GetString(key, Thread.CurrentThread.CurrentUICulture) ?? throw new MissingManifestResourceException(key);
        }

        public static string? GetUIMessageByCurrentSettingLanguage(string key)
        {
            return resourceManager.GetString(key, GetInterfaceCulture(Configuration.GetConfiguration().CurrentLanguage));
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

        public static void HandleSelection(ICollection<IDrawObject> entries, CommonCanvas commonCanvas)
        {
            ArgumentNullException.ThrowIfNull(commonCanvas);
            bool flag = commonCanvas.InputModifiers == KeyModifiers.Shift;
            bool isControlPressed = commonCanvas.InputModifiers == KeyModifiers.Control;
            bool hasChanged = false;
            int num = 0;
            if (entries != null)
            {
                num = entries.Count;
            }
            bool hadSelection = commonCanvas.DataModel.SelectedObjects.Any();
            if (isControlPressed && num > 0)
            {
                hasChanged = true;
                ArgumentNullException.ThrowIfNull(entries);
                foreach (IDrawObject item in entries)
                {
                    if (((DataModel)commonCanvas.DataModel).IsObjectSelected(item))
                    {
                        commonCanvas.DataModel.RemoveFromSelectedObjectList(item);
                    }
                    else
                    {
                        commonCanvas.DataModel.AddObjectToSelectedList(item);
                    }
                }
            }
            if (flag && num > 0)
            {
                hasChanged = true;
                ArgumentNullException.ThrowIfNull(entries);
                foreach (IDrawObject drawobject in entries)
                {
                    commonCanvas.DataModel.AddObjectToSelectedList(drawobject);
                }
            }
            if (!flag && !isControlPressed && num > 0)
            {
                hasChanged = true;
                ArgumentNullException.ThrowIfNull(entries);
                commonCanvas.DataModel.RemoveSelectedObjects();
                foreach (IDrawObject drawObject in entries)
                {
                    commonCanvas.DataModel.AddObjectToSelectedList(drawObject);
                }
            }
            if (!flag && !isControlPressed && num == 0 && hadSelection)
            {
                hasChanged = true;
                commonCanvas.DataModel.RemoveSelectedObjects();
            }
            if (hasChanged)
            {
                commonCanvas.DoInvalidate();
            }
        }

        public static bool GetOutputDirectory(CommandEnums.OutputFileType outputFileType, string exportDirectoryPath, ref string outputDirectory, ref string? outputFilePrefix)
        {
            CommonEnums.FileExtension extension = outputFileType switch
            {
                CommandEnums.OutputFileType.DXF => CommonEnums.FileExtension.DXF,
                CommandEnums.OutputFileType.ESSI => CommonEnums.FileExtension.ESSI,
                CommandEnums.OutputFileType.GCode => CommonEnums.FileExtension.GCODE,
                _ => throw new ArgumentOutOfRangeException(nameof(outputFileType))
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

        public static string GetOutputDirectory(CommandEnums.OutputFileType outputFileType, string empty)
        {
            string text = string.Empty;
            try
            {
                text = outputFileType switch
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
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return text;
        }
    }
}
