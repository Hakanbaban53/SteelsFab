using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using WorkbookSheets = DocumentFormat.OpenXml.Spreadsheet.Sheets;
using SteelsFab.Data.Storage;

namespace SteelsFab.CadCam.CAM.Reports
{
    internal sealed class ExcelStockSheetReportHelper
    {
        private ExcelCellCursor class2230_0 = new(0, 0);

        private readonly DoubleValue doubleValue_0 = 24.0;

        private readonly DoubleValue doubleValue_1 = 21.0;

        internal bool CreateSheetPlan(string path, IReadOnlyList<StockSheetInfo> entries,
            IReadOnlyDictionary<string, string> headers)
        {
            class2230_0 = new ExcelCellCursor(0, 0);
            try
            {
                AtomicUserFile.Replace(path, FileAccess.ReadWrite, output =>
                {
                    using SpreadsheetDocument document = SpreadsheetDocument.Create(output, SpreadsheetDocumentType.Workbook);
                    WorkbookPart workbookPart = document.AddWorkbookPart();
                    Workbook workbook = Method0(workbookPart);
                    AddStyles(workbookPart);
                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
                    Worksheet worksheet = Method2();
                    SheetData sheetData = new();
                    worksheetPart.Worksheet = worksheet;
                    Method3(entries, sheetData, headers);
                    worksheet.Append(sheetData);
                    workbook.Save();
                });
                return true;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException
                or InvalidOperationException or KeyNotFoundException or OpenXmlPackageException or NotSupportedException)
            {
                ExceptionHelper.LogError(error);
                return false;
            }
        }

        private static Workbook Method0(WorkbookPart workbookPart)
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
            WorkbookSheets sheets = new();
            Sheet sheet = new()
            {
                Name = "Sheet Stock",
                SheetId = 1u,
                Id = "rId1"
            };
            Sheet sheet2 = sheet;
            sheets.Append(sheet2);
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
            Stylesheet stylesheet2 = stylesheet;
            stylesheet2.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            stylesheet2.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
            Fonts fonts = new()
            {
                Count = 3u,
                KnownFonts = true
            };
            Fonts fonts2 = fonts;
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
            font.Append(new FontScheme
            {
                Val = FontSchemeValues.Minor
            });
            Font font2 = new();
            font2.Append(new Bold());
            font2.Append(new FontSize
            {
                Val = 9.0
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
                Val = 9.0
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
                Count = 3u
            };
            Fills fills2 = fills;
            Fill fill = new();
            fill.Append(new PatternFill
            {
                PatternType = PatternValues.None
            });
            Fill fill2 = new();
            fill2.Append(new PatternFill
            {
                PatternType = PatternValues.Gray125
            });
            Fill fill3 = new();
            PatternFill patternFill = new()
            {
                PatternType = PatternValues.Solid
            };
            PatternFill patternFill2 = patternFill;
            patternFill2.Append(new ForegroundColor
            {
                Rgb = "FFD9D9D9"
            });
            patternFill2.Append(new BackgroundColor
            {
                Indexed = 64u
            });
            fill3.Append(patternFill2);
            Fill fill4 = new();
            PatternFill patternFill3 = new()
            {
                PatternType = PatternValues.Solid
            };
            PatternFill patternFill4 = patternFill3;
            patternFill4.Append(new ForegroundColor
            {
                Rgb = "FFC0C0C0"
            });
            patternFill4.Append(new BackgroundColor
            {
                Indexed = 64u
            });
            fill4.Append(patternFill4);
            Fill fill5 = new();
            PatternFill patternFill5 = new()
            {
                PatternType = PatternValues.Solid
            };
            PatternFill patternFill6 = patternFill5;
            patternFill6.Append(new ForegroundColor
            {
                Rgb = "FFA6A6A6"
            });
            patternFill6.Append(new BackgroundColor
            {
                Indexed = 64u
            });
            fill5.Append(patternFill6);
            fills2.Append(fill);
            fills2.Append(fill2);
            fills2.Append(fill3);
            fills2.Append(fill4);
            fills2.Append(fill5);
            Borders borders = new()
            {
                Count = 3u
            };
            Borders borders2 = borders;
            Border border = new();
            border.Append(new LeftBorder());
            border.Append(new RightBorder());
            border.Append(new TopBorder());
            border.Append(new BottomBorder());
            border.Append(new DiagonalBorder());
            LeftBorder leftBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            LeftBorder leftBorder2 = leftBorder;
            RightBorder rightBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            RightBorder rightBorder2 = rightBorder;
            TopBorder topBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            TopBorder topBorder2 = topBorder;
            BottomBorder bottomBorder = new()
            {
                Style = BorderStyleValues.Thin
            };
            BottomBorder bottomBorder2 = bottomBorder;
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
            LeftBorder leftBorder3 = new()
            {
                Style = BorderStyleValues.Thin
            };
            LeftBorder leftBorder4 = leftBorder3;
            TopBorder topBorder3 = new()
            {
                Style = BorderStyleValues.Thin
            };
            TopBorder topBorder4 = topBorder3;
            BottomBorder bottomBorder3 = new()
            {
                Style = BorderStyleValues.Thin
            };
            BottomBorder bottomBorder4 = bottomBorder3;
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
            border3.Append(new LeftBorder());
            border3.Append(new RightBorder());
            border3.Append(topBorder4);
            border3.Append(bottomBorder4);
            border3.Append(new DiagonalBorder());
            borders2.Append(border);
            borders2.Append(border2);
            borders2.Append(border3);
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
                Count = 3u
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

        private static Worksheet Method2()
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
                View = SheetViewValues.Normal,
                ZoomScaleNormal = 100u,
                WorkbookViewId = 0u
            });
            Columns columns = new();
            Column column = new()
            {
                Min = 1u,
                Max = 1u,
                Width = 5.0,
                CustomWidth = true
            };
            Column column2 = column;
            Column column3 = new()
            {
                Min = 2u,
                Max = 2u,
                Width = 17.28515625,
                CustomWidth = true
            };
            Column column4 = column3;
            Column column5 = new()
            {
                Min = 3u,
                Max = 3u,
                Width = 17.28515625,
                CustomWidth = true
            };
            Column column6 = column5;
            Column column7 = new()
            {
                Min = 4u,
                Max = 4u,
                Width = 17.28515625,
                CustomWidth = true
            };
            Column column8 = column7;
            Column column9 = new()
            {
                Min = 5u,
                Max = 5u,
                Width = 12.0,
                CustomWidth = true
            };
            Column column10 = column9;
            Column column11 = new()
            {
                Min = 6u,
                Max = 6u,
                Width = 11.5703125,
                CustomWidth = true
            };
            Column column12 = column11;
            Column column13 = new()
            {
                Min = 7u,
                Max = 7u,
                Width = 11.0,
                CustomWidth = true
            };
            Column column14 = column13;
            Column column15 = new()
            {
                Min = 8u,
                Max = 8u,
                Width = 10.28515625,
                CustomWidth = true
            };
            Column column16 = column15;
            Column column17 = new()
            {
                Min = 9u,
                Max = 9u,
                Width = 13.28515625,
                CustomWidth = true
            };
            Column column18 = column17;
            Column column19 = new()
            {
                Min = 10u,
                Max = 10u,
                Width = 9.140625,
                CustomWidth = true
            };
            Column column20 = column19;
            Column column21 = new()
            {
                Min = 11u,
                Max = 11u,
                Width = 17.5703125,
                CustomWidth = true
            };
            Column column22 = column21;
            Column column23 = new()
            {
                Min = 12u,
                Max = 12u,
                Width = 25.28515625,
                CustomWidth = true
            };
            Column column24 = column23;
            Column column25 = new()
            {
                Min = 12u,
                Max = 12u,
                Width = 25.28515625,
                CustomWidth = true
            };
            Column column26 = column25;
            Column column27 = new()
            {
                Min = 13u,
                Max = 13u,
                Width = 12.0,
                CustomWidth = true
            };
            Column column28 = column27;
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
            columns.Append(column22);
            columns.Append(column24);
            columns.Append(column26);
            columns.Append(column28);
            worksheet2.Append(new SheetDimension
            {
                Reference = "A1:N1"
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

        private void Method3(IReadOnlyList<StockSheetInfo> stockSheetInfos, SheetData sheetData, IReadOnlyDictionary<string, string> dictionary_0)
        {
            _ = class2230_0.NextRow(resetColumn: true);
            _ = class2230_0.NextRow(resetColumn: true);
            Row row = new()
            {
                RowIndex = Convert.ToUInt32(class2230_0.Row),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:12"
                },
                Height = doubleValue_0,
                CustomHeight = true,
                DyDescent = 0.25
            };
            Row row2 = row;
            row2.Append(Method5(class2230_0.Current(), 1, "#"));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["Code"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["Machine"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["Material"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["Thickness"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["Length"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["Width"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["Quantity"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["TotalWeight"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["UnitPrice"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["TotalPrice"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["Date"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["UserNote"]));
            row2.Append(Method5(class2230_0.NextColumn(), 1, dictionary_0["Block"]));
            sheetData.Append(row2);
            for (int i = 0; i < stockSheetInfos.Count; i++)
            {
                _ = class2230_0.NextRow(resetColumn: true);
                Row row3 = new()
                {
                    RowIndex = Convert.ToUInt32(class2230_0.Row),
                    Spans = new ListValue<StringValue>
                    {
                        InnerText = "1:12"
                    },
                    Height = doubleValue_1,
                    CustomHeight = true,
                    DyDescent = 0.25
                };
                Row row4 = row3;
                row4.Append(Method6(class2230_0.Current(), 2, CellValues.Number, (i + 1).ToString(CultureInfo.InvariantCulture)));
                row4.Append(Method5(class2230_0.NextColumn(), 2, stockSheetInfos[i].Code));
                row4.Append(Method5(class2230_0.NextColumn(), 2, stockSheetInfos[i].MachineName));
                row4.Append(Method5(class2230_0.NextColumn(), 2, stockSheetInfos[i].MaterialName));
                row4.Append(Method6(class2230_0.NextColumn(), 2, CellValues.Number, stockSheetInfos[i].MaterialThickness.ToString(CultureInfo.InvariantCulture)));
                row4.Append(Method6(class2230_0.NextColumn(), 2, CellValues.Number, Math.Round(stockSheetInfos[i].Width, 4).ToString(CultureInfo.InvariantCulture)));
                row4.Append(Method6(class2230_0.NextColumn(), 2, CellValues.Number, Math.Round(stockSheetInfos[i].Height, 4).ToString(CultureInfo.InvariantCulture)));
                row4.Append(Method6(class2230_0.NextColumn(), 2, CellValues.Number, stockSheetInfos[i].Quantity.ToString(CultureInfo.InvariantCulture)));
                row4.Append(Method6(class2230_0.NextColumn(), 2, CellValues.Number, Math.Round(stockSheetInfos[i].Weight, 4).ToString(CultureInfo.InvariantCulture)));
                row4.Append(Method6(class2230_0.NextColumn(), 2, CellValues.Number, Math.Round(stockSheetInfos[i].Cost, 4).ToString(CultureInfo.InvariantCulture)));
                row4.Append(Method6(class2230_0.NextColumn(), 2, CellValues.Number, Math.Round(stockSheetInfos[i].TotalCost, 4).ToString(CultureInfo.InvariantCulture)));
                row4.Append(Method5(class2230_0.NextColumn(), 2, stockSheetInfos[i].Date.ToString(CultureInfo.CurrentCulture)));
                row4.Append(Method5(class2230_0.NextColumn(), 2, stockSheetInfos[i].UserData));
                row4.Append(Method5(class2230_0.NextColumn(), 2, stockSheetInfos[i].IsBlocked ? "Yes" : "No"));
                sheetData.Append(row4);
            }
        }

        private static Cell Method5(string string_0, int int_0, string? string_1)
        {
            return Method6(string_0, int_0, CellValues.String, string_1);
        }

        private static Cell Method6(string cellReference, int int_0, CellValues dataType, string? string_1)
        {
            Cell cell = new()
            {
                CellReference = cellReference,
                StyleIndex = Convert.ToUInt32(int_0),
                DataType = dataType,
                CellValue = new CellValue(string_1 ?? string.Empty)
            };
            return cell;
        }
    }
}
