using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAD.Canvases;
using SteelsCAM.CadCam.CAD.DrawingDialogs.DrawingInputControls;
using SteelsCAM.CadCam.Shared.Converters;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using Avalonia.Controls;
using Avalonia.Threading;
using Xunit;
using SteelsCAM.CadCam.CAD.Commands;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.Tests
{
    /// <summary>Drawing input precision tests.</summary>
    [Collection(nameof(DialogInteractionTests))]
    public sealed class DrawingInputPrecisionTests
    {
        /// <summary>Checks the converter's explicit numeric culture and angle limits.</summary>
        [Fact]
        public void DegreeConverterUsesTheRequestedCulture()
        {
            CultureInfo culture = CultureInfo.GetCultureInfo("de-DE");
            DegreeConverter converter = new();

            double degrees = Assert.IsType<double>(converter.ConvertFrom(null, culture, "12,5"));
            Assert.Equal(12.5, degrees);
            Assert.Equal("12,5", Assert.IsType<string>(converter.ConvertTo(null, culture, degrees, typeof(string))));
            _ = Assert.Throws<FormatException>(() => converter.ConvertFrom(null, culture, "36000,5"));
        }

        /// <summary>Uses the requested culture when formatting values as text.</summary>
        [Fact]
        public void TextStringConverterUsesTheRequestedCulture()
        {
            CultureInfo culture = CultureInfo.GetCultureInfo("de-DE");
            TextStringConvertor converter = new();

            Assert.Equal("1,5", converter.ConvertTo(null, culture, 1.5, typeof(string)));
        }

        /// <summary>Double property keeps model precision instead of display precision.</summary>
        [Fact]
        public void DoublePropertyKeepsModelPrecisionInsteadOfDisplayPrecision()
        {
            DoubleProperty property = new(new TextBox());
            property.SetValue(123.456789);

            Assert.Equal(123.456789, property.Value, 6);
        }

        /// <summary>Double property rejects non finite values.</summary>
        [Fact]
        public void DoublePropertyRejectsNonFiniteValues()
        {
            DoubleProperty property = new(new TextBox());
            property.SetValue(double.NaN);

            Assert.Equal(0, property.Value);
        }

        /// <summary>Drawing input still displays three decimals.</summary>
        [Fact]
        public void DrawingInputStillDisplaysThreeDecimals()
        {
            DrawingInputPrecisionConverter converter = new();

            Assert.Equal("123.457", converter.Convert(123.456789, typeof(string), null, CultureInfo.InvariantCulture));
        }

        /// <summary>Line input synchronizes unlocked measurements from preview geometry.</summary>
        [Fact]
        public async Task LineInputSynchronizesUnlockedMeasurementsFromPreviewGeometry()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                UcDrawLineInputControl input = new();
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(341, 655), new UnitPoint(1416, 710)));

                input.SynchronizeFromDrawingObject(line);

                Assert.Equal(line.LineParam.Length, input.Length.Value);
                Assert.Equal(line.LineParam.Angle, input.Angle.Value);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Shows every drawing input and checks that its fields follow the values, also after the values are reset.</summary>
        [Fact]
        public async Task EveryDrawingInputShowsItsValues()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                Type[] inputs = [.. typeof(UcDrawingInputControlBase).Assembly.GetTypes()
                    .Where(type => type.IsSubclassOf(typeof(UcDrawingInputControlBase)) && !type.Name.EndsWith("Base", StringComparison.Ordinal))];
                Assert.NotEmpty(inputs);
                int thread = Environment.CurrentManagedThreadId;
                List<Exception> missingValues = [];
                void Record(object? sender, FirstChanceExceptionEventArgs e)
                {
                    if (Environment.CurrentManagedThreadId == thread && e.Exception is UnreachableException or NullReferenceException)
                    {
                        missingValues.Add(e.Exception);
                    }
                }

                AppDomain.CurrentDomain.FirstChanceException += Record;
                try
                {
                    foreach (Type type in inputs)
                    {
                        UcDrawingInputControlBase input = Assert.IsType<UcDrawingInputControlBase>(Activator.CreateInstance(type), exactMatch: false);
                        if (input is UcEditArcInputControl)
                        {
                            // Node editing always selects the edited arc value before the input is shown.
                            input.OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended.Step2, UnitPoint.Empty, null);
                        }

                        Window window = new() { Content = input };
                        window.Show();
                        Dispatcher.UIThread.RunJobs();
                        input.OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended.Step1);

                        double value = 12;
                        foreach (PropertyInfo property in type.GetProperties().Where(property => property.GetIndexParameters().Length == 0))
                        {
                            switch (property.GetValue(input))
                            {
                                case UnitPointProperty point:
                                    point.SetPoint(++value, ++value);
                                    Assert.Equal(value - 1, point.TextBoxX.Text.ConvertToDoubleSafe());
                                    Assert.Equal(value, point.TextBoxY.Text.ConvertToDoubleSafe());
                                    break;
                                case DoubleProperty number:
                                    number.SetValue(++value);
                                    Assert.Equal(value, number.TextBox.Text.ConvertToDoubleSafe());
                                    break;
                                case IntProperty count:
                                    Assert.Equal(6, count.Value);
                                    Assert.Equal(6, count.TextBox.Text.ConvertToInt32Safe());
                                    break;
                                default:
                                    break;
                            }
                        }

                        Assert.True(value > 12, type.Name);
                        window.Close();
                    }
                }
                finally
                {
                    AppDomain.CurrentDomain.FirstChanceException -= Record;
                }

                Assert.Empty(missingValues);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }

        /// <summary>Draw command keeps line input and preview geometry in sync.</summary>
        [Fact]
        public async Task DrawCommandKeepsLineInputAndPreviewGeometryInSync()
        {
            HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            await using ConfiguredAsyncDisposable sessionScope = session.ConfigureAwait(true);
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                canvas.SetDrawingShape(CommonEnums.EShape.Line);
                UcDrawLineInputControl input = new();
                DrawCommand command = new(input);
                canvas.SetCommand(command);
                command.Execute();

                UnitPoint start = new(341, 655);
                UnitPoint end = new(1416, 710);
                command.Execute(start, CommandEnums.CommandSenderType.MouseDown);
                command.Execute(end, CommandEnums.CommandSenderType.MouseMove);

                LineTool line = Assert.IsType<LineTool>(canvas.NewDrawingObject);
                Assert.Equal(line.LineParam.Length, input.Length.Value);
                Assert.Equal(line.LineParam.Angle, input.Angle.Value);
                return true;
            }, CancellationToken.None).ConfigureAwait(true);
        }
    }
}
