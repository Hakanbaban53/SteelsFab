using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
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
using SteelsFab.Localization;
using Avalonia;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class OpenFileCommand : BaseCommand
    {
        private string? importedDxfSize;

        public enum EFileType
        {
            DXF = 1,
            ESSI
        }

        public class EssiImportEventArgs : EventArgs
        {
            [field: CompilerGenerated]
            public string? FileName
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public bool IsAllowAddPartsToPanel
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public bool IsNewSheet
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        public class OpenNestingEventArgs : EventArgs
        {
            [field: CompilerGenerated]
            public required List<string> SelectedFiles
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public int MaterialThicknessId
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<SheetStockDetails>? SelectedSSHFiles
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private readonly CommonEnums.FileExtension[]? fileExtension_0;

        private EventHandler<EssiImportEventArgs>? eventHandler_0;

        private EventHandler<OpenNestingEventArgs>? eventHandler_1;

        private List<IDrawObject>? list_0;
        [CompilerGenerated]
        private RectangleF rectangleF_0;

        private List<string> ImportFiles { get; set; } = [];

        public RectangleF BoundingRectangle
        {
            [CompilerGenerated]
            get => rectangleF_0; [CompilerGenerated]
            set => rectangleF_0 = value;
        }

        [field: CompilerGenerated]
        public EFileType SupportedFileTypes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int MaterialThicknessId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public event EventHandler<EssiImportEventArgs> EssiImported
        {
            add
            {
                EventHandler<EssiImportEventArgs>? eventHandler = eventHandler_0;
                EventHandler<EssiImportEventArgs>? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<EssiImportEventArgs> value2 = (EventHandler<EssiImportEventArgs>)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler<EssiImportEventArgs>? eventHandler = eventHandler_0;
                EventHandler<EssiImportEventArgs>? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<EssiImportEventArgs>? value2 = (EventHandler<EssiImportEventArgs>?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        public event EventHandler<OpenNestingEventArgs> OpenNesting
        {
            add
            {
                EventHandler<OpenNestingEventArgs>? eventHandler = eventHandler_1;
                EventHandler<OpenNestingEventArgs>? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<OpenNestingEventArgs> value2 = (EventHandler<OpenNestingEventArgs>)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler<OpenNestingEventArgs>? eventHandler = eventHandler_1;
                EventHandler<OpenNestingEventArgs>? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<OpenNestingEventArgs>? value2 = (EventHandler<OpenNestingEventArgs>?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        public OpenFileCommand()
        {
            SupportedFileTypes = EFileType.DXF;
        }

        public OpenFileCommand(CommonEnums.FileExtension[] fileExtension1)
            : this()
        {
            fileExtension_0 = fileExtension1;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            if (CurrentCanvas is CadCanvas)
            {
                SupportedFileTypes = EFileType.DXF | EFileType.ESSI;
                CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFStart;
                _ = ExecuteCadAsync();
                return;
            }
            if (CurrentCanvas is CamCanvas)
            {
                SupportedFileTypes = EFileType.ESSI;
                Method7();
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
                        Method5();
                        CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFEnd;
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFMove;
                        CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint)
                        {
                            EndPoint = MousePoint + new UnitPoint(BoundingRectangle.Width, BoundingRectangle.Height)
                        };
                        CurrentCanvas.DoInvalidate();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseUp:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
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
                if (await PrepareCadImportAsync(FileManager.SelectFile(fileExtension_0 ?? CadFileTypes())).ConfigureAwait(true))
                {
                    return;
                }
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or FormatException)
            {
                if (CurrentCanvas.CurrentCommand == this)
                {
                    await CurrentCanvas.ShowCommandMessage(error.Message, CommonFunction.GetUIMessage("DXF_FILE_IMPORT"),
                        CommonEnums.MessageBoxIcon.Error).ConfigureAwait(true);
                }
            }
            if (CurrentCanvas.CurrentCommand == this)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
        }

        internal async Task<bool> PrepareCadImportAsync(string? file)
        {
            if (!Dispatcher.UIThread.CheckAccess())
            {
                return await Dispatcher.UIThread.InvokeAsync(() => PrepareCadImportAsync(file)).ConfigureAwait(true);
            }

            if (file == null || CurrentCanvas.CancellationToken.CanBeCanceled || CurrentCanvas.DirectXCanvas?.ProgressOverlay.IsBusy == true)
            {
                return false;
            }

            IModel model = CurrentCanvas.DataModel;
            IUndoRedoBase? undo = model.UndoRedoBuffer.GetLastUndoCommand();
            IUndoRedoBase? redo = model.UndoRedoBuffer.GetLastRedoCommand();
            string originalPath = CurrentCanvas.FileName;
            ICommand command = CurrentCanvas.CurrentCommand;
            List<IDrawObject>? drawing = null;
            RectangleF bounds;
            string? drawingSize = null;
            if (ImageFileHelper.Smethod1(file))
            {
                Size size = ImageFileHelper.GetCadImageSize(file);
                bounds = new RectangleF(0.0, 0.0, size.Width, size.Height);
            }
            else
            {
                IDrawingFileFormat importer = DrawingFileFormats.Smethod_0(file);
                DXFImportExportExtended? dxf = importer as DXFImportExportExtended;
                try
                {
                    drawing = dxf != null
                        ? await OpenDxfForPlacementAsync(file, dxf).ConfigureAwait(true)
                        : await Task.Run(() => importer.Open(file)).ConfigureAwait(true);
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
            SupportedFileTypes = EFileType.DXF | EFileType.ESSI;
            CaptureSnapPoint = true;
            CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFMove;
            CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            ShowImportedDxfSize();
            return true;
        }

        private async Task<List<IDrawObject>> OpenDxfForPlacementAsync(string path, DXFImportExportExtended importer)
        {
            using CancellationTokenSource cancellation = new();
            BusyIndicatorManager? progress = CurrentCanvas.DirectXCanvas?.ProgressOverlay;
            void cancel(object? _1, EventArgs _2)
            {
                cancellation.Cancel();
            }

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
                    }).GetAwaiter().GetResult()), cancellation.Token).ConfigureAwait(true);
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

        internal static CommonEnums.FileExtension[] CadFileTypes()
        {
            return [CommonEnums.FileExtension.DXF, CommonEnums.FileExtension.IMAGE, .. GCodeProgram.FileTypes];
        }

        internal static DrawingUnits? ResolveMissingDxfUnits(Window? owner, RectangleF bounds, DrawingUnits target)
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
            string text = string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("DxfImport.MissingUnits"),
                bounds.Width * millimeters, bounds.Height * millimeters, bounds.Width * inches, bounds.Height * inches,
                UnitSymbol(target));
            DialogMessage message = new(text, CommonEnums.MessageBoxButtons.YesNoCancel, CommonEnums.MessageBoxIcon.Question);
            message.SetChoiceLabels("mm", "in");
            return message;
        }

        internal static DrawingUnits? DxfUnitsFromChoice(CommonEnums.MessageBoxResult choice)
        {
            return choice switch
            {
                CommonEnums.MessageBoxResult.Yes => DrawingUnits.Millimeters,
                CommonEnums.MessageBoxResult.No => DrawingUnits.Inches,
                CommonEnums.MessageBoxResult.None => null,
                CommonEnums.MessageBoxResult.Ok => null,
                CommonEnums.MessageBoxResult.Cancel => null,
                _ => null
            };
        }

        internal static string DescribeDxfSize(RectangleF bounds, DrawingUnits projectUnits)
        {
            return string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("DxfImport.DrawingSize"),
                bounds.Width, bounds.Height, UnitSymbol(projectUnits));
        }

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

        private static string UnitSymbol(DrawingUnits unit)
        {
            return unit == DrawingUnits.Inches ? "in" : "mm";
        }

        private void Method5()
        {
            if (CurrentCanvas is not CadCanvas canvas)
            {
                return;
            }
            string? text = ImportFiles.FirstOrDefault();
            if (!File.Exists(text))
            {
                return;
            }
            if (ImageFileHelper.Smethod1(text))
            {
                canvas.AddCadImage(text,
                    new RectangleF(MousePoint.X, MousePoint.Y, BoundingRectangle.Width, BoundingRectangle.Height));
            }
            else
            {
                List<IDrawObject>? list = list_0;
                if (!list.IsNullOrEmpty())
                {
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
                    UnitPoint unitPoint_0 = default;
                    ref UnitPoint reference = ref unitPoint_0;
                    reference = new UnitPoint(MousePoint.XWhole - boundingRectangle.X, MousePoint.YWhole - boundingRectangle.Y);
                    List<IDrawObject> list2 = [.. list.Where(idrawObject_0 => idrawObject_0.ObjectType != CommonEnums.EShape.Dimension)];
                    List<IDrawObject> list3 = [.. list.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Dimension)];
                    list2.ForEach(idrawObject_0 =>
                    {
                        idrawObject_0.Move(unitPoint_0);
                    });
                    list3.ForEach(idrawObject_0 =>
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
                    foreach (CompositeDimensionTool item in list3.Cast<CompositeDimensionTool>())
                    {
                        item.UpdateDimensionPropertiesForOpenedDXF(list2);
                    }
                }
            }
            MostRecentlyUsedList.AddToRecentCategory(text);
            CurrentCanvas.IsDirty = true;
            CurrentCanvas.SelectionRectangle?.Reset();
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DoInvalidate();
            list_0 = null;
        }

        private void Method7()
        {
            ImportFiles = [];
            CommonEnums.FileExtension[] types = fileExtension_0 ?? [CommonEnums.FileExtension.ESSI];
            if (!types.Contains(CommonEnums.FileExtension.CCA))
            {
                string? file = FileManager.SelectFile(types);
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
                        Method8();
                    }
                    else
                    {
                        _ = Method9();
                    }
                }
                return;
            }

            using OpenFileDialogWithPreview openFileDialogWithPreview = new(CurrentCanvas as CamCanvas, types);
            _ = openFileDialogWithPreview.OpenForSelection();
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
                        Method8();
                        break;
                    case ".MPG":
                        _ = Method9();
                        break;
                    case ".CCA":
                    case ".NEST":
                        Method10(openFileDialogWithPreview.SelectedSSHFilesStockInfo);
                        break;
                    default:
                        break;
                }
            }
        }

        private void Method8()
        {
            DXFImportExportExtended dXFImportExportExtended = new();
            IReadOnlyList<CAMShapeTool> list = dXFImportExportExtended.OpenCamShapes(ImportFiles.First());
            if (list.Count == 0)
            {
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list[i];
                cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
                string fileName = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueTmpStandardPartFileName());
                _ = new CCAImportExport().Save([cAMShapeTool], fileName);
            }
            CurrentCanvas.DataModel.DeleteAllObject();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, [.. list.OfType<IDrawObject>()]);
            CurrentCanvas.DoInvalidate();
        }

        internal bool OpenCamEssi(string path)
        {
            ImportFiles = [path];
            return Method9();
        }

        private bool Method9()
        {
            string text = ImportFiles.First();
            if (CurrentCanvas is not CamCanvas wpfcamCanvas_)
            {
                return false;
            }

            bool isNewSheet = false;
            if (wpfcamCanvas_.DataModel.DrawingObjects.Count > 0)
            {
                _ = SheetHelper.SaveSheet(wpfcamCanvas_);
                isNewSheet = true;
            }
            bool isAllowAddPartsToPanel = false;
            if (!ESSIImportExport.Open(text, ref wpfcamCanvas_, ref isAllowAddPartsToPanel))
            {
                wpfcamCanvas_.DoInvalidate();
                return false;
            }
            else
            {
                eventHandler_0?.Invoke(this, new EssiImportEventArgs
                {
                    FileName = text,
                    IsAllowAddPartsToPanel = isAllowAddPartsToPanel,
                    IsNewSheet = isNewSheet
                });
            }
            return true;
        }

        private void Method10(List<SheetStockDetails>? list_2)
        {
            eventHandler_1?.Invoke(this, new OpenNestingEventArgs
            {
                SelectedFiles = ImportFiles,
                MaterialThicknessId = MaterialThicknessId,
                SelectedSSHFiles = list_2
            });
        }

    }
}
