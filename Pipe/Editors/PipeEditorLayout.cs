using System;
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
using Avalonia.Styling;
using SteelsCAM.Appearance;
using static SteelsCAM.Pipe.PipeEditorText;

namespace SteelsCAM.Pipe;

internal static class PipeEditorLayout
{
    internal static bool ShouldUsePreviewSideTools(Size size) => size.Width >= 460 && size.Height < 230;

    internal static void Add(Grid grid, Control control, int column, int row)
    {
        Grid.SetColumn(control, column);
        Grid.SetRow(control, row);
        grid.Children.Add(control);
    }

    internal static Control SectionHeader(string title, Func<Task> showDiagram)
    {
        var header = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), Margin = new Thickness(0, 0, 0, 5) };
        var heading = new TextBlock { Text = title, FontSize = 15, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap,
            VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 2, 6, 7) };
        Add(header, heading, 0, 0);
        if (showDiagram != null)
        {
            var button = Button(PipeText("Diagram"), async (_, _) => await showDiagram());
            AutomationProperties.SetName(button, PipeText("DimensionDiagram"));
            Add(header, button, 1, 0);
        }
        return header;
    }

    internal static TextBlock Note(string text = "", bool error = false)
    {
        var note = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 7, 0, 0) };
        if (error)
        {
            void ApplyTheme()
            {
                var colors = new ThemeColors(note.ActualThemeVariant == ThemeVariant.Dark);
                note.Foreground = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Danger));
            }
            note.ActualThemeVariantChanged += (_, _) => ApplyTheme();
            ApplyTheme();
        }
        return note;
    }

    internal static Control PartLabel(string text, int material)
    {
        var stripe = new Border { Width = 4, Margin = new Thickness(0, 2, 6, 2) };
        var label = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), VerticalAlignment = VerticalAlignment.Center };
        Add(label, stripe, 0, 0);
        Add(label, new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap }, 1, 0);
        AutomationProperties.SetName(label, text);
        void ApplyTheme()
        {
            var color = PipeCatalogArt.Metal(material, label.ActualThemeVariant == ThemeVariant.Dark);
            stripe.Background = new SolidColorBrush(Color.FromRgb(color.R, color.G, color.B));
        }
        label.ActualThemeVariantChanged += (_, _) => ApplyTheme();
        ApplyTheme();
        return label;
    }

    internal static Button Button(string text, EventHandler<RoutedEventArgs> click, bool primary = false)
    {
        var button = new Button { Content = text, MinHeight = 36, Padding = new Thickness(10, 2),
            HorizontalContentAlignment = HorizontalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 3, 4, 3), CornerRadius = new CornerRadius(6) };
        if (primary)
            button.Classes.Add("accent");
        button.Click += click;
        return button;
    }

    internal static TextBox Input(string name, string caption, string value)
    {
        var input = new TextBox { Name = name, Text = value, TextAlignment = TextAlignment.Right,
            MaxLength = 16, MinHeight = 36, Padding = new Thickness(4, 3), Margin = new Thickness(2, 3, 4, 3),
            FlowDirection = FlowDirection.LeftToRight, VerticalContentAlignment = VerticalAlignment.Center,
            CornerRadius = new CornerRadius(5) };
        TextInputOptions.SetContentType(input, TextInputContentType.Number);
        AutomationProperties.SetName(input, caption);
        AutomationProperties.SetAutomationId(input, name);
        input.GotFocus += (_, _) => input.SelectAll();
        return input;
    }

    internal static async Task ShowDiagram(Control owner, params string[] diagrams)
    {
        var title = PipeText("DimensionDiagram");
        var assets = new Uri("avares://SteelsCAM.Pipe/Diagrams/");
        var scroll = new ScrollViewer { Focusable = true };
        scroll.Styles.Add(new StyleInclude(assets) { Source = new Uri(assets, "DiagramStyles.axaml") });
        scroll.Resources["PipeDiagramOffset"] = PipeText("Offset");
        var layout = new Grid { Margin = new Thickness(9) };
        for (int i = 0; i < diagrams.Length; i++)
        {
            var diagram = (Viewbox)AvaloniaXamlLoader.Load(new Uri(assets, diagrams[i] + ".axaml"));
            diagram.MaxHeight = 340;
            var frame = new Border
            {
                Child = diagram, Margin = new Thickness(4), VerticalAlignment = VerticalAlignment.Top
            };
            frame.Classes.Add("pipe-diagram");
            AutomationProperties.SetName(frame, diagrams.Length == 1 ? title : $"{title} {i + 1}");
            layout.Children.Add(frame);
        }

        void Arrange(double width)
        {
            int columns = Math.Min(diagrams.Length, Math.Max(1, (int)((width - 24) / 320)));
            if (layout.ColumnDefinitions.Count == columns)
                return;
            layout.ColumnDefinitions.Clear();
            layout.RowDefinitions.Clear();
            for (int column = 0; column < columns; column++)
                layout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            for (int row = 0; row < (diagrams.Length + columns - 1) / columns; row++)
                layout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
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

        var dialog = new Window
        {
            Title = title, Content = scroll,
            Width = Math.Clamp(owner.Bounds.Width, 350, diagrams.Length == 1 ? 520 : 1120),
            Height = Math.Clamp(owner.Bounds.Height, 300, diagrams.Length == 1 ? 365 : 625),
            MinWidth = 320, MinHeight = 245, WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false
        };
        dialog.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Escape)
                return;

            e.Handled = true;
            dialog.Close();
        };
        dialog.Opened += (_, _) => scroll.Focus();
        Arrange(dialog.Width);
        CadCam.DialogHelper.FitToWorkingArea(window, dialog);
        await dialog.ShowDialog(window);
    }
}
