using SteelsFab.Pipe.Geometry;
using System.Globalization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using ConnectionTemplate = SteelsFab.Pipe.Geometry.PipeConnection.Template;
using static SteelsFab.Pipe.Geometry.PipeEditorText;

namespace SteelsFab.Pipe.Editors
{
    internal sealed class PipeConnectionEditor : UserControl, IDisposable
    {
        private readonly ConnectionTemplate template;
        private readonly TextBox[] inputs = new TextBox[23];
        private readonly Dictionary<TextBox, PipePartCard> inputCards = [];
        private readonly PipeCardColumns cards = new();
        private readonly int[] defaults;
        private readonly PipeDevelopmentPane development;
        private readonly PipePreviewControl preview;
        private readonly PipeModelPane modelPane;
        private readonly PipeRecalculation recalculation;
        private readonly TextBlock message;

        internal PipeConnectionEditor(ConnectionTemplate template)
        {
            this.template = template;
            defaults = PipeConnection.DefaultDimensions(template);
            bool hasSecondary = PipeConnection.HasSecondary(template);
            preview = new PipePreviewControl();
            modelPane = new PipeModelPane(preview);
            development = new PipeDevelopmentPane();
            development.SelectedPartChanged += preview.Highlight;
            recalculation = new PipeRecalculation(Calculate);
            message = PipeEditorLayout.Note(error: true);

            AddPart(0, expanded: true, 1, 2, 3, 4);
            if (hasSecondary)
            {
                AddPart(4, expanded: false, 6, 11, 16, 21);
            }

            AddPart(1, expanded: true, 10, 9, 8, 7);
            AddPart(2, expanded: false, 15, 14, 13, 12);
            AddPart(3, expanded: false, 20, 19, 18, 17);

            List<(int Id, string Title)> options = [(5, PipeText("K1DistanceFromAEndMm"))];
            if (hasSecondary)
            {
                options.Add((22, PipeText("K2ABSpacingMm3")));
            }

            if (template == ConnectionTemplate.Radial)
            {
                options.Add((6, PipeText("SamplesPerTurn")));
            }

            AddCard(new PipePartCard(PipeText("General"), -1,
                PipeEditorLayout.Fields(options.Select(option => (option.Title, (Control)Input(option.Id, option.Title))))),
                options.Select(option => option.Id));

            StackPanel parameters = new() { Margin = new Thickness(12), Spacing = 9 };
            parameters.Children.Add(PipeEditorLayout.PanelHeader(ShowDiagram));
            parameters.Children.Add(message);
            parameters.Children.Add(cards);
            Content = new PipeEditorPanels(parameters, modelPane, development);

            recalculation.Run();
            foreach (TextBox input in inputCards.Keys)
            {
                input.PropertyChanged += (_, args) =>
                {
                    if (args.Property != TextBox.TextProperty)
                    {
                        return;
                    }

                    inputCards[input].Refresh();
                    development.SetOutdated(true);
                    recalculation.Request();
                };
            }
        }

        // The fields are the diameter, wall, length and angle of the part, in that order.
        private void AddPart(int key, bool expanded, params int[] fields)
        {
            string name = PipeConnection.PartName(template, key);
            bool plate = template == ConnectionTemplate.Plane && key == 4;
            string[] captions =
            [
                plate ? PipeText("WidthMm") : PipeText("DiameterMm"),
                $"{PipeText("Wall")} (mm)",
                $"{PipeText("Length")} (mm)",
                $"{PipeText("Angle")} (°)"
            ];
            // The main pipe lies at a fixed angle and a plate has no wall of its own.
            (string Caption, int Id)[] editable = [.. fields.Select((id, column) => (captions[column], id))
                .Where(field => field.id != 4 && !(plate && field.id == 11))];
            PipePartCard card = new(name, key,
                PipeEditorLayout.Fields(editable.Select(field => (field.Caption, (Control)Input(field.Id, $"{name} {field.Caption}")))),
                () => $"{(plate ? PipeText("W") : "Ø")} {inputs[fields[0]].Text} · {inputs[fields[2]].Text} mm" +
                    (inputs[fields[3]] is { } angle ? $" · {angle.Text}°" : string.Empty),
                expanded);
            card.Selected += () => ShowPart(key);
            card.Title.Name = $"DimensionsPart{key}";
            AutomationProperties.SetAutomationId(card.Title, card.Title.Name);
            AddCard(card, editable.Select(field => field.Id));
        }

        private void AddCard(PipePartCard card, IEnumerable<int> ids)
        {
            foreach (int id in ids)
            {
                inputCards.Add(inputs[id], card);
            }

            // The summary reads the inputs, which exist only now.
            card.Refresh();
            cards.Children.Add(card);
        }

        private void ShowPart(int key)
        {
            development.SelectPart(key, PipeConnection.PartName(template, key));
            preview.Highlight(key);
        }

        private TextBox Input(int id, string title)
        {
            return inputs[id] = PipeEditorLayout.Input($"textBox{id}", title, defaults[id].ToString(CultureInfo.CurrentCulture));
        }

        private void Calculate()
        {
            PipeEditorLayout.MarkInvalid(inputCards.Keys, null);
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
            recalculation.Cancel();
            development.SetOutdated(true);
            TextBox? field = inputs[id];
            message.Text = field == null ? error : $"{AutomationProperties.GetName(field)} — {error}";
            if (field != null)
            {
                inputCards[field].IsExpanded = true;
            }

            PipeEditorLayout.MarkInvalid(inputCards.Keys, field);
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

            // Dimensions that do not calculate still open, with the editor pointing at them.
            recalculation.Run();
            return true;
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
            recalculation.Cancel();
            preview.Dispose();
        }
    }
}
