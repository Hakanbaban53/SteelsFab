using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class GenerateLXDCommand : GenerateFileBaseCommand
    {
        private static readonly CompositeFormat DefaultBevelFormat = CompositeFormat.Parse(" C{0} D{1}");

        private static readonly Matrix ExportRotation = Matrix.CreateRotation(Math.PI / 2);

        private int int_1 = 1000;

        private CamCanvas? CamCanvas { get; set; }

        public GenerateLXDCommand()
        {
            CurrentFileExtension = ".LXD".ToLower(System.Globalization.CultureInfo.CurrentCulture)[1..];
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                if (CurrentCanvas is not CamCanvas camCanvas)
                {
                    return;
                }
                CamCanvas = camCanvas;
                if (camCanvas.ToolPath.Count < 2)
                {
                    Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
                    _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"), CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                }
                else if (ExportHelper.IsValidToExport(camCanvas))
                {
                    camCanvas.DisableMouseMove();
                    Method2();
                    camCanvas.EnableMouseMove();
                }
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas camCanvas && camCanvas.ToolPath.Count > 1;
        }

        private void Method2()
        {
            CamCanvas camCanvas = this.CamCanvas ?? throw new InvalidOperationException("An LXD export requires an active CAM canvas.");
            camCanvas.NewDrawingObject = null;
            camCanvas.MCommandHelper.HandleCancelMove();
            _ = Configuration.GetConfiguration();
            _ = ExportDirectory;
            string? stem = ExportFileNameOnly;
            SheetHelper.ExecuteOnSheets(camCanvas, (wpfcamCanvas_0, sheetInfo_0, int_0, bool_0) =>
            {
                if (sheetInfo_0.ReplicationCount != 0 && !sheetInfo_0.ToolPath.IsNullOrEmpty())
                {
                    string string_1 = GenerateFileNameToSave(wpfcamCanvas_0, stem, int_0, bool_0, CurrentFileExtension, sheetInfo_0);
                    Method3(string_1, sheetInfo_0.ToolPath);
                }
            }, (wpfcamCanvas_0, sheetInfo_0, int_0) =>
            {
                if (sheetInfo_0.ReplicationCount != 0 && !sheetInfo_0.ToolPath.IsNullOrEmpty())
                {
                    bool bool_ = wpfcamCanvas_0.MultiSheetFileNames.Count > 1;
                    string string_1 = GenerateFileNameToSave(wpfcamCanvas_0, stem, int_0, bool_, CurrentFileExtension, sheetInfo_0);
                    Method3(string_1, sheetInfo_0.ToolPath);
                }
            }, bool0: true);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private void Method3(string string_3, ToolPath toolPath)
        {
            if (string.IsNullOrEmpty(string_3) || toolPath.IsNullOrEmpty())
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
                _ = toolPath.FirstOrDefault();
                string text = string.Empty;
                double num = double.NaN;
                IReadOnlyList<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(toolPath);
                bool bool_ = leadPointsForExport.Any(leadPoint => leadPoint is BevelLeadPoint);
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
                        if (item.DrawObjects.FirstOrDefault() is not RemnantTool remnantTool)
                        {
                            throw new InvalidOperationException("A remnant lead point must contain its remnant drawing object.");
                        }
                        List<LXDEntity> list = [];
                        Method5(list, item.LeadInPoint);
                        remnantTool.GetLXDEntity(list, unitPoint);
                        UnitPoint unitPoint_ = remnantTool.RemnantParam.Points.Last();
                        Method5(list, unitPoint_);
                        Method5(list, item.LeadOutPoint);
                        Method4(list, streamWriter);
                        continue;
                    }
                    if (item.OperationMode == CommonEnums.EOperationMode.Marking)
                    {
                        List<LXDEntity> lxdEntities = [];
                        Method5(lxdEntities, item.LeadInPoint);
                        CloseShapeTool? markingCloseShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item.DrawObjects);
                        if (markingCloseShapeTool is null)
                        {
                            continue;
                        }
                        markingCloseShapeTool.GetLXDEntity(lxdEntities, unitPoint);
                        Method4(lxdEntities, streamWriter, bool_4: true);
                        continue;
                    }
                    List<LXDEntity> otherLxdEntities = [];
                    if (item.LeadInObject is { } leadInObject && leadInObject.ShapeParam.Bevel is { } leadInBevel)
                    {
                        double cAxisStartAngle = leadInBevel.CAxisStartAngle;
                        num = cAxisStartAngle;
                        text = GetBevelString(leadInBevel, cAxisStartAngle, type);
                    }
                    else
                    {
                        _ = !(num >= 0.0) ? "-" + Math.Abs(num) : "+" + num;
                        text = Smethod0(text, bool_, type);
                    }
                    if (string.IsNullOrEmpty(text))
                    {
                        text = Smethod0(text, bool_, type);
                    }
                    Method5(otherLxdEntities, item.LeadInPoint);
                    if (item.IsLeadInAsArcSelected)
                    {
                        if (item.LeadInObject is ArcTool arcTool)
                        {
                            AddArc(otherLxdEntities, arcTool.ArcParam);
                        }
                    }
                    else
                    {
                        Method5(otherLxdEntities, unitPoint);
                    }
                    CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item.DrawObjects);
                    if (closeShapeTool is null)
                    {
                        continue;
                    }
                    List<IDrawObject> drawingObjects = ((CloseShapeParameter)closeShapeTool.ShapeParam).DrawingObjects;
                    for (int index = 0; index < drawingObjects.Count; index++)
                    {
                        if (drawingObjects[index].ShapeParam.Bevel is { } bevel)
                        {
                            num = bevel.CAxisEndAngle;
                        }
                        drawingObjects[index].GetLXDEntity(otherLxdEntities, unitPoint);
                    }
                    text = string.Empty;
                    if (item.LeadOutObject is { } leadOutObject && leadOutObject.ShapeParam.Bevel is { } leadOutBevel)
                    {
                        double cAxisStartAngle2 = leadOutBevel.CAxisStartAngle;
                        num = cAxisStartAngle2;
                        text = GetBevelString(leadOutBevel, cAxisStartAngle2, type);
                    }
                    else
                    {
                        _ = !(num >= 0.0) ? "-" + Math.Abs(num) : "+" + num;
                        text = Smethod0(text, bool_, type);
                    }
                    if (string.IsNullOrEmpty(text))
                    {
                        text = Smethod0(text, bool_, type);
                    }
                    if (item.IsLeadOutAsArcSelected)
                    {
                        if (item.LeadOutObject is ArcTool arcTool2)
                        {
                            AddArc(otherLxdEntities, arcTool2.ArcParam);
                        }
                    }
                    else
                    {
                        Method5(otherLxdEntities, item.LeadOutPoint);
                    }
                    Method4(otherLxdEntities, streamWriter);
                }
                streamWriter.WriteLine("</Entities></LXDDocument>");
                streamWriter.Close();
            }
            fileStream.Close();
        }

        private void Method4(List<LXDEntity> lxdEntities, StreamWriter streamWriter, bool bool_4 = false)
        {
            List<LXDCoordinates> list = [];
            int_1++;
            foreach (LXDEntity item in lxdEntities)
            {
                if (item.ShapeType == CommonEnums.EShape.Curve)
                {
                    if (list.LastOrDefault() is { } lXDCordinates && item.CordinateList.FirstOrDefault() is { } lXDCordinates2
                        && lXDCordinates.X == lXDCordinates2.X && lXDCordinates.Y == lXDCordinates2.Y && double.IsNaN(lXDCordinates.Bulge))
                    {
                        list.RemoveAt(list.Count - 1);
                    }
                }
                list.AddRange(item.CordinateList);
            }
            if (!bool_4)
            {
                streamWriter.WriteLine(string.Format(System.Globalization.CultureInfo.CurrentCulture, "<Polyline2D ChannelPort=\"1\" Handle=\"{1}\"  PointCount=\"{0}\"><ToolCompensation/><MicroConnects/>", list.Count, int_1));
            }
            else
            {
                streamWriter.WriteLine(string.Format(System.Globalization.CultureInfo.CurrentCulture, "<Polyline2D ChannelPort=\"2\" Handle=\"{1}\" PointCount=\"{0}\"><ToolCompensation/><MicroConnects/>", list.Count, int_1));
            }
            foreach (LXDCoordinates lxdCoordinates in list)
            {
                lxdCoordinates.Rotate(ExportRotation);
                streamWriter.WriteLine(lxdCoordinates.ToString());
            }
            streamWriter.WriteLine("</Polyline2D>");
        }

        private static void AddArc(List<LXDEntity> list, ArcParameter arc)
        {
            LXDEntity lXDEntity = new(CommonEnums.EShape.Curve);
            double double_ = ConversionHelper.CalculateBulge(arc.Direction == CommonEnums.EArc3PDirection.kCW, arc.StartAngle, arc.EndAngle);
            lXDEntity.AddCordinate(arc.StartPoint, double_);
            lXDEntity.AddCordinate(arc.EndPoint);
            list.Add(lXDEntity);
        }

        private static void Method5(List<LXDEntity> lxdEntities, UnitPoint unitPoint)
        {
            LXDEntity lXDEntity = new(CommonEnums.EShape.Point);
            lXDEntity.AddCordinate(unitPoint);
            lxdEntities.Add(lXDEntity);
        }

        private static string Smethod0(string string_3, bool bool_4, BevelCuttingType bevelCuttingType)
        {
            if (string.IsNullOrEmpty(string_3) && bool_4 && bevelCuttingType == BevelCuttingType.Side)
            {
                string_3 = string.Format(System.Globalization.CultureInfo.CurrentCulture, DefaultBevelFormat, "+0", "+0");
            }
            return string_3;
        }

        public static string GetBevelString(IBevel ibevel0, double double0, BevelCuttingType bevelCuttingType0)
        {
            if (bevelCuttingType0 != BevelCuttingType.Side && ibevel0 != null)
            {
                double dAngle = (bevelCuttingType0 == BevelCuttingType.Top) ? ibevel0.TopAngle : ibevel0.BottomAngle;
                dAngle = BevelDAngleRange.ValidateDAngle(dAngle);
                string result = string.Empty;
                if (dAngle != 0.0)
                {
                    double num = double0;
                    double num2 = dAngle;
                    string arg = (num >= 0.0) ? ("+" + num) : ("-" + Math.Abs(num));
                    string arg2 = (num2 >= 0.0) ? ("+" + num2) : ("-" + Math.Abs(num2));
                    result = string.Format(System.Globalization.CultureInfo.CurrentCulture, DefaultBevelFormat, arg, arg2);
                }
                return result;
            }
            return string.Empty;
        }

    }
}
