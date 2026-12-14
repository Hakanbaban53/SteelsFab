using System.Collections.Generic;
using System.Windows.Forms;

namespace SteelsCAM.CadCam;

public class CursorCollection
{
	private Dictionary<object, Cursor> dictionary_0 = new Dictionary<object, Cursor>();

	public void AddCursor(object object_0, Cursor cursor_0)
	{
		dictionary_0[object_0] = cursor_0;
	}

	public Cursor GetCursor(object object_0)
	{
		if (dictionary_0.ContainsKey(object_0))
		{
			return dictionary_0[object_0];
		}
		return Cursors.Arrow;
	}
}
