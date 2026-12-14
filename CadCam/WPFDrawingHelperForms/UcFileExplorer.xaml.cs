using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcFileExplorer : UserControl, IComponentConnector
{
	public delegate void delOnFileDoubleClick();

	public delegate void delOnSelectionChanged();

	public delegate void MultipleFilesSelected();

	public string SelectedFilePath
	{
		get
		{
			if (lstFiles.SelectedValue == null)
			{
				return string.Empty;
			}
			return lstFiles.SelectedValue.ToString();
		}
	}

	public string SelectedFileNameOnly
	{
		get
		{
			if (lstFiles.SelectedValue == null)
			{
				return string.Empty;
			}
			return lstFiles.SelectedValue.ToString().Split('\\').Last();
		}
	}

	public List<string> SelectedFilePaths
	{
		get
		{
			if (lstFiles.SelectedItems.Count <= 0)
			{
				return null;
			}
			return (from item in lstFiles.SelectedItems.OfType<KeyValuePair<string, string>>()
				select item.Key).ToList();
		}
	}

	public List<string> SelectedFileNamesOnly
	{
		get
		{
			if (lstFiles.SelectedItems.Count <= 0)
			{
				return null;
			}
			return (from item in lstFiles.SelectedItems.OfType<KeyValuePair<string, string>>()
				select item.Value).ToList();
		}
	}

	public event delOnFileDoubleClick OnFileDoubleClick;

	public event delOnSelectionChanged OnSelectionChanged;

	public event MultipleFilesSelected OnMultipleFilesSelected;

	public void SetSelectionMode(SelectionMode mode)
	{
		lstFiles.SelectionMode = mode;
	}

	public UcFileExplorer()
	{
		try
		{
			InitializeComponent();
		}
		catch (Exception)
		{
		}
	}

	public void BindFiles(string direcotyPath, string searchPattern)
	{
		lstFiles.ItemsSource = null;
		if (string.IsNullOrEmpty(direcotyPath) || !Utils.IsDirectoryExists(direcotyPath))
		{
			return;
		}
		string[] files = GetFiles(direcotyPath, searchPattern, SearchOption.TopDirectoryOnly);
		lstFiles.ItemsSource = files.Distinct(StringComparer.OrdinalIgnoreCase)
			.Select(file => new KeyValuePair<string, string>(file, Path.GetFileName(file))).ToList();
	}

	private static string[] GetFiles(string path, string searchPattern, SearchOption searchOption)
	{
		try
		{
			string[] array = searchPattern.Split('|');
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string searchPattern2 in array2)
			{
				list.AddRange(Directory.GetFiles(path, searchPattern2, searchOption));
			}
			list.Sort();
			return list.ToArray();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new string[0];
		}
	}

	private void lstFiles_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (e.OriginalSource is DependencyObject source
			&& ItemsControl.ContainerFromElement(lstFiles, source) is ListBoxItem { IsSelected: true })
		{
			OnFileDoubleClick?.Invoke();
		}
	}

	private void lstFiles_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (lstFiles.SelectedValue != null && OnSelectionChanged != null)
		{
			OnSelectionChanged();
		}
	}

	private void lstFiles_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return && lstFiles.SelectedItems.Count != 0 && OnMultipleFilesSelected != null)
		{
			OnMultipleFilesSelected();
		}
	}
}
