using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using WorkbookSheets = DocumentFormat.OpenXml.Spreadsheet.Sheets;
using SteelsFab.Data.Storage;

namespace SteelsFab.CadCam.CAM.Reports
{
    internal static class ExcelStockSheetReportHelper
    {
        private const int HeaderStyle = 1;

        private const int ValueStyle = 2;

        private static readonly string[] HeaderKeys =
            ["Code", "Machine", "Material", "Thickness", "Length", "Width", "Quantity", "TotalWeight", "UnitPrice", "TotalPrice", "Date", "UserNote", "Block"];

        // Column 12 is listed twice; kept so the written file does not change.
        private static readonly (uint Column, double Width)[] ColumnWidths =
        [
            (1, 5.0), (2, 17.28515625), (3, 17.28515625), (4, 17.28515625), (5, 12.0), (6, 11.5703125), (7, 11.0), (8, 10.28515625),
            (9, 13.28515625), (10, 9.140625), (11, 17.5703125), (12, 25.28515625), (12, 25.28515625), (13, 12.0),
        ];

        internal static bool CreateSheetPlan(string path, IReadOnlyList<StockSheetInfo> entries,
            IReadOnlyDictionary<string, string> headers)
        {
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
                    SheetData sheetData = new();
                    worksheetPart.Worksheet = worksheet;
                    AddRows(entries, sheetData, headers);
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

        private static Workbook CreateWorkbook(WorkbookPart workbookPart)
        {
            Workbook workbook = new();
            workbook.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            workbook.Append(new BookViews(new WorkbookView
            {
                XWindow = 240,
                YWindow = 105,
                WindowWidth = 14805u,
                WindowHeight = 8010u
            }));
            workbook.Append(new WorkbookSheets(new Sheet
            {
                Name = "Sheet Stock",
                SheetId = 1u,
                Id = "rId1"
            }));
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
            stylesheet.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            stylesheet.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
            stylesheet.Append(new Fonts(
                new Font(new FontSize { Val = 11.0 }, new Color { Theme = 1u }, new FontName { Val = "Calibri" },
                    new FontFamilyNumbering { Val = 2 }, new FontScheme { Val = FontSchemeValues.Minor }),
                new Font(new Bold(), new FontSize { Val = 9.0 }, new Color { Theme = 1u }, new FontName { Val = "Arial" },
                    new FontFamilyNumbering { Val = 2 }),
                new Font(new FontSize { Val = 9.0 }, new Color { Theme = 1u }, new FontName { Val = "Arial" },
                    new FontFamilyNumbering { Val = 2 }))
            {
                Count = 3u,
                KnownFonts = true
            });
            stylesheet.Append(new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
                SolidFill("FFD9D9D9"),
                SolidFill("FFC0C0C0"),
                SolidFill("FFA6A6A6"))
            {
                Count = 3u
            });
            stylesheet.Append(new Borders(
                new Border(new LeftBorder(), new RightBorder(), new TopBorder(), new BottomBorder(), new DiagonalBorder()),
                new Border(Thin<LeftBorder>(), Thin<RightBorder>(), Thin<TopBorder>(), Thin<BottomBorder>(), new DiagonalBorder()),
                new Border(new LeftBorder(), new RightBorder(), Thin<TopBorder>(), Thin<BottomBorder>(), new DiagonalBorder()))
            {
                Count = 3u
            });
            stylesheet.Append(new CellStyleFormats(new CellFormat
            {
                NumberFormatId = 0u,
                FontId = 0u,
                FillId = 0u,
                BorderId = 0u
            })
            {
                Count = 1u
            });
            CellFormat header = CenteredFormat(fontId: 1u, fillId: 2u);
            header.ApplyFill = true;
            stylesheet.Append(new CellFormats(
                new CellFormat
                {
                    NumberFormatId = 0u,
                    FontId = 0u,
                    FillId = 0u,
                    BorderId = 0u,
                    FormatId = 0u
                },
                header,
                CenteredFormat(fontId: 2u, fillId: 0u))
            {
                Count = 3u
            });
            stylesheet.Append(new CellStyles(new CellStyle
            {
                Name = "Normal",
                FormatId = 0u,
                BuiltinId = 0u
            })
            {
                Count = 1u
            });
            stylesheet.Append(new DifferentialFormats { Count = 0u });
            stylesheet.Append(new TableStyles
            {
                Count = 0u,
                DefaultTableStyle = "TableStyleMedium2",
                DefaultPivotStyle = "PivotStyleMedium9"
            });
            stylesheet.Append(new Colors(new MruColors(
                new Color { Rgb = "FFD9D9D9" },
                new Color { Rgb = "FFA6A6A6" },
                new Color { Rgb = "FFC0C0C0" },
                new Color { Rgb = "FFDEDEDE" })));
            stylesheet.Append(new StylesheetExtensionList());
            workbookStylesPart.Stylesheet = stylesheet;
        }

        private static Fill SolidFill(string rgb)
        {
            return new Fill(new PatternFill(new ForegroundColor { Rgb = rgb }, new BackgroundColor { Indexed = 64u })
            {
                PatternType = PatternValues.Solid
            });
        }

        private static T Thin<T>()
            where T : BorderPropertiesType, new()
        {
            T border = new()
            {
                Style = BorderStyleValues.Thin
            };
            border.Append(new Color { Auto = true });
            return border;
        }

        private static CellFormat CenteredFormat(uint fontId, uint fillId)
        {
            return new CellFormat(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            })
            {
                NumberFormatId = 0u,
                FontId = fontId,
                FillId = fillId,
                BorderId = 1u,
                FormatId = 0u,
                ApplyFont = true,
                ApplyBorder = true,
                ApplyAlignment = true
            };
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
            worksheet.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            worksheet.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            worksheet.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
            worksheet.Append(new SheetDimension
            {
                Reference = "A1:N1"
            });
            worksheet.Append(new SheetViews(new SheetView
            {
                TabSelected = true,
                View = SheetViewValues.Normal,
                ZoomScaleNormal = 100u,
                WorkbookViewId = 0u
            }));
            worksheet.Append(new SheetFormatProperties
            {
                DefaultRowHeight = 15.0,
                DyDescent = 0.25
            });
            worksheet.Append(new Columns(ColumnWidths.Select(column => new Column
            {
                Min = column.Column,
                Max = column.Column,
                Width = column.Width,
                CustomWidth = true
            })));
            return worksheet;
        }

        private static void AddRows(IReadOnlyList<StockSheetInfo> entries, SheetData sheetData, IReadOnlyDictionary<string, string> headers)
        {
            ExcelCellCursor cursor = new(0, 0);
            _ = cursor.NextRow(resetColumn: true);
            _ = cursor.NextRow(resetColumn: true);
            Row headerRow = CreateRow(cursor.Row, 24.0);
            headerRow.Append(TextCell(cursor.Current(), HeaderStyle, "#"));
            foreach (string key in HeaderKeys)
            {
                headerRow.Append(TextCell(cursor.NextColumn(), HeaderStyle, headers[key]));
            }
            sheetData.Append(headerRow);
            for (int i = 0; i < entries.Count; i++)
            {
                StockSheetInfo entry = entries[i];
                _ = cursor.NextRow(resetColumn: true);
                Row row = CreateRow(cursor.Row, 21.0);
                row.Append(NumberCell(cursor.Current(), i + 1));
                row.Append(TextCell(cursor.NextColumn(), ValueStyle, entry.Code));
                row.Append(TextCell(cursor.NextColumn(), ValueStyle, entry.MachineName));
                row.Append(TextCell(cursor.NextColumn(), ValueStyle, entry.MaterialName));
                row.Append(NumberCell(cursor.NextColumn(), entry.MaterialThickness));
                row.Append(NumberCell(cursor.NextColumn(), Math.Round(entry.Width, 4)));
                row.Append(NumberCell(cursor.NextColumn(), Math.Round(entry.Height, 4)));
                row.Append(NumberCell(cursor.NextColumn(), entry.Quantity));
                row.Append(NumberCell(cursor.NextColumn(), Math.Round(entry.Weight, 4)));
                row.Append(NumberCell(cursor.NextColumn(), Math.Round(entry.Cost, 4)));
                row.Append(NumberCell(cursor.NextColumn(), Math.Round(entry.TotalCost, 4)));
                row.Append(TextCell(cursor.NextColumn(), ValueStyle, entry.Date.ToString(CultureInfo.CurrentCulture)));
                row.Append(TextCell(cursor.NextColumn(), ValueStyle, entry.UserData));
                row.Append(TextCell(cursor.NextColumn(), ValueStyle, entry.IsBlocked ? "Yes" : "No"));
                sheetData.Append(row);
            }
        }

        private static Row CreateRow(int rowIndex, double height)
        {
            return new Row
            {
                RowIndex = Convert.ToUInt32(rowIndex),
                Spans = new ListValue<StringValue>
                {
                    InnerText = "1:12"
                },
                Height = height,
                CustomHeight = true,
                DyDescent = 0.25
            };
        }

        private static Cell TextCell(string cellReference, int styleIndex, string? value)
        {
            return CreateCell(cellReference, styleIndex, CellValues.String, value);
        }

        private static Cell NumberCell(string cellReference, IFormattable value)
        {
            return CreateCell(cellReference, ValueStyle, CellValues.Number, value.ToString(null, CultureInfo.InvariantCulture));
        }

        private static Cell CreateCell(string cellReference, int styleIndex, CellValues dataType, string? value)
        {
            return new Cell
            {
                CellReference = cellReference,
                StyleIndex = Convert.ToUInt32(styleIndex),
                DataType = dataType,
                CellValue = new CellValue(value ?? string.Empty)
            };
        }
    }
}
