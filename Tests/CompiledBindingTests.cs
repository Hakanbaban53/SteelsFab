using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Threading;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property;
using SteelsFab.Desktop.Windows;
using Xunit;

namespace SteelsFab.Tests
{
    [Collection(nameof(DialogInteractionTests))]
    public sealed class CompiledBindingTests
    {
        [Fact]
        public async Task GenericMachineChoicesHaveCompiledDisplayAndValueBindings()
        {
            await OnUiThread(() =>
            {
                ComboBox choices = new SheetSizeSettings().FindControl<ComboBox>("cmbMachine")!;
                KeyValuePair<int, string> machine = new(42, "Machine choice");
                TextBlock label = new() { DataContext = machine };
                TextBlock value = new() { DataContext = machine };
                using IDisposable labelBinding = label.Bind(TextBlock.TextProperty,
                    Assert.IsType<CompiledBinding>(choices.DisplayMemberBinding));
                using IDisposable valueBinding = value.Bind(TextBlock.TextProperty,
                    Assert.IsType<CompiledBinding>(choices.SelectedValueBinding));
                Assert.Equal("Machine choice", label.Text);
                Assert.Equal("42", value.Text);
            }).ConfigureAwait(true);
        }

        [Fact]
        public async Task ThicknessChoicesShowTheirNumber()
        {
            await OnUiThread(() =>
            {
                foreach (Control screen in new Control[] { new SheetSizeSettings(), new StockSheetEditor(), new UcPipeOptionDialog() })
                {
                    ComboBox choices = screen.FindControl<ComboBox>("cmbThickness")!;
                    KeyValuePair<int, double> thickness = new(51, 0.5);
                    TextBlock label = new() { DataContext = thickness };
                    TextBlock value = new() { DataContext = thickness };
                    using IDisposable labelBinding = label.Bind(TextBlock.TextProperty,
                        Assert.IsType<CompiledBinding>(choices.DisplayMemberBinding));
                    using IDisposable valueBinding = value.Bind(TextBlock.TextProperty,
                        Assert.IsType<CompiledBinding>(choices.SelectedValueBinding));
                    Assert.Equal(thickness.Value.ToString(CultureInfo.CurrentCulture), label.Text);
                    Assert.Equal("51", value.Text);
                }
            }).ConfigureAwait(true);
        }

        [Fact]
        public async Task MachineCodeColumnsReadTheRowRatherThanTheViewModel()
        {
            await OnUiThread(() =>
            {
                DataGrid grid = new UcSimulationMachineCodePreview().FindControl<DataGrid>("dgvMain")!;
                DataGridTextColumn[] columns = [.. grid.Columns.OfType<DataGridTextColumn>()];
                MachineCode row = new() { LineNumber = 17, MachineCodeLine = "G01 X12 Y34" };
                TextBlock number = new() { DataContext = row };
                TextBlock code = new() { DataContext = row };
                using IDisposable numberBinding = number.Bind(TextBlock.TextProperty,
                    Assert.IsType<CompiledBinding>(columns[0].Binding));
                using IDisposable codeBinding = code.Bind(TextBlock.TextProperty,
                    Assert.IsType<CompiledBinding>(columns[1].Binding));
                Assert.Equal("17", number.Text);
                Assert.Equal("G01 X12 Y34", code.Text);
            }).ConfigureAwait(true);
        }

        [Fact]
        public async Task ReportNotesStillWriteBackAndObserveModelChanges()
        {
            await OnUiThread(() =>
            {
                UcOptionDialog.PartInfoItem row = new() { Note = "Original note" };
                DataGrid grid = new PdfReportSettings().FindControl<DataGrid>("dgvShapeDetails")!;
                DataGridTextColumn notes = grid.Columns.OfType<DataGridTextColumn>().ElementAt(1);
                TextBox editor = new() { DataContext = row };
                using IDisposable binding = editor.Bind(TextBox.TextProperty,
                    Assert.IsType<CompiledBinding>(notes.Binding));
                Assert.Equal("Original note", editor.Text);
                editor.Text = "Edited note";
                Assert.Equal("Edited note", row.Note);
                row.Note = "Changed by model";
                Assert.Equal("Changed by model", editor.Text);
            }).ConfigureAwait(true);
        }

        [Fact]
        public async Task PartDimensionsReadThePartNotTheUserControlSize()
        {
            await OnUiThread(() =>
            {
                DataGrid grid = new AddPart().FindControl<DataGrid>("dgvShapeDetails")!;
                AddPartDataGrid row = new() { Width = 125, Height = 75 };
                TextBlock width = new() { DataContext = row };
                TextBlock height = new() { DataContext = row };
                using IDisposable widthBinding = width.Bind(TextBlock.TextProperty,
                    Assert.IsType<CompiledBinding>(((DataGridTextColumn)grid.Columns[3]).Binding));
                using IDisposable heightBinding = height.Bind(TextBlock.TextProperty,
                    Assert.IsType<CompiledBinding>(((DataGridTextColumn)grid.Columns[4]).Binding));
                Assert.Equal("125", width.Text);
                Assert.Equal("75", height.Text);
            }).ConfigureAwait(true);
        }

        [Fact]
        public async Task SnapTrackingMultiBindingsRemainCompiledAndReactive()
        {
            await OnUiThread(() =>
            {
                ObjectSnapSettings view = new();
                CheckBox temporary = view.FindControl<CheckBox>("cbTemporaryTrackSnapPoint")!;
                CheckBox extension = view.FindControl<CheckBox>("cbExtensionSnapPoint")!;
                HeaderedContentControl settings = view.FindControl<Grid>("snapTracking")!.Children
                    .OfType<HeaderedContentControl>().First();
                temporary.IsChecked = false;
                extension.IsChecked = false;
                Assert.False(settings.IsEnabled);
                temporary.IsChecked = true;
                Assert.True(settings.IsEnabled);
                temporary.IsChecked = false;
                extension.IsChecked = true;
                Assert.True(settings.IsEnabled);
                extension.IsChecked = false;
                Assert.False(settings.IsEnabled);
            }).ConfigureAwait(true);
        }

        [Fact]
        public async Task PropertyEditorKeepsTwoWayLostFocusUpdates()
        {
            await OnUiThread(() =>
            {
                LineInputParameter parameter = new(new LineParameter(new UnitPoint(0, 0), new UnitPoint(1, 0)))
                {
                    Xs = 12
                };
                UcLineInputControl view = new(parameter);
                TextBox editor = view.FindControl<TextBox>("txtStartPointX")!;
                Button next = new() { Content = "Next" };
                Window host = new() { Width = 400, Height = 260, Content = new StackPanel { Children = { view, next } } };
                DialogHelper.ApplyThemeResources(host);
                host.Show();
                try
                {
                    Assert.Same(parameter, view.InputParameter);
                    Assert.Equal("12", editor.Text);
                    Assert.True(editor.Focus());
                    editor.Text = 24.5.ToString(CultureInfo.CurrentCulture);
                    Assert.Equal(12, parameter.Xs);
                    Assert.True(next.Focus());
                    Assert.Equal(24.5, parameter.Xs);
                    parameter.Xs = 36;
                    Assert.Equal("36", editor.Text);
                }
                finally
                {
                    host.Close();
                }
            }).ConfigureAwait(true);
        }

        private static async Task OnUiThread(Action test)
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                test();
                Dispatcher.UIThread.RunJobs();
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
