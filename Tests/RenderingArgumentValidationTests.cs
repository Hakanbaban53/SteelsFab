using SteelsFab.CadCam.Shared.Rendering;
using System;
using Avalonia.Input;
using Xunit;

namespace SteelsFab.Tests
{
    /// <summary>Validates arguments for rendering helpers.</summary>
    public sealed class RenderingArgumentValidationTests
    {
        /// <summary>Rejects a missing render target in each supported geometry drawing method.</summary>
        [Fact]
        public void GeometryDrawingMethodsRejectNullRenderTarget()
        {
            _ = Assert.Throws<ArgumentNullException>(() => Display.DrawLine(null!, null!, null!, 0, default, default));
            _ = Assert.Throws<ArgumentNullException>(() =>
                Display.DrawArcByDirection(null!, null!, null!, 0, default, default, 0, 0, default));
            _ = Assert.Throws<ArgumentNullException>(() => Display.DrawEllipse(null!, null!, null!, 0, default, 0, 0, 0));
            _ = Assert.Throws<ArgumentNullException>(() =>
                Display.DrawEllipticalArc(null!, null!, null!, 0, default, default, default, 0, 0, 0, 0, default));
        }

        /// <summary>Rejects missing configuration when a drawing surface is active.</summary>
        [Fact]
        public void UpdateFromConfigurationSettingsRejectsNullConfiguration()
        {
            DrawingCanvasControl control = new();

            _ = Assert.Throws<ArgumentNullException>(() => control.UpdateFromConfigurationSettings(null!));
        }

        /// <summary>Rejects missing pointer-wheel events before invoking the control base handler.</summary>
        [Fact]
        public void PointerWheelHandlerRejectsNullEvent()
        {
            TestDrawingCanvasSurface surface = new();

            _ = Assert.Throws<ArgumentNullException>(() => surface.InvokePointerWheelChanged(null!));
        }

        private sealed class TestDrawingCanvasSurface : DrawingCanvasSurface
        {
            public void InvokePointerWheelChanged(PointerWheelEventArgs args)
            {
                OnPointerWheelChanged(args);
            }
        }
    }
}
