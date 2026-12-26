using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class SimulationCommand : BaseCommand
    {
        public string SimulationFileName { get; private set; } = string.Empty;

        public override void Execute()
        {
            if (CanExecute())
            {
                StartSimulation();
            }
        }

        private void StartSimulation()
        {
            if (CurrentCanvas is CamCanvas canvas && !canvas.IsToolPathCurrent)
            {
                _ = DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_SIMULATION"),
                    CommonFunction.GetUIMessage("ERROR"), CommonEnums.MessageBoxButtons.Ok, CommonEnums.MessageBoxIcon.Error);
                return;
            }
            SimulationFileName = ApplicationExtensions.GetSimulationFileName();
            if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.EApplicationMode.PipeCam))
            {
                Configuration.GetConfiguration().SelectedEssiFileMethodType = EssiGenerationType.GetEssiGenerationType();
            }
            // Android has a single surface, where creating a window throws.
            PleaseWaitDialog? waitDialog = Application.Current?.ApplicationLifetime is IActivityApplicationLifetime ? null : new();
            if (GetParentWindow() is { IsVisible: true } owner)
            {
                waitDialog?.Show(owner);
            }
            else
            {
                waitDialog?.Show();
            }

            try
            {
                Dispatcher.UIThread.RunJobs(DispatcherPriority.Render);
                ExportEssiCommand exporter = new() { CurrentCanvas = CurrentCanvas };
                exporter.GenerateEssiCodeAsPerV6OrV7(SimulationFileName);
            }
            finally
            {
                waitDialog?.Close();
            }
        }
    }
}
