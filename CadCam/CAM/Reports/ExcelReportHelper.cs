using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Text;
using System.Xml;
using SteelsFab.CommonResources;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using WorkbookSheets = DocumentFormat.OpenXml.Spreadsheet.Sheets;
using SteelsFab.Data;
using SteelsFab.Data.Storage;

namespace SteelsFab.CadCam.CAM.Reports
{
    internal sealed class ExcelReportHelper
    {
        private static readonly ResourceManager Resources = CustomResourceManager.PDFResourceManager();

        private readonly List<ExcelImageAnchor> excelImageAnchors = [];

        private ExcelCellCursor excelCellCursor = new(0, 0);

        private readonly List<string> texts = [];

        private readonly DoubleValue doubleValue = 22.5;

        private readonly DoubleValue otherDoubleValue = 227.0;

        private readonly DoubleValue secondDoubleValue = 40.0;

        private readonly DoubleValue thirdDoubleValue = 50.0;

        private bool usesSeparatePages = true;

        internal bool CreateSheetPlan(string path, NestingReport report, PdfExportSettings settings)
        {
            if (report.Content.Count > report.Headers.Count)
            {
                return false;
            }

            if (!WriteWorkbook(path, GetLogo(report), sheetData =>
            {
                if (settings.ShowTotalCutList || settings.ShowTotalJobList)
                {
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    AppendJobSummary(report, sheetData, settings);
                }

                usesSeparatePages = UsesSeparatePages(settings);
                for (int i = 0; i < report.Content.Count; i++)
                {
                    _ = i == 0 && !settings.ShowTotalCutList && !settings.ShowTotalJobList
                        ? excelCellCursor.NextRow(resetColumn: true) : excelCellCursor.RememberRowAndAdvance();
                    AppendSheet(report, settings, sheetData, i);
                }

                AddBevelPartInformation(report, sheetData, isBevelledOnly: false);
            }))
            {
                return false;
            }

            report.DeletePreviewFiles(includeSheetImage: false);
            return true;
        }

        internal bool CreateSheetPlanSheetBySheet(string path, NestingReport report, PdfExportSettings settings,
            bool multipleSheets, PdfExportSettings nameSettings)
        {
            if (report.Content.Count > report.Headers.Count)
            {
                return false;
            }

            string directory = System.IO.Path.GetDirectoryName(path) ?? string.Empty;
            try
            {
                for (int i = 0; i < report.Content.Count; i++)
                {
                    int sheetIndex = i;
                    string stem = System.IO.Path.GetFileNameWithoutExtension(report.Headers[i].FileName);
                    string fileName = PdfHelper.GenerateFileNameOnly(nameSettings, stem, i, multipleSheets) + ".xlsx";
                    if (!WriteWorkbook(System.IO.Path.Combine(directory, fileName), GetLogo(report), sheetData =>
                    {
                        _ = excelCellCursor.NextRow(resetColumn: true);
                        AppendSheet(report, settings, sheetData, sheetIndex);
                    }))
                    {
                        return false;
                    }
                }

                if (PdfHelper.HasAnyBevelPartInformation(report) && !CreateSheetForBevelPartSummaryOnly(path, report, nameSettings))
                {
                    return false;
                }

                if ((settings.ShowTotalCutList || settings.ShowTotalJobList)
                    && !CreateSheetForPartSummaryOnly(path, report, settings, nameSettings))
                {
                    return false;
                }

                report.DeletePreviewFiles(includeSheetImage: true);
                return true;
            }
            finally
            {
                report.DeletePreviewFiles(includeSheetImage: false);
            }
        }

        internal bool CreateSheetForPartSummaryOnly(string path, NestingReport report, PdfExportSettings settings,
            PdfExportSettings nameSettings)
        {
            return WriteWorkbook(GetSummaryPath(path, nameSettings, "JobSummary"), GetLogo(report), sheetData =>
            {
                _ = excelCellCursor.NextRow(resetColumn: true);
                if (settings.ShowTotalCutList || settings.ShowTotalJobList)
                {
                    AppendJobSummary(report, sheetData, settings);
                }
            });
        }

        internal bool CreateSheetForBevelPartSummaryOnly(string path, NestingReport report, PdfExportSettings nameSettings)
        {
            return WriteWorkbook(GetSummaryPath(path, nameSettings, "BevelSummary"), GetLogo(report), sheetData =>
            {
                _ = excelCellCursor.NextRow(resetColumn: true);
                AddBevelPartInformation(report, sheetData, isBevelledOnly: true);
            });
        }

        private static string GetSummaryPath(string path, PdfExportSettings settings, string suffix)
        {
            string directory = System.IO.Path.GetDirectoryName(path) ?? string.Empty;
            string fileName = System.IO.Path.GetFileNameWithoutExtension(path);
            return System.IO.Path.Combine(directory, $"{fileName}{settings.SymbolBetweenFileNameAndNumber}{suffix}.xlsx");
        }

        private static string GetLogo(NestingReport report)
        {
            return report.Headers.Count == 0 ? string.Empty : report.Headers[0].LogoPath;
        }

        private void AppendSheet(NestingReport report, PdfExportSettings settings, SheetData sheetData, int index)
        {
            NestingReportHeader header = report.Headers[index];
            NestingReportSheet sheet = report.Content[index];
            header.FileName = sheet.EssiFileName;
            AddSheetHeader(header, sheet, sheetData);
            AddSheetDetails(sheet, sheetData, settings);
        }

        private bool WriteWorkbook(string path, string logoPath, Action<SheetData> appendRows)
        {
            excelImageAnchors.Clear();
            excelCellCursor = new ExcelCellCursor(0, 0);
            texts.Clear();
            usesSeparatePages = true;

            try
            {
                AtomicUserFile.Replace(path, FileAccess.ReadWrite, output =>
                {
                    using SpreadsheetDocument document = SpreadsheetDocument.Create(output, SpreadsheetDocumentType.Workbook);
                    WorkbookPart workbookPart = document.AddWorkbookPart();
                    Workbook workbook = CreateWorkbook(workbookPart);
                    AddStyles(workbookPart);
                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
                    Worksheet worksheet = CreateWorksheet();
                    worksheetPart.Worksheet = worksheet;
                    bool hasLogo = !string.IsNullOrEmpty(logoPath);
                    if (hasLogo)
                    {
                        AddHeaderLogo(worksheetPart, logoPath);
                    }

                    SheetData sheetData = new();
                    appendRows(sheetData);
                    worksheet.Append(sheetData, CreateMergeCells(), CreatePageMargins(), CreatePageSetup(), CreateHeaderFooter(hasLogo),
                        CreateRowBreaks(excelCellCursor.RememberedRows));
                    AddImages(worksheetPart);
                    if (hasLogo)
                    {
                        worksheet.Append(CreateLegacyDrawingReference());
                    }

                    workbook.Save();
                });
                return true;
            }
            catch (Exception error) when (error is ArgumentException or InvalidOperationException or
                OpenXmlPackageException or InvalidDataException or NotSupportedException or FormatException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(error);
                return false;
            }
        }

        internal static string GetColumnName(int column)
        {
            string text = "";
            uint num = Convert.ToUInt32(column);
            while (num != 0)
            {
                uint letterIndex = (num - 1) % 26;
                text = Convert.ToChar(65 + letterIndex) + text;
                num = (num - letterIndex) / 26;
            }
            return text;
        }

        private static Workbook CreateWorkbook(WorkbookPart workbookPart)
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
            WorkbookView otherWorkbookView = workbookView;
            bookViews.Append(otherWorkbookView);
            WorkbookSheets sheets = new();
            Sheet sheet = new()
            {
                Name = "Report",
                SheetId = 1u,
                Id = "rId1"
            };
            Sheet otherSheet = sheet;
            sheets.Append(otherSheet);
            workbook.Append(bookViews);
            workbook.Append(sheets);
            workbookPart.Workbook = workbook;
            return workbook;
        }

        private static void AddStyles(WorkbookPart workbookPart)
        {
            WorkbookStylesPart workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>("rId3");
            Stylesheet stylesheet = new()
            {
                MCAttributes = new MarkupCompatibilityAttributes
                {
                    Ignorable = "x14ac"
                }
            };
            Stylesheet otherStylesheet = stylesheet;
            otherStylesheet.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            otherStylesheet.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
            DocumentFormat.OpenXml.Spreadsheet.Fonts fonts = new()
            {
                Count = 3u,
                KnownFonts = true
            };
            DocumentFormat.OpenXml.Spreadsheet.Fonts otherFonts = fonts;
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
            Font otherFont = new();
            otherFont.Append(new Bold());
            otherFont.Append(new FontSize
            {
                Val = 8.0
            });
            otherFont.Append(new Color
            {
                Theme = 1u
            });
            otherFont.Append(new FontName
            {
                Val = "Arial"
            });
            otherFont.Append(new FontFamilyNumbering
            {
                Val = 2
            });
            Font secondFont = new();
            secondFont.Append(new FontSize
            {
                Val = 8.0
            });
            secondFont.Append(new Color
            {
                Theme = 1u
            });
            secondFont.Append(new FontName
            {
                Val = "Arial"
            });
            secondFont.Append(new FontFamilyNumbering
            {
                Val = 2
            });
            otherFonts.Append(font);
            otherFonts.Append(otherFont);
            otherFonts.Append(secondFont);
            Fills fills = new()
            {
                Count = 4u
            };
            Fills otherFills = fills;
            DocumentFormat.OpenXml.Spreadsheet.Fill fill = new();
            fill.Append(new DocumentFormat.OpenXml.Spreadsheet.PatternFill
            {
                PatternType = PatternValues.None
            });
            DocumentFormat.OpenXml.Spreadsheet.Fill otherFill = new();
            otherFill.Append(new DocumentFormat.OpenXml.Spreadsheet.PatternFill
            {
                PatternType = PatternValues.Gray125
            });
            DocumentFormat.OpenXml.Spreadsheet.Fill secondFill = new();
            DocumentFormat.OpenXml.Spreadsheet.PatternFill patternFill = new()
            {
                PatternType = PatternValues.Solid
            };
            DocumentFormat.OpenXml.Spreadsheet.PatternFill otherPatternFill = patternFill;
            otherPatternFill.Append(new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor
            {
                Rgb = "FFD9D9D9"
            });
            otherPatternFill.Append(new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor
            {
                Indexed = 64u
            });
            secondFill.Append(otherPatternFill);
            DocumentFormat.OpenXml.Spreadsheet.Fill thirdFill = new();
            DocumentFormat.OpenXml.Spreadsheet.PatternFill secondPatternFill = new()
            {
                PatternType = PatternValues.Solid
            };
            DocumentFormat.OpenXml.Spreadsheet.PatternFill thirdPatternFill = secondPatternFill;
            thirdPatternFill.Append(new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor
            {
                Rgb = "FFC0C0C0"
            });
            thirdPatternFill.Append(new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor
            {
                Indexed = 64u
            });
            thirdFill.Append(thirdPatternFill);
            DocumentFormat.OpenXml.Spreadsheet.Fill fourthFill = new();
            DocumentFormat.OpenXml.Spreadsheet.PatternFill fourthPatternFill = new()
            {
                PatternType = PatternValues.Solid
            };
            DocumentFormat.OpenXml.Spreadsheet.PatternFill fifthPatternFill = fourthPatternFill;
            fifthPatternFill.Append(new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor
            {
                Rgb = "FFA6A6A6"
            });
            fifthPatternFill.Append(new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor
            {
                Indexed = 64u
            });
            fourthFill.Append(fifthPatternFill);
            DocumentFormat.OpenXml.Spreadsheet.Fill fifthFill = new();
            DocumentFormat.OpenXml.Spreadsheet.PatternFill sixthPatternFill = new()
            {
                PatternType = PatternValues.Solid
            };
            DocumentFormat.OpenXml.Spreadsheet.PatternFill seventhPatternFill = sixthPatternFill;
            seventhPatternFill.Append(new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor
            {
                Rgb = "FFFFE699"
            });
            seventhPatternFill.Append(new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor
            {
                Indexed = 64u
            });
            fifthFill.Append(seventhPatternFill);
            otherFills.Append(fill);
            otherFills.Append(otherFill);
            otherFills.Append(secondFill);
            otherFills.Append(thirdFill);
            otherFills.Append(fourthFill);
            otherFills.Append(fifthFill);
            Borders borders = new()
            {
                Count = 3u
            };
            Borders otherBorders = borders;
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
            DocumentFormat.OpenXml.Spreadsheet.LeftBorder otherLeftBorder = leftBorder;
            DocumentFormat.OpenXml.Spreadsheet.RightBorder rightBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.RightBorder otherRightBorder = rightBorder;
            DocumentFormat.OpenXml.Spreadsheet.TopBorder topBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.TopBorder otherTopBorder = topBorder;
            DocumentFormat.OpenXml.Spreadsheet.BottomBorder bottomBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.BottomBorder otherBottomBorder = bottomBorder;
            otherLeftBorder.Append(new Color
            {
                Auto = true
            });
            otherRightBorder.Append(new Color
            {
                Auto = true
            });
            otherTopBorder.Append(new Color
            {
                Auto = true
            });
            otherBottomBorder.Append(new Color
            {
                Auto = true
            });
            Border otherBorder = new();
            otherBorder.Append(otherLeftBorder);
            otherBorder.Append(otherRightBorder);
            otherBorder.Append(otherTopBorder);
            otherBorder.Append(otherBottomBorder);
            otherBorder.Append(new DiagonalBorder());
            DocumentFormat.OpenXml.Spreadsheet.LeftBorder secondLeftBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.LeftBorder thirdLeftBorder = secondLeftBorder;
            DocumentFormat.OpenXml.Spreadsheet.TopBorder secondTopBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.TopBorder thirdTopBorder = secondTopBorder;
            DocumentFormat.OpenXml.Spreadsheet.BottomBorder secondBottomBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            DocumentFormat.OpenXml.Spreadsheet.BottomBorder thirdBottomBorder = secondBottomBorder;
            thirdLeftBorder.Append(new Color
            {
                Auto = true
            });
            thirdTopBorder.Append(new Color
            {
                Auto = true
            });
            thirdBottomBorder.Append(new Color
            {
                Auto = true
            });
            Border secondBorder = new();
            secondBorder.Append(new DocumentFormat.OpenXml.Spreadsheet.LeftBorder());
            secondBorder.Append(new DocumentFormat.OpenXml.Spreadsheet.RightBorder());
            secondBorder.Append(thirdTopBorder);
            secondBorder.Append(thirdBottomBorder);
            secondBorder.Append(new DiagonalBorder());
            Border thirdBorder = new();
            thirdBorder.Append(otherLeftBorder.CloneNode(deep: true));
            thirdBorder.Append(otherRightBorder.CloneNode(deep: true));
            thirdBorder.Append(thirdTopBorder.CloneNode(deep: true));
            thirdBorder.Append(new DocumentFormat.OpenXml.Spreadsheet.BottomBorder());
            thirdBorder.Append(new DiagonalBorder());
            Border fourthBorder = new();
            fourthBorder.Append(otherLeftBorder.CloneNode(deep: true));
            fourthBorder.Append(otherRightBorder.CloneNode(deep: true));
            fourthBorder.Append(new DocumentFormat.OpenXml.Spreadsheet.TopBorder());
            fourthBorder.Append(new DocumentFormat.OpenXml.Spreadsheet.BottomBorder());
            fourthBorder.Append(new DiagonalBorder());
            Border fifthBorder = new();
            fifthBorder.Append(new DocumentFormat.OpenXml.Spreadsheet.LeftBorder());
            fifthBorder.Append(otherRightBorder.CloneNode(deep: true));
            fifthBorder.Append(otherTopBorder.CloneNode(deep: true));
            fifthBorder.Append(otherBottomBorder.CloneNode(deep: true));
            fifthBorder.Append(new DiagonalBorder());
            otherBorders.Append(border);
            otherBorders.Append(otherBorder);
            otherBorders.Append(secondBorder);
            otherBorders.Append(thirdBorder);
            otherBorders.Append(fourthBorder);
            otherBorders.Append(fifthBorder);
            CellStyleFormats cellStyleFormats = new()
            {
                Count = 1u
            };
            CellStyleFormats otherCellStyleFormats = cellStyleFormats;
            otherCellStyleFormats.Append(new CellFormat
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
            CellFormats otherCellFormats = cellFormats;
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
            CellFormat otherCellFormat = cellFormat;
            otherCellFormat.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat secondCellFormat = new()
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
            CellFormat thirdCellFormat = secondCellFormat;
            thirdCellFormat.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat fourthCellFormat = new()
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
            CellFormat fifthCellFormat = fourthCellFormat;
            fifthCellFormat.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat sixthCellFormat = new()
            {
                NumberFormatId = 0u,
                FontId = 0u,
                FillId = 0u,
                BorderId = 0u,
                FormatId = 0u,
                ApplyAlignment = true
            };
            CellFormat seventhCellFormat = sixthCellFormat;
            seventhCellFormat.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat eighthCellFormat = new()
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
            CellFormat ninthCellFormat = eighthCellFormat;
            ninthCellFormat.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat tenthCellFormat = new()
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
            CellFormat eleventhCellFormat = tenthCellFormat;
            eleventhCellFormat.Append(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            });
            CellFormat twelfthCellFormat = new()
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
            CellFormat cellFormat14 = twelfthCellFormat;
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
            otherCellFormats.Append(new CellFormat
            {
                NumberFormatId = 0u,
                FontId = 0u,
                FillId = 0u,
                BorderId = 0u,
                FormatId = 0u
            });
            otherCellFormats.Append(otherCellFormat);
            otherCellFormats.Append(thirdCellFormat);
            otherCellFormats.Append(fifthCellFormat);
            otherCellFormats.Append(seventhCellFormat);
            otherCellFormats.Append(ninthCellFormat);
            otherCellFormats.Append(eleventhCellFormat);
            otherCellFormats.Append(cellFormat14);
            otherCellFormats.Append(cellFormat16);
            otherCellFormats.Append(cellFormat18);
            otherCellFormats.Append(cellFormat20);
            otherCellFormats.Append(cellFormat22);
            otherCellFormats.Append(cellFormat24);
            otherCellFormats.Append(cellFormat26);
            otherCellFormats.Append(cellFormat28);
            otherCellFormats.Append(cellFormat30);
            otherCellFormats.Append(cellFormat32);
            otherCellFormats.Append(cellFormat34);
            otherCellFormats.Append(cellFormat36);
            CellStyles cellStyles = new()
            {
                Count = 1u
            };
            CellStyles otherCellStyles = cellStyles;
            CellStyle cellStyle = new()
            {
                Name = "Normal",
                FormatId = 0u,
                BuiltinId = 0u
            };
            CellStyle otherCellStyle = cellStyle;
            otherCellStyles.Append(otherCellStyle);
            DifferentialFormats differentialFormats = new()
            {
                Count = 0u
            };
            DifferentialFormats otherDifferentialFormats = differentialFormats;
            TableStyles tableStyles = new()
            {
                Count = 0u,
                DefaultTableStyle = "TableStyleMedium2",
                DefaultPivotStyle = "PivotStyleMedium9"
            };
            TableStyles otherTableStyles = tableStyles;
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
            otherStylesheet.Append(otherFonts);
            otherStylesheet.Append(otherFills);
            otherStylesheet.Append(otherBorders);
            otherStylesheet.Append(otherCellStyleFormats);
            otherStylesheet.Append(otherCellFormats);
            otherStylesheet.Append(otherCellStyles);
            otherStylesheet.Append(otherDifferentialFormats);
            otherStylesheet.Append(otherTableStyles);
            otherStylesheet.Append(colors);
            otherStylesheet.Append(stylesheetExtensionList);
            workbookStylesPart.Stylesheet = otherStylesheet;
        }

        private static Worksheet CreateWorksheet()
        {
            Worksheet worksheet = new()
            {
                MCAttributes = new MarkupCompatibilityAttributes
                {
                    Ignorable = "x14ac"
                }
            };
            Worksheet otherWorksheet = worksheet;
            otherWorksheet.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            otherWorksheet.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            otherWorksheet.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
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
            Column otherColumn = column;
            Column secondColumn = new()
            {
                Min = 2u,
                Max = 2u,
                Width = 11.28515625,
                CustomWidth = true
            };
            Column thirdColumn = secondColumn;
            Column fourthColumn = new()
            {
                Min = 3u,
                Max = 3u,
                Width = 12.7109375,
                CustomWidth = true
            };
            Column fifthColumn = fourthColumn;
            Column sixthColumn = new()
            {
                Min = 4u,
                Max = 4u,
                Width = 9.85546875,
                CustomWidth = true
            };
            Column seventhColumn = sixthColumn;
            Column eighthColumn = new()
            {
                Min = 5u,
                Max = 5u,
                Width = 8.0,
                CustomWidth = true
            };
            Column ninthColumn = eighthColumn;
            Column tenthColumn = new()
            {
                Min = 6u,
                Max = 6u,
                Width = 5.7109375,
                CustomWidth = true
            };
            Column eleventhColumn = tenthColumn;
            Column twelfthColumn = new()
            {
                Min = 7u,
                Max = 7u,
                Width = 8.0,
                CustomWidth = true
            };
            Column column14 = twelfthColumn;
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
            columns.Append(otherColumn);
            columns.Append(thirdColumn);
            columns.Append(fifthColumn);
            columns.Append(seventhColumn);
            columns.Append(ninthColumn);
            columns.Append(eleventhColumn);
            columns.Append(column14);
            columns.Append(column16);
            columns.Append(column18);
            columns.Append(column20);
            otherWorksheet.Append(new SheetDimension
            {
                Reference = "A1:J5"
            });
            otherWorksheet.Append(sheetViews);
            otherWorksheet.Append(new SheetFormatProperties
            {
                DefaultRowHeight = 15.0,
                DyDescent = 0.25
            });
            otherWorksheet.Append(columns);
            return otherWorksheet;
        }

        private static void AddHeaderLogo(WorksheetPart worksheetPart, string logoPath)
        {
            VmlDrawingPart vmlDrawingPart = worksheetPart.AddNewPart<VmlDrawingPart>("rId3");
            using XmlTextWriter xmlTextWriter = new(vmlDrawingPart.GetStream(FileMode.Create), Encoding.UTF8);
            xmlTextWriter.WriteRaw("<xml xmlns:v=\"urn:schemas-microsoft-com:vml\"\r\n xmlns:o=\"urn:schemas-microsoft-com:office:office\"\r\n xmlns:x=\"urn:schemas-microsoft-com:office:excel\">\r\n <o:shapelayout v:ext=\"edit\">\r\n  <o:idmap v:ext=\"edit\" data=\"1\"/>\r\n </o:shapelayout><v:shapetype id=\"_x0000_t75\" coordsize=\"21600,21600\" o:spt=\"75\"\r\n  o:preferrelative=\"t\" path=\"m@4@5l@4@11@9@11@9@5xe\" filled=\"f\" stroked=\"f\">\r\n  <v:stroke joinstyle=\"miter\"/>\r\n  <v:formulas>\r\n   <v:f eqn=\"if lineDrawn pixelLineWidth 0\"/>\r\n   <v:f eqn=\"sum @0 1 0\"/>\r\n   <v:f eqn=\"sum 0 0 @1\"/>\r\n   <v:f eqn=\"prod @2 1 2\"/>\r\n   <v:f eqn=\"prod @3 21600 pixelWidth\"/>\r\n   <v:f eqn=\"prod @3 21600 pixelHeight\"/>\r\n   <v:f eqn=\"sum @0 0 1\"/>\r\n   <v:f eqn=\"prod @6 1 2\"/>\r\n   <v:f eqn=\"prod @7 21600 pixelWidth\"/>\r\n   <v:f eqn=\"sum @8 21600 0\"/>\r\n   <v:f eqn=\"prod @7 21600 pixelHeight\"/>\r\n   <v:f eqn=\"sum @10 21600 0\"/>\r\n  </v:formulas>\r\n  <v:path o:extrusionok=\"f\" gradientshapeok=\"t\" o:connecttype=\"rect\"/>\r\n  <o:lock v:ext=\"edit\" aspectratio=\"t\"/>\r\n </v:shapetype><v:shape id=\"LH\" o:spid=\"_x0000_s1025\" type=\"#_x0000_t75\"\r\n  style='position:absolute;margin-left:0;margin-top:0;width:93.2pt;height:40pt;\r\n  z-index:1'>\r\n  <v:imagedata o:relid=\"rId1\" o:title=\"reportlogo\"/>\r\n  <o:lock v:ext=\"edit\" rotation=\"t\"/>\r\n </v:shape></xml>");
            xmlTextWriter.Flush();
            ImagePart imagePart = vmlDrawingPart.AddImagePart(ImagePartType.Png, "rId1");
            using FileStream sourceStream = new(logoPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            imagePart.FeedData(sourceStream);
        }

        private void AddSheetHeader(NestingReportHeader nestingReportHeader, NestingReportSheet nestingReportSheet, SheetData sheetData)
        {
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row otherRow = row;
            otherRow.Append(CreateTextCell(excelCellCursor.Current(), 1, GetText("CUSTOMER_NAME")));
            otherRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 3, nestingReportHeader.CustomerName));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, GetText("MACHINE_TYPE")));
            otherRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 3, nestingReportHeader.MachineName));
            otherRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, GetText("FILE_NAME")));
            otherRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 3, nestingReportHeader.FileName));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            texts.Add("B" + excelCellCursor.Row + ":D" + excelCellCursor.Row);
            texts.Add("H" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
            _ = excelCellCursor.NextRow(resetColumn: true);
            Row secondRow = new()
            {
                RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row thirdRow = secondRow;
            thirdRow.Append(CreateTextCell(excelCellCursor.Current(), 1, GetText("SHEET_SIZE")));
            thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, ReportHelper.AppendUnit((nestingReportHeader.SheetWidth.ToString("#.##", CultureInfo.CurrentCulture).Replace(" ", "", StringComparison.Ordinal) + "X" + nestingReportHeader.SheetHeight.ToString("#.##", CultureInfo.CurrentCulture)).Replace(" ", "", StringComparison.Ordinal))));
            thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, GetText("REPEAT_SHEET_NO")));
            thirdRow.Append(CreateCell(excelCellCursor.NextColumn(), 2, CellValues.Number, nestingReportHeader.Repeats.ToString(CultureInfo.CurrentCulture)));
            thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, ReportHelper.AppendUnitV2(GetText("THICKNESS"))));
            thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, nestingReportHeader.SheetThickness));
            thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, GetText("AMPERAGE")));
            thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, nestingReportHeader.SheetAmperage));
            thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, GetText("MATERIAL")));
            thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, nestingReportHeader.SheetMaterial));
            _ = excelCellCursor.NextRow(resetColumn: true);
            Row fourthRow = new()
            {
                RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row fifthRow = fourthRow;
            fifthRow.Append(CreateTextCell(excelCellCursor.Current(), 1, GetText("LEFT_EDGE")));
            fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, ReportHelper.AppendUnit(nestingReportSheet.LeftMargin.ToString(CultureInfo.CurrentCulture))));
            fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, GetText("RIGHT_EDGE")));
            fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, ReportHelper.AppendUnit(nestingReportSheet.RightMargin.ToString(CultureInfo.CurrentCulture))));
            fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, GetText("BOTTOM_EDGE")));
            fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, ReportHelper.AppendUnit(nestingReportSheet.BottomMargin.ToString(CultureInfo.CurrentCulture))));
            fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, GetText("TOP_EDGE")));
            fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, ReportHelper.AppendUnit(nestingReportSheet.TopMargin.ToString(CultureInfo.CurrentCulture))));
            fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, GetText("PART_SPACING")));
            fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, ReportHelper.AppendUnit(nestingReportSheet.DistanceBetweenShapes.ToString(CultureInfo.CurrentCulture))));
            sheetData.Append(otherRow);
            sheetData.Append(thirdRow);
            sheetData.Append(fifthRow);
        }

        private Row CreateTitleRow(string firstText, string secondText, string thirdText, string fourthText, string empty)
        {
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row otherRow = row;
            otherRow.Append(CreateTextCell(excelCellCursor.Current(), 14, firstText));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
            otherRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, secondText));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
            otherRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, thirdText));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
            otherRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, fourthText));
            otherRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, empty));
            return otherRow;
        }

        private void AddSheetDetails(NestingReportSheet nestingReportSheet, SheetData sheetData, PdfExportSettings pdfExportSettings)
        {
            _ = excelCellCursor.NextRow(resetColumn: true);
            _ = excelCellCursor.NextRow(resetColumn: true);
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = otherDoubleValue,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row otherRow = row;
            otherRow.Append(CreateStyledCell(excelCellCursor.Current(), 7));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 7));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 7));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 7));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 7));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 7));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 7));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 7));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 7));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 7));
            texts.Add("A" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
            excelImageAnchors.Add(new ExcelImageAnchor
            {
                ShapesImgFilePath = nestingReportSheet.Nesting,
                Row = excelCellCursor.Row,
                Column = 1,
                MaxHeight = 300,
                MaxWidth = 718,
                OffsetX = 1,
                OffsetY = 1
            });
            sheetData.Append(otherRow);
            double value = nestingReportSheet.TotalCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.MicroJointCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
            TimeSpan timeSpan = TimeSpan.FromSeconds(value);
            DisplayTimeDetails displayTimeDetails = new(nestingReportSheet.PiercingTime, nestingReportSheet.LeadInLeadOutTime, timeSpan, nestingReportSheet.RapidTraversingTime, nestingReportSheet.ExtraTime.LoopsCuttingTime, nestingReportSheet.ExtraTime.MicroJointCuttingTime, nestingReportSheet.ExtraTime.CommonConsiderLinesCuttingTime, nestingReportSheet.MarkingTime);
            _ = excelCellCursor.NextRow(resetColumn: true);
            _ = excelCellCursor.NextRow(resetColumn: true);
            if (pdfExportSettings.ShowPartCuttingTime ?? true)
            {
                Row secondRow = CreateTitleRow(string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("PART_CUTTING_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalPartCuttingTime, isTotal: false), string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("TOTAL_PIERCING"), "="), nestingReportSheet.PiercingNo.ToString(CultureInfo.CurrentCulture), string.Empty);
                texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                sheetData.Append(secondRow);
            }
            double num = nestingReportSheet.TotalPartsWeight.Round(2);
            double roundedWasteWeight = nestingReportSheet.TotalWasteWeight.Round(2);
            double partsWeight = num;
            double wasteWeight = roundedWasteWeight;
            double reusableWeight = nestingReportSheet.SheetWeight.Round(2) - partsWeight - wasteWeight;
            double sheetTotalWeight = partsWeight + reusableWeight + wasteWeight;
            double partsRatio = partsWeight / sheetTotalWeight;
            double reusableRatio = reusableWeight / sheetTotalWeight;
            double wasteRatio = wasteWeight / sheetTotalWeight;
            NumberFormatInfo percentageFormat = (NumberFormatInfo)CultureInfo.CurrentCulture.NumberFormat.Clone();
            percentageFormat.PercentDecimalSeparator = ".";
            _ = excelCellCursor.NextRow(resetColumn: true);
            Row thirdRow = CreateTitleRow(string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("TOTAL_PIERCING_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalPiercingTime, isTotal: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(GetText("TOTAL_PARTS_WEIGHT"), nestingReportSheet.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", partsWeight.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", partsRatio.ToString("P", percentageFormat).Trim('%')));
            texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
            texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
            sheetData.Append(thirdRow);
            _ = excelCellCursor.NextRow(resetColumn: true);
            if (pdfExportSettings.ShowLeadInOutCuttingTime ?? true)
            {
                Row fourthRow = CreateTitleRow(string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("LEAD_IN_OUT_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalLeadInOutTime, isTotal: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(GetText("REUSABLE"), nestingReportSheet.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", reusableWeight.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", reusableRatio.ToString("P", percentageFormat).Trim('%')));
                texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                sheetData.Append(fourthRow);
            }
            _ = excelCellCursor.NextRow(resetColumn: true);
            if (pdfExportSettings.ShowRapidTraverseTime ?? true)
            {
                Row fifthRow = CreateTitleRow(string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("RAPID_TRAVERSE_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalRapidTraverseTime, isTotal: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(GetText("SCRAP"), nestingReportSheet.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", wasteWeight.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", wasteRatio.ToString("P", percentageFormat).Trim('%')));
                texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                sheetData.Append(fifthRow);
            }
            if (pdfExportSettings.ShowExtraCutting)
            {
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row sixthRow = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row seventhRow = sixthRow;
                string text = excelCellCursor.Current();
                seventhRow.Append(CreateTextCell(excelCellCursor.Current(), 17, string.Format(CultureInfo.CurrentCulture, "{0} = ", GetText("EXTRA_CUTTING_TIME"))));
                seventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, GetText("LOOPS")));
                seventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalLoopsCuttingTime, isTotal: false)));
                seventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                seventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                seventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                seventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(GetText("TOTAL_SHEET_WEIGHT"), nestingReportSheet.MeasurementUnit), "=")));
                seventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
                seventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, sheetTotalWeight.ToString("0.00", CultureInfo.CurrentCulture)));
                seventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 15));
                texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                texts.Add("I" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                sheetData.Append(seventhRow);
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row eighthRow = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row ninthRow = eighthRow;
                ninthRow.Append(CreateStyledCell(excelCellCursor.Current(), 14));
                ninthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, GetText("MICROJOINT")));
                ninthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalMicroJointCuttingTime, isTotal: false)));
                ninthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                ninthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                ninthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                ninthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendUnitV2(GetText("CUTTING_PATH_LENGTH")), "=")));
                ninthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
                ninthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, nestingReportSheet.CuttingLength.ToString("0.00", CultureInfo.CurrentCulture)));
                ninthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 15));
                texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                texts.Add("I" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                sheetData.Append(ninthRow);
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row tenthRow = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row eleventhRow = tenthRow;
                eleventhRow.Append(CreateStyledCell(excelCellCursor.Current(), 14));
                eleventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, GetText("COMMON_LINES")));
                eleventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalCommoncutLinesCuttingTime, isTotal: false)));
                eleventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                eleventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                eleventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                eleventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendUnitV2(GetText("MARKING_PATH_LENGTH")), "=")));
                eleventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
                eleventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, nestingReportSheet.MarkingCuttingLength.ToString("0.00", CultureInfo.CurrentCulture)));
                eleventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 15));
                texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                texts.Add("I" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                sheetData.Append(eleventhRow);
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row twelfthRow = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row14 = twelfthRow;
                string endCell = excelCellCursor.Current();
                row14.Append(CreateStyledCell(excelCellCursor.Current(), 14));
                row14.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, GetText("MARKING")));
                row14.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalMarkingTime, isTotal: false)));
                row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                texts.Add(text + ":" + endCell);
                sheetData.Append(row14);
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row row15 = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row16 = row15;
                row16.Append(CreateTextCell(excelCellCursor.Current(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("TOTAL_CUTTING_TIME"), "=")));
                row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
                row16.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, isTotal: false)));
                row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                texts.Add("I" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                sheetData.Append(row16);
            }
            else
            {
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row row17 = CreateTitleRow(string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("TOTAL_CUTTING_TIME"), "="), ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, isTotal: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(GetText("TOTAL_SHEET_WEIGHT"), nestingReportSheet.MeasurementUnit), "="), sheetTotalWeight.ToString("0.00", CultureInfo.CurrentCulture), string.Empty);
                texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                texts.Add("I" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                sheetData.Append(row17);
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row row18 = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row19 = row18;
                row19.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row19.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row19.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row19.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row19.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row19.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendUnitV2(GetText("CUTTING_PATH_LENGTH")), "=")));
                row19.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
                row19.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, nestingReportSheet.CuttingLength.ToString("0.00", CultureInfo.CurrentCulture)));
                row19.Append(CreateStyledCell(excelCellCursor.NextColumn(), 15));
                sheetData.Append(row19);
                texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                texts.Add("I" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
            }
            _ = excelCellCursor.NextRow(resetColumn: true);
            _ = excelCellCursor.NextRow(resetColumn: true);
            Row row20 = new()
            {
                RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = thirdDoubleValue,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row21 = row20;
            row21.Append(CreateTextCell(excelCellCursor.Current(), 6, GetText("PART_NO")));
            row21.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_NAME")));
            row21.Append(CreateStyledCell(excelCellCursor.NextColumn(), 6));
            row21.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_SIZE")));
            row21.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, ReportHelper.AppendWeightV2(GetText("PART_WEIGHT"), nestingReportSheet.MeasurementUnit)));
            row21.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_CUTTING_TIME")));
            row21.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("QNTY")));
            row21.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, ReportHelper.AppendUnitV2(GetText("PART_PERIMETER"))));
            row21.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_NOTE")));
            row21.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_NOTE_1")));
            texts.Add("B" + excelCellCursor.Row + ":C" + excelCellCursor.Row);
            sheetData.Append(row21);
            int maxHeight = 80;
            int height = 68;
            if (pdfExportSettings.ShowPartBarcodeCode)
            {
                nestingReportSheet.BarcodeImgFilePaths.Clear();
            }
            int leadingColumns = LeadingColumnCount(pdfExportSettings);
            for (int i = 0; i < nestingReportSheet.Parts.Count; i++)
            {
                _ = excelCellCursor.NextRow(resetColumn: true);
                PartInfo partInfo = nestingReportSheet.Parts[i];
                string dimensionText = nestingReportSheet.Parts[i].Width.ToString(".##", CultureInfo.CurrentCulture) + "X" + nestingReportSheet.Parts[i].Height.ToString(".##", CultureInfo.CurrentCulture);
                if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM)
                {
                    dimensionText = nestingReportSheet.Parts[i].Width.Round() + "X" + nestingReportSheet.Parts[i].Height.Round();
                }
                dimensionText = dimensionText + Environment.NewLine + nestingReportSheet.Parts[i].StrCirlceDiameters;
                Row row22 = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = secondDoubleValue,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row23 = row22;
                row23.Append(CreateCell(excelCellCursor.Current(), 2, CellValues.Number, (i + 1).ToString(CultureInfo.CurrentCulture)));
                row23.Append(CreateStyledCell(excelCellCursor.NextColumn(), 8));
                row23.Append(CreateTextCell(excelCellCursor.NextColumn(), 8, partInfo.Name));
                row23.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, dimensionText));
                row23.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, nestingReportSheet.Parts[i].NetWeight.ToString("0.000", CultureInfo.CurrentCulture)));
                row23.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, ReportHelper.AppendTime(nestingReportSheet.Parts[i].CuttingTime)));
                row23.Append(CreateCell(excelCellCursor.NextColumn(), 2, CellValues.Number, partInfo.Quantity.ToString(CultureInfo.CurrentCulture)));
                row23.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, nestingReportSheet.Parts[i].Perimeter.ToString("0.00", CultureInfo.CurrentCulture)));
                row23.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, partInfo.Note));
                row23.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, partInfo.Note1));
                excelImageAnchors.Add(new ExcelImageAnchor
                {
                    ShapesImgFilePath = nestingReportSheet.ShapesImgFilePaths[i],
                    Row = excelCellCursor.Row,
                    Column = 2,
                    MaxHeight = 25,
                    MaxWidth = 25,
                    OffsetX = 1,
                    OffsetY = 15
                });
                sheetData.Append(row23);
                if (pdfExportSettings.ShowPartBarcodeCode && Utils.IsStringASCII(partInfo.Name))
                {
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    Row row24 = new()
                    {
                        RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                        Spans = new ListValue<StringValue>
                        {
                            InnerText = "1:10"
                        },
                        Height = height,
                        CustomHeight = true,
                        DyDescent = 0.25
                    };
                    Row row25 = row24;
                    row25.Append(CreateStyledCell(excelCellCursor.Current(), 2));
                    row25.Append(CreateStyledCell(excelCellCursor.NextColumn(), 8));
                    row25.Append(CreateStyledCell(excelCellCursor.NextColumn(), 8));
                    row25.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                    row25.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                    row25.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                    row25.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                    row25.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                    row25.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                    row25.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                    texts.Add("E" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                    string item = System.IO.Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, Guid.NewGuid() + ".bmp");
                    BarcodeHelper.GenerateBarcode((partInfo.Name.Length > 15) ? partInfo.Name[..15] : partInfo.Name, item);
                    texts.Add("A" + (excelCellCursor.Row - 1) + ":A" + excelCellCursor.Row);
                    texts.Add("B" + (excelCellCursor.Row - 1) + ":B" + excelCellCursor.Row);
                    texts.Add("C" + (excelCellCursor.Row - 1) + ":C" + excelCellCursor.Row);
                    texts.Add("D" + (excelCellCursor.Row - 1) + ":D" + excelCellCursor.Row);
                    texts.Add("I" + (excelCellCursor.Row - 1) + ":I" + excelCellCursor.Row);
                    texts.Add("J" + (excelCellCursor.Row - 1) + ":J" + excelCellCursor.Row);
                    excelImageAnchors.Add(new ExcelImageAnchor
                    {
                        ShapesImgFilePath = item,
                        Row = excelCellCursor.Row,
                        Column = 6,
                        MaxHeight = maxHeight,
                        MaxWidth = 500,
                        OffsetX = 5,
                        OffsetY = 5
                    });
                    nestingReportSheet.BarcodeImgFilePaths.Add(item);
                    sheetData.Append(row25);
                }
                if (!usesSeparatePages)
                {
                    continue;
                }
                if (nestingReportSheet.Parts.Count != 1 && nestingReportSheet.Parts.Count > 3 && ((!pdfExportSettings.ShowPartBarcodeCode) ? (i == leadingColumns) : (i == 0)))
                {
                    if (pdfExportSettings.ShowPartBarcodeCode)
                    {
                        SkipRows(2);
                    }
                    if (leadingColumns > 2)
                    {
                        SkipRows(leadingColumns);
                    }
                    AddNotes(sheetData);
                    usesSeparatePages = false;
                }
                else if (nestingReportSheet.Parts.Count == 2 && pdfExportSettings.ShowPartBarcodeCode && i == 0)
                {
                    AddNotes(sheetData);
                    usesSeparatePages = false;
                }
            }
            _ = excelCellCursor.NextRow(resetColumn: true);
            Row row26 = new()
            {
                RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row27 = row26;
            row27.Append(CreateTextCell(excelCellCursor.Current(), 1, GetText("TOTAL")));
            row27.Append(CreateStyledCell(excelCellCursor.NextColumn(), 1));
            row27.Append(CreateStyledCell(excelCellCursor.NextColumn(), 1));
            row27.Append(CreateStyledCell(excelCellCursor.NextColumn(), 1));
            row27.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, nestingReportSheet.Parts.Sum(otherPartInfo => otherPartInfo.NetWeight * otherPartInfo.Quantity).ToString("0.000", CultureInfo.CurrentCulture)));
            row27.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, isTotal: false)));
            row27.Append(CreateStyledCell(excelCellCursor.NextColumn(), 1));
            row27.Append(CreateTextCell(excelCellCursor.NextColumn(), 1, nestingReportSheet.CuttingLength.ToString("0.00", CultureInfo.CurrentCulture)));
            row27.Append(CreateStyledCell(excelCellCursor.NextColumn(), 1));
            row27.Append(CreateStyledCell(excelCellCursor.NextColumn(), 1));
            texts.Add("B" + excelCellCursor.Row + ":C" + excelCellCursor.Row);
            texts.Add("I" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
            sheetData.Append(row27);
            if (usesSeparatePages && nestingReportSheet.Parts.Count >= 1)
            {
                if (pdfExportSettings.ShowPartBarcodeCode && nestingReportSheet.Parts.Count <= 2)
                {
                    AddNotes(sheetData);
                    usesSeparatePages = false;
                }
                else if (nestingReportSheet.Parts.Count >= 1 && nestingReportSheet.Parts.Count < 4 && !pdfExportSettings.ShowPartBarcodeCode)
                {
                    if (nestingReportSheet.Parts.Count <= 2)
                    {
                        if (pdfExportSettings.ShowCuttingCost)
                        {
                            SkipRows((nestingReportSheet.Parts.Count == 1) ? 4 : 3);
                        }
                        else
                        {
                            SkipRows(3);
                        }
                    }
                    AddNotes(sheetData);
                    usesSeparatePages = false;
                }
            }
            if (pdfExportSettings.ShowCuttingCost && nestingReportSheet.TotalCuttingCost.Round(2) > 0.0)
            {
                _ = excelCellCursor.NextRow(resetColumn: true);
                string arg = GetText("CUTTING_COST");
                string arg2 = GetText("METAL_COST");
                string arg3 = GetText("SCRAP_METAL_COST");
                string arg4 = GetText("TOTAL_COST");
                NumberFormatInfo currencyFormat = ReportHelper.GetReportCurrencyFormat(nestingReportSheet.CurrencyCulture);
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row row28 = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    DyDescent = 0.25
                };
                Row row29 = row28;
                row29.Append(CreateStyledCell(excelCellCursor.Current(), 16));
                row29.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row29.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row29.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row29.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row29.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row29.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row29.Append(CreateTextCell(excelCellCursor.NextColumn(), 10, $"{arg} = "));
                row29.Append(CreateStyledCell(excelCellCursor.NextColumn(), 10));
                row29.Append(CreateTextCell(excelCellCursor.NextColumn(), 10, nestingReportSheet.CuttingCost.Round(2).ToString("C", currencyFormat)));
                texts.Add("H" + excelCellCursor.Row + ":I" + excelCellCursor.Row);
                sheetData.Append(row29);
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row row30 = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    DyDescent = 0.25
                };
                Row row31 = row30;
                row31.Append(CreateStyledCell(excelCellCursor.Current(), 16));
                row31.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row31.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row31.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row31.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row31.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row31.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row31.Append(CreateTextCell(excelCellCursor.NextColumn(), 10, $"{arg2} = "));
                row31.Append(CreateStyledCell(excelCellCursor.NextColumn(), 10));
                row31.Append(CreateTextCell(excelCellCursor.NextColumn(), 10, nestingReportSheet.MetalCost.Round(2).ToString("C", currencyFormat)));
                texts.Add("H" + excelCellCursor.Row + ":I" + excelCellCursor.Row);
                sheetData.Append(row31);
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row row32 = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    DyDescent = 0.25
                };
                Row row33 = row32;
                row33.Append(CreateStyledCell(excelCellCursor.Current(), 16));
                row33.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row33.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row33.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row33.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row33.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row33.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row33.Append(CreateTextCell(excelCellCursor.NextColumn(), 10, $"{arg3} = "));
                row33.Append(CreateStyledCell(excelCellCursor.NextColumn(), 10));
                row33.Append(CreateTextCell(excelCellCursor.NextColumn(), 10, nestingReportSheet.ScrapMetalCost.Round(2).ToString("C", currencyFormat)));
                texts.Add("H" + excelCellCursor.Row + ":I" + excelCellCursor.Row);
                sheetData.Append(row33);
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row row34 = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    DyDescent = 0.25
                };
                Row row35 = row34;
                row35.Append(CreateStyledCell(excelCellCursor.Current(), 16));
                row35.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row35.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row35.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row35.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row35.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row35.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                row35.Append(CreateTextCell(excelCellCursor.NextColumn(), 10, $"{arg4} = "));
                row35.Append(CreateStyledCell(excelCellCursor.NextColumn(), 10));
                row35.Append(CreateTextCell(excelCellCursor.NextColumn(), 10, nestingReportSheet.TotalCuttingCost.Round(2).ToString("C", currencyFormat)));
                texts.Add("H" + excelCellCursor.Row + ":I" + excelCellCursor.Row);
                sheetData.Append(row35);
            }
        }

        private static int LeadingColumnCount(PdfExportSettings pdfExportSettings)
        {
            int num = 0;
            if (!pdfExportSettings.ShowExtraCutting)
            {
                num += 3;
            }
            return num < 3 ? 2 : num;
        }

        private void SkipRows(int rowCount)
        {
            for (int i = 1; i <= rowCount; i++)
            {
                _ = excelCellCursor.NextRow(resetColumn: true);
            }
        }

        private static bool UsesSeparatePages(PdfExportSettings pdfExportSettings)
        {
            return pdfExportSettings.SavePdfSeparately || (!pdfExportSettings.ShowTotalCutList && !pdfExportSettings.ShowTotalJobList);
        }

        private void AddBevelPartInformation(NestingReport nestingReport, SheetData sheetData, bool isBevelledOnly)
        {
            if (!PdfHelper.HasAnyBevelPartInformation(nestingReport))
            {
                return;
            }
            _ = !isBevelledOnly ? excelCellCursor.RememberRowAndAdvance() : excelCellCursor.NextRow(resetColumn: true);
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row otherRow = row;
            otherRow.Append(CreateTextCell(excelCellCursor.Current(), 9, GetText("Bevel_Operation_Report")));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            sheetData.Append(otherRow);
            texts.Add("A" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
            _ = excelCellCursor.NextRow(resetColumn: true);
            Row secondRow = new()
            {
                RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row thirdRow = secondRow;
            thirdRow.Append(CreateTextCell(excelCellCursor.Current(), 6, GetText("PART_NO")));
            thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_NAME")));
            thirdRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 6));
            thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_NOTE")));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 6));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 6));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 6));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 6));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 6));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 6));
            texts.Add("B" + excelCellCursor.Row + ":C" + excelCellCursor.Row);
            texts.Add("D" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
            sheetData.Append(thirdRow);
            int num = 0;
            for (int i = 0; i < nestingReport.Content.Count; i++)
            {
                NestingReportSheet nestingReportSheet = nestingReport.Content[i];
                if (nestingReportSheet.BevelSummary.IsNullOrEmpty())
                {
                    continue;
                }
                IReadOnlyList<PartInfo> bevelSummary = nestingReportSheet.BevelSummary;
                for (int j = 0; j < nestingReportSheet.BevelSummary.Count; j++)
                {
                    if (bevelSummary[j].BevelParts is not { Count: > 0 } bevelParts)
                    {
                        continue;
                    }
                    for (int k = 0; k < bevelParts.Count; k++)
                    {
                        _ = excelCellCursor.NextRow(resetColumn: true);
                        PartInfo partInfo = bevelParts[k];
                        num++;
                        Row fourthRow = new()
                        {
                            RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                            Spans = new ListValue<StringValue>
                            {
                                InnerText = "1:10"
                            },
                            Height = secondDoubleValue,
                            CustomHeight = true,
                            DyDescent = 0.25
                        };
                        Row fifthRow = fourthRow;
                        fifthRow.Append(CreateCell(excelCellCursor.Current(), 2, CellValues.Number, num.ToString(CultureInfo.CurrentCulture)));
                        fifthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 8));
                        fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 8, partInfo.Name));
                        string noteText = $"{partInfo.Note}";
                        if (!string.IsNullOrEmpty(partInfo.StrCirlceDiameters))
                        {
                            noteText = $"{partInfo.StrCirlceDiameters}{Environment.NewLine}{partInfo.Note}";
                        }
                        fifthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, noteText));
                        fifthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        fifthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        fifthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        fifthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        fifthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        fifthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        string shapesImgFilePath = partInfo.ShapesImgFilePath ?? throw new UnreachableException("ShapesImgFilePath has no value.");
                        excelImageAnchors.Add(new ExcelImageAnchor
                        {
                            ShapesImgFilePath = shapesImgFilePath,
                            Row = excelCellCursor.Row,
                            Column = 2,
                            MaxHeight = 25,
                            MaxWidth = 25,
                            OffsetX = 1,
                            OffsetY = 15
                        });
                        texts.Add("D" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                        sheetData.Append(fifthRow);
                        _ = excelCellCursor.NextRow(resetColumn: true);
                    }
                }
            }
        }

        private void AppendJobSummary(NestingReport nestingReport, SheetData sheetData, PdfExportSettings pdfExportSettings)
        {
            if (nestingReport.Content.Count == 0)
            {
                return;
            }

            Configuration configuration = Configuration.GetConfiguration();
            int maxHeight = 80;
            int num = 68;
            if (pdfExportSettings.ShowPartBarcodeCode)
            {
                nestingReport.Content[0].BarcodeImgFilePaths.Clear();
            }
            if (pdfExportSettings.ShowTotalJobList)
            {
                PdfHelper.NestedSheetSummary jobSummary = ReportHelper.GetJobSummary(nestingReport);
                if (jobSummary != null)
                {
                    Row row = new()
                    {
                        RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                        Spans = new ListValue<StringValue>
                        {
                            InnerText = "1:10"
                        },
                        Height = doubleValue,
                        CustomHeight = true,
                        DyDescent = 0.25
                    };
                    Row otherRow = row;
                    otherRow.Append(CreateTextCell(excelCellCursor.Current(), 18, GetText("TOTAL_JOB_LIST")));
                    otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                    otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                    otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                    otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                    otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                    otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                    otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                    otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                    otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                    sheetData.Append(otherRow);
                    texts.Add("A" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    Row secondRow = new()
                    {
                        RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                        Spans = new ListValue<StringValue>
                        {
                            InnerText = "1:10"
                        },
                        Height = doubleValue,
                        CustomHeight = true,
                        DyDescent = 0.25
                    };
                    Row thirdRow = secondRow;
                    thirdRow.Append(CreateTextCell(excelCellCursor.Current(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("TOTAL_USED_SHEET"), "=")));
                    thirdRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
                    thirdRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, jobSummary.TotalUsedSheets.ToString(CultureInfo.CurrentCulture)));
                    thirdRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                    thirdRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                    thirdRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                    thirdRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                    thirdRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                    thirdRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                    thirdRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                    texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                    sheetData.Append(thirdRow);
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    if (pdfExportSettings.ShowPartCuttingTime ?? true)
                    {
                        Row fourthRow = CreateTitleRow(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", GetText("TOTAL"), GetText("PART_CUTTING_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalPartCuttingTime, isTotal: false), string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("TOTAL_PIERCING_QTY"), "="), jobSummary.TotalSheetsPiericing.ToString(CultureInfo.CurrentCulture), string.Empty);
                        texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                        texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                        sheetData.Append(fourthRow);
                    }
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    double partsRatio = jobSummary.TotalPartsWeight / jobSummary.TotalSheetsWeight;
                    Row fifthRow = CreateTitleRow(string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("TOTAL_PIERCING_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalPiercingTime, isTotal: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(GetText("TOTAL_PARTS_WEIGHT"), configuration.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", jobSummary.TotalPartsWeight.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", partsRatio.ToString("P", CultureInfo.CurrentCulture).Trim('%')));
                    texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                    texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                    sheetData.Append(fifthRow);
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    if (pdfExportSettings.ShowLeadInOutCuttingTime ?? true)
                    {
                        double reusableRatio = jobSummary.TotalReusableSheetsWeight / jobSummary.TotalSheetsWeight;
                        Row sixthRow = CreateTitleRow(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", GetText("TOTAL"), GetText("LEAD_IN_OUT_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalLeadInOutTime, isTotal: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} {2} ", GetText("TOTAL"), ReportHelper.AppendWeightV2(GetText("REUSABLE"), configuration.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", jobSummary.TotalReusableSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", reusableRatio.ToString("P", CultureInfo.CurrentCulture).Trim('%')));
                        texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                        texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                        sheetData.Append(sixthRow);
                    }
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    if (pdfExportSettings.ShowRapidTraverseTime ?? true)
                    {
                        double wasteRatio = jobSummary.TotalWasteSheetsWeight / jobSummary.TotalSheetsWeight;
                        Row seventhRow = CreateTitleRow(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", GetText("TOTAL"), GetText("RAPID_TRAVERSE_TIME"), "="), ReportHelper.AppendTime(jobSummary.TotalRapidTraverseTime, isTotal: false), string.Format(CultureInfo.CurrentCulture, "{0} {1} {2} ", GetText("TOTAL"), ReportHelper.AppendWeightV2(GetText("SCRAP"), configuration.MeasurementUnit), "="), string.Format(CultureInfo.CurrentCulture, "{0}", jobSummary.TotalWasteSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture)), string.Format(CultureInfo.CurrentCulture, "% {0}", wasteRatio.ToString("P", CultureInfo.CurrentCulture).Trim('%')));
                        texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                        texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                        sheetData.Append(seventhRow);
                    }
                    if (pdfExportSettings.ShowExtraCutting)
                    {
                        _ = excelCellCursor.NextRow(resetColumn: true);
                        Row eighthRow = new()
                        {
                            RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                            Spans = new ListValue<StringValue>
                            {
                                InnerText = "1:10"
                            },
                            Height = doubleValue,
                            CustomHeight = true,
                            DyDescent = 0.25
                        };
                        Row ninthRow = eighthRow;
                        string text = excelCellCursor.Current();
                        ninthRow.Append(CreateTextCell(excelCellCursor.Current(), 17, string.Format(CultureInfo.CurrentCulture, "{0} {1} = ", GetText("TOTAL"), GetText("EXTRA_CUTTING_TIME"))));
                        ninthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, GetText("LOOPS")));
                        ninthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingLoopTime, isTotal: false)));
                        ninthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        ninthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        ninthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        ninthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", ReportHelper.AppendWeightV2(GetText("TOTAL_SHEET_WEIGHT"), configuration.MeasurementUnit), "=")));
                        ninthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
                        ninthRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, jobSummary.TotalSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture)));
                        ninthRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 15));
                        texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                        texts.Add("I" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                        sheetData.Append(ninthRow);
                        _ = excelCellCursor.NextRow(resetColumn: true);
                        Row tenthRow = new()
                        {
                            RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                            Spans = new ListValue<StringValue>
                            {
                                InnerText = "1:10"
                            },
                            Height = doubleValue,
                            CustomHeight = true,
                            DyDescent = 0.25
                        };
                        Row eleventhRow = tenthRow;
                        eleventhRow.Append(CreateStyledCell(excelCellCursor.Current(), 14));
                        eleventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, GetText("MICROJOINT")));
                        eleventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingMicroJointTime, isTotal: false)));
                        eleventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        eleventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        eleventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        eleventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", GetText("TOTAL"), ReportHelper.AppendUnitV2(GetText("CUTTING_PATH_LENGTH")))));
                        eleventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
                        eleventhRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, jobSummary.TotalCuttingPathLength.ToString("0.00", CultureInfo.CurrentCulture)));
                        eleventhRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 15));
                        texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                        texts.Add("I" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                        sheetData.Append(eleventhRow);
                        _ = excelCellCursor.NextRow(resetColumn: true);
                        Row twelfthRow = new()
                        {
                            RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                            Spans = new ListValue<StringValue>
                            {
                                InnerText = "1:10"
                            },
                            Height = doubleValue,
                            CustomHeight = true,
                            DyDescent = 0.25
                        };
                        Row row14 = twelfthRow;
                        row14.Append(CreateStyledCell(excelCellCursor.Current(), 14));
                        row14.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, GetText("COMMON_LINES")));
                        row14.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingCommonLinesTime, isTotal: false)));
                        row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row14.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1} ", GetText("TOTAL"), ReportHelper.AppendUnitV2(GetText("MARKING_PATH_LENGTH")))));
                        row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
                        row14.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, jobSummary.TotalMarkingCuttingLength.ToString("0.00", CultureInfo.CurrentCulture)));
                        row14.Append(CreateStyledCell(excelCellCursor.NextColumn(), 15));
                        texts.Add("G" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                        texts.Add("I" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                        sheetData.Append(row14);
                        _ = excelCellCursor.NextRow(resetColumn: true);
                        Row row15 = new()
                        {
                            RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                            Spans = new ListValue<StringValue>
                            {
                                InnerText = "1:10"
                            },
                            Height = doubleValue,
                            CustomHeight = true,
                            DyDescent = 0.25
                        };
                        Row row16 = row15;
                        string endCell = excelCellCursor.Current();
                        row16.Append(CreateStyledCell(excelCellCursor.Current(), 14));
                        row16.Append(CreateTextCell(excelCellCursor.NextColumn(), 14, GetText("MARKING")));
                        row16.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, ReportHelper.AppendTime(jobSummary.TotalExraCuttingMarkingTime, isTotal: false)));
                        row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row16.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        texts.Add(text + ":" + endCell);
                        sheetData.Append(row16);
                        _ = excelCellCursor.NextRow(resetColumn: true);
                        Row row17 = new()
                        {
                            RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                            Spans = new ListValue<StringValue>
                            {
                                InnerText = "1:10"
                            },
                            Height = doubleValue,
                            CustomHeight = true,
                            DyDescent = 0.25
                        };
                        Row row18 = row17;
                        row18.Append(CreateTextCell(excelCellCursor.Current(), 14, string.Format(CultureInfo.CurrentCulture, "{0} {1}", GetText("TOTAL_CUTTING_TIME"), "=")));
                        row18.Append(CreateStyledCell(excelCellCursor.NextColumn(), 14));
                        row18.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, ReportHelper.AppendTime(jobSummary.TotalCuttingTime, isTotal: false)));
                        row18.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row18.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row18.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row18.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row18.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row18.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        row18.Append(CreateStyledCell(excelCellCursor.NextColumn(), 16));
                        texts.Add("A" + excelCellCursor.Row + ":B" + excelCellCursor.Row);
                        sheetData.Append(row18);
                        _ = excelCellCursor.NextRow(resetColumn: true);
                    }
                }
            }
            _ = excelCellCursor.NextRow(resetColumn: true);
            if (pdfExportSettings.ShowTotalCutList)
            {
                Row row19 = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = doubleValue,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row20 = row19;
                row20.Append(CreateTextCell(excelCellCursor.Current(), 18, GetText("Total_Cut_List")));
                row20.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                row20.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                row20.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                row20.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                row20.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                row20.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                row20.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                row20.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                row20.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
                sheetData.Append(row20);
                texts.Add("A" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
                _ = excelCellCursor.NextRow(resetColumn: true);
                Row row21 = new()
                {
                    RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:10"
                    },
                    Height = thirdDoubleValue,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row22 = row21;
                row22.Append(CreateTextCell(excelCellCursor.Current(), 6, GetText("PAGE")));
                row22.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_NAME")));
                row22.Append(CreateStyledCell(excelCellCursor.NextColumn(), 6));
                row22.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_SIZE")));
                row22.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, ReportHelper.AppendWeightV2(GetText("PART_WEIGHT"), Configuration.GetConfiguration().MeasurementUnit)));
                row22.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_CUTTING_TIME")));
                row22.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("QNTY")));
                row22.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, ReportHelper.AppendUnitV2(GetText("PART_PERIMETER"))));
                row22.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_NOTE")));
                row22.Append(CreateTextCell(excelCellCursor.NextColumn(), 6, GetText("PART_NOTE_1")));
                texts.Add("B" + excelCellCursor.Row + ":C" + excelCellCursor.Row);
                sheetData.Append(row22);
                List<PdfHelper.PartSummary> list = [];
                PdfHelper.NestedSheetSummary nestedSheetSummary = new();
                double totalPartsWeight = 0.0;
                TimeSpan timeSpan = default;
                double totalCuttingLength = 0.0;
                for (int i = 0; i < nestingReport.Content.Count; i++)
                {
                    NestingReportSheet content = nestingReport.Content[i];
                    double roundedPartsWeight = content.TotalPartsWeight.Round(2);
                    double roundedWasteWeight = content.TotalWasteWeight.Round(2);
                    double partsWeight = roundedPartsWeight;
                    double wasteWeight = roundedWasteWeight;
                    double reusableWeight = content.SheetWeight.Round(2) - partsWeight - wasteWeight;
                    double sheetTotalWeight = partsWeight + reusableWeight + wasteWeight;
                    nestedSheetSummary.TotalSheetsPiericing += content.PiercingNo * content.SheetRepeatCount;
                    nestedSheetSummary.TotalWasteSheetsWeight += roundedWasteWeight * content.SheetRepeatCount;
                    nestedSheetSummary.TotalSheetsWeight += sheetTotalWeight * content.SheetRepeatCount;
                    nestedSheetSummary.TotalReusableSheetsWeight += reusableWeight * content.SheetRepeatCount;
                    totalPartsWeight += content.TotalPartsWeight.Round(2) * content.SheetRepeatCount;
                    totalCuttingLength += content.CuttingLength * content.SheetRepeatCount;
                    double value = content.TotalCuttingTime.TotalSeconds - content.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - content.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - content.ExtraTime.MicroJointCuttingTime.TotalSeconds - content.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
                    TimeSpan otherTimeSpan = TimeSpan.FromSeconds(value);
                    DisplayTimeDetails displayTimeDetails = new(content.PiercingTime, content.LeadInLeadOutTime, otherTimeSpan, content.RapidTraversingTime, content.ExtraTime.LoopsCuttingTime, content.ExtraTime.MicroJointCuttingTime, content.ExtraTime.CommonConsiderLinesCuttingTime, content.MarkingTime);
                    TimeSpan secondTimeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalCuttingTime.TotalSeconds * content.SheetRepeatCount);
                    timeSpan = timeSpan += secondTimeSpan;
                    int otherIndex;
                    for (otherIndex = 0; otherIndex < content.Parts.Count; otherIndex++)
                    {
                        PartInfo partInfo = content.Parts[otherIndex];
                        PdfHelper.PartSummary? partSummary = list.FirstOrDefault(otherPartSummary => System.IO.Path.GetFileNameWithoutExtension(otherPartSummary.Picture).Equals(System.IO.Path.GetFileNameWithoutExtension(content.ShapesImgFilePaths[otherIndex]), StringComparison.Ordinal));
                        bool flag = false;
                        if (partSummary == null)
                        {
                            flag = true;
                            partSummary = new PdfHelper.PartSummary();
                        }
                        partSummary.Page += flag ? (i + 1).ToString(CultureInfo.CurrentCulture) : (", " + (i + 1));
                        partSummary.Picture = content.ShapesImgFilePaths[otherIndex];
                        partSummary.PartName = partInfo.Name;
                        string rectangle = partInfo.Width.ToString(".###", CultureInfo.CurrentCulture) + "X" + partInfo.Height.ToString(".###", CultureInfo.CurrentCulture);
                        if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM)
                        {
                            rectangle = partInfo.Width.Round() + "X" + partInfo.Height.Round();
                        }
                        rectangle = rectangle + Environment.NewLine + partInfo.StrCirlceDiameters;
                        partSummary.Rectangle = rectangle;
                        partSummary.Quantity += partInfo.Quantity * content.SheetRepeatCount;
                        double cuttingSeconds = partInfo.CuttingTime.TotalSeconds * partInfo.Quantity * content.SheetRepeatCount;
                        TimeSpan thirdTimeSpan = TimeSpan.FromSeconds(cuttingSeconds);
                        partSummary.CuttingTime += thirdTimeSpan;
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
                int lastRow = pdfExportSettings.ShowPartBarcodeCode ? 37 : pdfExportSettings.ShowTotalJobList ? 37 : 45;
                int partsPerPage = pdfExportSettings.ShowTotalJobList ? 7 : 11;
                for (int index = 0; index < list.Count; index++)
                {
                    PdfHelper.PartSummary secondPartSummary = list[index];
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    Row row23 = new()
                    {
                        RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                        Spans = new ListValue<StringValue>
                        {
                            InnerText = "1:10"
                        },
                        Height = secondDoubleValue,
                        CustomHeight = true,
                        DyDescent = 0.25
                    };
                    Row row24 = row23;
                    row24.Append(CreateTextCell(excelCellCursor.Current(), 2, secondPartSummary.Page));
                    row24.Append(CreateStyledCell(excelCellCursor.NextColumn(), 8));
                    row24.Append(CreateTextCell(excelCellCursor.NextColumn(), 8, secondPartSummary.PartName));
                    row24.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, secondPartSummary.Rectangle));
                    row24.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, secondPartSummary.NetWeight.ToString("N3", CultureInfo.CurrentCulture)));
                    row24.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, ReportHelper.AppendTime(secondPartSummary.CuttingTime)));
                    row24.Append(CreateCell(excelCellCursor.NextColumn(), 2, CellValues.Number, secondPartSummary.Quantity.ToString(CultureInfo.CurrentCulture)));
                    row24.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, secondPartSummary.Perimeter.ToString("0.00", CultureInfo.CurrentCulture)));
                    row24.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, secondPartSummary.UserData));
                    row24.Append(CreateTextCell(excelCellCursor.NextColumn(), 2, secondPartSummary.UserData2));
                    excelImageAnchors.Add(new ExcelImageAnchor
                    {
                        ShapesImgFilePath = secondPartSummary.Picture,
                        Row = excelCellCursor.Row,
                        Column = 2,
                        MaxHeight = 25,
                        MaxWidth = 25,
                        OffsetX = 1,
                        OffsetY = 15
                    });
                    sheetData.Append(row24);
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    if (pdfExportSettings.ShowPartBarcodeCode && Utils.IsStringASCII(secondPartSummary.PartName))
                    {
                        Row row25 = new()
                        {
                            RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                            Spans = new ListValue<StringValue>
                            {
                                InnerText = "1:10"
                            },
                            Height = num,
                            CustomHeight = true,
                            DyDescent = 0.25
                        };
                        Row row26 = row25;
                        row26.Append(CreateStyledCell(excelCellCursor.Current(), 2));
                        row26.Append(CreateStyledCell(excelCellCursor.NextColumn(), 8));
                        row26.Append(CreateStyledCell(excelCellCursor.NextColumn(), 8));
                        row26.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        row26.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        row26.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        row26.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        row26.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        row26.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        row26.Append(CreateStyledCell(excelCellCursor.NextColumn(), 2));
                        texts.Add("E" + excelCellCursor.Row + ":H" + excelCellCursor.Row);
                        string item = System.IO.Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, Guid.NewGuid() + ".bmp");
                        BarcodeHelper.GenerateBarcode((secondPartSummary.PartName.Length > 15) ? secondPartSummary.PartName[..15] : secondPartSummary.PartName, item);
                        texts.Add("A" + (excelCellCursor.Row - 1) + ":A" + excelCellCursor.Row);
                        texts.Add("B" + (excelCellCursor.Row - 1) + ":B" + excelCellCursor.Row);
                        texts.Add("C" + (excelCellCursor.Row - 1) + ":C" + excelCellCursor.Row);
                        texts.Add("D" + (excelCellCursor.Row - 1) + ":D" + excelCellCursor.Row);
                        texts.Add("I" + (excelCellCursor.Row - 1) + ":I" + excelCellCursor.Row);
                        texts.Add("J" + (excelCellCursor.Row - 1) + ":J" + excelCellCursor.Row);
                        excelImageAnchors.Add(new ExcelImageAnchor
                        {
                            ShapesImgFilePath = item,
                            Row = excelCellCursor.Row,
                            Column = 6,
                            MaxHeight = maxHeight,
                            MaxWidth = 500,
                            OffsetX = 5,
                            OffsetY = 5
                        });
                        nestingReport.Content[0].BarcodeImgFilePaths.Add(item);
                        sheetData.Append(row26);
                    }
                    lastRow = pdfExportSettings.ShowPartBarcodeCode ? (lastRow - 4) : (lastRow - 1);
                    bool isLastPageFull = (!pdfExportSettings.ShowPartBarcodeCode || pdfExportSettings.ShowTotalJobList) ? (index == 2) : (index == 4);
                    if (list.Count >= partsPerPage && (pdfExportSettings.ShowPartBarcodeCode ? isLastPageFull : (index == partsPerPage - 1)))
                    {
                        if (pdfExportSettings.ShowPartBarcodeCode)
                        {
                            SkipRows(2);
                        }
                        if (pdfExportSettings.ShowPartBarcodeCode && !pdfExportSettings.ShowTotalJobList)
                        {
                            SkipRows(4);
                        }
                        AddNotes(sheetData);
                    }
                    else
                    {
                        if (list.Count >= partsPerPage || index != list.Count - 1)
                        {
                            continue;
                        }
                        lastRow--;
                        if (excelCellCursor.Row >= lastRow)
                        {
                            continue;
                        }
                        for (int rowNumber = excelCellCursor.Row; rowNumber <= lastRow; rowNumber++)
                        {
                            _ = excelCellCursor.NextRow(resetColumn: true);
                            if (excelCellCursor.Row == lastRow - 1)
                            {
                                AddNotes(sheetData);
                                break;
                            }
                        }
                    }
                }
                _ = excelCellCursor.NextRow(resetColumn: true);
            }
            if (!pdfExportSettings.ShowTotalJobList || pdfExportSettings.ShowTotalCutList)
            {
                return;
            }
            int currentRow = excelCellCursor.Row;
            while (true)
            {
                if (currentRow < 44)
                {
                    _ = excelCellCursor.NextRow(resetColumn: true);
                    if (currentRow == 41)
                    {
                        break;
                    }
                    currentRow++;
                    continue;
                }
                return;
            }
            AddNotes(sheetData);
        }

        private void AddNotes(SheetData sheetData)
        {
            _ = excelCellCursor.NextRow(resetColumn: true);
            string arg = GetText("PART_NOTE") + ":";
            string text = GetText("PAGE_NOTE");
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(excelCellCursor.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:10"
                },
                Height = doubleValue,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row otherRow = row;
            otherRow.Append(CreateTextCell(excelCellCursor.Current(), 15, $"{arg}{text}"));
            otherRow.Append(CreateTextCell(excelCellCursor.NextColumn(), 15, text));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            otherRow.Append(CreateStyledCell(excelCellCursor.NextColumn(), 3));
            texts.Add("A" + excelCellCursor.Row + ":J" + excelCellCursor.Row);
            sheetData.Append(otherRow);
        }

        private MergeCells CreateMergeCells()
        {
            MergeCells mergeCells = new()
            {
                Count = Convert.ToUInt32(texts.Count)
            };
            MergeCells otherMergeCells = mergeCells;
            for (int i = 0; i < texts.Count; i++)
            {
                otherMergeCells.Append(new MergeCell
                {
                    Reference = texts[i]
                });
            }
            return otherMergeCells;
        }

        private static PageMargins CreatePageMargins()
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

        private static PageSetup CreatePageSetup()
        {
            PageSetup pageSetup = new()
            {
                PaperSize = 9u,
                Orientation = OrientationValues.Portrait,
                Id = "rId1"
            };
            return pageSetup;
        }

        private static HeaderFooter CreateHeaderFooter(bool hasLogo)
        {
            HeaderFooter headerFooter = new();
            OddHeader oddHeader = new()
            {
                Text = (hasLogo ? "&L&G" : string.Empty) + "&R\n&\"Arial,Regular\"&8 " + DateTime.Now.ToString("dd MMMM yyyy '/' HH:mm", CultureInfo.CurrentUICulture.DateTimeFormat)
            };
            OddFooter oddFooter = new()
            {
                Text = "&R&\"Arial,Regular\"&8" + GetText("PAGE") + " : &P"
            };
            headerFooter.Append(oddHeader);
            headerFooter.Append(oddFooter);
            return headerFooter;
        }

        private static RowBreaks CreateRowBreaks(List<int> rememberedRows)
        {
            UInt32Value max = 16383u;
            uint num = Convert.ToUInt32(rememberedRows.Count);
            RowBreaks rowBreaks = new()
            {
                Count = num,
                ManualBreakCount = num
            };
            RowBreaks otherRowBreaks = rowBreaks;
            for (int i = 0; i < rememberedRows.Count; i++)
            {
                otherRowBreaks.Append(new DocumentFormat.OpenXml.Spreadsheet.Break
                {
                    Id = Convert.ToUInt32(rememberedRows[i]),
                    Max = max,
                    ManualPageBreak = true
                });
            }
            return otherRowBreaks;
        }

        private void AddImages(WorksheetPart worksheetPart)
        {
            for (int i = 0; i < excelImageAnchors.Count; i++)
            {
                ExcelImageAnchor @class = excelImageAnchors[i];
                AddImage(worksheetPart, @class.ShapesImgFilePath, @class.Column, @class.Row, @class.MaxWidth, @class.MaxHeight, @class.OffsetX, @class.OffsetY);
            }
        }

        private static LegacyDrawingHeaderFooter CreateLegacyDrawingReference()
        {
            LegacyDrawingHeaderFooter legacyDrawingHeaderFooter = new()
            {
                Id = "rId3"
            };
            return legacyDrawingHeaderFooter;
        }

        private static Cell CreateStyledCell(string cellReference, int styleIndex)
        {
            Cell cell = new()
            {
                CellReference = cellReference,
                StyleIndex = Convert.ToUInt32(styleIndex)
            };
            return cell;
        }

        private static Cell CreateTextCell(string cellReference, int styleIndex, string? text)
        {
            return CreateCell(cellReference, styleIndex, CellValues.String, text);
        }

        private static Cell CreateCell(string cellReference, int styleIndex, CellValues dataType, string? text)
        {
            Cell cell = new()
            {
                CellReference = cellReference,
                StyleIndex = Convert.ToUInt32(styleIndex),
                DataType = dataType,
                CellValue = new CellValue(text ?? string.Empty)
            };
            return cell;
        }

        private static void AddImage(WorksheetPart worksheetPart, string description, int column, int row, int maxWidth, int maxHeight, int offsetX, int offsetY)
        {
            DrawingsPart drawingsPart = worksheetPart.DrawingsPart ?? worksheetPart.AddNewPart<DrawingsPart>();
            Worksheet worksheet = worksheetPart.Worksheet ?? throw new InvalidDataException("Missing report worksheet.");
            if (!worksheet.ChildElements.OfType<Drawing>().Any())
            {
                worksheet.Append(new Drawing
                {
                    Id = worksheetPart.GetIdOfPart(drawingsPart)
                });
            }
            drawingsPart.WorksheetDrawing ??= new WorksheetDrawing();
            WorksheetDrawing worksheetDrawing = drawingsPart.WorksheetDrawing;
            ImagePart imagePart = drawingsPart.AddImagePart(GetImageType(description));
            using (FileStream sourceStream = new(description, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                imagePart.FeedData(sourceStream);
            }
            ExcelImageSize @class = new(description, maxWidth, maxHeight, offsetX, offsetY);
            int num = @class.Width;
            int cy = @class.Height;
            if (cy > @class.MaxHeight || num > @class.MaxWidth)
            {
                double val = num / (double)@class.MaxWidth;
                double otherVal = cy / (double)@class.MaxHeight;
                double scale = Math.Max(val, otherVal);
                num = (int)(num / scale);
                cy = (int)(cy / scale);
            }
            int otherOffsetX = @class.OffsetX;
            int otherOffsetY = @class.OffsetY;
            IEnumerable<DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties> source = worksheetDrawing.Descendants<DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties>();
            uint id = source.Select(properties => properties.Id?.Value ?? 0).DefaultIfEmpty().Max() + 1;
            OneCellAnchor oneCellAnchor = new(new DocumentFormat.OpenXml.Drawing.Spreadsheet.FromMarker
            {
                ColumnId = new ColumnId((column - 1).ToString(CultureInfo.CurrentCulture)),
                RowId = new RowId((row - 1).ToString(CultureInfo.CurrentCulture)),
                ColumnOffset = new ColumnOffset(otherOffsetX.ToString(CultureInfo.CurrentCulture)),
                RowOffset = new RowOffset(otherOffsetY.ToString(CultureInfo.CurrentCulture))
            }, new Extent
            {
                Cx = num,
                Cy = cy
            }, new DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture(new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualPictureProperties(new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties
            {
                Id = id,
                Name = "Picture " + id,
                Description = description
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
                Cy = cy
            }), new PresetGeometry
            {
                Preset = ShapeTypeValues.Rectangle
            })), new ClientData());
            worksheetDrawing.Append(oneCellAnchor);
        }

        private static PartTypeInfo GetImageType(string description)
        {
            return System.IO.Path.GetExtension(description).ToUpperInvariant() switch
            {
                ".BMP" => ImagePartType.Bmp,
                ".GIF" => ImagePartType.Gif,
                ".JPG" or ".JPEG" => ImagePartType.Jpeg,
                ".PNG" => ImagePartType.Png,
                _ => throw new InvalidDataException("Unsupported report image format."),
            };
        }

        private static string GetText(string key)
        {
            return Resources.GetString(key, CultureInfo.CurrentUICulture) ?? string.Empty;
        }

    }
}
