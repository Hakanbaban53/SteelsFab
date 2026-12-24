using System;
using System.Buffers;
using System.Collections.Generic;
using SteelsCAM.CadCam.Shared.Graphics.Scene3D;

namespace SteelsCAM.Simulator.Core
{
    internal sealed class SimulationContourMeshPrefix
    {
        private ArrayBufferWriter<SceneMeshInstance> meshes = new();
        private readonly List<int> blockEnds = [];

        internal int Contour { get; private set; } = -1;
        internal int BlockCount => blockEnds.Count - 1;

        internal void Start(int contour, SceneMeshInstance? piercing)
        {
            Contour = contour;
            // Already published frames still hold slices of the old buffer.
            meshes = new ArrayBufferWriter<SceneMeshInstance>();
            blockEnds.Clear();
            if (piercing is { } instance)
            {
                Append(instance);
            }

            EndBlock();
        }

        internal void Append(SceneMeshInstance instance)
        {
            meshes.GetSpan(1)[0] = instance;
            meshes.Advance(1);
        }

        internal void EndBlock()
        {
            blockEnds.Add(meshes.WrittenCount);
        }

        internal ReadOnlyMemory<SceneMeshInstance> Prefix(int blocks)
        {
            return meshes.WrittenMemory[..blockEnds[blocks]];
        }
    }
}
