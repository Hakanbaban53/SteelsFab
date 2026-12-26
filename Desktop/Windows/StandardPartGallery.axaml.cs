using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.Data;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.Desktop.Windows
{
    internal partial class StandardPartGallery : UserControl
    {
        private readonly List<AddPartDataGrid> addedParts = [];
        private readonly StandardPartWindowMode mode;
        internal IReadOnlyList<AddPartDataGrid> AddedParts => addedParts;

        public CommonCanvas? CurrentCanvas { get; set; }
        internal string Title => (string)Resources["StandardPartsGallery"]!;
        internal Func<AddStandardPart, Task> PresentEditor { get; set; }
        internal Func<string, string, MessageBoxButtons, MessageBoxIcon, Task> PresentMessage { get; set; }
        internal event Action? Finished;
        private bool editing;

        public StandardPartGallery() : this(StandardPartWindowMode.CAD)
        {
        }

        public StandardPartGallery(StandardPartWindowMode mode)
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "addstandardpart");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            this.mode = mode;
            LoadCards();
            PresentEditor = editor =>
            {
                editor.ShowMessage = (message, title, buttons, icon) => ShowPartMessage(editor, message, title, buttons, icon);
                return ShowPartWindow((Window)TopLevel.GetTopLevel(this)!, editor, editor.Title,
                    new Size(808, 596), canResize: false, close => editor.Finished += close);
            };
            PresentMessage = (message, title, buttons, icon) => ShowPartMessage(this, message, title, buttons, icon);
        }

        private static async Task ShowPartMessage(Control view, string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            Window? owner = (Window)TopLevel.GetTopLevel(view)!;
            MessageBoxWindow dialog = new(message, title, buttons, icon);
            DialogHelper.FitToWorkingArea(owner, dialog);
            await dialog.ShowDialog(owner!).ConfigureAwait(true);
        }

        internal Task ShowInWindow(Window owner)
        {
            return ShowPartWindow(owner, this, Title, new Size(840, 630), canResize: true, close => Finished += close);
        }

        private static async Task ShowPartWindow(Window owner, Control view, string title, Size size, bool canResize,
            Action<Action> subscribeToFinish)
        {
            Window window = new()
            {
                Title = title,
                Width = size.Width,
                Height = size.Height,
                MinWidth = 344,
                MinHeight = 280,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false,
                CanResize = canResize,
                CanMinimize = !canResize,
                FlowDirection = view.FlowDirection,
                Content = view,
                [!BackgroundProperty] = new DynamicResourceExtension("ThemeWindow"),
                [!ForegroundProperty] = new DynamicResourceExtension("ThemeText")
            };
            using Stream icon = AssetLoader.Open(new Uri("avares://SteelsFab/Assets/app.ico"));
            window.Icon = new WindowIcon(icon);
            DialogHelper.ApplyDialogResources(window);
            subscribeToFinish(window.Close);
            DialogHelper.FitToWorkingArea(owner, window);
            await window.ShowDialog(owner).ConfigureAwait(true);
        }

        private void LoadCards()
        {
            if (OperatingSystem.IsAndroid())
            {
                InstallBundledParts();
            }

            Configuration configuration = Configuration.GetConfiguration();
            string units = configuration.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? "INCH" : "MM";
            string directory = Path.Combine(StandardPartLibHelper.Stdpartpath, units);
            foreach (string file in StandardPartLibHelper.EnumeratePartFiles(directory).OrderBy(GetPartNumber))
            {
                UcStandardPartInfo card = new(file) { Focusable = true };
                card.Tapped += CardTapped;
                card.KeyDown += CardKeyDown;
                mainPanel.Children.Add(card);
            }
        }

        private static void InstallBundledParts()
        {
            Uri root = new("avares://SteelsFab/StandardParts/");
            foreach (Uri asset in AssetLoader.GetAssets(root, null))
            {
                string relativePath = Uri.UnescapeDataString(asset.AbsolutePath[root.AbsolutePath.Length..]);
                InstallAsset(asset, Path.Combine(ApplicationPaths.StandardPartsDirectory, relativePath));
            }
        }

        /// <summary>Copies a bundled asset to a file once, for code that reads files by path on Android.</summary>
        internal static void InstallAsset(Uri asset, string path)
        {
            if (File.Exists(path))
            {
                return;
            }

            _ = Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string temporaryPath = path + ".tmp";
            using (Stream source = AssetLoader.Open(asset))
            using (FileStream destination = File.Create(temporaryPath))
            {
                source.CopyTo(destination);
            }

            File.Move(temporaryPath, path);
        }

        private static int GetPartNumber(string file)
        {
            string name = Path.GetFileNameWithoutExtension(file).Replace("shape", " ", StringComparison.OrdinalIgnoreCase);
            return int.TryParse(name.Trim(), out int result) ? result : 0;
        }

        private void CancelButton_Click(object? sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private async void CardTapped(object? sender, TappedEventArgs e)
        {
            UcStandardPartInfo? card = (UcStandardPartInfo)sender!;
            _ = card!.Focus(NavigationMethod.Pointer);
            await EditPart(card).ConfigureAwait(true);
        }

        private async void CardKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key is not (Key.Enter or Key.Space))
            {
                return;
            }

            e.Handled = true;
            await EditPart((UcStandardPartInfo)sender!).ConfigureAwait(true);
        }

        private async Task EditPart(UcStandardPartInfo card)
        {
            if (editing)
            {
                return;
            }

            editing = true;
            foreach (UcStandardPartInfo child in mainPanel.Children.Cast<UcStandardPartInfo>())
            {
                child.Classes.Set("selected", ReferenceEquals(child, card));
            }

            CurrentCanvas!.SetStatusBarMessage(CurrentCanvas.GetStatusBarMessage("SHAPELIBRARY"), CurrentCanvas.GetStatusBarMessage("INPUT_THE_DIMENSION"));
            AddStandardPart? editor = null;
            bool submitted = false;
            try
            {
                editor = new AddStandardPart(card.FilePath) { ShowMessage = PresentMessage };
                await PresentEditor(editor).ConfigureAwait(true);
                if (editor.AddedPartPath is { } path && this.IsAttachedToVisualTree())
                {
                    await AddPart(path).ConfigureAwait(true);
                    submitted = true;
                }
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
            }
            finally
            {
                editing = false;
                editor?.Dispose();
                CurrentCanvas?.SetStatusBarMessage(CurrentCanvas.GetStatusBarMessage("SHAPELIBRARY"), CurrentCanvas.GetStatusBarMessage("SELECT_SHAPE"));
            }
            if (submitted && this.IsAttachedToVisualTree())
            {
                Finished?.Invoke();
            }
        }

        private async Task AddPart(string path)
        {
            try
            {
                CAMShapeTool shape = ReadPartShape(path);
                if (shape.CAMShapeParam.ClosedShapeOuterLayer == null)
                {
                    return;
                }
                CAMShapeTool? offset = null;
                if (mode == StandardPartWindowMode.CAM)
                {
                    double offsetBy = Configuration.GetConfiguration().CuttingOffset / 2.0;
                    offset = shape.Offset(offsetBy, isInsideOffset: false, cloneShapes: true);
                    if (offset == null)
                    {
                        await PresentMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"),
                            CommonFunction.GetUIMessage("Offset_Failure_Warning"), MessageBoxButtons.Ok,
                            MessageBoxIcon.None).ConfigureAwait(true);
                        return;
                    }
                    offset.Data = path;
                }
                shape.IsSelected = false;
                SizeF size = shape.GetBoundingRectWOThreshold().Size;
                AddPartDataGrid part = new()
                {
                    DrawingShapes = [shape],
                    ShapeName = Path.GetFileNameWithoutExtension(path),
                    FilePath = path,
                    Quantity = 1,
                    Height = size.Height.Round(3),
                    Width = size.Width.Round(3),
                    DrawingFillColor = ShapeHelper.CreateRandomColor(),
                    Notes = new ExtraInfo()
                };
                shape.DrawingFillColor = part.DrawingFillColor;
                if (offset != null)
                {
                    offset.DrawingFillColor = shape.DrawingFillColor;
                    part.OffsetDrawingShapes.Add(offset);
                }
                addedParts.Add(part);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private static CAMShapeTool ReadPartShape(string path)
        {
            List<IDrawObject> list = StaticCanvas.OpenFile(path);
            _ = list.RemoveAll(otherDrawObject => otherDrawObject.ObjectType is CommonEnums.EShape.MText or CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension);
            for (int num = 0; num < list.Count; num++)
            {
                IDrawObject drawObject = list[num];
                if (drawObject.ObjectType == CommonEnums.EShape.Rectangle)
                {
                    list[num] = drawObject.GetPolyLine();
                }
            }
            list = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list, convertFullEllipses: false);
            return new CAMShapeTool(list);
        }

        public void DisposeResources()
        {
            foreach (UcStandardPartInfo card in mainPanel.Children.Cast<UcStandardPartInfo>())
            {
                card.Tapped -= CardTapped;
                card.KeyDown -= CardKeyDown;
                card.DisposeResources();
            }
            mainPanel.Children.Clear();
            addedParts.Clear();
            CurrentCanvas = null;
        }
    }
}
