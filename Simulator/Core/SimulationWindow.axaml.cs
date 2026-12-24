using System;
using Avalonia.Controls;
using SteelsCAM.Localization;

namespace SteelsCAM.Simulator.Core
{
    internal partial class SimulationWindow : Window
    {
        public SimulationWindow()
        {
            InitializeComponent();
            Title = LocalizedText.Get("Wpf.standalonesimulation.Simulation");
        }

        internal SimulationWindow(SimulationDocument document) : this()
        {
            SimulationController simulation = Workspace.Controller = new(Workspace, document);
            Opened += StartSimulation;
            Closed += (_, _) => simulation.Dispose();
            KeyDown += simulation.HandleKeyDown;
            PropertyChanged += (_, args) =>
            {
                if (args.Property == WindowStateProperty || args.Property == IsVisibleProperty)
                {
                    simulation.RefreshVisibleScene();
                }
            };

            void StartSimulation(object? sender, EventArgs e)
            {
                Opened -= StartSimulation;
                simulation.Start();
            }
        }
    }
}
