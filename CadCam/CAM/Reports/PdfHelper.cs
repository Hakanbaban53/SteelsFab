using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using SteelsFab.CommonResources;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
using SteelsFab.Data;
using SteelsFab.Data.Storage;
using Avalonia.Media.Imaging;

namespace SteelsFab.CadCam.CAM.Reports
{
    internal static class PdfHelper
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
                bitmap.Save(png, PngBitmapEncoderOptions.Default);
                return "base64:" + Convert.ToBase64String(png.ToArray());
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException
                or InvalidOperationException or NotSupportedException)
            {
                ExceptionHelper.LogError(exception);
                return path;
            }
        }

        internal sealed class PartSummary
        {
            internal string Page { get; set; } = string.Empty;
            internal string Picture { get; set; } = string.Empty;
            internal string? PartName { get; set; } = string.Empty;
            internal string Rectangle { get; set; } = string.Empty;
            internal int Quantity { get; set; }
            internal double NetWeight { get; set; }
            internal TimeSpan CuttingTime { get; set; }
            internal double Perimeter { get; set; }
            internal string? UserData { get; set; } = string.Empty;
            internal string? UserData2 { get; set; } = string.Empty;
            internal CommonEnums.EMeasurementUnit MeasurementUnit { get; set; }
        }

        internal sealed class NestedSheetSummary
        {
            public int TotalSheetsPiericing { get; set; }

            public double TotalReusableSheetsWeight { get; set; }

            public double TotalWasteSheetsWeight { get; set; }

            public double TotalSheetsWeight { get; set; }

            public TimeSpan TotalPiercingTime { get; set; }

            public TimeSpan TotalLeadInOutTime { get; set; }

            public TimeSpan TotalRapidTraverseTime { get; set; }

            public double TotalCuttingPathLength { get; set; }

            public TimeSpan TotalExraCuttingLoopTime { get; set; }

            public TimeSpan TotalExraCuttingMicroJointTime { get; set; }

            public TimeSpan TotalExraCuttingCommonLinesTime { get; set; }

            public TimeSpan TotalExraCuttingMarkingTime { get; set; }

            public TimeSpan TotalPartCuttingTime { get; set; }

            public TimeSpan TotalCuttingTime { get; set; }

            public int TotalUsedSheets { get; set; }

            public double TotalPartsWeight { get; set; }

            public double TotalMarkingCuttingLength { get; set; }
        }

        private const string ReportDateFormat = "dd MMMM yyyy '/' HH:mm";
        private const float CellBorderWidth = 0.3f;

        private static Color color = new(217, 217, 217);

        private static Color partListHeaderColor = new(166, 166, 166);

        private static Color labelShadingColor = new(192, 192, 192);

        private static readonly ResourceManager resourceManager = CustomResourceManager.PDFResourceManager();

        internal static bool SavePdfSheetBySheet(string reportPath, NestingReport nestingReport, PdfExportSettings pdfExportSettings, bool isMultiSheet, Func<int, string>? func)
        {
            ArgumentNullException.ThrowIfNull(nestingReport);
            if (nestingReport.Content.Count == 0 || nestingReport.Content.Count > nestingReport.Headers.Count)
            {
                return false;
            }
            try
            {
                string directoryName = Path.GetDirectoryName(reportPath) ?? string.Empty;
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(reportPath);
                int num = nestingReport.Content.Select(otherNestingReportSheet => otherNestingReportSheet.EssiFileName).Distinct().Count();
                bool flag = num == 1;
                for (int index = 0; index < nestingReport.Content.Count; index++)
                {
                    Document document = new();
                    Section section = document.AddSection();
                    NestingReportHeader nestingReportHeader = nestingReport.Headers[index];
                    NestingReportSheet nestingReportSheet = nestingReport.Content[index];
                    nestingReportHeader.FileName = nestingReportSheet.EssiFileName;
                    string otherFileNameWithoutExtension = Path.GetFileNameWithoutExtension(nestingReportHeader.FileName);
                    string empty = string.Empty;
                    if (flag)
                    {
                        if (func == null)
                        {
                            string text = $"{GenerateFileNameOnly(pdfExportSettings, otherFileNameWithoutExtension, index, isMultiSheet)}.pdf";
                            empty = Path.Combine(directoryName, text);
                            nestingReportHeader.FileName = text;
                        }
                        else
                        {
                            empty = (index != 0) ? func(index) : reportPath;
                            if (string.IsNullOrEmpty(empty))
                            {
                                continue;
                            }
                            nestingReportHeader.FileName = Path.GetFileName(empty);
                        }
                    }
                    else
                    {
                        if (otherFileNameWithoutExtension.IsNullOrEmpty())
                        {
                            continue;
                        }
                        empty = Path.Combine(directoryName, otherFileNameWithoutExtension + ".pdf");
                    }
                    AddSheetHeader(nestingReportHeader, nestingReportSheet, section);
                    AddSheetDetails(nestingReportSheet, pdfExportSettings, section);
                    ApplyPageSetup(section);
                    AddNoteFooter(!pdfExportSettings.SavePdfSeparately, section);
                    WritePdf(document, empty);
                }
                if (pdfExportSettings.ShowTotalCutList || pdfExportSettings.ShowTotalJobList)
                {
                    Document otherDocument = new();
                    AddJobSummary(nestingReport, nestingReport.Headers[0].LogoPath, otherDocument, pdfExportSettings);
                    string path = Path.Combine(directoryName, $"{fileNameWithoutExtension}{pdfExportSettings.SymbolBetweenFileNameAndNumber}JobSummary.pdf");
                    WritePdf(otherDocument, path);
                }
                if (HasAnyBevelPartInformation(nestingReport))
                {
                    Document secondDocument = new();
                    AddBevelReport(nestingReport, nestingReport.Headers[0].LogoPath, secondDocument, pdfExportSettings);
                    string otherPath = Path.Combine(directoryName, $"{fileNameWithoutExtension}{pdfExportSettings.SymbolBetweenFileNameAndNumber}BevelSummary.pdf");
                    WritePdf(secondDocument, otherPath);
                }
                nestingReport.DeletePreviewFiles(includeSheetImage: true);
            }
            catch (IOException)
            {
                throw;
            }
            catch (Exception exception) when (exception is ArgumentException or InvalidOperationException
                or InvalidDataException or FormatException or NotSupportedException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
            return true;
        }

        internal static string GenerateFileNameOnly(PdfExportSettings pdfExportSettings, string stem, int index, bool isMultiSheet)
        {
            if (isMultiSheet && (index != 0 || !pdfExportSettings.IsExcludeFirstFileFromCounting))
            {
                int num = pdfExportSettings.FileCounterV7 + index;
                return stem + pdfExportSettings.SymbolBetweenFileNameAndNumber + num;
            }
            return stem;
        }

        internal static bool CreateSheetPlan(string path, NestingReport nestingReport, PdfExportSettings pdfExportSettings)
        {
            ArgumentNullException.ThrowIfNull(nestingReport);
            if (nestingReport.Content.Count == 0 || nestingReport.Content.Count > nestingReport.Headers.Count)
            {
                return false;
            }
            try
            {
                Document document = new();
                ArgumentNullException.ThrowIfNull(pdfExportSettings);
                if (pdfExportSettings.ShowTotalCutList || pdfExportSettings.ShowTotalJobList)
                {
                    AddJobSummary(nestingReport, nestingReport.Headers[0].LogoPath, document, pdfExportSettings);
                }
                for (int i = 0; i < nestingReport.Content.Count; i++)
                {
                    Section section = document.AddSection();
                    nestingReport.Headers[i].FileName = nestingReport.Content[i].EssiFileName;
                    ApplyPageSetup(section);
                    AddSheetHeader(nestingReport.Headers[i], nestingReport.Content[i], section);
                    AddSheetDetails(nestingReport.Content[i], pdfExportSettings, section);
                    if (i == 0 && !pdfExportSettings.ShowTotalCutList && !pdfExportSettings.ShowTotalJobList)
                    {
                        AddNoteFooter(pdfExportSettings.SavePdfSeparately, section);
                        continue;
                    }
                    section.PageSetup.DifferentFirstPageHeaderFooter = false;
                    AddPageNumberFooter(section);
                }
                AddBevelReport(nestingReport, nestingReport.Headers[0].LogoPath, document, pdfExportSettings);
                WritePdf(document, path);
                nestingReport.DeletePreviewFiles(includeSheetImage: true);
            }
            catch (IOException)
            {
                throw;
            }
            catch (Exception exception) when (exception is ArgumentException or InvalidOperationException
                or InvalidDataException or FormatException or NotSupportedException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
            return true;
        }

        private static void WritePdf(Document document, string path)
        {
            PdfDocumentRenderer renderer = new() { Document = document };
            renderer.RenderDocument();
            using PdfSharp.Pdf.PdfDocument pdf = renderer.PdfDocument;
            AtomicUserFile.Replace(path, output => pdf.Save(output, closeStream: false));
        }

        private static void ApplyPageSetup(Section section)
        {
            section.PageSetup.PageFormat = PageFormat.A4;
            section.PageSetup.TopMargin = "2.3mm";
            section.PageSetup.LeftMargin = "2mm";
            section.PageSetup.RightMargin = "2mm";
            section.PageSetup.FooterDistance = "1mm";
            section.PageSetup.BottomMargin = "14mm";
        }

        private static void AddSheetHeader(NestingReportHeader nestingReportHeader, NestingReportSheet nestingReportSheet, Section section)
        {
            Table table = section.AddTable();
            _ = table.AddColumn("105mm");
            _ = table.AddColumn("103mm");
            _ = table.AddRow();
            Cell cell = table.Rows[0].Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Center;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            if (!string.IsNullOrEmpty(nestingReportHeader.LogoPath))
            {
                Image image = paragraph.AddImage(GetReportLogo(nestingReportHeader.LogoPath));
                image.Height = "13mm";
            }
            Cell otherCell = table.Rows[0].Cells[1];
            AddCenteredText(DateTime.Now.ToString(ReportDateFormat, CultureInfo.CurrentUICulture.DateTimeFormat), otherCell, Colors.White);
            otherCell.Format.Alignment = ParagraphAlignment.Right;
            otherCell.Format.Borders.DistanceFromTop = 1;
            Table otherTable = section.AddTable();
            otherTable.LeftPadding = 0;
            otherTable.RightPadding = 0;
            otherTable.TopPadding = 0;
            _ = otherTable.AddColumn(60);
            _ = otherTable.AddColumn(83);
            _ = otherTable.AddColumn(76);
            _ = otherTable.AddColumn(27);
            _ = otherTable.AddColumn(52);
            _ = otherTable.AddColumn(44);
            _ = otherTable.AddColumn(61);
            _ = otherTable.AddColumn(61);
            _ = otherTable.AddColumn(61);
            _ = otherTable.AddColumn(59);
            Row row = otherTable.AddRow();
            row.Height = 13;
            AddHeaderLabel(Localized("CUSTOMER_NAME"), row.Cells[0], isBold: true);
            Cell secondCell = row.Cells[1];
            AddValueText(nestingReportHeader.CustomerName, secondCell);
            secondCell.MergeRight = 2;
            AddHeaderLabel(Localized("MACHINE_TYPE"), row.Cells[4], isBold: true);
            AddValueText(nestingReportHeader.MachineName, row.Cells[5]);
            AddHeaderLabel(Localized("FILE_NAME"), row.Cells[6], isBold: true);
            Cell thirdCell = row.Cells[7];
            AddValueText(nestingReportHeader.FileName, thirdCell);
            thirdCell.MergeRight = 2;
            Row otherRow = otherTable.AddRow();
            otherRow.Height = 13;
            AddHeaderLabel(Localized("SHEET_SIZE"), otherRow.Cells[0], isBold: true);
            AddValueText(ReportHelper.AppendUnit((nestingReportHeader.SheetWidth.ToString("#.##", CultureInfo.CurrentCulture).Replace(" ", "", StringComparison.Ordinal) + "X" + nestingReportHeader.SheetHeight.ToString("#.##", CultureInfo.CurrentCulture)).Replace(" ", "", StringComparison.Ordinal)), otherRow.Cells[1]);
            AddHeaderLabel(Localized("REPEAT_SHEET_NO"), otherRow.Cells[2], isBold: true);
            AddValueText(Convert.ToString(nestingReportHeader.Repeats, CultureInfo.CurrentCulture), otherRow.Cells[3]);
            AddHeaderLabel(ReportHelper.AppendUnitV2(Localized("THICKNESS")), otherRow.Cells[4], isBold: true);
            AddValueText(nestingReportHeader.SheetThickness, otherRow.Cells[5]);
            AddHeaderLabel(Localized("AMPERAGE"), otherRow.Cells[6], isBold: true);
            AddValueText(nestingReportHeader.SheetAmperage, otherRow.Cells[7]);
            AddHeaderLabel(Localized("MATERIAL"), otherRow.Cells[8], isBold: true);
            AddValueText(nestingReportHeader.SheetMaterial, otherRow.Cells[9]);
            Row secondRow = otherTable.AddRow();
            secondRow.Height = 13;
            AddHeaderLabel(Localized("LEFT_EDGE"), secondRow.Cells[0], isBold: true);
            AddValueText(ReportHelper.AppendUnit(nestingReportSheet.LeftMargin.ToString(CultureInfo.CurrentCulture)), secondRow.Cells[1]);
            AddHeaderLabel(Localized("RIGHT_EDGE"), secondRow.Cells[2], isBold: true);
            AddValueText(ReportHelper.AppendUnit(nestingReportSheet.RightMargin.ToString(CultureInfo.CurrentCulture)), secondRow.Cells[3]);
            AddHeaderLabel(Localized("BOTTOM_EDGE"), secondRow.Cells[4], isBold: true);
            AddValueText(ReportHelper.AppendUnit(nestingReportSheet.BottomMargin.ToString(CultureInfo.CurrentCulture)), secondRow.Cells[5]);
            AddHeaderLabel(Localized("TOP_EDGE"), secondRow.Cells[6], isBold: true);
            AddValueText(ReportHelper.AppendUnit(nestingReportSheet.TopMargin.ToString(CultureInfo.CurrentCulture)), secondRow.Cells[7]);
            AddHeaderLabel(Localized("PART_SPACING"), secondRow.Cells[8], isBold: true);
            AddValueText(ReportHelper.AppendUnit(nestingReportSheet.DistanceBetweenShapes.ToString(CultureInfo.CurrentCulture)), secondRow.Cells[9]);
        }

        private static Table AddWideStatisticsTable(Section section)
        {
            Table table = section.AddTable();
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

        private static Table AddStatisticsTable(Section section)
        {
            Table table = section.AddTable();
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

        private static void AddVerticalSpace(Section section, Unit height)
        {
            TextFrame textFrame = section.AddTextFrame();
            textFrame.Height = height;
        }

        private static void AddSheetDetails(NestingReportSheet nestingReportSheet, PdfExportSettings pdfExportSettings, Section section)
        {
            AddVerticalSpace(section, 10);
            Table table = section.AddTable();
            table.LeftPadding = 0;
            _ = table.AddColumn("206mm");
            Row row = table.AddRow();
            Cell cell = row.Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Bottom;
            cell.Borders.Color = Colors.Black;
            cell.Borders.Width = CellBorderWidth;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(nestingReportSheet.Nesting);
            image.Width = "206mm";
            AddVerticalSpace(section, 8);
            _ = new Dictionary<string, string>();
            _ = Math.Round(nestingReportSheet.SheetWeight, 4);
            _ = nestingReportSheet.TotalPartsWeight;
            double value = nestingReportSheet.TotalCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.MicroJointCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
            TimeSpan timeSpan = TimeSpan.FromSeconds(value);
            DisplayTimeDetails displayTimeDetails = new(nestingReportSheet.PiercingTime, nestingReportSheet.LeadInLeadOutTime, timeSpan, nestingReportSheet.RapidTraversingTime, nestingReportSheet.ExtraTime.LoopsCuttingTime, nestingReportSheet.ExtraTime.MicroJointCuttingTime, nestingReportSheet.ExtraTime.CommonConsiderLinesCuttingTime, nestingReportSheet.MarkingTime);
            int num = 10;
            int height = 10;
            AddVerticalSpace(section, 2);
            AddVerticalSpace(section, 2);
            if (pdfExportSettings.ShowPartCuttingTime ?? true)
            {
                Table otherTable = AddWideStatisticsTable(section);
                Row otherRow = otherTable.AddRow();
                otherRow.Height = height;
                otherRow.Cells[0].Format.LeftIndent = "1mm";
                otherRow.Cells[2].Format.LeftIndent = "1mm";
                otherRow.Cells[4].Format.LeftIndent = "1mm";
                otherRow.Cells[6].Format.LeftIndent = "1mm";
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("PART_CUTTING_TIME"), "="), otherRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(ReportHelper.AppendTime(displayTimeDetails.TotalPartCuttingTime, isTotal: false), otherRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("TOTAL_PIERCING"), "="), otherRow.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(nestingReportSheet.PiercingNo.ToString(CultureInfo.CurrentCulture), otherRow.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
            }
            AddVerticalSpace(section, 2);
            double roundedPartsWeight = nestingReportSheet.TotalPartsWeight.Round(2);
            double roundedWasteWeight = nestingReportSheet.TotalWasteWeight.Round(2);
            double partsWeight = roundedPartsWeight;
            double wasteWeight = roundedWasteWeight;
            double reusableWeight = nestingReportSheet.SheetWeight.Round(2) - partsWeight - wasteWeight;
            double sheetTotalWeight = partsWeight + reusableWeight + wasteWeight;
            double partsRatio = partsWeight / sheetTotalWeight;
            double reusableRatio = reusableWeight / sheetTotalWeight;
            double wasteRatio = wasteWeight / sheetTotalWeight;
            NumberFormatInfo percentageFormat = (NumberFormatInfo)CultureInfo.CurrentCulture.NumberFormat.Clone();
            percentageFormat.PercentDecimalSeparator = ".";
            Table secondTable = AddWideStatisticsTable(section);
            Row secondRow = secondTable.AddRow();
            secondRow.Height = height;
            secondRow.Cells[0].Format.LeftIndent = "1mm";
            secondRow.Cells[2].Format.LeftIndent = "1mm";
            secondRow.Cells[4].Format.LeftIndent = "1mm";
            secondRow.Cells[6].Format.LeftIndent = "1mm";
            AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("TOTAL_PIERCING_TIME"), "="), secondRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
            AddCellText(ReportHelper.AppendTime(displayTimeDetails.TotalPiercingTime, isTotal: false), secondRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
            AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Localized("TOTAL_PARTS_WEIGHT"), nestingReportSheet.MeasurementUnit), "="), secondRow.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
            AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", partsWeight.ToString("0.00", CultureInfo.CurrentCulture), partsRatio.ToString("P", percentageFormat).Replace("%", string.Empty, StringComparison.Ordinal).Trim()), secondRow.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
            AddVerticalSpace(section, 2);
            if (pdfExportSettings.ShowLeadInOutCuttingTime ?? true)
            {
                Table thirdTable = AddWideStatisticsTable(section);
                Row thirdRow = thirdTable.AddRow();
                thirdRow.Height = height;
                thirdRow.Cells[0].Format.LeftIndent = "1mm";
                thirdRow.Cells[2].Format.LeftIndent = "1mm";
                thirdRow.Cells[4].Format.LeftIndent = "1mm";
                thirdRow.Cells[6].Format.LeftIndent = "1mm";
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("LEAD_IN_OUT_TIME"), "="), thirdRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(ReportHelper.AppendTime(displayTimeDetails.TotalLeadInOutTime, isTotal: false), thirdRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Localized("REUSABLE"), nestingReportSheet.MeasurementUnit), "="), thirdRow.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", reusableWeight.ToString("0.00", CultureInfo.CurrentCulture), reusableRatio.ToString("P", percentageFormat).Replace("%", string.Empty, StringComparison.Ordinal).Trim()), thirdRow.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
            }
            AddVerticalSpace(section, 2);
            if (pdfExportSettings.ShowRapidTraverseTime ?? true)
            {
                Table fourthTable = AddWideStatisticsTable(section);
                Row fourthRow = fourthTable.AddRow();
                fourthRow.Height = height;
                fourthRow.Cells[0].Format.LeftIndent = "1mm";
                fourthRow.Cells[2].Format.LeftIndent = "1mm";
                fourthRow.Cells[4].Format.LeftIndent = "1mm";
                fourthRow.Cells[6].Format.LeftIndent = "1mm";
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("RAPID_TRAVERSE_TIME"), "="), fourthRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(ReportHelper.AppendTime(displayTimeDetails.TotalRapidTraverseTime, isTotal: false), fourthRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Localized("SCRAP"), nestingReportSheet.MeasurementUnit), "="), fourthRow.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", wasteWeight.ToString("0.00", CultureInfo.CurrentCulture), wasteRatio.ToString("P", percentageFormat).Replace("%", string.Empty, StringComparison.Ordinal).Trim()), fourthRow.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
            }
            AddVerticalSpace(section, 2);
            Table fifthTable = section.AddTable();
            fifthTable.LeftPadding = 0;
            fifthTable.TopPadding = 0;
            string text = "0.75mm";
            _ = fifthTable.AddColumn("70.75mm");
            _ = fifthTable.AddColumn("55.7mm");
            _ = fifthTable.AddColumn("80.75mm");
            Row fifthRow = fifthTable.AddRow();
            if (pdfExportSettings.ShowExtraCutting)
            {
                fifthRow.Height = 51;
                TextFrame textFrame = fifthRow.Cells[0].AddTextFrame();
                textFrame.Height = height * 4;
                textFrame.Width = fifthTable.Columns[0].Width;
                Table sixthTable = textFrame.AddTable();
                sixthTable.LeftPadding = 0;
                sixthTable.TopPadding = 0;
                _ = sixthTable.AddColumn("12mm");
                _ = sixthTable.AddColumn("28mm");
                _ = sixthTable.AddColumn(text);
                _ = sixthTable.AddColumn("30mm");
                Row sixthRow = sixthTable.AddRow();
                sixthRow.Height = height;
                sixthRow.Cells[0].Format.LeftIndent = "1mm";
                sixthRow.Cells[1].Format.LeftIndent = "1mm";
                sixthRow.Cells[3].Format.LeftIndent = "1mm";
                AddCellText(Localized("LOOPS"), sixthRow.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(ReportHelper.AppendTime(displayTimeDetails.TotalLoopsCuttingTime, isTotal: false), sixthRow.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                Row seventhRow = sixthTable.AddRow();
                seventhRow.Height = height;
                seventhRow.Cells[0].Format.LeftIndent = "1mm";
                seventhRow.Cells[1].Format.LeftIndent = "1mm";
                seventhRow.Cells[3].Format.LeftIndent = "1mm";
                AddCellText(Localized("MICROJOINT"), seventhRow.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(ReportHelper.AppendTime(displayTimeDetails.TotalMicroJointCuttingTime, isTotal: false), seventhRow.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                Row eighthRow = sixthTable.AddRow();
                eighthRow.Height = height;
                eighthRow.Cells[0].Format.LeftIndent = "1mm";
                eighthRow.Cells[1].Format.LeftIndent = "1mm";
                eighthRow.Cells[3].Format.LeftIndent = "1mm";
                AddCellText(Localized("COMMON_LINES"), eighthRow.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(ReportHelper.AppendTime(displayTimeDetails.TotalCommoncutLinesCuttingTime, isTotal: false), eighthRow.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                Row ninthRow = sixthTable.AddRow();
                ninthRow.Height = height;
                ninthRow.Cells[0].Format.LeftIndent = "1mm";
                ninthRow.Cells[1].Format.LeftIndent = "1mm";
                ninthRow.Cells[3].Format.LeftIndent = "1mm";
                AddCellText(Localized("MARKING"), ninthRow.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(ReportHelper.AppendTime(displayTimeDetails.TotalMarkingTime, isTotal: false), ninthRow.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                sixthRow.Cells[0].MergeDown = 3;
                AddTextFrameLabel(string.Format(CultureInfo.CurrentCulture, "{0} =", Localized("EXTRA_CUTTING_TIME")), sixthRow.Cells[0], Colors.Black, ParagraphAlignment.Center, VerticalAlignment.Center, 50, sixthTable.Columns[0].Width, labelShadingColor, isBold: true);
            }
            else
            {
                fifthRow.Height = height;
                TextFrame otherTextFrame = fifthRow.Cells[0].AddTextFrame();
                otherTextFrame.Height = height;
                otherTextFrame.Width = fifthTable.Columns[0].Width;
                Table seventhTable = otherTextFrame.AddTable();
                seventhTable.LeftPadding = 0;
                seventhTable.TopPadding = 0;
                _ = seventhTable.AddColumn("40mm");
                _ = seventhTable.AddColumn(text);
                _ = seventhTable.AddColumn("30mm");
                Row tenthRow = seventhTable.AddRow();
                tenthRow.Height = height;
                tenthRow.Cells[0].Format.LeftIndent = "1mm";
                tenthRow.Cells[2].Format.LeftIndent = "1mm";
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("TOTAL_CUTTING_TIME"), "="), tenthRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, isTotal: false), tenthRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
            }
            TextFrame secondTextFrame = fifthRow.Cells[2].AddTextFrame();
            secondTextFrame.Height = fifthRow.Height;
            secondTextFrame.Width = fifthTable.Columns[2].Width;
            Table eighthTable = secondTextFrame.AddTable();
            _ = eighthTable.AddColumn("40mm");
            _ = eighthTable.AddColumn(text);
            _ = eighthTable.AddColumn("40mm");
            Row eleventhRow = eighthTable.AddRow();
            eleventhRow.Height = height;
            AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Localized("TOTAL_SHEET_WEIGHT"), nestingReportSheet.MeasurementUnit), "="), eleventhRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
            AddCellText(sheetTotalWeight.ToString("0.00", CultureInfo.CurrentCulture), eleventhRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
            Table ninthTable = secondTextFrame.AddTable();
            ninthTable.Rows.HeightRule = RowHeightRule.Exactly;
            _ = ninthTable.AddColumn("40mm");
            _ = ninthTable.AddColumn(text);
            _ = ninthTable.AddColumn("40mm");
            Row twelfthRow = ninthTable.AddRow();
            twelfthRow.Height = 2;
            AddCellText($"{string.Empty}", twelfthRow.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            AddCellText(string.Empty, twelfthRow.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            Table tenthTable = secondTextFrame.AddTable();
            _ = tenthTable.AddColumn("40mm");
            _ = tenthTable.AddColumn(text);
            _ = tenthTable.AddColumn("40mm");
            Row row14 = tenthTable.AddRow();
            row14.Height = height;
            AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} ({1}) {2}", Localized("CUTTING_PATH_LENGTH"), Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? "inch" : "mm", "="), row14.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
            AddCellText(nestingReportSheet.CuttingLength.ToString("0.00", CultureInfo.CurrentCulture), row14.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
            Table eleventhTable = secondTextFrame.AddTable();
            eleventhTable.Rows.HeightRule = RowHeightRule.Exactly;
            _ = eleventhTable.AddColumn("40mm");
            _ = eleventhTable.AddColumn(text);
            _ = eleventhTable.AddColumn("40mm");
            Row row15 = eleventhTable.AddRow();
            row15.Height = 2;
            AddCellText($"{string.Empty}", row15.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            AddCellText(string.Empty, row15.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
            Table twelfthTable = secondTextFrame.AddTable();
            _ = twelfthTable.AddColumn("40mm");
            _ = twelfthTable.AddColumn(text);
            _ = twelfthTable.AddColumn("40mm");
            Row row16 = twelfthTable.AddRow();
            row16.Height = height;
            AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} ({1}) {2}", Localized("MARKING_PATH_LENGTH"), Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? "inch" : "mm", "="), row16.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
            AddCellText(nestingReportSheet.MarkingCuttingLength.ToString("0.00", CultureInfo.CurrentCulture), row16.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
            if (pdfExportSettings.ShowExtraCutting)
            {
                AddVerticalSpace(section, 2);
                Table table14 = AddWideStatisticsTable(section);
                Row row17 = table14.AddRow();
                row17.Height = height;
                row17.Cells[0].Format.LeftIndent = "1mm";
                row17.Cells[2].Format.LeftIndent = "1mm";
                row17.Cells[4].Format.LeftIndent = "1mm";
                row17.Cells[6].Format.LeftIndent = "1mm";
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("TOTAL_CUTTING_TIME"), "="), row17.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                AddCellText(ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, isTotal: false), row17.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
            }
            AddVerticalSpace(section, 2);
            AddVerticalSpace(section, 10);
            AddVerticalSpace(section, 10);
            AddVerticalSpace(section, 10);
            Table table15 = section.AddTable();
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
            AddWrappedText(Localized("PART_NO"), wrap: true, 5, row18.Cells[0], Colors.Black, partListHeaderColor, isBold: true);
            AddCenteredText(Localized("PART_NAME"), row18.Cells[1], Colors.Black, partListHeaderColor, isBold: true);
            row18.Cells[1].MergeRight = 1;
            AddCenteredText(Localized("PART_SIZE"), row18.Cells[3], Colors.Black, partListHeaderColor, isBold: true);
            AddCenteredText(ReportHelper.AppendWeightV2(Localized("PART_WEIGHT"), nestingReportSheet.MeasurementUnit), row18.Cells[4], Colors.Black, partListHeaderColor, isBold: true);
            AddCenteredText(Localized("PART_CUTTING_TIME"), row18.Cells[5], Colors.Black, partListHeaderColor, isBold: true);
            AddCenteredText(Localized("QNTY"), row18.Cells[6], Colors.Black, partListHeaderColor, isBold: true);
            AddCenteredText(ReportHelper.AppendUnitV2(Localized("PART_PERIMETER")), row18.Cells[7], Colors.Black, partListHeaderColor, isBold: true);
            AddCenteredText(Localized("PART_NOTE"), row18.Cells[8], Colors.Black, partListHeaderColor, isBold: true);
            AddCenteredText(Localized("PART_NOTE_1"), row18.Cells[9], Colors.Black, partListHeaderColor, isBold: true);
            if (pdfExportSettings.ShowPartBarcodeCode)
            {
                nestingReportSheet.BarcodeImgFilePaths.Clear();
            }
            for (int i = 0; i < nestingReportSheet.Parts.Count; i++)
            {
                string? name = nestingReportSheet.Parts[i].Name;
                Row row19 = table15.AddRow();
                AddValueText((i + 1).ToString(CultureInfo.CurrentCulture), row19.Cells[0]);
                AddPartPictureAndName(name, nestingReportSheet.ShapesImgFilePaths[i], 17, row19.Cells[1], row19.Cells[2]);
                row19.Cells[1].Borders.Bottom.Color = Colors.Black;
                row19.Cells[1].Borders.Bottom.Width = CellBorderWidth;
                if (pdfExportSettings.ShowPartBarcodeCode && Utils.IsStringASCII(name))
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
                    row20.Cells[1].Borders.Bottom.Width = CellBorderWidth;
                    row20.Cells[9].Borders.Right.Color = Colors.Black;
                    row20.Cells[9].Borders.Right.Width = CellBorderWidth;
                    row20.Cells[5].MergeRight = 2;
                    string imagePath = Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, Guid.NewGuid() + ".bmp");
                    BarcodeHelper.GenerateBarcode((name.Length > 15) ? name[..15] : name, imagePath);
                    AddCenteredImage(imagePath, 18, row20.Cells[5]);
                    nestingReportSheet.BarcodeImgFilePaths.Add(imagePath);
                }
                row19.Cells[2].Borders.Left.Color = Colors.White;
                string empty = nestingReportSheet.Parts[i].Width.ToString(".##", CultureInfo.CurrentCulture) + "X" + nestingReportSheet.Parts[i].Height.ToString(".##", CultureInfo.CurrentCulture);
                if (Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.MM)
                {
                    empty = nestingReportSheet.Parts[i].Width.Round() + "X" + nestingReportSheet.Parts[i].Height.Round();
                }
                empty = empty + Environment.NewLine + nestingReportSheet.Parts[i].StrCirlceDiameters;
                AddValueText(empty, row19.Cells[3]);
                AddValueText(nestingReportSheet.Parts[i].NetWeight.ToString("0.000", CultureInfo.CurrentCulture), row19.Cells[4]);
                AddValueText(ReportHelper.AppendTime(nestingReportSheet.Parts[i].CuttingTime), row19.Cells[5]);
                AddValueText(nestingReportSheet.Parts[i].Quantity.ToString(CultureInfo.CurrentCulture), row19.Cells[6]);
                AddValueText(nestingReportSheet.Parts[i].Perimeter.ToString("0.00", CultureInfo.CurrentCulture), row19.Cells[7]);
                AddWrappedValueText(nestingReportSheet.Parts[i].Note, wrap: true, 15, row19.Cells[8]);
                AddWrappedValueText(nestingReportSheet.Parts[i].Note1, wrap: true, 15, row19.Cells[9]);
            }
            _ = pdfExportSettings.ShowExtraCutting;
            Row row21 = table15.AddRow();
            row21.Height = 20;
            AddHeaderLabel(Localized("TOTAL"), row21.Cells[0], isBold: true);
            AddHeaderLabel("", row21.Cells[1], isBold: true);
            row21.Cells[1].Borders.Right.Color = color;
            AddHeaderLabel("", row21.Cells[2], isBold: true);
            AddHeaderLabel("", row21.Cells[3], isBold: true);
            AddHeaderLabel(nestingReportSheet.TotalPartsWeight.ToString("0.000", CultureInfo.CurrentCulture), row21.Cells[4], isBold: true);
            AddHeaderLabel(ReportHelper.AppendTime(displayTimeDetails.TotalCuttingTime, isTotal: false), row21.Cells[5], isBold: true);
            AddHeaderLabel("", row21.Cells[6], isBold: true);
            AddHeaderLabel(nestingReportSheet.CuttingLength.ToString("0.00", CultureInfo.CurrentCulture), row21.Cells[7], isBold: true);
            AddHeaderLabel("", row21.Cells[8], isBold: true);
            AddHeaderLabel("", row21.Cells[9], isBold: true);
            if (pdfExportSettings.ShowCuttingCost && nestingReportSheet.TotalCuttingCost.Round(2) > 0.0)
            {
                AddVerticalSpace(section, 2);
                Table table16 = section.AddTable();
                table16.LeftPadding = 1;
                _ = table16.AddColumn("370");
                _ = table16.AddColumn("150");
                _ = table16.AddColumn("65");
                string arg = Localized("CUTTING_COST");
                string arg2 = Localized("METAL_COST");
                string arg3 = Localized("SCRAP_METAL_COST");
                string arg4 = Localized("TOTAL_COST");
                NumberFormatInfo currencyFormat = ReportHelper.GetReportCurrencyFormat(nestingReportSheet.CurrencyCulture);
                Row row22 = table16.AddRow();
                row22.Height = num;
                row22.Cells[1].Format.LeftIndent = "1mm";
                row22.Cells[2].Format.LeftIndent = "1mm";
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", arg, "="), row22.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, partListHeaderColor, isBold: true);
                AddCellText(nestingReportSheet.CuttingCost.Round(2).ToString("C", currencyFormat), row22.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, partListHeaderColor, isBold: true);
                Row row23 = table16.AddRow();
                row23.Height = num;
                row23.Cells[1].Format.LeftIndent = "1mm";
                row23.Cells[2].Format.LeftIndent = "1mm";
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", arg2, "="), row23.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, partListHeaderColor, isBold: true);
                AddCellText(nestingReportSheet.MetalCost.Round(2).ToString("C", currencyFormat), row23.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, partListHeaderColor, isBold: true);
                Row row24 = table16.AddRow();
                row24.Height = num;
                row24.Cells[1].Format.LeftIndent = "1mm";
                row24.Cells[2].Format.LeftIndent = "1mm";
                AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", arg3, "="), row24.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, partListHeaderColor, isBold: true);
                AddCellText(nestingReportSheet.ScrapMetalCost.Round(2).ToString("C", currencyFormat), row24.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, partListHeaderColor, isBold: true);
                if (pdfExportSettings.ShowTotalCutList)
                {
                    Row row25 = table16.AddRow();
                    row25.Height = num;
                    row25.Cells[1].Format.LeftIndent = "1mm";
                    row25.Cells[2].Format.LeftIndent = "1mm";
                    AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", arg4, "="), row25.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, partListHeaderColor, isBold: true);
                    AddCellText(nestingReportSheet.TotalCuttingCost.Round(2).ToString("C", currencyFormat), row25.Cells[2], Colors.Black, ParagraphAlignment.Right, VerticalAlignment.Center, partListHeaderColor, isBold: true);
                }
            }
        }

        private static Table CreatePageNoteFooter()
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
            cell.Borders.Width = CellBorderWidth;
            Cell otherCell = row.Cells[1];
            otherCell.VerticalAlignment = VerticalAlignment.Top;
            otherCell.Borders.Color = Colors.White;
            otherCell.Borders.Width = CellBorderWidth;
            string noteLabel = Localized("PART_NOTE") + ":";
            string empty = Localized("PAGE_NOTE");
            AddCellText(noteLabel, cell, Colors.White, ParagraphAlignment.Justify, VerticalAlignment.Top, Colors.White, isBold: true, 10.0);
            AddCellText(empty, otherCell, Colors.White, ParagraphAlignment.Justify, VerticalAlignment.Top, Colors.White, isBold: false, 10.0);
            Row otherRow = table.AddRow();
            otherRow.Height = 13;
            Cell secondCell = otherRow.Cells[2];
            AddPageNumberCell(secondCell, Colors.White, ParagraphAlignment.Justify, VerticalAlignment.Top, Colors.White);
            return table;
        }

        internal static bool HasAnyBevelPartInformation(NestingReport nestingReport)
        {
            int num = 0;
            while (true)
            {
                ArgumentNullException.ThrowIfNull(nestingReport);
                if (num < nestingReport.Content.Count)
                {
                    NestingReportSheet nestingReportSheet = nestingReport.Content[num];
                    if (!nestingReportSheet.BevelSummary.IsNullOrEmpty() && nestingReportSheet.BevelSummary.Any(partInfo => !partInfo.BevelParts.IsNullOrEmpty() && partInfo.BevelParts.Count != 0))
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

        private static void AddBevelReport(NestingReport nestingReport, string logoPath, Document document, PdfExportSettings pdfExportSettings)
        {
            if (!HasAnyBevelPartInformation(nestingReport))
            {
                return;
            }
            Section section = document.AddSection();
            ApplyPageSetup(section);
            Table table = section.AddTable();
            _ = table.AddColumn("52mm");
            _ = table.AddColumn("53mm");
            _ = table.AddColumn("103mm");
            Row row = table.AddRow();
            Cell cell = table.Rows[0].Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Center;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(GetReportLogo(logoPath));
            image.Height = "13mm";
            Cell otherCell = row.Cells[1];
            AddCenteredText(Localized("Bevel_Operation_Report"), otherCell, Colors.White);
            otherCell.Format.Alignment = ParagraphAlignment.Left;
            Cell secondCell = row.Cells[2];
            AddCenteredText(DateTime.Now.ToString(ReportDateFormat, CultureInfo.CurrentUICulture.DateTimeFormat), secondCell, Colors.White);
            secondCell.Format.Alignment = ParagraphAlignment.Right;
            secondCell.Format.Borders.DistanceFromTop = 1;
            Table otherTable = section.AddTable();
            otherTable.LeftPadding = 0;
            _ = otherTable.AddColumn("35");
            _ = otherTable.AddColumn("30");
            _ = otherTable.AddColumn("100");
            _ = otherTable.AddColumn("420");
            Row otherRow = otherTable.AddRow();
            otherRow.Height = 13;
            AddWrappedText(Localized("PART_NO"), wrap: true, 5, otherRow.Cells[0], Colors.Black, partListHeaderColor, isBold: true);
            AddCenteredText(Localized("PART_NAME"), otherRow.Cells[1], Colors.Black, partListHeaderColor, isBold: true);
            otherRow.Cells[1].MergeRight = 1;
            AddCenteredText(Localized("PART_NOTE"), otherRow.Cells[3], Colors.Black, partListHeaderColor, isBold: true);
            int num = 0;
            for (int i = 0; i < nestingReport.Content.Count; i++)
            {
                NestingReportSheet nestingReportSheet = nestingReport.Content[i];
                if (nestingReportSheet.BevelSummary.IsNullOrEmpty())
                {
                    continue;
                }
                IReadOnlyList<PartInfo> bevelSummary = nestingReportSheet.BevelSummary;
                for (int j = 0; j < bevelSummary.Count; j++)
                {
                    if (bevelSummary[j].BevelParts is not { Count: > 0 } bevelParts)
                    {
                        continue;
                    }
                    for (int k = 0; k < bevelParts.Count; k++)
                    {
                        PartInfo partInfo = bevelParts[k];
                        num++;
                        Row secondRow = otherTable.AddRow();
                        AddValueText(num.ToString(CultureInfo.CurrentCulture), secondRow.Cells[0]);
                        AddPartPictureAndName(partInfo.Name, partInfo.ShapesImgFilePath, 17, secondRow.Cells[1], secondRow.Cells[2]);
                        secondRow.Cells[1].Borders.Bottom.Color = Colors.Black;
                        secondRow.Cells[1].Borders.Bottom.Width = CellBorderWidth;
                        string empty = $"{partInfo.Note}";
                        if (!string.IsNullOrEmpty(partInfo.StrCirlceDiameters))
                        {
                            empty = $"{partInfo.StrCirlceDiameters}{Environment.NewLine}{partInfo.Note}";
                        }
                        ParagraphFormat format = secondRow.Cells[3].Format;
                        Unit rightIndent = secondRow.Cells[3].Format.LeftIndent = 2;
                        format.RightIndent = rightIndent;
                        AddCellText(empty, secondRow.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center);
                        secondRow.Cells[2].Borders.Left.Color = Colors.White;
                    }
                }
            }
            if (!pdfExportSettings.SavePdfSeparately)
            {
                section.PageSetup.DifferentFirstPageHeaderFooter = false;
                AddPageNumberFooter(section);
                return;
            }
            AddNoteFooter(pdfExportSettings.SavePdfSeparately, section);
            if (!pdfExportSettings.SavePdfSeparately)
            {
                section.PageSetup.DifferentFirstPageHeaderFooter = false;
                AddPageNumberFooter(section);
            }
            else
            {
                AddNoteFooter(pdfExportSettings.SavePdfSeparately, section);
            }
        }

        private static void AddJobSummary(NestingReport nestingReport, string logoPath, Document document, PdfExportSettings pdfExportSettings)
        {
            Configuration configuration = Configuration.GetConfiguration();
            int num = 10;
            Section section = document.AddSection();
            ApplyPageSetup(section);
            Table table = section.AddTable();
            _ = table.AddColumn("52mm");
            _ = table.AddColumn("53mm");
            _ = table.AddColumn("103mm");
            Row row = table.AddRow();
            Cell cell = table.Rows[0].Cells[0];
            cell.VerticalAlignment = VerticalAlignment.Center;
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Left;
            Image image = paragraph.AddImage(GetReportLogo(logoPath));
            image.Height = "13mm";
            Cell otherCell = row.Cells[2];
            AddCenteredText(DateTime.Now.ToString(ReportDateFormat, CultureInfo.CurrentUICulture.DateTimeFormat), otherCell, Colors.White);
            otherCell.Format.Alignment = ParagraphAlignment.Right;
            otherCell.Format.Borders.DistanceFromTop = 1;
            if (pdfExportSettings.ShowTotalJobList)
            {
                NestedSheetSummary jobSummary = ReportHelper.GetJobSummary(nestingReport);
                if (jobSummary != null)
                {
                    Cell secondCell = row.Cells[1];
                    AddCenteredText(Localized("TOTAL_JOB_LIST"), secondCell, Colors.White);
                    secondCell.Format.Alignment = ParagraphAlignment.Right;
                    AddVerticalSpace(section, 2);
                    Table otherTable = AddWideStatisticsTable(section);
                    Row otherRow = otherTable.AddRow();
                    otherRow.Height = num;
                    otherRow.Cells[0].Format.LeftIndent = "1mm";
                    otherRow.Cells[2].Format.LeftIndent = "1mm";
                    AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("TOTAL_USED_SHEET"), "="), otherRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                    AddCellText(jobSummary.TotalUsedSheets.ToString(CultureInfo.CurrentCulture), otherRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    AddVerticalSpace(section, 2);
                    if (pdfExportSettings.ShowPartCuttingTime ?? true)
                    {
                        Table secondTable = AddStatisticsTable(section);
                        Row secondRow = secondTable.AddRow();
                        secondRow.Height = num;
                        secondRow.Cells[0].Format.LeftIndent = "1mm";
                        secondRow.Cells[2].Format.LeftIndent = "1mm";
                        secondRow.Cells[4].Format.LeftIndent = "1mm";
                        secondRow.Cells[6].Format.LeftIndent = "1mm";
                        AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Localized("TOTAL"), Localized("PART_CUTTING_TIME"), "="), secondRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(ReportHelper.AppendTime(jobSummary.TotalPartCuttingTime, isTotal: false), secondRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                        AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("TOTAL_PIERCING_QTY"), "="), secondRow.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(jobSummary.TotalSheetsPiericing.ToString(CultureInfo.CurrentCulture), secondRow.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    }
                    AddVerticalSpace(section, 2);
                    double partsRatio = jobSummary.TotalPartsWeight / jobSummary.TotalSheetsWeight;
                    double reusableRatio = jobSummary.TotalReusableSheetsWeight / jobSummary.TotalSheetsWeight;
                    double wasteRatio = jobSummary.TotalWasteSheetsWeight / jobSummary.TotalSheetsWeight;
                    NumberFormatInfo percentageFormat = (NumberFormatInfo)CultureInfo.CurrentCulture.NumberFormat.Clone();
                    percentageFormat.PercentDecimalSeparator = ".";
                    Table thirdTable = AddStatisticsTable(section);
                    Row thirdRow = thirdTable.AddRow();
                    thirdRow.Height = num;
                    thirdRow.Cells[0].Format.LeftIndent = "1mm";
                    thirdRow.Cells[2].Format.LeftIndent = "1mm";
                    thirdRow.Cells[4].Format.LeftIndent = "1mm";
                    thirdRow.Cells[6].Format.LeftIndent = "1mm";
                    AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("TOTAL_PIERCING_TIME"), "="), thirdRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                    AddCellText(ReportHelper.AppendTime(jobSummary.TotalPiercingTime, isTotal: false), thirdRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Localized("TOTAL_PARTS_WEIGHT"), configuration.MeasurementUnit), "="), thirdRow.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                    AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", jobSummary.TotalPartsWeight.ToString("0.00", CultureInfo.CurrentCulture), partsRatio.ToString("P", percentageFormat).Replace("%", string.Empty, StringComparison.Ordinal).Trim()), thirdRow.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    AddVerticalSpace(section, 2);
                    if (pdfExportSettings.ShowLeadInOutCuttingTime ?? true)
                    {
                        Table fourthTable = AddStatisticsTable(section);
                        Row fourthRow = fourthTable.AddRow();
                        fourthRow.Height = num;
                        fourthRow.Cells[0].Format.LeftIndent = "1mm";
                        fourthRow.Cells[2].Format.LeftIndent = "1mm";
                        fourthRow.Cells[4].Format.LeftIndent = "1mm";
                        fourthRow.Cells[6].Format.LeftIndent = "1mm";
                        AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Localized("TOTAL"), Localized("LEAD_IN_OUT_TIME"), "="), fourthRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(ReportHelper.AppendTime(jobSummary.TotalLeadInOutTime, isTotal: false), fourthRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                        AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Localized("TOTAL"), ReportHelper.AppendWeightV2(Localized("REUSABLE"), configuration.MeasurementUnit), "="), fourthRow.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", jobSummary.TotalReusableSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture), reusableRatio.ToString("P", percentageFormat).Replace("%", string.Empty, StringComparison.Ordinal).Trim()), fourthRow.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    }
                    AddVerticalSpace(section, 2);
                    if (pdfExportSettings.ShowRapidTraverseTime ?? true)
                    {
                        Table fifthTable = AddStatisticsTable(section);
                        Row fifthRow = fifthTable.AddRow();
                        fifthRow.Height = num;
                        fifthRow.Cells[0].Format.LeftIndent = "1mm";
                        fifthRow.Cells[2].Format.LeftIndent = "1mm";
                        fifthRow.Cells[4].Format.LeftIndent = "1mm";
                        fifthRow.Cells[6].Format.LeftIndent = "1mm";
                        AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Localized("TOTAL"), Localized("RAPID_TRAVERSE_TIME"), "="), fifthRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(ReportHelper.AppendTime(jobSummary.TotalRapidTraverseTime, isTotal: false), fifthRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                        AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Localized("TOTAL"), ReportHelper.AppendWeightV2(Localized("SCRAP"), configuration.MeasurementUnit), "="), fifthRow.Cells[4], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} (% {1})", jobSummary.TotalWasteSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture), wasteRatio.ToString("P", percentageFormat).Replace("%", string.Empty, StringComparison.Ordinal).Trim()), fifthRow.Cells[6], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    }
                    AddVerticalSpace(section, 2);
                    Table sixthTable = section.AddTable();
                    sixthTable.LeftPadding = 0;
                    sixthTable.TopPadding = 0;
                    string text = "0.75mm";
                    _ = sixthTable.AddColumn("70.75mm");
                    _ = sixthTable.AddColumn("55.7mm");
                    _ = sixthTable.AddColumn("80.75mm");
                    Row sixthRow = sixthTable.AddRow();
                    if (pdfExportSettings.ShowExtraCutting)
                    {
                        sixthRow.Height = 51;
                        TextFrame textFrame = sixthRow.Cells[0].AddTextFrame();
                        textFrame.Height = num * 4;
                        textFrame.Width = sixthTable.Columns[0].Width;
                        Table seventhTable = textFrame.AddTable();
                        seventhTable.LeftPadding = 0;
                        seventhTable.TopPadding = 0;
                        _ = seventhTable.AddColumn("12mm");
                        _ = seventhTable.AddColumn("28mm");
                        _ = seventhTable.AddColumn(text);
                        _ = seventhTable.AddColumn("30mm");
                        Row seventhRow = seventhTable.AddRow();
                        seventhRow.Height = num;
                        seventhRow.Cells[0].Format.LeftIndent = "1mm";
                        seventhRow.Cells[1].Format.LeftIndent = "1mm";
                        seventhRow.Cells[3].Format.LeftIndent = "1mm";
                        AddCellText(Localized("LOOPS"), seventhRow.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(ReportHelper.AppendTime(jobSummary.TotalExraCuttingLoopTime, isTotal: false), seventhRow.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                        Row eighthRow = seventhTable.AddRow();
                        eighthRow.Height = num;
                        eighthRow.Cells[0].Format.LeftIndent = "1mm";
                        eighthRow.Cells[1].Format.LeftIndent = "1mm";
                        eighthRow.Cells[3].Format.LeftIndent = "1mm";
                        AddCellText(Localized("MICROJOINT"), eighthRow.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(ReportHelper.AppendTime(jobSummary.TotalExraCuttingMicroJointTime, isTotal: false), eighthRow.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                        Row ninthRow = seventhTable.AddRow();
                        ninthRow.Height = num;
                        ninthRow.Cells[0].Format.LeftIndent = "1mm";
                        ninthRow.Cells[1].Format.LeftIndent = "1mm";
                        ninthRow.Cells[3].Format.LeftIndent = "1mm";
                        AddCellText(Localized("COMMON_LINES"), ninthRow.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(ReportHelper.AppendTime(jobSummary.TotalExraCuttingCommonLinesTime, isTotal: false), ninthRow.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                        Row tenthRow = seventhTable.AddRow();
                        tenthRow.Height = num;
                        tenthRow.Cells[0].Format.LeftIndent = "1mm";
                        tenthRow.Cells[1].Format.LeftIndent = "1mm";
                        tenthRow.Cells[3].Format.LeftIndent = "1mm";
                        AddCellText(Localized("MARKING"), tenthRow.Cells[1], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(ReportHelper.AppendTime(jobSummary.TotalExraCuttingMarkingTime, isTotal: false), tenthRow.Cells[3], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                        seventhRow.Cells[0].MergeDown = 3;
                        AddTextFrameLabel(string.Format(CultureInfo.CurrentCulture, "{0} {1} =", Localized("TOTAL"), Localized("EXTRA_CUTTING_TIME")), seventhRow.Cells[0], Colors.Black, ParagraphAlignment.Center, VerticalAlignment.Center, 50, seventhTable.Columns[0].Width, labelShadingColor, isBold: true);
                    }
                    else
                    {
                        sixthRow.Height = num;
                        TextFrame otherTextFrame = sixthRow.Cells[0].AddTextFrame();
                        otherTextFrame.Height = num;
                        otherTextFrame.Width = sixthTable.Columns[0].Width;
                        Table eighthTable = otherTextFrame.AddTable();
                        eighthTable.LeftPadding = 0;
                        eighthTable.TopPadding = 0;
                        _ = eighthTable.AddColumn("40mm");
                        _ = eighthTable.AddColumn(text);
                        _ = eighthTable.AddColumn("30mm");
                        Row eleventhRow = eighthTable.AddRow();
                        eleventhRow.Height = num;
                        eleventhRow.Cells[0].Format.LeftIndent = "1mm";
                        eleventhRow.Cells[2].Format.LeftIndent = "1mm";
                        AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("TOTAL_CUTTING_TIME"), "="), eleventhRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(ReportHelper.AppendTime(jobSummary.TotalCuttingTime, isTotal: false), eleventhRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    }
                    TextFrame secondTextFrame = sixthRow.Cells[2].AddTextFrame();
                    secondTextFrame.Height = sixthRow.Height;
                    secondTextFrame.Width = sixthTable.Columns[2].Width;
                    Table ninthTable = secondTextFrame.AddTable();
                    _ = ninthTable.AddColumn("45mm");
                    _ = ninthTable.AddColumn(text);
                    _ = ninthTable.AddColumn("35mm");
                    Row twelfthRow = ninthTable.AddRow();
                    twelfthRow.Height = num;
                    AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", ReportHelper.AppendWeightV2(Localized("TOTAL_SHEET_WEIGHT"), configuration.MeasurementUnit), "="), twelfthRow.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                    AddCellText(jobSummary.TotalSheetsWeight.ToString("0.00", CultureInfo.CurrentCulture), twelfthRow.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    Table tenthTable = secondTextFrame.AddTable();
                    tenthTable.Rows.HeightRule = RowHeightRule.Exactly;
                    _ = tenthTable.AddColumn("40mm");
                    _ = tenthTable.AddColumn(text);
                    _ = tenthTable.AddColumn("40mm");
                    Row row14 = tenthTable.AddRow();
                    row14.Height = 2;
                    AddCellText($"{string.Empty}", row14.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    AddCellText(string.Empty, row14.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    Table eleventhTable = secondTextFrame.AddTable();
                    _ = eleventhTable.AddColumn("45mm");
                    _ = eleventhTable.AddColumn(text);
                    _ = eleventhTable.AddColumn("35mm");
                    Row row15 = eleventhTable.AddRow();
                    row15.Height = num;
                    AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Localized("TOTAL"), ReportHelper.AppendUnitV2(Localized("CUTTING_PATH_LENGTH")), "="), row15.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                    AddCellText(jobSummary.TotalCuttingPathLength.ToString("0.00", CultureInfo.CurrentCulture), row15.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    Table twelfthTable = secondTextFrame.AddTable();
                    twelfthTable.Rows.HeightRule = RowHeightRule.Exactly;
                    _ = twelfthTable.AddColumn("40mm");
                    _ = twelfthTable.AddColumn(text);
                    _ = twelfthTable.AddColumn("40mm");
                    Row row16 = twelfthTable.AddRow();
                    row16.Height = 2;
                    AddCellText($"{string.Empty}", row16.Cells[0], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    AddCellText(string.Empty, row16.Cells[2], Colors.Transparent, ParagraphAlignment.Left, VerticalAlignment.Center, Colors.Transparent);
                    Table table14 = secondTextFrame.AddTable();
                    _ = table14.AddColumn("45mm");
                    _ = table14.AddColumn(text);
                    _ = table14.AddColumn("35mm");
                    Row row17 = table14.AddRow();
                    row17.Height = num;
                    AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1} {2}", Localized("TOTAL"), ReportHelper.AppendUnitV2(Localized("MARKING_PATH_LENGTH")), "="), row17.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                    AddCellText(jobSummary.TotalMarkingCuttingLength.ToString("0.00", CultureInfo.CurrentCulture), row17.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    if (pdfExportSettings.ShowExtraCutting)
                    {
                        AddVerticalSpace(section, 2);
                        Table table15 = AddWideStatisticsTable(section);
                        Row row18 = table15.AddRow();
                        row18.Height = num;
                        row18.Cells[0].Format.LeftIndent = "1mm";
                        row18.Cells[2].Format.LeftIndent = "1mm";
                        row18.Cells[4].Format.LeftIndent = "1mm";
                        row18.Cells[6].Format.LeftIndent = "1mm";
                        AddCellText(string.Format(CultureInfo.CurrentCulture, "{0} {1}", Localized("TOTAL_CUTTING_TIME"), "="), row18.Cells[0], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, labelShadingColor, isBold: true);
                        AddCellText(ReportHelper.AppendTime(jobSummary.TotalCuttingTime, isTotal: false), row18.Cells[2], Colors.Black, ParagraphAlignment.Left, VerticalAlignment.Center, color, isBold: true);
                    }
                }
                AddVerticalSpace(section, 2);
            }
            AddVerticalSpace(section, 2);
            AddVerticalSpace(section, 10);
            AddVerticalSpace(section, 10);
            AddVerticalSpace(section, 10);
            if (pdfExportSettings.ShowTotalCutList)
            {
                Table table16 = section.AddTable();
                _ = table16.AddColumn("52mm");
                _ = table16.AddColumn("53mm");
                _ = table16.AddColumn("103mm");
                Row row19 = table16.AddRow();
                Cell thirdCell = row19.Cells[1];
                AddCenteredText(Localized("Total_Cut_List"), thirdCell, Colors.White);
                thirdCell.Format.Alignment = ParagraphAlignment.Right;
                AddVerticalSpace(section, 10);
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
                AddWrappedText(Localized("PAGE"), wrap: true, 5, row20.Cells[0], Colors.Black, partListHeaderColor, isBold: true);
                AddCenteredText(Localized("PART_NAME"), row20.Cells[1], Colors.Black, partListHeaderColor, isBold: true);
                row20.Cells[1].MergeRight = 1;
                AddCenteredText(Localized("PART_SIZE"), row20.Cells[3], Colors.Black, partListHeaderColor, isBold: true);
                AddCenteredText(ReportHelper.AppendWeightV2(Localized("PART_WEIGHT"), Configuration.GetConfiguration().MeasurementUnit), row20.Cells[4], Colors.Black, partListHeaderColor, isBold: true);
                AddCenteredText(Localized("PART_CUTTING_TIME"), row20.Cells[5], Colors.Black, partListHeaderColor, isBold: true);
                AddCenteredText(Localized("QNTY"), row20.Cells[6], Colors.Black, partListHeaderColor, isBold: true);
                AddCenteredText(ReportHelper.AppendUnitV2(Localized("PART_PERIMETER")), row20.Cells[7], Colors.Black, partListHeaderColor, isBold: true);
                AddCenteredText(Localized("PART_NOTE"), row20.Cells[8], Colors.Black, partListHeaderColor, isBold: true);
                AddCenteredText(Localized("PART_NOTE_1"), row20.Cells[9], Colors.Black, partListHeaderColor, isBold: true);
                List<PartSummary> list = [];
                NestedSheetSummary nestedSheetSummary = new();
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
                        PartSummary? partSummary = list.FirstOrDefault(otherPartSummary => Path.GetFileNameWithoutExtension(otherPartSummary.Picture).Equals(Path.GetFileNameWithoutExtension(content.ShapesImgFilePaths[otherIndex]), StringComparison.Ordinal));
                        bool flag = false;
                        if (partSummary == null)
                        {
                            flag = true;
                            partSummary = new PartSummary();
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
                for (int index = 0; index < list.Count; index++)
                {
                    PartSummary secondPartSummary = list[index];
                    Row row21 = table17.AddRow();
                    if (pdfExportSettings.ShowPartBarcodeCode && Utils.IsStringASCII(secondPartSummary.PartName))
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
                        row22.Cells[1].Borders.Bottom.Width = CellBorderWidth;
                        row22.Cells[9].Borders.Right.Color = Colors.Black;
                        row22.Cells[9].Borders.Right.Width = CellBorderWidth;
                        row22.Cells[5].MergeRight = 2;
                        if (index == list.Count - 1)
                        {
                            row22.Cells[5].Borders.Bottom.Color = Colors.Black;
                            row22.Cells[5].Borders.Bottom.Width = CellBorderWidth;
                        }
                        string imagePath = Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, Guid.NewGuid() + ".bmp");
                        BarcodeHelper.GenerateBarcode((secondPartSummary.PartName.Length > 15) ? secondPartSummary.PartName[..15] : secondPartSummary.PartName, imagePath);
                        AddCenteredImage(imagePath, 18, row22.Cells[5]);
                        nestingReport.Content[0].BarcodeImgFilePaths.Add(imagePath);
                    }
                    AddValueText(secondPartSummary.Page, row21.Cells[0]);
                    AddPartPictureAndName(secondPartSummary.PartName, secondPartSummary.Picture, 17, row21.Cells[1], row21.Cells[2]);
                    row21.Cells[1].Borders.Bottom.Color = Colors.Black;
                    row21.Cells[1].Borders.Bottom.Width = CellBorderWidth;
                    row21.Cells[2].Borders.Left.Color = Colors.White;
                    AddValueText(secondPartSummary.Rectangle, row21.Cells[3]);
                    AddValueText(secondPartSummary.NetWeight.ToString("N3", CultureInfo.CurrentCulture), row21.Cells[4]);
                    AddValueText(ReportHelper.AppendTime(secondPartSummary.CuttingTime), row21.Cells[5]);
                    AddValueText(secondPartSummary.Quantity.ToString(CultureInfo.CurrentCulture), row21.Cells[6]);
                    AddValueText(secondPartSummary.Perimeter.ToString("0.00", CultureInfo.CurrentCulture), row21.Cells[7]);
                    AddWrappedValueText(secondPartSummary.UserData, wrap: true, 15, row21.Cells[8]);
                    AddWrappedValueText(secondPartSummary.UserData2, wrap: true, 15, row21.Cells[9]);
                }
            }
            AddNoteFooter(onEveryPage: false, section);
        }

        private static void AddNoteFooter(bool onEveryPage, Section section)
        {
            Table table = CreatePageNoteFooter().Clone();
            if (onEveryPage)
            {
                section.PageSetup.DifferentFirstPageHeaderFooter = false;
                section.Footers.Primary.Add(table);
            }
            else
            {
                section.PageSetup.DifferentFirstPageHeaderFooter = true;
                section.Footers.FirstPage.Add(table);
                AddPageNumberFooter(section);
            }
        }

        private static void AddPageNumberFooter(Section section)
        {
            Paragraph paragraph = new();
            string text = string.Format(CultureInfo.CurrentCulture, "{0} : ", Localized("PAGE"));
            _ = paragraph.AddText(text);
            _ = paragraph.AddPageField();
            paragraph.Format.RightIndent = "1mm";
            paragraph.Format.Font.Name = "Arial MT";
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Font.Size = 7;
            paragraph.Format.Alignment = ParagraphAlignment.Right;
            section.Footers.Primary.Add(paragraph);
        }

        private static string Localized(string key)
        {
            return resourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? string.Empty;
        }

        private static void AddValueText(string? text, Cell cell)
        {
            AddCenteredText(text, cell, Colors.Black);
        }

        private static void AddWrappedValueText(string? text, bool wrap, int wrapLength, Cell cell)
        {
            if (wrap)
            {
                text = Utils.WrapLargeWord(text, wrapLength);
            }
            AddCenteredText(text, cell, Colors.Black);
        }

        private static void AddHeaderLabel(string text, Cell cell, bool isBold)
        {
            if (isBold)
            {
                AddCenteredText(text, cell, Colors.Black, color, isBold: true);
            }
            else
            {
                AddCenteredText(text, cell, Colors.Black);
            }
        }

        private static void AddWrappedText(string text, bool wrap, int wrapLength, Cell cell, Color firstColor, Color? secondColor = null, bool isBold = false)
        {
            if (wrap)
            {
                text = Utils.WrapLargeWord(text, wrapLength);
            }
            AddCenteredText(text, cell, firstColor, secondColor, isBold);
        }

        private static void AddCenteredText(string? text, Cell cell, Color firstColor, Color? secondColor = null, bool isBold = false)
        {
            AddCellText(text, cell, firstColor, ParagraphAlignment.Center, VerticalAlignment.Center, secondColor, isBold);
        }

        private static void AddCellText(string? text, Cell cell, Color firstColor, ParagraphAlignment alignment, VerticalAlignment verticalAlignment, Color? secondColor = null, bool isBold = false, double size = 7.0)
        {
            if (string.IsNullOrEmpty(text))
            {
                text = "";
            }
            Paragraph paragraph = cell.AddParagraph();
            _ = paragraph.AddFormattedText(Convert.ToString(text), isBold ? TextFormat.Bold : TextFormat.NotBold);
            paragraph.Format.Font.Name = "Arial MT";
            paragraph.Format.Font.Size = size;
            cell.Format.Alignment = alignment;
            cell.VerticalAlignment = verticalAlignment;
            cell.Borders.Color = firstColor;
            cell.Borders.Width = CellBorderWidth;
            if (secondColor.HasValue)
            {
                cell.Shading.Color = secondColor.Value;
            }
        }

        private static void AddPageNumberCell(Cell cell, Color firstColor, ParagraphAlignment alignment, VerticalAlignment verticalAlignment, Color? secondColor = null)
        {
            string text = string.Format(CultureInfo.CurrentCulture, "{0} : ", Localized("PAGE"));
            Paragraph paragraph = cell.AddParagraph();
            _ = paragraph.AddText(text);
            _ = paragraph.AddPageField();
            paragraph.Format.RightIndent = "1mm";
            paragraph.Format.Font.Name = "Arial MT";
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Font.Size = 7;
            paragraph.Format.Alignment = ParagraphAlignment.Right;
            cell.Format.Alignment = alignment;
            cell.VerticalAlignment = verticalAlignment;
            cell.Borders.Color = firstColor;
            cell.Borders.Width = CellBorderWidth;
            if (secondColor.HasValue)
            {
                cell.Shading.Color = secondColor.Value;
            }
        }

        private static void AddTextFrameLabel(string text, Cell cell, Color firstColor, ParagraphAlignment alignment, VerticalAlignment verticalAlignment, Unit height, Unit width, Color? secondColor = null, bool isBold = false)
        {
            if (string.IsNullOrEmpty(text))
            {
                text = "";
            }
            int num = 7;
            TextFrame textFrame = cell.AddTextFrame();
            textFrame.Height = height;
            textFrame.Width = width;
            textFrame.MarginLeft = (width.Point / 2) - 7;
            textFrame.Orientation = TextOrientation.Upward;
            Paragraph paragraph = textFrame.AddParagraph();
            _ = paragraph.AddFormattedText(Convert.ToString(text), isBold ? TextFormat.Bold : TextFormat.NotBold);
            paragraph.Format.Font.Name = "Arial MT";
            paragraph.Format.Font.Size = num;
            paragraph.Format.Alignment = alignment;
            paragraph.Format.LeftIndent = 0;
            paragraph.Format.RightIndent = 0;
            cell.Format.Alignment = alignment;
            cell.VerticalAlignment = verticalAlignment;
            cell.Borders.Color = firstColor;
            cell.Borders.Width = CellBorderWidth;
            if (secondColor.HasValue)
            {
                cell.Shading.Color = secondColor.Value;
            }
        }

        private static void AddPartPictureAndName(string? name, string? imagePath, int height, Cell firstCell, Cell secondCell)
        {
            Paragraph paragraph = firstCell.AddParagraph();
            paragraph.Format.LeftIndent = "0.5mm";
            Image image = paragraph.AddImage(imagePath ?? string.Empty);
            image.Height = height;
            firstCell.VerticalAlignment = VerticalAlignment.Center;
            paragraph.Format.Borders.DistanceFromTop = 2;
            AddValueText(name, secondCell);
        }

        private static void AddCenteredImage(string imagePath, int height, Cell cell)
        {
            Paragraph paragraph = cell.AddParagraph();
            paragraph.Format.Alignment = ParagraphAlignment.Center;
            paragraph.Format.Borders.DistanceFromTop = 3;
            Image image = paragraph.AddImage(imagePath);
            image.Height = height;
            image.LockAspectRatio = true;
            image.ScaleWidth = 3.5;
            cell.VerticalAlignment = VerticalAlignment.Center;
        }

    }
}
