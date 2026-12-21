using Avalonia.Threading;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam.Command
{
    public class SimulationCommand : BaseCommand
    {
        public string simulationFileName;

        public override void Execute()
        {
            if (CanExecute())
            {
                method_0();
            }
        }

        private void method_0()
        {
            if (CurrentCanvas is CamCanvas canvas && !canvas.IsToolPathCurrent)
            {
                _ = DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("GENERATE_TOOLPATH_BEFORE_SIMULATION"),
                    CommonFunction.GetUIMessage("ERROR"), CommonEnums.MessageBoxButtons.Ok, CommonEnums.MessageBoxIcon.Error);
                return;
            }
            simulationFileName = ApplicationExtensions.GetSimulationFileName();
            if (ApplicationInfo.ApplicationMode.Equals(CommonEnums.eApplicationMode.PipeCam))
            {
                Configuration.GetConfiguration().SelectedEssiFileMethodType = EssiGenerationType.GetEssiGenerationType();
            }
            global::SteelsCAM.CadCam.Shared.Core.PleaseWaitDialog waitDialog = new();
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
                method_1(simulationFileName);
            }
            finally
            {
                waitDialog.Close();
            }
        }

        private void method_1(string string_0)
        {
            ExportEssiCommand generateEssiCommandV = new()
            {
                CurrentCanvas = CurrentCanvas
            };
            ExportEssiCommand generateEssiCommandV2 = generateEssiCommandV;
            generateEssiCommandV2.GenerateEssiCodeAsPerV6OrV7(string_0);
        }
    }
}
