using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace SteelsCAM.CadCam
{
    public class ExcelStockSheetReportHelper
    {
        private Class2230 class2230_0;

        private DoubleValue doubleValue_0 = 24.0;

        private DoubleValue doubleValue_1 = 21.0;

        public bool CreateSheetPlan(string string_0, List<StockSheetInfo> list_0, Dictionary<string, string> dictionary_0)
        {
            SpreadsheetDocument spreadsheetDocument = null;
            class2230_0 = new Class2230(0, 0);
            try
            {
                spreadsheetDocument = SpreadsheetDocument.Create(string_0, SpreadsheetDocumentType.Workbook);
                WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                method_0(workbookPart);
                method_1(workbookPart);
                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId1");
                Worksheet worksheet = method_2();
                SheetData sheetData = new();
                worksheetPart.Worksheet = worksheet;
                method_3(list_0, sheetData, dictionary_0);
                worksheetPart.Worksheet.Append(sheetData);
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

        private void method_0(WorkbookPart workbookPart_0)
        {
            Workbook workbook = new();
            workbook.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            BookViews bookViews = new();
            WorkbookView workbookView = new();
            workbookView.XWindow = 240;
            workbookView.YWindow = 105;
            workbookView.WindowWidth = 14805u;
            workbookView.WindowHeight = 8010u;
            WorkbookView workbookView2 = workbookView;
            bookViews.Append(workbookView2);
            Sheets sheets = new();
            Sheet sheet = new();
            sheet.Name = "Sheet Stock";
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
            Stylesheet stylesheet = new();
            stylesheet.MCAttributes = new MarkupCompatibilityAttributes
            {
                Ignorable = "x14ac"
            };
            Stylesheet stylesheet2 = stylesheet;
            stylesheet2.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            stylesheet2.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
            Fonts fonts = new();
            fonts.Count = 3u;
            fonts.KnownFonts = true;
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
            Fills fills = new();
            fills.Count = 3u;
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
            PatternFill patternFill = new();
            patternFill.PatternType = PatternValues.Solid;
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
            PatternFill patternFill3 = new();
            patternFill3.PatternType = PatternValues.Solid;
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
            PatternFill patternFill5 = new();
            patternFill5.PatternType = PatternValues.Solid;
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
            Borders borders = new();
            borders.Count = 3u;
            Borders borders2 = borders;
            Border border = new();
            border.Append(new LeftBorder());
            border.Append(new RightBorder());
            border.Append(new TopBorder());
            border.Append(new BottomBorder());
            border.Append(new DiagonalBorder());
            LeftBorder leftBorder = new();
            leftBorder.Style = BorderStyleValues.Thin;
            LeftBorder leftBorder2 = leftBorder;
            RightBorder rightBorder = new();
            rightBorder.Style = BorderStyleValues.Thin;
            RightBorder rightBorder2 = rightBorder;
            TopBorder topBorder = new();
            topBorder.Style = BorderStyleValues.Thin;
            TopBorder topBorder2 = topBorder;
            BottomBorder bottomBorder = new();
            bottomBorder.Style = BorderStyleValues.Thin;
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
            LeftBorder leftBorder3 = new();
            leftBorder3.Style = BorderStyleValues.Thin;
            LeftBorder leftBorder4 = leftBorder3;
            TopBorder topBorder3 = new();
            topBorder3.Style = BorderStyleValues.Thin;
            TopBorder topBorder4 = topBorder3;
            BottomBorder bottomBorder3 = new();
            bottomBorder3.Style = BorderStyleValues.Thin;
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
            CellStyleFormats cellStyleFormats = new();
            cellStyleFormats.Count = 1u;
            CellStyleFormats cellStyleFormats2 = cellStyleFormats;
            cellStyleFormats2.Append(new CellFormat
            {
                NumberFormatId = 0u,
                FontId = 0u,
                FillId = 0u,
                BorderId = 0u
            });
            CellFormats cellFormats = new();
            cellFormats.Count = 3u;
            CellFormats cellFormats2 = cellFormats;
            CellFormat cellFormat = new();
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
            CellFormat cellFormat3 = new();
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
            CellStyles cellStyles = new();
            cellStyles.Count = 1u;
            CellStyles cellStyles2 = cellStyles;
            CellStyle cellStyle = new();
            cellStyle.Name = "Normal";
            cellStyle.FormatId = 0u;
            cellStyle.BuiltinId = 0u;
            CellStyle cellStyle2 = cellStyle;
            cellStyles2.Append(cellStyle2);
            DifferentialFormats differentialFormats = new();
            differentialFormats.Count = 0u;
            DifferentialFormats differentialFormats2 = differentialFormats;
            TableStyles tableStyles = new();
            tableStyles.Count = 0u;
            tableStyles.DefaultTableStyle = "TableStyleMedium2";
            tableStyles.DefaultPivotStyle = "PivotStyleMedium9";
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

        private Worksheet method_2()
        {
            Worksheet worksheet = new();
            worksheet.MCAttributes = new MarkupCompatibilityAttributes
            {
                Ignorable = "x14ac"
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
            Column column = new();
            column.Min = 1u;
            column.Max = 1u;
            column.Width = 5.0;
            column.CustomWidth = true;
            Column column2 = column;
            Column column3 = new();
            column3.Min = 2u;
            column3.Max = 2u;
            column3.Width = 17.28515625;
            column3.CustomWidth = true;
            Column column4 = column3;
            Column column5 = new();
            column5.Min = 3u;
            column5.Max = 3u;
            column5.Width = 17.28515625;
            column5.CustomWidth = true;
            Column column6 = column5;
            Column column7 = new();
            column7.Min = 4u;
            column7.Max = 4u;
            column7.Width = 17.28515625;
            column7.CustomWidth = true;
            Column column8 = column7;
            Column column9 = new();
            column9.Min = 5u;
            column9.Max = 5u;
            column9.Width = 12.0;
            column9.CustomWidth = true;
            Column column10 = column9;
            Column column11 = new();
            column11.Min = 6u;
            column11.Max = 6u;
            column11.Width = 11.5703125;
            column11.CustomWidth = true;
            Column column12 = column11;
            Column column13 = new();
            column13.Min = 7u;
            column13.Max = 7u;
            column13.Width = 11.0;
            column13.CustomWidth = true;
            Column column14 = column13;
            Column column15 = new();
            column15.Min = 8u;
            column15.Max = 8u;
            column15.Width = 10.28515625;
            column15.CustomWidth = true;
            Column column16 = column15;
            Column column17 = new();
            column17.Min = 9u;
            column17.Max = 9u;
            column17.Width = 13.28515625;
            column17.CustomWidth = true;
            Column column18 = column17;
            Column column19 = new();
            column19.Min = 10u;
            column19.Max = 10u;
            column19.Width = 9.140625;
            column19.CustomWidth = true;
            Column column20 = column19;
            Column column21 = new();
            column21.Min = 11u;
            column21.Max = 11u;
            column21.Width = 17.5703125;
            column21.CustomWidth = true;
            Column column22 = column21;
            Column column23 = new();
            column23.Min = 12u;
            column23.Max = 12u;
            column23.Width = 25.28515625;
            column23.CustomWidth = true;
            Column column24 = column23;
            Column column25 = new();
            column25.Min = 12u;
            column25.Max = 12u;
            column25.Width = 25.28515625;
            column25.CustomWidth = true;
            Column column26 = column25;
            Column column27 = new();
            column27.Min = 13u;
            column27.Max = 13u;
            column27.Width = 12.0;
            column27.CustomWidth = true;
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

        private void method_3(List<StockSheetInfo> list_0, SheetData sheetData_0, Dictionary<string, string> dictionary_0)
        {
            class2230_0.method_1(bool_0: true);
            class2230_0.method_1(bool_0: true);
            Row row = new();
            row.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
            row.Spans = new ListValue<StringValue>
            {
                InnerText = "1:12"
            };
            row.Height = doubleValue_0;
            row.CustomHeight = true;
            row.DyDescent = 0.25;
            Row row2 = row;
            row2.Append(method_5(class2230_0.method_0(), 1, "#"));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["Code"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["Machine"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["Material"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["Thickness"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["Length"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["Width"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["Quantity"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["TotalWeight"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["UnitPrice"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["TotalPrice"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["Date"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["UserNote"]));
            row2.Append(method_5(class2230_0.method_3(), 1, dictionary_0["Block"]));
            sheetData_0.Append(row2);
            for (int i = 0; i < list_0.Count; i++)
            {
                class2230_0.method_1(bool_0: true);
                Row row3 = new();
                row3.RowIndex = Convert.ToUInt32(class2230_0.Int32_0);
                row3.Spans = new ListValue<StringValue>
                {
                    InnerText = "1:12"
                };
                row3.Height = doubleValue_1;
                row3.CustomHeight = true;
                row3.DyDescent = 0.25;
                Row row4 = row3;
                row4.Append(method_6(class2230_0.method_0(), 2, CellValues.Number, (i + 1).ToString()));
                row4.Append(method_5(class2230_0.method_3(), 2, list_0[i].Code));
                row4.Append(method_5(class2230_0.method_3(), 2, list_0[i].MachineName));
                row4.Append(method_5(class2230_0.method_3(), 2, list_0[i].MaterialName));
                row4.Append(method_6(class2230_0.method_3(), 2, CellValues.Number, list_0[i].MaterialThickness.ToString()));
                row4.Append(method_6(class2230_0.method_3(), 2, CellValues.Number, Math.Round(list_0[i].Width, 4).ToString()));
                row4.Append(method_6(class2230_0.method_3(), 2, CellValues.Number, Math.Round(list_0[i].Height, 4).ToString()));
                row4.Append(method_6(class2230_0.method_3(), 2, CellValues.Number, list_0[i].Quantity.ToString()));
                row4.Append(method_6(class2230_0.method_3(), 2, CellValues.Number, Math.Round(list_0[i].Weight, 4).ToString()));
                row4.Append(method_6(class2230_0.method_3(), 2, CellValues.Number, Math.Round(list_0[i].Cost, 4).ToString()));
                row4.Append(method_6(class2230_0.method_3(), 2, CellValues.Number, Math.Round(list_0[i].TotalCost, 4).ToString()));
                row4.Append(method_5(class2230_0.method_3(), 2, list_0[i].Date.ToString()));
                row4.Append(method_5(class2230_0.method_3(), 2, string.IsNullOrEmpty(list_0[i].UserData) ? string.Empty : list_0[i].UserData.ToString()));
                row4.Append(method_5(class2230_0.method_3(), 2, list_0[i].IsBlocked ? "Yes" : "No"));
                sheetData_0.Append(row4);
            }
        }

        private Cell method_5(string string_0, int int_0, string string_1)
        {
            return method_6(string_0, int_0, CellValues.String, string_1);
        }

        private Cell method_6(string string_0, int int_0, CellValues cellValues_0, string string_1)
        {
            Cell cell = new();
            cell.CellReference = string_0;
            cell.StyleIndex = Convert.ToUInt32(int_0);
            cell.DataType = cellValues_0;
            cell.CellValue = new CellValue(string_1);
            return cell;
        }
    }
}
