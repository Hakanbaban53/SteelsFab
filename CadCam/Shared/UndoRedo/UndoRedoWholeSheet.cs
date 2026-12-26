using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.Shared.Core;
using System.IO;
using SteelsFab.CadCam.CAM.Sheets;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoWholeSheet(string oldSheetInfoPath) : IUndoRedoBase
    {
        [ProtoMember(1)]
        [LegacyName("_OldSheetInfoPath")]
        public string OldSheetInfoPath { get; private set; } = oldSheetInfoPath;

        public bool DoUndo(ICanvas canvas)
        {
            return canvas is CamCanvas camCanvas && RestoreSheet(camCanvas, undo: true);
        }

        public bool DoRedo(ICanvas canvas)
        {
            return canvas is CamCanvas camCanvas && RestoreSheet(camCanvas, undo: false);
        }

        private bool RestoreSheet(CamCanvas canvas, bool undo)
        {
            if (!string.IsNullOrEmpty(OldSheetInfoPath))
            {
                using (new OverrideCursor(canvas))
                {
                    SheetInfo? sheetInfo = SheetHelper.LoadSheet(OldSheetInfoPath);
                    if (sheetInfo == null)
                    {
                        return false;
                    }
                    string currentSheetName = canvas.CurrentSheetName;
                    string fileName = SheetHelper.GetFileName();
                    _ = SheetHelper.SaveSheet(canvas, fileName);
                    SheetHelper.LoadCanvasFromSheetInfo(sheetInfo, canvas, keepView: true);
                    ManualNesting.SetSheetRectange(canvas);
                    OldSheetInfoPath = string.Empty;
                    canvas.DataModel.UndoRedoBuffer.EnableCapture();
                    if (undo)
                    {
                        canvas.DataModel.UndoRedoBuffer.AddRedoCommand(new UndoRedoWholeSheet(fileName));
                    }
                    else
                    {
                        canvas.DataModel.UndoRedoBuffer.AddUndoCommand(new UndoRedoWholeSheet(fileName));
                    }
                    if (canvas.SelectedPanel is { } selectedPanel)
                    {
                        selectedPanel.UpdateSheetSize(sheetInfo.SheetSize);
                        selectedPanel.SetDynamicSheetImage();
                    }
                    File.Delete(currentSheetName);
                }
                return true;
            }
            return false;
        }
    }
}
