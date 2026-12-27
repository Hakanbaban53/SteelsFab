using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using MessageBoxIconKind = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWorkspace
    {
        /// <summary>
        /// Writes the CAM output in one format to the remembered folder, without asking for a name. Platforms without windows
        /// ask for the folder instead.
        /// </summary>
        private async Task ExportCam(CommonEnums.FileExtension format)
        {
            if (IsPipeWorkspaceSelected || CurrentAppMode == CommonEnums.EApplicationMode.CAD || IsCamBusy || CamSheetsCount == 0)
            {
                return;
            }

            bool gCode = format is CommonEnums.FileExtension.GCODE or CommonEnums.FileExtension.NC or CommonEnums.FileExtension.XyGCode;
            CommonEnums.SheetOperationMode scope = gCode && CamSheetsCount > 1
                ? await SelectToolPathScope().ConfigureAwait(true) : CommonEnums.SheetOperationMode.Selected;
            if (scope == CommonEnums.SheetOperationMode.Cancel)
            {
                return;
            }

            bool currentSheetOnly = gCode && scope == CommonEnums.SheetOperationMode.Selected;
            if (OwnerWindow == null)
            {
                await SaveCamWithStorage(format, currentSheetOnly).ConfigureAwait(true);
                return;
            }

            if (!camCanvas.IsToolPathCurrent || (camCanvas.MultiSheetFileNames.Count <= 1 && camCanvas.ToolPath.Count < 2))
            {
                _ = DialogHelper.ShowMessage(OwnerWindow, CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"),
                    CommonFunction.GetUIMessage("EXPORT_ERROR"), CommonEnums.MessageBoxButtons.Ok, MessageBoxIconKind.Error);
                return;
            }

            if (IsRemnantToolPathMissing() && DialogHelper.ShowMessage(OwnerWindow, RemnantWithoutToolPathQuestion(),
                    CommonFunction.GetUIMessage("SAVE"), CommonEnums.MessageBoxButtons.YesNo, MessageBoxIconKind.Question) != CommonEnums.MessageBoxResult.Yes)
            {
                return;
            }

            Configuration configuration = Configuration.GetConfiguration();
            string directory = Directory.CreateDirectory(configuration.ExportDirectoryPath).FullName;
            string name = FreeExportName(directory, configuration.PdfExportSettings.FileNamePrefix, configuration.PdfExportSettings.FileCounter);
            SaveCam(new SaveCamFileCommand(CurrentAppMode)
            {
                Destination = (Path.Combine(directory, name + FileManager.GetFileExtension(format)), format),
                ProgramsWritten = ShowExportedFiles,
                ExportCurrentSheetOnly = currentSheetOnly
            });
        }

        /// <summary>
        /// The first numbered name that no file in the folder uses, alone or with a sheet suffix, so an export never replaces
        /// an earlier one.
        /// </summary>
        internal static string FreeExportName(string directory, string prefix, int counter)
        {
            string[] taken = [.. Directory.EnumerateFiles(directory).Select(Path.GetFileNameWithoutExtension).OfType<string>()];
            for (int number = counter + 1; ; number++)
            {
                string name = string.Create(CultureInfo.InvariantCulture, $"{prefix.Trim()}{number}").Trim();
                if (!taken.Any(used => used.StartsWith(name, StringComparison.OrdinalIgnoreCase) &&
                        (used.Length == name.Length || !char.IsDigit(used[name.Length]))))
                {
                    return name;
                }
            }
        }
    }
}
