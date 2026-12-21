using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Avalonia.Media;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;

namespace SteelsCAM.Simulator.Visuals
{
    internal sealed class LinesVisual3DEx
    {
        private IReadOnlyList<Vector3> points = [];
        private SceneSegments segments = new([]);

        internal Color Color { get; set; } = Colors.Black;
        internal double Thickness { get; init; } = 1;
        internal bool RetainBuffer { get; init; }
        internal bool IsDynamic { get; init; }
        internal bool IsVisible { get; set; } = true;
        internal IReadOnlyList<Vector3> Points
        {
            get => points;
            set
            {
                points = value;
                if (value.SequenceEqual(segments.Endpoints))
                {
                    return;
                }

                Vector3[] endpoints = new Vector3[value.Count];
                for (int i = 0; i < endpoints.Length; i++)
                {
                    endpoints[i] = value[i];
                }

                segments = new SceneSegments(endpoints);
            }
        }

        internal Vector3 Offset { get; set; }

        internal void AddStroke(List<SceneStroke> scene)
        {
            if (!IsVisible || segments.Endpoints.Length < 2 || Thickness <= 0)
            {
                return;
            }

            Vector3 color = new Vector3(Color.R, Color.G, Color.B) / 255;
            scene.Add(new SceneStroke(segments, Offset, color, (float)Thickness, DepthOffset: 0, RetainBuffer: RetainBuffer,
                DynamicBufferOwner: IsDynamic ? this : null));
        }
    }
}
