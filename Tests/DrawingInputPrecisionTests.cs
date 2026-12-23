using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Headless;
using Avalonia.Controls;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.Converters;
using SteelsCAM.CadCam.DrawingDialogs;
using Xunit;
using SteelsCAM.CadCam.CAD.Commands;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.Tests
{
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

        [Fact]
        public void DoublePropertyKeepsModelPrecisionInsteadOfDisplayPrecision()
        {
            DoubleProperty property = new(new TextBox());
            property.SetValue(123.456789);

            Assert.Equal(123.456789, property.Value, 6);
        }

        [Fact]
        public void DoublePropertyRejectsNonFiniteValues()
        {
            DoubleProperty property = new(new TextBox());
            property.SetValue(double.NaN);

            Assert.Equal(0, property.Value);
        }

        [Fact]
        public void DrawingInputStillDisplaysThreeDecimals()
        {
            DrawingInputPrecisionConverter converter = new();

            Assert.Equal("123.457", converter.Convert(123.456789, typeof(string), null, CultureInfo.InvariantCulture));
        }

        [Fact]
        public async Task LineInputSynchronizesUnlockedMeasurementsFromPreviewGeometry()
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(() =>
            {
                UcDrawLineInputControl input = new();
                LineTool line = LineTool.GetLine(new LineParameter(new UnitPoint(341, 655), new UnitPoint(1416, 710)));

                input.SynchronizeFromDrawingObject(line);

                Assert.Equal(line.LineParam.Length, input.Length.Value);
                Assert.Equal(line.LineParam.Angle, input.Angle.Value);
                return true;
            }, CancellationToken.None);
        }

        [Fact]
        public async Task DrawCommandKeepsLineInputAndPreviewGeometryInSync()
        {
            await using HeadlessUnitTestSession session = HeadlessUnitTestSession.StartNew(typeof(DialogTestApplication));
            _ = await session.Dispatch(() =>
            {
                CadCanvas canvas = new();
                canvas.Initialize();
                canvas.DirectXCanvas = new CadCanvasControl { CurrentCanvas = canvas };
                canvas.SetDrawingShape(CommonEnums.eShape.Line);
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
            }, CancellationToken.None);
        }
    }
}
