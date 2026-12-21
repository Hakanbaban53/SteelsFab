using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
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
using SteelsCAM.Data;

namespace SteelsCAM.CadCam
{
    public class ExcelReportHelper
    {
        public ResourceManager mResourceManager { get; set; } = CustomResourceManager.PDFResourceManager();

        private List<Class2229> list_0;

        private Class2230 class2230_0;

        private List<string> list_1;

        private readonly DoubleValue doubleValue_0 = 22.5;

        private readonly DoubleValue doubleValue_1 = 227.0;

        private readonly DoubleValue doubleValue_2 = 40.0;

        private readonly DoubleValue doubleValue_3 = 50.0;

        private bool bool_0 = true;

        public bool CreateSheetPlan(string string4, NestingReport nestingReport0, PdfExportSettings pdfExportSettings0)
        {
            SpreadsheetDocument? spreadsheetDocument = null;
            list_0 = [];
            class2230_0 = new Class2230(0, 0);
            list_1 = [];
            try
            {
                spreadsheetDocument = SpreadsheetDocument.Create(string4, SpreadsheetDocumentType.Workbook);
                WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                method_0(workbookPart);
                method_1(workbookPart);
                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
                Worksheet worksheet = method_2();
                SheetData sheetData = new();
                method_3(worksheetPart, nestingReport0.Headers.IsNullOrEmpty() ? string.Empty : nestingReport0.Headers.First().LogoPath);
                worksheetPart.Worksheet = worksheet;
                if (pdfExportSettings0.ShowTotalCutList || pdfExportSettings0.ShowTotalJobList)
                {
                    _ = class2230_0.method_1(bool_0: true);
                    method_12(nestingReport0, sheetData, pdfExportSettings0);
                }
                bool_0 = smethod_0(pdfExportSettings0);
                for (int i = 0; i < nestingReport0.Content.Count; i++)
                {
                    _ = !pdfExportSettings0.ShowTotalCutList && !pdfExportSettings0.ShowTotalJobList
                        ? i == 0 ? class2230_0.method_1(bool_0: true) : class2230_0.method_4()
                        : class2230_0.method_4();
                    nestingReport0.Headers[i].FileName = nestingReport0.Content[i].EssiFileName;
                    method_4(nestingReport0.Headers[i], nestingReport0.Content[i], sheetData);
                    method_6(nestingReport0.Content[i], sheetData, pdfExportSettings0);
                }
                method_11(nestingReport0, sheetData, bool_1: false);
                worksheetPart.Worksheet.Append(sheetData);
                worksheetPart.Worksheet.Append(method_16());
                worksheetPart.Worksheet.Append(method_17());
                worksheetPart.Worksheet.Append(method_18());
                worksheetPart.Worksheet.Append(Method19());
                worksheetPart.Worksheet.Append(Method20(class2230_0.List_0));
                Method21(worksheetPart);
                worksheetPart.Worksheet.Append(method_22());
                method_35(nestingReport0);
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

        public bool CreateSheetPlanSheetBySheet(string string4, NestingReport nestingReport0, PdfExportSettings pdfExportSettings0, bool bool1, PdfExportSettings pdfExportSettings1)
        {
            SpreadsheetDocument? spreadsheetDocument = null;
            try
            {
                for (int i = 0; i < nestingReport0.Content.Count; i++)
                {
                    list_0 = [];
                    class2230_0 = new Class2230(0, 0);
                    list_1 = [];
                    NestingReportHeader nestingReportHeader = nestingReport0.Headers[i];
                    string? directoryName = System.IO.Path.GetDirectoryName(string4);
                    _ = System.IO.Path.GetFileNameWithoutExtension(string4);
                    _ = nestingReport0.Content.Select(nestingReportSheet_0 => nestingReportSheet_0.EssiFileName).Distinct().Count();
                    string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(nestingReportHeader.FileName);
                    string empty = string.Empty;
                    string text = $"{PdfHelper.GenerateFileNameOnly(pdfExportSettings1, fileNameWithoutExtension, i, bool1)}.xlsx";
                    empty = System.IO.Path.Combine(directoryName, text);
                    nestingReportHeader.FileName = text;
                    spreadsheetDocument = SpreadsheetDocument.Create(empty, SpreadsheetDocumentType.Workbook);
                    WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                    method_0(workbookPart);
                    method_1(workbookPart);
                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
                    Worksheet worksheet = method_2();
                    SheetData sheetData = new();
                    bool_0 = true;
                    method_3(worksheetPart, nestingReport0.Headers.First().LogoPath);
                    worksheetPart.Worksheet = worksheet;
                    _ = class2230_0.method_1(bool_0: true);
                    nestingReport0.Headers[i].FileName = nestingReport0.Content[i].EssiFileName;
                    method_4(nestingReport0.Headers[i], nestingReport0.Content[i], sheetData);
                    method_6(nestingReport0.Content[i], sheetData, pdfExportSettings0);
                    worksheetPart.Worksheet.Append(sheetData);
                    worksheetPart.Worksheet.Append(method_16());
                    worksheetPart.Worksheet.Append(method_17());
                    worksheetPart.Worksheet.Append(method_18());
                    worksheetPart.Worksheet.Append(Method19());
                    worksheetPart.Worksheet.Append(Method20(class2230_0.List_0));
                    Method21(worksheetPart);
                    worksheetPart.Worksheet.Append(method_22());
                    spreadsheetDocument.WorkbookPart.Workbook.Save();
                    spreadsheetDocument.Dispose();
                }
                if (PdfHelper.HasAnyBevelPartInformation(nestingReport0))
                {
                    _ = CreateSheetForBevelPartSummaryOnly(string4, nestingReport0, pdfExportSettings1);
                }
                if (pdfExportSettings0.ShowTotalCutList || pdfExportSettings0.ShowTotalJobList)
                {
                    _ = CreateSheetForPartSummaryOnly(string4, nestingReport0, pdfExportSettings0, pdfExportSettings1);
                }
                try
                {
                    for (int num = 0; num < nestingReport0.Content.Count; num++)
                    {
                        File.Delete(nestingReport0.Content[num].Nesting);
                        nestingReport0.Content.ForEach(nestingReportSheet_0 =>
                        {
                            nestingReportSheet_0.ShapesImgFilePaths.ForEach(File.Delete);
                        });
                        Utils.DeleteFiles(nestingReport0.Content[num].BarcodeImgFilePaths);
                        nestingReport0.Content[num].BarcodeImgFilePaths = null;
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
                method_35(nestingReport0);
            }
            return true;
        }

        public bool CreateSheetForPartSummaryOnly(string string4, NestingReport nestingReport0, PdfExportSettings pdfExportSettings0, PdfExportSettings pdfExportSettings1)
        {
            try
            {
                list_0 = [];
                class2230_0 = new Class2230(0, 0);
                list_1 = [];
                string? directoryName = System.IO.Path.GetDirectoryName(string4);
                string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(string4);
                ArgumentNullException.ThrowIfNull(nestingReport0);
                _ = nestingReport0.Content.Select(nestingReportSheet_0 => nestingReportSheet_0.EssiFileName).Distinct().Count();
                ArgumentNullException.ThrowIfNull(pdfExportSettings1);
                string summaryPath = System.IO.Path.Combine(directoryName ?? string.Empty,
                    $"{fileNameWithoutExtension}{pdfExportSettings1.SymbolBetweenFileNameAndNumber}JobSummary.xlsx");
                using SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(summaryPath, SpreadsheetDocumentType.Workbook);
                WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                method_0(workbookPart);
                method_1(workbookPart);
                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
                Worksheet worksheet = method_2();
                SheetData sheetData = new();
                method_3(worksheetPart, nestingReport0.Headers.First().LogoPath);
                worksheetPart.Worksheet = worksheet;
                _ = class2230_0.method_1(bool_0: true);
                if (pdfExportSettings0.ShowTotalCutList || pdfExportSettings0.ShowTotalJobList)
                {
                    method_12(nestingReport0, sheetData, pdfExportSettings0);
                }
                worksheetPart.Worksheet.Append(sheetData);
                worksheetPart.Worksheet.Append(method_16());
                worksheetPart.Worksheet.Append(method_17());
                worksheetPart.Worksheet.Append(method_18());
                worksheetPart.Worksheet.Append(Method19());
                worksheetPart.Worksheet.Append(Method20(class2230_0.List_0));
                Method21(worksheetPart);
                worksheetPart.Worksheet.Append(method_22());
                spreadsheetDocument.WorkbookPart.Workbook.Save();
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

        public bool CreateSheetForBevelPartSummaryOnly(string string4, NestingReport nestingReport0, PdfExportSettings pdfExportSettings1)
        {
            try
            {
                list_0 = [];
                class2230_0 = new Class2230(0, 0);
                list_1 = [];
                string? directoryName = System.IO.Path.GetDirectoryName(string4);
                string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(string4);
                ArgumentNullException.ThrowIfNull(nestingReport0);
                _ = nestingReport0.Content.Select(nestingReportSheet_0 => nestingReportSheet_0.EssiFileName).Distinct().Count();
                ArgumentNullException.ThrowIfNull(pdfExportSettings1);
                string summaryPath = System.IO.Path.Combine(directoryName ?? string.Empty,
                    $"{fileNameWithoutExtension}{pdfExportSettings1.SymbolBetweenFileNameAndNumber}BevelSummary.xlsx");
                using SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(summaryPath, SpreadsheetDocumentType.Workbook);
                WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                method_0(workbookPart);
                method_1(workbookPart);
                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
                Worksheet worksheet = method_2();
                SheetData sheetData = new();
                method_3(worksheetPart, nestingReport0.Headers.First().LogoPath);
                worksheetPart.Worksheet = worksheet;
                _ = class2230_0.method_1(bool_0: true);
                method_11(nestingReport0, sheetData, bool_1: true);
                worksheetPart.Worksheet.Append(sheetData);
                worksheetPart.Worksheet.Append(method_16());
                worksheetPart.Worksheet.Append(method_17());
                worksheetPart.Worksheet.Append(method_18());
                worksheetPart.Worksheet.Append(Method19());
                worksheetPart.Worksheet.Append(Method20(class2230_0.List_0));
                Method21(worksheetPart);
                worksheetPart.Worksheet.Append(method_22());
                spreadsheetDocument.WorkbookPart.Workbook.Save();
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

        public static string GetColumnName(int int2)
        {
            string text = "";
            uint num = Convert.ToUInt32(int2);
            while (num != 0)
            {
                uint num2 = (num - 1) % 26;
                text = Convert.ToChar(65 + num2) + text;
                num = (num - num2) / 26;
            }
            return text;
        }

        private static void method_0(WorkbookPart workbookPart_0)
        {
            Workbook workbook = new();
            workbook.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            BookViews bookViews = new();
            WorkbookView workbookView = new()
            {
                XWindow = 240,
                YWindow = 105,
                WindowWidth = 14805u,
                WindowHeight = 8010u
            };
            WorkbookView workbookView2 = workbookView;
            bookViews.Append(workbookView2);
            Sheets sheets = new();
            Sheet sheet = new()
            {
                Name = "Report",
                SheetId = 1u,
                Id = "rId1"
            };
            Sheet sheet2 = sheet;
            sheets.Append(sheet2);
            workbook.Append(bookViews);
            workbook.Append(sheets);
            workbookPart_0.Workbook = workbook;
        }

        private static void method_1(WorkbookPart workbookPart_0)
        {
            WorkbookStylesPart workbookStylesPart = workbookPart_0.AddNewPart<WorkbookStylesPart>("rId3");
            Stylesheet stylesheet = new()
            {
                MCAttributes = new MarkupCompatibilityAttributes
                {
                    Ignorable = "x14ac"
                }
            };
            Stylesheet stylesheet2 = stylesheet;
            stylesheet2.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            stylesheet2.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
            DocumentFormat.OpenXml.Spreadsheet.Fonts fonts = new()
            {
                Count = 3u,
                KnownFonts = true
            };
            DocumentFormat.OpenXml.Spreadsheet.Fonts fonts2 = fonts;
            Font font = new();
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
            Font font2 = new();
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
            Font font3 = new();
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
            Fills fills = new()
            {
                Count = 4u
            };
            Fills fills2 = fills;
            DocumentFormat.OpenXml.Spreadsheet.Fill fill = new();
            fill.Append(new DocumentFormat.OpenXml.Spreadsheet.PatternFill
            {
                PatternType = PatternValues.None
            });
            DocumentFormat.OpenXml.Spreadsheet.Fill fill2 = new();
            fill2.Append(new DocumentFormat.OpenXml.Spreadsheet.PatternFill
            {
                PatternType = PatternValues.Gray125
            });
            DocumentFormat.OpenXml.Spreadsheet.Fill fill3 = new();
            DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill = new()
            {
                PatternType = PatternValues.Solid
            };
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
            DocumentFormat.OpenXml.Spreadsheet.Fill fill4 = new();
            DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill3 = new()
            {
                PatternType = PatternValues.Solid
            };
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
            DocumentFormat.OpenXml.Spreadsheet.Fill fill5 = new();
            DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill5 = new()
            {
                PatternType = PatternValues.Solid
            };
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
            DocumentFormat.OpenXml.Spreadsheet.Fill fill6 = new();
            DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill7 = new()
            {
                PatternType = PatternValues.Solid
            };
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
            Borders borders = new()
            {
                Count = 3u
            };
            Borders borders2 = borders;
            Border border = new();
            border.Append(new DocumentFormat.OpenXml.Spreadsheet.LeftBorder());
            border.Append(new DocumentFormat.OpenXml.Spreadsheet.RightBorder());
            border.Append(new DocumentFormat.OpenXml.Spreadsheet.TopBorder());
            border.Append(new DocumentFormat.OpenXml.Spreadsheet.BottomBorder());
            border.Append(new DiagonalBorder());
            DocumentFormat.OpenXml.Spreadsheet.LeftBorder leftBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.LeftBorder leftBorder2 = leftBorder;
            DocumentFormat.OpenXml.Spreadsheet.RightBorder rightBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.RightBorder rightBorder2 = rightBorder;
            DocumentFormat.OpenXml.Spreadsheet.TopBorder topBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.TopBorder topBorder2 = topBorder;
            DocumentFormat.OpenXml.Spreadsheet.BottomBorder bottomBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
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
            Border border2 = new();
            border2.Append(leftBorder2);
            border2.Append(rightBorder2);
            border2.Append(topBorder2);
            border2.Append(bottomBorder2);
            border2.Append(new DiagonalBorder());
            DocumentFormat.OpenXml.Spreadsheet.LeftBorder leftBorder3 = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.LeftBorder leftBorder4 = leftBorder3;
            DocumentFormat.OpenXml.Spreadsheet.TopBorder topBorder3 = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.TopBorder topBorder4 = topBorder3;
            DocumentFormat.OpenXml.Spreadsheet.BottomBorder bottomBorder3 = new()
            {
                Style = BorderStyleValues.Thin
            };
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
            Border border3 = new();
            border3.Append(new DocumentFormat.OpenXml.Spreadsheet.LeftBorder());
            border3.Append(new DocumentFormat.OpenXml.Spreadsheet.RightBorder());
            border3.Append(topBorder4);
            border3.Append(bottomBorder4);
            border3.Append(new DiagonalBorder());
            Border border4 = new();
            border4.Append(leftBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.LeftBorder);
            border4.Append(rightBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.RightBorder);
            border4.Append(topBorder4.Clone() as DocumentFormat.OpenXml.Spreadsheet.TopBorder);
            border4.Append(new DocumentFormat.OpenXml.Spreadsheet.BottomBorder());
            border4.Append(new DiagonalBorder());
            Border border5 = new();
            border5.Append(leftBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.LeftBorder);
            border5.Append(rightBorder2.Clone() as DocumentFormat.OpenXml.Spreadsheet.RightBorder);
            border5.Append(new DocumentFormat.OpenXml.Spreadsheet.TopBorder());
            border5.Append(new DocumentFormat.OpenXml.Spreadsheet.BottomBorder());
            border5.Append(new DiagonalBorder());
            Border border6 = new();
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
            CellStyleFormats cellStyleFormats = new()
            {
                Count = 1u
            };
            CellStyleFormats cellStyleFormats2 = cellStyleFormats;
            cellStyleFormats2.Append(new CellFormat
            {
                NumberFormatId = 0u,
                FontId = 0u,
                FillId = 0u,
                BorderId = 0u
            });
            CellFormats cellFormats = new()
            {
                Count = 10u
            };
            CellFormats cellFormats2 = cellFormats;
            CellFormat cellFormat = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 2u,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat2 = cellFormat;
            cellFormat2.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat3 = new()
            {
                NumberFormatId = 0u,
                FontId = 2u,
                FillId = 0u,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat4 = cellFormat3;
            cellFormat4.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat5 = new()
            {
                NumberFormatId = 0u,
                FontId = 2u,
                FillId = 0u,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat6 = cellFormat5;
            cellFormat6.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat7 = new()
            {
                NumberFormatId = 0u,
                FontId = 0u,
                FillId = 0u,
                BorderId = 0u,
                FormatId = 0u,
                ApplyAlignment = true
            };
            CellFormat cellFormat8 = cellFormat7;
            cellFormat8.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat9 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 3u,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat10 = cellFormat9;
            cellFormat10.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat11 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 4u,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat12 = cellFormat11;
            cellFormat12.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat13 = new()
            {
                NumberFormatId = 0u,
                FontId = 2u,
                FillId = 0u,
                BorderId = 0u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat14 = cellFormat13;
            cellFormat14.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat15 = new()
            {
                NumberFormatId = 0u,
                FontId = 2u,
                FillId = 0u,
                BorderId = 2u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat16 = cellFormat15;
            cellFormat16.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat17 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 0u,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat18 = cellFormat17;
            cellFormat18.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat19 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 4u,
                BorderId = 1u,
                FormatId = 2u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat20 = cellFormat19;
            cellFormat20.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Right,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat21 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 3u,
                BorderId = 3u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat22 = cellFormat21;
            cellFormat22.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat23 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 3u,
                BorderId = 4u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat24 = cellFormat23;
            cellFormat24.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat25 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 3u,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat26 = cellFormat25;
            cellFormat26.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat27 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 3u,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat28 = cellFormat27;
            cellFormat28.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat29 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 0u,
                BorderId = 5u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat30 = cellFormat29;
            cellFormat30.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Left,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat31 = new()
            {
                NumberFormatId = 0u,
                FontId = 2u,
                FillId = 0u,
                BorderId = 0u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyBorder = false,
                ApplyAlignment = true
            };
            CellFormat cellFormat32 = cellFormat31;
            cellFormat32.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat33 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 3u,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
            CellFormat cellFormat34 = cellFormat33;
            cellFormat34.Append(new Alignment
            {
                TextRotation = 90u,
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat cellFormat35 = new()
            {
                NumberFormatId = 0u,
                FontId = 1u,
                FillId = 5u,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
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
            CellStyles cellStyles = new()
            {
                Count = 1u
            };
            CellStyles cellStyles2 = cellStyles;
            CellStyle cellStyle = new()
            {
                Name = "Normal",
                FormatId = 0u,
                BuiltinId = 0u
            };
            CellStyle cellStyle2 = cellStyle;
            cellStyles2.Append(cellStyle2);
            DifferentialFormats differentialFormats = new()
            {
                Count = 0u
            };
            DifferentialFormats differentialFormats2 = differentialFormats;
            TableStyles tableStyles = new()
            {
                Count = 0u,
                DefaultTableStyle = "TableStyleMedium2",
                DefaultPivotStyle = "PivotStyleMedium9"
            };
            TableStyles tableStyles2 = tableStyles;
            Colors colors = new();
            MruColors mruColors = new();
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
            StylesheetExtensionList stylesheetExtensionList = new();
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

        private static Worksheet method_2()
        {
            Worksheet worksheet = new()
            {
                MCAttributes = new MarkupCompatibilityAttributes
                {
                    Ignorable = "x14ac"
                }
            };
            Worksheet worksheet2 = worksheet;
            worksheet2.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            worksheet2.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            worksheet2.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
            SheetViews sheetViews = new();
            sheetViews.Append(new SheetView
            {
                TabSelected = true,
                View = SheetViewValues.PageLayout,
                ZoomScaleNormal = 100u,
                WorkbookViewId = 0u
            });
            Columns columns = new();
            Column column = new()
            {
                Min = 1u,
                Max = 1u,
                Width = 8.0,
                CustomWidth = true
            };
            Column column2 = column;
            Column column3 = new()
            {
                Min = 2u,
                Max = 2u,
                Width = 11.28515625,
                CustomWidth = true
            };
            Column column4 = column3;
            Column column5 = new()
            {
                Min = 3u,
                Max = 3u,
                Width = 12.7109375,
                CustomWidth = true
            };
            Column column6 = column5;
            Column column7 = new()
            {
                Min = 4u,
                Max = 4u,
                Width = 9.85546875,
                CustomWidth = true
            };
            Column column8 = column7;
            Column column9 = new()
            {
                Min = 5u,
                Max = 5u,
                Width = 8.0,
                CustomWidth = true
            };
            Column column10 = column9;
            Column column11 = new()
            {
                Min = 6u,
                Max = 6u,
                Width = 5.7109375,
                CustomWidth = true
            };
            Column column12 = column11;
            Column column13 = new()
            {
                Min = 7u,
                Max = 7u,
                Width = 8.0,
                CustomWidth = true
            };
            Column column14 = column13;
            Column column15 = new()
            {
                Min = 8u,
                Max = 8u,
                Width = 9.28515625,
                CustomWidth = true
            };
            Column column16 = column15;
            Column column17 = new()
            {
                Min = 9u,
                Max = 9u,
                Width = 15.0,
                CustomWidth = true
            };
            Column column18 = column17;
            Column column19 = new()
            {
                Min = 10u,
                Max = 10u,
                Width = 15.0,
                CustomWidth = true
            };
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

        private static void method_3(WorksheetPart worksheetPart_0, string string_4)
        {
            VmlDrawingPart vmlDrawingPart = worksheetPart_0.AddNewPart<VmlDrawingPart>("rId3");
            XmlTextWriter xmlTextWriter = new(vmlDrawingPart.GetStream(FileMode.Create), Encoding.UTF8);
            xmlTextWriter.WriteRaw("<xml xmlns:v=\"urn:schemas-microsoft-com:vml\"\r\n xmlns:o=\"urn:schemas-microsoft-com:office:office\"\r\n xmlns:x=\"urn:schemas-microsoft-com:office:excel\">\r\n <o:shapelayout v:ext=\"edit\">\r\n  <o:idmap v:ext=\"edit\" data=\"1\"/>\r\n </o:shapelayout><v:shapetype id=\"_x0000_t75\" coordsize=\"21600,21600\" o:spt=\"75\"\r\n  o:preferrelative=\"t\" path=\"m@4@5l@4@11@9@11@9@5xe\" filled=\"f\" stroked=\"f\">\r\n  <v:stroke joinstyle=\"miter\"/>\r\n  <v:formulas>\r\n   <v:f eqn=\"if lineDrawn pixelLineWidth 0\"/>\r\n   <v:f eqn=\"sum @0 1 0\"/>\r\n   <v:f eqn=\"sum 0 0 @1\"/>\r\n   <v:f eqn=\"prod @2 1 2\"/>\r\n   <v:f eqn=\"prod @3 21600 pixelWidth\"/>\r\n   <v:f eqn=\"prod @3 21600 pixelHeight\"/>\r\n   <v:f eqn=\"sum @0 0 1\"/>\r\n   <v:f eqn=\"prod @6 1 2\"/>\r\n   <v:f eqn=\"prod @7 21600 pixelWidth\"/>\r\n   <v:f eqn=\"sum @8 21600 0\"/>\r\n   <v:f eqn=\"prod @7 21600 pixelHeight\"/>\r\n   <v:f eqn=\"sum @10 21600 0\"/>\r\n  </v:formulas>\r\n  <v:path o:extrusionok=\"f\" gradientshapeok=\"t\" o:connecttype=\"rect\"/>\r\n  <o:lock v:ext=\"edit\" aspectratio=\"t\"/>\r\n </v:shapetype><v:shape id=\"LH\" o:spid=\"_x0000_s1025\" type=\"#_x0000_t75\"\r\n  style='position:absolute;margin-left:0;margin-top:0;width:93.2pt;height:40pt;\r\n  z-index:1'>\r\n  <v:imagedata o:relid=\"rId1\" o:title=\"reportlogo\"/>\r\n  <o:lock v:ext=\"edit\" rotation=\"t\"/>\r\n </v:shape></xml>");
            xmlTextWriter.Flush();
            xmlTextWriter.Close();
            ImagePart imagePart = vmlDrawingPart.AddImagePart(ImagePartType.Png, "rId1");
            using FileStream sourceStream = new(string_4, FileMode.Open, FileAccess.Read, FileShare.Read);
            imagePart.FeedData(sourceStream);
        }

        private void method_4(NestingReportHeader nestingReportHeader_0, NestingReportSheet nestingReportSheet_0, SheetData sheetData_0)
        {
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue_0,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row2 = row;
            row2.Append(method_27(class2230_0.method_0(), 1, Method33("CUSTOMER_NAME")));
            row2.Append(method_27(class2230_0.method_3(), 3, nestingReportHeader_0.CustomerName));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(method_27(class2230_0.method_3(), 1, Method33("MACHINE_TYPE")));
            row2.Append(method_27(class2230_0.method_3(), 3, nestingReportHeader_0.MachineName));
            row2.Append(method_27(class2230_0.method_3(), 1, Method33("FILE_NAME")));
            row2.Append(method_27(class2230_0.method_3(), 3, nestingReportHeader_0.FileName));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            list_1.Add("B" + class2230_0.Int32_0 + ":D" + class2230_0.Int32_0);
            list_1.Add("H" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
            _ = class2230_0.method_1(bool_0: true);
            Row row3 = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue_0,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row4 = row3;
            row4.Append(method_27(class2230_0.method_0(), 1, Method33("SHEET_SIZE")));
            row4.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit((nestingReportHeader_0.SheetWidth.ToString("#.##", CultureInfo.CurrentCulture).Replace(" ", "") + "X" + nestingReportHeader_0.SheetHeight.ToString("#.##", CultureInfo.CurrentCulture)).Replace(" ", "", StringComparison.Ordinal))));
            row4.Append(method_27(class2230_0.method_3(), 1, Method33("REPEAT_SHEET_NO")));
            row4.Append(method_28(class2230_0.method_3(), 2, CellValues.Number, nestingReportHeader_0.Repeats.ToString(CultureInfo.CurrentCulture)));
            row4.Append(method_27(class2230_0.method_3(), 1, ReportHelper.AppendUnitV2(Method33("THICKNESS"))));
            row4.Append(method_27(class2230_0.method_3(), 2, nestingReportHeader_0.SheetThickness));
            row4.Append(method_27(class2230_0.method_3(), 1, Method33("AMPERAGE")));
            row4.Append(method_27(class2230_0.method_3(), 2, nestingReportHeader_0.SheetAmperage));
            row4.Append(method_27(class2230_0.method_3(), 1, Method33("MATERIAL")));
            row4.Append(method_27(class2230_0.method_3(), 2, nestingReportHeader_0.SheetMaterial));
            _ = class2230_0.method_1(bool_0: true);
            Row row5 = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue_0,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row6 = row5;
            row6.Append(method_27(class2230_0.method_0(), 1, Method33("LEFT_EDGE")));
            row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.LeftMargin.ToString(CultureInfo.CurrentCulture))));
            row6.Append(method_27(class2230_0.method_3(), 1, Method33("RIGHT_EDGE")));
            row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.RightMargin.ToString(CultureInfo.CurrentCulture))));
            row6.Append(method_27(class2230_0.method_3(), 1, Method33("BOTTOM_EDGE")));
            row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.BottomMargin.ToString(CultureInfo.CurrentCulture))));
            row6.Append(method_27(class2230_0.method_3(), 1, Method33("TOP_EDGE")));
            row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.TopMargin.ToString(CultureInfo.CurrentCulture))));
            row6.Append(method_27(class2230_0.method_3(), 1, Method33("PART_SPACING")));
            row6.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendUnit(nestingReportSheet_0.DistanceBetweenShapes.ToString(CultureInfo.CurrentCulture))));
            sheetData_0.Append(row2);
            sheetData_0.Append(row4);
            sheetData_0.Append(row6);
        }

        private Row method_5(string string_4, string string_5, string string_6, string string_7, string string_8)
        {
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue_0,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row2 = row;
            row2.Append(method_27(class2230_0.method_0(), 14, string_4));
            row2.Append(Method26(class2230_0.method_3(), 14));
            row2.Append(method_27(class2230_0.method_3(), 15, string_5));
            row2.Append(Method26(class2230_0.method_3(), 16));
            row2.Append(Method26(class2230_0.method_3(), 16));
            row2.Append(Method26(class2230_0.method_3(), 16));
            row2.Append(method_27(class2230_0.method_3(), 14, string_6));
            row2.Append(Method26(class2230_0.method_3(), 14));
            row2.Append(method_27(class2230_0.method_3(), 15, string_7));
            row2.Append(method_27(class2230_0.method_3(), 15, string_8));
            return row2;
        }

        private void method_6(NestingReportSheet nestingReportSheet_0, SheetData sheetData_0, PdfExportSettings pdfExportSettings_0)
        {
            _ = class2230_0.method_1(bool_0: true);
            _ = class2230_0.method_1(bool_0: true);
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue_1,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row2 = row;
            row2.Append(Method26(class2230_0.method_0(), 7));
            row2.Append(Method26(class2230_0.method_3(), 7));
            row2.Append(Method26(class2230_0.method_3(), 7));
            row2.Append(Method26(class2230_0.method_3(), 7));
            row2.Append(Method26(class2230_0.method_3(), 7));
            row2.Append(Method26(class2230_0.method_3(), 7));
            row2.Append(Method26(class2230_0.method_3(), 7));
            row2.Append(Method26(class2230_0.method_3(), 7));
            row2.Append(Method26(class2230_0.method_3(), 7));
            row2.Append(Method26(class2230_0.method_3(), 7));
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
            DisplayTimeDetails displayTimeDetails = new(nestingReportSheet_0.PiercingTime, nestingReportSheet_0.LeadInLeadOutTime, timeSpan_, nestingReportSheet_0.RapidTraversingTime, nestingReportSheet_0.ExtraTime.LoopsCuttingTime, nestingReportSheet_0.ExtraTime.MicroJointCuttingTime, nestingReportSheet_0.ExtraTime.CommonConsiderLinesCuttingTime, nestingReportSheet_0.MarkingTime);
            _ = class2230_0.method_1(bool_0: true);
            _ = class2230_0.method_1(bool_0: true);
            if (pdfExportSettings_0.ShowPartCuttingTime.Value)
            {
                Row row3 = method_5(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("PART_CUTTING_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalPartCuttingTime, bool0: false), string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("TOTAL_PIERCING"), "="), nestingReportSheet_0.PiercingNo.ToString(CultureInfo.CurrentCulture), string.Empty);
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
            _ = class2230_0.method_1(bool_0: true);
            Row row4 = method_5(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("TOTAL_PIERCING_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalPiercingTime, bool0: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(Method33("TOTAL_PARTS_WEIGHT"), nestingReportSheet_0.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", num3.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", num7.ToString("P", CultureInfo.CurrentCulture).Trim('%')));
            list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
            list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
            sheetData_0.Append(row4);
            _ = class2230_0.method_1(bool_0: true);
            if (pdfExportSettings_0.ShowLeadInOutCuttingTime.Value)
            {
                Row row5 = method_5(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("LEAD_IN_OUT_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalLeadInOutTime, bool0: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(Method33("REUSABLE"), nestingReportSheet_0.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", num5.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", num8.ToString("P", CultureInfo.CurrentCulture).Trim('%')));
                list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
                list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                sheetData_0.Append(row5);
            }
            _ = class2230_0.method_1(bool_0: true);
            if (pdfExportSettings_0.ShowRapidTraverseTime.Value)
            {
                Row row6 = method_5(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("RAPID_TRAVERSE_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalRapidTraverseTime, bool0: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(Method33("SCRAP"), nestingReportSheet_0.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", num4.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", num9.ToString("P", CultureInfo.CurrentCulture).Trim('%')));
                list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
                list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                sheetData_0.Append(row6);
            }
            if (pdfExportSettings_0.ShowExtraCutting)
            {
                _ = class2230_0.method_1(bool_0: true);
                Row row7 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue_0,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row8 = row7;
                string text = class2230_0.method_0();
                row8.Append(method_27(class2230_0.method_0(), 17, string.Format(CultureInfo.CurrentCulture, "{0} = ", Method33("EXTRA_CUTTING_TIME"))));
                row8.Append(method_27(class2230_0.method_3(), 14, Method33("LOOPS")));
                row8.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalLoopsCuttingTime, bool0: false)));
                row8.Append(Method26(class2230_0.method_3(), 16));
                row8.Append(Method26(class2230_0.method_3(), 16));
                row8.Append(Method26(class2230_0.method_3(), 16));
                row8.Append(method_27(class2230_0.method_3(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(Method33("TOTAL_SHEET_WEIGHT"), nestingReportSheet_0.MeasurementUnit), "=")));
                row8.Append(Method26(class2230_0.method_3(), 14));
                row8.Append(method_27(class2230_0.method_3(), 15, num6.ToString("0.00", CultureInfo.CurrentCulture)));
                row8.Append(Method26(class2230_0.method_3(), 15));
                list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
                sheetData_0.Append(row8);
                _ = class2230_0.method_1(bool_0: true);
                Row row9 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue_0,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row10 = row9;
                row10.Append(Method26(class2230_0.method_0(), 14));
                row10.Append(method_27(class2230_0.method_3(), 14, Method33("MICROJOINT")));
                row10.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalMicroJointCuttingTime, bool0: false)));
                row10.Append(Method26(class2230_0.method_3(), 16));
                row10.Append(Method26(class2230_0.method_3(), 16));
                row10.Append(Method26(class2230_0.method_3(), 16));
                row10.Append(method_27(class2230_0.method_3(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendUnitV2(Method33("CUTTING_PATH_LENGTH")), "=")));
                row10.Append(Method26(class2230_0.method_3(), 14));
                row10.Append(method_27(class2230_0.method_3(), 15, nestingReportSheet_0.CuttingLength.ToString("0.00", CultureInfo.CurrentCulture)));
                row10.Append(Method26(class2230_0.method_3(), 15));
                list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
                sheetData_0.Append(row10);
                _ = class2230_0.method_1(bool_0: true);
                Row row11 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue_0,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row12 = row11;
                row12.Append(Method26(class2230_0.method_0(), 14));
                row12.Append(method_27(class2230_0.method_3(), 14, Method33("COMMON_LINES")));
                row12.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalCommoncutLinesCuttingTime, bool0: false)));
                row12.Append(Method26(class2230_0.method_3(), 16));
                row12.Append(Method26(class2230_0.method_3(), 16));
                row12.Append(Method26(class2230_0.method_3(), 16));
                row12.Append(method_27(class2230_0.method_3(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendUnitV2(Method33("MARKING_PATH_LENGTH")), "=")));
                row12.Append(Method26(class2230_0.method_3(), 14));
                row12.Append(method_27(class2230_0.method_3(), 15, nestingReportSheet_0.MarkingCuttingLength.ToString("0.00", CultureInfo.CurrentCulture)));
                row12.Append(Method26(class2230_0.method_3(), 15));
                list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
                sheetData_0.Append(row12);
                _ = class2230_0.method_1(bool_0: true);
                Row row13 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue_0,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row14 = row13;
                string text2 = class2230_0.method_0();
                row14.Append(Method26(class2230_0.method_0(), 14));
                row14.Append(method_27(class2230_0.method_3(), 14, Method33("MARKING")));
                row14.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalMarkingTime, bool0: false)));
                row14.Append(Method26(class2230_0.method_3(), 16));
                row14.Append(Method26(class2230_0.method_3(), 16));
                row14.Append(Method26(class2230_0.method_3(), 16));
                row14.Append(Method26(class2230_0.method_3(), 16));
                row14.Append(Method26(class2230_0.method_3(), 16));
                row14.Append(Method26(class2230_0.method_3(), 16));
                row14.Append(Method26(class2230_0.method_3(), 16));
                list_1.Add(text + ":" + text2);
                sheetData_0.Append(row14);
                _ = class2230_0.method_1(bool_0: true);
                Row row15 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue_0,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row16 = row15;
                row16.Append(method_27(class2230_0.method_0(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("TOTAL_CUTTING_TIME"), "=")));
                row16.Append(Method26(class2230_0.method_3(), 14));
                row16.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool0: false)));
                row16.Append(Method26(class2230_0.method_3(), 16));
                row16.Append(Method26(class2230_0.method_3(), 16));
                row16.Append(Method26(class2230_0.method_3(), 16));
                row16.Append(Method26(class2230_0.method_3(), 16));
                row16.Append(Method26(class2230_0.method_3(), 16));
                row16.Append(Method26(class2230_0.method_3(), 16));
                row16.Append(Method26(class2230_0.method_3(), 16));
                list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
                list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
                sheetData_0.Append(row16);
            }
            else
            {
                _ = class2230_0.method_1(bool_0: true);
                Row row17 = method_5(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("TOTAL_CUTTING_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool0: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(Method33("TOTAL_SHEET_WEIGHT"), nestingReportSheet_0.MeasurementUnit), "="), num6.ToString("0.00", CultureInfo.CurrentCulture), string.Empty);
                list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
                list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
                sheetData_0.Append(row17);
                _ = class2230_0.method_1(bool_0: true);
                Row row18 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue_0,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row19 = row18;
                row19.Append(Method26(class2230_0.method_3(), 16));
                row19.Append(Method26(class2230_0.method_3(), 16));
                row19.Append(Method26(class2230_0.method_3(), 16));
                row19.Append(Method26(class2230_0.method_3(), 16));
                row19.Append(Method26(class2230_0.method_3(), 16));
                row19.Append(method_27(class2230_0.method_3(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendUnitV2(Method33("CUTTING_PATH_LENGTH")), "=")));
                row19.Append(Method26(class2230_0.method_3(), 14));
                row19.Append(method_27(class2230_0.method_3(), 15, nestingReportSheet_0.CuttingLength.ToString("0.00", CultureInfo.CurrentCulture)));
                row19.Append(Method26(class2230_0.method_3(), 15));
                sheetData_0.Append(row19);
                list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
            }
            _ = class2230_0.method_1(bool_0: true);
            _ = class2230_0.method_1(bool_0: true);
            Row row20 = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue_3,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row21 = row20;
            row21.Append(method_27(class2230_0.method_0(), 6, Method33("PART_NO")));
            row21.Append(method_27(class2230_0.method_3(), 6, Method33("PART_NAME")));
            row21.Append(Method26(class2230_0.method_3(), 6));
            row21.Append(method_27(class2230_0.method_3(), 6, Method33("PART_SIZE")));
            row21.Append(method_27(class2230_0.method_3(), 6, ReportHelper.AppendWeightV2(Method33("PART_WEIGHT"), nestingReportSheet_0.MeasurementUnit)));
            row21.Append(method_27(class2230_0.method_3(), 6, Method33("PART_CUTTING_TIME")));
            row21.Append(method_27(class2230_0.method_3(), 6, Method33("QNTY")));
            row21.Append(method_27(class2230_0.method_3(), 6, ReportHelper.AppendUnitV2(Method33("PART_PERIMETER"))));
            row21.Append(method_27(class2230_0.method_3(), 6, Method33("PART_NOTE")));
            row21.Append(method_27(class2230_0.method_3(), 6, Method33("PART_NOTE_1")));
            list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
            sheetData_0.Append(row21);
            int int32_ = 80;
            int num10 = 68;
            if (pdfExportSettings_0.ShowPartBarcodeCode)
            {
                nestingReportSheet_0.BarcodeImgFilePaths = [];
            }
            int num11 = method_7(pdfExportSettings_0);
            for (int i = 0; i < nestingReportSheet_0.Parts.Count; i++)
            {
                _ = class2230_0.method_1(bool_0: true);
                PartInfo partInfo = nestingReportSheet_0.Parts[i];
                string text3 = nestingReportSheet_0.Parts[i].Width.ToString(".##", CultureInfo.CurrentCulture) + "X" + nestingReportSheet_0.Parts[i].Height.ToString(".##", CultureInfo.CurrentCulture);
                if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
                {
                    text3 = nestingReportSheet_0.Parts[i].Width.Round() + "X" + nestingReportSheet_0.Parts[i].Height.Round();
                }
                text3 = text3 + Environment.NewLine + nestingReportSheet_0.Parts[i].StrCirlceDiameters;
                Row row22 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue_2,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row23 = row22;
                row23.Append(method_28(class2230_0.method_0(), 2, CellValues.Number, (i + 1).ToString(CultureInfo.CurrentCulture)));
                row23.Append(Method26(class2230_0.method_3(), 8));
                row23.Append(method_27(class2230_0.method_3(), 8, partInfo.Name));
                row23.Append(method_27(class2230_0.method_3(), 2, text3));
                row23.Append(method_27(class2230_0.method_3(), 2, nestingReportSheet_0.Parts[i].NetWeight.ToString("0.000", CultureInfo.CurrentCulture)));
                row23.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendTime(nestingReportSheet_0.Parts[i].CuttingTime)));
                row23.Append(method_28(class2230_0.method_3(), 2, CellValues.Number, partInfo.Quantity.ToString(CultureInfo.CurrentCulture)));
                row23.Append(method_27(class2230_0.method_3(), 2, nestingReportSheet_0.Parts[i].Perimeter.ToString("0.00", CultureInfo.CurrentCulture)));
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
                    _ = class2230_0.method_1(bool_0: true);
                    Row row24 = new()
                    {
                        RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                        Spans = new ListValue<StringValue>
                        {
                            InnerText = "1:10"
                        },
                        Height = num10,
                        CustomHeight = true,
                        DyDescent = 0.25
                    };
                    Row row25 = row24;
                    row25.Append(Method26(class2230_0.method_0(), 2));
                    row25.Append(Method26(class2230_0.method_3(), 8));
                    row25.Append(Method26(class2230_0.method_3(), 8));
                    row25.Append(Method26(class2230_0.method_3(), 2));
                    row25.Append(Method26(class2230_0.method_3(), 2));
                    row25.Append(Method26(class2230_0.method_3(), 2));
                    row25.Append(Method26(class2230_0.method_3(), 2));
                    row25.Append(Method26(class2230_0.method_3(), 2));
                    row25.Append(Method26(class2230_0.method_3(), 2));
                    row25.Append(Method26(class2230_0.method_3(), 2));
                    list_1.Add("E" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                    string item = System.IO.Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, Guid.NewGuid() + ".bmp");
                    BarcodeHelper.GenerateBarcode((partInfo.Name.Length > 15) ? partInfo.Name[..15] : partInfo.Name, item);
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
            _ = class2230_0.method_1(bool_0: true);
            Row row26 = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue_0,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row27 = row26;
            row27.Append(method_27(class2230_0.method_0(), 1, Method33("TOTAL")));
            row27.Append(Method26(class2230_0.method_3(), 1));
            row27.Append(Method26(class2230_0.method_3(), 1));
            row27.Append(Method26(class2230_0.method_3(), 1));
            row27.Append(method_27(class2230_0.method_3(), 1, nestingReportSheet_0.Parts.Sum(partInfo_0 => partInfo_0.NetWeight * partInfo_0.Quantity).ToString("0.000")));
            row27.Append(method_27(class2230_0.method_3(), 1, ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool0: false)));
            row27.Append(Method26(class2230_0.method_3(), 1));
            row27.Append(method_27(class2230_0.method_3(), 1, nestingReportSheet_0.CuttingLength.ToString("0.00", CultureInfo.CurrentCulture)));
            row27.Append(Method26(class2230_0.method_3(), 1));
            row27.Append(Method26(class2230_0.method_3(), 1));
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
                _ = class2230_0.method_1(bool_0: true);
                string arg = Method33("CUTTING_COST");
                string arg2 = Method33("METAL_COST");
                string arg3 = Method33("SCRAP_METAL_COST");
                string arg4 = Method33("TOTAL_COST");
                string name = Thread.CurrentThread.CurrentUICulture.Name;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(nestingReportSheet_0.CurrencyCulture);
                Thread.CurrentThread.CurrentUICulture.NumberFormat.CurrencyDecimalSeparator = ".";
                Thread.CurrentThread.CurrentUICulture.NumberFormat.CurrencyGroupSeparator = ",";
                _ = class2230_0.method_1(bool_0: true);
                Row row28 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    DyDescent = 0.25
                };
                Row row29 = row28;
                row29.Append(Method26(class2230_0.method_0(), 16));
                row29.Append(Method26(class2230_0.method_3(), 16));
                row29.Append(Method26(class2230_0.method_3(), 16));
                row29.Append(Method26(class2230_0.method_3(), 16));
                row29.Append(Method26(class2230_0.method_3(), 16));
                row29.Append(Method26(class2230_0.method_3(), 16));
                row29.Append(Method26(class2230_0.method_3(), 16));
                row29.Append(method_27(class2230_0.method_3(), 10, $"{arg} = "));
                row29.Append(Method26(class2230_0.method_3(), 10));
                row29.Append(method_27(class2230_0.method_3(), 10, nestingReportSheet_0.CuttingCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture)));
                list_1.Add("H" + class2230_0.Int32_0 + ":I" + class2230_0.Int32_0);
                sheetData_0.Append(row29);
                _ = class2230_0.method_1(bool_0: true);
                Row row30 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    DyDescent = 0.25
                };
                Row row31 = row30;
                row31.Append(Method26(class2230_0.method_0(), 16));
                row31.Append(Method26(class2230_0.method_3(), 16));
                row31.Append(Method26(class2230_0.method_3(), 16));
                row31.Append(Method26(class2230_0.method_3(), 16));
                row31.Append(Method26(class2230_0.method_3(), 16));
                row31.Append(Method26(class2230_0.method_3(), 16));
                row31.Append(Method26(class2230_0.method_3(), 16));
                row31.Append(method_27(class2230_0.method_3(), 10, $"{arg2} = "));
                row31.Append(Method26(class2230_0.method_3(), 10));
                row31.Append(method_27(class2230_0.method_3(), 10, nestingReportSheet_0.MetalCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture)));
                list_1.Add("H" + class2230_0.Int32_0 + ":I" + class2230_0.Int32_0);
                sheetData_0.Append(row31);
                _ = class2230_0.method_1(bool_0: true);
                Row row32 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    DyDescent = 0.25
                };
                Row row33 = row32;
                row33.Append(Method26(class2230_0.method_0(), 16));
                row33.Append(Method26(class2230_0.method_3(), 16));
                row33.Append(Method26(class2230_0.method_3(), 16));
                row33.Append(Method26(class2230_0.method_3(), 16));
                row33.Append(Method26(class2230_0.method_3(), 16));
                row33.Append(Method26(class2230_0.method_3(), 16));
                row33.Append(Method26(class2230_0.method_3(), 16));
                row33.Append(method_27(class2230_0.method_3(), 10, $"{arg3} = "));
                row33.Append(Method26(class2230_0.method_3(), 10));
                row33.Append(method_27(class2230_0.method_3(), 10, nestingReportSheet_0.ScrapMetalCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture)));
                list_1.Add("H" + class2230_0.Int32_0 + ":I" + class2230_0.Int32_0);
                sheetData_0.Append(row33);
                _ = class2230_0.method_1(bool_0: true);
                Row row34 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    DyDescent = 0.25
                };
                Row row35 = row34;
                row35.Append(Method26(class2230_0.method_0(), 16));
                row35.Append(Method26(class2230_0.method_3(), 16));
                row35.Append(Method26(class2230_0.method_3(), 16));
                row35.Append(Method26(class2230_0.method_3(), 16));
                row35.Append(Method26(class2230_0.method_3(), 16));
                row35.Append(Method26(class2230_0.method_3(), 16));
                row35.Append(Method26(class2230_0.method_3(), 16));
                row35.Append(method_27(class2230_0.method_3(), 10, $"{arg4} = "));
                row35.Append(Method26(class2230_0.method_3(), 10));
                row35.Append(method_27(class2230_0.method_3(), 10, nestingReportSheet_0.TotalCuttingCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture)));
                list_1.Add("H" + class2230_0.Int32_0 + ":I" + class2230_0.Int32_0);
                sheetData_0.Append(row35);
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(name);
            }
        }

        private static int method_7(PdfExportSettings pdfExportSettings_0)
        {
            int num = 0;
            if (!pdfExportSettings_0.ShowExtraCutting)
            {
                num += 3;
            }
            return num < 3 ? 2 : num;
        }

        private void method_8(int int_2)
        {
            for (int i = 1; i <= int_2; i++)
            {
                _ = class2230_0.method_1(bool_0: true);
            }
        }

        private static bool smethod_0(PdfExportSettings pdfExportSettings_0)
        {
            return pdfExportSettings_0.SavePdfSeparately || (!pdfExportSettings_0.ShowTotalCutList && !pdfExportSettings_0.ShowTotalJobList);
        }

        private void method_11(NestingReport nestingReport_0, SheetData sheetData_0, bool bool_1)
        {
            if (!PdfHelper.HasAnyBevelPartInformation(nestingReport_0))
            {
                return;
            }
            _ = !bool_1 ? class2230_0.method_4() : class2230_0.method_1(bool_0: true);
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue_0,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row2 = row;
            row2.Append(method_27(class2230_0.method_0(), 9, Method33("Bevel_Operation_Report")));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            sheetData_0.Append(row2);
            list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
            _ = class2230_0.method_1(bool_0: true);
            Row row3 = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue_0,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row4 = row3;
            row4.Append(method_27(class2230_0.method_0(), 6, Method33("PART_NO")));
            row4.Append(method_27(class2230_0.method_3(), 6, Method33("PART_NAME")));
            row4.Append(Method26(class2230_0.method_3(), 6));
            row4.Append(method_27(class2230_0.method_3(), 6, Method33("PART_NOTE")));
            row2.Append(Method26(class2230_0.method_3(), 6));
            row2.Append(Method26(class2230_0.method_3(), 6));
            row2.Append(Method26(class2230_0.method_3(), 6));
            row2.Append(Method26(class2230_0.method_3(), 6));
            row2.Append(Method26(class2230_0.method_3(), 6));
            row2.Append(Method26(class2230_0.method_3(), 6));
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
                            _ = class2230_0.method_1(bool_0: true);
                            PartInfo partInfo = bevelSummary[j].BevelParts[k];
                            num++;
                            Row row5 = new()
                            {
                                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                                Spans = new ListValue<StringValue>
                                {
                                    InnerText = "1:10"
                                },
                                Height = doubleValue_2,
                                CustomHeight = true,
                                DyDescent = 0.25
                            };
                            Row row6 = row5;
                            row6.Append(method_28(class2230_0.method_0(), 2, CellValues.Number, num.ToString(CultureInfo.CurrentCulture)));
                            row6.Append(Method26(class2230_0.method_3(), 8));
                            row6.Append(method_27(class2230_0.method_3(), 8, partInfo.Name));
                            string string_ = $"{partInfo.Note}";
                            if (!string.IsNullOrEmpty(partInfo.StrCirlceDiameters))
                            {
                                string_ = $"{partInfo.StrCirlceDiameters}{Environment.NewLine}{partInfo.Note}";
                            }
                            row6.Append(method_27(class2230_0.method_3(), 15, string_));
                            row6.Append(Method26(class2230_0.method_3(), 2));
                            row6.Append(Method26(class2230_0.method_3(), 2));
                            row6.Append(Method26(class2230_0.method_3(), 2));
                            row6.Append(Method26(class2230_0.method_3(), 2));
                            row6.Append(Method26(class2230_0.method_3(), 2));
                            row6.Append(Method26(class2230_0.method_3(), 2));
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
                            _ = class2230_0.method_1(bool_0: true);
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
                    nestingReport_0.Content[0].BarcodeImgFilePaths = [];
                }
                if (pdfExportSettings_0.ShowTotalJobList)
                {
                    PdfHelper.NestedSheetSummary jobSummary = ReportHelper.GetJobSummary(nestingReport_0);
                    if (jobSummary != null)
                    {
                        Row row = new()
                        {
                            RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                            Spans = new ListValue<StringValue>
                            {
                                InnerText = "1:10"
                            },
                            Height = doubleValue_0,
                            CustomHeight = true,
                            DyDescent = 0.25
                        };
                        Row row2 = row;
                        row2.Append(method_27(class2230_0.method_0(), 18, Method33("TOTAL_JOB_LIST")));
                        row2.Append(Method26(class2230_0.method_3(), 3));
                        row2.Append(Method26(class2230_0.method_3(), 3));
                        row2.Append(Method26(class2230_0.method_3(), 3));
                        row2.Append(Method26(class2230_0.method_3(), 3));
                        row2.Append(Method26(class2230_0.method_3(), 3));
                        row2.Append(Method26(class2230_0.method_3(), 3));
                        row2.Append(Method26(class2230_0.method_3(), 3));
                        row2.Append(Method26(class2230_0.method_3(), 3));
                        row2.Append(Method26(class2230_0.method_3(), 3));
                        sheetData_0.Append(row2);
                        list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
                        _ = class2230_0.method_1(bool_0: true);
                        _ = class2230_0.method_1(bool_0: true);
                        Row row3 = new()
                        {
                            RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                            Spans = new ListValue<StringValue>
                            {
                                InnerText = "1:10"
                            },
                            Height = doubleValue_0,
                            CustomHeight = true,
                            DyDescent = 0.25
                        };
                        Row row4 = row3;
                        row4.Append(method_27(class2230_0.method_0(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("TOTAL_USED_SHEET"), "=")));
                        row4.Append(Method26(class2230_0.method_3(), 14));
                        row4.Append(method_27(class2230_0.method_3(), 15, jobSummary.TotalUsedSheets.ToString(CultureInfo.CurrentCulture)));
                        row4.Append(Method26(class2230_0.method_3(), 16));
                        row4.Append(Method26(class2230_0.method_3(), 16));
                        row4.Append(Method26(class2230_0.method_3(), 16));
                        row4.Append(Method26(class2230_0.method_3(), 16));
                        row4.Append(Method26(class2230_0.method_3(), 16));
                        row4.Append(Method26(class2230_0.method_3(), 16));
                        row4.Append(Method26(class2230_0.method_3(), 16));
                        list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
                        sheetData_0.Append(row4);
                        _ = class2230_0.method_1(bool_0: true);
                        if (pdfExportSettings_0.ShowPartCuttingTime.Value)
                        {
                            Row row5 = method_5(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Method33("TOTAL"), Method33("PART_CUTTING_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalPartCuttingTime, bool0: false), string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("TOTAL_PIERCING_QTY"), "="), jobSummary.TotalSheetsPiericing.ToString(CultureInfo.CurrentCulture), string.Empty);
                            list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
                            list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                            sheetData_0.Append(row5);
                        }
                        _ = class2230_0.method_1(bool_0: true);
                        double num2 = jobSummary.TotalPartsWeight / jobSummary.TotalSheetsWeight;
                        Row row6 = method_5(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("TOTAL_PIERCING_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalPiercingTime, bool0: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(Method33("TOTAL_PARTS_WEIGHT"), configuration.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", jobSummary.TotalPartsWeight.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", num2.ToString("P", CultureInfo.CurrentCulture).Trim('%')));
                        list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
                        list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                        sheetData_0.Append(row6);
                        _ = class2230_0.method_1(bool_0: true);
                        if (pdfExportSettings_0.ShowLeadInOutCuttingTime.Value)
                        {
                            double num3 = jobSummary.TotalReusableSheetsWeight / jobSummary.TotalSheetsWeight;
                            Row row7 = method_5(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Method33("TOTAL"), Method33("LEAD_IN_OUT_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalLeadInOutTime, bool0: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} {2} ", Method33("TOTAL"), ReportHelper.AppendWeightV2(Method33("REUSABLE"), configuration.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", jobSummary.TotalReusableSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", num3.ToString("P", CultureInfo.CurrentCulture).Trim('%')));
                            list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
                            list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                            sheetData_0.Append(row7);
                        }
                        _ = class2230_0.method_1(bool_0: true);
                        if (pdfExportSettings_0.ShowRapidTraverseTime.Value)
                        {
                            double num4 = jobSummary.TotalWasteSheetsWeight / jobSummary.TotalSheetsWeight;
                            Row row8 = method_5(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Method33("TOTAL"), Method33("RAPID_TRAVERSE_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalRapidTraverseTime, bool0: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} {2} ", Method33("TOTAL"), ReportHelper.AppendWeightV2(Method33("SCRAP"), configuration.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", jobSummary.TotalWasteSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", num4.ToString("P", CultureInfo.CurrentCulture).Trim('%')));
                            list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
                            list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                            sheetData_0.Append(row8);
                        }
                        if (pdfExportSettings_0.ShowExtraCutting)
                        {
                            _ = class2230_0.method_1(bool_0: true);
                            Row row9 = new()
                            {
                                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                                Spans = new ListValue<StringValue>
                                {
                                    InnerText = "1:10"
                                },
                                Height = doubleValue_0,
                                CustomHeight = true,
                                DyDescent = 0.25
                            };
                            Row row10 = row9;
                            string text = class2230_0.method_0();
                            row10.Append(method_27(class2230_0.method_0(), 17, string.Format(CultureInfo.CurrentCulture, "{0} {1} = ", Method33("TOTAL"), Method33("EXTRA_CUTTING_TIME"))));
                            row10.Append(method_27(class2230_0.method_3(), 14, Method33("LOOPS")));
                            row10.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingLoopTime, bool0: false)));
                            row10.Append(Method26(class2230_0.method_3(), 16));
                            row10.Append(Method26(class2230_0.method_3(), 16));
                            row10.Append(Method26(class2230_0.method_3(), 16));
                            row10.Append(method_27(class2230_0.method_3(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(Method33("TOTAL_SHEET_WEIGHT"), configuration.MeasurementUnit), "=")));
                            row10.Append(Method26(class2230_0.method_3(), 14));
                            row10.Append(method_27(class2230_0.method_3(), 15, jobSummary.TotalSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture)));
                            row10.Append(Method26(class2230_0.method_3(), 15));
                            list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                            list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
                            sheetData_0.Append(row10);
                            _ = class2230_0.method_1(bool_0: true);
                            Row row11 = new()
                            {
                                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                                Spans = new ListValue<StringValue>
                                {
                                    InnerText = "1:10"
                                },
                                Height = doubleValue_0,
                                CustomHeight = true,
                                DyDescent = 0.25
                            };
                            Row row12 = row11;
                            row12.Append(Method26(class2230_0.method_0(), 14));
                            row12.Append(method_27(class2230_0.method_3(), 14, Method33("MICROJOINT")));
                            row12.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingMicroJointTime, bool0: false)));
                            row12.Append(Method26(class2230_0.method_3(), 16));
                            row12.Append(Method26(class2230_0.method_3(), 16));
                            row12.Append(Method26(class2230_0.method_3(), 16));
                            row12.Append(method_27(class2230_0.method_3(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", Method33("TOTAL"), ReportHelper.AppendUnitV2(Method33("CUTTING_PATH_LENGTH")))));
                            row12.Append(Method26(class2230_0.method_3(), 14));
                            row12.Append(method_27(class2230_0.method_3(), 15, jobSummary.TotalCuttingPathLength.ToString("0.00", CultureInfo.CurrentCulture)));
                            row12.Append(Method26(class2230_0.method_3(), 15));
                            list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                            list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
                            sheetData_0.Append(row12);
                            _ = class2230_0.method_1(bool_0: true);
                            Row row13 = new()
                            {
                                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                                Spans = new ListValue<StringValue>
                                {
                                    InnerText = "1:10"
                                },
                                Height = doubleValue_0,
                                CustomHeight = true,
                                DyDescent = 0.25
                            };
                            Row row14 = row13;
                            row14.Append(Method26(class2230_0.method_0(), 14));
                            row14.Append(method_27(class2230_0.method_3(), 14, Method33("COMMON_LINES")));
                            row14.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingCommonLinesTime, bool0: false)));
                            row14.Append(Method26(class2230_0.method_3(), 16));
                            row14.Append(Method26(class2230_0.method_3(), 16));
                            row14.Append(Method26(class2230_0.method_3(), 16));
                            row14.Append(method_27(class2230_0.method_3(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", Method33("TOTAL"), ReportHelper.AppendUnitV2(Method33("MARKING_PATH_LENGTH")))));
                            row14.Append(Method26(class2230_0.method_3(), 14));
                            row14.Append(method_27(class2230_0.method_3(), 15, jobSummary.TotalMarkingCuttingLength.ToString("0.00", CultureInfo.CurrentCulture)));
                            row14.Append(Method26(class2230_0.method_3(), 15));
                            list_1.Add("G" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                            list_1.Add("I" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
                            sheetData_0.Append(row14);
                            _ = class2230_0.method_1(bool_0: true);
                            Row row15 = new()
                            {
                                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                                Spans = new ListValue<StringValue>
                                {
                                    InnerText = "1:10"
                                },
                                Height = doubleValue_0,
                                CustomHeight = true,
                                DyDescent = 0.25
                            };
                            Row row16 = row15;
                            string text2 = class2230_0.method_0();
                            row16.Append(Method26(class2230_0.method_0(), 14));
                            row16.Append(method_27(class2230_0.method_3(), 14, Method33("MARKING")));
                            row16.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingMarkingTime, bool0: false)));
                            row16.Append(Method26(class2230_0.method_3(), 16));
                            row16.Append(Method26(class2230_0.method_3(), 16));
                            row16.Append(Method26(class2230_0.method_3(), 16));
                            row16.Append(Method26(class2230_0.method_3(), 16));
                            row16.Append(Method26(class2230_0.method_3(), 16));
                            row16.Append(Method26(class2230_0.method_3(), 16));
                            row16.Append(Method26(class2230_0.method_3(), 16));
                            list_1.Add(text + ":" + text2);
                            sheetData_0.Append(row16);
                            _ = class2230_0.method_1(bool_0: true);
                            Row row17 = new()
                            {
                                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                                Spans = new ListValue<StringValue>
                                {
                                    InnerText = "1:10"
                                },
                                Height = doubleValue_0,
                                CustomHeight = true,
                                DyDescent = 0.25
                            };
                            Row row18 = row17;
                            row18.Append(method_27(class2230_0.method_0(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1}", Method33("TOTAL_CUTTING_TIME"), "=")));
                            row18.Append(Method26(class2230_0.method_3(), 14));
                            row18.Append(method_27(class2230_0.method_3(), 15, ReportHelper.AppendTime(jobSummary.TotalCuttingTime, bool0: false)));
                            row18.Append(Method26(class2230_0.method_3(), 16));
                            row18.Append(Method26(class2230_0.method_3(), 16));
                            row18.Append(Method26(class2230_0.method_3(), 16));
                            row18.Append(Method26(class2230_0.method_3(), 16));
                            row18.Append(Method26(class2230_0.method_3(), 16));
                            row18.Append(Method26(class2230_0.method_3(), 16));
                            row18.Append(Method26(class2230_0.method_3(), 16));
                            list_1.Add("A" + class2230_0.Int32_0 + ":B" + class2230_0.Int32_0);
                            sheetData_0.Append(row18);
                            _ = class2230_0.method_1(bool_0: true);
                        }
                    }
                }
                _ = class2230_0.method_1(bool_0: true);
                if (pdfExportSettings_0.ShowTotalCutList)
                {
                    Row row19 = new()
                    {
                        RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                        Spans = new ListValue<StringValue>
                        {
                            InnerText = "1:10"
                        },
                        Height = doubleValue_0,
                        CustomHeight = true,
                        DyDescent = 0.25
                    };
                    Row row20 = row19;
                    row20.Append(method_27(class2230_0.method_0(), 18, Method33("Total_Cut_List")));
                    row20.Append(Method26(class2230_0.method_3(), 3));
                    row20.Append(Method26(class2230_0.method_3(), 3));
                    row20.Append(Method26(class2230_0.method_3(), 3));
                    row20.Append(Method26(class2230_0.method_3(), 3));
                    row20.Append(Method26(class2230_0.method_3(), 3));
                    row20.Append(Method26(class2230_0.method_3(), 3));
                    row20.Append(Method26(class2230_0.method_3(), 3));
                    row20.Append(Method26(class2230_0.method_3(), 3));
                    row20.Append(Method26(class2230_0.method_3(), 3));
                    sheetData_0.Append(row20);
                    list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
                    _ = class2230_0.method_1(bool_0: true);
                    Row row21 = new()
                    {
                        RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                        Spans = new ListValue<StringValue>
                        {
                            InnerText = "1:10"
                        },
                        Height = doubleValue_3,
                        CustomHeight = true,
                        DyDescent = 0.25
                    };
                    Row row22 = row21;
                    row22.Append(method_27(class2230_0.method_0(), 6, Method33("PAGE")));
                    row22.Append(method_27(class2230_0.method_3(), 6, Method33("PART_NAME")));
                    row22.Append(Method26(class2230_0.method_3(), 6));
                    row22.Append(method_27(class2230_0.method_3(), 6, Method33("PART_SIZE")));
                    row22.Append(method_27(class2230_0.method_3(), 6, ReportHelper.AppendWeightV2(Method33("PART_WEIGHT"), Configuration.GetConfiguration().MeasurementUnit)));
                    row22.Append(method_27(class2230_0.method_3(), 6, Method33("PART_CUTTING_TIME")));
                    row22.Append(method_27(class2230_0.method_3(), 6, Method33("QNTY")));
                    row22.Append(method_27(class2230_0.method_3(), 6, ReportHelper.AppendUnitV2(Method33("PART_PERIMETER"))));
                    row22.Append(method_27(class2230_0.method_3(), 6, Method33("PART_NOTE")));
                    row22.Append(method_27(class2230_0.method_3(), 6, Method33("PART_NOTE_1")));
                    list_1.Add("B" + class2230_0.Int32_0 + ":C" + class2230_0.Int32_0);
                    sheetData_0.Append(row22);
                    List<PdfHelper.PartSummary> list = [];
                    PdfHelper.NestedSheetSummary nestedSheetSummary = new();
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
                        nestedSheetSummary.TotalWasteSheetsWeight += num8 * content.SheetRepeatCount;
                        nestedSheetSummary.TotalSheetsWeight += num12 * content.SheetRepeatCount;
                        nestedSheetSummary.TotalReusableSheetsWeight += num11 * content.SheetRepeatCount;
                        num5 += content.TotalPartsWeight.Round(2) * content.SheetRepeatCount;
                        num6 += content.CuttingLength * content.SheetRepeatCount;
                        double value = content.TotalCuttingTime.TotalSeconds - content.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - content.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - content.ExtraTime.MicroJointCuttingTime.TotalSeconds - content.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
                        TimeSpan timeSpan_ = TimeSpan.FromSeconds(value);
                        DisplayTimeDetails displayTimeDetails = new(content.PiercingTime, content.LeadInLeadOutTime, timeSpan_, content.RapidTraversingTime, content.ExtraTime.LoopsCuttingTime, content.ExtraTime.MicroJointCuttingTime, content.ExtraTime.CommonConsiderLinesCuttingTime, content.MarkingTime);
                        TimeSpan timeSpan2 = TimeSpan.FromSeconds(displayTimeDetails.TotalCuttingTime.TotalSeconds * content.SheetRepeatCount);
                        timeSpan = timeSpan += timeSpan2;
                        int int_0;
                        for (int_0 = 0; int_0 < content.Parts.Count; int_0++)
                        {
                            PartInfo partInfo = content.Parts[int_0];
                            PdfHelper.PartSummary? partSummary = list.FirstOrDefault(partSummary_0 => System.IO.Path.GetFileNameWithoutExtension(partSummary_0.Picture).Equals(System.IO.Path.GetFileNameWithoutExtension(content.ShapesImgFilePaths[int_0]), StringComparison.Ordinal));
                            bool flag = false;
                            if (partSummary == null)
                            {
                                flag = true;
                                partSummary = new PdfHelper.PartSummary();
                            }
                            partSummary.Page += flag ? (i + 1).ToString(CultureInfo.CurrentCulture) : (", " + (i + 1));
                            partSummary.Picture = content.ShapesImgFilePaths[int_0];
                            partSummary.PartName = partInfo.Name;
                            string text3 = partInfo.Width.ToString(".###", CultureInfo.CurrentCulture) + "X" + partInfo.Height.ToString(".###", CultureInfo.CurrentCulture);
                            if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
                            {
                                text3 = partInfo.Width.Round() + "X" + partInfo.Height.Round();
                            }
                            text3 = text3 + Environment.NewLine + partInfo.StrCirlceDiameters;
                            partSummary.Rectangle = text3;
                            partSummary.Quantity += partInfo.Quantity * content.SheetRepeatCount;
                            double value2 = partInfo.CuttingTime.TotalSeconds * partInfo.Quantity * content.SheetRepeatCount;
                            TimeSpan timeSpan3 = TimeSpan.FromSeconds(value2);
                            partSummary.CuttingTime += timeSpan3;
                            partSummary.NetWeight += Math.Round(partInfo.NetWeight, 3) * partInfo.Quantity * content.SheetRepeatCount;
                            partSummary.UserData = partInfo.Note;
                            partSummary.UserData2 = partInfo.Note1;
                            partSummary.Perimeter += Math.Round(partInfo.Perimeter, 2) * partInfo.Quantity * content.SheetRepeatCount;
                            partSummary.MeasurementUnit = content.MeasurementUnit;
                            if (flag)
                            {
                                list.Add(partSummary);
                            }
                        }
                    }
                    int num13 = pdfExportSettings_0.ShowPartBarcodeCode ? 37 : pdfExportSettings_0.ShowTotalJobList ? 37 : 45;
                    int num14 = pdfExportSettings_0.ShowTotalJobList ? 7 : 11;
                    for (int num15 = 0; num15 < list.Count; num15++)
                    {
                        PdfHelper.PartSummary partSummary2 = list[num15];
                        _ = class2230_0.method_1(bool_0: true);
                        Row row23 = new()
                        {
                            RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                            Spans = new ListValue<StringValue>
                            {
                                InnerText = "1:10"
                            },
                            Height = doubleValue_2,
                            CustomHeight = true,
                            DyDescent = 0.25
                        };
                        Row row24 = row23;
                        row24.Append(method_27(class2230_0.method_0(), 2, partSummary2.Page));
                        row24.Append(Method26(class2230_0.method_3(), 8));
                        row24.Append(method_27(class2230_0.method_3(), 8, partSummary2.PartName));
                        row24.Append(method_27(class2230_0.method_3(), 2, partSummary2.Rectangle));
                        row24.Append(method_27(class2230_0.method_3(), 2, partSummary2.NetWeight.ToString("N3", CultureInfo.CurrentCulture)));
                        row24.Append(method_27(class2230_0.method_3(), 2, ReportHelper.AppendTime(partSummary2.CuttingTime)));
                        row24.Append(method_28(class2230_0.method_3(), 2, CellValues.Number, partSummary2.Quantity.ToString(CultureInfo.CurrentCulture)));
                        row24.Append(method_27(class2230_0.method_3(), 2, partSummary2.Perimeter.ToString("0.00", CultureInfo.CurrentCulture)));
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
                        _ = class2230_0.method_1(bool_0: true);
                        if (pdfExportSettings_0.ShowPartBarcodeCode && Utils.IsStringASCII(partSummary2.PartName))
                        {
                            Row row25 = new()
                            {
                                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                                Spans = new ListValue<StringValue>
                                {
                                    InnerText = "1:10"
                                },
                                Height = num,
                                CustomHeight = true,
                                DyDescent = 0.25
                            };
                            Row row26 = row25;
                            row26.Append(Method26(class2230_0.method_0(), 2));
                            row26.Append(Method26(class2230_0.method_3(), 8));
                            row26.Append(Method26(class2230_0.method_3(), 8));
                            row26.Append(Method26(class2230_0.method_3(), 2));
                            row26.Append(Method26(class2230_0.method_3(), 2));
                            row26.Append(Method26(class2230_0.method_3(), 2));
                            row26.Append(Method26(class2230_0.method_3(), 2));
                            row26.Append(Method26(class2230_0.method_3(), 2));
                            row26.Append(Method26(class2230_0.method_3(), 2));
                            row26.Append(Method26(class2230_0.method_3(), 2));
                            list_1.Add("E" + class2230_0.Int32_0 + ":H" + class2230_0.Int32_0);
                            string item = System.IO.Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, Guid.NewGuid() + ".bmp");
                            BarcodeHelper.GenerateBarcode((partSummary2.PartName.Length > 15) ? partSummary2.PartName[..15] : partSummary2.PartName, item);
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
                                nestingReport_0.Content[0].BarcodeImgFilePaths = [];
                            }
                            nestingReport_0.Content[0].BarcodeImgFilePaths.Add(item);
                            sheetData_0.Append(row26);
                        }
                        num13 = pdfExportSettings_0.ShowPartBarcodeCode ? (num13 - 4) : (num13 - 1);
                        bool flag2 = (!pdfExportSettings_0.ShowPartBarcodeCode || pdfExportSettings_0.ShowTotalJobList) ? (num15 == 2) : (num15 == 4);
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
                                _ = class2230_0.method_1(bool_0: true);
                                if (class2230_0.Int32_0 == num13 - 1)
                                {
                                    method_13(sheetData_0);
                                    break;
                                }
                            }
                        }
                    }
                    _ = class2230_0.method_1(bool_0: true);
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
                        _ = class2230_0.method_1(bool_0: true);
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
            _ = class2230_0.method_1(bool_0: true);
            string arg = Method33("PART_NOTE") + ":";
            string text = Method33("PAGE_NOTE");
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Int32_0),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue_0,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row2 = row;
            row2.Append(method_27(class2230_0.method_0(), 15, $"{arg}{text}"));
            row2.Append(method_27(class2230_0.method_3(), 15, text));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            row2.Append(Method26(class2230_0.method_3(), 3));
            list_1.Add("A" + class2230_0.Int32_0 + ":J" + class2230_0.Int32_0);
            sheetData_0.Append(row2);
        }

        private MergeCells method_16()
        {
            MergeCells mergeCells = new()
            {
                Count = Convert.ToUInt32(list_1.Count)
            };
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

        private static PageMargins method_17()
        {
            PageMargins pageMargins = new()
            {
                Left = 0.05,
                Right = 0.05,
                Top = 0.7,
                Bottom = 0.75,
                Header = 0.1,
                Footer = 0.3
            };
            return pageMargins;
        }

        private static PageSetup method_18()
        {
            PageSetup pageSetup = new()
            {
                PaperSize = 9u,
                Orientation = OrientationValues.Portrait,
                Id = "rId1"
            };
            return pageSetup;
        }

        private HeaderFooter Method19()
        {
            HeaderFooter headerFooter = new();
            OddHeader oddHeader = new()
            {
                Text = "&L&G&R\n&\"Arial,Regular\"&8 " + DateTime.Now.ToString("dd MMMM yyyy '/' HH:mm", CultureInfo.CurrentUICulture)
            };
            OddFooter oddFooter = new()
            {
                Text = "&R&\"Arial,Regular\"&8" + Method33("PAGE") + " : &P"
            };
            headerFooter.Append(oddHeader);
            headerFooter.Append(oddFooter);
            return headerFooter;
        }

        private static RowBreaks? Method20(List<int> list_2)
        {
            if (list_2 == null)
            {
                return null;
            }
            UInt32Value max = 16383u;
            uint num = Convert.ToUInt32(list_2.Count);
            RowBreaks rowBreaks = new()
            {
                Count = num,
                ManualBreakCount = num
            };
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

        private void Method21(WorksheetPart worksheetPart_0)
        {
            for (int i = 0; i < list_0.Count; i++)
            {
                Class2229 @class = list_0[i];
                method_29(worksheetPart_0, @class.String_0, @class.Int32_0, @class.Int32_1, @class.Int32_3, @class.Int32_2, @class.Int32_4, @class.Int32_5);
            }
        }

        private static LegacyDrawingHeaderFooter method_22()
        {
            LegacyDrawingHeaderFooter legacyDrawingHeaderFooter = new()
            {
                Id = "rId3"
            };
            return legacyDrawingHeaderFooter;
        }

        private static Cell Method26(string string_4, int int_2)
        {
            Cell cell = new()
            {
                CellReference = string_4,
                StyleIndex = Convert.ToUInt32(int_2)
            };
            return cell;
        }

        private static Cell method_27(string string_4, int int_2, string string_5)
        {
            return method_28(string_4, int_2, CellValues.String, string_5);
        }

        private static Cell method_28(string string_4, int int_2, CellValues cellValues_0, string string_5)
        {
            Cell cell = new()
            {
                CellReference = string_4,
                StyleIndex = Convert.ToUInt32(int_2),
                DataType = cellValues_0,
                CellValue = new CellValue(string_5)
            };
            return cell;
        }

        private static void method_29(WorksheetPart worksheetPart_0, string string_4, int int_2, int int_3, int int_4, int int_5, int int_6, int int_7)
        {
            DrawingsPart drawingsPart = worksheetPart_0.DrawingsPart ?? worksheetPart_0.AddNewPart<DrawingsPart>();
            if (!worksheetPart_0.Worksheet.ChildElements.OfType<Drawing>().Any())
            {
                worksheetPart_0.Worksheet.Append(new Drawing
                {
                    Id = worksheetPart_0.GetIdOfPart(drawingsPart)
                });
            }
            drawingsPart.WorksheetDrawing ??= new WorksheetDrawing();
            WorksheetDrawing worksheetDrawing = drawingsPart.WorksheetDrawing;
            ImagePart imagePart = drawingsPart.AddImagePart(Method31(string_4));
            using (FileStream sourceStream = new(string_4, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                imagePart.FeedData(sourceStream);
            }
            Class2228 @class = new(string_4, int_4, int_5, int_6, int_7);
            int num = @class.Width;
            int num2 = @class.Height;
            if (num2 > @class.Int32_1 || num > @class.Int32_0)
            {
                double val = num / (double)@class.Int32_0;
                double val2 = num2 / (double)@class.Int32_1;
                double num3 = Math.Max(val, val2);
                num = (int)(num / num3);
                num2 = (int)(num2 / num3);
            }
            int int32_ = @class.Int32_2;
            int int32_2 = @class.Int32_3;
            IEnumerable<DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties> source = worksheetDrawing.Descendants<DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties>();
            uint num4 = (!source.Any()) ? 1u : ((uint)(UInt32Value)worksheetDrawing.Descendants<DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties>().Max(nonVisualDrawingProperties_0 => nonVisualDrawingProperties_0.Id.Value) + 1);
            OneCellAnchor oneCellAnchor = new(new DocumentFormat.OpenXml.Drawing.Spreadsheet.FromMarker
            {
                ColumnId = new ColumnId((int_2 - 1).ToString(CultureInfo.CurrentCulture)),
                RowId = new RowId((int_3 - 1).ToString(CultureInfo.CurrentCulture)),
                ColumnOffset = new ColumnOffset(int32_.ToString(CultureInfo.CurrentCulture)),
                RowOffset = new RowOffset(int32_2.ToString(CultureInfo.CurrentCulture))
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
            }, new Stretch(new FillRectangle())), new DocumentFormat.OpenXml.Drawing.Spreadsheet.ShapeProperties(new Transform2D(new Offset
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

        private static PartTypeInfo Method31(string string_4)
        {
            return System.IO.Path.GetExtension(string_4).ToLower(CultureInfo.CurrentCulture) switch
            {
                ".bmp" => ImagePartType.Bmp,
                ".gif" => ImagePartType.Gif,
                ".jpg" or ".jpeg" => ImagePartType.Jpeg,
                ".png" => ImagePartType.Png,
                _ => throw new Exception("Unhandled Image Format"),
            };
        }

        private string Method33(string string_4)
        {
            return mResourceManager.GetString(string_4, Thread.CurrentThread.CurrentUICulture);
        }

        private static void method_35(NestingReport nestingReport_0)
        {
            try
            {
                for (int i = 0; i < nestingReport_0.Content.Count; i++)
                {
                    nestingReport_0.Content.ForEach(nestingReportSheet_0 =>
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
    }
}
