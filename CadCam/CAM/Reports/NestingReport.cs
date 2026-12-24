using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.Reports
{
    internal class NestingReport
    {
        public IReadOnlyList<NestingReportHeader> Headers { get; init; } = [];

        public IReadOnlyList<NestingReportSheet> Content { get; init; } = [];

        internal void DeletePreviewFiles(bool includeSheetImage)
        {
            foreach (NestingReportSheet sheet in Content)
            {
                if (includeSheetImage)
                {
                    Utils.DeleteFiles([sheet.Nesting]);
                }
                Utils.DeleteFiles(sheet.ShapesImgFilePaths);
                Utils.DeleteFiles(sheet.BarcodeImgFilePaths);
                sheet.BarcodeImgFilePaths.Clear();
            }
        }
    }
}
