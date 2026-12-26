using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.Parts;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcPartInfo : UserControl
    {
        private INotifyPropertyChanged? observedPart;
        private IPartInfo? GenericPartInfo => DataContext as IPartInfo;

        public event Action<IPartInfo>? PartSelected;
        public event Action<IPartInfo>? PartDeleted;
        public event Action<FrmEditPartQuantityDialog>? EditPartRequested;
        public event Action<EditPartQuantityForm>? EmbeddedEditPartRequested;

        public UcPartInfo()
        {
            InitializeComponent();
            DataContextChanged += (_, _) =>
            {
                if (IsLoaded)
                {
                    ShowPart();
                }
            };
            Unloaded += (_, _) =>
            {
                ObservePart(null);
                SetPreview(null, false);
            };
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            ShowPart();
        }

        private void UserControl_MouseLeftButtonDown(object sender, PointerPressedEventArgs e)
        {
            if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && GenericPartInfo is { } part)
            {
                PartSelected?.Invoke(part);
            }
        }

        private void OnPlaceClick(object sender, RoutedEventArgs e)
        {
            if (GenericPartInfo is { } part)
            {
                PartSelected?.Invoke(part);
            }
        }

        private void ShowPart()
        {
            ObservePart(GenericPartInfo as INotifyPropertyChanged);
            UpdateCardButtons();
            RefreshPreview();
        }

        private void ObservePart(INotifyPropertyChanged? part)
        {
            if (observedPart != null)
            {
                observedPart.PropertyChanged -= OnPartChanged;
            }

            observedPart = part;
            if (observedPart != null)
            {
                observedPart.PropertyChanged += OnPartChanged;
            }
        }

        private void OnPartChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (!Dispatcher.UIThread.CheckAccess())
            {
                Dispatcher.UIThread.Post(() => OnPartChanged(sender, e));
                return;
            }
            if (!IsLoaded || !ReferenceEquals(sender, GenericPartInfo))
            {
                return;
            }

            if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName is nameof(IPartInfo.Exclude) or nameof(IPartInfo.RemainingParts))
            {
                UpdateCardButtons();
            }

            if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName is nameof(IPartInfo.Part) or nameof(BasePartInfo.PreviewParts))
            {
                RefreshPreview();
            }
        }

        private void UpdateCardButtons()
        {
            IPartInfo? part = GenericPartInfo;
            bool single = part is SinglePartInfo;
            btnEdit.IsVisible = single;
            btnDelete.IsVisible = !single;
            PartQuantities.Opacity = single ? 1 : 0;
            btnPlace.Classes.Set("excluded", part?.Exclude == true);
            btnPlace.IsEnabled = part != null && !part.Exclude && (!single || part.RemainingParts > 0);
        }

        internal void RefreshPreview()
        {
            if (PartSizeCaption != null)
            {
                PartSizeCaption.Text = Shared.Converters.PartSizeToString.Format(GenericPartInfo?.Part, brackets: true);
            }

            List<IDrawObject>? shapes = (GenericPartInfo as BasePartInfo)?.PreviewParts;
            if (shapes == null && GenericPartInfo?.Part is { } part)
            {
                shapes = [part];
            }

            RenderTargetBitmap? bitmap = shapes is { Count: > 0 }
                ? CanvasObjectDrawing.RenderPreview(shapes, (int)imgPreviewCanvas.Width, (int)imgPreviewCanvas.Height, screen: true)
                : null;
            SetPreview(bitmap, shapes is not { Count: > 0 });
        }

        private void SetPreview(Bitmap? bitmap, bool showNoData)
        {
            Bitmap? previous = imgPreviewCanvas.Source as Bitmap;
            imgPreviewCanvas.Source = bitmap;
            previous?.Dispose();
            tbNoDataMessage.IsVisible = showNoData;
        }

        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            if (GenericPartInfo is not { } part)
            {
                return;
            }

            if (TopLevel.GetTopLevel(this) is Window && EditPartRequested != null)
            {
                // Open the modal window after the embedded button finishes the pointer gesture.
                Dispatcher.UIThread.Post(() => EditPart(part));
            }
            else if (EmbeddedEditPartRequested != null)
            {
                Dispatcher.UIThread.Post(() => EmbeddedEditPartRequested(new EditPartQuantityForm(part)));
            }
        }

        private void EditPart(IPartInfo part)
        {
            FrmEditPartQuantityDialog frmEditPartQuantityDialog = new(part);
            (EditPartRequested ?? throw new UnreachableException("EditPartRequested has no value."))(frmEditPartQuantityDialog);
            if (!frmEditPartQuantityDialog.IsCancel)
            {
                part.TotalParts = frmEditPartQuantityDialog.PartInfo.TotalParts;
                if (part is SinglePartInfo)
                {
                    part.Exclude = frmEditPartQuantityDialog.PartInfo.Exclude;
                }
            }
        }

        private void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            imgPreviewCanvas.Opacity = 0;
            if (GenericPartInfo is { } part)
            {
                PartDeleted?.Invoke(part);
            }
        }
    }
}
