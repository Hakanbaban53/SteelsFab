using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Controls;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using SteelsFab.Data;
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAM.Sheets;
using SizeF = SteelsFab.CadCam.Shared.Graphics.Geometry.SizeF;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcSheetInfo : UserControl
    {
        private SizeF sizeF;
        private readonly CamCanvas? camCanvas;
        private int lastRepeatCount = 1;
        private StockSheetInfo? stockSheetInfo;

        private string? sheetName;
        public new string Name { get => sheetName ?? throw new UnreachableException("Name has no value."); set => sheetName = value; }

        public bool IsSelected
        {
            get => cardFrame.Classes.Contains("selected");
            set => cardFrame.Classes.Set("selected", value);
        }

        public event Action<UcSheetInfo, KeyModifiers>? SheetSelected;
        public event Action<UcSheetInfo>? SheetRepeatCountChanged;
        public event Action<Control>? ActionsRequested;
        public event Action? DeleteRequested;
        public event Action<UcSheetInfo>? SheetDragEnter;
        public event Action<UcSheetInfo>? SheetDragDrop;

        public int SheetRepeatCount
        {
            get => lastRepeatCount;
            set => copies.Value = value;
        }

        public SizeF SheetSize
        {
            get => sizeF;
            set
            {
                sizeF = new SizeF(value.Width.Round(2), value.Height.Round(2));
                txtSheetWidth.Text = sizeF.Width.ToString(CultureInfo.CurrentCulture);
                txtSheetHeight.Text = sizeF.Height.ToString(CultureInfo.CurrentCulture);
                ShowSizeCaption();
            }
        }

        public UcSheetInfo()
        {
            InitializeComponent();
            copies.PropertyChanged += (_, change) =>
            {
                if (change.Property == CountStepper.ValueProperty)
                {
                    OnCopiesChanged();
                }
            };
            txtSheetWidth.AddHandler(TextInputEvent, SheetDimension_TextInput, RoutingStrategies.Tunnel);
            txtSheetHeight.AddHandler(TextInputEvent, SheetDimension_TextInput, RoutingStrategies.Tunnel);
            Loaded += (_, _) => SetStaticSheetImage();
            Unloaded += (_, _) => SetPreviewBitmap(null);
        }

        public UcSheetInfo(string name, ref CamCanvas otherCamCanvas) : this()
        {
            camCanvas = otherCamCanvas;
            Name = name;
            LoadSheetFile(name);
        }

        /// <summary>Names the card after its place in the list.</summary>
        public void ShowTitle(string title)
        {
            sheetTitle.Text = title;
            ShowSizeCaption();
        }

        /// <summary>Shows how many parts are on the sheet and how much of it they take.</summary>
        public void ShowContents(IReadOnlyCollection<CAMShapeTool> parts)
        {
            CultureInfo culture = CultureInfo.CurrentUICulture;
            double area = SheetSize.Width * SheetSize.Height;
            partCount.Text = parts.Count.ToString(culture);
            utilization.Text = (area > 0 ? parts.Sum(part => part.GetNetArea()) / area : 0).ToString("P0", culture);
        }

        private void ShowSizeCaption()
        {
            _ = this.TryFindResource("CamPanelUnit", out object? unit);
            _ = this.TryFindResource("CamSheetCopies", out object? copiesLabel);
            sheetSizeCaption.Text = string.Create(CultureInfo.CurrentUICulture.NumberFormat, $"{sizeF.Width} × {sizeF.Height} {unit}")
                + (lastRepeatCount == 1 ? string.Empty : $" · {copiesLabel} {lastRepeatCount}");
        }

        public void SetDynamicSheetImage()
        {
            SetStaticSheetImage();
        }

        public void SetStaticSheetImage()
        {
            if (!IsLoaded)
            {
                return;
            }

            try
            {
                if (camCanvas != null && string.Equals(camCanvas.CurrentSheetName, sheetName, StringComparison.Ordinal))
                {
                    SheetInfo sheet = SheetHelper.GetSheetForPreview(camCanvas, SheetSize);
                    Configuration settings = camCanvas.ConfigurationSettings;
                    ShowSheetPreview(sheet, settings, settings.SheetPosition == CommonEnums.SheetPosition.Type2);
                }
                else if (!string.IsNullOrEmpty(sheetName) && SheetHelper.LoadSheet(sheetName, out SheetInfo? sheet))
                {
                    ShowSheetPreview(sheet, Configuration.GetConfiguration());
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                SetPreviewBitmap(null);
            }
        }

        private void ShowSheetPreview(SheetInfo sheet, Configuration settings, bool rotated = false)
        {
            double scale = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            Size previewSize = new(previewCanvas.Width, previewCanvas.Height);
            ShowContents([.. (sheet.ActiveLayer?.Objects ?? []).OfType<CAMShapeTool>()]);
            SetPreviewBitmap(CanvasObjectDrawing.RenderSheetPreview(sheet, previewSize, new Vector(96 * scale, 96 * scale), settings, rotated));
        }

        private void SetPreviewBitmap(Bitmap? bitmap)
        {
            Bitmap? previous = imgPreviewCanvas.Source as Bitmap;
            imgPreviewCanvas.Source = bitmap;
            previous?.Dispose();
            tbNoDataMessage.IsVisible = bitmap == null;
        }

        public void UpdateSheetSize(System.Drawing.SizeF sizeF)
        {
            SheetSize = new SizeF(sizeF.Width, sizeF.Height);
        }

        // A tap rather than a press, so that scrolling the list does not switch the sheet.
        private void OnCardTapped(object sender, TappedEventArgs e)
        {
            if (e.Source is Visual source && (source.FindAncestorOfType<TextBox>(includeSelf: true) != null
                || source.FindAncestorOfType<Button>(includeSelf: true) != null))
            {
                return;
            }

            _ = pnlCanvas.Focus(NavigationMethod.Pointer);
            SheetSelected?.Invoke(this, e.KeyModifiers);
            e.Handled = true;
        }

        private void OnActionsClick(object sender, RoutedEventArgs e)
        {
            ActionsRequested?.Invoke(btnSheetActions);
        }

        private void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            DeleteRequested?.Invoke();
        }

        private void OnPnlCanvasKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key is Key.Enter or Key.Space)
            {
                SheetSelected?.Invoke(this, e.KeyModifiers);
                e.Handled = true;
            }
        }

        private void OnSheetDragEnter(object sender, DragEventArgs e)
        {
            if (camCanvas?.CrossSheetDragInProgress == true && e.DataTransfer.Contains(CrossSheetCommands.DragFormat))
            {
                SheetDragEnter?.Invoke(this);
                Sheet_DragOver(sender, e);
            }
        }

        private void Sheet_DragOver(object sender, DragEventArgs e)
        {
            if (camCanvas?.CrossSheetDragInProgress == true && e.DataTransfer.Contains(CrossSheetCommands.DragFormat))
            {
                e.DragEffects = DragDropEffects.Link;
                e.Handled = true;
            }
        }

        private void OnSheetDrop(object sender, DragEventArgs e)
        {
            if (camCanvas?.CrossSheetDragInProgress == true && e.DataTransfer.Contains(CrossSheetCommands.DragFormat))
            {
                SheetDragDrop?.Invoke(this);
                Sheet_DragOver(sender, e);
            }
        }

        private void SheetDimension_GotFocus(object sender, RoutedEventArgs e)
        {
            ((TextBox)sender).SelectAll();
        }

        private void SheetDimension_TextInput(object? sender, TextInputEventArgs e)
        {
            if (sender is not TextBox field)
            {
                return;
            }

            string text = field.Text ?? string.Empty;
            int start = Math.Min(field.SelectionStart, field.SelectionEnd);
            int length = Math.Abs(field.SelectionStart - field.SelectionEnd);
            string proposed = text.Remove(start, length).Insert(length == 0 ? field.CaretIndex : start, e.Text ?? string.Empty);
            if (proposed.Length == 1 && !char.IsNumber(proposed[0]))
            {
                proposed += "0";
            }

            e.Handled = proposed.StartsWith('-', StringComparison.Ordinal) || !double.TryParse(proposed, out _);
        }

        private void OnCopiesChanged()
        {
            int repeatCount = copies.Value;
            if (repeatCount == lastRepeatCount)
            {
                return;
            }

            if (stockSheetInfo is { } stock && repeatCount - lastRepeatCount > stock.Quantity)
            {
                // Let the field finish its current edit before restoring the displayed value.
                Dispatcher.UIThread.Post(() =>
                {
                    copies.Value = lastRepeatCount;
                    _ = Common.ShowMessage(string.Format(CultureInfo.CurrentCulture, Localization.LocalizedText.GetRequired("Cam.AvailableStockQuantity"), stock.Quantity));
                });
                return;
            }

            lastRepeatCount = repeatCount;
            SheetRepeatCountChanged?.Invoke(this);
            ShowSizeCaption();
            UpdateToolTip();
        }

        private void LoadSheetFile(string path)
        {
            if (SheetHelper.LoadSheet(path, out SheetInfo? sheetInfo))
            {
                System.Drawing.SizeF sheetSize = sheetInfo.SheetSize;
                int replicationCount = sheetInfo.ReplicationCount;
                SheetSize = new SizeF(sheetSize.Width, sheetSize.Height);
                copies.Value = replicationCount;
                stockSheetInfo = StockHelper.FindStockSheetInfo(sheetInfo.StockSheetId);
                if (stockSheetInfo is StockUsedSheetInfo)
                {
                    ToolTip.SetTip(this, Localization.LocalizedText.Get("Cam.UsedStockSheet"));
                }
                else if (stockSheetInfo != null)
                {
                    ToolTip.SetTip(this, Localization.LocalizedText.Get("Cam.StockSheet"));
                }
                else
                {
                    stockSheetInfo = null;
                }
                UpdateToolTip();
            }
        }

        private void OnSheetWidthLostFocus(object sender, RoutedEventArgs e)
        {
            CommitSheetSize();
        }

        private void OnSheetHeightLostFocus(object sender, RoutedEventArgs e)
        {
            CommitSheetSize();
        }

        private void CommitSheetSize()
        {
            if (!double.TryParse(txtSheetWidth.Text, out double width) || !(width > 0.0) || double.IsInfinity(width) ||
                !double.TryParse(txtSheetHeight.Text, out double height) || !(height > 0.0) || double.IsInfinity(height))
            {
                SheetSize = sizeF;
                return;
            }
            double num = width.RoundToThreePrecision();
            double sheetHeight = height.RoundToThreePrecision();
            if (!IsSizeChanged(num, sheetHeight))
            {
                return;
            }
            SheetSize = new SizeF(num, sheetHeight);
            _ = new SheetInfo();
            if (SheetHelper.LoadSheet(sheetName, out SheetInfo? sheetInfo))
            {
                sheetInfo.SheetSize = new System.Drawing.SizeF((float)SheetSize.Width, (float)SheetSize.Height);
                _ = SheetHelper.SaveSheet(sheetInfo);
                if (camCanvas?.SelectedPanel == this)
                {
                    camCanvas.ConfigurationSettings.SheetHeight = sheetHeight;
                    camCanvas.ConfigurationSettings.SheetWidth = num;
                    camCanvas.ConfigurationSettings.PipeDiameter = (sheetHeight / Math.PI).RoundToThreePrecision();
                    Configuration.Save(camCanvas.ConfigurationSettings);
                    Configuration.ReadAndUpdateLastJobConfig();
                    camCanvas.UpdateConfiguration();
                    ManualNesting.SetSheetRectange(camCanvas);
                }
                SetStaticSheetImage();
            }
        }

        private bool IsSizeChanged(double num, double sheetHeight)
        {
            return !SheetSize.Width.EqualsInPrecision4(num) || !SheetSize.Height.EqualsInPrecision4(sheetHeight);
        }

        private void UpdateToolTip()
        {
            ToolTip.SetTip(this, "[ " + SheetSize.Width + " X " + SheetSize.Height + " ] X " + SheetRepeatCount);
        }

        public void UpdateSheetSize(double width, double height, bool updateText = true)
        {
            sizeF = new SizeF(width.Round(2), height.Round(2));
            if (updateText)
            {
                txtSheetWidth.Text = sizeF.Width.ToString(CultureInfo.CurrentCulture);
                txtSheetHeight.Text = sizeF.Height.ToString(CultureInfo.CurrentCulture);
            }

            ShowSizeCaption();
        }

    }
}
