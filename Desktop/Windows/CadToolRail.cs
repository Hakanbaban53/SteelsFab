using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.Styling;

namespace SteelsFab.Desktop.Windows
{
    /// <summary>
    /// The one short strip of everyday drawing tools. Each entry presses the matching button of the
    /// full panels, so a command behaves the same from either place.
    /// </summary>
    internal sealed class CadToolRail : Border
    {
        internal StackPanel Tools { get; } = new() { Spacing = 1, Margin = new Thickness(3, 4) };

        public CadToolRail(params CommandToolButton?[] sources)
        {
            ArgumentNullException.ThrowIfNull(sources);
            Styles.Add(new StyleInclude(new Uri("avares://SteelsFab/Windows/"))
            {
                Source = new Uri("avares://SteelsFab/Windows/MainWindowCommandStyles.axaml")
            });
            Width = 76;
            BorderThickness = new Thickness(0, 0, 1, 0);
            _ = this.Bind(BackgroundProperty, new DynamicResourceExtension("ThemeRaised"));
            _ = this.Bind(BorderBrushProperty, new DynamicResourceExtension("ThemeBorder"));

            foreach (CommandToolButton? source in sources)
            {
                Tools.Children.Add(source is null ? new Separator() : Mirror(source));
            }
            More = new CommandToolButton { Name = "railMore", Classes = { "bottom-command", "rail", "more" }, IsMomentary = true };
            _ = More.Bind(CommandToolButton.HeaderProperty, new DynamicResourceExtension("TopAllTools"));
            _ = More.Bind(ToolTip.TipProperty, More.GetObservable(CommandToolButton.HeaderProperty));
            Tools.Children.Add(More);
            Child = new ScrollViewer { Content = Tools, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        }

        /// <summary>Shows or hides the full panels.</summary>
        public CommandToolButton More { get; }

        internal static CommandToolButton Mirror(CommandToolButton source)
        {
            CommandToolButton button = new() { Name = $"rail_{source.Name}", Classes = { "bottom-command", "rail" }, IsMomentary = true };
            // By key, because a button that waits inside a closed menu has not resolved its own header yet.
            _ = button.Bind(CommandToolButton.HeaderProperty, new DynamicResourceExtension(source.HeaderResourceKey));
            _ = button.Bind(CommandToolButton.IconNameProperty, source.GetObservable(CommandToolButton.IconNameProperty));
            _ = button.Bind(ToolTip.TipProperty, button.GetObservable(CommandToolButton.HeaderProperty));
            _ = button.Bind(ToggleButton.IsCheckedProperty, source.GetObservable(ToggleButton.IsCheckedProperty), BindingPriority.Style);
            _ = button.Bind(IsEnabledProperty, source.GetObservable(IsEnabledProperty));
            button.Click += (_, _) => source.InvokeClick();
            return button;
        }
    }
}
