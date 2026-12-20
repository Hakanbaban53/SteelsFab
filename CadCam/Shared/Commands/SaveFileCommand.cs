using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    [Obsolete]
    public class SaveFileCommand : BaseCommand
    {
        private CommonEnums.eApplicationMode eApplicationMode_0;

        private string string_0;

        private bool bool_3;

        [CompilerGenerated]
        private CommonEnums.eApplicationMode eApplicationMode_1;

        public CommonEnums.eApplicationMode ApplicationMode
        {
            [CompilerGenerated]
            get
            {
                return eApplicationMode_1;
            }
            [CompilerGenerated]
            set
            {
                eApplicationMode_1 = value;
            }
        }

        public SaveFileCommand(CommonEnums.eApplicationMode eApplicationMode_2, string string_1, bool bool_4 = true)
        {
            ApplicationMode = eApplicationMode_2;
            eApplicationMode_0 = eApplicationMode_2;
            string_0 = string_1;
            bool_3 = bool_4;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                switch (eApplicationMode_0)
                {
                    case CommonEnums.eApplicationMode.CAD:
                        method_0();
                        break;
                    case CommonEnums.eApplicationMode.CAM:
                    case CommonEnums.eApplicationMode.PipeCam:
                        method_2();
                        break;
                    case CommonEnums.eApplicationMode.PipeCad:
                        break;
                }
            }
        }

        private void method_0()
        {
            CadCanvas wPFCadCanvas = CurrentCanvas as CadCanvas;
            string text = Path.GetExtension(wPFCadCanvas.FileName).ToUpperInvariant();
            if (text == ".DXF")
            {
                method_1(wPFCadCanvas, CommonEnums.FileExtension.DXF, bool_4: false);
            }
            else if (text == ".CCA")
            {
                method_1(wPFCadCanvas, CommonEnums.FileExtension.CCA, bool_4: false);
            }
            else
            {
                method_1(wPFCadCanvas, CommonEnums.FileExtension.DXF, bool_4: true);
            }
        }

        private void method_1(CadCanvas wpfcadCanvas_0, CommonEnums.FileExtension fileExtension_0, bool bool_4)
        {
            if (bool_3 && fileExtension_0 == CommonEnums.FileExtension.DXF)
            {
                string selectedFile = FileManager.SelectSaveFile(Path.GetDirectoryName(string_0),
                    Path.GetFileNameWithoutExtension(string_0), fileExtension_0);
                if (selectedFile == null)
                {
                    return;
                }
                string_0 = selectedFile;
            }
            else if (bool_3)
            {
                SaveFileDialogWithPreview saveFileDialogWithPreview = new(ApplicationMode, fileExtension_0);
                saveFileDialogWithPreview.InitialDirectory = Path.GetDirectoryName(string_0);
                saveFileDialogWithPreview.FileName = Path.GetFileNameWithoutExtension(string_0);
                using SaveFileDialogWithPreview saveFileDialogWithPreview2 = saveFileDialogWithPreview;
                if (!saveFileDialogWithPreview2.ShowForSave())
                {
                    return;
                }
                string_0 = saveFileDialogWithPreview2.GetFilePath();
            }
            try
            {
                if (bool_4)
                {
                    List<IDrawObject> list = wpfcadCanvas_0.DataModel.SelectedObjects.ToList();
                    if (list.Count == 0)
                    {
                        wpfcadCanvas_0.DataModel.Save(string_0);
                    }
                    else
                    {
                        List<IDrawObject> associatedDimensions = CommonDimensionHelper.GetAssociatedDimensions(wpfcadCanvas_0);
                        list.AddRange(associatedDimensions);
                        wpfcadCanvas_0.DataModel.Save(string_0, list);
                    }
                }
                else
                {
                    wpfcadCanvas_0.DataModel.Save(string_0);
                }
                wpfcadCanvas_0.FileName = string_0;
            }
            catch (Exception ex)
            {
                ExceptionHelper.LogError(ex);
                Common.ShowMessage(ex.Message, "DXF_FILE_EXPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        private void method_2()
        {
        }
    }
}
