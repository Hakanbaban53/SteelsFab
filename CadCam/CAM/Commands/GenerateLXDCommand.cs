using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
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
        private static readonly Matrix ExportRotation = Matrix.CreateRotation(Math.PI / 2);

        private int handle = 1000;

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
                    ExportSheets();
                    camCanvas.EnableMouseMove();
                }
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas camCanvas && camCanvas.ToolPath.Count > 1;
        }

        private void ExportSheets()
        {
            CamCanvas camCanvas = this.CamCanvas ?? throw new InvalidOperationException("An LXD export requires an active CAM canvas.");
            camCanvas.NewDrawingObject = null;
            camCanvas.MCommandHelper.HandleCancelMove();
            _ = Configuration.GetConfiguration();
            _ = ExportDirectory;
            string? stem = ExportFileNameOnly;
            SheetHelper.ExecuteOnSheets(camCanvas,
                (canvas, sheet, index, isMultiple) => ExportSheet(canvas, sheet, stem, index, isMultiple),
                (canvas, sheet, index) => ExportSheet(canvas, sheet, stem, index, canvas.MultiSheetFileNames.Count > 1),
                isSequential: true);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private void ExportSheet(CamCanvas canvas, SheetInfo sheet, string? stem, int index, bool isMultiple)
        {
            if (sheet.ReplicationCount != 0 && !sheet.ToolPath.IsNullOrEmpty())
            {
                WriteLxdFile(GenerateFileNameToSave(canvas, stem, index, isMultiple, CurrentFileExtension, sheet), sheet.ToolPath);
            }
        }

        private void WriteLxdFile(string path, ToolPath toolPath)
        {
            if (string.IsNullOrEmpty(path) || toolPath.IsNullOrEmpty())
            {
                return;
            }
            using FileStream fileStream = new(path, FileMode.Create);
            handle = 1000;
            using (StreamWriter streamWriter = new(fileStream))
            {
                streamWriter.WriteLine("<?xml version=\"1.0\" encoding=\"utf-8\"?><LXDDocument><DocHeader ><ExtMin /><ExtMax /><InsertBase/></DocHeader><Technical ><Channels><Channel ParamFlag=\"256\"/><Channel ChannelPort=\"1\" ParamFlag=\"768\" DefPwmFreqFunc=\"true\" DefPwmRatioFunc=\"true\"><CamParams CutCurrent=\"100\" CutDefocus=\"0\" CutFreq=\"5000\" CutHeight=\"1\" CutLaserMode=\"-1\" CutPressure=\"5\" CutRatio=\"1\" DelayBeforeLaserOff=\"0\" ExplodeCurrent=\"100\" ExplodeDefocus=\"0\" ExplodeFreq=\"1000\" ExplodeHeight=\"15\" ExplodePressure=\"5\" ExplodeRatio=\"0.5\" ExplodeTime=\"500\" FollowerDownDelay=\"500\" LaserOnDelay=\"200\" LaserOffAndBlowTime1=\"500\" LaserOffAndBlowTime2=\"500\" LiftHeight=\"10\" PierceRatio=\"1\" PunchCurrent=\"100\" PunchDefocus=\"0\" PunchDelay=\"200\" PunchFreq=\"1000\" PunchHeight=\"5\" PunchLaserMode=\"-1\" PunchPressure=\"5\" PunchRatio=\"0.5\" PunchStopHeight=\"0\" SlowLeadSpeed=\"3\" SlowLeadLength=\"2\" StepPunchSpeed=\"5\" StepPunchSpeed2=\"5\" UseDynamicPwm=\"1\" UseShortMove=\"1\" Version=\"15070101\" WorkSpeed=\"100\"/><PwmFreqFunc/><PwmRatioFunc/></Channel><Channel ChannelPort=\"2\" ParamFlag=\"768\" DefPwmFreqFunc=\"true\" DefPwmRatioFunc=\"true\"><CamParams CutCurrent=\"20\" CutDefocus=\"0\" CutFreq=\"1000\" CutHeight=\"5\" CutLaserMode=\"-1\" CutPressure=\"1\" CutRatio=\"0.2\" DelayBeforeLaserOff=\"0\" ExplodeCurrent=\"100\" ExplodeDefocus=\"0\" ExplodeFreq=\"1000\" ExplodeHeight=\"15\" ExplodePressure=\"5\" ExplodeRatio=\"0.5\" ExplodeTime=\"500\" FollowerDownDelay=\"500\" LaserOnDelay=\"200\" LaserOffAndBlowTime1=\"500\" LaserOffAndBlowTime2=\"500\" LiftHeight=\"9\" PierceRatio=\"0.2\" PunchCurrent=\"100\" PunchDefocus=\"0\" PunchDelay=\"200\" PunchFreq=\"1000\" PunchHeight=\"5\" PunchLaserMode=\"-1\" PunchPressure=\"5\" PunchRatio=\"0.5\" PunchStopHeight=\"0\" SlowLeadSpeed=\"3\" SlowLeadLength=\"2\" StepPunchSpeed=\"5\" StepPunchSpeed2=\"5\" UseDynamicPwm=\"1\" UseShortMove=\"1\" Version=\"15070101\" WorkSpeed=\"100\"/><PwmFreqFunc/><PwmRatioFunc/></Channel><Channel ChannelPort=\"3\"/><Channel ChannelPort=\"4\"/><Channel ChannelPort=\"5\"/></Channels></Technical><Viewports ><VPort ><ViewCenter/><ViewHeight>100</ViewHeight><AspectRatio>1</AspectRatio><DisplayRect><Right>1024</Right><Bottom>768</Bottom></DisplayRect></VPort></Viewports><Entities>");
                IReadOnlyList<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(toolPath);
                foreach (LeadPoint item in leadPointsForExport)
                {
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
                        AddPoint(list, item.LeadInPoint);
                        remnantTool.GetLXDEntity(list, unitPoint);
                        UnitPoint lastPoint = remnantTool.RemnantParam.Points.Last();
                        AddPoint(list, lastPoint);
                        AddPoint(list, item.LeadOutPoint);
                        WritePolyline(list, streamWriter);
                        continue;
                    }
                    if (item.OperationMode == CommonEnums.EOperationMode.Marking)
                    {
                        List<LXDEntity> lxdEntities = [];
                        AddPoint(lxdEntities, item.LeadInPoint);
                        CloseShapeTool? markingCloseShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item.DrawObjects);
                        if (markingCloseShapeTool is null)
                        {
                            continue;
                        }
                        markingCloseShapeTool.GetLXDEntity(lxdEntities, unitPoint);
                        WritePolyline(lxdEntities, streamWriter, isMarking: true);
                        continue;
                    }
                    List<LXDEntity> otherLxdEntities = [];
                    AddPoint(otherLxdEntities, item.LeadInPoint);
                    if (item.IsLeadInAsArcSelected)
                    {
                        if (item.LeadInObject is ArcTool arcTool)
                        {
                            AddArc(otherLxdEntities, arcTool.ArcParam);
                        }
                    }
                    else
                    {
                        AddPoint(otherLxdEntities, unitPoint);
                    }
                    CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(item.DrawObjects);
                    if (closeShapeTool is null)
                    {
                        continue;
                    }
                    List<IDrawObject> drawingObjects = ((CloseShapeParameter)closeShapeTool.ShapeParam).DrawingObjects;
                    foreach (IDrawObject drawingObject in drawingObjects)
                    {
                        drawingObject.GetLXDEntity(otherLxdEntities, unitPoint);
                    }
                    if (item.IsLeadOutAsArcSelected)
                    {
                        if (item.LeadOutObject is ArcTool otherArcTool)
                        {
                            AddArc(otherLxdEntities, otherArcTool.ArcParam);
                        }
                    }
                    else
                    {
                        AddPoint(otherLxdEntities, item.LeadOutPoint);
                    }
                    WritePolyline(otherLxdEntities, streamWriter);
                }
                streamWriter.WriteLine("</Entities></LXDDocument>");
                streamWriter.Close();
            }
            fileStream.Close();
        }

        private void WritePolyline(List<LXDEntity> lxdEntities, StreamWriter streamWriter, bool isMarking = false)
        {
            List<LXDCoordinates> list = [];
            handle++;
            foreach (LXDEntity item in lxdEntities)
            {
                if (item.ShapeType == CommonEnums.EShape.Curve)
                {
                    if (list.LastOrDefault() is { } lXDCordinates && item.CordinateList.FirstOrDefault() is { } otherLXDCordinates
                        && lXDCordinates.X == otherLXDCordinates.X && lXDCordinates.Y == otherLXDCordinates.Y && double.IsNaN(lXDCordinates.Bulge))
                    {
                        list.RemoveAt(list.Count - 1);
                    }
                }
                list.AddRange(item.CordinateList);
            }
            string header = isMarking
                ? "<Polyline2D ChannelPort=\"2\" Handle=\"{1}\" PointCount=\"{0}\"><ToolCompensation/><MicroConnects/>"
                : "<Polyline2D ChannelPort=\"1\" Handle=\"{1}\"  PointCount=\"{0}\"><ToolCompensation/><MicroConnects/>";
            streamWriter.WriteLine(string.Format(System.Globalization.CultureInfo.CurrentCulture, header, list.Count, handle));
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
            double bulge = ConversionHelper.CalculateBulge(arc.Direction == CommonEnums.EArc3PDirection.kCW, arc.StartAngle, arc.EndAngle);
            lXDEntity.AddCordinate(arc.StartPoint, bulge);
            lXDEntity.AddCordinate(arc.EndPoint);
            list.Add(lXDEntity);
        }

        private static void AddPoint(List<LXDEntity> lxdEntities, UnitPoint unitPoint)
        {
            LXDEntity lXDEntity = new(CommonEnums.EShape.Point);
            lXDEntity.AddCordinate(unitPoint);
            lxdEntities.Add(lXDEntity);
        }
    }
}
