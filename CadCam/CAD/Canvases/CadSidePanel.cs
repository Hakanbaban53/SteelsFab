using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Input;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.Appearance;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.CAD.Canvases
{
    /// <summary>
    /// The panel beside the drawing: what is selected with its values, or the plates and holes of the drawing when nothing is.
    /// </summary>
    internal sealed class CadSidePanel : UserControl
    {
        private readonly TextBlock name = new() { FontSize = 14, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
        private readonly TextBlock size = new() { FontSize = 14, FlowDirection = FlowDirection.LeftToRight, Margin = new Thickness(8, 0, 0, 0) };
        private readonly TextBlock hint = new() { FontSize = 13, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(4, 10) };
        private readonly SideBySidePanel list = new();
        private readonly ItemsControl rows = new();
        private readonly StackPanel check = new();
        private readonly DispatcherTimer refresh = new() { Interval = TimeSpan.FromMilliseconds(150) };
        private CadCanvas? canvas;
        private DrawingParts parts = new();
        private int? readDrawing;
        private bool idle = true;
        private HashSet<IDrawObject> marked = [];
        private readonly ScrollViewer listScroll = new() { HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        private readonly Border divider = new() { Height = 1, Margin = new Thickness(0, 12, 0, 8) };
        private readonly Border titleLine = new() { Height = 1 };
        private readonly DockPanel title = new() { Margin = new Thickness(4, 2, 4, 4) };
        private bool reading;
        private readonly ScrollViewer scroll = new() { HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        private readonly StackPanel body = new();
        private readonly StackPanel partList = new();
        private bool phone;
        private bool touch;

        /// <summary>Whether fingers use the panel, which then has taller rows and boxes.</summary>
        internal bool IsTouch
        {
            get => touch;
            set
            {
                if (touch == value)
                {
                    return;
                }
                touch = value;
                Classes.Set("touch", touch);
                readDrawing = null;
                Refresh();
            }
        }

        /// <summary>Whether the panel is the drawer under the drawing, where it is wide and low.</summary>
        internal bool IsPhone
        {
            get => phone;
            set
            {
                if (phone == value)
                {
                    return;
                }
                phone = value;
                Arrange();
                _ = this.Bind(BackgroundProperty, new DynamicResourceExtension(phone ? "ThemeSurface" : "ThemeRaised"));
                body.Margin = new Thickness(phone ? 8 : 12, phone ? 0 : 10, phone ? 8 : 12, 10);
                partList.Children[0].IsVisible = !phone;
                readDrawing = null;
                if (canvas != null)
                {
                    Follow(canvas);
                }
            }
        }

        protected override Type StyleKeyOverride => typeof(UserControl);

        public CadSidePanel()
        {
            Styles.Add(new StyleInclude(new Uri("avares://SteelsFab.CadCam/"))
            {
                Source = new Uri("avares://SteelsFab.CadCam/Shared/DrawingDialogs/DrawingInputControls/DrawingInputControlStyle.axaml")
            });
            _ = this.Bind(BackgroundProperty, new DynamicResourceExtension("ThemeRaised"));
            _ = name.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension("ThemeText"));
            _ = size.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension("ThemeMuted"));
            _ = hint.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension("ThemeMuted"));
            rows.ItemsPanel = new FuncTemplate<Panel?>(() => new VirtualizingStackPanel());
            rows.ItemTemplate = new FuncDataTemplate<DrawingPartGroup>((group, _) => group == null ? null : Row(group));
            title.Children.AddRange([size, name]);
            DockPanel.SetDock(size, Dock.Right);
            name.VerticalAlignment = size.VerticalAlignment = VerticalAlignment.Center;
            listScroll.Content = rows;
            partList.Children.AddRange([Heading("CadPanel.Parts"), listScroll]);
            list.Children.AddRange([partList, check]);
            _ = titleLine.Bind(Border.BackgroundProperty, new DynamicResourceExtension("ThemeBorder"));
            _ = divider.Bind(Border.BackgroundProperty, new DynamicResourceExtension("ThemeBorder"));
            body.Margin = new Thickness(12, 10);
            Arrange();
            scroll.Content = body;
            Content = scroll;
            refresh.Tick += (_, _) => ReadParts();
            RefreshText();
        }

        /// <summary>Raised after a row selected its shapes, so that the drawing takes the keys again.</summary>
        internal event EventHandler? PartsChosen;

        /// <summary>Where the values of the selection stand.</summary>
        internal Decorator Values { get; } = new();

        /// <summary>Where the values of the running tool stand.</summary>
        internal Decorator Tool { get; } = new();

        /// <summary>The current reading of the drawing, which runs beside the work on the drawing.</summary>
        internal Task Reading { get; private set; } = Task.CompletedTask;

        internal static TextBlock Heading(string key, CultureInfo? culture = null)
        {
            TextBlock heading = new()
            {
                Text = LocalizedText.Get(key, culture ?? CultureInfo.CurrentUICulture),
                FontSize = 12,
                FontWeight = FontWeight.SemiBold,
                Margin = new Thickness(4, 12, 4, 4)
            };
            _ = heading.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension("ThemeMuted"));
            return heading;
        }

        /// <summary>
        /// Beside the drawing the parts keep their place at the top, and what is selected stands under them. The drawer of a phone
        /// is too low for both, so there the selection takes the place of the parts.
        /// </summary>
        private void Arrange()
        {
            body.Children.Clear();
            body.Children.AddRange(phone ? [title, titleLine, hint, Values, Tool, list] : [list, divider, title, titleLine, hint, Values, Tool]);
        }

        /// <summary>Shows or hides the parts beside a selection or a tool, which leave them less room.</summary>
        private void PlaceParts()
        {
            bool any = parts.Groups.Count > 0 || parts.OpenContours.Count > 0;
            list.IsVisible = any && (idle || !phone);
            check.IsVisible = idle;
            partList.IsVisible = parts.Groups.Count > 0;
            divider.IsVisible = !phone && !idle && partList.IsVisible;
            // The parts say themselves what they are; a title is for a selection, or for a drawing with nothing in it.
            title.IsVisible = titleLine.IsVisible = phone || !idle || !any;
            listScroll.MaxHeight = idle || phone ? double.PositiveInfinity : 4.5 * (touch ? 44 : 32);
        }

        /// <summary>Writes the texts again after the language changed.</summary>
        internal void RefreshText()
        {
            ((TextBlock)partList.Children[0]).Text = LocalizedText.Get("CadPanel.Parts", Culture);
            readDrawing = null;
            if (canvas != null)
            {
                Follow(canvas);
            }
            else
            {
                ShowDrawing();
            }
        }

        /// <summary>What is selected, or null while nothing is.</summary>
        internal (string Name, string? Size)? Selection => idle || Tool.Child != null || name.Text is not { } text ? null : (text, size.Text);

        /// <summary>Reads the drawing again after the panel came into view.</summary>
        internal void Refresh()
        {
            if (canvas != null)
            {
                Follow(canvas);
            }
        }

        internal void Follow(CadCanvas source)
        {
            canvas = source;
            IReadOnlyList<IDrawObject> selected = [.. source.DataModel.SelectedObjects];
            CadToolSettings? tool = Tool.Child as CadToolSettings;
            idle = selected.Count == 0 && tool == null;
            Values.IsVisible = !idle && tool == null;
            hint.IsVisible = false;
            PlaceParts();
            MarkRows(selected);
            // The canvas reports every pointer move, so the drawing is read a little later and only when it changed.
            if (idle || !phone)
            {
                refresh.Start();
            }
            else
            {
                refresh.Stop();
            }
            if (tool != null)
            {
                name.ClearValue(FlowDirectionProperty);
                name.Text = tool.Title;
                size.Text = null;
                return;
            }

            if (idle)
            {
                ShowDrawing();
                return;
            }

            CultureInfo culture = source.CurrentUICulture;
            if (CadInspector.EqualDiameter(selected) is { } diameter)
            {
                name.Text = CadInspector.EqualHolesText(selected.Count, diameter, culture);
                name.FlowDirection = FlowDirection.LeftToRight;
                size.Text = null;
                return;
            }

            name.ClearValue(FlowDirectionProperty);
            RectangleF bounds = RectangleHelper.GetExactBounds(selected);
            name.Text = selected.Count == 1 ? ShapeName(selected[0])
                : OutlineName(selected) ?? string.Format(culture, LocalizedText.GetRequired("CadPanel.ShapeCount", culture), selected.Count);
            size.Text = CadCanvasControl.SelectionSizeText(selected, bounds, source.FrameOf(selected), culture);
        }

        /// <summary>What the list calls the one outline that the selected shapes make up together.</summary>
        private string? OutlineName(IReadOnlyList<IDrawObject> selected)
        {
            return parts.Groups.FirstOrDefault(group => group.Count == 1 && group.Shapes.Count == selected.Count &&
                selected.All(group.Shapes.Contains)) is { } outline ? KindName(outline) : null;
        }

        private string KindName(DrawingPartGroup group)
        {
            return LocalizedText.GetRequired(group.Kind switch
            {
                DrawingPartKind.Plate => "CadPanel.Plate",
                DrawingPartKind.Hole => "CadPanel.Hole",
                DrawingPartKind.Cutout or _ => "CadPanel.Contour"
            }, Culture);
        }

        /// <summary>The language of the drawing, which work that ran beside the drawing does not carry back with it.</summary>
        private CultureInfo Culture => canvas?.CurrentUICulture ?? CultureInfo.CurrentUICulture;

        private string ShapeName(IDrawObject shape)
        {
            CommonEnums.EShape kind = shape.ObjectType;
            string? tool = RoundedRectangle.TryRead(shape, out _, out _) ? "Rectangle"
                : kind is CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 ? "Arc"
                : kind == CommonEnums.EShape.Oval ? "Capsule"
                : kind is CommonEnums.EShape.Text or CommonEnums.EShape.MText ? "TopText"
                : kind is CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Polygon
                    or CommonEnums.EShape.Ellipse or CommonEnums.EShape.Spline or CommonEnums.EShape.Point or CommonEnums.EShape.RadiusSlot
                    ? kind.ToString() : null;
            return LocalizedText.GetRequired(tool == null ? "CadPanel.Contour" : $"Wpf.mainwindow.{tool}", Culture);
        }

        private void ShowDrawing()
        {
            name.ClearValue(FlowDirectionProperty);
            name.Text = LocalizedText.Get(phone ? "CadPanel.Parts" : "CadPanel.Drawing", Culture);
            size.Text = null;
            hint.Text = LocalizedText.Get("CadPanel.Empty", Culture);
            hint.IsVisible = parts.Groups.Count == 0 && parts.OpenContours.Count == 0 && !reading;
            partList.Children[0].IsVisible = !phone;
            PlaceParts();
        }

        private void ReadParts()
        {
            refresh.Stop();
            if (canvas is not { } source || (phone && !idle) || !IsEffectivelyVisible)
            {
                return;
            }

            if (reading)
            {
                // One reading at a time; the next one sees all edits made in the meantime.
                refresh.Start();
                return;
            }

            List<IDrawObject> drawing = source.DataModel.ActiveDrawingObjects;
            int state = State(source, drawing);
            if (state != readDrawing)
            {
                readDrawing = state;
                Reading = ReadParts(drawing);
            }
        }

        private async Task ReadParts(List<IDrawObject> drawing)
        {
            reading = true;
            try
            {
                parts = await DrawingParts.ReadAsync(drawing).ConfigureAwait(true);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                parts = new DrawingParts();
            }

            reading = false;
            ((TextBlock)partList.Children[0]).Text = LocalizedText.Get("CadPanel.Parts", Culture);
            rows.ItemsSource = parts.Groups;
            ShowCheck();
            if (idle)
            {
                ShowDrawing();
            }
            else
            {
                PlaceParts();
            }
        }

        /// <summary>
        /// A number that changes with every edit of the drawing. Recorded edits can leave the boxes as they are, such as a line turned
        /// in a square; the boxes tell the changes that are not recorded yet, such as a drag.
        /// </summary>
        private static int State(CadCanvas source, List<IDrawObject> drawing)
        {
            HashCode state = new();
            state.Add(source.DataModel.UndoRedoBuffer.GeometryRevision);
            state.Add(drawing.Count);
            foreach (IDrawObject shape in drawing)
            {
                RectangleF bounds = shape.GetBoundingRectWOThreshold();
                state.Add(shape);
                state.Add(shape.OperationMode.Mode);
                state.Add(bounds.X);
                state.Add(bounds.Y);
                state.Add(bounds.Width);
                state.Add(bounds.Height);
            }

            return state.ToHashCode();
        }

        private void ShowCheck()
        {
            check.Children.Clear();
            check.Children.Add(Heading("CadPanel.Check", Culture));
            int open = parts.OpenContours.Count;
            string text = open == 0 ? LocalizedText.GetRequired("CadPanel.AllClosed", Culture)
                : string.Format(Culture, LocalizedText.GetRequired("CadPanel.OpenContours", Culture), open);
            if (open == 0)
            {
                TextBlock closed = Label(text, "ThemeMuted");
                closed.Margin = new Thickness(4, 0);
                check.Children.Add(closed);
                return;
            }

            check.Children.Add(Choice("openshape", text, null, 0, [.. parts.OpenContours.SelectMany(contour => contour)]));
        }

        /// <summary>What a row of the list says: the kind of part beside its count and size.</summary>
        private Button Row(DrawingPartGroup group)
        {
            string size = group.SizeText(Culture);
            // A plate that stands alone needs no count.
            if (group.Count > 1 || group.Depth > 0 || group.Kind == DrawingPartKind.Hole)
            {
                size = $"{group.Count} × {size}";
            }

            Button row = Choice(group.Kind == DrawingPartKind.Hole ? "circle" : group.IsRectangle ? "rectangle" : "polygon",
                KindName(group), size, group.Depth, group.Shapes);
            Mark(row, group);
            return row;
        }

        /// <summary>Shows which rows are selected: fully, or only some of their shapes.</summary>
        private void MarkRows(IReadOnlyList<IDrawObject> selected)
        {
            if (selected.Count == marked.Count && marked.SetEquals(selected))
            {
                return;
            }

            marked = [.. selected];
            foreach (Button row in rows.GetVisualDescendants().OfType<Button>())
            {
                if (row.DataContext is DrawingPartGroup group)
                {
                    Mark(row, group);
                }
            }

            int first = marked.Count == 0 ? -1 : parts.Groups.ToList().FindIndex(group => group.Shapes.Any(marked.Contains));
            if (first >= 0)
            {
                // A selection leaves the list less room, which decides how far it has to scroll.
                listScroll.UpdateLayout();
                rows.ScrollIntoView(first);
            }
        }

        private void Mark(Button row, DrawingPartGroup group)
        {
            int count = marked.Count == 0 ? 0 : group.Shapes.Count(marked.Contains);
            row.Classes.Set("chosen", count == group.Shapes.Count);
            row.Classes.Set("partly", count > 0 && count < group.Shapes.Count);
        }

        private static TextBlock Label(string text, string color, bool isSize = false)
        {
            TextBlock label = new() { Text = text, FontSize = 13, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            _ = label.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension(color));
            if (isSize)
            {
                // Counts and sizes keep their order in right-to-left languages.
                label.FlowDirection = FlowDirection.LeftToRight;
                DockPanel.SetDock(label, Dock.Right);
            }

            return label;
        }

        private Button Choice(string icon, string text, string? size, int depth, IReadOnlyList<IDrawObject> shapes)
        {
            AvaloniaCommandIcon picture = new() { IconName = icon, Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
            _ = picture.Bind(AvaloniaCommandIcon.ForegroundProperty, new DynamicResourceExtension("ThemeMuted"));
            DockPanel.SetDock(picture, Dock.Left);
            DockPanel line = new() { Margin = new Thickness(8 + (depth * 16), 0, 8, 0), Children = { picture } };
            if (size != null)
            {
                line.Children.Add(Label(size, "ThemeMuted", isSize: true));
            }

            line.Children.Add(Label(text, "ThemeText"));
            Button choice = new()
            {
                Content = line,
                MinHeight = touch ? 44 : 32,
                Padding = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                VerticalContentAlignment = VerticalAlignment.Center,
                Classes = { "part-row" }
            };
            AutomationProperties.SetName(choice, size == null ? text : $"{text} {size}");
            choice.Click += (_, _) => Select(shapes);
            return choice;
        }

        private void Select(IReadOnlyList<IDrawObject> shapes)
        {
            if (canvas is not { } source)
            {
                return;
            }

            // While several are being selected, a row adds its shapes to them.
            if (!source.IsMultiSelecting)
            {
                source.SetCommand(new SelectCommand());
                source.DeselectShapes();
            }

            // The list can be older than the drawing while it is being read again.
            HashSet<IDrawObject> present = [.. source.DataModel.ActiveDrawingObjects];
            foreach (IDrawObject shape in shapes.Where(present.Contains))
            {
                source.DataModel.AddObjectToSelectedList(shape);
            }

            source.DoInvalidate();
            Follow(source);
            PartsChosen?.Invoke(this, EventArgs.Empty);
        }
    }
}
