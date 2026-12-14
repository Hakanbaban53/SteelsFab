using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CommonResources.Properties;
using Fluent;
using Shell32;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcDesktopFolderBrowser : UserControlBase, IComponentConnector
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

	public delegate void DelegateOnFileExplorerSelectionChanged();

	private CancellationTokenSource _CancellationTokenSource;

	private CancellationToken _CancellationToken;

	public static readonly DependencyProperty ShowFileExplorerProperty = DependencyProperty.Register("ShowFileExplorer", typeof(bool), typeof(UcDesktopFolderBrowser), new UIPropertyMetadata(true));

	public static readonly DependencyProperty ShowPreviewProperty = DependencyProperty.Register("ShowPreview", typeof(bool), typeof(UcDesktopFolderBrowser), new UIPropertyMetadata(true));

	public static readonly DependencyProperty AllowFolderOperationsProperty = DependencyProperty.Register("AllowFolderOperations", typeof(bool), typeof(UcDesktopFolderBrowser), new UIPropertyMetadata(false));

	private Window mParentWindow;

	public delSelectedItemChanged SelectedItemChanged;

	private bool _isPreviewReady;

	private bool mIsZoomIn;

	public string SelectedImagePath { get; set; }

	public UcFileExplorer FileExplorer => wpfFileExplorer;

	public bool ShowFileExplorer
	{
		get
		{
			return (bool)GetValue(ShowFileExplorerProperty);
		}
		set
		{
			SetValue(ShowFileExplorerProperty, value);
		}
	}

	public bool IsPreviewReady => _isPreviewReady;

	public bool ShowPreview
	{
		get
		{
			return (bool)GetValue(ShowPreviewProperty);
		}
		set
		{
			SetValue(ShowPreviewProperty, value);
		}
	}

	public bool AllowFolderOperations
	{
		get
		{
			return (bool)GetValue(AllowFolderOperationsProperty);
		}
		set
		{
			SetValue(AllowFolderOperationsProperty, value);
		}
	}

	private Window ParentWindow
	{
		get
		{
			if (mParentWindow != null)
			{
				return mParentWindow;
			}
			mParentWindow = WPFCommon.GetParentWindow(this);
			return mParentWindow;
		}
	}

	public bool IsShwoingPreivewDescription => mIsZoomIn;

	public event DelegateOnFileExplorerSelectionChanged OnFileExplorerSelectionChanged;

	public void Dispose()
	{
		if (busyIndicator != null)
		{
			busyIndicator.Dispose();
			busyIndicator = null;
		}
		imgPreview.Dispose();
		MainTreeView.SelectedItemChanged -= foldersItem_SelectedItemChanged;
		wpfFileExplorer.OnSelectionChanged -= wpfFileExplorer_OnSelectionChanged;
		if (_CancellationTokenSource != null)
		{
			_CancellationTokenSource.Dispose();
			_CancellationTokenSource = null;
		}
	}

	public void SetSelectionMode(System.Windows.Controls.SelectionMode mode)
	{
		wpfFileExplorer.SetSelectionMode(mode);
	}

	public UcDesktopFolderBrowser()
	{
		try
		{
			InitializeComponent();
		}
		catch (Exception)
		{
		}
		try
		{
			SetDefaultDirectory();
			MainTreeView.SelectedItemChanged += foldersItem_SelectedItemChanged;
			wpfFileExplorer.OnSelectionChanged += wpfFileExplorer_OnSelectionChanged;
		}
		catch (Exception)
		{
		}
	}

	private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		SetVisibility();
	}

	private void SetVisibility()
	{
		if (!ShowFileExplorer)
		{
			ColumnFileExplorer.Width = new GridLength(0.0);
			filePane.Visibility = Visibility.Collapsed;
		}
		if (!ShowPreview)
		{
			ColumnPreview.Width = new GridLength(0.0);
			previewPane.Visibility = Visibility.Collapsed;
		}
		if (!ShowFileExplorer && !ShowPreview)
		{
			gridSplitter.Visibility = Visibility.Collapsed;
		}
		spFolderOperation.Visibility = ((!AllowFolderOperations) ? Visibility.Collapsed : Visibility.Visible);
	}

	internal bool TryGetCurrentDirectory(out string path)
	{
		path = txtPathInfo.Text?.Trim() ?? string.Empty;
		if (!Directory.Exists(path) || Path.GetPathRoot(path).Length < 3)
		{
			Common.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("INVALID_DIRECTORY_PATH"),
				CommonFunction.GetUIMessage("DIRECTORY_PATH_ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			txtPathInfo.Focus();
			return false;
		}
		path = Path.GetFullPath(path);
		return IsValidDirectoryPath(path, checkDirectoryExists: false, showWarningMessage: true);
	}

	private void SetDefaultDirectory()
	{
		Folder shell32NameSpaceFolder = GetShell32NameSpaceFolder(ShellSpecialFolderConstants.ssfDESKTOP);
		FolderItems folderItems = shell32NameSpaceFolder.Items();
		MainTreeView.Items.Clear();
		TreeViewItem treeViewItem = CreateFolderNode();
		treeViewItem.Header = SteelsCAM.Localization.LocalizedText.Get("Common.Desktop");
		treeViewItem.Tag = "Desktop";
		treeViewItem.ContextMenuOpening += Folder_ContextMenuOpening;
		Folder shell32NameSpaceFolder2 = GetShell32NameSpaceFolder(ShellSpecialFolderConstants.ssfDESKTOPDIRECTORY);
		foreach (FolderItem item2 in shell32NameSpaceFolder2.ParentFolder.Items())
		{
			if (item2.Name == shell32NameSpaceFolder2.Title)
			{
				treeViewItem.Tag = new Class2434(item2);
				break;
			}
		}
		MainTreeView.Items.Add(treeViewItem);
		foreach (FolderItem item3 in folderItems)
		{
			TreeViewItem treeViewItem2 = CreateTreeNodeQuick(item3);
			if (treeViewItem2 != null)
			{
				treeViewItem.Items.Add(treeViewItem2);
			}
		}
	}

	private TreeViewItem CreateTreeNodeQuick(FolderItem item)
	{
		try
		{
			if (item.IsFolder)
			{
				try
				{
					TreeViewItem treeViewItem = CreateFolderNode();
					treeViewItem.Header = item.Name;
					treeViewItem.Tag = new Class2434(item);
					treeViewItem.Items.Add(CreateFolderNode(isPlaceholder: true));
					treeViewItem.Expanded += folder_Expanded;
					treeViewItem.ContextMenuOpening += Folder_ContextMenuOpening;
					SelectedImagePath = item.Path;
					return treeViewItem;
				}
				catch (Exception)
				{
				}
			}
			else if (Shell32TypeExtensions.IsLink(item, bool_0: true))
			{
				try
				{
					string selectedImagePath = ShortCutUtilExtended.smethod_0(item.Path);
					TreeViewItem treeViewItem2 = CreateFolderNode();
					treeViewItem2.Header = item.Name;
					treeViewItem2.Tag = new Class2434(item);
					treeViewItem2.Items.Add(CreateFolderNode(isPlaceholder: true));
					treeViewItem2.Expanded += folder_Expanded;
					treeViewItem2.ContextMenuOpening += Folder_ContextMenuOpening;
					SelectedImagePath = selectedImagePath;
					return treeViewItem2;
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private TreeViewItem AddTreeNode(FolderItem item)
	{
		try
		{
			TreeViewItem treeViewItem = CreateFolderNode();
			treeViewItem.Header = item.Name;
			treeViewItem.Tag = new Class2434(item);
			if (item.Name.ToLowerInvariant().Contains("network".ToLowerInvariant()) && !Utils.IsDirectoryExists(item.Path))
			{
				treeViewItem.Items.Add(CreateFolderNode(isPlaceholder: true));
				treeViewItem.Expanded += folder_Expanded;
				treeViewItem.ContextMenuOpening += Folder_ContextMenuOpening;
				SelectedImagePath = item.Path;
				return treeViewItem;
			}
			if (Utils.IsNetworkPath(item.Path))
			{
				treeViewItem.Items.Add(CreateFolderNode(isPlaceholder: true));
				treeViewItem.Expanded += folder_Expanded;
				treeViewItem.ContextMenuOpening += Folder_ContextMenuOpening;
				SelectedImagePath = item.Path;
				return treeViewItem;
			}
			CheckForSubDirs(treeViewItem);
			treeViewItem.Expanded += folder_Expanded;
			treeViewItem.ContextMenuOpening += Folder_ContextMenuOpening;
			SelectedImagePath = item.Path;
			return treeViewItem;
		}
		catch (Exception)
		{
			throw;
		}
	}

	private TreeViewItem AddTreeNode(FolderItem item, string targetPath)
	{
		try
		{
			TreeViewItem treeViewItem = CreateFolderNode();
			treeViewItem.Header = item.Name;
			treeViewItem.Tag = new Class2434(item);
			if (item.Name.ToLowerInvariant().Contains("network".ToLowerInvariant()) && !Utils.IsDirectoryExists(item.Path))
			{
				treeViewItem.Items.Add(CreateFolderNode(isPlaceholder: true));
				treeViewItem.Expanded += folder_Expanded;
				treeViewItem.ContextMenuOpening += Folder_ContextMenuOpening;
				SelectedImagePath = targetPath;
				return treeViewItem;
			}
			if (Utils.IsNetworkPath(item.Path))
			{
				treeViewItem.Items.Add(CreateFolderNode(isPlaceholder: true));
				treeViewItem.Expanded += folder_Expanded;
				treeViewItem.ContextMenuOpening += Folder_ContextMenuOpening;
				SelectedImagePath = item.Path;
				return treeViewItem;
			}
			CheckForSubDirs(treeViewItem);
			treeViewItem.Expanded += folder_Expanded;
			treeViewItem.ContextMenuOpening += Folder_ContextMenuOpening;
			SelectedImagePath = targetPath;
			return treeViewItem;
		}
		catch (Exception)
		{
			throw;
		}
	}

	private string GetPathOrName(FolderItem item)
	{
		string text = ShortCutUtilExtended.smethod_0(item.Path);
		if (string.IsNullOrEmpty(text))
		{
			return item.Name;
		}
		return text;
	}

	private void CheckForSubDirs(TreeViewItem tn)
	{
		if (tn.Items.Count != 0)
		{
			return;
		}
		try
		{
			FolderItem folderItem = tn.Tag.smethod_1();
			if (folderItem == null || string.IsNullOrEmpty(folderItem.Path))
			{
				return;
			}
			bool flag = false;
			Folder folder;
			if (folderItem.IsLink)
			{
				folder = GetLinkTargetFolderItem(folderItem);
			}
			else
			{
				if (!folderItem.IsFolder)
				{
					return;
				}
				folder = (Folder)(dynamic)folderItem.GetFolder;
			}
			if (folder == null)
			{
				return;
			}
			foreach (FolderItem item in folder.Items())
			{
				if (IsShortCutToFolder(item) || (item.IsFileSystem && item.IsFolder && !item.IsBrowsable))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				tn.Items.Add(CreateFolderNode(isPlaceholder: true));
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	private bool IsShortCutToFolder(FolderItem item)
	{
		return Shell32TypeExtensions.IsLink(item, bool_0: true);
	}

	private void folder_Expanded(object sender, RoutedEventArgs e)
	{
		TreeViewItem selectedNode = (TreeViewItem)sender;
		ExpandFolder(selectedNode);
	}

	private void foldersItem_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (MainTreeView.SelectedItem == null)
		{
			return;
		}
		System.Windows.Controls.TreeView treeView = (System.Windows.Controls.TreeView)sender;
		TreeViewItem treeViewItem = (TreeViewItem)treeView.SelectedItem;
		try
		{
			Class2434 @class = treeViewItem.Tag as Class2434;
			FolderItem folderItem = @class.smethod_1();
			string text = ((!folderItem.IsLink) ? folderItem.Path : GetPathOrName(folderItem));
			bool flag = Utils.IsDirectoryExists(text);
			SelectedImagePath = (flag ? text : string.Empty);
			SetIcon(@class.ImageSource);
			if (txtPathInfo.Text.ToLowerInvariant() != (MainTreeView.SelectedItem as TreeViewItem).Tag.smethod_1().ToString().ToLowerInvariant() && !txtPathInfo.IsKeyboardFocusWithin)
			{
				txtPathInfo.IsDropDownOpen = false;
				txtPathInfo.Text = (flag ? text : folderItem.Name);
			}
			if (flag && IsValidDirectoryPath(text, checkDirectoryExists: false, showWarningMessage: true) && SelectedItemChanged != null)
			{
				SelectedItemChanged();
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void ExpandFolderOnTextChanged(string path)
	{
		if (MainTreeView.Items.Count == 0)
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
		TreeViewItem treeViewItem = null;
		TreeViewItem treeViewItem2 = DrillToMyComputer();
		foreach (TreeViewItem item in (IEnumerable)treeViewItem2.Items)
		{
			FolderItem folderItem = item.Tag.smethod_1();
			if (folderItem.Path.ToLowerInvariant() == (list[0] + c).ToLowerInvariant())
			{
				treeViewItem = item;
				break;
			}
		}
		if (treeViewItem?.Tag == null)
		{
			return;
		}
		treeViewItem.IsExpanded = true;
		TreeViewItem treeViewItem4 = treeViewItem;
		string text = treeViewItem4.Tag.smethod_1().Path.ToLowerInvariant();
		Class2434 @class = treeViewItem4.Tag as Class2434;
		foreach (string item2 in list.Skip(1).ToList())
		{
			foreach (TreeViewItem item3 in (IEnumerable)treeViewItem4.Items)
			{
				Class2434 class2 = item3.Tag as Class2434;
				FolderItem folderItem2 = class2.smethod_1();
				if (folderItem2.Path.ToLowerInvariant() == Path.GetFullPath(text + c + item2).ToLowerInvariant())
				{
					treeViewItem4 = item3;
					text = folderItem2.Path;
					treeViewItem4.IsExpanded = true;
					treeViewItem4.BringIntoView();
					@class = class2;
					break;
				}
			}
		}
		if (@class != null && string.Equals(text.TrimEnd(c), Path.GetFullPath(path).TrimEnd(c), StringComparison.OrdinalIgnoreCase))
		{
			SetIcon(@class.ImageSource);
			treeViewItem4.IsSelected = true;
		}
	}

	public void txtPathInfo_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
	{
		if (!txtPathInfo.IsKeyboardFocusWithin)
		{
			return;
		}
		Key key = e.Key;
		if (key == Key.Return)
		{
			if (Utils.IsDirectoryExists(txtPathInfo.Text))
			{
				SelectedImagePath = txtPathInfo.Text;
				if (SelectedItemChanged == null || !IsValidDirectoryPath(SelectedImagePath, checkDirectoryExists: false, showWarningMessage: false))
				{
					e.Handled = false;
					return;
				}
				SelectedItemChanged();
				SetFocusToParentWindow();
			}
			else
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_DIRECTORY_PATH"), CommonFunction.GetUIMessage("DIRECTORY_PATH_ERROR"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			e.Handled = true;
		}
		else
		{
			SetFilePath();
		}
	}

	public void SetFilePath()
	{
		string path = txtPathInfo.Text?.Trim();
		if (!Utils.IsDirectoryExists(path))
		{
			return;
		}
		SelectedImagePath = path;
		if (IsValidDirectoryPath(path, checkDirectoryExists: false, showWarningMessage: true))
		{
			SetIcon(ShellIconCache.GetIconImageSource(ShellIconType.Folder));
			ExpandFolderOnTextChanged(path);
			SelectedImagePath = path;
			SelectedItemChanged?.Invoke();
		}
	}

	private void txtPathInfo_TextChanged(object sender, TextChangedEventArgs e)
	{
	}

	private void btnNewFolder_Click(object sender, RoutedEventArgs e)
	{
		if (!TryGetCurrentDirectory(out string directory))
		{
			return;
		}
		GetFolderName gparam_ = new GetFolderName();
		gparam_ = DialogHelper.GetDialogInputV2(gparam_, bool_0: false, CommonFunction.GetUIMessage("FOLDER_NAME"));
		if (gparam_ == null)
		{
			return;
		}
		do
		{
			if (!IsValidFolderName(gparam_.FolderName))
			{
				gparam_ = DialogHelper.GetDialogInputV2(gparam_, bool_0: false, CommonFunction.GetUIMessage("FOLDER_NAME"));
				continue;
			}
			string path = Path.Combine(directory, gparam_.FolderName);
			Directory.CreateDirectory(path);
			SetDefaultDirectory();
			SetSelectedFilePath(path);
			break;
		}
		while (gparam_ != null);
	}

	private void btnDeleteFolder_Click(object sender, RoutedEventArgs e)
	{
		if (!TryGetCurrentDirectory(out string directory))
		{
			return;
		}
		string path = directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		if (path.Length <= Path.GetPathRoot(directory).Length)
		{
			return;
		}
		string parent = Path.GetDirectoryName(path);
		DialogResult dialogResult = Common.ShowMessage(ParentWindow,
			CommonFunction.GetUIMessage("DO_YOU_WANT_TO_DELETE_SELECTED_FOLDER") + Environment.NewLine + path,
			CommonFunction.GetUIMessage("DELETE_FOLDER"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		Directory.Delete(path, recursive: true);
		SetDefaultDirectory();
		SetSelectedFilePath(parent);
		Configuration configuration = Configuration.GetConfiguration();
		configuration.OpenFileDialogFolderPath = SelectedImagePath;
		Configuration.Save(configuration);
		Configuration.ReadAndUpdateLastJobConfig();
	}

	private void Folder_ContextMenuOpening(object sender, ContextMenuEventArgs e)
	{
		if (AllowFolderOperations && sender is TreeViewItem { IsSelected: not false } treeViewItem)
		{
			treeViewItem.ContextMenu = BuildFolderOperationsContextMenu();
		}
	}

	private System.Windows.Controls.ContextMenu BuildFolderOperationsContextMenu()
	{
		Fluent.ContextMenu contextMenu = new Fluent.ContextMenu();
		contextMenu.IsOpen = true;
		Fluent.MenuItem menuItem = new Fluent.MenuItem();
		menuItem.Header = FindResource("NewFolder").ToString();
		menuItem.Icon = GetContextMenuItemImage("new-folder");
		menuItem.Click += btnNewFolder_Click;
		contextMenu.Items.Add(menuItem);
		Fluent.MenuItem menuItem2 = new Fluent.MenuItem();
		menuItem2.Header = FindResource("DeleteFolder").ToString();
		menuItem2.Icon = GetContextMenuItemImage("delete-folder");
		menuItem2.Click += btnDeleteFolder_Click;
		contextMenu.Items.Add(menuItem2);
		return null;
	}

	private Image GetContextMenuItemImage(string imagePath)
	{
		Image image = new Image();
		image.Source = SvgCommandIcons.Get(imagePath, 16);
		return image;
	}

	private TreeViewItem DrillToMyComputer()
	{
		(MainTreeView.Items[0] as TreeViewItem).IsExpanded = true;
		Folder shell32NameSpaceFolder = GetShell32NameSpaceFolder(ShellSpecialFolderConstants.ssfDRIVES);
		shell32NameSpaceFolder.Items();
		string title = shell32NameSpaceFolder.Title;
		TreeViewItem treeViewItem = FindNodeByHeader(MainTreeView.Items[0] as TreeViewItem, title);
		treeViewItem.IsExpanded = true;
		treeViewItem.BringIntoView();
		return treeViewItem;
	}

	private TreeViewItem FindNodeByHeader(TreeViewItem treeViewItem, string nodeHeader)
	{
		if (treeViewItem.Header.ToString().ToLowerInvariant() == nodeHeader.ToLowerInvariant())
		{
			return treeViewItem;
		}
		ExpandFolder(treeViewItem);
		foreach (TreeViewItem item in (IEnumerable)treeViewItem.Items)
		{
			TreeViewItem treeViewItem3 = FindNodeByHeader(item, nodeHeader);
			if (treeViewItem3 != null)
			{
				return treeViewItem3;
			}
		}
		return null;
	}

	private void ExpandFolder(TreeViewItem selectedNode)
	{
		if (selectedNode.Items.Count != 1 || !ReferenceEquals((selectedNode.Items[0] as TreeViewItem)?.Tag, FolderPlaceholderTag))
		{
			return;
		}
		selectedNode.Items.Clear();
		try
		{
			FolderItem folderItem = selectedNode.Tag.smethod_1();
			if (folderItem == null)
			{
				return;
			}
			Folder folder = ((!folderItem.IsLink) ? (folderItem.GetFolder as Folder) : GetLinkTargetFolderItem(folderItem));
			if (folder == null)
			{
				return;
			}
			foreach (FolderItem item in folder.Items())
			{
				if (item.IsFolder && !item.IsBrowsable)
				{
					TreeViewItem newItem = AddTreeNode(item);
					selectedNode.Items.Add(newItem);
				}
				else if (Shell32TypeExtensions.IsLink(item, bool_0: true))
				{
					string targetPath = ShortCutUtilExtended.smethod_0(item.Path);
					TreeViewItem newItem2 = AddTreeNode(item, targetPath);
					selectedNode.Items.Add(newItem2);
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError("UcDesktopFolderBrowser->ExpandFolder()", exception_);
		}
	}

	private Folder GetLinkTargetFolderItem(FolderItem folderItem)
	{
		string text = ShortCutUtilExtended.smethod_0(folderItem.Path);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return GetShell32NameSpaceFolder(text);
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

	public void SetSelectedFilePath(string path)
	{
		txtPathInfo.Text = path;
		SetFilePath();
	}

	private void SetIcon(ImageSource imageSource)
	{
		imgSelectedFile.Source = imageSource;
	}

	[Obsolete("Not used anymore")]
	private void SetIcon(FolderItem folderItem)
	{
		ImageSource imageSource;
		if (Utils.IsDirectoryExists(folderItem.Path) || Utils.IsFileExists(folderItem.Path))
		{
			imageSource = ExtractIcons.GetIconImageSource(folderItem.Path, folderItem.IsLink, checkDirectory: folderItem.IsFolder);
		}
		else
		{
			imageSource = ((!(folderItem.Name.ToLowerInvariant() == "desktop")) ? ExtractIcons.GetUnknownIconImageSource() : ExtractIcons.GetDesktopIconImageSource());
		}
		if (imageSource != null)
		{
			imgSelectedFile.Source = imageSource;
		}
	}

	public static Folder GetShell32NameSpaceFolder(object folder)
	{
		Type typeFromProgID = Type.GetTypeFromProgID("Shell.Application");
		object target = Activator.CreateInstance(typeFromProgID);
		return (Folder)typeFromProgID.InvokeMember("NameSpace", BindingFlags.InvokeMethod, null, target, new object[1] { folder });
	}

	private void MainTreeView_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		int num = Convert.ToInt32(e.Key);
		if (num >= 33 && num <= 126)
		{
			string key = new KeyConverter().ConvertToString(e.Key);
			SelectItemOnKeyDown(key);
		}
	}

	private void SelectItemOnKeyDown(string key)
	{
		if (!(MainTreeView.SelectedItem is TreeViewItem))
		{
			return;
		}
		txtPathInfo.IsDropDownOpen = false;
		TreeViewItem treeViewItem = MainTreeView.SelectedItem as TreeViewItem;
		if (treeViewItem.IsExpanded)
		{
			for (int i = 0; i < treeViewItem.Items.Count; i++)
			{
				TreeViewItem treeViewItem2 = treeViewItem.Items[i] as TreeViewItem;
				if (treeViewItem2.Header.ToString().ToLowerInvariant()[0] != key.ToLowerInvariant()[0])
				{
					if (treeViewItem2.IsExpanded && IsItemFoundInsideExpandedTree(treeViewItem2, key))
					{
						return;
					}
					continue;
				}
				treeViewItem2.IsSelected = true;
				if (SelectedItemChanged != null)
				{
					SelectedItemChanged();
				}
				return;
			}
		}
		int num = 0;
		TreeViewItem treeViewItem3;
		if (!(treeViewItem.Parent is TreeViewItem))
		{
			treeViewItem3 = MainTreeView.SelectedItem as TreeViewItem;
		}
		else
		{
			treeViewItem3 = (MainTreeView.SelectedItem as TreeViewItem).Parent as TreeViewItem;
			num = treeViewItem3.Items.IndexOf(MainTreeView.SelectedItem) + 1;
		}
		bool flag = false;
		while (true)
		{
			for (int j = num; j < treeViewItem3.Items.Count; j++)
			{
				TreeViewItem treeViewItem4 = treeViewItem3.Items[j] as TreeViewItem;
				if (treeViewItem4.Header.ToString().ToLowerInvariant()[0] != key.ToLowerInvariant()[0])
				{
					if (treeViewItem4.IsExpanded && IsItemFoundInsideExpandedTree(treeViewItem4, key))
					{
						return;
					}
					continue;
				}
				treeViewItem4.IsSelected = true;
				if (SelectedItemChanged != null)
				{
					SelectedItemChanged();
				}
				treeViewItem3.IsExpanded = true;
				return;
			}
			if (!flag)
			{
				treeViewItem = treeViewItem3;
				if (!(treeViewItem.Parent is TreeViewItem))
				{
					num = 0;
					flag = true;
				}
				else
				{
					treeViewItem3 = treeViewItem.Parent as TreeViewItem;
					num = treeViewItem3.Items.IndexOf(treeViewItem) + 1;
				}
				continue;
			}
			break;
		}
	}

	private bool IsItemFoundInsideExpandedTree(TreeViewItem currentTreeItem, string key)
	{
		int num = 0;
		while (true)
		{
			if (num < currentTreeItem.Items.Count)
			{
				TreeViewItem treeViewItem = currentTreeItem.Items[num] as TreeViewItem;
				if (treeViewItem.Header.ToString().ToLowerInvariant()[0] != key.ToLowerInvariant()[0])
				{
					if (treeViewItem.IsExpanded && IsItemFoundInsideExpandedTree(treeViewItem, key))
					{
						break;
					}
					num++;
					continue;
				}
				treeViewItem.IsSelected = true;
				if (SelectedItemChanged != null)
				{
					SelectedItemChanged();
				}
				currentTreeItem.IsExpanded = true;
				MainTreeView.BringIntoView();
				return true;
			}
			return false;
		}
		return true;
	}

	public void wpfFileExplorer_OnSelectionChanged()
	{
		if (ShowPreview)
		{
			SetImagePreview(wpfFileExplorer.SelectedFilePath, mIsZoomIn);
		}
		if (OnFileExplorerSelectionChanged != null)
		{
			OnFileExplorerSelectionChanged();
		}
	}

	public void CancelTask()
	{
		if (_CancellationTokenSource != null)
		{
			_CancellationTokenSource.Cancel();
			_CancellationTokenSource.Dispose();
		}
	}

	private void SetImagePreview(string filePath, bool isZoomIn)
	{
		if (!Utils.IsFileExists(filePath) || !IsValidToPreview(filePath))
		{
			return;
		}
		if (_CancellationTokenSource != null)
		{
			_CancellationTokenSource.Cancel();
			_CancellationTokenSource.Dispose();
		}
		_CancellationTokenSource = new CancellationTokenSource();
		_CancellationToken = _CancellationTokenSource.Token;
		busyIndicator.IsBusy = true;
		btnEnlarge.Visibility = Visibility.Hidden;
		imgPreview.DrawingObjects = new List<IDrawObject>();
		_isPreviewReady = false;
		Task.Factory.StartNew(() =>
		{
			CultureManager cultureManager = new CultureManager();
			cultureManager.SetCultureToEnUS();
			imgPreview.SetPreview(filePath, isZoomIn, _CancellationToken);
			cultureManager.ResetCulture();
			_ = _CancellationToken.IsCancellationRequested;
		}, _CancellationToken).ContinueWith((Task t) =>
		{
			Dispatcher.EnsureUIThread(() =>
			{
				if (!_CancellationToken.IsCancelled())
				{
					if (busyIndicator != null)
					{
						busyIndicator.IsBusy = false;
					}
					btnEnlarge.Visibility = Visibility.Visible;
				}
				_isPreviewReady = true;
			});
		}, _CancellationToken);
		if (!isZoomIn)
		{
			btnEnlarge.Content = Resources["ZoomIn"];
		}
		else
		{
			btnEnlarge.Content = Resources["ZoomOut"];
		}
	}

	private bool IsValidToPreview(string filename)
	{
		if (string.IsNullOrEmpty(filename))
		{
			return false;
		}
		string text = Path.GetExtension(filename).ToLowerInvariant();
		switch (text)
		{
		default:
			if (!(text == ".NC".ToLower()) && !text.Equals(SteelsCAM.CommonResources.Properties.Resources.PIPE_FILE_EXT.ToLowerInvariant(), StringComparison.OrdinalIgnoreCase))
			{
				if (Class1276.smethod_1(filename))
				{
					return true;
				}
				return false;
			}
			break;
		case ".dxf":
		case ".mpg":
		case ".cca":
			break;
		}
		return true;
	}

	private void btnEnlarge_Click(object sender, RoutedEventArgs e)
	{
		string selectedFilePath = wpfFileExplorer.SelectedFilePath;
		mIsZoomIn = !mIsZoomIn;
		SetImagePreview(selectedFilePath, mIsZoomIn);
	}

	private bool IsValidFolderName(string folderName)
	{
		if (string.IsNullOrWhiteSpace(folderName) || folderName.Trim() is "." or "..")
		{
			ShowInvalidFolderNameWarning();
			return false;
		}
		List<char> list = Path.GetInvalidFileNameChars().ToList();
		if (list != null && list.Count > 0)
		{
			foreach (char item in list)
			{
				if (folderName.Contains(item))
				{
					ShowInvalidFolderNameWarning();
					return false;
				}
			}
		}
		return true;
	}

	private bool IsValidDirectoryPath(string targetDirectoryPath, bool checkDirectoryExists, bool showWarningMessage)
	{
		if (string.IsNullOrEmpty(targetDirectoryPath))
		{
			return false;
		}
		if (checkDirectoryExists && !Utils.IsDirectoryExists(targetDirectoryPath))
		{
			return false;
		}
		return DirectoryHasPermission(targetDirectoryPath, FileSystemRights.Modify, showWarningMessage);
	}

	private bool DirectoryHasPermission(string directoryPath, FileSystemRights accessRight, bool showWarningMessage)
	{
		if (string.IsNullOrEmpty(directoryPath))
		{
			return false;
		}
		try
		{
			AuthorizationRuleCollection accessRules = new DirectoryInfo(directoryPath).GetAccessControl().GetAccessRules(includeExplicit: true, includeInherited: true, typeof(NTAccount));
			foreach (FileSystemAccessRule item in accessRules)
			{
				if ((item.FileSystemRights & accessRight) > (FileSystemRights)0)
				{
					return true;
				}
			}
		}
		catch
		{
			if (showWarningMessage)
			{
				ShowAccessDeniedWarning();
			}
			return false;
		}
		if (showWarningMessage)
		{
			ShowAccessDeniedWarning();
		}
		return false;
	}

	private void ShowAccessDeniedWarning()
	{
		Common.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("FOLDER_ACCESS_DENIED"), CommonFunction.GetUIMessage("ACCESS_DENIED"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	private void ShowInvalidFolderNameWarning()
	{
		Common.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("FOLDER_CONTAINS_INVALID_CHARACTERS"), CommonFunction.GetUIMessage("INVALID"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	public List<IDrawObject> GetDrawingObjects(string selectedFile)
	{
		if (imgPreview != null && _isPreviewReady)
		{
			if (!string.Equals(selectedFile, imgPreview.FileName, StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			return imgPreview.DrawingShapes;
		}
		return null;
	}

}
