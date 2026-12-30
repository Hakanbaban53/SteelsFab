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
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Threading;
using SteelsFab.Appearance;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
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
        private readonly TextBlock size = new() { FontSize = 14, Margin = new Thickness(8, 0, 0, 0) };
        private readonly TextBlock hint = new() { FontSize = 13, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(4, 10) };
        private readonly StackPanel list = new();
        private readonly ItemsControl rows = new();
        private readonly StackPanel check = new();
        private readonly DispatcherTimer refresh = new() { Interval = TimeSpan.FromMilliseconds(150) };
        private CadCanvas? canvas;
        private DrawingParts parts = new();
        private int? readDrawing;
        private bool idle = true;
        private bool reading;
        private readonly Button grip = new()
        {
            Name = "cadSheetGrip",
            Height = 28,
            Padding = new Thickness(0),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Center
        };
        private readonly ScrollViewer scroll = new() { HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        private readonly StackPanel body = new();
        private bool phone;
        private bool expanded;
        private double phoneHeight = 500;
        private double? gripStart;
        private bool dragged;

        internal event EventHandler? ExpandedChanged;
        internal event EventHandler<string>? SelectionAction;
        private readonly StackPanel actions = new() { Orientation = Orientation.Horizontal, IsVisible = false };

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
                grip.IsVisible = phone;
                body.Margin = new Thickness(phone ? 8 : 12, phone ? 0 : 10, phone ? 8 : 12, 10);
                list.Children[0].IsVisible = !phone;
                readDrawing = null;
                if (canvas != null)
                {
                    Follow(canvas);
                }
                FitPhoneHeight(phoneHeight);
            }
        }

        internal bool IsExpanded
        {
            get => expanded;
            set
            {
                expanded = value;
                DescribeGrip();
                FitPhoneHeight(phoneHeight);
                ExpandedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>Uses the remaining safe viewport, including after Android resizes above its keyboard.</summary>
        internal void FitPhoneHeight(double height)
        {
            phoneHeight = height;
            bool editingTool = Tool.Child != null;
            double limit = expanded || editingTool ? height * 0.68 : idle ? 190 : 156;
            scroll.MaxHeight = phone ? Math.Max(0, Math.Min(limit, height - 64)) : double.PositiveInfinity;
            check.IsVisible = !phone || expanded;
        }

        private void DescribeGrip()
        {
            string? text = LocalizedText.Get(expanded ? "CadPanel.Collapse" : "CadPanel.Expand", CultureInfo.CurrentUICulture);
            AutomationProperties.SetName(grip, text);
            ToolTip.SetTip(grip, text);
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
            DockPanel title = new() { Margin = new Thickness(4, 2, 4, 4), Children = { actions, size, name } };
            DockPanel.SetDock(actions, Dock.Right);
            DockPanel.SetDock(size, Dock.Right);
            name.VerticalAlignment = size.VerticalAlignment = VerticalAlignment.Center;
            foreach ((string key, string icon) in new[] { ("LPB_MoveShape", "move"), ("LPB_CopyShape", "copy-shape"), ("LPB_DeleteShape", "deletered") })
            {
                Button action = new()
                {
                    Name = "cadSheet" + key,
                    Width = 40,
                    Height = 40,
                    Padding = new Thickness(8),
                    Background = Brushes.Transparent,
                    Content = new AvaloniaCommandIcon { IconName = icon, Width = 18, Height = 18 }
                };
                _ = ((AvaloniaCommandIcon)action.Content).Bind(AvaloniaCommandIcon.ForegroundProperty, new DynamicResourceExtension("ThemeText"));
                string? text = LocalizedText.Get("Wpf.mainwindow." + key, CultureInfo.CurrentUICulture);
                AutomationProperties.SetName(action, text);
                ToolTip.SetTip(action, text);
                action.Click += (_, _) => SelectionAction?.Invoke(this, key);
                actions.Children.Add(action);
            }
            list.Children.AddRange([Heading("CadPanel.Parts"), rows, check]);
            Border line = new() { Height = 1 };
            _ = line.Bind(Border.BackgroundProperty, new DynamicResourceExtension("ThemeBorder"));
            body.Margin = new Thickness(12, 10);
            body.Children.AddRange([title, line, hint, Values, Tool, list]);
            scroll.Content = body;
            Border handle = new() { Width = 32, Height = 3, CornerRadius = new CornerRadius(2) };
            _ = handle.Bind(Border.BackgroundProperty, new DynamicResourceExtension("ThemeMuted"));
            grip.Content = handle;
            grip.Background = Brushes.Transparent;
            grip.IsVisible = false;
            grip.Click += (_, _) =>
            {
                if (!dragged)
                {
                    IsExpanded = !IsExpanded;
                }
                dragged = false;
            };
            grip.AddHandler(PointerPressedEvent, (_, e) =>
            {
                gripStart = e.GetPosition(TopLevel.GetTopLevel(this)).Y;
                dragged = false;
            }, RoutingStrategies.Tunnel);
            grip.AddHandler(PointerReleasedEvent, (_, e) =>
            {
                if (gripStart is { } start && Math.Abs(e.GetPosition(TopLevel.GetTopLevel(this)).Y - start) > 24)
                {
                    IsExpanded = e.GetPosition(TopLevel.GetTopLevel(this)).Y < start;
                    dragged = true;
                    e.Handled = true;
                    e.Pointer.Capture(null);
                }
                gripStart = null;
            }, RoutingStrategies.Tunnel);
            Content = new DockPanel { Children = { grip, scroll } };
            DockPanel.SetDock(grip, Dock.Top);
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

        internal static TextBlock Heading(string key)
        {
            TextBlock heading = new()
            {
                Text = LocalizedText.Get(key, CultureInfo.CurrentUICulture),
                FontSize = 12,
                FontWeight = FontWeight.SemiBold,
                Margin = new Thickness(4, 12, 4, 4)
            };
            _ = heading.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension("ThemeMuted"));
            return heading;
        }

        /// <summary>Writes the texts again after the language changed.</summary>
        internal void RefreshText()
        {
            ((TextBlock)list.Children[0]).Text = LocalizedText.Get("CadPanel.Parts", CultureInfo.CurrentUICulture);
            DescribeGrip();
            string[] keys = ["LPB_MoveShape", "LPB_CopyShape", "LPB_DeleteShape"];
            for (int i = 0; i < keys.Length; i++)
            {
                string? text = LocalizedText.Get("Wpf.mainwindow." + keys[i], CultureInfo.CurrentUICulture);
                AutomationProperties.SetName(actions.Children[i], text);
                ToolTip.SetTip(actions.Children[i], text);
            }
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

        internal void Follow(CadCanvas source)
        {
            canvas = source;
            IReadOnlyList<IDrawObject> selected = [.. source.DataModel.SelectedObjects];
            CadToolSettings? tool = Tool.Child as CadToolSettings;
            idle = selected.Count == 0 && tool == null;
            actions.IsVisible = phone && selected.Count > 0 && tool == null
                && source.CurrentCommand is SelectCommand or NoneCommand;
            FitPhoneHeight(phoneHeight);
            Values.IsVisible = !idle && tool == null;
            if (tool != null)
            {
                refresh.Stop();
                list.IsVisible = hint.IsVisible = false;
                name.ClearValue(FlowDirectionProperty);
                name.Text = tool.Title;
                size.Text = null;
                return;
            }

            if (idle)
            {
                // The canvas reports every pointer move, so the drawing is read a little later and only when it changed.
                refresh.Start();
                ShowDrawing();
                return;
            }

            refresh.Stop();
            list.IsVisible = hint.IsVisible = false;
            CultureInfo culture = source.CurrentUICulture;
            if (CadInspector.EqualDiameter(selected) is { } diameter)
            {
                name.Text = CadInspector.EqualHolesText(selected.Count, diameter, culture);
                name.FlowDirection = FlowDirection.LeftToRight;
                size.Text = null;
                return;
            }

            name.ClearValue(FlowDirectionProperty);
            RectangleF bounds = selected[0].GetBoundingRectWOThreshold();
            foreach (IDrawObject shape in selected.Skip(1))
            {
                bounds = RectangleF.Union(bounds, shape.GetBoundingRectWOThreshold());
            }

            name.Text = selected.Count == 1 ? ShapeName(selected[0])
                : OutlineName(selected) ?? string.Format(culture, LocalizedText.GetRequired("CadPanel.ShapeCount", culture), selected.Count);
            size.Text = CadCanvasControl.SelectionSizeText(selected, bounds, culture);
        }

        /// <summary>What the list calls the one outline that the selected shapes make up together.</summary>
        private string? OutlineName(IReadOnlyList<IDrawObject> selected)
        {
            return parts.Groups.FirstOrDefault(group => group.Count == 1 && group.Shapes.Count == selected.Count &&
                selected.All(group.Shapes.Contains)) is { } outline ? KindName(outline) : null;
        }

        private static string? KindName(DrawingPartGroup group)
        {
            return LocalizedText.Get(group.Kind == DrawingPartKind.Plate ? "CadPanel.Plate" : "CadPanel.Contour", CultureInfo.CurrentUICulture);
        }

        private static string ShapeName(IDrawObject shape)
        {
            CommonEnums.EShape kind = shape.ObjectType;
            string? tool = RoundedRectangle.TryRead(shape, out _, out _) ? "Rectangle"
                : kind is CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 ? "Arc"
                : kind == CommonEnums.EShape.Oval ? "Capsule"
                : kind is CommonEnums.EShape.Text or CommonEnums.EShape.MText ? "TopText"
                : kind is CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Polygon
                    or CommonEnums.EShape.Ellipse or CommonEnums.EShape.Spline or CommonEnums.EShape.Point or CommonEnums.EShape.RadiusSlot
                    ? kind.ToString() : null;
            return LocalizedText.GetRequired(tool == null ? "CadPanel.Contour" : $"Wpf.mainwindow.{tool}", CultureInfo.CurrentUICulture);
        }

        private void ShowDrawing()
        {
            name.ClearValue(FlowDirectionProperty);
            name.Text = LocalizedText.Get(phone ? "CadPanel.Parts" : "CadPanel.Drawing", CultureInfo.CurrentUICulture);
            size.Text = null;
            hint.Text = LocalizedText.Get("CadPanel.Empty", CultureInfo.CurrentUICulture);
            bool empty = parts.Groups.Count == 0 && parts.OpenContours.Count == 0;
            hint.IsVisible = empty && !reading;
            list.IsVisible = !empty;
            rows.IsVisible = parts.Groups.Count > 0;
            list.Children[0].IsVisible = rows.IsVisible && !phone;
        }

        private void ReadParts()
        {
            refresh.Stop();
            if (canvas is not { } source || !idle || !IsEffectivelyVisible)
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
            int state = State(drawing);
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
            rows.ItemsSource = parts.Groups;
            ShowCheck();
            if (idle)
            {
                ShowDrawing();
            }
        }

        /// <summary>A number that changes with every edit of the drawing.</summary>
        private static int State(List<IDrawObject> drawing)
        {
            HashCode state = new();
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
            check.Children.Add(Heading("CadPanel.Check"));
            int open = parts.OpenContours.Count;
            string text = open == 0 ? LocalizedText.GetRequired("CadPanel.AllClosed", CultureInfo.CurrentUICulture)
                : string.Format(CultureInfo.CurrentCulture, LocalizedText.GetRequired("CadPanel.OpenContours", CultureInfo.CurrentUICulture), open);
            if (open == 0)
            {
                check.Children.Add(Line(null, text, 0));
                return;
            }

            check.Children.Add(Choice("openshape", text, 0, [.. parts.OpenContours.SelectMany(contour => contour)]));
        }

        private Button Row(DrawingPartGroup group)
        {
            string text = group.SizeText(CultureInfo.CurrentUICulture);
            if (group.Kind != DrawingPartKind.Hole)
            {
                text = $"{KindName(group)} {text}";
            }

            // A plate that stands alone needs no count.
            if (group.Count > 1 || group.Depth > 0 || group.Kind == DrawingPartKind.Hole)
            {
                text = $"{group.Count} × {text}";
            }

            return Choice(group.Kind == DrawingPartKind.Hole ? "circle" : group.IsRectangle ? "rectangle" : "polygon", text, group.Depth, group.Shapes);
        }

        private static StackPanel Line(string? icon, string text, int depth)
        {
            StackPanel line = new() { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(4 + (depth * 16), 0, 0, 0) };
            if (icon != null)
            {
                AvaloniaCommandIcon picture = new() { IconName = icon, Width = 16, Height = 16, VerticalAlignment = VerticalAlignment.Center };
                _ = picture.Bind(AvaloniaCommandIcon.ForegroundProperty, new DynamicResourceExtension("ThemeText"));
                line.Children.Add(picture);
            }

            TextBlock label = new() { Text = text, FontSize = 13, VerticalAlignment = VerticalAlignment.Center };
            _ = label.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension("ThemeText"));
            if (text.Contains('Ø', StringComparison.Ordinal))
            {
                // A count with a diameter keeps its order in right-to-left languages.
                label.FlowDirection = FlowDirection.LeftToRight;
            }

            line.Children.Add(label);
            return line;
        }

        private Button Choice(string icon, string text, int depth, IReadOnlyList<IDrawObject> shapes)
        {
            Button choice = new()
            {
                Content = Line(icon, text, depth),
                MinHeight = phone ? 44 : 32,
                Padding = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                VerticalContentAlignment = VerticalAlignment.Center,
                Classes = { "part-row" }
            };
            AutomationProperties.SetName(choice, text);
            choice.Click += (_, _) => Select(shapes);
            return choice;
        }

        private void Select(IReadOnlyList<IDrawObject> shapes)
        {
            if (canvas is not { } source)
            {
                return;
            }

            source.SetCommand(new SelectCommand());
            source.DeselectShapes();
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
