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
    public class PdfHelper
    {
        static PdfHelper()
        {
            GlobalFontSettings.FontResolver = new PdfReportFontResolver();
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
                bitmap.Save(png, Avalonia.Media.Imaging.PngBitmapEncoderOptions.Default);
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
            [CompilerGenerated]
            private string string_0;

            [CompilerGenerated]
            private string string_1;

            [CompilerGenerated]
            private string string_2;

            [CompilerGenerated]
            private string string_3;

            [CompilerGenerated]
            private int int_0;

            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private TimeSpan timeSpan_0;

            [CompilerGenerated]
            private double double_1;

            [CompilerGenerated]
            private string string_4;

            [CompilerGenerated]
            private string string_5;

            [CompilerGenerated]
            private CommonEnums.eMeasurementUnit eMeasurementUnit_0;

            public string Page
            {
                [CompilerGenerated]
                get
                {
                    return string_0;
                }
                [CompilerGenerated]
                set
                {
                    string_0 = value;
                }
            }

            public string Picture
            {
                [CompilerGenerated]
                get
                {
                    return string_1;
                }
                [CompilerGenerated]
                set
                {
                    string_1 = value;
                }
            }

            public string PartName
            {
                [CompilerGenerated]
                get
                {
                    return string_2;
                }
                [CompilerGenerated]
                set
                {
                    string_2 = value;
                }
            }

            public string Rectangle
            {
                [CompilerGenerated]
                get
                {
                    return string_3;
                }
                [CompilerGenerated]
                set
                {
                    string_3 = value;
                }
            }

            public int Quantity
            {
                [CompilerGenerated]
                get
                {
                    return int_0;
                }
                [CompilerGenerated]
                set
                {
                    int_0 = value;
                }
            }

            public double NetWeight
            {
                [CompilerGenerated]
                get
                {
                    return double_0;
                }
                [CompilerGenerated]
                set
                {
                    double_0 = value;
                }
            }

            public TimeSpan CuttingTime
            {
                [CompilerGenerated]
                get
                {
                    return timeSpan_0;
                }
                [CompilerGenerated]
                set
                {
                    timeSpan_0 = value;
                }
            }

            public double Perimeter
            {
                [CompilerGenerated]
                get
                {
                    return double_1;
                }
                [CompilerGenerated]
                set
                {
                    double_1 = value;
                }
            }

            public string UserData
            {
                [CompilerGenerated]
                get
                {
                    return string_4;
                }
                [CompilerGenerated]
                set
                {
                    string_4 = value;
                }
            }

            public string UserData2
            {
                [CompilerGenerated]
                get
                {
                    return string_5;
                }
                [CompilerGenerated]
                set
                {
                    string_5 = value;
                }
            }

            public CommonEnums.eMeasurementUnit MeasurementUnit
            {
                [CompilerGenerated]
                get
                {
                    return eMeasurementUnit_0;
                }
                [CompilerGenerated]
                set
                {
                    eMeasurementUnit_0 = value;
                }
            }
        }

        public class NestedSheetSummary
        {
            [CompilerGenerated]
            private int int_0;

            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private double double_1;

            [CompilerGenerated]
            private double double_2;

            [CompilerGenerated]
            private TimeSpan timeSpan_0;

            [CompilerGenerated]
            private TimeSpan timeSpan_1;

            [CompilerGenerated]
            private TimeSpan timeSpan_2;

            [CompilerGenerated]
            private double double_3;

            [CompilerGenerated]
            private TimeSpan timeSpan_3;

            [CompilerGenerated]
            private TimeSpan timeSpan_4;

            [CompilerGenerated]
            private TimeSpan timeSpan_5;

            [CompilerGenerated]
            private TimeSpan timeSpan_6;

            [CompilerGenerated]
            private TimeSpan timeSpan_7;

            [CompilerGenerated]
            private TimeSpan timeSpan_8;

            [CompilerGenerated]
            private int int_1;

            [CompilerGenerated]
            private double double_4;

            [CompilerGenerated]
            private double double_5;

            public int TotalSheetsPiericing
            {
                [CompilerGenerated]
                get
                {
                    return int_0;
                }
                [CompilerGenerated]
                set
                {
                    int_0 = value;
                }
            }

            public double TotalReusableSheetsWeight
            {
                [CompilerGenerated]
                get
                {
                    return double_0;
                }
                [CompilerGenerated]
                set
                {
                    double_0 = value;
                }
            }

            public double TotalWasteSheetsWeight
            {
                [CompilerGenerated]
                get
                {
                    return double_1;
                }
                [CompilerGenerated]
                set
                {
                    double_1 = value;
                }
            }

            public double TotalSheetsWeight
            {
                [CompilerGenerated]
                get
                {
                    return double_2;
                }
                [CompilerGenerated]
                set
                {
                    double_2 = value;
                }
            }

            public TimeSpan TotalPiercingTime
            {
                [CompilerGenerated]
                get
                {
                    return timeSpan_0;
                }
                [CompilerGenerated]
                set
                {
                    timeSpan_0 = value;
                }
            }

            public TimeSpan TotalLeadInOutTime
            {
                [CompilerGenerated]
                get
                {
                    return timeSpan_1;
                }
                [CompilerGenerated]
                set
                {
                    timeSpan_1 = value;
                }
            }

            public TimeSpan TotalRapidTraverseTime
            {
                [CompilerGenerated]
                get
                {
                    return timeSpan_2;
                }
                [CompilerGenerated]
                set
                {
                    timeSpan_2 = value;
                }
            }

            public double TotalCuttingPathLength
            {
                [CompilerGenerated]
                get
                {
                    return double_3;
                }
                [CompilerGenerated]
                set
                {
                    double_3 = value;
                }
            }

            public TimeSpan TotalExraCuttingLoopTime
            {
                [CompilerGenerated]
                get
                {
                    return timeSpan_3;
                }
                [CompilerGenerated]
                set
                {
                    timeSpan_3 = value;
                }
            }

            public TimeSpan TotalExraCuttingMicroJointTime
            {
                [CompilerGenerated]
                get
                {
                    return timeSpan_4;
                }
                [CompilerGenerated]
                set
                {
                    timeSpan_4 = value;
                }
            }

            public TimeSpan TotalExraCuttingCommonLinesTime
            {
                [CompilerGenerated]
                get
                {
                    return timeSpan_5;
                }
                [CompilerGenerated]
                set
                {
                    timeSpan_5 = value;
                }
            }

            public TimeSpan TotalExraCuttingMarkingTime
            {
                [CompilerGenerated]
                get
                {
                    return timeSpan_6;
                }
                [CompilerGenerated]
                set
                {
                    timeSpan_6 = value;
                }
            }

            public TimeSpan TotalPartCuttingTime
            {
                [CompilerGenerated]
                get
                {
                    return timeSpan_7;
                }
                [CompilerGenerated]
                set
                {
                    timeSpan_7 = value;
                }
            }

            public TimeSpan TotalCuttingTime
            {
                [CompilerGenerated]
                get
                {
                    return timeSpan_8;
                }
                [CompilerGenerated]
                set
                {
                    timeSpan_8 = value;
                }
            }

            public int TotalUsedSheets
            {
                [CompilerGenerated]
                get
                {
                    return int_1;
                }
                [CompilerGenerated]
                set
                {
                    int_1 = value;
                }
            }

            public double TotalPartsWeight
            {
                [CompilerGenerated]
                get
                {
                    return double_4;
                }
                [CompilerGenerated]
                set
                {
                    double_4 = value;
                }
            }

            public double TotalMarkingCuttingLength
            {
                [CompilerGenerated]
                get
                {
                    return double_5;
                }
                [CompilerGenerated]
                set
                {
                    double_5 = value;
                }
            }
        }

        private const string string_3 = "dd MMMM yyyy '/' HH:mm";
        private static readonly float float_0 = 0.3f;

        private static Color color_0 = new(217, 217, 217);

        private static Color color_1 = new(166, 166, 166);

        private static Color color_2 = new(192, 192, 192);

        private static ResourceManager resourceManager_0 = CustomResourceManager.PDFResourceManager();

        public static bool SavePdfSheetBySheet(string string_5, NestingReport nestingReport_0, PdfExportSettings pdfExportSettings_0, bool bool_0, Func<int, string> func_3)
        {
            if (nestingReport_0.Content.IsNullOrEmpty())
            {
                return false;
            }
            try
            {
                string directoryName = Path.GetDirectoryName(string_5);
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_5);
                int num = nestingReport_0.Content.Select((NestingReportSheet nestingReportSheet_0) => nestingReportSheet_0.EssiFileName).Distinct().Count();
                bool flag = num == 1;
                for (int num2 = 0; num2 < nestingReport_0.Content.Count; num2++)
                {
                    Document document = new();
                    Section section_ = document.AddSection();
                    NestingReportHeader nestingReportHeader = nestingReport_0.Headers[num2];
                    NestingReportSheet nestingReportSheet = nestingReport_0.Content[num2];
                    nestingReportHeader.FileName = nestingReportSheet.EssiFileName;
                    string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(nestingReportHeader.FileName);
                    string empty = string.Empty;
                    if (flag)
                    {
                        if (func_3 == null)
                        {
                            string text = $"{GenerateFileNameOnly(pdfExportSettings_0, fileNameWithoutExtension2, num2, bool_0)}.pdf";
                            empty = Path.Combine(directoryName, text);
                            nestingReportHeader.FileName = text;
                        }
                        else
                        {
                            empty = (num2 != 0) ? func_3(num2) : string_5;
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
                    smethod_2(nestingReportHeader, nestingReportSheet, section_);
                    smethod_6(nestingReportSheet, pdfExportSettings_0, section_);
                    smethod_1(section_);
                    smethod_11(!pdfExportSettings_0.SavePdfSeparately, section_);
                    PdfDocumentRenderer pdfDocumentRenderer = new();
                    pdfDocumentRenderer.Document = document;
                    PdfDocumentRenderer pdfDocumentRenderer2 = pdfDocumentRenderer;
                    pdfDocumentRenderer2.RenderDocument();
                    pdfDocumentRenderer2.PdfDocument.Save(empty);
                }
                if (pdfExportSettings_0.ShowTotalCutList || pdfExportSettings_0.ShowTotalJobList)
                {
                    Document document2 = new();
                    smethod_10(nestingReport_0, nestingReport_0.Headers.First().LogoPath, document2, pdfExportSettings_0);
                    PdfDocumentRenderer pdfDocumentRenderer3 = new();
                    pdfDocumentRenderer3.Document = document2;
                    PdfDocumentRenderer pdfDocumentRenderer4 = pdfDocumentRenderer3;
                    pdfDocumentRenderer4.RenderDocument();
                    string path = Path.Combine(directoryName, $"{fileNameWithoutExtension}{pdfExportSettings_0.SymbolBetweenFileNameAndNumber}JobSummary.pdf");
                    pdfDocumentRenderer4.PdfDocument.Save(path);
                }
                if (HasAnyBevelPartInformation(nestingReport_0))
                {
                    Document document3 = new();
                    smethod_9(nestingReport_0, nestingReport_0.Headers.First().LogoPath, document3, pdfExportSettings_0);
                    PdfDocumentRenderer pdfDocumentRenderer5 = new();
                    pdfDocumentRenderer5.Document = document3;
                    PdfDocumentRenderer pdfDocumentRenderer6 = pdfDocumentRenderer5;
                    pdfDocumentRenderer6.RenderDocument();
                    string path2 = Path.Combine(directoryName, $"{fileNameWithoutExtension}{pdfExportSettings_0.SymbolBetweenFileNameAndNumber}BevelSummary.pdf");
                    pdfDocumentRenderer6.PdfDocument.Save(path2);
                }
                try
                {
                    for (int num3 = 0; num3 < nestingReport_0.Content.Count; num3++)
                    {
                        File.Delete(nestingReport_0.Content[num3].Nesting);
                        nestingReport_0.Content.ForEach((NestingReportSheet nestingReportSheet_0) =>
                        {
                            nestingReportSheet_0.ShapesImgFilePaths.ForEach(File.Delete);
                        });
                        Utils.DeleteFiles(nestingReport_0.Content[num3].BarcodeImgFilePaths);
                        nestingReport_0.Content[num3].BarcodeImgFilePaths = null;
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

        public static string GenerateFileNameOnly(PdfExportSettings pdfExportSettings_0, string string_5, int int_1, bool bool_0)
        {
            if (bool_0 && (int_1 != 0 || !pdfExportSettings_0.IsExcludeFirstFileFromCounting))
            {
                int num = pdfExportSettings_0.FileCounterV7 + int_1;
                return string_5 + pdfExportSettings_0.SymbolBetweenFileNameAndNumber + num;
            }
            return string_5;
        }

        public static bool CreateSheetPlan(string string_5, NestingReport nestingReport_0, PdfExportSettings pdfExportSettings_0)
        {
            if (nestingReport_0.Content.IsNullOrEmpty())
            {
                return false;
            }
            try
            {
                Document document = new();
                if (pdfExportSettings_0.ShowTotalCutList || pdfExportSettings_0.ShowTotalJobList)
                {
                    smethod_10(nestingReport_0, nestingReport_0.Headers.IsNullOrEmpty() ? string.Empty : nestingReport_0.Headers.First().LogoPath, document, pdfExportSettings_0);
                }
                for (int i = 0; i < nestingReport_0.Content.Count; i++)
                {
                    Section section = document.AddSection();
                    nestingReport_0.Headers[i].FileName = nestingReport_0.Content[i].EssiFileName;
                    smethod_1(section);
                    smethod_2(nestingReport_0.Headers[i], nestingReport_0.Content[i], section);
                    smethod_6(nestingReport_0.Content[i], pdfExportSettings_0, section);
                    if (i == 0 && !pdfExportSettings_0.ShowTotalCutList && !pdfExportSettings_0.ShowTotalJobList)
                    {
                        smethod_11(pdfExportSettings_0.SavePdfSeparately, section);
                        continue;
                    }
                    section.PageSetup.DifferentFirstPageHeaderFooter = false;
                    smethod_13(section);
                }
                smethod_9(nestingReport_0, nestingReport_0.Headers.First().LogoPath, document, pdfExportSettings_0);
                PdfDocumentRenderer pdfDocumentRenderer = new();
                pdfDocumentRenderer.Document = document;
                PdfDocumentRenderer pdfDocumentRenderer2 = pdfDocumentRenderer;
                pdfDocumentRenderer2.RenderDocument();
                pdfDocumentRenderer2.PdfDocument.Save(string_5);
                try
                {
                    for (int j = 0; j < nestingReport_0.Content.Count; j++)
                    {
                        File.Delete(nestingReport_0.Content[j].Nesting);
                        nestingReport_0.Content.ForEach((NestingReportSheet nestingReportSheet_0) =>
                        {
                            nestingReportSheet_0.ShapesImgFilePaths.ForEach(File.Delete);
                        });
                        Utils.DeleteFiles(nestingReport_0.Content[j].BarcodeImgFilePaths);
                        nestingReport_0.Content[j].BarcodeImgFilePaths = null;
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

        private static void smethod_1(Section section_0)
        {
            section_0.PageSetup.PageFormat = PageFormat.A4;
            section_0.PageSetup.TopMargin = "2.3mm";
            section_0.PageSetup.LeftMargin = "2mm";
            section_0.PageSetup.RightMargin = "2mm";
            section_0.PageSetup.FooterDistance = "1mm";
            section_0.PageSetup.BottomMargin = "14mm";
        }

        private static void smethod_2(NestingReportHeader nestingReportHeader_0, NestingReportSheet nestingReportSheet_0, Section section_0)
        {
            Table table = section_0.AddTable();
            table.AddColumn("105mm");
            table.AddColumn("103mm");
            table.AddRow();
            Cell cell = table.Rows[0].Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Center;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(GetReportLogo(nestingReportHeader_0.LogoPath));
            image.Height = "13mm";
            Cell cell2 = table.Rows[0].Cells[1];
            smethod_21(DateTime.Now.ToString(string_3, Thread.CurrentThread.CurrentUICulture), cell2, Colors.White);
            cell2.Format.Alignment = ParagraphAlignment.Right;
            cell2.Format.Borders.DistanceFromTop = 1;
            Table table2 = section_0.AddTable();
            table2.LeftPadding = 0;
            table2.RightPadding = 0;
            table2.TopPadding = 0;
            table2.AddColumn(60);
            table2.AddColumn(83);
            table2.AddColumn(76);
            table2.AddColumn(27);
            table2.AddColumn(52);
            table2.AddColumn(44);
            table2.AddColumn(61);
            table2.AddColumn(61);
            table2.AddColumn(61);
            table2.AddColumn(59);
            Row row = table2.AddRow();
            row.Height = 13;
            smethod_19(smethod_14("CUSTOMER_NAME"), row.Cells[0], bool_0: true);
            Cell cell3 = row.Cells[1];
            smethod_17(nestingReportHeader_0.CustomerName, cell3);
            cell3.MergeRight = 2;
            smethod_19(smethod_14("MACHINE_TYPE"), row.Cells[4], bool_0: true);
            smethod_17(nestingReportHeader_0.MachineName, row.Cells[5]);
            smethod_19(smethod_14("FILE_NAME"), row.Cells[6], bool_0: true);
            Cell cell4 = row.Cells[7];
            smethod_17(nestingReportHeader_0.FileName, cell4);
            cell4.MergeRight = 2;
            Row row2 = table2.AddRow();
            row2.Height = 13;
            smethod_19(smethod_14("SHEET_SIZE"), row2.Cells[0], bool_0: true);
            smethod_17(ReportHelper.AppendUnit((nestingReportHeader_0.SheetWidth.ToString("#.##").Replace(" ", "") + "X" + nestingReportHeader_0.SheetHeight.ToString("#.##")).Replace(" ", "")), row2.Cells[1]);
            smethod_19(smethod_14("REPEAT_SHEET_NO"), row2.Cells[2], bool_0: true);
            smethod_17(Convert.ToString(nestingReportHeader_0.Repeats), row2.Cells[3]);
            smethod_19(ReportHelper.AppendUnitV2(smethod_14("THICKNESS")), row2.Cells[4], bool_0: true);
            smethod_17(nestingReportHeader_0.SheetThickness, row2.Cells[5]);
            smethod_19(smethod_14("AMPERAGE"), row2.Cells[6], bool_0: true);
            smethod_17(nestingReportHeader_0.SheetAmperage, row2.Cells[7]);
            smethod_19(smethod_14("MATERIAL"), row2.Cells[8], bool_0: true);
            smethod_17(nestingReportHeader_0.SheetMaterial, row2.Cells[9]);
            Row row3 = table2.AddRow();
            row3.Height = 13;
            smethod_19(smethod_14("LEFT_EDGE"), row3.Cells[0], bool_0: true);
            smethod_17(ReportHelper.AppendUnit(nestingReportSheet_0.LeftMargin.ToString()), row3.Cells[1]);
            smethod_19(smethod_14("RIGHT_EDGE"), row3.Cells[2], bool_0: true);
            smethod_17(ReportHelper.AppendUnit(nestingReportSheet_0.RightMargin.ToString()), row3.Cells[3]);
            smethod_19(smethod_14("BOTTOM_EDGE"), row3.Cells[4], bool_0: true);
            smethod_17(ReportHelper.AppendUnit(nestingReportSheet_0.BottomMargin.ToString()), row3.Cells[5]);
            smethod_19(smethod_14("TOP_EDGE"), row3.Cells[6], bool_0: true);
            smethod_17(ReportHelper.AppendUnit(nestingReportSheet_0.TopMargin.ToString()), row3.Cells[7]);
            smethod_19(smethod_14("PART_SPACING"), row3.Cells[8], bool_0: true);
            smethod_17(ReportHelper.AppendUnit(nestingReportSheet_0.DistanceBetweenShapes.ToString()), row3.Cells[9]);
        }

        private static Table smethod_3(Section section_0)
        {
            Table table = section_0.AddTable();
            table.LeftPadding = 0;
            string text = "0.75mm";
            table.AddColumn("40mm");
            table.AddColumn(text);
            table.AddColumn("30mm");
            table.AddColumn("54.5mm");
            table.AddColumn("40mm");
            table.AddColumn(text);
            table.AddColumn("40mm");
            return table;
        }

        private static Table smethod_4(Section section_0)
        {
            Table table = section_0.AddTable();
            table.LeftPadding = 0;
            string text = "0.75mm";
            table.AddColumn("40mm");
            table.AddColumn(text);
            table.AddColumn("30mm");
            table.AddColumn("54.5mm");
            table.AddColumn("45mm");
            table.AddColumn(text);
            table.AddColumn("35mm");
            return table;
        }

        private static void smethod_5(Section section_0, Unit unit_0)
        {
            TextFrame textFrame = section_0.AddTextFrame();
            textFrame.Height = unit_0;
        }

        private static void smethod_6(NestingReportSheet nestingReportSheet_0, PdfExportSettings pdfExportSettings_0, Section section_0)
        {
            smethod_5(section_0, 10);
            Table table = section_0.AddTable();
            table.LeftPadding = 0;
            table.AddColumn("206mm");
            Row row = table.AddRow();
            Cell cell = row.Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Bottom;
            cell.Borders.Color = Colors.Black;
            cell.Borders.Width = float_0;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(nestingReportSheet_0.Nesting);
            image.Width = "206mm";
            smethod_5(section_0, 8);
            new Dictionary<string, string>();
            Math.Round(nestingReportSheet_0.SheetWeight, 4);
            _ = nestingReportSheet_0.TotalPartsWeight;
            double value = nestingReportSheet_0.TotalCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.MicroJointCuttingTime.TotalSeconds - nestingReportSheet_0.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
            TimeSpan timeSpan_ = TimeSpan.FromSeconds(value);
            DisplayTimeDetails displayTimeDetails = new(nestingReportSheet_0.PiercingTime, nestingReportSheet_0.LeadInLeadOutTime, timeSpan_, nestingReportSheet_0.RapidTraversingTime, nestingReportSheet_0.ExtraTime.LoopsCuttingTime, nestingReportSheet_0.ExtraTime.MicroJointCuttingTime, nestingReportSheet_0.ExtraTime.CommonConsiderLinesCuttingTime, nestingReportSheet_0.MarkingTime);
            int num = 10;
            int num2 = 10;
            smethod_5(section_0, 2);
            smethod_5(section_0, 2);
            if (pdfExportSettings_0.ShowPartCuttingTime.Value)
            {
                Table table2 = smethod_3(section_0);
                Row row2 = table2.AddRow();
                row2.Height = num2;
                row2.Cells[0].Format.LeftIndent = "1mm";
                row2.Cells[2].Format.LeftIndent = "1mm";
                row2.Cells[4].Format.LeftIndent = "1mm";
                row2.Cells[6].Format.LeftIndent = "1mm";
                smethod_22(string.Format("{0} {1}", smethod_14("PART_CUTTING_TIME"), "="), row2.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(ReportHelper.AppendTime(displayTimeDetails.TotalPartCuttingTime, bool_0: false), row2.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                smethod_22(string.Format("{0} {1}", smethod_14("TOTAL_PIERCING"), "="), row2.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(nestingReportSheet_0.PiercingNo.ToString(), row2.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            }
            smethod_5(section_0, 2);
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
            smethod_22(string.Format("{0} {1}", smethod_14("TOTAL_PIERCING_TIME"), "="), row3.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
            smethod_22(ReportHelper.AppendTime(displayTimeDetails.TotalPiercingTime, bool_0: false), row3.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            smethod_22(string.Format("{0} {1}", ReportHelper.AppendWeightV2(smethod_14("TOTAL_PARTS_WEIGHT"), nestingReportSheet_0.MeasurementUnit), "="), row3.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
            smethod_22(string.Format("{0} (% {1})", num5.ToString("0.00"), num9.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row3.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            smethod_5(section_0, 2);
            if (pdfExportSettings_0.ShowLeadInOutCuttingTime.Value)
            {
                Table table4 = smethod_3(section_0);
                Row row4 = table4.AddRow();
                row4.Height = num2;
                row4.Cells[0].Format.LeftIndent = "1mm";
                row4.Cells[2].Format.LeftIndent = "1mm";
                row4.Cells[4].Format.LeftIndent = "1mm";
                row4.Cells[6].Format.LeftIndent = "1mm";
                smethod_22(string.Format("{0} {1}", smethod_14("LEAD_IN_OUT_TIME"), "="), row4.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(ReportHelper.AppendTime(displayTimeDetails.TotalLeadInOutTime, bool_0: false), row4.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                smethod_22(string.Format("{0} {1}", ReportHelper.AppendWeightV2(smethod_14("REUSABLE"), nestingReportSheet_0.MeasurementUnit), "="), row4.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(string.Format("{0} (% {1})", num7.ToString("0.00"), num10.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row4.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            }
            smethod_5(section_0, 2);
            if (pdfExportSettings_0.ShowRapidTraverseTime.Value)
            {
                Table table5 = smethod_3(section_0);
                Row row5 = table5.AddRow();
                row5.Height = num2;
                row5.Cells[0].Format.LeftIndent = "1mm";
                row5.Cells[2].Format.LeftIndent = "1mm";
                row5.Cells[4].Format.LeftIndent = "1mm";
                row5.Cells[6].Format.LeftIndent = "1mm";
                smethod_22(string.Format("{0} {1}", smethod_14("RAPID_TRAVERSE_TIME"), "="), row5.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(ReportHelper.AppendTime(displayTimeDetails.TotalRapidTraverseTime, bool_0: false), row5.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                smethod_22(string.Format("{0} {1}", ReportHelper.AppendWeightV2(smethod_14("SCRAP"), nestingReportSheet_0.MeasurementUnit), "="), row5.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(string.Format("{0} (% {1})", num6.ToString("0.00"), num11.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row5.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            }
            smethod_5(section_0, 2);
            Table table6 = section_0.AddTable();
            table6.LeftPadding = 0;
            table6.TopPadding = 0;
            string text = "0.75mm";
            table6.AddColumn("70.75mm");
            table6.AddColumn("55.7mm");
            table6.AddColumn("80.75mm");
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
                table7.AddColumn("12mm");
                table7.AddColumn("28mm");
                table7.AddColumn(text);
                table7.AddColumn("30mm");
                Row row7 = table7.AddRow();
                row7.Height = num2;
                row7.Cells[0].Format.LeftIndent = "1mm";
                row7.Cells[1].Format.LeftIndent = "1mm";
                row7.Cells[3].Format.LeftIndent = "1mm";
                smethod_22(smethod_14("LOOPS"), row7.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(ReportHelper.AppendTime(displayTimeDetails.TotalLoopsCuttingTime, bool_0: false), row7.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                Row row8 = table7.AddRow();
                row8.Height = num2;
                row8.Cells[0].Format.LeftIndent = "1mm";
                row8.Cells[1].Format.LeftIndent = "1mm";
                row8.Cells[3].Format.LeftIndent = "1mm";
                smethod_22(smethod_14("MICROJOINT"), row8.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(ReportHelper.AppendTime(displayTimeDetails.TotalMicroJointCuttingTime, bool_0: false), row8.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                Row row9 = table7.AddRow();
                row9.Height = num2;
                row9.Cells[0].Format.LeftIndent = "1mm";
                row9.Cells[1].Format.LeftIndent = "1mm";
                row9.Cells[3].Format.LeftIndent = "1mm";
                smethod_22(smethod_14("COMMON_LINES"), row9.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(ReportHelper.AppendTime(displayTimeDetails.TotalCommoncutLinesCuttingTime, bool_0: false), row9.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                Row row10 = table7.AddRow();
                row10.Height = num2;
                row10.Cells[0].Format.LeftIndent = "1mm";
                row10.Cells[1].Format.LeftIndent = "1mm";
                row10.Cells[3].Format.LeftIndent = "1mm";
                smethod_22(smethod_14("MARKING"), row10.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(ReportHelper.AppendTime(displayTimeDetails.TotalMarkingTime, bool_0: false), row10.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                row7.Cells[0].MergeDown = 3;
                smethod_24(string.Format("{0} =", smethod_14("EXTRA_CUTTING_TIME")), row7.Cells[0], Colors.Black, ParagraphAlignment.Center, VerticalAlignment.Center, 50, row7.Cells[0].Column.Width, color_2, bool_0: true);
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
                table8.AddColumn("40mm");
                table8.AddColumn(text);
                table8.AddColumn("30mm");
                Row row11 = table8.AddRow();
                row11.Height = num2;
                row11.Cells[0].Format.LeftIndent = "1mm";
                row11.Cells[2].Format.LeftIndent = "1mm";
                smethod_22(string.Format("{0} {1}", smethod_14("TOTAL_CUTTING_TIME"), "="), row11.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool_0: false), row11.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            }
            TextFrame textFrame3 = row6.Cells[2].AddTextFrame();
            textFrame3.Height = row6.Cells[2].Row.Height;
            textFrame3.Width = row6.Cells[2].Column.Width;
            Table table9 = textFrame3.AddTable();
            table9.AddColumn("40mm");
            table9.AddColumn(text);
            table9.AddColumn("40mm");
            Row row12 = table9.AddRow();
            row12.Height = num2;
            smethod_22(string.Format("{0} {1}", ReportHelper.AppendWeightV2(smethod_14("TOTAL_SHEET_WEIGHT"), nestingReportSheet_0.MeasurementUnit), "="), row12.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
            smethod_22(num8.ToString("0.00"), row12.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            Table table10 = textFrame3.AddTable();
            table10.Rows.HeightRule = RowHeightRule.Exactly;
            table10.AddColumn("40mm");
            table10.AddColumn(text);
            table10.AddColumn("40mm");
            Row row13 = table10.AddRow();
            row13.Height = 2;
            smethod_22($"{string.Empty}", row13.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            smethod_22(string.Empty, row13.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            Table table11 = textFrame3.AddTable();
            table11.AddColumn("40mm");
            table11.AddColumn(text);
            table11.AddColumn("40mm");
            Row row14 = table11.AddRow();
            row14.Height = num2;
            smethod_22(string.Format("{0} ({1}) {2}", smethod_14("CUTTING_PATH_LENGTH"), Configuration.GetConfiguration().MeasurementUnit.ToString().ToLowerInvariant(), "="), row14.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
            smethod_22(nestingReportSheet_0.CuttingLength.ToString("0.00"), row14.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            Table table12 = textFrame3.AddTable();
            table12.Rows.HeightRule = RowHeightRule.Exactly;
            table12.AddColumn("40mm");
            table12.AddColumn(text);
            table12.AddColumn("40mm");
            Row row15 = table12.AddRow();
            row15.Height = 2;
            smethod_22($"{string.Empty}", row15.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            smethod_22(string.Empty, row15.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            Table table13 = textFrame3.AddTable();
            table13.AddColumn("40mm");
            table13.AddColumn(text);
            table13.AddColumn("40mm");
            Row row16 = table13.AddRow();
            row16.Height = num2;
            smethod_22(string.Format("{0} ({1}) {2}", smethod_14("MARKING_PATH_LENGTH"), Configuration.GetConfiguration().MeasurementUnit.ToString().ToLowerInvariant(), "="), row16.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
            smethod_22(nestingReportSheet_0.MarkingCuttingLength.ToString("0.00"), row16.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            if (pdfExportSettings_0.ShowExtraCutting)
            {
                smethod_5(section_0, 2);
                Table table14 = smethod_3(section_0);
                Row row17 = table14.AddRow();
                row17.Height = num2;
                row17.Cells[0].Format.LeftIndent = "1mm";
                row17.Cells[2].Format.LeftIndent = "1mm";
                row17.Cells[4].Format.LeftIndent = "1mm";
                row17.Cells[6].Format.LeftIndent = "1mm";
                smethod_22(string.Format("{0} {1}", smethod_14("TOTAL_CUTTING_TIME"), "="), row17.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                smethod_22(ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool_0: false), row17.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
            }
            smethod_5(section_0, 2);
            smethod_5(section_0, 10);
            smethod_5(section_0, 10);
            smethod_5(section_0, 10);
            Table table15 = section_0.AddTable();
            table15.LeftPadding = 0;
            table15.AddColumn("35");
            table15.AddColumn("30");
            table15.AddColumn("100");
            table15.AddColumn("64");
            table15.AddColumn("35");
            table15.AddColumn("65");
            table15.AddColumn("40");
            table15.AddColumn("85");
            table15.AddColumn("65");
            table15.AddColumn("65");
            Row row18 = table15.AddRow();
            row18.Height = 13;
            smethod_20(smethod_14("PART_NO"), bool_0: true, 5, row18.Cells[0], Colors.Black, color_1, bool_1: true);
            smethod_21(smethod_14("PART_NAME"), row18.Cells[1], Colors.Black, color_1, bool_0: true);
            row18.Cells[1].MergeRight = 1;
            smethod_21(smethod_14("PART_SIZE"), row18.Cells[3], Colors.Black, color_1, bool_0: true);
            smethod_21(ReportHelper.AppendWeightV2(smethod_14("PART_WEIGHT"), nestingReportSheet_0.MeasurementUnit), row18.Cells[4], Colors.Black, color_1, bool_0: true);
            smethod_21(smethod_14("PART_CUTTING_TIME"), row18.Cells[5], Colors.Black, color_1, bool_0: true);
            smethod_21(smethod_14("QNTY"), row18.Cells[6], Colors.Black, color_1, bool_0: true);
            smethod_21(ReportHelper.AppendUnitV2(smethod_14("PART_PERIMETER")), row18.Cells[7], Colors.Black, color_1, bool_0: true);
            smethod_21(smethod_14("PART_NOTE"), row18.Cells[8], Colors.Black, color_1, bool_0: true);
            smethod_21(smethod_14("PART_NOTE_1"), row18.Cells[9], Colors.Black, color_1, bool_0: true);
            if (pdfExportSettings_0.ShowPartBarcodeCode)
            {
                nestingReportSheet_0.BarcodeImgFilePaths = new List<string>();
            }
            for (int i = 0; i < nestingReportSheet_0.Parts.Count; i++)
            {
                string name = nestingReportSheet_0.Parts[i].Name;
                Row row19 = table15.AddRow();
                smethod_17((i + 1).ToString(), row19.Cells[0]);
                smethod_25(name, nestingReportSheet_0.ShapesImgFilePaths[i], 17, row19.Cells[1], row19.Cells[2]);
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
                    BarcodeHelper.GenerateBarcode((name.Length > 15) ? name.Substring(0, 15) : name, text2);
                    smethod_26(text2, 18, row20.Cells[5]);
                    nestingReportSheet_0.BarcodeImgFilePaths.Add(text2);
                }
                row19.Cells[2].Borders.Left.Color = Colors.White;
                string text3 = nestingReportSheet_0.Parts[i].Width.ToString(".##") + "X" + nestingReportSheet_0.Parts[i].Height.ToString(".##");
                if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.eMeasurementUnit.MM)
                {
                    text3 = nestingReportSheet_0.Parts[i].Width.Round() + "X" + nestingReportSheet_0.Parts[i].Height.Round();
                }
                text3 = text3 + Environment.NewLine + nestingReportSheet_0.Parts[i].StrCirlceDiameters;
                smethod_17(text3, row19.Cells[3]);
                smethod_17(nestingReportSheet_0.Parts[i].NetWeight.ToString("0.000"), row19.Cells[4]);
                smethod_17(ReportHelper.AppendTime(nestingReportSheet_0.Parts[i].CuttingTime), row19.Cells[5]);
                smethod_17(nestingReportSheet_0.Parts[i].Quantity.ToString(), row19.Cells[6]);
                smethod_17(nestingReportSheet_0.Parts[i].Perimeter.ToString("0.00"), row19.Cells[7]);
                smethod_18(nestingReportSheet_0.Parts[i].Note, bool_0: true, 15, row19.Cells[8]);
                smethod_18(nestingReportSheet_0.Parts[i].Note1, bool_0: true, 15, row19.Cells[9]);
            }
            _ = pdfExportSettings_0.ShowExtraCutting;
            Row row21 = table15.AddRow();
            row21.Height = 20;
            smethod_19(smethod_14("TOTAL"), row21.Cells[0], bool_0: true);
            smethod_19("", row21.Cells[1], bool_0: true);
            row21.Cells[1].Borders.Right.Color = color_0;
            smethod_19("", row21.Cells[2], bool_0: true);
            smethod_19("", row21.Cells[3], bool_0: true);
            smethod_19(nestingReportSheet_0.TotalPartsWeight.ToString("0.000"), row21.Cells[4], bool_0: true);
            smethod_19(ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, bool_0: false), row21.Cells[5], bool_0: true);
            smethod_19("", row21.Cells[6], bool_0: true);
            smethod_19(nestingReportSheet_0.CuttingLength.ToString("0.00"), row21.Cells[7], bool_0: true);
            smethod_19("", row21.Cells[8], bool_0: true);
            smethod_19("", row21.Cells[9], bool_0: true);
            if (pdfExportSettings_0.ShowCuttingCost && nestingReportSheet_0.TotalCuttingCost.Round(2) > 0.0)
            {
                smethod_5(section_0, 2);
                Table table16 = section_0.AddTable();
                table16.LeftPadding = 1;
                table16.AddColumn("370");
                table16.AddColumn("150");
                table16.AddColumn("65");
                string arg = smethod_14("CUTTING_COST");
                string arg2 = smethod_14("METAL_COST");
                string arg3 = smethod_14("SCRAP_METAL_COST");
                string arg4 = smethod_14("TOTAL_COST");
                string name2 = Thread.CurrentThread.CurrentUICulture.Name;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(nestingReportSheet_0.CurrencyCulture);
                Thread.CurrentThread.CurrentUICulture.NumberFormat.CurrencyDecimalSeparator = ".";
                Thread.CurrentThread.CurrentUICulture.NumberFormat.CurrencyGroupSeparator = ",";
                Row row22 = table16.AddRow();
                row22.Height = num;
                row22.Cells[1].Format.LeftIndent = "1mm";
                row22.Cells[2].Format.LeftIndent = "1mm";
                smethod_22(string.Format("{0} {1}", arg, "="), row22.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_1, bool_0: true);
                smethod_22(nestingReportSheet_0.CuttingCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture), row22.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, color_1, bool_0: true);
                Row row23 = table16.AddRow();
                row23.Height = num;
                row23.Cells[1].Format.LeftIndent = "1mm";
                row23.Cells[2].Format.LeftIndent = "1mm";
                smethod_22(string.Format("{0} {1}", arg2, "="), row23.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_1, bool_0: true);
                smethod_22(nestingReportSheet_0.MetalCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture), row23.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, color_1, bool_0: true);
                Row row24 = table16.AddRow();
                row24.Height = num;
                row24.Cells[1].Format.LeftIndent = "1mm";
                row24.Cells[2].Format.LeftIndent = "1mm";
                smethod_22(string.Format("{0} {1}", arg3, "="), row24.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_1, bool_0: true);
                smethod_22(nestingReportSheet_0.ScrapMetalCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture), row24.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, color_1, bool_0: true);
                if (pdfExportSettings_0.ShowTotalCutList)
                {
                    Row row25 = table16.AddRow();
                    row25.Height = num;
                    row25.Cells[1].Format.LeftIndent = "1mm";
                    row25.Cells[2].Format.LeftIndent = "1mm";
                    smethod_22(string.Format("{0} {1}", arg4, "="), row25.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_1, bool_0: true);
                    smethod_22(nestingReportSheet_0.TotalCuttingCost.Round(2).ToString("C", Thread.CurrentThread.CurrentUICulture), row25.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, color_1, bool_0: true);
                }
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(name2);
            }
        }

        private static Table smethod_8()
        {
            Table table = new();
            table.AddColumn("35");
            table.AddColumn("514");
            table.AddColumn("35");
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
            string string_ = smethod_14("PART_NOTE") + ":";
            string string_2 = smethod_14("PAGE_NOTE");
            smethod_22(string_, cell, Colors.White, ParagraphAlignment.Justify, VerticalAlignment.Top, Colors.White, bool_0: true, 10.0);
            smethod_22(string_2, cell2, Colors.White, ParagraphAlignment.Justify, VerticalAlignment.Top, Colors.White, bool_0: false, 10.0);
            Row row2 = table.AddRow();
            row2.Height = 13;
            Cell cell_ = row2.Cells[2];
            smethod_23(cell_, Colors.White, ParagraphAlignment.Justify, VerticalAlignment.Top, Colors.White);
            return table;
        }

        public static bool HasAnyBevelPartInformation(NestingReport nestingReport_0)
        {
            int num = 0;
            while (true)
            {
                if (num < nestingReport_0.Content.Count)
                {
                    NestingReportSheet nestingReportSheet = nestingReport_0.Content[num];
                    if (!nestingReportSheet.BevelSummary.IsNullOrEmpty() && nestingReportSheet.BevelSummary.Any((PartInfo partInfo_0) => !partInfo_0.BevelParts.IsNullOrEmpty() && partInfo_0.BevelParts.Any()))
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
            smethod_1(section);
            Table table = section.AddTable();
            table.AddColumn("52mm");
            table.AddColumn("53mm");
            table.AddColumn("103mm");
            Row row = table.AddRow();
            Cell cell = table.Rows[0].Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Center;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(GetReportLogo(string_5));
            image.Height = "13mm";
            Cell cell2 = row.Cells[1];
            smethod_21(smethod_14("Bevel_Operation_Report"), cell2, Colors.White);
            cell2.Format.Alignment = ParagraphAlignment.Left;
            Cell cell3 = row.Cells[2];
            smethod_21(DateTime.Now.ToString(string_3, Thread.CurrentThread.CurrentUICulture), cell3, Colors.White);
            cell3.Format.Alignment = ParagraphAlignment.Right;
            cell3.Format.Borders.DistanceFromTop = 1;
            Table table2 = section.AddTable();
            table2.LeftPadding = 0;
            table2.AddColumn("35");
            table2.AddColumn("30");
            table2.AddColumn("100");
            table2.AddColumn("420");
            Row row2 = table2.AddRow();
            row2.Height = 13;
            smethod_20(smethod_14("PART_NO"), bool_0: true, 5, row2.Cells[0], Colors.Black, color_1, bool_1: true);
            smethod_21(smethod_14("PART_NAME"), row2.Cells[1], Colors.Black, color_1, bool_0: true);
            row2.Cells[1].MergeRight = 1;
            smethod_21(smethod_14("PART_NOTE"), row2.Cells[3], Colors.Black, color_1, bool_0: true);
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
                        smethod_17(num.ToString(), row3.Cells[0]);
                        smethod_25(partInfo.Name, partInfo.ShapesImgFilePath, 17, row3.Cells[1], row3.Cells[2]);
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
                        smethod_22(string_6, row3.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center);
                        row3.Cells[2].Borders.Left.Color = Colors.White;
                    }
                }
            }
            if (!pdfExportSettings_0.SavePdfSeparately)
            {
                section.PageSetup.DifferentFirstPageHeaderFooter = false;
                smethod_13(section);
                return;
            }
            smethod_11(pdfExportSettings_0.SavePdfSeparately, section);
            if (!pdfExportSettings_0.SavePdfSeparately)
            {
                section.PageSetup.DifferentFirstPageHeaderFooter = false;
                smethod_13(section);
            }
            else
            {
                smethod_11(pdfExportSettings_0.SavePdfSeparately, section);
            }
        }

        private static void smethod_10(NestingReport nestingReport_0, string string_5, Document document_0, PdfExportSettings pdfExportSettings_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            int num = 10;
            Section section = document_0.AddSection();
            smethod_1(section);
            Table table = section.AddTable();
            table.AddColumn("52mm");
            table.AddColumn("53mm");
            table.AddColumn("103mm");
            Row row = table.AddRow();
            Cell cell = table.Rows[0].Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Center;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(GetReportLogo(string_5));
            image.Height = "13mm";
            Cell cell2 = row.Cells[2];
            smethod_21(DateTime.Now.ToString(string_3, Thread.CurrentThread.CurrentUICulture), cell2, Colors.White);
            cell2.Format.Alignment = ParagraphAlignment.Right;
            cell2.Format.Borders.DistanceFromTop = 1;
            if (pdfExportSettings_0.ShowTotalJobList)
            {
                NestedSheetSummary jobSummary = ReportHelper.GetJobSummary(nestingReport_0);
                if (jobSummary != null)
                {
                    Cell cell3 = row.Cells[1];
                    smethod_21(smethod_14("TOTAL_JOB_LIST"), cell3, Colors.White);
                    cell3.Format.Alignment = ParagraphAlignment.Right;
                    smethod_5(section, 2);
                    Table table2 = smethod_3(section);
                    Row row2 = table2.AddRow();
                    row2.Height = num;
                    row2.Cells[0].Format.LeftIndent = "1mm";
                    row2.Cells[2].Format.LeftIndent = "1mm";
                    smethod_22(string.Format("{0} {1}", smethod_14("TOTAL_USED_SHEET"), "="), row2.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    smethod_22(jobSummary.TotalUsedSheets.ToString(), row2.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    smethod_5(section, 2);
                    if (pdfExportSettings_0.ShowPartCuttingTime.Value)
                    {
                        Table table3 = smethod_4(section);
                        Row row3 = table3.AddRow();
                        row3.Height = num;
                        row3.Cells[0].Format.LeftIndent = "1mm";
                        row3.Cells[2].Format.LeftIndent = "1mm";
                        row3.Cells[4].Format.LeftIndent = "1mm";
                        row3.Cells[6].Format.LeftIndent = "1mm";
                        smethod_22(string.Format("{0} {1} {2}", smethod_14("TOTAL"), smethod_14("PART_CUTTING_TIME"), "="), row3.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(ReportHelper.AppendTime(jobSummary.TotalPartCuttingTime, bool_0: false), row3.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        smethod_22(string.Format("{0} {1}", smethod_14("TOTAL_PIERCING_QTY"), "="), row3.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(jobSummary.TotalSheetsPiericing.ToString(), row3.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    }
                    smethod_5(section, 2);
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
                    smethod_22(string.Format("{0} {1}", smethod_14("TOTAL_PIERCING_TIME"), "="), row4.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    smethod_22(ReportHelper.AppendTime(jobSummary.TotalPiercingTime, bool_0: false), row4.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    smethod_22(string.Format("{0} {1}", ReportHelper.AppendWeightV2(smethod_14("TOTAL_PARTS_WEIGHT"), configuration.MeasurementUnit), "="), row4.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    smethod_22(string.Format("{0} (% {1})", jobSummary.TotalPartsWeight.ToString("0.00"), num2.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row4.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    smethod_5(section, 2);
                    if (pdfExportSettings_0.ShowLeadInOutCuttingTime.Value)
                    {
                        Table table5 = smethod_4(section);
                        Row row5 = table5.AddRow();
                        row5.Height = num;
                        row5.Cells[0].Format.LeftIndent = "1mm";
                        row5.Cells[2].Format.LeftIndent = "1mm";
                        row5.Cells[4].Format.LeftIndent = "1mm";
                        row5.Cells[6].Format.LeftIndent = "1mm";
                        smethod_22(string.Format("{0} {1} {2}", smethod_14("TOTAL"), smethod_14("LEAD_IN_OUT_TIME"), "="), row5.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(ReportHelper.AppendTime(jobSummary.TotalLeadInOutTime, bool_0: false), row5.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        smethod_22(string.Format("{0} {1} {2}", smethod_14("TOTAL"), ReportHelper.AppendWeightV2(smethod_14("REUSABLE"), configuration.MeasurementUnit), "="), row5.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(string.Format("{0} (% {1})", jobSummary.TotalReusableSheetsWeight.ToString("0.00"), num3.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row5.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    }
                    smethod_5(section, 2);
                    if (pdfExportSettings_0.ShowRapidTraverseTime.Value)
                    {
                        Table table6 = smethod_4(section);
                        Row row6 = table6.AddRow();
                        row6.Height = num;
                        row6.Cells[0].Format.LeftIndent = "1mm";
                        row6.Cells[2].Format.LeftIndent = "1mm";
                        row6.Cells[4].Format.LeftIndent = "1mm";
                        row6.Cells[6].Format.LeftIndent = "1mm";
                        smethod_22(string.Format("{0} {1} {2}", smethod_14("TOTAL"), smethod_14("RAPID_TRAVERSE_TIME"), "="), row6.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(ReportHelper.AppendTime(jobSummary.TotalRapidTraverseTime, bool_0: false), row6.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        smethod_22(string.Format("{0} {1} {2}", smethod_14("TOTAL"), ReportHelper.AppendWeightV2(smethod_14("SCRAP"), configuration.MeasurementUnit), "="), row6.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(string.Format("{0} (% {1})", jobSummary.TotalWasteSheetsWeight.ToString("0.00"), num4.ToString("P", percentageFormat).Replace("%", string.Empty).Trim()), row6.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    }
                    smethod_5(section, 2);
                    Table table7 = section.AddTable();
                    table7.LeftPadding = 0;
                    table7.TopPadding = 0;
                    string text = "0.75mm";
                    table7.AddColumn("70.75mm");
                    table7.AddColumn("55.7mm");
                    table7.AddColumn("80.75mm");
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
                        table8.AddColumn("12mm");
                        table8.AddColumn("28mm");
                        table8.AddColumn(text);
                        table8.AddColumn("30mm");
                        Row row8 = table8.AddRow();
                        row8.Height = num;
                        row8.Cells[0].Format.LeftIndent = "1mm";
                        row8.Cells[1].Format.LeftIndent = "1mm";
                        row8.Cells[3].Format.LeftIndent = "1mm";
                        smethod_22(smethod_14("LOOPS"), row8.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(ReportHelper.AppendTime(jobSummary.TotalExraCuttingLoopTime, bool_0: false), row8.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        Row row9 = table8.AddRow();
                        row9.Height = num;
                        row9.Cells[0].Format.LeftIndent = "1mm";
                        row9.Cells[1].Format.LeftIndent = "1mm";
                        row9.Cells[3].Format.LeftIndent = "1mm";
                        smethod_22(smethod_14("MICROJOINT"), row9.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(ReportHelper.AppendTime(jobSummary.TotalExraCuttingMicroJointTime, bool_0: false), row9.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        Row row10 = table8.AddRow();
                        row10.Height = num;
                        row10.Cells[0].Format.LeftIndent = "1mm";
                        row10.Cells[1].Format.LeftIndent = "1mm";
                        row10.Cells[3].Format.LeftIndent = "1mm";
                        smethod_22(smethod_14("COMMON_LINES"), row10.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(ReportHelper.AppendTime(jobSummary.TotalExraCuttingCommonLinesTime, bool_0: false), row10.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        Row row11 = table8.AddRow();
                        row11.Height = num;
                        row11.Cells[0].Format.LeftIndent = "1mm";
                        row11.Cells[1].Format.LeftIndent = "1mm";
                        row11.Cells[3].Format.LeftIndent = "1mm";
                        smethod_22(smethod_14("MARKING"), row11.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(ReportHelper.AppendTime(jobSummary.TotalExraCuttingMarkingTime, bool_0: false), row11.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                        row8.Cells[0].MergeDown = 3;
                        smethod_24(string.Format("{0} {1} =", smethod_14("TOTAL"), smethod_14("EXTRA_CUTTING_TIME")), row8.Cells[0], Colors.Black, ParagraphAlignment.Center, VerticalAlignment.Center, 50, row8.Cells[0].Column.Width, color_2, bool_0: true);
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
                        table9.AddColumn("40mm");
                        table9.AddColumn(text);
                        table9.AddColumn("30mm");
                        Row row12 = table9.AddRow();
                        row12.Height = num;
                        row12.Cells[0].Format.LeftIndent = "1mm";
                        row12.Cells[2].Format.LeftIndent = "1mm";
                        smethod_22(string.Format("{0} {1}", smethod_14("TOTAL_CUTTING_TIME"), "="), row12.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(ReportHelper.AppendTime(jobSummary.TotalCuttingTime, bool_0: false), row12.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    }
                    TextFrame textFrame3 = row7.Cells[2].AddTextFrame();
                    textFrame3.Height = row7.Cells[2].Row.Height;
                    textFrame3.Width = row7.Cells[2].Column.Width;
                    Table table10 = textFrame3.AddTable();
                    table10.AddColumn("45mm");
                    table10.AddColumn(text);
                    table10.AddColumn("35mm");
                    Row row13 = table10.AddRow();
                    row13.Height = num;
                    smethod_22(string.Format("{0} {1}", ReportHelper.AppendWeightV2(smethod_14("TOTAL_SHEET_WEIGHT"), configuration.MeasurementUnit), "="), row13.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    smethod_22(jobSummary.TotalSheetsWeight.ToString("0.00"), row13.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    Table table11 = textFrame3.AddTable();
                    table11.Rows.HeightRule = RowHeightRule.Exactly;
                    table11.AddColumn("40mm");
                    table11.AddColumn(text);
                    table11.AddColumn("40mm");
                    Row row14 = table11.AddRow();
                    row14.Height = 2;
                    smethod_22($"{string.Empty}", row14.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    smethod_22(string.Empty, row14.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    Table table12 = textFrame3.AddTable();
                    table12.AddColumn("45mm");
                    table12.AddColumn(text);
                    table12.AddColumn("35mm");
                    Row row15 = table12.AddRow();
                    row15.Height = num;
                    smethod_22(string.Format("{0} {1} {2}", smethod_14("TOTAL"), ReportHelper.AppendUnitV2(smethod_14("CUTTING_PATH_LENGTH")), "="), row15.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    smethod_22(jobSummary.TotalCuttingPathLength.ToString("0.00"), row15.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    Table table13 = textFrame3.AddTable();
                    table13.Rows.HeightRule = RowHeightRule.Exactly;
                    table13.AddColumn("40mm");
                    table13.AddColumn(text);
                    table13.AddColumn("40mm");
                    Row row16 = table13.AddRow();
                    row16.Height = 2;
                    smethod_22($"{string.Empty}", row16.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    smethod_22(string.Empty, row16.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    Table table14 = textFrame3.AddTable();
                    table14.AddColumn("45mm");
                    table14.AddColumn(text);
                    table14.AddColumn("35mm");
                    Row row17 = table14.AddRow();
                    row17.Height = num;
                    smethod_22(string.Format("{0} {1} {2}", smethod_14("TOTAL"), ReportHelper.AppendUnitV2(smethod_14("MARKING_PATH_LENGTH")), "="), row17.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                    smethod_22(jobSummary.TotalMarkingCuttingLength.ToString("0.00"), row17.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    if (pdfExportSettings_0.ShowExtraCutting)
                    {
                        smethod_5(section, 2);
                        Table table15 = smethod_3(section);
                        Row row18 = table15.AddRow();
                        row18.Height = num;
                        row18.Cells[0].Format.LeftIndent = "1mm";
                        row18.Cells[2].Format.LeftIndent = "1mm";
                        row18.Cells[4].Format.LeftIndent = "1mm";
                        row18.Cells[6].Format.LeftIndent = "1mm";
                        smethod_22(string.Format("{0} {1}", smethod_14("TOTAL_CUTTING_TIME"), "="), row18.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_2, bool_0: true);
                        smethod_22(ReportHelper.AppendTime(jobSummary.TotalCuttingTime, bool_0: false), row18.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color_0, bool_0: true);
                    }
                }
                smethod_5(section, 2);
            }
            smethod_5(section, 2);
            smethod_5(section, 10);
            smethod_5(section, 10);
            smethod_5(section, 10);
            if (pdfExportSettings_0.ShowTotalCutList)
            {
                Table table16 = section.AddTable();
                table16.AddColumn("52mm");
                table16.AddColumn("53mm");
                table16.AddColumn("103mm");
                Row row19 = table16.AddRow();
                Cell cell4 = row19.Cells[1];
                smethod_21(smethod_14("Total_Cut_List"), cell4, Colors.White);
                cell4.Format.Alignment = ParagraphAlignment.Right;
                smethod_5(section, 10);
                Table table17 = section.AddTable();
                table17.LeftPadding = 0;
                table17.AddColumn("35");
                table17.AddColumn("30");
                table17.AddColumn("100");
                table17.AddColumn("64");
                table17.AddColumn("35");
                table17.AddColumn("65");
                table17.AddColumn("40");
                table17.AddColumn("85");
                table17.AddColumn("65");
                table17.AddColumn("65");
                Row row20 = table17.AddRow();
                row20.Height = 20;
                smethod_20(smethod_14("PAGE"), bool_0: true, 5, row20.Cells[0], Colors.Black, color_1, bool_1: true);
                smethod_21(smethod_14("PART_NAME"), row20.Cells[1], Colors.Black, color_1, bool_0: true);
                row20.Cells[1].MergeRight = 1;
                smethod_21(smethod_14("PART_SIZE"), row20.Cells[3], Colors.Black, color_1, bool_0: true);
                smethod_21(ReportHelper.AppendWeightV2(smethod_14("PART_WEIGHT"), Configuration.GetConfiguration().MeasurementUnit), row20.Cells[4], Colors.Black, color_1, bool_0: true);
                smethod_21(smethod_14("PART_CUTTING_TIME"), row20.Cells[5], Colors.Black, color_1, bool_0: true);
                smethod_21(smethod_14("QNTY"), row20.Cells[6], Colors.Black, color_1, bool_0: true);
                smethod_21(ReportHelper.AppendUnitV2(smethod_14("PART_PERIMETER")), row20.Cells[7], Colors.Black, color_1, bool_0: true);
                smethod_21(smethod_14("PART_NOTE"), row20.Cells[8], Colors.Black, color_1, bool_0: true);
                smethod_21(smethod_14("PART_NOTE_1"), row20.Cells[9], Colors.Black, color_1, bool_0: true);
                List<PartSummary> list = new();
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
                        PartSummary partSummary = list.FirstOrDefault((PartSummary partSummary_0) => Path.GetFileNameWithoutExtension(partSummary_0.Picture).Equals(Path.GetFileNameWithoutExtension(content.ShapesImgFilePaths[int_0])));
                        bool flag = false;
                        if (partSummary == null)
                        {
                            flag = true;
                            partSummary = new PartSummary();
                        }
                        partSummary.Page += flag ? (i + 1).ToString() : (", " + (i + 1));
                        partSummary.Picture = content.ShapesImgFilePaths[int_0];
                        partSummary.PartName = partInfo.Name;
                        string text2 = partInfo.Width.ToString(".###") + "X" + partInfo.Height.ToString(".###");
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
                        BarcodeHelper.GenerateBarcode((partSummary2.PartName.Length > 15) ? partSummary2.PartName.Substring(0, 15) : partSummary2.PartName, text3);
                        smethod_26(text3, 18, row22.Cells[5]);
                        if (nestingReport_0.Content[0].BarcodeImgFilePaths == null)
                        {
                            nestingReport_0.Content[0].BarcodeImgFilePaths = new List<string>();
                        }
                        nestingReport_0.Content[0].BarcodeImgFilePaths.Add(text3);
                    }
                    smethod_17(partSummary2.Page, row21.Cells[0]);
                    smethod_25(partSummary2.PartName, partSummary2.Picture, 17, row21.Cells[1], row21.Cells[2]);
                    row21.Cells[1].Borders.Bottom.Color = Colors.Black;
                    row21.Cells[1].Borders.Bottom.Width = float_0;
                    row21.Cells[2].Borders.Left.Color = Colors.White;
                    smethod_17(partSummary2.Rectangle, row21.Cells[3]);
                    smethod_17(partSummary2.NetWeight.ToString("N3"), row21.Cells[4]);
                    smethod_17(ReportHelper.AppendTime(partSummary2.CuttingTime), row21.Cells[5]);
                    smethod_17(partSummary2.Quantity.ToString(), row21.Cells[6]);
                    smethod_17(partSummary2.Perimeter.ToString("0.00"), row21.Cells[7]);
                    smethod_18(partSummary2.UserData, bool_0: true, 15, row21.Cells[8]);
                    smethod_18(partSummary2.UserData2, bool_0: true, 15, row21.Cells[9]);
                }
            }
            smethod_11(bool_0: false, section);
        }

        private static void smethod_11(bool bool_0, Section section_0)
        {
            Table table = smethod_8().Clone();
            if (bool_0)
            {
                section_0.PageSetup.DifferentFirstPageHeaderFooter = false;
                section_0.Footers.Primary.Add(table);
            }
            else
            {
                section_0.PageSetup.DifferentFirstPageHeaderFooter = true;
                section_0.Footers.FirstPage.Add(table);
                smethod_13(section_0);
            }
        }

        private static void smethod_13(Section section_0)
        {
            Paragraph paragraph = new();
            string text = string.Format("{0} : ", smethod_14("PAGE"));
            paragraph.AddText(text);
            paragraph.AddPageField();
            paragraph.Format.RightIndent = "1mm";
            paragraph.Format.Font.Name = "Arial MT";
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Font.Size = 7;
            paragraph.Format.Alignment = ParagraphAlignment.Right;
            section_0.Footers.Primary.Add(paragraph);
        }

        private static string smethod_14(string string_5)
        {
            return resourceManager_0.GetString(string_5, Thread.CurrentThread.CurrentUICulture);
        }

        private static void smethod_17(string string_5, Cell cell_0)
        {
            smethod_21(string_5, cell_0, Colors.Black);
        }

        private static void smethod_18(string string_5, bool bool_0, int int_1, Cell cell_0)
        {
            if (bool_0)
            {
                string_5 = Utils.WrapLargeWord(string_5, int_1);
            }
            smethod_21(string_5, cell_0, Colors.Black);
        }

        private static void smethod_19(string string_5, Cell cell_0, bool bool_0)
        {
            if (bool_0)
            {
                smethod_21(string_5, cell_0, Colors.Black, color_0, bool_0: true);
            }
            else
            {
                smethod_21(string_5, cell_0, Colors.Black);
            }
        }

        private static void smethod_20(string string_5, bool bool_0, int int_1, Cell cell_0, Color color_3, Color? nullable_0 = null, bool bool_1 = false)
        {
            if (bool_0)
            {
                string_5 = Utils.WrapLargeWord(string_5, int_1);
            }
            smethod_21(string_5, cell_0, color_3, nullable_0, bool_1);
        }

        private static void smethod_21(string string_5, Cell cell_0, Color color_3, Color? nullable_0 = null, bool bool_0 = false)
        {
            if (string.IsNullOrEmpty(string_5))
            {
                string_5 = "";
            }
            try
            {
                Paragraph paragraph = cell_0.AddParagraph();
                paragraph.AddFormattedText(Convert.ToString(string_5), bool_0 ? TextFormat.Bold : TextFormat.NotBold);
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

        private static void smethod_22(string string_5, Cell cell_0, Color color_3, ParagraphAlignment paragraphAlignment_0, VerticalAlignment verticalAlignment_0, Color? nullable_0 = null, bool bool_0 = false, double double_0 = 7.0)
        {
            if (string.IsNullOrEmpty(string_5))
            {
                string_5 = "";
            }
            try
            {
                Paragraph paragraph = cell_0.AddParagraph();
                paragraph.AddFormattedText(Convert.ToString(string_5), bool_0 ? TextFormat.Bold : TextFormat.NotBold);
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

        private static void smethod_23(Cell cell_0, Color color_3, ParagraphAlignment paragraphAlignment_0, VerticalAlignment verticalAlignment_0, Color? nullable_0 = null)
        {
            try
            {
                string text = string.Format("{0} : ", smethod_14("PAGE"));
                Paragraph paragraph = cell_0.AddParagraph();
                paragraph.AddText(text);
                paragraph.AddPageField();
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
                textFrame.MarginLeft = unit_1.Point / 2 - 7;
                textFrame.Orientation = TextOrientation.Upward;
                Paragraph paragraph = textFrame.AddParagraph();
                paragraph.AddFormattedText(Convert.ToString(string_5), bool_0 ? TextFormat.Bold : TextFormat.NotBold);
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

        private static void smethod_25(string string_5, string string_6, int int_1, Cell cell_0, Cell cell_1)
        {
            try
            {
                Paragraph paragraph = cell_0.AddParagraph();
                paragraph.Format.LeftIndent = "0.5mm";
                Image image = paragraph.AddImage(string_6);
                image.Height = int_1;
                cell_0.VerticalAlignment = VerticalAlignment.Center;
                paragraph.Format.Borders.DistanceFromTop = 2;
                smethod_17(string_5, cell_1);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void smethod_26(string string_5, int int_1, Cell cell_0)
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
