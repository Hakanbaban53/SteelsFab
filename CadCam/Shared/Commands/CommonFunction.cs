using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Threading;
using Avalonia.Input;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CommonResources;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam.Command
{
    public static class CommonFunction
    {
        public static readonly string DefaultDXFOutputDirectory = ApplicationPaths.DefaultOutputDirectory("DXF");

        public static readonly string DefaultGCodeOutputDirectory = ApplicationPaths.DefaultOutputDirectory("GCode");

        public static readonly string DefaultESSIOutputDirectory = ApplicationPaths.DefaultOutputDirectory("ESSI");

        private static readonly ResourceManager resourceManager_0 = CustomResourceManager.CResourceManager();

        public static string GetUIMessage(string string_0)
        {
            return resourceManager_0.GetString(string_0, Thread.CurrentThread.CurrentUICulture);
        }

        public static string GetUIMessageByCurrentSettingLanguage(string string_0)
        {
            CultureInfo culture = new("en-US");
            Configuration configuration = Configuration.GetConfiguration();
            switch (configuration.CurrentLanguage)
            {
                case CommonEnums.eLanguare.Turkey:
                    culture = new CultureInfo("tr-TR");
                    break;
                case CommonEnums.eLanguare.Russian:
                    culture = new CultureInfo("ru-RU");
                    break;
                case CommonEnums.eLanguare.Hungarian:
                    culture = new CultureInfo("hu-HU");
                    break;
                case CommonEnums.eLanguare.Polish:
                    culture = new CultureInfo("pl-PL");
                    break;
                case CommonEnums.eLanguare.Arabic:
                    culture = new CultureInfo("ar-AE");
                    break;
                case CommonEnums.eLanguare.Portugese:
                    culture = new CultureInfo("pt-PT");
                    break;
                case CommonEnums.eLanguare.Spanish:
                    culture = new CultureInfo("es-ES");
                    break;
                case CommonEnums.eLanguare.German:
                    culture = new CultureInfo("de-DE");
                    break;
            }
            return resourceManager_0.GetString(string_0, culture);
        }

        public static void HandleSelection(ICollection<IDrawObject> icollection_0, CommonCanvas wpfcommonCanvas_0)
        {
            bool flag = wpfcommonCanvas_0.InputModifiers == KeyModifiers.Shift;
            bool flag2 = wpfcommonCanvas_0.InputModifiers == KeyModifiers.Control;
            bool flag3 = false;
            int num = 0;
            if (icollection_0 != null)
            {
                num = icollection_0.Count;
            }
            bool flag4 = wpfcommonCanvas_0.DataModel.SelectedObjects.Any();
            if (flag2 && num > 0)
            {
                flag3 = true;
                foreach (IDrawObject item in icollection_0)
                {
                    if (((DataModel)wpfcommonCanvas_0.DataModel).IsObjectSelected(item))
                    {
                        wpfcommonCanvas_0.DataModel.RemoveFromSelectedObjectList(item);
                    }
                    else
                    {
                        wpfcommonCanvas_0.DataModel.AddObjectToSelectedList(item);
                    }
                }
            }
            if (flag && num > 0)
            {
                flag3 = true;
                foreach (IDrawObject item2 in icollection_0)
                {
                    wpfcommonCanvas_0.DataModel.AddObjectToSelectedList(item2);
                }
            }
            if (!flag && !flag2 && num > 0)
            {
                flag3 = true;
                wpfcommonCanvas_0.DataModel.RemoveSelectedObjects();
                foreach (IDrawObject item3 in icollection_0)
                {
                    wpfcommonCanvas_0.DataModel.AddObjectToSelectedList(item3);
                }
            }
            if (!flag && !flag2 && num == 0 && flag4)
            {
                flag3 = true;
                wpfcommonCanvas_0.DataModel.RemoveSelectedObjects();
            }
            if (flag3)
            {
                wpfcommonCanvas_0.DoInvalidate();
            }
        }

        public static bool GetOutputDirectory(CommandEnums.OutputFileType outputFileType_0, string string_0, ref string string_1, ref string string_2)
        {
            CommonEnums.FileExtension extension = outputFileType_0 switch
            {
                CommandEnums.OutputFileType.DXF => CommonEnums.FileExtension.DXF,
                CommandEnums.OutputFileType.ESSI => CommonEnums.FileExtension.ESSI,
                CommandEnums.OutputFileType.GCode => CommonEnums.FileExtension.GCODE,
                _ => throw new ArgumentOutOfRangeException(nameof(outputFileType_0))
            };
            string fileName = FileManager.SelectSaveFile(string_0, string.Empty, extension);
            if (fileName == null)
            {
                return false;
            }

            string_1 = Path.GetDirectoryName(fileName);
            string_2 += Path.GetFileNameWithoutExtension(fileName);
            return true;
        }

        public static string GetOutputDirectory(CommandEnums.OutputFileType outputFileType_0, string string_0)
        {
            string text = string.Empty;
            try
            {
                text = outputFileType_0 switch
                {
                    CommandEnums.OutputFileType.DXF => string.IsNullOrEmpty(string_0) ? DefaultDXFOutputDirectory : string_0,
                    CommandEnums.OutputFileType.ESSI => string.IsNullOrEmpty(string_0) ? DefaultESSIOutputDirectory : string_0,
                    CommandEnums.OutputFileType.GCode => string.IsNullOrEmpty(string_0) ? DefaultGCodeOutputDirectory : string_0,
                    _ => string.Empty,
                };
                if (!Directory.Exists(text))
                {
                    _ = Directory.CreateDirectory(text);
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return text;
        }
    }
}
