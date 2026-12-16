using System;
using System.Collections.Generic;
#if FULL_CADCAM
using SteelsCAM.CadCam.WPFCanvas;
#endif
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoSheetMargin : IUndoRedoBase
{
	[ProtoMember(1)]
	private CommonEnums.MarginType _marginType { get; set; }

	[ProtoMember(2)]
	private double _oldMarginValue { get; set; }

	[ProtoMember(3)]
	private double _newMarginValue { get; set; }

	public UndoRedoSheetMargin(CommonEnums.MarginType marginType_0, double double_0, double double_1)
	{
		_marginType = marginType_0;
		_oldMarginValue = double_0;
		_newMarginValue = double_1;
	}

	public static IEnumerable<UndoRedoSheetMargin> Changes(SheetMargins previous, SheetMargins next)
	{
		yield return new UndoRedoSheetMargin(CommonEnums.MarginType.Left, previous.Left, next.Left);
		yield return new UndoRedoSheetMargin(CommonEnums.MarginType.Top, previous.Top, next.Top);
		yield return new UndoRedoSheetMargin(CommonEnums.MarginType.Right, previous.Right, next.Right);
		yield return new UndoRedoSheetMargin(CommonEnums.MarginType.Bottom, previous.Bottom, next.Bottom);
	}

#if !FULL_CADCAM
	internal void Apply(SheetMargins margins, bool undo)
	{
		double value = undo ? _oldMarginValue : _newMarginValue;
		switch (_marginType)
		{
			case CommonEnums.MarginType.Left: margins.Left = value; break;
			case CommonEnums.MarginType.Top: margins.Top = value; break;
			case CommonEnums.MarginType.Right: margins.Right = value; break;
			case CommonEnums.MarginType.Bottom: margins.Bottom = value; break;
		}
	}
#else
	public bool DoUndo(ICanvas canvas)
	{
		if (!method_0(canvas))
		{
			return false;
		}
		return method_1(canvas as WPFCamCanvas);
	}

	public bool DoRedo(ICanvas canvas)
	{
		if (!method_0(canvas))
		{
			return false;
		}
		return method_2(canvas as WPFCamCanvas);
	}

	private bool method_0(ICanvas icanvas_0)
	{
		if (icanvas_0 == null)
		{
			return false;
		}
		if (!(icanvas_0 is WPFCamCanvas))
		{
			return false;
		}
		return true;
	}

	private bool method_1(WPFCamCanvas wpfcamCanvas_0)
	{
		return method_3(wpfcamCanvas_0, _oldMarginValue);
	}

	private bool method_2(WPFCamCanvas wpfcamCanvas_0)
	{
		return method_3(wpfcamCanvas_0, _newMarginValue);
	}

	private bool method_3(WPFCamCanvas wpfcamCanvas_0, double double_0)
	{
		Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
		if (configurationSettings == null)
		{
			return false;
		}
		switch (_marginType)
		{
		case CommonEnums.MarginType.Left:
			configurationSettings.SheetLeftMargin = double_0;
			break;
		case CommonEnums.MarginType.Top:
			configurationSettings.SheetTopMargin = double_0;
			break;
		case CommonEnums.MarginType.Right:
			configurationSettings.SheetRightMargin = double_0;
			break;
		case CommonEnums.MarginType.Bottom:
			configurationSettings.SheetBottomMargin = double_0;
			break;
		}
		WPFManualNesting.SetSheetRectange(wpfcamCanvas_0);
		return true;
	}
#endif
}
