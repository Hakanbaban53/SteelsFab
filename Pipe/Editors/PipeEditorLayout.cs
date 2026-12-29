using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.Threading;
using static SteelsFab.Pipe.Geometry.PipeEditorText;

namespace SteelsFab.Pipe.Editors
{
    internal static class PipeEditorLayout
    {
        internal static void Add(Grid grid, Control control, int column, int row)
        {
            Grid.SetColumn(control, column);
            Grid.SetRow(control, row);
            grid.Children.Add(control);
        }

        /// <summary>The title row of the dimensions panel, with the diagram of the template when it has one.</summary>
        private static DockPanel PanelHeader(Func<Task>? showDiagram)
        {
            DockPanel header = new();
            if (showDiagram != null)
            {
                Button button = new() { Content = PipeText("Diagram"), Classes = { "pill" }, MinHeight = 32, FontSize = 12 };
                button.Click += async (_, _) => await showDiagram().ConfigureAwait(true);
                AutomationProperties.SetName(button, PipeText("DimensionDiagram"));
                DockPanel.SetDock(button, Dock.Right);
                header.Children.Add(button);
            }

            header.Children.Add(new TextBlock
            {
                Text = PipeText("Parts"),
                FontSize = 15,
                FontWeight = FontWeight.Bold,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center
            });
            return header;
        }

        /// <summary>A two-column grid of captioned dimension inputs.</summary>
        internal static Grid Fields(IEnumerable<(string Caption, Control Input)> fields)
        {
            Grid grid = new() { ColumnDefinitions = new ColumnDefinitions("*,*"), ColumnSpacing = 8, RowSpacing = 6 };
            foreach ((string caption, Control input) in fields)
            {
                int index = grid.Children.Count;
                if (index % 2 == 0)
                {
                    grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                }

                StackPanel field = new() { Spacing = 3, VerticalAlignment = VerticalAlignment.Bottom };
                field.Children.Add(new TextBlock { Text = caption, Classes = { "caption" }, TextWrapping = TextWrapping.Wrap });
                field.Children.Add(input);
                Add(grid, field, index % 2, index / 2);
            }

            return grid;
        }

        internal static TextBlock Note(string color)
        {
            TextBlock note = new() { TextWrapping = TextWrapping.Wrap };
            HideWhenEmpty(note);
            _ = note.Bind(TextBlock.ForegroundProperty, note.GetResourceObservable(color));
            return note;
        }

        /// <summary>Keeps an empty text from taking room between its neighbours.</summary>
        internal static void HideWhenEmpty(TextBlock text)
        {
            text.IsVisible = !string.IsNullOrEmpty(text.Text);
            text.PropertyChanged += (_, e) =>
            {
                if (e.Property == TextBlock.TextProperty)
                {
                    text.IsVisible = !string.IsNullOrEmpty(text.Text);
                }
            };
        }

        /// <summary>Names a control that shows only an icon.</summary>
        internal static void Describe(Control control, string name)
        {
            ToolTip.SetTip(control, name);
            AutomationProperties.SetName(control, name);
        }

        internal static void OnTextChanged(TextBox input, Action changed)
        {
            input.PropertyChanged += (_, args) =>
            {
                if (args.Property == TextBox.TextProperty)
                {
                    changed();
                }
            };
        }

        /// <summary>The dimensions panel: its title row, then the messages and the parts.</summary>
        internal static StackPanel Parameters(Func<Task>? showDiagram, params Control[] content)
        {
            StackPanel parameters = new() { Margin = new Thickness(12), Spacing = 9 };
            parameters.Children.Add(PanelHeader(showDiagram));
            parameters.Children.AddRange(content);
            return parameters;
        }

        internal static Button Button(string text, EventHandler<RoutedEventArgs> click, bool primary = false)
        {
            Button button = new() { Content = text, Classes = { "pill" } };
            button.Classes.Set("primary", primary);
            button.Click += click;
            return button;
        }

        internal static TextBox Input(string name, string caption, string value)
        {
            TextBox input = new()
            {
                Name = name,
                Text = value,
                MaxLength = 16,
                FlowDirection = FlowDirection.LeftToRight,
                Classes = { "dimension" }
            };
            TextInputOptions.SetContentType(input, TextInputContentType.Number);
            AutomationProperties.SetName(input, caption);
            AutomationProperties.SetAutomationId(input, name);
            input.GotFocus += (_, _) => input.SelectAll();
            return input;
        }

        /// <summary>Marks the input that holds a rejected value, or clears the mark from all inputs.</summary>
        internal static void MarkInvalid(IEnumerable<TextBox> inputs, TextBox? invalid)
        {
            foreach (TextBox input in inputs)
            {
                input.Classes.Set("invalid", input == invalid);
            }
        }

        internal static async Task ShowDiagram(Control owner, params string[] diagrams)
        {
            string title = PipeText("DimensionDiagram");
            Uri assets = new("avares://SteelsFab.Pipe/Diagrams/");
            ScrollViewer scroll = new() { Focusable = true };
            scroll.Styles.Add(new StyleInclude(assets) { Source = new Uri(assets, "DiagramStyles.axaml") });
            scroll.Resources["PipeDiagramOffset"] = PipeText("Offset");
            Grid layout = new() { Margin = new Thickness(9) };
            for (int i = 0; i < diagrams.Length; i++)
            {
                Viewbox diagram = (Viewbox)AvaloniaXamlLoader.Load(new Uri(assets, diagrams[i] + ".axaml"));
                diagram.MaxHeight = 340;
                Border frame = new()
                {
                    Child = diagram,
                    Margin = new Thickness(4),
                    VerticalAlignment = VerticalAlignment.Top
                };
                frame.Classes.Add("pipe-diagram");
                AutomationProperties.SetName(frame, diagrams.Length == 1 ? title : $"{title} {i + 1}");
                layout.Children.Add(frame);
            }

            void Arrange(double width)
            {
                int columns = Math.Min(diagrams.Length, Math.Max(1, (int)((width - 24) / 320)));
                if (layout.ColumnDefinitions.Count == columns)
                {
                    return;
                }

                layout.ColumnDefinitions.Clear();
                layout.RowDefinitions.Clear();
                for (int column = 0; column < columns; column++)
                {
                    layout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                }

                for (int row = 0; row < (diagrams.Length + columns - 1) / columns; row++)
                {
                    layout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                }

                for (int i = 0; i < diagrams.Length; i++)
                {
                    Grid.SetColumn(layout.Children[i], i % columns);
                    Grid.SetRow(layout.Children[i], i / columns);
                }
            }

            scroll.Content = layout;
            scroll.SizeChanged += (_, e) => Arrange(e.NewSize.Width);
            if (TopLevel.GetTopLevel(owner) is not Window window)
            {
                if (owner is ContentControl { Content: PipeEditorPanels editor })
                {
                    Arrange(owner.Bounds.Width);
                    editor.ShowDiagram(title, scroll);
                }
                return;
            }

            Window dialog = new()
            {
                Title = title,
                Content = scroll,
                Width = Math.Clamp(owner.Bounds.Width, 350, diagrams.Length == 1 ? 520 : 1120),
                Height = Math.Clamp(owner.Bounds.Height, 300, diagrams.Length == 1 ? 365 : 625),
                MinWidth = 320,
                MinHeight = 245,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false
            };
            dialog.KeyDown += (_, e) =>
            {
                if (e.Key != Key.Escape)
                {
                    return;
                }

                e.Handled = true;
                dialog.Close();
            };
            dialog.Opened += (_, _) => scroll.Focus();
            Arrange(dialog.Width);
            SteelsFab.CadCam.Shared.Core.DialogHelper.FitToWorkingArea(window, dialog);
            await dialog.ShowDialog(window).ConfigureAwait(true);
        }
    }

    /// <summary>Runs a calculation shortly after the last change, so that typing updates the views.</summary>
    internal sealed class PipeRecalculation
    {
        private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(400) };
        private readonly Action calculate;

        internal PipeRecalculation(Action calculate)
        {
            this.calculate = calculate;
            timer.Tick += (_, _) => Run();
        }

        internal void Request()
        {
            timer.Stop();
            timer.Start();
        }

        /// <summary>Calculates now and drops any pending request.</summary>
        internal void Run()
        {
            timer.Stop();
            calculate();
        }

        internal void Cancel()
        {
            timer.Stop();
        }
    }
}
