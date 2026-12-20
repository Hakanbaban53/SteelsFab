using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CommonResources;
using SteelsCAM.Data;
using SteelsCAM.DrawingGeometry;
using Avalonia.Media.Imaging;

namespace SteelsCAM.CadCam
{
    public class ReportHelper
    {
        private class Class2542
        {
            private int int_0;

            private Dictionary<string, string> dictionary_0;

            public Class2542()
            {
                int_0 = 1;
                dictionary_0 = new Dictionary<string, string>();
            }

            public string method_0(string string_0)
            {
                string value;
                if (dictionary_0.TryGetValue(string_0, out value))
                {
                    return value;
                }
                value = int_0.ToString();
                dictionary_0.Add(string_0, value);
                int_0++;
                return value;
            }
        }

        private class Class2543
        {
            [CompilerGenerated]
            private string string_0;

            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private double double_1;

            [CompilerGenerated]
            private string string_1;

            [CompilerGenerated]
            private string string_2;

            [CompilerGenerated]
            private double double_2;

            [CompilerGenerated]
            private double double_3;

            [CompilerGenerated]
            private double double_4;

            [CompilerGenerated]
            private double double_5;

            public string String_0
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

            public double MaterialDensity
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

            public double MaterialThickness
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

            public string MaterialTypeName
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

            public string MaterialName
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

            public double CuttingSpeed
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

            public double Double_0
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

            public double Double_1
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

            public double Double_2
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

        [CompilerGenerated]
        private sealed class Class2544
        {
            public string string_0;

            public CamCanvas wpfcamCanvas_0;

            public PdfExportSettings pdfExportSettings_0;

            public PdfExportSettings pdfExportSettings_1;

            public bool bool_0;
        }

        [CompilerGenerated]
        private sealed class Class2545
        {
            private sealed class Class2546
            {

                public Class2544 class2544_0;

                public SheetInfo sheetInfo_0;

                public bool method_0(StockSheetInfo stockSheetInfo_0)
                {
                    return stockSheetInfo_0.StockSheetInfoId == sheetInfo_0.StockSheetId;
                }
            }

            public Class2544 class2544_0;

            public Configuration configuration_0;

            public string string_0;

            public double double_0;

            public string string_1;

            public string string_2;

            public double double_1;

            public double double_2;

            public double double_3;

            public double double_4;

            public List<NestingReportSheet> list_0;

            public List<NestingReportHeader> list_1;

            public List<int> list_2;

            public Class2542 class2542_0;

            public List<CAMShapeTool> list_3;

            public void method_0(CamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0)
            {
                Class2544 class2544_0 = this.class2544_0;
                if (sheetInfo_0.ReplicationCount == 0 || sheetInfo_0.ToolPath.Count < 2)
                {
                    return;
                }
                if (bool_0)
                {
                    SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
                    list_2.Add(sheetInfo_0.ReplicationCount);
                }
                double num = 0.0;
                double num2 = 0.0;
                if (sheetInfo_0.StockSheetId < 0)
                {
                    DataSet dataSet = new MachineMaster().FetchByMachineID(configuration_0.MachineId);
                    if (dataSet == null || dataSet.Tables.Count == 0)
                    {
                        return;
                    }
                    DataSet dataSet2 = new MaterialMaster().FetchByMaterialID(configuration_0.MaterialId);
                    if (dataSet2 == null || dataSet2.Tables.Count == 0)
                    {
                        return;
                    }
                    DataSet dataSet3 = new MaterialType().FetchByMaterialTypeID(configuration_0.MaterialTypeId);
                    if (dataSet3 == null || dataSet3.Tables.Count == 0)
                    {
                        return;
                    }
                    DataSet dataSet4 = new MaterialThickness().FetchByMaterialThicknessID(configuration_0.MaterialThicknessId);
                    if (dataSet4 == null || dataSet4.Tables.Count == 0)
                    {
                        return;
                    }
                    string_0 = dataSet.Tables[0].Rows[0]["MachineType"].ToString();
                    double_0 = dataSet2.Tables[0].Rows[0]["MaterialDensity"].ToString().ConvertToDoubleSafe();
                    string_1 = Convert.ToString(dataSet3.Tables[0].Rows[0]["MaterialTypeName"]);
                    string_2 = Convert.ToString(dataSet2.Tables[0].Rows[0]["MaterialName"]);
                    double_1 = dataSet4.Tables[0].Rows[0]["Thickness"].ToString().ConvertToDoubleSafe();
                    double_2 = dataSet4.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
                    double_3 = smethod_0(string_0);
                    double_4 = smethod_1(string_0, string_2);
                }
                else
                {
                    StockSheetInfo stockSheetInfo = StockManager.Current.StockSheetInfos.Where((StockSheetInfo stockSheetInfo_0) => stockSheetInfo_0.StockSheetInfoId == sheetInfo_0.StockSheetId).FirstOrDefault();
                    if (stockSheetInfo == null)
                    {
                        return;
                    }
                    DataSet dataSet5 = new MaterialMaster().FetchByMaterialID(stockSheetInfo.MaterialId);
                    if (dataSet5 == null || dataSet5.Tables.Count == 0)
                    {
                        return;
                    }
                    DataSet dataSet6 = new MaterialThickness().FetchByMaterialThicknessID(stockSheetInfo.MaterialThicknessId);
                    if (dataSet6 == null || dataSet6.Tables.Count == 0)
                    {
                        return;
                    }
                    DataSet dataSet7 = new MaterialType().FetchByMaterialTypeID(dataSet6.Tables[0].Rows[0]["MaterialTypeId"].ConvertToInt32Safe());
                    if (dataSet7 == null || dataSet7.Tables.Count == 0)
                    {
                        return;
                    }
                    string_0 = stockSheetInfo.MachineName;
                    double_0 = dataSet5.Tables[0].Rows[0]["MaterialDensity"].ToString().ConvertToDoubleSafe();
                    string_1 = Convert.ToString(dataSet7.Tables[0].Rows[0]["MaterialTypeName"]);
                    string_2 = Convert.ToString(dataSet5.Tables[0].Rows[0]["MaterialName"]);
                    double_1 = dataSet6.Tables[0].Rows[0]["Thickness"].ToString().ConvertToDoubleSafe();
                    double_2 = dataSet6.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
                    double_3 = smethod_0(string_0);
                    double_4 = smethod_1(string_0, string_2);
                }
                NestingReportHeader item = new()
                {
                    MachineName = string_0,
                    SheetHeight = wpfcamCanvas_0.MCanvasSize.Height,
                    SheetWidth = wpfcamCanvas_0.MCanvasSize.Width,
                    SheetMaterial = string_2,
                    SheetAmperage = string_1,
                    CustomerName = wpfcamCanvas_0.ConfigurationSettings.PdfExportSettings.CustomerName,
                    SheetThickness = double_1.ToString(),
                    FileName = Path.GetFileNameWithoutExtension(this.class2544_0.string_0),
                    LogoPath = this.class2544_0.pdfExportSettings_0.CustomerLogo,
                    Repeats = wpfcamCanvas_0.CurrentSheetReplicateCount,
                    ArrRepeats = list_2.ToArray()
                };
                list_1.Add(item);
                double num3 = 15000.0;
                if (configuration_0.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
                {
                    double_4 *= 0.03937;
                    num3 *= 0.03937;
                }
                Class2543 class2543_ = new()
                {
                    String_0 = string_0,
                    MaterialDensity = double_0,
                    MaterialThickness = double_1,
                    MaterialName = string_2,
                    MaterialTypeName = string_1,
                    CuttingSpeed = double_2,
                    Double_0 = double_3,
                    Double_1 = double_4,
                    Double_2 = num3
                };
                smethod_4(wpfcamCanvas_0, configuration_0, class2543_, list_0, ref num, ref num2, this.class2544_0.wpfcamCanvas_0.GetCurrentCamShapes(), class2542_0, this.class2544_0.bool_0 ? this.class2544_0.pdfExportSettings_1 : this.class2544_0.pdfExportSettings_0, sheetInfo_0);
                list_3.AddRange(this.class2544_0.wpfcamCanvas_0.GetCurrentCamShapes());
            }
        }

        [CompilerGenerated]
        private sealed class Class2556
        {
            public CAMShapeTool camshapeTool_0;

            public ToolPath toolPath_0;

            public bool method_0(LeadPoint leadPoint_0)
            {
                if (leadPoint_0.CamShape != null)
                {
                    if (!(leadPoint_0.CamShape.Id == camshapeTool_0.Id))
                    {
                        return leadPoint_0.CamShape.Data.ToString() == camshapeTool_0.Data.ToString();
                    }
                    return true;
                }
                return false;
            }

            public bool method_1(KeyValuePair<string, int> keyValuePair_0)
            {
                return keyValuePair_0.Key == camshapeTool_0.Id;
            }
        }

        [CompilerGenerated]
        private sealed class Class2558
        {
            private sealed class Class2559
            {

                public Class2556 class2556_0;

                public ConnectedPartInfo connectedPartInfo_0;

                public bool method_0(LeadPoint leadPoint_0)
                {
                    if (leadPoint_0.CamShape != null)
                    {
                        return leadPoint_0.CamShape.Id == connectedPartInfo_0.Part.Id;
                    }
                    return false;
                }
            }

            public Class2556 class2556_0;

            public List<LeadPoint> list_0;

            public void method_0(ConnectedPartInfo connectedPartInfo_0)
            {
                Class2556 class2556_0 = this.class2556_0;
                list_0.AddRange((from leadPoint_0 in this.class2556_0.toolPath_0.Skip(1).ToList()
                                 where leadPoint_0.CamShape != null && leadPoint_0.CamShape.Id == connectedPartInfo_0.Part.Id
                                 select leadPoint_0).ToList());
            }
        }

        [CompilerGenerated]
        private sealed class Class2560
        {
            public CAMShapeTool camshapeTool_0;

            public ToolPath toolPath_0;

            public bool method_0(LeadPoint leadPoint_0)
            {
                if (leadPoint_0.CamShape != null)
                {
                    if (!(leadPoint_0.CamShape.Id == camshapeTool_0.Id))
                    {
                        return leadPoint_0.CamShape.Data.ToString() == camshapeTool_0.Data.ToString();
                    }
                    return true;
                }
                return false;
            }

            public bool method_1(KeyValuePair<string, int> keyValuePair_0)
            {
                return keyValuePair_0.Key == camshapeTool_0.Id;
            }
        }

        [CompilerGenerated]
        private sealed class Class2562
        {
            private sealed class Class2563
            {

                public Class2560 class2560_0;

                public ConnectedPartInfo connectedPartInfo_0;

                public bool method_0(LeadPoint leadPoint_0)
                {
                    if (leadPoint_0.CamShape != null)
                    {
                        return leadPoint_0.CamShape.Id == connectedPartInfo_0.Part.Id;
                    }
                    return false;
                }
            }

            public Class2560 class2560_0;

            public List<LeadPoint> list_0;

            public void method_0(ConnectedPartInfo connectedPartInfo_0)
            {
                Class2560 class2560_0 = this.class2560_0;
                list_0.AddRange((from leadPoint_0 in this.class2560_0.toolPath_0.Skip(1).ToList()
                                 where leadPoint_0.CamShape != null && leadPoint_0.CamShape.Id == connectedPartInfo_0.Part.Id
                                 select leadPoint_0).ToList());
            }
        }

        private static ResourceManager resourceManager_0 = CustomResourceManager.PDFResourceManager();

        private static double smethod_0(string string_2)
        {
            double result = 0.0;
            switch (string_2.Trim().ToUpper())
            {
                case "PLASMA":
                case "PLASMA 400AMP":
                case "PLASMA 460AMP":
                case "GRATING":
                    result = 0.3;
                    break;
                case "OXYGEN":
                    result = 2.0;
                    break;
                case "FIB210":
                case "FIB3000":
                    result = 0.1;
                    break;
            }
            return result;
        }

        private static double smethod_1(string string_2, string string_3)
        {
            double result = 6350.0;
            switch (string_2.Trim().ToUpper())
            {
                case "FIB210":
                case "FIB3000":
                    {
                        double num = smethod_2(string_3);
                        if (num > 0.0)
                        {
                            result = num;
                        }
                        break;
                    }
            }
            return result;
        }

        private static double smethod_2(string string_2)
        {
            string value = "MILDSTEEL".ToUpperInvariant();
            string value2 = "GALVANIZED".ToUpperInvariant();
            string value3 = "STAINLESS".ToUpperInvariant();
            string value4 = "ALUMINUM".ToUpperInvariant();
            string text = string_2.ToUpperInvariant();
            if (text.Contains(value2))
            {
                return 5000.0;
            }
            if (text.Contains(value3))
            {
                return 7000.0;
            }
            if (text.Contains(value4))
            {
                return 7000.0;
            }
            if (text.Contains(value))
            {
                return 5500.0;
            }
            return 0.0;
        }

        internal static bool CanReportSheet(int copies, int toolPathPointCount) => copies != 0 && toolPathPointCount >= 2;

        public static bool CreateSheetReport(string string_2, string string_3, CamCanvas wpfcamCanvas_0, List<string> list_0, PdfExportSettings pdfExportSettings_0, PdfExportSettings pdfExportSettings_1, bool bool_0 = false, Func<int, string> func_44 = null)
        {
            bool result = false;
            try
            {
                Configuration configuration_0 = Configuration.GetConfiguration();
                string string_4 = string.Empty;
                double double_0 = 0.0;
                string string_5 = string.Empty;
                string string_6 = string.Empty;
                double double_1 = 0.0;
                double double_2 = 0.0;
                double double_3 = 0.0;
                double double_4 = 0.0;
                List<NestingReportSheet> list_1 = new();
                List<NestingReportHeader> list_2 = new();
                List<int> list_3 = new();
                Class2542 class2542_0 = new();
                List<CAMShapeTool> list_4 = new();
                SheetHelper.SaveSheet(wpfcamCanvas_0, wpfcamCanvas_0.SelectedPanel.Name);
                SheetHelper.ExecuteOnSheetsInSquence(wpfcamCanvas_0, (CamCanvas wPFCamCanvas, SheetInfo sheetInfo_0, int int_0, bool flag) =>
                {
                    if (CanReportSheet(sheetInfo_0.ReplicationCount, sheetInfo_0.ToolPath.Count))
                    {
                        if (flag)
                        {
                            SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wPFCamCanvas);
                            list_3.Add(sheetInfo_0.ReplicationCount);
                        }
                        double double_5 = 0.0;
                        double double_6 = 0.0;
                        if (sheetInfo_0.StockSheetId < 0)
                        {
                            DataSet dataSet = new MachineMaster().FetchByMachineID(configuration_0.MachineId);
                            if (dataSet == null || dataSet.Tables.Count == 0)
                            {
                                return;
                            }
                            DataSet dataSet2 = new MaterialMaster().FetchByMaterialID(configuration_0.MaterialId);
                            if (dataSet2 == null || dataSet2.Tables.Count == 0)
                            {
                                return;
                            }
                            DataSet dataSet3 = new MaterialType().FetchByMaterialTypeID(configuration_0.MaterialTypeId);
                            if (dataSet3 == null || dataSet3.Tables.Count == 0)
                            {
                                return;
                            }
                            DataSet dataSet4 = new MaterialThickness().FetchByMaterialThicknessID(configuration_0.MaterialThicknessId);
                            if (dataSet4 == null || dataSet4.Tables.Count == 0)
                            {
                                return;
                            }
                            string_4 = dataSet.Tables[0].Rows[0]["MachineType"].ToString();
                            double_0 = dataSet2.Tables[0].Rows[0]["MaterialDensity"].ToString().ConvertToDoubleSafe();
                            string_5 = Convert.ToString(dataSet3.Tables[0].Rows[0]["MaterialTypeName"]);
                            string_6 = Convert.ToString(dataSet2.Tables[0].Rows[0]["MaterialName"]);
                            double_1 = dataSet4.Tables[0].Rows[0]["Thickness"].ToString().ConvertToDoubleSafe();
                            double_2 = dataSet4.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
                            double_3 = smethod_0(string_4);
                            double_4 = smethod_1(string_4, string_6);
                        }
                        else
                        {
                            StockSheetInfo stockSheetInfo = StockManager.Current.StockSheetInfos.Where((StockSheetInfo stockSheetInfo_0) => stockSheetInfo_0.StockSheetInfoId == sheetInfo_0.StockSheetId).FirstOrDefault();
                            if (stockSheetInfo == null)
                            {
                                return;
                            }
                            DataSet dataSet5 = new MaterialMaster().FetchByMaterialID(stockSheetInfo.MaterialId);
                            if (dataSet5 == null || dataSet5.Tables.Count == 0)
                            {
                                return;
                            }
                            DataSet dataSet6 = new MaterialThickness().FetchByMaterialThicknessID(stockSheetInfo.MaterialThicknessId);
                            if (dataSet6 == null || dataSet6.Tables.Count == 0)
                            {
                                return;
                            }
                            DataSet dataSet7 = new MaterialType().FetchByMaterialTypeID(dataSet6.Tables[0].Rows[0]["MaterialTypeId"].ConvertToInt32Safe());
                            if (dataSet7 == null || dataSet7.Tables.Count == 0)
                            {
                                return;
                            }
                            string_4 = stockSheetInfo.MachineName;
                            double_0 = dataSet5.Tables[0].Rows[0]["MaterialDensity"].ToString().ConvertToDoubleSafe();
                            string_5 = Convert.ToString(dataSet7.Tables[0].Rows[0]["MaterialTypeName"]);
                            string_6 = Convert.ToString(dataSet5.Tables[0].Rows[0]["MaterialName"]);
                            double_1 = dataSet6.Tables[0].Rows[0]["Thickness"].ToString().ConvertToDoubleSafe();
                            double_2 = dataSet6.Tables[0].Rows[0]["CuttingSpeed"].ToString().ConvertToDoubleSafe();
                            double_3 = smethod_0(string_4);
                            double_4 = smethod_1(string_4, string_6);
                        }
                        NestingReportHeader item = new()
                        {
                            MachineName = string_4,
                            SheetHeight = wPFCamCanvas.MCanvasSize.Height,
                            SheetWidth = wPFCamCanvas.MCanvasSize.Width,
                            SheetMaterial = string_6,
                            SheetAmperage = string_5,
                            CustomerName = wPFCamCanvas.ConfigurationSettings.PdfExportSettings.CustomerName,
                            SheetThickness = double_1.ToString(),
                            FileName = Path.GetFileNameWithoutExtension(string_3),
                            LogoPath = pdfExportSettings_0.CustomerLogo,
                            Repeats = wPFCamCanvas.CurrentSheetReplicateCount,
                            ArrRepeats = list_3.ToArray()
                        };
                        list_2.Add(item);
                        double num2 = 15000.0;
                        if (configuration_0.MeasurementUnit == CommonEnums.eMeasurementUnit.INCH)
                        {
                            double_4 *= 0.03937;
                            num2 *= 0.03937;
                        }
                        Class2543 class2543_ = new()
                        {
                            String_0 = string_4,
                            MaterialDensity = double_0,
                            MaterialThickness = double_1,
                            MaterialName = string_6,
                            MaterialTypeName = string_5,
                            CuttingSpeed = double_2,
                            Double_0 = double_3,
                            Double_1 = double_4,
                            Double_2 = num2
                        };
                        smethod_4(wPFCamCanvas, configuration_0, class2543_, list_1, ref double_5, ref double_6, wpfcamCanvas_0.GetCurrentCamShapes(), class2542_0, bool_0 ? pdfExportSettings_1 : pdfExportSettings_0, sheetInfo_0);
                        list_4.AddRange(wpfcamCanvas_0.GetCurrentCamShapes());
                    }
                }, (CamCanvas wPFCamCanvas, SheetInfo sheetInfo_0, int int_0) =>
                {
                    if (sheetInfo_0.ReplicationCount != 0)
                    {
                        SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wPFCamCanvas);
                        wPFCamCanvas.SetFitToScreen();
                        wPFCamCanvas.DoInvalidate();
                        if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
                        {
                            Avalonia.Threading.Dispatcher.UIThread.RunJobs(Avalonia.Threading.DispatcherPriority.Render);
                        }
                    }
                });
                List<PartInfo> list = smethod_3(wpfcamCanvas_0, list_4);
                if (!list.IsNullOrEmpty())
                {
                    NestingReportSheet nestingReportSheet = list_1.LastOrDefault();
                    nestingReportSheet.BevelSummary = list;
                }
                for (int num = 0; num < list_1.Count; num++)
                {
                    list_1[num].EssiFileName = Path.GetFileName(list_0[num]);
                }
                if (bool_0)
                {
                    ExcelReportHelper excelReportHelper = new();
                    string string_7 = string_3;
                    bool bool_1 = wpfcamCanvas_0.MultiSheetFileNames.Count > 1;
                    result = pdfExportSettings_1.SavePdfSeparately ? excelReportHelper.CreateSheetPlanSheetBySheet(string_7, new NestingReport
                    {
                        Headers = list_2,
                        Content = list_1
                    }, pdfExportSettings_1, bool_1, pdfExportSettings_0) : excelReportHelper.CreateSheetPlan(string_7, new NestingReport
                    {
                        Headers = list_2,
                        Content = list_1
                    }, pdfExportSettings_1);
                }
                else if (configuration_0.PdfExportSettings.SavePdfSeparately)
                {
                    bool bool_2 = wpfcamCanvas_0.MultiSheetFileNames.Count > 1;
                    result = PdfHelper.SavePdfSheetBySheet(string_3, new NestingReport
                    {
                        Headers = list_2,
                        Content = list_1
                    }, pdfExportSettings_0, bool_2, func_44);
                }
                else
                {
                    result = PdfHelper.CreateSheetPlan(string_3, new NestingReport
                    {
                        Headers = list_2,
                        Content = list_1
                    }, pdfExportSettings_0);
                }
            }
            catch (IOException)
            {
                throw;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError("Pdf report generation fail", exception_);
                SheetHelper.LoadSheetToCanvas(string_2, wpfcamCanvas_0);
            }
            return result;
        }

        public static string AppendWeightV2(string string_2, CommonEnums.eMeasurementUnit eMeasurementUnit_0)
        {
            if (eMeasurementUnit_0 == CommonEnums.eMeasurementUnit.INCH)
            {
                return smethod_46(string_2, "Lb");
            }
            return smethod_46(string_2, "Kg");
        }

        public static string AppendTime(TimeSpan timeSpan_0)
        {
            double num = timeSpan_0.Seconds + timeSpan_0.Milliseconds / 1000.0;
            return $"{CalculateHoursFrom(timeSpan_0):d2}:{timeSpan_0.Minutes:d2}:{Convert.ToInt32(num.Round()):d2}";
        }

        public static string AppendTime(TimeSpan timeSpan_0, bool bool_0)
        {
            if (bool_0)
            {
                return AppendTime(timeSpan_0);
            }
            return $"{CalculateHoursFrom(timeSpan_0):d2}:{timeSpan_0.Minutes:d2}:{timeSpan_0.Seconds:d2}";
        }

        public static string CalculateHoursFrom(TimeSpan timeSpan_0)
        {
            if (timeSpan_0.Days > 0)
            {
                return (timeSpan_0.Hours + TimeSpan.FromDays(timeSpan_0.Days).TotalHours).ToString();
            }
            return timeSpan_0.Hours.ToString();
        }

        public static string AppendUnit(string string_2)
        {
            CommonEnums.eMeasurementUnit measurementUnit = Configuration.GetConfiguration().MeasurementUnit;
            string name = Enum.GetName(typeof(CommonEnums.eMeasurementUnit), measurementUnit);
            return smethod_45(string_2, name.ToLowerInvariant());
        }

        public static string AppendUnitV2(string string_2)
        {
            CommonEnums.eMeasurementUnit measurementUnit = Configuration.GetConfiguration().MeasurementUnit;
            string name = Enum.GetName(typeof(CommonEnums.eMeasurementUnit), measurementUnit);
            return smethod_46(string_2, name.ToLowerInvariant());
        }

        public static TimeSpan GetDisplayTime(TimeSpan timeSpan_0)
        {
            double num = timeSpan_0.Seconds + timeSpan_0.Milliseconds / 1000.0;
            int seconds = Convert.ToInt32(num.Round());
            return new TimeSpan(timeSpan_0.Days, timeSpan_0.Hours, timeSpan_0.Minutes, seconds);
        }

        private static List<PartInfo> smethod_3(CamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_0)
        {
            if (ApplicationInfo.IsPipeCAM())
            {
                return null;
            }
            Class2542 class2542_ = new();
            try
            {
                List<PartInfo> list = new();
                Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list_0, wpfcamCanvas_0);
                foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
                {
                    PartInfo partInfo = new();
                    CAMShapeTool cAMShapeTool = item.Key.RealPart as CAMShapeTool;
                    partInfo.StrCirlceDiameters = smethod_44(cAMShapeTool);
                    RectangleF boundingRectWOThreshold = cAMShapeTool.GetBoundingRectWOThreshold();
                    partInfo.Name = item.Key.Title;
                    partInfo.Width = boundingRectWOThreshold.Width.Round(2);
                    partInfo.Height = boundingRectWOThreshold.Height.Round(2);
                    List<CAMShapeTool> list_1 = null;
                    smethod_7(item.Key, list_0, out list_1);
                    List<PartInfo> list2 = smethod_5(item.Key, partInfo, list_1, wpfcamCanvas_0, class2542_);
                    if (!list2.IsNullOrEmpty())
                    {
                        partInfo.BevelParts = list2;
                    }
                    list.Add(partInfo);
                }
                return list;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return null;
        }

        private static void smethod_4(CamCanvas wpfcamCanvas_0, Configuration configuration_0, Class2543 class2543_0, List<NestingReportSheet> list_0, ref double double_2, ref double double_3, List<CAMShapeTool> list_1, Class2542 class2542_0, PdfExportSettings pdfExportSettings_0 = null, SheetInfo sheetInfo_0 = null)
        {
            double materialDensity = class2543_0.MaterialDensity;
            double materialThickness = class2543_0.MaterialThickness;
            double cuttingSpeed = class2543_0.CuttingSpeed;
            double num = class2543_0.Double_0;
            double num2 = class2543_0.Double_1;
            List<PartInfo> list = new();
            double num3 = SheetHelper.CalculateWeight(wpfcamCanvas_0.Width, wpfcamCanvas_0.Height, materialThickness, materialDensity, configuration_0.MeasurementUnit);
            List<UsedPortionTool> list2 = new();
            list2 = (wpfcamCanvas_0.StockSheetId < 0 || !(StockHelper.FindStockSheetInfo(wpfcamCanvas_0.StockSheetId) is StockUsedSheetInfo)) ? wpfcamCanvas_0.DataModel.InformerLayer.Objects.OfType<UsedPortionTool>().ToList() : StockHelper.CreateUsedPortionTools(StockHelper.FindStockSheetInfo(wpfcamCanvas_0.StockSheetId) as StockUsedSheetInfo);
            if (!list2.IsNullOrEmpty())
            {
                List<CloseShapeTool> source = smethod_16(list2.ToList());
                double num4 = source.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetNetArea());
                double num5 = SheetHelper.CalculateWeight(num4, materialThickness, materialDensity, configuration_0.MeasurementUnit);
                num3 -= num5;
            }
            if (pdfExportSettings_0 == null)
            {
                pdfExportSettings_0 = PdfExportSettings.GetDefaultPdfExportSettings();
            }
            Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(list_1, wpfcamCanvas_0);
            List<CAMShapeTool> list3 = list_1.Where((CAMShapeTool cAMShapeTool2) => cAMShapeTool2.CAMShapeParam.CommonCutObjects.Count > 0).ToList();
            Dictionary<string, string> dictionary_0 = smethod_17(wpfcamCanvas_0, list3);
            List<Utils.PerimeterDetail> list4 = new();
            List<IPartInfo> list5 = new();
            TimeSpan timeSpan = TimeSpan.FromSeconds(0.0);
            TimeSpan totalPartCuttingTime = default;
            List<LeadPoint> list6 = wpfcamCanvas_0.ToolPath.Skip(1).ToList();
            foreach (KeyValuePair<SinglePartInfo, int> keyValuePair_0 in singlePartInfosFromCamShapes)
            {
                List<CAMShapeTool> list_2 = null;
                Dictionary<string, string> dictionary = dictionary_0;
                KeyValuePair<SinglePartInfo, int> keyValuePair = keyValuePair_0;
                if (dictionary.ContainsValue(keyValuePair.Key.Part.Id))
                {
                    list_2 = list3.Where((CAMShapeTool cAMShapeTool2) => (from keyValuePair8 in dictionary_0.Where((KeyValuePair<string, string> keyValuePair8) =>
                        {
                            string value = keyValuePair8.Value;
                            KeyValuePair<SinglePartInfo, int> keyValuePair9 = keyValuePair_0;
                            return value == keyValuePair9.Key.Part.Id;
                        })
                                                                          select keyValuePair8.Key).Contains(cAMShapeTool2.UniqueID)).ToList();
                }
                PartInfo partInfo = new();
                KeyValuePair<SinglePartInfo, int> keyValuePair2 = keyValuePair_0;
                CAMShapeTool cAMShapeTool = keyValuePair2.Key.RealPart as CAMShapeTool;
                RectangleF boundingRectWOThreshold = cAMShapeTool.GetBoundingRectWOThreshold();
                KeyValuePair<SinglePartInfo, int> keyValuePair3 = keyValuePair_0;
                partInfo.Name = keyValuePair3.Key.Title;
                KeyValuePair<SinglePartInfo, int> keyValuePair4 = keyValuePair_0;
                int num6 = Utils.CalculateQuantity(wpfcamCanvas_0, keyValuePair4.Key.Part as CAMShapeTool, list_2);
                if (pdfExportSettings_0 == null || !pdfExportSettings_0.ShowOnlyLeadGeneratedParts.Value || num6 != 0)
                {
                    KeyValuePair<SinglePartInfo, int> keyValuePair5 = keyValuePair_0;
                    list5.Add(keyValuePair5.Key);
                    KeyValuePair<SinglePartInfo, int> keyValuePair6 = keyValuePair_0;
                    Utils.PerimeterDetail perimeterDetail = Utils.CalculatePerimeterRealParts(wpfcamCanvas_0, keyValuePair6.Key.Part as CAMShapeTool, list_2);
                    list4.Add(perimeterDetail);
                    partInfo.Quantity = num6;
                    partInfo.Width = boundingRectWOThreshold.Width.Round(2);
                    partInfo.Height = boundingRectWOThreshold.Height.Round(2);
                    partInfo.NetWeight = SheetHelper.CalculateWeight(cAMShapeTool.GetNetArea(), materialThickness, materialDensity, configuration_0.MeasurementUnit);
                    Utils.PerimeterDetail perimeterDetail_ = new();
                    KeyValuePair<SinglePartInfo, int> keyValuePair7 = keyValuePair_0;
                    partInfo.CuttingTime = smethod_36(wpfcamCanvas_0, keyValuePair7.Key, configuration_0, wpfcamCanvas_0.ToolPath, class2543_0, out perimeterDetail_);
                    partInfo.Perimeter = Math.Round(perimeterDetail_.CuttingPerimeter, 4);
                    double_2 += Math.Round(partInfo.NetWeight, 3) * partInfo.Quantity;
                    double_3 += perimeterDetail.CuttingPerimeter + perimeterDetail.OpenPerimeter;
                    partInfo.StrCirlceDiameters = smethod_44(cAMShapeTool);
                    keyValuePair = keyValuePair_0;
                    if (keyValuePair.Key.ExtraInfo != null)
                    {
                        keyValuePair = keyValuePair_0;
                        partInfo.Note = keyValuePair.Key.ExtraInfo.Note;
                        keyValuePair = keyValuePair_0;
                        partInfo.Note1 = keyValuePair.Key.ExtraInfo.Note1;
                    }
                    list.Add(partInfo);
                }
            }
            timeSpan = timeSpan.Add(smethod_19(cuttingSpeed, wpfcamCanvas_0, list6.ToList(), list_1.ToList()));
            ExtraPerimeter extraPerimeter = smethod_18(list6, list_1);
            double_3 -= extraPerimeter.NotCutEdgesPerimeter;
            double_3 -= extraPerimeter.MicroJointPerimeter;
            double_3 -= extraPerimeter.CommonIgnoreLinesPerimeter;
            double_3 += extraPerimeter.LoopsPerimeter;
            ExtraTime extraTime = smethod_30(cuttingSpeed, extraPerimeter);
            TimeSpan markingTime = TimeSpan.FromMinutes(extraPerimeter.MarkingPerimeter / num2);
            int num7 = 0;
            int int_ = 0;
            TimeSpan ts = smethod_38(wpfcamCanvas_0.ToolPath, cuttingSpeed, out int_);
            num7 = 0 + int_;
            double num8 = num;
            TimeSpan piercingTime = TimeSpan.FromSeconds(num8 * num7);
            TimeSpan leadInLeadOutTime = TimeSpan.Zero;
            if (int_ > 0)
            {
                leadInLeadOutTime = leadInLeadOutTime.Add(ts);
            }
            TimeSpan rapidTraversingTime = smethod_31(configuration_0.MeasurementUnit, num7, wpfcamCanvas_0);
            timeSpan = timeSpan.Add(smethod_32(cuttingSpeed, wpfcamCanvas_0));
            bool flag = false;
            double num9 = num3;
            if (wpfcamCanvas_0.RemnantShapes.IsNullOrEmpty())
            {
                List<CAMShapeTool> list_3 = sheetInfo_0.ActiveLayer.Objects.OfType<CAMShapeTool>().ToList();
                List<IDrawObject> list_4 = ((IEnumerable<IDrawObject>)wpfcamCanvas_0.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()).ToList();
                try
                {
                    List<RemnantTool> list7 = RemnantHelper.CreateAutoRemnantOptimized(list_3, list_4, new RectangleF(0.0, 0.0, sheetInfo_0.SheetSize.Width, sheetInfo_0.SheetSize.Height));
                    if (list7 != null)
                    {
                        if (wpfcamCanvas_0.RemnantShapes == null)
                        {
                            wpfcamCanvas_0.RemnantShapes = new List<RemnantTool>();
                        }
                        wpfcamCanvas_0.RemnantShapes.AddRange(list7);
                        flag = true;
                    }
                }
                catch
                {
                    wpfcamCanvas_0.RemnantShapes = null;
                    flag = false;
                }
            }
            num9 -= smethod_33(configuration_0.MeasurementUnit, materialThickness, materialDensity, list2, wpfcamCanvas_0);
            double num10 = -1.0;
            double num11 = -1.0;
            for (int num12 = 0; num12 < list_1.Count; num12++)
            {
                CAMShapeTool camshapeTool_0 = list_1[num12];
                if (wpfcamCanvas_0.ToolPath.Any((LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID))
                {
                    if (camshapeTool_0.BoundingBox.Right > num10)
                    {
                        num10 = camshapeTool_0.BoundingBox.Right;
                    }
                    if (camshapeTool_0.BoundingBox.Bottom > num11)
                    {
                        num11 = camshapeTool_0.BoundingBox.Bottom;
                    }
                }
            }
            string text = Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, DateTime.Now.Ticks + ".png");
            smethod_42(wpfcamCanvas_0, text, pdfExportSettings_0);
            if (flag)
            {
                wpfcamCanvas_0.RemnantShape = null;
                wpfcamCanvas_0.RemnantShapes = null;
            }
            List<string> shapesImgFilePaths = smethod_43(list5, pdfExportSettings_0.IsFillColorAllowed, class2542_0);
            double totalWasteWeight = num9 - double_2;
            NestingReportSheet nestingReportSheet = new();
            nestingReportSheet.LeftMargin = configuration_0.SheetTopMargin;
            nestingReportSheet.BottomMargin = configuration_0.SheetBottomMargin;
            nestingReportSheet.RightMargin = configuration_0.SheetRightMargin;
            nestingReportSheet.TopMargin = configuration_0.SheetTopMargin;
            nestingReportSheet.DistanceBetweenShapes = configuration_0.DistanceBetweenShapes;
            nestingReportSheet.SheetWeight = num3;
            nestingReportSheet.TotalPartsWeight = double_2;
            nestingReportSheet.TotalWasteWeight = totalWasteWeight;
            nestingReportSheet.CuttingLength = double_3;
            nestingReportSheet.MarkingCuttingLength = extraPerimeter.MarkingPerimeter;
            nestingReportSheet.PiercingNo = smethod_34(wpfcamCanvas_0.ToolPath);
            nestingReportSheet.Nesting = text;
            nestingReportSheet.Parts = list;
            nestingReportSheet.SheetHeight = wpfcamCanvas_0.MCanvasSize.Height;
            nestingReportSheet.SheetWidth = wpfcamCanvas_0.MCanvasSize.Width;
            nestingReportSheet.SheetRepeatCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
            nestingReportSheet.UsedLength = num11;
            nestingReportSheet.UsedWidth = num10;
            nestingReportSheet.ShapesImgFilePaths = shapesImgFilePaths;
            nestingReportSheet.CuttingSpeed = cuttingSpeed;
            nestingReportSheet.MeasurementUnit = configuration_0.MeasurementUnit;
            nestingReportSheet.CycleTime = TimeSpan.FromSeconds(3.0);
            nestingReportSheet.PiercingTime = piercingTime;
            nestingReportSheet.LeadInLeadOutTime = leadInLeadOutTime;
            nestingReportSheet.RapidTraversingTime = rapidTraversingTime;
            nestingReportSheet.MarkingTime = markingTime;
            nestingReportSheet.ExtraTime = extraTime;
            nestingReportSheet.TotalCuttingTime = timeSpan;
            nestingReportSheet.TotalPartCuttingTime = totalPartCuttingTime;
            NestingReportSheet nestingReportSheet2 = nestingReportSheet;
            if (pdfExportSettings_0.ShowCuttingCost)
            {
                nestingReportSheet2.CurrencyCulture = ConsumableCostHelper.GetCurrencyCulture();
                nestingReportSheet2.CuttingCost = ConsumableCostHelper.GetCuttingCost(nestingReportSheet2, wpfcamCanvas_0);
                nestingReportSheet2.MetalCost = ConsumableCostHelper.GetMetalCost(nestingReportSheet2);
                nestingReportSheet2.ScrapMetalCost = ConsumableCostHelper.GetScrapMetalCost(totalWasteWeight);
                nestingReportSheet2.TotalCuttingCost = nestingReportSheet2.CuttingCost + nestingReportSheet2.MetalCost + nestingReportSheet2.ScrapMetalCost;
            }
            list_0.Add(nestingReportSheet2);
        }

        private static List<PartInfo> smethod_5(SinglePartInfo singlePartInfo_0, PartInfo partInfo_0, List<CAMShapeTool> list_0, CamCanvas wpfcamCanvas_0, Class2542 class2542_0)
        {
            List<PartInfo> list = new();
            try
            {
                Dictionary<string, Dictionary<string, List<IBevel>>> dictionary_;
                if (smethod_10(singlePartInfo_0, list_0, out dictionary_) && !dictionary_.IsNullOrEmpty())
                {
                    foreach (KeyValuePair<string, Dictionary<string, List<IBevel>>> item in dictionary_)
                    {
                        string key = item.Key;
                        Dictionary<string, List<IBevel>> dictionary = dictionary_[key];
                        if (dictionary.IsNullOrEmpty())
                        {
                            continue;
                        }
                        foreach (KeyValuePair<string, List<IBevel>> item2 in dictionary)
                        {
                            PartInfo partInfo = new();
                            partInfo = partInfo_0.Clone() as PartInfo;
                            _ = item2.Key;
                            List<IBevel> value = item2.Value;
                            List<IPartInfo> list2 = new();
                            list2.Add(singlePartInfo_0);
                            List<IPartInfo> list_1 = list2;
                            List<string> list3 = smethod_43(list_1, wpfcamCanvas_0.ConfigurationSettings.IsFillPartsWithColor, class2542_0, "Bevel_");
                            if (!list3.IsNullOrEmpty() && !string.IsNullOrEmpty(list3.FirstOrDefault()))
                            {
                                partInfo.ShapesImgFilePath = list3.FirstOrDefault();
                            }
                            foreach (IBevel item3 in value)
                            {
                                if (!string.IsNullOrEmpty(partInfo.Note))
                                {
                                    partInfo.Note = $"{partInfo.Note} {Environment.NewLine} {smethod_6(item3)}";
                                }
                                else
                                {
                                    partInfo.Note = $"{smethod_6(item3)}";
                                }
                            }
                            list.Add(partInfo);
                        }
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return list;
        }

        private static string smethod_6(IBevel ibevel_0)
        {
            StringBuilder stringBuilder = new();
            if (ibevel_0.TopAngle != 0.0)
            {
                stringBuilder.Append(string.Format(" {0} : {1} ", smethod_47("Top_Bevel_Angle"), ibevel_0.TopAngle.ToString()));
                stringBuilder.Append(string.Format(" {0} : {1} ", smethod_47("Top_Bevel_Height"), ibevel_0.TopHeight.ToString()));
            }
            if (ibevel_0.SideHeight != 0.0)
            {
                stringBuilder.Append(string.Format(" {0} : {1} ", smethod_47("Side_Height"), ibevel_0.SideHeight.ToString()));
            }
            if (ibevel_0.BottomAngle != 0.0)
            {
                stringBuilder.Append(string.Format(" {0} : {1} ", smethod_47("Bottom_Bevel_Angle"), ibevel_0.BottomAngle.ToString()));
                stringBuilder.Append(string.Format(" {0} : {1} ", smethod_47("Bottom_Bevel_Height"), ibevel_0.BottomHeight.ToString()));
            }
            return stringBuilder.ToString();
        }

        private static void smethod_7(SinglePartInfo singlePartInfo_0, List<CAMShapeTool> list_0, out List<CAMShapeTool> list_1)
        {
            list_1 = new List<CAMShapeTool>();
            try
            {
                if (!list_0.IsNullOrEmpty() && singlePartInfo_0 != null)
                {
                    List<CAMShapeTool> source = list_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.Data.Equals(singlePartInfo_0.Data)).ToList();
                    List<CAMShapeTool> collection = source.Distinct(new CamShapeEqualityComparer()).ToList();
                    list_1.AddRange(collection);
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static bool CompareShapesForBevel(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
        {
            try
            {
                List<IDrawObject> drawingObjects = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                List<IDrawObject> drawingObjects2 = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                bool result = smethod_9(drawingObjects, drawingObjects2);
                List<CloseShapeTool> closedShapeInnerObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects;
                List<CloseShapeTool> closedShapeInnerObjects2 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects;
                if (!closedShapeInnerObjects.IsNullOrEmpty() && !closedShapeInnerObjects2.IsNullOrEmpty() && !smethod_8(closedShapeInnerObjects, closedShapeInnerObjects2))
                {
                    return false;
                }
                return result;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return false;
        }

        private static bool smethod_8(List<CloseShapeTool> list_0, List<CloseShapeTool> list_1)
        {
            if (!list_0.IsNullOrEmpty() && !list_0.IsNullOrEmpty())
            {
                try
                {
                    for (int i = 0; i < list_0.Count; i++)
                    {
                        CloseShapeTool closeShapeTool_ = list_0[i];
                        CloseShapeTool closeShapeTool_2 = list_1[i];
                        if (!CompareShapesForBevel(closeShapeTool_, closeShapeTool_2))
                        {
                            return false;
                        }
                    }
                }
                catch (Exception exception_)
                {
                    ExceptionHelper.LogError(exception_);
                }
                return true;
            }
            return false;
        }

        public static bool CompareShapesForBevel(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            List<IDrawObject> drawingObjects2 = closeShapeTool_1.CloseShapeParam.DrawingObjects;
            return smethod_9(drawingObjects, drawingObjects2);
        }

        private static bool smethod_9(List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            if (list_1.Count != list_0.Count)
            {
                return false;
            }
            try
            {
                for (int i = 0; i < list_0.Count; i++)
                {
                    IDrawObject drawObject = list_0[i];
                    IDrawObject drawObject2 = list_1[i];
                    if (!BevelShapeHelper.IsSameBevelData(drawObject.ShapeParam.Bevel, drawObject2.ShapeParam.Bevel))
                    {
                        return false;
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return true;
        }

        private static bool smethod_10(SinglePartInfo singlePartInfo_0, List<CAMShapeTool> list_0, out Dictionary<string, Dictionary<string, List<IBevel>>> dictionary_0)
        {
            dictionary_0 = new Dictionary<string, Dictionary<string, List<IBevel>>>();
            try
            {
                if (list_0.IsNullOrEmpty() || singlePartInfo_0 == null)
                {
                    return false;
                }
                Dictionary<string, Dictionary<string, List<IBevel>>> dictionary_1 = new();
                List<CAMShapeTool> list = list_0.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.Data.Equals(singlePartInfo_0.Data)).ToList();
                foreach (CAMShapeTool item in list)
                {
                    if (!BevelShapeHelper.HasAnyBevelCloseShape(item))
                    {
                        continue;
                    }
                    if (!dictionary_1.ContainsKey(item.FamilyId))
                    {
                        Dictionary<string, List<IBevel>> dictionary = new();
                        dictionary.Add(item.UniqueID, new List<IBevel>());
                        Dictionary<string, List<IBevel>> value = dictionary;
                        dictionary_1.Add(item.FamilyId, value);
                    }
                    else
                    {
                        dictionary_1[item.FamilyId]?.Add(item.UniqueID, new List<IBevel>());
                    }
                    CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
                    if (BevelShapeHelper.HasBevelParameters(closedShapeOuterLayer))
                    {
                        List<IBevel> source = (from idrawObject_0 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects
                                               where idrawObject_0.ShapeParam.HasBevel()
                                               select idrawObject_0.ShapeParam.Bevel).ToList();
                        IEnumerable<Class2618<double, double, List<IBevel>>> enumerable = from ibevel_0 in source
                                                                                          where ibevel_0.BottomAngle != 0.0 && ibevel_0.TopAngle == 0.0
                                                                                          group ibevel_0 by new Class2617<double, double>(ibevel_0.BottomAngle, ibevel_0.BottomHeight) into igrouping_0
                                                                                          select new Class2618<double, double, List<IBevel>>(igrouping_0.Key.BottomAngle, igrouping_0.Key.BottomHeight, new List<IBevel> { igrouping_0.FirstOrDefault() });
                        IEnumerable<Class2620<double, double, List<IBevel>>> enumerable2 = from ibevel_0 in source
                                                                                           where ibevel_0.TopAngle != 0.0 && ibevel_0.BottomAngle == 0.0
                                                                                           group ibevel_0 by new Class2619<double, double>(ibevel_0.TopAngle, ibevel_0.TopHeight) into igrouping_0
                                                                                           select new Class2620<double, double, List<IBevel>>(igrouping_0.Key.TopAngle, igrouping_0.Key.TopHeight, new List<IBevel> { igrouping_0.FirstOrDefault() });
                        IEnumerable<Class2622<double, double, double, double, List<IBevel>>> enumerable3 = from ibevel_0 in source
                                                                                                           where ibevel_0.TopAngle != 0.0 && ibevel_0.BottomAngle != 0.0
                                                                                                           group ibevel_0 by new Class2621<double, double, double, double>(ibevel_0.TopAngle, ibevel_0.TopHeight, ibevel_0.BottomAngle, ibevel_0.BottomHeight) into igrouping_0
                                                                                                           select new Class2622<double, double, double, double, List<IBevel>>(igrouping_0.Key.TopAngle, igrouping_0.Key.TopHeight, igrouping_0.Key.BottomAngle, igrouping_0.Key.BottomHeight, new List<IBevel> { igrouping_0.FirstOrDefault() });
                        foreach (Class2618<double, double, List<IBevel>> item2 in enumerable)
                        {
                            smethod_13(item.FamilyId, item.UniqueID, item2.Angles, ref dictionary_1);
                        }
                        foreach (Class2620<double, double, List<IBevel>> item3 in enumerable2)
                        {
                            smethod_13(item.FamilyId, item.UniqueID, item3.Angles, ref dictionary_1);
                        }
                        foreach (Class2622<double, double, double, double, List<IBevel>> item4 in enumerable3)
                        {
                            smethod_13(item.FamilyId, item.UniqueID, item4.Angles, ref dictionary_1);
                        }
                    }
                    Dictionary<string, List<IBevel>> dictionary2 = smethod_11(item.CAMShapeParam.ClosedShapeInnerObjects.Distinct(new CloseShapeEqualityComparer()).ToList());
                    if (dictionary2.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (KeyValuePair<string, List<IBevel>> item5 in dictionary2)
                    {
                        smethod_13(item.FamilyId, item.UniqueID, item5.Value, ref dictionary_1);
                    }
                }
                dictionary_0 = dictionary_1;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return true;
        }

        private static Dictionary<string, List<IBevel>> smethod_11(List<CloseShapeTool> list_0)
        {
            Dictionary<string, List<IBevel>> dictionary_ = new();
            foreach (CloseShapeTool item in list_0)
            {
                if (!dictionary_.ContainsKey(item.FamilyId))
                {
                    dictionary_.Add(item.FamilyId, new List<IBevel>());
                }
                smethod_12(item, ref dictionary_);
            }
            return dictionary_;
        }

        private static Dictionary<string, List<IBevel>> smethod_12(CloseShapeTool closeShapeTool_0, ref Dictionary<string, List<IBevel>> dictionary_0)
        {
            if (BevelShapeHelper.HasBevelParameters(closeShapeTool_0))
            {
                List<IBevel> source = (from idrawObject_0 in closeShapeTool_0.CloseShapeParam.DrawingObjects
                                       where idrawObject_0.ShapeParam.HasBevel()
                                       select idrawObject_0.ShapeParam.Bevel).ToList();
                IEnumerable<Class2618<double, double, List<IBevel>>> enumerable = from ibevel_0 in source
                                                                                  where ibevel_0.BottomAngle != 0.0 && ibevel_0.TopAngle == 0.0
                                                                                  group ibevel_0 by new Class2617<double, double>(ibevel_0.BottomAngle, ibevel_0.BottomHeight) into igrouping_0
                                                                                  select new Class2618<double, double, List<IBevel>>(igrouping_0.Key.BottomAngle, igrouping_0.Key.BottomHeight, new List<IBevel> { igrouping_0.FirstOrDefault() });
                IEnumerable<Class2620<double, double, List<IBevel>>> enumerable2 = from ibevel_0 in source
                                                                                   where ibevel_0.TopAngle != 0.0 && ibevel_0.BottomAngle == 0.0
                                                                                   group ibevel_0 by new Class2619<double, double>(ibevel_0.TopAngle, ibevel_0.TopHeight) into igrouping_0
                                                                                   select new Class2620<double, double, List<IBevel>>(igrouping_0.Key.TopAngle, igrouping_0.Key.TopHeight, new List<IBevel> { igrouping_0.FirstOrDefault() });
                IEnumerable<Class2622<double, double, double, double, List<IBevel>>> enumerable3 = from ibevel_0 in source
                                                                                                   where ibevel_0.TopAngle != 0.0 && ibevel_0.BottomAngle != 0.0
                                                                                                   group ibevel_0 by new Class2621<double, double, double, double>(ibevel_0.TopAngle, ibevel_0.TopHeight, ibevel_0.BottomAngle, ibevel_0.BottomHeight) into igrouping_0
                                                                                                   select new Class2622<double, double, double, double, List<IBevel>>(igrouping_0.Key.TopAngle, igrouping_0.Key.TopHeight, igrouping_0.Key.BottomAngle, igrouping_0.Key.BottomHeight, new List<IBevel> { igrouping_0.FirstOrDefault() });
                List<IBevel> ienumerable_ = dictionary_0[closeShapeTool_0.FamilyId];
                if (ienumerable_.IsNullOrEmpty())
                {
                    enumerable.Select((Class2618<double, double, List<IBevel>> class2618_0) => class2618_0).ToList();
                    foreach (Class2618<double, double, List<IBevel>> item in enumerable)
                    {
                        smethod_14(closeShapeTool_0.FamilyId, item.Angles, ref dictionary_0);
                    }
                    foreach (Class2620<double, double, List<IBevel>> item2 in enumerable2)
                    {
                        smethod_14(closeShapeTool_0.FamilyId, item2.Angles, ref dictionary_0);
                    }
                    foreach (Class2622<double, double, double, double, List<IBevel>> item3 in enumerable3)
                    {
                        smethod_14(closeShapeTool_0.FamilyId, item3.Angles, ref dictionary_0);
                    }
                }
                else
                {
                    List<IBevel> list = dictionary_0[closeShapeTool_0.FamilyId];
                    foreach (Class2618<double, double, List<IBevel>> item4 in enumerable)
                    {
                        list.AddRange(item4.Angles);
                        dictionary_0[closeShapeTool_0.FamilyId] = list;
                    }
                    foreach (Class2620<double, double, List<IBevel>> item5 in enumerable2)
                    {
                        list.AddRange(item5.Angles);
                        dictionary_0[closeShapeTool_0.FamilyId] = list;
                    }
                    foreach (Class2622<double, double, double, double, List<IBevel>> item6 in enumerable3)
                    {
                        smethod_14(closeShapeTool_0.FamilyId, item6.Angles, ref dictionary_0);
                    }
                }
            }
            return dictionary_0;
        }

        private static void smethod_13(string string_2, string string_3, List<IBevel> list_0, ref Dictionary<string, Dictionary<string, List<IBevel>>> dictionary_0)
        {
            BevelEqualityComparer comparer = new();
            Dictionary<string, List<IBevel>> dictionary = dictionary_0[string_2];
            if (dictionary.IsNullOrEmpty())
            {
                Dictionary<string, List<IBevel>> dictionary2 = new();
                dictionary2.Add(string_3, new List<IBevel>());
                Dictionary<string, List<IBevel>> value = dictionary2;
                dictionary_0[string_2] = value;
            }
            else
            {
                List<IBevel> list = dictionary[string_3];
                list.AddRange(list_0);
                List<IBevel> value2 = list.Distinct(comparer).ToList();
                dictionary[string_3] = value2;
            }
        }

        private static void smethod_14(string string_2, List<IBevel> list_0, ref Dictionary<string, List<IBevel>> dictionary_0)
        {
            BevelEqualityComparer comparer = new();
            List<IBevel> ienumerable_ = dictionary_0[string_2];
            if (ienumerable_.IsNullOrEmpty())
            {
                dictionary_0[string_2] = list_0;
                return;
            }
            List<IBevel> list = dictionary_0[string_2];
            list.AddRange(list_0);
            List<IBevel> value = list.Distinct(comparer).ToList();
            dictionary_0[string_2] = value;
        }

        private static List<CloseShapeTool> smethod_16(List<UsedPortionTool> list_0)
        {
            List<CloseShapeTool> list = list_0.Select((UsedPortionTool usedPortionTool_0) => usedPortionTool_0.CAMShapeParam.ClosedShapeOuterLayer).ToList();
            for (int num = 0; num < list.Count - 1; num++)
            {
                for (int num2 = num + 1; num2 < list.Count; num2++)
                {
                    CloseShapeTool closeShapeTool = list[num];
                    CloseShapeTool closeShapeTool2 = list[num2];
                    ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool, closeShapeTool2);
                    if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        continue;
                    }
                    List<List<UnitPoint>> contours = ShapeClippingHelper.Union(closeShapeTool.GetPolylinePoints(isAllPoints: true),
                        closeShapeTool2.GetPolylinePoints(isAllPoints: true));
                    List<CloseShapeTool> boundingCloseShapes = CloseShapeTool.CreateCloseShapesFromContours(contours, simplifyTolerance: 1f);
                    CloseShapeTool closeShapeTool3 = boundingCloseShapes.FirstOrDefault();
                    if (closeShapeTool3 != null)
                    {
                        list.RemoveAt(num2);
                        list.RemoveAt(num);
                        list.Insert(num, closeShapeTool3);
                        num--;
                        num2--;
                        if (num < 0)
                        {
                            num = 0;
                        }
                    }
                }
            }
            return list;
        }

        private static Dictionary<string, string> smethod_17(CamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_0)
        {
            Dictionary<string, string> dictionary = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_0[i];
                List<CAMShapeTool> list = new();
                list.Add(cAMShapeTool);
                KeyValuePair<SinglePartInfo, int> keyValuePair = PartPanelHelper.GetSinglePartInfosFromCamShapes(list, wpfcamCanvas_0).ToList().FirstOrDefault();
                dictionary.Add(cAMShapeTool.UniqueID, keyValuePair.Key.Part.Id);
            }
            return dictionary;
        }

        private static ExtraPerimeter smethod_18(List<LeadPoint> list_0, List<CAMShapeTool> list_1)
        {
            ExtraPerimeter extraPerimeter = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                LeadPoint leadPoint = list_0[i];
                if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
                    foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                    {
                        extraPerimeter.CommonConsiderLinesPerimeter += Utils.CalculatePerimeter(autoOrderedCommonCutLeadPoint.DrawObjects, CommonEnums.eOperationMode.CommonCutConsider);
                        extraPerimeter.LoopsPerimeter += Utils.CalculatePerimeter(autoOrderedCommonCutLeadPoint.DrawObjects, CommonEnums.eOperationMode.Loop);
                    }
                    if (autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
                    {
                        int int_0 = autoOrderedCommonCutCloseShapeLeadPoint.CamShape.CommoncutGroupId;
                        List<CAMShapeTool> list = list_1.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CommoncutGroupId == int_0).ToList();
                        if (list.IsNullOrEmpty())
                        {
                            continue;
                        }
                        foreach (CAMShapeTool item in list)
                        {
                            CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
                            extraPerimeter.CommonIgnoreLinesPerimeter += Utils.CalculatePerimeter(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.eOperationMode.CommoncutIgnore);
                            extraPerimeter.MicroJointPerimeter += Utils.CalculatePerimeter(closedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.eOperationMode.MicroJoint);
                        }
                    }
                    else
                    {
                        extraPerimeter.CommonIgnoreLinesPerimeter += Utils.CalculatePerimeter(leadPoint.DrawObjects, CommonEnums.eOperationMode.CommoncutIgnore);
                        extraPerimeter.MicroJointPerimeter += Utils.CalculatePerimeter(leadPoint.DrawObjects, CommonEnums.eOperationMode.MicroJoint);
                    }
                }
                else if (leadPoint is MicroJointCloseShapeLeadPoint)
                {
                    MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = leadPoint as MicroJointCloseShapeLeadPoint;
                    if (!(microJointCloseShapeLeadPoint.OriginalDrawObject is CloseShapeTool closeShapeTool))
                    {
                        continue;
                    }
                    extraPerimeter.MicroJointPerimeter += Utils.CalculatePerimeter(closeShapeTool.CloseShapeParam.DrawingObjects, CommonEnums.eOperationMode.MicroJoint);
                    foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                    {
                        extraPerimeter.LoopsPerimeter += Utils.CalculatePerimeter(microJointLeadPoint.DrawObjects, CommonEnums.eOperationMode.Loop);
                    }
                }
                else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                    if (!(cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject is CloseShapeTool closeShapeTool2))
                    {
                        continue;
                    }
                    extraPerimeter.NotCutEdgesPerimeter += Utils.CalculateNotCutEdgesPerimeter(closeShapeTool2.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.MicroJoint).ToList());
                    extraPerimeter.MicroJointPerimeter += Utils.CalculatePerimeter(closeShapeTool2.CloseShapeParam.DrawingObjects, CommonEnums.eOperationMode.MicroJoint);
                    foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                    {
                        extraPerimeter.CutEdgeCommonCutConsiderLinesPerimeter += Utils.CalculateCutEdgeCommonCutPerimeter(CommonEnums.CutEdgeNotCutEdgeMode.CutEdge, CommonEnums.eOperationMode.CommonCutConsider, cutEdgeNotCutEdgeLeadPoint.DrawObjects);
                        extraPerimeter.LoopsPerimeter += Utils.CalculatePerimeter(cutEdgeNotCutEdgeLeadPoint.DrawObjects, CommonEnums.eOperationMode.Loop);
                    }
                }
                else if (leadPoint is MarkingShapeLeadPoint)
                {
                    extraPerimeter.MarkingPerimeter += Utils.CalculatePerimeter(leadPoint.DrawObjects, CommonEnums.eOperationMode.Marking);
                }
                else
                {
                    extraPerimeter.LoopsPerimeter += Utils.CalculatePerimeter(leadPoint.DrawObjects, CommonEnums.eOperationMode.Loop);
                }
            }
            return extraPerimeter;
        }

        private static TimeSpan smethod_19(double double_2, CamCanvas wpfcamCanvas_0, List<LeadPoint> list_0, List<CAMShapeTool> list_1)
        {
            TimeSpan result = TimeSpan.Zero;
            List<AutoOrderedCommonCutCloseShapeLeadPoint> list = list_0.Where((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint && (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>().ToList();
            List<LeadPoint> list_2 = list_0.Except(list).ToList();
            for (int num = 0; num < list.Count; num++)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0 = list[num];
                List<CAMShapeTool> list2 = list_1.Where((CAMShapeTool camshapeTool_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.ParticipatedCamShapesUniqueIds.Contains(camshapeTool_0.UniqueID)).ToList();
                if (list2.IsNullOrEmpty())
                {
                    continue;
                }
                for (int num2 = 0; num2 < list2.Count; num2++)
                {
                    CAMShapeTool cAMShapeTool = list2[num2];
                    if (cAMShapeTool == null)
                    {
                        continue;
                    }
                    IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(cAMShapeTool.Data.ToString(), wpfcamCanvas_0);
                    if (partInfoFromData != null)
                    {
                        TimeSpan timeSpan = TimeSpan.Zero;
                        if (partInfoFromData is SinglePartInfo)
                        {
                            timeSpan = smethod_20(double_2, partInfoFromData as SinglePartInfo);
                        }
                        else if (partInfoFromData is ConnectedPartInfo)
                        {
                            timeSpan = smethod_22(double_2, partInfoFromData as ConnectedPartInfo);
                        }
                        if (!(timeSpan == TimeSpan.Zero))
                        {
                            result = result.Add(TimeSpan.FromSeconds(timeSpan.TotalSeconds.Round()));
                        }
                    }
                }
            }
            for (int num3 = 0; num3 < list_1.Count; num3++)
            {
                CAMShapeTool cAMShapeTool2 = list_1[num3];
                if (cAMShapeTool2 == null)
                {
                    continue;
                }
                List<LeadPoint> list3 = smethod_29(cAMShapeTool2, list_2);
                if (list3.IsNullOrEmpty())
                {
                    continue;
                }
                IPartInfo partInfoFromData2 = PartPanelHelper.GetPartInfoFromData(cAMShapeTool2.Data.ToString(), wpfcamCanvas_0);
                if (partInfoFromData2 == null)
                {
                    continue;
                }
                TimeSpan timeSpan2 = TimeSpan.Zero;
                if (partInfoFromData2 is SinglePartInfo)
                {
                    timeSpan2 = smethod_21(double_2, partInfoFromData2 as SinglePartInfo, list3);
                }
                else if (partInfoFromData2 is ConnectedPartInfo)
                {
                    timeSpan2 = smethod_23(double_2, partInfoFromData2 as ConnectedPartInfo, list3);
                }
                if (!(timeSpan2 == TimeSpan.Zero))
                {
                    result = result.Add(TimeSpan.FromSeconds(timeSpan2.TotalSeconds.Round()));
                    list3.ForEach((LeadPoint leadPoint_0) =>
                    {
                        list_2.Remove(leadPoint_0);
                    });
                }
            }
            return result;
        }

        private static TimeSpan smethod_20(double double_2, SinglePartInfo singlePartInfo_0)
        {
            CAMShapeTool cAMShapeTool = singlePartInfo_0.RealPart as CAMShapeTool;
            return smethod_27(CommonEnums.eOperationMode.Cutting, double_2, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
        }

        private static TimeSpan smethod_21(double double_2, SinglePartInfo singlePartInfo_0, List<LeadPoint> list_0)
        {
            TimeSpan result = TimeSpan.Zero;
            CAMShapeTool camshapeTool_ = singlePartInfo_0.RealPart as CAMShapeTool;
            for (int i = 0; i < list_0.Count; i++)
            {
                LeadPoint leadPoint = list_0[i];
                if (!(leadPoint is OuterCloseShapeLeadPoint) && !(leadPoint is InnerCloseShapeLeadPoint) && !(leadPoint is MicroJointCloseShapeLeadPoint) && !(leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint) && !(leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint) && !(leadPoint is BevelCloseShapeLeadPoint))
                {
                    if (leadPoint is OpenShapeLeadPoint)
                    {
                        TimeSpan timeSpan = smethod_25(CommonEnums.eOperationMode.OpenShape, double_2, leadPoint, camshapeTool_);
                        if (timeSpan != TimeSpan.Zero)
                        {
                            result = result.Add(timeSpan);
                        }
                    }
                }
                else
                {
                    TimeSpan timeSpan2 = smethod_25(CommonEnums.eOperationMode.Cutting, double_2, leadPoint, camshapeTool_);
                    if (timeSpan2 != TimeSpan.Zero)
                    {
                        result = result.Add(timeSpan2);
                    }
                }
            }
            return result;
        }

        private static TimeSpan smethod_22(double double_2, ConnectedPartInfo connectedPartInfo_0)
        {
            TimeSpan result = TimeSpan.Zero;
            foreach (KeyValuePair<IPartInfo, int> parentPart in connectedPartInfo_0.ParentParts)
            {
                TimeSpan timeSpan = smethod_20(double_2, parentPart.Key as SinglePartInfo);
                if (!(timeSpan == TimeSpan.Zero))
                {
                    timeSpan = TimeSpan.FromSeconds(timeSpan.TotalSeconds * parentPart.Value);
                    result = result.Add(timeSpan);
                }
            }
            return result;
        }

        private static TimeSpan smethod_23(double double_2, ConnectedPartInfo connectedPartInfo_0, List<LeadPoint> list_0)
        {
            TimeSpan result = TimeSpan.Zero;
            List<CAMShapeTool> list_1 = connectedPartInfo_0.ParentParts.Select((KeyValuePair<IPartInfo, int> keyValuePair_0) => (keyValuePair_0.Key as SinglePartInfo).RealPart as CAMShapeTool).ToList();
            for (int num = 0; num < list_0.Count; num++)
            {
                LeadPoint leadPoint = list_0[num];
                if (leadPoint is InnerCloseShapeLeadPoint)
                {
                    TimeSpan timeSpan = smethod_24(CommonEnums.eOperationMode.Cutting, double_2, leadPoint, list_1);
                    if (timeSpan != TimeSpan.Zero)
                    {
                        result = result.Add(timeSpan);
                    }
                    continue;
                }
                if (leadPoint is OpenShapeLeadPoint)
                {
                    TimeSpan timeSpan2 = smethod_24(CommonEnums.eOperationMode.OpenShape, double_2, leadPoint, list_1);
                    if (timeSpan2 != TimeSpan.Zero)
                    {
                        result = result.Add(timeSpan2);
                    }
                    continue;
                }
                if (!(leadPoint is OuterCloseShapeLeadPoint) && !(leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint))
                {
                    if (!(leadPoint is MicroJointCloseShapeLeadPoint) && !(leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint))
                    {
                        continue;
                    }
                    if (leadPoint.IsOuterLead)
                    {
                        foreach (KeyValuePair<IPartInfo, int> parentPart in connectedPartInfo_0.ParentParts)
                        {
                            CloseShapeTool closedShapeOuterLayer = ((parentPart.Key as SinglePartInfo).RealPart as CAMShapeTool).CAMShapeParam.ClosedShapeOuterLayer;
                            TimeSpan timeSpan3 = smethod_27(CommonEnums.eOperationMode.Cutting, double_2, closedShapeOuterLayer);
                            if (timeSpan3 != TimeSpan.Zero)
                            {
                                timeSpan3 = TimeSpan.FromSeconds(timeSpan3.TotalSeconds * parentPart.Value);
                                result = result.Add(timeSpan3);
                            }
                        }
                    }
                    else
                    {
                        TimeSpan timeSpan4 = smethod_24(CommonEnums.eOperationMode.Cutting, double_2, leadPoint, list_1);
                        if (timeSpan4 != TimeSpan.Zero)
                        {
                            result = result.Add(timeSpan4);
                        }
                    }
                    continue;
                }
                foreach (KeyValuePair<IPartInfo, int> parentPart2 in connectedPartInfo_0.ParentParts)
                {
                    CloseShapeTool closedShapeOuterLayer2 = ((parentPart2.Key as SinglePartInfo).RealPart as CAMShapeTool).CAMShapeParam.ClosedShapeOuterLayer;
                    TimeSpan timeSpan5 = smethod_27(CommonEnums.eOperationMode.Cutting, double_2, closedShapeOuterLayer2);
                    if (timeSpan5 != TimeSpan.Zero)
                    {
                        timeSpan5 = TimeSpan.FromSeconds(timeSpan5.TotalSeconds * parentPart2.Value);
                        result = result.Add(timeSpan5);
                    }
                }
            }
            return result;
        }

        private static TimeSpan smethod_24(CommonEnums.eOperationMode eOperationMode_0, double double_2, LeadPoint leadPoint_0, List<CAMShapeTool> list_0)
        {
            int num = 0;
            TimeSpan timeSpan;
            while (true)
            {
                if (num < list_0.Count)
                {
                    timeSpan = smethod_25(eOperationMode_0, double_2, leadPoint_0, list_0[num]);
                    if (!(timeSpan == TimeSpan.Zero))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return TimeSpan.Zero;
            }
            return timeSpan;
        }

        private static TimeSpan smethod_25(CommonEnums.eOperationMode eOperationMode_0, double double_2, LeadPoint leadPoint_0, CAMShapeTool camshapeTool_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            CloseShapeTool closeShapeTool_ = smethod_28(leadPoint_0.OriginalDrawObject as CloseShapeTool, camshapeTool_0);
            ExportEssiCommand generateEssiCommandV = new();
            if (leadPoint_0 is BevelCloseShapeLeadPoint)
            {
                BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint_0 as BevelCloseShapeLeadPoint;
                TimeSpan zero = TimeSpan.Zero;
                {
                    foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                    {
                        double sheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevelLeadPoint.DrawObjects.First().ShapeParam.Bevel, leadPoint_0.Type, leadPoint_0.GetCuttingSequence());
                        double num = (leadPoint_0.Type == BevelCuttingType.Bottom) ? bevelLeadPoint.DrawObjects.First().ShapeParam.Bevel.BottomAngle : bevelLeadPoint.DrawObjects.First().ShapeParam.Bevel.TopAngle;
                        double bevelCuttingSpeed = BevelOffset.GetBevelCuttingSpeed(num, sheetThicknessBasedOnCurrentCuttingSequence, configuration);
                        double_2 = bevelCuttingSpeed;
                        closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(bevelLeadPoint.DrawObjects);
                        zero += smethod_27(eOperationMode_0, double_2, closeShapeTool_);
                    }
                    return zero;
                }
            }
            if (leadPoint_0.DrawObjects.First().ShapeParam.HasBevel())
            {
                double sheetThicknessBasedOnCurrentCuttingSequence2 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(leadPoint_0.DrawObjects.First().ShapeParam.Bevel, leadPoint_0.Type, leadPoint_0.GetCuttingSequence());
                if (generateEssiCommandV.MaterialThicknessDetails == null)
                {
                    generateEssiCommandV.GetMaterialThicknessDetails();
                }
                double bevelCuttingSpeedForSide = generateEssiCommandV.GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence2, configuration);
                double_2 = bevelCuttingSpeedForSide;
            }
            return smethod_27(eOperationMode_0, double_2, closeShapeTool_);
        }

        private static TimeSpan smethod_27(CommonEnums.eOperationMode eOperationMode_0, double double_2, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return TimeSpan.Zero;
            }
            double num = Utils.CalculatePerimeter(closeShapeTool_0.CloseShapeParam.DrawingObjects, eOperationMode_0);
            return TimeSpan.FromMinutes(num / double_2);
        }

        private static CloseShapeTool smethod_28(CloseShapeTool closeShapeTool_0, CAMShapeTool camshapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            CAMShapeParameter cAMShapeParam = camshapeTool_0.CAMShapeParam;
            if (closeShapeTool_0.IsOuterShape && closeShapeTool_0.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape && closeShapeTool_0.FamilyId == cAMShapeParam.ClosedShapeOuterLayer.FamilyId)
            {
                return cAMShapeParam.ClosedShapeOuterLayer;
            }
            if (!closeShapeTool_0.IsOuterShape && closeShapeTool_0.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape)
            {
                for (int i = 0; i < cAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    if (cAMShapeParam.ClosedShapeInnerObjects[i].FamilyId == closeShapeTool_0.FamilyId)
                    {
                        return cAMShapeParam.ClosedShapeInnerObjects[i];
                    }
                }
            }
            if (closeShapeTool_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)
            {
                for (int j = 0; j < cAMShapeParam.OpenShapes.Count; j++)
                {
                    if (cAMShapeParam.OpenShapes[j].FamilyId == closeShapeTool_0.FamilyId)
                    {
                        return cAMShapeParam.OpenShapes[j];
                    }
                }
            }
            return null;
        }

        private static List<LeadPoint> smethod_29(CAMShapeTool camshapeTool_0, List<LeadPoint> list_0)
        {
            return list_0.Where((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape == camshapeTool_0).ToList();
        }

        private static ExtraTime smethod_30(double double_2, ExtraPerimeter extraPerimeter_0)
        {
            ExtraTime extraTime = new();
            extraTime.NotCutEdgesCuttingTime = TimeSpan.FromMinutes(extraPerimeter_0.NotCutEdgesPerimeter / double_2);
            extraTime.LoopsCuttingTime = TimeSpan.FromMinutes(extraPerimeter_0.LoopsPerimeter / double_2);
            extraTime.MicroJointCuttingTime = TimeSpan.FromMinutes(extraPerimeter_0.MicroJointPerimeter / double_2);
            extraTime.CommonIgnoreLinesCuttingTime = TimeSpan.FromMinutes(extraPerimeter_0.CommonIgnoreLinesPerimeter / double_2);
            extraTime.CommonConsiderLinesCuttingTime = TimeSpan.FromMinutes(extraPerimeter_0.CommonConsiderLinesPerimeter / double_2);
            extraTime.CutEdgeCommonConsiderLinesCuttingTime = TimeSpan.FromMinutes(extraPerimeter_0.CutEdgeCommonCutConsiderLinesPerimeter / double_2);
            extraTime.CommonConsiderLinesCuttingTime = extraTime.CommonConsiderLinesCuttingTime.Add(extraTime.CutEdgeCommonConsiderLinesCuttingTime);
            return extraTime;
        }

        private static TimeSpan smethod_31(CommonEnums.eMeasurementUnit eMeasurementUnit_0, double double_2, CamCanvas wpfcamCanvas_0)
        {
            double num = 15000.0;
            if (eMeasurementUnit_0 == CommonEnums.eMeasurementUnit.INCH)
            {
                num *= 0.03937;
            }
            TimeSpan timeSpan = TimeSpan.FromMinutes(smethod_40(wpfcamCanvas_0.OriginPoint, wpfcamCanvas_0.ToolPath) / num);
            int num2 = wpfcamCanvas_0.ToolPath.Where((LeadPoint leadPoint_0) => leadPoint_0.GetType() == typeof(MarkingShapeLeadPoint)).Count();
            TimeSpan ts = TimeSpan.FromSeconds((double_2 + 1.0) * 1.2 * 2.0);
            TimeSpan ts2 = TimeSpan.FromSeconds(num2 * 1.2 * 2.0);
            return timeSpan.Add(ts).Add(ts2);
        }

        private static TimeSpan smethod_32(double double_2, CamCanvas wpfcamCanvas_0)
        {
            TimeSpan result = TimeSpan.FromSeconds(0.0);
            if (wpfcamCanvas_0.RemnantShapes.IsNullOrEmpty())
            {
                return result;
            }
            for (int i = 0; i < wpfcamCanvas_0.RemnantShapes.Count; i++)
            {
                RemnantTool remnantTool = wpfcamCanvas_0.RemnantShapes[i];
                if (remnantTool == null || !remnantTool.IsValidRemnant)
                {
                    continue;
                }
                double num = Utils.CalculatePerimeter(remnantTool);
                result = result.Add(TimeSpan.FromSeconds(num / double_2));
                LeadPoint leadPoint = wpfcamCanvas_0.ToolPath.FindLeadPoint(remnantTool);
                if (leadPoint != null)
                {
                    int num2 = wpfcamCanvas_0.ToolPath.IndexOf(leadPoint);
                    if (num2 >= 0)
                    {
                        UnitPoint leadOutPoint = wpfcamCanvas_0.ToolPath[num2 - 1].LeadOutPoint;
                        UnitPoint leadInPoint = leadPoint.LeadInPoint;
                        double num3 = PointHelper.Distance(leadOutPoint, leadInPoint);
                        double value = num3 / (15000.0 * CommonConstants.MMScan) * 60.0;
                        result = result.Add(TimeSpan.FromSeconds(value));
                    }
                }
            }
            return result;
        }

        private static double smethod_33(CommonEnums.eMeasurementUnit eMeasurementUnit_0, double double_2, double double_3, List<UsedPortionTool> list_0, CamCanvas wpfcamCanvas_0)
        {
            double num = 0.0;
            if (wpfcamCanvas_0.RemnantShapes == null)
            {
                return num;
            }
            List<RemnantHelper.Class2260> list = RemnantHelper.smethod_19(wpfcamCanvas_0.CanvasRect, wpfcamCanvas_0.GetCamShapes().ToList(), wpfcamCanvas_0.RemnantShapes, list_0);
            if (list.IsNullOrEmpty())
            {
                return num;
            }
            for (int i = 0; i < list.Count; i++)
            {
                RemnantHelper.Class2260 @class = list[i];
                if (@class == null || @class.CloseShapeTool_0 == null)
                {
                    continue;
                }
                using SkiaSharp.SKPath geometry = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(@class.CloseShapeTool_0));
                for (int j = 0; j < list_0.Count; j++)
                {
                    UsedPortionTool usedPortionTool = list_0[j];
                    if (usedPortionTool != null)
                    {
                        using SkiaSharp.SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(usedPortionTool));
                        ShapeClippingHelper.Exclude(geometry, cut);
                    }
                }
                if (!geometry.IsEmpty)
                {
                    double area = ShapeClippingHelper.GetArea(geometry);
                    double num2 = SheetHelper.CalculateWeight(area, double_2, double_3, eMeasurementUnit_0);
                    num += num2;
                }
            }
            return num;
        }

        private static int smethod_34(ToolPath toolPath_0)
        {
            List<LeadPoint> list = toolPath_0.Skip(1).ToList();
            List<LeadPoint> list2 = list.Where((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint || leadPoint_0 is MicroJointCloseShapeLeadPoint || leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint).ToList();
            int num = Enumerable.Count(list, (LeadPoint leadPoint_0) => leadPoint_0.GetType() == typeof(MarkingShapeLeadPoint));
            int num2 = list.Count - list2.Count - num;
            foreach (LeadPoint item in list2)
            {
                if (item is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    num2 += (item as AutoOrderedCommonCutCloseShapeLeadPoint).AutoOrderedCommonCutLeadPoints.Count;
                }
                else if (item is MicroJointCloseShapeLeadPoint)
                {
                    num2 += (item as MicroJointCloseShapeLeadPoint).MicroJointLeadPoints.Count;
                }
                else if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    num2 += (item as CutEdgeNotCutEdgeCloseShapeLeadPoint).CutEdgeNotCutEdgeLeadPoints.Count;
                }
            }
            return num2;
        }

        private static TimeSpan smethod_36(CamCanvas wpfcamCanvas_0, SinglePartInfo singlePartInfo_0, Configuration configuration_0, ToolPath toolPath_0, Class2543 class2543_0, out Utils.PerimeterDetail perimeterDetail_0)
        {
            double num = class2543_0.Double_0;
            double cuttingSpeed = class2543_0.CuttingSpeed;
            double num2 = class2543_0.Double_1;
            double double_ = class2543_0.Double_2;
            CAMShapeTool camshapeTool_0 = singlePartInfo_0.Part as CAMShapeTool;
            List<LeadPoint> list = toolPath_0.Skip(1).ToList().FindAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && (leadPoint_0.CamShape.Id == camshapeTool_0.Id || leadPoint_0.CamShape.Data.ToString() == camshapeTool_0.Data.ToString()));
            List<LeadPoint> list2 = null;
            if (list.Count > 0)
            {
                CAMShapeTool camshapeTool_1 = list.First().CamShape;
                List<LeadPoint> list3 = list.FindAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape.UniqueID == camshapeTool_1.UniqueID);
                list2 = new List<LeadPoint>();
                foreach (LeadPoint item in list3)
                {
                    if (item is MicroJointCloseShapeLeadPoint)
                    {
                        list2.AddRange((item as MicroJointCloseShapeLeadPoint).MicroJointLeadPoints);
                    }
                    else if (item is AutoOrderedCommonCutCloseShapeLeadPoint)
                    {
                        list2.AddRange((item as AutoOrderedCommonCutCloseShapeLeadPoint).AutoOrderedCommonCutLeadPoints);
                    }
                    else if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        list2.AddRange((item as CutEdgeNotCutEdgeCloseShapeLeadPoint).CutEdgeNotCutEdgeLeadPoints);
                    }
                    else
                    {
                        list2.Add(item);
                    }
                }
            }
            int num3 = list2?.Where((LeadPoint leadPoint_0) => !(leadPoint_0 is MarkingShapeLeadPoint) && !(leadPoint_0 is OpenShapeLeadPoint)).Count() ?? (camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count + 1);
            double num4 = configuration_0.DefaultLeadSettings.IsInnerLeadInAsArcSelected ? configuration_0.DefaultLeadSettings.InnerLeadInArcLength : configuration_0.DefaultLeadSettings.InnerLeadInLength;
            double num5 = configuration_0.DefaultLeadSettings.IsInnerLeadOutAsArcSelected ? configuration_0.DefaultLeadSettings.InnerLeadOutArcLength : configuration_0.DefaultLeadSettings.InnerLeadOutLength;
            double num6 = configuration_0.DefaultLeadSettings.IsOuterLeadInAsArcSelected ? configuration_0.DefaultLeadSettings.OuterLeadInArcLength : configuration_0.DefaultLeadSettings.OuterLeadInLength;
            double num7 = configuration_0.DefaultLeadSettings.IsOuterLeadOutAsArcSelected ? configuration_0.DefaultLeadSettings.OuterLeadOutArcLength : configuration_0.DefaultLeadSettings.OuterLeadOutLength;
            double num8 = num4 + num5 + num6 + num7;
            TimeSpan ts = TimeSpan.FromSeconds(num * num3 + num8 / cuttingSpeed * 60.0);
            TimeSpan timeSpan = TimeSpan.FromMinutes(0.0);
            if (list2 == null || list2.Count == 0)
            {
                List<ConnectedPartInfo> connectedPartInfoFromSinglePart = PartPanelHelper.GetConnectedPartInfoFromSinglePart(wpfcamCanvas_0, singlePartInfo_0);
                List<LeadPoint> list_0 = new();
                connectedPartInfoFromSinglePart.ForEach((ConnectedPartInfo connectedPartInfo_0) =>
                {
                    list_0.AddRange((from leadPoint_0 in toolPath_0.Skip(1).ToList()
                                     where leadPoint_0.CamShape != null && leadPoint_0.CamShape.Id == connectedPartInfo_0.Part.Id
                                     select leadPoint_0).ToList());
                });
                if (list_0.Count == 0)
                {
                    List<LeadPoint> list4 = toolPath_0.Where((LeadPoint leadPoint_0) => leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint && (leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut).ToList();
                    if (list4 == null || list4.Count == 0)
                    {
                        perimeterDetail_0 = new Utils.PerimeterDetail();
                        return default;
                    }
                    bool flag = false;
                    foreach (LeadPoint item2 in list4)
                    {
                        if (item2 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && (autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails == null || autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails.Any((KeyValuePair<string, int> keyValuePair_0) => keyValuePair_0.Key == camshapeTool_0.Id)))
                        {
                            flag = true;
                            if (list2 == null)
                            {
                                list2 = new List<LeadPoint>();
                            }
                            list2.AddRange(autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints);
                        }
                    }
                    if (!flag)
                    {
                        perimeterDetail_0 = new Utils.PerimeterDetail();
                        return default;
                    }
                }
                else
                {
                    list2 = list_0;
                }
            }
            perimeterDetail_0 = Utils.GetCamShapePerimeter(singlePartInfo_0.RealPart as CAMShapeTool);
            LeadPoint leadPoint = list2.First();
            UnitPoint leadInPoint = leadPoint.LeadInPoint;
            timeSpan = TimeSpan.FromMinutes(smethod_41(leadInPoint, list2) / double_);
            double markingPerimeter = perimeterDetail_0.MarkingPerimeter;
            TimeSpan ts2 = TimeSpan.FromMinutes(markingPerimeter / num2);
            double openPerimeter = perimeterDetail_0.OpenPerimeter;
            TimeSpan ts3 = TimeSpan.FromMinutes(openPerimeter / cuttingSpeed);
            return TimeSpan.FromMinutes(perimeterDetail_0.CuttingPerimeter / cuttingSpeed).Add(ts).Add(timeSpan)
                .Add(ts2)
                .Add(ts3);
        }

        private static TimeSpan smethod_38(ToolPath toolPath_0, double double_2, out int int_0)
        {
            double num = 0.0;
            int_0 = 0;
            int num2 = 0;
            TimeSpan result = TimeSpan.Zero;
            ExportEssiCommand generateEssiCommandV = new();
            List<LeadPoint> list = (from leadPoint_0 in toolPath_0.Skip(1)
                                    where leadPoint_0.GetType() != typeof(MarkingShapeLeadPoint)
                                    select leadPoint_0).ToList();
            if (list == null)
            {
                return result;
            }
            foreach (LeadPoint item in list)
            {
                double num3 = 0.0;
                if (item is MicroJointCloseShapeLeadPoint)
                {
                    foreach (MicroJointLeadPoint microJointLeadPoint in (item as MicroJointCloseShapeLeadPoint).MicroJointLeadPoints)
                    {
                        if (microJointLeadPoint.LeadInObject != null)
                        {
                            num3 = Utils.CalculatePerimeter(microJointLeadPoint.LeadInObject);
                            num += num3;
                        }
                        if (microJointLeadPoint.LeadOutObject != null)
                        {
                            num3 += Utils.CalculatePerimeter(microJointLeadPoint.LeadOutObject);
                            num += num3;
                        }
                        num2++;
                    }
                    double value = num3 / double_2 * 60.0;
                    TimeSpan ts = TimeSpan.FromSeconds(value);
                    result = result.Add(ts);
                    continue;
                }
                if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in (item as CutEdgeNotCutEdgeCloseShapeLeadPoint).CutEdgeNotCutEdgeLeadPoints)
                    {
                        if (cutEdgeNotCutEdgeLeadPoint.LeadInObject != null)
                        {
                            num3 = Utils.CalculatePerimeter(cutEdgeNotCutEdgeLeadPoint.LeadInObject);
                            num += num3;
                        }
                        if (cutEdgeNotCutEdgeLeadPoint.LeadOutObject != null)
                        {
                            num3 += Utils.CalculatePerimeter(cutEdgeNotCutEdgeLeadPoint.LeadOutObject);
                            num += num3;
                        }
                        num2++;
                    }
                    double value2 = num3 / double_2 * 60.0;
                    TimeSpan ts2 = TimeSpan.FromSeconds(value2);
                    result = result.Add(ts2);
                    continue;
                }
                if (item is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in (item as AutoOrderedCommonCutCloseShapeLeadPoint).AutoOrderedCommonCutLeadPoints)
                    {
                        if (autoOrderedCommonCutLeadPoint.LeadInObject != null)
                        {
                            num3 = Utils.CalculatePerimeter(autoOrderedCommonCutLeadPoint.LeadInObject);
                            num += num3;
                        }
                        if (autoOrderedCommonCutLeadPoint.LeadOutObject != null)
                        {
                            num3 += Utils.CalculatePerimeter(autoOrderedCommonCutLeadPoint.LeadOutObject);
                            num += num3;
                        }
                        num2++;
                    }
                    double value3 = num3 / double_2 * 60.0;
                    TimeSpan ts3 = TimeSpan.FromSeconds(value3);
                    result = result.Add(ts3);
                    continue;
                }
                if (item.GetType() == typeof(OpenShapeLeadPoint))
                {
                    num2++;
                    continue;
                }
                if (item is BevelCloseShapeLeadPoint)
                {
                    foreach (BevelLeadPoint bevelLeadPoint in (item as BevelCloseShapeLeadPoint).BevelLeadPoints)
                    {
                        num3 = 0.0;
                        if (bevelLeadPoint.LeadInObject != null)
                        {
                            num3 = Utils.CalculatePerimeter(bevelLeadPoint.LeadInObject);
                        }
                        if (bevelLeadPoint.LeadOutObject != null)
                        {
                            num3 += Utils.CalculatePerimeter(bevelLeadPoint.LeadOutObject);
                        }
                        num += num3;
                        double sheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(bevelLeadPoint.DrawObjects.First().ShapeParam.Bevel, item.Type, item.GetCuttingSequence());
                        double num4 = (bevelLeadPoint.Type == BevelCuttingType.Bottom) ? bevelLeadPoint.DrawObjects.First().ShapeParam.Bevel.BottomAngle : bevelLeadPoint.DrawObjects.First().ShapeParam.Bevel.TopAngle;
                        double bevelCuttingSpeed = BevelOffset.GetBevelCuttingSpeed(num4, sheetThicknessBasedOnCurrentCuttingSequence, Configuration.GetConfiguration());
                        double value4 = num3 / bevelCuttingSpeed * 60.0;
                        TimeSpan ts4 = TimeSpan.FromSeconds(value4);
                        result = result.Add(ts4);
                        num2++;
                    }
                    continue;
                }
                num3 = 0.0;
                if (item.LeadInObject != null)
                {
                    num3 = Utils.CalculatePerimeter(item.LeadInObject);
                    num += num3;
                }
                if (item.LeadOutObject != null)
                {
                    num3 += Utils.CalculatePerimeter(item.LeadOutObject);
                    num += num3;
                }
                if (item.DrawObjects.First().ShapeParam.HasBevel())
                {
                    double sheetThicknessBasedOnCurrentCuttingSequence2 = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(item.DrawObjects.First().ShapeParam.Bevel, item.Type, item.GetCuttingSequence());
                    if (generateEssiCommandV.MaterialThicknessDetails == null)
                    {
                        generateEssiCommandV.GetMaterialThicknessDetails();
                    }
                    double bevelCuttingSpeedForSide = generateEssiCommandV.GetBevelCuttingSpeedForSide(sheetThicknessBasedOnCurrentCuttingSequence2, Configuration.GetConfiguration());
                    double value5 = num3 / bevelCuttingSpeedForSide * 60.0;
                    TimeSpan ts5 = TimeSpan.FromSeconds(value5);
                    result = result.Add(ts5);
                }
                else
                {
                    double value6 = num3 / double_2 * 60.0;
                    TimeSpan ts6 = TimeSpan.FromSeconds(value6);
                    result = result.Add(ts6);
                }
                num2++;
            }
            int_0 = num2;
            return result;
        }

        private static double smethod_40(UnitPoint unitPoint_0, ToolPath toolPath_0)
        {
            List<LeadPoint> list_ = toolPath_0.Skip(1).ToList();
            return smethod_41(unitPoint_0, list_);
        }

        private static double smethod_41(UnitPoint unitPoint_0, List<LeadPoint> list_0)
        {
            double num = 0.0;
            UnitPoint unitPoint_1 = unitPoint_0;
            foreach (LeadPoint item in list_0)
            {
                if (item is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    if (!(item is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint))
                    {
                        continue;
                    }
                    if (autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
                    {
                        foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
                        {
                            num += PointHelper.Distance(unitPoint_1, autoOrderedCommonCutLeadPoint.LeadInPoint);
                            unitPoint_1 = autoOrderedCommonCutLeadPoint.LeadOutPoint;
                        }
                        continue;
                    }
                }
                else
                {
                    if (item is MicroJointCloseShapeLeadPoint)
                    {
                        if (!(item is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint))
                        {
                            continue;
                        }
                        foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
                        {
                            num += PointHelper.Distance(unitPoint_1, microJointLeadPoint.LeadInPoint);
                            unitPoint_1 = microJointLeadPoint.LeadOutPoint;
                        }
                        continue;
                    }
                    if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        if (!(item is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint))
                        {
                            continue;
                        }
                        foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                        {
                            num += PointHelper.Distance(unitPoint_1, cutEdgeNotCutEdgeLeadPoint.LeadInPoint);
                            unitPoint_1 = cutEdgeNotCutEdgeLeadPoint.LeadOutPoint;
                        }
                        continue;
                    }
                    if (item is BevelCloseShapeLeadPoint)
                    {
                        if (!(item is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint))
                        {
                            continue;
                        }
                        foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
                        {
                            num += PointHelper.Distance(unitPoint_1, bevelLeadPoint.LeadInPoint);
                            unitPoint_1 = bevelLeadPoint.LeadOutPoint;
                        }
                        continue;
                    }
                }
                num += PointHelper.Distance(unitPoint_1, item.LeadInPoint);
                unitPoint_1 = item.LeadOutPoint;
            }
            return num;
        }

        private static void smethod_42(CamCanvas canvas, string path, PdfExportSettings settings)
        {
            Configuration configuration = Configuration.GetConfiguration();
            SizeF sheetSize = new(configuration.SheetWidth, configuration.SheetHeight);
            using Bitmap bitmap = StaticCanvas.GetBitmapImageFromCamShapesForPdf(canvas,
                new Avalonia.Size(1270, 530), sheetSize, settings, showDimensions: true);
            bitmap.Save(path, new Avalonia.Media.Imaging.JpegBitmapEncoderOptions { Quality = 90 });
        }

        private static List<string> smethod_43(List<IPartInfo> parts, bool fill,
            Class2542 indices, string filePrefix = null)
        {
            List<string> paths = new();
            foreach (CAMShapeTool part in parts.Select(info => info.Part).Cast<CAMShapeTool>())
            {
                string name = filePrefix + indices.method_0(part.Id);
                string path = Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, name + ".png");
                using Bitmap bitmap = StaticCanvas.GetBitmapImageFromCamShapeForPdf(part, new Avalonia.PixelSize(50, 50), fill);
                bitmap.Save(path, new Avalonia.Media.Imaging.JpegBitmapEncoderOptions { Quality = 90 });
                paths.Add(path);
            }
            return paths;
        }

        private static string smethod_44(CAMShapeTool camshapeTool_0)
        {
            string text = string.Empty;
            if (camshapeTool_0 != null && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                UnitPoint unitPoint_0 = closedShapeOuterLayer.CenterOfGravityPoint;
                if (closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count == 1 && closedShapeOuterLayer.CloseShapeParam.DrawingObjects[0] is CircleTool)
                {
                    CircleTool circleTool = closedShapeOuterLayer.CloseShapeParam.DrawingObjects[0] as CircleTool;
                    text = "Ø" + (circleTool.CircleParam.Radius * 2.0).Round(2) + " ";
                    unitPoint_0 = circleTool.CircleParam.CenterPoint;
                }
                List<CircleTool> source = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).OfType<CircleTool>().ToList();
                List<double> list = (from circleTool_0 in source
                                     orderby PointHelper.Distance(unitPoint_0, circleTool_0.CircleParam.CenterPoint, bool_0: true) descending
                                     select (circleTool_0.CircleParam.Radius * 2.0).Round(2)).Distinct().ToList();
                if (list.Count > 0)
                {
                    return text + list.Select((double double_2) => "Ø" + double_2).Aggregate((string string_2, string string_3) => string_2 + " " + string_3);
                }
                return text;
            }
            return text;
        }

        private static string smethod_45(string string_2, string string_3)
        {
            return string.Concat(string_2, " " + string_3);
        }

        private static string smethod_46(string string_2, string string_3)
        {
            return string.Concat(string_2, " (" + string_3 + ")");
        }

        private static string smethod_47(string string_2)
        {
            return resourceManager_0.GetString(string_2, Thread.CurrentThread.CurrentUICulture);
        }

        public static PdfHelper.NestedSheetSummary GetJobSummary(NestingReport nestingReport_0)
        {
            PdfHelper.NestedSheetSummary nestedSheetSummary = new();
            double num = 0.0;
            TimeSpan totalPartCuttingTime = default;
            double num2 = 0.0;
            TimeSpan totalPiercingTime = default;
            TimeSpan totalLeadInOutTime = default;
            TimeSpan totalRapidTraverseTime = default;
            double num3 = 0.0;
            TimeSpan totalExraCuttingLoopTime = default;
            TimeSpan totalExraCuttingMicroJointTime = default;
            TimeSpan totalExraCuttingCommonLinesTime = default;
            TimeSpan totalExraCuttingMarkingTime = default;
            TimeSpan totalCuttingTime = default;
            for (int i = 0; i < nestingReport_0.Content.Count; i++)
            {
                NestingReportSheet nestingReportSheet = nestingReport_0.Content[i];
                double num4 = nestingReportSheet.TotalPartsWeight.Round(2);
                double num5 = nestingReportSheet.TotalWasteWeight.Round(2);
                double num6 = num4;
                double num7 = num5;
                double num8 = nestingReportSheet.SheetWeight.Round(2) - num6 - num7;
                double num9 = num6 + num8 + num7;
                nestedSheetSummary.TotalSheetsPiericing += nestingReportSheet.PiercingNo * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalWasteSheetsWeight += num5 * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalSheetsWeight += num9 * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalReusableSheetsWeight += num8 * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalUsedSheets += nestingReportSheet.SheetRepeatCount;
                num += nestingReportSheet.TotalPartsWeight.Round(2) * nestingReportSheet.SheetRepeatCount;
                num2 += nestingReportSheet.CuttingLength * nestingReportSheet.SheetRepeatCount;
                num3 += nestingReportSheet.CuttingLength * nestingReportSheet.SheetRepeatCount;
                double value = nestingReportSheet.TotalCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.MicroJointCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
                TimeSpan timeSpan_ = TimeSpan.FromSeconds(value);
                nestedSheetSummary.TotalMarkingCuttingLength += nestingReportSheet.MarkingCuttingLength * nestingReportSheet.SheetRepeatCount;
                DisplayTimeDetails displayTimeDetails = new(nestingReportSheet.PiercingTime, nestingReportSheet.LeadInLeadOutTime, timeSpan_, nestingReportSheet.RapidTraversingTime, nestingReportSheet.ExtraTime.LoopsCuttingTime, nestingReportSheet.ExtraTime.MicroJointCuttingTime, nestingReportSheet.ExtraTime.CommonConsiderLinesCuttingTime, nestingReportSheet.MarkingTime);
                TimeSpan timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalPartCuttingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalPartCuttingTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalPiercingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalPiercingTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalLeadInOutTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalLeadInOutTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalRapidTraverseTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalRapidTraverseTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalCuttingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalCuttingTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalMarkingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalExraCuttingMarkingTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalLoopsCuttingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalExraCuttingLoopTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalMicroJointCuttingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalExraCuttingMicroJointTime += timeSpan;
                timeSpan = TimeSpan.FromSeconds(displayTimeDetails.TotalCommoncutLinesCuttingTime.TotalSeconds * nestingReportSheet.SheetRepeatCount);
                totalExraCuttingCommonLinesTime += timeSpan;
            }
            nestedSheetSummary.TotalPartCuttingTime = totalPartCuttingTime;
            nestedSheetSummary.TotalPartsWeight = num;
            nestedSheetSummary.TotalLeadInOutTime = totalLeadInOutTime;
            nestedSheetSummary.TotalPiercingTime = totalPiercingTime;
            nestedSheetSummary.TotalRapidTraverseTime = totalRapidTraverseTime;
            nestedSheetSummary.TotalCuttingPathLength = num3;
            nestedSheetSummary.TotalExraCuttingLoopTime = totalExraCuttingLoopTime;
            nestedSheetSummary.TotalExraCuttingMicroJointTime = totalExraCuttingMicroJointTime;
            nestedSheetSummary.TotalExraCuttingMarkingTime = totalExraCuttingMarkingTime;
            nestedSheetSummary.TotalExraCuttingCommonLinesTime = totalExraCuttingCommonLinesTime;
            nestedSheetSummary.TotalCuttingTime = totalCuttingTime;
            return nestedSheetSummary;
        }

    }
}
