using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SteelsFab.CadCam.CAM.Sheets;

namespace SteelsFab.CadCam.Shared.ImportExport
{
    internal static class NativeDrawingFile
    {
        internal static List<IDrawObject> Read(Stream stream, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            List<IDrawObject> result = DrawingJson.Deserialize<List<IDrawObject>>(stream)
                ?? throw new InvalidDataException(Localization.LocalizedText.GetRequired("Drawing.UnsupportedNativeFormat"));
            token.ThrowIfCancellationRequested();
            return result;
        }

        internal static SheetInfo ReadSheet(Stream stream, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            SheetInfo result = ValidateSheet(DrawingJson.Deserialize<SheetInfo>(stream));
            token.ThrowIfCancellationRequested();
            return result;
        }

        internal static SheetInfo ValidateSheet(SheetInfo? sheet)
        {
            return sheet == null || !float.IsFinite(sheet.SheetSize.Width)
                || !float.IsFinite(sheet.SheetSize.Height) || sheet.SheetSize.Width <= 0 || sheet.SheetSize.Height <= 0
                || !double.IsFinite(sheet.OriginPoint.X) || !double.IsFinite(sheet.OriginPoint.Y)
                ? throw new InvalidDataException(Localization.LocalizedText.GetRequired("Drawing.UnsupportedNativeFormat"))
                : sheet;
        }

        internal static void Save(string path, List<IDrawObject> shapes)
        {
            DxfExportCompatibility.SaveFile(path, output => DrawingJson.Serialize(output, shapes));
        }

        internal static void SaveSheet(string path, SheetInfo sheet)
        {
            DxfExportCompatibility.SaveFile(path, output => DrawingJson.SerializeCompressed(output, sheet));
        }
    }
}
