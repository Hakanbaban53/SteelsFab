using SteelsCAM.CadCam.Directx2D;

namespace SteelsCAM.CadCam;

public interface ILayerFactory
{
	LayerGeometryBase CreateLayerGeometry(RenderTargetD2D target, ICanvas canvas, ICanvasLayer layer);
}
