using SteelsFab.CadCam.Shared.Controls.NumericTextBox;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class DrawingInputForm : UserControl
    {
        private readonly List<Field> fields = [];
        private readonly List<Expander> groups = [];
        private TextBox? lastEditor;

        public object? SelectedObject { get; }
        internal bool Accepted { get; private set; }
        internal event Action? Finished;

        internal Func<Task>? SelectStock { get; set; }
        internal Func<Task>? ImportSheet { get; set; }

        internal void UseTouchLayout()
        {
            Classes.Add("touch");
            foreach (Field field in fields)
            {
                if (field.Editor is DrawingNumericTextBox)
                {
                    TextInputOptions.SetContentType(field.Editor, TextInputContentType.Number);
                }
            }
        }

        public DrawingInputForm()
        {
            InitializeComponent();
            btnOk.Content = LocalizedText.Get("Common.Ok");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        }

        internal DrawingInputForm(object? inputParameter, bool showMouseInput, bool inlineActions) : this()
        {
            SelectedObject = inputParameter;
            DataContext = inputParameter;
            epdMouseInput.IsVisible = showMouseInput;
            if (inputParameter != null)
            {
                InitializeInputParameters(inputParameter, inlineActions);
            }
        }

        private void InitializeInputParameters(object inputParameter, bool inlineActions)
        {
            Type type = inputParameter.GetType();
            IEnumerable<MemberInfo> members = type.GetProperties().Cast<MemberInfo>()
                .Concat(type.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic))
                .Where(DrawingInputFormHelper.IsValidMember);
            foreach (IGrouping<string, MemberInfo> category in members.GroupBy(DrawingInputFormHelper.GetMemberCategory))
            {
                MemberInfo[] membersInGroup = [.. category];
                if (inlineActions && membersInGroup is [MethodInfo action])
                {
                    pnlMain.Children.Add(CreateActionButton(action));
                    continue;
                }

                StackPanel panel = new();
                foreach (MemberInfo member in membersInGroup)
                {
                    if (member is PropertyInfo property)
                    {
                        AddField(panel, property);
                    }
                    else if (member is MethodInfo method)
                    {
                        panel.Children.Add(CreateActionButton(method));
                    }
                }

                Border border = new() { Child = panel, Classes = { "round-dialog" } };
                if (string.IsNullOrEmpty(category.Key))
                {
                    pnlMain.Children.Add(border);
                    continue;
                }

                Expander group = new()
                {
                    Header = category.Key,
                    Content = border,
                    IsExpanded = groups.Count == 0,
                    Classes = { "input-group" }
                };
                group.Expanded += OnGroupExpanded;
                groups.Add(group);
                pnlMain.Children.Add(group);
            }
        }

        private void AddField(Panel panel, PropertyInfo property)
        {
            string label = DrawingInputFormHelper.GetMemberLabel(property);
            panel.Children.Add(new TextBlock { Text = label, Classes = { "input-label" } });
            TextBox editor = property.PropertyType == typeof(double) || property.PropertyType == typeof(int)
                ? new DrawingNumericTextBox
                {
                    TextBoxType = property.PropertyType == typeof(int) ? NumericTextBoxType.Int : NumericTextBoxType.Double,
                    // These dialogs use the unlocked numeric input, without a separate lock indicator.
                    InnerRightContent = null,
                    FlowDirection = FlowDirection.LeftToRight,
                    TextAlignment = TextAlignment.Right,
                    IsInputPositiveOnly = property.GetCustomAttribute<IsUnsignedDoubleAttribute>()?.IsUnsignedDouble == true,
                    IsInputNonZeroPositiveOnly = property.IsDefined(typeof(NonZeroPositiveDoubleIndicatorAttribute))
                }
                : new TextBox();
            editor.Classes.AddRange(["application-dialog", "parameter-input"]);
            editor.MaxLength = property.GetCustomAttribute<MaxDoubleValueLengthAttribute>()?.MaxLength ?? 0;
            AutomationProperties.SetName(editor, label);
            AutomationProperties.SetAutomationId(editor, property.Name);
            Field field = new(property, editor);
            fields.Add(field);
            RefreshField(field);
            editor.GotFocus += (_, _) =>
            {
                lastEditor = editor;
                editor.SelectAll();
            };
            editor.TextChanged += (_, _) => DialogHelper.ClearInvalidNumber(editor);
            editor.LostFocus += (_, _) => Commit(field);
            panel.Children.Add(editor);
        }

        private Button CreateActionButton(MethodInfo method)
        {
            Button button = new()
            {
                Content = DrawingInputFormHelper.GetMemberLabel(method),
                Classes = { "application-dialog", "parameter-input" }
            };
            AutomationProperties.SetAutomationId(button, method.Name);
            button.Click += method.CreateDelegate<EventHandler<RoutedEventArgs>>(SelectedObject);
            return button;
        }

        private void OnGroupExpanded(object? sender, RoutedEventArgs e)
        {
            foreach (Expander group in groups)
            {
                if (group != sender)
                {
                    group.IsExpanded = false;
                }
            }
        }

        private bool Commit(Field field)
        {
            if (SelectedObject is not { } selectedObject)
            {
                return false;
            }

            string text = field.Editor.Text ?? string.Empty;
            if (text == field.DisplayedValue)
            {
                return true;
            }

            object? value = text;
            if (field.Editor is DrawingNumericTextBox number)
            {
                try
                {
                    TypeConverter converter = TypeDescriptor.GetConverter(field.Property.PropertyType);
                    value = converter.ConvertFromString(null, CultureInfo.CurrentCulture, text);
                }
                catch (Exception error) when (error is FormatException or ArgumentException or OverflowException)
                {
                    return false;
                }
                double numericValue = Convert.ToDouble(value, CultureInfo.CurrentCulture);
                if (!double.IsFinite(numericValue) || (number.IsInputPositiveOnly && numericValue < 0)
                    || (number.IsInputNonZeroPositiveOnly && numericValue <= 0))
                {
                    return false;
                }
            }
            ValidationContext context = new(selectedObject) { MemberName = field.Property.Name };
            if (!Validator.TryValidateProperty(value, context, null))
            {
                return false;
            }

            field.Property.SetValue(selectedObject, value);
            field.DisplayedValue = text;
            foreach (Field entry in fields)
            {
                if (entry.Editor.Text == entry.DisplayedValue)
                {
                    RefreshField(entry);
                }
            }
            return true;
        }

        private void RefreshField(Field field)
        {
            object? value = field.Property.GetValue(SelectedObject);
            if (value is double number)
            {
                value = number.RoundToThreePrecision();
            }

            field.DisplayedValue = Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;
            field.Editor.Text = field.DisplayedValue;
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            if (SelectedObject is not { } selectedObject)
            {
                return;
            }

            _ = btnOk.Focus();
            foreach (Field field in fields)
            {
                if (!Commit(field))
                {
                    ShowInvalidField(field);
                    return;
                }
            }
            List<ValidationResult> results = [];
            if (!Validator.TryValidateObject(selectedObject, new ValidationContext(selectedObject), results, validateAllProperties: true))
            {
                Field? field = fields.Find(candidate => results.Any(result => result.MemberNames.Contains(candidate.Property.Name)));
                if (field != null)
                {
                    ShowInvalidField(field);
                }

                return;
            }
            if (SelectedObject is ScaleInputParam scale)
            {
                TextBox? dimensionEditor = fields.Find(field => field.Property.Name == nameof(ScaleInputParam.DesiredScalingFactor))?.Editor;
                if (dimensionEditor != null && groups.Exists(group => group.IsExpanded &&
                    group.Content is Border { Child: StackPanel panel } && panel.Children.Contains(dimensionEditor)))
                {
                    scale.UpdateScaleFromDimensions();
                }
            }
            Accept();
        }

        private void ShowInvalidField(Field field)
        {
            foreach (Expander group in groups)
            {
                if (group.Content is Border { Child: StackPanel panel } && panel.Children.Contains(field.Editor))
                {
                    group.IsExpanded = true;
                }
            }
            DialogHelper.ReportInvalidNumber(field.Editor);
            if (Classes.Contains("touch"))
            {
                field.Editor.BringIntoView();
                ToolTip.SetIsOpen(field.Editor, true);
            }
        }

        internal void Accept()
        {
            if (Accepted)
            {
                return;
            }

            Accepted = true;
            Finished?.Invoke();
        }

        private void OnDigitClick(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { Content: string key })
            {
                return;
            }

            TextBox? editor = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() as TextBox;
            editor ??= lastEditor is { IsEffectivelyVisible: true }
                ? lastEditor
                : fields.Find(field => field.Editor.IsEffectivelyVisible)?.Editor;
            if (editor == null)
            {
                return;
            }

            if (!editor.IsFocused)
            {
                _ = editor.Focus();
            }

            if (key == "Tab")
            {
                _ = (TopLevel.GetTopLevel(this)?.FocusManager?.TryMoveFocus(NavigationDirection.Next));
                return;
            }
            if (key is "Del" or "Backspace")
            {
                if (editor.SelectionStart == editor.SelectionEnd)
                {
                    if (key == "Del")
                    {
                        editor.SelectionEnd = Math.Min(editor.CaretIndex + 1, editor.Text?.Length ?? 0);
                    }
                    else
                    {
                        editor.SelectionStart = Math.Max(0, editor.CaretIndex - 1);
                    }
                }
                editor.SelectedText = string.Empty;
                return;
            }
            editor.RaiseEvent(new TextInputEventArgs
            {
                RoutedEvent = TextInputEvent,
                Text = key == "." ? CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator : key
            });
        }

        internal void FocusConfirmation()
        {
            _ = btnOk.Focus();
        }

        private void InputFields_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (Classes.Contains("side-actions") && lastEditor?.IsFocused == true)
            {
                lastEditor.BringIntoView();
            }
        }

        internal void FocusFirstField()
        {
            _ = (fields.Find(field => field.Editor.IsEffectivelyVisible)?.Editor.Focus());
        }

        private sealed record Field(PropertyInfo Property, TextBox Editor)
        {
            public string DisplayedValue { get; set; } = string.Empty;
        }
    }
}
