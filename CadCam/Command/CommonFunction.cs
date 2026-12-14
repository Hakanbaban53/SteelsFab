using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Windows.Forms;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CommonResources;

namespace SteelsCAM.CadCam.Command;

public static class CommonFunction
{
	public static readonly string ApplicationPath = Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location)
		?? AppDomain.CurrentDomain.BaseDirectory;

	public static readonly string DefaultDXFOutputDirectory = Path.Combine(ApplicationPath, "Temp\\DXF");

	public static readonly string DefaultGCodeOutputDirectory = Path.Combine(ApplicationPath, "Temp\\GCode");

	public static readonly string DefaultESSIOutputDirectory = Path.Combine(ApplicationPath, "Temp\\ESSI");

	private static readonly ResourceManager resourceManager_0 = CustomResourceManager.CResourceManager();

	public static string GetUIMessage(string string_0)
	{
		return resourceManager_0.GetString(string_0, Thread.CurrentThread.CurrentUICulture);
	}

	public static string GetUIMessageByCurrentSettingLanguage(string string_0)
	{
		CultureInfo culture = new CultureInfo("en-US");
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

	public static void HandleSelection(ICollection<IDrawObject> icollection_0, WPFCommonCanvas wpfcommonCanvas_0)
	{
		bool flag = Control.ModifierKeys == Keys.Shift;
		bool flag2 = Control.ModifierKeys == Keys.Control;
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
		SaveFileDialog saveFileDialog2;
		switch (outputFileType_0)
		{
		default:
		{
			SaveFileDialog saveFileDialog5 = new SaveFileDialog();
			saveFileDialog5.AddExtension = false;
			saveFileDialog5.InitialDirectory = string_0;
			saveFileDialog2 = saveFileDialog5;
			break;
		}
		case CommandEnums.OutputFileType.DXF:
		{
			SaveFileDialog saveFileDialog4 = new SaveFileDialog();
			saveFileDialog4.AddExtension = false;
			saveFileDialog4.InitialDirectory = string_0;
			saveFileDialog4.Filter = "DXF Files .DXF|*.DXF";
			saveFileDialog2 = saveFileDialog4;
			break;
		}
		case CommandEnums.OutputFileType.ESSI:
		{
			SaveFileDialog saveFileDialog3 = new SaveFileDialog();
			saveFileDialog3.AddExtension = false;
			saveFileDialog3.InitialDirectory = string_0;
			saveFileDialog3.Filter = "ESSI Files .mpg|*.mpg";
			saveFileDialog2 = saveFileDialog3;
			break;
		}
		case CommandEnums.OutputFileType.GCode:
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.AddExtension = false;
			saveFileDialog.InitialDirectory = string_0;
			saveFileDialog.Filter = "CAM Files .CAM|*.CAM";
			saveFileDialog2 = saveFileDialog;
			break;
		}
		}
		if (saveFileDialog2.ShowDialog() != DialogResult.OK)
		{
			return false;
		}
		string_1 = Path.GetDirectoryName(saveFileDialog2.FileName);
		string_2 += Path.GetFileNameWithoutExtension(saveFileDialog2.FileName);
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
				Directory.CreateDirectory(text);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return text;
	}

	public static string GetAsmVersion()
	{
		return Application.ProductVersion;
	}
}
