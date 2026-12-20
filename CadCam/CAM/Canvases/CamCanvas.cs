using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using NetTopologySuite.Geometries.Prepared;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;
using SteelsCAM.Data;
using SkiaSharp;

namespace SteelsCAM.CadCam.Canvases
{
    public class CamCanvas : CommonCanvas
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
        private DispatcherOperation pendingPartSort;
        private readonly HashSet<INotifyPropertyChanged> observedParts = new();
        internal Func<PartScopeSelection, Task> PresentPartScope { get; set; }
        internal Func<DeleteBevelInput, Task> PresentDeleteBevelInput { get; set; }
        internal Func<BevelInputWithPreview, Task> PresentBevelInput { get; set; }
        internal Func<LoopSettingForm, Task> PresentLoopSettings { get; set; }
        internal Func<RemnantSavePreview, Task> PresentRemnantSavePreview { get; set; }

        internal async Task<bool> EditLoopSettings(LoopSetting settings)
        {
            LoopSettingForm form = new(settings);
            if (PresentLoopSettings != null)
            {
                await PresentLoopSettings(form);
            }
            else
            {
                DialogHelper.ShowAvaloniaDialog(GetOwnerWindow(), new FrmLoopSettingDialog(form));
            }

            return form.Accepted;
        }

        internal async Task<CommonEnums.ApplyOperationMode> SelectPartScope(CommonEnums.ApplyOperationMode initialMode,
            BevelScopePreview.Operation? bevelPreview = null, Window owner = null)
        {
            PartScopeSelection form = new(initialMode, showLeadPreviews: bevelPreview == null);
            if (bevelPreview is { } operation)
            {
                form.SetBevelPreviews(operation);
            }

            if (PresentPartScope != null)
            {
                await PresentPartScope(form);
            }
            else if ((owner ?? GetOwnerWindow()) is { IsVisible: true } visibleOwner)
            {
                FrmPartsSelectionDialog dialog = new(form);
                DialogHelper.FitToWorkingArea(visibleOwner, dialog);
                await dialog.ShowDialog(visibleOwner);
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
                await PresentDeleteBevelInput(form);
            }
            else if (GetOwnerWindow() is { IsVisible: true } owner)
            {
                FrmDeleteBevelInputDialog dialog = new(form);
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner);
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
                    await PresentBevelInput(form);
                }
                else if (GetOwnerWindow() is { IsVisible: true } owner)
                {
                    FrmBevelInputDialogWithPriview dialog = new(form);
                    DialogHelper.FitToWorkingArea(owner, dialog);
                    await dialog.ShowDialog(owner);
                }
                else
                {
                    DialogHelper.ShowAvaloniaDialog(null, new FrmBevelInputDialogWithPriview(form));
                }
            }
            finally
            {
                await form.ReleasePreview();
            }
        }

        [CompilerGenerated]
        private sealed class Class2305
        {
            private sealed class Class2306
            {

                public string string_0;

                public bool method_0(string string_1)
                {
                    return string_1.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
                }
            }

            public List<string> list_0;

            public int method_0(string string_0)
            {
                return Enumerable.Count(list_0, (string text) => text.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
            }
        }

        private double double_0 = -1.0;

        private EventHandler eventHandler_3;

        private EventHandler<UpdateSheetPreviewEventArgs> eventHandler_4;
        public RemnantTool RemnantShape;

        private readonly double double_1;

        private readonly double double_2;

        public CrossSheetCommands CrossSheetCommandHelper;

        private IPreparedGeometry leadValidationRegion;

        public bool isManualNesting;

        public List<string> MultiSheetFileNames = new();

        public int CurrentSheetIndex;

        private int int_0 = 1;

        private int int_1 = 1;

        private ToolPath toolPath_0;
        [NonSerialized]
        private long toolPathGeometryRevision;

        private bool bool_8;

        [CompilerGenerated]
        private static CamCanvas wpfcamCanvas_0;

        [CompilerGenerated]
        private List<RemnantTool> list_0;

        [CompilerGenerated]
        private List<TextMarkTool> list_1;

        [CompilerGenerated]
        private ObservableCollection<IPartInfo> observableCollection_0;

        [CompilerGenerated]
        private ObservableCollection<IPartInfo> observableCollection_1;

        [CompilerGenerated]
        private UcSheetInfo ucSheetInfo_0;

        internal bool CrossSheetDragInProgress { get; set; }

        [CompilerGenerated]
        private double double_3;

        [CompilerGenerated]
        private double double_4;

        [CompilerGenerated]
        private double double_5;

        [CompilerGenerated]
        private double double_6;

        [CompilerGenerated]
        private int int_2;

        [CompilerGenerated]
        private int int_3;

        [CompilerGenerated]
        private int int_4;

        [CompilerGenerated]
        private bool bool_9;

        [CompilerGenerated]
        private bool bool_10;

        [CompilerGenerated]
        private List<CAMShapeTool> list_2;

        [CompilerGenerated]
        private int int_5;

        [CompilerGenerated]
        private bool bool_11;

        [CompilerGenerated]
        private string string_4;

        public static CamCanvas CurrentInstance
        {
            [CompilerGenerated]
            get
            {
                return wpfcamCanvas_0;
            }
            [CompilerGenerated]
            private set
            {
                wpfcamCanvas_0 = value;
            }
        }

        public override CommonEnums.CanvasType Type => CommonEnums.CanvasType.CAM;

        public double RemnantSheetArea => double_0;

        public List<RemnantTool> RemnantShapes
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

        public List<TextMarkTool> RemanantMarkingTexts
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

        internal IPreparedGeometry LeadValidationRegion => leadValidationRegion ??= CreateLeadValidationRegion();

        public ObservableCollection<IPartInfo> PartsCollection
        {
            [CompilerGenerated]
            get
            {
                return observableCollection_0;
            }
            [CompilerGenerated]
            set
            {
                observableCollection_0 = value;
            }
        }

        public ObservableCollection<IPartInfo> ActivePartsCollection
        {
            [CompilerGenerated]
            get
            {
                return observableCollection_1;
            }
            [CompilerGenerated]
            set
            {
                observableCollection_1 = value;
            }
        }

        public UcSheetInfo SelectedPanel
        {
            [CompilerGenerated]
            get
            {
                return ucSheetInfo_0;
            }
            [CompilerGenerated]
            set
            {
                ucSheetInfo_0 = value;
            }
        }

        public bool IsCancelNesting
        {
            [CompilerGenerated]
            get
            {
                return bool_9;
            }
            [CompilerGenerated]
            set
            {
                bool_9 = value;
            }
        }

        public bool IsAddPart
        {
            [CompilerGenerated]
            get
            {
                return bool_10;
            }
            [CompilerGenerated]
            set
            {
                bool_10 = value;
            }
        }

        public List<CAMShapeTool> LstCamShapes
        {
            [CompilerGenerated]
            get
            {
                return list_2;
            }
            [CompilerGenerated]
            set
            {
                list_2 = value;
            }
        }

        public string CurrentSheetName
        {
            get
            {
                if (!method_55(CurrentSheetIndex))
                {
                    return string.Empty;
                }
                return MultiSheetFileNames[CurrentSheetIndex];
            }
            set
            {
                int num = MultiSheetFileNames.FindIndex((string string_1) => string_1.Equals(value, StringComparison.InvariantCultureIgnoreCase));
                if (num > -1)
                {
                    CurrentSheetIndex = num;
                    return;
                }
                MultiSheetFileNames.Add(value);
                CurrentSheetIndex = MultiSheetFileNames.Count - 1;
            }
        }

        public int CurrentSheetReplicateCount
        {
            get
            {
                return int_0;
            }
            set
            {
                int_1 = int_0;
                int_0 = value;
            }
        }

        public ToolPath ToolPath
        {
            get
            {
                return toolPath_0;
            }
            set
            {
                toolPath_0 = value;
                toolPath_0.ParentCamCanvas = this;
                MarkToolPathCurrent();
            }
        }

        internal bool IsToolPathCurrent => ToolPath.Count < 2 ||
            DataModel != null && toolPathGeometryRevision == DataModel.UndoRedoBuffer.GeometryRevision;

        internal void MarkToolPathCurrent()
        {
            if (DataModel == null)
            {
                return;
            }

            toolPathGeometryRevision = DataModel.UndoRedoBuffer.GeometryRevision;
        }

        public List<IDrawObject> ActiveWithInformerDrawingObjects => DataModel.ActiveDrawingObjects.Union(DataModel.InformerDrawingObjects).ToList();

        public int ActiveWithInformerDrawingObjectsCount => DataModel.ActiveDrawingObjects.Count + DataModel.InformerDrawingObjects.Count;

        public int StockSheetId
        {
            [CompilerGenerated]
            get
            {
                return int_5;
            }
            [CompilerGenerated]
            set
            {
                int_5 = value;
            }
        }

        public bool IsStockSheetQtyUpdated
        {
            [CompilerGenerated]
            get
            {
                return bool_11;
            }
            [CompilerGenerated]
            set
            {
                bool_11 = value;
            }
        }

        public string CurrentBevelCamShapeId
        {
            [CompilerGenerated]
            get
            {
                return string_4;
            }
            [CompilerGenerated]
            set
            {
                string_4 = value;
            }
        }

        public bool IsBevelEdgeSelectionModeOn
        {
            get
            {
                return bool_8;
            }
            set
            {
                bool_8 = value;
                method_65();
            }
        }

        public event EventHandler OnManualNestingPartRotated
        {
            add
            {
                EventHandler eventHandler = eventHandler_3;
                EventHandler eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_3, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler eventHandler = eventHandler_3;
                EventHandler eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_3, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
        }

        public event EventHandler<UpdateSheetPreviewEventArgs> OnUpdateSheetPreview
        {
            add
            {
                EventHandler<UpdateSheetPreviewEventArgs> eventHandler = eventHandler_4;
                EventHandler<UpdateSheetPreviewEventArgs> eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<UpdateSheetPreviewEventArgs> value2 = (EventHandler<UpdateSheetPreviewEventArgs>)Delegate.Combine(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_4, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
            remove
            {
                EventHandler<UpdateSheetPreviewEventArgs> eventHandler = eventHandler_4;
                EventHandler<UpdateSheetPreviewEventArgs> eventHandler2;
                do
                {
                    eventHandler2 = eventHandler;
                    EventHandler<UpdateSheetPreviewEventArgs> value2 = (EventHandler<UpdateSheetPreviewEventArgs>)Delegate.Remove(eventHandler2, value);
                    eventHandler = Interlocked.CompareExchange(ref eventHandler_4, value2, eventHandler2);
                }
                while ((object)eventHandler != eventHandler2);
            }
        }

        public CamCanvas()
        {
            double_1 = ConfigurationSettings.SheetWidth;
            double_2 = ConfigurationSettings.SheetHeight;
            Height = double_2;
            Width = double_1;
            SetSizeOfCanvas(new SizeF(double_1, double_2));
            SetCommand(CommonEnums.eCommandType.Select);
            Configuration configuration = Configuration.GetConfiguration();
            AllowDrop = true;
            PartsCollection = new ObservableCollection<IPartInfo>();
            PartsCollection.CollectionChanged += method_52;
            ActivePartsCollection = new ObservableCollection<IPartInfo>();
            ToolPath = new ToolPath(this);
            StockSheetId = -1;
            IsStockSheetQtyUpdated = false;
            CurrentInstance = this;
        }

        public CamCanvas(bool bool_12)
        {
            double_1 = ConfigurationSettings.SheetWidth;
            double_2 = ConfigurationSettings.SheetHeight;
            Height = double_2;
            Width = double_1;
            MCanvasSize = new SizeF(double_1, double_2);
            SetCommand(CommonEnums.eCommandType.Select);
            Configuration configuration = Configuration.GetConfiguration();
            AllowDrop = true;
            PartsCollection = new ObservableCollection<IPartInfo>();
            PartsCollection.CollectionChanged += method_52;
            ActivePartsCollection = new ObservableCollection<IPartInfo>();
            ToolPath = new ToolPath(this);
            StockSheetId = -1;
            IsStockSheetQtyUpdated = false;
        }

        internal override async void OnMouseLeftButtonDownDoubleClick(PointF position)
        {
            if (CurrentCommand is ModifyLeadParentCommand command)
            {
                MMouseDownPoint = position;
                UnitPoint point = MCoOrdinateSystem.ToUnit(position);
                if (await command.ModifyLeadViaInputDialog(point) && CurrentCommand == command)
                {
                    SetCommand(new ModifyLeadParentCommand(command.GetOperationMode()));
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
            UnitPoint unitPoint = MousePoint = MCoOrdinateSystem.ToUnit(position);
            if (CurrentCommand is ZoomCommand)
            {
                CurrentCommand.Execute(unitPoint, CommandEnums.CommandSenderType.MouseDownRight);
            }
            else
            {
                method_46();
            }
            return true;
        }

        private void method_46()
        {
            if (CurrentCommand is MoveCommand)
            {
                (CurrentCommand as MoveCommand).ToggleRotation();
            }
            else if (CurrentCommand is ManualNestingCommand)
            {
                (CurrentCommand as ManualNestingCommand).ToggleRotation(new UnitPoint(MousePoint));
            }
        }

        private IPreparedGeometry CreateLeadValidationRegion()
        {
            using SKPath sheet = ShapeClippingHelper.Rectangle(new Avalonia.Rect(0, -Height, Width, Height));
            foreach (UsedPortionTool portion in DataModel.InformerDrawingObjects.OfType<UsedPortionTool>())
            {
                using SKPath used = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(portion.CAMShapeParam.ClosedShapeOuterLayer));
                ShapeClippingHelper.Exclude(sheet, used);
            }
            return ShapeClippingHelper.PrepareRegion(sheet);
        }

        public List<CAMShapeTool> GetCurrentCamShapes()
        {
            return DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().ToList();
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
                SheetHelper.SaveSheet(sheet);
            }
            catch (Exception ex)
            {
                Common.ShowMessage(ex.Message, "CCM_FILE_EXPORT", MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        public void SaveEssi()
        {
            if (!IsToolPathCurrent)
            {
                Common.ShowMessage(CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_EXPORT_FILE"),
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
                    GenerateESSICommand generateESSICommand = new();
                    generateESSICommand.CurrentCanvas = this;
                    generateESSICommand.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(FileName);
                }
                else
                {
                    GenerateESSICommand generateESSICommand2 = new();
                    generateESSICommand2.CurrentCanvas = this;
                    generateESSICommand2.GenerateEssiCodeAsPerV6OrV7(FileName);
                }
            }
            catch (Exception ex)
            {
                Common.ShowMessage(ex.Message, GetUIMessage("ESSI_FILE_EXT"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
            }
        }

        public new void NewFile()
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

        private void method_52(object sender, NotifyCollectionChangedEventArgs e)
        {
            Dispatcher.EnsureUIThread(() =>
            {
                if (applyingPartSort)
                {
                    return;
                }
                if (partSort == PartSort.Manual)
                {
                    method_53();
                }
                else
                {
                    QueuePartSort();
                }
            });
        }

        public void SetPartSort(PartSort sort, bool ascending = true)
        {
            pendingPartSort?.Abort();
            pendingPartSort = null;
            partSort = sort;
            partSortAscending = ascending;
            ApplyPartSort();
        }

        private void PartSortPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Dispatcher.EnsureUIThread(() =>
            {
                string sortProperty = partSort switch
                {
                    PartSort.Name => nameof(IPartInfo.Title),
                    PartSort.Size => nameof(IPartInfo.Part),
                    PartSort.Quantity => nameof(IPartInfo.TotalParts),
                    PartSort.RemainingQuantity => nameof(IPartInfo.RemainingParts),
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
            if (pendingPartSort == null)
            {
                pendingPartSort = Dispatcher.InvokeAsync(new Action(() =>
                {
                    pendingPartSort = null;
                    ApplyPartSort();
                }), DispatcherPriority.Background);
            }
        }

        private void ApplyPartSort()
        {
            HashSet<INotifyPropertyChanged> currentParts = partSort == PartSort.Manual
                ? new HashSet<INotifyPropertyChanged>()
                : new HashSet<INotifyPropertyChanged>(PartsCollection.OfType<INotifyPropertyChanged>());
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
                    List<IPartInfo> order = GetSortedParts().ToList();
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
                method_53();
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
                IEnumerable<(IPartInfo Part, CAMShapeTool Shape)> parts = PartsCollection.Select(part => (Part: part, Shape: part.Part as CAMShapeTool));
                IEnumerable<(IPartInfo Part, CAMShapeTool Shape)> sizedParts = parts.Where(item => item.Shape?.CAMShapeParam?.ClosedShapeOuterLayer != null);
                IOrderedEnumerable<(IPartInfo Part, CAMShapeTool Shape)> sorted = partSortAscending
                    ? sizedParts.OrderBy(item => item.Shape.BoundingBox.Width).ThenBy(item => item.Shape.BoundingBox.Height)
                    : sizedParts.OrderByDescending(item => item.Shape.BoundingBox.Width).ThenByDescending(item => item.Shape.BoundingBox.Height);
                return sorted.Select(item => item.Part)
                    .Concat(parts.Where(item => item.Shape?.CAMShapeParam?.ClosedShapeOuterLayer == null).Select(item => item.Part));
            }
            Func<IPartInfo, int> quantity = part => partSort == PartSort.Quantity ? part.TotalParts : part.RemainingParts;
            IEnumerable<IPartInfo> singleParts = PartsCollection.Where(part => part is SinglePartInfo);
            IOrderedEnumerable<IPartInfo> quantities = partSortAscending ? singleParts.OrderBy(quantity) : singleParts.OrderByDescending(quantity);
            return quantities.Concat(PartsCollection.Where(part => part is not SinglePartInfo));
        }

        private void method_53()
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
            List<IDrawObject> list = DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => ((CAMShapeTool)idrawObject_0).HasHoles).ToList();
            List<IDrawObject> list2 = DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsCopyAsArrayObject).ToList();
            for (int num = 0; num < list.Count; num++)
            {
                int shapeIndex = num;
                IDrawObject drawObject = list[num];
                List<CloseShapeTool> closedShapeInnerObjects = ((CAMShapeTool)drawObject).CAMShapeParam.ClosedShapeInnerObjects;
                for (int num2 = 0; num2 < closedShapeInnerObjects.Count; num2++)
                {
                    int holeIndex = num2;
                    CloseShapeTool closeShapeTool = closedShapeInnerObjects[num2];
                    for (int num3 = 0; num3 < list2.Count; num3++)
                    {
                        IDrawObject drawObject2 = list2[num3];
                        if (drawObject2.Id != drawObject.Id && closeShapeTool.BoundingArea > ((CAMShapeTool)drawObject2).CAMShapeParam.ClosedShapeOuterLayer.BoundingArea && closeShapeTool.IsPointInside(((CAMShapeTool)drawObject2).CenterOfGravityPoint))
                        {
                            ((CAMShapeTool)drawObject2).ShapeIndex = shapeIndex;
                            ((CAMShapeTool)drawObject2).HoleIndex = holeIndex;
                        }
                    }
                }
            }
        }

        public void SaveShapesToMultiSheetDirectory()
        {
            string name = SelectedPanel.Name;
            string currentSheetName = Path.Combine(ApplicationPaths.MultiSheetDirectory, name);
            CurrentSheetName = currentSheetName;
            SheetHelper.SaveSheet(this);
        }

        public void SetFitToScreen()
        {
        }

        public new void SetSizeOfCanvas(SizeF size_0)
        {
            base.SetSizeOfCanvas(size_0);
            Height = size_0.Height;
            Width = size_0.Width;
            Configuration configuration = Configuration.GetConfiguration();
            configuration.SheetHeight = size_0.Height;
            configuration.SheetWidth = size_0.Width;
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

        public void UpdateSheetName(string string_5, string string_6)
        {
            if (!string.IsNullOrEmpty(string_5) && !string.IsNullOrEmpty(string_6))
            {
                int num = MultiSheetFileNames.FindIndex((string text) => text.Equals(string_5, StringComparison.InvariantCultureIgnoreCase));
                if (num >= 0)
                {
                    MultiSheetFileNames[num] = string_6;
                }
            }
        }

        public void UpdateSheetPreview(int int_6)
        {
            if (eventHandler_4 != null)
            {
                eventHandler_4(this, new UpdateSheetPreviewEventArgs
                {
                    SheetIndexInPanel = int_6
                });
            }
        }

        private bool method_55(int int_6)
        {
            if (MultiSheetFileNames.IsNullOrEmpty())
            {
                return false;
            }
            return int_6 <= MultiSheetFileNames.Count - 1;
        }

        public void UpdateShapesToMultiSheetDirectory()
        {
            if (!string.IsNullOrEmpty(CurrentSheetName))
            {
                SheetHelper.SaveSheet(this);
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
            SetCommand(CommonEnums.eCommandType.Select);
        }

        public void ClearAllExceptInformerLayer()
        {
            DataModel.DeleteAllObject(includeInformerlayer: false);
            ToolPath.Clear();
            DataModel.UndoRedoBuffer.Clear();
            DeleteAllRemnant();
            DeleteAllTextMarkShapes();
            SetCommand(CommonEnums.eCommandType.Select);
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
                method_56(0.0 - Common.RotationAngle);
            }
            else
            {
                method_56(Common.RotationAngle);
            }
            DoInvalidate();
        }

        private void method_56(double double_7)
        {
            List<IDrawObject> list = new();
            if (ManualNesting.CurrentShape != null)
            {
                list.Add(ManualNesting.CurrentShapeOffsetted);
                list.Add(ManualNesting.CurrentShapeShadow);
                ManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
                ManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
                ManualNesting.CurrentShapeShadow.UpdateMeasurementsAndLocation();
                UnitPoint boundingBoxCenter = ManualNesting.CurrentShapeShadow.BoundingBoxCenter;
                MCommandHelper.HandleRotate(double_7, boundingBoxCenter, list);
                list.Clear();
                list.Add(ManualNesting.CurrentShape);
                boundingBoxCenter = ManualNesting.CurrentShape.BoundingBoxCenter;
                MCommandHelper.HandleRotate(double_7, boundingBoxCenter, list);
                UnitPoint shapeLastPosition = new(ManualNesting.CurrentShapeShadow.CurrentLocation.Location);
                ManualNesting.ShapeLastPosition = shapeLastPosition;
                if (eventHandler_3 != null)
                {
                    eventHandler_3(null, null);
                }
            }
            else if (CurrentCommand is MoveCommand)
            {
                switch ((CurrentCommand as MoveCommand).ParentCommandType)
                {
                    case CommonEnums.eCommandType.Copy:
                        method_57(double_7);
                        break;
                    default:
                        method_59(double_7);
                        break;
                    case CommonEnums.eCommandType.Move:
                    case CommonEnums.eCommandType.GroupObjects:
                    case CommonEnums.eCommandType.ConnectObjects:
                        method_58(double_7);
                        break;
                }
            }
            else if (DataModel.SelectedObjects.Count() > 0)
            {
                method_59(double_7);
            }
        }

        private void method_57(double double_7)
        {
            method_60(MCommandHelper.CopyOfCAMShapes.ToList(), double_7);
            method_60(MCommandHelper.ShadowCopyOfCAMShapes.ToList(), double_7);
        }

        private void method_58(double double_7)
        {
            method_60(MCommandHelper.CopyOfCAMShapes.ToList(), double_7);
            method_60(MCommandHelper.ShadowCopyOfCAMShapes.ToList(), double_7);
            method_59(double_7);
        }

        private void method_59(double double_7)
        {
            RotationHelper.RotateSelectedOnly(this, double_7);
        }

        private void method_60(List<CAMShapeTool> list_3, double double_7)
        {
            RotationHelper.RotateParts(this, list_3, double_7);
        }

        public void RaiseUndoRedoPartsQuantityChanged(IEnumerable<CAMShapeTool> ienumerable_0, bool bool_12)
        {
            if (ienumerable_0 == null)
            {
                return;
            }
            foreach (CAMShapeTool item in ienumerable_0)
            {
                if (item.Data == null)
                {
                    continue;
                }
                if (item.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    PartPanelHelper.GetPartInfoFromData(item.Data.ToString(), this)?.UpdateNestedPartQuantity(bool_12 ? 1 : (-1), CurrentSheetReplicateCount);
                    continue;
                }
                foreach (CAMShapeTool participantCamShape in item.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes)
                {
                    string text = Convert.ToString(participantCamShape.Data);
                    PartPanelHelper.GetPartInfoFromData(text, this)?.UpdateNestedPartQuantity(bool_12 ? 1 : (-1), CurrentSheetReplicateCount);
                }
            }
            UpdateShapesToMultiSheetDirectory();
        }

        public void RaiseOnUndoRedoConnectedPartsQuantityChanged(IEnumerable<CAMShapeTool> ienumerable_0)
        {
            if (ienumerable_0 == null)
            {
                return;
            }
            using (IEnumerator<CAMShapeTool> enumerator = ienumerable_0.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Func<CAMShapeTool, bool> func = null;
                    CAMShapeTool camshapeTool_0 = enumerator.Current;
                    IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(camshapeTool_0.Data.ToString(), this);
                    IEnumerable<CAMShapeTool> source = DataModel.DrawingObjects.OfType<CAMShapeTool>();
                    func = (CAMShapeTool cAMShapeTool) => Equals(cAMShapeTool.Data, camshapeTool_0.Data);
                    int num = source.Count(func);
                    if (partInfoFromData != null && partInfoFromData is ConnectedPartInfo)
                    {
                        ConnectedPartInfo connectedPartInfo = partInfoFromData as ConnectedPartInfo;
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
            Configuration configuration_0 = Configuration.GetConfiguration();
            IsStockSheetQtyUpdated = false;
            StockSheetInfo stockSheetInfo_0 = StockManager.GetStockSheetInfo();
            if (stockSheetInfo_0 == null)
            {
                StockSheetId = -1;
                return;
            }
            Dispatcher.EnsureUIThreadSync(() =>
            {
                if (stockSheetInfo_0 is StockUsedSheetInfo)
                {
                    List<UsedPortionTool> list = StockHelper.CreateUsedPortionTools(stockSheetInfo_0 as StockUsedSheetInfo);
                    list.ForEach((UsedPortionTool usedPortionTool_0) =>
                    {
                        DataModel.InformerLayer.AddObject(usedPortionTool_0);
                    });
                }
                StockSheetId = stockSheetInfo_0.StockSheetInfoId;
                SetSizeOfCanvas(new SizeF(configuration_0.SheetWidth, configuration_0.SheetHeight));
                CurrentSheetReplicateCount = 1;
            });
        }

        protected override void RotateShapesOnKeyPress(bool isReverseRotate)
        {
            double num = isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle;
            UnitPoint unitPoint_0 = MCommandHelper.ManualNestingMovingCamShapeData.Offset;
            UnitPoint unitPoint_1 = MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset;
            if (ManualNesting.CurrentShape != null)
            {
                CanvasCommandHelper.MoveExceptOuter(ManualNesting.CurrentShapeShadow, unitPoint_1);
                CanvasCommandHelper.MoveExceptOuter(ManualNesting.CurrentShape, unitPoint_0);
                List<CAMShapeTool> list = new();
                list.Add(ManualNesting.CurrentShapeShadow);
                ManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
                ManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
                ManualNesting.CurrentShapeShadow.UpdateMeasurementsAndLocation();
                method_64(list, num, bool_12: false);
                list.Clear();
                list.Add(ManualNesting.CurrentShape);
                method_64(list, num, bool_12: false);
                UnitPoint shapeLastPosition = new(ManualNesting.CurrentShapeShadow.CurrentLocation.Location);
                ManualNesting.ShapeLastPosition = shapeLastPosition;
                if (eventHandler_3 != null)
                {
                    eventHandler_3(null, null);
                }
            }
            else if (CurrentCommand is MoveCommand)
            {
                MoveCommand moveCommand = CurrentCommand as MoveCommand;
                moveCommand.RotationAngle += num;
                switch (moveCommand.ParentCommandType)
                {
                    case CommonEnums.eCommandType.Copy:
                        MCommandHelper.CopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
                        {
                            CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_0);
                        });
                        MCommandHelper.ShadowCopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
                        {
                            CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_1);
                        });
                        method_62(num);
                        break;
                    default:
                        method_61(num);
                        break;
                    case CommonEnums.eCommandType.Move:
                    case CommonEnums.eCommandType.GroupObjects:
                    case CommonEnums.eCommandType.ConnectObjects:
                        MCommandHelper.CopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
                        {
                            CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_0);
                        });
                        MCommandHelper.ShadowCopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
                        {
                            CanvasCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_1);
                        });
                        method_63(num);
                        break;
                }
            }
            else if (DataModel.SelectedObjects.Count() > 0)
            {
                method_61(num);
            }
            CAxisHelper.ShowInvalidCAxisWarningMessage(this);
            DataModel.TemporaryLayer.LayerGeometry.ForceUpdateGeometry();
            MCommandHelper.ManualNestingMovingCamShapeData.method_1();
            MCommandHelper.ResetMoveOffsetData();
            DoInvalidate();
        }

        private void method_61(double double_7)
        {
            List<CAMShapeTool> list = DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
            if (list != null && list.Count != 0)
            {
                method_64(list, double_7, bool_12: true, bool_13: true);
            }
        }

        private void method_62(double double_7)
        {
            method_64(MCommandHelper.CopyOfCAMShapes.ToList(), double_7, bool_12: false, bool_13: true);
            method_64(MCommandHelper.ShadowCopyOfCAMShapes.ToList(), double_7, bool_12: false, bool_13: true);
        }

        private void method_63(double double_7)
        {
            method_64(MCommandHelper.CopyOfCAMShapes.ToList(), double_7, bool_12: false, bool_13: true);
            method_64(MCommandHelper.ShadowCopyOfCAMShapes.ToList(), double_7, bool_12: false);
            method_61(double_7);
        }

        private void method_64(List<CAMShapeTool> list_3, double double_7, bool bool_12, bool bool_13 = false)
        {
            RotationHelper.RotateParts(this, list_3, double_7, bool_12, bool_13);
        }

        private void method_65()
        {
            CurrentBevelCamShapeId = string.Empty;
            if (DataModel != null)
            {
                DataModel.RemoveSelectedObjects();
            }
        }

        public void AddRemnant(RemnantTool remnantTool_0, bool bool_12 = false)
        {
            if (remnantTool_0 == null)
            {
                return;
            }
            if (RemnantShapes == null)
            {
                RemnantShapes = new List<RemnantTool>();
            }
            if (!RemnantShapes.Contains(remnantTool_0))
            {
                RemnantShapes.Add(remnantTool_0);
                DataModel.ActiveLayer.IsDirty = true;
                if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
                {
                    UndoRedoRemnantAdd iundoRedoBase_ = new(remnantTool_0, RemnantShapes.IndexOf(remnantTool_0));
                    DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
            }
        }

        public void AddRemnants(List<RemnantTool> list_3, bool bool_12 = false)
        {
            if (list_3 == null)
            {
                return;
            }
            if (RemnantShapes == null)
            {
                RemnantShapes = new List<RemnantTool>();
            }
            RemnantShapes.AddRange(list_3);
            DataModel.ActiveLayer.IsDirty = true;
            if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
            {
                for (int i = 0; i < list_3.Count; i++)
                {
                    RemnantTool remnantTool = list_3[i];
                    DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemnantAdd(remnantTool, RemnantShapes.IndexOf(remnantTool)));
                }
            }
        }

        public void DeleteRemnant(RemnantTool remnantTool_0, bool bool_12 = false)
        {
            if (remnantTool_0 != null && !RemnantShapes.IsNullOrEmpty())
            {
                if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
                {
                    UndoRedoRemnantRemove iundoRedoBase_ = new(remnantTool_0, RemnantShapes.IndexOf(remnantTool_0));
                    DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
                RemnantShape = null;
                RemnantShapes.Remove(remnantTool_0);
                DataModel.ActiveLayer.IsDirty = true;
            }
        }

        public void DeleteAllRemnant(bool bool_12 = false)
        {
            if (RemnantShape != null)
            {
                RemnantShape = null;
            }
            if (RemnantShapes.IsNullOrEmpty())
            {
                return;
            }
            if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
            {
                for (int i = 0; i < RemnantShapes.Count; i++)
                {
                    RemnantTool remnantTool_ = RemnantShapes[i];
                    UndoRedoRemnantRemove iundoRedoBase_ = new(remnantTool_, i);
                    DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
            }
            RemnantShape = null;
            RemnantShapes = null;
        }

        public void LoadRemnantFromSheetInfo(SheetInfo sheetInfo_0)
        {
            RemnantShape = sheetInfo_0.RemnantTool;
            RemnantShapes = sheetInfo_0.RemnantTools;
            if (RemnantShape != null)
            {
                if (RemnantShapes == null)
                {
                    RemnantShapes = new List<RemnantTool>();
                }
                RemnantShapes.Add(RemnantShape);
                RemnantShape = null;
            }
            RemanantMarkingTexts = sheetInfo_0.RemnantTextMarkTools;
        }

        public void CalculateRemnantSheetArea()
        {
            double_0 = -1.0;
            if (RemnantShapes == null || RemnantShapes.Count == 0)
            {
                return;
            }
            List<UsedPortionTool> list = (from usedPortionTool_0 in DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()
                                          select usedPortionTool_0.Clone() as UsedPortionTool).ToList();
            List<CloseShapeTool> stockContours = RemnantHelper.smethod_37(CanvasRect, list);
            if (stockContours is not { Count: 1 })
            {
                return;
            }
            List<RemnantHelper.Class2260> list3 = RemnantHelper.smethod_19(CanvasRect, GetCamShapes().ToList(), RemnantShapes, list);
            if (list3 == null || list3.Count == 0)
            {
                return;
            }
            List<CloseShapeTool> list4 = new();
            for (int num = 0; num < list3.Count; num++)
            {
                RemnantHelper.Class2260 @class = list3[num];
                if (@class != null && @class.List_0 != null)
                {
                    list4.Add(@class.CloseShapeTool_0);
                }
            }
            double num2 = list4.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetNetArea());
            double netArea = stockContours[0].GetNetArea();
            if (netArea > 0.0)
            {
                double_0 = Math.Round(num2 * 100.0 / netArea);
            }
        }

        public void AddTextMark(TextMarkTool textMarkTool_0, bool bool_12 = false)
        {
            if (textMarkTool_0 != null)
            {
                if (RemanantMarkingTexts == null)
                {
                    RemanantMarkingTexts = new List<TextMarkTool>();
                }
                RemanantMarkingTexts.Add(textMarkTool_0);
                DataModel.ActiveLayer.IsDirty = true;
                if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
                {
                    UnDoRedoTextMarkAdd iundoRedoBase_ = new(textMarkTool_0, RemanantMarkingTexts.IndexOf(textMarkTool_0));
                    DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
            }
        }

        public void CreateRemnantMarkingTexts(StockSheetInfo stockSheetInfo_0 = null)
        {
            if (StockSheetId == -1)
            {
                return;
            }
            if (stockSheetInfo_0 == null && StockSheetId != -1)
            {
                stockSheetInfo_0 = StockManager.GetStockSheetInfo();
            }
            if (stockSheetInfo_0 is StockUsedSheetInfo)
            {
                List<RemnantTextMarkInfo> remnantMarkingTexts = (stockSheetInfo_0 as StockUsedSheetInfo).RemnantMarkingTexts;
                if (!remnantMarkingTexts.IsNullOrEmpty())
                {
                    TextCommandCAM textCommandCAM = new(TextCommand.TextToolsCommandType.VectorTextTool, CommonEnums.TextMarkOperationType.InsertTextMark);
                    textCommandCAM.CreateAndAddRemnantTextsToCanvas(this, remnantMarkingTexts);
                }
            }
        }

        public void DeleteTextMarkShape(TextMarkTool textMarkTool_0, bool bool_12 = false)
        {
            if (textMarkTool_0 != null && !RemanantMarkingTexts.IsNullOrEmpty())
            {
                if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
                {
                    UnDoRedoTextMarkRemove iundoRedoBase_ = new(textMarkTool_0, RemanantMarkingTexts.IndexOf(textMarkTool_0));
                    DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
                }
                RemanantMarkingTexts.Remove(textMarkTool_0);
                DataModel.ActiveLayer.IsDirty = true;
            }
        }

        public void DeleteAllTextMarkShapes(bool bool_12 = false)
        {
            if (RemanantMarkingTexts != null)
            {
                RemanantMarkingTexts = null;
            }
            if (RemanantMarkingTexts.IsNullOrEmpty())
            {
                return;
            }
            if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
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
            DataModel.AllCanvasLayers.ForEach((ICanvasLayer icanvasLayer_0) =>
            {
                icanvasLayer_0.IsDirty = true;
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
            if (CurrentCommand is RotateCommand)
            {
                return CommonEnums.CursorType.Rotate;
            }
            return CommonEnums.CursorType.DefaultArrow;
        }

        public override SnapPointData GetSnapPoint(UnitPoint mousePoint)
        {
            bool flag = false;
            List<IDrawObject> list = method_66(mousePoint);
            if (list.IsNullOrEmpty())
            {
                if (!(CurrentCommand is MoveOriginCommand))
                {
                    return null;
                }
                if (!(CurrentCommand is MoveOriginCommand moveOriginCommand))
                {
                    return null;
                }
                List<CloseShapeTool> sheetCloseShapes = moveOriginCommand.GetSheetCloseShapes();
                if (sheetCloseShapes.IsNullOrEmpty())
                {
                    return null;
                }
                list = sheetCloseShapes.Cast<IDrawObject>().ToList();
                flag = true;
            }
            SnapPointSettings snapPointSettings = ConfigurationSettings.SnapPointSettings;
            List<SnapPointData> list2 = new();
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                if (drawObject == null)
                {
                    continue;
                }
                CommonEnums.SnapPointMode snapPointMode = GetSnapPointMode(drawObject);
                List<ISnapPoint> list3 = null;
                if (CurrentCommand is RemnantCommand && RemnantShape != null)
                {
                    IDrawObject drawObject2 = PolyLineTool.GetLines(RemnantShape.ShapeParam.Points).LastOrDefault();
                    if (drawObject2 != null)
                    {
                        list3 = drawObject.GetSnapPoints(snapPointMode, this, snapPointSettings, mousePoint, drawObject2);
                        if (list3.Any((ISnapPoint isnapPoint_2) => isnapPoint_2 is PerpendicularSnapPoint))
                        {
                            list3.RemoveAll((ISnapPoint isnapPoint_2) => !(isnapPoint_2 is PerpendicularSnapPoint));
                        }
                    }
                }
                else
                {
                    list3 = drawObject.GetSnapPoints(snapPointMode, this, snapPointSettings, mousePoint, null);
                }
                if (list3.IsNullOrEmpty())
                {
                    continue;
                }
                for (int num = 0; num < list3.Count; num++)
                {
                    ISnapPoint snapPoint = list3[num];
                    if (snapPoint != null)
                    {
                        list2.Add(new SnapPointData
                        {
                            Mode = snapPointMode,
                            SnapPoint = snapPoint
                        });
                    }
                }
            }
            if (list2.Count == 0)
            {
                return null;
            }
            if (flag && !HasDefaultOriginPoint())
            {
                SnapPointData snapPointData = list2.FirstOrDefault((SnapPointData snapPointData_0) => snapPointData_0.SnapPoint.SnapPoint.EqualsInPrecision4(OriginPoint));
                if (snapPointData != null)
                {
                    list2.Remove(snapPointData);
                }
                list2.Insert(0, new SnapPointData
                {
                    Mode = CommonEnums.SnapPointMode.Calculative,
                    SnapPoint = new OriginSnapPoint(OriginPoint)
                });
                if (!list2.Exists((SnapPointData snapPointData_0) => snapPointData_0.SnapPoint.SnapPoint.EqualsInPrecision4(DefaultOriginPoint)))
                {
                    list2.Add(new SnapPointData
                    {
                        Mode = CommonEnums.SnapPointMode.Calculative,
                        SnapPoint = new VertextSnapPoint(null, DefaultOriginPoint)
                    });
                }
            }
            return SnapPointHelper.smethod_7(list2, mousePoint);
        }

        private List<IDrawObject> method_66(UnitPoint unitPoint_1)
        {
            List<CAMShapeTool> list = ShapeFinder.smethod_12(this, unitPoint_1);
            List<CloseShapeTool> list2 = ShapeFinder.smethod_14(list, unitPoint_1);
            return ShapeFinder.smethod_17(this, list2, unitPoint_1);
        }

        public override CommonEnums.SnapPointMode GetSnapPointMode(IDrawObject drawingObject)
        {
            bool isSelected = drawingObject.IsSelected;
            if (CurrentCommand is NoneCommand && isSelected)
            {
                return CommonEnums.SnapPointMode.NonCalculative;
            }
            if (CurrentCommand is SelectCommand && isSelected)
            {
                return CommonEnums.SnapPointMode.NonCalculative;
            }
            return CommonEnums.SnapPointMode.Calculative;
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
