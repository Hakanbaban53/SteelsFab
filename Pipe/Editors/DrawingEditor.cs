using SteelsCAM.Pipe.Geometry;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using static SteelsCAM.Pipe.Geometry.PipeEditorText;

namespace SteelsCAM.Pipe.Editors
{
    internal sealed class DrawingEditor : UserControl, IDisposable
    {
        private readonly int secim;
        private readonly Func<PipeBranchEditor, Task> editBranches;
        private readonly PipeDevelopmentPane development;
        private readonly PipePreviewControl model;
        private readonly PipeModelPane modelPane;
        private readonly Dictionary<int, TextBox> parameterFields = [];
        private readonly TextBlock feedback;
        private ArrayList radialPipeList = [];
        private readonly ArrayList expertPipeList = [];

        internal DrawingEditor(int sec, Func<PipeBranchEditor, Task> editBranches)
        {
            secim = sec;
            this.editBranches = editBranches;
            model = new PipePreviewControl();
            modelPane = new PipeModelPane(model);
            development = new PipeDevelopmentPane();
            development.SelectedPartChanged += model.Highlight;
            feedback = PipeEditorLayout.Note(error: true);
            if (secim == 9)
            {
                radialPipeList.AddRange(PipeDrawingDefaults.VesselBranches());
            }

            BuildEditor();
            Calculate_Click(this, new RoutedEventArgs());
        }

        private void BuildEditor()
        {
            StackPanel parameters = new() { Margin = new Thickness(12) };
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
            parameters.Children.Add(PipeEditorLayout.SectionHeader(PipeText("PartDimensions"),
                diagrams.Length > 0 ? () => PipeEditorLayout.ShowDiagram(this, diagrams) : null));

            Grid fields = new() { ColumnDefinitions = new ColumnDefinitions("*,*") };
            parameters.Children.Add(fields);
            double[] defaults = PipeDrawingDefaults.Dimensions(secim);
            for (int i = 1; i < defaults.Length; i++)
            {
                AddParameter(fields, i, defaults[i]);
            }

            if (secim is 5 or 6 or 9)
            {
                AddParameter(fields, 16, 360);
            }

            WrapPanel toolbar = new();
            Button calculate = PipeEditorLayout.Button(PipeText("Calculate"), Calculate_Click, primary: true);
            calculate.Name = "CalculateDevelopment";
            calculate.IsDefault = true;
            AutomationProperties.SetAutomationId(calculate, calculate.Name);
            toolbar.Children.Add(calculate);
            if (secim == 9)
            {
                toolbar.Children.Add(PipeEditorLayout.Button(PipeText("EditBranches"), EditBranches_Click));
            }

            parameters.Children.Add(toolbar);
            parameters.Children.Add(feedback);
            Content = new PipeEditorPanels(parameters, modelPane, development);
        }

        private void AddParameter(Grid fields, int parameter, double value)
        {
            int index = parameterFields.Count;
            if (index % 2 == 0)
            {
                fields.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                fields.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            }
            (string label, int key) = PipeDrawing.FieldCaption(secim, parameter);
            TextBox field = PipeEditorLayout.Input($"textBox{parameter}", label, Format(value));
            parameterFields.Add(parameter, field);
            Control caption = key < 0 ? new TextBlock { Text = label, TextWrapping = TextWrapping.Wrap }
                : PipeEditorLayout.PartLabel(label, key);
            caption.Margin = new Thickness(3, 8, 3, 1);
            PipeEditorLayout.Add(fields, caption, index % 2, index / 2 * 2);
            PipeEditorLayout.Add(fields, field, index % 2, (index / 2 * 2) + 1);
            if (key >= 0)
            {
                field.GotFocus += (_, _) => { development.SelectPart(key); model.Highlight(key); };
            }

            field.PropertyChanged += (_, args) =>
            {
                if (args.Property != TextBox.TextProperty)
                {
                    return;
                }

                feedback.Text = string.Empty;
                development.SetOutdated(true);
            };
        }

        private void Calculate_Click(object? sender, RoutedEventArgs e)
        {
            double[] values = new double[17];
            foreach ((int index, TextBox field) in parameterFields)
            {
                if (!TryNumber(field.Text, out values[index]) || Math.Abs(values[index]) > 1_000_000)
                {
                    ShowInputError(field, PipeText("EnterAValidNumber"));
                    return;
                }
            }

            PipeDrawingResult result = PipeDrawing.Calculate(secim, values, radialPipeList, expertPipeList);
            if (!result.Succeeded)
            {
                ShowInputError(parameterFields.GetValueOrDefault(result.ErrorField), result.Error);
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
                Branches = [.. radialPipeList.Cast<VesselRadialPipes>().Select(CloneBranch)]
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
            Calculate_Click(this, new RoutedEventArgs());
            return !development.IsOutdated;
        }

        private static VesselRadialPipes CloneBranch(VesselRadialPipes branch)
        {
            return new(branch.B, branch.C, branch.D, branch.Vz, branch.Ang) { indexNo = branch.indexNo };
        }

        private void ShowInputError(TextBox? field, string message)
        {
            development.SetOutdated(true);
            feedback.Text = message.Trim();
            _ = (field?.Focus());
            field?.SelectAll();
        }

        private async void EditBranches_Click(object? sender, RoutedEventArgs e)
        {
            PipeBranchEditor editor = new(radialPipeList.Cast<VesselRadialPipes>());
            await editBranches(editor).ConfigureAwait(true);
            if (editor.Branches is not { } branches)
            {
                return;
            }

            radialPipeList = new ArrayList(branches);
            development.SetOutdated(true);
            Calculate_Click(sender, e);
        }

        public void Dispose()
        {
            model.Dispose();
        }
    }
}
