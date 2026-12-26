using SteelsFab.Pipe.Geometry;
using System;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using SteelsFab.Appearance;
using static SteelsFab.Pipe.Geometry.PipeEditorText;

namespace SteelsFab.Pipe.Editors
{
    internal sealed partial class PipeTemplateCatalog : UserControl
    {
        private readonly PipeCatalogCard[] cards;
        private PipeCatalogCard[] results = [];
        private int displayedColumns;
        private int category;

        internal event Action<PipeCatalogTemplate>? OpenEditor;

        public PipeTemplateCatalog()
        {
            InitializeComponent();
            title.Text = PipeText("PipeTemplates");
            customTitle.Text = PipeText("CreateCustomPipe");
            customHint.Text = PipeText("CustomPipeHint");
            custom.Click += (_, _) => OpenEditor?.Invoke(PipeCatalogTemplate.Custom);
            AutomationProperties.SetName(custom, customTitle.Text);
            empty.Text = PipeText("NoTemplatesMatchYourSearch");
            PipeTemplateSearch.PlaceholderText = PipeText("SearchTemplates");
            AutomationProperties.SetName(PipeTemplateSearch, PipeTemplateSearch.PlaceholderText);
            AutomationProperties.SetName(categories, PipeText("TemplateCategory"));
            string[] names = [PipeText("AllTemplates"), PipeText("Bodies"), PipeText("Connections")];
            for (int i = 0; i < names.Length; i++)
            {
                RadioButton option = (RadioButton)categories.Children[i];
                option.Content = names[i];
                int chosen = i;
                option.IsCheckedChanged += (_, _) =>
                {
                    if (option.IsChecked == true)
                    {
                        category = chosen;
                        FilterCards();
                    }
                };
            }

            cards = [.. PipeCatalogTemplate.All.Select(AddTile)];
            PipeTemplateSearch.TextChanged += (_, _) => FilterCards();
            PipeTemplateSearch.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Escape && PipeTemplateSearch.Text?.Length > 0)
                {
                    PipeTemplateSearch.Clear();
                }
                else if (e.Key == Key.Enter && results.Length == 1)
                {
                    OpenEditor?.Invoke(results[0].CatalogTemplate);
                }
                else
                {
                    return;
                }

                e.Handled = true;
            };
            scroller.SizeChanged += (_, _) => Reflow();
            Loaded += (_, _) => Reflow();
            ActualThemeVariantChanged += (_, _) =>
            {
                foreach (PipeCatalogCard card in cards)
                {
                    card.InvalidateVisual();
                }
            };
            FilterCards();
        }

        private PipeCatalogCard AddTile(PipeCatalogTemplate template)
        {
            PipeCatalogCard card = new(template);
            card.Click += (_, _) => OpenEditor?.Invoke(template);
            return card;
        }

        private void FilterCards()
        {
            string query = (PipeTemplateSearch.Text ?? string.Empty).Trim();
            results = [.. cards.Where(card => PipeCatalogTemplate.Matches(card.CatalogTemplate.Title, card.CatalogTemplate.IsConnection,
                query, category))];
            PipeTemplateCount.Text = $"{results.Length} / {cards.Length}";
            AutomationProperties.SetName(PipeTemplateCount, PipeTemplateCount.Text + " " + PipeText("Templates"));
            displayedColumns = 0;
            scroller.Offset = default;
            empty.IsVisible = results.Length == 0;
            Reflow();
        }

        private void Reflow()
        {
            double width = Math.Min(1440, scroller.Bounds.Width - 32);
            if (width <= 0)
            {
                return;
            }

            // Phones show two smaller cards in a row.
            bool narrow = width < 600;
            PipeTemplateSearch.Width = narrow ? width : 300;
            int columns = Math.Clamp((int)(width / (narrow ? 165 : 222)), 1, 5);
            if (columns == displayedColumns)
            {
                return;
            }

            displayedColumns = columns;
            Grid grid = PipeTemplateGrid;
            grid.Children.Clear();
            grid.ColumnDefinitions.Clear();
            grid.RowDefinitions.Clear();
            grid.Margin = new Thickness(-5);
            for (int i = 0; i < columns; i++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            }

            int rows = (results.Length + columns - 1) / columns;
            for (int i = 0; i < rows; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition(narrow ? 156 : 184, GridUnitType.Pixel));
            }

            for (int i = 0; i < results.Length; i++)
            {
                results[i].Margin = new Thickness(narrow ? 4 : 5);
                Grid.SetColumn(results[i], i % columns);
                Grid.SetRow(results[i], i / columns);
                grid.Children.Add(results[i]);
            }
        }

        internal void ReleaseArtwork()
        {
            foreach (PipeCatalogCard card in cards)
            {
                card.ReleaseArtwork();
            }
        }
    }

    internal sealed class PipeCatalogCard : Button
    {
        private PipePreviewPart[]? model;
        private WriteableBitmap? light;
        private WriteableBitmap? dark;

        internal PipeCatalogTemplate CatalogTemplate { get; }
        protected override Type StyleKeyOverride => typeof(PipeCatalogCard);

        internal PipeCatalogCard(PipeCatalogTemplate template)
        {
            CatalogTemplate = template;
            Name = template.Name;
            AutomationProperties.SetAutomationId(this, template.Name);
            AutomationProperties.SetName(this, template.Title);
            ToolTip.SetTip(this, template.Title);
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
            Cursor = new Cursor(StandardCursorType.Hand);
            ClipToBounds = true;
        }

        private WriteableBitmap GetArtwork(bool darkTheme)
        {
            model ??= CatalogTemplate.BuildModel();
            return darkTheme ? dark ??= RenderArtwork(model, true) : light ??= RenderArtwork(model, false);
        }

        private static WriteableBitmap RenderArtwork(PipePreviewPart[] model, bool darkTheme)
        {
            int[] pixels = PipeCatalogArt.Render(model, darkTheme);
            PixelSize size = new(PipeCatalogArt.Width, PipeCatalogArt.Height);
            WriteableBitmap image = new(size, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Unpremul);
            using ILockedFramebuffer frame = image.Lock();
            for (int y = 0; y < size.Height; y++)
            {
                Marshal.Copy(pixels, y * size.Width, IntPtr.Add(frame.Address, y * frame.RowBytes), size.Width);
            }

            return image;
        }

        internal static Color ColorFromRgb(uint rgb)
        {
            return Color.FromUInt32(0xff000000 | rgb);
        }

        public override void Render(DrawingContext context)
        {
            Rect bounds = new(Bounds.Size);
            if (bounds.Width < 16 || bounds.Height < 41)
            {
                return;
            }

            bool darkTheme = ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark;
            ThemeColors colors = new(darkTheme);
            bool active = IsPointerOver || IsFocused;
            SolidColorBrush frame = new(ColorFromRgb(IsPointerOver ? colors.Hover : colors.Surface));
            Pen border = new(new SolidColorBrush(ColorFromRgb(active ? colors.Accent : colors.Border)));
            context.DrawRectangle(frame, border, bounds.Deflate(.5), 11, 11);

            Rect studio = new(7, 7, bounds.Width - 14, bounds.Height - 46);
            RoundedRect rounded = new(studio, 7);
            LinearGradientBrush gradient = new()
            {
                StartPoint = new RelativePoint(.37, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(.63, 1, RelativeUnit.Relative),
                GradientStops =
                [
                    new(ColorFromRgb(darkTheme ? 0x213042u : 0xe5effau), 0),
                    new(ColorFromRgb(colors.Canvas), 1)
                ]
            };
            using (context.PushClip(rounded))
            {
                context.FillRectangle(gradient, studio);
                Pen grid = new(new SolidColorBrush(ColorFromRgb(colors.Grid), darkTheme ? 88 / 255.0 : 126 / 255.0));
                for (double x = studio.Left + (studio.Width / 2 % 20); x < studio.Right; x += 20)
                {
                    context.DrawLine(grid, new Point(x, studio.Top), new Point(x, studio.Bottom));
                }

                for (double y = studio.Top + (studio.Height / 2 % 20); y < studio.Bottom; y += 20)
                {
                    context.DrawLine(grid, new Point(studio.Left, y), new Point(studio.Right, y));
                }

                WriteableBitmap art = GetArtwork(darkTheme);
                double ratio = Math.Min(studio.Width / art.Size.Width, studio.Height / art.Size.Height);
                Size size = art.Size * ratio;
                context.DrawImage(art, new Rect(studio.Center.X - (size.Width / 2), studio.Center.Y - (size.Height / 2),
                    size.Width, size.Height));
            }

            FormattedText text = new(CatalogTemplate.Title, System.Globalization.CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight, new Typeface(FontFamily), FontSize, new SolidColorBrush(ColorFromRgb(colors.Text)))
            {
                MaxTextWidth = Math.Max(1, bounds.Width - 44),
                MaxLineCount = 1,
                Trimming = TextTrimming.CharacterEllipsis
            };
            double footerCenter = studio.Bottom + 19.5;
            context.DrawText(text, new Point(14, footerCenter - (text.Height / 2)));
            FormattedText arrow = new("›", System.Globalization.CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight, new Typeface(FontFamily), FontSize, new SolidColorBrush(ColorFromRgb(colors.Accent)));
            context.DrawText(arrow, new Point(bounds.Width - 22, footerCenter - (arrow.Height / 2)));
        }

        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);
            if (change.Property == IsPointerOverProperty || change.Property == IsFocusedProperty)
            {
                InvalidateVisual();
            }
        }

        internal void ReleaseArtwork()
        {
            light?.Dispose();
            dark?.Dispose();
            light = dark = null;
        }
    }
}
