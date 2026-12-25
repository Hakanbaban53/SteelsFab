using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using NetTopologySuite.Geometries.Prepared;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.Data;
using SkiaSharp;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Canvases
{
    internal class CamCanvas : CommonCanvas
    {
        public enum PartSort
        {
            Manual,
            Name,
            Size,
            Quantity,
            RemainingQuantity
        }

        private PartSort partSort;
        private bool partSortAscending;
        private bool applyingPartSort;
        private DispatcherOperation? pendingPartSort;
        private readonly HashSet<INotifyPropertyChanged> observedParts = [];
        internal Func<PartScopeSelection, Task>? PresentPartScope { get; set; }
        internal Func<DeleteBevelInput, Task>? PresentDeleteBevelInput { get; set; }
        internal Func<BevelInputWithPreview, Task>? PresentBevelInput { get; set; }
        internal Func<LoopSettingForm, Task>? PresentLoopSettings { get; set; }
        internal Func<RemnantSavePreview, Task>? PresentRemnantSavePreview { get; set; }

        internal async Task<bool> EditLoopSettings(LoopSetting settings)
        {
            LoopSettingForm form = new(settings);
            if (PresentLoopSettings != null)
            {
                await PresentLoopSettings(form).ConfigureAwait(true);
            }
            else
            {
                DialogHelper.ShowAvaloniaDialog(GetOwnerWindow(), new FrmLoopSettingDialog(form));
            }

            return form.Accepted;
        }

        internal async Task<CommonEnums.ApplyOperationMode> SelectPartScope(CommonEnums.ApplyOperationMode initialMode,
            BevelScopePreview.Operation? bevelPreview = null, Window? owner = null)
        {
            PartScopeSelection form = new(initialMode, showLeadPreviews: bevelPreview == null);
            if (bevelPreview is { } operation)
            {
                form.SetBevelPreviews(operation);
            }

            if (PresentPartScope != null)
            {
                await PresentPartScope(form).ConfigureAwait(true);
            }
            else if ((owner ?? GetOwnerWindow()) is { IsVisible: true } visibleOwner)
            {
                FrmPartsSelectionDialog dialog = new(form);
                DialogHelper.FitToWorkingArea(visibleOwner, dialog);
                await dialog.ShowDialog(visibleOwner).ConfigureAwait(true);
            }
            else
            {
                DialogHelper.ShowAvaloniaDialog(null, new FrmPartsSelectionDialog(form));
            }

            return form.Result;
        }

        internal async Task EditBevelRemoval(DeleteBevelInput form)
        {
            form.SelectScope = operation => SelectPartScope(CommonEnums.ApplyOperationMode.Cancel, operation,
                TopLevel.GetTopLevel(form) as Window);
            if (PresentDeleteBevelInput != null)
            {
                await PresentDeleteBevelInput(form).ConfigureAwait(true);
            }
            else if (GetOwnerWindow() is { IsVisible: true } owner)
            {
                FrmDeleteBevelInputDialog dialog = new(form);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
            }
            else
            {
                DialogHelper.ShowAvaloniaDialog(null, new FrmDeleteBevelInputDialog(form));
            }
        }

        internal async Task EditBevel(BevelInputWithPreview form)
        {
            try
            {
                if (PresentBevelInput != null)
                {
                    await PresentBevelInput(form).ConfigureAwait(true);
                }
                else if (GetOwnerWindow() is { IsVisible: true } owner)
                {
                    FrmBevelInputDialogWithPreview dialog = new(form);
                    DialogHelper.FitToWorkingArea(owner, dialog);
                    await dialog.ShowDialog(owner).ConfigureAwait(true);
                }
                else
                {
                    DialogHelper.ShowAvaloniaDialog(null, new FrmBevelInputDialogWithPreview(form));
                }
            }
            finally
            {
                await form.ReleasePreview().ConfigureAwait(true);
            }
        }

        private EventHandler? eventHandler_3;

        private EventHandler<UpdateSheetPreviewEventArgs>? eventHandler_4;
        public RemnantTool? RemnantShape { get; set; }

        private readonly double double_1;

        private readonly double double_2;

        public CrossSheetCommands? CrossSheetCommandHelper { get; set; }

        private IPreparedGeometry? leadValidationRegion;

        public bool isManualNesting;

        public List<string> MultiSheetFileNames = [];

        public int CurrentSheetIndex { get; set; }
        private ToolPath toolPath;
        [NonSerialized]
        private long toolPathGeometryRevision;

        private bool bool_8;

        internal bool CrossSheetDragInProgress { get; set; }

        public static CamCanvas? CurrentInstance { get; private set; }

        public override CommonEnums.CanvasType Type => CommonEnums.CanvasType.CAM;

        public double RemnantSheetArea { get; private set; } = -1.0;

        public List<RemnantTool>? RemnantShapes { get; set; }

        public List<TextMarkTool>? RemanantMarkingTexts { get; set; }

        internal IPreparedGeometry LeadValidationRegion => leadValidationRegion ??= CreateLeadValidationRegion();

        public ObservableCollection<IPartInfo> PartsCollection { get; set; }

        public ObservableCollection<IPartInfo> ActivePartsCollection { get; set; }

        public UcSheetInfo? SelectedPanel { get; set; }

        public bool IsCancelNesting { get; set; }

        public bool IsAddPart { get; set; }

        public List<CAMShapeTool> LstCamShapes { get; set; } = [];

        public string CurrentSheetName
        {
            get => !HasSheetAt(CurrentSheetIndex) ? string.Empty : MultiSheetFileNames[CurrentSheetIndex];
            set
            {
                int num = MultiSheetFileNames.FindIndex(string_1 => string_1.Equals(value, StringComparison.OrdinalIgnoreCase));
                if (num > -1)
                {
                    CurrentSheetIndex = num;
                    return;
                }
                MultiSheetFileNames.Add(value);
                CurrentSheetIndex = MultiSheetFileNames.Count - 1;
            }
        }

        public int CurrentSheetReplicateCount { get; set; } = 1;

        public ToolPath ToolPath
        {
            get => toolPath;
            set
            {
                toolPath = value;
                toolPath.ParentCamCanvas = this;
                MarkToolPathCurrent();
            }
        }

        internal bool IsToolPathCurrent => ToolPath.Count < 2 ||
            (DataModel != null && toolPathGeometryRevision == DataModel.UndoRedoBuffer.GeometryRevision);

        internal void MarkToolPathCurrent()
        {
            if (DataModel == null)
            {
                return;
            }

            toolPathGeometryRevision = DataModel.UndoRedoBuffer.GeometryRevision;
        }

        public List<IDrawObject> ActiveWithInformerDrawingObjects => [.. DataModel.ActiveDrawingObjects.Union(DataModel.InformerDrawingObjects)];

        public int ActiveWithInformerDrawingObjectsCount => DataModel.ActiveDrawingObjects.Count + DataModel.InformerDrawingObjects.Count;

        public int StockSheetId { get; set; }

        public bool IsStockSheetQtyUpdated { get; set; }

        public string CurrentBevelCamShapeId { get; set; } = string.Empty;

        public bool IsBevelEdgeSelectionModeOn
        {
            get => bool_8;
            set
            {
                bool_8 = value;
                ClearBevelSelection();
            }
        }

        public event EventHandler OnManualNestingPartRotated
        {
            add
            {
                EventHandler? eventHandler = eventHandler_3;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_3, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler? eventHandler = eventHandler_3;
                EventHandler? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler? value2 = (EventHandler?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_3, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        public event EventHandler<UpdateSheetPreviewEventArgs> OnUpdateSheetPreview
        {
            add
            {
                EventHandler<UpdateSheetPreviewEventArgs>? eventHandler = eventHandler_4;
                EventHandler<UpdateSheetPreviewEventArgs>? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<UpdateSheetPreviewEventArgs> value2 = (EventHandler<UpdateSheetPreviewEventArgs>)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_4, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler<UpdateSheetPreviewEventArgs>? eventHandler = eventHandler_4;
                EventHandler<UpdateSheetPreviewEventArgs>? eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<UpdateSheetPreviewEventArgs>? value2 = (EventHandler<UpdateSheetPreviewEventArgs>?)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_4, value2, eventHandler2);
                }
                while ((object?)eventHandler != eventHandler2);
            }
        }

        public CamCanvas()
        {
            double_1 = ConfigurationSettings.SheetWidth;
            double_2 = ConfigurationSettings.SheetHeight;
            Height = double_2;
            Width = double_1;
            SetSizeOfCanvas(new SizeF(double_1, double_2));
            SetCommand(CommonEnums.ECommandType.Select);
            Configuration configuration = Configuration.GetConfiguration();
            AllowDrop = true;
            PartsCollection = [];
            PartsCollection.CollectionChanged += OnPartsCollectionCollectionChanged;
            ActivePartsCollection = [];
            toolPath = new ToolPath(this);
            ToolPath = toolPath;
            StockSheetId = -1;
            IsStockSheetQtyUpdated = false;
            CurrentInstance = this;
        }

        internal override async void OnMouseLeftButtonDownDoubleClick(PointF position)
        {
            if (CurrentCommand is ModifyLeadParentCommand command)
            {
                MMouseDownPoint = position;
                UnitPoint point = CoOrdinateHelper.ToUnit(position);
                if (await command.ModifyLeadViaInputDialog(point).ConfigureAwait(true) && CurrentCommand == command)
                {
                    SetCommand(new ModifyLeadParentCommand(command.OperationMode));
                }
            }
            else
            {
                base.OnMouseLeftButtonDownDoubleClick(position);
            }
        }

        internal override bool OnMouseRightButtonDown(PointF position)
        {
            MMouseDownPoint = position;
            UnitPoint unitPoint = MousePoint = CoOrdinateHelper.ToUnit(position);
            if (CurrentCommand is ZoomCommand)
            {
                CurrentCommand.Execute(unitPoint, CommandEnums.CommandSenderType.MouseDownRight);
            }
            else
            {
                ToggleRotationOfCommand();
            }
            return true;
        }

        private void ToggleRotationOfCommand()
        {
            if (CurrentCommand is MoveCommand moveCommand)
            {
                moveCommand.ToggleRotation();
            }
            else if (CurrentCommand is ManualNestingCommand manualNestingCommand)
            {
                manualNestingCommand.ToggleShapeRotation();
            }
        }

        private IPreparedGeometry CreateLeadValidationRegion()
        {
            using SKPath sheet = ShapeClippingHelper.Rectangle(new Avalonia.Rect(0, -Height, Width, Height));
            foreach (UsedPortionTool portion in DataModel.InformerDrawingObjects.OfType<UsedPortionTool>())
            {
                using SKPath used = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(portion.CAMShapeParam.RequireClosedShapeOuterLayer()));
                ShapeClippingHelper.Exclude(sheet, used);
            }
            return ShapeClippingHelper.PrepareRegion(sheet);
        }

        public List<CAMShapeTool> GetCurrentCamShapes()
        {
            return [.. DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()];
        }

        public IEnumerable<CAMShapeTool> GetCamShapes()
        {
            return DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
        }

        public void SaveCam()
        {
            if (FileName == GetUIMessage("DEFAULT_FILE_NAME"))
            {
                using SaveFileDialogWithPreview saveFileDialogWithPreview = new(CurrentApplicationMode, CommonEnums.FileExtension.CAM);
                if (!saveFileDialogWithPreview.ShowForSave())
                {
                    return;
                }
                FileName = saveFileDialogWithPreview.GetFilePath();
            }
            try
            {
                SheetInfo sheet = SheetHelper.GetSheet(this);
                sheet.FileName = FileName;
                _ = SheetHelper.SaveSheet(sheet);
            }
            catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
            {
                _ = Common.ShowMessage(ex.Message, "CCM_FILE_EXPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        public void SaveEssi()
        {
            if (!IsToolPathCurrent)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"),
                    CommonFunction.GetUIMessage("EXPORT_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            try
            {
                NewDrawingObject = null;
                MCommandHelper.HandleCancelMove();
                Configuration configuration = Configuration.GetConfiguration();
                if (configuration.RoundESSI)
                {
                    GenerateESSICommand generateESSICommand = new()
                    {
                        CurrentCanvas = this
                    };
                    generateESSICommand.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(FileName);
                }
                else
                {
                    GenerateESSICommand generateESSICommand2 = new()
                    {
                        CurrentCanvas = this
                    };
                    generateESSICommand2.GenerateEssiCodeAsPerV6OrV7(FileName);
                }
            }
            catch (Exception ex) when (ErrorPolicy.IsRecoverable(ex))
            {
                _ = Common.ShowMessage(ex.Message, GetUIMessage("ESSI_FILE_EXT"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        public void NewFile()
        {
            if (DataModel.DrawingObjects.Count > 0 && IsDirty)
            {
                switch (Common.ShowMessage(GetUIMessage("DO_YOU_WANT_TO_SAVE_FILE"), GetUIMessage("SAVE_FILE"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
                {
                    case MessageBoxResult.Cancel:
                        return;
                    case MessageBoxResult.Yes:
                        if (!string.IsNullOrEmpty(FileName))
                        {
                            string text = Path.GetExtension(FileName).ToUpperInvariant();
                            if (text == GetUIMessage("ESSI_FILE_EXT"))
                            {
                                SaveEssi();
                            }
                        }
                        else
                        {
                            SaveCam();
                        }
                        break;
                    case MessageBoxResult.None:
                    case MessageBoxResult.Ok:
                    case MessageBoxResult.No:
                    default:
                        break;
                }
            }
            ResetJobDrawing();
        }

        internal void ResetJobDrawing()
        {
            DataModel.DeleteAllObject();
            DataModel.UndoRedoBuffer.Clear();
            DataModel.ClearAllRTree();
            ToolPath.Clear();
            DoInvalidate();
            FileName = GetUIMessage("DEFAULT_FILE_NAME");
        }

        private void OnPartsCollectionCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Dispatcher.EnsureUIThread(() =>
            {
                if (applyingPartSort)
                {
                    return;
                }
                if (partSort == PartSort.Manual)
                {
                    RefreshActiveParts();
                }
                else
                {
                    QueuePartSort();
                }
            });
        }

        public void SetPartSort(PartSort sort, bool ascending = true)
        {
            _ = (pendingPartSort?.Abort());
            pendingPartSort = null;
            partSort = sort;
            partSortAscending = ascending;
            ApplyPartSort();
        }

        private void PartSortPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            Dispatcher.EnsureUIThread(() =>
            {
                string? sortProperty = partSort switch
                {
                    PartSort.Name => nameof(IPartInfo.Title),
                    PartSort.Size => nameof(IPartInfo.Part),
                    PartSort.Quantity => nameof(IPartInfo.TotalParts),
                    PartSort.RemainingQuantity => nameof(IPartInfo.RemainingParts),
                    PartSort.Manual => null,
                    _ => null
                };
                if (sortProperty != null && (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == sortProperty))
                {
                    QueuePartSort();
                }
            });
        }

        private void QueuePartSort()
        {
            // Quantity changes can be raised while a caller is enumerating the parts.
            pendingPartSort ??= Dispatcher.InvokeAsync(new Action(() =>
                {
                    pendingPartSort = null;
                    ApplyPartSort();
                }), DispatcherPriority.Background);
        }

        private void ApplyPartSort()
        {
            HashSet<INotifyPropertyChanged> currentParts = partSort == PartSort.Manual
                ? []
                : [.. PartsCollection.OfType<INotifyPropertyChanged>()];
            foreach (INotifyPropertyChanged part in observedParts.Except(currentParts))
            {
                part.PropertyChanged -= PartSortPropertyChanged;
            }
            foreach (INotifyPropertyChanged part in currentParts.Except(observedParts))
            {
                part.PropertyChanged += PartSortPropertyChanged;
            }
            observedParts.Clear();
            observedParts.UnionWith(currentParts);

            applyingPartSort = true;
            try
            {
                if (partSort != PartSort.Manual)
                {
                    List<IPartInfo> order = [.. GetSortedParts()];
                    for (int index = 0; index < order.Count; index++)
                    {
                        if (!ReferenceEquals(order[index], PartsCollection[index]))
                        {
                            int currentIndex = index + 1;
                            while (!ReferenceEquals(order[index], PartsCollection[currentIndex]))
                            {
                                currentIndex++;
                            }
                            PartsCollection.Move(currentIndex, index);
                        }
                    }
                }
            }
            finally
            {
                applyingPartSort = false;
                RefreshActiveParts();
            }
        }

        private IEnumerable<IPartInfo> GetSortedParts()
        {
            if (partSort == PartSort.Name)
            {
                return partSortAscending ? PartsCollection.OrderByNatural(part => part.Title ?? string.Empty)
                    : PartsCollection.OrderByNaturalDescending(part => part.Title ?? string.Empty);
            }
            if (partSort == PartSort.Size)
            {
                List<(IPartInfo Part, double Width, double Height)> sizedParts = [];
                List<IPartInfo> otherParts = [];
                foreach (IPartInfo part in PartsCollection)
                {
                    if (part.Part is CAMShapeTool { CAMShapeParam.ClosedShapeOuterLayer: not null } shape)
                    {
                        RectangleF bounds = shape.BoundingBox;
                        sizedParts.Add((part, bounds.Width, bounds.Height));
                    }
                    else
                    {
                        otherParts.Add(part);
                    }
                }
                IOrderedEnumerable<(IPartInfo Part, double Width, double Height)> sorted = partSortAscending
                    ? sizedParts.OrderBy(item => item.Width).ThenBy(item => item.Height)
                    : sizedParts.OrderByDescending(item => item.Width).ThenByDescending(item => item.Height);
                return sorted.Select(item => item.Part).Concat(otherParts);
            }
            int quantity(IPartInfo part)
            {
                return partSort == PartSort.Quantity ? part.TotalParts : part.RemainingParts;
            }

            IEnumerable<IPartInfo> singleParts = PartsCollection.Where(part => part is SinglePartInfo);
            IOrderedEnumerable<IPartInfo> quantities = partSortAscending ? singleParts.OrderBy(quantity) : singleParts.OrderByDescending(quantity);
            return quantities.Concat(PartsCollection.Where(part => part is not SinglePartInfo));
        }

        private void RefreshActiveParts()
        {
            Dispatcher.EnsureUIThread(() =>
            {
                ActivePartsCollection.Clear();
                foreach (IPartInfo item in PartsCollection)
                {
                    if (item.IsVisible)
                    {
                        ActivePartsCollection.Add(item);
                    }
                }
            });
        }

        public void SetShapeAndHoleIndex()
        {
            List<IDrawObject> list = [.. DataModel.ActiveDrawingObjects.Where(idrawObject_0 => ((CAMShapeTool)idrawObject_0).HasHoles)];
            List<IDrawObject> drawObjects = [.. DataModel.ActiveDrawingObjects.Where(idrawObject_0 => idrawObject_0.IsCopyAsArrayObject)];
            for (int num = 0; num < list.Count; num++)
            {
                int shapeIndex = num;
                IDrawObject drawObject = list[num];
                List<CloseShapeTool> closedShapeInnerObjects = ((CAMShapeTool)drawObject).CAMShapeParam.ClosedShapeInnerObjects;
                for (int num2 = 0; num2 < closedShapeInnerObjects.Count; num2++)
                {
                    int holeIndex = num2;
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[num2];
                    for (int num3 = 0; num3 < drawObjects.Count; num3++)
                    {
                        IDrawObject otherDrawObject = drawObjects[num3];
                        if (otherDrawObject.Id != drawObject.Id && closeShapeTool.BoundingArea > ((CAMShapeTool)otherDrawObject).CAMShapeParam.RequireClosedShapeOuterLayer().BoundingArea && closeShapeTool.IsPointInside(((CAMShapeTool)otherDrawObject).CenterOfGravityPoint))
                        {
                            ((CAMShapeTool)otherDrawObject).ShapeIndex = shapeIndex;
                            ((CAMShapeTool)otherDrawObject).HoleIndex = holeIndex;
                        }
                    }
                }
            }
        }

        public void SaveShapesToMultiSheetDirectory()
        {
            if (SelectedPanel is not { } selectedPanel)
            {
                return;
            }

            string name = selectedPanel.Name;
            string currentSheetName = Path.Combine(ApplicationPaths.MultiSheetDirectory, name);
            CurrentSheetName = currentSheetName;
            _ = SheetHelper.SaveSheet(this);
        }

        public static void SetFitToScreen()
        {
        }

        public new void SetSizeOfCanvas(SizeF size0)
        {
            base.SetSizeOfCanvas(size0);
            Height = size0.Height;
            Width = size0.Width;
            Configuration configuration = Configuration.GetConfiguration();
            configuration.SheetHeight = size0.Height;
            configuration.SheetWidth = size0.Width;
            Configuration.Save(configuration);
            Configuration.ReadAndUpdateLastJobConfig();
            if (DirectXCanvas is CamCanvasControl surface)
            {
                surface.UpdateSheetViewport();
            }
        }

        public override void UpdateConfiguration()
        {
            ObjConfiguration = Configuration.GetConfiguration();
            SetSizeOfCanvas(new SizeF(ObjConfiguration.SheetWidth, ObjConfiguration.SheetHeight));
            DoInvalidate();
        }

        public void UpdateSheetName(string currentSheetName, string string6)
        {
            if (!string.IsNullOrEmpty(currentSheetName) && !string.IsNullOrEmpty(string6))
            {
                int num = MultiSheetFileNames.FindIndex(text => text.Equals(currentSheetName, StringComparison.OrdinalIgnoreCase));
                if (num >= 0)
                {
                    MultiSheetFileNames[num] = string6;
                }
            }
        }

        public void UpdateSheetPreview(int sheetIndexInPanel)
        {
            eventHandler_4?.Invoke(this, new UpdateSheetPreviewEventArgs
            {
                SheetIndexInPanel = sheetIndexInPanel
            });
        }

        private bool HasSheetAt(int currentSheetIndex)
        {
            return !MultiSheetFileNames.IsNullOrEmpty() && currentSheetIndex <= MultiSheetFileNames.Count - 1;
        }

        public void UpdateShapesToMultiSheetDirectory()
        {
            if (!string.IsNullOrEmpty(CurrentSheetName))
            {
                _ = SheetHelper.SaveSheet(this);
            }
        }

        public override void ClearAll()
        {
            DataModel.DeleteAllObject();
            ToolPath.Clear();
            DataModel.UndoRedoBuffer.Clear();
            DataModel.ClearAllRTree();
            DeleteAllRemnant();
            DeleteAllTextMarkShapes();
            SetCommand(CommonEnums.ECommandType.Select);
        }

        public void ClearAllExceptInformerLayer()
        {
            DataModel.DeleteAllObject(includeInformerlayer: false);
            ToolPath.Clear();
            DataModel.UndoRedoBuffer.Clear();
            DeleteAllRemnant();
            DeleteAllTextMarkShapes();
            SetCommand(CommonEnums.ECommandType.Select);
        }

        public void ClearObjectsWithoutSelection()
        {
            DataModel.ActiveLayer.DeleteAll();
            ToolPath.Clear();
            RemnantShape = null;
            RemnantShapes = null;
            RemanantMarkingTexts = null;
        }

        protected override void RotateShapesWithRightAngle(bool isReverseRotate)
        {
            if (isReverseRotate)
            {
                RotateManualNestingShape(0.0 - Common.RotationAngle);
            }
            else
            {
                RotateManualNestingShape(Common.RotationAngle);
            }
            DoInvalidate();
        }

        private void RotateManualNestingShape(double rotationAngle)
        {
            List<IDrawObject> list = [];
            if (ManualNesting.CurrentShape is { } currentShape
                && ManualNesting.CurrentShapeOffsetted is { } currentShapeOffsetted
                && ManualNesting.CurrentShapeShadow is { } currentShapeShadow)
            {
                list.Add(currentShapeOffsetted);
                list.Add(currentShapeShadow);
                currentShape.UpdateMeasurementsAndLocation();
                currentShapeOffsetted.UpdateMeasurementsAndLocation();
                currentShapeShadow.UpdateMeasurementsAndLocation();
                UnitPoint boundingBoxCenter = currentShapeShadow.BoundingBoxCenter;
                MCommandHelper.HandleRotate(rotationAngle, boundingBoxCenter, list);
                list.Clear();
                list.Add(currentShape);
                boundingBoxCenter = currentShape.BoundingBoxCenter;
                MCommandHelper.HandleRotate(rotationAngle, boundingBoxCenter, list);
                UnitPoint shapeLastPosition = new(currentShapeShadow.CurrentLocation.Location);
                ManualNesting.ShapeLastPosition = shapeLastPosition;
                eventHandler_3?.Invoke(null, EventArgs.Empty);
            }
            else if (CurrentCommand is MoveCommand moveCommand)
            {
                CommonEnums.ECommandType command = moveCommand.ParentCommandType;
                if (command == CommonEnums.ECommandType.Copy)
                {
                    RotateCopiesOnly(rotationAngle);
                }
                else if (command is CommonEnums.ECommandType.Move or CommonEnums.ECommandType.GroupObjects or CommonEnums.ECommandType.ConnectObjects)
                {
                    RotateCopiesAndSelection(rotationAngle);
                }
                else
                {
                    RotateSelection(rotationAngle);
                }
            }
            else if (DataModel.SelectedObjects.Any())
            {
                RotateSelection(rotationAngle);
            }
        }

        private void RotateCopiesOnly(double rotationAngle)
        {
            RotateShapes([.. MCommandHelper.CopyOfCAMShapes], rotationAngle);
            RotateShapes([.. MCommandHelper.ShadowCopyOfCAMShapes], rotationAngle);
        }

        private void RotateCopiesAndSelection(double rotationAngle)
        {
            RotateShapes([.. MCommandHelper.CopyOfCAMShapes], rotationAngle);
            RotateShapes([.. MCommandHelper.ShadowCopyOfCAMShapes], rotationAngle);
            RotateSelection(rotationAngle);
        }

        private void RotateSelection(double rotationAngle)
        {
            RotationHelper.RotateSelectedOnly(this, rotationAngle);
        }

        private void RotateShapes(List<CAMShapeTool> camShapes, double rotationAngle)
        {
            RotationHelper.RotateParts(this, camShapes, rotationAngle);
        }

        public void RaiseUndoRedoPartsQuantityChanged(IEnumerable<CAMShapeTool>? ienumerable0, bool bool12)
        {
            if (ienumerable0 == null)
            {
                return;
            }
            foreach (CAMShapeTool item in ienumerable0)
            {
                if (item.Data == null)
                {
                    continue;
                }
                if (item.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    PartPanelHelper.GetPartInfoFromData(item.Data.ToString(), this)?.UpdateNestedPartQuantity(bool12 ? 1 : (-1), CurrentSheetReplicateCount);
                    continue;
                }
                foreach (CAMShapeTool participantCamShape in item.CAMShapeParam.ConnectionDataContainer.RequireParticipantCamShapes())
                {
                    string? text = Convert.ToString(participantCamShape.Data, System.Globalization.CultureInfo.CurrentCulture);
                    PartPanelHelper.GetPartInfoFromData(text, this)?.UpdateNestedPartQuantity(bool12 ? 1 : (-1), CurrentSheetReplicateCount);
                }
            }
            UpdateShapesToMultiSheetDirectory();
        }

        public void RaiseOnUndoRedoConnectedPartsQuantityChanged(IEnumerable<CAMShapeTool>? ienumerable0)
        {
            if (ienumerable0 == null)
            {
                return;
            }
            using (IEnumerator<CAMShapeTool> enumerator = ienumerable0.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool>? func = null;
                    CAMShapeTool camShape = enumerator.Current;
                    IPartInfo? partInfoFromData = PartPanelHelper.GetPartInfoFromData(camShape.Data?.ToString() ?? string.Empty, this);
                    IEnumerable<CAMShapeTool> source = DataModel.DrawingObjects.OfType<CAMShapeTool>();
                    func = cAMShapeTool => Equals(cAMShapeTool.Data, camShape.Data);
                    int num = source.Count(func);
                    if (partInfoFromData is ConnectedPartInfo connectedPartInfo)
                    {
                        connectedPartInfo.NestedParts = CurrentSheetReplicateCount * num;
                    }
                }
            }
            UpdateShapesToMultiSheetDirectory();
        }

        public override ICommand GetCurrentCommand()
        {
            return CurrentCommand;
        }

        public void InitNewSheet()
        {
            Configuration configuration = Configuration.GetConfiguration();
            IsStockSheetQtyUpdated = false;
            StockSheetInfo? stockSheetInfo = StockManager.GetStockSheetInfo();
            if (stockSheetInfo == null)
            {
                StockSheetId = -1;
                return;
            }
            Dispatcher.EnsureUIThreadSync(() =>
            {
                if (stockSheetInfo is StockUsedSheetInfo usedSheet)
                {
                    List<UsedPortionTool> list = StockHelper.CreateUsedPortionTools(usedSheet);
                    list.ForEach(usedPortion =>
                    {
                        DataModel.InformerLayer.AddObject(usedPortion);
                    });
                }
                StockSheetId = stockSheetInfo.StockSheetInfoId;
                SetSizeOfCanvas(new SizeF(configuration.SheetWidth, configuration.SheetHeight));
                CurrentSheetReplicateCount = 1;
            });
        }

        protected override void RotateShapesOnKeyPress(bool isReverseRotate)
        {
            double num = isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle;
            UnitPoint unitPoint = MCommandHelper.ManualNestingMovingCamShapeData.Offset;
            UnitPoint otherUnitPoint = MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset;
            if (ManualNesting.CurrentShape is { } currentShape
                && ManualNesting.CurrentShapeOffsetted is { } currentShapeOffsetted
                && ManualNesting.CurrentShapeShadow is { } currentShapeShadow)
            {
                CanvasCommandHelper.MoveExceptOuter(currentShapeShadow, otherUnitPoint);
                CanvasCommandHelper.MoveExceptOuter(currentShape, unitPoint);
                List<CAMShapeTool> list = [currentShapeShadow];
                currentShape.UpdateMeasurementsAndLocation();
                currentShapeOffsetted.UpdateMeasurementsAndLocation();
                currentShapeShadow.UpdateMeasurementsAndLocation();
                RotatePartsWith(list, num, bool_12: false);
                list.Clear();
                list.Add(currentShape);
                RotatePartsWith(list, num, bool_12: false);
                UnitPoint shapeLastPosition = new(currentShapeShadow.CurrentLocation.Location);
                ManualNesting.ShapeLastPosition = shapeLastPosition;
                eventHandler_3?.Invoke(null, EventArgs.Empty);
            }
            else if (CurrentCommand is MoveCommand moveCommand)
            {
                moveCommand.RotationAngle += num;
                CommonEnums.ECommandType command = moveCommand.ParentCommandType;
                if (command is CommonEnums.ECommandType.Copy or CommonEnums.ECommandType.Move or
                    CommonEnums.ECommandType.GroupObjects or CommonEnums.ECommandType.ConnectObjects)
                {
                    MCommandHelper.CopyOfCAMShapes.ForEach(camshapeTool_0 =>
                    {
                        CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint);
                    });
                    MCommandHelper.ShadowCopyOfCAMShapes.ForEach(camshapeTool_0 =>
                    {
                        CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, otherUnitPoint);
                    });
                    if (command == CommonEnums.ECommandType.Copy)
                    {
                        RotateCopyParts(num);
                    }
                    else
                    {
                        RotateCopyPartsAndSelection(num);
                    }
                }
                else
                {
                    RotateSelectedParts(num);
                }
            }
            else if (DataModel.SelectedObjects.Any())
            {
                RotateSelectedParts(num);
            }
            CAxisHelper.ShowInvalidCAxisWarningMessage(this);
            (DataModel.TemporaryLayer.LayerGeometry ?? throw new UnreachableException("LayerGeometry has no value.")).ForceUpdateGeometry();
            MCommandHelper.ManualNestingMovingCamShapeData.Method_1();
            MCommandHelper.ResetMoveOffsetData();
            DoInvalidate();
        }

        private void RotateSelectedParts(double num)
        {
            List<CAMShapeTool> list = [.. DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            if (list != null && list.Count != 0)
            {
                RotatePartsWith(list, num, bool_12: true, bool_13: true);
            }
        }

        private void RotateCopyParts(double num)
        {
            RotatePartsWith([.. MCommandHelper.CopyOfCAMShapes], num, bool_12: false, bool_13: true);
            RotatePartsWith([.. MCommandHelper.ShadowCopyOfCAMShapes], num, bool_12: false, bool_13: true);
        }

        private void RotateCopyPartsAndSelection(double num)
        {
            RotatePartsWith([.. MCommandHelper.CopyOfCAMShapes], num, bool_12: false, bool_13: true);
            RotatePartsWith([.. MCommandHelper.ShadowCopyOfCAMShapes], num, bool_12: false);
            RotateSelectedParts(num);
        }

        private void RotatePartsWith(List<CAMShapeTool> camShapes, double num, bool bool_12, bool bool_13 = false)
        {
            RotationHelper.RotateParts(this, camShapes, num, bool_12, bool_13);
        }

        private void ClearBevelSelection()
        {
            CurrentBevelCamShapeId = string.Empty;
            DataModel?.RemoveSelectedObjects();
        }

        public void AddRemnant(RemnantTool? remnantTool0, bool bool12 = false)
        {
            if (remnantTool0 == null)
            {
                return;
            }
            List<RemnantTool> remnantShapes = RemnantShapes ??= [];
            if (!remnantShapes.Contains(remnantTool0))
            {
                remnantShapes.Add(remnantTool0);
                DataModel.ActiveLayer.IsDirty = true;
                if (bool12 && DataModel.UndoRedoBuffer.CanCapture)
                {
                    UndoRedoRemnantAdd iundoRedoBase_ = new(remnantTool0, remnantShapes.IndexOf(remnantTool0));
                    DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
            }
        }

        public void AddRemnants(IReadOnlyList<RemnantTool>? remnants, bool bool12 = false)
        {
            if (remnants == null)
            {
                return;
            }
            List<RemnantTool> remnantShapes = RemnantShapes ??= [];
            remnantShapes.AddRange(remnants);
            DataModel.ActiveLayer.IsDirty = true;
            if (bool12 && DataModel.UndoRedoBuffer.CanCapture)
            {
                for (int i = 0; i < remnants.Count; i++)
                {
                    RemnantTool remnantTool = remnants[i];
                    DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemnantAdd(remnantTool, remnantShapes.IndexOf(remnantTool)));
                }
            }
        }

        public void DeleteRemnant(RemnantTool remnantTool0, bool bool12 = false)
        {
            if (remnantTool0 != null && RemnantShapes is { Count: > 0 } remnantShapes)
            {
                if (bool12 && DataModel.UndoRedoBuffer.CanCapture)
                {
                    UndoRedoRemnantRemove iundoRedoBase_ = new(remnantTool0, remnantShapes.IndexOf(remnantTool0));
                    DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
                RemnantShape = null;
                _ = remnantShapes.Remove(remnantTool0);
                DataModel.ActiveLayer.IsDirty = true;
            }
        }

        public void DeleteAllRemnant(bool bool12 = false)
        {
            if (RemnantShape != null)
            {
                RemnantShape = null;
            }
            if (RemnantShapes is not { Count: > 0 } remnantShapes)
            {
                return;
            }
            if (bool12 && DataModel.UndoRedoBuffer.CanCapture)
            {
                for (int i = 0; i < remnantShapes.Count; i++)
                {
                    RemnantTool remnantTool_ = remnantShapes[i];
                    UndoRedoRemnantRemove iundoRedoBase_ = new(remnantTool_, i);
                    DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
            }
            RemnantShape = null;
            RemnantShapes = null;
        }

        public void LoadRemnantFromSheetInfo(SheetInfo sheetInfo0)
        {
            ArgumentNullException.ThrowIfNull(sheetInfo0);
            RemnantShape = sheetInfo0.RemnantTool;
            RemnantShapes = sheetInfo0.RemnantTools;
            if (RemnantShape is { } remnantShape)
            {
                List<RemnantTool> remnantShapes = RemnantShapes ??= [];
                remnantShapes.Add(remnantShape);
                RemnantShape = null;
            }
            RemanantMarkingTexts = sheetInfo0.RemnantTextMarkTools;
        }

        public void CalculateRemnantSheetArea()
        {
            RemnantSheetArea = -1.0;
            if (RemnantShapes is not { Count: > 0 } remnantShapes)
            {
                return;
            }
            List<UsedPortionTool> list = [.. from usedPortionTool_0 in DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()
                                          select (UsedPortionTool)usedPortionTool_0.Clone()];
            List<CloseShapeTool>? stockContours = RemnantHelper.GetFreeStockContours(CanvasRect, list);
            if (stockContours is not { Count: 1 })
            {
                return;
            }
            List<RemnantHelper.RemnantCandidate>? remnantCandidates = RemnantHelper.FindRemnantCandidates(CanvasRect, [.. GetCamShapes()], remnantShapes, list);
            if (remnantCandidates == null || remnantCandidates.Count == 0)
            {
                return;
            }
            List<CloseShapeTool> closeShapes = [];
            for (int num = 0; num < remnantCandidates.Count; num++)
            {
                RemnantHelper.RemnantCandidate @class = remnantCandidates[num];
                if (@class != null && @class.InnerContours != null)
                {
                    closeShapes.Add(@class.Contour);
                }
            }
            double num2 = closeShapes.Sum(closeShape => closeShape.GetNetArea());
            double netArea = stockContours[0].GetNetArea();
            if (netArea > 0.0)
            {
                RemnantSheetArea = Math.Round(num2 * 100.0 / netArea);
            }
        }

        public void AddTextMark(TextMarkTool? textMarkTool0, bool bool12 = false)
        {
            if (textMarkTool0 != null)
            {
                List<TextMarkTool> remanantMarkingTexts = RemanantMarkingTexts ??= [];
                remanantMarkingTexts.Add(textMarkTool0);
                DataModel.ActiveLayer.IsDirty = true;
                if (bool12 && DataModel.UndoRedoBuffer.CanCapture)
                {
                    UndoRedoTextMarkAdd iundoRedoBase_ = new(textMarkTool0, remanantMarkingTexts.IndexOf(textMarkTool0));
                    DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
            }
        }

        public void CreateRemnantMarkingTexts(StockSheetInfo? stockSheetInfo0 = null)
        {
            if (StockSheetId == -1)
            {
                return;
            }
            if (stockSheetInfo0 == null && StockSheetId != -1)
            {
                stockSheetInfo0 = StockManager.GetStockSheetInfo();
            }
            if (stockSheetInfo0 is StockUsedSheetInfo stockUsedSheetInfo)
            {
                List<RemnantTextMarkInfo>? remnantMarkingTexts = stockUsedSheetInfo.RemnantMarkingTexts;
                if (!remnantMarkingTexts.IsNullOrEmpty())
                {
                    _ = new TextCommandCAM(TextCommand.TextToolsCommandType.VectorTextTool, CommonEnums.TextMarkOperationType.InsertTextMark);
                    TextCommandCAM.CreateAndAddRemnantTextsToCanvas(this, remnantMarkingTexts);
                }
            }
        }

        public void DeleteTextMarkShape(TextMarkTool textMarkTool0, bool bool12 = false)
        {
            if (textMarkTool0 != null && RemanantMarkingTexts is { Count: > 0 } remanantMarkingTexts)
            {
                if (bool12 && DataModel.UndoRedoBuffer.CanCapture)
                {
                    UndoRedoTextMarkRemove iundoRedoBase_ = new(textMarkTool0, remanantMarkingTexts.IndexOf(textMarkTool0));
                    DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
                _ = remanantMarkingTexts.Remove(textMarkTool0);
                DataModel.ActiveLayer.IsDirty = true;
            }
        }

        public void DeleteAllTextMarkShapes(bool bool12 = false)
        {
            if (RemanantMarkingTexts != null)
            {
                RemanantMarkingTexts = null;
            }
            if (RemanantMarkingTexts.IsNullOrEmpty())
            {
                return;
            }
            if (bool12 && DataModel.UndoRedoBuffer.CanCapture)
            {
                for (int i = 0; i < RemanantMarkingTexts.Count; i++)
                {
                    _ = RemanantMarkingTexts[i];
                }
            }
            RemanantMarkingTexts = null;
        }

        public void RebuildCanvasGeometry()
        {
            leadValidationRegion = null;
            DataModel.AllCanvasLayers.ForEach(canvasLayer =>
            {
                canvasLayer.IsDirty = true;
            });
        }

        public override void SetCursor(CommonEnums.CursorType cursorType)
        {
            SetCursorDx(cursorType);
        }

        public override void SetCursorAndImage()
        {
            DirectXCanvas?.HideCursorImage();
            CommonEnums.CursorType cursorType = GetCursorType();
            SetCursor(cursorType);
            DirectXCanvas?.SetCursorImage(cursorType);
        }

        public override CommonEnums.CursorType GetCursorType()
        {
            if (CurrentCommand is MoveCommand)
            {
                if (CurrentCommand is MoveCommand moveCommand)
                {
                    if (moveCommand.InRotationMode())
                    {
                        return CommonEnums.CursorType.Rotate;
                    }
                    if (moveCommand.CanShowMoveCursor())
                    {
                        return CommonEnums.CursorType.Move;
                    }
                }
                return CommonEnums.CursorType.DefaultArrow;
            }
            return CurrentCommand is RotateCommand ? CommonEnums.CursorType.Rotate : CommonEnums.CursorType.DefaultArrow;
        }

        public override SnapPointData? FindSnapCandidate(UnitPoint mousePoint)
        {
            bool flag = false;
            List<IDrawObject>? list = FindContourObjectsAt(mousePoint);
            if (list.IsNullOrEmpty())
            {
                if (CurrentCommand is not MoveOriginCommand)
                {
                    return null;
                }
                if (CurrentCommand is not MoveOriginCommand moveOriginCommand)
                {
                    return null;
                }
                List<CloseShapeTool>? sheetCloseShapes = moveOriginCommand.GetSheetCloseShapes();
                if (sheetCloseShapes.IsNullOrEmpty())
                {
                    return null;
                }
                list = [.. sheetCloseShapes.Cast<IDrawObject>()];
                flag = true;
            }
            SnapPointSettings snapPointSettings = ConfigurationSettings.SnapPointSettings;
            List<SnapPointData> snapPointDatas = [];
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                if (drawObject == null)
                {
                    continue;
                }
                CommonEnums.SnapPointMode snapPointMode = GetSnapPointMode(drawObject);
                List<ISnapPoint>? snapPoints = null;
                if (CurrentCommand is RemnantCommand && RemnantShape != null)
                {
                    IDrawObject? newDrawingObject = PolyLineTool.GetLines(RemnantShape.ShapeParam.Points).LastOrDefault();
                    if (newDrawingObject != null)
                    {
                        snapPoints = drawObject.GetSnapPoints(snapPointMode, this, snapPointSettings, mousePoint, newDrawingObject);
                        if (snapPoints?.Any(isnapPoint_2 => isnapPoint_2 is PerpendicularSnapPoint) == true)
                        {
                            _ = snapPoints.RemoveAll(isnapPoint_2 => isnapPoint_2 is not PerpendicularSnapPoint);
                        }
                    }
                }
                else
                {
                    snapPoints = drawObject.GetSnapPoints(snapPointMode, this, snapPointSettings, mousePoint, null);
                }
                if (snapPoints.IsNullOrEmpty())
                {
                    continue;
                }
                for (int num = 0; num < snapPoints.Count; num++)
                {
                    ISnapPoint snapPoint = snapPoints[num];
                    if (snapPoint != null)
                    {
                        snapPointDatas.Add(new SnapPointData
                        {
                            Mode = snapPointMode,
                            SnapPoint = snapPoint
                        });
                    }
                }
            }
            if (snapPointDatas.Count == 0)
            {
                return null;
            }
            if (flag && !HasDefaultOriginPoint())
            {
                SnapPointData? snapPointData = snapPointDatas.FirstOrDefault(candidate => candidate.SnapPoint?.SnapPoint.EqualsInPrecision4(OriginPoint) == true);
                if (snapPointData != null)
                {
                    _ = snapPointDatas.Remove(snapPointData);
                }
                snapPointDatas.Insert(0, new SnapPointData
                {
                    Mode = CommonEnums.SnapPointMode.Calculative,
                    SnapPoint = new OriginSnapPoint(OriginPoint)
                });
                if (!snapPointDatas.Exists(candidate => candidate.SnapPoint?.SnapPoint.EqualsInPrecision4(DefaultOriginPoint) == true))
                {
                    snapPointDatas.Add(new SnapPointData
                    {
                        Mode = CommonEnums.SnapPointMode.Calculative,
                        SnapPoint = new VertexSnapPoint(null, DefaultOriginPoint)
                    });
                }
            }
            return SnapPointHelper.FindNearestSnapCandidate(snapPointDatas, mousePoint);
        }

        private List<IDrawObject>? FindContourObjectsAt(UnitPoint unitPoint)
        {
            List<CAMShapeTool>? list = ShapeFinder.FindShapesAt(this, unitPoint);
            List<CloseShapeTool>? contoursAt = ShapeFinder.FindContoursAt(list, unitPoint);
            return ShapeFinder.FindContourObjectsAt(this, contoursAt, unitPoint);
        }

        public override CommonEnums.SnapPointMode GetSnapPointMode(IDrawObject drawingObject)
        {
            ArgumentNullException.ThrowIfNull(drawingObject);
            bool isSelected = drawingObject.IsSelected;
            return CurrentCommand is NoneCommand && isSelected
                ? CommonEnums.SnapPointMode.NonCalculative
                : CurrentCommand is SelectCommand && isSelected
                ? CommonEnums.SnapPointMode.NonCalculative
                : CommonEnums.SnapPointMode.Calculative;
        }

        protected override void SetPreviousCommand(ICommand newCurrentCommand)
        {
            if (newCurrentCommand != null && newCurrentCommand is UndoRedoCommand && (CurrentCommand is ManualToolPathCommand || CurrentCommand is ManuallyAutoToolPathForPartCommand || CurrentCommand is RepeatLeadOnIdenticalPartsCommand || CurrentCommand is MoveLeadCommand || CurrentCommand is DeleteLeadCommand || CurrentCommand is ModifyLeadOnCanvasCommand || CurrentCommand is ConnectPartsManuallyCommand || CurrentCommand is DeletePartConnectionCommand || CurrentCommand is CommonCutBySelectionCommand || CurrentCommand is ManualLoopCommand || CurrentCommand is DeleteLoopCommand || CurrentCommand is MicroJointCommand || CurrentCommand is DeleteMicroJointCommand || CurrentCommand is DimensionCommand))
            {
                PreviousCommand = CurrentCommand;
            }
        }

        public override void SetCurrentCommandFromPreviousCommand()
        {
            if (PreviousCommand != null)
            {
                CurrentCommand = PreviousCommand;
                PreviousCommand = null;
            }
        }
    }
}
