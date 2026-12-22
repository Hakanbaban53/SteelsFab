using System;
using System.IO;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoWholeSheet(string string0) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private string _OldSheetInfoPath { get; set; } = string0;

        public string OldSheetInfoPath => _OldSheetInfoPath;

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
            if (!string.IsNullOrEmpty(_OldSheetInfoPath))
            {
                using (new OverrideCursor(canvas))
                {
                    SheetInfo? sheetInfo = SheetHelper.LoadSheet(_OldSheetInfoPath);
                    if (sheetInfo == null)
                    {
                        return false;
                    }
                    string currentSheetName = canvas.CurrentSheetName;
                    string fileName = SheetHelper.GetFileName();
                    _ = SheetHelper.SaveSheet(canvas, fileName);
                    SheetHelper.LoadCanvasFromSheetInfo(sheetInfo, canvas, bool0: true);
                    ManualNesting.SetSheetRectange(canvas);
                    _OldSheetInfoPath = string.Empty;
                    canvas.DataModel.UndoRedoBuffer.EnableCapture();
                    if (undo)
                    {
                        canvas.DataModel.UndoRedoBuffer.AddRedoCommand(new UndoRedoWholeSheet(fileName));
                    }
                    else
                    {
                        canvas.DataModel.UndoRedoBuffer.AddUndoCommand(new UndoRedoWholeSheet(fileName));
                    }
                    if (canvas.SelectedPanel != null)
                    {
                        canvas.SelectedPanel.UpdateSheetSize(sheetInfo.SheetSize);
                        canvas.SelectedPanel.SetDynamicSheetImage();
                    }
                    File.Delete(currentSheetName);
                }
                return true;
            }
            return false;
        }
    }
}
