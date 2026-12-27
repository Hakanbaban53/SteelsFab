using SteelsFab.Pipe.Geometry;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using static SteelsFab.Pipe.Geometry.PipeEditorText;

namespace SteelsFab.Pipe.Editors
{
    internal sealed class DrawingEditor : UserControl, IDisposable
    {
        private const int VesselTemplate = 9;
        private const int SamplesField = 16;
        private readonly int secim;
        private readonly Func<PipeBranchEditor, Task> editBranches;
        private readonly PipeDevelopmentPane development;
        private readonly PipePreviewControl model;
        private readonly PipeModelPane modelPane;
        private readonly PipeRecalculation recalculation;
        private readonly Dictionary<int, TextBox> parameterFields = [];
        private readonly List<(PipePartCard Card, TextBox[] Inputs)> branchRows = [];
        private readonly List<Control> branchControls = [];
        private readonly PipeCardColumns cards = new();
        private readonly TextBlock feedback;
        private readonly TextBlock overlapWarning;
        private ArrayList radialPipeList = [];
        private int branchSlot;

        internal DrawingEditor(int sec, Func<PipeBranchEditor, Task> editBranches, bool custom = false)
        {
            secim = sec;
            this.editBranches = editBranches;
            model = new PipePreviewControl();
            modelPane = new PipeModelPane(model);
            development = new PipeDevelopmentPane();
            development.SelectedPartChanged += model.Highlight;
            recalculation = new PipeRecalculation(Calculate);
            feedback = PipeEditorLayout.Note(error: true);
            overlapWarning = PipeEditorLayout.Note();
            _ = overlapWarning.Bind(TextBlock.ForegroundProperty, overlapWarning.GetResourceObservable("ThemeWarning"));
            if (secim == VesselTemplate)
            {
                VesselRadialPipes[] defaults = PipeDrawingDefaults.VesselBranches();
                radialPipeList = new ArrayList(custom ? defaults[..1] : defaults);
            }

            BuildEditor();
            recalculation.Run();
        }

        private void BuildEditor()
        {
            string[] diagrams = secim switch
            {
                1 => ["TwoPieceElbow"],
                2 => ["Cylinder"],
                3 => ["MultiPieceElbow"],
                4 => ["YConnection"],
                5 => ["AngledOffsetConnection", "AngledOffsetConnectionEndView"],
                6 => ["RightAngleConnection"],
                7 => ["PipeOnFlatSurface"],
                9 => ["VesselFrontView", "VesselSideView", "VesselRadialBranchAngles"],
                12 => ["Cone"],
                _ => []
            };
            double[] defaults = PipeDrawingDefaults.Dimensions(secim);
            List<(int Field, double Value)> fields = [.. Enumerable.Range(1, defaults.Length - 1).Select(i => (i, defaults[i]))];
            if (secim is 5 or 6 or VesselTemplate)
            {
                fields.Add((SamplesField, 360));
            }

            // Shared dimensions lead, except when the only one is the sampling density.
            IEnumerable<IGrouping<int, (int Field, double Value)>> parts = fields
                .GroupBy(field => PipeDrawing.FieldCaption(secim, field.Field).Part)
                .OrderBy(group => group.Key >= 0 ? group.Key : group.All(field => field.Field == SamplesField) ? int.MaxValue : -1);
            foreach (IGrouping<int, (int Field, double Value)> part in parts)
            {
                cards.Children.Add(PartCard(part.Key, [.. part]));
                if (part.Key == 0)
                {
                    branchSlot = cards.Children.Count;
                }
            }

            if (secim == VesselTemplate)
            {
                RebuildBranches(FirstExpanded(radialPipeList.Count));
            }

            StackPanel parameters = new() { Margin = new Thickness(12), Spacing = 9 };
            parameters.Children.Add(PipeEditorLayout.PanelHeader(
                diagrams.Length > 0 ? () => PipeEditorLayout.ShowDiagram(this, diagrams) : null));
            parameters.Children.Add(feedback);
            parameters.Children.Add(overlapWarning);
            parameters.Children.Add(cards);
            Content = new PipeEditorPanels(parameters, modelPane, development);
        }

        private static bool[] FirstExpanded(int count)
        {
            return [.. Enumerable.Range(0, count).Select(i => i == 0)];
        }

        private PipePartCard PartCard(int key, (int Field, double Value)[] fields)
        {
            List<(string Caption, Control Input)> inputs = [];
            foreach ((int parameter, double value) in fields)
            {
                string label = PipeDrawing.FieldCaption(secim, parameter).Label;
                TextBox input = PipeEditorLayout.Input($"textBox{parameter}", label, Format(value));
                parameterFields.Add(parameter, input);
                inputs.Add((label, input));
            }

            // Only the vessel editor has enough parts to need folding.
            Func<string>? describe = secim == VesselTemplate && key == 0
                ? () => $"Ø {parameterFields[1].Text} · {parameterFields[2].Text} mm"
                : null;
            PipePartCard card = new(key < 0 ? PipeText("General") : PipeDrawing.PartName(secim, key), key,
                PipeEditorLayout.Fields(inputs), describe);
            if (key >= 0)
            {
                card.Selected += () => SelectPart(key);
            }

            foreach ((_, Control input) in inputs)
            {
                Watch((TextBox)input, card);
            }

            return card;
        }

        private void SelectPart(int key)
        {
            development.SelectPart(key);
            model.Highlight(key);
        }

        private void Watch(TextBox input, PipePartCard card)
        {
            input.PropertyChanged += (_, args) =>
            {
                if (args.Property != TextBox.TextProperty)
                {
                    return;
                }

                card.Refresh();
                development.SetOutdated(true);
                recalculation.Request();
            };
        }

        // The branch cards and their buttons sit between the vessel card and the shared settings.
        private void RebuildBranches(IReadOnlyList<bool> expanded)
        {
            foreach (Control control in branchControls)
            {
                _ = cards.Children.Remove(control);
            }

            branchControls.Clear();
            branchRows.Clear();
            VesselRadialPipes[] branches = [.. radialPipeList.Cast<VesselRadialPipes>()];
            for (int i = 0; i < branches.Length; i++)
            {
                branchRows.Add(BranchCard(i, branches[i], expanded[i], removable: branches.Length > 1));
                branchControls.Add(branchRows[i].Card);
            }

            Button add = new() { Content = "+  " + PipeText("AddBranch"), Classes = { "add-part" } };
            add.Click += (_, _) => CopyBranch(branchRows.Count - 1);
            add.IsEnabled = branches.Length < PipeBranchEditor.MaxBranches;
            AutomationProperties.SetAutomationId(add, "AddBranch");
            Button table = new() { Content = PipeText("EditBranches"), Classes = { "pill" } };
            table.Click += EditBranches_Click;
            branchControls.Add(add);
            branchControls.Add(table);
            cards.Children.InsertRange(branchSlot, branchControls);
        }

        private (PipePartCard, TextBox[]) BranchCard(int index, VesselRadialPipes branch, bool expanded, bool removable)
        {
            double[] values = [branch.B, branch.C, branch.D, branch.Vz, branch.Ang];
            TextBox[] inputs = [.. values.Select((value, field) => PipeEditorLayout.Input($"branch{index}Field{field}",
                PipeText(PipeBranchEditor.Captions[field]), value.ToString("R", CultureInfo.CurrentUICulture.NumberFormat)))];
            Button duplicate = CardAction("IconCopy", PipeText("DuplicateBranch"), () => CopyBranch(index));
            Button remove = CardAction("IconDelete", PipeText("RemoveBranch"), () => RemoveBranch(index));
            remove.IsEnabled = removable;
            PipePartCard card = new(PipeDrawing.PartName(secim, index + 1), 1 + (index % 3),
                PipeEditorLayout.Fields(inputs.Select((input, field) => (PipeText(PipeBranchEditor.Captions[field]), (Control)input))),
                () => $"Ø {inputs[0].Text} · L2 {inputs[2].Text} · {inputs[3].Text}° / {inputs[4].Text}°", expanded,
                [duplicate, remove]);
            card.Selected += () => SelectPart(index + 1);
            foreach (TextBox input in inputs)
            {
                Watch(input, card);
            }

            return (card, inputs);
        }

        private static Button CardAction(string icon, string name, Action action)
        {
            PathIcon glyph = new() { Width = 16, Height = 16 };
            _ = glyph.Bind(PathIcon.DataProperty, glyph.GetResourceObservable(icon));
            Button button = new() { Content = glyph, Classes = { "round", "small" } };
            ToolTip.SetTip(button, name);
            AutomationProperties.SetName(button, name);
            button.Click += (_, _) => action();
            return button;
        }

        /// <summary>Adds a copy of a branch, turned a quarter so that the two do not sit on each other.</summary>
        private void CopyBranch(int source)
        {
            if (ReadBranches() is not { } branches || branches.Count >= PipeBranchEditor.MaxBranches)
            {
                return;
            }

            VesselRadialPipes copy = CloneBranch(branches[source]);
            copy.Vz = (copy.Vz + 90) % 360;
            branches.Insert(source + 1, copy);
            List<bool> expanded = [.. branchRows.Select(row => row.Card.IsExpanded)];
            expanded.Insert(source + 1, true);
            ApplyBranches(branches, expanded);
        }

        private void RemoveBranch(int index)
        {
            if (ReadBranches() is not { } branches)
            {
                return;
            }

            branches.RemoveAt(index);
            List<bool> expanded = [.. branchRows.Select(row => row.Card.IsExpanded)];
            expanded.RemoveAt(index);
            ApplyBranches(branches, expanded);
        }

        private void ApplyBranches(IEnumerable<VesselRadialPipes> branches, IReadOnlyList<bool> expanded)
        {
            radialPipeList = new ArrayList(branches.ToArray());
            RebuildBranches(expanded);
            development.SetOutdated(true);
            recalculation.Run();
        }

        /// <summary>The branches as typed, or null after pointing at the first value that is not a number.</summary>
        private List<VesselRadialPipes>? ReadBranches()
        {
            List<VesselRadialPipes> branches = [];
            foreach ((PipePartCard card, TextBox[] inputs) in branchRows)
            {
                double[] values = new double[inputs.Length];
                for (int i = 0; i < inputs.Length; i++)
                {
                    if (!TryNumber(inputs[i].Text, out values[i]))
                    {
                        card.IsExpanded = true;
                        ShowInputError(inputs[i], PipeText("EnterAValidNumber"));
                        return null;
                    }
                }

                branches.Add(new VesselRadialPipes(values[0], values[1], values[2], values[3], values[4]));
            }

            return branches;
        }

        private IEnumerable<TextBox> AllInputs => parameterFields.Values.Concat(branchRows.SelectMany(row => row.Inputs));

        private void Calculate()
        {
            PipeEditorLayout.MarkInvalid(AllInputs, null);
            overlapWarning.Text = string.Empty;
            double[] values = new double[17];
            foreach ((int index, TextBox field) in parameterFields)
            {
                if (!TryNumber(field.Text, out values[index]) || Math.Abs(values[index]) > 1_000_000)
                {
                    ShowInputError(field, PipeText("EnterAValidNumber"));
                    return;
                }
            }

            if (secim == VesselTemplate)
            {
                if (ReadBranches() is not { } branches)
                {
                    return;
                }

                radialPipeList = new ArrayList(branches);
            }

            PipeDrawingResult result = PipeDrawing.Calculate(secim, values, radialPipeList, []);
            if (!result.Succeeded)
            {
                ShowInputError(parameterFields.GetValueOrDefault(result.ErrorField), result.Error);
                if (secim == VesselTemplate && result.ErrorField == 0)
                {
                    PointAtMisfit(values, result.Error);
                }

                return;
            }

            feedback.Text = string.Empty;
            model.SetModel(result.Model);
            development.SetDrawings(result.Drawings, result.Detail);
            PipePreviewPart[] distinctParts = [.. model.Model.GroupBy(part => part.SelectionKey).Select(group => group.First())];
            if (distinctParts.Length <= 5)
            {
                modelPane.SetPartLegend(distinctParts.Select(part => (PipeDrawing.PartName(secim, part.SelectionKey), part.MaterialIndex)));
            }
            else
            {
                modelPane.SetPartLegend([]);
            }

            if (secim == VesselTemplate)
            {
                WarnAboutOverlaps(values[1] * .5);
            }
        }

        // Points at the first branch that the vessel cannot take, and at the input that is wrong when a single one is.
        private void PointAtMisfit(double[] values, string error)
        {
            VesselRadialPipes[] branches = [.. radialPipeList.Cast<VesselRadialPipes>()];
            for (int index = 0; index < Math.Min(branches.Length, branchRows.Count); index++)
            {
                VesselRadialPipes branch = branches[index];
                // The inputs of a branch card are the diameter, extension, position, rotation and angle.
                int field = branch.B < 0.001 || branch.B > values[1] ? 0
                    : branch.C <= 0 ? 1
                    : branch.D < 0 || branch.D > values[2] ? 2
                    : branch.Ang is < 0 or >= 180 ? 4
                    : -1;
                if (field < 0 && new RadialVesselCut(values[1] * .5, branch).Fits(values[2]))
                {
                    continue;
                }

                branchRows[index].Card.IsExpanded = true;
                feedback.Text = $"{PipeDrawing.PartName(secim, index + 1)}: " +
                    (branch.B > values[1] ? PipeText("BranchTooWide") : error.Trim());
                if (field >= 0)
                {
                    PipeEditorLayout.MarkInvalid(AllInputs, branchRows[index].Inputs[field]);
                }

                return;
            }
        }

        // Each branch is cut against the vessel only, so openings that run into each other need the user's attention.
        private void WarnAboutOverlaps(double radius)
        {
            RadialVesselCut[] cuts = [.. radialPipeList.Cast<VesselRadialPipes>().Select(branch => new RadialVesselCut(radius, branch))];
            for (int i = 0; i < cuts.Length; i++)
            {
                for (int j = i + 1; j < cuts.Length; j++)
                {
                    if (cuts[i].Overlaps(cuts[j]))
                    {
                        overlapWarning.Text = $"{PipeDrawing.PartName(secim, i + 1)} + {PipeDrawing.PartName(secim, j + 1)}: " +
                            PipeText("BranchesOverlap");
                        return;
                    }
                }
            }
        }

        internal PipeDraft CreateDraft()
        {
            double[] values = new double[parameterFields.Keys.DefaultIfEmpty().Max() + 1];
            foreach ((int index, TextBox field) in parameterFields)
            {
                if (!TryNumber(field.Text, out values[index]))
                {
                    throw new InvalidDataException($"Invalid pipe dimension at field {index}.");
                }
            }

            return new PipeDraft
            {
                Editor = secim,
                Values = values,
                Branches = ReadBranches() ?? throw new InvalidDataException("Invalid pipe branch dimension.")
            };
        }

        internal bool ApplyDraft(PipeDraft draft)
        {
            if (draft == null || draft.IsConnection || draft.Editor != secim || draft.Values.Length <= 1)
            {
                return false;
            }

            foreach ((int index, TextBox field) in parameterFields)
            {
                if (index >= draft.Values.Length)
                {
                    return false;
                }

                field.Text = Format(draft.Values[index]);
            }
            radialPipeList = new ArrayList(draft.Branches.Select(CloneBranch).ToArray());
            if (secim == VesselTemplate)
            {
                RebuildBranches(FirstExpanded(radialPipeList.Count));
            }

            // Dimensions that do not calculate still open, with the editor pointing at them.
            recalculation.Run();
            return true;
        }

        private static VesselRadialPipes CloneBranch(VesselRadialPipes branch)
        {
            return new(branch.B, branch.C, branch.D, branch.Vz, branch.Ang) { indexNo = branch.indexNo };
        }

        private void ShowInputError(TextBox? field, string message)
        {
            recalculation.Cancel();
            development.SetOutdated(true);
            feedback.Text = message.Trim();
            PipeEditorLayout.MarkInvalid(AllInputs, field);
        }

        private async void EditBranches_Click(object? sender, RoutedEventArgs e)
        {
            PipeBranchEditor editor = new(ReadBranches() ?? radialPipeList.Cast<VesselRadialPipes>());
            await editBranches(editor).ConfigureAwait(true);
            if (editor.Branches is { } branches)
            {
                ApplyBranches(branches, FirstExpanded(branches.Length));
            }
        }

        public void Dispose()
        {
            recalculation.Cancel();
            model.Dispose();
        }
    }
}
