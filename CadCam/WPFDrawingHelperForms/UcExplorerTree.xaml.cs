using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcExplorerTree : UserControlBase, IComponentConnector
{
	private static readonly object FolderPlaceholderTag = new();

	private static TreeViewItem CreateFolderNode(bool isPlaceholder = false) => new()
	{
		// The placeholder is removed on expansion and does not need the theme's ancestor bindings.
		OverridesDefaultStyle = isPlaceholder,
		HorizontalContentAlignment = System.Windows.HorizontalAlignment.Left,
		VerticalContentAlignment = System.Windows.VerticalAlignment.Top,
		Tag = isPlaceholder ? FolderPlaceholderTag : null,
		IsEnabled = !isPlaceholder
	};

	public delegate void delSelectedItemChanged();

	private bool _IsSelectFiles;

	private bool _IsLoadFromAssignedPath;

	public delSelectedItemChanged SelectedItemChanged;

	public string RootDirectoryPath { get; set; }

	[DefaultValue("True")]
	public string FileSearchPattern { get; set; }

	public string SelectedImagePath { get; set; }

	public bool IsSelectFiles
	{
		get
		{
			return _IsSelectFiles;
		}
		set
		{
			_IsSelectFiles = value;
		}
	}

	[DefaultValue("False")]
	public bool IsLoadFromAssignedPath
	{
		get
		{
			return _IsLoadFromAssignedPath;
		}
		set
		{
			_IsLoadFromAssignedPath = value;
		}
	}

	[DefaultValue("False")]
	public bool IsPathInfoPanelVisible
	{
		get
		{
			return pnlPathInfo.IsVisible;
		}
		set
		{
			if (value)
			{
				pnlPathInfo.Visibility = Visibility.Visible;
			}
			pnlPathInfo.Visibility = Visibility.Collapsed;
		}
	}

	[DefaultValue(-1)]
	public int LimitSearchResultTo { get; set; }

	public UcExplorerTree()
	{
		InitializeComponent();
		txtPathInfo.Text = "C:\\";
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		if (IsLoadFromAssignedPath && !string.IsNullOrEmpty(RootDirectoryPath))
		{
			imgPathInfo.Source = SvgCommandIcons.Get("folder", 25);
			txtPathInfo.Text = RootDirectoryPath.Split('\\').Last();
			txtPathInfo.IsReadOnly = true;
			TreeViewItem treeViewItem = CreateFolderNode();
			treeViewItem.Header = txtPathInfo.Text;
			treeViewItem.Tag = RootDirectoryPath;
			treeViewItem.FontWeight = FontWeights.Normal;
			treeViewItem.IsExpanded = true;
			treeViewItem.IsSelected = true;
			foldersItem.Items.Add(treeViewItem);
			string[] directories = Directory.GetDirectories(RootDirectoryPath);
			foreach (string text in directories)
			{
				string text2 = text.Substring(text.LastIndexOf("\\") + 1);
				switch (text2)
				{
				case "PDF":
				case "DXF":
				case "MPG":
					continue;
				}
				TreeViewItem treeViewItem2 = CreateFolderNode();
				treeViewItem2.Header = text2;
				treeViewItem2.Tag = text;
				treeViewItem2.FontWeight = FontWeights.Normal;
				treeViewItem2.Items.Add(CreateFolderNode(isPlaceholder: true));
				treeViewItem2.Expanded += folder_Expanded;
				treeViewItem.Items.Add(treeViewItem2);
			}
			if (IsSelectFiles)
			{
				string[] searchPatterns = FileSearchPattern.Split('|');
				string[] array = ((LimitSearchResultTo <= 0) ? GetFilesPathSorted(RootDirectoryPath, searchPatterns) : GetFilesPathSorted(RootDirectoryPath, searchPatterns).Take(LimitSearchResultTo).ToArray());
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					TreeViewItem treeViewItem3 = CreateFolderNode();
					treeViewItem3.Header = text3.Substring(text3.LastIndexOf("\\") + 1);
					treeViewItem3.Tag = text3;
					treeViewItem3.FontWeight = FontWeights.Normal;
					treeViewItem.Items.Add(treeViewItem3);
				}
			}
		}
		else
		{
			string[] logicalDrives = Directory.GetLogicalDrives();
			foreach (string text4 in logicalDrives)
			{
				TreeViewItem treeViewItem4 = CreateFolderNode();
				treeViewItem4.Header = text4;
				treeViewItem4.Tag = text4;
				treeViewItem4.FontWeight = FontWeights.Normal;
				treeViewItem4.Items.Add(CreateFolderNode(isPlaceholder: true));
				treeViewItem4.Expanded += folder_Expanded;
				foldersItem.Items.Add(treeViewItem4);
			}
			imgPathInfo.Source = SvgCommandIcons.Get("diskdrive", 25);
		}
	}

	private void folder_Expanded(object sender, RoutedEventArgs e)
	{
		TreeViewItem treeViewItem = (TreeViewItem)sender;
		if (treeViewItem.Items.Count != 1 || !ReferenceEquals((treeViewItem.Items[0] as TreeViewItem)?.Tag, FolderPlaceholderTag))
		{
			return;
		}
		treeViewItem.Items.Clear();
		try
		{
			string[] directories = Directory.GetDirectories(treeViewItem.Tag.ToString());
			foreach (string text in directories)
			{
				TreeViewItem treeViewItem2 = CreateFolderNode();
				treeViewItem2.Header = text.Substring(text.LastIndexOf("\\") + 1);
				treeViewItem2.Tag = text;
				treeViewItem2.FontWeight = FontWeights.Normal;
				treeViewItem2.Items.Add(CreateFolderNode(isPlaceholder: true));
				treeViewItem2.Expanded += folder_Expanded;
				treeViewItem.Items.Add(treeViewItem2);
			}
			if (IsSelectFiles)
			{
				string[] searchPatterns = FileSearchPattern.Split('|');
				string text2 = treeViewItem.Tag.ToString();
				if (!Directory.Exists(text2))
				{
					text2 = RootDirectoryPath;
				}
				string[] array = ((LimitSearchResultTo <= 0) ? GetFilesPathSorted(text2, searchPatterns) : GetFilesPathSorted(text2, searchPatterns).Take(LimitSearchResultTo).ToArray());
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					TreeViewItem treeViewItem3 = CreateFolderNode();
					treeViewItem3.Header = text3.Substring(text3.LastIndexOf("\\") + 1);
					treeViewItem3.Tag = text3;
					treeViewItem3.FontWeight = FontWeights.Normal;
					treeViewItem.Items.Add(treeViewItem3);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void foldersItem_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		System.Windows.Controls.TreeView treeView = (System.Windows.Controls.TreeView)sender;
		TreeViewItem treeViewItem = (TreeViewItem)treeView.SelectedItem;
		if (treeViewItem != null)
		{
			SelectedImagePath = treeViewItem.Tag as string;
			if (txtPathInfo.Text.ToLowerInvariant() != (foldersItem.SelectedItem as TreeViewItem).Tag.ToString().ToLowerInvariant())
			{
				txtPathInfo.Text = SelectedImagePath;
			}
			if ((IsSelectFiles || !(Path.GetExtension(SelectedImagePath) != string.Empty)) && SelectedItemChanged != null)
			{
				SelectedItemChanged();
			}
		}
	}

	public void OnPathEdit(string filePath)
	{
		SelectedImagePath = txtPathInfo.Text;
	}

	private void ExpandFolderOnTextChanged(string path)
	{
		if (foldersItem.Items.Count == 0)
		{
			return;
		}
		char c = '\\';
		List<string> list = path.Split('\\').ToList();
		list.RemoveAll((string p) => p == string.Empty);
		if (list.Count == 0)
		{
			return;
		}
		TreeViewItem treeViewItem = CreateFolderNode();
		foreach (TreeViewItem item in (IEnumerable)foldersItem.Items)
		{
			if (item.Tag.ToString().ToLowerInvariant() == (list[0] + c).ToLowerInvariant())
			{
				treeViewItem = item;
				ExpandTreeAndAddItems(treeViewItem);
				break;
			}
		}
		if (treeViewItem.Tag == null)
		{
			return;
		}
		treeViewItem.IsExpanded = true;
		TreeViewItem treeViewItem3 = treeViewItem;
		string text = treeViewItem3.Tag.ToString().ToLowerInvariant();
		foreach (string item2 in list.Skip(1).ToList())
		{
			foreach (TreeViewItem item3 in (IEnumerable)treeViewItem3.Items)
			{
				if (Path.GetFullPath(item3.Tag.ToString()).ToLowerInvariant() == Path.GetFullPath(text + c + item2).ToLowerInvariant())
				{
					treeViewItem3 = item3;
					ExpandTreeAndAddItems(treeViewItem3);
					text = treeViewItem3.Tag.ToString();
					treeViewItem3.IsExpanded = true;
					treeViewItem3.BringIntoView();
					break;
				}
			}
		}
	}

	private void ExpandTreeAndAddItems(TreeViewItem item)
	{
		if (item.Items.Count != 1 || !ReferenceEquals((item.Items[0] as TreeViewItem)?.Tag, FolderPlaceholderTag))
		{
			return;
		}
		item.Items.Clear();
		try
		{
			string[] directories = Directory.GetDirectories(item.Tag.ToString());
			foreach (string text in directories)
			{
				TreeViewItem treeViewItem = CreateFolderNode();
				treeViewItem.Header = text.Substring(text.LastIndexOf("\\") + 1);
				treeViewItem.Tag = text;
				treeViewItem.FontWeight = FontWeights.Normal;
				treeViewItem.Items.Add(CreateFolderNode(isPlaceholder: true));
				treeViewItem.Expanded += folder_Expanded;
				item.Items.Add(treeViewItem);
			}
			if (IsSelectFiles)
			{
				string[] searchPatterns = FileSearchPattern.Split('|');
				string[] array = ((LimitSearchResultTo <= 0) ? GetFilesPathSorted(RootDirectoryPath, searchPatterns) : GetFilesPathSorted(RootDirectoryPath, searchPatterns).Take(LimitSearchResultTo).ToArray());
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					TreeViewItem treeViewItem2 = CreateFolderNode();
					treeViewItem2.Header = text2.Substring(text2.LastIndexOf("\\") + 1);
					treeViewItem2.Tag = text2;
					treeViewItem2.FontWeight = FontWeights.Normal;
					item.Items.Add(treeViewItem2);
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void txtPathInfo_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (!txtPathInfo.IsFocused)
		{
			return;
		}
		Key key = e.Key;
		if (key == Key.Return)
		{
			if (Directory.Exists(txtPathInfo.Text))
			{
				SelectedImagePath = txtPathInfo.Text;
				if (SelectedItemChanged != null)
				{
					SelectedItemChanged();
				}
				SetFocusToParentWindow();
			}
			else
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_DIRECTORY_PATH"), CommonFunction.GetUIMessage("DIRECTORY_PATH_ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		else if (Directory.Exists(txtPathInfo.Text))
		{
			SelectedImagePath = txtPathInfo.Text.ToUpperInvariant();
			ExpandFolderOnTextChanged(SelectedImagePath);
			if (SelectedItemChanged != null)
			{
				SelectedItemChanged();
			}
		}
	}

	public static string[] GetFilesPathSorted(string rootDirectory, string[] searchPatterns, SearchOption searchOption = SearchOption.TopDirectoryOnly)
	{
		try
		{
			List<string> list = new List<string>();
			List<DateTime> creationDates = new List<DateTime>();
			foreach (string searchPattern in searchPatterns)
			{
				string[] files = Directory.GetFiles(rootDirectory, searchPattern, searchOption);
				list.AddRange(files);
				Array.ForEach(files, (string file) =>
				{
					creationDates.Add(new FileInfo(file).LastAccessTime);
				});
			}
			string[] array = list.ToArray();
			Array.Sort(creationDates.ToArray(), array);
			return array.Reverse().ToArray();
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			return new string[0];
		}
	}

	private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		ScrollViewer scrollViewer = (ScrollViewer)sender;
		scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - (double)e.Delta);
		e.Handled = true;
	}

	public void SetFocusToParentWindow()
	{
		object target = typeof(KeyboardNavigation).InvokeMember("Current", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.GetProperty, null, null, null);
		object obj = typeof(KeyboardNavigation).InvokeMember("GetActiveElement", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, target, new object[1] { Window.GetWindow(this) });
		if (obj is IInputElement element)
		{
			Keyboard.Focus(element);
		}
		else
		{
			MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
		}
	}

	private void txtPathInfo_TextChanged(object sender, TextChangedEventArgs e)
	{
	}

	private void btnRemove_Click(object sender, RoutedEventArgs e)
	{
		if (!(foldersItem.SelectedItem is TreeViewItem treeViewItem))
		{
			return;
		}
		string text = treeViewItem.Tag as string;
		if (Path.HasExtension(text))
		{
			if (Directory.Exists(text))
			{
				File.Delete(text);
			}
		}
		else
		{
			DialogResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_DELETE_SELECTED_FOLDER"), CommonFunction.GetUIMessage("DELETE_FOLDER"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dialogResult == DialogResult.No || dialogResult == DialogResult.Cancel)
			{
				return;
			}
			if (Directory.Exists(text))
			{
				if (object.Equals(text, ApplicationExtensions.NestedJobsDirectory()))
				{
					return;
				}
				Directory.Delete(text, recursive: true);
			}
		}
		if (treeViewItem.Parent is TreeViewItem treeViewItem2)
		{
			treeViewItem2.Items.Remove(treeViewItem);
		}
		if (treeViewItem != null)
		{
			foldersItem.Items.Remove(treeViewItem);
		}
	}

	private void btnCreateFolder_Click(object sender, RoutedEventArgs e)
	{
		GetFolderName gparam_ = new GetFolderName();
		gparam_ = DialogHelper.GetDialogInputV2(gparam_, bool_0: false);
		if (gparam_ != null && foldersItem.SelectedItem is TreeViewItem treeViewItem)
		{
			string text = treeViewItem.Tag as string;
			string path = ((!Path.HasExtension(text)) ? text : Path.GetDirectoryName(text));
			string text2 = Path.Combine(path, gparam_.FolderName);
			Directory.CreateDirectory(text2);
			TreeViewItem treeViewItem2 = CreateFolderNode();
			treeViewItem2.Header = text2.Substring(text2.LastIndexOf("\\") + 1);
			treeViewItem2.Tag = text2;
			treeViewItem2.FontWeight = FontWeights.Normal;
			treeViewItem2.Items.Add(CreateFolderNode(isPlaceholder: true));
			treeViewItem2.Expanded += folder_Expanded;
			treeViewItem.Items.Insert(0, treeViewItem2);
		}
	}

	private void OnPreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		TreeViewItem treeViewItem = VisualUpwardSearch(e.OriginalSource as DependencyObject);
		if (treeViewItem != null)
		{
			treeViewItem.Focus();
			System.Windows.Controls.ContextMenu contextMenu = FindResource("ctxTreeItem") as System.Windows.Controls.ContextMenu;
			contextMenu.InputHitTest(e.GetPosition(foldersItem));
		}
	}

	private static TreeViewItem VisualUpwardSearch(DependencyObject source)
	{
		while (source != null && !(source is TreeViewItem))
		{
			source = VisualTreeHelper.GetParent(source);
		}
		return source as TreeViewItem;
	}

}
