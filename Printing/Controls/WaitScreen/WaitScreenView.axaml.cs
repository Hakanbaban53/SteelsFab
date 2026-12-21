using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using SteelsCAM.Localization;

namespace SteelsCAM.Printing.Controls.WaitScreen
{
    /// <summary>Displays the busy overlay while a printing operation runs.</summary>
    public partial class WaitScreenView : UserControl
    {
        private readonly DispatcherTimer _animationTimer;

        /// <summary>Initializes the busy overlay.</summary>
        public WaitScreenView()
        {
            InitializeComponent();
            MessageLabel.Content = LocalizedText.Get("PrintPreview.Loading");
            _animationTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(75) };
            _animationTimer.Tick += HandleAnimationTick;
        }

        private void HandleAnimationTick(object? sender, EventArgs e)
        {
            if (Spinner.RenderTransform is RotateTransform rotate)
            {
                rotate.Angle = (rotate.Angle + 36.0) % 360.0;
            }
        }

        private void HandleLoaded(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < Spinner.Children.Count; i++)
            {
                double angle = Math.PI + (i * Math.PI / 5.0);
                Canvas.SetLeft(Spinner.Children[i], 20.0 + (Math.Sin(angle) * 20.0));
                Canvas.SetTop(Spinner.Children[i], 20.0 + (Math.Cos(angle) * 20.0));
            }
            UpdateAnimation();
        }

        private void HandleUnloaded(object sender, RoutedEventArgs e)
        {
            _animationTimer.Stop();
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            ArgumentNullException.ThrowIfNull(change);
            base.OnPropertyChanged(change);
            if (change.Property == IsVisibleProperty)
            {
                UpdateAnimation();
            }
        }

        private void UpdateAnimation()
        {
            if (!IsLoaded || !IsEffectivelyVisible)
            {
                _animationTimer?.Stop();
            }
            else
            {
                _animationTimer?.Start();
            }
        }
    }
}
