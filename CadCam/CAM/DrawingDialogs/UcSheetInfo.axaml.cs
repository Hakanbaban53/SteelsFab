using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using SteelsFab.CadCam.CAM.Sheets;
using SizeF = SteelsFab.CadCam.Shared.Graphics.Geometry.SizeF;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcSheetInfo : UserControl
    {
        private SizeF sizeF_0;
        private readonly CamCanvas? wpfcamCanvas_0;
        private int lastRepeatCount;
        private StockSheetInfo? stockSheetInfo_0;

        private string? sheetName;
        public new string Name { get => sheetName ?? throw new UnreachableException("Name has no value."); set => sheetName = value; }

        public bool IsSelected
        {
            get => cardFrame.Classes.Contains("selected");
            set => cardFrame.Classes.Set("selected", value);
        }

        public event Action<UcSheetInfo, KeyModifiers>? SheetSelected;
        public event Action<UcSheetInfo>? SheetRepeatCountChanged;
        public event Action<UcSheetInfo>? SheetDragEnter;
        public event Action<UcSheetInfo>? SheetDragDrop;

        public int SheetRepeatCount
        {
            get => lastRepeatCount;
            set => txtRepeatCount.Text = value.ToString(System.Globalization.CultureInfo.CurrentCulture);
        }

        public SizeF SheetSize
        {
            get => sizeF_0;
            set
            {
                sizeF_0 = new SizeF(value.Width.Round(2), value.Height.Round(2));
                txtSheetWidth.Text = sizeF_0.Width.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtSheetHeight.Text = sizeF_0.Height.ToString(System.Globalization.CultureInfo.CurrentCulture);
            }
        }

        public UcSheetInfo()
        {
            InitializeComponent();
            lastRepeatCount = Convert.ToInt32(txtRepeatCount.Text, System.Globalization.CultureInfo.CurrentCulture);
            txtRepeatCount.TextChanging += OnRepeatCountTextChanging;
            txtSheetWidth.AddHandler(TextInputEvent, SheetDimension_TextInput, RoutingStrategies.Tunnel);
            txtSheetHeight.AddHandler(TextInputEvent, SheetDimension_TextInput, RoutingStrategies.Tunnel);
            Loaded += (_, _) => SetStaticSheetImage();
            Unloaded += (_, _) => SetPreviewBitmap(null);
        }

        public UcSheetInfo(string string1, ref CamCanvas wpfcamCanvas1) : this()
        {
            wpfcamCanvas_0 = wpfcamCanvas1;
            Name = string1;
            Method2(string1);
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
                if (wpfcamCanvas_0 != null && string.Equals(wpfcamCanvas_0.CurrentSheetName, sheetName, StringComparison.Ordinal))
                {
                    SheetInfo sheet = SheetHelper.GetSheetForPreview(wpfcamCanvas_0, SheetSize);
                    Configuration settings = wpfcamCanvas_0.ConfigurationSettings;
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
            SetPreviewBitmap(CanvasObjectDrawing.RenderSheetPreview(sheet, previewSize, new Vector(96 * scale, 96 * scale), settings, rotated));
        }

        private void SetPreviewBitmap(Bitmap? bitmap)
        {
            Bitmap? previous = imgPreviewCanvas.Source as Bitmap;
            imgPreviewCanvas.Source = bitmap;
            previous?.Dispose();
            tbNoDataMessage.IsVisible = bitmap == null;
        }

        public void UpdateSheetSize(System.Drawing.SizeF sizeF1)
        {
            SheetSize = new SizeF(sizeF1.Width, sizeF1.Height);
        }

        private void OnPnlCanvasMouseLeftButtonDown(object sender, PointerPressedEventArgs e)
        {
            if (e.GetCurrentPoint(pnlCanvas).Properties.IsLeftButtonPressed)
            {
                _ = pnlCanvas.Focus(NavigationMethod.Pointer);
                SheetSelected?.Invoke(this, e.KeyModifiers);
                e.Handled = true;
            }
        }

        private void OnPnlCanvasKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key is Key.Enter or Key.Space)
            {
                SheetSelected?.Invoke(this, e.KeyModifiers);
                e.Handled = true;
            }
        }

        private void OnMethod0(object sender, DragEventArgs e)
        {
            if (wpfcamCanvas_0?.CrossSheetDragInProgress == true && e.DataTransfer.Contains(CrossSheetCommands.DragFormat))
            {
                SheetDragEnter?.Invoke(this);
                Sheet_DragOver(sender, e);
            }
        }

        private void Sheet_DragOver(object sender, DragEventArgs e)
        {
            if (wpfcamCanvas_0?.CrossSheetDragInProgress == true && e.DataTransfer.Contains(CrossSheetCommands.DragFormat))
            {
                e.DragEffects = DragDropEffects.Link;
                e.Handled = true;
            }
        }

        private void OnMethod1(object sender, DragEventArgs e)
        {
            if (wpfcamCanvas_0?.CrossSheetDragInProgress == true && e.DataTransfer.Contains(CrossSheetCommands.DragFormat))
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

        private void OnRepeatCountTextChanging(object? sender, TextChangingEventArgs e)
        {
            string? proposed = txtRepeatCount.Text;
            bool valid = int.TryParse(proposed, out int repeatCount) && repeatCount >= 0;
            bool exceedsStock = valid && stockSheetInfo_0 != null && repeatCount - lastRepeatCount > stockSheetInfo_0.Quantity;
            if (!valid || exceedsStock)
            {
                // Let TextBox finish its current edit before restoring the displayed value.
                Dispatcher.UIThread.Post(() =>
                {
                    if (txtRepeatCount.Text != proposed)
                    {
                        return;
                    }

                    txtRepeatCount.Text = lastRepeatCount.ToString(System.Globalization.CultureInfo.CurrentCulture);
                    if (exceedsStock)
                    {
                        _ = Common.ShowMessage(string.Format(System.Globalization.CultureInfo.CurrentCulture, Localization.LocalizedText.GetRequired("Cam.AvailableStockQuantity"), (stockSheetInfo_0 ?? throw new UnreachableException("stockSheetInfo_0 has no value.")).Quantity));
                    }
                });
                return;
            }
            if (repeatCount != lastRepeatCount)
            {
                lastRepeatCount = repeatCount;
                SheetRepeatCountChanged?.Invoke(this);
                Method5();
            }
        }

        private void Method2(string string_1)
        {
            if (SheetHelper.LoadSheet(string_1, out SheetInfo? sheetInfo_))
            {
                System.Drawing.SizeF sheetSize = sheetInfo_.SheetSize;
                int replicationCount = sheetInfo_.ReplicationCount;
                SheetSize = new SizeF(sheetSize.Width, sheetSize.Height);
                txtRepeatCount.Text = replicationCount.ToString(System.Globalization.CultureInfo.CurrentCulture);
                stockSheetInfo_0 = StockHelper.FindStockSheetInfo(sheetInfo_.StockSheetId);
                if (stockSheetInfo_0 is StockUsedSheetInfo)
                {
                    ToolTip.SetTip(this, Localization.LocalizedText.Get("Cam.UsedStockSheet"));
                }
                else if (stockSheetInfo_0 != null)
                {
                    ToolTip.SetTip(this, Localization.LocalizedText.Get("Cam.StockSheet"));
                }
                else
                {
                    stockSheetInfo_0 = null;
                }
                Method5();
            }
        }

        private void OnSheetWidthLostFocus(object sender, RoutedEventArgs e)
        {
            Method3();
        }

        private void OnSheetHeightLostFocus(object sender, RoutedEventArgs e)
        {
            Method3();
        }

        private void Method3()
        {
            if (!double.TryParse(txtSheetWidth.Text, out double width) || !(width > 0.0) || double.IsInfinity(width) ||
                !double.TryParse(txtSheetHeight.Text, out double height) || !(height > 0.0) || double.IsInfinity(height))
            {
                SheetSize = sizeF_0;
                return;
            }
            double num = width.RoundToThreePrecision();
            double sheetHeight = height.RoundToThreePrecision();
            if (!Method4(num, sheetHeight))
            {
                return;
            }
            SheetSize = new SizeF(num, sheetHeight);
            _ = new SheetInfo();
            if (SheetHelper.LoadSheet(sheetName, out SheetInfo? sheetInfo_))
            {
                sheetInfo_.SheetSize = new System.Drawing.SizeF((float)SheetSize.Width, (float)SheetSize.Height);
                _ = SheetHelper.SaveSheet(sheetInfo_);
                if (wpfcamCanvas_0?.SelectedPanel == this)
                {
                    wpfcamCanvas_0.ConfigurationSettings.SheetHeight = sheetHeight;
                    wpfcamCanvas_0.ConfigurationSettings.SheetWidth = num;
                    wpfcamCanvas_0.ConfigurationSettings.PipeDiameter = (sheetHeight / Math.PI).RoundToThreePrecision();
                    Configuration.Save(wpfcamCanvas_0.ConfigurationSettings);
                    Configuration.ReadAndUpdateLastJobConfig();
                    wpfcamCanvas_0.UpdateConfiguration();
                    ManualNesting.SetSheetRectange(wpfcamCanvas_0);
                }
                SetStaticSheetImage();
            }
        }

        private bool Method4(double double_0, double double_1)
        {
            return !SheetSize.Width.EqualsInPrecision4(double_0) || !SheetSize.Height.EqualsInPrecision4(double_1);
        }

        private void Method5()
        {
            ToolTip.SetTip(this, "[ " + SheetSize.Width + " X " + SheetSize.Height + " ] X " + SheetRepeatCount);
        }

        public void UpdateSheetSize(double double0, double double1, bool bool1 = true)
        {
            sizeF_0 = new SizeF(double0.Round(2), double1.Round(2));
            if (bool1)
            {
                txtSheetWidth.Text = sizeF_0.Width.ToString(System.Globalization.CultureInfo.CurrentCulture);
                txtSheetHeight.Text = sizeF_0.Height.ToString(System.Globalization.CultureInfo.CurrentCulture);
            }
        }

    }
}
