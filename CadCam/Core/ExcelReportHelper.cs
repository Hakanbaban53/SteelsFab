using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Xml;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CommonResources;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace SteelsCAM.CadCam;

public class ExcelReportHelper
{
	[CompilerGenerated]
	private sealed class Class2224
	{
		public NestingReportSheet content;
	}

	[CompilerGenerated]
	private sealed class Class2225
	{
		public Class2224 class2224_0;

		public int int_0;

		public bool method_0(PdfHelper.PartSummary partSummary_0)
		{
			return System.IO.Path.GetFileNameWithoutExtension(partSummary_0.Picture).Equals(System.IO.Path.GetFileNameWithoutExtension(class2224_0.content.ShapesImgFilePaths[int_0]));
		}
	}

	[CompilerGenerated]
	private sealed class Class2226
	{
		public NestingReportSheet content;
	}

	[CompilerGenerated]
	private sealed class Class2227
	{
		public Class2226 class2226_0;

		public int int_0;

		public bool method_0(PdfHelper.PartSummary partSummary_0)
		{
			return System.IO.Path.GetFileNameWithoutExtension(partSummary_0.Picture).Equals(System.IO.Path.GetFileNameWithoutExtension(class2226_0.content.ShapesImgFilePaths[int_0]));
		}
	}

	private const int int_0 = 80;

	private const int int_1 = 68;

	private const string string_0 = "0.00";

	private const string string_1 = "0.000";

	private const string string_2 = "dd MMMM yyyy / HH:mm";

	public ResourceManager mResourceManager = CustomResourceManager.PDFResourceManager();

	private string string_3 = string.Empty;

	private List<Class2229> list_0;

	private Class2230 class2230_0;

	private List<string> list_1;

	private DoubleValue doubleValue_0 = 22.5;

	private DoubleValue doubleValue_1 = 227.0;

	private DoubleValue doubleValue_2 = 40.0;

	private DoubleValue doubleValue_3 = 50.0;

	private bool bool_0 = true;

	[CompilerGenerated]
	private static Func<NestingReportSheet, string> func_0;

	[CompilerGenerated]
	private static Action<NestingReportSheet> action_0;

	[CompilerGenerated]
	private static Func<NestingReportSheet, string> func_1;

	[CompilerGenerated]
	private static Func<NestingReportSheet, string> func_2;

	[CompilerGenerated]
	private static Func<PartInfo, double> func_3;

	[CompilerGenerated]
	private static Func<PartInfo, double> func_4;

	[CompilerGenerated]
	private static Func<NestingReportSheet, int> func_5;

	[CompilerGenerated]
	private static Func<DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties, uint> func_6;

	[CompilerGenerated]
	private static Action<NestingReportSheet> action_1;

	public bool CreateSheetPlan(string string_4, NestingReport nestingReport_0, PdfExportSettings pdfExportSettings_0)
	{
		SpreadsheetDocument spreadsheetDocument = null;
		list_0 = new List<Class2229>();
		class2230_0 = new Class2230(0, 0);
		list_1 = new List<string>();
		try
		{
			string_3 = method_32();
			spreadsheetDocument = SpreadsheetDocument.Create(string_4, SpreadsheetDocumentType.Workbook);
			WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
			method_0(workbookPart);
			method_1(workbookPart);
			WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
			Worksheet worksheet = method_2(worksheetPart);
			SheetData sheetData = new SheetData();
			method_3(worksheetPart, nestingReport_0.Headers.IsNullOrEmpty() ? string.Empty : nestingReport_0.Headers.First().LogoPath);
			worksheetPart.Worksheet = worksheet;
			if (pdfExportSettings_0.ShowTotalCutList || pdfExportSettings_0.ShowTotalJobList)
			{
				class2230_0.method_1(bool_0: true);
				method_12(nestingReport_0, sheetData, pdfExportSettings_0);
			}
			bool_0 = smethod_0(pdfExportSettings_0);
			for (int i = 0; i < nestingReport_0.Content.Count; i++)
			{
				if (!pdfExportSettings_0.ShowTotalCutList && !pdfExportSettings_0.ShowTotalJobList)
				{
					if (i == 0)
					{
						class2230_0.method_1(bool_0: true);
					}
					else
					{
						class2230_0.method_4();
					}
				}
				else
				{
					class2230_0.method_4();
				}
				nestingReport_0.Headers[i].FileName = nestingReport_0.Content[i].EssiFileName;
				method_4(nestingReport_0.Headers[i], nestingReport_0.Content[i], worksheet, sheetData);
				method_6(nestingReport_0.Content[i], sheetData, pdfExportSettings_0);
			}
			method_11(nestingReport_0, sheetData, bool_1: false);
			worksheetPart.Worksheet.Append(sheetData);
			worksheetPart.Worksheet.Append(method_16());
			worksheetPart.Worksheet.Append(method_17());
			worksheetPart.Worksheet.Append(method_18());
			worksheetPart.Worksheet.Append(method_19());
			worksheetPart.Worksheet.Append(method_20(class2230_0.List_0));
			method_21(worksheetPart);
			worksheetPart.Worksheet.Append(method_22());
			method_35(nestingReport_0);
		}
		catch (IOException)
		{
			throw;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return false;
		}
		finally
		{
			if (spreadsheetDocument != null)
			{
				spreadsheetDocument.WorkbookPart.Workbook.Save();
				spreadsheetDocument.Dispose();
			}
		}
		return true;
	}

	public bool CreateSheetPlanSheetBySheet(string string_4, NestingReport nestingReport_0, PdfExportSettings pdfExportSettings_0, bool bool_1, PdfExportSettings pdfExportSettings_1)
	{
		SpreadsheetDocument spreadsheetDocument = null;
		try
		{
			for (int i = 0; i < nestingReport_0.Content.Count; i++)
			{
				list_0 = new List<Class2229>();
				class2230_0 = new Class2230(0, 0);
				list_1 = new List<string>();
				string_3 = method_32();
				NestingReportHeader nestingReportHeader = nestingReport_0.Headers[i];
				string directoryName = System.IO.Path.GetDirectoryName(string_4);
				System.IO.Path.GetFileNameWithoutExtension(string_4);
				nestingReport_0.Content.Select((NestingReportSheet nestingReportSheet_0) => nestingReportSheet_0.EssiFileName).Distinct().Count();
				string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(nestingReportHeader.FileName);
				string empty = string.Empty;
				string text = $"{PdfHelper.GenerateFileNameOnly(pdfExportSettings_1, fileNameWithoutExtension, i, bool_1)}.xlsx";
				empty = $"{directoryName}\\{text}";
				nestingReportHeader.FileName = text;
				spreadsheetDocument = SpreadsheetDocument.Create(empty, SpreadsheetDocumentType.Workbook);
				WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
				method_0(workbookPart);
				method_1(workbookPart);
				WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
				Worksheet worksheet = method_2(worksheetPart);
				SheetData sheetData = new SheetData();
				bool_0 = true;
				method_3(worksheetPart, nestingReport_0.Headers.First().LogoPath);
				worksheetPart.Worksheet = worksheet;
				class2230_0.method_1(bool_0: true);
				nestingReport_0.Headers[i].FileName = nestingReport_0.Content[i].EssiFileName;
				method_4(nestingReport_0.Headers[i], nestingReport_0.Content[i], worksheet, sheetData);
				method_6(nestingReport_0.Content[i], sheetData, pdfExportSettings_0);
				worksheetPart.Worksheet.Append(sheetData);
				worksheetPart.Worksheet.Append(method_16());
				worksheetPart.Worksheet.Append(method_17());
				worksheetPart.Worksheet.Append(method_18());
				worksheetPart.Worksheet.Append(method_19());
				worksheetPart.Worksheet.Append(method_20(class2230_0.List_0));
				method_21(worksheetPart);
				worksheetPart.Worksheet.Append(method_22());
				spreadsheetDocument.WorkbookPart.Workbook.Save();
				spreadsheetDocument.Dispose();
			}
			if (PdfHelper.HasAnyBevelPartInformation(nestingReport_0))
			{
				CreateSheetForBevelPartSummaryOnly(string_4, nestingReport_0, pdfExportSettings_0, pdfExportSettings_1);
			}
			if (pdfExportSettings_0.ShowTotalCutList || pdfExportSettings_0.ShowTotalJobList)
			{
				CreateSheetForPartSummaryOnly(string_4, nestingReport_0, pdfExportSettings_0, pdfExportSettings_1);
			}
			try
			{
				for (int num = 0; num < nestingReport_0.Content.Count; num++)
				{
					File.Delete(nestingReport_0.Content[num].Nesting);
					nestingReport_0.Content.ForEach((NestingReportSheet nestingReportSheet_0) =>
					{
						nestingReportSheet_0.ShapesImgFilePaths.ForEach(File.Delete);
					});
					Utils.DeleteFiles(nestingReport_0.Content[num].BarcodeImgFilePaths);
					nestingReport_0.Content[num].BarcodeImgFilePaths = null;
				}
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
			}
		}
		catch (IOException)
		{
			throw;
		}
		catch (Exception exception_2)
		{
			ExceptionHelper.LogError(exception_2);
			return false;
		}
		finally
		{
			method_35(nestingReport_0);
		}
		return true;
	}

	public bool CreateSheetForPartSummaryOnly(string string_4, NestingReport nestingReport_0, PdfExportSettings pdfExportSettings_0, PdfExportSettings pdfExportSettings_1)
	{
		SpreadsheetDocument spreadsheetDocument = null;
		try
		{
			list_0 = new List<Class2229>();
			class2230_0 = new Class2230(0, 0);
			list_1 = new List<string>();
			string_3 = method_32();
			string directoryName = System.IO.Path.GetDirectoryName(string_4);
			string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(string_4);
			nestingReport_0.Content.Select((NestingReportSheet nestingReportSheet_0) => nestingReportSheet_0.EssiFileName).Distinct().Count();
			string empty = string.Empty;
			empty = $"{directoryName}\\{fileNameWithoutExtension}{pdfExportSettings_1.SymbolBetweenFileNameAndNumber}JobSummary.xlsx";
			spreadsheetDocument = SpreadsheetDocument.Create(empty, SpreadsheetDocumentType.Workbook);
			WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
			method_0(workbookPart);
			method_1(workbookPart);
			WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
			Worksheet worksheet = method_2(worksheetPart);
			SheetData sheetData = new SheetData();
			method_3(worksheetPart, nestingReport_0.Headers.First().LogoPath);
			worksheetPart.Worksheet = worksheet;
			class2230_0.method_1(bool_0: true);
			if (pdfExportSettings_0.ShowTotalCutList || pdfExportSettings_0.ShowTotalJobList)
			{
				method_12(nestingReport_0, sheetData, pdfExportSettings_0);
			}
			worksheetPart.Worksheet.Append(sheetData);
			worksheetPart.Worksheet.Append(method_16());
			worksheetPart.Worksheet.Append(method_17());
			worksheetPart.Worksheet.Append(method_18());
			worksheetPart.Worksheet.Append(method_19());
			worksheetPart.Worksheet.Append(method_20(class2230_0.List_0));
			method_21(worksheetPart);
			worksheetPart.Worksheet.Append(method_22());
			spreadsheetDocument.WorkbookPart.Workbook.Save();
			spreadsheetDocument.Dispose();
		}
		catch (IOException)
		{
			throw;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return false;
		}
		return true;
	}

	public bool CreateSheetForBevelPartSummaryOnly(string string_4, NestingReport nestingReport_0, PdfExportSettings pdfExportSettings_0, PdfExportSettings pdfExportSettings_1)
	{
		SpreadsheetDocument spreadsheetDocument = null;
		try
		{
			list_0 = new List<Class2229>();
			class2230_0 = new Class2230(0, 0);
			list_1 = new List<string>();
			string_3 = method_32();
			string directoryName = System.IO.Path.GetDirectoryName(string_4);
			string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(string_4);
			nestingReport_0.Content.Select((NestingReportSheet nestingReportSheet_0) => nestingReportSheet_0.EssiFileName).Distinct().Count();
			string empty = string.Empty;
			empty = $"{directoryName}\\{fileNameWithoutExtension}{pdfExportSettings_1.SymbolBetweenFileNameAndNumber}BevelSummary.xlsx";
			spreadsheetDocument = SpreadsheetDocument.Create(empty, SpreadsheetDocumentType.Workbook);
			WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
			method_0(workbookPart);
			method_1(workbookPart);
			WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
			Worksheet worksheet = method_2(worksheetPart);
			SheetData sheetData = new SheetData();
			method_3(worksheetPart, nestingReport_0.Headers.First().LogoPath);
			worksheetPart.Worksheet = worksheet;
			class2230_0.method_1(bool_0: true);
			method_11(nestingReport_0, sheetData, bool_1: true);
			worksheetPart.Worksheet.Append(sheetData);
			worksheetPart.Worksheet.Append(method_16());
			worksheetPart.Worksheet.Append(method_17());
			worksheetPart.Worksheet.Append(method_18());
			worksheetPart.Worksheet.Append(method_19());
			worksheetPart.Worksheet.Append(method_20(class2230_0.List_0));
			method_21(worksheetPart);
			worksheetPart.Worksheet.Append(method_22());
			spreadsheetDocument.WorkbookPart.Workbook.Save();
			spreadsheetDocument.Dispose();
		}
		catch (IOException)
		{
			throw;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return false;
		}
		return true;
	}

	public static string GetColumnName(int int_2)
	{
		string text = "";
		uint num = Convert.ToUInt32(int_2);
		while (num != 0)
		{
			uint num2 = (num - 1) % 26;
			text = Convert.ToChar(65 + num2) + text;
			num = (num - num2) / 26;
		}
		return text;
	}

	private void method_0(WorkbookPart workbookPart_0)
	{
		Workbook workbook = new Workbook();
		workbook.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
		BookViews bookViews = new BookViews();
		WorkbookView workbookView = new WorkbookView();
		workbookView.XWindow = 240;
		workbookView.YWindow = 105;
		workbookView.WindowWidth = 14805u;
		workbookView.WindowHeight = 8010u;
		WorkbookView workbookView2 = workbookView;
		bookViews.Append(workbookView2);
		Sheets sheets = new Sheets();
		Sheet sheet = new Sheet();
		sheet.Name = "Report";
		sheet.SheetId = 1u;
		sheet.Id = "rId1";
		Sheet sheet2 = sheet;
		sheets.Append(sheet2);
		workbook.Append(bookViews);
		workbook.Append(sheets);
		workbookPart_0.Workbook = workbook;
	}

	private void method_1(WorkbookPart workbookPart_0)
	{
		WorkbookStylesPart workbookStylesPart = workbookPart_0.AddNewPart<WorkbookStylesPart>("rId3");
		Stylesheet stylesheet = new Stylesheet();
		stylesheet.MCAttributes = new MarkupCompatibilityAttributes
		{
			Ignorable = "x14ac"
		};
		Stylesheet stylesheet2 = stylesheet;
		stylesheet2.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		stylesheet2.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
		DocumentFormat.OpenXml.Spreadsheet.Fonts fonts = new DocumentFormat.OpenXml.Spreadsheet.Fonts();
		fonts.Count = 3u;
		fonts.KnownFonts = true;
		DocumentFormat.OpenXml.Spreadsheet.Fonts fonts2 = fonts;
		Font font = new Font();
		font.Append(new FontSize
		{
			Val = 11.0
		});
		font.Append(new Color
		{
			Theme = 1u
		});
		font.Append(new FontName
		{
			Val = "Calibri"
		});
		font.Append(new FontFamilyNumbering
		{
			Val = 2
		});
		font.Append(new DocumentFormat.OpenXml.Spreadsheet.FontScheme
		{
			Val = FontSchemeValues.Minor
		});
		Font font2 = new Font();
		font2.Append(new Bold());
		font2.Append(new FontSize
		{
			Val = 8.0
		});
		font2.Append(new Color
		{
			Theme = 1u
		});
		font2.Append(new FontName
		{
			Val = "Arial"
		});
		font2.Append(new FontFamilyNumbering
		{
			Val = 2
		});
		Font font3 = new Font();
		font3.Append(new FontSize
		{
			Val = 8.0
		});
		font3.Append(new Color
		{
			Theme = 1u
		});
		font3.Append(new FontName
		{
			Val = "Arial"
		});
		font3.Append(new FontFamilyNumbering
		{
			Val = 2
		});
		fonts2.Append(font);
		fonts2.Append(font2);
		fonts2.Append(font3);
		Fills fills = new Fills();
		fills.Count = 4u;
		Fills fills2 = fills;
		DocumentFormat.OpenXml.Spreadsheet.Fill fill = new DocumentFormat.OpenXml.Spreadsheet.Fill();
		fill.Append(new DocumentFormat.OpenXml.Spreadsheet.PatternFill
		{
			PatternType = PatternValues.None
		});
		DocumentFormat.OpenXml.Spreadsheet.Fill fill2 = new DocumentFormat.OpenXml.Spreadsheet.Fill();
		fill2.Append(new DocumentFormat.OpenXml.Spreadsheet.PatternFill
		{
			PatternType = PatternValues.Gray125
		});
		DocumentFormat.OpenXml.Spreadsheet.Fill fill3 = new DocumentFormat.OpenXml.Spreadsheet.Fill();
		DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill = new DocumentFormat.OpenXml.Spreadsheet.PatternFill();
		patternFill.PatternType = PatternValues.Solid;
		DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill2 = patternFill;
		patternFill2.Append(new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor
		{
			Rgb = "FFD9D9D9"
		});
		patternFill2.Append(new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor
		{
			Indexed = 64u
		});
		fill3.Append(patternFill2);
		DocumentFormat.OpenXml.Spreadsheet.Fill fill4 = new DocumentFormat.OpenXml.Spreadsheet.Fill();
		DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill3 = new DocumentFormat.OpenXml.Spreadsheet.PatternFill();
		patternFill3.PatternType = PatternValues.Solid;
		DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill4 = patternFill3;
		patternFill4.Append(new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor
		{
			Rgb = "FFC0C0C0"
		});
		patternFill4.Append(new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor
		{
			Indexed = 64u
		});
		fill4.Append(patternFill4);
		DocumentFormat.OpenXml.Spreadsheet.Fill fill5 = new DocumentFormat.OpenXml.Spreadsheet.Fill();
		DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill5 = new DocumentFormat.OpenXml.Spreadsheet.PatternFill();
		patternFill5.PatternType = PatternValues.Solid;
		DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill6 = patternFill5;
		patternFill6.Append(new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor
		{
			Rgb = "FFA6A6A6"
		});
		patternFill6.Append(new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor
		{
			Indexed = 64u
		});
		fill5.Append(patternFill6);
		DocumentFormat.OpenXml.Spreadsheet.Fill fill6 = new DocumentFormat.OpenXml.Spreadsheet.Fill();
		DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill7 = new DocumentFormat.OpenXml.Spreadsheet.PatternFill();
		patternFill7.PatternType = PatternValues.Solid;
		DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill8 = patternFill7;
		patternFill8.Append(new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor
		{
			Rgb = "FFFFE699"
		});
		patternFill8.Append(new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor
		{
			Indexed = 64u
		});
		fill6.Append(patternFill8);
		fills2.Append(fill);
		fills2.Append(fill2);
		fills2.Append(fill3);
		fills2.Append(fill4);
		fills2.Append(fill5);
		fills2.Append(fill6);
		Borders borders = new Borders();
		borders.Count = 3u;
		Borders borders2 = borders;
		Border border = new Border();
		border.Append(new DocumentFormat.OpenXml.Spreadsheet.LeftBorder());
		border.Append(new DocumentFormat.OpenXml.Spreadsheet.RightBorder());
		border.Append(new DocumentFormat.OpenXml.Spreadsheet.TopBorder());
		border.Append(new DocumentFormat.OpenXml.Spreadsheet.BottomBorder());
		border.Append(new DiagonalBorder());
		DocumentFormat.OpenXml.Spreadsheet.LeftBorder leftBorder = new DocumentFormat.OpenXml.Spreadsheet.LeftBorder();
		leftBorder.Style = BorderStyleValues.Thin;
		DocumentFormat.OpenXml.Spreadsheet.LeftBorder leftBorder2 = leftBorder;
		DocumentFormat.OpenXml.Spreadsheet.RightBorder rightBorder = new DocumentFormat.OpenXml.Spreadsheet.RightBorder();
		rightBorder.Style = BorderStyleValues.Thin;
		DocumentFormat.OpenXml.Spreadsheet.RightBorder rightBorder2 = rightBorder;
		DocumentFormat.OpenXml.Spreadsheet.TopBorder topBorder = new DocumentFormat.OpenXml.Spreadsheet.TopBorder();
		topBorder.Style = BorderStyleValues.Thin;
		DocumentFormat.OpenXml.Spreadsheet.TopBorder topBorder2 = topBorder;
		DocumentFormat.OpenXml.Spreadsheet.BottomBorder bottomBorder = new DocumentFormat.OpenXml.Spreadsheet.BottomBorder();
		bottomBorder.Style = BorderStyleValues.Thin;
		DocumentFormat.OpenXml.Spreadsheet.BottomBorder bottomBorder2 = bottomBorder;
		leftBorder2.Append(new Color
		{
			Auto = true
		});
		rightBorder2.Append(new Color
		{
			Auto = true
		});
		topBorder2.Append(new Color
		{
			Auto = true
		});
		bottomBorder2.Append(new Color
		{
			Auto = true
		});
		Border border2 = new Border();
		border2.Append(leftBorder2);
		border2.Append(rightBorder2);
		border2.Append(topBorder2);
		border2.Append(bottomBorder2);
		border2.Append(new DiagonalBorder());
		DocumentFormat.OpenXml.Spreadsheet.LeftBorder leftBorder3 = new DocumentFormat.OpenXml.Spreadsheet.LeftBorder();
		leftBorder3.Style = BorderStyleValues.Thin;
		DocumentFormat.OpenXml.Spreadsheet.LeftBorder leftBorder4 = leftBorder3;
		DocumentFormat.OpenXml.Spreadsheet.TopBorder topBorder3 = new DocumentFormat.OpenXml.Spreadsheet.TopBorder();
		topBorder3.Style = BorderStyleValues.Thin;
		DocumentFormat.OpenXml.Spreadsheet.TopBorder topBorder4 = topBorder3;
		DocumentFormat.OpenXml.Spreadsheet.BottomBorder bottomBorder3 = new DocumentFormat.OpenXml.Spreadsheet.BottomBorder();
		bottomBorder3.Style = BorderStyleValues.Thin;
		DocumentFormat.OpenXml.Spreadsheet.BottomBorder bottomBorder4 = bottomBorder3;
		leftBorder4.Append(new Color
		{
			Auto = true
		});
		topBorder4.Append(new Color
		{
			Auto = true
		});
		bottomBorder4.Append(new Color
		{
			Auto = true
		});
		Border border3 = new Border();
		border3.Append(new DocumentFormat.OpenXml.Spreadsheet.LeftBorder());
		border3.Append(new DocumentFormat.OpenXml.Spreadsheet.RightBorder());
		border3.Append(topBorder4);
		border3.Append(bottomBorder4);
		border3.Append(new DiagonalBorder());
		Border border4 = new Border();
		border4.Append(leftBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.LeftBorder);
		border4.Append(rightBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.RightBorder);
		border4.Append(topBorder4.Clone() as DocumentFormat.OpenXml.Spreadsheet.TopBorder);
		border4.Append(new DocumentFormat.OpenXml.Spreadsheet.BottomBorder());
		border4.Append(new DiagonalBorder());
		Border border5 = new Border();
		border5.Append(leftBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.LeftBorder);
		border5.Append(rightBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.RightBorder);
		border5.Append(new DocumentFormat.OpenXml.Spreadsheet.TopBorder());
		border5.Append(new DocumentFormat.OpenXml.Spreadsheet.BottomBorder());
		border5.Append(new DiagonalBorder());
		Border border6 = new Border();
		border6.Append(new DocumentFormat.OpenXml.Spreadsheet.LeftBorder());
		border6.Append(rightBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.RightBorder);
		border6.Append(topBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.TopBorder);
		border6.Append(bottomBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.BottomBorder);
		border6.Append(new DiagonalBorder());
		borders2.Append(border);
		borders2.Append(border2);
		borders2.Append(border3);
		borders2.Append(border4);
		borders2.Append(border5);
		borders2.Append(border6);
		CellStyleFormats cellStyleFormats = new CellStyleFormats();
		cellStyleFormats.Count = 1u;
		CellStyleFormats cellStyleFormats2 = cellStyleFormats;
		cellStyleFormats2.Append(new CellFormat
		{
			NumberFormatId = 0u,
			FontId = 0u,
			FillId = 0u,
			BorderId = 0u
		});
		CellFormats cellFormats = new CellFormats();
		cellFormats.Count = 10u;
		CellFormats cellFormats2 = cellFormats;
		CellFormat cellFormat = new CellFormat();
		cellFormat.NumberFormatId = 0u;
		cellFormat.FontId = 1u;
		cellFormat.FillId = 2u;
		cellFormat.BorderId = 1u;
		cellFormat.FormatId = 0u;
		cellFormat.ApplyFont = true;
		cellFormat.ApplyFill = true;
		cellFormat.ApplyBorder = true;
		cellFormat.ApplyAlignment = true;
		CellFormat cellFormat2 = cellFormat;
		cellFormat2.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat3 = new CellFormat();
		cellFormat3.NumberFormatId = 0u;
		cellFormat3.FontId = 2u;
		cellFormat3.FillId = 0u;
		cellFormat3.BorderId = 1u;
		cellFormat3.FormatId = 0u;
		cellFormat3.ApplyFont = true;
		cellFormat3.ApplyBorder = true;
		cellFormat3.ApplyAlignment = true;
		CellFormat cellFormat4 = cellFormat3;
		cellFormat4.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat5 = new CellFormat();
		cellFormat5.NumberFormatId = 0u;
		cellFormat5.FontId = 2u;
		cellFormat5.FillId = 0u;
		cellFormat5.BorderId = 1u;
		cellFormat5.FormatId = 0u;
		cellFormat5.ApplyFont = true;
		cellFormat5.ApplyBorder = true;
		cellFormat5.ApplyAlignment = true;
		CellFormat cellFormat6 = cellFormat5;
		cellFormat6.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat7 = new CellFormat();
		cellFormat7.NumberFormatId = 0u;
		cellFormat7.FontId = 0u;
		cellFormat7.FillId = 0u;
		cellFormat7.BorderId = 0u;
		cellFormat7.FormatId = 0u;
		cellFormat7.ApplyAlignment = true;
		CellFormat cellFormat8 = cellFormat7;
		cellFormat8.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat9 = new CellFormat();
		cellFormat9.NumberFormatId = 0u;
		cellFormat9.FontId = 1u;
		cellFormat9.FillId = 3u;
		cellFormat9.BorderId = 1u;
		cellFormat9.FormatId = 0u;
		cellFormat9.ApplyFont = true;
		cellFormat9.ApplyFill = true;
		cellFormat9.ApplyBorder = true;
		cellFormat9.ApplyAlignment = true;
		CellFormat cellFormat10 = cellFormat9;
		cellFormat10.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat11 = new CellFormat();
		cellFormat11.NumberFormatId = 0u;
		cellFormat11.FontId = 1u;
		cellFormat11.FillId = 4u;
		cellFormat11.BorderId = 1u;
		cellFormat11.FormatId = 0u;
		cellFormat11.ApplyFont = true;
		cellFormat11.ApplyFill = true;
		cellFormat11.ApplyBorder = true;
		cellFormat11.ApplyAlignment = true;
		CellFormat cellFormat12 = cellFormat11;
		cellFormat12.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat13 = new CellFormat();
		cellFormat13.NumberFormatId = 0u;
		cellFormat13.FontId = 2u;
		cellFormat13.FillId = 0u;
		cellFormat13.BorderId = 0u;
		cellFormat13.FormatId = 0u;
		cellFormat13.ApplyFont = true;
		cellFormat13.ApplyBorder = true;
		cellFormat13.ApplyAlignment = true;
		CellFormat cellFormat14 = cellFormat13;
		cellFormat14.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat15 = new CellFormat();
		cellFormat15.NumberFormatId = 0u;
		cellFormat15.FontId = 2u;
		cellFormat15.FillId = 0u;
		cellFormat15.BorderId = 2u;
		cellFormat15.FormatId = 0u;
		cellFormat15.ApplyFont = true;
		cellFormat15.ApplyBorder = true;
		cellFormat15.ApplyAlignment = true;
		CellFormat cellFormat16 = cellFormat15;
		cellFormat16.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat17 = new CellFormat();
		cellFormat17.NumberFormatId = 0u;
		cellFormat17.FontId = 1u;
		cellFormat17.FillId = 0u;
		cellFormat17.BorderId = 1u;
		cellFormat17.FormatId = 0u;
		cellFormat17.ApplyFont = true;
		cellFormat17.ApplyBorder = true;
		cellFormat17.ApplyAlignment = true;
		CellFormat cellFormat18 = cellFormat17;
		cellFormat18.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat19 = new CellFormat();
		cellFormat19.NumberFormatId = 0u;
		cellFormat19.FontId = 1u;
		cellFormat19.FillId = 4u;
		cellFormat19.BorderId = 1u;
		cellFormat19.FormatId = 2u;
		cellFormat19.ApplyFont = true;
		cellFormat19.ApplyFill = true;
		cellFormat19.ApplyBorder = true;
		cellFormat19.ApplyAlignment = true;
		CellFormat cellFormat20 = cellFormat19;
		cellFormat20.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Right,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat21 = new CellFormat();
		cellFormat21.NumberFormatId = 0u;
		cellFormat21.FontId = 1u;
		cellFormat21.FillId = 3u;
		cellFormat21.BorderId = 3u;
		cellFormat21.FormatId = 0u;
		cellFormat21.ApplyFont = true;
		cellFormat21.ApplyFill = true;
		cellFormat21.ApplyBorder = true;
		cellFormat21.ApplyAlignment = true;
		CellFormat cellFormat22 = cellFormat21;
		cellFormat22.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Left,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat23 = new CellFormat();
		cellFormat23.NumberFormatId = 0u;
		cellFormat23.FontId = 1u;
		cellFormat23.FillId = 3u;
		cellFormat23.BorderId = 4u;
		cellFormat23.FormatId = 0u;
		cellFormat23.ApplyFont = true;
		cellFormat23.ApplyFill = true;
		cellFormat23.ApplyBorder = true;
		cellFormat23.ApplyAlignment = true;
		CellFormat cellFormat24 = cellFormat23;
		cellFormat24.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Left,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat25 = new CellFormat();
		cellFormat25.NumberFormatId = 0u;
		cellFormat25.FontId = 1u;
		cellFormat25.FillId = 3u;
		cellFormat25.BorderId = 1u;
		cellFormat25.FormatId = 0u;
		cellFormat25.ApplyFont = true;
		cellFormat25.ApplyFill = true;
		cellFormat25.ApplyBorder = true;
		cellFormat25.ApplyAlignment = true;
		CellFormat cellFormat26 = cellFormat25;
		cellFormat26.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Left,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat27 = new CellFormat();
		cellFormat27.NumberFormatId = 0u;
		cellFormat27.FontId = 1u;
		cellFormat27.FillId = 3u;
		cellFormat27.BorderId = 1u;
		cellFormat27.FormatId = 0u;
		cellFormat27.ApplyFont = true;
		cellFormat27.ApplyFill = true;
		cellFormat27.ApplyBorder = true;
		cellFormat27.ApplyAlignment = true;
		CellFormat cellFormat28 = cellFormat27;
		cellFormat28.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Left,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat29 = new CellFormat();
		cellFormat29.NumberFormatId = 0u;
		cellFormat29.FontId = 1u;
		cellFormat29.FillId = 0u;
		cellFormat29.BorderId = 5u;
		cellFormat29.FormatId = 0u;
		cellFormat29.ApplyFont = true;
		cellFormat29.ApplyFill = true;
		cellFormat29.ApplyBorder = true;
		cellFormat29.ApplyAlignment = true;
		CellFormat cellFormat30 = cellFormat29;
		cellFormat30.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Left,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat31 = new CellFormat();
		cellFormat31.NumberFormatId = 0u;
		cellFormat31.FontId = 2u;
		cellFormat31.FillId = 0u;
		cellFormat31.BorderId = 0u;
		cellFormat31.FormatId = 0u;
		cellFormat31.ApplyFont = true;
		cellFormat31.ApplyBorder = false;
		cellFormat31.ApplyAlignment = true;
		CellFormat cellFormat32 = cellFormat31;
		cellFormat32.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat33 = new CellFormat();
		cellFormat33.NumberFormatId = 0u;
		cellFormat33.FontId = 1u;
		cellFormat33.FillId = 3u;
		cellFormat33.BorderId = 1u;
		cellFormat33.FormatId = 0u;
		cellFormat33.ApplyFont = true;
		cellFormat33.ApplyFill = true;
		cellFormat33.ApplyBorder = true;
		cellFormat33.ApplyAlignment = true;
		CellFormat cellFormat34 = cellFormat33;
		cellFormat34.Append(new Alignment
		{
			TextRotation = 90u,
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		CellFormat cellFormat35 = new CellFormat();
		cellFormat35.NumberFormatId = 0u;
		cellFormat35.FontId = 1u;
		cellFormat35.FillId = 5u;
		cellFormat35.BorderId = 1u;
		cellFormat35.FormatId = 0u;
		cellFormat35.ApplyFont = true;
		cellFormat35.ApplyFill = true;
		cellFormat35.ApplyBorder = true;
		cellFormat35.ApplyAlignment = true;
		CellFormat cellFormat36 = cellFormat35;
		cellFormat36.Append(new Alignment
		{
			Horizontal = HorizontalAlignmentValues.Center,
			Vertical = VerticalAlignmentValues.Center,
			WrapText = true
		});
		cellFormats2.Append(new CellFormat
		{
			NumberFormatId = 0u,
			FontId = 0u,
			FillId = 0u,
			BorderId = 0u,
			FormatId = 0u
		});
		cellFormats2.Append(cellFormat2);
		cellFormats2.Append(cellFormat4);
		cellFormats2.Append(cellFormat6);
		cellFormats2.Append(cellFormat8);
		cellFormats2.Append(cellFormat10);
		cellFormats2.Append(cellFormat12);
		cellFormats2.Append(cellFormat14);
		cellFormats2.Append(cellFormat16);
		cellFormats2.Append(cellFormat18);
		cellFormats2.Append(cellFormat20);
		cellFormats2.Append(cellFormat22);
		cellFormats2.Append(cellFormat24);
		cellFormats2.Append(cellFormat26);
		cellFormats2.Append(cellFormat28);
		cellFormats2.Append(cellFormat30);
		cellFormats2.Append(cellFormat32);
		cellFormats2.Append(cellFormat34);
		cellFormats2.Append(cellFormat36);
		CellStyles cellStyles = new CellStyles();
		cellStyles.Count = 1u;
		CellStyles cellStyles2 = cellStyles;
		CellStyle cellStyle = new CellStyle();
		cellStyle.Name = "Normal";
		cellStyle.FormatId = 0u;
		cellStyle.BuiltinId = 0u;
		CellStyle cellStyle2 = cellStyle;
		cellStyles2.Append(cellStyle2);
		DifferentialFormats differentialFormats = new DifferentialFormats();
		differentialFormats.Count = 0u;
		DifferentialFormats differentialFormats2 = differentialFormats;
		TableStyles tableStyles = new TableStyles();
		tableStyles.Count = 0u;
		tableStyles.DefaultTableStyle = "TableStyleMedium2";
		tableStyles.DefaultPivotStyle = "PivotStyleMedium9";
		TableStyles tableStyles2 = tableStyles;
		Colors colors = new Colors();
		MruColors mruColors = new MruColors();
		mruColors.Append(new Color
		{
			Rgb = "FFD9D9D9"
		});
		mruColors.Append(new Color
		{
			Rgb = "FFA6A6A6"
		});
		mruColors.Append(new Color
		{
			Rgb = "FFC0C0C0"
		});
		mruColors.Append(new Color
		{
			Rgb = "FFDEDEDE"
		});
		colors.Append(mruColors);
		StylesheetExtensionList stylesheetExtensionList = new StylesheetExtensionList();
		stylesheet2.Append(fonts2);
		stylesheet2.Append(fills2);
		stylesheet2.Append(borders2);
		stylesheet2.Append(cellStyleFormats2);
		stylesheet2.Append(cellFormats2);
		stylesheet2.Append(cellStyles2);
		stylesheet2.Append(differentialFormats2);
		stylesheet2.Append(tableStyles2);
		stylesheet2.Append(colors);
		stylesheet2.Append(stylesheetExtensionList);
		workbookStylesPart.Stylesheet = stylesheet2;
	}

	private Worksheet method_2(WorksheetPart worksheetPart_0)
	{
		Worksheet worksheet = new Worksheet();
		worksheet.MCAttributes = new MarkupCompatibilityAttributes
		{
			Ignorable = "x14ac"
		};
		Worksheet worksheet2 = worksheet;
		worksheet2.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
		worksheet2.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
		worksheet2.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
		SheetViews sheetViews = new SheetViews();
		sheetViews.Append(new SheetView
		{
			TabSelected = true,
			View = SheetViewValues.PageLayout,
			ZoomScaleNormal = 100u,
			WorkbookViewId = 0u
		});
		Columns columns = new Columns();
		Column column = new Column();
		column.Min = 1u;
		column.Max = 1u;
		column.Width = 8.0;
		column.CustomWidth = true;
		Column column2 = column;
		Column column3 = new Column();
		column3.Min = 2u;
		column3.Max = 2u;
		column3.Width = 11.28515625;
		column3.CustomWidth = true;
		Column column4 = column3;
		Column column5 = new Column();
		column5.Min = 3u;
		column5.Max = 3u;
		column5.Width = 12.7109375;
		column5.CustomWidth = true;
		Column column6 = column5;
		Column column7 = new Column();
		column7.Min = 4u;
		column7.Max = 4u;
		column7.Width = 9.85546875;
		column7.CustomWidth = true;
		Column column8 = column7;
		Column column9 = new Column();
		column9.Min = 5u;
		column9.Max = 5u;
		column9.Width = 8.0;
		column9.CustomWidth = true;
		Column column10 = column9;
		Column column11 = new Column();
		column11.Min = 6u;
		column11.Max = 6u;
		column11.Width = 5.7109375;
		column11.CustomWidth = true;
		Column column12 = column11;
		Column column13 = new Column();
		column13.Min = 7u;
		column13.Max = 7u;
		column13.Width = 8.0;
		column13.CustomWidth = true;
		Column column14 = column13;
		Column column15 = new Column();
		column15.Min = 8u;
		column15.Max = 8u;
		column15.Width = 9.28515625;
		column15.CustomWidth = true;
		Column column16 = column15;
		Column column17 = new Column();
		column17.Min = 9u;
		column17.Max = 9u;
		column17.Width = 15.0;
		column17.CustomWidth = true;
		Column column18 = column17;
		Column column19 = new Column();
		column19.Min = 10u;
		column19.Max = 10u;
		column19.Width = 15.0;
		column19.CustomWidth = true;
		Column column20 = column19;
		columns.Append(column2);
		columns.Append(column4);
		columns.Append(column6);
		columns.Append(column8);
		columns.Append(column10);
		columns.Append(column12);
		columns.Append(column14);
		columns.Append(column16);
		columns.Append(column18);
		columns.Append(column20);
		worksheet2.Append(new SheetDimension
		{
			Reference = "A1:J5"
		});
		worksheet2.Append(sheetViews);
		worksheet2.Append(new SheetFormatProperties
		{
			DefaultRowHeight = 15.0,
			DyDescent = 0.25
		});
		worksheet2.Append(columns);
		return worksheet2;
	}

	private void method_3(WorksheetPart worksheetPart_0, string string_4)
	{
		VmlDrawingPart vmlDrawingPart = worksheetPart_0.AddNewPart<VmlDrawingPart>("rId3");
		XmlTextWriter xmlTextWriter = new XmlTextWriter(vmlDrawingPart.GetStream(FileMode.Create), Encoding.UTF8);
		xmlTextWriter.WriteRaw("<xml xmlns:v=\"urn:schemas-microsoft-com:vml\"\r\n xmlns:o=\"urn:schemas-microsoft-com:office:office\"\r\n xmlns:x=\"urn:schemas-microsoft-com:office:excel\">\r\n <o:shapelayout v:ext=\"edit\">\r\n  <o:idmap v:ext=\"edit\" data=\"1\"/>\r\n </o:shapelayout><v:shapetype id=\"_x0000_t75\" coordsize=\"21600,21600\" o:spt=\"75\"\r\n  o:preferrelative=\"t\" path=\"m@4@5l@4@11@9@11@9@5xe\" filled=\"f\" stroked=\"f\">\r\n  <v:stroke joinstyle=\"miter\"/>\r\n  <v:formulas>\r\n   <v:f eqn=\"if lineDrawn pixelLineWidth 0\"/>\r\n   <v:f eqn=\"sum @0 1 0\"/>\r\n   <v:f eqn=\"sum 0 0 @1\"/>\r\n   <v:f eqn=\"prod @2 1 2\"/>\r\n   <v:f eqn=\"prod @3 21600 pixelWidth\"/>\r\n   <v:f eqn=\"prod @3 21600 pixelHeight\"/>\r\n   <v:f eqn=\"sum @0 0 1\"/>\r\n   <v:f eqn=\"prod @6 1 2\"/>\r\n   <v:f eqn=\"prod @7 21600 pixelWidth\"/>\r\n   <v:f eqn=\"sum @8 21600 0\"/>\r\n   <v:f eqn=\"prod @7 21600 pixelHeight\"/>\r\n   <v:f eqn=\"sum @10 21600 0\"/>\r\n  </v:formulas>\r\n  <v:path o:extrusionok=\"f\" gradientshapeok=\"t\" o:connecttype=\"rect\"/>\r\n  <o:lock v:ext=\"edit\" aspectratio=\"t\"/>\r\n </v:shapetype><v:shape id=\"LH\" o:spid=\"_x0000_s1025\" type=\"#_x0000_t75\"\r\n  style='position:absolute;margin-left:0;margin-top:0;width:93.2pt;height:40pt;\r\n  z-index:1'>\r\n  <v:imagedata o:relid=\"rId1\" o:title=\"reportlogo\"/>\r\n  <o:lock v:ext=\"edit\" rotation=\"t\"/>\r\n </v:shape></xml>");
		xmlTextWriter.Flush();
		xmlTextWriter.Close();
		ImagePart imagePart = vmlDrawingPart.AddImagePart(ImagePartType.Png, "rId1");
		using FileStream sourceStream = new FileStream(string_4, FileMode.Open, FileAccess.Read, FileShare.Read);
		imagePart.FeedData(sourceStream);
	}

	private void method_4(NestingReportHeader nestingReportHeader_0, NestingReportSheet nestingReportSheet_0, Worksheet worksheet_0, SheetData sheetData_0)
	{
		Row row = new Row();
		row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row.Height = doubleValue_0;
		row.CustomHeight = true;
		row.DyDescent = 0.25;
		Row row2 = row;
		row2.Append(method_27(class2230_0.method_0(), 1, method_33("CUSTOMER_NAME")));
		row2.Append(method_27(class2230_0.method_3(), 3, nestingReportHeader_0.CustomerName));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_27(class2230_0.method_3(), 1, method_33("MACHINE_TYPE")));
		row2.Append(method_27(class2230_0.method_3(), 3, nestingReportHeader_0.MachineName));
		row2.Append(method_27(class2230_0.method_3(), 1, method_33("FILE_NAME")));
		row2.Append(method_27(class2230_0.method_3(), 3, nestingReportHeader_0.FileName));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		list_1.Add("B" + class2230_0.Int32_0 + ":D" + class2230_0.Int32_0);
		list_1.Add("H" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		class2230_0.method_1(bool_0: true);
		Row row3 = new Row();
		row3.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row3.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row3.Height = doubleValue_0;
		row3.CustomHeight = true;
		row3.DyDescent = 0.25;
		Row row4 = row3;
		row4.Append(method_27(class2230_0.method_0(), 1, method_33("SHEET_SIZE")));
		row4.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit((nestingReportHeader_0.SheetWidth.ToString("#.##").Replace(" ", "") + "X" + nestingReportHeader_0.SheetHeight.ToString("#.##")).Replace(" ", ""))));
		row4.Append(method_27(class2230_0.method_3(), 1, method_33("REPEAT_SHEET_NO")));
		row4.Append(method_28(class2230_0.method_3(), 2, CellValues.Number, nestingReportHeader_0.Repeats.ToString()));
		row4.Append(method_27(class2230_0.method_3(), 1, ReportHelper.AppendUnitV2(method_33("THICKNESS"))));
		row4.Append(method_27(class2230_0.method_3(), 2, nestingReportHeader_0.SheetThickness));
		row4.Append(method_27(class2230_0.method_3(), 1, method_33("AMPERAGE")));
		row4.Append(method_27(class2230_0.method_3(), 2, nestingReportHeader_0.SheetAmperage));
		row4.Append(method_27(class2230_0.method_3(), 1, method_33("MATERIAL")));
		row4.Append(method_27(class2230_0.method_3(), 2, nestingReportHeader_0.SheetMaterial));
		class2230_0.method_1(bool_0: true);
		Row row5 = new Row();
		row5.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row5.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row5.Height = doubleValue_0;
		row5.CustomHeight = true;
		row5.DyDescent = 0.25;
		Row row6 = row5;
		row6.Append(method_27(class2230_0.method_0(), 1, method_33("LEFT_EDGE")));
		row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.LeftMargin.ToString())));
		row6.Append(method_27(class2230_0.method_3(), 1, method_33("RIGHT_EDGE")));
		row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.RightMargin.ToString())));
		row6.Append(method_27(class2230_0.method_3(), 1, method_33("BOTTOM_EDGE")));
		row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.BottomMargin.ToString())));
		row6.Append(method_27(class2230_0.method_3(), 1, method_33("TOP_EDGE")));
		row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.TopMargin.ToString())));
		row6.Append(method_27(class2230_0.method_3(), 1, method_33("PART_SPACING")));
		row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.DistanceBetweenShapes.ToString())));
		sheetData_0.Append(row2);
		sheetData_0.Append(row4);
		sheetData_0.Append(row6);
	}

	private Row method_5(string string_4, string string_5, string string_6, string string_7, string string_8)
	{
		Row row = new Row();
		row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row.Height = doubleValue_0;
		row.CustomHeight = true;
		row.DyDescent = 0.25;
		Row row2 = row;
		row2.Append(method_27(class2230_0.method_0(), 14, string_4));
		row2.Append(method_26(class2230_0.method_3(), 14));
		row2.Append(method_27(class2230_0.method_3(), 15, string_5));
		row2.Append(method_26(class2230_0.method_3(), 16));
		row2.Append(method_26(class2230_0.method_3(), 16));
		row2.Append(method_26(class2230_0.method_3(), 16));
		row2.Append(method_27(class2230_0.method_3(), 14, string_6));
		row2.Append(method_26(class2230_0.method_3(), 14));
		row2.Append(method_27(class2230_0.method_3(), 15, string_7));
		row2.Append(method_27(class2230_0.method_3(), 15, string_8));
		return row2;
	}

	private void method_6(NestingReportSheet nestingReportSheet_0, SheetData sheetData_0, PdfExportSettings pdfExportSettings_0)
	{
		class2230_0.method_1(bool_0: true);
		class2230_0.method_1(bool_0: true);
		Row row = new Row();
		row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row.Height = doubleValue_1;
		row.CustomHeight = true;
		row.DyDescent = 0.25;
		Row row2 = row;
		row2.Append(method_26(class2230_0.method_0(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		list_0.Add(new Class2229
		{
			String_0 = nestingReportSheet_0.Nesting,
			Int32_1 = class2230_0.Int32_0,
			Int32_0 = 1,
			Int32_2 = 300,
			Int32_3 = 718,
			Int32_4 = 1,
			Int32_5 = 1
		});
		sheetData_0.Append(row2);
		double value = nestingReportSheet_0.TotalCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.MicroJointCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
		TimeSpan timeSpan_ = TimeSpan.FromSeconds(value);
		DisplayTimeDetails displayTimeDetails = new DisplayTimeDetails(nestingReportSheet_0.PiercingTime, nestingReportSheet_0.LeadInLeadOutTime, timeSpan_, nestingReportSheet_0.RapidTraversingTime, nestingReportSheet_0.ExtraTime.LoopsCuttingTime, nestingReportSheet_0.ExtraTime.MicroJointCuttingTime, nestingReportSheet_0.ExtraTime.CommonConsiderLinesCuttingTime, nestingReportSheet_0.MarkingTime);
		class2230_0.method_1(bool_0: true);
		class2230_0.method_1(bool_0: true);
		if (pdfExportSettings_0.ShowPartCuttingTime.Value)
		{
			Row row3 = method_5(string.Format("{0} {1}", method_33("PART_CUTTING_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalPartCuttingTime, bool_0: false), string.Format("{0} {1}", method_33("TOTAL_PIERCING"), "="), nestingReportSheet_0.PiercingNo.ToString(), string.Empty);
			list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
			list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
			sheetData_0.Append(row3);
		}
		double num = nestingReportSheet_0.TotalPartsWeight.Round(2);
		double num2 = nestingReportSheet_0.TotalWasteWeight.Round(2);
		double num3 = num;
		double num4 = num2;
		double num5 = nestingReportSheet_0.SheetWeight.Round(2) - num3 - num4;
		double num6 = num3 + num5 + num4;
		double num7 = num3 / num6;
		double num8 = num5 / num6;
		double num9 = num4 / num6;
		Thread.CurrentThread.CurrentUICulture.NumberFormat.PercentDecimalSeparator = ".";
		class2230_0.method_1(bool_0: true);
		Row row4 = method_5(string.Format("{0} {1}", method_33("TOTAL_PIERCING_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalPiercingTime, bool_0: false), string.Format("{0} {1} ", ReportHelper.AppendWeightV2(method_33("TOTAL_PARTS_WEIGHT"), nestingReportSheet_0.MeasurementUnit), "="), string.Format("{0}", num3.ToString("0.00")), string.Format("% {0}", num7.ToString("P").Trim('%')));
		list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
		list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
		sheetData_0.Append(row4);
		class2230_0.method_1(bool_0: true);
		if (pdfExportSettings_0.ShowLeadInOutCuttingTime.Value)
		{
			Row row5 = method_5(string.Format("{0} {1}", method_33("LEAD_IN_OUT_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalLeadInOutTime, bool_0: false), string.Format("{0} {1} ", ReportHelper.AppendWeightV2(method_33("REUSABLE"), nestingReportSheet_0.MeasurementUnit), "="), string.Format("{0}", num5.ToString("0.00")), string.Format("% {0}", num8.ToString("P").Trim('%')));
			list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
			list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
			sheetData_0.Append(row5);
		}
		class2230_0.method_1(bool_0: true);
		if (pdfExportSettings_0.ShowRapidTraverseTime.Value)
		{
			Row row6 = method_5(string.Format("{0} {1}", method_33("RAPID_TRAVERSE_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalRapidTraverseTime, bool_0: false), string.Format("{0} {1} ", ReportHelper.AppendWeightV2(method_33("SCRAP"), nestingReportSheet_0.MeasurementUnit), "="), string.Format("{0}", num4.ToString("0.00")), string.Format("% {0}", num9.ToString("P").Trim('%')));
			list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
			list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
			sheetData_0.Append(row6);
		}
		if (pdfExportSettings_0.ShowExtraCutting)
		{
			class2230_0.method_1(bool_0: true);
			Row row7 = new Row();
			row7.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row7.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row7.Height = doubleValue_0;
			row7.CustomHeight = true;
			row7.DyDescent = 0.25;
			Row row8 = row7;
			string text = class2230_0.method_0();
			row8.Append(method_27(class2230_0.method_0(), 17, string.Format("{0} = ", method_33("EXTRA_CUTTING_TIME"))));
			row8.Append(method_27(class2230_0.method_3(), 14, method_33("LOOPS")));
			row8.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalLoopsCuttingTime, bool_0: false)));
			row8.Append(method_26(class2230_0.method_3(), 16));
			row8.Append(method_26(class2230_0.method_3(), 16));
			row8.Append(method_26(class2230_0.method_3(), 16));
			row8.Append(method_27(class2230_0.method_3(), 14, string.Format("{0} {1} ", ReportHelper.AppendWeightV2(method_33("TOTAL_SHEET_WEIGHT"), nestingReportSheet_0.MeasurementUnit), "=")));
			row8.Append(method_26(class2230_0.method_3(), 14));
			row8.Append(method_27(class2230_0.method_3(), 15, num6.ToString("0.00")));
			row8.Append(method_26(class2230_0.method_3(), 15));
			list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
			list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
			sheetData_0.Append(row8);
			class2230_0.method_1(bool_0: true);
			Row row9 = new Row();
			row9.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row9.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row9.Height = doubleValue_0;
			row9.CustomHeight = true;
			row9.DyDescent = 0.25;
			Row row10 = row9;
			row10.Append(method_26(class2230_0.method_0(), 14));
			row10.Append(method_27(class2230_0.method_3(), 14, method_33("MICROJOINT")));
			row10.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalMicroJointCuttingTime, bool_0: false)));
			row10.Append(method_26(class2230_0.method_3(), 16));
			row10.Append(method_26(class2230_0.method_3(), 16));
			row10.Append(method_26(class2230_0.method_3(), 16));
			row10.Append(method_27(class2230_0.method_3(), 14, string.Format("{0} {1} ", ReportHelper.AppendUnitV2(method_33("CUTTING_PATH_LENGTH")), "=")));
			row10.Append(method_26(class2230_0.method_3(), 14));
			row10.Append(method_27(class2230_0.method_3(), 15, nestingReportSheet_0.CuttingLength.ToString("0.00")));
			row10.Append(method_26(class2230_0.method_3(), 15));
			list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
			list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
			sheetData_0.Append(row10);
			class2230_0.method_1(bool_0: true);
			Row row11 = new Row();
			row11.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row11.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row11.Height = doubleValue_0;
			row11.CustomHeight = true;
			row11.DyDescent = 0.25;
			Row row12 = row11;
			row12.Append(method_26(class2230_0.method_0(), 14));
			row12.Append(method_27(class2230_0.method_3(), 14, method_33("COMMON_LINES")));
			row12.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalCommoncutLinesCuttingTime, bool_0: false)));
			row12.Append(method_26(class2230_0.method_3(), 16));
			row12.Append(method_26(class2230_0.method_3(), 16));
			row12.Append(method_26(class2230_0.method_3(), 16));
			row12.Append(method_27(class2230_0.method_3(), 14, string.Format("{0} {1} ", ReportHelper.AppendUnitV2(method_33("MARKING_PATH_LENGTH")), "=")));
			row12.Append(method_26(class2230_0.method_3(), 14));
			row12.Append(method_27(class2230_0.method_3(), 15, nestingReportSheet_0.MarkingCuttingLength.ToString("0.00")));
			row12.Append(method_26(class2230_0.method_3(), 15));
			list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
			list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
			sheetData_0.Append(row12);
			class2230_0.method_1(bool_0: true);
			Row row13 = new Row();
			row13.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row13.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row13.Height = doubleValue_0;
			row13.CustomHeight = true;
			row13.DyDescent = 0.25;
			Row row14 = row13;
			string text2 = class2230_0.method_0();
			row14.Append(method_26(class2230_0.method_0(), 14));
			row14.Append(method_27(class2230_0.method_3(), 14, method_33("MARKING")));
			row14.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalMarkingTime, bool_0: false)));
			row14.Append(method_26(class2230_0.method_3(), 16));
			row14.Append(method_26(class2230_0.method_3(), 16));
			row14.Append(method_26(class2230_0.method_3(), 16));
			row14.Append(method_26(class2230_0.method_3(), 16));
			row14.Append(method_26(class2230_0.method_3(), 16));
			row14.Append(method_26(class2230_0.method_3(), 16));
			row14.Append(method_26(class2230_0.method_3(), 16));
			list_1.Add(text + ":" + text2);
			sheetData_0.Append(row14);
			class2230_0.method_1(bool_0: true);
			Row row15 = new Row();
			row15.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row15.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row15.Height = doubleValue_0;
			row15.CustomHeight = true;
			row15.DyDescent = 0.25;
			Row row16 = row15;
			row16.Append(method_27(class2230_0.method_0(), 14, string.Format("{0} {1}", method_33("TOTAL_CUTTING_TIME"), "=")));
			row16.Append(method_26(class2230_0.method_3(), 14));
			row16.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool_0: false)));
			row16.Append(method_26(class2230_0.method_3(), 16));
			row16.Append(method_26(class2230_0.method_3(), 16));
			row16.Append(method_26(class2230_0.method_3(), 16));
			row16.Append(method_26(class2230_0.method_3(), 16));
			row16.Append(method_26(class2230_0.method_3(), 16));
			row16.Append(method_26(class2230_0.method_3(), 16));
			row16.Append(method_26(class2230_0.method_3(), 16));
			list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
			list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
			list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
			sheetData_0.Append(row16);
		}
		else
		{
			class2230_0.method_1(bool_0: true);
			Row row17 = method_5(string.Format("{0} {1}", method_33("TOTAL_CUTTING_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool_0: false), string.Format("{0} {1} ", ReportHelper.AppendWeightV2(method_33("TOTAL_SHEET_WEIGHT"), nestingReportSheet_0.MeasurementUnit), "="), num6.ToString("0.00"), string.Empty);
			list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
			list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
			list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
			sheetData_0.Append(row17);
			class2230_0.method_1(bool_0: true);
			Row row18 = new Row();
			row18.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row18.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row18.Height = doubleValue_0;
			row18.CustomHeight = true;
			row18.DyDescent = 0.25;
			Row row19 = row18;
			row19.Append(method_26(class2230_0.method_3(), 16));
			row19.Append(method_26(class2230_0.method_3(), 16));
			row19.Append(method_26(class2230_0.method_3(), 16));
			row19.Append(method_26(class2230_0.method_3(), 16));
			row19.Append(method_26(class2230_0.method_3(), 16));
			row19.Append(method_27(class2230_0.method_3(), 14, string.Format("{0} {1}", ReportHelper.AppendUnitV2(method_33("CUTTING_PATH_LENGTH")), "=")));
			row19.Append(method_26(class2230_0.method_3(), 14));
			row19.Append(method_27(class2230_0.method_3(), 15, nestingReportSheet_0.CuttingLength.ToString("0.00")));
			row19.Append(method_26(class2230_0.method_3(), 15));
			sheetData_0.Append(row19);
			list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
			list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		}
		class2230_0.method_1(bool_0: true);
		class2230_0.method_1(bool_0: true);
		Row row20 = new Row();
		row20.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row20.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row20.Height = doubleValue_3;
		row20.CustomHeight = true;
		row20.DyDescent = 0.25;
		Row row21 = row20;
		row21.Append(method_27(class2230_0.method_0(), 6, method_33("PART_NO")));
		row21.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NAME")));
		row21.Append(method_26(class2230_0.method_3(), 6));
		row21.Append(method_27(class2230_0.method_3(), 6, method_33("PART_SIZE")));
		row21.Append(method_27(class2230_0.method_3(), 6, ReportHelper.AppendWeightV2(method_33("PART_WEIGHT"), nestingReportSheet_0.MeasurementUnit)));
		row21.Append(method_27(class2230_0.method_3(), 6, method_33("PART_CUTTING_TIME")));
		row21.Append(method_27(class2230_0.method_3(), 6, method_33("QNTY")));
		row21.Append(method_27(class2230_0.method_3(), 6, ReportHelper.AppendUnitV2(method_33("PART_PERIMETER"))));
		row21.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NOTE")));
		row21.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NOTE_1")));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		sheetData_0.Append(row21);
		int int32_ = 80;
		int num10 = 68;
		if (pdfExportSettings_0.ShowPartBarcodeCode)
		{
			nestingReportSheet_0.BarcodeImgFilePaths = new List<string>();
		}
		int num11 = method_7(pdfExportSettings_0);
		for (int i = 0; i < nestingReportSheet_0.Parts.Count; i++)
		{
			class2230_0.method_1(bool_0: true);
			PartInfo partInfo = nestingReportSheet_0.Parts[i];
			string text3 = nestingReportSheet_0.Parts[i].Width.ToString(".##") + "X" + nestingReportSheet_0.Parts[i].Height.ToString(".##");
			if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
			{
				text3 = nestingReportSheet_0.Parts[i].Width.Round() + "X" + nestingReportSheet_0.Parts[i].Height.Round();
			}
			text3 = text3 + Environment.NewLine + nestingReportSheet_0.Parts[i].StrCirlceDiameters;
			Row row22 = new Row();
			row22.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row22.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row22.Height = doubleValue_2;
			row22.CustomHeight = true;
			row22.DyDescent = 0.25;
			Row row23 = row22;
			row23.Append(method_28(class2230_0.method_0(), 2, CellValues.Number, (i + 1).ToString()));
			row23.Append(method_26(class2230_0.method_3(), 8));
			row23.Append(method_27(class2230_0.method_3(), 8, partInfo.Name));
			row23.Append(method_27(class2230_0.method_3(), 2, text3));
			row23.Append(method_27(class2230_0.method_3(), 2, nestingReportSheet_0.Parts[i].NetWeight.ToString("0.000")));
			row23.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendTime(nestingReportSheet_0.Parts[i].CuttingTime)));
			row23.Append(method_28(class2230_0.method_3(), 2, CellValues.Number, partInfo.Quantity.ToString()));
			row23.Append(method_27(class2230_0.method_3(), 2, nestingReportSheet_0.Parts[i].Perimeter.ToString("0.00")));
			row23.Append(method_27(class2230_0.method_3(), 2, partInfo.Note));
			row23.Append(method_27(class2230_0.method_3(), 2, partInfo.Note1));
			list_0.Add(new Class2229
			{
				String_0 = nestingReportSheet_0.ShapesImgFilePaths[i],
				Int32_1 = class2230_0.Int32_0,
				Int32_0 = 2,
				Int32_2 = 25,
				Int32_3 = 25,
				Int32_4 = 1,
				Int32_5 = 15
			});
			sheetData_0.Append(row23);
			if (pdfExportSettings_0.ShowPartBarcodeCode && Utils.IsStringASCII(partInfo.Name))
			{
				class2230_0.method_1(bool_0: true);
				Row row24 = new Row();
				row24.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
				row24.Spans = new ListValue<StringValue>
				{
					InnerText = "1:10"
				};
				row24.Height = num10;
				row24.CustomHeight = true;
				row24.DyDescent = 0.25;
				Row row25 = row24;
				row25.Append(method_26(class2230_0.method_0(), 2));
				row25.Append(method_26(class2230_0.method_3(), 8));
				row25.Append(method_26(class2230_0.method_3(), 8));
				row25.Append(method_26(class2230_0.method_3(), 2));
				row25.Append(method_26(class2230_0.method_3(), 2));
				row25.Append(method_26(class2230_0.method_3(), 2));
				row25.Append(method_26(class2230_0.method_3(), 2));
				row25.Append(method_26(class2230_0.method_3(), 2));
				row25.Append(method_26(class2230_0.method_3(), 2));
				row25.Append(method_26(class2230_0.method_3(), 2));
				list_1.Add("E" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
				string item = string.Concat(ApplicationExtensions.TempPreviewImagesDirectory(), "\\", Guid.NewGuid(), ".bmp");
				BarcodeHelper.GenerateBarcode((partInfo.Name.Length > 15) ? partInfo.Name.Substring(0, 15) : partInfo.Name, item);
				list_1.Add("A" + (class2230_0.Int32_0 - 1) + ":A" + class2230_0.Int32_0);
				list_1.Add("B" + (class2230_0.Int32_0 - 1) + ":B" + class2230_0.Int32_0);
				list_1.Add("C" + (class2230_0.Int32_0 - 1) + ":C" + class2230_0.Int32_0);
				list_1.Add("D" + (class2230_0.Int32_0 - 1) + ":D" + class2230_0.Int32_0);
				list_1.Add("I" + (class2230_0.Int32_0 - 1) + ":I" + class2230_0.Int32_0);
				list_1.Add("J" + (class2230_0.Int32_0 - 1) + ":J" + class2230_0.Int32_0);
				list_0.Add(new Class2229
				{
					String_0 = item,
					Int32_1 = class2230_0.Int32_0,
					Int32_0 = 6,
					Int32_2 = int32_,
					Int32_3 = 500,
					Int32_4 = 5,
					Int32_5 = 5
				});
				nestingReportSheet_0.BarcodeImgFilePaths.Add(item);
				sheetData_0.Append(row25);
			}
			if (!bool_0)
			{
				continue;
			}
			if (nestingReportSheet_0.Parts.Count != 1 && nestingReportSheet_0.Parts.Count > 3 && ((!pdfExportSettings_0.ShowPartBarcodeCode) ? (i == num11) : (i == 0)))
			{
				if (pdfExportSettings_0.ShowPartBarcodeCode)
				{
					method_8(2);
				}
				if (num11 > 2)
				{
					method_8(num11);
				}
				method_13(sheetData_0);
				bool_0 = false;
			}
			else if (nestingReportSheet_0.Parts.Count == 2 && pdfExportSettings_0.ShowPartBarcodeCode && i == 0 && pdfExportSettings_0.ShowPartBarcodeCode && i == 0)
			{
				method_13(sheetData_0);
				bool_0 = false;
			}
		}
		class2230_0.method_1(bool_0: true);
		Row row26 = new Row();
		row26.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row26.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row26.Height = doubleValue_0;
		row26.CustomHeight = true;
		row26.DyDescent = 0.25;
		Row row27 = row26;
		row27.Append(method_27(class2230_0.method_0(), 1, method_33("TOTAL")));
		row27.Append(method_26(class2230_0.method_3(), 1));
		row27.Append(method_26(class2230_0.method_3(), 1));
		row27.Append(method_26(class2230_0.method_3(), 1));
		row27.Append(method_27(class2230_0.method_3(), 1, nestingReportSheet_0.Parts.Sum((PartInfo partInfo_0) => partInfo_0.NetWeight * (double)partInfo_0.Quantity).ToString("0.000")));
		row27.Append(method_27(class2230_0.method_3(), 1, ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool_0: false)));
		row27.Append(method_26(class2230_0.method_3(), 1));
		row27.Append(method_27(class2230_0.method_3(), 1, nestingReportSheet_0.CuttingLength.ToString("0.00")));
		row27.Append(method_26(class2230_0.method_3(), 1));
		row27.Append(method_26(class2230_0.method_3(), 1));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		sheetData_0.Append(row27);
		if (bool_0 && nestingReportSheet_0.Parts.Count >= 1)
		{
			if (pdfExportSettings_0.ShowPartBarcodeCode && nestingReportSheet_0.Parts.Count <= 2)
			{
				method_13(sheetData_0);
				bool_0 = false;
			}
			else if (nestingReportSheet_0.Parts.Count >= 1 && nestingReportSheet_0.Parts.Count < 4 && !pdfExportSettings_0.ShowPartBarcodeCode)
			{
				if (nestingReportSheet_0.Parts.Count <= 2)
				{
					if (pdfExportSettings_0.ShowCuttingCost)
					{
						method_8((nestingReportSheet_0.Parts.Count == 1) ? 4 : 3);
					}
					else
					{
						method_8(3);
					}
				}
				method_13(sheetData_0);
				bool_0 = false;
			}
		}
		if (pdfExportSettings_0.ShowCuttingCost && nestingReportSheet_0.TotalCuttingCost.Round(2) > 0.0)
		{
			class2230_0.method_1(bool_0: true);
			string arg = method_33("CUTTING_COST");
			string arg2 = method_33("METAL_COST");
			string arg3 = method_33("SCRAP_METAL_COST");
			string arg4 = method_33("TOTAL_COST");
			string name = Thread.CurrentThread.CurrentUICulture.Name;
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(nestingReportSheet_0.CurrencyCulture);
			Thread.CurrentThread.CurrentUICulture.NumberFormat.CurrencyDecimalSeparator = ".";
			Thread.CurrentThread.CurrentUICulture.NumberFormat.CurrencyGroupSeparator = ",";
			class2230_0.method_1(bool_0: true);
			Row row28 = new Row();
			row28.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row28.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row28.DyDescent = 0.25;
			Row row29 = row28;
			row29.Append(method_26(class2230_0.method_0(), 16));
			row29.Append(method_26(class2230_0.method_3(), 16));
			row29.Append(method_26(class2230_0.method_3(), 16));
			row29.Append(method_26(class2230_0.method_3(), 16));
			row29.Append(method_26(class2230_0.method_3(), 16));
			row29.Append(method_26(class2230_0.method_3(), 16));
			row29.Append(method_26(class2230_0.method_3(), 16));
			row29.Append(method_27(class2230_0.method_3(), 10, $"{arg} = "));
			row29.Append(method_26(class2230_0.method_3(), 10));
			row29.Append(method_27(class2230_0.method_3(), 10, nestingReportSheet_0.CuttingCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture)));
			list_1.Add("H" + class2230_0.Int32_0 + ":I" + class2230_0.Int32_0);
			sheetData_0.Append(row29);
			class2230_0.method_1(bool_0: true);
			Row row30 = new Row();
			row30.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row30.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row30.DyDescent = 0.25;
			Row row31 = row30;
			row31.Append(method_26(class2230_0.method_0(), 16));
			row31.Append(method_26(class2230_0.method_3(), 16));
			row31.Append(method_26(class2230_0.method_3(), 16));
			row31.Append(method_26(class2230_0.method_3(), 16));
			row31.Append(method_26(class2230_0.method_3(), 16));
			row31.Append(method_26(class2230_0.method_3(), 16));
			row31.Append(method_26(class2230_0.method_3(), 16));
			row31.Append(method_27(class2230_0.method_3(), 10, $"{arg2} = "));
			row31.Append(method_26(class2230_0.method_3(), 10));
			row31.Append(method_27(class2230_0.method_3(), 10, nestingReportSheet_0.MetalCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture)));
			list_1.Add("H" + class2230_0.Int32_0 + ":I" + class2230_0.Int32_0);
			sheetData_0.Append(row31);
			class2230_0.method_1(bool_0: true);
			Row row32 = new Row();
			row32.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row32.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row32.DyDescent = 0.25;
			Row row33 = row32;
			row33.Append(method_26(class2230_0.method_0(), 16));
			row33.Append(method_26(class2230_0.method_3(), 16));
			row33.Append(method_26(class2230_0.method_3(), 16));
			row33.Append(method_26(class2230_0.method_3(), 16));
			row33.Append(method_26(class2230_0.method_3(), 16));
			row33.Append(method_26(class2230_0.method_3(), 16));
			row33.Append(method_26(class2230_0.method_3(), 16));
			row33.Append(method_27(class2230_0.method_3(), 10, $"{arg3} = "));
			row33.Append(method_26(class2230_0.method_3(), 10));
			row33.Append(method_27(class2230_0.method_3(), 10, nestingReportSheet_0.ScrapMetalCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture)));
			list_1.Add("H" + class2230_0.Int32_0 + ":I" + class2230_0.Int32_0);
			sheetData_0.Append(row33);
			class2230_0.method_1(bool_0: true);
			Row row34 = new Row();
			row34.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row34.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row34.DyDescent = 0.25;
			Row row35 = row34;
			row35.Append(method_26(class2230_0.method_0(), 16));
			row35.Append(method_26(class2230_0.method_3(), 16));
			row35.Append(method_26(class2230_0.method_3(), 16));
			row35.Append(method_26(class2230_0.method_3(), 16));
			row35.Append(method_26(class2230_0.method_3(), 16));
			row35.Append(method_26(class2230_0.method_3(), 16));
			row35.Append(method_26(class2230_0.method_3(), 16));
			row35.Append(method_27(class2230_0.method_3(), 10, $"{arg4} = "));
			row35.Append(method_26(class2230_0.method_3(), 10));
			row35.Append(method_27(class2230_0.method_3(), 10, nestingReportSheet_0.TotalCuttingCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture)));
			list_1.Add("H" + class2230_0.Int32_0 + ":I" + class2230_0.Int32_0);
			sheetData_0.Append(row35);
			Thread.CurrentThread.CurrentUICulture = new CultureInfo(name);
		}
	}

	private int method_7(PdfExportSettings pdfExportSettings_0)
	{
		int num = 0;
		if (!pdfExportSettings_0.ShowExtraCutting)
		{
			num += 3;
		}
		if (num < 3)
		{
			return 2;
		}
		return num;
	}

	private void method_8(int int_2)
	{
		for (int i = 1; i <= int_2; i++)
		{
			class2230_0.method_1(bool_0: true);
		}
	}

	private static bool smethod_0(PdfExportSettings pdfExportSettings_0)
	{
		if (pdfExportSettings_0.SavePdfSeparately)
		{
			return true;
		}
		if (!pdfExportSettings_0.ShowTotalCutList && !pdfExportSettings_0.ShowTotalJobList)
		{
			return true;
		}
		return false;
	}

	private void method_9(NestingReportHeader nestingReportHeader_0, Worksheet worksheet_0, SheetData sheetData_0)
	{
		Row row = new Row();
		row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row.Height = doubleValue_0;
		row.CustomHeight = true;
		row.DyDescent = 0.25;
		Row row2 = row;
		row2.Append(method_27(class2230_0.method_0(), 1, method_33("CUSTOMER_NAME")));
		row2.Append(method_27(class2230_0.method_3(), 3, nestingReportHeader_0.CustomerName));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_27(class2230_0.method_3(), 1, method_33("FILE_NAME")));
		row2.Append(method_27(class2230_0.method_3(), 3, nestingReportHeader_0.FileName));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		list_1.Add("B" + class2230_0.Int32_0 + ":F" + class2230_0.Int32_0);
		list_1.Add("H" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		class2230_0.method_1(bool_0: true);
		Row row3 = new Row();
		row3.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row3.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row3.Height = doubleValue_0;
		row3.CustomHeight = true;
		row3.DyDescent = 0.25;
		Row row4 = row3;
		row4.Append(method_27(class2230_0.method_0(), 1, method_33("SHEET_SIZE")));
		row4.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit((nestingReportHeader_0.SheetWidth.ToString("#.##").Replace(" ", "") + "X" + nestingReportHeader_0.SheetHeight.ToString("#.##")).Replace(" ", ""))));
		row4.Append(method_27(class2230_0.method_3(), 1, method_33("REPEAT_SHEET_NO")));
		row4.Append(method_28(class2230_0.method_3(), 2, CellValues.Number, nestingReportHeader_0.Repeats.ToString()));
		row4.Append(method_27(class2230_0.method_3(), 1, method_33("THICKNESS")));
		row4.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportHeader_0.SheetThickness)));
		row4.Append(method_27(class2230_0.method_3(), 1, method_33("AMPERAGE")));
		row4.Append(method_27(class2230_0.method_3(), 2, nestingReportHeader_0.SheetAmperage));
		row4.Append(method_27(class2230_0.method_3(), 1, method_33("MATERIAL")));
		row4.Append(method_27(class2230_0.method_3(), 2, nestingReportHeader_0.SheetMaterial));
		sheetData_0.Append(row2);
		sheetData_0.Append(row4);
	}

	private void method_10(NestingReportSheet nestingReportSheet_0, SheetData sheetData_0, PdfExportSettings pdfExportSettings_0)
	{
		class2230_0.method_1(bool_0: true);
		class2230_0.method_1(bool_0: true);
		Row row = new Row();
		row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row.Height = doubleValue_1;
		row.CustomHeight = true;
		row.DyDescent = 0.25;
		Row row2 = row;
		row2.Append(method_26(class2230_0.method_0(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		row2.Append(method_26(class2230_0.method_3(), 7));
		list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		list_0.Add(new Class2229
		{
			String_0 = nestingReportSheet_0.Nesting,
			Int32_1 = class2230_0.Int32_0,
			Int32_0 = 1,
			Int32_2 = 300,
			Int32_3 = 718,
			Int32_4 = 1,
			Int32_5 = 1
		});
		sheetData_0.Append(row2);
		double num = Math.Round(nestingReportSheet_0.SheetWeight, 4);
		double totalPartsWeight = nestingReportSheet_0.TotalPartsWeight;
		double num2 = totalPartsWeight / num;
		double num3 = 1.0 - num2;
		class2230_0.method_1(bool_0: true);
		class2230_0.method_1(bool_0: true);
		Row row3 = new Row();
		row3.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row3.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row3.Height = doubleValue_0;
		row3.CustomHeight = true;
		row3.DyDescent = 0.25;
		Row row4 = row3;
		row4.Append(method_27(class2230_0.method_0(), 5, method_34(method_33("LEFT_EDGE"), ReportHelper.AppendUnit(nestingReportSheet_0.LeftMargin.ToString()))));
		row4.Append(method_26(class2230_0.method_3(), 5));
		row4.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("RIGHT_EDGE"), ReportHelper.AppendUnit(nestingReportSheet_0.RightMargin.ToString()))));
		row4.Append(method_26(class2230_0.method_3(), 5));
		row4.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("BOTTOM_EDGE"), ReportHelper.AppendUnit(nestingReportSheet_0.BottomMargin.ToString()))));
		row4.Append(method_26(class2230_0.method_3(), 5));
		row4.Append(method_26(class2230_0.method_3(), 5));
		row4.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("TOP_EDGE"), ReportHelper.AppendUnit(nestingReportSheet_0.TopMargin.ToString()))));
		row4.Append(method_26(class2230_0.method_3(), 5));
		row4.Append(method_26(class2230_0.method_3(), 5));
		list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
		list_1.Add("C" + class2230_0.Int32_0 + ":D" + class2230_0.Int32_0);
		list_1.Add("E" + class2230_0.Int32_0 + ":G" + class2230_0.Int32_0);
		list_1.Add("H" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		sheetData_0.Append(row4);
		class2230_0.method_1(bool_0: true);
		Row row5 = new Row();
		row5.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row5.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row5.Height = doubleValue_0;
		row5.CustomHeight = true;
		row5.DyDescent = 0.25;
		Row row6 = row5;
		row6.Append(method_27(class2230_0.method_0(), 5, method_34(method_33("PART_SPACING"), ReportHelper.AppendUnit(nestingReportSheet_0.DistanceBetweenShapes.ToString()))));
		row6.Append(method_26(class2230_0.method_3(), 5));
		row6.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("MARKING_TIME"), ReportHelper.AppendTime(nestingReportSheet_0.MarkingTime))));
		row6.Append(method_26(class2230_0.method_3(), 5));
		row6.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("RAPID_TRAVERSE"), ReportHelper.AppendTime(nestingReportSheet_0.RapidTraversingTime))));
		row6.Append(method_26(class2230_0.method_3(), 5));
		row6.Append(method_26(class2230_0.method_3(), 5));
		row6.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("TIME_LEADIN"), ReportHelper.AppendTime(nestingReportSheet_0.LeadInLeadOutTime))));
		row6.Append(method_26(class2230_0.method_3(), 5));
		row6.Append(method_26(class2230_0.method_3(), 5));
		list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
		list_1.Add("C" + class2230_0.Int32_0 + ":D" + class2230_0.Int32_0);
		list_1.Add("E" + class2230_0.Int32_0 + ":G" + class2230_0.Int32_0);
		list_1.Add("H" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		sheetData_0.Append(row6);
		class2230_0.method_1(bool_0: true);
		Row row7 = new Row();
		row7.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row7.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row7.Height = doubleValue_0;
		row7.CustomHeight = true;
		row7.DyDescent = 0.25;
		Row row8 = row7;
		row8.Append(method_27(class2230_0.method_0(), 5, method_34(method_33("TOTAL_CUTTING_TIME"), ReportHelper.AppendTime(nestingReportSheet_0.TotalCuttingTime))));
		row8.Append(method_26(class2230_0.method_3(), 5));
		row8.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("TOTAL_SHEET_WEIGHT"), ReportHelper.AppendWeight(num.ToString("0.00"), nestingReportSheet_0.MeasurementUnit))));
		row8.Append(method_26(class2230_0.method_3(), 5));
		row8.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("TOTAL_PIERCING"), nestingReportSheet_0.PiercingNo.ToString())));
		row8.Append(method_26(class2230_0.method_3(), 5));
		row8.Append(method_26(class2230_0.method_3(), 5));
		row8.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("TOTAL_WASTE_WEIGHT"), ReportHelper.AppendWeight((num - totalPartsWeight).ToString("0.00"), nestingReportSheet_0.MeasurementUnit))));
		row8.Append(method_26(class2230_0.method_3(), 5));
		row8.Append(method_26(class2230_0.method_3(), 5));
		list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
		list_1.Add("C" + class2230_0.Int32_0 + ":D" + class2230_0.Int32_0);
		list_1.Add("E" + class2230_0.Int32_0 + ":G" + class2230_0.Int32_0);
		list_1.Add("H" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		sheetData_0.Append(row8);
		class2230_0.method_1(bool_0: true);
		bool flag = Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM;
		Thread.CurrentThread.CurrentUICulture.NumberFormat.PercentDecimalSeparator = ".";
		Row row9 = new Row();
		row9.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row9.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row9.Height = doubleValue_0;
		row9.CustomHeight = true;
		row9.DyDescent = 0.25;
		Row row10 = row9;
		row10.Append(method_27(class2230_0.method_0(), 5, method_34(method_33("USED_LENGTH"), ReportHelper.AppendUnit((flag ? Math.Round(nestingReportSheet_0.UsedLength) : Math.Round(nestingReportSheet_0.UsedLength, 1)).ToString()))));
		row10.Append(method_26(class2230_0.method_3(), 5));
		row10.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("USED_WIDTH"), ReportHelper.AppendUnit((flag ? Math.Round(nestingReportSheet_0.UsedWidth) : Math.Round(nestingReportSheet_0.UsedWidth, 1)).ToString()))));
		row10.Append(method_26(class2230_0.method_3(), 5));
		row10.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("PERCENTAGEWASTAGE"), "%" + num3.ToString("P").Replace("%", string.Empty).Trim())));
		row10.Append(method_26(class2230_0.method_3(), 5));
		row10.Append(method_26(class2230_0.method_3(), 5));
		row10.Append(method_27(class2230_0.method_3(), 5, method_34(method_33("PERCENTAGEUSED"), "%" + num2.ToString("P").Replace("%", string.Empty).Trim())));
		row10.Append(method_26(class2230_0.method_3(), 5));
		row10.Append(method_26(class2230_0.method_3(), 5));
		list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
		list_1.Add("C" + class2230_0.Int32_0 + ":D" + class2230_0.Int32_0);
		list_1.Add("E" + class2230_0.Int32_0 + ":G" + class2230_0.Int32_0);
		list_1.Add("H" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		sheetData_0.Append(row10);
		class2230_0.method_1(bool_0: true);
		class2230_0.method_1(bool_0: true);
		Row row11 = new Row();
		row11.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row11.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row11.Height = doubleValue_0;
		row11.CustomHeight = true;
		row11.DyDescent = 0.25;
		Row row12 = row11;
		row12.Append(method_27(class2230_0.method_0(), 6, method_33("PART_NO")));
		row12.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NAME")));
		row12.Append(method_26(class2230_0.method_3(), 6));
		row12.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NOTE")));
		row12.Append(method_27(class2230_0.method_3(), 6, method_33("PART_SIZE")));
		row12.Append(method_27(class2230_0.method_3(), 6, method_33("QNTY")));
		row12.Append(method_27(class2230_0.method_3(), 6, method_33("PART_WEIGHT")));
		row12.Append(method_27(class2230_0.method_3(), 6, method_33("PART_CUTTING_TIME")));
		row12.Append(method_27(class2230_0.method_3(), 6, method_33("PART_PERIMETER")));
		row12.Append(method_26(class2230_0.method_3(), 6));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		sheetData_0.Append(row12);
		for (int i = 0; i < nestingReportSheet_0.Parts.Count; i++)
		{
			class2230_0.method_1(bool_0: true);
			PartInfo partInfo = nestingReportSheet_0.Parts[i];
			string text = nestingReportSheet_0.Parts[i].Width.ToString(".##") + "X" + nestingReportSheet_0.Parts[i].Height.ToString(".##");
			if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
			{
				text = nestingReportSheet_0.Parts[i].Width.Round() + "X" + nestingReportSheet_0.Parts[i].Height.Round();
			}
			text = text + Environment.NewLine + nestingReportSheet_0.Parts[i].StrCirlceDiameters;
			Row row13 = new Row();
			row13.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row13.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row13.Height = doubleValue_2;
			row13.CustomHeight = true;
			row13.DyDescent = 0.25;
			Row row14 = row13;
			row14.Append(method_28(class2230_0.method_0(), 2, CellValues.Number, (i + 1).ToString()));
			row14.Append(method_26(class2230_0.method_3(), 8));
			row14.Append(method_27(class2230_0.method_3(), 8, partInfo.Name));
			row14.Append(method_27(class2230_0.method_3(), 2, partInfo.Note));
			row14.Append(method_27(class2230_0.method_3(), 2, text));
			row14.Append(method_28(class2230_0.method_3(), 2, CellValues.Number, partInfo.Quantity.ToString()));
			row14.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendWeight(nestingReportSheet_0.Parts[i].NetWeight.ToString("0.000"), nestingReportSheet_0.MeasurementUnit)));
			row14.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendTime(nestingReportSheet_0.Parts[i].CuttingTime)));
			row14.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.Parts[i].Perimeter.ToString("0.00"))));
			row14.Append(method_26(class2230_0.method_3(), 2));
			list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
			list_0.Add(new Class2229
			{
				String_0 = nestingReportSheet_0.ShapesImgFilePaths[i],
				Int32_1 = class2230_0.Int32_0,
				Int32_0 = 2,
				Int32_2 = 25,
				Int32_3 = 25,
				Int32_4 = 1,
				Int32_5 = 15
			});
			sheetData_0.Append(row14);
		}
		class2230_0.method_1(bool_0: true);
		Row row15 = new Row();
		row15.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row15.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row15.Height = doubleValue_0;
		row15.CustomHeight = true;
		row15.DyDescent = 0.25;
		Row row16 = row15;
		row16.Append(method_27(class2230_0.method_0(), 1, method_33("TOTAL")));
		row16.Append(method_26(class2230_0.method_3(), 1));
		row16.Append(method_26(class2230_0.method_3(), 1));
		row16.Append(method_26(class2230_0.method_3(), 1));
		row16.Append(method_26(class2230_0.method_3(), 1));
		row16.Append(method_26(class2230_0.method_3(), 1));
		row16.Append(method_27(class2230_0.method_3(), 1, ReportHelper.AppendWeight(nestingReportSheet_0.Parts.Sum((PartInfo partInfo_0) => partInfo_0.NetWeight * (double)partInfo_0.Quantity).ToString("0.000"), nestingReportSheet_0.MeasurementUnit)));
		row16.Append(method_27(class2230_0.method_3(), 1, ReportHelper.AppendTime(nestingReportSheet_0.TotalPartCuttingTime)));
		row16.Append(method_27(class2230_0.method_3(), 1, ReportHelper.AppendUnit(nestingReportSheet_0.CuttingLength.ToString("0.00"))));
		row16.Append(method_26(class2230_0.method_3(), 1));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		sheetData_0.Append(row16);
		if (pdfExportSettings_0.ShowCuttingCost && nestingReportSheet_0.TotalCuttingCost.Round(2) > 0.0)
		{
			class2230_0.method_1(bool_0: true);
			class2230_0.method_1(bool_0: true);
			Thread.CurrentThread.CurrentUICulture.NumberFormat.CurrencyDecimalSeparator = ".";
			Thread.CurrentThread.CurrentUICulture.NumberFormat.CurrencyGroupSeparator = ",";
			Row row17 = new Row();
			row17.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row17.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row17.DyDescent = 0.25;
			Row row18 = row17;
			row18.Append(method_26(class2230_0.method_0(), 0));
			row18.Append(method_26(class2230_0.method_3(), 0));
			row18.Append(method_26(class2230_0.method_3(), 0));
			row18.Append(method_26(class2230_0.method_3(), 0));
			row18.Append(method_26(class2230_0.method_3(), 0));
			row18.Append(method_26(class2230_0.method_3(), 0));
			row18.Append(method_26(class2230_0.method_3(), 0));
			row18.Append(method_27(class2230_0.method_3(), 6, method_34(method_33("TOTAL_CUTTING_COST"), nestingReportSheet_0.TotalCuttingCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture))));
			row18.Append(method_26(class2230_0.method_3(), 6));
			row18.Append(method_26(class2230_0.method_3(), 6));
			list_1.Add("A" + class2230_0.Int32_0 + ":G" + class2230_0.Int32_0);
			list_1.Add("H" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
			sheetData_0.Append(row18);
		}
	}

	private void method_11(NestingReport nestingReport_0, SheetData sheetData_0, bool bool_1)
	{
		if (!PdfHelper.HasAnyBevelPartInformation(nestingReport_0))
		{
			return;
		}
		if (!bool_1)
		{
			class2230_0.method_4();
		}
		else
		{
			class2230_0.method_1(bool_0: true);
		}
		Row row = new Row();
		row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row.Height = doubleValue_0;
		row.CustomHeight = true;
		row.DyDescent = 0.25;
		Row row2 = row;
		row2.Append(method_27(class2230_0.method_0(), 9, method_33("Bevel_Operation_Report")));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		sheetData_0.Append(row2);
		list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		class2230_0.method_1(bool_0: true);
		Row row3 = new Row();
		row3.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row3.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row3.Height = doubleValue_0;
		row3.CustomHeight = true;
		row3.DyDescent = 0.25;
		Row row4 = row3;
		row4.Append(method_27(class2230_0.method_0(), 6, method_33("PART_NO")));
		row4.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NAME")));
		row4.Append(method_26(class2230_0.method_3(), 6));
		row4.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NOTE")));
		row2.Append(method_26(class2230_0.method_3(), 6));
		row2.Append(method_26(class2230_0.method_3(), 6));
		row2.Append(method_26(class2230_0.method_3(), 6));
		row2.Append(method_26(class2230_0.method_3(), 6));
		row2.Append(method_26(class2230_0.method_3(), 6));
		row2.Append(method_26(class2230_0.method_3(), 6));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		list_1.Add("D" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		sheetData_0.Append(row4);
		int num = 0;
		try
		{
			for (int i = 0; i < nestingReport_0.Content.Count; i++)
			{
				NestingReportSheet nestingReportSheet = nestingReport_0.Content[i];
				if (nestingReportSheet.BevelSummary.IsNullOrEmpty())
				{
					continue;
				}
				List<PartInfo> bevelSummary = nestingReportSheet.BevelSummary;
				for (int j = 0; j < nestingReportSheet.BevelSummary.Count; j++)
				{
					if (bevelSummary[j].BevelParts.IsNullOrEmpty())
					{
						continue;
					}
					for (int k = 0; k < bevelSummary[j].BevelParts.Count; k++)
					{
						class2230_0.method_1(bool_0: true);
						PartInfo partInfo = bevelSummary[j].BevelParts[k];
						num++;
						Row row5 = new Row();
						row5.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
						row5.Spans = new ListValue<StringValue>
						{
							InnerText = "1:10"
						};
						row5.Height = doubleValue_2;
						row5.CustomHeight = true;
						row5.DyDescent = 0.25;
						Row row6 = row5;
						row6.Append(method_28(class2230_0.method_0(), 2, CellValues.Number, num.ToString()));
						row6.Append(method_26(class2230_0.method_3(), 8));
						row6.Append(method_27(class2230_0.method_3(), 8, partInfo.Name));
						string string_ = $"{partInfo.Note}";
						if (!string.IsNullOrEmpty(partInfo.StrCirlceDiameters))
						{
							string_ = $"{partInfo.StrCirlceDiameters}{Environment.NewLine}{partInfo.Note}";
						}
						row6.Append(method_27(class2230_0.method_3(), 15, string_));
						row6.Append(method_26(class2230_0.method_3(), 2));
						row6.Append(method_26(class2230_0.method_3(), 2));
						row6.Append(method_26(class2230_0.method_3(), 2));
						row6.Append(method_26(class2230_0.method_3(), 2));
						row6.Append(method_26(class2230_0.method_3(), 2));
						row6.Append(method_26(class2230_0.method_3(), 2));
						string shapesImgFilePath = partInfo.ShapesImgFilePath;
						list_0.Add(new Class2229
						{
							String_0 = shapesImgFilePath,
							Int32_1 = class2230_0.Int32_0,
							Int32_0 = 2,
							Int32_2 = 25,
							Int32_3 = 25,
							Int32_4 = 1,
							Int32_5 = 15
						});
						list_1.Add("D" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
						sheetData_0.Append(row6);
						class2230_0.method_1(bool_0: true);
					}
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_12(NestingReport nestingReport_0, SheetData sheetData_0, PdfExportSettings pdfExportSettings_0)
	{
		Configuration configuration = Configuration.GetConfiguration();
		try
		{
			int int32_ = 80;
			int num = 68;
			if (pdfExportSettings_0.ShowPartBarcodeCode)
			{
				nestingReport_0.Content[0].BarcodeImgFilePaths = new List<string>();
			}
			if (pdfExportSettings_0.ShowTotalJobList)
			{
				PdfHelper.NestedSheetSummary jobSummary = ReportHelper.GetJobSummary(nestingReport_0);
				if (jobSummary != null)
				{
					Row row = new Row();
					row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
					row.Spans = new ListValue<StringValue>
					{
						InnerText = "1:10"
					};
					row.Height = doubleValue_0;
					row.CustomHeight = true;
					row.DyDescent = 0.25;
					Row row2 = row;
					row2.Append(method_27(class2230_0.method_0(), 18, method_33("TOTAL_JOB_LIST")));
					row2.Append(method_26(class2230_0.method_3(), 3));
					row2.Append(method_26(class2230_0.method_3(), 3));
					row2.Append(method_26(class2230_0.method_3(), 3));
					row2.Append(method_26(class2230_0.method_3(), 3));
					row2.Append(method_26(class2230_0.method_3(), 3));
					row2.Append(method_26(class2230_0.method_3(), 3));
					row2.Append(method_26(class2230_0.method_3(), 3));
					row2.Append(method_26(class2230_0.method_3(), 3));
					row2.Append(method_26(class2230_0.method_3(), 3));
					sheetData_0.Append(row2);
					list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
					class2230_0.method_1(bool_0: true);
					class2230_0.method_1(bool_0: true);
					Row row3 = new Row();
					row3.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
					row3.Spans = new ListValue<StringValue>
					{
						InnerText = "1:10"
					};
					row3.Height = doubleValue_0;
					row3.CustomHeight = true;
					row3.DyDescent = 0.25;
					Row row4 = row3;
					row4.Append(method_27(class2230_0.method_0(), 14, string.Format("{0} {1}", method_33("TOTAL_USED_SHEET"), "=")));
					row4.Append(method_26(class2230_0.method_3(), 14));
					row4.Append(method_27(class2230_0.method_3(), 15, jobSummary.TotalUsedSheets.ToString()));
					row4.Append(method_26(class2230_0.method_3(), 16));
					row4.Append(method_26(class2230_0.method_3(), 16));
					row4.Append(method_26(class2230_0.method_3(), 16));
					row4.Append(method_26(class2230_0.method_3(), 16));
					row4.Append(method_26(class2230_0.method_3(), 16));
					row4.Append(method_26(class2230_0.method_3(), 16));
					row4.Append(method_26(class2230_0.method_3(), 16));
					list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
					sheetData_0.Append(row4);
					class2230_0.method_1(bool_0: true);
					if (pdfExportSettings_0.ShowPartCuttingTime.Value)
					{
						Row row5 = method_5(string.Format("{0} {1} {2}", method_33("TOTAL"), method_33("PART_CUTTING_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalPartCuttingTime, bool_0: false), string.Format("{0} {1}", method_33("TOTAL_PIERCING_QTY"), "="), jobSummary.TotalSheetsPiericing.ToString(), string.Empty);
						list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
						list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
						sheetData_0.Append(row5);
					}
					class2230_0.method_1(bool_0: true);
					double num2 = jobSummary.TotalPartsWeight / jobSummary.TotalSheetsWeight;
					Row row6 = method_5(string.Format("{0} {1}", method_33("TOTAL_PIERCING_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalPiercingTime, bool_0: false), string.Format("{0} {1} ", ReportHelper.AppendWeightV2(method_33("TOTAL_PARTS_WEIGHT"), configuration.MeasurementUnit), "="), string.Format("{0}", jobSummary.TotalPartsWeight.ToString("0.00")), string.Format("% {0}", num2.ToString("P").Trim('%')));
					list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
					list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
					sheetData_0.Append(row6);
					class2230_0.method_1(bool_0: true);
					if (pdfExportSettings_0.ShowLeadInOutCuttingTime.Value)
					{
						double num3 = jobSummary.TotalReusableSheetsWeight / jobSummary.TotalSheetsWeight;
						Row row7 = method_5(string.Format("{0} {1} {2}", method_33("TOTAL"), method_33("LEAD_IN_OUT_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalLeadInOutTime, bool_0: false), string.Format("{0} {1} {2} ", method_33("TOTAL"), ReportHelper.AppendWeightV2(method_33("REUSABLE"), configuration.MeasurementUnit), "="), string.Format("{0}", jobSummary.TotalReusableSheetsWeight.ToString("0.00")), string.Format("% {0}", num3.ToString("P").Trim('%')));
						list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
						list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
						sheetData_0.Append(row7);
					}
					class2230_0.method_1(bool_0: true);
					if (pdfExportSettings_0.ShowRapidTraverseTime.Value)
					{
						double num4 = jobSummary.TotalWasteSheetsWeight / jobSummary.TotalSheetsWeight;
						Row row8 = method_5(string.Format("{0} {1} {2}", method_33("TOTAL"), method_33("RAPID_TRAVERSE_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalRapidTraverseTime, bool_0: false), string.Format("{0} {1} {2} ", method_33("TOTAL"), ReportHelper.AppendWeightV2(method_33("SCRAP"), configuration.MeasurementUnit), "="), string.Format("{0}", jobSummary.TotalWasteSheetsWeight.ToString("0.00")), string.Format("% {0}", num4.ToString("P").Trim('%')));
						list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
						list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
						sheetData_0.Append(row8);
					}
					if (pdfExportSettings_0.ShowExtraCutting)
					{
						class2230_0.method_1(bool_0: true);
						Row row9 = new Row();
						row9.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
						row9.Spans = new ListValue<StringValue>
						{
							InnerText = "1:10"
						};
						row9.Height = doubleValue_0;
						row9.CustomHeight = true;
						row9.DyDescent = 0.25;
						Row row10 = row9;
						string text = class2230_0.method_0();
						row10.Append(method_27(class2230_0.method_0(), 17, string.Format("{0} {1} = ", method_33("TOTAL"), method_33("EXTRA_CUTTING_TIME"))));
						row10.Append(method_27(class2230_0.method_3(), 14, method_33("LOOPS")));
						row10.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingLoopTime, bool_0: false)));
						row10.Append(method_26(class2230_0.method_3(), 16));
						row10.Append(method_26(class2230_0.method_3(), 16));
						row10.Append(method_26(class2230_0.method_3(), 16));
						row10.Append(method_27(class2230_0.method_3(), 14, string.Format("{0} {1} ", ReportHelper.AppendWeightV2(method_33("TOTAL_SHEET_WEIGHT"), configuration.MeasurementUnit), "=")));
						row10.Append(method_26(class2230_0.method_3(), 14));
						row10.Append(method_27(class2230_0.method_3(), 15, jobSummary.TotalSheetsWeight.ToString("0.00")));
						row10.Append(method_26(class2230_0.method_3(), 15));
						list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
						list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
						sheetData_0.Append(row10);
						class2230_0.method_1(bool_0: true);
						Row row11 = new Row();
						row11.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
						row11.Spans = new ListValue<StringValue>
						{
							InnerText = "1:10"
						};
						row11.Height = doubleValue_0;
						row11.CustomHeight = true;
						row11.DyDescent = 0.25;
						Row row12 = row11;
						row12.Append(method_26(class2230_0.method_0(), 14));
						row12.Append(method_27(class2230_0.method_3(), 14, method_33("MICROJOINT")));
						row12.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingMicroJointTime, bool_0: false)));
						row12.Append(method_26(class2230_0.method_3(), 16));
						row12.Append(method_26(class2230_0.method_3(), 16));
						row12.Append(method_26(class2230_0.method_3(), 16));
						row12.Append(method_27(class2230_0.method_3(), 14, string.Format("{0} {1} ", method_33("TOTAL"), ReportHelper.AppendUnitV2(method_33("CUTTING_PATH_LENGTH")))));
						row12.Append(method_26(class2230_0.method_3(), 14));
						row12.Append(method_27(class2230_0.method_3(), 15, jobSummary.TotalCuttingPathLength.ToString("0.00")));
						row12.Append(method_26(class2230_0.method_3(), 15));
						list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
						list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
						sheetData_0.Append(row12);
						class2230_0.method_1(bool_0: true);
						Row row13 = new Row();
						row13.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
						row13.Spans = new ListValue<StringValue>
						{
							InnerText = "1:10"
						};
						row13.Height = doubleValue_0;
						row13.CustomHeight = true;
						row13.DyDescent = 0.25;
						Row row14 = row13;
						row14.Append(method_26(class2230_0.method_0(), 14));
						row14.Append(method_27(class2230_0.method_3(), 14, method_33("COMMON_LINES")));
						row14.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingCommonLinesTime, bool_0: false)));
						row14.Append(method_26(class2230_0.method_3(), 16));
						row14.Append(method_26(class2230_0.method_3(), 16));
						row14.Append(method_26(class2230_0.method_3(), 16));
						row14.Append(method_27(class2230_0.method_3(), 14, string.Format("{0} {1} ", method_33("TOTAL"), ReportHelper.AppendUnitV2(method_33("MARKING_PATH_LENGTH")))));
						row14.Append(method_26(class2230_0.method_3(), 14));
						row14.Append(method_27(class2230_0.method_3(), 15, jobSummary.TotalMarkingCuttingLength.ToString("0.00")));
						row14.Append(method_26(class2230_0.method_3(), 15));
						list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
						list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
						sheetData_0.Append(row14);
						class2230_0.method_1(bool_0: true);
						Row row15 = new Row();
						row15.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
						row15.Spans = new ListValue<StringValue>
						{
							InnerText = "1:10"
						};
						row15.Height = doubleValue_0;
						row15.CustomHeight = true;
						row15.DyDescent = 0.25;
						Row row16 = row15;
						string text2 = class2230_0.method_0();
						row16.Append(method_26(class2230_0.method_0(), 14));
						row16.Append(method_27(class2230_0.method_3(), 14, method_33("MARKING")));
						row16.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingMarkingTime, bool_0: false)));
						row16.Append(method_26(class2230_0.method_3(), 16));
						row16.Append(method_26(class2230_0.method_3(), 16));
						row16.Append(method_26(class2230_0.method_3(), 16));
						row16.Append(method_26(class2230_0.method_3(), 16));
						row16.Append(method_26(class2230_0.method_3(), 16));
						row16.Append(method_26(class2230_0.method_3(), 16));
						row16.Append(method_26(class2230_0.method_3(), 16));
						list_1.Add(text + ":" + text2);
						sheetData_0.Append(row16);
						class2230_0.method_1(bool_0: true);
						Row row17 = new Row();
						row17.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
						row17.Spans = new ListValue<StringValue>
						{
							InnerText = "1:10"
						};
						row17.Height = doubleValue_0;
						row17.CustomHeight = true;
						row17.DyDescent = 0.25;
						Row row18 = row17;
						row18.Append(method_27(class2230_0.method_0(), 14, string.Format("{0} {1}", method_33("TOTAL_CUTTING_TIME"), "=")));
						row18.Append(method_26(class2230_0.method_3(), 14));
						row18.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(jobSummary.TotalCuttingTime, bool_0: false)));
						row18.Append(method_26(class2230_0.method_3(), 16));
						row18.Append(method_26(class2230_0.method_3(), 16));
						row18.Append(method_26(class2230_0.method_3(), 16));
						row18.Append(method_26(class2230_0.method_3(), 16));
						row18.Append(method_26(class2230_0.method_3(), 16));
						row18.Append(method_26(class2230_0.method_3(), 16));
						row18.Append(method_26(class2230_0.method_3(), 16));
						list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
						sheetData_0.Append(row18);
						class2230_0.method_1(bool_0: true);
					}
				}
			}
			class2230_0.method_1(bool_0: true);
			if (pdfExportSettings_0.ShowTotalCutList)
			{
				Row row19 = new Row();
				row19.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
				row19.Spans = new ListValue<StringValue>
				{
					InnerText = "1:10"
				};
				row19.Height = doubleValue_0;
				row19.CustomHeight = true;
				row19.DyDescent = 0.25;
				Row row20 = row19;
				row20.Append(method_27(class2230_0.method_0(), 18, method_33("Total_Cut_List")));
				row20.Append(method_26(class2230_0.method_3(), 3));
				row20.Append(method_26(class2230_0.method_3(), 3));
				row20.Append(method_26(class2230_0.method_3(), 3));
				row20.Append(method_26(class2230_0.method_3(), 3));
				row20.Append(method_26(class2230_0.method_3(), 3));
				row20.Append(method_26(class2230_0.method_3(), 3));
				row20.Append(method_26(class2230_0.method_3(), 3));
				row20.Append(method_26(class2230_0.method_3(), 3));
				row20.Append(method_26(class2230_0.method_3(), 3));
				sheetData_0.Append(row20);
				list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
				class2230_0.method_1(bool_0: true);
				Row row21 = new Row();
				row21.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
				row21.Spans = new ListValue<StringValue>
				{
					InnerText = "1:10"
				};
				row21.Height = doubleValue_3;
				row21.CustomHeight = true;
				row21.DyDescent = 0.25;
				Row row22 = row21;
				row22.Append(method_27(class2230_0.method_0(), 6, method_33("PAGE")));
				row22.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NAME")));
				row22.Append(method_26(class2230_0.method_3(), 6));
				row22.Append(method_27(class2230_0.method_3(), 6, method_33("PART_SIZE")));
				row22.Append(method_27(class2230_0.method_3(), 6, ReportHelper.AppendWeightV2(method_33("PART_WEIGHT"), Configuration.GetConfiguration().MeasurementUnit)));
				row22.Append(method_27(class2230_0.method_3(), 6, method_33("PART_CUTTING_TIME")));
				row22.Append(method_27(class2230_0.method_3(), 6, method_33("QNTY")));
				row22.Append(method_27(class2230_0.method_3(), 6, ReportHelper.AppendUnitV2(method_33("PART_PERIMETER"))));
				row22.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NOTE")));
				row22.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NOTE_1")));
				list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
				sheetData_0.Append(row22);
				List<PdfHelper.PartSummary> list = new List<PdfHelper.PartSummary>();
				PdfHelper.NestedSheetSummary nestedSheetSummary = new PdfHelper.NestedSheetSummary();
				double num5 = 0.0;
				TimeSpan timeSpan = default;
				double num6 = 0.0;
				for (int i = 0; i < nestingReport_0.Content.Count; i++)
				{
					NestingReportSheet content = nestingReport_0.Content[i];
					double num7 = content.TotalPartsWeight.Round(2);
					double num8 = content.TotalWasteWeight.Round(2);
					double num9 = num7;
					double num10 = num8;
					double num11 = content.SheetWeight.Round(2) - num9 - num10;
					double num12 = num9 + num11 + num10;
					nestedSheetSummary.TotalSheetsPiericing += content.PiercingNo * content.SheetRepeatCount;
					nestedSheetSummary.TotalWasteSheetsWeight += num8 * (double)content.SheetRepeatCount;
					nestedSheetSummary.TotalSheetsWeight += num12 * (double)content.SheetRepeatCount;
					nestedSheetSummary.TotalReusableSheetsWeight += num11 * (double)content.SheetRepeatCount;
					num5 += content.TotalPartsWeight.Round(2) * (double)content.SheetRepeatCount;
					num6 += content.CuttingLength * (double)content.SheetRepeatCount;
					double value = content.TotalCuttingTime.TotalSeconds - content.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - content.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - content.ExtraTime.MicroJointCuttingTime.TotalSeconds - content.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
					TimeSpan timeSpan_ = TimeSpan.FromSeconds(value);
					DisplayTimeDetails displayTimeDetails = new DisplayTimeDetails(content.PiercingTime, content.LeadInLeadOutTime, timeSpan_, content.RapidTraversingTime, content.ExtraTime.LoopsCuttingTime, content.ExtraTime.MicroJointCuttingTime, content.ExtraTime.CommonConsiderLinesCuttingTime, content.MarkingTime);
					TimeSpan timeSpan2 = TimeSpan.FromSeconds(displayTimeDetails.TotalCuttingTime.TotalSeconds * (double)content.SheetRepeatCount);
					timeSpan = (timeSpan += timeSpan2);
					int int_0;
					for (int_0 = 0; int_0 < content.Parts.Count; int_0++)
					{
						PartInfo partInfo = content.Parts[int_0];
						PdfHelper.PartSummary partSummary = list.FirstOrDefault((PdfHelper.PartSummary partSummary_0) => System.IO.Path.GetFileNameWithoutExtension(partSummary_0.Picture).Equals(System.IO.Path.GetFileNameWithoutExtension(content.ShapesImgFilePaths[int_0])));
						bool flag = false;
						if (partSummary == null)
						{
							flag = true;
							partSummary = new PdfHelper.PartSummary();
						}
						partSummary.Page += (flag ? (i + 1).ToString() : (", " + (i + 1)));
						partSummary.Picture = content.ShapesImgFilePaths[int_0];
						partSummary.PartName = partInfo.Name;
						string text3 = partInfo.Width.ToString(".###") + "X" + partInfo.Height.ToString(".###");
						if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
						{
							text3 = partInfo.Width.Round() + "X" + partInfo.Height.Round();
						}
						text3 = text3 + Environment.NewLine + partInfo.StrCirlceDiameters;
						partSummary.Rectangle = text3;
						partSummary.Quantity += partInfo.Quantity * content.SheetRepeatCount;
						double value2 = partInfo.CuttingTime.TotalSeconds * (double)partInfo.Quantity * (double)content.SheetRepeatCount;
						TimeSpan timeSpan3 = TimeSpan.FromSeconds(value2);
						partSummary.CuttingTime += timeSpan3;
						partSummary.NetWeight += Math.Round(partInfo.NetWeight, 3) * (double)partInfo.Quantity * (double)content.SheetRepeatCount;
						partSummary.UserData = partInfo.Note;
						partSummary.UserData2 = partInfo.Note1;
						partSummary.Perimeter += Math.Round(partInfo.Perimeter, 2) * (double)partInfo.Quantity * (double)content.SheetRepeatCount;
						partSummary.MeasurementUnit = content.MeasurementUnit;
						if (flag)
						{
							list.Add(partSummary);
						}
					}
				}
				int num13;
				if (pdfExportSettings_0.ShowPartBarcodeCode)
				{
					num13 = 37;
				}
				else
				{
					num13 = (pdfExportSettings_0.ShowTotalJobList ? 37 : 45);
				}
				int num14 = (pdfExportSettings_0.ShowTotalJobList ? 7 : 11);
				for (int num15 = 0; num15 < list.Count; num15++)
				{
					PdfHelper.PartSummary partSummary2 = list[num15];
					class2230_0.method_1(bool_0: true);
					Row row23 = new Row();
					row23.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
					row23.Spans = new ListValue<StringValue>
					{
						InnerText = "1:10"
					};
					row23.Height = doubleValue_2;
					row23.CustomHeight = true;
					row23.DyDescent = 0.25;
					Row row24 = row23;
					row24.Append(method_27(class2230_0.method_0(), 2, partSummary2.Page));
					row24.Append(method_26(class2230_0.method_3(), 8));
					row24.Append(method_27(class2230_0.method_3(), 8, partSummary2.PartName));
					row24.Append(method_27(class2230_0.method_3(), 2, partSummary2.Rectangle));
					row24.Append(method_27(class2230_0.method_3(), 2, partSummary2.NetWeight.ToString("N3")));
					row24.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendTime(partSummary2.CuttingTime)));
					row24.Append(method_28(class2230_0.method_3(), 2, CellValues.Number, partSummary2.Quantity.ToString()));
					row24.Append(method_27(class2230_0.method_3(), 2, partSummary2.Perimeter.ToString("0.00")));
					row24.Append(method_27(class2230_0.method_3(), 2, partSummary2.UserData));
					row24.Append(method_27(class2230_0.method_3(), 2, partSummary2.UserData2));
					list_0.Add(new Class2229
					{
						String_0 = partSummary2.Picture,
						Int32_1 = class2230_0.Int32_0,
						Int32_0 = 2,
						Int32_2 = 25,
						Int32_3 = 25,
						Int32_4 = 1,
						Int32_5 = 15
					});
					sheetData_0.Append(row24);
					class2230_0.method_1(bool_0: true);
					if (pdfExportSettings_0.ShowPartBarcodeCode && Utils.IsStringASCII(partSummary2.PartName))
					{
						Row row25 = new Row();
						row25.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
						row25.Spans = new ListValue<StringValue>
						{
							InnerText = "1:10"
						};
						row25.Height = num;
						row25.CustomHeight = true;
						row25.DyDescent = 0.25;
						Row row26 = row25;
						row26.Append(method_26(class2230_0.method_0(), 2));
						row26.Append(method_26(class2230_0.method_3(), 8));
						row26.Append(method_26(class2230_0.method_3(), 8));
						row26.Append(method_26(class2230_0.method_3(), 2));
						row26.Append(method_26(class2230_0.method_3(), 2));
						row26.Append(method_26(class2230_0.method_3(), 2));
						row26.Append(method_26(class2230_0.method_3(), 2));
						row26.Append(method_26(class2230_0.method_3(), 2));
						row26.Append(method_26(class2230_0.method_3(), 2));
						row26.Append(method_26(class2230_0.method_3(), 2));
						list_1.Add("E" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
						string item = string.Concat(ApplicationExtensions.TempPreviewImagesDirectory(), "\\", Guid.NewGuid(), ".bmp");
						BarcodeHelper.GenerateBarcode((partSummary2.PartName.Length > 15) ? partSummary2.PartName.Substring(0, 15) : partSummary2.PartName, item);
						list_1.Add("A" + (class2230_0.Int32_0 - 1) + ":A" + class2230_0.Int32_0);
						list_1.Add("B" + (class2230_0.Int32_0 - 1) + ":B" + class2230_0.Int32_0);
						list_1.Add("C" + (class2230_0.Int32_0 - 1) + ":C" + class2230_0.Int32_0);
						list_1.Add("D" + (class2230_0.Int32_0 - 1) + ":D" + class2230_0.Int32_0);
						list_1.Add("I" + (class2230_0.Int32_0 - 1) + ":I" + class2230_0.Int32_0);
						list_1.Add("J" + (class2230_0.Int32_0 - 1) + ":J" + class2230_0.Int32_0);
						list_0.Add(new Class2229
						{
							String_0 = item,
							Int32_1 = class2230_0.Int32_0,
							Int32_0 = 6,
							Int32_2 = int32_,
							Int32_3 = 500,
							Int32_4 = 5,
							Int32_5 = 5
						});
						if (nestingReport_0.Content[0].BarcodeImgFilePaths == null)
						{
							nestingReport_0.Content[0].BarcodeImgFilePaths = new List<string>();
						}
						nestingReport_0.Content[0].BarcodeImgFilePaths.Add(item);
						sheetData_0.Append(row26);
					}
					num13 = (pdfExportSettings_0.ShowPartBarcodeCode ? (num13 - 4) : (num13 - 1));
					bool flag2 = ((!pdfExportSettings_0.ShowPartBarcodeCode || pdfExportSettings_0.ShowTotalJobList) ? (num15 == 2) : (num15 == 4));
					if (list.Count >= num14 && (pdfExportSettings_0.ShowPartBarcodeCode ? flag2 : (num15 == num14 - 1)))
					{
						if (pdfExportSettings_0.ShowPartBarcodeCode)
						{
							method_8(2);
						}
						if (pdfExportSettings_0.ShowPartBarcodeCode && !pdfExportSettings_0.ShowTotalJobList)
						{
							method_8(4);
						}
						method_13(sheetData_0);
					}
					else
					{
						if (list.Count >= num14 || num15 != list.Count - 1)
						{
							continue;
						}
						num13--;
						if (class2230_0.Int32_0 >= num13)
						{
							continue;
						}
						for (int num16 = class2230_0.Int32_0; num16 <= num13; num16++)
						{
							class2230_0.method_1(bool_0: true);
							if (class2230_0.Int32_0 == num13 - 1)
							{
								method_13(sheetData_0);
								break;
							}
						}
					}
				}
				class2230_0.method_1(bool_0: true);
			}
			if (!pdfExportSettings_0.ShowTotalJobList || pdfExportSettings_0.ShowTotalCutList)
			{
				return;
			}
			int num17 = class2230_0.Int32_0;
			while (true)
			{
				if (num17 < 44)
				{
					class2230_0.method_1(bool_0: true);
					if (num17 == 41)
					{
						break;
					}
					num17++;
					continue;
				}
				return;
			}
			method_13(sheetData_0);
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_13(SheetData sheetData_0)
	{
		class2230_0.method_1(bool_0: true);
		string arg = method_33("PART_NOTE") + ":";
		string text = method_33("PAGE_NOTE");
		Row row = new Row();
		row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row.Height = doubleValue_0;
		row.CustomHeight = true;
		row.DyDescent = 0.25;
		Row row2 = row;
		row2.Append(method_27(class2230_0.method_0(), 15, $"{arg}{text}"));
		row2.Append(method_27(class2230_0.method_3(), 15, text));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		sheetData_0.Append(row2);
	}

	private Row method_14()
	{
		string arg = method_33("PART_NOTE") + ":";
		string text = method_33("PAGE_NOTE");
		Row row = new Row();
		row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row.Height = doubleValue_0;
		row.CustomHeight = true;
		row.DyDescent = 0.25;
		Row row2 = row;
		row2.Append(method_27(class2230_0.method_0(), 15, $"{arg}{text}"));
		row2.Append(method_27(class2230_0.method_3(), 15, text));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		list_1.Add("A" + class2230_0.Int32_0 + ":I" + class2230_0.Int32_0);
		return row2;
	}

	private void method_15(NestingReport nestingReport_0, SheetData sheetData_0, PdfExportSettings pdfExportSettings_0)
	{
		int int32_ = 80;
		int num = 68;
		if (pdfExportSettings_0.ShowPartBarcodeCode)
		{
			nestingReport_0.Content[0].BarcodeImgFilePaths = new List<string>();
		}
		class2230_0.method_4();
		Row row = new Row();
		row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row.Height = doubleValue_0;
		row.CustomHeight = true;
		row.DyDescent = 0.25;
		Row row2 = row;
		row2.Append(method_27(class2230_0.method_0(), 9, method_33("Total_Cut_List")));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		row2.Append(method_26(class2230_0.method_3(), 3));
		sheetData_0.Append(row2);
		list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		class2230_0.method_1(bool_0: true);
		Row row3 = new Row();
		row3.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row3.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row3.Height = doubleValue_3;
		row3.CustomHeight = true;
		row3.DyDescent = 0.25;
		Row row4 = row3;
		row4.Append(method_27(class2230_0.method_0(), 6, method_33("PAGE")));
		row4.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NAME")));
		row4.Append(method_26(class2230_0.method_3(), 6));
		row4.Append(method_27(class2230_0.method_3(), 6, method_33("PART_SIZE")));
		row4.Append(method_27(class2230_0.method_3(), 6, ReportHelper.AppendWeightV2(method_33("PART_WEIGHT"), Configuration.GetConfiguration().MeasurementUnit)));
		row4.Append(method_27(class2230_0.method_3(), 6, method_33("PART_CUTTING_TIME")));
		row4.Append(method_27(class2230_0.method_3(), 6, method_33("QNTY")));
		row4.Append(method_27(class2230_0.method_3(), 6, ReportHelper.AppendUnitV2(method_33("PART_PERIMETER"))));
		row4.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NOTE")));
		row4.Append(method_27(class2230_0.method_3(), 6, method_33("PART_NOTE_1")));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		sheetData_0.Append(row4);
		List<PdfHelper.PartSummary> list = new List<PdfHelper.PartSummary>();
		PdfHelper.NestedSheetSummary nestedSheetSummary = new PdfHelper.NestedSheetSummary();
		double num2 = 0.0;
		TimeSpan timeSpan_ = default;
		double num3 = 0.0;
		for (int i = 0; i < nestingReport_0.Content.Count; i++)
		{
			NestingReportSheet content = nestingReport_0.Content[i];
			double num4 = content.TotalPartsWeight.Round(2);
			double num5 = content.TotalWasteWeight.Round(2);
			double num6 = num4;
			double num7 = num5;
			double num8 = content.SheetWeight.Round(2) - num6 - num7;
			double num9 = num6 + num8 + num7;
			nestedSheetSummary.TotalSheetsPiericing += content.PiercingNo * content.SheetRepeatCount;
			nestedSheetSummary.TotalWasteSheetsWeight += num5 * (double)content.SheetRepeatCount;
			nestedSheetSummary.TotalSheetsWeight += num9 * (double)content.SheetRepeatCount;
			nestedSheetSummary.TotalReusableSheetsWeight += num8 * (double)content.SheetRepeatCount;
			num2 += content.TotalPartsWeight.Round(2) * (double)content.SheetRepeatCount;
			num3 += content.CuttingLength * (double)content.SheetRepeatCount;
			double value = content.TotalCuttingTime.TotalSeconds - content.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - content.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - content.ExtraTime.MicroJointCuttingTime.TotalSeconds - content.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
			TimeSpan timeSpan_2 = TimeSpan.FromSeconds(value);
			DisplayTimeDetails displayTimeDetails = new DisplayTimeDetails(content.PiercingTime, content.LeadInLeadOutTime, timeSpan_2, content.RapidTraversingTime, content.ExtraTime.LoopsCuttingTime, content.ExtraTime.MicroJointCuttingTime, content.ExtraTime.CommonConsiderLinesCuttingTime, content.MarkingTime);
			TimeSpan timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalCuttingTime.TotalSeconds * (double)content.SheetRepeatCount);
			timeSpan_ = (timeSpan_ += timeSpan);
			int int_0;
			for (int_0 = 0; int_0 < content.Parts.Count; int_0++)
			{
				PartInfo partInfo = content.Parts[int_0];
				PdfHelper.PartSummary partSummary = list.FirstOrDefault((PdfHelper.PartSummary partSummary_0) => System.IO.Path.GetFileNameWithoutExtension(partSummary_0.Picture).Equals(System.IO.Path.GetFileNameWithoutExtension(content.ShapesImgFilePaths[int_0])));
				bool flag = false;
				if (partSummary == null)
				{
					flag = true;
					partSummary = new PdfHelper.PartSummary();
				}
				partSummary.Page += (flag ? (i + 1).ToString() : (", " + (i + 1)));
				partSummary.Picture = content.ShapesImgFilePaths[int_0];
				partSummary.PartName = partInfo.Name;
				string text = partInfo.Width.ToString(".###") + "X" + partInfo.Height.ToString(".###");
				if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
				{
					text = partInfo.Width.Round() + "X" + partInfo.Height.Round();
				}
				text = text + Environment.NewLine + partInfo.StrCirlceDiameters;
				partSummary.Rectangle = text;
				partSummary.Quantity += partInfo.Quantity * content.SheetRepeatCount;
				double value2 = partInfo.CuttingTime.TotalSeconds * (double)partInfo.Quantity * (double)content.SheetRepeatCount;
				TimeSpan timeSpan2 = TimeSpan.FromSeconds(value2);
				partSummary.CuttingTime += timeSpan2;
				partSummary.NetWeight += Math.Round(partInfo.NetWeight, 3) * (double)partInfo.Quantity * (double)content.SheetRepeatCount;
				partSummary.UserData = partInfo.Note;
				partSummary.UserData2 = partInfo.Note1;
				partSummary.Perimeter += Math.Round(partInfo.Perimeter, 2) * (double)partInfo.Quantity * (double)content.SheetRepeatCount;
				partSummary.MeasurementUnit = content.MeasurementUnit;
				if (flag)
				{
					list.Add(partSummary);
				}
			}
		}
		for (int num10 = 0; num10 < list.Count; num10++)
		{
			class2230_0.method_1(bool_0: true);
			PdfHelper.PartSummary partSummary2 = list[num10];
			Row row5 = new Row();
			row5.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
			row5.Spans = new ListValue<StringValue>
			{
				InnerText = "1:10"
			};
			row5.Height = doubleValue_2;
			row5.CustomHeight = true;
			row5.DyDescent = 0.25;
			Row row6 = row5;
			row6.Append(method_27(class2230_0.method_0(), 2, partSummary2.Page));
			row6.Append(method_26(class2230_0.method_3(), 8));
			row6.Append(method_27(class2230_0.method_3(), 8, partSummary2.PartName));
			row6.Append(method_27(class2230_0.method_3(), 2, partSummary2.Rectangle));
			row6.Append(method_27(class2230_0.method_3(), 2, partSummary2.NetWeight.ToString("N3")));
			row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendTime(partSummary2.CuttingTime)));
			row6.Append(method_28(class2230_0.method_3(), 2, CellValues.Number, partSummary2.Quantity.ToString()));
			row6.Append(method_27(class2230_0.method_3(), 2, partSummary2.Perimeter.ToString("0.00")));
			row6.Append(method_27(class2230_0.method_3(), 2, partSummary2.UserData));
			row6.Append(method_27(class2230_0.method_3(), 2, partSummary2.UserData2));
			list_0.Add(new Class2229
			{
				String_0 = partSummary2.Picture,
				Int32_1 = class2230_0.Int32_0,
				Int32_0 = 2,
				Int32_2 = 25,
				Int32_3 = 25,
				Int32_4 = 1,
				Int32_5 = 15
			});
			sheetData_0.Append(row6);
			class2230_0.method_1(bool_0: true);
			if (pdfExportSettings_0.ShowPartBarcodeCode && Utils.IsStringASCII(partSummary2.PartName))
			{
				Row row7 = new Row();
				row7.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
				row7.Spans = new ListValue<StringValue>
				{
					InnerText = "1:10"
				};
				row7.Height = num;
				row7.CustomHeight = true;
				row7.DyDescent = 0.25;
				Row row8 = row7;
				row8.Append(method_26(class2230_0.method_0(), 2));
				row8.Append(method_26(class2230_0.method_3(), 8));
				row8.Append(method_26(class2230_0.method_3(), 8));
				row8.Append(method_26(class2230_0.method_3(), 2));
				row8.Append(method_26(class2230_0.method_3(), 2));
				row8.Append(method_26(class2230_0.method_3(), 2));
				row8.Append(method_26(class2230_0.method_3(), 2));
				row8.Append(method_26(class2230_0.method_3(), 2));
				row8.Append(method_26(class2230_0.method_3(), 2));
				row8.Append(method_26(class2230_0.method_3(), 2));
				list_1.Add("E" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
				string item = string.Concat(ApplicationExtensions.TempPreviewImagesDirectory(), "\\", Guid.NewGuid(), ".bmp");
				BarcodeHelper.GenerateBarcode((partSummary2.PartName.Length > 15) ? partSummary2.PartName.Substring(0, 15) : partSummary2.PartName, item);
				list_1.Add("A" + (class2230_0.Int32_0 - 1) + ":A" + class2230_0.Int32_0);
				list_1.Add("B" + (class2230_0.Int32_0 - 1) + ":B" + class2230_0.Int32_0);
				list_1.Add("C" + (class2230_0.Int32_0 - 1) + ":C" + class2230_0.Int32_0);
				list_1.Add("D" + (class2230_0.Int32_0 - 1) + ":D" + class2230_0.Int32_0);
				list_1.Add("I" + (class2230_0.Int32_0 - 1) + ":I" + class2230_0.Int32_0);
				list_1.Add("J" + (class2230_0.Int32_0 - 1) + ":J" + class2230_0.Int32_0);
				list_0.Add(new Class2229
				{
					String_0 = item,
					Int32_1 = class2230_0.Int32_0,
					Int32_0 = 6,
					Int32_2 = int32_,
					Int32_3 = 500,
					Int32_4 = 5,
					Int32_5 = 5
				});
				nestingReport_0.Content[0].BarcodeImgFilePaths.Add(item);
				sheetData_0.Append(row8);
			}
		}
		Row row9 = new Row();
		row9.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row9.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row9.Height = doubleValue_0;
		row9.CustomHeight = true;
		row9.DyDescent = 0.25;
		Row row10 = row9;
		row10.Append(method_27(class2230_0.method_0(), 1, method_33("TOTAL")));
		row10.Append(method_26(class2230_0.method_3(), 1));
		row10.Append(method_26(class2230_0.method_3(), 1));
		row10.Append(method_26(class2230_0.method_3(), 1));
		row10.Append(method_27(class2230_0.method_3(), 1, num2.ToString("0.000")));
		row10.Append(method_27(class2230_0.method_3(), 1, ReportHelper.AppendTime(timeSpan_, bool_0: false)));
		row10.Append(method_26(class2230_0.method_3(), 1));
		row10.Append(method_27(class2230_0.method_3(), 1, num3.ToString("0.00")));
		row10.Append(method_26(class2230_0.method_3(), 1));
		row10.Append(method_26(class2230_0.method_3(), 1));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		sheetData_0.Append(row10);
		class2230_0.method_1(bool_0: true);
		class2230_0.method_1(bool_0: true);
		int num11 = nestingReport_0.Content.Sum((NestingReportSheet nestingReportSheet_0) => nestingReportSheet_0.SheetRepeatCount);
		string string_ = string.Format("{0}: {1}", method_33("TOTAL_USED_SHEET"), num11.ToString());
		Row row11 = new Row();
		row11.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row11.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row11.Height = doubleValue_0;
		row11.CustomHeight = true;
		row11.DyDescent = 0.25;
		Row row12 = row11;
		row12.Append(method_27(class2230_0.method_0(), 14, string_));
		row12.Append(method_26(class2230_0.method_3(), 14));
		row12.Append(method_26(class2230_0.method_3(), 14));
		row12.Append(method_26(class2230_0.method_3(), 14));
		row12.Append(method_26(class2230_0.method_3(), 14));
		row12.Append(method_26(class2230_0.method_3(), 14));
		row12.Append(method_26(class2230_0.method_3(), 14));
		row12.Append(method_26(class2230_0.method_3(), 14));
		row12.Append(method_26(class2230_0.method_3(), 14));
		row12.Append(method_26(class2230_0.method_3(), 14));
		sheetData_0.Append(row12);
		list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
		class2230_0.method_1(bool_0: true);
		class2230_0.method_1(bool_0: true);
		Row row13 = new Row();
		row13.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row13.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row13.Height = doubleValue_0;
		row13.CustomHeight = true;
		row13.DyDescent = 0.25;
		Row row14 = row13;
		string string_2 = string.Format("{0} {1}", method_33("TOTAL_PIERCING"), "=");
		row14.Append(method_26(class2230_0.method_0(), 16));
		row14.Append(method_27(class2230_0.method_3(), 14, string_2));
		row14.Append(method_26(class2230_0.method_3(), 14));
		row14.Append(method_27(class2230_0.method_3(), 15, nestedSheetSummary.TotalSheetsPiericing.ToString()));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		sheetData_0.Append(row14);
		class2230_0.method_1(bool_0: true);
		Row row15 = new Row();
		row15.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row15.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row15.Height = doubleValue_0;
		row15.CustomHeight = true;
		row15.DyDescent = 0.25;
		Row row16 = row15;
		string string_3 = string.Format("{0} {1} ", ReportHelper.AppendWeightV2(method_33("TOTAL_REUSABLE_WEIGHT"), Configuration.GetConfiguration().MeasurementUnit), "=");
		row16.Append(method_26(class2230_0.method_0(), 16));
		row16.Append(method_27(class2230_0.method_3(), 14, string_3));
		row16.Append(method_26(class2230_0.method_3(), 14));
		row16.Append(method_27(class2230_0.method_3(), 15, nestedSheetSummary.TotalReusableSheetsWeight.ToString()));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		sheetData_0.Append(row16);
		class2230_0.method_1(bool_0: true);
		Row row17 = new Row();
		row17.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row17.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row17.Height = doubleValue_0;
		row17.CustomHeight = true;
		row17.DyDescent = 0.25;
		Row row18 = row17;
		string string_4 = string.Format("{0} {1} ", ReportHelper.AppendWeightV2(method_33("TOTAL_SCRAP_WEIGHT"), Configuration.GetConfiguration().MeasurementUnit), "=");
		row18.Append(method_26(class2230_0.method_0(), 16));
		row18.Append(method_27(class2230_0.method_3(), 14, string_4));
		row18.Append(method_26(class2230_0.method_3(), 14));
		row18.Append(method_27(class2230_0.method_3(), 15, nestedSheetSummary.TotalWasteSheetsWeight.ToString()));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		sheetData_0.Append(row18);
		class2230_0.method_1(bool_0: true);
		Row row19 = new Row();
		row19.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
		row19.Spans = new ListValue<StringValue>
		{
			InnerText = "1:10"
		};
		row19.Height = doubleValue_0;
		row19.CustomHeight = true;
		row19.DyDescent = 0.25;
		Row row20 = row19;
		string string_5 = string.Format("{0} {1} ", ReportHelper.AppendWeightV2(method_33("TOTAL_SHEET_WEIGHT"), Configuration.GetConfiguration().MeasurementUnit), "=");
		row20.Append(method_26(class2230_0.method_0(), 16));
		row20.Append(method_27(class2230_0.method_3(), 14, string_5));
		row20.Append(method_26(class2230_0.method_3(), 14));
		row20.Append(method_27(class2230_0.method_3(), 15, nestedSheetSummary.TotalSheetsWeight.ToString()));
		list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
		sheetData_0.Append(row20);
	}

	private MergeCells method_16()
	{
		MergeCells mergeCells = new MergeCells();
		mergeCells.Count = Convert.ToUInt32(list_1.Count);
		MergeCells mergeCells2 = mergeCells;
		for (int i = 0; i < list_1.Count; i++)
		{
			mergeCells2.Append(new MergeCell
			{
				Reference = list_1[i]
			});
		}
		return mergeCells2;
	}

	private PageMargins method_17()
	{
		PageMargins pageMargins = new PageMargins();
		pageMargins.Left = 0.05;
		pageMargins.Right = 0.05;
		pageMargins.Top = 0.7;
		pageMargins.Bottom = 0.75;
		pageMargins.Header = 0.1;
		pageMargins.Footer = 0.3;
		return pageMargins;
	}

	private PageSetup method_18()
	{
		PageSetup pageSetup = new PageSetup();
		pageSetup.PaperSize = 9u;
		pageSetup.Orientation = OrientationValues.Portrait;
		pageSetup.Id = "rId1";
		return pageSetup;
	}

	private HeaderFooter method_19()
	{
		Thread.CurrentThread.CurrentUICulture.DateTimeFormat.DateSeparator = ((Thread.CurrentThread.CurrentUICulture.DateTimeFormat.DateSeparator != "/") ? "/" : Thread.CurrentThread.CurrentUICulture.DateTimeFormat.DateSeparator);
		HeaderFooter headerFooter = new HeaderFooter();
		OddHeader oddHeader = new OddHeader();
		oddHeader.Text = "&L&G&R\n&\"Arial,Regular\"&8 " + DateTime.Now.ToString("dd MMMM yyyy / HH:mm", Thread.CurrentThread.CurrentUICulture);
		OddFooter oddFooter = new OddFooter();
		oddFooter.Text = "&R&\"Arial,Regular\"&8" + method_33("PAGE") + " : &P";
		headerFooter.Append(oddHeader);
		headerFooter.Append(oddFooter);
		return headerFooter;
	}

	private RowBreaks method_20(List<int> list_2)
	{
		if (list_2 == null)
		{
			return null;
		}
		UInt32Value max = 16383u;
		uint num = Convert.ToUInt32(list_2.Count);
		RowBreaks rowBreaks = new RowBreaks();
		rowBreaks.Count = num;
		rowBreaks.ManualBreakCount = num;
		RowBreaks rowBreaks2 = rowBreaks;
		for (int i = 0; i < list_2.Count; i++)
		{
			rowBreaks2.Append(new DocumentFormat.OpenXml.Spreadsheet.Break
			{
				Id = Convert.ToUInt32(list_2[i]),
				Max = max,
				ManualPageBreak = true
			});
		}
		return rowBreaks2;
	}

	private void method_21(WorksheetPart worksheetPart_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			Class2229 @class = list_0[i];
			method_29(worksheetPart_0, @class.String_0, @class.Int32_0, @class.Int32_1, @class.Int32_3, @class.Int32_2, @class.Int32_4, @class.Int32_5);
		}
	}

	private LegacyDrawingHeaderFooter method_22()
	{
		LegacyDrawingHeaderFooter legacyDrawingHeaderFooter = new LegacyDrawingHeaderFooter();
		legacyDrawingHeaderFooter.Id = "rId3";
		return legacyDrawingHeaderFooter;
	}

	private Cell method_23(int int_2, int int_3, int int_4)
	{
		return method_26(method_36(int_2, int_3), int_4);
	}

	private Cell method_24(int int_2, int int_3, int int_4, string string_4)
	{
		return method_28(method_36(int_2, int_3), int_4, CellValues.String, string_4);
	}

	private Cell method_25(int int_2, int int_3, int int_4, CellValues cellValues_0, string string_4)
	{
		return method_28(method_36(int_2, int_3), int_4, cellValues_0, string_4);
	}

	private Cell method_26(string string_4, int int_2)
	{
		Cell cell = new Cell();
		cell.CellReference = string_4;
		cell.StyleIndex = Convert.ToUInt32(int_2);
		return cell;
	}

	private Cell method_27(string string_4, int int_2, string string_5)
	{
		return method_28(string_4, int_2, CellValues.String, string_5);
	}

	private Cell method_28(string string_4, int int_2, CellValues cellValues_0, string string_5)
	{
		Cell cell = new Cell();
		cell.CellReference = string_4;
		cell.StyleIndex = Convert.ToUInt32(int_2);
		cell.DataType = cellValues_0;
		cell.CellValue = new CellValue(string_5);
		return cell;
	}

	private void method_29(WorksheetPart worksheetPart_0, string string_4, int int_2, int int_3, int int_4, int int_5, int int_6, int int_7)
	{
		DrawingsPart drawingsPart = worksheetPart_0.DrawingsPart ?? worksheetPart_0.AddNewPart<DrawingsPart>();
		if (!worksheetPart_0.Worksheet.ChildElements.OfType<Drawing>().Any())
		{
			worksheetPart_0.Worksheet.Append(new Drawing
			{
				Id = worksheetPart_0.GetIdOfPart(drawingsPart)
			});
		}
		if (drawingsPart.WorksheetDrawing == null)
		{
			drawingsPart.WorksheetDrawing = new WorksheetDrawing();
		}
		WorksheetDrawing worksheetDrawing = drawingsPart.WorksheetDrawing;
		ImagePart imagePart = drawingsPart.AddImagePart(method_31(string_4));
		using (FileStream sourceStream = new FileStream(string_4, FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			imagePart.FeedData(sourceStream);
		}
		Class2228 @class = new Class2228(string_4, int_4, int_5, int_6, int_7);
		int num = @class.Width;
		int num2 = @class.Height;
		if (num2 > @class.Int32_1 || num > @class.Int32_0)
		{
			double val = (double)num / (double)@class.Int32_0;
			double val2 = (double)num2 / (double)@class.Int32_1;
			double num3 = Math.Max(val, val2);
			num = (int)((double)num / num3);
			num2 = (int)((double)num2 / num3);
		}
		int int32_ = @class.Int32_2;
		int int32_2 = @class.Int32_3;
		IEnumerable<DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties> source = worksheetDrawing.Descendants<DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties>();
		uint num4 = ((source.Count() <= 0) ? 1u : ((uint)(UInt32Value)worksheetDrawing.Descendants<DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties>().Max((DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties nonVisualDrawingProperties_0) => nonVisualDrawingProperties_0.Id.Value) + 1));
		OneCellAnchor oneCellAnchor = new OneCellAnchor(new DocumentFormat.OpenXml.Drawing.Spreadsheet.FromMarker
		{
			ColumnId = new ColumnId((int_2 - 1).ToString()),
			RowId = new RowId((int_3 - 1).ToString()),
			ColumnOffset = new ColumnOffset(int32_.ToString()),
			RowOffset = new RowOffset(int32_2.ToString())
		}, new Extent
		{
			Cx = num,
			Cy = num2
		}, new DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture(new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualPictureProperties(new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties
		{
			Id = num4,
			Name = "Picture " + num4,
			Description = string_4
		}, new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualPictureDrawingProperties(new PictureLocks
		{
			NoChangeAspect = true
		})), new DocumentFormat.OpenXml.Drawing.Spreadsheet.BlipFill(new Blip
		{
			Embed = drawingsPart.GetIdOfPart(imagePart),
			CompressionState = BlipCompressionValues.Print
		}, new Stretch(new FillRectangle())), new DocumentFormat.OpenXml.Drawing.Spreadsheet.ShapeProperties(new Transform2D(new DocumentFormat.OpenXml.Drawing.Offset
		{
			X = 0L,
			Y = 0L
		}, new Extents
		{
			Cx = num,
			Cy = num2
		}), new PresetGeometry
		{
			Preset = ShapeTypeValues.Rectangle
		})), new ClientData());
		worksheetDrawing.Append(oneCellAnchor);
	}

	private void method_30(WorksheetPart worksheetPart_0, int int_2, int int_3, int int_4, int int_5, string string_4, int int_6, int int_7, int int_8)
	{
		worksheetPart_0.Worksheet.Append(new Drawing
		{
			Id = "rId2"
		});
		DrawingsPart drawingsPart = worksheetPart_0.AddNewPart<DrawingsPart>("rId2");
		WorksheetDrawing worksheetDrawing = new WorksheetDrawing();
		worksheetDrawing.AddNamespaceDeclaration("xdr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
		worksheetDrawing.AddNamespaceDeclaration("a", "http://schemas.openxmlformats.org/drawingml/2006/main");
		Class2228 @class = new Class2228(string_4, int_7, int_8, 0, 0);
		int width = @class.Width;
		int num = @class.Height;
		if (num > @class.Int32_1 || width > @class.Int32_0)
		{
			double val = (double)width / (double)@class.Int32_0;
			double val2 = (double)num / (double)@class.Int32_1;
			double num2 = Math.Max(val, val2);
			width = (int)((double)width / num2);
			num = (int)((double)num / num2);
		}
		DocumentFormat.OpenXml.Drawing.Spreadsheet.FromMarker fromMarker = new DocumentFormat.OpenXml.Drawing.Spreadsheet.FromMarker();
		fromMarker.Append(new ColumnId(int_2.ToString()));
		fromMarker.Append(new ColumnOffset("0"));
		fromMarker.Append(new RowId(int_3.ToString()));
		fromMarker.Append(new RowOffset("0"));
		DocumentFormat.OpenXml.Drawing.Spreadsheet.ToMarker toMarker = new DocumentFormat.OpenXml.Drawing.Spreadsheet.ToMarker();
		toMarker.Append(new ColumnId(int_4.ToString()));
		toMarker.Append(new ColumnOffset("0"));
		toMarker.Append(new RowId(int_5.ToString()));
		toMarker.Append(new RowOffset(num.ToString()));
		DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture picture = new DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture();
		DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualPictureDrawingProperties nonVisualPictureDrawingProperties = new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualPictureDrawingProperties();
		nonVisualPictureDrawingProperties.Append(new PictureLocks
		{
			NoChangeAspect = true
		});
		DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualPictureProperties nonVisualPictureProperties = new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualPictureProperties();
		nonVisualPictureProperties.Append(new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties
		{
			Id = Convert.ToUInt32(int_6),
			Name = "Picture " + int_6
		});
		nonVisualPictureProperties.Append(nonVisualPictureDrawingProperties);
		DocumentFormat.OpenXml.Drawing.Spreadsheet.BlipFill blipFill = new DocumentFormat.OpenXml.Drawing.Spreadsheet.BlipFill();
		Blip blip = new Blip();
		blip.Embed = "rId" + int_6;
		blip.CompressionState = BlipCompressionValues.Print;
		Blip blip2 = blip;
		blip2.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
		blipFill.Append(blip2);
		Stretch stretch = new Stretch();
		stretch.Append(new FillRectangle());
		blipFill.Append(stretch);
		picture.Append(nonVisualPictureProperties);
		picture.Append(blipFill);
		DocumentFormat.OpenXml.Drawing.Spreadsheet.ShapeProperties shapeProperties = new DocumentFormat.OpenXml.Drawing.Spreadsheet.ShapeProperties();
		shapeProperties.Append(new PresetGeometry
		{
			Preset = ShapeTypeValues.Rectangle
		});
		picture.Append(shapeProperties);
		TwoCellAnchor twoCellAnchor = new TwoCellAnchor();
		twoCellAnchor.Append(fromMarker);
		twoCellAnchor.Append(toMarker);
		twoCellAnchor.Append(picture);
		twoCellAnchor.Append(new ClientData());
		worksheetDrawing.Append(twoCellAnchor);
		drawingsPart.WorksheetDrawing = worksheetDrawing;
		ImagePart imagePart = drawingsPart.AddImagePart(method_31(string_4), "rId" + int_6);
		using FileStream sourceStream = new FileStream(string_4, FileMode.Open);
		imagePart.FeedData(sourceStream);
	}

	private PartTypeInfo method_31(string string_4)
	{
		switch (System.IO.Path.GetExtension(string_4).ToLower())
		{
		case ".bmp":
			return ImagePartType.Bmp;
		case ".gif":
			return ImagePartType.Gif;
		case ".jpg":
		case ".jpeg":
			return ImagePartType.Jpeg;
		case ".png":
			return ImagePartType.Png;
		default:
			throw new Exception("Unhandled Image Format");
		}
	}

	private string method_32()
	{
		return "CP" + Thread.CurrentThread.CurrentUICulture.TextInfo.ANSICodePage;
	}

	private string method_33(string string_4)
	{
		return mResourceManager.GetString(string_4, Thread.CurrentThread.CurrentUICulture);
	}

	private string method_34(string string_4, string string_5)
	{
		return $"{string_4} = {string_5}";
	}

	private void method_35(NestingReport nestingReport_0)
	{
		try
		{
			for (int i = 0; i < nestingReport_0.Content.Count; i++)
			{
				nestingReport_0.Content.ForEach((NestingReportSheet nestingReportSheet_0) =>
				{
					nestingReportSheet_0.ShapesImgFilePaths.ForEach(File.Delete);
				});
				Utils.DeleteFiles(nestingReport_0.Content[i].BarcodeImgFilePaths);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private string method_36(int int_2, int int_3)
	{
		return GetColumnName(int_3) + int_2;
	}

	[CompilerGenerated]
	private static string smethod_1(NestingReportSheet nestingReportSheet_0)
	{
		return nestingReportSheet_0.EssiFileName;
	}

	[CompilerGenerated]
	private static void smethod_2(NestingReportSheet nestingReportSheet_0)
	{
		nestingReportSheet_0.ShapesImgFilePaths.ForEach(File.Delete);
	}

	[CompilerGenerated]
	private static string smethod_3(NestingReportSheet nestingReportSheet_0)
	{
		return nestingReportSheet_0.EssiFileName;
	}

	[CompilerGenerated]
	private static string smethod_4(NestingReportSheet nestingReportSheet_0)
	{
		return nestingReportSheet_0.EssiFileName;
	}

	[CompilerGenerated]
	private static double smethod_5(PartInfo partInfo_0)
	{
		return partInfo_0.NetWeight * (double)partInfo_0.Quantity;
	}

	[CompilerGenerated]
	private static double smethod_6(PartInfo partInfo_0)
	{
		return partInfo_0.NetWeight * (double)partInfo_0.Quantity;
	}

	[CompilerGenerated]
	private static int smethod_7(NestingReportSheet nestingReportSheet_0)
	{
		return nestingReportSheet_0.SheetRepeatCount;
	}

	[CompilerGenerated]
	private static uint smethod_8(DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties nonVisualDrawingProperties_0)
	{
		return nonVisualDrawingProperties_0.Id.Value;
	}

	[CompilerGenerated]
	private static void smethod_9(NestingReportSheet nestingReportSheet_0)
	{
		nestingReportSheet_0.ShapesImgFilePaths.ForEach(File.Delete);
	}
}
