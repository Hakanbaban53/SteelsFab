using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using SteelsCAM.CadCam;

namespace SteelsCAM.Desktop;

public static class DatagridExtension
{
	[CompilerGenerated]
	private sealed class Class145
	{
		public DataGrid dataGrid_0;

		public DataGridRow dataGridRow_0;

		public void method_0(DataGridColumn dataGridColumn_0)
		{
			dataGrid_0.ScrollIntoView(dataGridRow_0, dataGridColumn_0);
		}
	}

	public static DataGridRow GetSelectedRow(this DataGrid dataGrid_0)
	{
		try
		{
			return dataGrid_0.ItemContainerGenerator.ContainerFromItem(dataGrid_0.SelectedItem) as DataGridRow;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return null;
		}
	}

	public static DataGridRow GetRow(this DataGrid dataGrid_0, int int_0)
	{
		try
		{
			DataGridRow dataGridRow = dataGrid_0.ItemContainerGenerator.ContainerFromIndex(int_0) as DataGridRow;
			if (dataGridRow == null)
			{
				try
				{
					dataGrid_0.UpdateLayout();
				}
				catch (Exception)
				{
				}
				dataGrid_0.ScrollIntoView(dataGrid_0.Items[int_0]);
				dataGridRow = dataGrid_0.ItemContainerGenerator.ContainerFromIndex(int_0) as DataGridRow;
			}
			return dataGridRow;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return null;
		}
	}

	public static DataGridCell GetCell(this DataGrid dataGrid_0, DataGridRow dataGridRow_0, int int_0)
	{
		try
		{
			if (dataGridRow_0 != null && int_0 > -1)
			{
				DataGridCellsPresenter visualChild = GetVisualChild<DataGridCellsPresenter>(dataGridRow_0);
				if (visualChild == null)
				{
					dataGrid_0.ScrollIntoView(dataGridRow_0, dataGrid_0.Columns[int_0]);
					visualChild = GetVisualChild<DataGridCellsPresenter>(dataGridRow_0);
				}
				if (visualChild == null)
				{
					return null;
				}
				return visualChild.ItemContainerGenerator.ContainerFromIndex(int_0) as DataGridCell;
			}
			return null;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return null;
		}
	}

	public static T GetVisualChild<T>(Visual visual_0) where T : Visual
	{
		try
		{
			T val = null;
			int childrenCount = VisualTreeHelper.GetChildrenCount(visual_0);
			for (int i = 0; i < childrenCount; i++)
			{
				Visual visual = (Visual)VisualTreeHelper.GetChild(visual_0, i);
				val = visual as T;
				if (val == null)
				{
					val = GetVisualChild<T>(visual);
				}
				if (val != null)
				{
					break;
				}
			}
			return val;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return null;
		}
	}

	public static DataGridCell GetCell(this DataGrid dataGrid_0, int int_0, int int_1)
	{
		DataGridRow row = dataGrid_0.GetRow(int_0);
		if (row == null)
		{
			return null;
		}
		return dataGrid_0.GetCell(row, int_1);
	}

	public static DataGridCell GetCell(this DataGrid dataGrid_0, DataGridRow dataGridRow_0, object object_0)
	{
		if (dataGridRow_0 != null)
		{
			DataGridCellsPresenter visualChild = GetVisualChild<DataGridCellsPresenter>(dataGridRow_0);
			if (visualChild == null)
			{
				dataGrid_0.Columns.ToList().ForEach((DataGridColumn dataGridColumn_0) =>
				{
					dataGrid_0.ScrollIntoView(dataGridRow_0, dataGridColumn_0);
				});
				visualChild = GetVisualChild<DataGridCellsPresenter>(dataGridRow_0);
			}
			return (DataGridCell)visualChild.ItemContainerGenerator.ContainerFromItem(object_0);
		}
		return null;
	}
}
