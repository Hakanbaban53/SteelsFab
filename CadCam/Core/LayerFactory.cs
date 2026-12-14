using SteelsCAM.CadCam.Directx2D;

namespace SteelsCAM.CadCam;

public class LayerFactory
{
	public static LayerGeometryBase CreateLayerGeometry(RenderTargetD2D target, ICanvas canvas, ICanvasLayer layer)
	{
		ILayerFactory factory = canvas.Type == CommonEnums.CanvasType.CAM ? new CamLayerFactory() : new CadLayerFactory();
		return factory.CreateLayerGeometry(target, canvas, layer);
	}
}
