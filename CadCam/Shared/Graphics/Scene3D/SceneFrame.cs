using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Avalonia;

namespace SteelsCAM.CadCam.Scene3D
{
    internal readonly record struct SceneProjection(Matrix4x4 WorldToClip, Vector3 Eye, bool Perspective, float PerspectiveDepthScale = 0)
    {
        internal static SceneProjection FromScreen(Matrix4x4 worldToScreen, PixelSize size, Vector3 eye, float depthExtent)
        {
            Matrix4x4 screenToClip = Matrix4x4.CreateScale(2f / size.Width, -2f / size.Height, -1f / depthExtent)
                * Matrix4x4.CreateTranslation(-1, 1, 0);
            return new SceneProjection(worldToScreen * screenToClip, eye, false);
        }
    }

    internal sealed record SceneSegments(Vector3[] Endpoints);

    internal readonly record struct SceneStroke(SceneSegments Segments, Vector3 Offset, Vector3 Color,
        float Thickness, float DepthOffset, float DashScale = 0, bool WriteDepth = true, bool RetainBuffer = false, object DynamicBufferOwner = null);

    internal sealed record SceneFrame(SceneProjection Projection, SceneMeshInstance[] Meshes, SceneLight[] Lights,
        Vector3 Ambient, SceneStroke[] Strokes, int StrokeInsertionIndex, float StrokeScale = 1, object BufferScope = null,
        ReadOnlyMemory<SceneMeshInstance> CompletedMeshes = default, ReadOnlyMemory<SceneMeshInstance> ContourMeshes = default);

    internal sealed class SceneMeshSequence(IReadOnlyList<SceneMeshInstance> meshes, int insertionIndex,
        ReadOnlyMemory<SceneMeshInstance> completed, ReadOnlyMemory<SceneMeshInstance> contour) : IReadOnlyList<SceneMeshInstance>
    {
        public int Count => meshes.Count + completed.Length + contour.Length;

        public SceneMeshInstance this[int index]
        {
            get
            {
                if (index < insertionIndex)
                {
                    return meshes[index];
                }

                if (index - insertionIndex < completed.Length)
                {
                    return completed.Span[index - insertionIndex];
                }

                index -= completed.Length;
                if (index - insertionIndex < contour.Length)
                {
                    return contour.Span[index - insertionIndex];
                }

                return meshes[index - contour.Length];
            }
        }

        public IEnumerator<SceneMeshInstance> GetEnumerator()
        {
            for (int i = 0; i < Count; i++)
            {
                yield return this[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
