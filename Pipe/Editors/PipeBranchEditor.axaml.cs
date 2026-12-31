using SteelsFab.Pipe.Geometry;
using SteelsFab.CadCam;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.Localization;
using static SteelsFab.Pipe.Geometry.PipeEditorText;

namespace SteelsFab.Pipe.Editors
{
    internal sealed partial class PipeBranchEditor : UserControl
    {
        internal const int MaxBranches = 99;
        internal static readonly string[] Captions = ["BDiameterMm", "L1ExtensionMm", "L2PositionMm", "VzRotation", "BranchAngle"];
        private readonly ObservableCollection<ObservableCollection<string>> rows;

        internal VesselRadialPipes[]? Branches { get; private set; }
        internal event Action? Finished;

        public PipeBranchEditor() : this([])
        {
        }

        // The binding expression references only the indexer getter. Its AOT
        // write-back path also needs the inherited Collection<string>.Item setter.
        [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(ObservableCollection<string>))]
        internal PipeBranchEditor(IEnumerable<VesselRadialPipes> branches)
        {
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            hint.Text = PipeText("L1RunsFromTheVesselSurface");
            commands.Children.Add(PipeEditorLayout.Button(PipeText("AddBranch"), (_, _) => FocusNewRow()));
            commands.Children.Add(PipeEditorLayout.Button(PipeText("RemoveSelectedBranch"), (_, _) => RemoveSelectedRow()));
            Button apply = PipeEditorLayout.Button(LocalizedText.GetRequired("Common.Apply"), (_, _) => ApplyRows(), primary: true);
            apply.IsDefault = true;
            Button cancel = PipeEditorLayout.Button(LocalizedText.GetRequired("Common.Cancel"), (_, _) => Finished?.Invoke());
            cancel.IsCancel = true;
            footer.Children.Add(apply);
            footer.Children.Add(cancel);

            rows = new ObservableCollection<ObservableCollection<string>>(branches.Select(branch => new ObservableCollection<string>(
                new[] { branch.B, branch.C, branch.D, branch.Vz, branch.Ang }.Select(value => value.ToString("R", CultureInfo.CurrentUICulture.NumberFormat)))));
            BranchDimensions.ItemsSource = rows;
            AutomationProperties.SetName(BranchDimensions, PipeText("BranchDimensions"));
            for (int index = 0; index < Captions.Length; index++)
            {
                int column = index;
                TextBlock header = new()
                {
                    Text = PipeText(Captions[index]),
                    TextWrapping = TextWrapping.Wrap,
                    FlowDirection = FlowDirection
                };
                BranchDimensions.Columns.Add(new DataGridTextColumn
                {
                    Header = header,
                    SortMemberPath = $"[{index}]",
                    MinWidth = 62,
                    Width = new DataGridLength(1, DataGridLengthUnitType.Star),
                    Binding = CompiledBinding.Create<ObservableCollection<string>, string>(row => row[column], mode: BindingMode.TwoWay)
                });
            }

            BranchDimensions.PreparingCellForEdit += (_, args) =>
            {
                if (args.EditingElement is TextBox input)
                {
                    TextInputOptions.SetContentType(input, TextInputContentType.Number);
                }
            };
            BranchDimensions.CellEditEnding += ValidateBranchCell;
            BranchDimensions.AddHandler(KeyDownEvent, BranchGrid_KeyDown, RoutingStrategies.Tunnel);
            MenuItem copy = new() { Header = PipeText("Copy") };
            copy.Click += async (_, _) => await CopyCells(false).ConfigureAwait(true);
            MenuItem cut = new() { Header = PipeText("Cut") };
            cut.Click += async (_, _) => await CopyCells(true).ConfigureAwait(true);
            MenuItem paste = new() { Header = PipeText("Paste") };
            paste.Click += async (_, _) => await PasteCells().ConfigureAwait(true);
            BranchDimensions.ContextMenu = new ContextMenu { ItemsSource = new[] { cut, copy, paste } };
            ActualThemeVariantChanged += (_, _) => AppTheme.ApplyResources(this);
            AppTheme.ApplyResources(this);
        }

        internal void FocusFirstBranch()
        {
            if (rows.Count > 0)
            {
                FocusCell(rows[0], 0);
            }
        }

        private void ValidateBranchCell(object? sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.EditAction != DataGridEditAction.Commit || e.EditingElement is not TextBox input)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(input.Text) && !TryNumber(input.Text, out _))
            {
                status.Text = PipeText("EnterAValidNumber");
                e.Cancel = true;
                Dispatcher.UIThread.Post(() =>
                {
                    if (input.IsEffectivelyVisible && this.IsVisualAncestorOf(input) &&
                        TopLevel.GetTopLevel(this) is not Window { IsActive: false })
                    {
                        _ = input.Focus();
                        input.SelectAll();
                    }
                }, DispatcherPriority.Input);
            }
            else
            {
                status.Text = string.Empty;
            }
        }

        private void FocusNewRow()
        {
            if (BranchDimensions.SelectedItem != null && !BranchDimensions.CommitEdit())
            {
                return;
            }

            if (rows.Count == MaxBranches)
            {
                status.Text = PipeText("EnterBetween1And99Branches");
                return;
            }
            ObservableCollection<string> row = EmptyRow();
            rows.Add(row);
            FocusCell(row, 0);
            Dispatcher.UIThread.Post(() =>
            {
                if (IsVisible && BranchDimensions.SelectedItem == row)
                {
                    _ = BranchDimensions.BeginEdit();
                }
            }, DispatcherPriority.Loaded);
        }

        private static ObservableCollection<string> EmptyRow()
        {
            return new(Enumerable.Repeat(string.Empty, Captions.Length));
        }

        private void RemoveSelectedRow()
        {
            if (BranchDimensions.SelectedItem is not ObservableCollection<string> row)
            {
                return;
            }

            _ = BranchDimensions.CancelEdit();
            _ = rows.Remove(row);
            status.Text = string.Empty;
        }

        private void ApplyRows()
        {
            if (rows.Count is 0 or > MaxBranches)
            {
                status.Text = PipeText("EnterBetween1And99Branches");
                return;
            }
            if (!BranchDimensions.CommitEdit())
            {
                return;
            }

            VesselRadialPipes[] branches = new VesselRadialPipes[rows.Count];
            for (int i = 0; i < rows.Count; i++)
            {
                double[] values = new double[Captions.Length];
                for (int column = 0; column < values.Length; column++)
                {
                    if (TryNumber(rows[i][column], out values[column]))
                    {
                        continue;
                    }

                    status.Text = PipeText("FillInTheMissingOrInvalid");
                    FocusCell(rows[i], column);
                    return;
                }
                branches[i] = new VesselRadialPipes(values[0], values[1], values[2], values[3], values[4]);
            }
            Branches = branches;
            Finished?.Invoke();
        }

        private void FocusCell(ObservableCollection<string> row, int column)
        {
            DataGridColumn target = BranchDimensions.Columns[column];
            BranchDimensions.SelectedItem = row;
            BranchDimensions.CurrentColumn = target;
            BranchDimensions.ScrollIntoView(row, target);
            _ = BranchDimensions.Focus();
        }

        private async void BranchGrid_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                if (e.Source is TextBox)
                {
                    _ = BranchDimensions.CancelEdit();
                    status.Text = string.Empty;
                    _ = BranchDimensions.Focus();
                }
                else
                {
                    Finished?.Invoke();
                }

                return;
            }

            bool shortcut = e.KeyModifiers is KeyModifiers.Control or KeyModifiers.Meta;
            if (!shortcut || e.Source is TextBox || e.Key is not (Key.C or Key.X or Key.V))
            {
                return;
            }

            e.Handled = true;
            if (e.Key == Key.V)
            {
                await PasteCells().ConfigureAwait(true);
            }
            else
            {
                await CopyCells(e.Key == Key.X).ConfigureAwait(true);
            }
        }

        private async Task CopyCells(bool cut)
        {
            IClipboard? clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard == null || !BranchDimensions.CommitEdit() || BranchDimensions.SelectedItem is not ObservableCollection<string> active)
            {
                return;
            }

            ObservableCollection<string>[] selected = [.. rows.Where(BranchDimensions.SelectedItems.Contains)];
            int column = BranchDimensions.CurrentColumn?.DisplayIndex ?? 0;
            string text = selected.Length > 1
                ? string.Join(Environment.NewLine, selected.Select(row => string.Join("\t", row)))
                : active[column];
            await clipboard.SetTextAsync(text).ConfigureAwait(true);
            if (!cut)
            {
                return;
            }

            if (selected.Length > 1)
            {
                foreach (ObservableCollection<string> row in selected)
                {
                    for (int i = 0; i < row.Count; i++)
                    {
                        row[i] = string.Empty;
                    }
                }
            }
            else
            {
                active[column] = string.Empty;
            }
        }

        private async Task PasteCells()
        {
            IClipboard? clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard == null || BranchDimensions.SelectedItem is not ObservableCollection<string> origin ||
                !BranchDimensions.CommitEdit())
            {
                return;
            }

            int column = BranchDimensions.CurrentColumn?.DisplayIndex ?? 0;
            string? text = await clipboard.TryGetTextAsync().ConfigureAwait(true);
            int firstRow = rows.IndexOf(origin);
            if (string.IsNullOrEmpty(text) || firstRow < 0)
            {
                return;
            }

            string[][] entries = [.. text.Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd('\n', '\r').Split('\n').Select(line => line.Split('\t'))];
            if (firstRow + entries.Length > MaxBranches || entries.Any(row => row.Length + column > Captions.Length))
            {
                status.Text = PipeText("ThePastedDimensionsDoNotFit");
                return;
            }
            if (entries.Any(row => row.Any(value => !TryNumber(value, out _))))
            {
                status.Text = PipeText("OneOfThePastedCellsDoes");
                return;
            }
            for (int row = 0; row < entries.Length; row++)
            {
                int index = firstRow + row;
                if (index == rows.Count)
                {
                    rows.Add(EmptyRow());
                }

                for (int offset = 0; offset < entries[row].Length; offset++)
                {
                    rows[index][column + offset] = entries[row][offset];
                }
            }
            status.Text = string.Empty;
        }
    }
}
