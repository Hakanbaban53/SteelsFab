using System.Numerics;
using Avalonia;

namespace SteelsCAM.CadCam.Scene3D;

internal readonly record struct SceneProjection(Matrix4x4 WorldToClip, Vector3 Eye, bool Perspective, float PerspectiveDepthScale = 0)
{
	internal static SceneProjection FromScreen(Matrix4x4 worldToScreen, PixelSize size, Vector3 eye, float depthExtent)
	{
		var screenToClip = Matrix4x4.CreateScale(2f / size.Width, -2f / size.Height, -1f / depthExtent)
			* Matrix4x4.CreateTranslation(-1, 1, 0);
		return new SceneProjection(worldToScreen * screenToClip, eye, false);
	}
}

internal sealed record SceneSegments(Vector3[] Endpoints);

internal readonly record struct SceneStroke(SceneSegments Segments, Vector3 Offset, Vector3 Color,
	float Thickness, float DepthOffset, float DashScale = 0, bool WriteDepth = true, bool RetainBuffer = false, object DynamicBufferOwner = null);

internal sealed record SceneFrame(SceneProjection Projection, SceneMeshInstance[] Meshes, SceneLight[] Lights,
	Vector3 Ambient, SceneStroke[] Strokes, int StrokeInsertionIndex, float StrokeScale = 1, object BufferScope = null);
