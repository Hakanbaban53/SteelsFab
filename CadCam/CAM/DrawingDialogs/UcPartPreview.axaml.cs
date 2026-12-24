using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.CAM.DrawingDialogs
{
    internal partial class UcPartPreview : UserControl
    {
        public delegate void PartDeletionHandler(IPartInfo part);
        internal Action<EditPartQuantityForm>? PresentEmbeddedEditPart { get; set; }

        private readonly IPartInfo? partInfo;
        public IPartInfo PartInfo => partInfo ?? throw new UnreachableException("PartInfo has no value.");
        public bool ShowEditButton { get => btnEdit.IsVisible; set => btnEdit.IsVisible = value && partInfo is SinglePartInfo; }
        public bool ShowDeleteButton { get => btnDelete.IsVisible; set => btnDelete.IsVisible = value && partInfo is not SinglePartInfo; }
        internal bool FillPart { get; set; }

        public event PartDeletionHandler? DeletePart;

        public UcPartPreview()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucpartpreview");
            tbNoDataMessage.Text = LocalizedText.Get("Wpf.ucdesktopfolderbrowser.NoDataFound");
            Loaded += (_, _) =>
            {
                if (partInfo is INotifyPropertyChanged observed)
                {
                    observed.PropertyChanged += PartInfoChanged;
                }

                UpdatePartPreview();
            };
            Unloaded += (_, _) =>
            {
                if (partInfo is INotifyPropertyChanged observed)
                {
                    observed.PropertyChanged -= PartInfoChanged;
                }

                SetBitmap(null);
            };
            ActualThemeVariantChanged += (_, _) => UpdatePartPreview();
        }

        public UcPartPreview(IPartInfo part, double imageHeight, double imageWidth, bool showTitle, bool showSize, bool showQuantity)
            : this()
        {
            partInfo = part;
            DataContext = part;
            imgPreview.Width = imageWidth;
            imgPreview.Height = imageHeight;
            tbPartTitle.IsVisible = showTitle;
            tbPartSize.IsVisible = showSize;
            partQuantity.IsVisible = showQuantity;
            partQuantity.Opacity = part is SinglePartInfo ? 1 : 0;
            gridPartDetails.IsVisible = showTitle || showSize || showQuantity;
            ShowEditButton = true;
            ShowDeleteButton = true;
        }

        public void UpdatePartPreview()
        {
            if (!IsLoaded)
            {
                return;
            }

            List<IDrawObject>? shapes = (partInfo as BasePartInfo)?.PreviewParts;
            if (shapes is not { Count: > 0 } && partInfo?.Part is { } part)
            {
                shapes = [part];
            }

            SetBitmap(shapes is { Count: > 0 }
                ? CanvasObjectDrawing.RenderPreview(shapes, (int)imgPreview.Width, (int)imgPreview.Height, screen: true, fillCamParts: FillPart)
                : null);
            tbNoDataMessage.IsVisible = imgPreview.Source == null;
            tbPartSize.Text = Shared.Converters.PartSizeToString.Format(partInfo?.Part, brackets: false);
            imgPreview.Opacity = partInfo?.Exclude == true || partInfo?.RemainingParts == 0 ? 0.45 : 1;
        }

        private void SetBitmap(Bitmap? bitmap)
        {
            Bitmap? previous = imgPreview.Source as Bitmap;
            imgPreview.Source = bitmap;
            previous?.Dispose();
        }

        private void PartInfoChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName is nameof(IPartInfo.Exclude) or nameof(IPartInfo.RemainingParts)
                or nameof(IPartInfo.Part) or nameof(BasePartInfo.PreviewParts))
            {
                Dispatcher.UIThread.Invoke(UpdatePartPreview);
            }
        }

        private async void OnEditClick(object sender, RoutedEventArgs e)
        {
            if (partInfo is not SinglePartInfo part)
            {
                return;
            }

            if (TopLevel.GetTopLevel(this) is Window owner)
            {
                FrmEditPartQuantityDialog dialog = new(part);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
            }
            else
            {
                PresentEmbeddedEditPart?.Invoke(new EditPartQuantityForm(part));
            }
        }

        private void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            DeletePart?.Invoke(PartInfo);
        }
    }
}
