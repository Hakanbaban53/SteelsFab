using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using netDxf.Units;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.Localization;
using SteelsCAM.CadCam.UndoRedo;
using Avalonia;
using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam.Command
{
    public class OpenFileCommand : BaseCommand
    {
        private string importedDxfSize;

        public enum eFileType
        {
            DXF = 1,
            ESSI
        }

        public class EssiImportEventArgs : EventArgs
        {
            [CompilerGenerated]
            private string string_0;

            [CompilerGenerated]
            private bool bool_0;

            [CompilerGenerated]
            private bool bool_1;

            public string FileName
            {
                [CompilerGenerated]
                get
                {
                    return string_0;
                }
                [CompilerGenerated]
                set
                {
                    string_0 = value;
                }
            }

            public bool IsAllowAddPartsToPanel
            {
                [CompilerGenerated]
                get
                {
                    return bool_0;
                }
                [CompilerGenerated]
                set
                {
                    bool_0 = value;
                }
            }

            public bool IsNewSheet
            {
                [CompilerGenerated]
                get
                {
                    return bool_1;
                }
                [CompilerGenerated]
                set
                {
                    bool_1 = value;
                }
            }
        }

        public class OpenNestingEventArgs : EventArgs
        {
            [CompilerGenerated]
            private List<string> list_0;

            [CompilerGenerated]
            private int int_0;

            [CompilerGenerated]
            private List<SheetStockDetails> list_1;

            public List<string> SelectedFiles
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public int MaterialThicknessId
            {
                [CompilerGenerated]
                get
                {
                    return int_0;
                }
                [CompilerGenerated]
                set
                {
                    int_0 = value;
                }
            }

            public List<SheetStockDetails> SelectedSSHFiles
            {
                [CompilerGenerated]
                get
                {
                    return list_1;
                }
                [CompilerGenerated]
                set
                {
                    list_1 = value;
                }
            }
        }

        private CommonEnums.FileExtension[] fileExtension_0;

        private EventHandler<EssiImportEventArgs> eventHandler_0;

        private EventHandler<OpenNestingEventArgs> eventHandler_1;

        private List<IDrawObject> list_0;

        [CompilerGenerated]
        private List<string> list_1;

        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [CompilerGenerated]
        private eFileType eFileType_0;

        [CompilerGenerated]
        private int int_0;

        public List<string> ImportFiles
        {
            [CompilerGenerated]
            get
            {
                return list_1;
            }
            [CompilerGenerated]
            set
            {
                list_1 = value;
            }
        }

        public RectangleF BoundingRectangle
        {
            [CompilerGenerated]
            get
            {
                return rectangleF_0;
            }
            [CompilerGenerated]
            set
            {
                rectangleF_0 = value;
            }
        }

        public eFileType SupportedFileTypes
        {
            [CompilerGenerated]
            get
            {
                return eFileType_0;
            }
            [CompilerGenerated]
            set
            {
                eFileType_0 = value;
            }
        }

        public int MaterialThicknessId
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public event EventHandler<EssiImportEventArgs> EssiImported
        {
            add
            {
                EventHandler<EssiImportEventArgs> eventHandler = eventHandler_0;
                EventHandler<EssiImportEventArgs> eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<EssiImportEventArgs> value2 = (EventHandler<EssiImportEventArgs>)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler<EssiImportEventArgs> eventHandler = eventHandler_0;
                EventHandler<EssiImportEventArgs> eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<EssiImportEventArgs> value2 = (EventHandler<EssiImportEventArgs>)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
        }

        public event EventHandler<OpenNestingEventArgs> OpenNesting
        {
            add
            {
                EventHandler<OpenNestingEventArgs> eventHandler = eventHandler_1;
                EventHandler<OpenNestingEventArgs> eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<OpenNestingEventArgs> value2 = (EventHandler<OpenNestingEventArgs>)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler<OpenNestingEventArgs> eventHandler = eventHandler_1;
                EventHandler<OpenNestingEventArgs> eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<OpenNestingEventArgs> value2 = (EventHandler<OpenNestingEventArgs>)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
        }

        public OpenFileCommand()
        {
            SupportedFileTypes = eFileType.DXF;
        }

        public OpenFileCommand(CommonEnums.FileExtension[] fileExtension_1)
            : this()
        {
            fileExtension_0 = fileExtension_1;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            if (CurrentCanvas is CadCanvas)
            {
                SupportedFileTypes = eFileType.DXF | eFileType.ESSI;
                CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFStart;
                _ = ExecuteCadAsync();
                return;
            }
            if (CurrentCanvas is CamCanvas)
            {
                SupportedFileTypes = eFileType.ESSI;
                method_7();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CurrentCanvas is CadCanvas && CaptureSnapPoint)
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        method_5();
                        CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFEnd;
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFMove;
                        CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
                        CurrentCanvas.SelectionRectangle.EndPoint = MousePoint + new UnitPoint(BoundingRectangle.Width, BoundingRectangle.Height);
                        CurrentCanvas.DoInvalidate();
                        break;
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
                ShowImportedDxfSize();
            }
        }

        private async Task ExecuteCadAsync()
        {
            try
            {
                if (await PrepareCadImportAsync(FileManager.SelectFile(fileExtension_0 ?? CadFileTypes())))
                {
                    return;
                }
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or FormatException)
            {
                if (CurrentCanvas.CurrentCommand == this)
                {
                    await CurrentCanvas.ShowCommandMessage(error.Message, CommonFunction.GetUIMessage("DXF_FILE_IMPORT"),
                        CommonEnums.MessageBoxIcon.Error);
                }
            }
            if (CurrentCanvas.CurrentCommand == this)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
        }

        internal async Task<bool> PrepareCadImportAsync(string file)
        {
            if (file == null || CurrentCanvas.CancellationToken.CanBeCanceled || CurrentCanvas.DirectXCanvas?.ProgressOverlay.IsBusy == true)
            {
                return false;
            }

            IModel model = CurrentCanvas.DataModel;
            IUndoRedoBase undo = model.UndoRedoBuffer.GetLastUndoCommand();
            IUndoRedoBase redo = model.UndoRedoBuffer.GetLastRedoCommand();
            string originalPath = CurrentCanvas.FileName;
            ICommand command = CurrentCanvas.CurrentCommand;
            List<IDrawObject> drawing = null;
            RectangleF bounds;
            string drawingSize = null;
            if (Class1276.smethod_1(file))
            {
                Size size = Class1276.GetCadImageSize(file);
                bounds = new RectangleF(0.0, 0.0, size.Width, size.Height);
            }
            else
            {
                Interface0 importer = Class2453.smethod_0(file);
                DXFImportExportExtended dxf = importer as DXFImportExportExtended;
                try
                {
                    drawing = dxf != null
                        ? await OpenDxfForPlacementAsync(file, dxf)
                        : await Task.Run(() => importer.Open(file));
                }
                catch (OperationCanceledException)
                {
                    return false;
                }
                if (CurrentCanvas.CurrentCommand != command || CurrentCanvas.DataModel != model || CurrentCanvas.FileName != originalPath ||
                    model.UndoRedoBuffer.GetLastUndoCommand() != undo || model.UndoRedoBuffer.GetLastRedoCommand() != redo)
                {
                    return false;
                }

                if (drawing.IsNullOrEmpty())
                {
                    throw new InvalidDataException(CommonFunction.GetUIMessage("FILE_FORMAT"));
                }

                bounds = RectangleHelper.GetBoundingRectangle(drawing);
                if (dxf != null)
                {
                    drawingSize = DescribeDxfSize(bounds, dxf.ProjectDrawingUnits);
                }
            }

            ImportFiles = [file];
            list_0 = drawing;
            BoundingRectangle = bounds;
            importedDxfSize = drawingSize;
            SupportedFileTypes = eFileType.DXF | eFileType.ESSI;
            CaptureSnapPoint = true;
            CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFMove;
            CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            ShowImportedDxfSize();
            return true;
        }

        private async Task<List<IDrawObject>> OpenDxfForPlacementAsync(string path, DXFImportExportExtended importer)
        {
            using CancellationTokenSource cancellation = new();
            BusyIndicatorManager progress = CurrentCanvas.DirectXCanvas?.ProgressOverlay;
            EventHandler cancel = (_, _) => cancellation.Cancel();
            try
            {
                CurrentCanvas.CancellationToken = cancellation.Token;
                if (progress != null)
                {
                    progress.SetTitle(CommonFunction.GetUIMessage("DXF_FILE_IMPORT"));
                    progress.SetMessage(Path.GetFileName(path));
                    progress.OnCancel += cancel;
                    progress.IsIndeterminate = true;
                    progress.IsBusy = true;
                }
                importer.CancellationToken_0 = cancellation.Token;
                List<IDrawObject> drawing = await Task.Run(() => importer.Open(path, reportInvalidFormat: true,
                    (bounds, target) => Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        if (cancellation.IsCancellationRequested)
                        {
                            return null;
                        }

                        DrawingUnits? choice = ResolveMissingDxfUnits(GetParentWindow(), bounds, target);
                        if (!choice.HasValue)
                        {
                            cancellation.Cancel();
                        }

                        return choice;
                    }).GetAwaiter().GetResult()), cancellation.Token);
                cancellation.Token.ThrowIfCancellationRequested();
                return drawing;
            }
            finally
            {
                CurrentCanvas.CancellationToken = default;
                if (progress != null)
                {
                    progress.OnCancel -= cancel;
                    progress.IsBusy = false;
                    progress.IsIndeterminate = false;
                }
            }
        }

        internal static CommonEnums.FileExtension[] CadFileTypes() =>
            [CommonEnums.FileExtension.DXF, CommonEnums.FileExtension.IMAGE, .. GCodeProgram.FileTypes];


        internal static DrawingUnits? ResolveMissingDxfUnits(Window owner, RectangleF bounds, DrawingUnits target)
        {
            if (owner == null)
            {
                return target;
            }

            DialogMessage message = CreateDxfUnitsMessage(bounds, target);
            FrmMessageBoxExtended dialog = new(message, LocalizedText.Get("Properties.UNITS"));
            DialogHelper.ApplyDialogResources(dialog);
            DialogHelper.ShowAvaloniaDialog(owner, dialog);
            return DxfUnitsFromChoice(dialog.Outcome);
        }

        internal static DialogMessage CreateDxfUnitsMessage(RectangleF bounds, DrawingUnits target)
        {
            double millimeters = UnitHelper.ConversionFactor(DrawingUnits.Millimeters, target);
            double inches = UnitHelper.ConversionFactor(DrawingUnits.Inches, target);
            string text = string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("DxfImport.MissingUnits"),
                bounds.Width * millimeters, bounds.Height * millimeters, bounds.Width * inches, bounds.Height * inches,
                UnitSymbol(target));
            DialogMessage message = new(text, CommonEnums.MessageBoxButtons.YesNoCancel, CommonEnums.MessageBoxIcon.Question);
            message.SetChoiceLabels("mm", "in");
            return message;
        }

        internal static DrawingUnits? DxfUnitsFromChoice(CommonEnums.MessageBoxResult choice) => choice switch
        {
            CommonEnums.MessageBoxResult.Yes => DrawingUnits.Millimeters,
            CommonEnums.MessageBoxResult.No => DrawingUnits.Inches,
            _ => null
        };

        internal static string DescribeDxfSize(RectangleF bounds, DrawingUnits projectUnits) =>
            string.Format(CultureInfo.CurrentCulture, LocalizedText.Get("DxfImport.DrawingSize"),
                bounds.Width, bounds.Height, UnitSymbol(projectUnits));

        private void ShowImportedDxfSize()
        {
            if (importedDxfSize == null)
            {
                return;
            }

            string message = CurrentOperationStatus == CommandEnums.CommandStatus.ImportDXFMove
                ? CurrentCanvas.GetUIMessage("Select_Location_To_Import_DXF") + " · " + importedDxfSize
                : importedDxfSize;
            CurrentCanvas.SetStatusBarMessage(message);
        }

        private static string UnitSymbol(DrawingUnits unit) => unit == DrawingUnits.Inches ? "in" : "mm";

        private void method_5()
        {
            if (CurrentCanvas is CamCanvas)
            {
                return;
            }
            string text = ImportFiles.FirstOrDefault();
            if (!File.Exists(text))
            {
                return;
            }
            if (Class1276.smethod_1(text))
            {
                (CurrentCanvas as CadCanvas).AddCadImage(text,
                    new RectangleF(MousePoint.X, MousePoint.Y, BoundingRectangle.Width, BoundingRectangle.Height));
            }
            else
            {
                List<IDrawObject> list = list_0;
                if (!list.IsNullOrEmpty())
                {
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
                    UnitPoint unitPoint_0 = default;
                    ref UnitPoint reference = ref unitPoint_0;
                    reference = new UnitPoint(MousePoint.XWhole - boundingRectangle.X, MousePoint.YWhole - boundingRectangle.Y);
                    List<IDrawObject> list2 = list.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList();
                    List<IDrawObject> list3 = list.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Dimension).ToList();
                    list2.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(unitPoint_0);
                    });
                    list3.ForEach((IDrawObject idrawObject_0) =>
                    {
                        idrawObject_0.Move(unitPoint_0);
                    });
                    if (!list2.IsNullOrEmpty())
                    {
                        CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list2);
                    }
                    if (!list3.IsNullOrEmpty())
                    {
                        CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.DimensionLayer, list3);
                    }
                    foreach (CompositeDimensionTool item in list3)
                    {
                        item.UpdateDimensionPropertiesForOpenedDXF(list2);
                    }
                }
            }
            MostRecentlyUsedList.AddToRecentCategory(text);
            CurrentCanvas.IsDirty = true;
            if (CurrentCanvas.SelectionRectangle != null)
            {
                CurrentCanvas.SelectionRectangle.Reset();
            }
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DoInvalidate();
            list_0 = null;
        }

        private void method_7()
        {
            ImportFiles = new List<string>();
            CommonEnums.FileExtension[] types = fileExtension_0 ?? new[] { CommonEnums.FileExtension.ESSI };
            if (!types.Contains(CommonEnums.FileExtension.CCA))
            {
                string file = FileManager.SelectFile(types);
                if (file == null)
                {
                    return;
                }
                ImportFiles.Add(file);
                MostRecentlyUsedList.AddToRecentCategory(file);
                using (new OverrideCursor(CurrentCanvas))
                {
                    if (Path.GetExtension(file).Equals(".DXF", StringComparison.OrdinalIgnoreCase))
                    {
                        method_8();
                    }
                    else
                    {
                        method_9();
                    }
                }
                return;
            }

            using OpenFileDialogWithPreview openFileDialogWithPreview = new(CurrentCanvas as CamCanvas, types);
            openFileDialogWithPreview.OpenForSelection();
            if (openFileDialogWithPreview.SelectedFiles.Count == 0)
            {
                return;
            }
            using (new OverrideCursor(CurrentCanvas))
            {
                MaterialThicknessId = openFileDialogWithPreview.MaterialThicknessId;
                ImportFiles.AddRange(openFileDialogWithPreview.SelectedFiles);
                if (openFileDialogWithPreview.SelectedFiles.Count == 1)
                {
                    MostRecentlyUsedList.AddToRecentCategory(openFileDialogWithPreview.SelectedFiles[0]);
                }
                switch (Path.GetExtension(openFileDialogWithPreview.SelectedFiles[0]).ToUpperInvariant())
                {
                    case ".DXF":
                        method_8();
                        break;
                    case ".MPG":
                        method_9();
                        break;
                    case ".CCA":
                    case ".NEST":
                        method_10(openFileDialogWithPreview.SelectedSSHFilesStockInfo);
                        break;
                }
            }
        }

        private void method_8()
        {
            DXFImportExportExtended dXFImportExportExtended = new();
            List<CAMShapeTool> list = dXFImportExportExtended.OpenCamShapes(ImportFiles.First());
            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list[i];
                cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
                string fileName = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueTmpStandardPartFileName());
                new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, fileName);
            }
            CurrentCanvas.DataModel.DeleteAllObject();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list.OfType<IDrawObject>().ToList());
            CurrentCanvas.DoInvalidate();
        }

        internal bool OpenCamEssi(string path)
        {
            ImportFiles = [path];
            return method_9();
        }

        private bool method_9()
        {
            string text = ImportFiles.First();
            CamCanvas wpfcamCanvas_ = CurrentCanvas as CamCanvas;
            bool isNewSheet = false;
            if (CurrentCanvas.DataModel.DrawingObjects.Count > 0)
            {
                SheetHelper.SaveSheet(wpfcamCanvas_);
                isNewSheet = true;
            }
            bool isAllowAddPartsToPanel = false;
            if (!new ESSIImportExport().Open(text, ref wpfcamCanvas_, ref isAllowAddPartsToPanel))
            {
                wpfcamCanvas_.DoInvalidate();
                return false;
            }
            else if (eventHandler_0 != null)
            {
                eventHandler_0(this, new EssiImportEventArgs
                {
                    FileName = text,
                    IsAllowAddPartsToPanel = isAllowAddPartsToPanel,
                    IsNewSheet = isNewSheet
                });
            }
            return true;
        }

        private void method_10(List<SheetStockDetails> list_2)
        {
            if (eventHandler_1 != null)
            {
                eventHandler_1(this, new OpenNestingEventArgs
                {
                    SelectedFiles = ImportFiles,
                    MaterialThicknessId = MaterialThicknessId,
                    SelectedSSHFiles = list_2
                });
            }
        }

    }
}
