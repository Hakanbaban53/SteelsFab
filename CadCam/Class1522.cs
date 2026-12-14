using System;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;

internal class Class1522
{
	[CompilerGenerated]
	private sealed class Class1523
	{
		public UnitPoint unitPoint_0;

		public WPFCommonCanvas wpfcommonCanvas_0;

		public void method_0()
		{
			FixSizedRulerControlV7 attachedRuler = wpfcommonCanvas_0.GetAttachedRuler(enumOrientation.orHorizontal);
			if (attachedRuler != null)
			{
				smethod_4(unitPoint_0, attachedRuler);
			}
			attachedRuler = wpfcommonCanvas_0.GetAttachedRuler(enumOrientation.orVertical);
			if (attachedRuler != null)
			{
				smethod_4(unitPoint_0, attachedRuler);
			}
			if (wpfcommonCanvas_0.DirectXCanvas is WPFCamCanvasDirect2D)
			{
				(wpfcommonCanvas_0.DirectXCanvas as WPFCamCanvasDirect2D).UpdateRuler();
			}
		}
	}

	internal static void smethod_0(WPFCommonCanvas wpfcommonCanvas_0)
	{
		if (wpfcommonCanvas_0 != null)
		{
			smethod_1(wpfcommonCanvas_0.OriginPoint, wpfcommonCanvas_0);
		}
	}

	private static void smethod_1(UnitPoint unitPoint_0, WPFCommonCanvas wpfcommonCanvas_0)
	{
		if (wpfcommonCanvas_0 == null)
		{
			return;
		}
		wpfcommonCanvas_0.Dispatcher.EnsureUIThreadSync(() =>
		{
			FixSizedRulerControlV7 attachedRuler = wpfcommonCanvas_0.GetAttachedRuler(enumOrientation.orHorizontal);
			if (attachedRuler != null)
			{
				smethod_4(unitPoint_0, attachedRuler);
			}
			attachedRuler = wpfcommonCanvas_0.GetAttachedRuler(enumOrientation.orVertical);
			if (attachedRuler != null)
			{
				smethod_4(unitPoint_0, attachedRuler);
			}
			if (wpfcommonCanvas_0.DirectXCanvas is WPFCamCanvasDirect2D)
			{
				(wpfcommonCanvas_0.DirectXCanvas as WPFCamCanvasDirect2D).UpdateRuler();
			}
		});
	}

	[Obsolete]
	private static void smethod_2(UnitPoint unitPoint_0, ZoomControl zoomControl_0)
	{
		FixSizedRulerControlV7 fixSizedRulerControlV = smethod_3<FixSizedRulerControlV7>(zoomControl_0.LeftRuler);
		if (fixSizedRulerControlV != null)
		{
			smethod_4(unitPoint_0, fixSizedRulerControlV);
		}
		fixSizedRulerControlV = smethod_3<FixSizedRulerControlV7>(zoomControl_0.BottomRuler);
		if (fixSizedRulerControlV != null)
		{
			smethod_4(unitPoint_0, fixSizedRulerControlV);
		}
	}

	private static T smethod_3<T>(object object_0)
	{
		if (object_0.GetType() == typeof(T))
		{
			return (T)object_0;
		}
		return default;
	}

	private static void smethod_4(UnitPoint unitPoint_0, FixSizedRulerControlV7 fixSizedRulerControlV7_0)
	{
		if (fixSizedRulerControlV7_0.Orientation == enumOrientation.orHorizontal)
		{
			fixSizedRulerControlV7_0.OriginOffset = unitPoint_0.X;
		}
		else
		{
			fixSizedRulerControlV7_0.OriginOffset = unitPoint_0.Y;
		}
	}
}
