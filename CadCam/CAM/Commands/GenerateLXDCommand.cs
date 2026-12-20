using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class GenerateLXDCommand : GenerateFileBaseCommand
    {
        public static string mDefaultBevelString = " C{0} D{1}";

        private static readonly Matrix ExportRotation = Matrix.CreateRotation(Math.PI / 2);

        private int int_1 = 1000;

        [CompilerGenerated]
        private CamCanvas wpfcamCanvas_0;

        private CamCanvas CamCanvas
        {
            [CompilerGenerated]
            get
            {
                return wpfcamCanvas_0;
            }
            [CompilerGenerated]
            set
            {
                wpfcamCanvas_0 = value;
            }
        }

        public GenerateLXDCommand()
        {
            CurrentFileExtension = ".LXD".ToLower().Substring(1);
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                CamCanvas = (CamCanvas)CurrentCanvas;
                if (CamCanvas.ToolPath.Count < 2)
                {
                    Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
                    DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"), CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else if (ExportHelper.IsValidToExport(CamCanvas))
                {
                    CamCanvas.DisableMouseMove();
                    method_2();
                    CamCanvas.EnableMouseMove();
                }
            }
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas != null && CurrentCanvas is CamCanvas)
            {
                return (CurrentCanvas as CamCanvas).ToolPath.Count > 1;
            }
            return false;
        }

        private void method_2()
        {
            CamCanvas.NewDrawingObject = null;
            CamCanvas.MCommandHelper.HandleCancelMove();
            Configuration.GetConfiguration();
            _ = ExportDirectory;
            string string_0 = ExportFileNameOnly;
            SheetHelper.ExecuteOnSheets(CamCanvas, (CamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0, bool bool_0) =>
            {
                if (sheetInfo_0.ReplicationCount != 0 && !sheetInfo_0.ToolPath.IsNullOrEmpty())
                {
                    string string_1 = GenerateFileNameToSave(wpfcamCanvas_0, string_0, int_0, bool_0, CurrentFileExtension, sheetInfo_0);
                    method_3(string_1, sheetInfo_0.ToolPath);
                }
            }, (CamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0, int int_0) =>
            {
                if (sheetInfo_0.ReplicationCount != 0 && !sheetInfo_0.ToolPath.IsNullOrEmpty())
                {
                    bool bool_ = wpfcamCanvas_0.MultiSheetFileNames.Count > 1;
                    string string_1 = GenerateFileNameToSave(wpfcamCanvas_0, string_0, int_0, bool_, CurrentFileExtension, sheetInfo_0);
                    method_3(string_1, sheetInfo_0.ToolPath);
                }
            }, bool_0: true);
            Avalonia.Controls.Window parentWindow = CurrentCanvas.GetOwnerWindow();
            DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private void method_3(string string_3, ToolPath toolPath_0)
        {
            if (string.IsNullOrEmpty(string_3) || toolPath_0.IsNullOrEmpty())
            {
                return;
            }
            using FileStream fileStream = new(string_3, FileMode.Create);
            if (!File.Exists(string_3))
            {
                return;
            }
            int_1 = 1000;
            using (StreamWriter streamWriter = new(fileStream))
            {
                streamWriter.WriteLine("<?xml version=\"1.0\" encoding=\"utf-8\"?><LXDDocument><DocHeader ><ExtMin /><ExtMax /><InsertBase/></DocHeader><Technical ><Channels><Channel ParamFlag=\"256\"/><Channel ChannelPort=\"1\" ParamFlag=\"768\" DefPwmFreqFunc=\"true\" DefPwmRatioFunc=\"true\"><CamParams CutCurrent=\"100\" CutDefocus=\"0\" CutFreq=\"5000\" CutHeight=\"1\" CutLaserMode=\"-1\" CutPressure=\"5\" CutRatio=\"1\" DelayBeforeLaserOff=\"0\" ExplodeCurrent=\"100\" ExplodeDefocus=\"0\" ExplodeFreq=\"1000\" ExplodeHeight=\"15\" ExplodePressure=\"5\" ExplodeRatio=\"0.5\" ExplodeTime=\"500\" FollowerDownDelay=\"500\" LaserOnDelay=\"200\" LaserOffAndBlowTime1=\"500\" LaserOffAndBlowTime2=\"500\" LiftHeight=\"10\" PierceRatio=\"1\" PunchCurrent=\"100\" PunchDefocus=\"0\" PunchDelay=\"200\" PunchFreq=\"1000\" PunchHeight=\"5\" PunchLaserMode=\"-1\" PunchPressure=\"5\" PunchRatio=\"0.5\" PunchStopHeight=\"0\" SlowLeadSpeed=\"3\" SlowLeadLength=\"2\" StepPunchSpeed=\"5\" StepPunchSpeed2=\"5\" UseDynamicPwm=\"1\" UseShortMove=\"1\" Version=\"15070101\" WorkSpeed=\"100\"/><PwmFreqFunc/><PwmRatioFunc/></Channel><Channel ChannelPort=\"2\" ParamFlag=\"768\" DefPwmFreqFunc=\"true\" DefPwmRatioFunc=\"true\"><CamParams CutCurrent=\"20\" CutDefocus=\"0\" CutFreq=\"1000\" CutHeight=\"5\" CutLaserMode=\"-1\" CutPressure=\"1\" CutRatio=\"0.2\" DelayBeforeLaserOff=\"0\" ExplodeCurrent=\"100\" ExplodeDefocus=\"0\" ExplodeFreq=\"1000\" ExplodeHeight=\"15\" ExplodePressure=\"5\" ExplodeRatio=\"0.5\" ExplodeTime=\"500\" FollowerDownDelay=\"500\" LaserOnDelay=\"200\" LaserOffAndBlowTime1=\"500\" LaserOffAndBlowTime2=\"500\" LiftHeight=\"9\" PierceRatio=\"0.2\" PunchCurrent=\"100\" PunchDefocus=\"0\" PunchDelay=\"200\" PunchFreq=\"1000\" PunchHeight=\"5\" PunchLaserMode=\"-1\" PunchPressure=\"5\" PunchRatio=\"0.5\" PunchStopHeight=\"0\" SlowLeadSpeed=\"3\" SlowLeadLength=\"2\" StepPunchSpeed=\"5\" StepPunchSpeed2=\"5\" UseDynamicPwm=\"1\" UseShortMove=\"1\" Version=\"15070101\" WorkSpeed=\"100\"/><PwmFreqFunc/><PwmRatioFunc/></Channel><Channel ChannelPort=\"3\"/><Channel ChannelPort=\"4\"/><Channel ChannelPort=\"5\"/></Channels></Technical><Viewports ><VPort ><ViewCenter/><ViewHeight>100</ViewHeight><AspectRatio>1</AspectRatio><DisplayRect><Right>1024</Right><Bottom>768</Bottom></DisplayRect></VPort></Viewports><Entities>");
                toolPath_0.FirstOrDefault();
                string text = string.Empty;
                double num = double.NaN;
                List<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(toolPath_0);
                bool bool_ = leadPointsForExport.Any((LeadPoint leadPoint_0) => leadPoint_0 is BevelLeadPoint);
                foreach (LeadPoint item in leadPointsForExport)
                {
                    BevelCuttingType type = item.Type;
                    if (item.DrawObjects == null || item.DrawObjects.Count == 0)
                    {
                        continue;
                    }
                    UnitPoint unitPoint = item.IsLiloPointOnShapeDifferent ? item.LiPointOnShape : item.LiloPointOnShape;
                    if (item is RemnantLeadPoint)
                    {
                        RemnantTool remnantTool = item.DrawObjects.First() as RemnantTool;
                        List<LXDEntity> list = new();
                        method_5(list, item.LeadInPoint);
                        remnantTool.GetLXDEntity(list, unitPoint);
                        UnitPoint unitPoint_ = remnantTool.RemnantParam.Points.Last();
                        method_5(list, unitPoint_);
                        method_5(list, item.LeadOutPoint);
                        method_4(list, streamWriter);
                        continue;
                    }
                    if (item.OperationMode == CommonEnums.eOperationMode.Marking)
                    {
                        List<LXDEntity> list2 = new();
                        method_5(list2, item.LeadInPoint);
                        CloseShapeTool.CreateCloseShapeFromShapes(item.DrawObjects).GetLXDEntity(list2, unitPoint);
                        method_4(list2, streamWriter, bool_4: true);
                        continue;
                    }
                    List<LXDEntity> list3 = new();
                    if (item.LeadInObject != null && item.LeadInObject.ShapeParam.HasBevel())
                    {
                        double cAxisStartAngle = item.LeadInObject.ShapeParam.Bevel.CAxisStartAngle;
                        num = cAxisStartAngle;
                        text = GetBevelString(item.LeadInObject.ShapeParam.Bevel, cAxisStartAngle, type);
                    }
                    else
                    {
                        if (!(num >= 0.0))
                        {
                            _ = "-" + Math.Abs(num);
                        }
                        else
                        {
                            _ = "+" + num;
                        }
                        text = smethod_0(text, bool_, type);
                    }
                    if (string.IsNullOrEmpty(text))
                    {
                        text = smethod_0(text, bool_, type);
                    }
                    method_5(list3, item.LeadInPoint);
                    if (item.IsLeadInAsArcSelected)
                    {
                        if (item.LeadInObject is ArcTool)
                        {
                            ArcTool arcTool = item.LeadInObject as ArcTool;
                            AddArc(list3, arcTool.ArcParam);
                        }
                    }
                    else
                    {
                        method_5(list3, unitPoint);
                    }
                    CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item.DrawObjects);
                    List<IDrawObject> drawingObjects = ((CloseShapeParameter)closeShapeTool.ShapeParam).DrawingObjects;
                    for (int num2 = 0; num2 < drawingObjects.Count; num2++)
                    {
                        if (drawingObjects[num2].ShapeParam.HasBevel())
                        {
                            num = drawingObjects[num2].ShapeParam.Bevel.CAxisEndAngle;
                        }
                        drawingObjects[num2].GetLXDEntity(list3, unitPoint);
                    }
                    text = string.Empty;
                    if (item.LeadOutObject != null && item.LeadInObject.ShapeParam.HasBevel())
                    {
                        double cAxisStartAngle2 = item.LeadOutObject.ShapeParam.Bevel.CAxisStartAngle;
                        num = cAxisStartAngle2;
                        text = GetBevelString(item.LeadOutObject.ShapeParam.Bevel, cAxisStartAngle2, type);
                    }
                    else
                    {
                        if (!(num >= 0.0))
                        {
                            _ = "-" + Math.Abs(num);
                        }
                        else
                        {
                            _ = "+" + num;
                        }
                        text = smethod_0(text, bool_, type);
                    }
                    if (string.IsNullOrEmpty(text))
                    {
                        text = smethod_0(text, bool_, type);
                    }
                    if (item.IsLeadOutAsArcSelected)
                    {
                        if (item.LeadInObject is ArcTool && item.LeadOutObject is ArcTool)
                        {
                            ArcTool arcTool2 = item.LeadOutObject as ArcTool;
                            AddArc(list3, arcTool2.ArcParam);
                        }
                    }
                    else
                    {
                        method_5(list3, item.LeadOutPoint);
                    }
                    method_4(list3, streamWriter);
                }
                streamWriter.WriteLine("</Entities></LXDDocument>");
                streamWriter.Close();
            }
            fileStream.Close();
        }

        private void method_4(List<LXDEntity> list_0, StreamWriter streamWriter_0, bool bool_4 = false)
        {
            List<LXDCordinates> list = new();
            int_1++;
            foreach (LXDEntity item in list_0)
            {
                if (item.ShapeType == CommonEnums.eShape.Curve)
                {
                    LXDCordinates lXDCordinates = list.LastOrDefault();
                    LXDCordinates lXDCordinates2 = item.CordinateList.FirstOrDefault();
                    if (lXDCordinates.X == lXDCordinates2.X && lXDCordinates.Y == lXDCordinates2.Y && double.IsNaN(lXDCordinates.Bulge))
                    {
                        list.RemoveAt(list.Count - 1);
                    }
                }
                list.AddRange(item.CordinateList);
            }
            if (!bool_4)
            {
                streamWriter_0.WriteLine(string.Format("<Polyline2D ChannelPort=\"1\" Handle=\"{1}\"  PointCount=\"{0}\"><ToolCompensation/><MicroConnects/>", list.Count, int_1));
            }
            else
            {
                streamWriter_0.WriteLine(string.Format("<Polyline2D ChannelPort=\"2\" Handle=\"{1}\" PointCount=\"{0}\"><ToolCompensation/><MicroConnects/>", list.Count, int_1));
            }
            foreach (LXDCordinates item2 in list)
            {
                item2.Rotate(ExportRotation);
                streamWriter_0.WriteLine(item2.ToString());
            }
            streamWriter_0.WriteLine("</Polyline2D>");
        }

        private void AddArc(List<LXDEntity> list, ArcParameter arc)
        {
            LXDEntity lXDEntity = new(CommonEnums.eShape.Curve);
            double double_ = ConversionHelper.CalculateBulge(arc.Direction == CommonEnums.eArc3PDirection.kCW, arc.StartAngle, arc.EndAngle);
            lXDEntity.AddCordinate(arc.StartPoint, double_);
            lXDEntity.AddCordinate(arc.EndPoint);
            list.Add(lXDEntity);
        }

        private void method_5(List<LXDEntity> list_0, UnitPoint unitPoint_1)
        {
            LXDEntity lXDEntity = new(CommonEnums.eShape.Point);
            lXDEntity.AddCordinate(unitPoint_1);
            list_0.Add(lXDEntity);
        }

        private static string smethod_0(string string_3, bool bool_4, BevelCuttingType bevelCuttingType_0)
        {
            if (string.IsNullOrEmpty(string_3) && bool_4 && bevelCuttingType_0 == BevelCuttingType.Side)
            {
                string_3 = string.Format(mDefaultBevelString, "+0", "+0");
            }
            return string_3;
        }

        public static string GetBevelString(IBevel ibevel_0, double double_0, BevelCuttingType bevelCuttingType_0)
        {
            if (bevelCuttingType_0 != BevelCuttingType.Side && ibevel_0 != null)
            {
                double double_1 = (bevelCuttingType_0 == BevelCuttingType.Top) ? ibevel_0.TopAngle : ibevel_0.BottomAngle;
                double_1 = BevelDAngleRange.ValidateDAngle(double_1);
                string result = string.Empty;
                if (ibevel_0 != null && double_1 != 0.0)
                {
                    double num = double_0;
                    double num2 = double_1;
                    string arg = (num >= 0.0) ? ("+" + num) : ("-" + Math.Abs(num));
                    string arg2 = (num2 >= 0.0) ? ("+" + num2) : ("-" + Math.Abs(num2));
                    result = string.Format(mDefaultBevelString, arg, arg2);
                }
                return result;
            }
            return string.Empty;
        }

    }
}
