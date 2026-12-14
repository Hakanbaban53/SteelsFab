using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace SteelsCAM.CadCam;

public class OverrideCursor : IDisposable
{
	private static Stack<Cursor> stack_0 = new Stack<Cursor>();

	public OverrideCursor(Cursor cursor_0)
	{
		if (cursor_0 != null)
		{
			stack_0.Push(cursor_0);
			if (Mouse.OverrideCursor != cursor_0)
			{
				Mouse.OverrideCursor = cursor_0;
			}
		}
	}

	public void Dispose()
	{
		stack_0.Pop();
		Cursor cursor = ((stack_0.Count > 0) ? stack_0.Peek() : null);
		if (cursor != Mouse.OverrideCursor)
		{
			Mouse.OverrideCursor = cursor;
		}
	}
}
