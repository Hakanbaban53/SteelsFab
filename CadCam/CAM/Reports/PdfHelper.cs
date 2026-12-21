using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CommonResources;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
using SteelsCAM.Data;
using Avalonia.Media.Imaging;

namespace SteelsCAM.CadCam
{
    public static class PdfHelper
    {
        static PdfHelper()
        {
            GlobalFontSettings.FontResolver = new global::SteelsCAM.CadCam.CAM.Reports.PdfReportFontResolver();
        }

        private static string GetReportLogo(string path)
        {
            if (!string.Equals(Path.GetExtension(path), ".gif", StringComparison.OrdinalIgnoreCase))
            {
                return path;
            }
            try
            {
                using Bitmap bitmap = new(path);
                using MemoryStream png = new();
                bitmap.Save(png, PngBitmapEncoderOptions.Default);
                return "base64:" + Convert.ToBase64String(png.ToArray());
            }
            catch (Exception exception)
            {
                ExceptionHelper.LogError(exception);
                return path;
            }
        }

        public class PartSummary
        {
            [field: CompilerGenerated]
            public string Page
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public string Picture
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public string PartName
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public string Rectangle
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public int Quantity
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double NetWeight
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public TimeSpan CuttingTime
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Perimeter
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public string UserData
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public string UserData2
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public CommonEnums.eMeasurementUnit MeasurementUnit
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        public class NestedSheetSummary
        {
            [field: CompilerGenerated]
            public int TotalSheetsPiericing
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double TotalReusableSheetsWeight
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double TotalWasteSheetsWeight
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double TotalSheetsWeight
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public TimeSpan TotalPiercingTime
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public TimeSpan TotalLeadInOutTime
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public TimeSpan TotalRapidTraverseTime
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double TotalCuttingPathLength
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public TimeSpan TotalExraCuttingLoopTime
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public TimeSpan TotalExraCuttingMicroJointTime
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public TimeSpan TotalExraCuttingCommonLinesTime
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public TimeSpan TotalExraCuttingMarkingTime
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public TimeSpan TotalPartCuttingTime
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public TimeSpan TotalCuttingTime
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public int TotalUsedSheets
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double TotalPartsWeight
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double TotalMarkingCuttingLength
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private const string string_3 = "dd MMMM yyyy '/' HH:mm";
        private const float float_0 = 0.3f;

        private static Color color_0 = new(217, 217, 217);

        private static Color color_1 = new(166, 166, 166);

        private static Color color_2 = new(192, 192, 192);

        private static readonly ResourceManager resourceManager_0 = CustomResourceManager.PDFResourceManager();

        public static bool SavePdfSheetBySheet(string string5, NestingReport nestingReport0, PdfExportSettings pdfExportSettings0, bool bool0, Func<int, string> func3)
        {
            ArgumentNullException.ThrowIfNull(nestingReport0);
            if (nestingReport0.Content.IsNullOrEmpty())
            {
                return false;
            }
            try
            {
                string? directoryName = Path.GetDirectoryName(string5);
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string5);
                int num = nestingReport0.Content.Select(nestingReportSheet_0 => nestingReportSheet_0.EssiFileName).Distinct().Count();
                bool flag = num == 1;
                for (int num2 = 0; num2 < nestingReport0.Content.Count; num2++)
                {
                    Document document = new();
                    Section section_ = document.AddSection();
                    NestingReportHeader nestingReportHeader = nestingReport0.Headers[num2];
                    NestingReportSheet nestingReportSheet = nestingReport0.Content[num2];
                    nestingReportHeader.FileName = nestingReportSheet.EssiFileName;
                    string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(nestingReportHeader.FileName);
                    string empty = string.Empty;
                    if (flag)
                    {
                        if (func3 == null)
                        {
                            string text = $"{GenerateFileNameOnly(pdfExportSettings0, fileNameWithoutExtension2, num2, bool0)}.pdf";
                            empty = Path.Combine(directoryName, text);
                            nestingReportHeader.FileName = text;
                        }
                        else
                        {
                            empty = (num2 != 0) ? func3(num2) : string5;
                            if (string.IsNullOrEmpty(empty))
                            {
                                continue;
                            }
                            nestingReportHeader.FileName = Path.GetFileName(empty);
                        }
                    }
                    else
                    {
                        if (fileNameWithoutExtension2.IsNullOrEmpty())
                        {
                            continue;
                        }
                        empty = Path.Combine(directoryName, fileNameWithoutExtension2 + ".pdf");
                    }
                    Smethod2(nestingReportHeader, nestingReportSheet, section_);
                    smethod_6(nestingReportSheet, pdfExportSettings0, section_);
                    Smethod1(section_);
                    Smethod11(!pdfExportSettings0.SavePdfSeparately, section_);
                    PdfDocumentRenderer pdfDocumentRenderer = new()
                    {
                        Document = document
                    };
                    PdfDocumentRenderer pdfDocumentRenderer2 = pdfDocumentRenderer;
                    pdfDocumentRenderer2.RenderDocument();
                    pdfDocumentRenderer2.PdfDocument.Save(empty);
                }
                if (pdfExportSettings0.ShowTotalCutList || pdfExportSettings0.ShowTotalJobList)
                {
                    Document document2 = new();
                    Smethod10(nestingReport0, nestingReport0.Headers.First().LogoPath, document2, pdfExportSettings0);
                    PdfDocumentRenderer pdfDocumentRenderer3 = new()
                    {
                        Document = document2
                    };
                    PdfDocumentRenderer pdfDocumentRenderer4 = pdfDocumentRenderer3;
                    pdfDocumentRenderer4.RenderDocument();
                    string path = Path.Combine(directoryName, $"{fileNameWithoutExtension}{pdfExportSettings0.SymbolBetweenFileNameAndNumber}JobSummary.pdf");
                    pdfDocumentRenderer4.PdfDocument.Save(path);
                }
                if (HasAnyBevelPartInformation(nestingReport0))
                {
                    Document document3 = new();
                    smethod_9(nestingReport0, nestingReport0.Headers.First().LogoPath, document3, pdfExportSettings0);
                    PdfDocumentRenderer pdfDocumentRenderer5 = new()
                    {
                        Document = document3
                    };
                    PdfDocumentRenderer pdfDocumentRenderer6 = pdfDocumentRenderer5;
                    pdfDocumentRenderer6.RenderDocument();
                    string path2 = Path.Combine(directoryName, $"{fileNameWithoutExtension}{pdfExportSettings0.SymbolBetweenFileNameAndNumber}BevelSummary.pdf");
                    pdfDocumentRenderer6.PdfDocument.Save(path2);
                }
                try
                {
                    for (int num3 = 0; num3 < nestingReport0.Content.Count; num3++)
                    {
                        File.Delete(nestingReport0.Content[num3].Nesting);
                        nestingReport0.Content.ForEach(nestingReportSheet_0 =>
                        {
                            nestingReportSheet_0.ShapesImgFilePaths.ForEach(File.Delete);
                        });
                        Utils.DeleteFiles(nestingReport0.Content[num3].BarcodeImgFilePaths);
                        nestingReport0.Content[num3].BarcodeImgFilePaths = null;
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
            return true;
        }

        public static string GenerateFileNameOnly(PdfExportSettings pdfExportSettings0, string string5, int int1, bool bool0)
        {
            if (bool0 && (int1 != 0 || !pdfExportSettings0.IsExcludeFirstFileFromCounting))
            {
                int num = pdfExportSettings0.FileCounterV7 + int1;
                return string5 + pdfExportSettings0.SymbolBetweenFileNameAndNumber + num;
            }
            return string5;
        }

        public static bool CreateSheetPlan(string string5, NestingReport nestingReport0, PdfExportSettings pdfExportSettings0)
        {
            ArgumentNullException.ThrowIfNull(nestingReport0);
            if (nestingReport0.Content.IsNullOrEmpty())
            {
                return false;
            }
            try
            {
                Document document = new();
                if (pdfExportSettings0.ShowTotalCutList || pdfExportSettings0.ShowTotalJobList)
                {
                    Smethod10(nestingReport0, nestingReport0.Headers.IsNullOrEmpty() ? string.Empty : nestingReport0.Headers.First().LogoPath, document, pdfExportSettings0);
                }
                for (int i = 0; i < nestingReport0.Content.Count; i++)
                {
                    Section section = document.AddSection();
                    nestingReport0.Headers[i].FileName = nestingReport0.Content[i].EssiFileName;
                    Smethod1(section);
                    Smethod2(nestingReport0.Headers[i], nestingReport0.Content[i], section);
                    smethod_6(nestingReport0.Content[i], pdfExportSettings0, section);
                    if (i == 0 && !pdfExportSettings0.ShowTotalCutList && !pdfExportSettings0.ShowTotalJobList)
                    {
                        Smethod11(pdfExportSettings0.SavePdfSeparately, section);
                        continue;
                    }
                    section.PageSetup.DifferentFirstPageHeaderFooter = false;
                    Smethod13(section);
                }
                smethod_9(nestingReport0, nestingReport0.Headers.First().LogoPath, document, pdfExportSettings0);
                PdfDocumentRenderer pdfDocumentRenderer = new()
                {
                    Document = document
                };
                PdfDocumentRenderer pdfDocumentRenderer2 = pdfDocumentRenderer;
                pdfDocumentRenderer2.RenderDocument();
                pdfDocumentRenderer2.PdfDocument.Save(string5);
                try
                {
                    for (int j = 0; j < nestingReport0.Content.Count; j++)
                    {
                        File.Delete(nestingReport0.Content[j].Nesting);
                        nestingReport0.Content.ForEach(nestingReportSheet_0 =>
                        {
                            nestingReportSheet_0.ShapesImgFilePaths.ForEach(File.Delete);
                        });
                        Utils.DeleteFiles(nestingReport0.Content[j].BarcodeImgFilePaths);
                        nestingReport0.Content[j].BarcodeImgFilePaths = null;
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
            return true;
        }

        private static void Smethod1(Section section_0)
        {
            section_0.PageSetup.PageFormat = PageFormat.A4;
            section_0.PageSetup.TopMargin = "2.3mm";
            section_0.PageSetup.LeftMargin = "2mm";
            section_0.PageSetup.RightMargin = "2mm";
            section_0.PageSetup.FooterDistance = "1mm";
            section_0.PageSetup.BottomMargin = "14mm";
        }

        private static void Smethod2(NestingReportHeader nestingReportHeader_0, NestingReportSheet nestingReportSheet_0, Section section_0)
        {
            Table table = section_0.AddTable();
            _ = table.AddColumn("105mm");
            _ = table.AddColumn("103mm");
            _ = table.AddRow();
            Cell cell = table.Rows[0].Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Center;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(GetReportLogo(nestingReportHeader_0.LogoPath));
            image.Height = "13mm";
            Cell cell2 = table.Rows[0].Cells[1];
            Smethod21(DateTime.Now.ToString(string_3, Thread.CurrentThread.CurrentUICulture), cell2, Colors.White);
            cell2.Format.Alignment = ParagraphAlignment.Right;
            cell2.Format.Borders.DistanceFromTop = 1;
            Table table2 = section_0.AddTable();
            table2.LeftPadding = 0;
            table2.RightPadding = 0;
            table2.TopPadding = 0;
            _ = table2.AddColumn(60);
            _ = table2.AddColumn(83);
            _ = table2.AddColumn(76);
            _ = table2.AddColumn(27);
            _ = table2.AddColumn(52);
            _ = table2.AddColumn(44);
            _ = table2.AddColumn(61);
            _ = table2.AddColumn(61);
            _ = table2.AddColumn(61);
            _ = table2.AddColumn(59);
            Row row = table2.AddRow();
            row.Height = 13;
            Smethod19(Smethod14("CUSTOMER_NAME"), row.Cells[0], bool_0: true);
            Cell cell3 = row.Cells[1];
            Smethod17(nestingReportHeader_0.CustomerName, cell3);
            cell3.MergeRight = 2;
            Smethod19(Smethod14("MACHINE_TYPE"), row.Cells[4], bool_0: true);
            Smethod17(nestingReportHeader_0.MachineName, row.Cells[5]);
            Smethod19(Smethod14("FILE_NAME"), row.Cells[6], bool_0: true);
            Cell cell4 = row.Cells[7];
            Smethod17(nestingReportHeader_0.FileName, cell4);
            cell4.MergeRight = 2;
            Row row2 = table2.AddRow();
            row2.Height = 13;
            Smethod19(Smethod14("SHEET_SIZE"), row2.Cells[0], bool_0: true);
            Smethod17(ReportHelper.AppendUnit((nestingReportHeader_0.SheetWidth.ToString("#.##", CultureInfo.CurrentCulture).Replace(" ", "") + "X" + nestingReportHeader_0.SheetHeight.ToString("#.##", CultureInfo.CurrentCulture)).Replace(" ", "", StringComparison.Ordinal)), row2.Cells[1]);
            Smethod19(Smethod14("REPEAT_SHEET_NO"), row2.Cells[2], bool_0: true);
            Smethod17(Convert.ToString(nestingReportHeader_0.Repeats, CultureInfo.CurrentCulture), row2.Cells[3]);
            Smethod19(ReportHelper.AppendUnitV2(Smethod14("THICKNESS")), row2.Cells[4], bool_0: true);
            Smethod17(nestingReportHeader_0.SheetThickness, row2.Cells[5]);
            Smethod19(Smethod14("AMPERAGE"), row2.Cells[6], bool_0: true);
            Smethod17(nestingReportHeader_0.SheetAmperage, row2.Cells[7]);
            Smethod19(Smethod14("MATERIAL"), row2.Cells[8], bool_0: true);
            Smethod17(nestingReportHeader_0.SheetMaterial, row2.Cells[9]);
            Row row3 = table2.AddRow();
            row3.Height = 13;
            Smethod19(Smethod14("LEFT_EDGE"), row3.Cells[0], bool_0: true);
            Smethod17(ReportHelper.AppendUnit(nestingReportSheet_0.LeftMargin.ToString(CultureInfo.CurrentCulture)), row3.Cells[1]);
            Smethod19(Smethod14("RIGHT_EDGE"), row3.Cells[2], bool_0: true);
            Smethod17(ReportHelper.AppendUnit(nestingReportSheet_0.RightMargin.ToString(CultureInfo.CurrentCulture)), row3.Cells[3]);
            Smethod19(Smethod14("BOTTOM_EDGE"), row3.Cells[4], bool_0: true);
            Smethod17(ReportHelper.AppendUnit(nestingReportSheet_0.BottomMargin.ToString(CultureInfo.CurrentCulture)), row3.Cells[5]);
            Smethod19(Smethod14("TOP_EDGE"), row3.Cells[6], bool_0: true);
            Smethod17(ReportHelper.AppendUnit(nestingReportSheet_0.TopMargin.ToString(CultureInfo.CurrentCulture)), row3.Cells[7]);
            Smethod19(Smethod14("PART_SPACING"), row3.Cells[8], bool_0: true);
            Smethod17(ReportHelper.AppendUnit(nestingReportSheet_0.DistanceBetweenShapes.ToString(CultureInfo.CurrentCulture)), row3.Cells[9]);
        }

        private static Table smethod_3(Section section_0)
        {
            Table table = section_0.AddTable();
            table.LeftPadding = 0;
            string text = "0.75mm";
            _ = table.AddColumn("40mm");
            _ = table.AddColumn(text);
            _ = table.AddColumn("30mm");
            _ = table.AddColumn("54.5mm");
            _ = table.AddColumn("40mm");
            _ = table.AddColumn(text);
            _ = table.AddColumn("40mm");
            return table;
        }

        private static Table smethod_4(Section section_0)
        {
            Table table = section_0.AddTable();
            table.LeftPadding = 0;
            string text = "0.75mm";
            _ = table.AddColumn("40mm");
            _ = table.AddColumn(text);
            _ = table.AddColumn("30mm");
            _ = table.AddColumn("54.5mm");
            _ = table.AddColumn("45mm");
            _ = table.AddColumn(text);
            _ = table.AddColumn("35mm");
            return table;
        }

        private static void Smethod5(Section section_0, Unit unit_0)
        {
            TextFrame textFrame = section_0.AddTextFrame();
            textFrame.Height = unit_0;
        }

        private static void smethod_6(NestingReportSheet nestingReportSheet_0, PdfExportSettings pdfExportSettings_0, Section section_0)
        {
            Smethod5(section_0, 10);
            Table table = section_0.AddTable();
            table.LeftPadding = 0;
            _ = table.AddColumn("206mm");
            Row row = table.AddRow();
            Cell cell = row.Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Bottom;
            cell.Borders.Color = Colors.Black;
            cell.Borders.Width = float_0;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(nestingReportSheet_0.Nesting);
            image.Width = "206mm";
            Smethod5(section_0, 8);
            _ = new Dictionary<string, string>();
            _ = Math.Round(nestingReportSheet_0.SheetWeight, 4);
            _ = nestingReportSheet_0.TotalPartsWeight;
            double value = nestingReportSheet_0.TotalCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.MicroJointCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
            TimeSpan timeSpan_ = TimeSpan.FromSeconds(value);
            DisplayTimeDetails displayTimeDetails = new(nestingReportSheet_0.PiercingTime, nestingReportSheet_0.LeadInLeadOutTime, timeSpan_, nestingReportSheet_0.RapidTraversingTime, nestingReportSheet_0.ExtraTime.LoopsCuttingTime, nestingReportSheet_0.ExtraTime.MicroJointCuttingTime, nestingReportSheet_0.ExtraTime.CommonConsiderLinesCuttingTime, nestingReportSheet_0.MarkingTime);
            int num = 10;
            int num2 = 10;
            Smethod5(section_0, 2);
            Smethod5(section_0, 2);
            if (pdfExportSettings_0.ShowPartCuttingTime.Value)
            {
                Table table2 = smethod_3(section_0);
                Row row2 = table2.AddRow();
                row2.Height = num2;
                row2.Cells[0].Format.LeftIndent = "1mm";
                row2.Cells[2].Format.LeftIndent = "1mm";
                row2.Cells[4].Format.LeftIndent = "1mm";
                row2.Cells[6].Format.LeftIndent = "1mm";
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("PART_CUTTING_TIME"), "="), row2.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(ReportHelper.AppendTime(displayTimeDetails.TotalPartCuttingTime, bool0: false), row2.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("TOTAL_PIERCING"), "="), row2.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(nestingReportSheet_0.PiercingNo.ToString(CultureInfo.CurrentCulture), row2.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            }
            Smethod5(section_0, 2);
            double num3 = nestingReportSheet_0.TotalPartsWeight.Round(2);
            double num4 = nestingReportSheet_0.TotalWasteWeight.Round(2);
            double num5 = num3;
            double num6 = num4;
            double num7 = nestingReportSheet_0.SheetWeight.Round(2) - num5 - num6;
            double num8 = num5 + num7 + num6;
            double num9 = num5 / num8;
            double num10 = num7 / num8;
            double num11 = num6 / num8;
            NumberFormatInfo percentageFormat = (NumberFormatInfo)CultureInfo.CurrentCulture.NumberFormat.Clone();
            percentageFormat.PercentDecimalSeparator = ".";
            Table table3 = smethod_3(section_0);
            Row row3 = table3.AddRow();
            row3.Height = num2;
            row3.Cells[0].Format.LeftIndent = "1mm";
            row3.Cells[2].Format.LeftIndent = "1mm";
            row3.Cells[4].Format.LeftIndent = "1mm";
            row3.Cells[6].Format.LeftIndent = "1mm";
            Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("TOTAL_PIERCING_TIME"), "="), row3.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
            Smethod22(ReportHelper.AppendTime(displayTimeDetails.TotalPiercingTime, bool0: false), row3.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Smethod14("TOTAL_PARTS_WEIGHT"), nestingReportSheet_0.MeasurementUnit), "="), row3.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
            Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", num5.ToString("0.00", CultureInfo.CurrentCulture), num9.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row3.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            Smethod5(section_0, 2);
            if (pdfExportSettings_0.ShowLeadInOutCuttingTime.Value)
            {
                Table table4 = smethod_3(section_0);
                Row row4 = table4.AddRow();
                row4.Height = num2;
                row4.Cells[0].Format.LeftIndent = "1mm";
                row4.Cells[2].Format.LeftIndent = "1mm";
                row4.Cells[4].Format.LeftIndent = "1mm";
                row4.Cells[6].Format.LeftIndent = "1mm";
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("LEAD_IN_OUT_TIME"), "="), row4.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(ReportHelper.AppendTime(displayTimeDetails.TotalLeadInOutTime, bool0: false), row4.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Smethod14("REUSABLE"), nestingReportSheet_0.MeasurementUnit), "="), row4.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", num7.ToString("0.00", CultureInfo.CurrentCulture), num10.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row4.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            }
            Smethod5(section_0, 2);
            if (pdfExportSettings_0.ShowRapidTraverseTime.Value)
            {
                Table table5 = smethod_3(section_0);
                Row row5 = table5.AddRow();
                row5.Height = num2;
                row5.Cells[0].Format.LeftIndent = "1mm";
                row5.Cells[2].Format.LeftIndent = "1mm";
                row5.Cells[4].Format.LeftIndent = "1mm";
                row5.Cells[6].Format.LeftIndent = "1mm";
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("RAPID_TRAVERSE_TIME"), "="), row5.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(ReportHelper.AppendTime(displayTimeDetails.TotalRapidTraverseTime, bool0: false), row5.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Smethod14("SCRAP"), nestingReportSheet_0.MeasurementUnit), "="), row5.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", num6.ToString("0.00", CultureInfo.CurrentCulture), num11.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row5.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            }
            Smethod5(section_0, 2);
            Table table6 = section_0.AddTable();
            table6.LeftPadding = 0;
            table6.TopPadding = 0;
            string text = "0.75mm";
            _ = table6.AddColumn("70.75mm");
            _ = table6.AddColumn("55.7mm");
            _ = table6.AddColumn("80.75mm");
            Row row6 = table6.AddRow();
            if (pdfExportSettings_0.ShowExtraCutting)
            {
                row6.Height = 51;
                TextFrame textFrame = row6.Cells[0].AddTextFrame();
                textFrame.Height = num2 * 4;
                textFrame.Width = row6.Cells[0].Column.Width;
                Table table7 = textFrame.AddTable();
                table7.LeftPadding = 0;
                table7.TopPadding = 0;
                _ = table7.AddColumn("12mm");
                _ = table7.AddColumn("28mm");
                _ = table7.AddColumn(text);
                _ = table7.AddColumn("30mm");
                Row row7 = table7.AddRow();
                row7.Height = num2;
                row7.Cells[0].Format.LeftIndent = "1mm";
                row7.Cells[1].Format.LeftIndent = "1mm";
                row7.Cells[3].Format.LeftIndent = "1mm";
                Smethod22(Smethod14("LOOPS"), row7.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(ReportHelper.AppendTime(displayTimeDetails.TotalLoopsCuttingTime, bool0: false), row7.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                Row row8 = table7.AddRow();
                row8.Height = num2;
                row8.Cells[0].Format.LeftIndent = "1mm";
                row8.Cells[1].Format.LeftIndent = "1mm";
                row8.Cells[3].Format.LeftIndent = "1mm";
                Smethod22(Smethod14("MICROJOINT"), row8.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(ReportHelper.AppendTime(displayTimeDetails.TotalMicroJointCuttingTime, bool0: false), row8.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                Row row9 = table7.AddRow();
                row9.Height = num2;
                row9.Cells[0].Format.LeftIndent = "1mm";
                row9.Cells[1].Format.LeftIndent = "1mm";
                row9.Cells[3].Format.LeftIndent = "1mm";
                Smethod22(Smethod14("COMMON_LINES"), row9.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(ReportHelper.AppendTime(displayTimeDetails.TotalCommoncutLinesCuttingTime, bool0: false), row9.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                Row row10 = table7.AddRow();
                row10.Height = num2;
                row10.Cells[0].Format.LeftIndent = "1mm";
                row10.Cells[1].Format.LeftIndent = "1mm";
                row10.Cells[3].Format.LeftIndent = "1mm";
                Smethod22(Smethod14("MARKING"), row10.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(ReportHelper.AppendTime(displayTimeDetails.TotalMarkingTime, bool0: false), row10.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                row7.Cells[0].MergeDown = 3;
                smethod_24(string.Format(CultureInfo.CurrentCulture, "{0} =", Smethod14("EXTRA_CUTTING_TIME")), row7.Cells[0], Colors.Black, ParagraphAlignment.Center, VerticalAlignment.Center, 50, row7.Cells[0].Column.Width, color_2, bool_0: true);
            }
            else
            {
                row6.Height = num2;
                TextFrame textFrame2 = row6.Cells[0].AddTextFrame();
                textFrame2.Height = num2;
                textFrame2.Width = row6.Cells[0].Column.Width;
                Table table8 = textFrame2.AddTable();
                table8.LeftPadding = 0;
                table8.TopPadding = 0;
                _ = table8.AddColumn("40mm");
                _ = table8.AddColumn(text);
                _ = table8.AddColumn("30mm");
                Row row11 = table8.AddRow();
                row11.Height = num2;
                row11.Cells[0].Format.LeftIndent = "1mm";
                row11.Cells[2].Format.LeftIndent = "1mm";
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("TOTAL_CUTTING_TIME"), "="), row11.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool0: false), row11.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            }
            TextFrame textFrame3 = row6.Cells[2].AddTextFrame();
            textFrame3.Height = row6.Cells[2].Row.Height;
            textFrame3.Width = row6.Cells[2].Column.Width;
            Table table9 = textFrame3.AddTable();
            _ = table9.AddColumn("40mm");
            _ = table9.AddColumn(text);
            _ = table9.AddColumn("40mm");
            Row row12 = table9.AddRow();
            row12.Height = num2;
            Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Smethod14("TOTAL_SHEET_WEIGHT"), nestingReportSheet_0.MeasurementUnit), "="), row12.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
            Smethod22(num8.ToString("0.00", CultureInfo.CurrentCulture), row12.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            Table table10 = textFrame3.AddTable();
            table10.Rows.HeightRule = RowHeightRule.Exactly;
            _ = table10.AddColumn("40mm");
            _ = table10.AddColumn(text);
            _ = table10.AddColumn("40mm");
            Row row13 = table10.AddRow();
            row13.Height = 2;
            Smethod22($"{string.Empty}", row13.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            Smethod22(string.Empty, row13.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            Table table11 = textFrame3.AddTable();
            _ = table11.AddColumn("40mm");
            _ = table11.AddColumn(text);
            _ = table11.AddColumn("40mm");
            Row row14 = table11.AddRow();
            row14.Height = num2;
            Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} ({1}) {2}", Smethod14("CUTTING_PATH_LENGTH"), Configuration.GetConfiguration().MeasurementUnit.ToString().ToLowerInvariant(), "="), row14.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
            Smethod22(nestingReportSheet_0.CuttingLength.ToString("0.00", CultureInfo.CurrentCulture), row14.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            Table table12 = textFrame3.AddTable();
            table12.Rows.HeightRule = RowHeightRule.Exactly;
            _ = table12.AddColumn("40mm");
            _ = table12.AddColumn(text);
            _ = table12.AddColumn("40mm");
            Row row15 = table12.AddRow();
            row15.Height = 2;
            Smethod22($"{string.Empty}", row15.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            Smethod22(string.Empty, row15.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            Table table13 = textFrame3.AddTable();
            _ = table13.AddColumn("40mm");
            _ = table13.AddColumn(text);
            _ = table13.AddColumn("40mm");
            Row row16 = table13.AddRow();
            row16.Height = num2;
            Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} ({1}) {2}", Smethod14("MARKING_PATH_LENGTH"), Configuration.GetConfiguration().MeasurementUnit.ToString().ToLowerInvariant(), "="), row16.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
            Smethod22(nestingReportSheet_0.MarkingCuttingLength.ToString("0.00", CultureInfo.CurrentCulture), row16.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            if (pdfExportSettings_0.ShowExtraCutting)
            {
                Smethod5(section_0, 2);
                Table table14 = smethod_3(section_0);
                Row row17 = table14.AddRow();
                row17.Height = num2;
                row17.Cells[0].Format.LeftIndent = "1mm";
                row17.Cells[2].Format.LeftIndent = "1mm";
                row17.Cells[4].Format.LeftIndent = "1mm";
                row17.Cells[6].Format.LeftIndent = "1mm";
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("TOTAL_CUTTING_TIME"), "="), row17.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                Smethod22(ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool0: false), row17.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            }
            Smethod5(section_0, 2);
            Smethod5(section_0, 10);
            Smethod5(section_0, 10);
            Smethod5(section_0, 10);
            Table table15 = section_0.AddTable();
            table15.LeftPadding = 0;
            _ = table15.AddColumn("35");
            _ = table15.AddColumn("30");
            _ = table15.AddColumn("100");
            _ = table15.AddColumn("64");
            _ = table15.AddColumn("35");
            _ = table15.AddColumn("65");
            _ = table15.AddColumn("40");
            _ = table15.AddColumn("85");
            _ = table15.AddColumn("65");
            _ = table15.AddColumn("65");
            Row row18 = table15.AddRow();
            row18.Height = 13;
            Smethod20(Smethod14("PART_NO"), bool_0: true, 5, row18.Cells[0], Colors.Black, color_1, bool_1: true);
            Smethod21(Smethod14("PART_NAME"), row18.Cells[1], Colors.Black, color_1, bool_0: true);
            row18.Cells[1].MergeRight = 1;
            Smethod21(Smethod14("PART_SIZE"), row18.Cells[3], Colors.Black, color_1, bool_0: true);
            Smethod21(ReportHelper.AppendWeightV2(Smethod14("PART_WEIGHT"), nestingReportSheet_0.MeasurementUnit), row18.Cells[4], Colors.Black, color_1, bool_0: true);
            Smethod21(Smethod14("PART_CUTTING_TIME"), row18.Cells[5], Colors.Black, color_1, bool_0: true);
            Smethod21(Smethod14("QNTY"), row18.Cells[6], Colors.Black, color_1, bool_0: true);
            Smethod21(ReportHelper.AppendUnitV2(Smethod14("PART_PERIMETER")), row18.Cells[7], Colors.Black, color_1, bool_0: true);
            Smethod21(Smethod14("PART_NOTE"), row18.Cells[8], Colors.Black, color_1, bool_0: true);
            Smethod21(Smethod14("PART_NOTE_1"), row18.Cells[9], Colors.Black, color_1, bool_0: true);
            if (pdfExportSettings_0.ShowPartBarcodeCode)
            {
                nestingReportSheet_0.BarcodeImgFilePaths = [];
            }
            for (int i = 0; i < nestingReportSheet_0.Parts.Count; i++)
            {
                string name = nestingReportSheet_0.Parts[i].Name;
                Row row19 = table15.AddRow();
                Smethod17((i + 1).ToString(CultureInfo.CurrentCulture), row19.Cells[0]);
                Smethod25(name, nestingReportSheet_0.ShapesImgFilePaths[i], 17, row19.Cells[1], row19.Cells[2]);
                row19.Cells[1].Borders.Bottom.Color = Colors.Black;
                row19.Cells[1].Borders.Bottom.Width = float_0;
                if (pdfExportSettings_0.ShowPartBarcodeCode && Utils.IsStringASCII(name))
                {
                    Row row20 = table15.AddRow();
                    row19.Cells[0].MergeDown = 1;
                    row19.Cells[1].MergeDown = 1;
                    row19.Cells[2].MergeDown = 1;
                    row19.Cells[3].MergeDown = 1;
                    row19.Cells[4].MergeDown = 1;
                    row19.Cells[8].MergeDown = 1;
                    row19.Cells[9].MergeDown = 1;
                    row20.Cells[1].Borders.Bottom.Color = Colors.Black;
                    row20.Cells[1].Borders.Bottom.Width = float_0;
                    row20.Cells[9].Borders.Right.Color = Colors.Black;
                    row20.Cells[9].Borders.Right.Width = float_0;
                    row20.Cells[5].MergeRight = 2;
                    string text2 = Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, Guid.NewGuid() + ".bmp");
                    BarcodeHelper.GenerateBarcode((name.Length > 15) ? name[..15] : name, text2);
                    Smethod26(text2, 18, row20.Cells[5]);
                    nestingReportSheet_0.BarcodeImgFilePaths.Add(text2);
                }
                row19.Cells[2].Borders.Left.Color = Colors.White;
                string text3 = nestingReportSheet_0.Parts[i].Width.ToString(".##", CultureInfo.CurrentCulture) + "X" + nestingReportSheet_0.Parts[i].Height.ToString(".##", CultureInfo.CurrentCulture);
                if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
                {
                    text3 = nestingReportSheet_0.Parts[i].Width.Round() + "X" + nestingReportSheet_0.Parts[i].Height.Round();
                }
                text3 = text3 + Environment.NewLine + nestingReportSheet_0.Parts[i].StrCirlceDiameters;
                Smethod17(text3, row19.Cells[3]);
                Smethod17(nestingReportSheet_0.Parts[i].NetWeight.ToString("0.000", CultureInfo.CurrentCulture), row19.Cells[4]);
                Smethod17(ReportHelper.AppendTime(nestingReportSheet_0.Parts[i].CuttingTime), row19.Cells[5]);
                Smethod17(nestingReportSheet_0.Parts[i].Quantity.ToString(CultureInfo.CurrentCulture), row19.Cells[6]);
                Smethod17(nestingReportSheet_0.Parts[i].Perimeter.ToString("0.00", CultureInfo.CurrentCulture), row19.Cells[7]);
                Smethod18(nestingReportSheet_0.Parts[i].Note, bool_0: true, 15, row19.Cells[8]);
                Smethod18(nestingReportSheet_0.Parts[i].Note1, bool_0: true, 15, row19.Cells[9]);
            }
            _ = pdfExportSettings_0.ShowExtraCutting;
            Row row21 = table15.AddRow();
            row21.Height = 20;
            Smethod19(Smethod14("TOTAL"), row21.Cells[0], bool_0: true);
            Smethod19("", row21.Cells[1], bool_0: true);
            row21.Cells[1].Borders.Right.Color = color_0;
            Smethod19("", row21.Cells[2], bool_0: true);
            Smethod19("", row21.Cells[3], bool_0: true);
            Smethod19(nestingReportSheet_0.TotalPartsWeight.ToString("0.000", CultureInfo.CurrentCulture), row21.Cells[4], bool_0: true);
            Smethod19(ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool0: false), row21.Cells[5], bool_0: true);
            Smethod19("", row21.Cells[6], bool_0: true);
            Smethod19(nestingReportSheet_0.CuttingLength.ToString("0.00", CultureInfo.CurrentCulture), row21.Cells[7], bool_0: true);
            Smethod19("", row21.Cells[8], bool_0: true);
            Smethod19("", row21.Cells[9], bool_0: true);
            if (pdfExportSettings_0.ShowCuttingCost && nestingReportSheet_0.TotalCuttingCost.Round(2) > 0.0)
            {
                Smethod5(section_0, 2);
                Table table16 = section_0.AddTable();
                table16.LeftPadding = 1;
                _ = table16.AddColumn("370");
                _ = table16.AddColumn("150");
                _ = table16.AddColumn("65");
                string arg = Smethod14("CUTTING_COST");
                string arg2 = Smethod14("METAL_COST");
                string arg3 = Smethod14("SCRAP_METAL_COST");
                string arg4 = Smethod14("TOTAL_COST");
                string name2 = Thread.CurrentThread.CurrentUICulture.Name;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(nestingReportSheet_0.CurrencyCulture);
                Thread.CurrentThread.CurrentUICulture.NumberFormat.CurrencyDecimalSeparator = ".";
                Thread.CurrentThread.CurrentUICulture.NumberFormat.CurrencyGroupSeparator = ",";
                Row row22 = table16.AddRow();
                row22.Height = num;
                row22.Cells[1].Format.LeftIndent = "1mm";
                row22.Cells[2].Format.LeftIndent = "1mm";
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", arg, "="), row22.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_1, bool_0: true);
                Smethod22(nestingReportSheet_0.CuttingCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture), row22.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, color_1, bool_0: true);
                Row row23 = table16.AddRow();
                row23.Height = num;
                row23.Cells[1].Format.LeftIndent = "1mm";
                row23.Cells[2].Format.LeftIndent = "1mm";
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", arg2, "="), row23.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_1, bool_0: true);
                Smethod22(nestingReportSheet_0.MetalCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture), row23.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, color_1, bool_0: true);
                Row row24 = table16.AddRow();
                row24.Height = num;
                row24.Cells[1].Format.LeftIndent = "1mm";
                row24.Cells[2].Format.LeftIndent = "1mm";
                Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", arg3, "="), row24.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_1, bool_0: true);
                Smethod22(nestingReportSheet_0.ScrapMetalCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture), row24.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, color_1, bool_0: true);
                if (pdfExportSettings_0.ShowTotalCutList)
                {
                    Row row25 = table16.AddRow();
                    row25.Height = num;
                    row25.Cells[1].Format.LeftIndent = "1mm";
                    row25.Cells[2].Format.LeftIndent = "1mm";
                    Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", arg4, "="), row25.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_1, bool_0: true);
                    Smethod22(nestingReportSheet_0.TotalCuttingCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture), row25.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, color_1, bool_0: true);
                }
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(name2);
            }
        }

        private static Table Smethod8()
        {
            Table table = new();
            _ = table.AddColumn("35");
            _ = table.AddColumn("514");
            _ = table.AddColumn("35");
            Row row = table.AddRow();
            row.Height = 26;
            Cell cell = row.Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Top;
            cell.Borders.Color = Colors.White;
            cell.Borders.Width = float_0;
            Cell cell2 = row.Cells[1];
            cell2.VerticalAlignment = VerticalAlignment.Top;
            cell2.Borders.Color = Colors.White;
            cell2.Borders.Width = float_0;
            string string_ = Smethod14("PART_NOTE") + ":";
            string string_2 = Smethod14("PAGE_NOTE");
            Smethod22(string_, cell, Colors.White, ParagraphAlignment.Justify, VerticalAlignment.Top, Colors.White, bool_0: true, 10.0);
            Smethod22(string_2, cell2, Colors.White, ParagraphAlignment.Justify, VerticalAlignment.Top, Colors.White, bool_0: false, 10.0);
            Row row2 = table.AddRow();
            row2.Height = 13;
            Cell cell_ = row2.Cells[2];
            Smethod23(cell_, Colors.White, ParagraphAlignment.Justify, VerticalAlignment.Top, Colors.White);
            return table;
        }

        public static bool HasAnyBevelPartInformation(NestingReport nestingReport0)
        {
            int num = 0;
            while (true)
            {
                ArgumentNullException.ThrowIfNull(nestingReport0);
                if (num < nestingReport0.Content.Count)
                {
                    NestingReportSheet nestingReportSheet = nestingReport0.Content[num];
                    if (!nestingReportSheet.BevelSummary.IsNullOrEmpty() && nestingReportSheet.BevelSummary.Any(partInfo_0 => !partInfo_0.BevelParts.IsNullOrEmpty() && partInfo_0.BevelParts.Count != 0))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return false;
            }
            return true;
        }

        private static void smethod_9(NestingReport nestingReport_0, string string_5, Document document_0, PdfExportSettings pdfExportSettings_0)
        {
            if (!HasAnyBevelPartInformation(nestingReport_0))
            {
                return;
            }
            Section section = document_0.AddSection();
            Smethod1(section);
            Table table = section.AddTable();
            _ = table.AddColumn("52mm");
            _ = table.AddColumn("53mm");
            _ = table.AddColumn("103mm");
            Row row = table.AddRow();
            Cell cell = table.Rows[0].Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Center;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(GetReportLogo(string_5));
            image.Height = "13mm";
            Cell cell2 = row.Cells[1];
            Smethod21(Smethod14("Bevel_Operation_Report"), cell2, Colors.White);
            cell2.Format.Alignment = ParagraphAlignment.Left;
            Cell cell3 = row.Cells[2];
            Smethod21(DateTime.Now.ToString(string_3, Thread.CurrentThread.CurrentUICulture), cell3, Colors.White);
            cell3.Format.Alignment = ParagraphAlignment.Right;
            cell3.Format.Borders.DistanceFromTop = 1;
            Table table2 = section.AddTable();
            table2.LeftPadding = 0;
            _ = table2.AddColumn("35");
            _ = table2.AddColumn("30");
            _ = table2.AddColumn("100");
            _ = table2.AddColumn("420");
            Row row2 = table2.AddRow();
            row2.Height = 13;
            Smethod20(Smethod14("PART_NO"), bool_0: true, 5, row2.Cells[0], Colors.Black, color_1, bool_1: true);
            Smethod21(Smethod14("PART_NAME"), row2.Cells[1], Colors.Black, color_1, bool_0: true);
            row2.Cells[1].MergeRight = 1;
            Smethod21(Smethod14("PART_NOTE"), row2.Cells[3], Colors.Black, color_1, bool_0: true);
            int num = 0;
            for (int i = 0; i < nestingReport_0.Content.Count; i++)
            {
                NestingReportSheet nestingReportSheet = nestingReport_0.Content[i];
                if (nestingReportSheet.BevelSummary.IsNullOrEmpty())
                {
                    continue;
                }
                List<PartInfo> bevelSummary = nestingReportSheet.BevelSummary;
                for (int j = 0; j < bevelSummary.Count; j++)
                {
                    if (bevelSummary[j].BevelParts.IsNullOrEmpty())
                    {
                        continue;
                    }
                    for (int k = 0; k < bevelSummary[j].BevelParts.Count; k++)
                    {
                        PartInfo partInfo = bevelSummary[j].BevelParts[k];
                        num++;
                        Row row3 = table2.AddRow();
                        Smethod17(num.ToString(CultureInfo.CurrentCulture), row3.Cells[0]);
                        Smethod25(partInfo.Name, partInfo.ShapesImgFilePath, 17, row3.Cells[1], row3.Cells[2]);
                        row3.Cells[1].Borders.Bottom.Color = Colors.Black;
                        row3.Cells[1].Borders.Bottom.Width = float_0;
                        string string_6 = $"{partInfo.Note}";
                        if (!string.IsNullOrEmpty(partInfo.StrCirlceDiameters))
                        {
                            string_6 = $"{partInfo.StrCirlceDiameters}{Environment.NewLine}{partInfo.Note}";
                        }
                        ParagraphFormat format = row3.Cells[3].Format;
                        Unit rightIndent = row3.Cells[3].Format.LeftIndent = 2;
                        format.RightIndent = rightIndent;
                        Smethod22(string_6, row3.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center);
                        row3.Cells[2].Borders.Left.Color = Colors.White;
                    }
                }
            }
            if (!pdfExportSettings_0.SavePdfSeparately)
            {
                section.PageSetup.DifferentFirstPageHeaderFooter = false;
                Smethod13(section);
                return;
            }
            Smethod11(pdfExportSettings_0.SavePdfSeparately, section);
            if (!pdfExportSettings_0.SavePdfSeparately)
            {
                section.PageSetup.DifferentFirstPageHeaderFooter = false;
                Smethod13(section);
            }
            else
            {
                Smethod11(pdfExportSettings_0.SavePdfSeparately, section);
            }
        }

        private static void Smethod10(NestingReport nestingReport_0, string string_5, Document document_0, PdfExportSettings pdfExportSettings_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            int num = 10;
            Section section = document_0.AddSection();
            Smethod1(section);
            Table table = section.AddTable();
            _ = table.AddColumn("52mm");
            _ = table.AddColumn("53mm");
            _ = table.AddColumn("103mm");
            Row row = table.AddRow();
            Cell cell = table.Rows[0].Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Center;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(GetReportLogo(string_5));
            image.Height = "13mm";
            Cell cell2 = row.Cells[2];
            Smethod21(DateTime.Now.ToString(string_3, Thread.CurrentThread.CurrentUICulture), cell2, Colors.White);
            cell2.Format.Alignment = ParagraphAlignment.Right;
            cell2.Format.Borders.DistanceFromTop = 1;
            if (pdfExportSettings_0.ShowTotalJobList)
            {
                NestedSheetSummary jobSummary = ReportHelper.GetJobSummary(nestingReport_0);
                if (jobSummary != null)
                {
                    Cell cell3 = row.Cells[1];
                    Smethod21(Smethod14("TOTAL_JOB_LIST"), cell3, Colors.White);
                    cell3.Format.Alignment = ParagraphAlignment.Right;
                    Smethod5(section, 2);
                    Table table2 = smethod_3(section);
                    Row row2 = table2.AddRow();
                    row2.Height = num;
                    row2.Cells[0].Format.LeftIndent = "1mm";
                    row2.Cells[2].Format.LeftIndent = "1mm";
                    Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("TOTAL_USED_SHEET"), "="), row2.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    Smethod22(jobSummary.TotalUsedSheets.ToString(CultureInfo.CurrentCulture), row2.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    Smethod5(section, 2);
                    if (pdfExportSettings_0.ShowPartCuttingTime.Value)
                    {
                        Table table3 = smethod_4(section);
                        Row row3 = table3.AddRow();
                        row3.Height = num;
                        row3.Cells[0].Format.LeftIndent = "1mm";
                        row3.Cells[2].Format.LeftIndent = "1mm";
                        row3.Cells[4].Format.LeftIndent = "1mm";
                        row3.Cells[6].Format.LeftIndent = "1mm";
                        Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Smethod14("TOTAL"), Smethod14("PART_CUTTING_TIME"), "="), row3.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(ReportHelper.AppendTime(jobSummary.TotalPartCuttingTime, bool0: false), row3.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("TOTAL_PIERCING_QTY"), "="), row3.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(jobSummary.TotalSheetsPiericing.ToString(CultureInfo.CurrentCulture), row3.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    }
                    Smethod5(section, 2);
                    double num2 = jobSummary.TotalPartsWeight / jobSummary.TotalSheetsWeight;
                    double num3 = jobSummary.TotalReusableSheetsWeight / jobSummary.TotalSheetsWeight;
                    double num4 = jobSummary.TotalWasteSheetsWeight / jobSummary.TotalSheetsWeight;
                    NumberFormatInfo percentageFormat = (NumberFormatInfo)CultureInfo.CurrentCulture.NumberFormat.Clone();
                    percentageFormat.PercentDecimalSeparator = ".";
                    Table table4 = smethod_4(section);
                    Row row4 = table4.AddRow();
                    row4.Height = num;
                    row4.Cells[0].Format.LeftIndent = "1mm";
                    row4.Cells[2].Format.LeftIndent = "1mm";
                    row4.Cells[4].Format.LeftIndent = "1mm";
                    row4.Cells[6].Format.LeftIndent = "1mm";
                    Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("TOTAL_PIERCING_TIME"), "="), row4.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    Smethod22(ReportHelper.AppendTime(jobSummary.TotalPiercingTime, bool0: false), row4.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Smethod14("TOTAL_PARTS_WEIGHT"), configuration.MeasurementUnit), "="), row4.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", jobSummary.TotalPartsWeight.ToString("0.00", CultureInfo.CurrentCulture), num2.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row4.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    Smethod5(section, 2);
                    if (pdfExportSettings_0.ShowLeadInOutCuttingTime.Value)
                    {
                        Table table5 = smethod_4(section);
                        Row row5 = table5.AddRow();
                        row5.Height = num;
                        row5.Cells[0].Format.LeftIndent = "1mm";
                        row5.Cells[2].Format.LeftIndent = "1mm";
                        row5.Cells[4].Format.LeftIndent = "1mm";
                        row5.Cells[6].Format.LeftIndent = "1mm";
                        Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Smethod14("TOTAL"), Smethod14("LEAD_IN_OUT_TIME"), "="), row5.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(ReportHelper.AppendTime(jobSummary.TotalLeadInOutTime, bool0: false), row5.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Smethod14("TOTAL"), ReportHelper.AppendWeightV2(Smethod14("REUSABLE"), configuration.MeasurementUnit), "="), row5.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", jobSummary.TotalReusableSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture), num3.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row5.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    }
                    Smethod5(section, 2);
                    if (pdfExportSettings_0.ShowRapidTraverseTime.Value)
                    {
                        Table table6 = smethod_4(section);
                        Row row6 = table6.AddRow();
                        row6.Height = num;
                        row6.Cells[0].Format.LeftIndent = "1mm";
                        row6.Cells[2].Format.LeftIndent = "1mm";
                        row6.Cells[4].Format.LeftIndent = "1mm";
                        row6.Cells[6].Format.LeftIndent = "1mm";
                        Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Smethod14("TOTAL"), Smethod14("RAPID_TRAVERSE_TIME"), "="), row6.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(ReportHelper.AppendTime(jobSummary.TotalRapidTraverseTime, bool0: false), row6.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Smethod14("TOTAL"), ReportHelper.AppendWeightV2(Smethod14("SCRAP"), configuration.MeasurementUnit), "="), row6.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", jobSummary.TotalWasteSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture), num4.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row6.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    }
                    Smethod5(section, 2);
                    Table table7 = section.AddTable();
                    table7.LeftPadding = 0;
                    table7.TopPadding = 0;
                    string text = "0.75mm";
                    _ = table7.AddColumn("70.75mm");
                    _ = table7.AddColumn("55.7mm");
                    _ = table7.AddColumn("80.75mm");
                    Row row7 = table7.AddRow();
                    if (pdfExportSettings_0.ShowExtraCutting)
                    {
                        row7.Height = 51;
                        TextFrame textFrame = row7.Cells[0].AddTextFrame();
                        textFrame.Height = num * 4;
                        textFrame.Width = row7.Cells[0].Column.Width;
                        Table table8 = textFrame.AddTable();
                        table8.LeftPadding = 0;
                        table8.TopPadding = 0;
                        _ = table8.AddColumn("12mm");
                        _ = table8.AddColumn("28mm");
                        _ = table8.AddColumn(text);
                        _ = table8.AddColumn("30mm");
                        Row row8 = table8.AddRow();
                        row8.Height = num;
                        row8.Cells[0].Format.LeftIndent = "1mm";
                        row8.Cells[1].Format.LeftIndent = "1mm";
                        row8.Cells[3].Format.LeftIndent = "1mm";
                        Smethod22(Smethod14("LOOPS"), row8.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(ReportHelper.AppendTime(jobSummary.TotalExraCuttingLoopTime, bool0: false), row8.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        Row row9 = table8.AddRow();
                        row9.Height = num;
                        row9.Cells[0].Format.LeftIndent = "1mm";
                        row9.Cells[1].Format.LeftIndent = "1mm";
                        row9.Cells[3].Format.LeftIndent = "1mm";
                        Smethod22(Smethod14("MICROJOINT"), row9.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(ReportHelper.AppendTime(jobSummary.TotalExraCuttingMicroJointTime, bool0: false), row9.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        Row row10 = table8.AddRow();
                        row10.Height = num;
                        row10.Cells[0].Format.LeftIndent = "1mm";
                        row10.Cells[1].Format.LeftIndent = "1mm";
                        row10.Cells[3].Format.LeftIndent = "1mm";
                        Smethod22(Smethod14("COMMON_LINES"), row10.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(ReportHelper.AppendTime(jobSummary.TotalExraCuttingCommonLinesTime, bool0: false), row10.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        Row row11 = table8.AddRow();
                        row11.Height = num;
                        row11.Cells[0].Format.LeftIndent = "1mm";
                        row11.Cells[1].Format.LeftIndent = "1mm";
                        row11.Cells[3].Format.LeftIndent = "1mm";
                        Smethod22(Smethod14("MARKING"), row11.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(ReportHelper.AppendTime(jobSummary.TotalExraCuttingMarkingTime, bool0: false), row11.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        row8.Cells[0].MergeDown = 3;
                        smethod_24(string.Format(CultureInfo.CurrentCulture, "{0} {1} =", Smethod14("TOTAL"), Smethod14("EXTRA_CUTTING_TIME")), row8.Cells[0], Colors.Black, ParagraphAlignment.Center, VerticalAlignment.Center, 50, row8.Cells[0].Column.Width, color_2, bool_0: true);
                    }
                    else
                    {
                        row7.Height = num;
                        TextFrame textFrame2 = row7.Cells[0].AddTextFrame();
                        textFrame2.Height = num;
                        textFrame2.Width = row7.Cells[0].Column.Width;
                        Table table9 = textFrame2.AddTable();
                        table9.LeftPadding = 0;
                        table9.TopPadding = 0;
                        _ = table9.AddColumn("40mm");
                        _ = table9.AddColumn(text);
                        _ = table9.AddColumn("30mm");
                        Row row12 = table9.AddRow();
                        row12.Height = num;
                        row12.Cells[0].Format.LeftIndent = "1mm";
                        row12.Cells[2].Format.LeftIndent = "1mm";
                        Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("TOTAL_CUTTING_TIME"), "="), row12.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(ReportHelper.AppendTime(jobSummary.TotalCuttingTime, bool0: false), row12.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    }
                    TextFrame textFrame3 = row7.Cells[2].AddTextFrame();
                    textFrame3.Height = row7.Cells[2].Row.Height;
                    textFrame3.Width = row7.Cells[2].Column.Width;
                    Table table10 = textFrame3.AddTable();
                    _ = table10.AddColumn("45mm");
                    _ = table10.AddColumn(text);
                    _ = table10.AddColumn("35mm");
                    Row row13 = table10.AddRow();
                    row13.Height = num;
                    Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Smethod14("TOTAL_SHEET_WEIGHT"), configuration.MeasurementUnit), "="), row13.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    Smethod22(jobSummary.TotalSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture), row13.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    Table table11 = textFrame3.AddTable();
                    table11.Rows.HeightRule = RowHeightRule.Exactly;
                    _ = table11.AddColumn("40mm");
                    _ = table11.AddColumn(text);
                    _ = table11.AddColumn("40mm");
                    Row row14 = table11.AddRow();
                    row14.Height = 2;
                    Smethod22($"{string.Empty}", row14.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    Smethod22(string.Empty, row14.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    Table table12 = textFrame3.AddTable();
                    _ = table12.AddColumn("45mm");
                    _ = table12.AddColumn(text);
                    _ = table12.AddColumn("35mm");
                    Row row15 = table12.AddRow();
                    row15.Height = num;
                    Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Smethod14("TOTAL"), ReportHelper.AppendUnitV2(Smethod14("CUTTING_PATH_LENGTH")), "="), row15.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    Smethod22(jobSummary.TotalCuttingPathLength.ToString("0.00", CultureInfo.CurrentCulture), row15.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    Table table13 = textFrame3.AddTable();
                    table13.Rows.HeightRule = RowHeightRule.Exactly;
                    _ = table13.AddColumn("40mm");
                    _ = table13.AddColumn(text);
                    _ = table13.AddColumn("40mm");
                    Row row16 = table13.AddRow();
                    row16.Height = 2;
                    Smethod22($"{string.Empty}", row16.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    Smethod22(string.Empty, row16.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    Table table14 = textFrame3.AddTable();
                    _ = table14.AddColumn("45mm");
                    _ = table14.AddColumn(text);
                    _ = table14.AddColumn("35mm");
                    Row row17 = table14.AddRow();
                    row17.Height = num;
                    Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Smethod14("TOTAL"), ReportHelper.AppendUnitV2(Smethod14("MARKING_PATH_LENGTH")), "="), row17.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    Smethod22(jobSummary.TotalMarkingCuttingLength.ToString("0.00", CultureInfo.CurrentCulture), row17.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    if (pdfExportSettings_0.ShowExtraCutting)
                    {
                        Smethod5(section, 2);
                        Table table15 = smethod_3(section);
                        Row row18 = table15.AddRow();
                        row18.Height = num;
                        row18.Cells[0].Format.LeftIndent = "1mm";
                        row18.Cells[2].Format.LeftIndent = "1mm";
                        row18.Cells[4].Format.LeftIndent = "1mm";
                        row18.Cells[6].Format.LeftIndent = "1mm";
                        Smethod22(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Smethod14("TOTAL_CUTTING_TIME"), "="), row18.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        Smethod22(ReportHelper.AppendTime(jobSummary.TotalCuttingTime, bool0: false), row18.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    }
                }
                Smethod5(section, 2);
            }
            Smethod5(section, 2);
            Smethod5(section, 10);
            Smethod5(section, 10);
            Smethod5(section, 10);
            if (pdfExportSettings_0.ShowTotalCutList)
            {
                Table table16 = section.AddTable();
                _ = table16.AddColumn("52mm");
                _ = table16.AddColumn("53mm");
                _ = table16.AddColumn("103mm");
                Row row19 = table16.AddRow();
                Cell cell4 = row19.Cells[1];
                Smethod21(Smethod14("Total_Cut_List"), cell4, Colors.White);
                cell4.Format.Alignment = ParagraphAlignment.Right;
                Smethod5(section, 10);
                Table table17 = section.AddTable();
                table17.LeftPadding = 0;
                _ = table17.AddColumn("35");
                _ = table17.AddColumn("30");
                _ = table17.AddColumn("100");
                _ = table17.AddColumn("64");
                _ = table17.AddColumn("35");
                _ = table17.AddColumn("65");
                _ = table17.AddColumn("40");
                _ = table17.AddColumn("85");
                _ = table17.AddColumn("65");
                _ = table17.AddColumn("65");
                Row row20 = table17.AddRow();
                row20.Height = 20;
                Smethod20(Smethod14("PAGE"), bool_0: true, 5, row20.Cells[0], Colors.Black, color_1, bool_1: true);
                Smethod21(Smethod14("PART_NAME"), row20.Cells[1], Colors.Black, color_1, bool_0: true);
                row20.Cells[1].MergeRight = 1;
                Smethod21(Smethod14("PART_SIZE"), row20.Cells[3], Colors.Black, color_1, bool_0: true);
                Smethod21(ReportHelper.AppendWeightV2(Smethod14("PART_WEIGHT"), Configuration.GetConfiguration().MeasurementUnit), row20.Cells[4], Colors.Black, color_1, bool_0: true);
                Smethod21(Smethod14("PART_CUTTING_TIME"), row20.Cells[5], Colors.Black, color_1, bool_0: true);
                Smethod21(Smethod14("QNTY"), row20.Cells[6], Colors.Black, color_1, bool_0: true);
                Smethod21(ReportHelper.AppendUnitV2(Smethod14("PART_PERIMETER")), row20.Cells[7], Colors.Black, color_1, bool_0: true);
                Smethod21(Smethod14("PART_NOTE"), row20.Cells[8], Colors.Black, color_1, bool_0: true);
                Smethod21(Smethod14("PART_NOTE_1"), row20.Cells[9], Colors.Black, color_1, bool_0: true);
                List<PartSummary> list = [];
                NestedSheetSummary nestedSheetSummary = new();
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
                        PartSummary? partSummary = list.FirstOrDefault(partSummary_0 => Path.GetFileNameWithoutExtension(partSummary_0.Picture).Equals(Path.GetFileNameWithoutExtension(content.ShapesImgFilePaths[int_0]), StringComparison.Ordinal));
                        bool flag = false;
                        if (partSummary == null)
                        {
                            flag = true;
                            partSummary = new PartSummary();
                        }
                        partSummary.Page += flag ? (i + 1).ToString(CultureInfo.CurrentCulture) : (", " + (i + 1));
                        partSummary.Picture = content.ShapesImgFilePaths[int_0];
                        partSummary.PartName = partInfo.Name;
                        string text2 = partInfo.Width.ToString(".###", CultureInfo.CurrentCulture) + "X" + partInfo.Height.ToString(".###", CultureInfo.CurrentCulture);
                        if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
                        {
                            text2 = partInfo.Width.Round() + "X" + partInfo.Height.Round();
                        }
                        text2 = text2 + Environment.NewLine + partInfo.StrCirlceDiameters;
                        partSummary.Rectangle = text2;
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
                for (int num13 = 0; num13 < list.Count; num13++)
                {
                    PartSummary partSummary2 = list[num13];
                    Row row21 = table17.AddRow();
                    if (pdfExportSettings_0.ShowPartBarcodeCode && Utils.IsStringASCII(partSummary2.PartName))
                    {
                        Row row22 = table17.AddRow();
                        row21.Cells[0].MergeDown = 1;
                        row21.Cells[1].MergeDown = 1;
                        row21.Cells[2].MergeDown = 1;
                        row21.Cells[3].MergeDown = 1;
                        row21.Cells[4].MergeDown = 1;
                        row21.Cells[8].MergeDown = 1;
                        row21.Cells[9].MergeDown = 1;
                        row22.Cells[1].Borders.Bottom.Color = Colors.Black;
                        row22.Cells[1].Borders.Bottom.Width = float_0;
                        row22.Cells[9].Borders.Right.Color = Colors.Black;
                        row22.Cells[9].Borders.Right.Width = float_0;
                        row22.Cells[5].MergeRight = 2;
                        if (num13 == list.Count - 1)
                        {
                            row22.Cells[5].Borders.Bottom.Color = Colors.Black;
                            row22.Cells[5].Borders.Bottom.Width = float_0;
                        }
                        string text3 = Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, Guid.NewGuid() + ".bmp");
                        BarcodeHelper.GenerateBarcode((partSummary2.PartName.Length > 15) ? partSummary2.PartName[..15] : partSummary2.PartName, text3);
                        Smethod26(text3, 18, row22.Cells[5]);
                        if (nestingReport_0.Content[0].BarcodeImgFilePaths == null)
                        {
                            nestingReport_0.Content[0].BarcodeImgFilePaths = [];
                        }
                        nestingReport_0.Content[0].BarcodeImgFilePaths.Add(text3);
                    }
                    Smethod17(partSummary2.Page, row21.Cells[0]);
                    Smethod25(partSummary2.PartName, partSummary2.Picture, 17, row21.Cells[1], row21.Cells[2]);
                    row21.Cells[1].Borders.Bottom.Color = Colors.Black;
                    row21.Cells[1].Borders.Bottom.Width = float_0;
                    row21.Cells[2].Borders.Left.Color = Colors.White;
                    Smethod17(partSummary2.Rectangle, row21.Cells[3]);
                    Smethod17(partSummary2.NetWeight.ToString("N3", CultureInfo.CurrentCulture), row21.Cells[4]);
                    Smethod17(ReportHelper.AppendTime(partSummary2.CuttingTime), row21.Cells[5]);
                    Smethod17(partSummary2.Quantity.ToString(CultureInfo.CurrentCulture), row21.Cells[6]);
                    Smethod17(partSummary2.Perimeter.ToString("0.00", CultureInfo.CurrentCulture), row21.Cells[7]);
                    Smethod18(partSummary2.UserData, bool_0: true, 15, row21.Cells[8]);
                    Smethod18(partSummary2.UserData2, bool_0: true, 15, row21.Cells[9]);
                }
            }
            Smethod11(bool_0: false, section);
        }

        private static void Smethod11(bool bool_0, Section section_0)
        {
            Table table = Smethod8().Clone();
            if (bool_0)
            {
                section_0.PageSetup.DifferentFirstPageHeaderFooter = false;
                section_0.Footers.Primary.Add(table);
            }
            else
            {
                section_0.PageSetup.DifferentFirstPageHeaderFooter = true;
                section_0.Footers.FirstPage.Add(table);
                Smethod13(section_0);
            }
        }

        private static void Smethod13(Section section_0)
        {
            Paragraph paragraph = new();
            string text = string.Format(CultureInfo.CurrentCulture, "{0} : ", Smethod14("PAGE"));
            _ = paragraph.AddText(text);
            _ = paragraph.AddPageField();
            paragraph.Format.RightIndent = "1mm";
            paragraph.Format.Font.Name = "Arial MT";
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Font.Size = 7;
            paragraph.Format.Alignment = ParagraphAlignment.Right;
            section_0.Footers.Primary.Add(paragraph);
        }

        private static string Smethod14(string string_5)
        {
            return resourceManager_0.GetString(string_5, Thread.CurrentThread.CurrentUICulture);
        }

        private static void Smethod17(string string_5, Cell cell_0)
        {
            Smethod21(string_5, cell_0, Colors.Black);
        }

        private static void Smethod18(string string_5, bool bool_0, int int_1, Cell cell_0)
        {
            if (bool_0)
            {
                string_5 = Utils.WrapLargeWord(string_5, int_1);
            }
            Smethod21(string_5, cell_0, Colors.Black);
        }

        private static void Smethod19(string string_5, Cell cell_0, bool bool_0)
        {
            if (bool_0)
            {
                Smethod21(string_5, cell_0, Colors.Black, color_0, bool_0: true);
            }
            else
            {
                Smethod21(string_5, cell_0, Colors.Black);
            }
        }

        private static void Smethod20(string string_5, bool bool_0, int int_1, Cell cell_0, Color color_3, Color? nullable_0 = null, bool bool_1 = false)
        {
            if (bool_0)
            {
                string_5 = Utils.WrapLargeWord(string_5, int_1);
            }
            Smethod21(string_5, cell_0, color_3, nullable_0, bool_1);
        }

        private static void Smethod21(string string_5, Cell cell_0, Color color_3, Color? nullable_0 = null, bool bool_0 = false)
        {
            if (string.IsNullOrEmpty(string_5))
            {
                string_5 = "";
            }
            try
            {
                Paragraph paragraph = cell_0.AddParagraph();
                _ = paragraph.AddFormattedText(Convert.ToString(string_5), bool_0 ? TextFormat.Bold : TextFormat.NotBold);
                paragraph.Format.Font.Name = "Arial MT";
                paragraph.Format.Font.Size = 7;
                cell_0.Format.Alignment = ParagraphAlignment.Center;
                cell_0.VerticalAlignment = VerticalAlignment.Center;
                cell_0.Borders.Color = color_3;
                cell_0.Borders.Width = float_0;
                if (nullable_0.HasValue)
                {
                    cell_0.Shading.Color = nullable_0.Value;
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void Smethod22(string string_5, Cell cell_0, Color color_3, ParagraphAlignment paragraphAlignment_0, VerticalAlignment verticalAlignment_0, Color? nullable_0 = null, bool bool_0 = false, double double_0 = 7.0)
        {
            if (string.IsNullOrEmpty(string_5))
            {
                string_5 = "";
            }
            try
            {
                Paragraph paragraph = cell_0.AddParagraph();
                _ = paragraph.AddFormattedText(Convert.ToString(string_5), bool_0 ? TextFormat.Bold : TextFormat.NotBold);
                paragraph.Format.Font.Name = "Arial MT";
                paragraph.Format.Font.Size = double_0;
                cell_0.Format.Alignment = paragraphAlignment_0;
                cell_0.VerticalAlignment = verticalAlignment_0;
                cell_0.Borders.Color = color_3;
                cell_0.Borders.Width = float_0;
                if (nullable_0.HasValue)
                {
                    cell_0.Shading.Color = nullable_0.Value;
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void Smethod23(Cell cell_0, Color color_3, ParagraphAlignment paragraphAlignment_0, VerticalAlignment verticalAlignment_0, Color? nullable_0 = null)
        {
            try
            {
                string text = string.Format(CultureInfo.CurrentCulture, "{0} : ", Smethod14("PAGE"));
                Paragraph paragraph = cell_0.AddParagraph();
                _ = paragraph.AddText(text);
                _ = paragraph.AddPageField();
                paragraph.Format.RightIndent = "1mm";
                paragraph.Format.Font.Name = "Arial MT";
                paragraph.Format.Font.Bold = true;
                paragraph.Format.Font.Size = 7;
                paragraph.Format.Alignment = ParagraphAlignment.Right;
                cell_0.Format.Alignment = paragraphAlignment_0;
                cell_0.VerticalAlignment = verticalAlignment_0;
                cell_0.Borders.Color = color_3;
                cell_0.Borders.Width = float_0;
                if (nullable_0.HasValue)
                {
                    cell_0.Shading.Color = nullable_0.Value;
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void smethod_24(string string_5, Cell cell_0, Color color_3, ParagraphAlignment paragraphAlignment_0, VerticalAlignment verticalAlignment_0, Unit unit_0, Unit unit_1, Color? nullable_0 = null, bool bool_0 = false)
        {
            if (string.IsNullOrEmpty(string_5))
            {
                string_5 = "";
            }
            try
            {
                int num = 7;
                TextFrame textFrame = cell_0.AddTextFrame();
                textFrame.Height = unit_0;
                textFrame.Width = unit_1;
                textFrame.MarginLeft = (unit_1.Point / 2) - 7;
                textFrame.Orientation = TextOrientation.Upward;
                Paragraph paragraph = textFrame.AddParagraph();
                _ = paragraph.AddFormattedText(Convert.ToString(string_5), bool_0 ? TextFormat.Bold : TextFormat.NotBold);
                paragraph.Format.Font.Name = "Arial MT";
                paragraph.Format.Font.Size = num;
                paragraph.Format.Alignment = paragraphAlignment_0;
                paragraph.Format.LeftIndent = 0;
                paragraph.Format.RightIndent = 0;
                cell_0.Format.Alignment = paragraphAlignment_0;
                cell_0.VerticalAlignment = verticalAlignment_0;
                cell_0.Borders.Color = color_3;
                cell_0.Borders.Width = float_0;
                if (nullable_0.HasValue)
                {
                    cell_0.Shading.Color = nullable_0.Value;
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void Smethod25(string string_5, string string_6, int int_1, Cell cell_0, Cell cell_1)
        {
            try
            {
                Paragraph paragraph = cell_0.AddParagraph();
                paragraph.Format.LeftIndent = "0.5mm";
                Image image = paragraph.AddImage(string_6);
                image.Height = int_1;
                cell_0.VerticalAlignment = VerticalAlignment.Center;
                paragraph.Format.Borders.DistanceFromTop = 2;
                Smethod17(string_5, cell_1);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void Smethod26(string string_5, int int_1, Cell cell_0)
        {
            try
            {
                Paragraph paragraph = cell_0.AddParagraph();
                paragraph.Format.Alignment = ParagraphAlignment.Center;
                paragraph.Format.Borders.DistanceFromTop = 3;
                Image image = paragraph.AddImage(string_5);
                image.Height = int_1;
                image.LockAspectRatio = true;
                image.ScaleWidth = 3.5;
                cell_0.VerticalAlignment = VerticalAlignment.Center;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

    }
}
