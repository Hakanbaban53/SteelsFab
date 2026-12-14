using System;
using System.IO;

namespace SteelsCAM.CadCam;

public class CursorHelper
{
	private const string CursorResourceRoot = "pack://application:,,,/SteelsCAM.CadCam;component/Cursors/";
	public static System.Windows.Input.Cursor GetCursor(CommonEnums.CursorType cursorType) => cursorType switch
	{
		CommonEnums.CursorType.None or CommonEnums.CursorType.Blank => System.Windows.Input.Cursors.None,
		CommonEnums.CursorType.Crosshair => LoadWpfCursor("CrossHair84x84.cur"),
		CommonEnums.CursorType.ArrowWithSquare => LoadWpfCursor("Arrow.cur"),
		CommonEnums.CursorType.Move => System.Windows.Input.Cursors.SizeAll,
		CommonEnums.CursorType.Rotate => LoadWpfCursor("Rotate32x32.cur"),
		CommonEnums.CursorType.HourGlass => System.Windows.Input.Cursors.Wait,
		_ => System.Windows.Input.Cursors.Arrow
	};

	private static System.Windows.Input.Cursor LoadWpfCursor(string name)
	{
		using var stream = OpenCursorResource(name);
		return new System.Windows.Input.Cursor(stream);
	}

	private static Stream OpenCursorResource(string name) =>
		System.Windows.Application.GetResourceStream(new Uri(CursorResourceRoot + name)).Stream;
}
