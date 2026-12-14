using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Template = SteelsCAM.Pipe.PipeConnection.Template;
using SteelsCAM.Pipe.Properties;
using static SteelsCAM.Pipe.PipeEditorText;

namespace SteelsCAM.Pipe;

public class PipeConnectionEditor : Form
{
    private readonly Template template;
    private readonly TextBox[] inputs = new TextBox[23];
    private readonly int[] defaults;
    private readonly TableLayoutPanel measurements;
    private readonly PipeDevelopmentPane development;
    private readonly PipePreviewControl preview;
    private readonly PipeModelPane modelPane;
    private readonly Label message;
    private readonly bool hasSecondary;
    private readonly int branchRow;

    internal PipeConnectionEditor(Template template)
    {
        this.template = template;
        defaults = PipeConnection.DefaultDimensions(template);
        hasSecondary = PipeConnection.HasSecondary(template);
        branchRow = hasSecondary ? 3 : 2;
        ClientSize = new Size(1100, 650);
        var sidebar = new TableLayoutPanel { ColumnCount = 1, RowCount = 5, Padding = new Padding(12), Margin = new Padding(0), AutoSize = true };
        sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebar.Controls.Add(PipeEditorLayout.SectionHeader(PipeText("PipeDimensions"), ShowDiagram), 0, 0);

        measurements = new TableLayoutPanel { ColumnCount = 5, Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0) };
        measurements.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 101));
        for (int column = 1; column < 5; column++)
            measurements.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        AddHeading(0, PipeText("Part"));
        AddHeading(1, template == Template.Plane ? PipeText("W") : "Ø", "mm");
        AddHeading(2, PipeText("Wall"), "mm");
        AddHeading(3, PipeText("Length"), "mm");
        AddHeading(4, PipeText("Angle"), "°");
        AddRow(1, 0, 1, 2, 3, 4);
        if (hasSecondary)
            AddRow(2, 4, 6, 11, 16, 21);
        AddRow(branchRow, 1, 10, 9, 8, 7);
        AddRow(branchRow + 1, 2, 15, 14, 13, 12);
        AddRow(branchRow + 2, 3, 20, 19, 18, 17);
        sidebar.Controls.Add(measurements, 0, 1);

        var options = new TableLayoutPanel
        {
            ColumnCount = 2, AutoSize = true, Dock = DockStyle.Top, Margin = new Padding(0, 7, 0, 3)
        };
        options.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        options.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82));
        AddOption(options, 5, PipeText("K1DistanceFromAEndMm"));
        if (hasSecondary)
            AddOption(options, 22, PipeText("K2ABSpacingMm3"));
        if (template == Template.Radial)
            AddOption(options, 6, PipeText("SamplesPerTurn"));
        sidebar.Controls.Add(options, 0, 2);

        var actions = PipeEditorLayout.Toolbar();
        var calculate = PipeEditorLayout.Button(PipeText("Calculate"), (_, _) => Calculate(), primary: true);
        calculate.Name = "CalculateDevelopment";
        actions.Controls.Add(calculate);
        sidebar.Controls.Add(actions, 0, 3);
        AcceptButton = calculate;

        message = PipeEditorLayout.Note(string.Empty, error: true);
        sidebar.Controls.Add(message, 0, 4);
        preview = new PipePreviewControl();
        modelPane = new PipeModelPane(preview);
        development = new PipeDevelopmentPane(drawing => PipeDevelopmentExport.Save(drawing, this));
        development.SelectedPartChanged += preview.Highlight;
        PipeEditorLayout.Mount(this, sidebar, modelPane, development);
        SteelsCAM.Appearance.WinFormsTheme.Track(this);
        Calculate();
        foreach (var input in inputs.Where(input => input != null))
            input.TextChanged += (_, _) => { message.Text = string.Empty; development.SetOutdated(true); };
    }

    private void AddHeading(int column, string title, string unit = null) => measurements.Controls.Add(new Label
    {
        Text = unit == null ? title : $"{title}\n{unit}", AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 5, 4, 4),
        AccessibleName = unit == null ? title : $"{title} ({unit})",
        TextAlign = column == 0 ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter
    }, column, 0);

    private void AddRow(int row, int key, params int[] fields)
    {
        string name = PipeConnection.PartName(template, key);
        var marker = new PipePartLabel(name, key)
        {
            Name = $"DimensionsPart{key}", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 3, 0), Cursor = Cursors.Hand
        };
        marker.Click += (_, _) => ShowPart(key);
        measurements.Controls.Add(marker, 0, row);
        for (int column = 0; column < fields.Length; column++)
        {
            var field = fields[column];
            string caption = template == Template.Plane && column == 0
                ? (key == 4 ? PipeText("WidthMm") : PipeText("DiameterMm"))
                : measurements.GetControlFromPosition(column + 1, 0).AccessibleName;
            var input = field == 4 || (template == Template.Plane && field == 11)
                ? new Label { Text = field == 4 ? "0" : "–", AccessibleName = $"{name} {caption}", Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(2, 3, 9, 3) }
                : PipeEditorLayout.InputFrame(Input(field, $"{name} {caption}"));
            input.TabIndex = row * fields.Length + column;
            if (inputs[field] != null)
                inputs[field].Enter += (_, _) => ShowPart(key);
            measurements.Controls.Add(input, column + 1, row);
        }
    }

    private void ShowPart(int key)
    {
        development.SelectPart(key, PipeConnection.PartName(template, key));
        preview.Highlight(key);
    }

    private void AddOption(TableLayoutPanel options, int id, string title)
    {
        int row = options.RowCount++;
        var label = PipeEditorLayout.Note(title);
        label.Dock = DockStyle.None;
        label.Anchor = AnchorStyles.Left;
        label.Margin = new Padding(0, 3, 4, 3);
        options.Controls.Add(label, 0, row);
        var input = Input(id, title);
        options.Controls.Add(PipeEditorLayout.InputFrame(input), 1, row);
    }

    private TextBox Input(int id, string title) => inputs[id] = new TextBox
    {
        Name = "textBox" + id, AccessibleName = title, Text = defaults[id].ToString(), BorderStyle = BorderStyle.FixedSingle,
        TextAlign = HorizontalAlignment.Right, Dock = DockStyle.Fill, Margin = new Padding(2, 3, 4, 3), MaxLength = 16
    };

    private void Calculate()
    {
        var values = new double[inputs.Length];
        for (int i = 1; i < inputs.Length; i++)
        {
            if (inputs[i] != null && (!TryNumber(inputs[i].Text, out values[i]) || Math.Abs(values[i]) > 1_000_000))
            {
                ShowError(i, PipeText("EnterAValidNumber"));
                return;
            }
        }

        var result = PipeConnection.Calculate(template, values);
        if (result.Error != null)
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
        var field = inputs[id];
        message.Text = field == null ? error : $"{field.AccessibleName} — {error}";
        field?.Focus();
        field?.SelectAll();
    }

    private void ShowDiagram()
    {
        Image diagram = template switch
        {
            Template.Radial => Resources.radialpipe2,
            Template.Axial => Resources.expertt4,
            _ => Resources.expertduz
        };
        PipeEditorLayout.ShowDiagram(this, diagram);
    }
}
