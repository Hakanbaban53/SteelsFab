using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using SteelsCAM.Appearance;
using static SteelsCAM.Pipe.PipeEditorText;

namespace SteelsCAM.Pipe;

public sealed class PipesFrm : Form
{
    private readonly Label status;
    private readonly Label hint;

    public int OK { get; private set; }
    public DataGridView dataGridView1 { get; }

    public PipesFrm()
    {
        Text = PipeText("ConnectionBranches");
        Font = SystemFonts.MessageBoxFont;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.SizableToolWindow;
        ShowInTaskbar = false;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(650, 330);
        MinimumSize = new Size(310, 280);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(14) };
        status = PipeEditorLayout.Note(string.Empty, error: true);
        hint = PipeEditorLayout.Note(string.Empty, muted: true);
        hint.Visible = false;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var commands = PipeEditorLayout.Toolbar();
        commands.Controls.Add(PipeEditorLayout.Button(PipeText("AddBranch"), (_, _) => FocusNewRow()));
        commands.Controls.Add(PipeEditorLayout.Button(PipeText("RemoveSelectedBranch"), (_, _) => RemoveSelectedRow()));
        layout.Controls.Add(commands, 0, 0);

        dataGridView1 = new DataGridView
        {
            Name = "BranchDimensions",
            AccessibleName = PipeText("BranchDimensions"),
            Dock = DockStyle.Fill, Margin = new Padding(0, 6, 0, 0),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
            RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 42,
            RowHeadersWidth = 35,
            AllowUserToResizeRows = false, SelectionMode = DataGridViewSelectionMode.CellSelect,
            ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText,
            EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2
        };
        dataGridView1.RowTemplate.Height = 27;
        dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridView1.DefaultCellStyle.FormatProvider = CultureInfo.CurrentUICulture;
        dataGridView1.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        dataGridView1.DataBindingComplete += (_, _) => UpdateColumns();
        dataGridView1.CellValueChanged += (_, _) => status.Text = string.Empty;
        dataGridView1.CellValidating += ValidateBranchCell;
        dataGridView1.CellParsing += ParseBranchCell;
        dataGridView1.DataError += (_, e) =>
        {
            e.ThrowException = false;
            status.Text = PipeText("EnterAValidNumber");
        };
        var menu = new ContextMenuStrip();
        menu.Items.Add(PipeText("Cut"), null, (_, _) => CopyCells(cut: true));
        menu.Items.Add(PipeText("Copy"), null, (_, _) => CopyCells(cut: false));
        menu.Items.Add(PipeText("Paste"), null, (_, _) => PasteCells());
        dataGridView1.ContextMenuStrip = menu;
        Disposed += (_, _) => menu.Dispose();
        layout.Controls.Add(dataGridView1, 0, 1);

        layout.Controls.Add(hint, 0, 2);
        layout.Controls.Add(status, 0, 3);
        var footer = PipeEditorLayout.Toolbar();
        footer.FlowDirection = FlowDirection.RightToLeft;
        var apply = PipeEditorLayout.Button(SteelsCAM.Localization.LocalizedText.Get("Common.Apply"), (_, _) => ApplyRows(), primary: true);
        var cancel = PipeEditorLayout.Button(SteelsCAM.Localization.LocalizedText.Get("Common.Cancel"), (_, _) => Close());
        cancel.DialogResult = DialogResult.Cancel;
        footer.Controls.AddRange(new Control[] { apply, cancel });
        AcceptButton = apply;
        CancelButton = cancel;
        layout.Controls.Add(footer, 0, 4);
        Controls.Add(layout);
        WinFormsTheme.Track(this);
        WinFormsTheme.Apply(this, PipeAppearance.IsDark);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (Owner != null)
            Width = Math.Max(MinimumSize.Width, Math.Min(Width, Owner.ClientSize.Width));
    }

    internal void ExplainRadialDimensions()
    {
        hint.Text = PipeText("L1RunsFromTheVesselSurface");
        hint.Visible = true;
    }

    private void UpdateColumns()
    {
        foreach (DataGridViewColumn column in dataGridView1.Columns)
        {
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.MinimumWidth = FormsControlStyle.Scale(dataGridView1, 74);
            column.HeaderText = column.DataPropertyName switch
            {
                "B" => PipeText("BDiameterMm"),
                "L1" => PipeText("L1ExtensionMm"),
                "L2" => PipeText("L2PositionMm"),
                "Vz" => PipeText("VzRotation"),
                "Ang" => PipeText("BranchAngle"),
                "Pipe No" => PipeText("Branch"),
                "Pipe Length (L)" => PipeText("LLengthMm"),
                "Pipe Diameter (B)" => PipeText("BDiameterMm"),
                "Pipe Axial Angle (W)" => PipeText("WAxialAngle"),
                "Pipe Radial Angle (Vz)" => PipeText("VzRotation"),
                "Pipe Offset Length (K)" => PipeText("KOffsetMm"),
                _ => column.HeaderText
            };
        }
    }

    private void ValidateBranchCell(object sender, DataGridViewCellValidatingEventArgs e)
    {
        if (!dataGridView1.IsCurrentCellDirty || e.FormattedValue is not string text || string.IsNullOrWhiteSpace(text))
            return;

        var type = dataGridView1[e.ColumnIndex, e.RowIndex].ValueType;
        if ((type == typeof(double) || type == typeof(int)) && !TryBranchValue(text, type == typeof(int), out _))
        {
            status.Text = PipeText("EnterAValidNumber");
            e.Cancel = true;
        }
    }

    private void ParseBranchCell(object sender, DataGridViewCellParsingEventArgs e)
    {
        if (e.Value is not string text || (e.DesiredType != typeof(double) && e.DesiredType != typeof(int)))
            return;

        e.Value = TryBranchValue(text, e.DesiredType == typeof(int), out var value) ? value : DBNull.Value;
        e.ParsingApplied = true;
    }

    internal static bool TryBranchValue(string text, bool integer, out object result)
    {
        result = null;
        if (!TryNumber(text, out double value) || (integer && (value != Math.Truncate(value) || value is < int.MinValue or > int.MaxValue)))
            return false;
        result = integer ? (object)(int)value : value;
        return true;
    }

    private void FocusNewRow()
    {
        if (dataGridView1.NewRowIndex < 0 || !dataGridView1.EndEdit())
            return;
        dataGridView1.CurrentCell = dataGridView1[0, dataGridView1.NewRowIndex];
        dataGridView1.Focus();
        dataGridView1.BeginEdit(true);
    }

    private void RemoveSelectedRow()
    {
        var row = dataGridView1.CurrentRow;
        if (row == null || row.IsNewRow)
            return;
        dataGridView1.CancelEdit();
        if (row.DataGridView == dataGridView1 && !row.IsNewRow)
            dataGridView1.Rows.Remove(row);
    }

    private void ApplyRows()
    {
        if (!dataGridView1.EndEdit())
            return;
        if (dataGridView1.DataSource != null)
            BindingContext[dataGridView1.DataSource].EndCurrentEdit();
        var rows = dataGridView1.Rows.Cast<DataGridViewRow>().Where(row => !row.IsNewRow).ToArray();
        if (rows.Length is 0 or > 99)
        {
            status.Text = PipeText("EnterBetween1And99Branches");
            return;
        }
        var invalid = rows.SelectMany(row => row.Cells.Cast<DataGridViewCell>())
            .FirstOrDefault(cell => !TryNumber(Convert.ToString(cell.Value), out _));
        if (invalid != null)
        {
            status.Text = PipeText("FillInTheMissingOrInvalid");
            dataGridView1.CurrentCell = invalid;
            dataGridView1.Focus();
            return;
        }
        OK = 1;
        DialogResult = DialogResult.OK;
    }

    protected override bool ProcessCmdKey(ref Message message, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.V) && dataGridView1.ContainsFocus && !dataGridView1.IsCurrentCellInEditMode)
        {
            PasteCells();
            return true;
        }
        return base.ProcessCmdKey(ref message, keyData);
    }

    private void CopyCells(bool cut)
    {
        var contents = dataGridView1.GetClipboardContent();
        if (contents == null)
            return;
        Clipboard.SetDataObject(contents, copy: true);
        if (cut)
            foreach (DataGridViewCell cell in dataGridView1.SelectedCells)
                if (!cell.ReadOnly && !cell.OwningRow.IsNewRow)
                    cell.Value = DBNull.Value;
    }

    private void PasteCells()
    {
        if (dataGridView1.DataSource is not DataTable table || dataGridView1.CurrentCell is not DataGridViewCell origin
            || !dataGridView1.EndEdit())
            return;
        var lines = Clipboard.GetText().Replace("\r\n", "\n").TrimEnd('\n', '\r').Split('\n');
        if (lines.Length == 1 && lines[0].Length == 0)
            return;
        var entries = lines.Select(line => line.Split('\t')).ToArray();
        if (origin.RowIndex + entries.Length > 99 || entries.Any(row => row.Length + origin.ColumnIndex > table.Columns.Count))
        {
            status.Text = PipeText("ThePastedDimensionsDoNotFit");
            return;
        }
        var values = new object[entries.Length][];
        for (int row = 0; row < entries.Length; row++)
        {
            values[row] = new object[entries[row].Length];
            for (int column = 0; column < entries[row].Length; column++)
            {
                bool integer = table.Columns[origin.ColumnIndex + column].DataType == typeof(int);
                if (!TryBranchValue(entries[row][column], integer, out var value))
                {
                    status.Text = PipeText("OneOfThePastedCellsDoes");
                    return;
                }
                values[row][column] = value;
            }
        }
        for (int row = 0; row < values.Length; row++)
        {
            int index = origin.RowIndex + row;
            var destination = index >= table.Rows.Count ? table.Rows.Add() : table.Rows[index];
            for (int column = 0; column < values[row].Length; column++)
                destination[origin.ColumnIndex + column] = values[row][column];
        }
    }
}
