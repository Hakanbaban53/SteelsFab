using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class PropertyInputGrid : UserControl
    {
        private enum PropertyOrder { Original, Categorized, Alphabetical }

        private readonly List<(PropertyDescriptor Property, Control Editor)> editors = [];
        private object? selectedObject;
        private PropertyOrder order;

        public object? SelectedObject
        {
            get => selectedObject;
            set
            {
                selectedObject = value;
                LoadProperties();
            }
        }

        public PropertyInputGrid()
        {
            InitializeComponent();
        }

        internal void FocusFirstEditor()
        {
            (PropertyDescriptor Property, Control Editor) = editors.Find(item => item.Editor is not TextBox { IsReadOnly: true });
            _ = ((Editor ?? editors.FirstOrDefault().Editor)?.Focus());
        }

        internal bool TryCommit()
        {
            foreach ((PropertyDescriptor property, Control editor) in editors)
            {
                if (!CommitEditor(property, editor))
                {
                    _ = editor.Focus();
                    return false;
                }
            }
            return true;
        }

        private void LoadProperties()
        {
            propertyRows.Children.Clear();
            propertyRows.RowDefinitions.Clear();
            editors.Clear();
            helpName.Text = helpDescription.Text = inputError.Text = string.Empty;
            inputError.IsVisible = false;
            if (selectedObject == null)
            {
                return;
            }

            EditorMetadata.EnsureRegistered();
            TypeConverter converter = TypeDescriptor.GetConverterFromRegisteredType(selectedObject);
            IEnumerable<PropertyDescriptor> ordered = TypeDescriptor.GetPropertiesFromRegisteredType(selectedObject)
                .Cast<PropertyDescriptor>().Where(property => property.IsBrowsable);
            if (converter is OrderedPropertyObjectConverter)
            {
                ordered = ordered.OrderBy(property => property.Attributes.OfType<PropertyOrderAttribute>()
                    .FirstOrDefault()?.Order ?? int.MaxValue);
            }
            if (order != PropertyOrder.Original)
            {
                ordered = ordered.OrderBy(property => property.DisplayName, StringComparer.CurrentCultureIgnoreCase);
            }

            if (order == PropertyOrder.Categorized)
            {
                foreach (IGrouping<string, PropertyDescriptor> group in ordered.GroupBy(property => property.Category).OrderBy(group => group.Key))
                {
                    int row = AddRow();
                    TextBlock heading = new()
                    {
                        Text = group.Key,
                        Classes = { "property-label" },
                        FontWeight = Avalonia.Media.FontWeight.SemiBold
                    };
                    Grid.SetRow(heading, row);
                    Grid.SetColumnSpan(heading, 2);
                    propertyRows.Children.Add(heading);
                    foreach (PropertyDescriptor property in group)
                    {
                        AddProperty(property);
                    }
                }
                return;
            }

            foreach (PropertyDescriptor property in ordered)
            {
                AddProperty(property);
            }
        }

        private void Categorized_Click(object sender, RoutedEventArgs e)
        {
            Reorder(PropertyOrder.Categorized);
        }

        private void Alphabetical_Click(object sender, RoutedEventArgs e)
        {
            Reorder(PropertyOrder.Alphabetical);
        }

        private void Reorder(PropertyOrder requested)
        {
            if (!TryCommit())
            {
                return;
            }

            order = requested;
            LoadProperties();
            FocusFirstEditor();
        }

        private int AddRow()
        {
            propertyRows.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            return propertyRows.RowDefinitions.Count - 1;
        }

        private void AddProperty(PropertyDescriptor property)
        {
            int row = AddRow();
            TextBlock label = new() { Text = property.DisplayName, Classes = { "property-label" } };
            Control editor = CreateEditor(property);
            AutomationProperties.SetName(editor, property.DisplayName);
            AutomationProperties.SetAutomationId(editor, property.Name);
            label.PointerPressed += (_, _) => editor.Focus();
            AddCell(label, row, 0);
            AddCell(editor, row, 1);
            editors.Add((property, editor));
        }

        private void AddCell(Control child, int row, int column)
        {
            Border cell = new() { Child = child, Classes = { "property-cell" } };
            Grid.SetRow(cell, row);
            Grid.SetColumn(cell, column);
            propertyRows.Children.Add(cell);
        }

        private Control CreateEditor(PropertyDescriptor property)
        {
            object? value = property.GetValue(selectedObject);
            TypeConverter converter = property.ConverterFromRegisteredType;
            IEnumerable<object>? choices = !property.IsReadOnly && converter.GetStandardValuesExclusive()
                ? converter.GetStandardValues()?.Cast<object>() : null;

            Control editor;
            if (choices != null)
            {
                // Keep saved values that a converter omits from its list of standard values.
                Choice[] options = [.. choices.Append(value).Distinct().Select(option => new Choice(option, Format(property, option)))];
                ComboBox combo = new() { ItemsSource = options, SelectedItem = Array.Find(options, option => Equals(option.Value, value)) };
                combo.SelectionChanged += (_, _) => CommitEditor(property, combo);
                editor = combo;
            }
            else
            {
                TextBox textBox = new()
                {
                    Classes = { "application-dialog" },
                    Text = Format(property, value),
                    IsReadOnly = property.IsReadOnly || !converter.CanConvertFrom(typeof(string))
                };
                textBox.GotFocus += (_, _) => textBox.SelectAll();
                textBox.LostFocus += (_, _) =>
                {
                    if (editors.Any(item => ReferenceEquals(item.Editor, textBox)))
                    {
                        _ = CommitEditor(property, textBox);
                    }
                };
                editor = textBox;
            }
            editor.Classes.Add("property-editor");
            editor.GotFocus += (_, _) => ShowHelp(property, editor);
            return editor;
        }

        private void ShowHelp(PropertyDescriptor property, Control editor)
        {
            helpName.Text = property.DisplayName;
            helpDescription.Text = property.Description;
            inputError.Text = (string?)ToolTip.GetTip(editor);
            inputError.IsVisible = !string.IsNullOrEmpty(inputError.Text);
        }

        private bool CommitEditor(PropertyDescriptor property, Control editor)
        {
            object? current = property.GetValue(selectedObject);
            string? error = null;
            if (editor is TextBox { IsReadOnly: false } textBox)
            {
                string text = textBox.Text ?? string.Empty;
                if (text != Format(property, current))
                {
                    error = PropertyInputValues.SetFromText(selectedObject, property, text);
                }

                if (error == null)
                {
                    textBox.Text = Format(property, property.GetValue(selectedObject));
                }
            }
            else if (editor is ComboBox { SelectedItem: Choice choice } && !Equals(choice.Value, current))
            {
                error = PropertyInputValues.SetValue(selectedObject, property, choice.Value);
            }

            editor.Classes.Set("invalid", error != null);
            ToolTip.SetTip(editor, error == null ? null : LocalizedText.Get("Messages." + error));
            if (editor.IsFocused || error != null)
            {
                ShowHelp(property, editor);
            }

            return error == null;
        }

        private static string? Format(PropertyDescriptor property, object? value)
        {
            return value == null
                ? property.PropertyType == typeof(string) ? string.Empty : LocalizedText.Get("Wpf.frminputdialog.None")
                : property.ConverterFromRegisteredType.CanConvertTo(typeof(string))
                ? property.ConverterFromRegisteredType.ConvertToString(null, CultureInfo.CurrentCulture, value)
                : value.ToString();
        }

        private sealed record Choice(object? Value, string? Label)
        {
            public override string? ToString()
            {
                return Label;
            }
        }
    }
}
