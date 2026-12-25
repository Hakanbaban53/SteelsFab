using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using SteelsFab.Appearance;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.Localization;
using SteelsFab.Data;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal sealed partial class UcDesktopFolderBrowser : UserControl, IDisposable
    {
        private static readonly object FolderPlaceholderTag = new();
        private static readonly StringComparison PathComparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

        public delegate void DelegateOnFileExplorerSelectionChanged();

        private TreeViewItem? drives;
        private Action? cancelPreview;
        private List<IDrawObject>? drawingObjects;
        private List<IDrawObject>? previewShapes;
        private SheetInfo? previewSheet;
        private string? previewFile;
        private string? selectedDocument;
        private bool mIsZoomIn;
        private bool selectingFolder;

        public event EventHandler? SelectedItemChanged;
        public event DelegateOnFileExplorerSelectionChanged? OnFileExplorerSelectionChanged;
        internal event Action? CancelRequested;
        internal Func<string, bool>? OpenPath { get; set; }

        public string SelectedImagePath { get; private set; } = string.Empty;
        public UcFileExplorer FileExplorer => wpfFileExplorer;
        public bool ShowFileExplorer { get; set; } = true;
        public bool ShowPreview { get; set; } = true;
        internal bool ShowLegacySheetPreview { get; init; }
        public bool AllowFolderOperations { get; set; }
        public bool AllowFolderDeletion { get; set; } = true;
        internal Task PreviewCompletion { get; private set; } = Task.CompletedTask;
        internal bool PreviewHasDrawing => previewSheet != null || drawingObjects?.Count > 0;

        public UcDesktopFolderBrowser()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucdesktopfolderbrowser");
            RefreshTheme(this, EventArgs.Empty);
            SetDefaultDirectory();
            MainTreeView.SelectionChanged += FolderSelectionChanged;
            MainTreeView.TextInput += MainTreeView_TextInput;
            wpfFileExplorer.OnSelectionChanged += FileSelectionChanged;
            AddHandler(KeyDownEvent, HandleDialogKeys, RoutingStrategies.Tunnel);
            Unloaded += (_, _) => AppTheme.Changed -= RefreshTheme;
        }

        private void UserControlBase_Loaded(object sender, RoutedEventArgs e)
        {
            AppTheme.Changed -= RefreshTheme;
            AppTheme.Changed += RefreshTheme;
            RefreshTheme(this, EventArgs.Empty);
            filePane.IsVisible = ShowFileExplorer;
            previewPane.IsVisible = ShowPreview;
            ApplyBrowserLayout(Bounds.Size);
            spFolderOperation.IsVisible = AllowFolderOperations;
            btnDeleteFolder.IsVisible = AllowFolderDeletion;
        }

        private void BrowserSizeChanged(object sender, SizeChangedEventArgs e)
        {
            ApplyBrowserLayout(e.NewSize);
        }

        private void ApplyBrowserLayout(Size size)
        {
            if (selectedDocument != null)
            {
                gridContainer.ColumnDefinitions[0].Width = new GridLength(0);
                gridContainer.ColumnDefinitions[1].Width = new GridLength(0);
                gridContainer.ColumnDefinitions[2].Width = GridLength.Star;
                gridContainer.RowDefinitions[1].Height = new GridLength(0);
                Grid.SetRow(previewPane, 0);
                Grid.SetColumn(previewPane, 0);
                Grid.SetColumnSpan(previewPane, 3);
                gridSplitter.IsVisible = false;
                return;
            }

            const double stackedPreviewWidth = 600;
            const double minimumSideBySideWidth = 360;
            const double shortBrowserHeight = 220;
            bool fitsSideBySide = size.Width >= stackedPreviewWidth ||
                (size.Width >= minimumSideBySideWidth && size.Height < shortBrowserHeight);
            bool stackPreview = ShowPreview && !fitsSideBySide;
            gridContainer.ColumnDefinitions[1].Width = ShowFileExplorer
                ? new GridLength(1.1, GridUnitType.Star)
                : new GridLength(0);
            gridContainer.ColumnDefinitions[2].Width = ShowPreview && !stackPreview ? GridLength.Star : new GridLength(0);
            gridContainer.RowDefinitions[1].Height = stackPreview ? GridLength.Star : new GridLength(0);
            Grid.SetRow(previewPane, stackPreview ? 1 : 0);
            Grid.SetColumn(previewPane, stackPreview ? 0 : 2);
            Grid.SetColumnSpan(previewPane, stackPreview ? 3 : 1);
            gridSplitter.IsVisible = ShowFileExplorer || (ShowPreview && !stackPreview);
        }

        private void RefreshTheme(object? sender, EventArgs args)
        {
            themeScope.RequestedThemeVariant = AppTheme.IsDark ? ThemeVariant.Dark : ThemeVariant.Light;
            DialogHelper.ApplyThemeResources(this);
            RenderDrawingPreview();
        }

        public void SetSelectionMode(SelectionMode mode)
        {
            wpfFileExplorer.SetSelectionMode(mode);
        }

        internal void FocusPath()
        {
            _ = txtPathInfo.Focus();
        }

        internal void PreviewDocument(string path)
        {
            selectedDocument = path;
            pnlPathInfo.IsVisible = false;
            MainTreeView.IsVisible = false;
            ShowFileExplorer = false;
            ApplyBrowserLayout(Bounds.Size);
            PreviewCompletion = SetImagePreview(path, zoomIn: false);
        }

        private static string FolderText(string key)
        {
            return LocalizedText.Get("Wpf.ucdesktopfolderbrowser." + key) ?? string.Empty;
        }

        private void SetDefaultDirectory()
        {
            MainTreeView.Items.Clear();
            string desktopPath = ApplicationPaths.DefaultUserDirectory();

            TreeViewItem desktop = CreateFolderNode(LocalizedText.Get("Common.Desktop"), desktopPath);
            _ = MainTreeView.Items.Add(desktop);
            ExpandFolder(desktop);
            drives = CreateFolderNode(FolderText("Computer"), null, "diskdrive");
            desktop.Items.Insert(0, drives);
            foreach (string root in Directory.GetLogicalDrives())
            {
                _ = drives.Items.Add(CreateFolderNode(root, root, "diskdrive"));
            }

            desktop.IsExpanded = true;
            if (SelectedImagePath.Length == 0)
            {
                SetSelectedDirectory(desktopPath);
            }
        }

        private TreeViewItem CreateFolderNode(string? label, string? path, string icon = "folder")
        {
            StackPanel header = new() { Orientation = Orientation.Horizontal, Spacing = 5 };
            AvaloniaCommandIcon image = new() { IconName = icon, Width = 16, Height = 16 };
            image[!AvaloniaCommandIcon.ForegroundProperty] = new Avalonia.Markup.Xaml.MarkupExtensions.DynamicResourceExtension("ThemeMuted");
            header.Children.Add(image);
            header.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center });

            TreeViewItem node = new() { Header = header, Tag = path };
            Avalonia.Automation.AutomationProperties.SetName(node, label);
            if (!string.IsNullOrEmpty(path))
            {
                _ = node.Items.Add(new TreeViewItem { Tag = FolderPlaceholderTag, IsEnabled = false });
                node.Expanded += FolderExpanded;
                node.ContextRequested += Folder_ContextRequested;
            }
            return node;
        }

        private void FolderExpanded(object? sender, RoutedEventArgs e)
        {
            if (sender is TreeViewItem node && ReferenceEquals(e.Source, node))
            {
                ExpandFolder(node);
            }
        }

        private void ExpandFolder(TreeViewItem node)
        {
            if (node.Items.Count != 1 || node.Items[0] is not TreeViewItem placeholder
                || !ReferenceEquals(placeholder.Tag, FolderPlaceholderTag) || node.Tag is not string path)
            {
                return;
            }

            node.Items.Clear();
            try
            {
                List<(string Name, string FullName)> folders = [.. new DirectoryInfo(path).EnumerateDirectories()
                    .Where(folder => (folder.Attributes & (FileAttributes.Hidden | FileAttributes.System)) == 0)
                    .Select(folder => (folder.Name, folder.FullName))];
                if (OperatingSystem.IsWindows())
                {
                    foreach (string link in Directory.EnumerateFiles(path, "*.lnk"))
                    {
                        string? target = ShellShortcutReader.ReadTarget(link);
                        if (Directory.Exists(target))
                        {
                            folders.Add((Path.GetFileNameWithoutExtension(link), target));
                        }
                    }
                }
                foreach ((string Name, string FullName) folder in folders.OrderBy(folder => folder.Name, StringComparer.CurrentCultureIgnoreCase))
                {
                    _ = node.Items.Add(CreateFolderNode(folder.Name, folder.FullName));
                }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                ExceptionHelper.LogError(error);
            }
        }

        private void FolderSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (!selectingFolder && MainTreeView.SelectedItem is TreeViewItem { Tag: string path } && Directory.Exists(path))
            {
                SetSelectedDirectory(path);
            }
        }

        private void ExpandFolderOnTextChanged(string path)
        {
            string? root = Path.GetPathRoot(path);
            if (drives == null || string.IsNullOrEmpty(root))
            {
                return;
            }

            TreeViewItem? node = FindChildByPath(drives, root);
            if (node == null)
            {
                node = CreateFolderNode(root, root, "diskdrive");
                _ = drives.Items.Add(node);
            }
            drives.IsExpanded = true;
            string childPath = root;
            foreach (string segment in Path.GetRelativePath(root, path).Split(
                [Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries))
            {
                if (segment == ".")
                {
                    break;
                }

                ExpandFolder(node);
                node.IsExpanded = true;
                childPath = Path.Combine(childPath, segment);
                TreeViewItem? child = FindChildByPath(node, childPath);
                if (child == null)
                {
                    child = CreateFolderNode(segment, childPath);
                    _ = node.Items.Add(child);
                }
                node = child;
            }
            selectingFolder = true;
            try
            {
                MainTreeView.SelectedItem = node;
                node.BringIntoView();
            }
            finally
            {
                selectingFolder = false;
            }
        }

        private static TreeViewItem? FindChildByPath(TreeViewItem parent, string path)
        {
            return parent.Items.OfType<TreeViewItem>().FirstOrDefault(item => item.Tag is string candidate &&
                string.Equals(Path.TrimEndingDirectorySeparator(candidate), Path.TrimEndingDirectorySeparator(path), PathComparison));
        }

        private void MainTreeView_TextInput(object? sender, TextInputEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Text))
            {
                return;
            }

            List<TreeViewItem> visibleNodes = [.. GetExpandedNodes(MainTreeView.Items.OfType<TreeViewItem>())];
            int start = MainTreeView.SelectedItem is TreeViewItem selected ? visibleNodes.IndexOf(selected) + 1 : 0;
            TreeViewItem? match = visibleNodes.Skip(start).Concat(visibleNodes.Take(start)).FirstOrDefault(node =>
                Avalonia.Automation.AutomationProperties.GetName(node)?.StartsWith(e.Text, StringComparison.CurrentCultureIgnoreCase) == true);
            if (match != null)
            {
                MainTreeView.SelectedItem = match;
                match.BringIntoView();
                e.Handled = true;
            }
        }

        private static IEnumerable<TreeViewItem> GetExpandedNodes(IEnumerable<TreeViewItem> nodes)
        {
            foreach (TreeViewItem node in nodes)
            {
                yield return node;
                if (node.IsExpanded)
                {
                    foreach (TreeViewItem child in GetExpandedNodes(node.Items.OfType<TreeViewItem>()))
                    {
                        yield return child;
                    }
                }
            }
        }

        private void HandleDialogKeys(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && !txtPathInfo.IsDropDownOpen && CancelRequested != null)
            {
                CancelRequested();
                e.Handled = true;
            }
        }

        private void FolderPathKeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter || !txtPathInfo.IsKeyboardFocusWithin)
            {
                return;
            }

            if (txtPathInfo.Text is { } entry && OpenPath?.Invoke(entry.Trim()) == true)
            {
                e.Handled = true;
                return;
            }
            if (TryGetCurrentDirectory(out string path))
            {
                SetSelectedFilePath(path);
                _ = MainTreeView.Focus();
            }
            e.Handled = true;
        }

        public void SetSelectedFilePath(string path)
        {
            txtPathInfo.Text = path;
            SetFilePath();
        }

        public void SetFilePath()
        {
            string? path = txtPathInfo.Text?.Trim() ?? string.Empty;
            if (Directory.Exists(path))
            {
                path = Path.GetFullPath(path);
                ExpandFolderOnTextChanged(path);
                SetSelectedDirectory(path);
            }
        }

        private void SetSelectedDirectory(string path)
        {
            bool changed = !string.Equals(path, SelectedImagePath, PathComparison);
            SelectedImagePath = path;
            txtPathInfo.IsDropDownOpen = false;
            if (!string.Equals(txtPathInfo.Text, path, PathComparison))
            {
                txtPathInfo.Text = path;
            }

            if (changed)
            {
                SelectedItemChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        internal bool TryGetCurrentDirectory(out string path)
        {
            path = txtPathInfo.Text?.Trim() ?? string.Empty;
            if (Directory.Exists(path))
            {
                path = Path.GetFullPath(path);
                return true;
            }
            _ = ShowMessage(CommonFunction.GetUIMessage("INVALID_DIRECTORY_PATH"),
                CommonFunction.GetUIMessage("DIRECTORY_PATH_ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
            _ = txtPathInfo.Focus();
            return false;
        }

        private void OnNewFolderClick(object? sender, RoutedEventArgs e)
        {
            if (!TryGetCurrentDirectory(out string directory))
            {
                return;
            }

            GetFolderName? folderName = new();
            Window? owner = TopLevel.GetTopLevel(this) as Window;
            while ((folderName = DialogHelper.GetDialogInputV2(folderName, showDescription: false, CommonFunction.GetUIMessage("FOLDER_NAME"), owner)) != null)
            {
                string? name = folderName.FolderName;
                if (string.IsNullOrWhiteSpace(name) || name.Trim() is "." or ".." || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    _ = ShowMessage(CommonFunction.GetUIMessage("FOLDER_CONTAINS_INVALID_CHARACTERS"),
                        CommonFunction.GetUIMessage("INVALID"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                    continue;
                }
                string path = Path.Combine(directory, name);
                if (RunFolderOperation(() => Directory.CreateDirectory(path)))
                {
                    SetDefaultDirectory();
                    SetSelectedFilePath(path);
                }
                return;
            }
        }

        private void OnDeleteFolderClick(object? sender, RoutedEventArgs e)
        {
            if (!AllowFolderDeletion || !TryGetCurrentDirectory(out string directory) || Directory.GetParent(directory) is not { } parent)
            {
                return;
            }

            MessageBoxResult answer = ShowMessage(
                CommonFunction.GetUIMessage("DO_YOU_WANT_TO_DELETE_SELECTED_FOLDER") + Environment.NewLine + directory,
                CommonFunction.GetUIMessage("DELETE_FOLDER"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != MessageBoxResult.Yes || !RunFolderOperation(() => Directory.Delete(directory, recursive: true)))
            {
                return;
            }

            SetDefaultDirectory();
            SetSelectedFilePath(parent.FullName);
            Configuration configuration = Configuration.GetConfiguration();
            configuration.OpenFileDialogFolderPath = SelectedImagePath;
            Configuration.Save(configuration);
            Configuration.ReadAndUpdateLastJobConfig();
        }

        private bool RunFolderOperation(Action operation)
        {
            try
            {
                operation();
                return true;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
            {
                ExceptionHelper.LogError(error);
                _ = ShowMessage(CommonFunction.GetUIMessage("FOLDER_ACCESS_DENIED"),
                    CommonFunction.GetUIMessage("ACCESS_DENIED"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                return false;
            }
        }

        private MessageBoxResult ShowMessage(string text, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return DialogHelper.ShowMessage(TopLevel.GetTopLevel(this) as Window, text, title, buttons, icon);
        }

        private void Folder_ContextRequested(object? sender, ContextRequestedEventArgs e)
        {
            if (!AllowFolderOperations || sender is not TreeViewItem { Tag: string path } node || !Directory.Exists(path))
            {
                return;
            }

            MainTreeView.SelectedItem = node;
            ContextMenu menu = new();
            MenuItem create = new() { Header = FolderText("NewFolder") };
            create.Click += OnNewFolderClick;
            _ = menu.Items.Add(create);
            if (AllowFolderDeletion)
            {
                MenuItem delete = new() { Header = FolderText("DeleteFolder") };
                delete.Click += OnDeleteFolderClick;
                _ = menu.Items.Add(delete);
            }
            menu.Open(node);
            e.Handled = true;
        }

        private void FileSelectionChanged()
        {
            if (ShowPreview)
            {
                PreviewCompletion = SetImagePreview(selectedDocument ?? wpfFileExplorer.SelectedFilePath, mIsZoomIn);
            }

            OnFileExplorerSelectionChanged?.Invoke();
        }

        private async Task SetImagePreview(string filePath, bool zoomIn)
        {
            CancelTask();
            drawingObjects = null;
            previewShapes = null;
            previewSheet = null;
            previewFile = null;
            UpdateBitmap(null);
            if (!File.Exists(filePath))
            {
                return;
            }

            string extension = Path.GetExtension(filePath);
            bool isImage = ImageFileHelper.IsImageExtension(extension);
            bool isNesting = CamSheetDocument.IsSheetPath(filePath) ||
                (ShowLegacySheetPreview && extension.Equals(".cca", StringComparison.OrdinalIgnoreCase));
            btnEnlarge.IsVisible = !isNesting;
            if (!isImage && !isNesting && extension.ToUpperInvariant() is not (".DXF" or ".MPG" or ".NC" or ".CCA")
                && !string.Equals(extension, CommonResources.Properties.LegacyDrawingText.PipeFileExtension, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            using CancellationTokenSource source = new();
            Action cancel = source.Cancel;
            cancelPreview = cancel;
            CancellationToken token = source.Token;
            busyIndicator.IsVisible = true;
            previewContent.IsVisible = false;
            previewDetailLabel.Text = FolderText(zoomIn ? "ZoomOut" : "ZoomIn");
            try
            {
                if (isImage)
                {
                    UpdateBitmap(new Bitmap(filePath));
                }
                else if (isNesting)
                {
                    SheetInfo? sheet = await Task.Run(() => SheetHelper.LoadSheet(filePath), token).ConfigureAwait(true);
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }

                    previewSheet = sheet;
                }
                else
                {
                    bool previewingDocument = selectedDocument != null;
                    List<IDrawObject> shapes = await Task.Run(() =>
                    {
                        CultureManager culture = new();
                        culture.SetCultureToEnUS();
                        try
                        {
                            IDrawingFileFormat reader = DrawingFileFormats.ForCancellableUse(filePath, token);
                            return reader switch
                            {
                                DxfImportExport dxf when previewingDocument => dxf.Open(filePath, reportInvalidFormat: false),
                                CCAImportExport cca when extension.Equals(".cca", StringComparison.OrdinalIgnoreCase) => cca.OpenDrawing(filePath),
                                _ => reader.Open(filePath)
                            };
                        }
                        finally { culture.ResetCulture(); }
                    }, token).ConfigureAwait(true);
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }

                    drawingObjects = shapes;
                    previewShapes = zoomIn ? shapes?.Where(shape => shape.ObjectType is not
                        (CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension)).ToList()
                        : shapes;
                }
                previewFile = filePath;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
            }
            catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException or FormatException or ArgumentException or NotSupportedException or InvalidOperationException or NotImplementedException or ProtoBuf.ProtoException)
            {
                ExceptionHelper.LogError(error);
            }
            finally
            {
                if (ReferenceEquals(cancel, cancelPreview))
                {
                    cancelPreview = null;
                    busyIndicator.IsVisible = false;
                    previewContent.IsVisible = true;
                    RenderDrawingPreview();
                }
            }
        }

        private void RenderDrawingPreview()
        {
            if (previewViewport.Bounds is not { Width: >= 1, Height: >= 1 } bounds)
            {
                return;
            }

            if (previewSheet != null)
            {
                UpdateBitmap(CanvasObjectDrawing.RenderSheetPreview(previewSheet, bounds.Size,
                    new Vector(96, 96), Configuration.GetConfiguration()));
            }
            else if (previewShapes?.Count > 0)
            {
                UpdateBitmap(CanvasObjectDrawing.RenderPreview(previewShapes, (int)bounds.Width, (int)bounds.Height, screen: true,
                    padding: selectedDocument == null ? 0 : 8));
            }
        }

        private void PreviewSizeChanged(object sender, SizeChangedEventArgs e)
        {
            RenderDrawingPreview();
        }

        private void UpdateBitmap(Bitmap? bitmap)
        {
            Bitmap? previous = imgPreview.Source as Bitmap;
            imgPreview.Source = bitmap;
            tbNoDataMessage.IsVisible = bitmap == null;
            previous?.Dispose();
        }

        private void OnEnlargeClick(object sender, RoutedEventArgs e)
        {
            mIsZoomIn = !mIsZoomIn;
            PreviewCompletion = SetImagePreview(selectedDocument ?? wpfFileExplorer.SelectedFilePath, mIsZoomIn);
        }

        public IReadOnlyList<IDrawObject>? GetDrawingObjects(string selectedFile)
        {
            return string.Equals(selectedFile, previewFile, PathComparison) ? previewShapes : null;
        }

        public void CancelTask()
        {
            Action? cancel = cancelPreview;
            cancelPreview = null;
            cancel?.Invoke();
            busyIndicator.IsVisible = false;
            previewContent.IsVisible = true;
        }

        public void Dispose()
        {
            AppTheme.Changed -= RefreshTheme;
            CancelTask();
            UpdateBitmap(null);
            drawingObjects = null;
            previewShapes = null;
            previewFile = null;
        }
    }
}
