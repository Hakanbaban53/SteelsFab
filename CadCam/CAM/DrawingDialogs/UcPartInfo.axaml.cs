using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using SteelsFab.Localization;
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

            if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName is nameof(IPartInfo.Exclude) or nameof(IPartInfo.RemainingParts)
                    or nameof(IPartInfo.NestedParts) or nameof(IPartInfo.TotalParts))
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
            btnPlace.IsVisible = part is { Exclude: false } && (!single || part.RemainingParts > 0);
            bool done = single && part is { Exclude: false, RemainingParts: <= 0 };
            PartPlacementStatus.IsVisible = single;
            PartPlacementStatus.Classes.Set("done", done);
            PartPlacementStatus.Text = part switch
            {
                { Exclude: true } => LocalizedText.Get("Wpf.mainwindow.CamPartExcluded"),
                { } placed => (done ? "✓ " : string.Empty) + string.Format(CultureInfo.CurrentCulture,
                    LocalizedText.GetRequired("Cam.PlacedCount"), placed.NestedParts, placed.TotalParts),
                null => string.Empty
            };
        }

        internal void RefreshPreview()
        {
            if (PartSizeCaption != null)
            {
                _ = this.TryFindResource("CamPanelUnit", out object? unit);
                // Part is the kerf-compensated cutting contour; RealPart retains the drawing dimensions.
                IDrawObject? dimensionPart = (GenericPartInfo as SinglePartInfo)?.RealPart ?? GenericPartInfo?.Part;
                PartSizeCaption.Text = dimensionPart is CAMShapeTool { CAMShapeParam.ClosedShapeOuterLayer: not null } shape
                    && shape.GetBoundingRectWOThreshold() is var bounds
                    ? string.Create(CultureInfo.CurrentUICulture.NumberFormat, $"{Math.Round(bounds.Width, 2)} × {Math.Round(bounds.Height, 2)} {unit}")
                    : string.Empty;
            }

            List<IDrawObject> shapes = PreviewShapes(GenericPartInfo);
            SetPreview(RenderPart(GenericPartInfo, (int)imgPreviewCanvas.Width, (int)imgPreviewCanvas.Height), shapes.Count == 0);
        }

        /// <summary>Draws a part for a card or dialog, or returns null when it has no shapes.</summary>
        internal static RenderTargetBitmap? RenderPart(IPartInfo? part, int width, int height)
        {
            List<IDrawObject> shapes = PreviewShapes(part);
            return shapes.Count > 0 ? CanvasObjectDrawing.RenderPreview(shapes, width, height, screen: true) : null;
        }

        private static List<IDrawObject> PreviewShapes(IPartInfo? part)
        {
            return (part as BasePartInfo)?.PreviewParts ?? (part?.Part is { } shape ? [shape] : []);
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
