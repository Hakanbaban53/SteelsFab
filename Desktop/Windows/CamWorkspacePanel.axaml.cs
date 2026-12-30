using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.Shared.Controls;
using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>
    /// The CAM parts and sheets with the sheet figures and export. It is a side panel on wide screens and a bottom drawer
    /// that closes down to the export row elsewhere.
    /// </summary>
    internal partial class CamWorkspacePanel : UserControl
    {
        internal const double SideWidth = 300;

        /// <summary>Below this height the drawer leaves the sheet figures out, so its list and Export fit.</summary>
        private const double ShortHeight = 420;
        private readonly ContextMenu partSortMenu;
        private readonly ContextMenu sheetMenu;
        private bool side;
        private bool phone;
        private bool arranged;
        private double available = 600;
        private int? openSteps;

        public CamWorkspacePanel()
        {
            InitializeComponent();
            partSortMenu = (ContextMenu)Resources["CamPartSortMenu"]!;
            sheetMenu = (ContextMenu)Resources["CamSheetMenu"]!;
            foreach (RadioButton segment in new[] { SegmentParts, SegmentSheets, SegmentSettings })
            {
                segment.IsCheckedChanged += (_, _) => UpdateSelectedTab();
                segment.Click += (_, _) => OpenIfClosed();
            }

            ExportButton.ExportRequested += format => ExportRequested?.Invoke(format);
            camPartStrip.SortRequested += () => OpenPartSortMenu(camPartStrip, PlacementMode.Pointer);
            SizeChanged += (_, args) => ArrangeCards(args.NewSize.Width);
            _ = new DrawerDrag(DrawerHandle, () => DrawerHeight, SetDrawerHeight, () => [0, HalfHeight, FullHeight], Settle);
        }

        internal event Action? AddPartRequested;
        internal event Action? AddSheetRequested;
        internal event Action? DeleteSheetRequested;
        internal event Action? SheetSizeRequested;
        internal event Action? SheetMarginsRequested;
        internal event Action? CustomPartSortRequested;
        internal event Action? SimulationRequested;
        internal event Action<CadCam.Shared.Core.CommonEnums.FileExtension>? ExportRequested;
        internal event Action<CamCanvas.PartSort, bool>? PartSortRequested;

        internal CamPartStrip Parts => camPartStrip;
        internal CamSheetStrip Sheets => camSheetStrip;
        internal CamExportButton Export => ExportButton;
        internal ContentControl Chips => ChipsHost;

        internal void ShowParts()
        {
            SegmentParts.IsChecked = true;
            OpenIfClosed();
        }

        internal void SetSimulationAvailable(bool available)
        {
            Simulate.IsEnabled = available;
        }

        internal void ShowFigures(SheetFigures? figures, bool inches)
        {
            NumberFormatInfo culture = CultureInfo.CurrentUICulture.NumberFormat;
            Utilization.Text = figures is { } sheet ? sheet.Utilization.ToString("P0", culture) : "–";
            Piercings.Text = figures?.Piercings?.ToString(culture) ?? "–";
            CutLength.Text = figures is { Piercings: not null } value
                ? (value.CutLength / (inches ? 12 : 1000)).ToString("0.0", culture) + (inches ? " ft" : " m")
                : "–";
        }

        /// <param name="sidePanel">Whether the panel stands beside the canvas instead of under it.</param>
        /// <param name="isPhone">Whether the screen is as narrow as a phone.</param>
        /// <param name="height">The height of the workspace that the drawer may cover.</param>
        internal void SetLayout(bool sidePanel, bool isPhone, double height)
        {
            available = height;
            if (!arranged || side != sidePanel || phone != isPhone)
            {
                arranged = true;
                side = sidePanel;
                phone = isPhone;
                // Phones and short windows start with the drawer closed, so the canvas keeps its room.
                openSteps ??= phone || height < 700 ? 0 : 1;
                Classes.Set("side", side);
                DrawerHandle.IsVisible = !side;
                Simulate.IsVisible = !phone;
                // Export keeps a row of its own, except on tablets, where the two share one.
                bool exportAlone = side || phone;
                Grid.SetColumn(ExportButton, exportAlone ? 0 : 1);
                Grid.SetColumnSpan(ExportButton, exportAlone ? 2 : 1);
                Grid.SetRow(Simulate, side ? 1 : 0);
                Grid.SetColumnSpan(Simulate, side ? 2 : 1);
                UpdateSelectedTab();
            }

            SetDrawerHeight(side ? double.NaN : openSteps switch { 2 => FullHeight, 1 => HalfHeight, _ => 0 });
            ArrangeCards(Bounds.Width > 0 ? Bounds.Width : SideWidth);
        }

        private double HalfHeight => Math.Min(FullHeight, Math.Clamp(available * 0.35, 140, 380));

        // Dragged all the way up, the drawer covers the canvas: the handle, header and footer take the rest of the height.
        private double FullHeight
        {
            get
            {
                bool open = Body.IsVisible;
                ShowDrawerParts(true);
                double rest = 0;
                foreach (Control part in new Control[] { DrawerHandle, Header, FooterFrame })
                {
                    part.Measure(Avalonia.Size.Infinity);
                    rest += part.DesiredSize.Height;
                }

                ShowDrawerParts(open);
                return Math.Max(0, available - rest);
            }
        }

        private double DrawerHeight => Body.IsVisible ? Body.Height : 0;

        private void SetDrawerHeight(double height)
        {
            Body.Height = height;
            bool open = side || height > 0;
            ShowDrawerParts(open);
            FooterFrame.BorderThickness = new Avalonia.Thickness(0, open ? 1 : 0, 0, 0);
        }

        private void ShowDrawerParts(bool open)
        {
            Body.IsVisible = Header.IsVisible = open;
            Stats.IsVisible = open && (side || available >= ShortHeight);
        }

        private void Settle(double height)
        {
            openSteps = height <= 0 ? 0 : height > HalfHeight ? 2 : 1;
            SetDrawerHeight(height);
        }

        private void OpenIfClosed()
        {
            if (!side && DrawerHeight <= 0)
            {
                Settle(HalfHeight);
            }
        }

        private void ArrangeCards(double width)
        {
            int columns = side || width <= 0 ? 1 : Math.Max(1, (int)(width / 260));
            camPartStrip.SetColumns(columns);
            camSheetStrip.SetLayout(width - Cards.Margin.Left - Cards.Margin.Right, touch: !side);
        }

        private void UpdateSelectedTab()
        {
            // Touch screens keep the job settings on a page of their own, so they do not push the lists out of the drawer.
            SegmentSettings.IsVisible = !side;
            if (side && SegmentSettings.IsChecked == true)
            {
                SegmentParts.IsChecked = true;
            }

            bool parts = SegmentParts.IsChecked == true;
            bool sheets = SegmentSheets.IsChecked == true;
            ChipsHost.IsVisible = SegmentSettings.IsChecked == true;
            camPartStrip.IsVisible = CamSortParts.IsVisible = parts;
            // A drawer can be closed, so narrow layouts add parts from the tool bars instead.
            CamAddPart.IsVisible = parts && side;
            camSheetStrip.IsVisible = CamAddSheet.IsVisible = sheets;
            // On touch screens these are on the selected card.
            CamSheetActions.IsVisible = CamDeleteSheet.IsVisible = sheets && side;
        }

        private void Simulate_Click(object? sender, RoutedEventArgs e)
        {
            SimulationRequested?.Invoke();
        }

        private void CamAddPart_Click(object? sender, RoutedEventArgs e)
        {
            AddPartRequested?.Invoke();
        }

        private void CamAddSheet_Click(object? sender, RoutedEventArgs e)
        {
            AddSheetRequested?.Invoke();
        }

        private void CamSheetSize_Click(object? sender, RoutedEventArgs e)
        {
            SheetSizeRequested?.Invoke();
        }

        private void CamSheetMargins_Click(object? sender, RoutedEventArgs e)
        {
            SheetMarginsRequested?.Invoke();
        }

        private void DeleteSheet_Click(object? sender, RoutedEventArgs e)
        {
            DeleteSheetRequested?.Invoke();
        }

        private void CustomPartSort_Click(object? sender, RoutedEventArgs e)
        {
            CustomPartSortRequested?.Invoke();
        }

        private void CamSheetActions_Click(object? sender, RoutedEventArgs e)
        {
            OpenSheetMenu(CamSheetActions);
        }

        internal void OpenSheetMenu(Control anchor)
        {
            sheetMenu.FlowDirection = FlowDirection;
            sheetMenu.Placement = PlacementMode.Bottom;
            sheetMenu.Open(anchor);
        }

        private void CamSortParts_Click(object? sender, RoutedEventArgs e)
        {
            OpenPartSortMenu(CamSortParts, PlacementMode.Bottom);
        }

        private void OpenPartSortMenu(Control anchor, PlacementMode placement)
        {
            if (DataContext is not MainWorkspace { CamPartsCount: > 0, IsCamBusy: false })
            {
                return;
            }

            partSortMenu.FlowDirection = FlowDirection;
            partSortMenu.Placement = placement;
            partSortMenu.Open(anchor);
        }

        private void PartSortAscending_Click(object? sender, RoutedEventArgs e)
        {
            SortPartClick((MenuItem)sender!, true);
        }

        private void PartSortDescending_Click(object? sender, RoutedEventArgs e)
        {
            SortPartClick((MenuItem)sender!, false);
        }

        private void SortPartClick(MenuItem item, bool ascending)
        {
            if (item.Parent is MenuItem { Tag: string key } && Enum.TryParse(key, out CamCanvas.PartSort criterion))
            {
                PartSortRequested?.Invoke(criterion, ascending);
            }
        }
    }
}
