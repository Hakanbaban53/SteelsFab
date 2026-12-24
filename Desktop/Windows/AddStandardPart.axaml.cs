using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.TextInput;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SteelsCAM.Localization;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.Data;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.Desktop
{
    internal partial class AddStandardPart : UserControl, IDisposable
    {
        internal string Title => (string)Resources["AddStandardPart"];
        internal string AddedPartPath { get; private set; }
        internal event Action Finished;
        internal Func<string, string, MessageBoxButtons, MessageBoxIcon, Task> ShowMessage { get; set; }

        private readonly string string_0;
        private StandardPartLibHelper.PartLibShape SelectedPart { get; }
        private List<IDrawObject> previewShapes;
        private Bitmap preview;
        private Bitmap diagram;

        public AddStandardPart()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "addstandardpart");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            Resources["NoDataFound"] = LocalizedText.Get("Wpf.ucdesktopfolderbrowser.NoDataFound");
            ActualThemeVariantChanged += (_, _) => RefreshPreview();
        }

        public AddStandardPart(string file) : this()
        {
            string_0 = file;
            SelectedPart = StandardPartLibHelper.DeserializePart(file);
            string directory = ApplicationPaths.StandardPartImagesDirectory;
            if (!Directory.Exists(directory))
            {
                return;
            }

            string path = Directory.EnumerateFiles(directory).FirstOrDefault(candidate =>
                string.Equals(Path.GetFileNameWithoutExtension(candidate), Path.GetFileNameWithoutExtension(file),
                    StringComparison.OrdinalIgnoreCase));
            ShowDiagram(path);
        }

        private void CreateDimensionFields()
        {
            for (int i = 0; i < SelectedPart.Inputs.Count; i++)
            {
                StandardPartLibHelper.PartLibShapeInput input = SelectedPart.Inputs[i];
                TextBox field = new() { Text = input.InputValue, Tag = input };
                if (Classes.Contains("touch"))
                {
                    TextInputOptions.SetContentType(field, TextInputContentType.Number);
                }

                field.Classes.Add("application-dialog");
                field.Classes.Add("dimension-field");
                field.TextChanged += ShapeInputChanged;
                field.AddHandler(TextInputEvent, RejectNonNumericText, RoutingStrategies.Tunnel);
                field.LostFocus += FillEmptyWithZero;
                string key = input.InputName.ToLowerInvariant();
                string caption = Resources.TryGetResource(key, ActualThemeVariant, out object resource)
                    ? (string)resource : input.InputName.ToUpperInvariant();
                Label label = new()
                {
                    Content = new TextBlock { Text = caption, TextWrapping = TextWrapping.Wrap },
                    Target = field,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 6),
                    Padding = new Thickness(0)
                };
                AutomationProperties.SetName(field, caption);
                pnlProperty.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                Grid.SetRow(label, i);
                Grid.SetRow(field, i);
                Grid.SetColumn(field, 2);
                pnlProperty.Children.Add(label);
                pnlProperty.Children.Add(field);
            }
        }

        private void ShowDiagram(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            diagram = new Bitmap(path);
            imgShape.Source = diagram;
            DiagramFrame.IsVisible = true;
        }

        private void RejectNonNumericText(object? sender, TextInputEventArgs e)
        {
            e.Handled = e.Text?.Any(character => character != '.' && !char.IsNumber(character)) == true;
        }

        private void FillEmptyWithZero(object? sender, RoutedEventArgs e)
        {
            if (sender is TextBox field && string.IsNullOrEmpty(field.Text))
            {
                field.Text = "0";
            }
        }

        private void ShapeInputChanged(object? sender, TextChangedEventArgs e)
        {
            TextBox field = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(field.Text))
            {
                return;
            }

            StandardPartLibHelper.PartLibShapeInput input = (StandardPartLibHelper.PartLibShapeInput)field.Tag;
            input.InputValue = field.Text;
            ShowPreviewShapes(StandardPartLibHelper.GetCamShapeOfPartLibShape(SelectedPart));
        }

        private void ShowPreviewShapes(List<IDrawObject> shapes)
        {
            CAMShapeTool? part = CAMShapeTool.CreateCAMShape(shapes);
            previewShapes = part == null ? shapes : [part];
            RefreshPreview();
        }

        private void StandardPartSizeChanged(object? sender, SizeChangedEventArgs e)
        {
            bool touch = Classes.Contains("touch");
            bool shortTouch = touch && e.NewSize.Height < 400;
            bool compact = e.NewSize.Width < (shortTouch ? 470 : 650);
            Classes.Set("short", shortTouch);
            Classes.Set("compact", compact);
            PartLayout.ColumnDefinitions[1].Width = new GridLength(compact ? 0 : 16);
            PartLayout.ColumnDefinitions[2].Width = new GridLength(compact ? 0 : touch ? 250 : 292);
            PartLayout.RowDefinitions[0].Height = compact
                ? new GridLength(Math.Clamp(e.NewSize.Height * 0.28, shortTouch ? 62 : 92, 190))
                : GridLength.Star;
            PartLayout.RowDefinitions[1].Height = compact ? GridLength.Star : new GridLength(0);
            Grid.SetRow(DimensionsCard, compact ? 1 : 0);
            Grid.SetColumn(DimensionsCard, compact ? 0 : 2);
            DimensionsCard.Margin = compact ? new Thickness(0, 8, 0, 0) : default;
        }

        private void PreviewViewport_SizeChanged(object? sender, SizeChangedEventArgs e)
        {
            RefreshPreview();
        }

        private void RefreshPreview()
        {
            if (previewShapes == null || PreviewViewport.Bounds.Width < 1 || PreviewViewport.Bounds.Height < 1)
            {
                return;
            }

            if (previewShapes.Count == 1 && previewShapes[0] is CAMShapeTool part &&
                this.TryFindResource("ThemeAccentFill", out object fill) && fill is ISolidColorBrush brush)
            {
                part.DrawingFillColor = brush.Color.ToString();
            }

            double scaling = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            RenderTargetBitmap image = CanvasObjectDrawing.RenderPreview(previewShapes, (int)(PreviewViewport.Bounds.Width * scaling),
                (int)(PreviewViewport.Bounds.Height * scaling), screen: true);
            imgPart.Source = image;
            preview?.Dispose();
            preview = image;
            NoDataMessage.IsVisible = image == null;
        }

        internal void DisposeResources()
        {
            imgPart.Source = null;
            imgShape.Source = null;
            preview?.Dispose();
            diagram?.Dispose();
            preview = null;
            diagram = null;
        }

        private async void AddButton_Click(object? sender, RoutedEventArgs e)
        {
            if (SelectedPart == null || AddedPartPath != null)
            {
                return;
            }

            List<IDrawObject> shapes = StandardPartLibHelper.GetCamShapeOfPartLibShape(SelectedPart);
            if (CAMShapeTool.CreateCAMShape(shapes) == null)
            {
                await ShowMessage(CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("INVALID_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
                return;
            }

            string path = ApplicationExtensions.GetUniqueTmpStandardPartFileName();
            _ = new CCAImportExport().Save(shapes, path);
            AddedPartPath = path;
            Finished?.Invoke();
        }

        private async void SetAsDefaultButton_Click(object? sender, RoutedEventArgs e)
        {
            if (SelectedPart == null)
            {
                return;
            }

            if (StandardPartLibHelper.SerializePart(SelectedPart, string_0))
            {
                await ShowMessage(CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS_SAVED"), CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS"), MessageBoxButtons.Ok, MessageBoxIcon.Information).ConfigureAwait(true);
            }
            else
            {
                await ShowMessage(CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS_SAVING_FAILED"), CommonFunction.GetUIMessage("STANDARD_PART_SETTINGS"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
            }
        }

        private void CancelButton_Click(object? sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void Editor_Loaded(object? sender, RoutedEventArgs e)
        {
            if (SelectedPart == null || pnlProperty.Children.Count != 0)
            {
                return;
            }

            CreateDimensionFields();
            ShowPreviewShapes(StandardPartLibHelper.GetCamShapeOfPartLibShape(SelectedPart));
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
