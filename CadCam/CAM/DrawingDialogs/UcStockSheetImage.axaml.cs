using SteelsCAM.CadCam.CAM.Remnants;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class UcStockSheetImage : UserControl
    {
        public static readonly StyledProperty<StockSheetInfo> SheetInfoProperty =
            AvaloniaProperty.Register<UcStockSheetImage, StockSheetInfo>(nameof(SheetInfo));
        public static readonly StyledProperty<bool> ShowSheetSizeProperty =
            AvaloniaProperty.Register<UcStockSheetImage, bool>(nameof(ShowSheetSize));
        public static readonly StyledProperty<bool> SetSheetPositionProperty =
            AvaloniaProperty.Register<UcStockSheetImage, bool>(nameof(SetSheetPosition));

        private readonly StockSheetPreview preview = new();

        public StockSheetInfo SheetInfo
        {
            get => GetValue(SheetInfoProperty);
            set => SetValue(SheetInfoProperty, value);
        }

        public bool ShowSheetSize
        {
            get => GetValue(ShowSheetSizeProperty);
            set => SetValue(ShowSheetSizeProperty, value);
        }

        public bool SetSheetPosition
        {
            get => GetValue(SetSheetPositionProperty);
            set => SetValue(SetSheetPositionProperty, value);
        }

        public List<TextMarkTool>? RemnantTextTools
        {
            get => preview.RemnantTextTools;
            set => preview.RemnantTextTools = value;
        }

        public List<RemnantTextMarkInfo>? CloneRemnantMarkingInfo => preview.CloneRemnantMarkingInfo;

        public UcStockSheetImage()
        {
            InitializeComponent();
            Loaded += (_, _) =>
            {
                AppTheme.Changed += ThemeChanged;
                Invalidate();
            };
            Unloaded += (_, _) =>
            {
                AppTheme.Changed -= ThemeChanged;
                img.Source = null;
            };
            SizeChanged += (_, _) => Invalidate();
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            ArgumentNullException.ThrowIfNull(change);
            if (change.Property == SheetInfoProperty)
            {
                preview.Reset();
            }

            if (change.Property == SheetInfoProperty || change.Property == ShowSheetSizeProperty || change.Property == SetSheetPositionProperty)
            {
                Invalidate();
            }
        }

        private void ThemeChanged(object? sender, EventArgs args)
        {
            Invalidate();
        }

        public void Invalidate()
        {
            if (img == null)
            {
                return;
            }

            if (SheetInfo is not { Width: > 0, Height: > 0 } sheet || Bounds.Width <= 0 || Bounds.Height <= 0)
            {
                img.Source = null;
                return;
            }

            Size size = new(Math.Max(0, Bounds.Width - img.Margin.Left - img.Margin.Right),
                Math.Max(0, Bounds.Height - img.Margin.Top - img.Margin.Bottom));
            try
            {
                List<UsedPortionTool>? usedPortions = null;
                if (sheet is StockUsedSheetInfo { UsedPortionInfo: not null } used)
                {
                    preview.LoadRemnantText(used);
                    usedPortions = StockHelper.CreateUsedPortionTools(used);
                }
                bool rotated = SetSheetPosition && Configuration.GetConfiguration().SheetPosition == CommonEnums.SheetPosition.Type2;
                img.Source = preview.Render(usedPortions, sheet.Width, sheet.Height, size, rotated, ShowSheetSize);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                img.Source = null;
            }
        }

        public static List<TextMarkTool>? GetRemnantTextTools(IReadOnlyList<RemnantTextMarkInfo>? markings)
        {
            return StockSheetPreview.GetRemnantTextTools(markings);
        }
    }
}
