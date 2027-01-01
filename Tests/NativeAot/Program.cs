using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Numerics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Collections;
using Avalonia.Data;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PdfSharp.Pdf.IO;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.Data.Model;
using SteelsFab.Data.Providers;
using SteelsFab.Data.Storage;
using SteelsFab.Desktop.Windows;
using SteelsFab.Pipe.Editors;
using SteelsFab.Pipe.Geometry;
using PdfSharp.Pdf;

internal sealed class ProbeApplication : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
    }
}

internal static class Program
{
    private static string output = "";
    private static string nest = "";
    private static int failures;

    [STAThread]
    public static int Main(string[] args)
    {
        if (args is not [var outputDirectory, var nestFile])
        {
            Console.Error.WriteLine("Usage: SteelsFab.Tests <output directory> <.NEST file>");
            return 2;
        }
        output = Path.GetFullPath(outputDirectory);
        nest = Path.GetFullPath(nestFile);
        _ = Directory.CreateDirectory(output);
        Environment.SetEnvironmentVariable("STEELSFAB_PROFILE_ROOT", Path.Combine(output, "profile"));
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
        _ = AppBuilder.Configure<ProbeApplication>().UsePlatformDetect().SetupWithoutStarting();
        Run("json", Json);
        Run("catalog-filters", Catalog);
        Run("aether", Aether);
        Run("property-grid", PropertyGrid);
        Run("datagrid", DataGrid);
        Run("part-table", PartTable);
        Run("report-notes", ReportNotes);
        Run("pdf", Pdf);
        Run("nest", Nest);
        Run("3d", ThreeD);
        return failures == 0 ? 0 : 1;
    }

    private static void Run(string name, Action action)
    {
        try
        {
            action();
            Console.WriteLine($"PASS {name}");
        }
#pragma warning disable CA1031 // Report every failed check instead of stopping at the first one.
        catch (Exception error)
#pragma warning restore CA1031
        {
            failures++;
            Console.WriteLine($"FAIL {name}: {error}");
        }
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void Json()
    {
        string path = Path.Combine(output, "updates.json");
        File.WriteAllText(path, /*lang=json,strict*/ """{"AutoCheck":false,"IncludePrerelease":true,"SkippedVersion":"1.2.3"}""");
        UpdatePreference preference = UpdatePreference.Read(path);
        Require(preference == new UpdatePreference(false, true, "1.2.3"), "old update preference");
        preference.Save(path);
        Require(UpdatePreference.Read(path) == preference, "update preference roundtrip");
        string pipe = Path.Combine(output, "old.pipejob");
        File.WriteAllText(pipe, /*lang=json,strict*/ """{"Version":1,"Editor":9,"Values":[200,6,37.25],"Branches":[{"indexNo":7,"B":80,"C":120,"D":350,"Vz":-15,"Ang":37}]}""");
        PipeDraft draft = PipeDraftFile.Load(pipe);
        Require(draft.Branches.Single().indexNo == 7 && draft.Branches.Single().Vz == -15, "old pipejob");
        PipeDraftFile.Save(pipe, draft);
        Require(PipeDraftFile.Load(pipe).Branches.Single().D == 350, "pipejob roundtrip");
        using MaterialCatalog catalog = new(false, Path.Combine(output, "materials.json"));
        MaterialDataSet.MaterialThicknessRow row = catalog.GetThickness(51)!;
        catalog.SaveThickness(51, row.Thickness, row.Offset, 5417);
        using MaterialCatalog reopened = new(false, Path.Combine(output, "materials.json"));
        Require(reopened.GetThickness(51)!.CuttingSpeed == 5417, "material catalog changes");
    }

    private static void Catalog()
    {
        MaterialDataSet data = MaterialDataProvider.MaterialDataSet;
        Require(data.Tables.Cast<DataTable>().SelectMany(table => table.Columns.Cast<DataColumn>())
            .All(column => new[] { typeof(string), typeof(long), typeof(double), typeof(bool) }.Contains(column.DataType)
                && column.Expression.Length == 0), "catalog primitive schema");
        MaterialDataSet.MaterialThicknessRow row = data.MaterialThickness.FindByMaterialThicknessId(51)!;
        int material = (int)row.MaterialId;
        int type = (int)row.MaterialTypeId;
        Require(MaterialThicknessDataProvider.Instance.GetMaterialThicknesses(material, type).Count > 0, "material/type filter");
        Require(MaterialThicknessDataProvider.Instance.GetMaterialThicknesses(material)!.Count > 0, "material filter");
        Require(MaterialThicknessDataProvider.Instance.GetMaterialThickness(51)!.Count == 1, "thickness id filter");
        Require(MaterialTypeDataProvider.Instance.GetMaterialTypes(material).Count > 0, "material types filter");
        Require(MaterialTypeDataProvider.Instance.GetMaterialTypes(material, 51)!.Count > 0, "type IN filter");
        MaterialDataSet.MaterialMasterRow master = data.MaterialMaster.FindByMaterialId(material)!;
        Require(MaterialMasterDataProvider.Instance.GetMaterialMasters((int)master.MachineId).Count > 0, "machine filter");
        Require(MaterialLeadSettingsDataProvider.Instance.GetMaterialLeadSettingRow(51) != null, "lead filter");
        Require(MaterialAlternativeLeadSettingsDataProvider.Instance.GetMaterialLeadSettingRow(51) != null, "alternative lead filter");
        using DataSet selected = CatalogRows.Select(data.MaterialThickness, $"MaterialId={material}", "Thickness ASC");
        Require(selected.Tables[0].Rows.Count > 0, "catalog snapshot select");
        double cutting = new ExportEssiCommand { MaterialThicknessDetails = data.MaterialThickness }.GetBevelCuttingSpeedForSide(row.Thickness);
        Require(cutting > 0, "bevel side speed filter");
        CamCanvas canvas = new()
        {
            ObjConfiguration = Configuration.GetConfigurationByApplicationMode(CommonEnums.EApplicationMode.CAM)
        };
        canvas.ConfigurationSettings.MaterialTypeId = type;
        canvas.ConfigurationSettings.MaterialThicknessId = 51;
        BevelOffset.CurrentCanvas = canvas;
        BevelOffset.ClearMaterialThicknessDetails();
        BevelOffset.FetchMaterialThicknessDetails();
        Require(BevelOffset.GetCuttingOffset(row.Thickness, 0, canvas.ConfigurationSettings, 1, out double speed) >= 0 && speed > 0, "bevel thickness-id filter");
        Require(BevelOffset.GetCuttingOffset(row.Thickness, 30, canvas.ConfigurationSettings, 1, out speed) >= 0 && speed > 0, "bevel slant-thickness filter");
        Require(BevelOffset.GetBevelCuttingSpeed(15, row.Thickness) > 0, "bevel speed filter");
        Console.WriteLine($"catalog columns={data.Tables.Cast<DataTable>().Sum(t => t.Columns.Count)} selected={selected.Tables[0].Rows.Count} bevel-side={cutting}");
    }

    private static void Aether()
    {
        UnitPoint[] result = [.. FPSimplifyHelper.Simplify(
            [new(0, 0), new(5, 0), new(10, 0), new(10, 10), new(0, 10), new(0, 0)], .1f)];
        Require(result.Length is >= 4 and < 6, "Aether Douglas-Peucker output");
        Console.WriteLine("Aether simplified points=" + result.Length);
    }

    private sealed class Input
    {
        public double Distance { get; set; } = 2;
    }

    private static void PropertyGrid()
    {
        EditorMetadata.Register<Input>();
        Input input = new();
        PropertyInputGrid grid = new() { SelectedObject = input };
        PropertyDescriptor property = TypeDescriptor.GetPropertiesFromRegisteredType(input)[nameof(Input.Distance)]!;
        Require(PropertyInputValues.SetFromText(input, property, "12") == null && input.Distance == 12, "registered converter edit");
        Require(PropertyInputValues.SetFromText(input, property, "NaN") != null && input.Distance == 12, "invalid edit rejected");
        Require(grid.TryCommit(), "property grid commit");
        DrawingInputForm form = new(new ScaleInputParam(), false, false);
        Require(form.SelectedObject is ScaleInputParam, "drawing form preserved members");
        EditorMetadata.Register<PolygonParameter>();
        foreach (IShapeParameter shape in new IShapeParameter[] { new CircleParameter(new UnitPoint(1, 2), 100), new PolygonParameter(new UnitPoint(1, 2), 100, 6) })
        {
            ShapeDimensionCommand.IDrawObjDimension dimension =
                ShapeDimensionCommand.ShapeDimensionAdapter.GetDrawObjDimension(shape)!;
            Require(new PropertyInputGrid { SelectedObject = dimension }.TryCommit(), "dimension " + dimension.GetType().Name);
            Console.WriteLine("dimension ok " + dimension.GetType().Name);
        }
        Require(new DoubleConverter().ConvertFromString(null, CultureInfo.GetCultureInfo("en-US"), "12.5") is 12.5, "decimal");
        PropertyInputGrid polygon = new() { SelectedObject = new PolygonParameter(new UnitPoint(1, 2), 100, 6) };
        Require(polygon.TryCommit(), "nested property converters");
        CheckEnum<CadFontStyle>();
        CheckEnum<CommonEnums.EArc3PDirection>();
        CheckEnum<CommonEnums.EArc3Type>();
        CheckEnum<CommonEnums.EMeasurementUnit>();
        CheckEnum<VectorTextParam.VectorType>();
    }

    private static void CheckEnum<T>() where T : struct, Enum
    {
        TypeConverter converter = TypeDescriptor.GetConverterFromRegisteredType(typeof(T));
        // Do not call GetValues<T> in the probe: only production's RegisterEnum
        // must root the enum array used by the converter's non-generic path.
        string[] expected = Enum.GetNames<T>();
        Require(converter.GetStandardValues()!.Count == expected.Length, $"enum choices {typeof(T)}");
        foreach (string name in expected)
        {
            Require(Equals(Enum.Parse<T>(name), converter.ConvertFromInvariantString(name)), $"enum conversion {typeof(T)}");
        }
    }

    private static void DataGrid()
    {
        PipeBranchEditor editor = new([new VesselRadialPipes(80, 120, 350, 0, 37), new VesselRadialPipes(20, 50, 200, 90, 45)]);
        DataGrid grid = editor.FindControl<DataGrid>("BranchDimensions")!;
        ObservableCollection<ObservableCollection<string>> rows =
            (ObservableCollection<ObservableCollection<string>>)grid.ItemsSource!;
        DataGridTextColumn column = (DataGridTextColumn)grid.Columns[0];
        TextBox text = new() { DataContext = rows[0] };
        using IDisposable binding = text.Bind(TextBox.TextProperty, (CompiledBinding)column.Binding!);
        Require(text.Text == "80", "grid compiled index read");
        text.Text = "95";
        Require(rows[0][0] == "95", "grid edit writeback");
        grid.SelectedItem = rows[0];
        Require(grid.SelectedIndex == 0, "grid row selection");
        DataGridCollectionView view = new(rows);
        grid.ItemsSource = view;
        grid.CanUserSortColumns = true;
        Window window = new() { Title = "Native AOT DataGrid probe", Content = editor, Width = 700, Height = 400 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        grid.CurrentColumn = column;
        grid.SelectedItem = rows[0];
        grid.ScrollIntoView(rows[0], column);
        grid.UpdateLayout();
        Require(grid.BeginEdit(), "begin real cell edit");
        Dispatcher.UIThread.RunJobs();
        TextBox cell = grid.GetVisualDescendants().OfType<TextBox>().First(control => control.IsVisible && control.Text == "95");
        cell.Text = "97";
        Require(grid.CommitEdit(DataGridEditingUnit.Cell, true), "commit real cell edit");
        Require(rows[0][0] == "97", "real grid cell writes to model");
        column.Sort();
        Dispatcher.UIThread.RunJobs();
        Require(((ObservableCollection<string>)view.Cast<object>().First())[0] == "20", "grid ascending sort");
        using (RenderTargetBitmap image = new(new PixelSize(700, 400)))
        {
            image.Render(window);
            image.Save(Path.Combine(output, "datagrid.png"), PngBitmapEncoderOptions.Default);
        }
        window.Close();
    }

    private static void PartTable()
    {
        AddPart form = new();
        DataGrid grid = form.FindControl<DataGrid>("dgvShapeDetails")!;
        ObservableCollection<AddPartDataGrid> parts = (ObservableCollection<AddPartDataGrid>)grid.ItemsSource!;
        AddPartDataGrid part = new() { ShapeName = "1003", Quantity = 1, Width = 100, Height = 100, Notes = new ExtraInfo { Note = "a", Note1 = "b" }, DrawingShapes = [] };
        parts.Add(part);
        Window window = new() { Content = form, Width = 1000, Height = 700 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        EditCell(grid, part, 1, "1003", "1004");
        EditCell(grid, part, 2, "1", "25");
        EditCell(grid, part, 5, "a", "note");
        EditCell(grid, part, 6, "b", "note 1");
        Require(part is { ShapeName: "1004", Quantity: 25, Notes: { Note: "note", Note1: "note 1" } }, "part table writes to the part");
        window.Close();
    }

    private static void ReportNotes()
    {
        PdfReportSettings settings = new();
        DataGrid grid = settings.FindControl<DataGrid>("dgvShapeDetails")!;
        UcOptionDialog.PartInfoItem row = new() { Title = "1003", Note = "a", Note1 = "b" };
        grid.ItemsSource = new[] { row };
        Window window = new() { Content = settings, Width = 900, Height = 900 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        EditCell(grid, row, 2, "a", "note");
        EditCell(grid, row, 3, "b", "note 1");
        Require(row is { Note: "note", Note1: "note 1" }, "report table writes to the part");
        window.Close();
    }

    private static void EditCell(DataGrid grid, object row, int column, string before, string after)
    {
        grid.SelectedItem = row;
        grid.CurrentColumn = grid.Columns[column];
        grid.ScrollIntoView(row, grid.Columns[column]);
        grid.UpdateLayout();
        Require(grid.BeginEdit(), $"begin edit in column {column}");
        Dispatcher.UIThread.RunJobs();
        TextBox editor = grid.GetVisualDescendants().OfType<TextBox>().First(control => control.IsVisible && control.Text == before);
        editor.Text = after;
        Require(grid.CommitEdit(DataGridEditingUnit.Row, true), $"commit edit in column {column}");
        Dispatcher.UIThread.RunJobs();
    }

    private static void Nest()
    {
        using FileStream input = File.OpenRead(nest);
        CamSheetDocument sheet = CamSheetDocument.Read(input, CancellationToken.None);
        int entities = sheet.Entities.Count;
        Require(entities > 0, "NEST initial entities");
        Require(sheet.TryResize(620.5, 405), "NEST resize");
        string path = Path.Combine(output, "saved.NEST");
        sheet.Save(path);
        byte[] bytes = File.ReadAllBytes(path);
        Require(bytes[0] == 0x1f && bytes[1] == 0x8b, "gzip NEST");
        using FileStream saved = File.OpenRead(path);
        CamSheetDocument reopened = CamSheetDocument.Read(saved, CancellationToken.None);
        Require(reopened.Width == 620.5 && reopened.Height == 405 && reopened.Entities.Count == entities, "NEST save and reopen");
        Console.WriteLine($"NEST entities={entities} bytes={bytes.Length}");
    }

    private static void Pdf()
    {
        foreach (string variant in new[] { "sheet", "summary", "separate" })
        {
            string directory = Path.Combine(output, variant);
            _ = Directory.CreateDirectory(directory);
            string preview = Path.Combine(directory, "preview.png");
            string picture = Path.Combine(directory, "part.png");
            string logo = Path.Combine(directory, "logo.png");
            byte[] png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+aFrkAAAAASUVORK5CYII=");
            File.WriteAllBytes(preview, png);
            File.WriteAllBytes(picture, png);
            File.WriteAllBytes(logo, png);
            PartInfo part = new()
            {
                Name = "Plate 1",
                Width = 30,
                Height = 20,
                Quantity = 2,
                NetWeight = .2,
                Note = "Regression note",
                ShapesImgFilePath = picture,
                BevelParts =
                [new PartInfo { Name = "Bevel 45", Note = "45 degree top bevel", ShapesImgFilePath = picture }]
            };
            NestingReport report = new()
            {
                Headers = [new NestingReportHeader { SheetWidth = 100, SheetHeight = 200, Repeats = 1, LogoPath = logo,
                    CustomerName = "Native AOT report", MachineName = "Regression cutter", SheetMaterial = "Steel" }],
                Content = [new NestingReportSheet { Nesting = preview, EssiFileName = "aot-regression.mpg", SheetWeight = 1,
                    SheetWidth = 100, SheetHeight = 200, SheetRepeatCount = 1, Parts = [part], ShapesImgFilePaths = [picture],
                    BevelSummary = variant == "sheet" ? [] : [part] }]
            };
            string path = Path.Combine(directory, "report.pdf");
            PdfExportSettings settings = PdfExportSettings.GetDefaultPdfExportSettings();
            settings.ShowTotalJobList = variant != "sheet";
            settings.ShowTotalCutList = variant != "sheet";
            settings.SavePdfSeparately = variant == "separate";
            Require(settings.SavePdfSeparately
                ? PdfHelper.SavePdfSheetBySheet(path, report, settings, false, _ => path)
                : PdfHelper.CreateSheetPlan(path, report, settings), "production PDF helper returned false");
            foreach (string pdf in Directory.GetFiles(directory, "*.pdf"))
            {
                using PdfDocument document = PdfReader.Open(pdf, PdfDocumentOpenMode.Import);
                Require(document.PageCount > 0, "PDF page count");
                Console.WriteLine($"PDF {variant}/{Path.GetFileName(pdf)} pages={document.PageCount} bytes={new FileInfo(pdf).Length}");
            }
        }
    }

    private static void ThreeD()
    {
        using PipePreviewControl preview = new();
        preview.SetModel(new PipePreviewPart(Vector3.Zero, new(0, 200, 0), 45, 45, 4, 0));
        Window window = new() { Title = "Native AOT 3D probe", Content = preview, Width = 700, Height = 500 };
        window.Show();
        using CancellationTokenSource stop = new();
        _ = DispatcherTimer.RunOnce(() =>
        {
            Console.WriteLine($"3D gpu={preview.IsGpuActive} model-parts={preview.Model.Count}");
            preview.SetView(40, 30);
            using RenderTargetBitmap image = new(new PixelSize(700, 500));
            image.Render(window);
            image.Save(Path.Combine(output, "3d.png"), PngBitmapEncoderOptions.Default);
            window.Close();
            stop.Cancel();
        }, TimeSpan.FromSeconds(3));
        Dispatcher.UIThread.MainLoop(stop.Token);
        Require(File.Exists(Path.Combine(output, "3d.png")), "3D frame");
    }
}
