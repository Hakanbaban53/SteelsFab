using SteelsCAM.Pipe.Geometry;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using ConnectionTemplate = SteelsCAM.Pipe.Geometry.PipeConnection.Template;
using static SteelsCAM.Pipe.Geometry.PipeEditorText;

namespace SteelsCAM.Pipe.Editors
{
    internal sealed class PipeConnectionEditor : UserControl, IDisposable
    {
        private const int MeasurementTableWidth = 420;
        private readonly ConnectionTemplate template;
        private readonly TextBox[] inputs = new TextBox[23];
        private readonly int[] defaults;
        private readonly Grid measurements = new() { ColumnDefinitions = new ColumnDefinitions("101,*,*,*,*") };
        private readonly List<TextBlock> tableHeadings = [];
        private readonly List<MeasurementRow> measurementRows = [];
        private readonly string[] headings = new string[5];
        private bool compactMeasurements;
        private readonly PipeDevelopmentPane development;
        private readonly PipePreviewControl preview;
        private readonly PipeModelPane modelPane;
        private readonly TextBlock message;

        internal PipeConnectionEditor(ConnectionTemplate template)
        {
            this.template = template;
            defaults = PipeConnection.DefaultDimensions(template);
            bool hasSecondary = PipeConnection.HasSecondary(template);
            int branchRow = hasSecondary ? 3 : 2;
            StackPanel sidebar = new() { Margin = new Thickness(12) };
            sidebar.Children.Add(PipeEditorLayout.SectionHeader(PipeText("PipeDimensions"), ShowDiagram));

            for (int row = 0; row < branchRow + 3; row++)
            {
                measurements.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            }

            AddHeading(0, PipeText("Part"));
            AddHeading(1, template == ConnectionTemplate.Plane ? PipeText("W") : "Ø", "mm");
            AddHeading(2, PipeText("Wall"), "mm");
            AddHeading(3, PipeText("Length"), "mm");
            AddHeading(4, PipeText("Angle"), "°");
            AddRow(1, 0, 1, 2, 3, 4);
            if (hasSecondary)
            {
                AddRow(2, 4, 6, 11, 16, 21);
            }

            AddRow(branchRow, 1, 10, 9, 8, 7);
            AddRow(branchRow + 1, 2, 15, 14, 13, 12);
            AddRow(branchRow + 2, 3, 20, 19, 18, 17);
            measurements.SizeChanged += (_, e) =>
            {
                if (e.WidthChanged)
                {
                    ArrangeMeasurements(e.NewSize.Width < MeasurementTableWidth);
                }
            };
            sidebar.Children.Add(measurements);

            Grid options = new() { ColumnDefinitions = new ColumnDefinitions("*,82"), Margin = new Thickness(0, 7, 0, 3) };
            AddOption(options, 5, PipeText("K1DistanceFromAEndMm"));
            if (hasSecondary)
            {
                AddOption(options, 22, PipeText("K2ABSpacingMm3"));
            }

            if (template == ConnectionTemplate.Radial)
            {
                AddOption(options, 6, PipeText("SamplesPerTurn"));
            }

            sidebar.Children.Add(options);

            Button calculate = PipeEditorLayout.Button(PipeText("Calculate"), (_, _) => Calculate(), primary: true);
            calculate.Name = "CalculateDevelopment";
            calculate.IsDefault = true;
            AutomationProperties.SetAutomationId(calculate, calculate.Name);
            sidebar.Children.Add(calculate);
            message = PipeEditorLayout.Note(error: true);
            sidebar.Children.Add(message);
            preview = new PipePreviewControl();
            modelPane = new PipeModelPane(preview);
            development = new PipeDevelopmentPane();
            development.SelectedPartChanged += preview.Highlight;
            Content = new PipeEditorPanels(sidebar, modelPane, development);

            Calculate();
            foreach (TextBox input in inputs.Where(input => input != null))
            {
                input.PropertyChanged += (_, args) =>
                {
                    if (args.Property != TextBox.TextProperty)
                    {
                        return;
                    }

                    message.Text = string.Empty;
                    development.SetOutdated(true);
                };
            }
        }

        private void AddHeading(int column, string title, string? unit = null)
        {
            headings[column] = unit == null ? title : $"{title} ({unit})";
            TextBlock label = new()
            {
                Text = unit == null ? title : $"{title}\n{unit}",
                Margin = new Thickness(0, 5, 4, 4),
                TextAlignment = column == 0 ? TextAlignment.Left : TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            AutomationProperties.SetName(label, headings[column]);
            tableHeadings.Add(label);
            PipeEditorLayout.Add(measurements, label, column, 0);
        }

        private void AddRow(int row, int key, params int[] fields)
        {
            string name = PipeConnection.PartName(template, key);
            Button marker = PipeEditorLayout.Button(name, (_, _) => ShowPart(key));
            marker.Content = PipeEditorLayout.PartLabel(name, key);
            marker.Padding = new Thickness(0, 2);
            marker.Background = Brushes.Transparent;
            marker.BorderThickness = new Thickness(0);
            marker.HorizontalAlignment = HorizontalAlignment.Stretch;
            marker.Name = $"DimensionsPart{key}";
            AutomationProperties.SetName(marker, name);
            AutomationProperties.SetAutomationId(marker, marker.Name);
            PipeEditorLayout.Add(measurements, marker, 0, row);
            Control[] editors = new Control[fields.Length];
            TextBlock[] labels = new TextBlock[fields.Length];
            for (int column = 0; column < fields.Length; column++)
            {
                int field = fields[column];
                string caption = template == ConnectionTemplate.Plane && column == 0
                    ? (key == 4 ? PipeText("WidthMm") : PipeText("DiameterMm"))
                    : headings[column + 1];
                string title = $"{name} {caption}";
                Control input;
                if (field == 4 || (template == ConnectionTemplate.Plane && field == 11))
                {
                    input = new TextBlock
                    {
                        Text = field == 4 ? "0" : "–",
                        TextAlignment = TextAlignment.Right,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(2, 3, 9, 3)
                    };
                    AutomationProperties.SetName(input, title);
                }
                else
                {
                    TextBox fieldInput = Input(field, title);
                    fieldInput.GotFocus += (_, _) => ShowPart(key);
                    input = fieldInput;
                }
                editors[column] = input;
                TextBlock label = new()
                {
                    Text = caption,
                    TextWrapping = TextWrapping.Wrap,
                    IsVisible = false,
                    Margin = new Thickness(3, 4, 4, 1)
                };
                labels[column] = label;
                measurements.Children.Add(label);
                PipeEditorLayout.Add(measurements, input, column + 1, row);
            }
            measurementRows.Add(new MeasurementRow(row, marker, editors, labels));
        }

        private void ArrangeMeasurements(bool compact)
        {
            if (compactMeasurements == compact)
            {
                return;
            }

            compactMeasurements = compact;
            measurements.ColumnDefinitions = new ColumnDefinitions(compact ? "*,*" : "101,*,*,*,*");
            measurements.RowDefinitions.Clear();
            const int rowsPerPart = 5;
            int rowCount = compact ? measurementRows.Count * rowsPerPart : measurementRows[^1].TableRow + 1;
            for (int row = 0; row < rowCount; row++)
            {
                measurements.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            }

            foreach (TextBlock heading in tableHeadings)
            {
                heading.IsVisible = !compact;
            }

            for (int partIndex = 0; partIndex < measurementRows.Count; partIndex++)
            {
                MeasurementRow part = measurementRows[partIndex];
                int partRow = compact ? partIndex * rowsPerPart : part.TableRow;
                Grid.SetRow(part.Marker, partRow);
                Grid.SetColumnSpan(part.Marker, compact ? 2 : 1);
                for (int field = 0; field < part.Editors.Length; field++)
                {
                    int column = compact ? field % 2 : field + 1;
                    int editorRow = compact ? partRow + 2 + (field / 2 * 2) : partRow;
                    TextBlock label = part.Labels[field];
                    label.IsVisible = compact;
                    Grid.SetColumn(label, column);
                    Grid.SetRow(label, compact ? editorRow - 1 : 0);
                    Grid.SetColumn(part.Editors[field], column);
                    Grid.SetRow(part.Editors[field], editorRow);
                }
            }
        }

        private sealed record MeasurementRow(int TableRow, Button Marker, Control[] Editors, TextBlock[] Labels);

        private void ShowPart(int key)
        {
            development.SelectPart(key, PipeConnection.PartName(template, key));
            preview.Highlight(key);
        }

        private void AddOption(Grid options, int id, string title)
        {
            int row = options.RowDefinitions.Count;
            options.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            TextBlock label = new()
            {
                Text = title,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 3, 4, 3)
            };
            PipeEditorLayout.Add(options, label, 0, row);
            PipeEditorLayout.Add(options, Input(id, title), 1, row);
        }

        private TextBox Input(int id, string title)
        {
            return inputs[id] = PipeEditorLayout.Input($"textBox{id}", title, defaults[id].ToString(CultureInfo.CurrentCulture));
        }

        private void Calculate()
        {
            double[] values = new double[inputs.Length];
            for (int i = 1; i < inputs.Length; i++)
            {
                if (inputs[i] != null && (!TryNumber(inputs[i].Text, out values[i]) || Math.Abs(values[i]) > 1_000_000))
                {
                    ShowError(i, PipeText("EnterAValidNumber"));
                    return;
                }
            }

            PipeDrawingResult result = PipeConnection.Calculate(template, values);
            if (!result.Succeeded)
            {
                ShowError(result.ErrorField, result.Error);
                return;
            }

            message.Text = string.Empty;
            preview.SetModel(result.Model);
            development.SetDrawings(result.Drawings);
            modelPane.SetPartLegend(preview.Model.Select(part => part.MaterialIndex)
                .OrderBy(key => key == 4 ? 1 : key == 0 ? 0 : key + 1)
                .Select(key => (PipeConnection.PartName(template, key), key)));
        }

        private void ShowError(int id, string error)
        {
            development.SetOutdated(true);
            TextBox field = inputs[id];
            message.Text = field == null ? error : $"{AutomationProperties.GetName(field)} — {error}";
            _ = (field?.Focus());
            field?.SelectAll();
        }

        internal PipeDraft CreateDraft()
        {
            double[] values = new double[inputs.Length];
            for (int i = 1; i < inputs.Length; i++)
            {
                if (inputs[i] != null && !TryNumber(inputs[i].Text, out values[i]))
                {
                    throw new InvalidDataException($"Invalid pipe dimension at field {i}.");
                }
            }

            return new PipeDraft { IsConnection = true, Editor = (int)template, Values = values };
        }

        internal bool ApplyDraft(PipeDraft draft)
        {
            if (draft == null || !draft.IsConnection || draft.Editor != (int)template || draft.Values.Length != inputs.Length)
            {
                return false;
            }

            for (int i = 1; i < inputs.Length; i++)
            {
                if (inputs[i] != null)
                {
                    inputs[i].Text = Format(draft.Values[i]);
                }
            }

            Calculate();
            return !development.IsOutdated;
        }

        private Task ShowDiagram()
        {
            return PipeEditorLayout.ShowDiagram(this, template switch
            {
                ConnectionTemplate.Radial => "RadialConnection",
                ConnectionTemplate.Axial => "AxialConnection",
                ConnectionTemplate.Plane => "PlaneConnection",
                ConnectionTemplate.Expert => "ExpertConnection",
                _ => "ExpertConnection"
            });
        }

        public void Dispose()
        {
            preview.Dispose();
        }
    }
}
