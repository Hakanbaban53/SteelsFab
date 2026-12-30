using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Avalonia.Controls;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.Data.Providers;
using SteelsFab.Localization;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ExportGCodeCommand : GenerateFileBaseCommand
    {
        public const string mDefaultBevelString = " C{0} D{1}";
        internal static readonly CompositeFormat DefaultBevelFormat = CompositeFormat.Parse(mDefaultBevelString);

        // AJAN programs are always in millimetres. Shorter chords no longer tell a tiny arc from a full circle once rounded.
        private const int AjanDecimals = 3;
        private const double ShortestAjanArcChord = 0.01;

        internal bool IsXyPreview { get; init; }
        internal bool CurrentSheetOnly { get; init; }
        internal Action<IReadOnlyList<string>, int>? OutputWritten { get; init; }

        public ExportGCodeCommand()
        {
            CurrentFileExtension = "cam";
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        public override void Execute()
        {
            if (CurrentCanvas is not CamCanvas canvas)
            {
                return;
            }

            Window? owner = canvas.GetOwnerWindow();
            if (!canvas.IsToolPathCurrent ||
                ((CurrentSheetOnly || canvas.MultiSheetFileNames.Count <= 1) && canvas.ToolPath.Count < 2))
            {
                _ = DialogHelper.ShowMessage(owner, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"),
                    CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            canvas.SetCommand(new NoneCommand());
            canvas.NewDrawingObject = null;
            canvas.MCommandHelper.HandleCancelMove();
            canvas.DisableMouseMove();
            List<string> written = [];
            List<(SheetInfo Sheet, int Index, bool Multiple, string Program)> sheets = [];
            int skipped = 0;
            List<string> invalidSheets = [];
            try
            {
                Configuration settings = canvas.ConfigurationSettings;
                bool inches = settings.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH;
                double feed = IsXyPreview ? MaterialThicknessDataProvider.GetCuttingSpeed(settings.MaterialThicknessId) : 0;
                if (CurrentSheetOnly)
                {
                    Collect(SheetHelper.GetSheet(canvas), 0, false);
                }
                else
                {
                    SheetHelper.ExecuteOnSheets(canvas, (_, sheet, index, multiple) => Collect(sheet, index, multiple),
                        (_, sheet, index) => Collect(sheet, index, true), isSequential: true);
                }

                if (invalidSheets.Count > 0)
                {
                    throw new InvalidDataException(string.Join(Environment.NewLine, invalidSheets));
                }

                if (sheets.Count == 0)
                {
                    throw new InvalidDataException(CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"));
                }

                List<(string Path, string Program)> targets = [];
                HashSet<string> names = new(StringComparer.OrdinalIgnoreCase);
                string? stem = ExportFileNameOnly;
                foreach ((SheetInfo sheet, int index, bool multiple, string program) in sheets.OrderBy(item => item.Index))
                {
                    string path = GenerateFileNameToSave(canvas, stem, index, multiple, CurrentFileExtension, sheet);
                    if (string.IsNullOrEmpty(path))
                    {
                        return;
                    }

                    if (!names.Add(Path.GetFullPath(path)))
                    {
                        throw new InvalidDataException(LocalizedText.Get("Program.DuplicateOutput"));
                    }

                    targets.Add((path, program));
                }

                foreach ((string path, string program) in targets)
                {
                    WriteAtomically(path, program);
                    written.Add(path);
                    MostRecentlyUsedList.AddToRecentCategory(path);
                }

                settings.ExportDirectoryPath = Path.GetDirectoryName(written[^1]) ?? string.Empty;
                UpdateFileCounterV7(targets[0].Path, written.Count, settings, isSheetExport: false);
                Configuration.Save(settings);
                Configuration.ReadAndUpdateLastJobConfig();
                string message = string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Program.ExportResult"), written.Count, skipped);
                if (OutputWritten == null)
                {
                    _ = DialogHelper.ShowMessage(owner, message, "", MessageBoxButtons.Ok, MessageBoxIcon.Information);
                }
                else
                {
                    OutputWritten(written, skipped);
                }

                void Collect(SheetInfo sheet, int index, bool multiple)
                {
                    if (sheet.ReplicationCount <= 0 || sheet.ToolPath is not { Count: > 1 })
                    {
                        skipped++;
                        return;
                    }

                    try
                    {
                        if (ExportHelper.HasMissingToolPaths(sheet.ToolPath,
                                sheet.ActiveLayer?.Objects ?? throw new InvalidDataException(LocalizedText.GetRequired("Program.ContoursWithoutToolpath"))))
                        {
                            throw new InvalidDataException(LocalizedText.GetRequired("Program.ContoursWithoutToolpath"));
                        }

                        sheets.Add((sheet, index, multiple, BuildProgram(sheet.ToolPath, IsXyPreview, inches, feed)));
                    }
                    catch (InvalidDataException error)
                    {
                        invalidSheets.Add(string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Program.SheetError"), index + 1, error.Message));
                    }
                }
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(error);
                _ = DialogHelper.ShowMessage(owner, string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Program.ExportResult"), written.Count, skipped) +
                    Environment.NewLine + error.Message, CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
            finally
            {
                canvas.EnableMouseMove();
            }
        }

        private static void WriteAtomically(string path, string program)
        {
            string directory = Path.GetDirectoryName(Path.GetFullPath(path))
                ?? throw new IOException($"The export path has no directory: {path}");
            string staging = Path.Combine(directory, Path.GetRandomFileName());
            FileStream file = new(staging, FileMode.CreateNew, FileAccess.Write);
            try
            {
                using (file)
                using (StreamWriter writer = new(file))
                {
                    writer.Write(program);
                }

                File.Move(staging, path, overwrite: true);
            }
            finally
            {
                File.Delete(staging);
            }
        }

        internal static string BuildProgram(ToolPath toolPath, bool preview, bool inches, double feed = 0)
        {
            StringBuilder code = new();
            _ = preview
                ? code.AppendLine("(SteelsFab XY geometry preview)").AppendLine("G17")
                    .AppendLine(inches ? "G20" : "G21").AppendLine("G90").AppendLine("G91.1")
                : code.AppendLine("G90");

            double coordinateScale = !preview && inches ? 25.4 : 1;
            double millimetres = inches ? 25.4 : 1;
            if (preview && feed > 0 && double.IsFinite(feed))
            {
                _ = code.AppendLine(CultureInfo.CurrentCulture, $"F{Number(feed)}");
            }

            UnitPoint cursor = new(0, 0);
            UnitPoint written = cursor;
            Rapid(toolPath.FirstOrDefault() is OriginLeadPoint origin ? origin.LeadInPoint : cursor);
            int operation = 0;
            foreach (LeadPoint lead in LeadHelper.GetLeadPointsForExport(toolPath))
            {
                if (lead is OriginLeadPoint)
                {
                    continue;
                }

                operation++;
                if (lead.DrawObjects is not { Count: > 0 })
                {
                    throw Unsupported(lead.GetType().Name);
                }

                bool marking = lead.OperationMode == CommonEnums.EOperationMode.Marking;
                if (lead is MicroJointLeadPoint or CommonCutLeadPoint or GroupedCommonCutLeadPoint ||
                    lead.DrawObjects.Any(shape => shape.OperationMode.Mode is CommonEnums.EOperationMode.MicroJoint
                        or CommonEnums.EOperationMode.CommoncutIgnore or CommonEnums.EOperationMode.CommonCutConsider))
                {
                    throw Unsupported(lead.GetType().Name);
                }

                if (preview && (marking || lead is BevelLeadPoint or RemnantLeadPoint || lead.Type != BevelCuttingType.Side))
                {
                    throw Unsupported(lead.GetType().Name);
                }

                UnitPoint entry = lead.IsLiloPointOnShapeDifferent ? lead.LiPointOnShape : lead.LiloPointOnShape;
                UnitPoint exit = lead.IsLiloPointOnShapeDifferent ? lead.LoPointOnShape : lead.LiloPointOnShape;
                bool resetBevel = !preview && lead.Type == BevelCuttingType.Side && lead.DrawObjects.Any(o => o.ShapeParam.HasBevel());
                Rapid(lead.LeadInPoint, Bevel(lead.LeadInObject, lead.Type, resetBevel));
                if (!preview)
                {
                    _ = code.AppendLine(marking ? "M09" : "M07");
                }

                if (!marking && lead is not RemnantLeadPoint)
                {
                    LeadMove(lead.LeadInPoint, entry, lead.LeadInObject, lead.IsLeadInAsArcSelected, lead.Type, resetBevel);
                }

                foreach (IDrawObject shape in lead.DrawObjects)
                {
                    ShapeMove(shape, lead.CuttingDirection, lead.Type, resetBevel);
                }

                if (!preview)
                {
                    _ = code.AppendLine(marking ? "M10" : "M08");
                }

                if (!marking && lead is not RemnantLeadPoint)
                {
                    RequireConnected(exit);
                    LeadMove(exit, lead.LeadOutPoint, lead.LeadOutObject, lead.IsLeadOutAsArcSelected, lead.Type, resetBevel);
                }
            }
            if (preview)
            {
                _ = code.AppendLine("M30");
            }

            string program = code.ToString();
            _ = GCodeProgram.Read(program, ajan: !preview);
            return program;

            void ShapeMove(IDrawObject shape, CommonEnums.ERotationDirection direction, BevelCuttingType side, bool resetBevel)
            {
                string bevel = Bevel(shape, side, resetBevel, endAngle: true);
                switch (shape)
                {
                    case LineTool line:
                        RequireConnected(line.LineParam.StartPoint);
                        Linear(line.LineParam.EndPoint, bevel);
                        break;
                    case CurveTool curve:
                        RequireConnected(curve.CurveParam.StartPoint);
                        Arc(curve.CurveParam.StartPoint, curve.CurveParam.EndPoint, curve.CurveParam.CenterPoint,
                            curve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW, bevel);
                        break;
                    case ArcTool arc:
                        RequireConnected(arc.ArcParam.StartPoint);
                        Arc(arc.ArcParam.StartPoint, arc.ArcParam.EndPoint, arc.ArcParam.CenterPoint, arc.ArcParam.SweepAngle > 0, bevel);
                        break;
                    case CircleTool circle:
                        UnitPoint center = circle.CircleParam.CenterPoint;
                        if (Math.Abs(PointHelper.Distance(cursor, center) - circle.CircleParam.Radius) > 0.00001)
                        {
                            throw Unsupported(shape.ObjectType.ToString());
                        }

                        UnitPoint start = cursor;
                        bool ccw = direction == CommonEnums.ERotationDirection.CCW;
                        Arc(start, (center * 2) - start, center, ccw, bevel);
                        Arc(cursor, start, center, ccw, bevel);
                        break;
                    case RemnantTool remnant when !preview:
                        foreach (UnitPoint point in remnant.RemnantParam.Points)
                        {
                            Linear(point, bevel);
                        }

                        break;
                    default:
                        throw Unsupported(shape.ObjectType.ToString());
                }
            }

            void LeadMove(UnitPoint start, UnitPoint end, IDrawObject? shape, bool asArc, BevelCuttingType side, bool resetBevel)
            {
                string bevel = Bevel(shape, side, resetBevel);
                if (!asArc)
                {
                    Linear(end, bevel);
                }
                else if (shape is ArcTool arc)
                {
                    Arc(start, end, arc.ArcParam.CenterPoint, arc.ArcParam.SweepAngle > 0, bevel);
                }
                else if (shape is CurveTool curve)
                {
                    Arc(start, end, curve.CurveParam.CenterPoint, curve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW, bevel);
                }
                else
                {
                    throw Unsupported(nameof(ArcTool));
                }
            }

            string Bevel(IDrawObject? shape, BevelCuttingType side, bool reset, bool endAngle = false)
            {
                if (shape?.ShapeParam.HasBevel() == true)
                {
                    if (preview)
                    {
                        throw Unsupported(nameof(BevelLeadPoint));
                    }

                    IBevel bevel = shape.ShapeParam.Bevel;
                    return GetBevelString(bevel, Math.Round(endAngle ? bevel.CAxisEndAngle : bevel.CAxisStartAngle, AjanDecimals), side);
                }
                return reset ? " C+0 D+0" : "";
            }

            void Rapid(UnitPoint end, string bevel = "")
            {
                Move("G00", end, bevel);
            }

            void Linear(UnitPoint end, string bevel)
            {
                Move("G01", end, bevel);
            }

            void Arc(UnitPoint start, UnitPoint end, UnitPoint center, bool ccw, string bevel)
            {
                // Drawings saved with four or five decimals leave a gap that passes as connected but gives the arc two radii.
                if (preview && !GCodeProgram.IsArc(PointHelper.Distance(cursor, center) * millimetres,
                    PointHelper.Distance(end, center) * millimetres, ajan: false, millimetres))
                {
                    Linear(start, "");
                }

                double chord = PointHelper.Distance(start, end) * coordinateScale;
                if (!preview && chord > 0 && chord < ShortestAjanArcChord)
                {
                    double sweep = Math.Atan2(end.YWhole - center.YWhole, end.XWhole - center.XWhole)
                        - Math.Atan2(start.YWhole - center.YWhole, start.XWhole - center.XWhole);
                    sweep = ((ccw ? sweep : -sweep) + (4 * Math.PI)) % (2 * Math.PI);
                    if (sweep <= Math.PI)
                    {
                        Linear(end, bevel);
                        return;
                    }

                    UnitPoint opposite = (center * 2) - start;
                    Arc(start, opposite, center, ccw, bevel);
                    start = opposite;
                    if (PointHelper.Distance(start, end) * coordinateScale < ShortestAjanArcChord)
                    {
                        Linear(end, bevel);
                        return;
                    }
                }

                // The centre is relative to the point the machine is really at, so its rounding does not add up.
                UnitPoint offset = (center * coordinateScale) - written;
                Move(ccw ? "G03" : "G02", end, $" I{Word(offset.XWhole)} J{Word(offset.YWhole)}{bevel}");
            }
            void Move(string command, UnitPoint end, string words)
            {
                UnitPoint target = new(Rounded(end.XWhole * coordinateScale), Rounded(end.YWhole * coordinateScale));
                bool vanished = command == "G01" && words.Length == 0 && !preview && target == written && end != cursor;
                cursor = end;
                if (vanished)
                {
                    return;
                }

                _ = code.AppendLine(CultureInfo.CurrentCulture, $"{command} X{Number(target.XWhole)} Y{Number(target.YWhole)}{words}");
                written = target;
            }
            void RequireConnected(UnitPoint start)
            {
                double gap = PointHelper.Distance(cursor, start);
                if (gap > CommonConstants.ConnectionTolerance && gap * millimetres <= CommonConstants.RoundingGapMillimetres)
                {
                    Linear(start, "");
                }
                else if (!cursor.IsConnected(start, CommonConstants.ConnectionTolerance))
                {
                    throw Unsupported(LocalizedText.GetRequired("Program.Disconnected"));
                }
            }
            double Rounded(double value)
            {
                // Adding zero turns a rounded -0 into 0.
                return preview ? value : Math.Round(value, AjanDecimals) + 0.0;
            }

            string Word(double value)
            {
                return Number(Rounded(value));
            }

            InvalidDataException Unsupported(string shape)
            {
                return new(string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("Program.OperationError"), operation, shape));
            }
        }

        internal static string Number(double value)
        {
            return value.ToString("0.##########", CultureInfo.InvariantCulture);
        }

        public static string GetBevelString(IBevel bevel, double azimuth, BevelCuttingType side)
        {
            if (bevel == null || side == BevelCuttingType.Side)
            {
                return "";
            }

            double tilt = BevelDAngleRange.ValidateDAngle(side == BevelCuttingType.Top ? bevel.TopAngle : bevel.BottomAngle);
            return tilt == 0
                ? ""
                : string.Format(CultureInfo.InvariantCulture, DefaultBevelFormat,
                azimuth.ToString("+0.##########;-0.##########;+0", CultureInfo.InvariantCulture),
                tilt.ToString("+0.##########;-0.##########;+0", CultureInfo.InvariantCulture));
        }
    }
}
