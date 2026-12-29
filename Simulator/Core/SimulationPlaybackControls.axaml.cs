using Avalonia;
using Avalonia.Controls;

namespace SteelsFab.Simulator.Core
{
    internal partial class SimulationPlaybackControls : UserControl
    {
        public SimulationPlaybackControls()
        {
            InitializeComponent();
        }

        // Narrow screens give the timeline its own row. Below it play is centred, and the outer controls end where the timeline does.
        internal void SetLayout(bool compact)
        {
            Transport.ColumnDefinitions = new ColumnDefinitions(compact ? "*,Auto,Auto,Auto,*" : "Auto,Auto,*,Auto,Auto,Auto");
            Grid.SetColumn(Timeline, compact ? 0 : 2);
            Grid.SetColumnSpan(Timeline, compact ? 5 : 1);
            // The slider track is inset by the width of its thumb.
            Timeline.Margin = compact ? new Thickness(-8, 0) : new Thickness(12, 0);
            PanelToggle.Margin = compact ? default : new Thickness(4, 0, 0, 0);
            Place(btnPlayPause, compact ? 2 : 0);
            Place(btnStop, 1);
            Place(PlaybackRate, compact ? 0 : 3);
            Place(btnMute, compact ? 3 : 4);
            Place(PanelToggle, compact ? 4 : 5);

            void Place(Control control, int column)
            {
                Grid.SetRow(control, compact ? 1 : 0);
                Grid.SetColumn(control, column);
            }
        }
    }
}
