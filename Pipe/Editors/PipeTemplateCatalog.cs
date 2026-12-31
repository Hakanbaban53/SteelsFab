using SteelsFab.Pipe.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using SteelsFab.Appearance;
using SteelsFab.CadCam;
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
            custom.Click += (_, _) => OpenEditor?.Invoke(PipeCatalogTemplate.Custom);
            AutomationProperties.SetName(custom, customTitle.Text);
            ToolTip.SetTip(custom, PipeText("CustomPipeHint"));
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
            PipeTemplateCount.IsVisible = results.Length < cards.Length;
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
            int columns = Math.Clamp((int)(width / (narrow ? 150 : 222)), 1, 5);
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
        private readonly Lazy<PipePreviewPart[]> model;
        private readonly HashSet<bool> requested = [];
        private bool released;
        private WriteableBitmap? light;
        private WriteableBitmap? dark;

        internal PipeCatalogTemplate CatalogTemplate { get; }
        protected override Type StyleKeyOverride => typeof(PipeCatalogCard);

        internal PipeCatalogCard(PipeCatalogTemplate template)
        {
            CatalogTemplate = template;
            model = new Lazy<PipePreviewPart[]>(template.BuildModel);
            Name = template.Name;
            AutomationProperties.SetAutomationId(this, template.Name);
            AutomationProperties.SetName(this, template.Title);
            ToolTip.SetTip(this, template.Title);
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
            Cursor = new Cursor(StandardCursorType.Hand);
            ClipToBounds = true;
        }

        /// <summary>Draws the picture away from the UI thread, which would hold the whole catalog back until every card is done.</summary>
        private async void RequestArtwork(bool darkTheme)
        {
            if (!requested.Add(darkTheme))
            {
                return;
            }

            int[] pixels = await Task.Run(() => PipeCatalogArt.Render(model.Value, darkTheme)).ConfigureAwait(true);
            if (released)
            {
                return;
            }

            if (darkTheme)
            {
                dark = CreateImage(pixels);
            }
            else
            {
                light = CreateImage(pixels);
            }

            InvalidateVisual();
        }

        private static WriteableBitmap CreateImage(int[] pixels)
        {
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
            context.DrawRectangle(AppTheme.StudioBrush(darkTheme), null, studio, 7, 7);
            if ((darkTheme ? dark : light) is { } art)
            {
                Size size = art.Size * Math.Min(studio.Width / art.Size.Width, studio.Height / art.Size.Height);
                context.DrawImage(art, studio.CenterRect(new Rect(size)));
            }
            else
            {
                RequestArtwork(darkTheme);
            }

            FormattedText text = new(CatalogTemplate.Title, System.Globalization.CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight, new Typeface(FontFamily), FontSize, new SolidColorBrush(ColorFromRgb(colors.Text)))
            {
                MaxTextWidth = Math.Max(1, bounds.Width - 28),
                MaxLineCount = 2,
                Trimming = TextTrimming.CharacterEllipsis
            };
            double footerCenter = studio.Bottom + 19.5;
            context.DrawText(text, new Point(14, footerCenter - (text.Height / 2)));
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
            released = true;
        }
    }
}
