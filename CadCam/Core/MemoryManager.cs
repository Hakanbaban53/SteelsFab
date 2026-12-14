using System.Collections.Generic;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam;

public static class MemoryManager
{
	public static void Dispose(this BitmapImage bitmapImage_0)
	{
		if (bitmapImage_0 == null || bitmapImage_0.StreamSource == null)
		{
			return;
		}
		try
		{
			bitmapImage_0.StreamSource.Dispose();
			bitmapImage_0.StreamSource = null;
		}
		catch
		{
		}
	}

	public static void ClearBindings(this WindowBase windowBase_0)
	{
		if (windowBase_0 != null)
		{
			((DependencyObject)windowBase_0).ClearBindings();
			BindingOperations.ClearAllBindings(windowBase_0);
		}
	}

	public static void ClearBindings(this UserControlBase userControlBase_0)
	{
		if (userControlBase_0 != null)
		{
			((DependencyObject)userControlBase_0).ClearBindings();
			BindingOperations.ClearAllBindings(userControlBase_0);
		}
	}

	public static void ClearBindings(this DependencyObject dependencyObject_0)
	{
		foreach (DependencyObject item in dependencyObject_0.EnumerateVisualDescendents())
		{
			BindingOperations.ClearAllBindings(item);
		}
	}

	public static IEnumerable<DependencyObject> EnumerateVisualChildren(this DependencyObject dependencyObject_0)
	{
		int childrenCount = VisualTreeHelper.GetChildrenCount(dependencyObject_0);
		for (int i = 0; i < childrenCount; i++)
		{
			yield return VisualTreeHelper.GetChild(dependencyObject_0, i);
		}
	}

	public static IEnumerable<DependencyObject> EnumerateVisualDescendents(this DependencyObject dependencyObject_0)
	{
		yield return dependencyObject_0;
		foreach (DependencyObject item in dependencyObject_0.EnumerateVisualChildren())
		{
			foreach (DependencyObject item2 in item.EnumerateVisualDescendents())
			{
				yield return item2;
			}
		}
	}
}
