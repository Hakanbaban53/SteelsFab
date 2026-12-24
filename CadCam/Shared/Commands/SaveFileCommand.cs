using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Shared.Commands
{
    [Obsolete]
    internal class SaveFileCommand(CommonEnums.EApplicationMode eApplicationMode2, string string1, bool bool4 = true) : BaseCommand
    {
        private readonly CommonEnums.EApplicationMode eApplicationMode_0 = eApplicationMode2;

        private string string_0 = string1;

        private readonly bool bool_3 = bool4;

        [field: CompilerGenerated]
        public CommonEnums.EApplicationMode ApplicationMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = eApplicationMode2;

        public override void Execute()
        {
            if (CanExecute())
            {
                switch (eApplicationMode_0)
                {
                    case CommonEnums.EApplicationMode.CAD:
                        Method0();
                        break;
                    case CommonEnums.EApplicationMode.CAM:
                    case CommonEnums.EApplicationMode.PipeCam:
                        Method2();
                        break;
                    case CommonEnums.EApplicationMode.PipeCad:
                        break;
                    default:
                        break;
                }
            }
        }

        private void Method0()
        {
            CadCanvas wPFCadCanvas = (CadCanvas)CurrentCanvas;
            string text = Path.GetExtension(wPFCadCanvas.FileName).ToUpperInvariant();
            if (text == ".DXF")
            {
                Method_1(wPFCadCanvas, CommonEnums.FileExtension.DXF, bool_4: false);
            }
            else if (text == ".CCA")
            {
                Method_1(wPFCadCanvas, CommonEnums.FileExtension.CCA, bool_4: false);
            }
            else
            {
                Method_1(wPFCadCanvas, CommonEnums.FileExtension.DXF, bool_4: true);
            }
        }

        private void Method_1(CadCanvas wpfcadCanvas_0, CommonEnums.FileExtension fileExtension_0, bool bool_4)
        {
            if (bool_3 && fileExtension_0 == CommonEnums.FileExtension.DXF)
            {
                string? selectedFile = FileManager.SelectSaveFile(Path.GetDirectoryName(string_0),
                    Path.GetFileNameWithoutExtension(string_0), fileExtension_0);
                if (selectedFile == null)
                {
                    return;
                }
                string_0 = selectedFile;
            }
            else if (bool_3)
            {
                SaveFileDialogWithPreview saveFileDialogWithPreview = new(ApplicationMode, fileExtension_0)
                {
                    InitialDirectory = Path.GetDirectoryName(string_0),
                    FileName = Path.GetFileNameWithoutExtension(string_0)
                };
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
                    List<IDrawObject> list = [.. wpfcadCanvas_0.DataModel.SelectedObjects];
                    if (list.Count == 0)
                    {
                        wpfcadCanvas_0.DataModel.Save(string_0);
                    }
                    else
                    {
                        IReadOnlyList<IDrawObject> associatedDimensions = CommonDimensionHelper.GetAssociatedDimensions(wpfcadCanvas_0);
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
            catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
            {
                ExceptionHelper.LogError(ex);
                _ = Common.ShowMessage(ex.Message, "DXF_FILE_EXPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        private void Method2()
        {
        }
    }
}
