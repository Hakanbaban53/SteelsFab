using System;
using System.IO;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoWholeSheet : IUndoRedoBase
    {
        [ProtoMember(1)]
        private string _OldSheetInfoPath { get; set; }

        public string OldSheetInfoPath => _OldSheetInfoPath;

        public UndoRedoWholeSheet(string string_0)
        {
            _OldSheetInfoPath = string_0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (!method_0(canvas))
            {
                return false;
            }
            return method_1(canvas as CamCanvas);
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (!method_0(canvas))
            {
                return false;
            }
            return method_2(canvas as CamCanvas);
        }

        private bool method_0(ICanvas icanvas_0)
        {
            if (icanvas_0 == null)
            {
                return false;
            }
            if (!(icanvas_0 is CamCanvas))
            {
                return false;
            }
            return true;
        }

        private bool method_1(CamCanvas wpfcamCanvas_0)
        {
            return method_3(bool_0: true, wpfcamCanvas_0);
        }

        private bool method_2(CamCanvas wpfcamCanvas_0)
        {
            return method_3(bool_0: false, wpfcamCanvas_0);
        }

        private bool method_3(bool bool_0, CamCanvas wpfcamCanvas_0)
        {
            if (wpfcamCanvas_0 != null && !string.IsNullOrEmpty(_OldSheetInfoPath))
            {
                using (new OverrideCursor(wpfcamCanvas_0))
                {
                    SheetInfo sheetInfo = SheetHelper.LoadSheet(_OldSheetInfoPath);
                    if (sheetInfo == null)
                    {
                        return false;
                    }
                    string currentSheetName = wpfcamCanvas_0.CurrentSheetName;
                    string fileName = SheetHelper.GetFileName();
                    SheetHelper.SaveSheet(wpfcamCanvas_0, fileName);
                    SheetHelper.LoadCanvasFromSheetInfo(sheetInfo, wpfcamCanvas_0, bool_0: true);
                    ManualNesting.SetSheetRectange(wpfcamCanvas_0);
                    _OldSheetInfoPath = string.Empty;
                    wpfcamCanvas_0.DataModel.UndoRedoBuffer.EnableCapture();
                    if (bool_0)
                    {
                        wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddRedoCommand(new UndoRedoWholeSheet(fileName));
                    }
                    else
                    {
                        wpfcamCanvas_0.DataModel.UndoRedoBuffer.AddUndoCommand(new UndoRedoWholeSheet(fileName));
                    }
                    if (wpfcamCanvas_0.SelectedPanel != null)
                    {
                        wpfcamCanvas_0.SelectedPanel.UpdateSheetSize(sheetInfo.SheetSize);
                        wpfcamCanvas_0.SelectedPanel.SetDynamicSheetImage();
                    }
                    File.Delete(currentSheetName);
                }
                return true;
            }
            return false;
        }
    }
}
