using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAM.Parts;
namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class FrmSortPartsDialog : UserControl
    {
        private const string PartGridPrefix = "partGrid";

        private const string PartBorderPrefix = "partBorder";

        private const string PartGridTag = "PartGrid";

        private const string ColumnHandlePrefix = "cSortGrid";

        private const string ColumnHandleBorderPrefix = "cSortBorder";

        private const string ColumnHandleTag = "CSortGrid";

        private const string RowHandlePrefix = "rSortGrid";

        private const string RowHandleBorderPrefix = "rSortBorder";

        private const string RowHandleTag = "RSortGrid";

        private const double MinimumDragDistance = 4;
        private Grid? dragSource;
        private IPointer? dragPointer;

        public bool Accepted { get; private set; }
        internal event Action? Finished;
        internal Action<EditPartQuantityForm>? PresentEmbeddedEditPart { get; set; }
        private bool finished;

        private readonly double minHeight = 190.0;

        private readonly double minWidth = 145.0;

        private DateTime lastAutoScroll = DateTime.MinValue;

        public bool InitialFilPartsWithColor { get; set; }

        private Configuration SortConfiguration { get; set; }

        private List<IPartInfo> PartsCollection { get; set; }

        private List<Tuple<int, IPartInfo>>? DeletedPartsCollection { get; set; }

        private List<Tuple<string, string>>? UpdatedPartsColorDetailsCollection { get; set; }

        private List<IPartInfo>? SortedPartsCollection { get; set; }

        private List<Tuple<Grid, Border, UcPartPreview>>? SelectedPartsCollection { get; set; }

        private List<Tuple<IPartInfo, string?, int, bool>>? InitialPartsDetailsCollection { get; set; }

        private Canvas? MovingCanvas { get; set; }

        private bool DragStart { get; set; }

        private Point DragStartPoint { get; set; }

        private bool IsMinimumPartsQuantityExist { get; set; }

        public FrmSortPartsDialog() : this([], Configuration.GetConfiguration())
        {
        }

        public FrmSortPartsDialog(List<IPartInfo> partsCollection, Configuration configuration)
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmsortpartsdialog");
            PartsCollection = partsCollection;
            SortConfiguration = configuration;
            IsMinimumPartsQuantityExist = partsCollection != null && partsCollection.Count >= 6;
            chkFillPartsWithColor.IsChecked = SortConfiguration.IsFillPartsWithColor;
            int columns = Math.Min(partsCollection?.Count ?? 0, 6);
            Width = Math.Max(480, (columns * minWidth) + 82);
            SnapshotInitialParts();
            AddHandler(KeyDownEvent, Window_KeyDown, RoutingStrategies.Tunnel);
            AddHandler(PointerMovedEvent, WindowBase_PreviewMouseMove, RoutingStrategies.Tunnel);
            AddHandler(PointerReleasedEvent, FinishDrag, RoutingStrategies.Tunnel);
            PointerCaptureLost += (_, _) =>
            {
                if (dragPointer != null)
                {
                    CancelDrag();
                }
            };
        }

        internal void UseTouchLayout()
        {
            Classes.Add("touch");
            Width = double.NaN;
        }

        private void WindowBase_Loaded(object sender, RoutedEventArgs e)
        {
            RebuildGrid(PartsCollection);
        }

        private void Window_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && PartsColorPicker.IsOpen)
            {
                PartsColorPicker.IsOpen = false;
                e.Handled = true;
                return;
            }
            if (e.Key == Key.A && e.KeyModifiers == KeyModifiers.Control)
            {
                SelectAllParts();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                if (DragStart)
                {
                    CancelDrag();
                }
                else
                {
                    Finish();
                }

                e.Handled = true;
            }
        }

        private void WindowBase_PreviewMouseMove(object? sender, PointerEventArgs e)
        {
            if (!DragStart || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                return;
            }

            Point position = e.GetPosition(this);
            Vector distance = position - DragStartPoint;
            if (dragPointer == null && (Math.Abs(distance.X) > MinimumDragDistance || Math.Abs(distance.Y) > MinimumDragDistance))
            {
                dragPointer = e.Pointer;
                dragPointer.Capture(this);
            }
            if (dragPointer != null)
            {
                MoveDragContent(position);
                AutoScroll(e.GetPosition(PartsScroll));
                e.Handled = true;
            }
        }

        private void OnPartPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (sender is not Grid grid || !IsPartCell(grid) || IsEmptyCell(grid) ||
                !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                return;
            }

            DragStart = true;
            DragStartPoint = e.GetPosition(this);
            dragSource = grid;
            bool controlPressed = e.KeyModifiers == KeyModifiers.Control;
            SelectPart(grid, controlPressed);
            if (SelectedPartsCollection is { Count: > 1 })
            {
                if (!controlPressed)
                {
                    StartDraggingSelection();
                }
            }
            else
            {
                StartDraggingPart(grid);
            }
        }

        private void FinishDrag(object? sender, PointerReleasedEventArgs e)
        {
            if (!DragStart || e.InitialPressMouseButton != MouseButton.Left)
            {
                return;
            }

            if (dragPointer == null)
            {
                DragStart = false;
                dragSource = null;
                ClearDragCanvas();
                return;
            }

            Visual? hit = gridPartsContainer.InputHitTest(e.GetPosition(gridPartsContainer)) as Visual;
            Grid? target = hit?.GetSelfAndVisualAncestors().OfType<Grid>()
                .FirstOrDefault(gridPartsContainer.Children.Contains);
            IPointer pointer = dragPointer;
            dragPointer = null;
            try
            {
                if (target == null || dragSource == null)
                {
                    EndDrag();
                }
                else if (IsPartCell(target))
                {
                    DropPart(dragSource, target);
                }
                else
                {
                    DropSortHandle(dragSource, target);
                }
            }
            finally
            {
                dragSource = null;
                pointer.Capture(null);
            }
            e.Handled = true;
        }

        private void CancelDrag()
        {
            IPointer? pointer = dragPointer;
            dragPointer = null;
            dragSource = null;
            if (MovingCanvas != null)
            {
                EndDrag();
            }

            DragStart = false;
            pointer?.Capture(null);
        }
        private void DropPart(Grid source, Grid target)
        {
            if (!DragStart)
            {
                return;
            }
            {
                bool sourceFits = IsPartCell(source);
                bool targetFits = IsPartCell(target);
                if (sourceFits && targetFits)
                {
                    if (SelectedPartsCollection != null && SelectedPartsCollection.Count > 1)
                    {
                        MoveSelectionBeside(source, target);
                    }
                    else if (rbSwapParts.IsChecked == true)
                    {
                        SwapCellContents(source, target);
                    }
                    else
                    {
                        MovePart(source, target);
                    }
                }
                else if (!sourceFits && targetFits)
                {
                    if (rbSwapParts.IsChecked == true)
                    {
                        if (IsHandleOfKind(source, isColumn: true))
                        {
                            SwapColumns(source, target);
                        }
                        else
                        {
                            SwapRows(source, target);
                        }
                    }
                    else if (IsHandleOfKind(source, isColumn: true))
                    {
                        MoveColumn(source, target);
                    }
                    else
                    {
                        MoveRow(source, target);
                    }
                }
            }
            EndDrag();
        }

        private void OnSortHandlePointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (sender is Grid grid && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                DragStart = true;
                DragStartPoint = e.GetPosition(this);
                dragSource = grid;
                StartDraggingLine(grid, (grid.Name ?? throw new UnreachableException("Name has no value.")).Contains(ColumnHandlePrefix, StringComparison.Ordinal));
            }
        }
        private void DropSortHandle(Grid source, Grid target)
        {
            if (!DragStart)
            {
                return;
            }
            {
                bool sourceFits = IsSortHandle(source);
                bool targetFits = IsSortHandle(target);
                if (sourceFits && targetFits)
                {
                    if (rbSwapParts.IsChecked == true)
                    {
                        if (IsHandleOfKind(source, isColumn: true))
                        {
                            SwapColumns(source, target);
                        }
                        else
                        {
                            SwapRows(source, target);
                        }
                    }
                    else if (IsHandleOfKind(source, isColumn: true))
                    {
                        MoveColumn(source, target);
                    }
                    else
                    {
                        MoveRow(source, target);
                    }
                }
            }
            DragStart = false;
            ClearSelection();
            ClearDragCanvas();
        }

        private void OnRestoreDefaultsClick(object sender, RoutedEventArgs e)
        {
            ResetToInitialOrder();
        }

        private void OnApplyClick(object sender, RoutedEventArgs e)
        {
            StoreSortedParts();
            Configuration.Save(SortConfiguration);
            Configuration.ReadAndUpdateLastJobConfig();
            Accepted = true;
            Finish();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Finish();
        }

        internal void Finish()
        {
            if (finished)
            {
                return;
            }

            finished = true;
            if (!Accepted)
            {
                RestoreInitialParts();
            }

            Finished?.Invoke();
        }

        private void OnFillPartsWithColorChecked(object sender, RoutedEventArgs e)
        {
            if (SortConfiguration == null)
            {
                return;
            }

            SetFillPartsWithColor(chkFillPartsWithColor.IsChecked == true);
            RefreshPartFills();
        }
        private void OnMoveToTopClick(object? sender, RoutedEventArgs e)
        {
            MoveSelectionToEnd(toTop: true);
        }

        private void OnMoveToLastClick(object? sender, RoutedEventArgs e)
        {
            MoveSelectionToEnd(toTop: false);
        }

        private void AutoScroll(Point position)
        {
            if ((DateTime.UtcNow - lastAutoScroll).TotalMilliseconds < 20)
            {
                return;
            }

            lastAutoScroll = DateTime.UtcNow;
            double height = PartsScroll.Bounds.Height;
            double threshold = Math.Min(40.0, height * 0.25);
            if (threshold <= 0)
            {
                return;
            }

            double offset = PartsScroll.Offset.Y;
            if (position.Y < threshold)
            {
                offset -= 30.0 * (threshold - position.Y) / threshold;
            }
            else if (position.Y > height - threshold)
            {
                offset += 30.0 * (position.Y - (height - threshold)) / threshold;
            }

            PartsScroll.Offset = new Vector(PartsScroll.Offset.X, offset);
        }

        private void OpenPartsColor_Click(object sender, RoutedEventArgs e)
        {
            cpPartsColorGallery.Color = Colors.Transparent;
            PartsColorPicker.IsOpen = true;
        }

        private void OnCpPartsColorGallerySelectedColorChanged(object? sender, ColorChangedEventArgs e)
        {
            if (sender == cpPartsColorGallery && !PartsColorPicker.IsOpen)
            {
                return;
            }

            SetSelectionColor(e.NewColor);
            if (sender == cpPartsColorGallery)
            {
                PartsColorPicker.IsOpen = false;
                _ = cpPartsColor.Focus();
            }
            else
            {
                gridPartsContainer.ContextMenu?.Close();
            }
        }

        private void OnGridPartsContainerContextMenuOpening(object sender, ContextRequestedEventArgs e)
        {
            if (SelectedPartsCollection is { Count: > 0 })
            {
                ContextMenu menu = CreatePartContextMenu();
                gridPartsContainer.ContextMenu = menu;
                menu.Open(gridPartsContainer);
            }
            e.Handled = true;
        }
        private void OnUcPartPreviewDeletePart(IPartInfo? otherPartInfo)
        {
            if (otherPartInfo == null)
            {
                return;
            }
            Grid? grid = FindPartCell(otherPartInfo);
            if (grid == null)
            {
                return;
            }
            Tuple<Grid, Border, UcPartPreview>? entry = GetCellContent(grid);
            if (entry == null)
            {
                return;
            }
            DeletedPartsCollection ??= [];
            if (DeletedPartsCollection.Exists(otherTuple => otherTuple.Item2 == entry.Item3.PartInfo))
            {
                return;
            }
            int item = PartsCollection.IndexOf(entry.Item3.PartInfo);
            DeletedPartsCollection.Add(Tuple.Create(item, entry.Item3.PartInfo));
            DeletedPartsCollection = [.. from result in DeletedPartsCollection
                                       orderby result.Item1 descending
                                       select result];
            _ = PartsCollection.Remove(entry.Item3.PartInfo);
            grid.Children.Clear();
            List<IPartInfo> list = [];
            foreach (object child in gridPartsContainer.Children)
            {
                if (child is not Grid cell || !IsPartCell(cell))
                {
                    continue;
                }
                Tuple<Grid, Border, UcPartPreview>? tuple = GetCellContent(cell);
                if (tuple != null)
                {
                    IPartInfo partInfo = tuple.Item3.PartInfo;
                    if (partInfo != null)
                    {
                        list.Add(tuple.Item3.PartInfo);
                    }
                }
            }
            if (list != null && list.Count != 0)
            {
                RebuildGrid(list);
            }
        }

        public List<IPartInfo>? GetSortedPartsCollection()
        {
            return SortedPartsCollection;
        }

        public List<IPartInfo>? GetDeletedPartsCollection()
        {
            return DeletedPartsCollection != null && DeletedPartsCollection.Count != 0
                ? [.. DeletedPartsCollection.Select((Tuple<int, IPartInfo> entry) => entry.Item2)]
                : null;
        }

        public List<Tuple<string, string>>? GetUpdatedPartsColorCollection()
        {
            return UpdatedPartsColorDetailsCollection != null && UpdatedPartsColorDetailsCollection.Count != 0
                ? UpdatedPartsColorDetailsCollection
                : null;
        }

        private void RebuildGrid(List<IPartInfo> partInfos)
        {
            SelectedPartsCollection?.Clear();
            gridPartsContainer.Children.Clear();
            gridPartsContainer.RowDefinitions.Clear();
            AddPartCells(partInfos);
            AddSortHandles();
            AddDragCanvas();
        }

        private void SnapshotInitialParts()
        {
            if (PartsCollection == null || PartsCollection.Count == 0)
            {
                return;
            }
            InitialPartsDetailsCollection ??= [];
            for (int i = 0; i < PartsCollection.Count; i++)
            {
                IPartInfo partInfo = PartsCollection[i];
                if (partInfo != null)
                {
                    InitialPartsDetailsCollection.Add(Tuple.Create(partInfo, partInfo.DrawingFillColor, partInfo.TotalParts, partInfo.Exclude));
                }
            }
            InitialFilPartsWithColor = SortConfiguration.IsFillPartsWithColor;
        }

        private void AddPartCells(List<IPartInfo>? partInfos)
        {
            if (partInfos == null)
            {
                return;
            }
            Dispatcher.UIThread.Invoke(() =>
            {
                int num = 1;
                int count = gridPartsContainer.ColumnDefinitions.Count;
                if (gridPartsContainer.RowDefinitions.Count == 0)
                {
                    gridPartsContainer.RowDefinitions.Add(new RowDefinition
                    {
                        Height = GridLength.Auto
                    });
                }
                for (int i = 0; i < partInfos.Count; i++)
                {
                    IPartInfo partInfo = partInfos[i];
                    if (partInfo != null)
                    {
                        UcPartPreview? ucPartPreview = CreatePartPreview(partInfo, handCursor: true);
                        if (ucPartPreview != null)
                        {
                            int lastRow = gridPartsContainer.RowDefinitions.Count - 1;
                            if (lastRow < 0)
                            {
                                lastRow = 0;
                            }
                            Grid grid = CreateDragGrid($"{PartGridPrefix}{lastRow}{i}", ucPartPreview.Height, ucPartPreview.Width);
                            if (grid != null)
                            {
                                ListenForPartPresses(grid);
                                Border border = CreateSortHandle($"{PartBorderPrefix}{i}", "BorderStyle");
                                if (border != null)
                                {
                                    border.Child = ucPartPreview;
                                    grid.Children.Add(border);
                                    if (gridPartsContainer.RowDefinitions.Count == 1)
                                    {
                                        gridPartsContainer.RowDefinitions.Add(new RowDefinition
                                        {
                                            Height = GridLength.Auto
                                        });
                                    }
                                    else if (num >= count)
                                    {
                                        num = 1;
                                        gridPartsContainer.RowDefinitions.Add(new RowDefinition
                                        {
                                            Height = GridLength.Auto
                                        });
                                    }
                                    gridPartsContainer.Children.Add(grid);
                                    Grid.SetRow(grid, gridPartsContainer.RowDefinitions.Count - 1);
                                    Grid.SetColumn(grid, num);
                                    num++;
                                }
                            }
                        }
                    }
                }
            });
        }

        private void AddSortHandles()
        {
            if (PartsCollection == null)
            {
                return;
            }
            Dispatcher.UIThread.Invoke(() =>
            {
                int count = gridPartsContainer.RowDefinitions.Count;
                int columnCount = gridPartsContainer.ColumnDefinitions.Count;
                if (!IsMinimumPartsQuantityExist)
                {
                    columnCount = PartsCollection.Count + 1;
                }
                for (int i = 1; i < columnCount; i++)
                {
                    Grid grid = CreateCellGrid($"{ColumnHandlePrefix}0{i}");
                    if (grid != null)
                    {
                        grid.Tag = ColumnHandleTag;
                        ListenForSortHandlePresses(grid);
                        Border border = CreateSortHandle($"{ColumnHandleBorderPrefix}0{i}", "BorderVSortStyle");
                        if (border != null)
                        {
                            Path image = CreateSortHandleArrow(column: true);
                            if (image != null)
                            {
                                border.Child = image;
                                grid.Children.Add(border);
                                gridPartsContainer.Children.Add(grid);
                                Grid.SetRow(grid, 0);
                                Grid.SetColumn(grid, i);
                            }
                        }
                    }
                }
                for (int j = 1; j < count; j++)
                {
                    Grid otherGrid = CreateCellGrid($"{RowHandlePrefix}0{j}");
                    if (otherGrid != null)
                    {
                        otherGrid.Tag = RowHandleTag;
                        ListenForSortHandlePresses(otherGrid);
                        Border otherBorder = CreateSortHandle($"{RowHandleBorderPrefix}0{j}", "BorderHSortStyle");
                        if (otherBorder != null)
                        {
                            Path otherImage = CreateSortHandleArrow(column: false);
                            if (otherImage != null)
                            {
                                otherBorder.Child = otherImage;
                                otherGrid.Children.Add(otherBorder);
                                gridPartsContainer.Children.Add(otherGrid);
                                Grid.SetRow(otherGrid, j);
                                Grid.SetColumn(otherGrid, 0);
                            }
                        }
                    }
                }
            });
        }

        private void RefreshPartFills()
        {
            if (gridPartsContainer == null || gridPartsContainer.RowDefinitions.Count == 0)
            {
                return;
            }
            foreach (object otherChild in gridPartsContainer.Children)
            {
                if (otherChild is Grid grid && IsPartCell(grid) && !IsEmptyCell(grid) && grid.Children[0] is Border { Child: UcPartPreview child })
                {
                    string? drawingFillColor = child.PartInfo.DrawingFillColor;
                    child.PartInfo.DrawingFillColor = drawingFillColor;
                    if (child.PartInfo.Part is CAMShapeTool)
                    {
                        ((CAMShapeTool)child.PartInfo.Part).DrawingFillColor = drawingFillColor;
                    }
                    child.FillPart = SortConfiguration.IsFillPartsWithColor;
                    child.UpdatePartPreview();
                }
            }
        }

        private void RestoreInitialParts()
        {
            if (InitialPartsDetailsCollection == null)
            {
                return;
            }

            chkFillPartsWithColor.IsChecked = InitialFilPartsWithColor;
            PartsCollection.Clear();
            foreach (Tuple<IPartInfo, string?, int, bool> snapshot in InitialPartsDetailsCollection)
            {
                IPartInfo part = snapshot.Item1;
                part.DrawingFillColor = snapshot.Item2;
                if (part.Part is CAMShapeTool shape)
                {
                    shape.DrawingFillColor = snapshot.Item2;
                }
                part.TotalParts = snapshot.Item3;
                part.Exclude = snapshot.Item4;
                PartsCollection.Add(part);
            }
            DeletedPartsCollection?.Clear();
            UpdatedPartsColorDetailsCollection?.Clear();
            SortedPartsCollection = null;
            SetFillPartsWithColor(InitialFilPartsWithColor);
        }

        private void ResetToInitialOrder()
        {
            if (InitialPartsDetailsCollection != null)
            {
                RestoreInitialParts();
                RebuildGrid(PartsCollection);
            }
        }

        private Grid CreateDragGrid(string name, double height, double width)
        {
            Grid grid = new()
            {
                Name = name,
                Background = Brushes.Transparent,
                MinHeight = minHeight,
                MinWidth = minWidth,
                Height = height,
                Width = width,
                Tag = PartGridTag,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch
            };
            return grid;
        }

        private static Grid CreateCellGrid(string name)
        {
            Grid grid = new()
            {
                Name = name,
                Background = Brushes.Transparent,
                Cursor = new Cursor(StandardCursorType.Hand),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch
            };
            return grid;
        }

        private static Border CreateSortHandle(string name, string sortStyle)
        {
            Border border = new()
            {
                Name = name
            };
            switch (sortStyle)
            {
                case "BorderVSortStyle":
                    border.Classes.AddRange(["sort-handle", "column-handle"]);
                    break;
                case "BorderHSortStyle":
                    border.Classes.AddRange(["sort-handle", "row-handle"]);
                    break;
                default:
                    border.Classes.Add("part-card");
                    break;
            }
            return border;
        }

        private UcPartPreview? CreatePartPreview(IPartInfo partInfo, bool handCursor)
        {
            UcPartPreview ucPartPreview = new(partInfo, 100.0, 100.0, showTitle: true, showSize: true, showQuantity: true)
            {
                FillPart = SortConfiguration.IsFillPartsWithColor,
                PresentEmbeddedEditPart = PresentEmbeddedEditPart,
                Margin = new Thickness(2.0)
            };
            ucPartPreview.DeletePart += OnUcPartPreviewDeletePart;
            if (handCursor)
            {
                ucPartPreview.Cursor = new Cursor(StandardCursorType.Hand);
            }
            return ucPartPreview;
        }

        private static Path CreateSortHandleArrow(bool column)
        {
            Path arrow = new()
            {
                Data = Geometry.Parse(column ? "M 1,2 L 5,6 L 9,2" : "M 2,1 L 6,5 L 2,9"),
                StrokeThickness = 1.5,
                StrokeJoin = PenLineJoin.Round,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false
            };
            arrow[!Shape.StrokeProperty] = new Avalonia.Markup.Xaml.MarkupExtensions.DynamicResourceExtension("ThemeMuted");
            return arrow;
        }

        private void ListenForPartPresses(Grid grid)
        {
            grid.AddHandler(PointerPressedEvent, OnPartPointerPressed, RoutingStrategies.Tunnel);
        }

        private void ListenForSortHandlePresses(Grid grid)
        {
            grid.AddHandler(PointerPressedEvent, OnSortHandlePointerPressed, RoutingStrategies.Tunnel);
        }

        private void AddDragCanvas()
        {
            MovingCanvas ??= new Canvas { IsHitTestVisible = false, ZIndex = int.MaxValue };
            MovingCanvas.IsVisible = false;
            gridPartsContainer.Children.Add(MovingCanvas);
            Grid.SetRow(MovingCanvas, 0);
            Grid.SetColumn(MovingCanvas, 0);
        }

        private void StartDraggingPart(Grid cell)
        {
            if (cell == null || !IsPartCell(cell) || !(cell.Children[0] is Border { Child: UcPartPreview child }))
            {
                return;
            }
            UcPartPreview? ucPartPreview = CreatePartPreview(child.PartInfo, handCursor: false);
            if (ucPartPreview == null)
            {
                return;
            }
            Grid grid = CreateDragGrid("movingPartGrid", cell.Bounds.Height, cell.Bounds.Width);
            if (grid != null)
            {
                Border border = CreateSortHandle("movingPartBorder", "BorderStyle");
                if (border != null)
                {
                    border.Classes.Set("selected", true);
                    border.Child = ucPartPreview;
                    grid.Children.Add(border);
                    ShowDragContent(grid);
                }
            }
        }

        private void StartDraggingSelection()
        {
            if (SelectedPartsCollection == null || SelectedPartsCollection.Count == 0 || SelectedPartsCollection.Count == PartsCollection.Count)
            {
                return;
            }
            List<int> list = [.. SelectedPartsCollection.Select(entry => Grid.GetRow(entry.Item1))];
            List<int> columns = [.. SelectedPartsCollection.Select(entry => Grid.GetColumn(entry.Item1))];
            list.Sort();
            columns.Sort();
            int count = gridPartsContainer.RowDefinitions.Count;
            int otherCount = gridPartsContainer.ColumnDefinitions.Count;
            Grid grid = new()
            {
                IsHitTestVisible = false
            };
            Grid otherGrid = grid;
            for (int num = 0; num < otherCount; num++)
            {
                otherGrid.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = GridLength.Auto
                });
            }
            for (int index = 0; index < count; index++)
            {
                otherGrid.RowDefinitions.Add(new RowDefinition
                {
                    Height = GridLength.Auto
                });
            }
            for (int selectedIndex = 0; selectedIndex < SelectedPartsCollection.Count; selectedIndex++)
            {
                Grid item = SelectedPartsCollection[selectedIndex].Item1;
                if (item == null)
                {
                    continue;
                }
                int row = Grid.GetRow(item);
                int column = Grid.GetColumn(item);
                if (item.Children[0] is not Border { Child: UcPartPreview child })
                {
                    continue;
                }
                UcPartPreview? ucPartPreview = CreatePartPreview(child.PartInfo, handCursor: false);
                if (ucPartPreview == null)
                {
                    continue;
                }
                Grid secondGrid = CreateDragGrid($"movingPartGrid{selectedIndex}", item.Bounds.Height, item.Bounds.Width);
                if (secondGrid != null)
                {
                    Border border = CreateSortHandle("movingPartBorder", "BorderStyle");
                    if (border != null)
                    {
                        border.Classes.Set("selected", true);
                        border.Child = ucPartPreview;
                        secondGrid.Children.Add(border);
                        secondGrid.IsHitTestVisible = false;
                        otherGrid.Children.Add(secondGrid);
                        Grid.SetRow(secondGrid, row);
                        Grid.SetColumn(secondGrid, column);
                    }
                }
            }
            ShowDragContent(otherGrid);
        }

        private void StartDraggingLine(Grid handle, bool isColumn)
        {
            if (handle == null || !IsSortHandle(handle))
            {
                return;
            }
            List<Control>? list = null;
            list = (!isColumn) ? [.. from control in gridPartsContainer.Children.OfType<Control>()
                                where Grid.GetRow(control) == Grid.GetRow(handle)
                                select control] : [.. from control in gridPartsContainer.Children.OfType<Control>()
                                                                where Grid.GetColumn(control) == Grid.GetColumn(handle)
                                                                select control];
            if (list == null || list.Count == 0)
            {
                return;
            }
            int row = Grid.GetRow(handle);
            int column = Grid.GetColumn(handle);
            Grid grid = new()
            {
                IsHitTestVisible = false
            };
            Grid otherGrid = grid;
            if (isColumn)
            {
                otherGrid.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = GridLength.Auto
                });
            }
            else
            {
                otherGrid.RowDefinitions.Add(new RowDefinition
                {
                    Height = GridLength.Auto
                });
            }
            for (int num = 0; num < list.Count; num++)
            {
                if (list[num] is not Grid secondGrid || !IsPartCell(secondGrid))
                {
                    continue;
                }
                if (secondGrid.Children.Count > 0)
                {
                    if (secondGrid.Children[0] is not Border { Child: UcPartPreview child })
                    {
                        continue;
                    }
                    UcPartPreview? ucPartPreview = CreatePartPreview(child.PartInfo, handCursor: false);
                    if (ucPartPreview == null)
                    {
                        continue;
                    }
                    string otherName = $"movingPartGrid{Grid.GetRow(secondGrid)}{column}";
                    if (!isColumn)
                    {
                        otherName = $"movingPartGrid{row}{Grid.GetColumn(secondGrid)}";
                    }
                    Grid thirdGrid = CreateDragGrid(otherName, secondGrid.Bounds.Height, secondGrid.Bounds.Width);
                    if (thirdGrid == null)
                    {
                        continue;
                    }
                    Border border = CreateSortHandle("movingPartBorder", "BorderStyle");
                    if (border != null)
                    {
                        border.Classes.Set("selected", true);
                        border.Child = ucPartPreview;
                        thirdGrid.Children.Add(border);
                        thirdGrid.IsHitTestVisible = false;
                        if (isColumn)
                        {
                            otherGrid.RowDefinitions.Add(new RowDefinition
                            {
                                Height = GridLength.Auto
                            });
                            otherGrid.Children.Add(thirdGrid);
                            Grid.SetRow(thirdGrid, otherGrid.RowDefinitions.Count - 1);
                            Grid.SetColumn(thirdGrid, 0);
                        }
                        else
                        {
                            otherGrid.ColumnDefinitions.Add(new ColumnDefinition
                            {
                                Width = GridLength.Auto
                            });
                            otherGrid.Children.Add(thirdGrid);
                            Grid.SetRow(thirdGrid, 0);
                            Grid.SetColumn(thirdGrid, otherGrid.ColumnDefinitions.Count - 1);
                        }
                    }
                    continue;
                }
                string name = $"movingPartGrid{Grid.GetRow(secondGrid)}{column}";
                if (!isColumn)
                {
                    name = $"movingPartGrid{row}{Grid.GetColumn(secondGrid)}";
                }
                Grid fourthGrid = CreateDragGrid(name, secondGrid.Bounds.Height, secondGrid.Bounds.Width);
                if (fourthGrid != null)
                {
                    fourthGrid.IsHitTestVisible = false;
                    if (isColumn)
                    {
                        otherGrid.RowDefinitions.Add(new RowDefinition
                        {
                            Height = GridLength.Auto
                        });
                        otherGrid.Children.Add(fourthGrid);
                        Grid.SetRow(fourthGrid, otherGrid.RowDefinitions.Count - 1);
                        Grid.SetColumn(fourthGrid, 0);
                    }
                    else
                    {
                        otherGrid.ColumnDefinitions.Add(new ColumnDefinition
                        {
                            Width = GridLength.Auto
                        });
                        otherGrid.Children.Add(fourthGrid);
                        Grid.SetRow(fourthGrid, 0);
                        Grid.SetColumn(fourthGrid, otherGrid.ColumnDefinitions.Count - 1);
                    }
                }
            }
            ShowDragContent(otherGrid);
        }

        private void ShowDragContent(Grid grid)
        {
            grid.IsHitTestVisible = false;
            Canvas movingCanvas = MovingCanvas ?? throw new UnreachableException("MovingCanvas has no value.");
            movingCanvas.Children.Clear();
            movingCanvas.Children.Add(grid);
            grid.ZIndex = int.MaxValue;
        }

        private void MoveDragContent(Point position)
        {
            Canvas movingCanvas = MovingCanvas ?? throw new UnreachableException("MovingCanvas has no value.");
            if (movingCanvas.Children.Count == 0)
            {
                return;
            }
            Control uIElement = movingCanvas.Children[0];
            if (uIElement != null)
            {
                Point point = movingCanvas.TranslatePoint(default, this).GetValueOrDefault();
                if (!movingCanvas.IsVisible)
                {
                    movingCanvas.IsVisible = true;
                }
                Canvas.SetLeft(uIElement, position.X - point.X);
                Canvas.SetTop(uIElement, position.Y - point.Y);
            }
        }

        private void ClearDragCanvas()
        {
            Canvas movingCanvas = MovingCanvas ?? throw new UnreachableException("MovingCanvas has no value.");
            movingCanvas.Children.Clear();
            movingCanvas.IsVisible = false;
            _ = gridPartsContainer.Children.Remove(movingCanvas);
            gridPartsContainer.Children.Add(movingCanvas);
            Grid.SetRow(movingCanvas, 0);
            Grid.SetColumn(movingCanvas, 0);
        }

        private void EndDrag()
        {
            DragStart = false;
            ClearSelection();
            ClearDragCanvas();
        }

        private void SelectAllParts()
        {
            if (gridPartsContainer == null || gridPartsContainer.RowDefinitions.Count == 0)
            {
                return;
            }
            SelectedPartsCollection ??= [];
            ClearSelection();
            foreach (object child in gridPartsContainer.Children)
            {
                if (child is Grid cell && IsPartCell(cell))
                {
                    Tuple<Grid, Border, UcPartPreview>? tuple = GetCellContent(cell);
                    if (tuple != null)
                    {
                        AddToSelection(tuple);
                    }
                }
            }
        }

        private void SelectPart(Grid grid, bool controlPressed)
        {
            Tuple<Grid, Border, UcPartPreview>? otherTuple = GetCellContent(grid);
            if (otherTuple == null)
            {
                return;
            }
            SelectedPartsCollection ??= [];
            if (controlPressed)
            {
                Tuple<Grid, Border, UcPartPreview>? tuple = SelectedPartsCollection.FirstOrDefault(secondTuple => secondTuple.Item1.Name == otherTuple.Item1.Name);
                if (tuple != null)
                {
                    tuple.Item2.Classes.Set("selected", false);
                    _ = SelectedPartsCollection.Remove(tuple);
                    return;
                }
            }
            else
            {
                if (SelectedPartsCollection.Count > 1 && SelectedPartsCollection.Exists(secondTuple => secondTuple.Item1.Name == otherTuple.Item1.Name))
                {
                    return;
                }
                ClearSelection();
            }
            AddToSelection(otherTuple);
        }

        private void AddToSelection(Tuple<Grid, Border, UcPartPreview> tuple)
        {
            if (tuple != null && SelectedPartsCollection != null)
            {
                tuple.Item2.Classes.Set("selected", true);
                SelectedPartsCollection.Add(tuple);
            }
        }

        private void ClearSelection()
        {
            if (SelectedPartsCollection == null || SelectedPartsCollection.Count == 0)
            {
                return;
            }
            for (int i = 0; i < SelectedPartsCollection.Count; i++)
            {
                Tuple<Grid, Border, UcPartPreview> tuple = SelectedPartsCollection[i];
                tuple?.Item2.Classes.Set("selected", false);
            }
            SelectedPartsCollection.Clear();
        }

        private static void SwapCellContents(Grid firstGrid, Grid secondGrid)
        {
            if (!AreDistinctPartCells(firstGrid, secondGrid))
            {
                return;
            }
            bool flag = IsEmptyCell(firstGrid);
            bool isEmptyCell = IsEmptyCell(secondGrid);
            if (!flag && !isEmptyCell)
            {
                if (firstGrid.Children[0] is Border element && secondGrid.Children[0] is Border otherElement)
                {
                    firstGrid.Children.Clear();
                    secondGrid.Children.Clear();
                    firstGrid.Children.Add(otherElement);
                    secondGrid.Children.Add(element);
                }
            }
            else if (!flag && isEmptyCell)
            {
                if (firstGrid.Children[0] is Border secondElement)
                {
                    firstGrid.Children.Clear();
                    secondGrid.Children.Clear();
                    secondGrid.Children.Add(secondElement);
                }
            }
            else if (flag && !isEmptyCell && secondGrid.Children[0] is Border thirdElement)
            {
                firstGrid.Children.Clear();
                secondGrid.Children.Clear();
                firstGrid.Children.Add(thirdElement);
            }
        }

        private void SwapColumns(Grid firstGrid, Grid secondGrid)
        {
            if (!IsSortHandle(firstGrid) || firstGrid.Name == secondGrid.Name)
            {
                return;
            }
            int column = Grid.GetColumn(firstGrid);
            int otherColumn = Grid.GetColumn(secondGrid);
            if (column == otherColumn)
            {
                return;
            }
            List<Control> list = [.. from control in gridPartsContainer.Children.OfType<Control>()
                                  where Grid.GetColumn(control) == column
                                  select control];
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<Control> controls = [.. from control in gridPartsContainer.Children.OfType<Control>()
                                   where Grid.GetColumn(control) == otherColumn
                                   select control];
            if (controls == null || controls.Count == 0)
            {
                return;
            }
            if (controls.Count > list.Count)
            {
                column = Grid.GetColumn(secondGrid);
                otherColumn = Grid.GetColumn(firstGrid);
                (controls, list) = (list, controls);
            }
            foreach (Control item in list)
            {
                if (item == null || item is not Grid grid || !IsPartCell(grid))
                {
                    continue;
                }
                int row = Grid.GetRow(item);
                Control? uIElement = controls.FirstOrDefault(control => Grid.GetRow(control) == row);
                if (uIElement == null)
                {
                    if (grid.Children[0] is not Border element)
                    {
                        break;
                    }
                    Grid otherGrid = CreateDragGrid($"{PartGridPrefix}{row}{otherColumn}", grid.Height, grid.Width);
                    if (otherGrid != null)
                    {
                        ListenForPartPresses(otherGrid);
                        grid.Children.Clear();
                        otherGrid.Children.Add(element);
                        gridPartsContainer.Children.Add(otherGrid);
                        Grid.SetRow(otherGrid, row);
                        Grid.SetColumn(otherGrid, otherColumn);
                    }
                }
                else if (uIElement is Grid thirdGrid && IsPartCell(thirdGrid))
                {
                    SwapCellContents(grid, thirdGrid);
                }
            }
        }

        private void SwapRows(Grid firstGrid, Grid secondGrid)
        {
            if (!IsSortHandle(firstGrid) || firstGrid.Name == secondGrid.Name)
            {
                return;
            }
            int row = Grid.GetRow(firstGrid);
            int otherRow = Grid.GetRow(secondGrid);
            if (row == otherRow)
            {
                return;
            }
            List<Control> list = [.. from control in gridPartsContainer.Children.OfType<Control>()
                                  where Grid.GetRow(control) == row
                                  select control];
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<Control> controls = [.. from control in gridPartsContainer.Children.OfType<Control>()
                                   where Grid.GetRow(control) == otherRow
                                   select control];
            if (controls == null || controls.Count == 0)
            {
                return;
            }
            if (controls.Count > list.Count)
            {
                (otherRow, row) = (row, otherRow);
                (controls, list) = (list, controls);
            }
            foreach (Control item in list)
            {
                if (item == null || item is not Grid grid || !IsPartCell(grid))
                {
                    continue;
                }
                int column = Grid.GetColumn(item);
                Control? uIElement = controls.FirstOrDefault(control => Grid.GetColumn(control) == column);
                if (uIElement == null)
                {
                    if (grid.Children[0] is not Border element)
                    {
                        break;
                    }
                    Grid otherGrid = CreateDragGrid($"{PartGridPrefix}{otherRow}{column}", grid.Height, grid.Width);
                    if (otherGrid != null)
                    {
                        ListenForPartPresses(otherGrid);
                        grid.Children.Clear();
                        otherGrid.Children.Add(element);
                        gridPartsContainer.Children.Add(otherGrid);
                        Grid.SetRow(otherGrid, otherRow);
                        Grid.SetColumn(otherGrid, column);
                    }
                }
                else if (uIElement is Grid thirdGrid && IsPartCell(thirdGrid))
                {
                    SwapCellContents(grid, thirdGrid);
                }
            }
        }

        private void MovePart(Grid firstGrid, Grid secondGrid)
        {
            if (!AreDistinctPartCells(firstGrid, secondGrid))
            {
                return;
            }
            int row = Grid.GetRow(firstGrid);
            int column = Grid.GetColumn(firstGrid);
            int otherRow = Grid.GetRow(secondGrid);
            int otherColumn = Grid.GetColumn(secondGrid);
            bool flag = false;
            bool moved = false;
            if (row < otherRow)
            {
                flag = true;
                moved = true;
            }
            else if (row > otherRow)
            {
                flag = false;
                moved = false;
            }
            else if (row == otherRow)
            {
                flag = false;
                moved = column < otherColumn;
            }
            int count = gridPartsContainer.ColumnDefinitions.Count;
            Controls source = gridPartsContainer.Children;
            if (firstGrid.Children[0] is not Border element)
            {
                return;
            }
            int targetRow = row;
            int targetColumn = column;
            bool canContinue = true;
            while (true)
            {
                if (canContinue)
                {
                    int nextRow = -1;
                    int nextColumn = -1;
                    if (flag && moved)
                    {
                        nextRow = targetRow;
                        nextColumn = targetColumn + 1;
                        if (nextColumn >= count)
                        {
                            nextRow = targetRow + 1;
                            nextColumn = 1;
                        }
                    }
                    else if (!flag && !moved)
                    {
                        nextRow = targetRow;
                        nextColumn = targetColumn - 1;
                        if (nextColumn < 1)
                        {
                            nextRow = targetRow - 1;
                            nextColumn = count - 1;
                        }
                    }
                    else if (!flag)
                    {
                        nextRow = targetRow;
                        nextColumn = moved ? targetColumn + 1 : targetColumn - 1;
                    }
                    Control? uIElement = source.FirstOrDefault(control => control is Grid && Grid.GetRow(control) == targetRow && Grid.GetColumn(control) == targetColumn);
                    if (uIElement == null)
                    {
                        targetRow = nextRow;
                        targetColumn = nextColumn;
                        if (targetRow == otherRow && targetColumn == otherColumn)
                        {
                            canContinue = false;
                        }
                    }
                    else if (uIElement is Grid grid && IsPartCell(grid))
                    {
                        Control? otherElement = source.FirstOrDefault(control => control is Grid && Grid.GetRow(control) == nextRow && Grid.GetColumn(control) == nextColumn);
                        if (otherElement == null)
                        {
                            targetRow = nextRow;
                            targetColumn = nextColumn;
                            if (targetRow == otherRow && targetColumn == otherColumn)
                            {
                                canContinue = false;
                            }
                        }
                        else if (otherElement is Grid otherGrid && IsPartCell(otherGrid))
                        {
                            if (!IsEmptyCell(otherGrid))
                            {
                                if (otherGrid.Children[0] is not Border secondElement)
                                {
                                    break;
                                }
                                otherGrid.Children.Clear();
                                grid.Children.Clear();
                                grid.Children.Add(secondElement);
                            }
                            else
                            {
                                otherGrid.Children.Clear();
                                grid.Children.Clear();
                            }
                            targetRow = nextRow;
                            targetColumn = nextColumn;
                            if (targetRow == otherRow && targetColumn == otherColumn)
                            {
                                canContinue = false;
                            }
                        }
                        else
                        {
                            targetRow = nextRow;
                            targetColumn = nextColumn;
                            if (targetRow == otherRow && targetColumn == otherColumn)
                            {
                                canContinue = false;
                            }
                        }
                    }
                    else
                    {
                        targetRow = nextRow;
                        targetColumn = nextColumn;
                        if (targetRow == otherRow && targetColumn == otherColumn)
                        {
                            canContinue = false;
                        }
                    }
                    continue;
                }
                secondGrid.Children.Clear();
                secondGrid.Children.Add(element);
                break;
            }
        }

        private void MoveSelectionToEnd(bool toTop)
        {
            if (SelectedPartsCollection == null || SelectedPartsCollection.Count == 0 || SelectedPartsCollection.Count == PartsCollection.Count)
            {
                return;
            }
            List<IPartInfo> list = [];
            foreach (object child in gridPartsContainer.Children)
            {
                if (child is not Grid cell || !IsPartCell(cell))
                {
                    continue;
                }
                Tuple<Grid, Border, UcPartPreview>? tuple = GetCellContent(cell);
                if (tuple != null)
                {
                    IPartInfo partInfo = tuple.Item3.PartInfo;
                    if (partInfo != null && !SelectedPartsCollection.Exists(entry => entry.Item3.PartInfo == partInfo))
                    {
                        list.Add(tuple.Item3.PartInfo);
                    }
                }
            }
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<IPartInfo> partInfos = [.. SelectedPartsCollection.Select(entry => entry.Item3.PartInfo)];
            if (partInfos != null && partInfos.Count != 0)
            {
                if (toTop)
                {
                    list.InsertRange(0, partInfos);
                }
                else
                {
                    list.AddRange(partInfos);
                }
                RebuildGrid(list);
            }
        }

        private void MoveSelectionBeside(Grid firstGrid, Grid secondGrid)
        {
            if (SelectedPartsCollection == null || SelectedPartsCollection.Count == 0 || SelectedPartsCollection.Count == PartsCollection.Count || !AreDistinctPartCells(firstGrid, secondGrid))
            {
                return;
            }
            bool flag = true;
            List<IPartInfo> list = [];
            List<IPartInfo> partInfos = [];
            foreach (object child in gridPartsContainer.Children)
            {
                if (child is not Grid grid || !IsPartCell(grid))
                {
                    continue;
                }
                if (grid.Name == secondGrid.Name)
                {
                    flag = false;
                }
                Tuple<Grid, Border, UcPartPreview>? tuple = GetCellContent(grid);
                if (tuple == null)
                {
                    continue;
                }
                IPartInfo otherPartInfo = tuple.Item3.PartInfo;
                if (otherPartInfo != null && !SelectedPartsCollection.Exists(entry => entry.Item3.PartInfo == otherPartInfo))
                {
                    if (flag)
                    {
                        list.Add(tuple.Item3.PartInfo);
                    }
                    else
                    {
                        partInfos.Add(tuple.Item3.PartInfo);
                    }
                }
            }
            if ((list != null && list.Count != 0) || (partInfos != null && partInfos.Count != 0))
            {
                List<IPartInfo> otherPartInfos = [];
                if (list != null && list.Count > 0)
                {
                    otherPartInfos.AddRange(list);
                }
                SelectedPartsCollection.ForEach(entry =>
                {
                    otherPartInfos.Add(entry.Item3.PartInfo);
                });
                if (partInfos != null && partInfos.Count > 0)
                {
                    otherPartInfos.AddRange(partInfos);
                }
                _ = otherPartInfos.RemoveAll(partInfo => partInfo == null);
                RebuildGrid(otherPartInfos);
            }
        }

        private void MoveColumn(Grid firstGrid, Grid secondGrid)
        {
            if (!IsSortHandle(firstGrid) || firstGrid.Name == secondGrid.Name)
            {
                return;
            }
            int column = Grid.GetColumn(firstGrid);
            int otherColumn = Grid.GetColumn(secondGrid);
            if (column == otherColumn)
            {
                return;
            }
            int count = gridPartsContainer.RowDefinitions.Count;
            List<Control> source = [.. gridPartsContainer.Children.OfType<Control>()];
            Grid grid = new();
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = GridLength.Auto
            });
            int i;
            for (i = 1; i < count; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition
                {
                    Height = GridLength.Auto
                });
                Control? uIElement = source.FirstOrDefault(control => Grid.GetRow(control) == i && Grid.GetColumn(control) == column);
                if (uIElement != null)
                {
                    _ = gridPartsContainer.Children.Remove(uIElement);
                    grid.Children.Add(uIElement);
                    Grid.SetRow(uIElement, i);
                    Grid.SetColumn(uIElement, 0);
                }
            }
            List<Control> list = [.. grid.Children.OfType<Control>()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            if (column < otherColumn)
            {
                int sourceColumn;
                for (sourceColumn = column + 1; sourceColumn <= otherColumn; sourceColumn++)
                {
                    int destinationColumn = sourceColumn - 1;
                    List<Control> firstControls = [.. source.Where(control => Grid.GetColumn(control) == destinationColumn)];
                    if (firstControls != null && firstControls.Count != 0)
                    {
                        List<Control> secondControls = [.. source.Where(control => Grid.GetColumn(control) == sourceColumn)];
                        if (secondControls != null && secondControls.Count != 0)
                        {
                            FillColumnCells(destinationColumn, count, firstControls, secondControls);
                        }
                    }
                }
            }
            else
            {
                int previousColumn;
                for (previousColumn = column - 1; previousColumn >= otherColumn; previousColumn--)
                {
                    int nextColumnIndex = previousColumn + 1;
                    List<Control> controls = [.. source.Where(control => Grid.GetColumn(control) == nextColumnIndex)];
                    if (controls != null && controls.Count != 0)
                    {
                        List<Control> otherSecondControls = [.. source.Where(control => Grid.GetColumn(control) == previousColumn)];
                        if (otherSecondControls != null && otherSecondControls.Count != 0)
                        {
                            FillColumnCells(nextColumnIndex, count, controls, otherSecondControls);
                        }
                    }
                }
            }
            List<Control> otherFirstControls = [.. source.Where(control => Grid.GetColumn(control) == otherColumn)];
            if (otherFirstControls != null && otherFirstControls.Count != 0)
            {
                FillColumnCells(otherColumn, count, otherFirstControls, list);
            }
        }

        private void FillColumnCells(int columnIndex, int count, List<Control> firstControls, List<Control> secondControls)
        {
            int i;
            for (i = 1; i < count; i++)
            {
                Control? uIElement = firstControls.FirstOrDefault(control => Grid.GetRow(control) == i);
                Control? otherElement = secondControls.FirstOrDefault(control => Grid.GetRow(control) == i);
                if (uIElement == null && otherElement == null)
                {
                    continue;
                }
                Grid? grid = null;
                Grid? otherGrid = null;
                if (uIElement != null)
                {
                    grid = uIElement as Grid;
                }
                if (otherElement != null)
                {
                    otherGrid = otherElement as Grid;
                }
                if (grid != null && otherGrid != null)
                {
                    bool flag = IsEmptyCell(grid);
                    bool isEmptyCell = IsEmptyCell(otherGrid);
                    if ((!flag && !isEmptyCell) || (flag && !isEmptyCell))
                    {
                        if (otherGrid.Children[0] is not Border element)
                        {
                            break;
                        }
                        grid.Children.Clear();
                        otherGrid.Children.Clear();
                        grid.Children.Add(element);
                    }
                    else if (!flag && isEmptyCell)
                    {
                        grid.Children.Clear();
                        otherGrid.Children.Clear();
                    }
                }
                else if (grid != null && otherGrid == null)
                {
                    grid.Children.Clear();
                }
                else
                {
                    if (grid != null || otherGrid == null || IsEmptyCell(otherGrid))
                    {
                        continue;
                    }
                    Grid secondGrid = CreateDragGrid($"{PartGridPrefix}{i}{columnIndex}", otherGrid.Height, otherGrid.Width);
                    if (secondGrid != null)
                    {
                        ListenForPartPresses(secondGrid);
                        if (otherGrid.Children[0] is not Border secondElement)
                        {
                            break;
                        }
                        otherGrid.Children.Clear();
                        secondGrid.Children.Add(secondElement);
                        gridPartsContainer.Children.Add(secondGrid);
                        Grid.SetRow(secondGrid, i);
                        Grid.SetColumn(secondGrid, columnIndex);
                    }
                }
            }
        }

        private void MoveRow(Grid firstGrid, Grid secondGrid)
        {
            if (!IsSortHandle(firstGrid) || firstGrid.Name == secondGrid.Name)
            {
                return;
            }
            int row = Grid.GetRow(firstGrid);
            int otherRow = Grid.GetRow(secondGrid);
            if (row == otherRow)
            {
                return;
            }
            int count = gridPartsContainer.ColumnDefinitions.Count;
            List<Control> source = [.. gridPartsContainer.Children.OfType<Control>()];
            Grid grid = new();
            grid.RowDefinitions.Add(new RowDefinition
            {
                Height = GridLength.Auto
            });
            int i;
            for (i = 1; i < count; i++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = GridLength.Auto
                });
                Control? uIElement = source.FirstOrDefault(control => Grid.GetRow(control) == row && Grid.GetColumn(control) == i);
                if (uIElement != null)
                {
                    _ = gridPartsContainer.Children.Remove(uIElement);
                    grid.Children.Add(uIElement);
                    Grid.SetRow(uIElement, 0);
                    Grid.SetColumn(uIElement, i);
                }
            }
            List<Control> list = [.. grid.Children.OfType<Control>()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            if (row < otherRow)
            {
                int sourceRow;
                for (sourceRow = row + 1; sourceRow <= otherRow; sourceRow++)
                {
                    int destinationRow = sourceRow - 1;
                    List<Control> firstControls = [.. source.Where(control => Grid.GetRow(control) == destinationRow)];
                    if (firstControls != null && firstControls.Count != 0)
                    {
                        List<Control> secondControls = [.. source.Where(control => Grid.GetRow(control) == sourceRow)];
                        if (secondControls != null && secondControls.Count != 0)
                        {
                            FillRowCells(destinationRow, count, firstControls, secondControls);
                        }
                    }
                }
            }
            else
            {
                int previousRow;
                for (previousRow = row - 1; previousRow >= otherRow; previousRow--)
                {
                    int nextRowIndex = previousRow + 1;
                    List<Control> controls = [.. source.Where(control => Grid.GetRow(control) == nextRowIndex)];
                    if (controls != null && controls.Count != 0)
                    {
                        List<Control> otherSecondControls = [.. source.Where(control => Grid.GetRow(control) == previousRow)];
                        if (otherSecondControls != null && otherSecondControls.Count != 0)
                        {
                            FillRowCells(nextRowIndex, count, controls, otherSecondControls);
                        }
                    }
                }
            }
            List<Control> otherFirstControls = [.. source.Where(control => Grid.GetRow(control) == otherRow)];
            if (otherFirstControls != null && otherFirstControls.Count != 0)
            {
                FillRowCells(otherRow, count, otherFirstControls, list);
            }
        }

        private void FillRowCells(int rowIndex, int count, List<Control> firstControls, List<Control> secondControls)
        {
            int i;
            for (i = 1; i < count; i++)
            {
                Control? uIElement = firstControls.FirstOrDefault(control => Grid.GetColumn(control) == i);
                Control? otherElement = secondControls.FirstOrDefault(control => Grid.GetColumn(control) == i);
                if (uIElement == null && otherElement == null)
                {
                    continue;
                }
                Grid? grid = null;
                Grid? otherGrid = null;
                if (uIElement != null)
                {
                    grid = uIElement as Grid;
                }
                if (otherElement != null)
                {
                    otherGrid = otherElement as Grid;
                }
                if (grid != null && otherGrid != null)
                {
                    bool flag = IsEmptyCell(grid);
                    bool isEmptyCell = IsEmptyCell(otherGrid);
                    if ((!flag && !isEmptyCell) || (flag && !isEmptyCell))
                    {
                        if (otherGrid.Children[0] is not Border element)
                        {
                            break;
                        }
                        grid.Children.Clear();
                        otherGrid.Children.Clear();
                        grid.Children.Add(element);
                    }
                    else if (!flag && isEmptyCell)
                    {
                        grid.Children.Clear();
                        otherGrid.Children.Clear();
                    }
                }
                else if (grid != null && otherGrid == null)
                {
                    grid.Children.Clear();
                }
                else
                {
                    if (grid != null || otherGrid == null || IsEmptyCell(otherGrid))
                    {
                        continue;
                    }
                    Grid secondGrid = CreateDragGrid($"{PartGridPrefix}{rowIndex}{i}", otherGrid.Height, otherGrid.Width);
                    if (secondGrid != null)
                    {
                        ListenForPartPresses(secondGrid);
                        if (otherGrid.Children[0] is not Border secondElement)
                        {
                            break;
                        }
                        otherGrid.Children.Clear();
                        secondGrid.Children.Add(secondElement);
                        gridPartsContainer.Children.Add(secondGrid);
                        Grid.SetRow(secondGrid, rowIndex);
                        Grid.SetColumn(secondGrid, i);
                    }
                }
            }
        }

        private void SetFillPartsWithColor(bool isFillPartsWithColor)
        {
            SortConfiguration.IsFillPartsWithColor = isFillPartsWithColor;
        }

        private void SetSelectionColor(Color color)
        {
            if (SelectedPartsCollection == null || SelectedPartsCollection.Count == 0)
            {
                return;
            }
            UpdatedPartsColorDetailsCollection ??= [];
            for (int i = 0; i < SelectedPartsCollection.Count; i++)
            {
                Tuple<Grid, Border, UcPartPreview> tuple = SelectedPartsCollection[i];
                if (tuple != null)
                {
                    tuple.Item3.PartInfo.DrawingFillColor = color.ToString();
                    if (tuple.Item3.PartInfo.Part is CAMShapeTool camShapeTool)
                    {
                        camShapeTool.DrawingFillColor = color.ToString();
                    }
                    tuple.Item3.UpdatePartPreview();
                    UpdatedPartsColorDetailsCollection.Add(Tuple.Create(tuple.Item3.PartInfo.RequirePart().Id, color.ToString()));
                }
            }
            ClearSelection();
        }

        private static bool IsPartCell(Grid grid)
        {
            return grid != null && grid.Tag != null && !(grid.Tag.ToString() != PartGridTag);
        }

        private static bool IsSortHandle(Grid grid)
        {
            return grid != null && grid.Tag != null && (!(grid.Tag.ToString() != RowHandleTag) || !(grid.Tag.ToString() != ColumnHandleTag));
        }

        private static bool IsHandleOfKind(Grid? grid, bool isColumn)
        {
            if (grid == null)
            {
                return false;
            }
            if (grid.Tag == null)
            {
                return false;
            }
            string handleTag = isColumn ? ColumnHandleTag : RowHandleTag;
            return grid.Tag.ToString() == handleTag;
        }

        private static bool IsEmptyCell(Grid grid)
        {
            return grid == null || grid.Children == null || grid.Children.Count == 0;
        }

        private static bool AreDistinctPartCells(Grid firstGrid, Grid secondGrid)
        {
            return IsPartCell(firstGrid) && IsPartCell(secondGrid) && firstGrid.Name != secondGrid.Name;
        }

        private static Tuple<Grid, Border, UcPartPreview>? GetCellContent(Grid grid)
        {
            return grid != null && !IsEmptyCell(grid)
                ? grid.Children[0] is not Border border
                    ? null
                    : border.Child is not UcPartPreview item ? null : Tuple.Create(grid, border, item)
                : null;
        }

        private void StoreSortedParts()
        {
            if (gridPartsContainer == null || gridPartsContainer.RowDefinitions.Count == 0)
            {
                return;
            }
            List<Tuple<IPartInfo, int, int>> list = [];
            foreach (object otherChild in gridPartsContainer.Children)
            {
                if (otherChild is Grid grid && IsPartCell(grid) && !IsEmptyCell(grid) && grid.Children[0] is Border { Child: UcPartPreview child })
                {
                    list.Add(Tuple.Create(child.PartInfo, Grid.GetRow(grid), Grid.GetColumn(grid)));
                }
            }
            if (list != null && list.Count != 0)
            {
                SortedPartsCollection = [.. from entry in list
                                          orderby entry.Item2, entry.Item3
                                          select entry.Item1];
            }
        }

        private ContextMenu CreatePartContextMenu()
        {
            ContextMenu menu = new();
            MenuItem moveToTop = new() { Header = Resources["MoveToTop"] };
            moveToTop.Click += OnMoveToTopClick;
            MenuItem moveToLast = new() { Header = Resources["MoveToLast"] };
            moveToLast.Click += OnMoveToLastClick;
            ColorView colors = new()
            {
                Palette = new FluentColorPalette(),
                SelectedIndex = 2,
                IsColorSpectrumVisible = false,
                IsColorComponentsVisible = false,
                IsColorPreviewVisible = false,
                IsHexInputVisible = false,
                Color = Colors.Transparent
            };
            colors.ColorChanged += OnCpPartsColorGallerySelectedColorChanged;
            MenuItem partColor = new() { Header = Resources["PartColor"], IsEnabled = chkFillPartsWithColor.IsChecked == true };
            _ = partColor.Items.Add(new MenuItem { Header = colors, StaysOpenOnClick = true });
            _ = menu.Items.Add(moveToTop);
            _ = menu.Items.Add(moveToLast);
            _ = menu.Items.Add(new Separator());
            _ = menu.Items.Add(partColor);
            return menu;
        }
        private Grid? FindPartCell(IPartInfo? partInfo)
        {
            if (partInfo == null)
            {
                return null;
            }
            if (gridPartsContainer != null && gridPartsContainer.RowDefinitions.Count != 0)
            {
                foreach (object otherChild in gridPartsContainer.Children)
                {
                    if (otherChild is Grid grid && IsPartCell(grid) && !IsEmptyCell(grid) && grid.Children[0] is Border { Child: UcPartPreview child } && child.PartInfo == partInfo)
                    {
                        return grid;
                    }
                }
                return null;
            }
            return null;
        }

    }
}
