using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.DrawingDialogs;
using Avalonia.Threading;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class SimulationCommand : BaseCommand
    {
        public string SimulationFileName { get; private set; } = string.Empty;

        public override void Execute()
        {
            if (CanExecute())
            {
                Method0();
            }
        }

        private void Method0()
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
            PleaseWaitDialog waitDialog = new();
            if (GetParentWindow() is { IsVisible: true } owner)
            {
                waitDialog.Show(owner);
            }
            else
            {
                waitDialog.Show();
            }

            try
            {
                Dispatcher.UIThread.RunJobs(DispatcherPriority.Render);
                ExportEssiCommand exporter = new() { CurrentCanvas = CurrentCanvas };
                exporter.GenerateEssiCodeAsPerV6OrV7(SimulationFileName);
            }
            finally
            {
                waitDialog.Close();
            }
        }
    }
}
