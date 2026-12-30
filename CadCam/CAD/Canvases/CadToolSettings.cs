using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Avalonia.VisualTree;
using SteelsFab.Appearance;
using SteelsFab.CadCam.Shared.Controls.NumericTextBox;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using SteelsFab.Localization;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAD.Canvases
{
    /// <summary>A drawing tool whose values stand beside the drawing while it runs.</summary>
    internal interface IToolWithSettings
    {
        CadToolSettings Settings { get; }
    }

    /// <summary>Transient geometry owned by a tool, never inserted into the drawing or its undo history.</summary>
    internal interface IToolWithPreview
    {
        IReadOnlyList<IDrawObject> Preview { get; }
    }

    /// <summary>The values of the running tool: in the side panel, or over the drawing where there is none.</summary>
    internal sealed class CadToolSettings : StackPanel
    {
        private readonly TextBlock hint = new() { FontSize = 13, TextWrapping = TextWrapping.Wrap, Margin = new Avalonia.Thickness(4, 10, 4, 0), IsVisible = false };
        private readonly TextBlock error = new() { Name = "toolError", FontSize = 13, TextWrapping = TextWrapping.Wrap, Margin = new Avalonia.Thickness(4, 6, 4, 0), IsVisible = false };
        private readonly StackPanel content = new();
        private readonly List<UniformGrid> groups = [];
        private AvaloniaCommandIcon? picture;
        private bool narrow;
        private DrawingNumericTextBox? typed;

        public CadToolSettings(string title)
        {
            Title = title;
            // In a wide drawer the values stay together instead of standing far apart.
            MaxWidth = 520;
            Styles.Add(new StyleInclude(new Uri("avares://SteelsFab.CadCam/"))
            {
                Source = new Uri("avares://SteelsFab.CadCam/Shared/Appearance/Overlays.axaml")
            });
            _ = hint.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension("ThemeMuted"));
            _ = error.Bind(TextBlock.ForegroundProperty, new DynamicResourceExtension("ThemeDanger"));
            Children.AddRange([content, error, hint]);
            // Before a switch or a tick box takes Enter for itself.
            AddHandler(KeyDownEvent, (_, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    e.Handled = true;
                    Confirm?.Invoke();
                    if (typed?.IsFocused == true)
                    {
                        typed.SelectAll();
                    }
                }
            }, RoutingStrategies.Tunnel);
        }

        public string Title { get; }

        /// <summary>What Enter does in a value box.</summary>
        public Action? Confirm { get; set; }

        /// <summary>What the tool waits for on the drawing.</summary>
        public string? Hint
        {
            get => hint.Text;
            set
            {
                hint.Text = value;
                ShowHint();
            }
        }

        // The task card over a narrow drawing tells the step already.
        private void ShowHint()
        {
            hint.IsVisible = !narrow && !string.IsNullOrEmpty(hint.Text);
        }

        /// <summary>Along the bottom of a narrow drawing the values stand in two columns.</summary>
        public bool IsNarrow
        {
            get => narrow;
            set
            {
                narrow = value;
                ShowHint();
                foreach (UniformGrid group in groups)
                {
                    group.Columns = narrow ? 2 : 1;
                }

                if (picture != null)
                {
                    picture.IsVisible = !narrow;
                }
            }
        }

        internal static string Text(string key)
        {
            return LocalizedText.GetRequired(key, CultureInfo.CurrentUICulture);
        }

        /// <summary>Typing goes on in the value box after a switch or a tick, unless no value was being typed.</summary>
        private void ReturnToTyping(object? sender, RoutedEventArgs e)
        {
            if (typed != null)
            {
                _ = (typed.IsEffectivelyVisible ? typed : FirstValue())?.Focus();
            }
        }

        private DrawingNumericTextBox? FirstValue()
        {
            return this.GetVisualDescendants().OfType<DrawingNumericTextBox>().FirstOrDefault(box => box.IsEffectivelyVisible);
        }

        public void ShowError(string? message)
        {
            error.Text = message;
            error.IsVisible = !string.IsNullOrEmpty(message);
        }

        public T Add<T>(T control) where T : Control
        {
            content.Children.Add(control);
            return control;
        }

        /// <summary>Shows what the tool does, where there is room for it.</summary>
        public AvaloniaCommandIcon AddPicture()
        {
            picture = Add(new AvaloniaCommandIcon
            {
                Width = 80,
                Height = 80,
                FlowDirection = FlowDirection.LeftToRight,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Avalonia.Thickness(0, 12, 0, 4),
                IsVisible = !narrow
            });
            _ = picture.Bind(AvaloniaCommandIcon.ForegroundProperty, new DynamicResourceExtension("ThemeText"));
            return picture;
        }

        /// <summary>Starts a set of value boxes that can be shown and hidden together.</summary>
        public UniformGrid AddGroup()
        {
            UniformGrid group = Add(new UniformGrid { Columns = narrow ? 2 : 1, Margin = new Avalonia.Thickness(0, 6, 0, 0) });
            groups.Add(group);
            return group;
        }

        public DrawingNumericTextBox AddNumber(UniformGrid group, string name, string text, double value, bool positive = true, bool whole = false)
        {
            DrawingNumericTextBox box = new()
            {
                Name = name,
                Text = Format(value),
                IsInputNonZeroPositiveOnly = positive,
                TextBoxType = whole ? NumericTextBoxType.Int : NumericTextBoxType.Double,
                RestoreInvalidOnBlur = true,
                FlowDirection = FlowDirection.LeftToRight
            };
            Avalonia.Automation.AutomationProperties.SetName(box, text);
            box.TextChanged += (_, _) => ShowError(null);
            box.GotFocus += (_, _) => typed = box;
            DockPanel.SetDock(box, Dock.Right);
            group.Children.Add(new DockPanel
            {
                Children =
                {
                    box,
                    new TextBlock { Classes = { "drawing-input-label" }, Text = text, TextWrapping = TextWrapping.Wrap }
                }
            });
            return box;
        }

        /// <summary>A switch between two choices; the first one is on.</summary>
        public (Panel Row, RadioButton First, RadioButton Second) AddChoice(string name, string first, string second)
        {
            RadioButton Segment(string part, string text)
            {
                RadioButton segment = new()
                {
                    Name = name + part,
                    Classes = { "segment" },
                    Content = new TextBlock { Text = text, FontSize = 13, TextTrimming = TextTrimming.CharacterEllipsis },
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    MinHeight = 36
                };
                segment.Click += ReturnToTyping;
                return segment;
            }

            RadioButton on = Segment("First", first);
            RadioButton other = Segment("Second", second);
            on.IsChecked = true;
            return (Add(new UniformGrid { Columns = 2, Margin = new Avalonia.Thickness(4, 10, 4, 0), Children = { on, other } }), on, other);
        }

        public CheckBox AddCheck(string name, string text, bool on)
        {
            CheckBox check = Add(new CheckBox
            {
                Name = name,
                IsChecked = on,
                Margin = new Avalonia.Thickness(4, 8, 4, 0),
                Content = new TextBlock { Text = text, FontSize = 13, TextWrapping = TextWrapping.Wrap }
            });
            check.Click += ReturnToTyping;
            return check;
        }

        /// <summary>The button that carries the tool out, the same as Enter in a value box.</summary>
        public Button AddApply(Action apply)
        {
            Confirm = apply;
            Button button = new()
            {
                Name = "toolApply",
                Classes = { "pill", "primary" },
                Content = Text("Common.Apply"),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                Margin = new Avalonia.Thickness(4, 12, 4, 0)
            };
            button.Click += (_, _) => Confirm?.Invoke();
            return Add(button);
        }

        /// <summary>Reads a value box; an empty or unfinished number is pointed out and not used.</summary>
        public bool TryRead(DrawingNumericTextBox box, out double value, bool reportError = true)
        {
            if (DoubleProperty.TryParseTyped(box.Text, out value) && double.IsFinite(value) && (value > 0 || !box.IsInputNonZeroPositiveOnly))
            {
                return true;
            }

            if (reportError)
            {
                ShowError(Text("Messages.INVALID_PROPERTY_VALUE_MESSAGE"));
                _ = box.Focus();
            }
            return false;
        }

        /// <summary>Puts the focus in the first value, selected, so that typing replaces it.</summary>
        public void FocusFirstValue()
        {
            if (!IsKeyboardFocusWithin)
            {
                ScreenKeyboard.FocusField(this, typed?.IsEffectivelyVisible == true ? typed : FirstValue());
            }
        }

        internal static string Format(double value)
        {
            return Math.Round(value, 3).ToString(CultureInfo.CurrentCulture);
        }
    }
}
