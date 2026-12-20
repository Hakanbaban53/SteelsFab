using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsCAM.CadCam.CAM.Parts;
namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class FrmSortPartsDialog : UserControl
    {
        private string string_0 = "partGrid";

        private string string_1 = "partBorder";

        private string string_2 = "PartGrid";

        private string string_3 = "cSortGrid";

        private string string_4 = "cSortBorder";

        private string string_5 = "CSortGrid";

        private string string_6 = "rSortGrid";

        private string string_7 = "rSortBorder";

        private string string_8 = "RSortGrid";

        private const double MinimumDragDistance = 4;
        private Grid dragSource;
        private IPointer dragPointer;

        public bool Accepted { get; private set; }
        internal event Action Finished;
        internal Action<EditPartQuantityForm> PresentEmbeddedEditPart { get; set; }
        private bool finished;

        private double double_0 = 190.0;

        private double double_1 = 145.0;

        private DateTime dateTime_0 = DateTime.MinValue;
        [CompilerGenerated]
        private bool bool_1;

        [CompilerGenerated]
        private Configuration configuration_0;

        [CompilerGenerated]
        private List<IPartInfo> list_0;

        [CompilerGenerated]
        private List<Tuple<int, IPartInfo>> list_1;

        [CompilerGenerated]
        private List<Tuple<string, string>> list_2;

        [CompilerGenerated]
        private List<IPartInfo> list_3;

        [CompilerGenerated]
        private List<Tuple<Grid, Border, UcPartPreview>> list_4;

        [CompilerGenerated]
        private List<Tuple<IPartInfo, string, int, bool>> list_5;

        [CompilerGenerated]
        private Canvas canvas_0;

        [CompilerGenerated]
        private bool bool_2;

        [CompilerGenerated]
        private Point point_0;

        [CompilerGenerated]
        private bool bool_3;

        public bool _InitialFilPartsWithColor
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

        private Configuration _Configuration
        {
            [CompilerGenerated]
            get
            {
                return configuration_0;
            }
            [CompilerGenerated]
            set
            {
                configuration_0 = value;
            }
        }

        private List<IPartInfo> _PartsCollection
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

        private List<Tuple<int, IPartInfo>> _DeletedPartsCollection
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

        private List<Tuple<string, string>> _UpdatedPartsColorDetailsCollection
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

        private List<IPartInfo> _SortedPartsCollection
        {
            [CompilerGenerated]
            get
            {
                return list_3;
            }
            [CompilerGenerated]
            set
            {
                list_3 = value;
            }
        }

        private List<Tuple<Grid, Border, UcPartPreview>> _SelectedPartsCollection
        {
            [CompilerGenerated]
            get
            {
                return list_4;
            }
            [CompilerGenerated]
            set
            {
                list_4 = value;
            }
        }

        private List<Tuple<IPartInfo, string, int, bool>> _InitialPartsDetailsCollection
        {
            [CompilerGenerated]
            get
            {
                return list_5;
            }
            [CompilerGenerated]
            set
            {
                list_5 = value;
            }
        }

        private Canvas _MovingCanvas
        {
            [CompilerGenerated]
            get
            {
                return canvas_0;
            }
            [CompilerGenerated]
            set
            {
                canvas_0 = value;
            }
        }

        private bool _DragStart
        {
            [CompilerGenerated]
            get
            {
                return bool_2;
            }
            [CompilerGenerated]
            set
            {
                bool_2 = value;
            }
        }

        private Point _DragStartPoint
        {
            [CompilerGenerated]
            get
            {
                return point_0;
            }
            [CompilerGenerated]
            set
            {
                point_0 = value;
            }
        }

        private bool _IsMinimumPartsQuantityExist
        {
            [CompilerGenerated]
            get
            {
                return bool_3;
            }
            [CompilerGenerated]
            set
            {
                bool_3 = value;
            }
        }

        public FrmSortPartsDialog() : this([], Configuration.GetConfiguration())
        {
        }

        public FrmSortPartsDialog(List<IPartInfo> list_6, Configuration configuration_1)
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmsortpartsdialog");
            _PartsCollection = list_6;
            _Configuration = configuration_1;
            _IsMinimumPartsQuantityExist = _PartsCollection != null && _PartsCollection.Count >= 6;
            chkFillPartsWithColor.IsChecked = _Configuration.IsFillPartsWithColor;
            int columns = Math.Min(_PartsCollection?.Count ?? 0, 6);
            Width = Math.Max(480, columns * double_1 + 82);
            method_17();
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
            method_16(_PartsCollection);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && PartsColorPicker.IsOpen)
            {
                PartsColorPicker.IsOpen = false;
                e.Handled = true;
                return;
            }
            if (e.Key == Key.A && e.KeyModifiers == KeyModifiers.Control)
            {
                method_39();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                if (_DragStart)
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

        private void WindowBase_PreviewMouseMove(object sender, PointerEventArgs e)
        {
            if (!_DragStart || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                return;
            }

            Point position = e.GetPosition(this);
            Vector distance = position - _DragStartPoint;
            if (dragPointer == null && (Math.Abs(distance.X) > MinimumDragDistance || Math.Abs(distance.Y) > MinimumDragDistance))
            {
                dragPointer = e.Pointer;
                dragPointer.Capture(this);
            }
            if (dragPointer != null)
            {
                method_35(position);
                method_14(e.GetPosition(PartsScroll));
                e.Handled = true;
            }
        }

        private void method_1(object sender, PointerPressedEventArgs e)
        {
            if (sender is not Grid grid || !method_56(grid) || method_59(grid) ||
                !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                return;
            }

            _DragStart = true;
            _DragStartPoint = e.GetPosition(this);
            dragSource = grid;
            bool controlPressed = e.KeyModifiers == KeyModifiers.Control;
            method_40(grid, controlPressed);
            if (_SelectedPartsCollection is { Count: > 1 })
            {
                if (!controlPressed)
                {
                    method_32();
                }
            }
            else
            {
                method_31(grid);
            }
        }

        private void FinishDrag(object sender, PointerReleasedEventArgs e)
        {
            if (!_DragStart || e.InitialPressMouseButton != MouseButton.Left)
            {
                return;
            }

            if (dragPointer == null)
            {
                _DragStart = false;
                dragSource = null;
                method_36();
                return;
            }

            Visual hit = gridPartsContainer.InputHitTest(e.GetPosition(gridPartsContainer)) as Visual;
            Grid target = hit?.GetSelfAndVisualAncestors().OfType<Grid>()
                .FirstOrDefault(grid => gridPartsContainer.Children.Contains(grid));
            IPointer pointer = dragPointer;
            dragPointer = null;
            try
            {
                if (target == null || dragSource == null)
                {
                    method_38();
                }
                else if (method_56(target))
                {
                    method_4(dragSource, target);
                }
                else
                {
                    method_9(dragSource, target);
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
            IPointer pointer = dragPointer;
            dragPointer = null;
            dragSource = null;
            if (_MovingCanvas != null)
            {
                method_38();
            }

            _DragStart = false;
            pointer?.Capture(null);
        }
        private void method_4(Grid grid_, Grid grid)
        {
            if (!_DragStart)
            {
                return;
            }
            {
                bool flag = method_56(grid_);
                bool flag2 = method_56(grid);
                if (flag && flag2)
                {
                    if (_SelectedPartsCollection != null && _SelectedPartsCollection.Count > 1)
                    {
                        method_49(grid_, grid);
                    }
                    else if (rbSwapParts.IsChecked.Value)
                    {
                        method_44(grid_, grid);
                    }
                    else
                    {
                        method_47(grid_, grid);
                    }
                }
                else if (!flag && flag2)
                {
                    if (rbSwapParts.IsChecked.Value)
                    {
                        if (method_58(grid_, bool_4: true))
                        {
                            method_45(grid_, grid);
                        }
                        else
                        {
                            method_46(grid_, grid);
                        }
                    }
                    else if (method_58(grid_, bool_4: true))
                    {
                        method_50(grid_, grid);
                    }
                    else
                    {
                        method_52(grid_, grid);
                    }
                }
            }
            method_37();
        }

        private void method_7(object sender, PointerPressedEventArgs e)
        {
            if (sender is Grid grid && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                _DragStart = true;
                _DragStartPoint = e.GetPosition(this);
                dragSource = grid;
                method_33(grid, grid.Name.Contains(string_3));
            }
        }
        private void method_9(Grid grid_, Grid grid)
        {
            if (!_DragStart)
            {
                return;
            }
            {
                bool flag = method_57(grid_);
                bool flag2 = method_57(grid);
                if (flag && flag2)
                {
                    if (rbSwapParts.IsChecked.Value)
                    {
                        if (method_58(grid_, bool_4: true))
                        {
                            method_45(grid_, grid);
                        }
                        else
                        {
                            method_46(grid_, grid);
                        }
                    }
                    else if (method_58(grid_, bool_4: true))
                    {
                        method_50(grid_, grid);
                    }
                    else
                    {
                        method_52(grid_, grid);
                    }
                }
            }
            _DragStart = false;
            method_43();
            method_36();
        }

        private void btnRestoreDefaults_Click(object sender, RoutedEventArgs e)
        {
            method_22();
        }

        private void btnApply_Click(object sender, RoutedEventArgs e)
        {
            method_64();
            Configuration.Save(_Configuration);
            Configuration.ReadAndUpdateLastJobConfig();
            Accepted = true;
            Finish();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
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
                method_21();
            }

            Finished?.Invoke();
        }

        private void chkFillPartsWithColor_Checked(object sender, RoutedEventArgs e)
        {
            if (_Configuration == null)
            {
                return;
            }

            method_54(chkFillPartsWithColor.IsChecked == true);
            method_20();
        }
        private void method_12(object sender, RoutedEventArgs e)
        {
            method_48(bool_4: true);
        }

        private void method_13(object sender, RoutedEventArgs e)
        {
            method_48(bool_4: false);
        }

        private void method_14(Point position)
        {
            if ((DateTime.UtcNow - dateTime_0).TotalMilliseconds < 20)
            {
                return;
            }

            dateTime_0 = DateTime.UtcNow;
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

        private void cpPartsColorGallery_SelectedColorChanged(object sender, ColorChangedEventArgs e)
        {
            if (sender == cpPartsColorGallery && !PartsColorPicker.IsOpen)
            {
                return;
            }

            method_55(e.NewColor);
            if (sender == cpPartsColorGallery)
            {
                PartsColorPicker.IsOpen = false;
                cpPartsColor.Focus();
            }
            else
            {
                gridPartsContainer.ContextMenu?.Close();
            }
        }

        private void gridPartsContainer_ContextMenuOpening(object sender, ContextRequestedEventArgs e)
        {
            if (_SelectedPartsCollection is { Count: > 0 })
            {
                ContextMenu menu = method_65();
                gridPartsContainer.ContextMenu = menu;
                menu.Open(gridPartsContainer);
            }
            e.Handled = true;
        }
        private void method_15(IPartInfo ipartInfo_0)
        {
            if (ipartInfo_0 == null)
            {
                return;
            }
            Grid grid = method_66(ipartInfo_0);
            if (grid == null)
            {
                return;
            }
            Tuple<Grid, Border, UcPartPreview> tuple_0 = method_63(grid);
            if (tuple_0 == null)
            {
                return;
            }
            if (_DeletedPartsCollection == null)
            {
                _DeletedPartsCollection = new List<Tuple<int, IPartInfo>>();
            }
            if (_DeletedPartsCollection.Exists((Tuple<int, IPartInfo> tuple2) => tuple2.Item2 == tuple_0.Item3.PartInfo))
            {
                return;
            }
            int item = _PartsCollection.IndexOf(tuple_0.Item3.PartInfo);
            _DeletedPartsCollection.Add(Tuple.Create(item, tuple_0.Item3.PartInfo));
            _DeletedPartsCollection = (from result in _DeletedPartsCollection
                                       orderby result.Item1 descending
                                       select result).ToList();
            _PartsCollection.Remove(tuple_0.Item3.PartInfo);
            grid.Children.Clear();
            List<IPartInfo> list = new();
            foreach (object child in gridPartsContainer.Children)
            {
                if (!(child is Grid) || !(child is Grid grid_) || !method_56(grid_))
                {
                    continue;
                }
                Tuple<Grid, Border, UcPartPreview> tuple = method_63(grid_);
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
                method_16(list);
            }
        }

        public List<IPartInfo> GetSortedPartsCollection()
        {
            return _SortedPartsCollection;
        }

        public List<IPartInfo> GetDeletedPartsCollection()
        {
            if (_DeletedPartsCollection != null && _DeletedPartsCollection.Count != 0)
            {
                return _DeletedPartsCollection.Select((Tuple<int, IPartInfo> tuple_0) => tuple_0.Item2).ToList();
            }
            return null;
        }

        public List<Tuple<string, string>> GetUpdatedPartsColorCollection()
        {
            if (_UpdatedPartsColorDetailsCollection != null && _UpdatedPartsColorDetailsCollection.Count != 0)
            {
                return _UpdatedPartsColorDetailsCollection;
            }
            return null;
        }

        private void method_16(List<IPartInfo> list_6)
        {
            if (_SelectedPartsCollection != null)
            {
                _SelectedPartsCollection.Clear();
            }
            gridPartsContainer.Children.Clear();
            gridPartsContainer.RowDefinitions.Clear();
            method_18(list_6);
            method_19();
            method_30();
        }

        private void method_17()
        {
            if (_PartsCollection == null || _PartsCollection.Count == 0)
            {
                return;
            }
            if (_InitialPartsDetailsCollection == null)
            {
                _InitialPartsDetailsCollection = new List<Tuple<IPartInfo, string, int, bool>>();
            }
            for (int i = 0; i < _PartsCollection.Count; i++)
            {
                IPartInfo partInfo = _PartsCollection[i];
                if (partInfo != null)
                {
                    _InitialPartsDetailsCollection.Add(Tuple.Create(partInfo, partInfo.DrawingFillColor, partInfo.TotalParts, partInfo.Exclude));
                }
            }
            _InitialFilPartsWithColor = _Configuration.IsFillPartsWithColor;
        }

        private void method_18(List<IPartInfo> list_6)
        {
            if (list_6 == null)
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
                for (int i = 0; i < list_6.Count; i++)
                {
                    IPartInfo partInfo = list_6[i];
                    if (partInfo != null)
                    {
                        UcPartPreview ucPartPreview = method_26(partInfo, bool_4: true);
                        if (ucPartPreview != null)
                        {
                            int num2 = gridPartsContainer.RowDefinitions.Count - 1;
                            if (num2 < 0)
                            {
                                num2 = 0;
                            }
                            Grid grid = method_23($"{string_0}{num2}{i}", ucPartPreview.Height, ucPartPreview.Width);
                            if (grid != null)
                            {
                                method_28(grid);
                                Border border = method_25($"{string_1}{i}", "BorderStyle");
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

        private void method_19()
        {
            if (_PartsCollection == null)
            {
                return;
            }
            Dispatcher.UIThread.Invoke(() =>
            {
                int count = gridPartsContainer.RowDefinitions.Count;
                int num2 = gridPartsContainer.ColumnDefinitions.Count;
                if (!_IsMinimumPartsQuantityExist)
                {
                    num2 = _PartsCollection.Count + 1;
                }
                for (int i = 1; i < num2; i++)
                {
                    Grid grid = method_24($"{string_3}0{i}");
                    if (grid != null)
                    {
                        grid.Tag = string_5;
                        method_29(grid);
                        Border border = method_25($"{string_4}0{i}", "BorderVSortStyle");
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
                    Grid grid2 = method_24($"{string_6}0{j}");
                    if (grid2 != null)
                    {
                        grid2.Tag = string_8;
                        method_29(grid2);
                        Border border2 = method_25($"{string_7}0{j}", "BorderHSortStyle");
                        if (border2 != null)
                        {
                            Path image2 = CreateSortHandleArrow(column: false);
                            if (image2 != null)
                            {
                                border2.Child = image2;
                                grid2.Children.Add(border2);
                                gridPartsContainer.Children.Add(grid2);
                                Grid.SetRow(grid2, j);
                                Grid.SetColumn(grid2, 0);
                            }
                        }
                    }
                }
            });
        }

        private void method_20()
        {
            if (gridPartsContainer == null || gridPartsContainer.RowDefinitions.Count == 0)
            {
                return;
            }
            foreach (object child2 in gridPartsContainer.Children)
            {
                if (child2 is Grid && child2 is Grid grid && method_56(grid) && !method_59(grid) && grid.Children[0] is Border { Child: UcPartPreview child })
                {
                    string drawingFillColor = child.PartInfo.DrawingFillColor;
                    child.PartInfo.DrawingFillColor = drawingFillColor;
                    if (child.PartInfo.Part is CAMShapeTool)
                    {
                        (child.PartInfo.Part as CAMShapeTool).DrawingFillColor = drawingFillColor;
                    }
                    child.FillPart = _Configuration.IsFillPartsWithColor;
                    child.UpdatePartPreview();
                }
            }
        }

        private void method_21()
        {
            if (_InitialPartsDetailsCollection == null)
            {
                return;
            }

            chkFillPartsWithColor.IsChecked = _InitialFilPartsWithColor;
            _PartsCollection.Clear();
            foreach (Tuple<IPartInfo, string, int, bool> snapshot in _InitialPartsDetailsCollection)
            {
                IPartInfo part = snapshot.Item1;
                part.DrawingFillColor = snapshot.Item2;
                if (part.Part is CAMShapeTool shape)
                {
                    shape.DrawingFillColor = snapshot.Item2;
                }
                part.TotalParts = snapshot.Item3;
                part.Exclude = snapshot.Item4;
                _PartsCollection.Add(part);
            }
            _DeletedPartsCollection?.Clear();
            _UpdatedPartsColorDetailsCollection?.Clear();
            _SortedPartsCollection = null;
            method_54(_InitialFilPartsWithColor);
        }

        private void method_22()
        {
            if (_InitialPartsDetailsCollection != null)
            {
                method_21();
                method_16(_PartsCollection);
            }
        }

        private Grid method_23(string string_9, double double_2, double double_3)
        {
            Grid grid = new();
            grid.Name = string_9;
            grid.Background = Brushes.Transparent;
            grid.MinHeight = double_0;
            grid.MinWidth = double_1;
            grid.Height = double_2;
            grid.Width = double_3;
            grid.Tag = string_2;
            grid.HorizontalAlignment = HorizontalAlignment.Stretch;
            grid.VerticalAlignment = VerticalAlignment.Stretch;
            return grid;
        }

        private Grid method_24(string string_9)
        {
            Grid grid = new();
            grid.Name = string_9;
            grid.Background = Brushes.Transparent;
            grid.Cursor = new Cursor(StandardCursorType.Hand);
            grid.HorizontalAlignment = HorizontalAlignment.Stretch;
            grid.VerticalAlignment = VerticalAlignment.Stretch;
            return grid;
        }

        private Border method_25(string string_9, string string_10)
        {
            Border border = new();
            border.Name = string_9;
            switch (string_10)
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

        private UcPartPreview method_26(IPartInfo ipartInfo_0, bool bool_4)
        {
            UcPartPreview ucPartPreview = new(ipartInfo_0, 100.0, 100.0, showTitle: true, showSize: true, showQuantity: true)
            {
                FillPart = _Configuration.IsFillPartsWithColor,
                PresentEmbeddedEditPart = PresentEmbeddedEditPart
            };
            if (ucPartPreview != null)
            {
                ucPartPreview.Margin = new Thickness(2.0);
                ucPartPreview.DeletePart += method_15;
                if (bool_4)
                {
                    ucPartPreview.Cursor = new Cursor(StandardCursorType.Hand);
                }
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

        private void method_28(Grid grid_0) =>
            grid_0.AddHandler(PointerPressedEvent, method_1, RoutingStrategies.Tunnel);

        private void method_29(Grid grid_0) =>
            grid_0.AddHandler(PointerPressedEvent, method_7, RoutingStrategies.Tunnel);
        private void method_30()
        {
            if (_MovingCanvas == null)
            {
                _MovingCanvas = new Canvas { IsHitTestVisible = false, ZIndex = int.MaxValue };
            }
            _MovingCanvas.IsVisible = false;
            gridPartsContainer.Children.Add(_MovingCanvas);
            Grid.SetRow(_MovingCanvas, 0);
            Grid.SetColumn(_MovingCanvas, 0);
        }

        private void method_31(Grid grid_0)
        {
            if (grid_0 == null || !method_56(grid_0) || !(grid_0.Children[0] is Border { Child: UcPartPreview child }))
            {
                return;
            }
            UcPartPreview ucPartPreview = method_26(child.PartInfo, bool_4: false);
            if (ucPartPreview == null)
            {
                return;
            }
            Grid grid = method_23("movingPartGrid", grid_0.Bounds.Height, grid_0.Bounds.Width);
            if (grid != null)
            {
                Border border2 = method_25("movingPartBorder", "BorderStyle");
                if (border2 != null)
                {
                    border2.Classes.Set("selected", true);
                    border2.Child = ucPartPreview;
                    grid.Children.Add(border2);
                    method_34(grid);
                }
            }
        }

        private void method_32()
        {
            if (_SelectedPartsCollection == null || _SelectedPartsCollection.Count == 0 || _SelectedPartsCollection.Count == _PartsCollection.Count)
            {
                return;
            }
            List<int> list = _SelectedPartsCollection.Select((Tuple<Grid, Border, UcPartPreview> tuple_0) => Grid.GetRow(tuple_0.Item1)).ToList();
            List<int> list2 = _SelectedPartsCollection.Select((Tuple<Grid, Border, UcPartPreview> tuple_0) => Grid.GetColumn(tuple_0.Item1)).ToList();
            list.Sort();
            list2.Sort();
            int count = gridPartsContainer.RowDefinitions.Count;
            int count2 = gridPartsContainer.ColumnDefinitions.Count;
            Grid grid = new();
            grid.IsHitTestVisible = false;
            Grid grid2 = grid;
            for (int num = 0; num < count2; num++)
            {
                grid2.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = GridLength.Auto
                });
            }
            for (int num2 = 0; num2 < count; num2++)
            {
                grid2.RowDefinitions.Add(new RowDefinition
                {
                    Height = GridLength.Auto
                });
            }
            for (int num3 = 0; num3 < _SelectedPartsCollection.Count; num3++)
            {
                Grid item = _SelectedPartsCollection[num3].Item1;
                if (item == null)
                {
                    continue;
                }
                int row = Grid.GetRow(item);
                int column = Grid.GetColumn(item);
                if (!(item.Children[0] is Border { Child: UcPartPreview child }))
                {
                    continue;
                }
                UcPartPreview ucPartPreview = method_26(child.PartInfo, bool_4: false);
                if (ucPartPreview == null)
                {
                    continue;
                }
                Grid grid3 = method_23($"movingPartGrid{num3}", item.Bounds.Height, item.Bounds.Width);
                if (grid3 != null)
                {
                    Border border2 = method_25("movingPartBorder", "BorderStyle");
                    if (border2 != null)
                    {
                        border2.Classes.Set("selected", true);
                        border2.Child = ucPartPreview;
                        grid3.Children.Add(border2);
                        grid3.IsHitTestVisible = false;
                        grid2.Children.Add(grid3);
                        Grid.SetRow(grid3, row);
                        Grid.SetColumn(grid3, column);
                    }
                }
            }
            method_34(grid2);
        }

        private void method_33(Grid grid_0, bool bool_4)
        {
            if (grid_0 == null || !method_57(grid_0))
            {
                return;
            }
            List<Control> list = null;
            list = (!bool_4) ? (from uielement_0 in gridPartsContainer.Children.OfType<Control>()
                                where Grid.GetRow(uielement_0) == Grid.GetRow(grid_0)
                                select uielement_0).ToList() : (from uielement_0 in gridPartsContainer.Children.OfType<Control>()
                                                                where Grid.GetColumn(uielement_0) == Grid.GetColumn(grid_0)
                                                                select uielement_0).ToList();
            if (list == null || list.Count == 0)
            {
                return;
            }
            int row = Grid.GetRow(grid_0);
            int column = Grid.GetColumn(grid_0);
            Grid grid = new();
            grid.IsHitTestVisible = false;
            Grid grid2 = grid;
            if (bool_4)
            {
                grid2.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = GridLength.Auto
                });
            }
            else
            {
                grid2.RowDefinitions.Add(new RowDefinition
                {
                    Height = GridLength.Auto
                });
            }
            for (int num = 0; num < list.Count; num++)
            {
                if (!(list[num] is Grid grid3) || !method_56(grid3))
                {
                    continue;
                }
                if (grid3.Children.Count > 0)
                {
                    if (!(grid3.Children[0] is Border { Child: UcPartPreview child }))
                    {
                        continue;
                    }
                    UcPartPreview ucPartPreview = method_26(child.PartInfo, bool_4: false);
                    if (ucPartPreview == null)
                    {
                        continue;
                    }
                    string string_ = $"movingPartGrid{Grid.GetRow(grid3)}{column}";
                    if (!bool_4)
                    {
                        string_ = $"movingPartGrid{row}{Grid.GetColumn(grid3)}";
                    }
                    Grid grid4 = method_23(string_, grid3.Bounds.Height, grid3.Bounds.Width);
                    if (grid4 == null)
                    {
                        continue;
                    }
                    Border border2 = method_25("movingPartBorder", "BorderStyle");
                    if (border2 != null)
                    {
                        border2.Classes.Set("selected", true);
                        border2.Child = ucPartPreview;
                        grid4.Children.Add(border2);
                        grid4.IsHitTestVisible = false;
                        if (bool_4)
                        {
                            grid2.RowDefinitions.Add(new RowDefinition
                            {
                                Height = GridLength.Auto
                            });
                            grid2.Children.Add(grid4);
                            Grid.SetRow(grid4, grid2.RowDefinitions.Count - 1);
                            Grid.SetColumn(grid4, 0);
                        }
                        else
                        {
                            grid2.ColumnDefinitions.Add(new ColumnDefinition
                            {
                                Width = GridLength.Auto
                            });
                            grid2.Children.Add(grid4);
                            Grid.SetRow(grid4, 0);
                            Grid.SetColumn(grid4, grid2.ColumnDefinitions.Count - 1);
                        }
                    }
                    continue;
                }
                string string_2 = $"movingPartGrid{Grid.GetRow(grid3)}{column}";
                if (!bool_4)
                {
                    string_2 = $"movingPartGrid{row}{Grid.GetColumn(grid3)}";
                }
                Grid grid5 = method_23(string_2, grid3.Bounds.Height, grid3.Bounds.Width);
                if (grid5 != null)
                {
                    grid5.IsHitTestVisible = false;
                    if (bool_4)
                    {
                        grid2.RowDefinitions.Add(new RowDefinition
                        {
                            Height = GridLength.Auto
                        });
                        grid2.Children.Add(grid5);
                        Grid.SetRow(grid5, grid2.RowDefinitions.Count - 1);
                        Grid.SetColumn(grid5, 0);
                    }
                    else
                    {
                        grid2.ColumnDefinitions.Add(new ColumnDefinition
                        {
                            Width = GridLength.Auto
                        });
                        grid2.Children.Add(grid5);
                        Grid.SetRow(grid5, 0);
                        Grid.SetColumn(grid5, grid2.ColumnDefinitions.Count - 1);
                    }
                }
            }
            method_34(grid2);
        }

        private void method_34(Grid grid_0)
        {
            grid_0.IsHitTestVisible = false;
            _MovingCanvas.Children.Clear();
            _MovingCanvas.Children.Add(grid_0);
            grid_0.ZIndex = int.MaxValue;
        }

        private void method_35(Point point_1)
        {
            if (_MovingCanvas.Children.Count == 0)
            {
                return;
            }
            Control uIElement = _MovingCanvas.Children[0];
            if (uIElement != null)
            {
                Point point = _MovingCanvas.TranslatePoint(default, this).GetValueOrDefault();
                if (!_MovingCanvas.IsVisible)
                {
                    _MovingCanvas.IsVisible = true;
                }
                Canvas.SetLeft(uIElement, point_1.X - point.X);
                Canvas.SetTop(uIElement, point_1.Y - point.Y);
            }
        }

        private void method_36()
        {
            _MovingCanvas.Children.Clear();
            _MovingCanvas.IsVisible = false;
            gridPartsContainer.Children.Remove(_MovingCanvas);
            gridPartsContainer.Children.Add(_MovingCanvas);
            Grid.SetRow(_MovingCanvas, 0);
            Grid.SetColumn(_MovingCanvas, 0);
        }

        private void method_37()
        {
            _DragStart = false;
            method_43();
            method_36();
        }

        private void method_38()
        {
            _DragStart = false;
            method_43();
            method_36();
        }

        private void method_39()
        {
            if (gridPartsContainer == null || gridPartsContainer.RowDefinitions.Count == 0)
            {
                return;
            }
            if (_SelectedPartsCollection == null)
            {
                _SelectedPartsCollection = new List<Tuple<Grid, Border, UcPartPreview>>();
            }
            method_43();
            foreach (object child in gridPartsContainer.Children)
            {
                if (child is Grid && child is Grid grid_ && method_56(grid_))
                {
                    Tuple<Grid, Border, UcPartPreview> tuple = method_63(grid_);
                    if (tuple != null)
                    {
                        method_42(tuple);
                    }
                }
            }
        }

        private void method_40(Grid grid_0, bool controlPressed)
        {
            Tuple<Grid, Border, UcPartPreview> tuple_0 = method_63(grid_0);
            if (tuple_0 == null)
            {
                return;
            }
            if (_SelectedPartsCollection == null)
            {
                _SelectedPartsCollection = new List<Tuple<Grid, Border, UcPartPreview>>();
            }
            if (controlPressed)
            {
                Tuple<Grid, Border, UcPartPreview> tuple = _SelectedPartsCollection.FirstOrDefault((Tuple<Grid, Border, UcPartPreview> tuple2) => tuple2.Item1.Name == tuple_0.Item1.Name);
                if (tuple != null)
                {
                    tuple.Item2.Classes.Set("selected", false);
                    _SelectedPartsCollection.Remove(tuple);
                    return;
                }
            }
            else
            {
                if (_SelectedPartsCollection.Count > 1 && _SelectedPartsCollection.Exists((Tuple<Grid, Border, UcPartPreview> tuple2) => tuple2.Item1.Name == tuple_0.Item1.Name))
                {
                    return;
                }
                method_43();
            }
            method_42(tuple_0);
        }

        private void method_42(Tuple<Grid, Border, UcPartPreview> tuple_0)
        {
            if (tuple_0 != null && _SelectedPartsCollection != null)
            {
                tuple_0.Item2.Classes.Set("selected", true);
                _SelectedPartsCollection.Add(tuple_0);
            }
        }

        private void method_43()
        {
            if (_SelectedPartsCollection == null || _SelectedPartsCollection.Count == 0)
            {
                return;
            }
            for (int i = 0; i < _SelectedPartsCollection.Count; i++)
            {
                Tuple<Grid, Border, UcPartPreview> tuple = _SelectedPartsCollection[i];
                if (tuple != null)
                {
                    tuple.Item2.Classes.Set("selected", false);
                }
            }
            _SelectedPartsCollection.Clear();
        }

        private void method_44(Grid grid_0, Grid grid_1)
        {
            if (!method_60(grid_0, grid_1))
            {
                return;
            }
            bool flag = method_59(grid_0);
            bool flag2 = method_59(grid_1);
            if (!flag && !flag2)
            {
                if (grid_0.Children[0] is Border element && grid_1.Children[0] is Border element2)
                {
                    grid_0.Children.Clear();
                    grid_1.Children.Clear();
                    grid_0.Children.Add(element2);
                    grid_1.Children.Add(element);
                }
            }
            else if (!flag && flag2)
            {
                if (grid_0.Children[0] is Border element3)
                {
                    grid_0.Children.Clear();
                    grid_1.Children.Clear();
                    grid_1.Children.Add(element3);
                }
            }
            else if (flag && !flag2 && grid_1.Children[0] is Border element4)
            {
                grid_0.Children.Clear();
                grid_1.Children.Clear();
                grid_0.Children.Add(element4);
            }
        }

        private void method_45(Grid grid_0, Grid grid_1)
        {
            if (!method_57(grid_0) || grid_0.Name == grid_1.Name)
            {
                return;
            }
            int int_0 = Grid.GetColumn(grid_0);
            int int_1 = Grid.GetColumn(grid_1);
            if (int_0 == int_1)
            {
                return;
            }
            List<Control> list = (from uielement_0 in gridPartsContainer.Children.OfType<Control>()
                                  where Grid.GetColumn(uielement_0) == int_0
                                  select uielement_0).ToList();
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<Control> list2 = (from uielement_0 in gridPartsContainer.Children.OfType<Control>()
                                   where Grid.GetColumn(uielement_0) == int_1
                                   select uielement_0).ToList();
            if (list2 == null || list2.Count == 0)
            {
                return;
            }
            if (list2.Count > list.Count)
            {
                int_0 = Grid.GetColumn(grid_1);
                int_1 = Grid.GetColumn(grid_0);
                List<Control> list3 = list;
                list = list2;
                list2 = list3;
            }
            foreach (Control item in list)
            {
                if (item == null || !(item is Grid grid) || !method_56(grid))
                {
                    continue;
                }
                int int_2 = Grid.GetRow(item);
                Control uIElement = list2.FirstOrDefault((Control uielement_0) => Grid.GetRow(uielement_0) == int_2);
                if (uIElement == null)
                {
                    if (!(grid.Children[0] is Border element))
                    {
                        break;
                    }
                    Grid grid2 = method_23($"{string_0}{int_2}{int_1}", grid.Height, grid.Width);
                    if (grid2 != null)
                    {
                        method_28(grid2);
                        grid.Children.Clear();
                        grid2.Children.Add(element);
                        gridPartsContainer.Children.Add(grid2);
                        Grid.SetRow(grid2, int_2);
                        Grid.SetColumn(grid2, int_1);
                    }
                }
                else if (uIElement is Grid grid3 && method_56(grid3))
                {
                    method_44(grid, grid3);
                }
            }
        }

        private void method_46(Grid grid_0, Grid grid_1)
        {
            if (!method_57(grid_0) || grid_0.Name == grid_1.Name)
            {
                return;
            }
            int int_0 = Grid.GetRow(grid_0);
            int int_1 = Grid.GetRow(grid_1);
            if (int_0 == int_1)
            {
                return;
            }
            List<Control> list = (from uielement_0 in gridPartsContainer.Children.OfType<Control>()
                                  where Grid.GetRow(uielement_0) == int_0
                                  select uielement_0).ToList();
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<Control> list2 = (from uielement_0 in gridPartsContainer.Children.OfType<Control>()
                                   where Grid.GetRow(uielement_0) == int_1
                                   select uielement_0).ToList();
            if (list2 == null || list2.Count == 0)
            {
                return;
            }
            if (list2.Count > list.Count)
            {
                int num = int_0;
                int_0 = int_1;
                int_1 = num;
                List<Control> list3 = list;
                list = list2;
                list2 = list3;
            }
            foreach (Control item in list)
            {
                if (item == null || !(item is Grid grid) || !method_56(grid))
                {
                    continue;
                }
                int int_2 = Grid.GetColumn(item);
                Control uIElement = list2.FirstOrDefault((Control uielement_0) => Grid.GetColumn(uielement_0) == int_2);
                if (uIElement == null)
                {
                    if (!(grid.Children[0] is Border element))
                    {
                        break;
                    }
                    Grid grid2 = method_23($"{string_0}{int_1}{int_2}", grid.Height, grid.Width);
                    if (grid2 != null)
                    {
                        method_28(grid2);
                        grid.Children.Clear();
                        grid2.Children.Add(element);
                        gridPartsContainer.Children.Add(grid2);
                        Grid.SetRow(grid2, int_1);
                        Grid.SetColumn(grid2, int_2);
                    }
                }
                else if (uIElement is Grid grid3 && method_56(grid3))
                {
                    method_44(grid, grid3);
                }
            }
        }

        private void method_47(Grid grid_0, Grid grid_1)
        {
            if (!method_60(grid_0, grid_1))
            {
                return;
            }
            int row = Grid.GetRow(grid_0);
            int column = Grid.GetColumn(grid_0);
            int row2 = Grid.GetRow(grid_1);
            int column2 = Grid.GetColumn(grid_1);
            bool flag = false;
            bool flag2 = false;
            if (row < row2)
            {
                flag = true;
                flag2 = true;
            }
            else if (row > row2)
            {
                flag = false;
                flag2 = false;
            }
            else if (row == row2)
            {
                flag = false;
                flag2 = (column < column2) ? true : false;
            }
            int count = gridPartsContainer.ColumnDefinitions.Count;
            IEnumerable<Control> source = gridPartsContainer.Children.Cast<Control>();
            if (!(grid_0.Children[0] is Border element))
            {
                return;
            }
            int int_0 = row;
            int int_1 = column;
            bool flag3 = true;
            while (true)
            {
                if (flag3)
                {
                    int int_2 = -1;
                    int int_3 = -1;
                    if (flag && flag2)
                    {
                        int_2 = int_0;
                        int_3 = int_1 + 1;
                        if (int_3 >= count)
                        {
                            int_2 = int_0 + 1;
                            int_3 = 1;
                        }
                    }
                    else if (!flag && !flag2)
                    {
                        int_2 = int_0;
                        int_3 = int_1 - 1;
                        if (int_3 < 1)
                        {
                            int_2 = int_0 - 1;
                            int_3 = count - 1;
                        }
                    }
                    else if (!flag)
                    {
                        int_2 = int_0;
                        if (flag2)
                        {
                            int_3 = int_1 + 1;
                        }
                        else
                        {
                            int_3 = int_1 - 1;
                        }
                    }
                    Control uIElement = source.FirstOrDefault((Control uielement_0) => uielement_0 is Grid && Grid.GetRow(uielement_0) == int_0 && Grid.GetColumn(uielement_0) == int_1);
                    if (uIElement == null)
                    {
                        int_0 = int_2;
                        int_1 = int_3;
                        if (int_0 == row2 && int_1 == column2)
                        {
                            flag3 = false;
                        }
                    }
                    else if (uIElement is Grid grid && method_56(grid))
                    {
                        Control uIElement2 = source.FirstOrDefault((Control uielement_0) => uielement_0 is Grid && Grid.GetRow(uielement_0) == int_2 && Grid.GetColumn(uielement_0) == int_3);
                        if (uIElement2 == null)
                        {
                            int_0 = int_2;
                            int_1 = int_3;
                            if (int_0 == row2 && int_1 == column2)
                            {
                                flag3 = false;
                            }
                        }
                        else if (uIElement2 is Grid grid2 && method_56(grid2))
                        {
                            if (!method_59(grid2))
                            {
                                if (!(grid2.Children[0] is Border element2))
                                {
                                    break;
                                }
                                grid2.Children.Clear();
                                grid.Children.Clear();
                                grid.Children.Add(element2);
                            }
                            else
                            {
                                grid2.Children.Clear();
                                grid.Children.Clear();
                            }
                            int_0 = int_2;
                            int_1 = int_3;
                            if (int_0 == row2 && int_1 == column2)
                            {
                                flag3 = false;
                            }
                        }
                        else
                        {
                            int_0 = int_2;
                            int_1 = int_3;
                            if (int_0 == row2 && int_1 == column2)
                            {
                                flag3 = false;
                            }
                        }
                    }
                    else
                    {
                        int_0 = int_2;
                        int_1 = int_3;
                        if (int_0 == row2 && int_1 == column2)
                        {
                            flag3 = false;
                        }
                    }
                    continue;
                }
                grid_1.Children.Clear();
                grid_1.Children.Add(element);
                break;
            }
        }

        private void method_48(bool bool_4)
        {
            if (_SelectedPartsCollection == null || _SelectedPartsCollection.Count == 0 || _SelectedPartsCollection.Count == _PartsCollection.Count)
            {
                return;
            }
            List<IPartInfo> list = new();
            foreach (object child in gridPartsContainer.Children)
            {
                if (!(child is Grid) || !(child is Grid grid_) || !method_56(grid_))
                {
                    continue;
                }
                Tuple<Grid, Border, UcPartPreview> tuple = method_63(grid_);
                if (tuple != null)
                {
                    IPartInfo ipartInfo_0 = tuple.Item3.PartInfo;
                    if (ipartInfo_0 != null && !_SelectedPartsCollection.Exists((Tuple<Grid, Border, UcPartPreview> tuple_0) => tuple_0.Item3.PartInfo == ipartInfo_0))
                    {
                        list.Add(tuple.Item3.PartInfo);
                    }
                }
            }
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<IPartInfo> list2 = _SelectedPartsCollection.Select((Tuple<Grid, Border, UcPartPreview> tuple_0) => tuple_0.Item3.PartInfo).ToList();
            if (list2 != null && list2.Count != 0)
            {
                if (bool_4)
                {
                    list.InsertRange(0, list2);
                }
                else
                {
                    list.AddRange(list2);
                }
                method_16(list);
            }
        }

        private void method_49(Grid grid_0, Grid grid_1)
        {
            if (_SelectedPartsCollection == null || _SelectedPartsCollection.Count == 0 || _SelectedPartsCollection.Count == _PartsCollection.Count || !method_60(grid_0, grid_1))
            {
                return;
            }
            bool flag = true;
            List<IPartInfo> list = new();
            List<IPartInfo> list2 = new();
            foreach (object child in gridPartsContainer.Children)
            {
                if (!(child is Grid) || !(child is Grid grid) || !method_56(grid))
                {
                    continue;
                }
                if (grid.Name == grid_1.Name)
                {
                    flag = false;
                }
                Tuple<Grid, Border, UcPartPreview> tuple = method_63(grid);
                if (tuple == null)
                {
                    if (flag)
                    {
                        list.Add(null);
                    }
                    else
                    {
                        list.Add(null);
                    }
                    continue;
                }
                IPartInfo ipartInfo_0 = tuple.Item3.PartInfo;
                if (ipartInfo_0 != null && !_SelectedPartsCollection.Exists((Tuple<Grid, Border, UcPartPreview> tuple_0) => tuple_0.Item3.PartInfo == ipartInfo_0))
                {
                    if (flag)
                    {
                        list.Add(tuple.Item3.PartInfo);
                    }
                    else
                    {
                        list2.Add(tuple.Item3.PartInfo);
                    }
                }
            }
            if ((list != null && list.Count != 0) || (list2 != null && list2.Count != 0))
            {
                List<IPartInfo> list_0 = new();
                if (list != null && list.Count > 0)
                {
                    list_0.AddRange(list);
                }
                _SelectedPartsCollection.ForEach((Tuple<Grid, Border, UcPartPreview> tuple_0) =>
                {
                    list_0.Add(tuple_0.Item3.PartInfo);
                });
                if (list2 != null && list2.Count > 0)
                {
                    list_0.AddRange(list2);
                }
                list_0.RemoveAll((IPartInfo partInfo) => partInfo == null);
                method_16(list_0);
            }
        }

        private void method_50(Grid grid_0, Grid grid_1)
        {
            if (!method_57(grid_0) || grid_0.Name == grid_1.Name)
            {
                return;
            }
            int int_0 = Grid.GetColumn(grid_0);
            int int_1 = Grid.GetColumn(grid_1);
            if (int_0 == int_1)
            {
                return;
            }
            int count = gridPartsContainer.RowDefinitions.Count;
            List<Control> source = gridPartsContainer.Children.OfType<Control>().ToList();
            Grid grid = new();
            grid?.ColumnDefinitions.Add(new ColumnDefinition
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
                Control uIElement = source.FirstOrDefault((Control uielement_0) => Grid.GetRow(uielement_0) == i && Grid.GetColumn(uielement_0) == int_0);
                if (uIElement != null)
                {
                    gridPartsContainer.Children.Remove(uIElement);
                    grid.Children.Add(uIElement);
                    Grid.SetRow(uIElement, i);
                    Grid.SetColumn(uIElement, 0);
                }
            }
            List<Control> list = grid.Children.OfType<Control>().ToList();
            if (list == null || list.Count == 0)
            {
                return;
            }
            if (int_0 < int_1)
            {
                int int_2;
                for (int_2 = int_0 + 1; int_2 <= int_1; int_2++)
                {
                    int int_3 = int_2 - 1;
                    List<Control> list2 = source.Where((Control uielement_0) => Grid.GetColumn(uielement_0) == int_3).ToList();
                    if (list2 != null && list2.Count != 0)
                    {
                        List<Control> list3 = source.Where((Control uielement_0) => Grid.GetColumn(uielement_0) == int_2).ToList();
                        if (list3 != null && list3.Count != 0)
                        {
                            method_51(int_3, count, list2, list3);
                        }
                    }
                }
            }
            else
            {
                int int_4;
                for (int_4 = int_0 - 1; int_4 >= int_1; int_4--)
                {
                    int int_5 = int_4 + 1;
                    List<Control> list4 = source.Where((Control uielement_0) => Grid.GetColumn(uielement_0) == int_5).ToList();
                    if (list4 != null && list4.Count != 0)
                    {
                        List<Control> list5 = source.Where((Control uielement_0) => Grid.GetColumn(uielement_0) == int_4).ToList();
                        if (list5 != null && list5.Count != 0)
                        {
                            method_51(int_5, count, list4, list5);
                        }
                    }
                }
            }
            List<Control> list6 = source.Where((Control uielement_0) => Grid.GetColumn(uielement_0) == int_1).ToList();
            if (list6 != null && list6.Count != 0)
            {
                method_51(int_1, count, list6, list);
            }
        }

        private void method_51(int int_0, int int_1, List<Control> list_6, List<Control> list_7)
        {
            int i;
            for (i = 1; i < int_1; i++)
            {
                Control uIElement = list_6.FirstOrDefault((Control uielement_0) => Grid.GetRow(uielement_0) == i);
                Control uIElement2 = list_7.FirstOrDefault((Control uielement_0) => Grid.GetRow(uielement_0) == i);
                if (uIElement == null && uIElement2 == null)
                {
                    continue;
                }
                Grid grid = null;
                Grid grid2 = null;
                if (uIElement != null)
                {
                    grid = uIElement as Grid;
                }
                if (uIElement2 != null)
                {
                    grid2 = uIElement2 as Grid;
                }
                if (grid != null && grid2 != null)
                {
                    bool flag = method_59(grid);
                    bool flag2 = method_59(grid2);
                    if ((!flag && !flag2) || (flag && !flag2))
                    {
                        if (!(grid2.Children[0] is Border element))
                        {
                            break;
                        }
                        grid.Children.Clear();
                        grid2.Children.Clear();
                        grid.Children.Add(element);
                    }
                    else if (!flag && flag2)
                    {
                        grid.Children.Clear();
                        grid2.Children.Clear();
                    }
                }
                else if (grid != null && grid2 == null)
                {
                    grid.Children.Clear();
                }
                else
                {
                    if (grid != null || grid2 == null || method_59(grid2))
                    {
                        continue;
                    }
                    Grid grid3 = method_23($"{string_0}{i}{int_0}", grid2.Height, grid2.Width);
                    if (grid3 != null)
                    {
                        method_28(grid3);
                        if (!(grid2.Children[0] is Border element2))
                        {
                            break;
                        }
                        grid2.Children.Clear();
                        grid3.Children.Add(element2);
                        gridPartsContainer.Children.Add(grid3);
                        Grid.SetRow(grid3, i);
                        Grid.SetColumn(grid3, int_0);
                    }
                }
            }
        }

        private void method_52(Grid grid_0, Grid grid_1)
        {
            if (!method_57(grid_0) || grid_0.Name == grid_1.Name)
            {
                return;
            }
            int int_0 = Grid.GetRow(grid_0);
            int int_1 = Grid.GetRow(grid_1);
            if (int_0 == int_1)
            {
                return;
            }
            int count = gridPartsContainer.ColumnDefinitions.Count;
            List<Control> source = gridPartsContainer.Children.OfType<Control>().ToList();
            Grid grid = new();
            grid?.RowDefinitions.Add(new RowDefinition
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
                Control uIElement = source.FirstOrDefault((Control uielement_0) => Grid.GetRow(uielement_0) == int_0 && Grid.GetColumn(uielement_0) == i);
                if (uIElement != null)
                {
                    gridPartsContainer.Children.Remove(uIElement);
                    grid.Children.Add(uIElement);
                    Grid.SetRow(uIElement, 0);
                    Grid.SetColumn(uIElement, i);
                }
            }
            List<Control> list = grid.Children.OfType<Control>().ToList();
            if (list == null || list.Count == 0)
            {
                return;
            }
            if (int_0 < int_1)
            {
                int int_2;
                for (int_2 = int_0 + 1; int_2 <= int_1; int_2++)
                {
                    int int_3 = int_2 - 1;
                    List<Control> list2 = source.Where((Control uielement_0) => Grid.GetRow(uielement_0) == int_3).ToList();
                    if (list2 != null && list2.Count != 0)
                    {
                        List<Control> list3 = source.Where((Control uielement_0) => Grid.GetRow(uielement_0) == int_2).ToList();
                        if (list3 != null && list3.Count != 0)
                        {
                            method_53(int_3, count, list2, list3);
                        }
                    }
                }
            }
            else
            {
                int int_4;
                for (int_4 = int_0 - 1; int_4 >= int_1; int_4--)
                {
                    int int_5 = int_4 + 1;
                    List<Control> list4 = source.Where((Control uielement_0) => Grid.GetRow(uielement_0) == int_5).ToList();
                    if (list4 != null && list4.Count != 0)
                    {
                        List<Control> list5 = source.Where((Control uielement_0) => Grid.GetRow(uielement_0) == int_4).ToList();
                        if (list5 != null && list5.Count != 0)
                        {
                            method_53(int_5, count, list4, list5);
                        }
                    }
                }
            }
            List<Control> list6 = source.Where((Control uielement_0) => Grid.GetRow(uielement_0) == int_1).ToList();
            if (list6 != null && list6.Count != 0)
            {
                method_53(int_1, count, list6, list);
            }
        }

        private void method_53(int int_0, int int_1, List<Control> list_6, List<Control> list_7)
        {
            int i;
            for (i = 1; i < int_1; i++)
            {
                Control uIElement = list_6.FirstOrDefault((Control uielement_0) => Grid.GetColumn(uielement_0) == i);
                Control uIElement2 = list_7.FirstOrDefault((Control uielement_0) => Grid.GetColumn(uielement_0) == i);
                if (uIElement == null && uIElement2 == null)
                {
                    continue;
                }
                Grid grid = null;
                Grid grid2 = null;
                if (uIElement != null)
                {
                    grid = uIElement as Grid;
                }
                if (uIElement2 != null)
                {
                    grid2 = uIElement2 as Grid;
                }
                if (grid != null && grid2 != null)
                {
                    bool flag = method_59(grid);
                    bool flag2 = method_59(grid2);
                    if ((!flag && !flag2) || (flag && !flag2))
                    {
                        if (!(grid2.Children[0] is Border element))
                        {
                            break;
                        }
                        grid.Children.Clear();
                        grid2.Children.Clear();
                        grid.Children.Add(element);
                    }
                    else if (!flag && flag2)
                    {
                        grid.Children.Clear();
                        grid2.Children.Clear();
                    }
                }
                else if (grid != null && grid2 == null)
                {
                    grid.Children.Clear();
                }
                else
                {
                    if (grid != null || grid2 == null || method_59(grid2))
                    {
                        continue;
                    }
                    Grid grid3 = method_23($"{string_0}{int_0}{i}", grid2.Height, grid2.Width);
                    if (grid3 != null)
                    {
                        method_28(grid3);
                        if (!(grid2.Children[0] is Border element2))
                        {
                            break;
                        }
                        grid2.Children.Clear();
                        grid3.Children.Add(element2);
                        gridPartsContainer.Children.Add(grid3);
                        Grid.SetRow(grid3, int_0);
                        Grid.SetColumn(grid3, i);
                    }
                }
            }
        }

        private void method_54(bool bool_4)
        {
            _Configuration.IsFillPartsWithColor = bool_4;
        }

        private void method_55(Color color_0)
        {
            if (_SelectedPartsCollection == null || _SelectedPartsCollection.Count == 0)
            {
                return;
            }
            if (_UpdatedPartsColorDetailsCollection == null)
            {
                _UpdatedPartsColorDetailsCollection = new List<Tuple<string, string>>();
            }
            for (int i = 0; i < _SelectedPartsCollection.Count; i++)
            {
                Tuple<Grid, Border, UcPartPreview> tuple = _SelectedPartsCollection[i];
                if (tuple != null)
                {
                    tuple.Item3.PartInfo.DrawingFillColor = color_0.ToString();
                    if (tuple.Item3.PartInfo.Part is CAMShapeTool)
                    {
                        (tuple.Item3.PartInfo.Part as CAMShapeTool).DrawingFillColor = color_0.ToString();
                    }
                    tuple.Item3.UpdatePartPreview();
                    _UpdatedPartsColorDetailsCollection.Add(Tuple.Create(tuple.Item3.PartInfo.Part.Id, color_0.ToString()));
                }
            }
            method_43();
        }

        private bool method_56(Grid grid_0)
        {
            if (grid_0 == null)
            {
                return false;
            }
            if (grid_0.Tag != null && !(grid_0.Tag.ToString() != string_2))
            {
                return true;
            }
            return false;
        }

        private bool method_57(Grid grid_0)
        {
            if (grid_0 == null)
            {
                return false;
            }
            if (grid_0.Tag != null && (!(grid_0.Tag.ToString() != string_8) || !(grid_0.Tag.ToString() != string_5)))
            {
                return true;
            }
            return false;
        }

        private bool method_58(Grid grid_0, bool bool_4)
        {
            if (grid_0 == null)
            {
                return false;
            }
            if (grid_0.Tag == null)
            {
                return false;
            }
            string text = bool_4 ? string_5 : string_8;
            if (grid_0.Tag.ToString() != text)
            {
                return false;
            }
            return true;
        }

        private bool method_59(Grid grid_0)
        {
            if (grid_0 == null)
            {
                return true;
            }
            if (grid_0.Children != null)
            {
                return grid_0.Children.Count == 0;
            }
            return true;
        }

        private bool method_60(Grid grid_0, Grid grid_1)
        {
            if (!method_56(grid_0))
            {
                return false;
            }
            if (!method_56(grid_1))
            {
                return false;
            }
            if (grid_0.Name == grid_1.Name)
            {
                return false;
            }
            return true;
        }

        private Tuple<Grid, Border, UcPartPreview> method_63(Grid grid_0)
        {
            if (grid_0 != null && !method_59(grid_0))
            {
                if (!(grid_0.Children[0] is Border border))
                {
                    return null;
                }
                if (!(border.Child is UcPartPreview item))
                {
                    return null;
                }
                return Tuple.Create(grid_0, border, item);
            }
            return null;
        }

        private void method_64()
        {
            if (gridPartsContainer == null || gridPartsContainer.RowDefinitions.Count == 0)
            {
                return;
            }
            List<Tuple<IPartInfo, int, int>> list = new();
            foreach (object child2 in gridPartsContainer.Children)
            {
                if (child2 is Grid && child2 is Grid grid && method_56(grid) && !method_59(grid) && grid.Children[0] is Border { Child: UcPartPreview child })
                {
                    list.Add(Tuple.Create(child.PartInfo, Grid.GetRow(grid), Grid.GetColumn(grid)));
                }
            }
            if (list != null && list.Count != 0)
            {
                _SortedPartsCollection = (from tuple_0 in list
                                          orderby tuple_0.Item2, tuple_0.Item3
                                          select tuple_0.Item1).ToList();
            }
        }

        private ContextMenu method_65()
        {
            ContextMenu menu = new();
            MenuItem moveToTop = new() { Header = Resources["MoveToTop"] };
            moveToTop.Click += method_12;
            MenuItem moveToLast = new() { Header = Resources["MoveToLast"] };
            moveToLast.Click += method_13;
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
            colors.ColorChanged += cpPartsColorGallery_SelectedColorChanged;
            MenuItem partColor = new() { Header = Resources["PartColor"], IsEnabled = chkFillPartsWithColor.IsChecked == true };
            partColor.Items.Add(new MenuItem { Header = colors, StaysOpenOnClick = true });
            menu.Items.Add(moveToTop);
            menu.Items.Add(moveToLast);
            menu.Items.Add(new Separator());
            menu.Items.Add(partColor);
            return menu;
        }
        private Grid method_66(IPartInfo ipartInfo_0)
        {
            if (ipartInfo_0 == null)
            {
                return null;
            }
            if (gridPartsContainer != null && gridPartsContainer.RowDefinitions.Count != 0)
            {
                foreach (object child2 in gridPartsContainer.Children)
                {
                    if (child2 is Grid && child2 is Grid grid && method_56(grid) && !method_59(grid) && grid.Children[0] is Border { Child: UcPartPreview child } && child.PartInfo == ipartInfo_0)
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
