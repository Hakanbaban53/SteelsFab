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

        // Narrow screens give the timeline its own row, with play centred below it.
        internal void SetLayout(bool compact)
        {
            Transport.ColumnDefinitions = new ColumnDefinitions(compact ? "*,*,*,*,*" : "Auto,Auto,*,Auto,Auto,Auto");
            Grid.SetColumn(Timeline, compact ? 0 : 2);
            Grid.SetColumnSpan(Timeline, compact ? 5 : 1);
            Timeline.Margin = compact ? default : new Thickness(12, 0);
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
