using System;
using System.Windows.Threading;
using Shell32;

internal static class Class2435
{
	public static void smethod_0(this Dispatcher dispatcher_0, Action action_0)
	{
		dispatcher_0.BeginInvoke(action_0, DispatcherPriority.Background);
	}

	public static FolderItem smethod_1(this object object_0)
	{
		if (object_0 is Class2434 @class)
		{
			return @class.FolderItem_0;
		}
		return null;
	}
}
