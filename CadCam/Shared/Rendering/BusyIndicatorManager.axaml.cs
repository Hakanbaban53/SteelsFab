using System;
using System.Diagnostics;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SteelsFab.Localization;

namespace SteelsFab.CadCam.Shared.Rendering
{
    internal sealed partial class BusyIndicatorManager : UserControl, IBusyIndicator
    {
        private readonly DispatcherTimer displayTimer = new();
        private readonly DispatcherTimer progressTimer = new() { Interval = TimeSpan.FromSeconds(1) };
        private readonly Stopwatch stopwatch = new();
        private readonly TranslateTransform cardOffset = new();
        private volatile bool isBusy;
        private int progress;
        private string title = string.Empty;
        private string message = string.Empty;
        private EventHandler? cancelHandler;
        private Point dragStart;
        private Vector originalOffset;

        public BusyIndicatorManager()
        {
            InitializeComponent();
            ProgressCard.RenderTransform = cardOffset;
            displayTimer.Tick += (_, _) =>
            {
                displayTimer.Stop();
                UpdateProgressDisplay();
                IsVisible = true;
            };
            progressTimer.Tick += (_, _) => UpdateProgressDisplay();
            RefreshText();
        }

        public TimeSpan DisplayAfter { get; set; } = TimeSpan.FromMilliseconds(100);

        public bool IsBusy
        {
            get => isBusy;
            set
            {
                if (Dispatcher.UIThread.CheckAccess())
                {
                    SetBusy(value);
                }
                else
                {
                    Dispatcher.UIThread.Post(() => SetBusy(value), DispatcherPriority.Send);
                }
            }
        }

        internal bool IsIndeterminate
        {
            get => OperationProgress.IsIndeterminate;
            set => OperationProgress.IsIndeterminate = value;
        }

        public bool ShowElapsedTime
        {
            get => ElapsedTime.IsVisible;
            set => ElapsedTime.IsVisible = value;
        }

        internal event EventHandler? BusyChanged;

        public event EventHandler OnCancel
        {
            add => Interlocked.Exchange(ref cancelHandler, value);
            remove
            {
                EventHandler? current = Volatile.Read(ref cancelHandler);
                if (current == value)
                {
                    _ = Interlocked.CompareExchange(ref cancelHandler, null, current);
                }
            }
        }

        public void SetTitle(string text)
        {
            Volatile.Write(ref title, text);
        }

        public void SetMessage(string text)
        {
            Volatile.Write(ref message, text);
        }

        public void SetProgress(int percentCompleted)
        {
            Volatile.Write(ref progress, percentCompleted);
        }

        public void Reset()
        {
            SetProgress(0);
        }

        public void Cancel()
        {
            Volatile.Read(ref cancelHandler)?.Invoke(this, EventArgs.Empty);
        }

        internal void RefreshText()
        {
            CancelOperation.Content = LocalizedText.Get("Wpf.mainwindow.Cancel");
            UpdateProgressDisplay();
        }

        private void SetBusy(bool value)
        {
            if (isBusy == value)
            {
                return;
            }

            isBusy = value;
            if (value)
            {
                stopwatch.Restart();
                if (DisplayAfter > TimeSpan.Zero)
                {
                    displayTimer.Interval = DisplayAfter;
                    displayTimer.Start();
                }
                else
                {
                    UpdateProgressDisplay();
                    IsVisible = true;
                }
                progressTimer.Start();
            }
            else
            {
                displayTimer.Stop();
                progressTimer.Stop();
                stopwatch.Reset();
                IsVisible = false;
                SetTitle(string.Empty);
                SetMessage(string.Empty);
                Reset();
            }
            BusyChanged?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateProgressDisplay()
        {
            string progressTitle = Volatile.Read(ref title);
            string details = Volatile.Read(ref message);
            int percentage = Volatile.Read(ref progress);
            ProgressTitle.Text = string.IsNullOrEmpty(progressTitle) ? LocalizedText.Get("Common.PleaseWait") : progressTitle;
            ProgressDetails.Text = details;
            ProgressDetails.IsVisible = !string.IsNullOrEmpty(details);
            OperationProgress.Value = percentage;
            ProgressPercent.Text = percentage == 0 ? string.Empty : $"{percentage / 100.0:0.00%}";
            ElapsedTime.Text = $"{LocalizedText.Get("Wpf.mainwindow.ElapsedTime")} :{stopwatch.Elapsed:hh\\:mm\\:ss}";
        }

        private void ProgressCard_PointerPressed(object sender, PointerPressedEventArgs e)
        {
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed ||
                (e.Source is Visual origin && origin.FindAncestorOfType<Button>(includeSelf: true) != null))
            {
                return;
            }

            dragStart = e.GetPosition(this);
            originalOffset = new Vector(cardOffset.X, cardOffset.Y);
            e.Pointer.Capture(ProgressCard);
            e.Handled = true;
        }

        private void ProgressCard_PointerMoved(object sender, PointerEventArgs e)
        {
            if (e.Pointer.Captured != ProgressCard)
            {
                return;
            }

            Vector offset = originalOffset + (e.GetPosition(this) - dragStart);
            cardOffset.X = offset.X;
            cardOffset.Y = offset.Y;
        }

        private void ProgressCard_PointerReleased(object sender, PointerReleasedEventArgs e)
        {
            if (e.Pointer.Captured == ProgressCard)
            {
                e.Pointer.Capture(null);
            }
        }

        private void CancelOperation_Click(object sender, RoutedEventArgs e)
        {
            Cancel();
        }
    }
}
